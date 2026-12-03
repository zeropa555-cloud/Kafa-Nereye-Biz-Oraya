// ============================================================================
// Kafa Nereye Biz Oraya · KarAlani.cs
// Mekanik: Kar küresi (#43, Çalışma Masası 5. bölüm): BEDEN odadaki kar küresini sol tıkla sallar;
//          KAFA'nın sayfasına kar yağar, iki kar yığını birer kat büyür.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Kar küresi (#43, Çalışma Masası 5. bölüm): BEDEN odadaki kar küresini sol tıkla sallar; KAFA'nın sayfasına kar yağar, iki kar yığını birer kat büyür.
// Kar zamanla erir; sıcak masa lambasının altındaki yığın lamba yanarken çok hızlı erir. BEDEN lambayı kapatınca o yığın da yavaş erir, ama lamba bir süre sonra kendiliğinden yeniden yanar.
// KAFA yığınlardan kitap bloklarına tırmanır.
// Snow globe (#43, Desk level 5): BEDEN left-clicks the snow globe in the room to shake it; snow falls on KAFA's page and both snow piles grow by one layer.
// Snow melts over time; the pile under the hot desk lamp melts very fast while the lamp is on. When BEDEN switches the lamp off that pile melts slowly too,
// but the lamp comes back on by itself after a while. KAFA climbs from the piles onto the book blocks.

using UnityEngine;

namespace KafaNereye
{
    public class KarAlani : MonoBehaviour
    {
        public Bolum Bolum;
        [Header("Sayfa (2D)")]
        public BoxCollider2D[] Yiginlar = new BoxCollider2D[2];   // Kökü yığının tabanında; boyu kara göre değişir — root at the pile's base; height follows the snow
        public Transform[] KatmanlarA, KatmanlarB;                 // Her yığının 4 kar katmanı (alttan üste) — each pile's 4 snow layers (bottom to top)
        public GameObject Alev2D;                                  // Sayfadaki sıcak ışık (lamba konisi) — the hot light on the page (lamp cone)
        public Transform[] Taneler;                                // Yağan kar taneleri (havuz) — falling snowflakes (pool)
        public Vector2 YagisX = new Vector2(4503f, 4516f);
        public float YagisY = 10f;
        [Header("Oda (3D)")]
        public Transform Kure;                                     // Sallanan küre (kaide dahil) — the globe that shakes (with its base)
        public GameObject[] Alevler3D;                             // Yanınca görünen ampul ve ışık — bulb and light shown while on
        public Transform OcakDugme;
        [Header("Ayar")]
        public float Katman = 0.6f;
        public int EnCokKatman = 4;
        public float ErimeSuresi = 5f;          // Bir katman normalde kaç saniyede erir — seconds for one layer to melt normally
        public float SicakErime = 1.1f;         // Lamba yanarken altındaki yığında — on the pile under the lamp while it is on
        public float YenidenYanma = 14f;        // Kapatılan lamba bu kadar sonra kendiliğinden yanar — the lamp comes back on by itself after this long
        public float SallamaBekleme = 0.8f;

        float sonSallama = -10f, sondurmeZamani;
        int oncekiSayac = -1;
        float sallaGorsel = -10f;
        float[] taneHiz;
        bool ilk = true;

        public static KarAlani Bul(Bolum b) => b != null ? b.GetComponent<KarAlani>() : null;

        float A => Bolum != null && Bolum.IsSpawned ? Bolum.KarA.Value : 0f;
        float B => Bolum != null && Bolum.IsSpawned ? Bolum.KarB.Value : 0f;
        public bool OcakYaniyor => Bolum == null || !Bolum.IsSpawned || Bolum.KarOcak.Value;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void Start()
        {
            taneHiz = new float[Taneler != null ? Taneler.Length : 0];
            if (Taneler != null) foreach (var t in Taneler) if (t) t.gameObject.SetActive(false);
        }

        // ---------------- Sunucu — Server ----------------

