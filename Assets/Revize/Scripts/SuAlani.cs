// ============================================================================
// Kafa Nereye Biz Oraya · SuAlani.cs
// Mekanik: Banyo dünyasında KAFA'nın sayfasındaki su seviyesini, kâğıt gemileri ve eriyen mürekkep
//          duvarlarını yönetir; BEDEN musluk ve tıpayla suyu kontrol eder.
// Neden:   Oyunun ana fikri: BEDEN odada (3D) bir şey yapınca KAFA'nın sayfası (2D) değişir; iki
//          oyuncu konuşarak birlikte çözsün diye.
// ============================================================================

// Banyo dünyasında KAFA'nın sayfasındaki su seviyesini, kâğıt gemileri ve eriyen mürekkep duvarlarını yönetir; BEDEN musluk ve tıpayla suyu kontrol eder.
// Runs the Bathroom world: water level on KAFA's page, paper boats and melting ink walls; BEDEN controls water with the tap and plug.

using UnityEngine;

namespace KafaNereye
{
    public class SuAlani : MonoBehaviour
    {
        [System.Serializable]
        public class Havuz
        {
            public float XMin, XMax, TabanY;   // Havuzun yatay sınırları ve tabanı — Pool x bounds and floor
            public Transform Su;
            public Transform Yuzey;
        }

        public Bolum Bolum;
        public Havuz[] Havuzlar = new Havuz[0];
        public float Taban = -3f, Tavan = 3f;      // Suyun en alt ve en üst seviyesi — Min and max water level
        public float DolmaHizi = 0.9f;             // m/sn, musluk açıkken — m/s while tap is open
        public float BosalmaHizi = 1.4f;           // m/sn, tıpa açıkken — m/s while plug is open
        public float DogalBosalma = 0f;            // m/sn, musluk kapalıyken kendiliğinden iner — m/s natural drain when tap is closed
        public bool TipaVar;

        [Header("Kâğıt gemiler")]
        public Rigidbody2D[] Gemiler = new Rigidbody2D[0];
        public float[] GemiTaban = new float[0];   // Su yokken geminin güverte yüksekliği (üst yüzey) — Boat deck height with no water (top surface)
        public float GemiKalinlik = 0.4f;
        public float GuverteOfset = 0.25f;         // Güverte su yüzeyinin bu kadar üstünde — Deck sits this far above the water surface

        [Header("Mürekkep duvarları")]
        public GameObject[] Duvarlar = new GameObject[0];
        public float[] ErimeY = new float[0];      // Su bu seviyeye ulaşınca duvar erir — Wall melts when water reaches this level

        [Header("Oda (3D)")]
        public Transform KuvetSu;
        public float KuvetMinY = 0.15f, KuvetMaxY = 0.9f;
        public Transform MuslukKolu;
        public GameObject MuslukAkis;
        public Transform TipaTopuz;
        public Vector3 TipaAcikOfset = new Vector3(0f, 0.45f, 0f);   // Tıpa çekilince gittiği yer (yerel) — where the plug goes when pulled (local)
        public Transform TipaZincir;                                 // Kenardan tıpaya uzanan zincir (silindir) — chain from the rim to the plug (a cylinder)
        public Vector3 TipaZincirUcu;                                // Zincirin kenardaki ucu (dünya) — the chain's end on the rim (world)
        public Transform[] Yuzenler = new Transform[0];   // Küvette yüzen ördek ve tekneler: su seviyesiyle iner kalkar — ducks and boats afloat in the tub: they ride the water level
        float[] yuzenOfset;                               // Her yüzenin küvet tabanındaki yüksekliği (en alt) — each floater's resting height on the tub floor (lowest)

        public float Gorunen { get; private set; }  // Ekranda gösterilen yumuşatılmış seviye — Smoothed level shown on screen
        public bool MuslukAcik => Bolum != null && Bolum.IsSpawned && (Bolum.SuMusluk.Value & 1) != 0;
        public bool TipaAcik => Bolum != null && Bolum.IsSpawned && (Bolum.SuMusluk.Value & 2) != 0;
        /// <summary>0..1: su ne kadar dolu (arayüz çubuğu) — 0..1 fill ratio (UI bar)</summary>
        public float Oran => Mathf.InverseLerp(Taban, Tavan, Gorunen);

