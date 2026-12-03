// ============================================================================
// Kafa Nereye Biz Oraya · KediAlani.cs
// Mekanik: Ev kedisi (#46, Bahçe 4. bölüm): bahçede dolaşan kedi tabure üstündeki saksıları tek tek
//          devirir.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Ev kedisi (#46, Bahçe 4. bölüm): bahçede dolaşan kedi tabure üstündeki saksıları tek tek devirir.
// Her saksı KAFA'nın sayfasındaki bir asma saksıya bağlı: odadaki saksı devrilince sayfadaki saksının ipi kopar, KAFA düşer.
// BEDEN yün yumağıyla kediyi oyalar (tutup gezdirir ya da atar; yumak durursa kedi birkaç saniyede sıkılır) ve devrilen saksıya sol tıkla onu düzeltir.
// House cat (#46, Garden level 4): a cat roams the garden and knocks over the pots on the stools one by one.
// Each pot is tied to a hanging planter on KAFA's page: when the pot in the room falls, the planter's rope snaps and KAFA drops.
// BEDEN keeps the cat busy with a ball of yarn (carry it around or throw it; once the yarn stops, the cat gets bored in a few seconds) and left-clicks a fallen pot to stand it back up.

using UnityEngine;

namespace KafaNereye
{
    public class KediAlani : MonoBehaviour
    {
        public enum Durum { Bekle = 0, Yuru = 1, Vur = 2, Oyna = 3, Kovala = 4 }

        public Bolum Bolum;
        [Header("Oda (3D)")]
        public Transform Kedi;                     // Kedinin kökü (ileri +z) — the cat's root (forward +z)
        public Transform[] Bacaklar;               // Sol ön, sağ ön, sol arka, sağ arka (kalçadan döner) — legs, pivoting at the hip
        public Transform Kuyruk;
        public KutuNet Yumak;
        public Transform[] Saksilar;               // Saksıların kökü (taban ortası) — pot roots (bottom centre)
        public Vector3[] SaksiYer;                 // Taburenin üstündeki yer — place on the stool
        public Vector3[] SaksiDevrikYer;           // Çimde yatan yer — lying on the grass
        public Vector3[] SaksiDevrikAci;           // Yatarken dönüş (Euler) — rotation while lying (Euler)
        public Vector2 XAralik = new Vector2(2697.5f, 2738.5f), ZAralik = new Vector2(42.5f, 57.4f);
        public float OnZ = 57.4f;                  // Kedi saksıya bu derinlikten pati atar — the cat paws at a pot from this depth
        [Header("Sayfa (2D)")]
        public Rigidbody2D[] Platformlar;          // Asma saksılar (üstleri yürünür) — hanging planters (walkable tops)
        public Vector2[] PlatformYer;
        public Transform[] Ipler;                  // Asma saksıların tavana uzanan ipi — the cords going up from the planters
        public Transform Kedi2D;                   // Çitin üstünde yürüyen sayfa kedisi (burnu -x) — the page cat walking on the fence (nose -x)
        public float Kedi2DY = 5.76f;
        [Header("Ayar")]
        public float Hiz = 1.7f, KosuHiz = 3.6f;
        public float IlgiSuresi = 5f;              // Yumak durunca kedi bu kadar sonra sıkılır — the cat gets bored this long after the yarn stops
        public float OyunMenzili = 11f;            // Yumak bundan uzaksa kedi görmez — beyond this the cat ignores the yarn
        public float VurmaSuresi = 1.2f;
        public float BaslangicBekleme = 4f;        // Bölüm başında kedi önce gerinir — at the start the cat stretches first

        // Sunucu — server
        float durumZamani, bekleBitis, sonYumakHareket = -100f;
        Vector3 sonYumakYer;
        int hedefSaksi = -1;
        bool devirdi;
        // Görüntü — visuals
        float[] dusus;                             // 0 ayakta, 1 devrik — 0 standing, 1 fallen
        Vector3 gorselKonum;
        float gorselYon, adimFaz, egim;
        bool ilk = true;

        public static KediAlani Bul(Bolum b) => b != null ? b.GetComponent<KediAlani>() : null;

