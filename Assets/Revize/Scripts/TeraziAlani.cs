// ============================================================================
// Kafa Nereye Biz Oraya · TeraziAlani.cs
// Mekanik: Terazi (#32): BEDEN odadaki terazinin kefelerine kutu koyar; KAFA'nın sayfasındaki iki
//          platform ağırlık farkına göre ters yönde iner ve kalkar.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Terazi (#32): BEDEN odadaki terazinin kefelerine kutu koyar; KAFA'nın sayfasındaki iki platform ağırlık farkına göre ters yönde iner ve kalkar.
// Scale (#32): BEDEN puts boxes on the room scale's pans; the two platforms on KAFA's page move in opposite directions by the weight difference.

using UnityEngine;

namespace KafaNereye
{
    public class TeraziAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Oda (3D)")]
        public Vector3 KefeBoyut = new Vector3(2.6f, 1.6f, 2.6f); // Kefenin üstünde sayılan alan — Counting box above a pan
        public Transform Kol;                            // Dönen terazi kolu — Tilting beam
        public Rigidbody SolTabak, SagTabak;             // Kefeler: kolun ucunda asılı, üstündeki kutularla iner-kalkar — Pans hang from the beam ends, carrying their boxes
        public float KolYari = 3f;                       // Göbekten kancaya — Hub to hook
        public float AciAdim = 4f;                       // Kutu farkı başına eğim (derece) — Tilt per box of difference
        public float EnAltY = 0.3f;                      // Kefe en çok bu yüksekliğe iner (yere gömülmez) — a pan never drops below this height (no sinking into the floor)
        [Header("Sayfa (2D)")]
        public Rigidbody2D SolPlatform, SagPlatform;
        public float TabanY = 0f;                        // Denge hâlinde platform üstü — Platform top when balanced
        public float Adim = 2f;                          // Kutu başına yükseklik farkı — Height per box of difference
        public int EnFazla = 3;                          // Fark en çok bu kadar sayılır — Max counted difference
        public float Kalinlik = 0.5f;
        public float Hiz = 2.2f;                         // m/sn — platform speed
        [Header("Sayfa makarası (2D)")]
        public Transform SolIp, SagIp;                   // Makaradan platforma inen ipler — Ropes from pulley down to platform
        public Transform SolMakara, SagMakara;           // Dönen tekerlekler — Spinning wheels
        public float IpTepeY = 14f, MakaraYaricap = 0.6f;

        public float Gorunen { get; private set; }       // Yumuşatılmış fark — Smoothed difference
        public int Sol => Bolum != null && Bolum.IsSpawned ? Bolum.TeraziSol.Value : 0;
        public int Sag => Bolum != null && Bolum.IsSpawned ? Bolum.TeraziSag.Value : 0;

        readonly System.Collections.Generic.HashSet<KutuNet> sayilan = new System.Collections.Generic.HashSet<KutuNet>();
        GolgePlatform solGp, sagGp;
        float solY, sagY;
        Vector3 solTabakAsil, sagTabakAsil;
        float enFazlaAci = 90f;                          // Kefe yere değince kol daha fazla eğilmez — the beam stops tilting once a pan reaches the floor
        float Aci => Mathf.Clamp(Gorunen * AciAdim, -enFazlaAci, enFazlaAci);
        float Sarkma => KolYari * Mathf.Sin(Aci * Mathf.Deg2Rad); // Sol uç bu kadar iner, sağ uç çıkar — Left end drops, right end rises
        int oncekiFark;
        bool hazir;

        public static TeraziAlani Bul(Bolum b) => b != null ? b.GetComponent<TeraziAlani>() : null;

        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void Start()
        {
            if (SolPlatform) solGp = SolPlatform.GetComponent<GolgePlatform>();
            if (SagPlatform) sagGp = SagPlatform.GetComponent<GolgePlatform>();
            solY = sagY = TabanY - Kalinlik / 2f;
            if (SolTabak) solTabakAsil = SolTabak.position;
            if (SagTabak) sagTabakAsil = SagTabak.position;
            if (SolTabak && KolYari > 0.01f)
                enFazlaAci = Mathf.Asin(Mathf.Clamp01((solTabakAsil.y - EnAltY) / KolYari)) * Mathf.Rad2Deg;
            hazir = true;
        }

        int Say(Vector3 merkez)
        {
            sayilan.Clear();
            var sonuc = Physics.OverlapBox(merkez + Vector3.up * KefeBoyut.y / 2f, KefeBoyut / 2f, Quaternion.identity, Katman.Maske3D, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < sonuc.Length; i++)
            {
                var k = sonuc[i].GetComponentInParent<KutuNet>();
                if (k != null) sayilan.Add(k);
            }
            return sayilan.Count;
        }