        float[] gemiYerel;
        GolgePlatform[] gemiGp;
        bool[] eridi;
        Vector3[] duvarOlcek, duvarKonum;
        float[] erimeZamani;
        Vector3 tipaAsil;
        float sonBogulmaBildirimi = -10f;
        bool hazir;
        AudioSource akisKaynak, giderKaynak; // Akan su ve gider döngüleri — Running water and drain loops

        public static SuAlani Bul(Bolum b) => b != null ? b.GetComponent<SuAlani>() : null;

        void Start()
        {
            Gorunen = Bolum != null ? Bolum.SuBaslangic : Taban;
            int n = Gemiler.Length;
            gemiYerel = new float[n]; gemiGp = new GolgePlatform[n];
            for (int i = 0; i < n; i++)
            {
                if (Gemiler[i] == null) continue;
                gemiGp[i] = Gemiler[i].GetComponent<GolgePlatform>();
                gemiYerel[i] = GemiMerkezi(i, Gorunen);
                var p = new Vector2(Gemiler[i].position.x, gemiYerel[i]);
                Gemiler[i].position = p; Gemiler[i].transform.position = p;
            }
            int d = Duvarlar.Length;
            eridi = new bool[d]; duvarOlcek = new Vector3[d]; duvarKonum = new Vector3[d]; erimeZamani = new float[d];
            for (int i = 0; i < d; i++)
            {
                if (Duvarlar[i] == null) continue;
                duvarOlcek[i] = Duvarlar[i].transform.localScale;
                duvarKonum[i] = Duvarlar[i].transform.position;
            }
            if (TipaTopuz) tipaAsil = TipaTopuz.localPosition;
            yuzenOfset = new float[Yuzenler.Length];
            for (int i = 0; i < Yuzenler.Length; i++)
                if (Yuzenler[i] != null) yuzenOfset[i] = Yuzenler[i].position.y;   // Kurulduğu yer: tabana oturmuş hâli — where it was built: sitting on the floor
            akisKaynak = DonguKaynak(SuSesi.Akis);
            giderKaynak = DonguKaynak(SuSesi.Gider);
            if (Bolum != null)
                Bolum.SuMusluk.OnValueChanged += (eski, yeni) => DurumDegisti(eski, yeni);
            hazir = true;
            Gorselleri(0f);
        }

        AudioSource DonguKaynak(AudioClip k)
        {
            var a = gameObject.AddComponent<AudioSource>();
            a.clip = k; a.loop = true; a.playOnAwake = false; a.volume = 0f;
            return a;
        }

        /// <summary>Döngü sesini hedefe yumuşakça aç/kıs — Fade a loop toward its target volume</summary>
        static void Yumusat(AudioSource a, float hedef, float perde, float dt)
        {
            if (a == null) return;
            float h = hedef * (SesYonetici.I != null ? SesYonetici.I.EfektSesi : 0.8f);
            a.volume = Mathf.MoveTowards(a.volume, h, dt * 1.2f);
            a.pitch = Mathf.Lerp(a.pitch, perde, dt * 3f);
            if (a.volume > 0.001f && !a.isPlaying) { a.time = Random.Range(0f, a.clip.length * 0.9f); a.Play(); }
            else if (a.volume <= 0.001f && a.isPlaying) a.Stop();
        }

        float GemiMerkezi(int i, float su)
        {
            float taban = i < GemiTaban.Length ? GemiTaban[i] : Taban;
            float ust = Mathf.Max(taban, su + GuverteOfset);
            return ust - GemiKalinlik / 2f;
        }

        bool Aktif => Bolum != null && Bolum.IsSpawned && Bolum.BuBolumde && OyunDurumu.I != null
                      && OyunDurumu.I.OyunAktif && !OyunDurumu.I.AraSahnede;