        int Devrikler => Bolum != null && Bolum.IsSpawned ? Bolum.KediSaksilar.Value : 0;
        public bool Devrik(int i) => (Devrikler & (1 << i)) != 0;
        Durum SimdikiDurum => Bolum != null && Bolum.IsSpawned ? (Durum)Bolum.KediDurum.Value : Durum.Bekle;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void Start()
        {
            int n = Saksilar != null ? Saksilar.Length : 0;
            dusus = new float[n];
            gorselKonum = Bolum != null ? Bolum.KediBaslangic : Vector3.zero;
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN devrik saksıya tıkladı: saksıyı tabureye geri koy — BEDEN clicked a fallen pot: put it back on the stool</summary>
        public void Dik(int i)
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif || !Devrik(i)) return;
            Bolum.KediSaksilar.Value &= ~(1 << i);
            SesYonetici.Herkese(Ses.Tut);
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || !Bolum.IsServer) return;
            if (!Aktif) { bekleBitis = Time.time + BaslangicBekleme; return; }   // Ara sahne ve menüde bekler — waits during cut-scenes and menus
            float dt = Time.fixedDeltaTime;
            Vector3 k = Bolum.KediKonum.Value;
            if (k == Vector3.zero) k = Bolum.KediBaslangic;
            var d = (Durum)Bolum.KediDurum.Value;

            // Yumak kıpırdadıkça kedinin ilgisi tazelenir — every move of the yarn renews the cat's interest
            bool ilgili = false, tutuluyor = false;
            Vector3 yp = Vector3.zero;
            if (Yumak != null && Yumak.isActiveAndEnabled)
            {
                yp = Yumak.transform.position;
                if ((yp - sonYumakYer).sqrMagnitude > 0.04f) { sonYumakHareket = Time.time; sonYumakYer = yp; }
                tutuluyor = Yumak.IsSpawned && Yumak.Tutuluyor.Value;
                Vector3 f = yp - k; f.y = 0f;
                ilgili = Time.time - sonYumakHareket < IlgiSuresi && f.magnitude < OyunMenzili && yp.y < 4f
                         && yp.x > XAralik.x - 1f && yp.x < XAralik.y + 1f && yp.z > ZAralik.x - 2f && yp.z < ZAralik.y + 2f;
            }

            Vector3 hedef = k;
            float hiz = 0f;
            if (Time.time < bekleBitis) d = Durum.Bekle;
            else if (d == Durum.Vur)
            {
                float g = Time.time - durumZamani;
                if (!devirdi && g >= VurmaSuresi * 0.55f && hedefSaksi >= 0)
                {
                    devirdi = true;
                    if (!Devrik(hedefSaksi)) { Bolum.KediSaksilar.Value |= 1 << hedefSaksi; SesYonetici.Herkese(Ses.Dustu); }
                }
                if (g >= VurmaSuresi) { d = Durum.Yuru; hedefSaksi = -1; }
            }
            else if (ilgili)
            {
                // Tutulan yumağın peşinden koşar, yerdekiyle oynar — chases the carried yarn, plays with one on the ground
                d = tutuluyor ? Durum.Kovala : Durum.Oyna;
                hedef = new Vector3(yp.x, 0f, yp.z);
                hiz = KosuHiz;
                hedefSaksi = -1;
            }
            else
            {
                // En yakın ayaktaki saksıya yürür — walks to the nearest standing pot
                if (hedefSaksi < 0 || Devrik(hedefSaksi))
                {
                    hedefSaksi = -1;
                    float en = float.MaxValue;
                    for (int i = 0; i < SaksiYer.Length; i++)
                    {
                        if (Devrik(i)) continue;
                        float m = Mathf.Abs(SaksiYer[i].x - k.x) + Mathf.Abs(OnZ - k.z) * 0.5f;
                        if (m < en) { en = m; hedefSaksi = i; }
                    }
                }
                if (hedefSaksi >= 0)
                {
                    d = Durum.Yuru;
                    hedef = new Vector3(SaksiYer[hedefSaksi].x, 0f, OnZ);
                    hiz = Hiz;
                    Vector3 f = hedef - k; f.y = 0f;
                    if (f.magnitude < 0.2f)
                    {
                        d = Durum.Vur; durumZamani = Time.time; devirdi = false;
                        Bolum.KediYon.Value = 0f;   // Saksıya döner (+z) — turns to face the pot (+z)
                    }
                }
                else d = Durum.Bekle;   // Hepsi devrik: kedi oturup bekler — all fallen: the cat sits and waits
            }

