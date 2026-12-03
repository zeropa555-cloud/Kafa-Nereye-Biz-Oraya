// ============================================================================
// Kafa Nereye Biz Oraya · MutfakAlani.cs
// Mekanik: Mutfak bölümleri (#31): BEDEN odadaki ocağı yakınca sayfada buhar yükselir ve KAFA'yı
//          taşır; buzdolabını açınca sayfadaki su birikintileri donar ve üstünde yürünür.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Mutfak bölümleri (#31): BEDEN odadaki ocağı yakınca sayfada buhar yükselir ve KAFA'yı taşır; buzdolabını açınca sayfadaki su birikintileri donar ve üstünde yürünür.
// Kitchen levels (#31): when BEDEN lights the stove, steam rises on the page and lifts KAFA; opening the fridge freezes the page's puddles so they can be walked on.

using System.Collections.Generic;
using UnityEngine;

namespace KafaNereye
{
    public class MutfakAlani : MonoBehaviour
    {
        // Bolum.Mutfak bitleri — Bolum.Mutfak bits
        public const byte OcakBit = 1, DolapBit = 2, BuzBit = 4, BuharBit = 8;

        [System.Serializable]
        public class Buhar
        {
            public float X, Gen = 2.6f, YMin, YMax;  // Sütunun yeri ve yüksekliği — Column position and height
            public Transform Gorsel;                 // Buhar bulutları (çocuklar yukarı süzülür) — Steam puffs (children drift up)
        }

        [System.Serializable]
        public class Birikinti
        {
            public float XMin, XMax, Y;              // Y = su yüzeyi — Y = water surface
            public GameObject Su, Buz;               // Su görüntüsü, buz görüntüsü + çarpıştırıcısı — Water visual, ice visual + collider
        }

        public Bolum Bolum;
        public Buhar[] Buharlar = new Buhar[0];
        public Birikinti[] Birikintiler = new Birikinti[0];
        public float BuharHizi = 7f;          // KAFA'yı yukarı iten hız (zıplama 10) — Upward speed (jump is 10)
        public float IsinmaSuresi = 0.8f;     // Ocak yanınca buharın gelmesi — Delay before steam appears
        public float DolapSuresi = 7f;        // Buzdolabı bu kadar sonra kendiliğinden kapanır — Fridge closes by itself after this
        public float ErimeSuresi = 1.5f;      // Kapanınca buz bu kadar sonra erir — Ice melts this long after closing

        [Header("Oda (3D)")]
        public GameObject[] Alevler = new GameObject[0];
        public Transform OcakDugme;
        public Transform DolapKapi;
        public Light DolapIsik;

        static readonly List<MutfakAlani> hepsi = new List<MutfakAlani>();
        double ocakAcildi = -1, dolapAcildi = -1, dolapKapandi = -100;
        byte oncekiDurum;
        float kapiAci;
        bool hazir;
        AudioSource buharSes;

        public static MutfakAlani Bul(Bolum b) => b != null ? b.GetComponent<MutfakAlani>() : null;

        byte Durum => Bolum != null && Bolum.IsSpawned ? Bolum.Mutfak.Value : (byte)0;
        public bool OcakAcik => (Durum & OcakBit) != 0;
        public bool DolapAcik => (Durum & DolapBit) != 0;
        public bool Donmus => (Durum & BuzBit) != 0;
        public bool BuharVar => (Durum & BuharBit) != 0;
        public bool DolapVar => DolapKapi != null;
        public bool OcakVar => OcakDugme != null;
        /// <summary>Buzdolabının kendiliğinden kapanmasına kalan süre (sunucuda doğru, istemcide tahmin) — Seconds until the fridge closes itself</summary>
        public float DolapKalan => DolapAcik && dolapAcildi >= 0 ? Mathf.Max(0f, DolapSuresi - (float)(Zaman - dolapAcildi)) : 0f;

        static double Zaman => Time.timeAsDouble;
        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        void OnEnable() { if (!hepsi.Contains(this)) hepsi.Add(this); }
        void OnDisable() { hepsi.Remove(this); }

        void Start()
        {
            buharSes = gameObject.AddComponent<AudioSource>();
            buharSes.clip = SuSesi.Gider; buharSes.loop = true; buharSes.playOnAwake = false; buharSes.volume = 0f; buharSes.pitch = 1.6f;
            hazir = true;
            Gorseller(0f, true);
        }

        /// <summary>BEDEN ocağa ya da buzdolabına tıkladı (sunucu) — BEDEN clicked the stove or fridge (server)</summary>
        public void Tikla(MutfakAleti.Tur tur)
        {
            if (Bolum == null || !Bolum.IsServer) return;
            byte d = Bolum.Mutfak.Value;
            if (tur == MutfakAleti.Tur.Ocak)
            {
                d ^= OcakBit;
                ocakAcildi = (d & OcakBit) != 0 ? Zaman : -1;
                if ((d & OcakBit) == 0) d &= unchecked((byte)~BuharBit);
            }
            else
            {
                d ^= DolapBit;
                if ((d & DolapBit) != 0) { dolapAcildi = Zaman; d |= BuzBit; }
                else dolapKapandi = Zaman;
            }
            Bolum.Mutfak.Value = d;
        }

