// ============================================================================
// Kafa Nereye Biz Oraya · MakaraAlani.cs
// Mekanik: İp makarası (#47, Çatı Katı 3. bölüm): BEDEN odadaki makarayı sol tık basılı tutarak
//          sarar.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// İp makarası (#47, Çatı Katı 3. bölüm): BEDEN odadaki makarayı sol tık basılı tutarak sarar.
// Sayfada tek ip iki makaradan geçip iki asansörü birbirine bağlar: sarıldıkça A yükselir, B iner. Bırakınca ağır B ipi geri çeker:
// A iner, B yükselir. KAFA önce A ile ortadaki rafa çıkar, sonra B yanından geçerken üstüne atlar ve yukarı taşınır.
// Rope reel (#47, Attic level 3): BEDEN holds left click to wind the room's reel.
// On the page a single rope runs over two pulleys and ties two lifts together: winding raises A and lowers B. Let go and the heavier B pulls the rope back:
// A goes down, B goes up. KAFA first rides A to the middle shelf, then jumps onto B as it passes and gets carried up.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class MakaraAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public Rigidbody2D AsansorA, AsansorB;     // Kinematik; üstleri yürünür — Kinematic; walkable tops
        public float AX, ATaban, AYukseklik = 6f;  // A: sarım 0'da taban, 1'de taban + yükseklik — A: base at 0, base + height at 1
        public float BX, BTaban, BYukseklik = 9f;  // B: sarım 1'de taban, 0'da taban + yükseklik — B: base at 1, base + height at 0
        public float KasnakY = 15f;                // Sayfadaki iki makaranın yüksekliği — Height of the two page pulleys
        public Transform IpA, IpB;                 // Asansörden makaraya uzayan ipler (y'de ölçeklenir) — Ropes from lift to pulley (scaled in y)
        public Transform[] Kasnaklar;              // Dönen makaralar — Turning pulleys
        [Header("Oda (3D)")]
        public Transform Tambur;                   // Odadaki dönen tambur — Turning drum in the room
        public Transform Kol;
        public Transform Merkez;
        [Header("Ayar")]
        public float SarmaHizi = 0.2f;             // Basılıyken saniyede — Per second while held
        public float GeriHizi = 0.12f;             // Bırakınca saniyede — Per second when let go
        public float Menzil = 3.5f;

        static readonly List<MakaraAlani> hepsi = new List<MakaraAlani>();
        GolgePlatform gpA, gpB;
        float aY, bY, gorunen;
        bool ilk = true;

        public static MakaraAlani Bul(Bolum b) => b != null ? b.GetComponent<MakaraAlani>() : null;

        public float Sarim => Bolum != null && Bolum.IsSpawned ? Bolum.MakaraSarim.Value : 0f;
        public bool Sariliyor => Bolum != null && Bolum.IsSpawned && Bolum.MakaraCevriliyor.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        float HedefA(float s) => ATaban + s * AYukseklik;
        float HedefB(float s) => BTaban + (1f - s) * BYukseklik;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            if (AsansorA) gpA = AsansorA.GetComponent<GolgePlatform>();
            if (AsansorB) gpB = AsansorB.GetComponent<GolgePlatform>();
            aY = HedefA(0f); bY = HedefB(0f);
        }

        // ---------------- Sunucu — Server ----------------

        public void Bas(bool tekBasis)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            if (tekBasis && Bolum.MakaraCevriliyor.Value) { Bolum.MakaraCevriliyor.Value = false; return; }
            Bolum.MakaraCevriliyor.Value = true;
        }

        public void Birak()
        {
            if (Bolum != null && Bolum.IsServer && Bolum.MakaraCevriliyor.Value) Bolum.MakaraCevriliyor.Value = false;
        }

        public static void HepsiniBirak()
        {
            foreach (var m in hepsi) if (m != null) m.Birak();
        }

        /// <summary>Yedek: göğüs noktasına yatayda yakın makara — Fallback: reel horizontally near the chest point</summary>
        public static MakaraAlani Yakindaki(Vector3 goz, float menzil)
        {
            MakaraAlani en = null;
            float enYakin = float.MaxValue;
            foreach (var m in hepsi)
            {
                if (m == null || m.Merkez == null || !m.isActiveAndEnabled) continue;
                Vector3 f = m.Merkez.position - goz; f.y = 0f;
                float d = f.magnitude - 0.8f;
                if (d <= menzil && d < enYakin) { enYakin = d; en = m; }
            }
            return en;
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned) return;
            float dt = Time.fixedDeltaTime;
            if (Sunucu.Mi)
            {
                if (!Aktif) { if (Bolum.MakaraCevriliyor.Value) Bolum.MakaraCevriliyor.Value = false; }
                else
                {
                    if (Bolum.MakaraCevriliyor.Value && BedenUzak()) Bolum.MakaraCevriliyor.Value = false;
                    float s = Bolum.MakaraSarim.Value + (Bolum.MakaraCevriliyor.Value ? SarmaHizi : -GeriHizi) * dt;
                    s = Mathf.Clamp01(s);
                    if (!Mathf.Approximately(s, Bolum.MakaraSarim.Value)) Bolum.MakaraSarim.Value = s;
                }
            }

            // İki asansör ağdaki sarıma göre; büyük sıçramada (bölüm başı) anında — Both lifts follow the networked winding; snap on big jumps
            float sar = Sarim;
            Tasi(AsansorA, gpA, AX, ref aY, HedefA(sar), dt);
            Tasi(AsansorB, gpB, BX, ref bY, HedefB(sar), dt);
            ilk = false;
        }

        void Tasi(Rigidbody2D rb, GolgePlatform gp, float x, ref float y, float hedef, float dt)
        {
            if (rb == null) return;
            float yeni = ilk || Mathf.Abs(hedef - y) > 4f ? hedef : Mathf.MoveTowards(y, hedef, 6f * dt);
            if (gp) gp.Hiz = new Vector2(0f, (yeni - y) / dt);
            y = yeni;
            rb.MovePosition(new Vector2(x, y));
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
            float onceki = gorunen;
            gorunen = Sarim;
            float d = gorunen - onceki;
            // İpler: asansörün üstünden makaraya kadar — Ropes: from the lift's top up to the pulley
            Ip(IpA, AsansorA);
            Ip(IpB, AsansorB);
            if (Mathf.Abs(d) > 0.5f) return;   // Bölüm başında sıfırlanma: dönme yok — Level reset: no spin
            if (Kasnaklar != null) foreach (var k in Kasnaklar) if (k) k.Rotate(0f, 0f, -d * 900f, Space.Self);
            if (Tambur) Tambur.Rotate(d * 1400f, 0f, 0f, Space.Self);
            if (Kol) Kol.Rotate(d * 1400f, 0f, 0f, Space.Self);
        }

        void Ip(Transform ip, Rigidbody2D rb)
        {
            if (ip == null || rb == null) return;
            float alt = rb.transform.position.y + 1.5f, ust = KasnakY;
            float boy = Mathf.Max(0.05f, ust - alt);
            Vector3 p = ip.position; p.x = rb.transform.position.x; p.y = (alt + ust) / 2f; ip.position = p;
            Vector3 s = ip.localScale; s.y = boy; ip.localScale = s;
        }

        public string DurumYazisi()
        {
            int y = Mathf.RoundToInt(Sarim * 100f);
            string yon = Sariliyor ? "<color=#FFD54A>sarılıyor</color>" : y > 0 ? "<color=#6AC8FF>ip geri kayıyor</color>" : "duruyor";
            return "Makara: <color=#FFD54A>%" + y + "</color>  ·  " + yon + "  ·  " + (Erisim.TekBasisFirlat ? "sol tık: sar / bırak" : "sol tık basılı tut: sar");
        }

        public string KafaYazisi()
        {
            float a = (AsansorA ? AsansorA.position.y : 0f) - ATaban;
            float b = (AsansorB ? AsansorB.position.y : 0f) - BTaban;
            return "Sol asansör <color=#FFD54A>" + a.ToString("0.0") + " m</color>  ·  sağ asansör <color=#FFD54A>" + (b + BTaban - ATaban).ToString("0.0") + " m</color>";
        }
    }
}