        /// <summary>BEDEN küreyi salladı: iki yığın da bir kat büyür — BEDEN shook the globe: both piles grow by one layer</summary>
        public void Salla()
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif || Time.time - sonSallama < SallamaBekleme) return;
            sonSallama = Time.time;
            float en = Katman * EnCokKatman;
            Bolum.KarA.Value = Mathf.Min(en, Bolum.KarA.Value + Katman);
            Bolum.KarB.Value = Mathf.Min(en, Bolum.KarB.Value + Katman);
            Bolum.KarSallama.Value++;
            SesYonetici.Herkese(Ses.Tik);
        }

        /// <summary>BEDEN lambaya tıkladı: kapat ya da aç — BEDEN clicked the lamp: switch it off or on</summary>
        public void Lamba()
        {
            if (Bolum == null || !Bolum.IsServer || !Aktif) return;
            Bolum.KarOcak.Value = !Bolum.KarOcak.Value;
            if (!Bolum.KarOcak.Value) sondurmeZamani = Time.time;
            SesYonetici.Herkese(Ses.Tik);
        }

        void FixedUpdate()
        {
            if (Bolum == null || !Bolum.IsSpawned || !Bolum.IsServer || !Aktif) return;
            float dt = Time.fixedDeltaTime;
            bool yanik = Bolum.KarOcak.Value;
            float a = Mathf.Max(0f, Bolum.KarA.Value - dt * Katman / ErimeSuresi);
            float b = Mathf.Max(0f, Bolum.KarB.Value - dt * Katman / (yanik ? SicakErime : ErimeSuresi));
            if (!Mathf.Approximately(a, Bolum.KarA.Value)) Bolum.KarA.Value = a;
            if (!Mathf.Approximately(b, Bolum.KarB.Value)) Bolum.KarB.Value = b;
            if (!yanik && Time.time - sondurmeZamani > YenidenYanma)
            {
                Bolum.KarOcak.Value = true;   // Lamba kendiliğinden yeniden yanar — the lamp switches itself back on
                SesYonetici.Herkese(Ses.Ping);
            }
        }

        // ---------------- Görüntü — Visuals ----------------

        void Update()
        {
            if (Bolum == null) return;
            float dt = Time.deltaTime, t = Time.time;
            Yigin(0, A, KatmanlarA);
            Yigin(1, B, KatmanlarB);

            bool yanik = OcakYaniyor;
            if (Alev2D && Alev2D.activeSelf != yanik) Alev2D.SetActive(yanik);
            if (Alevler3D != null) foreach (var f in Alevler3D) if (f && f.activeSelf != yanik) f.SetActive(yanik);
            if (OcakDugme) OcakDugme.localRotation = Quaternion.Slerp(OcakDugme.localRotation, Quaternion.Euler(0f, 0f, yanik ? 90f : 0f), 1f - Mathf.Exp(-12f * dt));

            // Sallama: küre sallanır, sayfaya kar taneleri yağar — a shake: the globe wobbles, snowflakes fall on the page
            int sayac = Bolum.IsSpawned ? Bolum.KarSallama.Value : 0;
            if (ilk) { oncekiSayac = sayac; ilk = false; }
            if (sayac != oncekiSayac)
            {
                oncekiSayac = sayac;
                sallaGorsel = t;
                if (Taneler != null)
                    for (int i = 0; i < Taneler.Length; i++)
                    {
                        if (!Taneler[i]) continue;
                        Taneler[i].gameObject.SetActive(true);
                        Taneler[i].position = new Vector3(Random.Range(YagisX.x, YagisX.y), YagisY + Random.Range(0f, 3f), Taneler[i].position.z);
                        taneHiz[i] = Random.Range(5f, 8f);
                    }
            }
            if (Kure)
            {
                float g = t - sallaGorsel, s = g < 1f ? (1f - g) : 0f;
                Kure.localRotation = Quaternion.Euler(Mathf.Sin(g * 31f) * 9f * s, 0f, Mathf.Cos(g * 27f) * 7f * s);
            }
            if (Taneler != null)
                for (int i = 0; i < Taneler.Length; i++)
                {
                    var tn = Taneler[i];
                    if (!tn || !tn.gameObject.activeSelf) continue;
                    var p = tn.position;
                    p.y -= taneHiz[i] * dt;
                    p.x += Mathf.Sin(t * 3f + i) * 0.6f * dt;
                    tn.position = p;
                    tn.rotation = Quaternion.Euler(0f, 0f, t * 90f + i * 30f);
                    if (p.y < -1f) tn.gameObject.SetActive(false);
                }
        }

        void Yigin(int i, float h, Transform[] katmanlar)
        {
            if (Yiginlar == null || i >= Yiginlar.Length || Yiginlar[i] == null) return;
            var c = Yiginlar[i];
            bool dolu = h > 0.05f;
            if (c.enabled != dolu) c.enabled = dolu;
            if (dolu) { c.size = new Vector2(c.size.x, h); c.offset = new Vector2(0f, h / 2f); }
            if (katmanlar == null) return;
            for (int k = 0; k < katmanlar.Length; k++)
            {
                var l = katmanlar[k];
                if (!l) continue;
                float o = Mathf.Clamp01((h - k * Katman) / Katman);
                bool goster = o > 0.02f;
                if (l.gameObject.activeSelf != goster) l.gameObject.SetActive(goster);
                if (goster) l.localScale = new Vector3(1f, o, 1f);
            }
        }

        int Kat(float h) => Mathf.CeilToInt(h / Katman - 0.05f);

        string OcakAdi() => OcakYaniyor ? "<color=#FF8A3D>açık</color>" : "<color=#6AC8FF>kapalı</color>";

        public string DurumYazisi()
        {
            return "Kar: sol yığın <color=#FFD54A>" + Kat(A) + "</color>  ·  lamba altı <color=#FFD54A>" + Kat(B) + "</color>  ·  lamba " + OcakAdi()
                   + "\nküre: sol tık salla  ·  lamba: sol tık kapat";
        }

        public string KafaYazisi()
        {
            return "Kar: sol yığın <color=#FFD54A>" + Kat(A) + "</color>  ·  lamba altı <color=#FFD54A>" + Kat(B) + "</color>  ·  lamba " + OcakAdi();
        }
    }
}