        // Sunucu — Server
        /// <summary>BEDEN musluğa ya da tıpaya tıkladı (sunucu); true: artık açık — BEDEN clicked tap or plug (server); true = now open</summary>
        public bool Tikla(bool tipa)
        {
            if (Bolum == null || !Bolum.IsServer) { Debug.LogWarning("[Tık] Musluk: bölüm yok ya da sunucu değil"); return false; }
            byte bit = (byte)(tipa ? 2 : 1);
            if (tipa && !TipaVar) return false;
            byte d = (byte)(Bolum.SuMusluk.Value ^ bit);
            Bolum.SuMusluk.Value = d;
            return (d & bit) != 0;
        }

        void FixedUpdate()
        {
            if (!hazir || Bolum == null) return;
            float dt = Time.fixedDeltaTime;

            if (Sunucu.Mi && Bolum.IsSpawned && Aktif)
            {
                float s = Bolum.Su.Value;
                byte m = Bolum.SuMusluk.Value;
                bool ac = (m & 1) != 0, tp = TipaVar && (m & 2) != 0;
                float v = (ac ? DolmaHizi : -DogalBosalma) - (tp ? BosalmaHizi : 0f);
                float yeni = Mathf.Clamp(s + v * dt, Taban, Tavan);
                if (!Mathf.Approximately(yeni, s)) Bolum.Su.Value = yeni;
                s = yeni;

                int er = Bolum.SuEriyen.Value;
                for (int i = 0; i < Duvarlar.Length && i < 31; i++)
                    if ((er & (1 << i)) == 0 && i < ErimeY.Length && s >= ErimeY[i]) er |= 1 << i;
                if (er != Bolum.SuEriyen.Value) Bolum.SuEriyen.Value = er;

                var gk = GovdeKontrol.I;
                if (gk != null && gk.Rb2 != null && SuAltinda(gk.Rb2.position, s)) gk.KafaTehlikeyeDegdi();
            }

            // Gösterilen seviye ağdaki değere yumuşakça yaklaşır (sunucuda tam değer) — Displayed level eases to network value (exact on server)
            float hedef = Bolum.IsSpawned ? Bolum.Su.Value : Bolum.SuBaslangic;
            if (Sunucu.Mi || Mathf.Abs(hedef - Gorunen) > 2.5f) Gorunen = hedef;
            else Gorunen = Mathf.MoveTowards(Gorunen, hedef, Mathf.Max(DolmaHizi, BosalmaHizi) * 1.6f * dt);

            // Gemiler suyla iner-kalkar, üstündeki KAFA'yı taşır (GolgePlatform.Hiz) — Boats ride the water and carry KAFA (GolgePlatform.Hiz)
            for (int i = 0; i < Gemiler.Length; i++)
            {
                var rb = Gemiler[i];
                if (rb == null) continue;
                float y = GemiMerkezi(i, Gorunen);
                bool sicrama = Mathf.Abs(y - gemiYerel[i]) > 2.5f; // Büyük sıçrama = bölüm baştan alındı — Big jump = level was restarted
                float hiz = (y - gemiYerel[i]) / dt;
                gemiYerel[i] = y;
                var kh = new Vector2(rb.position.x, y);
                if (gemiGp[i] != null) gemiGp[i].Hiz = sicrama ? Vector2.zero : new Vector2(0f, hiz);
                if (sicrama) { rb.position = kh; rb.transform.position = kh; }
                else rb.MovePosition(kh);
            }
        }

        /// <summary>KAFA'nın merkezi suyun altında mı? — Is KAFA's center under the water?</summary>
        public bool SuAltinda(Vector2 p, float su)
        {
            foreach (var h in Havuzlar)
            {
                if (h == null) continue;
                if (p.x < h.XMin || p.x > h.XMax) continue;
                if (su > h.TabanY + 0.3f && p.y < su - 0.2f) return true;
            }
            return false;
        }

