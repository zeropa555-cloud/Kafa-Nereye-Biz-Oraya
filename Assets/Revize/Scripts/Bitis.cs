// ============================================================================
// Kafa Nereye Biz Oraya · Bitis.cs
// Mekanik: Bütün bölümler bitince toplam yıldıza göre üç sondan birini oynatan bitiş sinematiğini
//          kurar ve oynatır.
// Neden:   Oyuncuların performansına göre farklı son göstermek tekrar oynamayı ödüllendiriyor.
// ============================================================================

// Bütün bölümler bitince toplam yıldıza göre üç sondan birini oynatan bitiş sinematiğini kurar ve oynatır.
// Builds and plays the ending cinematic, choosing one of three endings by the total star count.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace KafaNereye
{
    /// <summary>Üç son (14 bölüm, 42 yıldız): 0–20 Buluşma, 21–34 Birleşme, 35–42 Altın son; sunucu saatiyle iki ekranda aynı anda başlar — Three endings; synced start</summary>
    public class Bitis : MonoBehaviour
    {
        public static bool Aktif { get; private set; }
        /// <summary>Sinematiğin başından beri geçen süre (bitiş şarkısı buna göre senkron) — Time since cinematic start (ending song syncs to it)</summary>
        public static float Gecen { get; private set; }

        /// <summary>Jenerik satırları (ekip adları buraya) — Credits lines (add team names here)</summary>
        public static readonly string[] Jenerik =
        {
            "KAFA NEREYE BİZ ORAYA",
            "Fikir ve hikâye  ·  Muhammed Aliyev",
            "Kodlama  ·  Alparslan Akam",
            "Tasarım  ·  Eren Temiz",
            "Ses tasarımı  ·  Ali Özer",
            "VARKHUN  ·  Beykent Üniversitesi  ·  Dijital Oyun Tasarımı",
            "Oynadığınız için teşekkürler!",
        };

        // Eşikler bölüm sayısıyla ölçeklenir (10 bölümde 15/25; 14 bölümde 21/35) — Thresholds scale with level count
        public static int EnCok => Mathf.Max(1, Bolum.Sayi) * 3;
        public static int BirlesmeEsigi => Mathf.CeilToInt(EnCok * 0.5f);
        public static int AltinEsigi => Mathf.CeilToInt(EnCok * 25f / 30f);

        public static int Kademe(int yildiz) => yildiz >= AltinEsigi ? 2 : yildiz >= BirlesmeEsigi ? 1 : 0;
        public static string KademeAdi(int k) => k == 2 ? "ALTIN SON" : k == 1 ? "BİRLEŞME" : "BULUŞMA";
        static float Sure(int k) => k == 2 ? 28.5f : k == 1 ? 23.5f : 20.5f;

        // ---------------- Blender bitiş filmi — the Blender ending film ----------------
        // Resources/Bitis/Bitis_<Bulusma|Birlesme|Altin>.mp4: 30 sn ortak + 10 sn kapanış (sessiz; müzik SesYonetici'den, anlatıcı Hikaye.Son'dan).
        // 30 s shared + 10 s closing (silent; music from SesYonetici, narrator from Hikaye.Son). Film yoksa eski oyun içi sahne oynar — without a film the old in-game scene plays.
        public const float FilmSure = 40f, JenerikSure = 7f;
        static string FilmAdi(int k) => k == 2 ? "Bitis_Altin" : k == 1 ? "Bitis_Birlesme" : "Bitis_Bulusma";
        VideoPlayer film;
        RenderTexture filmDoku;
        RawImage filmResim;
        bool filmli;
        float SureSimdi => filmli ? FilmSure + JenerikSure : Sure(kademe);

        static readonly Vector3 O = new Vector3(900f, -1f, 82f); // Sahnenin ortası (masanın üstü) — Scene center (on top of the desk)

        Font baslikFont, metinFont;
        GameObject tuval, sahne;
        RectTransform ustBant, altBant;
        Text baslik, yazi, gec, jenerik;
        Image karartma;
        double baslangic = -1;
        bool atlandi, birlesti, altinOldu;
        int kademe, yildiz;
        float sonSes = -1f;

        class Oyuncu
        {
            public Transform Tasiyici;   // Ayaklar burada; yön ve basıklık buna uygulanır — Feet pivot; rotation and squash apply here
            public GameObject Model;
            public Vector3 IlkYuz;       // Taşıyıcı dönmemişken yüzün baktığı yön — Facing direction when the carrier is unrotated
            public Renderer[] Rendererlar;
        }
        Oyuncu kafa, beden;

        struct Parcacik { public Transform T; public Vector3 Hiz; public Vector3 Donus; public float Omur; }
        readonly List<Parcacik> parcaciklar = new List<Parcacik>();

        public void Kur(Font baslikF, Font metinF)
        {
            baslikFont = baslikF;
            metinFont = metinF;
            filmDoku = new RenderTexture(1920, 1080, 0) { name = "BitisFilmi" };
            film = gameObject.AddComponent<VideoPlayer>();
            film.playOnAwake = false;
            film.isLooping = false;
            film.renderMode = VideoRenderMode.RenderTexture;
            film.targetTexture = filmDoku;
            film.audioOutputMode = VideoAudioOutputMode.None;   // Film sessiz: bitiş şarkısı ve anlatıcı ayrı çalar — silent film: the song and narrator play separately
            film.skipOnDrop = true;
            TuvalKur();
        }

        void Update()
        {
            var od = OyunDurumu.I;
            bool sonda = od != null && od.IsSpawned && od.Faz == Asama.OyunSonu && od.BitisBaslangic.Value > 0;
            if (!sonda || Intro.Aktif)
            {
                if (Aktif) Bitir();
                atlandi = false;
                baslangic = -1;
                return;
            }
            if (atlandi) return;

            if (baslangic != od.BitisBaslangic.Value)
            {
                baslangic = od.BitisBaslangic.Value;
                Basla(od);
            }

            float t = (float)(od.NetworkManager.ServerTime.Time - baslangic);
            if (t > SureSimdi) { atlandi = true; Bitir(); return; }

            var kb = Keyboard.current;
            var fare = Mouse.current;
            if (t > 1f && ((kb != null && kb.anyKey.wasPressedThisFrame) || (fare != null && fare.leftButton.wasPressedThisFrame) || Kumanda.GecBasildi()))
            {
                atlandi = true;
                Bitir();
                return;
            }

            Gecen = Mathf.Max(0f, t);
            if (filmli) FilmOynat(Gecen);
            else
            {
                Oynat(Gecen);
                ParcaciklariIlerlet();
            }
        }

        void Basla(OyunDurumu od)
        {
            Temizle();
            Aktif = true;
            birlesti = altinOldu = false;
            calanSatir = -2;
            yildiz = od.BitisYildiz.Value;
            kademe = Kademe(yildiz);
            Basarim.Son(kademe);
            tuval.SetActive(true);
            var klip = Resources.Load<VideoClip>("Bitis/" + FilmAdi(kademe));
            filmli = klip != null;
            if (filmli)
            {
                film.clip = klip;
                film.Prepare();
            }
            else
            {
                SahneKur(od);
                SesYonetici.Cal(Ses.Boyut, 0.8f);
            }
        }

        void Bitir()
        {
            bool oynuyordu = Aktif;
            Aktif = false;
            calanSatir = -2;
            if (anlatici != null) anlatici.Stop();
            if (film != null && film.isPlaying) film.Stop();
            if (filmResim != null) filmResim.color = Color.clear;
            filmli = false;
            tuval.SetActive(false);
            Temizle();
            var kam = KameraRig.Kamera;
            if (kam != null) kam.rect = new Rect(0f, 0f, 1f, 1f);
            // Gizli defter parçalarının hepsi bulunduysa gizli son açılır (#39) — If every hidden notebook piece was found, the secret ending opens
            if (oynuyordu && DefterParcasi.HepsiBulundu) GizliSon.Ac(baslikFont, metinFont);
        }

        void Temizle()
        {
            if (sahne != null) Destroy(sahne);
            sahne = null;
            parcaciklar.Clear();
            kafa = beden = null;
        }

        void SahneKur(OyunDurumu od)
        {
            sahne = new GameObject("BitisSahnesi");
            int d3 = Katman.D3;

            var sayfa = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(sayfa.GetComponent<Collider>());
            sayfa.name = "Sayfa";
            sayfa.layer = d3;
            sayfa.transform.SetParent(sahne.transform, false);
            sayfa.transform.position = O + new Vector3(0f, 4.5f, 4f);
            sayfa.transform.localScale = new Vector3(16f, 9f, 1f);
            var kaynak = GameObject.Find("DefterArkaPlani");
            Material sayfaMalz;
            if (kaynak != null)
            {
                sayfaMalz = new Material(kaynak.GetComponent<Renderer>().sharedMaterial);
                sayfaMalz.mainTextureScale = new Vector2(4f, 2.25f);
                if (sayfaMalz.HasProperty("_BaseMap")) sayfaMalz.SetTextureScale("_BaseMap", new Vector2(4f, 2.25f));
            }
            else sayfaMalz = Gorunum.Malzeme(new Color32(250, 247, 238, 255));
            sayfa.GetComponent<Renderer>().sharedMaterial = sayfaMalz;

            var isik = new GameObject("BitisIsigi").AddComponent<Light>();
            isik.transform.SetParent(sahne.transform, false);
            isik.type = LightType.Point;
            isik.color = new Color(1f, 0.92f, 0.75f);
            isik.range = 18f;
            isik.intensity = 4f;
            isik.transform.position = O + new Vector3(0f, 6f, -5f);

            var gk = GovdeKontrol.I;
            kafa = Klonla(gk != null ? gk.Gorsel2D : null, od.RolGorunumu(Rol.Kafa));
            beden = Klonla(gk != null ? gk.Gorsel3D : null, od.RolGorunumu(Rol.Beden));
        }

        Oyuncu Klonla(GameObject gorsel, int kod)
        {
            if (gorsel == null) return null;
            Transform kaynak = null;
            foreach (var t in gorsel.GetComponentsInChildren<Transform>(true))
                if (t.name == "Karakter" || t.name == "MenuKarakter") { kaynak = t; break; }
            if (kaynak == null) return null;

            var tas = new GameObject("Tasiyici").transform;
            tas.SetParent(sahne.transform, false);
            tas.position = O;

            var m = Instantiate(kaynak.gameObject);
            m.name = "Karakter";
            m.SetActive(true);
            m.transform.SetPositionAndRotation(kaynak.position, kaynak.rotation);
            var ls = kaynak.lossyScale;
            m.transform.localScale = new Vector3(Mathf.Abs(ls.x), Mathf.Abs(ls.y), Mathf.Abs(ls.z));
            foreach (var t in m.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Katman.D3;
            Gorunum.Uygula(m, Mathf.Max(0, kod));

            var rs = m.GetComponentsInChildren<Renderer>(true);
            Bounds b = rs.Length > 0 ? rs[0].bounds : new Bounds(m.transform.position, Vector3.one);
            foreach (var r in rs) b.Encapsulate(r.bounds);
            Vector3 kayma = m.transform.position - new Vector3(b.center.x, b.min.y, b.center.z);
            m.transform.position = O + kayma;
            m.transform.SetParent(tas, true);

            var o = new Oyuncu { Tasiyici = tas, Model = m, Rendererlar = rs };
            o.IlkYuz = YuzYonu(m);
            return o;
        }

        static Vector3 YuzYonu(GameObject m)
        {
            Transform kafaT = null, a = null, b = null;
            foreach (var t in m.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Kafa") kafaT = t;
                else if (t.name == "GozSol") a = t;
                else if (t.name == "GozSag") b = t;
            }
            Vector3 M(Transform t) { var r = t.GetComponent<Renderer>(); return r ? r.bounds.center : t.position; }
            if (kafaT == null || a == null || b == null) return m.transform.forward;
            Vector3 f = (M(a) + M(b)) * 0.5f - M(kafaT);
            f.y = 0f;
            return f.sqrMagnitude > 1e-6f ? f.normalized : m.transform.forward;
        }

        static void Yerlestir(Oyuncu o, Vector3 konum, Vector3 bakis, float basiklik = 1f, float olcek = 1f)
        {
            if (o == null) return;
            bakis.y = 0f;
            float aci = bakis.sqrMagnitude > 1e-6f ? Vector3.SignedAngle(o.IlkYuz, bakis, Vector3.up) : 0f;
            o.Tasiyici.SetPositionAndRotation(konum, Quaternion.AngleAxis(aci, Vector3.up));
            // Basıklık hep dünya z'sinde (sayfada düz çizim gibi) — Squash always on world z (flat like a drawing)
            Vector3 yerelZ = Quaternion.Inverse(o.Tasiyici.rotation) * Vector3.forward;
            Vector3 s = Vector3.one * olcek;
            s.x *= Mathf.Lerp(basiklik, 1f, 1f - Mathf.Abs(yerelZ.x));
            s.z *= Mathf.Lerp(basiklik, 1f, 1f - Mathf.Abs(yerelZ.z));
            o.Tasiyici.localScale = s;
        }

        static float Ara(float t, float a, float b) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - a) / (b - a)));
        static float Zipla(float t, float a, float sure, float boy) => t > a && t < a + sure ? Mathf.Sin((t - a) / sure * Mathf.PI) * boy : 0f;

        void Oynat(float t)
        {
            var kam = KameraRig.Kamera;
            if (kam == null) return;
            float sure = Sure(kademe);

            Vector3 kafaYer = O + new Vector3(-1.6f, 0f, 0f), bedenYer = O + new Vector3(1.6f, 0f, 0f);
            Vector3 kameraya = Vector3.back;

            // 0-3: KAFA sayfada düz çizim; 3-5: sayfadan çıkıp öne iner — KAFA flat on page, then steps out
            float cik = Ara(t, 3f, 4.6f);
            Vector3 sayfadaki = O + new Vector3(-3f, 1.2f, 3.92f);
            Vector3 kk = Vector3.Lerp(sayfadaki, kafaYer + Vector3.left * 1.4f, cik) + Vector3.up * Zipla(t, 3f, 1.6f, 1.6f);
            kk = Vector3.Lerp(kk, kafaYer, Ara(t, 5f, 7f));
            Vector3 kafaBakis = t < 5f ? kameraya : t < 9f ? Vector3.right : kameraya;

            // 4.5-7.5: BEDEN sağdan yürüyerek gelir — BEDEN walks in from the right
            Vector3 bk = Vector3.Lerp(O + new Vector3(9f, 0f, -1.5f), bedenYer, Ara(t, 4.5f, 7.5f));
            Vector3 bedenBakis = t < 7.5f ? Vector3.left : t < 9f ? Vector3.left : kameraya;

            float sevinc = Zipla(t, 7.6f, 0.8f, 0.7f) + Zipla(t, 8.5f, 0.8f, 0.7f);
            if (t > 7.6f && t < 7.7f || t > 8.5f && t < 8.6f) SesCal(Ses.Zipla);

            float bedenOlcek = 1f;
            if (kademe >= 1)
            {
                // 10-12.4: KAFA yay çizip BEDEN'in üstüne atlar, içine "oturur" — KAFA arcs onto BEDEN and merges
                float atla = Ara(t, 10f, 12.4f);
                if (atla > 0f)
                {
                    Vector3 hedef = bedenYer + Vector3.up * 0.4f;
                    kk = Vector3.Lerp(kafaYer, hedef, atla) + Vector3.up * Mathf.Sin(atla * Mathf.PI) * 2.6f;
                    kafaBakis = Vector3.right;
                }
                if (t >= 12.4f && !birlesti)
                {
                    birlesti = true;
                    SesYonetici.Cal(Ses.BolumBitti);
                    Konfeti(bedenYer + Vector3.up * 1.6f, 70, false);
                }
                float pop = Ara(t, 12.4f, 12.7f) - Ara(t, 12.7f, 13.2f) * 0.6f;
                bedenOlcek = 1f + 0.35f * pop + 0.1f * Ara(t, 12.4f, 13.2f);
                if (t > 12.6f && t < 15f) bedenBakis = Quaternion.AngleAxis((t - 12.6f) * 360f, Vector3.up) * kameraya;
                else if (t >= 15f) bedenBakis = kameraya;
                bk = Vector3.Lerp(bk, O, Ara(t, 13f, 14.5f));
            }
            if (kademe == 2)
            {
                // 15.5-17.5: altına döner, taç, yıldız yağmuru — turns gold, crown, star rain
                float altin = Ara(t, 15.5f, 17.5f);
                if (beden != null && altin > 0f) Altinla(beden, altin);
                if (t >= 16.5f && !altinOldu)
                {
                    altinOldu = true;
                    if (beden != null) Gorunum.AksesuarTak(beden.Model, 4);
                    SesYonetici.Cal(Ses.KapiAcildi);
                }
                if (t > 16.5f && t < sure - 3f && Random.value < 0.5f) Konfeti(O + new Vector3(Random.Range(-6f, 6f), 8f, Random.Range(-2f, 3f)), 1, true);
            }

            bool kafaGorunur = !(kademe >= 1 && t >= 12.4f);
            if (kafa != null)
            {
                kafa.Tasiyici.gameObject.SetActive(kafaGorunur);
                Yerlestir(kafa, kk + Vector3.up * sevinc, kafaBakis, Mathf.Lerp(0.06f, 1f, cik));
            }
            if (beden != null) Yerlestir(beden, bk + Vector3.up * (kademe >= 1 && t >= 12.4f ? 0f : sevinc), bedenBakis, 1f, bedenOlcek);

            // Kamera: geniş plan → buluşma → yakın → jenerikte yavaş tur — Camera: wide → meeting → close → slow orbit in credits
            Vector3 kA = O + new Vector3(0f, 4.2f, -11.5f), bA = O + new Vector3(0f, 3.2f, 3f);
            Vector3 kB = O + new Vector3(0f, 2.8f, -7.5f), bB = O + new Vector3(0f, 1.1f, 0f);
            Vector3 kC = O + new Vector3(0.6f, 2.4f, -5.2f), bC = O + new Vector3(0.4f, 1.3f, 0f);
            float jenerikBasi = sure - 7f; // Jenerik satırları 0,8 sn arayla belirir — Credit lines appear 0.8 s apart
            float aci = Ara(t, jenerikBasi, sure) * 50f;
            Vector3 kD = O + Quaternion.AngleAxis(aci, Vector3.up) * new Vector3(0f, 3.4f, -8.5f), bD = O + new Vector3(0f, 1.4f, 0f);
            Vector3 kon = Vector3.Lerp(kA, kB, Ara(t, 4.5f, 7f));
            Vector3 bak = Vector3.Lerp(bA, bB, Ara(t, 4.5f, 7f));
            kon = Vector3.Lerp(kon, kC, Ara(t, 9.5f, 11f)); bak = Vector3.Lerp(bak, bC, Ara(t, 9.5f, 11f));
            kon = Vector3.Lerp(kon, kD, Ara(t, jenerikBasi, jenerikBasi + 2f)); bak = Vector3.Lerp(bak, bD, Ara(t, jenerikBasi, jenerikBasi + 2f));

            kam.rect = new Rect(0f, 0f, 1f, 1f);
            kam.cullingMask = (1 << 0) | Katman.Maske3D;
            kam.clearFlags = CameraClearFlags.Skybox;
            kam.fieldOfView = 45f;
            kam.nearClipPlane = 0.1f;
            kam.farClipPlane = 900f;
            kam.transform.SetPositionAndRotation(kon, Quaternion.LookRotation(bak - kon));

            float bant = Ara(t, 0f, 0.6f) * (1f - Ara(t, sure - 0.6f, sure));
            ustBant.sizeDelta = new Vector2(0f, 120f * bant);
            altBant.sizeDelta = new Vector2(0f, 120f * bant);
            karartma.color = new Color(0f, 0f, 0f, (1f - Ara(t, 0f, 0.8f)) * 0.9f + Ara(t, sure - 0.8f, sure) * 0.9f);
            baslik.text = $"SON  ·  {KademeAdi(kademe)}   <color=#FFD54A>{yildiz} / {Bolum.Sayi * 3} yıldız</color>";
            yazi.text = Altyazi(t, jenerikBasi);
            Erisim.AltyaziUygula(yazi, 34);
            gec.text = "Geçmek için bir tuşa bas";

            float j = Ara(t, jenerikBasi, jenerikBasi + 0.8f);
            jenerik.gameObject.SetActive(j > 0f);
            if (j > 0f)
            {
                int satir = Mathf.Clamp(Mathf.FloorToInt((t - jenerikBasi) / 0.8f), 0, Jenerik.Length - 1);
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i <= satir; i++) sb.Append(i == 0 ? $"<size=64>{Jenerik[i]}</size>\n\n" : Jenerik[i] + "\n");
                jenerik.text = sb.ToString();
                jenerik.color = new Color(1f, 1f, 1f, j);
            }
        }

        /// <summary>Filmi sunucu saatine göre oynatır (geç gelen de aynı yerden görür), sonda son karede durur; üstte bantlar, altyazı ve jenerik
        /// Plays the film on server time (late joiners see the same moment), holds the last frame at the end; bands, subtitles and credits on top</summary>
        void FilmOynat(float t)
        {
            if (film.isPrepared)
            {
                if (t < FilmSure - 0.05f)
                {
                    if (!film.isPlaying) { film.time = t; film.Play(); }
                    else if (Mathf.Abs((float)film.time - t) > 0.35f) film.time = t;   // Kayma düzeltmesi — drift correction
                }
                else if (film.isPlaying) film.Pause();   // Son karede durur, jenerik üstünde akar — holds the last frame under the credits
            }
            float sure = SureSimdi, jenerikBasi = FilmSure;
            float goster = film.isPrepared && film.frame > 0 ? 1f : 0f;
            filmResim.color = new Color(1f, 1f, 1f, goster);
            float bant = Ara(t, 0f, 0.6f) * (1f - Ara(t, sure - 0.6f, sure));
            ustBant.sizeDelta = new Vector2(0f, 120f * bant);
            altBant.sizeDelta = new Vector2(0f, 120f * bant);
            // Başta siyahtan açılır; jenerikte film koyulaşır, sonda kararır — fades in from black; the film darkens under the credits and at the end
            karartma.color = new Color(0f, 0f, 0f, Mathf.Max((1f - Ara(t, 0f, 0.8f)) * (1f - goster * 0.1f), 0.55f * Ara(t, jenerikBasi, jenerikBasi + 1.2f) + 0.45f * Ara(t, sure - 0.8f, sure)));
            baslik.text = $"SON  ·  {KademeAdi(kademe)}   <color=#FFD54A>{yildiz} / {Bolum.Sayi * 3} yıldız</color>";
            yazi.text = Altyazi(t, jenerikBasi);
            Erisim.AltyaziUygula(yazi, 34);
            gec.text = "Geçmek için bir tuşa bas";
            float j = Ara(t, jenerikBasi, jenerikBasi + 0.8f);
            jenerik.gameObject.SetActive(j > 0f);
            if (j > 0f)
            {
                int satir = Mathf.Clamp(Mathf.FloorToInt((t - jenerikBasi) / 0.8f), 0, Jenerik.Length - 1);
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i <= satir; i++) sb.Append(i == 0 ? $"<size=64>{Jenerik[i]}</size>\n\n" : Jenerik[i] + "\n");
                jenerik.text = sb.ToString();
                jenerik.color = new Color(1f, 1f, 1f, j);
            }
        }

        /// <summary>Filmdeki anlatıcı satırı (−2: sessiz, anı sayfaları) — the narrator line in the film (−2: silent, the memory pages)</summary>
        int FilmSatir(float t, float jenerikBasi)
        {
            if (t >= jenerikBasi) return kademe == 2 ? 8 : -1;
            if (t < 7.2f) return 0;     // Son sayfa da bitti... — The last page is done...
            if (t < 12f) return 1;      // Kafa sayfadan çıkıp... — Kafa steps into the real world
            if (t < 20.5f) return -2;   // Uçuşan anı sayfaları: yalnız müzik — flying memory pages: music only
            if (t < 26.8f) return 2;    // Ve sonunda Beden'le buluşuyor — And finally meets Beden
            if (t < 30.4f) return 3;    // Kafa nereye, biz oraya — Where Kafa goes, we follow
            if (kademe == 0) return 4;  // Birlikte başardınız — You did it, together
            if (t < 32.9f) return 5;    // Peki ya hiç ayrılmasalar? — What if they never parted?
            if (kademe == 1 || t < 36.4f) return 6;   // Artık tek vücut — Now they are one
            return 7;                   // Mükemmel! — Perfect!
        }

        // Anlatıcı satırları Hikaye.Son içinde (İngilizce ses, Türkçe altyazı) — Narrator lines live in Hikaye.Son
        int SonSatir(float t, float jenerikBasi)
        {
            if (t >= jenerikBasi) return kademe == 2 ? 8 : -1;
            if (t < 3f) return 0;
            if (t < 5f) return 1;
            if (t < 7.5f) return 2;
            if (t < 10f) return 3;
            if (kademe == 0) return 4;
            if (t < 12.4f) return 5;
            if (kademe == 1 || t < 15.5f) return 6;
            return 7;
        }

        string Altyazi(float t, float jenerikBasi)
        {
            int i = filmli ? FilmSatir(t, jenerikBasi) : SonSatir(t, jenerikBasi);
            SesliSatir(i, t, jenerikBasi);
            if (i == -2) return "";
            if (i < 0 || i >= Hikaye.Son.Length) return Dil.T(SonrakiHedef());
            return Erisim.Altyazi(Hikaye.Son[i]);
        }

        int calanSatir = -2;
        AudioSource anlatici;

        void SesliSatir(int i, float t, float jenerikBasi)
        {
            if (i == calanSatir) return;
            calanSatir = i;
            if (anlatici == null)
            {
                anlatici = gameObject.AddComponent<AudioSource>();
                anlatici.playOnAwake = false;
                anlatici.spatialBlend = 0f;
            }
            if (i < 0 || i >= Hikaye.Son.Length) return;
            var klip = Hikaye.Klip(Hikaye.Son[i].Id);
            if (klip == null) return;
            anlatici.Stop();
            anlatici.clip = klip;
            anlatici.volume = Mathf.Lerp(0.55f, 1f, Ayarlar.Efekt);
            anlatici.Play();
        }

        string SonrakiHedef()
        {
            if (kademe == 0) return $"Birleşme sonu için {BirlesmeEsigi - yildiz} yıldız daha topla.";
            if (kademe == 1) return $"Altın son için {AltinEsigi - yildiz} yıldız daha topla.";
            return "Bütün sonları gördün. Tebrikler!";
        }

        void SesCal(Ses s)
        {
            if (Time.time - sonSes < 0.3f) return;
            sonSes = Time.time;
            SesYonetici.Cal(s);
        }

        static MaterialPropertyBlock blok; // Alanda "new" yapılamaz (Unity bileşen kurarken izin vermez) — Can't "new" in a field initializer (Unity forbids it)
        static void Altinla(Oyuncu o, float u)
        {
            if (blok == null) blok = new MaterialPropertyBlock();
            Color altin = new Color32(255, 196, 46, 255);
            foreach (var r in o.Rendererlar)
            {
                if (r == null) continue;
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++)
                {
                    if (ms[i] == null) continue;
                    Color asil = ms[i].HasProperty("_BaseColor") ? ms[i].GetColor("_BaseColor") : Color.white;
                    string ad = ms[i].name;
                    if (ad.StartsWith("Govde_Goz") || ad.StartsWith("Govde_Cizgi") || ad.StartsWith("Govde_Parlama")) continue;
                    r.GetPropertyBlock(blok, i);
                    blok.SetColor("_BaseColor", Color.Lerp(asil, altin, u * 0.85f));
                    r.SetPropertyBlock(blok, i);
                }
            }
        }

        static readonly Color32[] KonfetiRenk =
        {
            new Color32(255, 138, 61, 255), new Color32(106, 162, 255, 255), new Color32(255, 213, 74, 255),
            new Color32(80, 214, 120, 255), new Color32(245, 120, 180, 255),
        };

        void Konfeti(Vector3 merkez, int adet, bool yildizYagmuru)
        {
            if (sahne == null) return;
            for (int i = 0; i < adet; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(go.GetComponent<Collider>());
                go.layer = Katman.D3;
                go.transform.SetParent(sahne.transform, false);
                go.transform.position = merkez;
                go.transform.rotation = Random.rotation;
                go.transform.localScale = yildizYagmuru ? new Vector3(0.28f, 0.28f, 0.06f) : new Vector3(0.16f, 0.1f, 0.02f);
                var renk = yildizYagmuru ? new Color32(255, 213, 74, 255) : KonfetiRenk[Random.Range(0, KonfetiRenk.Length)];
                var r = go.GetComponent<Renderer>();
                r.sharedMaterial = Gorunum.Malzeme(renk);
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                Vector3 hiz = yildizYagmuru
                    ? new Vector3(Random.Range(-0.3f, 0.3f), -Random.Range(2f, 3.5f), 0f)
                    : new Vector3(Random.Range(-4f, 4f), Random.Range(4f, 9f), Random.Range(-3f, 2f));
                parcaciklar.Add(new Parcacik { T = go.transform, Hiz = hiz, Donus = Random.insideUnitSphere * 400f, Omur = yildizYagmuru ? 4.5f : 3.5f });
            }
        }

        void ParcaciklariIlerlet()
        {
            float dt = Time.deltaTime;
            for (int i = parcaciklar.Count - 1; i >= 0; i--)
            {
                var p = parcaciklar[i];
                p.Omur -= dt;
                if (p.T == null || p.Omur <= 0f || p.T.position.y < O.y)
                {
                    if (p.T != null) Destroy(p.T.gameObject);
                    parcaciklar.RemoveAt(i);
                    continue;
                }
                p.Hiz += Vector3.down * 9f * dt;
                p.Hiz *= 1f - 1.6f * dt; // Hava direnci: süzülerek düşsün — Air drag so it floats down
                p.T.position += p.Hiz * dt;
                p.T.Rotate(p.Donus * dt, Space.Self);
                parcaciklar[i] = p;
            }
        }

        void TuvalKur()
        {
            tuval = new GameObject("Bitis_Canvas");
            tuval.transform.SetParent(transform, false);
            var c = tuval.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 61;
            var olcek = tuval.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;

            filmResim = Ogeler<RawImage>(tuval.transform, "BitisFilmi");   // Filmin resmi en altta: karartma, bantlar ve yazılar üstünde — the film image at the bottom
            Tam(filmResim.rectTransform);
            filmResim.texture = filmDoku;
            filmResim.color = Color.clear;

            karartma = Ogeler<Image>(tuval.transform, "Karartma");
            Tam(karartma.rectTransform);
            karartma.color = Color.clear;

            ustBant = Ogeler<Image>(tuval.transform, "UstBant").rectTransform;
            ustBant.GetComponent<Image>().color = Color.black;
            ustBant.anchorMin = new Vector2(0, 1); ustBant.anchorMax = new Vector2(1, 1); ustBant.pivot = new Vector2(0.5f, 1f);
            ustBant.anchoredPosition = Vector2.zero; ustBant.sizeDelta = Vector2.zero;
            altBant = Ogeler<Image>(tuval.transform, "AltBant").rectTransform;
            altBant.GetComponent<Image>().color = Color.black;
            altBant.anchorMin = new Vector2(0, 0); altBant.anchorMax = new Vector2(1, 0); altBant.pivot = new Vector2(0.5f, 0f);
            altBant.anchoredPosition = Vector2.zero; altBant.sizeDelta = Vector2.zero;

            baslik = Ogeler<Text>(ustBant, "Baslik");
            baslik.font = baslikFont; baslik.fontSize = 42; baslik.alignment = TextAnchor.MiddleCenter; baslik.color = Color.white;
            baslik.supportRichText = true;
            Yer(baslik.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(1600, 70));

            yazi = Ogeler<Text>(altBant, "Yazi");
            yazi.font = metinFont; yazi.fontSize = 34; yazi.alignment = TextAnchor.MiddleCenter; yazi.color = Color.white;
            Yer(yazi.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -62), new Vector2(1600, 70));
            DilCevirici.Atla(yazi); // Altyazı kendi dilinde yazılır, çevrilmez — Subtitle is already localized, skip translation

            gec = Ogeler<Text>(altBant, "Gec");
            gec.font = baslikFont; gec.fontSize = 20; gec.alignment = TextAnchor.MiddleRight; gec.color = new Color(1, 1, 1, 0.55f);
            Yer(gec.rectTransform, new Vector2(1f, 1f), new Vector2(-260, -104), new Vector2(480, 28));

            jenerik = Ogeler<Text>(tuval.transform, "Jenerik");
            jenerik.font = baslikFont; jenerik.fontSize = 34; jenerik.alignment = TextAnchor.MiddleCenter; jenerik.color = Color.white;
            jenerik.supportRichText = true;
            jenerik.lineSpacing = 1.15f;
            Yer(jenerik.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(1600, 600));
            var golge = jenerik.gameObject.AddComponent<Shadow>();
            golge.effectColor = new Color(0f, 0f, 0f, 0.7f);
            golge.effectDistance = new Vector2(3f, -3f);
            jenerik.gameObject.SetActive(false);

            tuval.SetActive(false);
        }

        static T Ogeler<T>(Transform ebeveyn, string ad) where T : Graphic
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(T));
            go.transform.SetParent(ebeveyn, false);
            var g = go.GetComponent<T>();
            g.raycastTarget = false;
            return g;
        }

        static void Tam(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        }

        static void Yer(RectTransform rt, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = rt.anchorMax = capa;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum;
            rt.sizeDelta = boyut;
        }
    }
}