        void FixedUpdate()
        {
            if (!hazir || Bolum == null || !Sunucu.Mi || !Bolum.IsSpawned) return;
            byte d = Bolum.Mutfak.Value;
            if (d == 0) { ocakAcildi = -1; dolapAcildi = -1; dolapKapandi = -100; } // Bölüm baştan alındı — Level restarted
            if (!Aktif) return;
            byte y = d;
            // Ocak ısınınca buhar gelir — Steam comes once the stove heats up
            if ((y & OcakBit) != 0 && ocakAcildi < 0) ocakAcildi = Zaman;
            if ((y & OcakBit) != 0 && Zaman - ocakAcildi >= IsinmaSuresi) y |= BuharBit;
            // Buzdolabı kendiliğinden kapanır, buz biraz sonra erir — Fridge closes itself; ice melts a bit later
            if ((y & DolapBit) != 0)
            {
                if (dolapAcildi < 0) dolapAcildi = Zaman;
                if (Zaman - dolapAcildi >= DolapSuresi) { y &= unchecked((byte)~DolapBit); dolapKapandi = Zaman; }
            }
            if ((y & DolapBit) != 0) y |= BuzBit;
            else if ((y & BuzBit) != 0 && Zaman - dolapKapandi >= ErimeSuresi) y &= unchecked((byte)~BuzBit);
            if (y != d) Bolum.Mutfak.Value = y;

            // Erimiş birikintiye düşen KAFA'nın mürekkebi akar — KAFA falling into a melted puddle loses its ink
            var gk = GovdeKontrol.I;
            if ((y & BuzBit) == 0 && gk != null && gk.Rb2 != null && SuIcinde(gk.Rb2.position)) gk.KafaTehlikeyeDegdi();
        }

        bool SuIcinde(Vector2 p)
        {
            foreach (var b in Birikintiler)
                if (b != null && p.x > b.XMin + 0.2f && p.x < b.XMax - 0.2f && p.y < b.Y + 0.2f) return true;
            return false;
        }

        /// <summary>KAFA buhar sütunundaysa yukarı hız (yoksa 0); tepeye yaklaştıkça azalır, KAFA orada süzülür — Upward speed if KAFA is in steam; eases near the top so KAFA hovers</summary>
        public static float BuharItisi(Vector2 p)
        {
            float en = 0f;
            foreach (var m in hepsi)
            {
                if (m == null || !m.BuharVar || !m.Aktif) continue;
                foreach (var b in m.Buharlar)
                {
                    if (b == null || Mathf.Abs(p.x - b.X) > b.Gen / 2f || p.y < b.YMin - 0.5f || p.y > b.YMax) continue;
                    float k = Mathf.Clamp01((b.YMax - p.y) / 1.5f);
                    en = Mathf.Max(en, m.BuharHizi * k);
                }
            }
            return en;
        }

        void Update()
        {
            if (!hazir || Bolum == null) return;
            Gorseller(Time.deltaTime, false);

            // Durum değişimi: ses, işaret ve bildirim — State change: sound, cue and notice
            byte d = Durum;
            if (d != oncekiDurum && Aktif)
            {
                bool ocakYandi = (d & OcakBit) != 0 && (oncekiDurum & OcakBit) == 0;
                bool dolapKapandiSimdi = (d & DolapBit) == 0 && (oncekiDurum & DolapBit) != 0;
                bool buzEridi = (d & BuzBit) == 0 && (oncekiDurum & BuzBit) != 0;
                bool dondu = (d & BuzBit) != 0 && (oncekiDurum & BuzBit) == 0;
                // Buzdolabı her açılışta duyulsun (buz henüz erimemişse "Su dondu" çalmıyordu, açılış sessiz kalıyordu)
                // The fridge is heard every time it opens (if the ice hadn't melted yet, "water froze" didn't play and the opening was silent)
                bool dolapAcildiSimdi = (d & DolapBit) != 0 && (oncekiDurum & DolapBit) == 0;
                if (ocakYandi) SesIsareti.Goster("Ocak yandı", new Color32(255, 138, 61, 255));
                if (dondu) { SesYonetici.Cal(Ses.CamKirildi, 0.35f); SesIsareti.Goster("Su dondu", new Color32(150, 220, 255, 255)); }
                if (dolapAcildiSimdi)
                {
                    SesYonetici.Cal(Ses.KapiAcildi, 1.1f);
                    if (!dondu) SesIsareti.Goster("Buzdolabı açıldı", new Color32(150, 220, 255, 255));
                }
                if (dolapKapandiSimdi) SesIsareti.Goster("Buzdolabı kapandı", new Color32(150, 220, 255, 255));
                if (buzEridi)
                {
                    SesIsareti.Goster("Buz eridi", new Color32(96, 176, 240, 255));
                    if (Arayuz.I != null) Arayuz.I.Bildir(Rol.Kafa, "Buz eridi! Suya basma.", Rol.Beden, "Buz eridi: buzdolabını yeniden aç!");
                }
            }
            oncekiDurum = d;

            // Buhar fısıltısı — Steam hiss
            float hedef = Aktif && !Intro.Aktif && BuharVar ? 0.22f * (SesYonetici.I != null ? SesYonetici.I.EfektSesi : 0.8f) : 0f;
            buharSes.volume = Mathf.MoveTowards(buharSes.volume, hedef, Time.deltaTime);
            if (buharSes.volume > 0.001f && !buharSes.isPlaying) buharSes.Play();
            else if (buharSes.volume <= 0.001f && buharSes.isPlaying) buharSes.Stop();
        }

