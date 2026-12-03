// ============================================================================
// Kafa Nereye Biz Oraya · KatlamaAlani.cs
// Mekanik: Sayfa katlama (#41, Çocuk Odası 4. bölüm): BEDEN odadaki dev masal kitabının sayfasına
//          sol tıkla katlar ya da açar.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Sayfa katlama (#41, Çocuk Odası 4. bölüm): BEDEN odadaki dev masal kitabının sayfasına sol tıkla katlar ya da açar.
// KAFA'nın sayfasının sağ yarısı da aynı anda kat çizgisinden katlanır: kanattaki basamak sol tarafa, ayna görüntüsü yerine gelir.
// KAFA katlıyken basamağa çıkar; BEDEN sayfayı açınca basamak onu karşıya taşır.
// Page folding (#41, Kids' Room level 4): BEDEN left-clicks the page of the giant storybook in the room to fold or unfold it.
// The right half of KAFA's page folds along the crease at the same time: the step on the flap lands on the left, mirrored.
// KAFA climbs onto the step while folded; when BEDEN unfolds the page, the step carries KAFA across.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class KatlamaAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public float KatX;                         // Kat çizgisinin x'i — x of the crease
        public Rigidbody2D[] Basamaklar;           // Kanattaki kinematik basamaklar (üstleri yürünür) — kinematic steps on the flap (walkable tops)
        public float[] Uzaklik;                    // Her basamağın kat çizgisine açıkken uzaklığı — each step's distance from the crease when open
        public Transform Kanat2D;                  // Dönen kâğıt kanadı (y ekseni) — the turning paper flap (y axis)
        [Header("Oda (3D)")]
        public Transform Sayfa3D;                  // Kitabın dönen sayfası (z ekseni, menteşede) — the book's turning page (z axis, at the hinge)
        public Transform Merkez;
        [Header("Ayar")]
        public float Sure = 3.2f;                  // Bir katlama kaç saniye — seconds per fold
        public float Menzil = 3.5f;

        static readonly List<KatlamaAlani> hepsi = new List<KatlamaAlani>();
        GolgePlatform[] gp;
        float aci;                                 // 0 açık, 180 katlı (derece) — 0 open, 180 folded (degrees)
        bool ilk = true;

        public static KatlamaAlani Bul(Bolum b) => b != null ? b.GetComponent<KatlamaAlani>() : null;

        public bool Katli => Bolum != null && Bolum.IsSpawned && Bolum.KatlamaKatli.Value;
        public bool Hareketli => !Mathf.Approximately(aci, Katli ? 180f : 0f);
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            gp = new GolgePlatform[Basamaklar != null ? Basamaklar.Length : 0];
            for (int i = 0; i < gp.Length; i++) if (Basamaklar[i]) gp[i] = Basamaklar[i].GetComponent<GolgePlatform>();
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN sayfaya tıkladı: katla ya da aç (dönerken de yön değiştirilebilir) — BEDEN clicked the page: fold or unfold (can reverse mid-turn)</summary>
        public void Tikla()
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            Bolum.KatlamaKatli.Value = !Bolum.KatlamaKatli.Value;
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın kitap — Fallback: a book horizontally near the chest point</summary>
        public static KatlamaAlani Yakindaki(Vector3 goz, float menzil)
        {
            KatlamaAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var k in hepsi)
            {
                if (k == null || k.Merkez == null || !k.isActiveAndEnabled) continue;
                Vector3 f = k.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 2.2f;   // Kitap geniş: kenarından ölç — the book is wide: measure from its edge
                if (d <= menzil && d < enYakin) { enYakin = d; en = k; }
            }
            return en;
        }

        // ---------------- Hareket — Motion ----------------

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;
            float hedef = Katli ? 180f : 0f;
            float onceki = aci;
            // Bölüm başında ve büyük sıfırlamada anında — instant at level start and on a reset
            aci = ilk ? hedef : Mathf.MoveTowards(aci, hedef, 180f / Mathf.Max(0.2f, Sure) * dt);
            ilk = false;
            float c = Mathf.Cos(aci * Mathf.Deg2Rad), c0 = Mathf.Cos(onceki * Mathf.Deg2Rad);
            if (Basamaklar == null) return;
            for (int i = 0; i < Basamaklar.Length; i++)
            {
                var rb = Basamaklar[i];
                if (rb == null) continue;
                float d = Uzaklik != null && i < Uzaklik.Length ? Uzaklik[i] : 0f;
                // Kanattaki bir nokta kat çizgisinden d uzakta: x = KatX + d·cos(açı) — a point on the flap d from the crease: x = KatX + d·cos(angle)
                float x = KatX + d * c, xOnce = KatX + d * c0;
                if (gp[i]) gp[i].Hiz = new Vector2((x - xOnce) / dt, 0f);   // Üstündekini taşır — carries whoever stands on it
                rb.MovePosition(new Vector2(x, rb.position.y));
            }
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            // Kâğıt kanadı kameraya doğru kalkıp öbür yana yatar; kitabın sayfası da sırtın üstünden döner
            // The paper flap lifts toward the camera and lies down on the other side; the book's page turns over the spine
            if (Kanat2D) Kanat2D.localRotation = Quaternion.Euler(0f, aci, 0f);
            if (Sayfa3D) Sayfa3D.localRotation = Quaternion.Euler(0f, 0f, aci);
        }

        public string DurumYazisi()
        {
            string d = Hareketli ? "<color=#FFD54A>dönüyor</color>" : Katli ? "<color=#6AC8FF>katlı</color>" : "düz";
            return "Kitap: " + d + "  ·  sol tık: katla / aç";
        }

        public string KafaYazisi()
        {
            string d = Hareketli ? "<color=#FFD54A>dönüyor</color>" : Katli ? "<color=#6AC8FF>katlı</color>" : "düz";
            return "Sayfa: " + d;
        }
    }
}
