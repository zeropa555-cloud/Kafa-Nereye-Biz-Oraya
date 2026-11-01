using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>
    /// Her bölümün başında kısa sinematik ara sahne: kamera bölümü gezer (önce BEDEN'in odası,
    /// sonra KAFA'nın sayfası), alt yazılar ne yapılacağını anlatır. Bu sürede karakterler kıpırdamaz.
    /// Herhangi bir oyuncu bir tuşa basarsa ikisi için de geçilir. Her bilgisayar kendi kamerasında oynatır.
    /// </summary>
    public class AraSahne : MonoBehaviour
    {
        public static bool Aktif { get; private set; }

        struct Cekim
        {
            public bool Uc;           // 3D (oda) mu, 2D (sayfa) mı
            public Vector3 Konum, Bakis;
            public string Yazi;
            public Cekim(bool uc, Vector3 konum, Vector3 bakis, string yazi) { Uc = uc; Konum = konum; Bakis = bakis; Yazi = yazi; }
        }

        // 2D çekimlerde Bakis kullanılmaz (kamera sayfaya düz bakar)
        static readonly Cekim[][] Bolumler =
        {
            new[]
            {
                new Cekim(true,  new Vector3(-4f, 12f, 37f),  new Vector3(20f, 0f, 53f),    "Burası BEDEN'in odası: dev bir masanın üstü."),
                new Cekim(true,  new Vector3(9f, 6.5f, 49f),  new Vector3(15.5f, 0.5f, 58f), "Lambanın ışığındaki kutular sayfaya gölge düşürür."),
                new Cekim(false, new Vector3(17f, 3.2f, -17f), Vector3.zero,               "Burası KAFA'nın sayfası. Kırmızı duvarı gölge basamaklarıyla aşın."),
                new Cekim(false, new Vector3(36f, 2.6f, -13f), Vector3.zero,               "Boşluğa kalemle köprü çizin. Şalter odadaki kapıyı açar."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(195f, 8f, 39f),  new Vector3(220f, 0f, 50f),   "Cam köprü: sahte camlara basan aşağı düşer."),
                new Cekim(true,  new Vector3(214f, 4.5f, 43f), new Vector3(240f, 0f, 50f),  "Sahte camları sadece KAFA görür; yolu o tarif eder."),
                new Cekim(false, new Vector3(220f, 3.5f, -24f), Vector3.zero,              "Sayfada köprü yok. KAFA kutunun gölgesine binerek karşıya geçer."),
                new Cekim(false, new Vector3(241f, 2.6f, -13f), Vector3.zero,              "İkiniz de kendi çıkışınıza varın."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(399f, 6f, 41f),  new Vector3(421.7f, 3.5f, 50f), "Kutuyu karşıdaki hedefe fırlatın: sayfadaki duvar kalkar."),
                new Cekim(true,  new Vector3(413f, 4f, 45f),  new Vector3(421.7f, 3.5f, 50f), "E tuşunu ne kadar uzun basılı tutarsanız atış o kadar güçlü olur."),
                new Cekim(false, new Vector3(429f, 3.4f, -21f), Vector3.zero,               "Boşluktaki gizli platformları sadece BEDEN görür."),
                new Cekim(false, new Vector3(447f, 2.6f, -13f), Vector3.zero,               "İkiniz de kendi çıkışınıza varın."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(596f, 9f, 38f),   new Vector3(612f, 1f, 57f),   "Kutular sadece yerde durmaz: F ile havada da sabitlenir."),
                new Cekim(true,  new Vector3(606f, 4f, 50f),   new Vector3(614f, 2f, 58f),   "Havadaki kutunun gölgesi de sayfada havada durur."),
                new Cekim(false, new Vector3(612f, 4.5f, -19f), Vector3.zero,               "Kayalığa zıplayarak çıkılmaz. Gölgelerle merdiven kurun."),
                new Cekim(false, new Vector3(630f, 6.5f, -13f), Vector3.zero,               "Çıkış kapısı en tepede."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(800f, 8f, 39f),   new Vector3(818f, 0f, 55f),   "Kapıyı KAFA açar, plakaya kutuyu BEDEN koyar."),
                new Cekim(true,  new Vector3(818f, 4f, 44f),   new Vector3(826f, 0f, 50f),   "Sarı plaka sayfadaki kırmızı duvarı kaldırır."),
                new Cekim(false, new Vector3(809f, 3.5f, -17f), Vector3.zero,               "Önce sen onu geçir, sonra o seni geçirsin."),
                new Cekim(false, new Vector3(832f, 2.6f, -14f), Vector3.zero,               "Duvarın ardındaki boşluğa kalemle köprü çizin."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(998f, 8f, 40f),   new Vector3(1012f, 2f, 55f),  "Rampadan kürsüye çıkan BEDEN, kutuyu çok daha yükseğe kaldırır."),
                new Cekim(true,  new Vector3(1006f, 5f, 50f),  new Vector3(1013f, 4f, 58f),  "Kutuyu tutup yukarı bakınca gölge de yükselir."),
                new Cekim(false, new Vector3(1012f, 4.5f, -20f), Vector3.zero,              "KAFA basamaktan gölgeye biner, asansör gibi yükselir."),
                new Cekim(false, new Vector3(1029f, 8f, -13f), Vector3.zero,                "Çıkış kayalığın tepesinde."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1200f, 9f, 38f),  new Vector3(1220f, 0f, 57f),  "Uzun bir oda, iki kutu ve boydan boya ışık."),
                new Cekim(false, new Vector3(1212f, 3f, -18f), Vector3.zero,                "Kenarlara kalemle köprü çizilir. Mürekkebi idareli kullanın."),
                new Cekim(false, new Vector3(1220f, 3f, -18f), Vector3.zero,                "Ortada kalem tutmaz. Gölgelerden atlayarak geçin."),
                new Cekim(false, new Vector3(1237f, 2.6f, -13f), Vector3.zero,              "Karşıya geçen kazanır. Düşen baştan başlar."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1396f, 7f, 40f),  new Vector3(1418f, 0f, 50f),  "Yine cam köprü. Sahte camları KAFA görür."),
                new Cekim(false, new Vector3(1419f, 3f, -22f), Vector3.zero,                "Sayfada gizli platformlar var. Onları da BEDEN görür."),
                new Cekim(false, new Vector3(1412f, 2f, -14f), Vector3.zero,                "İkiniz de kör yürüyorsunuz. Sırayla tarif edin."),
                new Cekim(true,  new Vector3(1430f, 3f, 44f),  new Vector3(1440f, 0f, 50f),  "Acele etmeyin, birbirinizi bekleyin."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1598f, 7f, 40f),  new Vector3(1606f, 1.5f, 56f), "BEDEN'in kapısını yine KAFA açar."),
                new Cekim(true,  new Vector3(1614f, 4f, 46f),  new Vector3(1632.7f, 5.5f, 50f), "Hedef bu kez çok yüksekte. Yukarı nişan alın."),
                new Cekim(false, new Vector3(1606f, 3f, -15f), Vector3.zero,                "KAFA, BEDEN geçene kadar şalterden inmemeli."),
                new Cekim(false, new Vector3(1630f, 3f, -16f), Vector3.zero,                "Duvar kalkınca boşluğa kalemle köprü çizin."),
            },
            new[]
            {
                new Cekim(true,  new Vector3(1796f, 10f, 37f), new Vector3(1818f, 0f, 55f),  "Son sayfa. Öğrendiğiniz her şey burada."),
                new Cekim(false, new Vector3(1810f, 3.5f, -19f), Vector3.zero,              "Gölge basamağı, şalter ve kırmızı duvar..."),
                new Cekim(true,  new Vector3(1820f, 4f, 44f),  new Vector3(1830f, 0f, 50f),  "Kapının ardında bir kutu ve sarı plaka var."),
                new Cekim(false, new Vector3(1838f, 3f, -18f), Vector3.zero,                "Gizli platformlardan geçip birlikte çıkın!"),
            },
        };

        Font baslikFont, metinFont;
        GameObject kok;
        RectTransform ustBant, altBant;
        Text baslik, yazi, gec;
        Image karartma;
        double izlenenBaslangic = -1;
        bool gecildi;

        public void Kur(Font baslikF, Font metinF)
        {
            baslikFont = baslikF;
            metinFont = metinF;
            TuvalKur();
        }

        void Update()
        {
            var od = OyunDurumu.I;
            bool oynuyor = od != null && od.AraSahnede && !Intro.Aktif;
            if (!oynuyor)
            {
                if (Aktif) Bitir();
                return;
            }

            // Yeni bölüm başladı: ara sahneyi baştan oynat
            if (!Aktif || izlenenBaslangic != od.BolumBaslangic.Value)
            {
                if (!Aktif) Basla();
                izlenenBaslangic = od.BolumBaslangic.Value;
            }

            // Geçme: bir tuş ya da tık (ikisi için de biter)
            var kb = Keyboard.current;
            var fare = Mouse.current;
            if (!gecildi && ((kb != null && kb.anyKey.wasPressedThisFrame) || (fare != null && fare.leftButton.wasPressedThisFrame)))
            {
                gecildi = true;
                od.AraSahneyiGecRpc();
            }

            Oynat(od);
        }

        void Basla()
        {
            Aktif = true;
            gecildi = false;
            kok.SetActive(true);
            SesYonetici.Cal(Ses.Boyut, 0.8f);
        }

        void Bitir()
        {
            Aktif = false;
            kok.SetActive(false);
            var kam = KameraRig.Kamera;
            if (kam != null) kam.rect = new Rect(0f, 0f, 1f, 1f);
        }

        void Oynat(OyunDurumu od)
        {
            var kam = KameraRig.Kamera;
            if (kam == null) return;
            var cekimler = Bolumler[Mathf.Clamp(od.BolumNo.Value, 0, Bolumler.Length - 1)];
            float gecen = Ayar.AraSahneSuresi - od.AraSahneKalan;
            float tek = Ayar.AraSahneSuresi / cekimler.Length;
            int i = Mathf.Clamp(Mathf.FloorToInt(gecen / tek), 0, cekimler.Length - 1);
            float t = Mathf.Clamp01((gecen - i * tek) / tek);
            var c = cekimler[i];

            // Çekim içinde yavaş yaklaşma
            float u = Mathf.SmoothStep(0f, 1f, t);
            if (c.Uc)
            {
                Vector3 ileri = (c.Bakis - c.Konum).normalized;
                Vector3 kon = c.Konum + ileri * (2.2f * u) + Vector3.up * (-0.6f * u);
                kam.cullingMask = (1 << 0) | Katman.Maske3D;
                kam.clearFlags = CameraClearFlags.Skybox;
                kam.fieldOfView = 52f;
                kam.nearClipPlane = 0.1f;
                kam.farClipPlane = 900f;
                kam.transform.SetPositionAndRotation(kon, Quaternion.LookRotation(c.Bakis - kon));
            }
            else
            {
                Vector3 kon = c.Konum + new Vector3(1.2f * u, 0f, 2.5f * u);
                kam.cullingMask = (1 << 0) | Katman.Maske2D;
                kam.clearFlags = CameraClearFlags.SolidColor;
                kam.backgroundColor = Renkler.Kagit;
                kam.fieldOfView = 50f;
                kam.nearClipPlane = 0.3f;
                kam.farClipPlane = 60f;
                kam.transform.SetPositionAndRotation(kon, Quaternion.identity);
            }

            // Çekim geçişlerinde kısa karartma, sinema bantları içeri kayar
            float kenar = Mathf.Min(t * tek, (1f - t) * tek);
            karartma.color = new Color(0, 0, 0, Mathf.Clamp01(1f - kenar / 0.25f) * 0.9f);
            float bant = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(gecen / 0.5f)) * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(od.AraSahneKalan / 0.5f));
            ustBant.sizeDelta = new Vector2(0f, 120f * bant);
            altBant.sizeDelta = new Vector2(0f, 120f * bant);

            Bolum b = Bolum.Get(od.BolumNo.Value);
            baslik.text = $"BÖLÜM {od.BolumNo.Value + 1}  ·  {b.Ad.ToUpper()}";
            baslik.color = new Color(1, 1, 1, Mathf.Clamp01(gecen / 0.6f) * Mathf.Clamp01((tek * 1.5f - gecen) / 0.6f + 1f));
            yazi.text = c.Yazi;
            Rol r = YerelGirdi.AktifRol;
            gec.text = (od.SunumModu.Value ? "SUNUM" : r == Rol.Kafa ? "SEN: KAFA (sayfa)" : r == Rol.Beden ? "SEN: BEDEN (oda)" : "") +
                       "      Geçmek için bir tuşa bas";
        }

        // ---------------- Arayüz ----------------
        void TuvalKur()
        {
            kok = new GameObject("AraSahne_Canvas");
            kok.transform.SetParent(transform, false);
            var c = kok.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 60;
            var olcek = kok.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;

            karartma = Ogeler<Image>(kok.transform, "Karartma");
            Tam(karartma.rectTransform);
            karartma.color = Color.clear;

            ustBant = Ogeler<Image>(kok.transform, "UstBant").rectTransform;
            ustBant.GetComponent<Image>().color = Color.black;
            ustBant.anchorMin = new Vector2(0, 1); ustBant.anchorMax = new Vector2(1, 1); ustBant.pivot = new Vector2(0.5f, 1f);
            ustBant.anchoredPosition = Vector2.zero; ustBant.sizeDelta = Vector2.zero;
            altBant = Ogeler<Image>(kok.transform, "AltBant").rectTransform;
            altBant.GetComponent<Image>().color = Color.black;
            altBant.anchorMin = new Vector2(0, 0); altBant.anchorMax = new Vector2(1, 0); altBant.pivot = new Vector2(0.5f, 0f);
            altBant.anchoredPosition = Vector2.zero; altBant.sizeDelta = Vector2.zero;

            baslik = Ogeler<Text>(ustBant, "Baslik");
            baslik.font = baslikFont; baslik.fontSize = 44; baslik.alignment = TextAnchor.MiddleCenter; baslik.color = Color.white;
            Yer(baslik.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 60), new Vector2(1400, 70));

            yazi = Ogeler<Text>(altBant, "Yazi");
            yazi.font = metinFont; yazi.fontSize = 34; yazi.alignment = TextAnchor.MiddleCenter; yazi.color = Color.white;
            Yer(yazi.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -62), new Vector2(1600, 70));

            gec = Ogeler<Text>(altBant, "Gec");
            gec.font = baslikFont; gec.fontSize = 20; gec.alignment = TextAnchor.MiddleRight; gec.color = new Color(1, 1, 1, 0.55f);
            Yer(gec.rectTransform, new Vector2(1f, 1f), new Vector2(-360, -104), new Vector2(680, 28));

            kok.SetActive(false);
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
