// ============================================================================
// Kafa Nereye Biz Oraya · BalonAlani.cs
// Mekanik: Balon (#40): BEDEN odadaki pompayı sol tık basılı tutarak çalıştırır, balon şişer;
//          KAFA'nın sayfasındaki balonlu sepet şiştikçe yükselir.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Balon (#40): BEDEN odadaki pompayı sol tık basılı tutarak çalıştırır, balon şişer; KAFA'nın sayfasındaki balonlu sepet şiştikçe yükselir.
// Balon yavaşça hava kaçırır. Fazla şişerse ya da tavandaki iğneye değerse patlar ve sepet aşağı iner: ikisi sürekli konuşmak zorunda.
// Balloon (#40): BEDEN holds left click to work the room's pump and the balloon inflates; the balloon basket on KAFA's page rises as it does.
// The balloon slowly leaks. Overinflate it, or let it touch the pin on the ceiling, and it pops and the basket drops: the two must keep talking.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class BalonAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public Rigidbody2D Sepet;                  // Kinematik sepet (üstü yürünür) — Kinematic basket (walkable top)
        public float SepetX, TabanY;               // Sepetin x'i ve en alçak üst yüzeyi — Basket x and lowest top
        public float Yukseklik = 11f;              // Hava 1 iken sepetin çıktığı yükseklik — Height the basket reaches at full air
        public float IgneYuksekligi = 9.5f;        // Sepet bunun üstüne çıkarsa balon iğneye değer — Above this the balloon hits the pin
        public Transform SayfaBalonu;              // Sayfadaki balon (düğümünden ölçeklenir) — Page balloon (scales from its knot)
        [Header("Oda (3D)")]
        public Transform OdaBalonu;
        public Transform PompaKol;
        public Transform Merkez;
        [Header("Ayar")]
        public float Vurus = 0.06f;                // Her pompa vuruşunda eklenen hava — Air added per pump stroke
        public float VurusAraligi = 0.4f;
        public float Kacak = 0.03f;                // Saniyede kaçan hava — Air leaked per second
        public float Menzil = 3.5f;

        static readonly List<BalonAlani> hepsi = new List<BalonAlani>();
        GolgePlatform gp;
        float sepetY, gorunenHava, vurusSayac, kolFaz, patlamaEfekt;
        int oncekiPatlama = -1;
        Vector3 odaBalonTaban, sayfaBalonTaban, kolTaban;

        public static BalonAlani Bul(Bolum b) => b != null && b.GetComponent<BalonAlani>() is BalonAlani a && a.enabled ? a : null;   // Atölyede kullanılmayan parça kapalı durur — unused workshop parts stay disabled

        public float Hava => Bolum != null && Bolum.IsSpawned ? Bolum.BalonHava.Value : 0f;
        public bool Pompalaniyor => Bolum != null && Bolum.IsSpawned && Bolum.BalonPompa.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            if (Sepet) { gp = Sepet.GetComponent<GolgePlatform>(); sepetY = Sepet.position.y; }
            if (OdaBalonu) odaBalonTaban = OdaBalonu.localScale;
            if (SayfaBalonu) sayfaBalonTaban = SayfaBalonu.localScale;
            if (PompaKol) kolTaban = PompaKol.localPosition;
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN pompaya bastı (tek basış modunda ikinci basış bırakır) — BEDEN pressed the pump (one-press mode: second press lets go)</summary>
        public void Bas(bool tekBasis)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            if (tekBasis && Bolum.BalonPompa.Value) { Bolum.BalonPompa.Value = false; return; }
            Bolum.BalonPompa.Value = true;
            vurusSayac = VurusAraligi;   // İlk vuruş hemen — First stroke right away
        }

        public void Birak()
        {
            if (Bolum != null && Bolum.IsServer && Bolum.BalonPompa.Value) Bolum.BalonPompa.Value = false;
        }

        public static void HepsiniBirak()
        {
            foreach (var b in hepsi) if (b != null) b.Birak();
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın pompa — Fallback: pump horizontally near the chest point</summary>
        public static BalonAlani Yakindaki(Vector3 goz, float menzil)
        {
            BalonAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var b in hepsi)
            {
                if (b == null || b.Merkez == null || !b.isActiveAndEnabled) continue;
                Vector3 f = b.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 0.8f;
                if (d <= menzil && d < enYakin) { enYakin = d; en = b; }
            }
            return en;
        }

        void Patlat()
        {
            Bolum.BalonHava.Value = 0f;
            Bolum.BalonPompa.Value = false;
            Bolum.BalonPatlama.Value = Bolum.BalonPatlama.Value + 1;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;

            if (Sunucu.Mi)
            {
                if (!Aktif) { if (Bolum.BalonPompa.Value) Bolum.BalonPompa.Value = false; }
                else
                {
                    float h = Bolum.BalonHava.Value;
                    if (Bolum.BalonPompa.Value)
                    {
                        if (BedenUzak()) Bolum.BalonPompa.Value = false;
                        else
                        {
                            vurusSayac += dt;
                            if (vurusSayac >= VurusAraligi) { vurusSayac = 0f; h += Vurus; }
                        }
                    }
                    h = Mathf.Max(0f, h - Kacak * dt);
                    if (h > 1f) { Patlat(); h = 0f; }
                    else if (!Mathf.Approximately(h, Bolum.BalonHava.Value)) Bolum.BalonHava.Value = h;
                    // Sepet iğne yüksekliğini geçerse balon patlar — The balloon pops if the basket passes the pin height
                    if (sepetY > IgneYuksekligi && Bolum.BalonHava.Value > 0f) Patlat();
                }
            }

            // Sepet havaya göre yükselir; yükselirken yavaş, düşerken hızlı — Basket follows the air: slow up, fast down
            if (Sepet)
            {
                float hedef = TabanY + Hava * Yukseklik;
                float hiz = hedef > sepetY ? 3.5f : 9f;
                float yeni = Mathf.Abs(hedef - sepetY) > 15f ? hedef : Mathf.MoveTowards(sepetY, hedef, hiz * dt);
                if (gp) gp.Hiz = new Vector2(0f, (yeni - sepetY) / dt);
                sepetY = yeni;
                Sepet.MovePosition(new Vector2(SepetX, sepetY));
            }
        }

        bool BedenUzak()
        {
            var gk = GovdeKontrol.I;
            if (gk == null || gk.Cc == null || Merkez == null) return false;
            Vector3 f = Merkez.position - gk.Cc.transform.position; f.y = 0f;
            return f.magnitude - 0.8f > Menzil;
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            float dt = Time.deltaTime;
            float hava = Hava;
            gorunenHava = Mathf.MoveTowards(gorunenHava, hava, 2.5f * dt);
            int pat = Bolum != null && Bolum.IsSpawned ? Bolum.BalonPatlama.Value : 0;
            if (oncekiPatlama >= 0 && pat != oncekiPatlama)
            {
                gorunenHava = 0f; patlamaEfekt = 1f;
                if (Aktif)
                {
                    SesYonetici.Cal(Ses.CamKirildi, 1.6f);
                    SesIsareti.Goster("Balon patladı!", new Color32(230, 60, 70, 255));
                }
            }
            oncekiPatlama = pat;
            patlamaEfekt = Mathf.MoveTowards(patlamaEfekt, 0f, 3f * dt);

            // Balon şiştikçe büyür; sona yakın titrer (uyarı) — Balloon grows; trembles near the limit (warning)
            float olcek = Mathf.Lerp(0.25f, 1.25f, gorunenHava);
            float titreme = gorunenHava > 0.8f ? Mathf.Sin(Time.time * 45f) * 0.03f * (gorunenHava - 0.8f) / 0.2f : 0f;
            float yaylanma = Mathf.Sin(Time.time * 2f) * 0.02f;
            Vector3 s = Vector3.one * (olcek + titreme);
            s.y *= 1f + yaylanma;
            if (OdaBalonu) OdaBalonu.localScale = Vector3.Scale(odaBalonTaban, s);
            if (SayfaBalonu) SayfaBalonu.localScale = Vector3.Scale(sayfaBalonTaban, s);

            // Pompa kolu vuruş başına iner kalkar — Pump handle goes down and up per stroke
            bool pompa = Pompalaniyor && Aktif;
            kolFaz = pompa ? kolFaz + dt / Mathf.Max(0.1f, VurusAraligi) : Mathf.MoveTowards(kolFaz, Mathf.Ceil(kolFaz), dt * 2f);
            if (PompaKol) PompaKol.localPosition = kolTaban + Vector3.down * (0.3f * Mathf.Abs(Mathf.Sin(kolFaz * Mathf.PI)));
        }

        public string DurumYazisi()
        {
            int y = Mathf.RoundToInt(Hava * 100f);
            string renk = Hava > 0.85f ? "#FF5A5A" : Hava > 0.6f ? "#FFD54A" : "#9EE07A";
            return "Balon: <color=" + renk + ">%" + y + "</color>  ·  " + (Erisim.TekBasisFirlat ? "sol tık: pompala / bırak" : "sol tık basılı tut: pompala");
        }

        public string KafaYazisi()
        {
            float yuk = Mathf.Max(0f, sepetY - TabanY);
            return "Sepet " + yuk.ToString("0.0") + " m  ·  rafa 8 m gerek, iğneye dikkat";
        }
    }
}