        void Gorseller(float dt, bool ilk)
        {
            bool buhar = BuharVar, buz = Donmus, ocak = OcakAcik, dolap = DolapAcik;
            foreach (var b in Buharlar)
            {
                if (b == null || b.Gorsel == null) continue;
                if (b.Gorsel.gameObject.activeSelf != buhar) b.Gorsel.gameObject.SetActive(buhar);
                if (!buhar) continue;
                // Bulutlar aşağıdan yukarı süzülür, tepede yeniden başlar — Puffs drift up and loop at the top
                float yuk = b.YMax - b.YMin;
                for (int i = 0; i < b.Gorsel.childCount; i++)
                {
                    var c = b.Gorsel.GetChild(i);
                    float t = Mathf.Repeat(Time.time * 0.35f + i / (float)b.Gorsel.childCount, 1f);
                    c.position = new Vector3(b.X + Mathf.Sin(Time.time * 1.7f + i * 2.1f) * b.Gen * 0.18f, b.YMin + t * yuk, c.position.z);
                    float s = Mathf.Lerp(0.8f, 1.8f, t) * Mathf.Min(1f, (1f - t) * 4f);
                    c.localScale = new Vector3(s, s, 1f);
                }
            }
            foreach (var b in Birikintiler)
            {
                if (b == null) continue;
                if (b.Su && b.Su.activeSelf == buz) b.Su.SetActive(!buz);
                if (b.Buz && b.Buz.activeSelf != buz) b.Buz.SetActive(buz);
                // Buzdolabı kapanınca buz erimeden önce yanıp söner — After the fridge closes, the ice blinks before it melts
                bool yanip = buz && !dolap;
                if (b.Buz) { var r = b.Buz.GetComponent<Renderer>(); if (r) r.enabled = !yanip || Mathf.Repeat(Time.time * 6f, 1f) > 0.3f; }
            }
            foreach (var a in Alevler)
                if (a && a.activeSelf != ocak) a.SetActive(ocak);
            foreach (var a in Alevler)
                if (a && ocak) a.transform.localScale = new Vector3(a.transform.localScale.x, 0.25f + Mathf.PerlinNoise(Time.time * 4f, a.transform.position.x) * 0.15f, a.transform.localScale.z);
            if (OcakDugme) OcakDugme.localRotation = Quaternion.Slerp(OcakDugme.localRotation, Quaternion.Euler(0f, 0f, ocak ? -90f : 0f), ilk ? 1f : dt * 10f);
            if (DolapKapi)
            {
                kapiAci = ilk ? (dolap ? 100f : 0f) : Mathf.MoveTowards(kapiAci, dolap ? 100f : 0f, dt * 260f);
                // Kapı odaya doğru açılır: menteşe sol önde, kapı +x'e uzanır; Unity'de +y dönüşü kapıyı -z'ye (odaya) çevirir
                // The door opens toward the room: hinge at front left, the door reaches +x; a +y turn in Unity swings it to -z (into the room)
                DolapKapi.localRotation = Quaternion.Euler(0f, kapiAci, 0f);
            }
            if (DolapIsik) DolapIsik.enabled = dolap;
        }

        /// <summary>BEDEN'in arayüz satırı; kısa tutulur ki sağ üst kutudan taşmasın — BEDEN's HUD line; kept short so it fits the top-right box</summary>
        public string DurumYazisi()
        {
            var p = new List<string>();
            if (OcakVar) p.Add(OcakAcik ? (BuharVar ? "<color=#FF8A3D>Ocak AÇIK</color>" : "<color=#FF8A3D>Ocak ısınıyor…</color>") : "Ocak kapalı");
            if (DolapVar) p.Add(DolapAcik ? $"<color=#96DCFF>Buzdolabı AÇIK · {Mathf.CeilToInt(DolapKalan)} sn</color>" : "Buzdolabı kapalı");
            return string.Join("  ·  ", p);
        }

        /// <summary>KAFA'nın arayüz satırı — KAFA's HUD line</summary>
        public string KafaYazisi()
        {
            var p = new List<string>();
            if (Buharlar.Length > 0) p.Add(BuharVar ? "<color=#FFFFFF>BUHAR VAR: yüksel!</color>" : "Buhar yok");
            if (Birikintiler.Length > 0) p.Add(Donmus ? (DolapAcik ? "<color=#96DCFF>Su DONMUŞ</color>" : "<color=#FFD54A>Buz eriyor!</color>") : "Su: basma!");
            return string.Join("  ·  ", p);
        }
    }
}