            if (hiz > 0f && d != Durum.Vur)
            {
                Vector3 f = hedef - k; f.y = 0f;
                float dur = d == Durum.Yuru ? 0f : 1.1f;   // Yumağın dibine kadar girmez — stops just short of the yarn
                if (f.magnitude > dur + 0.05f)
                {
                    Vector3 adim = f.normalized * Mathf.Min(hiz * dt, f.magnitude - dur);
                    k += adim;
                    Bolum.KediYon.Value = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
                }
                else if (d == Durum.Oyna || d == Durum.Kovala) Bolum.KediYon.Value = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
            }
            k.x = Mathf.Clamp(k.x, XAralik.x, XAralik.y);
            k.z = Mathf.Clamp(k.z, ZAralik.x, ZAralik.y);
            k.y = 0f;
            if ((Bolum.KediKonum.Value - k).sqrMagnitude > 1e-6f) Bolum.KediKonum.Value = k;
            if (Bolum.KediDurum.Value != (int)d) Bolum.KediDurum.Value = (int)d;
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            if (Bolum == null || dusus == null) return;
            float dt = Time.deltaTime, t = Time.time;
            Vector3 hedef = Bolum.IsSpawned ? Bolum.KediKonum.Value : Vector3.zero;
            if (hedef == Vector3.zero) hedef = Bolum.KediBaslangic;
            float hedefYon = Bolum.IsSpawned ? Bolum.KediYon.Value : -90f;
            Vector3 onceki = gorselKonum;
            if (ilk) { gorselKonum = hedef; gorselYon = hedefYon; ilk = false; }
            gorselKonum = Vector3.Lerp(gorselKonum, hedef, 1f - Mathf.Exp(-12f * dt));
            gorselYon = Mathf.LerpAngle(gorselYon, hedefYon, 1f - Mathf.Exp(-8f * dt));
            float hiz = dt > 0f ? (gorselKonum - onceki).magnitude / dt : 0f;
            var d = SimdikiDurum;

            // Adım: çapraz bacaklar birlikte — walk: diagonal legs move together
            adimFaz += hiz * dt * 6.5f;
            float salinim = Mathf.Clamp01(hiz / 1.2f);
            float hedefEgim = d == Durum.Vur ? -32f : d == Durum.Oyna && hiz < 0.3f ? -10f + 8f * Mathf.Sin(t * 7f) : 0f;   // Şaha kalkar ya da patiyle oynar — rears up or bats with a paw
            egim = Mathf.Lerp(egim, hedefEgim, 1f - Mathf.Exp(-10f * dt));
            if (Kedi)
            {
                float zipla = Mathf.Abs(Mathf.Sin(adimFaz)) * 0.025f * salinim;
                Kedi.position = gorselKonum + Vector3.up * zipla;
                Kedi.rotation = Quaternion.Euler(egim, gorselYon, 0f);
            }
            if (Bacaklar != null)
                for (int i = 0; i < Bacaklar.Length; i++)
                {
                    if (Bacaklar[i] == null) continue;
                    bool capraz = i == 0 || i == 3;
                    float a = Mathf.Sin(adimFaz + (capraz ? 0f : Mathf.PI)) * 22f * salinim;
                    if (i < 2 && (d == Durum.Vur || (d == Durum.Oyna && hiz < 0.3f)))   // Ön patiler havada vurur — front paws swipe in the air
                        a = -60f + 35f * Mathf.Sin(t * (d == Durum.Vur ? 14f : 9f) + i * Mathf.PI);
                    Bacaklar[i].localRotation = Quaternion.Euler(a, 0f, 0f);
                }
            if (Kuyruk)
            {
                // Kuyruk dik durur, yavaşça yana salınır; heyecanlıyken biraz hızlanır — the tail stands up and sways gently, a bit faster when excited
                bool heyecan = d == Durum.Oyna || d == Durum.Kovala;
                float h = heyecan ? 4.5f : 2f;
                Kuyruk.localRotation = Quaternion.Euler(-6f + 4f * Mathf.Sin(t * h * 0.6f), 0f, (heyecan ? 16f : 10f) * Mathf.Sin(t * h));
            }