        // Görüntü (herkes) — Visuals (all clients)
        void Update()
        {
            if (!hazir || Bolum == null) return;
            Gorselleri(Time.deltaTime);

            // Musluk açıkken su akar, tıpa açıkken (su varsa) gider fokurdar; küvet doldukça akış sesi incelir — Running water / drain gurgle; pitch rises as the tub fills
            bool sesVar = Aktif && !Intro.Aktif;
            Yumusat(akisKaynak, sesVar && MuslukAcik ? 0.3f : 0f, 0.95f + Oran * 0.2f, Time.deltaTime);
            Yumusat(giderKaynak, sesVar && TipaAcik && Gorunen > Taban + 0.05f ? 0.35f : 0f, 1f, Time.deltaTime);

            // KAFA suya düştü bilgisi: her bilgisayar kendi ekranında — KAFA-fell-in notice, shown locally on each PC
            var gk = GovdeKontrol.I;
            if (Aktif && gk != null && gk.Rb2 != null && Time.time - sonBogulmaBildirimi > 3f && SuAltinda(gk.Rb2.position, Gorunen))
            {
                sonBogulmaBildirimi = Time.time;
                if (Arayuz.I != null)
                    Arayuz.I.Bildir(Rol.Kafa, "Suya düştün! Mürekkebin aktı.", Rol.Beden, "KAFA suya düştü! Suyu indirin.");
            }
        }

        void Gorselleri(float dt)
        {
            float s = Gorunen;
            foreach (var h in Havuzlar)
            {
                if (h == null || h.Su == null) continue;
                float y = s - h.TabanY;
                bool dolu = y > 0.03f;
                if (h.Su.gameObject.activeSelf != dolu) h.Su.gameObject.SetActive(dolu);
                if (h.Yuzey && h.Yuzey.gameObject.activeSelf != dolu) h.Yuzey.gameObject.SetActive(dolu);
                if (!dolu) continue;
                var p = h.Su.position; p.y = h.TabanY + y / 2f; h.Su.position = p;
                var o = h.Su.localScale; o.y = y; h.Su.localScale = o;
                if (h.Yuzey)
                {
                    var yp = h.Yuzey.position; yp.y = s + Mathf.Sin(Time.time * 2.2f) * 0.04f; h.Yuzey.position = yp;
                }
            }

            // Eriyen duvar: çarpışma kapanır, görüntü aşağı akarak kaybolur — Melted wall: collision off, visual drips away
            int er = Bolum.IsSpawned ? Bolum.SuEriyen.Value : 0;
            for (int i = 0; i < Duvarlar.Length; i++)
            {
                var dv = Duvarlar[i];
                if (dv == null) continue;
                bool e = (er & (1 << i)) != 0;
                if (e != eridi[i])
                {
                    eridi[i] = e;
                    erimeZamani[i] = Time.time;
                    foreach (var c in dv.GetComponents<Collider2D>()) c.enabled = !e;
                    if (e) SesYonetici.Cal(Ses.KapiAcildi, 0.6f);
                    if (!e) { dv.transform.localScale = duvarOlcek[i]; dv.transform.position = duvarKonum[i]; dv.SetActive(true); }
                }
                if (!e || !dv.activeSelf) continue;
                float t = Mathf.Clamp01((Time.time - erimeZamani[i]) / 1.2f);
                float kalan = 1f - t * t;
                var olc = duvarOlcek[i]; olc.y *= Mathf.Max(0.01f, kalan); olc.x *= 1f + t * 0.6f;
                dv.transform.localScale = olc;
                float alt = duvarKonum[i].y - duvarOlcek[i].y / 2f;
                dv.transform.position = new Vector3(duvarKonum[i].x, alt + olc.y / 2f, duvarKonum[i].z);
                if (t >= 1f) dv.SetActive(false);
            }

            if (KuvetSu)
            {
                var p = KuvetSu.localPosition;
                p.y = Mathf.Lerp(KuvetMinY, KuvetMaxY, Oran);
                KuvetSu.localPosition = p;
                // Yüzenler suyun üstünde hafifçe sallanır — floaters bob gently on the surface
                for (int i = 0; yuzenOfset != null && i < Yuzenler.Length && i < yuzenOfset.Length; i++)
                {
                    var y = Yuzenler[i];
                    if (y == null) continue;
                    var yp = y.position;
                    // Su yüzeyi (suyun üstü) yüzenin oturduğu yerden yüksekse yüzer, değilse tabanda durur — floats once the surface is above its resting height, else sits on the floor
                    float yuzey = KuvetSu.position.y + KuvetSu.lossyScale.y / 2f;
                    yp.y = yuzey > yuzenOfset[i] ? yuzey + Mathf.Sin(Time.time * 1.6f + i * 1.7f) * 0.025f : yuzenOfset[i];
                    y.position = yp;
                }
            }
            bool acik = MuslukAcik, tipa = TipaAcik;
            if (MuslukKolu)
                MuslukKolu.localRotation = Quaternion.Slerp(MuslukKolu.localRotation, Quaternion.Euler(0f, acik ? 90f : 0f, 0f), 1f - Mathf.Exp(-12f * Mathf.Max(dt, 0.001f)));
            if (MuslukAkis && MuslukAkis.activeSelf != acik) MuslukAkis.SetActive(acik);
            if (TipaTopuz)
            {
                // Tıpa yumuşakça gidere oturur ya da kenara çekilir — the plug eases into the drain or is pulled up onto the rim
                Vector3 hedef = tipaAsil + (tipa ? TipaAcikOfset : Vector3.zero);
                TipaTopuz.localPosition = Vector3.Lerp(TipaTopuz.localPosition, hedef, 1f - Mathf.Exp(-6f * Mathf.Max(dt, 0.001f)));
                if (TipaZincir)
                {
                    Vector3 u1 = TipaZincirUcu, u2 = TipaTopuz.position + Vector3.up * 0.2f, f = u2 - u1;
                    TipaZincir.position = (u1 + u2) / 2f;
                    if (f.sqrMagnitude > 1e-4f) TipaZincir.rotation = Quaternion.FromToRotation(Vector3.up, f);
                    var sc = TipaZincir.localScale; sc.y = f.magnitude / 2f; TipaZincir.localScale = sc;
                }
            }
        }

