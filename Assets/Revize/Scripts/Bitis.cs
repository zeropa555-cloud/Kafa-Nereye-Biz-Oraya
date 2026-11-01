using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>
    /// Bütün bölümler bitince oynayan bitiş sahnesi. Toplam yıldıza göre üç son:
    ///  0–14  Buluşma : KAFA sayfadan çıkar, BEDEN'le buluşur.
    ///  15–24 Birleşme: buluşurlar ve tek vücut olurlar (konfeti).
    ///  25–30 Altın son: birleşir, altına döner, taç takar, yıldız yağar.
    /// Sahne masanın üstünde, odaların arkasında kodla kurulur; gerçek karakterler (seçilen görünümleriyle) oynar.
    /// İki bilgisayarda aynı anda başlar (sunucu saatiyle); herkes kendi ekranında geçebilir.
    /// </summary>
    public class Bitis : MonoBehaviour
    {
        public static bool Aktif { get; private set; }
        /// <summary>Sinematiğin başından beri geçen süre (bitiş şarkısı buna göre senkron başlar).</summary>
        public static float Gecen { get; private set; }

        /// <summary>Jenerikteki satırlar (ekip adlarını buraya ekleyebilirsin).</summary>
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

        public const int BirlesmeEsigi = 15, AltinEsigi = 25;

        public static int Kademe(int yildiz) => yildiz >= AltinEsigi ? 2 : yildiz >= BirlesmeEsigi ? 1 : 0;
        public static string KademeAdi(int k) => k == 2 ? "ALTIN SON" : k == 1 ? "BİRLEŞME" : "BULUŞMA";
        static float Sure(int k) => k == 2 ? 28.5f : k == 1 ? 23.5f : 20.5f;

        static readonly Vector3 O = new Vector3(900f, -1f, 82f); // sahnenin ortası (masanın üstü)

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
            public Transform Tasiyici;   // ayaklar burada; yön ve basıklık buna uygulanır
            public GameObject Model;
            public Vector3 IlkYuz;       // taşıyıcı dönmemişken yüzün baktığı yön
            public Renderer[] Rendererlar;
        }
        Oyuncu kafa, beden;

        struct Parcacik { public Transform T; public Vector3 Hiz; public Vector3 Donus; public float Omur; }
        readonly List<Parcacik> parcaciklar = new List<Parcacik>();

        public void Kur(Font baslikF, Font metinF)
        {
            baslikFont = baslikF;
            metinFont = metinF;
            TuvalKur();
        }

        // =====================================================================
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
            if (t > Sure(kademe)) { atlandi = true; Bitir(); return; }

            var kb = Keyboard.current;
            var fare = Mouse.current;
            if (t > 1f && ((kb != null && kb.anyKey.wasPressedThisFrame) || (fare != null && fare.leftButton.wasPressedThisFrame)))
            {
                atlandi = true;
                Bitir();
                return;
            }

            Gecen = Mathf.Max(0f, t);
            Oynat(Gecen);
            ParcaciklariIlerlet();
        }

        void Basla(OyunDurumu od)
        {
            Temizle();
            Aktif = true;
            birlesti = altinOldu = false;
            yildiz = od.BitisYildiz.Value;
            kademe = Kademe(yildiz);
            tuval.SetActive(true);
            SahneKur(od);
            SesYonetici.Cal(Ses.Boyut, 0.8f);
        }

        void Bitir()
        {
            Aktif = false;
            tuval.SetActive(false);
            Temizle();
            var kam = KameraRig.Kamera;
            if (kam != null) kam.rect = new Rect(0f, 0f, 1f, 1f);
        }

        void Temizle()
        {
            if (sahne != null) Destroy(sahne);
            sahne = null;
            parcaciklar.Clear();
            kafa = beden = null;
        }

        // =====================================================================
        // Sahne
        // =====================================================================
        void SahneKur(OyunDurumu od)
        {
            sahne = new GameObject("BitisSahnesi");
            int d3 = Katman.D3;

            // Arkada dikili duran dev bir defter sayfası (KAFA'nın dünyası)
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

            // Sıcak bir sahne ışığı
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

            // Ayakları taşıyıcının noktasına oturt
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
            // Basıklık her zaman dünya z'sinde (sayfanın içinde düz çizim gibi)
            Vector3 yerelZ = Quaternion.Inverse(o.Tasiyici.rotation) * Vector3.forward;
            Vector3 s = Vector3.one * olcek;
            s.x *= Mathf.Lerp(basiklik, 1f, 1f - Mathf.Abs(yerelZ.x));
            s.z *= Mathf.Lerp(basiklik, 1f, 1f - Mathf.Abs(yerelZ.z));
            o.Tasiyici.localScale = s;
        }

        // =====================================================================
        // Zaman çizelgesi
        // =====================================================================
        static float Ara(float t, float a, float b) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((t - a) / (b - a)));
        static float Zipla(float t, float a, float sure, float boy) => t > a && t < a + sure ? Mathf.Sin((t - a) / sure * Mathf.PI) * boy : 0f;

        void Oynat(float t)
        {
            var kam = KameraRig.Kamera;
            if (kam == null) return;
            float sure = Sure(kademe);

            Vector3 kafaYer = O + new Vector3(-1.6f, 0f, 0f), bedenYer = O + new Vector3(1.6f, 0f, 0f);
            Vector3 kameraya = Vector3.back;

            // --- 0-3: KAFA sayfanın üstünde düz bir çizim; 3-5: sayfadan çıkıp öne iner
            float cik = Ara(t, 3f, 4.6f);
            Vector3 sayfadaki = O + new Vector3(-3f, 1.2f, 3.92f);
            Vector3 kk = Vector3.Lerp(sayfadaki, kafaYer + Vector3.left * 1.4f, cik) + Vector3.up * Zipla(t, 3f, 1.6f, 1.6f);
            // 5-7: buluşma noktasına yürür
            kk = Vector3.Lerp(kk, kafaYer, Ara(t, 5f, 7f));
            Vector3 kafaBakis = t < 5f ? kameraya : t < 9f ? Vector3.right : kameraya;

            // --- 4.5-7.5: BEDEN sağdan yürüyerek gelir
            Vector3 bk = Vector3.Lerp(O + new Vector3(9f, 0f, -1.5f), bedenYer, Ara(t, 4.5f, 7.5f));
            Vector3 bedenBakis = t < 7.5f ? Vector3.left : t < 9f ? Vector3.left : kameraya;

            // --- 7.5-9.5: iki kez sevinçle zıplarlar
            float sevinc = Zipla(t, 7.6f, 0.8f, 0.7f) + Zipla(t, 8.5f, 0.8f, 0.7f);
            if (t > 7.6f && t < 7.7f || t > 8.5f && t < 8.6f) SesCal(Ses.Zipla);

            float bedenOlcek = 1f;
            if (kademe >= 1)
            {
                // --- 10-12.4: KAFA yay çizerek BEDEN'in üstüne atlar ve içine "oturur"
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
                if (t > 12.6f && t < 15f) bedenBakis = Quaternion.AngleAxis((t - 12.6f) * 360f, Vector3.up) * kameraya; // tur atar
                else if (t >= 15f) bedenBakis = kameraya;
                bk = Vector3.Lerp(bk, O, Ara(t, 13f, 14.5f));
            }
            if (kademe == 2)
            {
                // --- 15.5-17.5: altına döner, taç, yıldız yağmuru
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

            // --- Kamera: geniş plan → buluşma → yakın → jenerikte yavaş tur
            Vector3 kA = O + new Vector3(0f, 4.2f, -11.5f), bA = O + new Vector3(0f, 3.2f, 3f);
            Vector3 kB = O + new Vector3(0f, 2.8f, -7.5f), bB = O + new Vector3(0f, 1.1f, 0f);
            Vector3 kC = O + new Vector3(0.6f, 2.4f, -5.2f), bC = O + new Vector3(0.4f, 1.3f, 0f);
            float jenerikBasi = sure - 7f; // jenerik satırları 0,8 sn arayla belirir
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

            // --- Yazılar
            float bant = Ara(t, 0f, 0.6f) * (1f - Ara(t, sure - 0.6f, sure));
            ustBant.sizeDelta = new Vector2(0f, 120f * bant);
            altBant.sizeDelta = new Vector2(0f, 120f * bant);
            karartma.color = new Color(0f, 0f, 0f, (1f - Ara(t, 0f, 0.8f)) * 0.9f + Ara(t, sure - 0.8f, sure) * 0.9f);
            baslik.text = $"SON  ·  {KademeAdi(kademe)}   <color=#FFD54A>{yildiz} / {Bolum.Sayi * 3} yıldız</color>";
            yazi.text = Altyazi(t, jenerikBasi);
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

        string Altyazi(float t, float jenerikBasi)
        {
            if (t >= jenerikBasi) return SonrakiHedef();
            if (t < 3f) return "Son sayfa da bitti. Ama hikâye burada bitmiyor...";
            if (t < 5f) return "KAFA, sayfadan çıkıp gerçek dünyaya adım atıyor!";
            if (t < 7.5f) return "Ve sonunda BEDEN'le buluşuyor.";
            if (t < 10f) return "Kafa nereye, beden oraya. Hep birlikte!";
            if (kademe == 0) return "Birlikte başardınız!";
            if (t < 12.4f) return "Peki ya bir daha hiç ayrılmasalar?";
            if (kademe == 1 || t < 15.5f) return "Artık tek vücut oldular!";
            return "Mükemmel! Bütün yıldızlar sizin.";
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

        static MaterialPropertyBlock blok; // alanda "new" yapılamaz (Unity bileşen kurulurken izin vermez)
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

        // =====================================================================
        // Konfeti / yıldız yağmuru (basit küpler, kendi fiziğimizle)
        // =====================================================================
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
                p.Hiz *= 1f - 1.6f * dt; // hava direnci: süzülerek düşsün
                p.T.position += p.Hiz * dt;
                p.T.Rotate(p.Donus * dt, Space.Self);
                parcaciklar[i] = p;
            }
        }

        // =====================================================================
        // Arayüz
        // =====================================================================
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