            // Saksılar: devrilince yay çizerek çime düşer, düzeltilince geri kalkar — pots arc down to the grass when knocked, back up when fixed
            for (int i = 0; i < dusus.Length; i++)
            {
                bool dev = Devrik(i);
                dusus[i] = Mathf.MoveTowards(dusus[i], dev ? 1f : 0f, dt / (dev ? 0.45f : 0.6f));
                float e = dusus[i] * dusus[i] * (3f - 2f * dusus[i]);
                if (Saksilar != null && i < Saksilar.Length && Saksilar[i])
                {
                    Vector3 p = Vector3.Lerp(SaksiYer[i], SaksiDevrikYer[i], e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * 0.35f;
                    Saksilar[i].SetPositionAndRotation(p, Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(SaksiDevrikAci[i]), e));
                }
                if (Platformlar == null || i >= Platformlar.Length || Platformlar[i] == null) continue;
                // Sayfa: ip kopar, saksılık aşağı düşer; çarpıştırıcı devrilir devrilmez kapanır, ancak tam yerine dönünce açılır
                // Page: the rope snaps and the planter falls; the collider turns off at once and back on only when fully back in place
                var rb = Platformlar[i];
                var c = rb.GetComponent<Collider2D>();
                if (c) c.enabled = !dev && dusus[i] <= 0.001f;
                Vector2 py = PlatformYer[i] + Vector2.down * (e * 14f);
                rb.MovePosition(py);
                rb.MoveRotation(e * (i % 2 == 0 ? 28f : -28f));
                if (Ipler != null && i < Ipler.Length && Ipler[i]) Ipler[i].gameObject.SetActive(dusus[i] <= 0.02f);
            }

            // Sayfa kedisi çitin üstünde odadaki kediyle aynı x'te yürür — the page cat walks the fence at the same x as the room cat
            if (Kedi2D)
            {
                float yx = Mathf.Sin(gorselYon * Mathf.Deg2Rad);
                var s = Kedi2D.localScale;
                if (yx > 0.15f) s.x = -Mathf.Abs(s.x); else if (yx < -0.15f) s.x = Mathf.Abs(s.x);   // Model burnu -x'e bakar — the model's nose points -x
                Kedi2D.localScale = s;
                float zip = Mathf.Abs(Mathf.Sin(adimFaz)) * 0.06f * salinim;
                Kedi2D.position = new Vector3(gorselKonum.x, Kedi2DY + zip, Kedi2D.position.z);
                float don = d == Durum.Vur ? 14f * Mathf.Sin(t * 14f) : d == Durum.Oyna ? 6f * Mathf.Sin(t * 7f) : 0f;
                Kedi2D.rotation = Quaternion.Euler(0f, 0f, don);
            }
        }

        string DurumAdi()
        {
            switch (SimdikiDurum)
            {
                case Durum.Yuru: return "<color=#FF8A3D>saksıya gidiyor</color>";
                case Durum.Vur: return "<color=#FF5A4A>saksıya pati atıyor!</color>";
                case Durum.Oyna: return "<color=#6AC8FF>yumakla oynuyor</color>";
                case Durum.Kovala: return "<color=#6AC8FF>yumağı kovalıyor</color>";
                default: return "uyukluyor";
            }
        }

        int DevrikSayisi()
        {
            int n = 0, v = Devrikler;
            for (int i = 0; i < (Saksilar != null ? Saksilar.Length : 0); i++) if ((v & (1 << i)) != 0) n++;
            return n;
        }

        public string DurumYazisi()
        {
            return "Kedi: " + DurumAdi() + "  ·  devrik saksı <color=#FFD54A>" + DevrikSayisi() + "</color>\nyumak: gezdir ya da at  ·  devrik saksı: sol tık";
        }

        public string KafaYazisi()
        {
            return "Kedi: " + DurumAdi() + "  ·  düşen saksı <color=#FFD54A>" + DevrikSayisi() + "</color>";
        }
    }
}