        void DurumDegisti(byte eski, byte yeni)
        {
            if (!Aktif) return;
            bool m0 = (eski & 1) != 0, m1 = (yeni & 1) != 0, t0 = (eski & 2) != 0, t1 = (yeni & 2) != 0;
            // Vana gıcırtısı (kapatırken daha pes), tıpa "plop"u — Valve squeak (lower when closing), plug plop
            if (m1 != m0) SuSesi.Cal(SuSesi.Vana, 0.5f, m1 ? 1f : 0.85f);
            if (t1 != t0) SuSesi.Cal(SuSesi.Plop, 0.7f, t1 ? 1f : 1.25f);
            if (Arayuz.I == null) return;
            if (m1 && !m0 && TipaVar && t1)
                // Tıpa açıkken gider musluktan hızlı boşaltır: su yükselmez — With the plug open the drain beats the tap: water won't rise
                Arayuz.I.Bildir(Rol.Kafa, "Musluk açık ama tıpa da açık: su yükselmiyor!", Rol.Beden, "Tıpa açık: su yükselmez. Önce tıpayı tak.");
            else if (m1 && !m0) Arayuz.I.Bildir(Rol.Kafa, "BEDEN musluğu açtı: su yükseliyor!", Rol.Beden, "Musluk açık: sayfada su yükseliyor.");
            else if (!m1 && m0) Arayuz.I.Bildir(Rol.Kafa, "Musluk kapandı.", Rol.Beden, "Musluk kapalı.");
            else if (t1 && !t0) Arayuz.I.Bildir(Rol.Kafa, "BEDEN tıpayı çekti: su iniyor!", Rol.Beden, "Tıpa açık: su boşalıyor.");
            else if (!t1 && t0) Arayuz.I.Bildir(Rol.Kafa, "Tıpa takıldı.", Rol.Beden, "Tıpa kapalı.");
        }

        public string DurumYazisi()
        {
            string m = MuslukAcik ? "<color=#6AC8FF>Musluk AÇIK</color>" : "Musluk kapalı";
            if (!TipaVar) return m;
            if (MuslukAcik && TipaAcik && DolmaHizi <= BosalmaHizi) return m + "  ·  <color=#FF8A3D>Tıpa AÇIK: su yükselmez</color>"; // Neden yükselmediği görünsün — Show why it isn't rising
            return m + "  ·  " + (TipaAcik ? "<color=#FFD54A>Tıpa AÇIK</color>" : "Tıpa kapalı");
        }
    }
}