        void FixedUpdate()
        {
            if (!hazir || Bolum == null) return;
            float dt = Time.fixedDeltaTime;

            // Sunucu kefelerdeki kutuları sayar — Server counts boxes on the pans
            if (Sunucu.Mi && Bolum.IsSpawned && Aktif)
            {
                int s = SolTabak ? Say(SolTabak.position) : 0, g = SagTabak ? Say(SagTabak.position) : 0;
                if (s != Bolum.TeraziSol.Value) Bolum.TeraziSol.Value = s;
                if (g != Bolum.TeraziSag.Value) Bolum.TeraziSag.Value = g;
            }

            // Fark: sol ağırsa sol platform iner, sağ çıkar — Left heavier: left platform goes down, right goes up
            float hedef = Mathf.Clamp(Sol - Sag, -EnFazla, EnFazla);
            Gorunen = Mathf.MoveTowards(Gorunen, hedef, Hiz / Mathf.Max(0.1f, Adim) * dt);
            Tasi(SolPlatform, solGp, ref solY, TabanY - Gorunen * Adim - Kalinlik / 2f, dt);
            Tasi(SagPlatform, sagGp, ref sagY, TabanY + Gorunen * Adim - Kalinlik / 2f, dt);
            // Kefeler kolun uçlarıyla iner-kalkar; üstündeki kutular da onlarla gider — Pans follow the beam ends, boxes ride along
            if (SolTabak) SolTabak.MovePosition(solTabakAsil + Vector3.down * Sarkma);
            if (SagTabak) SagTabak.MovePosition(sagTabakAsil + Vector3.up * Sarkma);
        }

        static void Tasi(Rigidbody2D rb, GolgePlatform gp, ref float onceki, float y, float dt)
        {
            if (rb == null) return;
            bool sicrama = Mathf.Abs(y - onceki) > 2.5f;
            if (gp != null) gp.Hiz = sicrama ? Vector2.zero : new Vector2(0f, (y - onceki) / dt);
            onceki = y;
            var p = new Vector2(rb.position.x, y);
            if (sicrama) { rb.position = p; rb.transform.position = p; }
            else rb.MovePosition(p);
        }

        void Update()
        {
            if (!hazir) return;
            // Terazi kolu farka göre eğilir — Beam tilts with the difference
            if (Kol) Kol.localRotation = Quaternion.Euler(0f, 0f, Aci);
            Ip(SolIp, SolPlatform); Ip(SagIp, SagPlatform);
            // İp kayınca makaralar döner (ikisi aynı yöne) — Wheels turn as the rope slides (same direction)
            if (SolPlatform)
            {
                float kayma = SolPlatform.position.y + Kalinlik / 2f - TabanY;
                var d = Quaternion.Euler(0f, 0f, kayma / Mathf.Max(0.1f, MakaraYaricap) * Mathf.Rad2Deg);
                if (SolMakara) SolMakara.localRotation = d;
                if (SagMakara) SagMakara.localRotation = d;
            }

            int fark = Mathf.Clamp(Sol - Sag, -EnFazla, EnFazla);
            if (fark != oncekiFark && Aktif)
            {
                SesIsareti.Goster(fark == 0 ? "Terazi dengede" : fark > 0 ? "Terazi sola eğildi" : "Terazi sağa eğildi", new Color32(255, 160, 80, 255));
                SesYonetici.Cal(Ses.Plaka, 0.5f);
            }
            oncekiFark = fark;
        }

        /// <summary>İp makaradan platformun üstüne uzanır — Rope stretches from the pulley to the platform top</summary>
        void Ip(Transform ip, Rigidbody2D p)
        {
            if (ip == null || p == null) return;
            float alt = p.position.y + Kalinlik / 2f, boy = Mathf.Max(0.05f, IpTepeY - alt);
            var pos = ip.position; pos.y = alt + boy / 2f; ip.position = pos;
            var s = ip.localScale; s.y = boy; ip.localScale = s;
        }

        public string DurumYazisi()
        {
            int f = Sol - Sag;
            string yon = f == 0 ? "dengede" : f > 0 ? "<color=#FF8A3D>sola eğik</color>" : "<color=#6AA2FF>sağa eğik</color>";
            return $"Terazi {yon}  ·  sol kefe {Sol}  ·  sağ kefe {Sag}";
        }

        public string KafaYazisi()
        {
            float g = Gorunen;
            if (Mathf.Abs(g) < 0.05f) return "Platformlar aynı hizada";
            return g > 0 ? "Sol platform aşağıda, sağ platform yukarıda" : "Sol platform yukarıda, sağ platform aşağıda";
        }
    }
}
