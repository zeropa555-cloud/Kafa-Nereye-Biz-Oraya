using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>
    /// Bütün arayüzü kodla kurar: ana menü (Online, LAN, Nasıl Oynanır, Ayarlar), lobi,
    /// oyun içi göstergeler, bölüm sonu ve oyun sonu ekranları.
    /// Menüde arka planda karakter canlı durur (KameraRig menü modu).
    /// </summary>
    public class Arayuz : MonoBehaviour
    {
        public static Arayuz I { get; private set; }
        public static string SonrakiMesaj; // sahne yeniden yüklenince gösterilecek hata

        [Header("Fontlar (sahne kurucu atar)")]
        public Font BaslikFont;
        public Font MetinFont;

        [Header("Menü görselleri (sahne kurucu atar)")]
        public Sprite LogoSprite;
        public Sprite IkonOnline, IkonLan, IkonSunum, IkonNasil, IkonAyar, IkonCikis, IkonGeri;

        // Renkler
        static readonly Color Koyu = new Color32(23, 24, 29, 255);
        static readonly Color KartRenk = new Color32(32, 34, 41, 235);
        static readonly Color Soluk = new Color32(170, 172, 180, 255);
        static readonly Color Hayalet = new Color32(255, 255, 255, 22);
        static readonly Color Sari = new Color32(255, 213, 74, 255);
        /// <summary>Oyun içi paneller: mat koyu, açık defter sayfasının üstünde de yazı okunsun.</summary>
        static readonly Color HudPanel = new Color32(18, 19, 24, 238);

        const float LogoX = 410f, LogoY = -170f;
        Font baslikFont, metinFont;
        Image ortakCerceve;
        Text ortakBaslik;
        Sprite yuvarlak, vinyet;
        RectTransform menuPanel;
        float menuPanelGenislik = 740f;
        RectTransform kok;

        // Ekranlar
        GameObject menu, lobi, hud, bolumSonu, oyunSonu, hataPanel;
        GameObject sAna, sOnline, sLan, sNasil, sAyar, sSunum, sKarakter;
        Button[] govdeBtn, kulaklikBtn, kalemBtn, aksesuarBtn;
        Image hizliMesajArka, hizliMesajSerit;
        Text hizliMesajYazi;
        float hizliMesajZamani = -10f;
        Text lobiBolum;
        Button[] lanOdaButon = new Button[4];
        Text lanAraniyor;
        // Arkadaşlar
        class ArkSatir { public GameObject Go; public Text Ad; public Button A, B; }
        ArkSatir[] menuArk = new ArkSatir[4], lobiArk = new ArkSatir[5];
        Text arkAdim, arkDurum, lobiArkBaslik;
        InputField arkAdGirdi, arkEkleGirdi;
        GameObject lobiArkPanel, davetPanel;
        Text davetYazi;
        int arkSurum = -1;
        float arkYenile;
        float sonLanYenile;
        Button lobiBolumGeri, lobiBolumIleri;
        GameObject aktifSayfa;
        float sayfaZamani;
        RectTransform logo;

        Text durumYazi, hataYazi, lanIpYazi;
        InputField kodGirdi, ipGirdi;

        // Ayarlar
        Text cozunurlukYazi, sesHud;
        Image sesHudArka;
        CanvasScaler olcek;

        // Lobi
        Text lobiKod, lobiKodEtiket, lobiAlt, hazirYazi;
        Image hazirArka;
        Button kopyalaBtn;
        RolKarti kafaKart, bedenKart;

        // HUD
        Text hudRol, hudKontroller, hudBolum, hudSure, hudIpucu, hudKafaGoz, hudSerbest;
        Image ipucuPanel, durumPanel;
        // Başarı bildirimi (ortada, kısa süre)
        Image bildirimArka;
        Text bildirimYazi;
        float bildirimZamani = -10f;
        // 1. bölüm görev listesi ilerlemesi (bu bilgisayarda tutulur)
        readonly bool[] gorevKafa = new bool[4], gorevBeden = new bool[4];
        int gorevBolum = -1;
        double gorevBaslangic = -1;
        bool kutuTutuldu;
        Image hudRolArka, nisangah;
        GameObject hudKontrolPanel;

        // Bölüm/oyun sonu
        Text bsBaslik, bsDetay, bsRol, osDetay;
        Button osYeniden;

        float toplamSure;
        int toplamDusme, toplamYildiz;
        GameObject duraklat;
        Button durLobiBtn;
        Image[] bsYildiz = new Image[3], lobiYildiz = new Image[3];
        Text bsYildizAciklama;
        static Sprite yildizSprite;
        float bolumSonuGosterimZamani = -100f;

        class RolKarti
        {
            public Image Arka, Serit, Cerceve;
            public Text Durum, HazirRozet;
            public GameObject HazirGo;
        }

        void Awake()
        {
            Ayarlar.KayitliCozunurluguUygula();
            I = this;
            var yedek = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            baslikFont = BaslikFont != null ? BaslikFont : yedek;
            metinFont = MetinFont != null ? MetinFont : yedek;
            yuvarlak = YuvarlakSprite();
            vinyet = VinyetSprite();
            Kur();
            gameObject.AddComponent<AraSahne>().Kur(baslikFont, metinFont); // bölüm başı ara sahneleri
            gameObject.AddComponent<Bitis>().Kur(baslikFont, metinFont);    // bütün bölümler bitince bitiş sahnesi
            Sayfa(sAna);
            if (!string.IsNullOrEmpty(SonrakiMesaj))
            {
                Hata(SonrakiMesaj);
                SonrakiMesaj = null;
            }
        }

        // =====================================================================
        // Kurulum
        // =====================================================================
        void Kur()
        {
            if (FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<InputSystemUIInputModule>();
            }

            var canvasGo = new GameObject("Arayuz_Canvas");
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            olcek = canvasGo.AddComponent<CanvasScaler>();
            olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1920, 1080);
            olcek.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            kok = canvasGo.GetComponent<RectTransform>();

            MenuKur();
            LobiKur();
            HudKur();
            BolumSonuKur();
            OyunSonuKur();
            DuraklatKur();
            sesHudArka = Kutu(kok, "SesDurumu", new Color(0.07f, 0.075f, 0.09f, 0.85f));
            sesHudArka.raycastTarget = false;
            Yerlestir(sesHudArka.rectTransform, new Vector2(0f, 0f), new Vector2(330, 40), new Vector2(620, 46));
            sesHud = Yazi(sesHudArka.transform, "", 21, Color.white, metinFont, TextAnchor.MiddleCenter);
            Tam(sesHud.gameObject);
            sesHudArka.gameObject.SetActive(false);
            HataKur();
            DavetKur();
        }

        // ---------------------------------------------------------------------
        // ANA MENÜ
        // ---------------------------------------------------------------------
        void MenuKur()
        {
            menu = Bos(kok, "Menu");
            Tam(menu);
            ArkaPlanKarartma(menu.transform);
            var panel = Kutu(menu.transform, "MenuPanel", new Color(0.08f, 0.085f, 0.1f, 0.93f));
            menuPanel = panel.rectTransform;
            Yerlestir(menuPanel, new Vector2(0, 1), new Vector2(430, -540), new Vector2(740, 980));
            Golge(panel, 10);
            // Panelin üstünde turuncu-mavi şerit (Kafa + Beden)
            var s1 = Kutu(panel.transform, "Serit_Kafa", Renkler.Kafa);
            s1.rectTransform.anchorMin = new Vector2(0f, 1f); s1.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            s1.rectTransform.pivot = new Vector2(0.5f, 1f);
            s1.rectTransform.offsetMin = new Vector2(28f, -10f); s1.rectTransform.offsetMax = new Vector2(-3f, -2f);
            var s2 = Kutu(panel.transform, "Serit_Beden", Renkler.Beden);
            s2.rectTransform.anchorMin = new Vector2(0.5f, 1f); s2.rectTransform.anchorMax = new Vector2(1f, 1f);
            s2.rectTransform.pivot = new Vector2(0.5f, 1f);
            s2.rectTransform.offsetMin = new Vector2(3f, -10f); s2.rectTransform.offsetMax = new Vector2(-28f, -2f);

            // Logo
            logo = Bos(menu.transform, "Logo").GetComponent<RectTransform>();
            if (LogoSprite != null)
            {
                Yerlestir(logo, new Vector2(0, 1), new Vector2(LogoX, LogoY), new Vector2(620, 235));
                var li = logo.gameObject.AddComponent<Image>();
                li.sprite = LogoSprite;
                li.preserveAspect = true;
                li.raycastTarget = false;
            }
            else
            {
                Yerlestir(logo, new Vector2(0, 1), new Vector2(LogoX, LogoY), new Vector2(620, 235));
                var l1 = Yazi(logo, "KAFA NEREYE", 84, Color.white, baslikFont, TextAnchor.LowerLeft);
                Yerlestir(l1.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -55), new Vector2(620, 110));
                Golge(l1, 5);
                var l2 = Yazi(logo, "BİZ ORAYA", 84, Renkler.Kafa, baslikFont, TextAnchor.UpperLeft);
                Yerlestir(l2.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -160), new Vector2(620, 110));
                Golge(l2, 5);
            }

            const float x = 400f;

            // --- Ana sayfa
            sAna = Sayfa("Ana");
            var alt = Yazi(sAna.transform, "Bir kafa, bir beden, iki dünya.", 28, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(alt.rectTransform, new Vector2(0, 1), new Vector2(x + 10, -335), new Vector2(580, 44));
            Buton(sAna.transform, "ONLINE OYNA", new Vector2(x, -420), new Vector2(560, 92), Renkler.Kafa, Koyu, () => Sayfa(sOnline), 38, null, IkonOnline);
            Buton(sAna.transform, "LAN'DA OYNA", new Vector2(x, -526), new Vector2(560, 92), Renkler.Beden, Koyu, () => Sayfa(sLan), 38, null, IkonLan);
            Buton(sAna.transform, "SUNUM MODU  ·  TEK KİŞİ", new Vector2(x, -632), new Vector2(560, 92), Sari, Koyu, () => Sayfa(sSunum), 32, null, IkonSunum);
            Buton(sAna.transform, "KARAKTER", new Vector2(x, -730), new Vector2(560, 78), Hayalet, Color.white, () => Sayfa(sKarakter), 30);
            Buton(sAna.transform, "NASIL OYNANIR?", new Vector2(x - 142, -818), new Vector2(276, 72), Hayalet, Color.white, () => Sayfa(sNasil), 24);
            Buton(sAna.transform, "AYARLAR", new Vector2(x + 142, -818), new Vector2(276, 72), Hayalet, Color.white, () => Sayfa(sAyar), 24);
            Buton(sAna.transform, "ÇIKIŞ", new Vector2(x - 170, -916), new Vector2(220, 62), Hayalet, Soluk, Application.Quit, 24, null, IkonCikis);

            // --- Online
            sOnline = Sayfa("Online");
            SayfaBasligi(sOnline.transform, "ONLINE", "İnternetten, iki ayrı bilgisayardan oynayın.", x);
            Buton(sOnline.transform, "ODA KUR", new Vector2(x, -580), new Vector2(560, 96), Renkler.Kafa, Koyu, () => AgBaglanti.I.OnlineKur(), 40);
            Ayrac(sOnline.transform, "ya da arkadaşının odasına katıl", new Vector2(x, -670));
            kodGirdi = Girdi(sOnline.transform, "ODA KODU", new Vector2(x, -750), new Vector2(560, 92), true);
            Buton(sOnline.transform, "KATIL", new Vector2(x, -860), new Vector2(560, 92), Renkler.Beden, Koyu, () => AgBaglanti.I.OnlineKatil(kodGirdi.text), 38);
            GeriButonu(sOnline.transform, x);
            // Sağ sütun: arkadaşlar (ad, ekleme, istekler, açık odalara tek tıkla katılma)
            var ab = Yazi(sOnline.transform, "ARKADAŞLAR", 40, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(ab.rectTransform, new Vector2(0, 1), new Vector2(900, -455), new Vector2(400, 60));
            arkAdim = Yazi(sOnline.transform, "", 22, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(arkAdim.rectTransform, new Vector2(0, 1), new Vector2(900, -500), new Vector2(400, 32));
            arkAdGirdi = Girdi(sOnline.transform, "Adını yaz", new Vector2(830, -555), new Vector2(260, 58), false);
            arkAdGirdi.textComponent.fontSize = 26; ((Text)arkAdGirdi.placeholder).fontSize = 22;
            Buton(sOnline.transform, "KAYDET", new Vector2(1035, -555), new Vector2(130, 58), Hayalet, Color.white,
                () => { Arkadaslar.I?.AdDegistir(arkAdGirdi.text); arkAdGirdi.text = ""; }, 22);
            arkEkleGirdi = Girdi(sOnline.transform, "Arkadaş adı: Ad#1234", new Vector2(830, -625), new Vector2(260, 58), false);
            arkEkleGirdi.textComponent.fontSize = 26; ((Text)arkEkleGirdi.placeholder).fontSize = 22;
            Buton(sOnline.transform, "EKLE", new Vector2(1035, -625), new Vector2(130, 58), Renkler.Kafa, Koyu,
                () => { Arkadaslar.I?.Ekle(arkEkleGirdi.text); arkEkleGirdi.text = ""; }, 24);
            for (int i = 0; i < menuArk.Length; i++)
                menuArk[i] = ArkSatirKur(sOnline.transform, new Vector2(900, -700 - i * 70), 400f);
            arkDurum = Yazi(sOnline.transform, "", 20, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(arkDurum.rectTransform, new Vector2(0, 1), new Vector2(900, -985), new Vector2(400, 50));

            // --- LAN
            sLan = Sayfa("Lan");
            SayfaBasligi(sLan.transform, "LAN", "Aynı ağdaki iki bilgisayar için. İnternet sorun çıkarırsa yedek yol.", x);
            Buton(sLan.transform, "ODA AÇ", new Vector2(x, -580), new Vector2(560, 96), Renkler.Kafa, Koyu, () => AgBaglanti.I.LanKur(), 40);
            lanIpYazi = Yazi(sLan.transform, "", 24, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(lanIpYazi.rectTransform, new Vector2(0, 1), new Vector2(x, -645), new Vector2(560, 36));
            Ayrac(sLan.transform, "ya da IP ile katıl", new Vector2(x, -690));
            ipGirdi = Girdi(sLan.transform, "Host'un IP adresi", new Vector2(x, -770), new Vector2(560, 92), false);
            Buton(sLan.transform, "KATIL", new Vector2(x, -880), new Vector2(560, 92), Renkler.Beden, Koyu, () => AgBaglanti.I.LanKatil(ipGirdi.text), 38);
            GeriButonu(sLan.transform, x);
            // Sağ sütun: ağda otomatik bulunan odalar (tek tıkla katıl)
            var lb = Yazi(sLan.transform, "AĞDAKİ ODALAR", 40, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(lb.rectTransform, new Vector2(0, 1), new Vector2(900, -455), new Vector2(400, 60));
            var la = Yazi(sLan.transform, "Aynı ağdaki açık odalar burada çıkar.", 22, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(la.rectTransform, new Vector2(0, 1), new Vector2(900, -505), new Vector2(400, 34));
            for (int i = 0; i < lanOdaButon.Length; i++)
            {
                lanOdaButon[i] = Buton(sLan.transform, "", new Vector2(900, -580 - i * 96), new Vector2(400, 84), Renkler.Beden, Koyu, () => { }, 26);
                lanOdaButon[i].gameObject.SetActive(false);
            }
            lanAraniyor = Yazi(sLan.transform, "Ağ taranıyor...", 26, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(lanAraniyor.rectTransform, new Vector2(0, 1), new Vector2(900, -640), new Vector2(400, 60));

            // --- Sunum modu: bölüm seç (sunumda istediğin bölümü doğrudan göster)
            sSunum = Sayfa("Sunum");
            SayfaBasligi(sSunum.transform, "SUNUM MODU", "Tek kişi iki karakteri Tab ile değiştirerek oynar.", x);
            var bolumYazi = Yazi(sSunum.transform, "Hangi bölümden başlansın?", 24, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(bolumYazi.rectTransform, new Vector2(0, 1), new Vector2(x + 10, -560), new Vector2(560, 36));
            int bs = Bolum.Sayi;
            // İki sütun, sütun başına en çok 5 bölüm (sayfa geniş açılır)
            int satir = Mathf.Max(1, Mathf.CeilToInt(bs / 2f));
            float aralik = Mathf.Min(96f, 300f / Mathf.Max(1, satir - 1)), boy = Mathf.Min(84f, aralik - 12f);
            for (int i = 0; i < bs; i++)
            {
                int no = i;
                float sx = i < satir ? 355f : 855f;
                float sy = -615f - (i % satir) * aralik;
                Buton(sSunum.transform, $"{i + 1}  ·  {Bolum.Get(i).Ad.ToUpper()}", new Vector2(sx, sy), new Vector2(470, boy),
                    i == 0 ? Sari : Hayalet, i == 0 ? Koyu : Color.white, () => AgBaglanti.I.SunumBaslat(no), boy > 70 ? 28 : 24);
            }
            GeriButonu(sSunum.transform, x, -995);

            // --- Nasıl oynanır
            sNasil = Sayfa("Nasil");
            SayfaBasligi(sNasil.transform, "NASIL OYNANIR?", "Biriniz defter sayfasında (2D), diğeriniz gerçek odada (3D).", x);
            KontrolKarti(sNasil.transform, new Vector2(355, -745), Renkler.Kafa, "KAFA", "2D · SAYFA",
                "A / D  ·  yürü\nSpace  ·  zıpla\nSol tık sürükle  ·  kalemle çiz\nSağ tık / Q  ·  işaret (ping)\nŞalter  ·  odanın kapısını açar\n\n<color=#FFD54A>Sahte camları sadece sen görürsün.</color>");
            KontrolKarti(sNasil.transform, new Vector2(855, -745), Renkler.Beden, "BEDEN", "3D · ODA",
                "W A S D  ·  yürü     Fare  ·  bak\nSpace  ·  zıpla     C  ·  eğil\nSol tık  ·  kutuyu tut / bırak\nF  ·  sabitle     E  ·  fırlat\nIşıktaki kutu sayfaya gölge düşürür.\n\n<color=#FFD54A>Gizli platformları sadece sen görürsün.</color>");
            var kural = Yazi(sNasil.transform,
                "<color=#FFD54A>Sağ üstteki pencere</color> ortağının dünyasını gösterir. İkiniz de kendi çıkışınıza varınca\nbölüm biter. Her bölümden sonra <b>roller değişir</b>.",
                21, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(kural.rectTransform, new Vector2(0, 1), new Vector2(605, -990), new Vector2(1000, 58));
            // GERİ, sayfa geniş olduğu için sağ üstte (kartların ve yazının üstüne binmesin)
            Buton(sNasil.transform, "GERİ", new Vector2(1060, -455), new Vector2(180, 60), Hayalet, Soluk, () => Sayfa(sAna), 24, null, IkonGeri);

            // --- Ayarlar
            sAyar = Sayfa("Ayar");
            SayfaBasligi(sAyar.transform, "AYARLAR", "Ayarlar bu bilgisayarda kaydedilir.", x);
            // Sol kart: ses ve fare
            AyarKarti(sAyar.transform, "SES VE FARE", Renkler.Kafa, new Vector2(400, -707), new Vector2(580, 330));
            Kaydirici(sAyar.transform, "Müzik", new Vector2(400, -625), Ayarlar.Muzik, v => Ayarlar.Muzik = v, 520f);
            Kaydirici(sAyar.transform, "Efektler", new Vector2(400, -712), Ayarlar.Efekt, v => Ayarlar.Efekt = v, 520f);
            Kaydirici(sAyar.transform, "Fare hassasiyeti", new Vector2(400, -799), Mathf.InverseLerp(0.03f, 0.3f, Ayarlar.Fare),
                v => Ayarlar.Fare = Mathf.Lerp(0.03f, 0.3f, v), 520f);
            var ayarNotu = Yazi(sAyar.transform, "Ayarların bu bilgisayarda saklanır.", 18, Soluk, metinFont, TextAnchor.MiddleRight);
            Yerlestir(ayarNotu.rectTransform, new Vector2(0, 1), new Vector2(400, -895), new Vector2(560, 28));

            // Sağ üst kart: sesli sohbet
            AyarKarti(sAyar.transform, "SESLİ SOHBET", Renkler.Beden, new Vector2(910, -652), new Vector2(390, 220));
            Anahtar(sAyar.transform, "Sesli sohbet", new Vector2(910, -625), 350f, () => Ayarlar.SesliSohbet, () => Ayarlar.SesliSohbet = !Ayarlar.SesliSohbet);
            Anahtar(sAyar.transform, "Bas-konuş (V)", new Vector2(910, -683), 350f, () => Ayarlar.BasKonus, () => Ayarlar.BasKonus = !Ayarlar.BasKonus);
            var sesYardim = Yazi(sAyar.transform, "<b>T</b> tuşu mikrofonu kapatıp açar. İnternet gerekir.", 18, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(sesYardim.rectTransform, new Vector2(0, 1), new Vector2(910, -732), new Vector2(350, 28));

            // Sağ alt kart: ekran
            AyarKarti(sAyar.transform, "EKRAN", Sari, new Vector2(910, -860), new Vector2(390, 160));
            Anahtar(sAyar.transform, "Tam ekran", new Vector2(910, -833), 350f, () => Ayarlar.TamEkran, () => Ayarlar.TamEkran = !Ayarlar.TamEkran);
            var czEtiket = Yazi(sAyar.transform, "Çözünürlük", 24, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(czEtiket.rectTransform, new Vector2(0, 1), new Vector2(910, -891), new Vector2(350, 44));
            var cz = Buton(sAyar.transform, "", new Vector2(1010, -891), new Vector2(150, 42), new Color(1f, 1f, 1f, 0.12f), Color.white, CozunurlukDegistir, 20);
            cozunurlukYazi = cz.GetComponentInChildren<Text>();
            GeriButonu(sAyar.transform, x);
            TamEkranYaz();

            // --- Karakter: renk ve aksesuar (sağdaki karakterde canlı görünür)
            sKarakter = Sayfa("Karakter");
            SayfaBasligi(sKarakter.transform, "KARAKTER", "Seçimin oyunda ortağına da görünür.", x);
            KarakterEtiketi("GÖVDE RENGİ", -552, x);
            govdeBtn = new Button[Gorunum.GovdeRenkleri.Length];
            for (int i = 0; i < govdeBtn.Length; i++)
            {
                int no = i;
                govdeBtn[i] = RenkKutusu(sKarakter.transform, new Vector2(x - 245 + i * 70, -598), Gorunum.GovdeRenkleri[i], () =>
                {
                    int k = Ayarlar.Gorunum;
                    Ayarlar.Gorunum = Gorunum.Kod(no, Gorunum.Kulaklik(k), Gorunum.Aksesuar(k), Gorunum.Kalem(k));
                    KarakterSecimiYenile();
                });
            }
            KarakterEtiketi("KULAKLIK", -647, x);
            kulaklikBtn = new Button[Gorunum.KulaklikRenkleri.Length];
            for (int i = 0; i < kulaklikBtn.Length; i++)
            {
                int no = i;
                kulaklikBtn[i] = RenkKutusu(sKarakter.transform, new Vector2(x - 245 + i * 70, -693), Gorunum.KulaklikRenkleri[i], () =>
                {
                    int k = Ayarlar.Gorunum;
                    Ayarlar.Gorunum = Gorunum.Kod(Gorunum.Govde(k), no, Gorunum.Aksesuar(k), Gorunum.Kalem(k));
                    KarakterSecimiYenile();
                });
            }
            KarakterEtiketi("KALEM RENGİ  ·  KAFA'yken çizgilerin bu renkte", -742, x);
            kalemBtn = new Button[Gorunum.KalemRenkleri.Length];
            for (int i = 0; i < kalemBtn.Length; i++)
            {
                int no = i;
                kalemBtn[i] = RenkKutusu(sKarakter.transform, new Vector2(x - 245 + i * 70, -788), Gorunum.KalemRenkleri[i], () =>
                {
                    int k = Ayarlar.Gorunum;
                    Ayarlar.Gorunum = Gorunum.Kod(Gorunum.Govde(k), Gorunum.Kulaklik(k), Gorunum.Aksesuar(k), no);
                    KarakterSecimiYenile();
                });
            }
            KarakterEtiketi("AKSESUAR", -837, x);
            aksesuarBtn = new Button[Gorunum.AksesuarAdlari.Length];
            for (int i = 0; i < aksesuarBtn.Length; i++)
            {
                int no = i;
                aksesuarBtn[i] = Buton(sKarakter.transform, Gorunum.AksesuarAdlari[i].ToUpper(), new Vector2(x - 228 + i * 114, -883), new Vector2(104, 56),
                    Hayalet, Color.white, () =>
                    {
                        int k = Ayarlar.Gorunum;
                        Ayarlar.Gorunum = Gorunum.Kod(Gorunum.Govde(k), Gorunum.Kulaklik(k), no, Gorunum.Kalem(k));
                        KarakterSecimiYenile();
                    }, 18);
            }
            GeriButonu(sKarakter.transform, x);
            KarakterSecimiYenile();

            // Alt bilgi
            durumYazi = Yazi(menu.transform, "", 22, Sari, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(durumYazi.rectTransform, new Vector2(0, 0), new Vector2(535, 110), new Vector2(310, 64)); // GERİ'nin sağında, sol sütunda
            var surum = Yazi(menu.transform, "Beykent Üniversitesi  ·  Dijital Oyun Tasarımı  ·  Revize sürüm", 20, new Color(1, 1, 1, 0.7f), metinFont, TextAnchor.MiddleRight);
            Yerlestir(surum.rectTransform, new Vector2(1, 0), new Vector2(-470, 40), new Vector2(900, 30));
        }

        GameObject Sayfa(string ad)
        {
            var go = Bos(menu.transform, "Sayfa_" + ad);
            Tam(go);
            go.AddComponent<CanvasGroup>();
            go.SetActive(false);
            return go;
        }

        void Sayfa(GameObject s)
        {
            if (aktifSayfa != null) aktifSayfa.SetActive(false);
            aktifSayfa = s;
            s.SetActive(true);
            sayfaZamani = Time.unscaledTime;
            var cg = s.GetComponent<CanvasGroup>();
            if (cg) cg.alpha = 0f;
            if (s == sLan && lanIpYazi) lanIpYazi.text = "Senin IP adresin: " + AgBaglanti.YerelIpler();
            if (s == sAyar) TamEkranYaz();
            menuPanelGenislik = s == sNasil || s == sLan || s == sSunum || s == sOnline || s == sAyar ? 1120f : 740f;
            if (s == sOnline) arkSurum = -1;
            if (s == sOnline && kodGirdi != null && string.IsNullOrEmpty(kodGirdi.text))
                kodGirdi.text = PlayerPrefs.GetString("kn_sonkod", ""); // son katıldığın oda kodu
            Durum("");
        }

        void SayfaBasligi(Transform t, string baslik, string aciklama, float x)
        {
            var b = Yazi(t, baslik, 54, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(b.rectTransform, new Vector2(0, 1), new Vector2(x + 160, -455), new Vector2(880, 70));
            var a = Yazi(t, aciklama, 24, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(a.rectTransform, new Vector2(0, 1), new Vector2(x + 160, -505), new Vector2(880, 36));
        }

        void GeriButonu(Transform t, float x, float y = -970)
        {
            Buton(t, "GERİ", new Vector2(x - 170, y), new Vector2(220, 62), Hayalet, Soluk, () => Sayfa(sAna), 24, null, IkonGeri);
        }

        void Ayrac(Transform t, string s, Vector2 konum)
        {
            var y = Yazi(t, "—  " + s + "  —", 22, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(y.rectTransform, new Vector2(0, 1), konum, new Vector2(560, 34));
        }

        void KontrolKarti(Transform t, Vector2 konum, Color renk, string ad, string cihaz, string metin)
        {
            var kart = Kutu(t, "Kart_" + ad, KartRenk);
            Yerlestir(kart.rectTransform, new Vector2(0, 1), konum, new Vector2(470, 420));
            Golge(kart, 8);
            var serit = Kutu(kart.transform, "Serit", renk);
            Yerlestir(serit.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -45), new Vector2(470, 90));
            var a = Yazi(serit.transform, ad, 44, Koyu, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(a.rectTransform, new Vector2(0, 0.5f), new Vector2(170, 0), new Vector2(300, 60));
            var c = Yazi(serit.transform, cihaz, 22, new Color(0, 0, 0, 0.6f), baslikFont, TextAnchor.MiddleRight);
            Yerlestir(c.rectTransform, new Vector2(1, 0.5f), new Vector2(-110, 0), new Vector2(180, 40));
            var m = Yazi(kart.transform, metin, 21, Color.white, metinFont, TextAnchor.UpperLeft);
            m.lineSpacing = 1.12f;
            Yerlestir(m.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -260), new Vector2(432, 300));
        }

        readonly System.Collections.Generic.List<System.Action> anahtarYenile = new System.Collections.Generic.List<System.Action>();

        void KarakterEtiketi(string s, float y, float x)
        {
            var e = Yazi(sKarakter.transform, s, 20, Soluk, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(e.rectTransform, new Vector2(0, 1), new Vector2(x, y), new Vector2(560, 30));
        }

        Button RenkKutusu(Transform t, Vector2 konum, Color renk, UnityEngine.Events.UnityAction tik)
        {
            var b = Buton(t, "", konum, new Vector2(56, 56), renk, Koyu, tik, 18);
            var o = b.gameObject.AddComponent<Outline>();
            o.effectColor = Color.white;
            o.effectDistance = new Vector2(4f, -4f);
            o.enabled = false;
            return b;
        }

        void KarakterSecimiYenile()
        {
            int k = Ayarlar.Gorunum;
            for (int i = 0; i < govdeBtn.Length; i++) SeciliIsaretle(govdeBtn[i], i == Gorunum.Govde(k));
            for (int i = 0; i < kulaklikBtn.Length; i++) SeciliIsaretle(kulaklikBtn[i], i == Gorunum.Kulaklik(k));
            for (int i = 0; i < kalemBtn.Length; i++) SeciliIsaretle(kalemBtn[i], i == Gorunum.Kalem(k));
            for (int i = 0; i < aksesuarBtn.Length; i++)
            {
                bool sec = i == Gorunum.Aksesuar(k);
                aksesuarBtn[i].GetComponent<Image>().color = sec ? Sari : Hayalet;
                aksesuarBtn[i].GetComponentInChildren<Text>().color = sec ? Koyu : Color.white;
            }
        }

        static void SeciliIsaretle(Button b, bool sec)
        {
            b.GetComponent<Outline>().enabled = sec;
            b.transform.localScale = Vector3.one * (sec ? 1.12f : 1f);
        }

        // ---------------------------------------------------------------------
        // HIZLI MESAJ (1-4)
        // ---------------------------------------------------------------------
        void HizliMesajKur()
        {
            hizliMesajArka = Kutu(hud.transform, "HizliMesaj", HudPanel);
            hizliMesajArka.raycastTarget = false;
            Yerlestir(hizliMesajArka.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -262), new Vector2(560, 64));
            Golge(hizliMesajArka, 6);
            hizliMesajSerit = Kutu(hizliMesajArka.transform, "Serit", Renkler.Kafa);
            hizliMesajSerit.raycastTarget = false;
            Yerlestir(hizliMesajSerit.rectTransform, new Vector2(0f, 0.5f), new Vector2(5, 0), new Vector2(10, 64));
            hizliMesajYazi = Yazi(hizliMesajArka.transform, "", 30, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Tam(hizliMesajYazi.gameObject);
            hizliMesajArka.gameObject.SetActive(false);
        }

        public void HizliMesajGoster(Rol gonderen, int no)
        {
            if (hizliMesajArka == null || no < 0 || no >= Ayar.HizliMesajlar.Length) return;
            Color renk = Renkler.Of(gonderen);
            bool ben = OyunDurumu.I != null && !OyunDurumu.I.SunumModu.Value && OyunDurumu.I.YerelRol == gonderen;
            hizliMesajYazi.text = $"<color={Renkler.Hex(gonderen)}>{(ben ? "SEN" : Renkler.Ad(gonderen))}:</color>  {Ayar.HizliMesajlar[no]}";
            hizliMesajSerit.color = renk;
            hizliMesajZamani = Time.unscaledTime;
            if (!ben) SesYonetici.Cal(Ses.Tik);
        }

        void HizliMesajGuncelle()
        {
            if (hizliMesajArka == null) return;
            float t = Time.unscaledTime - hizliMesajZamani;
            bool goster = t < 2.6f;
            if (hizliMesajArka.gameObject.activeSelf != goster) hizliMesajArka.gameObject.SetActive(goster);
            if (!goster) return;
            float giris = Mathf.Clamp01(t / 0.15f);
            hizliMesajArka.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1f, 1f - Mathf.Pow(1f - giris, 3f));
        }

        /// <summary>Ayarlar sayfasında başlıklı, sol kenarı renkli kart.</summary>
        void AyarKarti(Transform t, string baslik, Color renk, Vector2 merkez, Vector2 boyut)
        {
            var k = Kutu(t, "Kart_" + baslik, new Color(1f, 1f, 1f, 0.045f));
            k.raycastTarget = false;
            Yerlestir(k.rectTransform, new Vector2(0, 1), merkez, boyut);
            var serit = Kutu(k.transform, "Serit", renk);
            serit.raycastTarget = false;
            Yerlestir(serit.rectTransform, new Vector2(0f, 0.5f), new Vector2(3, 0), new Vector2(6, boyut.y));
            var b = Yazi(k.transform, baslik, 20, renk, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(b.rectTransform, new Vector2(0f, 1f), new Vector2(boyut.x / 2f + 6f, -24), new Vector2(boyut.x - 40, 30));
        }

        /// <summary>Solda etiket, sağda AÇIK/KAPALI anahtarı olan satır.</summary>
        void Anahtar(Transform t, string etiket, Vector2 merkez, float gen, System.Func<bool> deger, System.Action degistir)
        {
            var e = Yazi(t, etiket, 24, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(e.rectTransform, new Vector2(0, 1), merkez, new Vector2(gen, 44));
            Button b = null;
            b = Buton(t, "", new Vector2(merkez.x + gen / 2f - 55f, merkez.y), new Vector2(110, 42), Hayalet, Color.white, () =>
            {
                degistir();
                foreach (var y in anahtarYenile) y();
            }, 20);
            var yazi = b.GetComponentInChildren<Text>();
            var arka = b.GetComponent<Image>();
            anahtarYenile.Add(() =>
            {
                bool acik = deger();
                yazi.text = acik ? "AÇIK" : "KAPALI";
                yazi.color = acik ? Koyu : Soluk;
                arka.color = acik ? (Color)new Color32(80, 214, 120, 255) : new Color(1f, 1f, 1f, 0.1f);
            });
            anahtarYenile[anahtarYenile.Count - 1]();
        }

        void TamEkranYaz()
        {
            foreach (var y in anahtarYenile) y();
            if (cozunurlukYazi) cozunurlukYazi.text = $"{Screen.width} × {Screen.height}";
        }

        /// <summary>Ekranın desteklediği çözünürlükler arasında sırayla geçer.</summary>
        void CozunurlukDegistir()
        {
            var liste = Ayarlar.Cozunurlukler();
            if (liste.Count == 0) return;
            int i = liste.FindIndex(v => v.x == Screen.width && v.y == Screen.height);
            var yeni = liste[(i + 1) % liste.Count];
            Ayarlar.Cozunurluk = yeni;
            if (cozunurlukYazi) cozunurlukYazi.text = $"{yeni.x} × {yeni.y}"; // Screen bir sonraki karede güncellenir
        }

        // ---------------------------------------------------------------------
        // LOBİ
        // ---------------------------------------------------------------------
        void LobiKur()
        {
            lobi = Bos(kok, "Lobi");
            Tam(lobi);
            ArkaPlanKarartma(lobi.transform);

            var b = Yazi(lobi.transform, "LOBİ", 72, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(b.rectTransform, new Vector2(0, 1), new Vector2(400, -110), new Vector2(560, 90));
            Golge(b, 4);

            // Oda kodu çipi
            var cip = Kutu(lobi.transform, "KodCip", KartRenk);
            Yerlestir(cip.rectTransform, new Vector2(0, 1), new Vector2(520, -215), new Vector2(800, 96));
            lobiKodEtiket = Yazi(cip.transform, "ODA KODU", 20, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(lobiKodEtiket.rectTransform, new Vector2(0, 0.5f), new Vector2(150, 0), new Vector2(240, 40));
            lobiKod = Yazi(cip.transform, "", 46, Renkler.Kafa, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(lobiKod.rectTransform, new Vector2(0, 0.5f), new Vector2(590, 0), new Vector2(560, 70));
            kopyalaBtn = Buton(cip.transform, "KOPYALA", new Vector2(-95, 0), new Vector2(160, 60), Hayalet, Color.white, KoduKopyala, 22, new Vector2(1, 0.5f));

            // Başlangıç bölümü seçici (odayı kuran değiştirir; geçilen bölümler açılır)
            var bc = Kutu(lobi.transform, "BolumCip", KartRenk);
            Yerlestir(bc.rectTransform, new Vector2(0, 1), new Vector2(1240, -215), new Vector2(560, 96));
            var be = Yazi(bc.transform, "BAŞLANGIÇ BÖLÜMÜ", 18, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(be.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(400, 26));
            lobiBolum = Yazi(bc.transform, "", 32, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(lobiBolum.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(380, 50));
            for (int i = 0; i < 3; i++)
                lobiYildiz[i] = YildizResmi(bc.transform, new Vector2(0f, 1f), new Vector2(102 + i * 26, -19), 22f);
            lobiBolumGeri = Buton(bc.transform, "<", new Vector2(50, 0), new Vector2(64, 64), Hayalet, Color.white,
                () => OyunDurumu.I.BolumSecRpc(OyunDurumu.I.SeciliBolum.Value - 1), 34, new Vector2(0, 0.5f));
            lobiBolumIleri = Buton(bc.transform, ">", new Vector2(-50, 0), new Vector2(64, 64), Hayalet, Color.white,
                () => OyunDurumu.I.BolumSecRpc(OyunDurumu.I.SeciliBolum.Value + 1), 34, new Vector2(1, 0.5f));

            kafaKart = RolKartiKur(new Vector2(400, -590), Rol.Kafa, "KAFA", "2D · SAYFA",
                "Defter sayfasında yürür, zıplar\nKalemle köprü çizer\nŞalterle odanın kapısını açar\nSahte camları görür");
            bedenKart = RolKartiKur(new Vector2(960, -590), Rol.Beden, "BEDEN", "3D · ODA",
                "Gerçek odada yürür, zıplar\nKutuları taşır, fırlatır\nGölgeyle sayfaya basamak kurar\nGizli platformları görür");

            var hz = Buton(lobi.transform, "HAZIR", new Vector2(680, -915), new Vector2(1080, 100), Color.white, Koyu, () => OyunDurumu.I.HazirRpc(), 42);
            hazirYazi = hz.GetComponentInChildren<Text>();
            hazirArka = hz.GetComponent<Image>();

            lobiAlt = Yazi(lobi.transform, "", 24, Color.white, metinFont, TextAnchor.MiddleCenter);
            Golge(lobiAlt, 2);
            Yerlestir(lobiAlt.rectTransform, new Vector2(0, 1), new Vector2(680, -1000), new Vector2(1080, 40));

            // Sağda: çevrimiçi arkadaşları odaya çağır (online odayı kuran görür)
            var lp = Kutu(lobi.transform, "ArkadasCagir", KartRenk);
            lobiArkPanel = lp.gameObject;
            Yerlestir(lp.rectTransform, new Vector2(0, 1), new Vector2(1560, -590), new Vector2(480, 476));
            Golge(lp, 8);
            lobiArkBaslik = Yazi(lp.transform, "ARKADAŞINI ÇAĞIR", 28, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(lobiArkBaslik.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -45), new Vector2(440, 76));
            for (int i = 0; i < lobiArk.Length; i++)
                lobiArk[i] = ArkSatirKur(lp.transform, new Vector2(240, -105 - i * 72), 440f);

            Buton(lobi.transform, "AYRIL", new Vector2(-150, -70), new Vector2(200, 64), Hayalet, Soluk, () => AgBaglanti.I.Ayril(), 26, new Vector2(1, 1));
        }

        RolKarti RolKartiKur(Vector2 konum, Rol rol, string ad, string cihaz, string yetenekler)
        {
            var k = new RolKarti();
            Color renk = Renkler.Of(rol);

            k.Cerceve = Kutu(lobi.transform, "Cerceve_" + ad, new Color(renk.r, renk.g, renk.b, 0f));
            k.Cerceve.raycastTarget = false;
            Yerlestir(k.Cerceve.rectTransform, new Vector2(0, 1), konum, new Vector2(536, 476));

            var btn = Buton(lobi.transform, "", konum, new Vector2(520, 460), KartRenk, Color.white,
                () => OyunDurumu.I.KoltukSecRpc((byte)rol), 20);
            Destroy(btn.GetComponentInChildren<Text>().gameObject);
            k.Arka = btn.GetComponent<Image>();
            Golge(k.Arka, 8);

            k.Serit = Kutu(btn.transform, "Serit", renk);
            k.Serit.raycastTarget = false;
            Yerlestir(k.Serit.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -60), new Vector2(520, 120));
            var a = Yazi(k.Serit.transform, ad, 60, Koyu, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(a.rectTransform, new Vector2(0, 0.5f), new Vector2(180, 0), new Vector2(320, 80));
            var c = Yazi(k.Serit.transform, cihaz, 24, new Color(0, 0, 0, 0.6f), baslikFont, TextAnchor.MiddleRight);
            Yerlestir(c.rectTransform, new Vector2(1, 0.5f), new Vector2(-115, 0), new Vector2(190, 40));

            var y = Yazi(btn.transform, yetenekler, 26, Color.white, metinFont, TextAnchor.UpperLeft);
            y.lineSpacing = 1.2f;
            Yerlestir(y.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -230), new Vector2(450, 200));

            k.Durum = Yazi(btn.transform, "", 30, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(k.Durum.rectTransform, new Vector2(0.5f, 0f), new Vector2(-30, 50), new Vector2(390, 50));

            var rozet = Kutu(btn.transform, "Hazir", new Color32(80, 214, 120, 255));
            rozet.raycastTarget = false;
            Yerlestir(rozet.rectTransform, new Vector2(1, 0), new Vector2(-95, 50), new Vector2(150, 50));
            k.HazirRozet = Yazi(rozet.transform, "HAZIR", 24, Koyu, baslikFont, TextAnchor.MiddleCenter);
            Tam(k.HazirRozet.gameObject);
            k.HazirGo = rozet.gameObject;
            return k;
        }

        void KoduKopyala()
        {
            var ag = AgBaglanti.I;
            string s = ag != null && !ag.LanModu && ag.OdaKodu.Length > 0 ? ag.OdaKodu : AgBaglanti.YerelIpler();
            GUIUtility.systemCopyBuffer = s;
            kopyalaBtn.GetComponentInChildren<Text>().text = "KOPYALANDI";
            CancelInvoke(nameof(KopyalaSifirla));
            Invoke(nameof(KopyalaSifirla), 1.5f);
        }

        void KopyalaSifirla() { kopyalaBtn.GetComponentInChildren<Text>().text = "KOPYALA"; }

        // ---------------------------------------------------------------------
        // OYUN İÇİ
        // ---------------------------------------------------------------------
        void HudKur()
        {
            hud = Bos(kok, "Hud");
            Tam(hud);

            hudRolArka = Kutu(hud.transform, "Rol", Renkler.Kafa);
            Yerlestir(hudRolArka.rectTransform, new Vector2(0, 1), new Vector2(190, -60), new Vector2(320, 76));
            Golge(hudRolArka, 4);
            hudRol = Yazi(hudRolArka.transform, "", 36, Koyu, baslikFont, TextAnchor.MiddleCenter);
            Tam(hudRol.gameObject);

            var kp = Kutu(hud.transform, "KontrolPanel", HudPanel);
            hudKontrolPanel = kp.gameObject;
            Yerlestir(kp.rectTransform, new Vector2(0, 1), new Vector2(375, -290), new Vector2(690, 340));
            hudKontroller = Yazi(kp.transform, "", 22, Color.white, metinFont, TextAnchor.UpperLeft);
            hudKontroller.lineSpacing = 1.15f;
            Yerlestir(hudKontroller.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(650, 310));

            var bp = Kutu(hud.transform, "BolumPanel", HudPanel);
            Yerlestir(bp.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -62), new Vector2(760, 96));
            hudBolum = Yazi(bp.transform, "", 30, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(hudBolum.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -32), new Vector2(740, 44));
            hudSure = Yazi(bp.transform, "", 24, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(hudSure.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 24), new Vector2(740, 36));

            ipucuPanel = Kutu(hud.transform, "IpucuPanel", HudPanel);
            // Sağ alttaki AYRIL butonuyla çakışmasın diye biraz sola kaydırılmış
            Yerlestir(ipucuPanel.rectTransform, new Vector2(0.5f, 0f), new Vector2(-60, 72), new Vector2(1440, 100));
            hudIpucu = Yazi(ipucuPanel.transform, "", 26, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(hudIpucu.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1390, 90));

            durumPanel = Kutu(hud.transform, "DurumPanel", HudPanel);
            // Ortadaki bölüm paneline (x 580..1340) değmesin: sağda 1370..1890 arası
            Yerlestir(durumPanel.rectTransform, new Vector2(1, 1), new Vector2(-290, -62), new Vector2(520, 96));
            hudKafaGoz = Yazi(durumPanel.transform, "", 24, Renkler.Kafa, baslikFont, TextAnchor.MiddleRight);
            Yerlestir(hudKafaGoz.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(486, 86));

            bildirimArka = Kutu(hud.transform, "Bildirim", Renkler.Kafa);
            Yerlestir(bildirimArka.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -175), new Vector2(900, 70));
            Golge(bildirimArka, 6);
            bildirimYazi = Yazi(bildirimArka.transform, "", 30, Koyu, baslikFont, TextAnchor.MiddleCenter);
            Tam(bildirimYazi.gameObject);
            bildirimArka.gameObject.SetActive(false);
            HizliMesajKur();

            hudSerbest = Yazi(hud.transform, "İmleç serbest  ·  oyuna dönmek için Esc", 30, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Golge(hudSerbest, 2);
            Yerlestir(hudSerbest.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(1000, 50));

            var n = new GameObject("Nisangah", typeof(RectTransform), typeof(Image));
            n.transform.SetParent(hud.transform, false);
            nisangah = n.GetComponent<Image>();
            nisangah.sprite = yuvarlak;
            nisangah.raycastTarget = false;
            Yerlestir(n.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12, 12));

            // Ortak penceresi çerçevesi (kamera görüntüsü KameraRig.OrtakAlan'da)
            var oc = new GameObject("OrtakCerceve", typeof(RectTransform), typeof(Image));
            oc.transform.SetParent(hud.transform, false);
            ortakCerceve = oc.GetComponent<Image>();
            ortakCerceve.sprite = yuvarlak;
            ortakCerceve.type = Image.Type.Sliced;
            ortakCerceve.fillCenter = false;
            ortakCerceve.raycastTarget = false;
            var ort = oc.GetComponent<RectTransform>();
            var alan = KameraRig.OrtakAlan;
            ort.anchorMin = new Vector2(alan.xMin, alan.yMin);
            ort.anchorMax = new Vector2(alan.xMax, alan.yMax);
            ort.offsetMin = new Vector2(-6, -6);
            ort.offsetMax = new Vector2(6, 6);
            var etiket = Kutu(oc.transform, "Etiket", HudPanel);
            var er = etiket.rectTransform;
            er.anchorMin = er.anchorMax = new Vector2(0, 1);
            er.pivot = new Vector2(0, 0);
            er.anchoredPosition = new Vector2(0, 6);
            er.sizeDelta = new Vector2(300, 40);
            ortakBaslik = Yazi(etiket.transform, "", 22, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Tam(ortakBaslik.gameObject);

            Buton(hud.transform, "AYRIL", new Vector2(-110, 50), new Vector2(170, 56), HudPanel, Soluk,
                () => AgBaglanti.I.Ayril(), 22, new Vector2(1, 0));
        }

        void BolumSonuKur()
        {
            bolumSonu = Bos(kok, "BolumSonu");
            Tam(bolumSonu);
            var ark = Kutu(bolumSonu.transform, "Karartma", new Color(0.05f, 0.05f, 0.07f, 0.6f));
            ark.sprite = null;
            Tam(ark.gameObject);
            var kart = Kutu(bolumSonu.transform, "Kart", KartRenk);
            Yerlestir(kart.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200, 620));
            Golge(kart, 10);
            bsBaslik = Yazi(kart.transform, "", 80, Renkler.Kafa, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(bsBaslik.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -92), new Vector2(1150, 110));
            Golge(bsBaslik, 4);
            for (int i = 0; i < 3; i++)
                bsYildiz[i] = YildizResmi(kart.transform, new Vector2(0.5f, 1f), new Vector2((i - 1) * 112, -205), 96f);
            bsYildizAciklama = Yazi(kart.transform, "", 22, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(bsYildizAciklama.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -278), new Vector2(1100, 34));
            bsDetay = Yazi(kart.transform, "", 32, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(bsDetay.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -62), new Vector2(1100, 150));
            bsRol = Yazi(kart.transform, "", 44, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(bsRol.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 90), new Vector2(1150, 70));
        }

        void OyunSonuKur()
        {
            oyunSonu = Bos(kok, "OyunSonu");
            Tam(oyunSonu);
            ArkaPlanKarartma(oyunSonu.transform);
            var osPanel = Kutu(oyunSonu.transform, "Panel", new Color(0.08f, 0.085f, 0.1f, 0.82f));
            Yerlestir(osPanel.rectTransform, new Vector2(0, 1), new Vector2(490, -540), new Vector2(860, 980));
            Golge(osPanel, 10);
            var b1 = Yazi(oyunSonu.transform, "KAFA NEREYE,", 96, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(b1.rectTransform, new Vector2(0, 1), new Vector2(560, -230), new Vector2(900, 110));
            Golge(b1, 5);
            var b2 = Yazi(oyunSonu.transform, "BİZ ORAYA.", 96, Renkler.Beden, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(b2.rectTransform, new Vector2(0, 1), new Vector2(560, -335), new Vector2(900, 110));
            Golge(b2, 5);
            osDetay = Yazi(oyunSonu.transform, "", 30, Color.white, metinFont, TextAnchor.UpperLeft);
            Yerlestir(osDetay.rectTransform, new Vector2(0, 1), new Vector2(560, -545), new Vector2(900, 260));
            osYeniden = Buton(oyunSonu.transform, "LOBİYE DÖN", new Vector2(400, -760), new Vector2(560, 96), Renkler.Kafa, Koyu,
                () => OyunDurumu.I.LobiyeDonRpc(), 38);
            Buton(oyunSonu.transform, "ANA MENÜ", new Vector2(400, -876), new Vector2(560, 84), Hayalet, Color.white,
                () => AgBaglanti.I.Ayril(), 32);
        }

        // ---------------------------------------------------------------------
        // DURAKLATMA (Esc)
        // ---------------------------------------------------------------------
        void DuraklatKur()
        {
            duraklat = Bos(kok, "Duraklat");
            Tam(duraklat);
            var ark = Kutu(duraklat.transform, "Karartma", new Color(0.03f, 0.03f, 0.05f, 0.55f));
            Tam(ark.gameObject);
            var kart = Kutu(duraklat.transform, "Kart", new Color(0.08f, 0.085f, 0.1f, 0.96f));
            Yerlestir(kart.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(680, 880));
            Golge(kart, 10);
            var k = kart.transform;
            const float x = 340f;

            var b = Yazi(k, "DURAKLATILDI", 60, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(b.rectTransform, new Vector2(0, 1), new Vector2(x, -72), new Vector2(620, 80));
            Golge(b, 4);
            var a = Yazi(k, "Ortağın için oyun devam ediyor.", 22, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(a.rectTransform, new Vector2(0, 1), new Vector2(x, -125), new Vector2(620, 32));

            Buton(k, "DEVAM  (Esc)", new Vector2(x, -210), new Vector2(560, 88), Renkler.Beden, Koyu, YerelGirdi.Devam, 36);
            Buton(k, "BÖLÜMÜ BAŞTAN AL", new Vector2(x, -312), new Vector2(560, 76), Hayalet, Color.white, () =>
            {
                YerelGirdi.Devam();
                OyunDurumu.I.BolumuYenidenBaslatRpc();
            }, 28);
            Kaydirici(k, "Müzik", new Vector2(x, -420), Ayarlar.Muzik, v => Ayarlar.Muzik = v);
            Kaydirici(k, "Efektler", new Vector2(x, -510), Ayarlar.Efekt, v => Ayarlar.Efekt = v);
            Kaydirici(k, "Fare hassasiyeti", new Vector2(x, -600), Mathf.InverseLerp(0.03f, 0.3f, Ayarlar.Fare),
                v => Ayarlar.Fare = Mathf.Lerp(0.03f, 0.3f, v));
            durLobiBtn = Buton(k, "LOBİYE DÖN", new Vector2(x, -712), new Vector2(560, 76), Hayalet, Color.white, () =>
            {
                YerelGirdi.Devam();
                OyunDurumu.I.LobiyeDonRpc();
            }, 28);
            Buton(k, "ANA MENÜ", new Vector2(x, -808), new Vector2(560, 70), Hayalet, Soluk, () => AgBaglanti.I.Ayril(), 26);
            duraklat.SetActive(false);
        }

        // ---------------------------------------------------------------------
        // YILDIZLAR
        // ---------------------------------------------------------------------
        /// <summary>Beş köşeli yıldız (kodla çizilir; yazı tipinde ★ olmasa da görünür).</summary>
        static Sprite YildizSprite()
        {
            if (yildizSprite != null) return yildizSprite;
            const int n = 128;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var kose = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float aci = Mathf.PI / 2f + i * Mathf.PI / 5f;
                float r = (i % 2 == 0 ? 0.48f : 0.2f) * n;
                kose[i] = new Vector2(n / 2f + Mathf.Cos(aci) * r, n / 2f + Mathf.Sin(aci) * r - 3f);
            }
            var renk = new Color32[n * n];
            for (int y = 0; y < n; y++)
                for (int xx = 0; xx < n; xx++)
                {
                    int ic = 0; // 4x4 örnekle yumuşak kenar
                    for (int sy = 0; sy < 4; sy++)
                        for (int sx = 0; sx < 4; sx++)
                            if (Icinde(kose, new Vector2(xx + (sx + 0.5f) / 4f, y + (sy + 0.5f) / 4f))) ic++;
                    renk[y * n + xx] = new Color32(255, 255, 255, (byte)(ic * 255 / 16));
                }
            tex.SetPixels32(renk);
            tex.Apply();
            yildizSprite = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100f);
            return yildizSprite;
        }

        static bool Icinde(Vector2[] p, Vector2 q)
        {
            bool ic = false;
            for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
                if ((p[i].y > q.y) != (p[j].y > q.y) && q.x < (p[j].x - p[i].x) * (q.y - p[i].y) / (p[j].y - p[i].y) + p[i].x)
                    ic = !ic;
            return ic;
        }

        Image YildizResmi(Transform t, Vector2 capa, Vector2 konum, float boy)
        {
            var go = new GameObject("Yildiz", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(t, false);
            var im = go.GetComponent<Image>();
            im.sprite = YildizSprite();
            im.raycastTarget = false;
            Yerlestir(im.rectTransform, capa, konum, new Vector2(boy, boy));
            return im;
        }

        static void YildizlariBoya(Image[] y, int sayi)
        {
            for (int i = 0; i < y.Length; i++)
                if (y[i] != null) y[i].color = i < sayi ? (Color)new Color32(255, 213, 74, 255) : new Color(1f, 1f, 1f, 0.14f);
        }

        /// <summary>Arkadaşından gelen oda daveti (menüdeyken üstte çıkar).</summary>
        void DavetKur()
        {
            var p = Kutu(kok, "Davet", new Color(0.08f, 0.085f, 0.1f, 0.97f));
            davetPanel = p.gameObject;
            Yerlestir(p.rectTransform, new Vector2(1f, 1f), new Vector2(-390, -100), new Vector2(700, 140)); // sağ üst: logoyla çakışmasın
            Golge(p, 10);
            var serit = Kutu(p.transform, "Serit", Renkler.Kafa);
            serit.raycastTarget = false;
            Yerlestir(serit.rectTransform, new Vector2(0f, 0.5f), new Vector2(5, 0), new Vector2(10, 140));
            davetYazi = Yazi(p.transform, "", 26, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(davetYazi.rectTransform, new Vector2(0f, 0.5f), new Vector2(200, 0), new Vector2(340, 120));
            Buton(p.transform, "KATIL", new Vector2(-220, 0), new Vector2(160, 70), Renkler.Beden, Koyu, () =>
            {
                var a = Arkadaslar.I;
                if (a == null || a.DavetKodu == null) return;
                string kod = a.DavetKodu;
                a.DaveteTemizle();
                AgBaglanti.I.OnlineKatil(kod);
            }, 28, new Vector2(1f, 0.5f));
            Buton(p.transform, "YOKSAY", new Vector2(-75, 0), new Vector2(120, 70), Hayalet, Soluk, () => Arkadaslar.I?.DaveteTemizle(), 22, new Vector2(1f, 0.5f));
            davetPanel.SetActive(false);
        }

        ArkSatir ArkSatirKur(Transform t, Vector2 merkez, float gen)
        {
            var r = new ArkSatir();
            var arka = Kutu(t, "ArkadasSatiri", new Color(1f, 1f, 1f, 0.06f));
            Yerlestir(arka.rectTransform, new Vector2(0, 1), merkez, new Vector2(gen, 60));
            r.Go = arka.gameObject;
            // İki satır: üstte ad, altta küçük durum yazısı (dar sütunda alt satıra kırılmasın)
            r.Ad = Yazi(arka.transform, "", 22, Color.white, metinFont, TextAnchor.MiddleLeft);
            r.Ad.supportRichText = true;
            r.Ad.lineSpacing = 0.85f;
            r.Ad.horizontalOverflow = HorizontalWrapMode.Overflow;
            Yerlestir(r.Ad.rectTransform, new Vector2(0f, 0.5f), new Vector2(14 + (gen - 210) / 2f, 0), new Vector2(gen - 210, 58));
            r.B = Buton(arka.transform, "", new Vector2(-50, 0), new Vector2(76, 44), Hayalet, Color.white, () => { }, 18, new Vector2(1f, 0.5f));
            r.A = Buton(arka.transform, "", new Vector2(-146, 0), new Vector2(100, 44), Renkler.Beden, Koyu, () => { }, 18, new Vector2(1f, 0.5f));
            r.Go.SetActive(false);
            return r;
        }

        static void Ata(Button b, string yazi, Color renk, Color yaziRenk, UnityEngine.Events.UnityAction tik)
        {
            if (yazi == null) { b.gameObject.SetActive(false); return; }
            b.gameObject.SetActive(true);
            b.GetComponent<Image>().color = renk;
            var t = b.GetComponentInChildren<Text>();
            t.text = yazi;
            t.color = yaziRenk;
            b.onClick.RemoveAllListeners();
            b.onClick.AddListener(() => SesYonetici.Cal(Ses.Tik));
            b.onClick.AddListener(tik);
        }

        static readonly Color Yesil = new Color32(80, 214, 120, 255);

        /// <summary>Arkadaş listelerini (menü + lobi) ve davet penceresini günceller.</summary>
        void ArkadaslariGuncelle(bool menude, bool lobide, NetworkManager nm)
        {
            var a = Arkadaslar.I;
            davetPanel.SetActive(menude && a != null && a.DavetKodu != null && !AgBaglanti.I.Mesgul);
            if (davetPanel.activeSelf)
            {
                davetYazi.text = $"<color=#FF8A3D>{a.DavetEden}</color>\nseni odasına çağırıyor!";
                davetPanel.transform.SetAsLastSibling();
            }

            var ag = AgBaglanti.I;
            bool odaKurdum = lobide && nm != null && nm.IsServer && ag != null && !ag.LanModu && ag.OdaKodu.Length > 0;
            bool yerVar = nm != null && nm.IsServer && nm.ConnectedClientsIds.Count < 2;
            lobiArkPanel.SetActive(odaKurdum && yerVar && a != null && a.Hazir);

            bool menuOnline = menude && aktifSayfa == sOnline;
            if (a == null || (!menuOnline && !lobiArkPanel.activeSelf)) return;
            if (a.Surum == arkSurum && Time.unscaledTime - arkYenile < 1.5f) return;
            arkSurum = a.Surum;
            arkYenile = Time.unscaledTime;

            var liste = a.Liste();
            if (menuOnline)
            {
                arkAdim.text = a.Hazir ? $"Senin adın:  <color=#FFFFFF>{a.Adim}</color>" : "";
                arkAdim.supportRichText = true;
                arkDurum.text = a.DurumYazisi.Length > 0 ? a.DurumYazisi
                    : liste.Count == 0 && a.Hazir ? "Henüz arkadaşın yok. Arkadaşına adını söyle, seni eklesin." : "";
                for (int i = 0; i < menuArk.Length; i++)
                {
                    var r = menuArk[i];
                    if (!a.Hazir)
                    {
                        // Bağlantı yoksa ilk satır tekrar deneme düğmesi
                        r.Go.SetActive(i == 0 && a.DurumYazisi.StartsWith("Bağlanılamadı"));
                        if (r.Go.activeSelf)
                        {
                            r.Ad.text = "Çevrimdışısın";
                            Ata(r.A, "BAĞLAN", Renkler.Kafa, Koyu, () => { _ = a.Baglan(); });
                            Ata(r.B, null, Hayalet, Color.white, null);
                        }
                        continue;
                    }
                    r.Go.SetActive(i < liste.Count);
                    if (i >= liste.Count) continue;
                    var k = liste[i];
                    string ad = Arkadaslar.KisaAd(k.Ad);
                    if (k.Istek)
                    {
                        r.Ad.text = $"{ad}\n<size=16><color=#FFD54A>arkadaşlık isteği</color></size>";
                        Ata(r.A, "KABUL", Yesil, Koyu, () => a.Kabul(k.Id));
                        Ata(r.B, "RED", Hayalet, Soluk, () => a.Reddet(k.Id));
                    }
                    else if (!string.IsNullOrEmpty(k.OdaKodu))
                    {
                        r.Ad.text = $"{ad}\n<size=16><color=#50D678>odası açık, katılabilirsin</color></size>";
                        string kod = k.OdaKodu;
                        Ata(r.A, "KATIL", Renkler.Beden, Koyu, () => AgBaglanti.I.OnlineKatil(kod));
                        Ata(r.B, "SİL", Hayalet, Soluk, () => a.Sil(k.Id));
                    }
                    else
                    {
                        r.Ad.text = k.Cevrimici ? $"{ad}\n<size=16><color=#50D678>çevrimiçi</color></size>" : $"<color=#AAACB4>{ad}</color>\n<size=16><color=#AAACB4>çevrimdışı</color></size>";
                        Ata(r.A, null, Hayalet, Color.white, null);
                        Ata(r.B, "SİL", Hayalet, Soluk, () => a.Sil(k.Id));
                    }
                }
            }

            if (lobiArkPanel.activeSelf)
            {
                int n = 0;
                foreach (var k in liste)
                {
                    if (k.Istek || n >= lobiArk.Length) continue;
                    var r = lobiArk[n++];
                    r.Go.SetActive(true);
                    string ad = Arkadaslar.KisaAd(k.Ad);
                    string id = k.Id;
                    r.Ad.text = k.Cevrimici ? $"{ad}\n<size=16><color=#50D678>çevrimiçi</color></size>" : $"<color=#AAACB4>{ad}</color>\n<size=16><color=#AAACB4>çevrimdışı</color></size>";
                    Ata(r.A, k.Cevrimici ? "ÇAĞIR" : null, Renkler.Kafa, Koyu, () => a.DavetEt(id));
                    Ata(r.B, null, Hayalet, Color.white, null);
                }
                for (int i = n; i < lobiArk.Length; i++) lobiArk[i].Go.SetActive(false);
                lobiArkBaslik.text = n == 0 ? "ARKADAŞINI ÇAĞIR\n<size=20><color=#AAACB4>Online sayfasından arkadaş ekle.</color></size>" : "ARKADAŞINI ÇAĞIR";
            }
        }

        void HataKur()
        {
            hataPanel = Bos(kok, "Hata");
            Tam(hataPanel);
            var ark = Kutu(hataPanel.transform, "Karartma", new Color(0, 0, 0, 0.55f));
            ark.sprite = null;
            Tam(ark.gameObject);
            var kart = Kutu(hataPanel.transform, "Kart", KartRenk);
            Yerlestir(kart.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 380));
            Golge(kart, 10);
            var serit = Kutu(kart.transform, "Serit", new Color32(226, 76, 60, 255));
            Yerlestir(serit.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -8), new Vector2(1000, 16));
            hataYazi = Yazi(kart.transform, "", 30, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(hataYazi.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 40), new Vector2(900, 220));
            Buton(kart.transform, "TAMAM", new Vector2(0, -130), new Vector2(280, 76), Color.white, Koyu, () => hataPanel.SetActive(false), 30,
                new Vector2(0.5f, 0.5f));
            hataPanel.SetActive(false);
        }

        // =====================================================================
        // Dışarıdan çağrılanlar
        // =====================================================================
        public void Durum(string s) { if (durumYazi) durumYazi.text = s; }

        /// <summary>
        /// Başarı anı bildirimi: her rol kendi mesajını görür (sunum modunda o an oynanan karakterinki).
        /// </summary>
        public void Bildir(Rol r1, string m1, Rol r2, string m2)
        {
            Rol ben = YerelGirdi.AktifRol;
            string m = ben == r1 ? m1 : ben == r2 ? m2 : null;
            if (string.IsNullOrEmpty(m) || bildirimArka == null) return;
            bildirimYazi.text = m;
            bildirimArka.color = ben == Rol.Kafa ? Renkler.Kafa : Renkler.Beden;
            bildirimZamani = Time.unscaledTime;
        }

        void BildirimGuncelle()
        {
            if (bildirimArka == null) return;
            float t = Time.unscaledTime - bildirimZamani;
            bool goster = t < 3f;
            if (bildirimArka.gameObject.activeSelf != goster) bildirimArka.gameObject.SetActive(goster);
            if (!goster) return;
            float giris = Mathf.Clamp01(t / 0.18f), cikis = Mathf.Clamp01((3f - t) / 0.4f);
            float s = Mathf.Lerp(0.7f, 1f, 1f - Mathf.Pow(1f - giris, 3f)) * (t < 0.3f ? 1f + 0.06f * Mathf.Sin(t / 0.3f * Mathf.PI) : 1f);
            bildirimArka.rectTransform.localScale = Vector3.one * s;
            var c = bildirimArka.color; c.a = cikis; bildirimArka.color = c;
            var yc = bildirimYazi.color; yc.a = cikis; bildirimYazi.color = yc;
        }

        /// <summary>1. bölüm için adım adım görev listesi: sıradaki adım sarı, bitenler yeşil.</summary>
        string GorevListesi(OyunDurumu od, Bolum b, Rol r, GovdeKontrol gk)
        {
            if (gorevBolum != od.BolumNo.Value || gorevBaslangic != od.BolumBaslangic.Value)
            {
                gorevBolum = od.BolumNo.Value;
                gorevBaslangic = od.BolumBaslangic.Value;
                System.Array.Clear(gorevKafa, 0, 4);
                System.Array.Clear(gorevBeden, 0, 4);
                kutuTutuldu = false;
            }
            Vector2 k = gk.Rb2.transform.position;
            Vector3 g = gk.Cc.transform.position;
            if (gk.KutuTutuluyor.Value) kutuTutuldu = true;

            bool golgeHazir = false;
            if (b.Kutular != null)
                foreach (var kutu in b.Kutular)
                {
                    if (kutu == null) continue;
                    Vector3 p = kutu.transform.position;
                    if (p.z >= b.GolgeZMin && p.z <= b.GolgeZMax && p.x > 13.5f && p.x < 17.2f) golgeHazir = true;
                }

            if (k.x > 18.3f) gorevKafa[0] = true;
            if (k.x > 33.2f && k.y > -0.5f) gorevKafa[1] = true;
            if (b.KapiKilit.Value) gorevKafa[2] = true;
            if ((b.Cikista.Value & 1) != 0) gorevKafa[3] = true;

            if (kutuTutuldu) gorevBeden[0] = true;
            if (golgeHazir || gorevKafa[0]) { gorevBeden[0] = true; gorevBeden[1] = true; }
            if (b.KapiKilit.Value || g.x > 30.8f) gorevBeden[2] = true;
            if ((b.Cikista.Value & 2) != 0) gorevBeden[3] = true;

            string[] kafa =
            {
                "Kırmızı duvarı BEDEN'in gölge basamaklarıyla aş",
                "Boşluğa kalemle köprü çiz (sol tık sürükle), geç",
                "Sarı şaltere çık, BEDEN geçene kadar bekle",
                "Sayfadaki kapıya git",
            };
            string[] beden =
            {
                "Bir kutuyu tut (sol tık)",
                "Kutuyu sarı ışığa, kırmızı duvarın hizasına koy (F: sabitle)",
                "KAFA şaltere basınca turuncu kapıdan geç",
                "Yeşil bayrağa git",
            };
            bool[] durum = r == Rol.Kafa ? gorevKafa : gorevBeden;
            string[] adimlar = r == Rol.Kafa ? kafa : beden;
            var sb = new System.Text.StringBuilder("<b>GÖREVİN</b>\n");
            bool siradaki = true;
            for (int i = 0; i < 4; i++)
            {
                if (durum[i]) sb.Append("<color=#4FD1A5>•  ").Append(adimlar[i]).Append("</color>\n");
                else if (siradaki) { sb.Append("<color=#FFD54A><b>•  ").Append(adimlar[i]).Append("</b></color>\n"); siradaki = false; }
                else sb.Append("<color=#A4A6AE>•  ").Append(adimlar[i]).Append("</color>\n");
            }
            bool[] ortak = r == Rol.Kafa ? gorevBeden : gorevKafa;
            int bitti = 0; foreach (var x in ortak) if (x) bitti++;
            sb.Append("<color=#AAACB4>").Append(r == Rol.Kafa ? "BEDEN" : "KAFA").Append(": ").Append(bitti).Append("/4 adım</color>");
            return sb.ToString();
        }

        public void Hata(string s)
        {
            Durum("");
            hataYazi.text = s;
            hataPanel.SetActive(true);
            hataPanel.transform.SetAsLastSibling();
        }

        public void BolumSonuGoster(int no, float sure, int dusme, int kafaPing, int bedenPing, bool son)
        {
            Ayarlar.AcikBolum = Mathf.Max(Ayarlar.AcikBolum, no + 1); // sonraki bölüm açıldı
            toplamSure += sure;
            toplamDusme += dusme;
            int yildiz = Ayar.Yildiz(no, sure, dusme);
            toplamYildiz += yildiz;
            Ayarlar.YildizKaydet(no, yildiz);
            YildizlariBoya(bsYildiz, yildiz);
            float hedef = Ayar.HedefSure[Mathf.Clamp(no, 0, Ayar.HedefSure.Length - 1)];
            string Kosul(bool ok, string metin) => $"<color={(ok ? "#FFD54A" : "#6E7079")}>{metin}</color>";
            bsYildizAciklama.text = Kosul(true, "Bitirdin") + "   ·   " + Kosul(dusme == 0, "Hiç düşmedin") + "   ·   " +
                Kosul(sure <= hedef, "Hedef süre " + SureYaz(hedef));
            bolumSonuGosterimZamani = Time.time;
            SesYonetici.Cal(Ses.BolumBitti);

            var b = Bolum.Get(no);
            bsBaslik.text = (no + 1) + ". BÖLÜM TAMAM!";
            bsDetay.text =
                $"<color=#AAACB4>{b.Ad}</color>\n\nSüre  <b>{SureYaz(sure)}</b>        Düşme  <b>{dusme}</b>\n" +
                $"Ping   <color=#FF8A3D>Kafa {kafaPing}</color>   <color=#6AA2FF>Beden {bedenPing}</color>";

            Rol simdi = OyunDurumu.I != null ? OyunDurumu.I.YerelRol : Rol.Yok;
            Rol sonra = Renkler.Diger(simdi);
            bool sunum = OyunDurumu.I != null && OyunDurumu.I.SunumModu.Value;
            bsRol.text = son
                ? "Son bölümdü!"
                : sunum ? "Sıradaki bölüm geliyor..."
                : $"Roller değişiyor: artık sen <color={Renkler.Hex(sonra)}>{Renkler.Ad(sonra)}</color>{(sonra == Rol.Kafa ? "'sın" : "'sin")}!";

            osDetay.text = $"Bütün bölümler tamamlandı.\n\nYıldız   <b><color=#FFD54A>{toplamYildiz}</color></b>\nToplam süre   <b>{SureYaz(toplamSure)}</b>\nToplam düşme   <b>{toplamDusme}</b>";
        }

        void OyunSonuYaz(OyunDurumu od)
        {
            int y = od.BitisYildiz.Value, enCok = Bolum.Sayi * 3, k = Bitis.Kademe(y);
            string sonraki = k == 0 ? $"Birleşme sonu için {Bitis.BirlesmeEsigi - y} yıldız daha."
                           : k == 1 ? $"Altın son için {Bitis.AltinEsigi - y} yıldız daha."
                           : "Bütün sonları gördün!";
            osDetay.text = $"Son:  <b><color=#FFD54A>{Bitis.KademeAdi(k)}</color></b>   ·   {y} / {enCok} yıldız\n" +
                           $"<color=#AAACB4>{sonraki}</color>\n\n" +
                           $"Toplam süre   <b>{SureYaz(toplamSure)}</b>\nToplam düşme   <b>{toplamDusme}</b>";
        }

        static string Cubuk(float oran, int n = 12)
        {
            int dolu = Mathf.RoundToInt(Mathf.Clamp01(oran) * n);
            return "<color=#FFFFFF>" + new string('|', dolu) + "</color><color=#FFFFFF40>" + new string('|', n - dolu) + "</color>";
        }

        static string SureYaz(float s)
        {
            int t = Mathf.Max(0, Mathf.FloorToInt(s));
            return $"{t / 60:00}:{t % 60:00}";
        }

        // =====================================================================
        // Her kare
        // =====================================================================
        void Update()
        {
            var nm = NetworkManager.Singleton;
            var od = OyunDurumu.I;
            bool bagli = nm != null && nm.IsListening && od != null && od.IsSpawned;
            Asama faz = bagli ? od.Faz : Asama.Lobi;

            menu.SetActive(!bagli);
            bool oyunda = bagli && (faz == Asama.Oyun || faz == Asama.BolumSonu);
            string sesYazi = bagli && SesliSohbet.I != null ? SesliSohbet.I.DurumYazisi() : null;
            sesHudArka.gameObject.SetActive(sesYazi != null && !(od != null && od.AraSahnede) && !Bitis.Aktif);
            if (sesYazi != null)
            {
                sesHud.text = sesYazi;
                // Lobide sağ altta, oyunda solda kontrol kartının altında (ipucu şeridiyle çakışmasın)
                if (faz == Asama.Lobi) Yerlestir(sesHudArka.rectTransform, new Vector2(1f, 0f), new Vector2(-290, 60), new Vector2(540, 46));
                else Yerlestir(sesHudArka.rectTransform, new Vector2(0f, 1f), new Vector2(300, -500), new Vector2(540, 46));
            }
            duraklat.SetActive(oyunda && YerelGirdi.ImlecSerbest);
            if (duraklat.activeSelf) durLobiBtn.gameObject.SetActive(!od.SunumModu.Value);
            // Her ekran oranına uy: 16:9'dan dar ekranda genişliğe, geniş ekranda yüksekliğe göre ölçekle (hiçbir şey taşmasın)
            if (olcek != null) olcek.matchWidthOrHeight = (float)Screen.width / Mathf.Max(1, Screen.height) < 1.77f ? 0f : 1f;
            ArkadaslariGuncelle(!bagli, bagli && faz == Asama.Lobi, nm);
            if (!bagli && aktifSayfa == sAyar && Time.frameCount % 15 == 0) TamEkranYaz(); // çözünürlük yazısı güncel kalsın
            lobi.SetActive(bagli && faz == Asama.Lobi);
            hud.SetActive(bagli && (faz == Asama.Oyun || faz == Asama.BolumSonu) && !od.AraSahnede);
            bolumSonu.SetActive(bagli && faz == Asama.BolumSonu && Time.time - bolumSonuGosterimZamani < Ayar.BolumSonuBekleme + 1f);
            oyunSonu.SetActive(bagli && faz == Asama.OyunSonu && !Bitis.Aktif);
            if (oyunSonu.activeSelf) OyunSonuYaz(od);

            if (menu.activeSelf) MenuAnimasyon();
            LanListesi();
            if (!bagli) return;
            if (faz == Asama.Lobi) LobiGuncelle(nm, od);
            if (hud.activeSelf) HudGuncelle(od);
            if (oyunSonu.activeSelf) osYeniden.gameObject.SetActive(nm.IsServer);
        }

        /// <summary>LAN sayfası açıkken ağdaki odaları dinle ve listele.</summary>
        void LanListesi()
        {
            var lb = LanBulucu.I;
            if (lb == null) return;
            bool acik = menu.activeSelf && aktifSayfa == sLan;
            lb.Dinle = acik;
            if (!acik || Time.unscaledTime - sonLanYenile < 0.5f) return;
            sonLanYenile = Time.unscaledTime;
            var odalar = lb.Odalar();
            for (int i = 0; i < lanOdaButon.Length; i++)
            {
                var b = lanOdaButon[i];
                bool var_ = i < odalar.Count;
                b.gameObject.SetActive(var_);
                if (!var_) continue;
                string ip = odalar[i].Ip;
                b.GetComponentInChildren<Text>().text = $"{odalar[i].Isim}  ·  KATIL";
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() => SesYonetici.Cal(Ses.Tik));
                b.onClick.AddListener(() => AgBaglanti.I.LanKatil(ip));
            }
            lanAraniyor.gameObject.SetActive(odalar.Count == 0);
            lanAraniyor.text = "Ağ taranıyor" + new string('.', 1 + (int)(Time.unscaledTime * 2f) % 3);
        }

        void MenuAnimasyon()
        {
            float t = Time.unscaledTime;
            if (logo)
            {
                logo.anchoredPosition = new Vector2(LogoX, LogoY + Mathf.Sin(t * 1.4f) * 5f);
                logo.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 0.9f) * 0.8f);
            }
            if (menuPanel)
            {
                float w = Mathf.Lerp(menuPanel.sizeDelta.x, menuPanelGenislik, 12f * Time.unscaledDeltaTime);
                menuPanel.sizeDelta = new Vector2(w, 980f);
                menuPanel.anchoredPosition = new Vector2(60f + w / 2f, -540f);
            }
            if (aktifSayfa != null)
            {
                float a = Mathf.Clamp01((t - sayfaZamani) / 0.25f);
                var cg = aktifSayfa.GetComponent<CanvasGroup>();
                if (cg) cg.alpha = a;
                ((RectTransform)aktifSayfa.transform).anchoredPosition = new Vector2((1f - Mathf.SmoothStep(0, 1, a)) * -40f, 0);
            }
        }

        void LobiGuncelle(NetworkManager nm, OyunDurumu od)
        {
            toplamSure = 0f;
            toplamDusme = 0;
            toplamYildiz = 0;
            var ag = AgBaglanti.I;
            bool online = ag != null && !ag.LanModu && ag.OdaKodu.Length > 0;
            lobiKodEtiket.text = online ? "ODA KODU" : nm.IsServer ? "LAN · IP ADRESİN" : "LAN";
            lobiKod.text = online ? ag.OdaKodu : nm.IsServer ? AgBaglanti.YerelIpler() : "bağlandın";
            lobiKod.fontSize = online ? 46 : 30;
            kopyalaBtn.gameObject.SetActive(online || nm.IsServer);

            int sec = Mathf.Clamp(od.SeciliBolum.Value, 0, Bolum.Sayi - 1);
            lobiBolum.text = $"{sec + 1}  ·  {Bolum.Get(sec).Ad.ToUpper()}";
            YildizlariBoya(lobiYildiz, Ayarlar.EnIyiYildiz(sec));
            int ust = Mathf.Min(Ayarlar.AcikBolum, Bolum.Sayi - 1);
            lobiBolumGeri.gameObject.SetActive(nm.IsServer && sec > 0);
            lobiBolumIleri.gameObject.SetActive(nm.IsServer && sec < ust);

            ulong ben = nm.LocalClientId;
            KartGuncelle(kafaKart, Rol.Kafa, od.KafaId.Value, od.KafaHazir.Value, ben);
            KartGuncelle(bedenKart, Rol.Beden, od.BedenId.Value, od.BedenHazir.Value, ben);

            Rol r = od.YerelRol;
            bool hazir = r == Rol.Kafa ? od.KafaHazir.Value : r == Rol.Beden && od.BedenHazir.Value;
            hazirYazi.text = r == Rol.Yok ? "ÖNCE BİR ROL SEÇ" : hazir ? "HAZIRSIN  ·  iptal için tıkla" : "HAZIR";
            hazirArka.color = r == Rol.Yok ? new Color(1, 1, 1, 0.25f) : hazir ? new Color32(80, 214, 120, 255) : Color.white;

            int kisi = nm.IsServer ? nm.ConnectedClientsIds.Count : 2;
            lobiAlt.text = kisi < 2
                ? "Arkadaşın bekleniyor...  Oda kodunu ona gönder."
                : "İkiniz de bir rol seçip HAZIR'a basınca oyun başlar.  Her bölümden sonra roller değişir.";
        }

        void KartGuncelle(RolKarti k, Rol rol, ulong id, bool hazir, ulong ben)
        {
            bool bos = id == OyunDurumu.Bos;
            bool benim = id == ben;
            Color renk = Renkler.Of(rol);
            k.Durum.text = bos ? "BOŞ  ·  tıkla, otur" : benim ? "SEN" : "ARKADAŞIN";
            k.Durum.color = bos ? Soluk : benim ? renk : Color.white;
            k.HazirGo.SetActive(!bos && hazir);
            k.Serit.color = bos ? Color.Lerp(renk, Koyu, 0.35f) : renk;
            float nabiz = benim ? 0.75f + Mathf.Sin(Time.unscaledTime * 4f) * 0.25f : 0f;
            k.Cerceve.color = new Color(renk.r, renk.g, renk.b, nabiz);
        }

        const string KafaTuslar =
            "<b>A / D</b>  yürü   ·   <b>Space</b>  zıpla\n<b>Sol tık sürükle</b>  kalemle çiz (köprü, basamak)\n<b>Sağ tık</b>  imleçle ping   ·   <b>Q</b>  ping\n<b>1–4</b>  hızlı mesaj (Bekle · Buraya gel · Tamam · Şimdi)\n<color=#AAACB4>Gri kutular, BEDEN'in odadaki kutularının gölgesi.\nSarı şalter odadaki kapıyı açar.</color>";
        const string BedenTuslar =
            "<b>W A S D</b>  yürü   ·   <b>Fare</b>  bak   ·   <b>Shift</b>  koş\n<b>Space</b>  zıpla   ·   <b>C</b>  eğil   ·   <b>Sağ tık / Q</b>  ping\n<b>Sol tık</b>  kutuyu tut / bırak   ·   <b>E basılı</b>  fırlat\n<b>F</b>  tuttuğun kutuyu olduğu yere sabitle (havada bile)\n<b>1–4</b>  hızlı mesaj (Bekle · Buraya gel · Tamam · Şimdi)\n<color=#AAACB4>Sarı ışıklı şeritteki kutular sayfaya gölge düşürür.</color>";

        void HudGuncelle(OyunDurumu od)
        {
            var gk = GovdeKontrol.I;
            Rol r = YerelGirdi.AktifRol;
            bool sunum = od.SunumModu.Value;

            hudRolArka.color = sunum ? Sari : Renkler.Of(r);
            hudRol.text = sunum
                ? (r == Rol.Kafa ? "SUNUM · SAYFA" : "SUNUM · ODA")
                : (r == Rol.Kafa ? "SEN: KAFA · 2D" : r == Rol.Beden ? "SEN: BEDEN · 3D" : "İZLEYİCİ");
            Bolum bb = Bolum.Get(od.BolumNo.Value);
            hudKontroller.text = r == Rol.Kafa ? KafaTuslar : r == Rol.Beden ? BedenTuslar : "";
            // 1. bölümde tuş listesinin yerine adım adım görevler (öğretici)
            if (od.BolumNo.Value == 0 && gk != null && r != Rol.Yok)
                hudKontroller.text = GorevListesi(od, bb, r, gk) + "\n<color=#AAACB4>" +
                    (r == Rol.Kafa ? "A/D yürü · Space zıpla · sol tık çiz" : "WASD · sol tık tut · F sabitle · E fırlat") + "</color>";
            BildirimGuncelle();
            HizliMesajGuncelle();
            hudKontroller.text += sunum
                ? "\n<color=#FFD54A><b>Tab</b>  diğer karaktere geç</color>   <color=#AAACB4><b>R</b> kutular  <b>Esc</b> menü  <b>M</b> müzik</color>"
                : "\n<color=#AAACB4><b>R</b> kutuları sıfırla   <b>Esc</b> menü   <b>T</b> mikrofon   <b>M</b> müzik</color>";

            Bolum b = Bolum.Get(od.BolumNo.Value);
            hudBolum.text = $"BÖLÜM {od.BolumNo.Value + 1}/{Bolum.Sayi}  ·  {b.Ad.ToUpper()}";
            hudSure.text = SureYaz(od.GecenSure) + (od.Dusme.Value > 0 ? $"   ·   düşme {od.Dusme.Value}" : "");

            // Çıkış durumu: biri çıkışta bekliyorsa diğerine haber ver
            byte cikis = b.Cikista.Value;
            bool kafaCikista = (cikis & 1) != 0, bedenCikista = (cikis & 2) != 0;
            if (!b.Acik.Value)
                hudIpucu.text = b.Ipucu;
            else if (kafaCikista && !bedenCikista)
                hudIpucu.text = "<color=#FFD54A>KAFA kapıda bekliyor! BEDEN, yeşil çıkış bölgesine gel.</color>";
            else if (bedenCikista && !kafaCikista)
                hudIpucu.text = "<color=#FFD54A>BEDEN çıkışta bekliyor! KAFA, sayfadaki kapıya git.</color>";
            else if (!b.BaslangictaAcik)
                hudIpucu.text = "<color=#FFD54A>Kilit açıldı! İkiniz de kendi çıkışınıza gidin.</color>";
            else
                hudIpucu.text = b.Ipucu;

            if (gk != null && r == Rol.Kafa)
            {
                hudKafaGoz.text = "MÜREKKEP  " + Cubuk(gk.Murekkep.Value / GovdeKontrol.MurekkepMax)
                    + (b.Salter.Value ? "\n<color=#FFD54A>Şalter basılı: odadaki kapı açık</color>" : "");
                hudKafaGoz.color = Color.white;
            }
            else if (gk != null && r == Rol.Beden)
            {
                hudKafaGoz.text = gk.KutuTutuluyor.Value
                    ? (YerelGirdi.FirlatmaSarji >= 0f ? "FIRLATMA  " + Cubuk(YerelGirdi.FirlatmaSarji) : "Kutu elinde  ·  yukarı bak: kutu yükselir\n<color=#FFD54A>F: sabitle   ·   E basılı: fırlat</color>")
                    : (b.Salter.Value ? "<color=#FFD54A>KAFA şalterde: kapı açık!</color>" : "");
                hudKafaGoz.color = Color.white;
            }
            else hudKafaGoz.text = "";

            if (ipucuPanel) ipucuPanel.gameObject.SetActive(!string.IsNullOrEmpty(hudIpucu.text));
            if (durumPanel) durumPanel.gameObject.SetActive(!string.IsNullOrEmpty(hudKafaGoz.text));
            nisangah.enabled = r == Rol.Beden;
            nisangah.color = Renkler.Beden;
            hudSerbest.gameObject.SetActive(false); // Esc artık duraklatma menüsünü açıyor

            // Ortak penceresinin çerçevesi ve başlığı
            if (ortakCerceve != null)
            {
                ortakCerceve.color = r == Rol.Kafa ? Renkler.Beden : Renkler.Kafa;
                ortakBaslik.text = r == Rol.Kafa ? "BEDEN'İN ODASI" : "KAFA'NIN SAYFASI";
            }
        }

        // =====================================================================
        // Görsel yardımcılar
        // =====================================================================
        static Sprite YuvarlakSprite()
        {
            const int boyut = 64, yaricap = 24;
            var tex = new Texture2D(boyut, boyut, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[boyut * boyut];
            for (int y = 0; y < boyut; y++)
                for (int x = 0; x < boyut; x++)
                {
                    float dx = Mathf.Max(0, Mathf.Max(yaricap - x - 0.5f, x + 0.5f - (boyut - yaricap)));
                    float dy = Mathf.Max(0, Mathf.Max(yaricap - y - 0.5f, y + 0.5f - (boyut - yaricap)));
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    byte a = (byte)(Mathf.Clamp01(yaricap - d + 0.5f) * 255);
                    px[y * boyut + x] = new Color32(255, 255, 255, a);
                }
            tex.SetPixels32(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, boyut, boyut), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, new Vector4(yaricap + 2, yaricap + 2, yaricap + 2, yaricap + 2));
        }

        /// <summary>Kenarları hafif koyulaşan vinyet: dünya her yerde görünür, yazılar okunur.</summary>
        static Sprite VinyetSprite()
        {
            const int g = 128;
            var tex = new Texture2D(g, g, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < g; y++)
                for (int x = 0; x < g; x++)
                {
                    float dx = (x / (g - 1f) - 0.5f) * 2f, dy = (y / (g - 1f) - 0.5f) * 2f;
                    float d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy);
                    float a = 0.10f + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1.35f, d)) * 0.55f;
                    tex.SetPixel(x, y, new Color(0.05f, 0.05f, 0.07f, a));
                }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, g, g), new Vector2(0.5f, 0.5f));
        }

        void ArkaPlanKarartma(Transform ebeveyn)
        {
            var go = new GameObject("Karartma", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            var im = go.GetComponent<Image>();
            im.sprite = vinyet;
            im.raycastTarget = true; // arkadaki dünyaya tıklanmasın
            Tam(go);
        }

        static GameObject Bos(Transform ebeveyn, string ad)
        {
            var go = new GameObject(ad, typeof(RectTransform));
            go.transform.SetParent(ebeveyn, false);
            return go;
        }

        Image Kutu(Transform ebeveyn, string ad, Color renk)
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            var im = go.GetComponent<Image>();
            im.sprite = yuvarlak;
            im.type = Image.Type.Sliced;
            im.color = renk;
            return im;
        }

        static void Tam(GameObject go)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        static void Yerlestir(RectTransform rt, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            rt.anchorMin = capa;
            rt.anchorMax = capa;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = konum;
            rt.sizeDelta = boyut;
        }

        Text Yazi(Transform ebeveyn, string s, int boyut, Color renk, Font f, TextAnchor hiza)
        {
            var go = new GameObject("Yazi", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(ebeveyn, false);
            var t = go.GetComponent<Text>();
            t.font = f;
            t.text = s;
            t.fontSize = boyut;
            t.color = renk;
            t.alignment = hiza;
            t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        static void Golge(Graphic g, float mesafe)
        {
            var s = g.gameObject.AddComponent<Shadow>();
            s.effectColor = new Color(0, 0, 0, 0.55f);
            s.effectDistance = new Vector2(0, -mesafe);
        }

        Button Buton(Transform ebeveyn, string s, Vector2 konum, Vector2 boyut, Color renk, Color yaziRenk,
            UnityEngine.Events.UnityAction tik, int yaziBoyut, Vector2? capa = null, Sprite ikon = null)
        {
            var im = Kutu(ebeveyn, "Buton_" + s, renk);
            Yerlestir(im.rectTransform, capa ?? new Vector2(0, 1), konum, boyut);
            if (renk.a > 0.5f)
            {
                // Dolu butonlara alttan koyu kenar: basılabilir, "oyuncak" bir his
                var kenar = im.gameObject.AddComponent<Shadow>();
                kenar.effectColor = new Color(renk.r * 0.55f, renk.g * 0.55f, renk.b * 0.55f, 1f);
                kenar.effectDistance = new Vector2(0f, -7f);
            }
            if (ikon != null)
            {
                var ig = new GameObject("Ikon", typeof(RectTransform), typeof(Image));
                ig.transform.SetParent(im.transform, false);
                var ii = ig.GetComponent<Image>();
                ii.sprite = ikon;
                ii.color = yaziRenk;
                ii.preserveAspect = true;
                ii.raycastTarget = false;
                float ib = boyut.y * 0.42f;
                Yerlestir(ii.rectTransform, new Vector2(0f, 0.5f), new Vector2(boyut.y * 0.55f, 0f), new Vector2(ib, ib));
            }
            var b = im.gameObject.AddComponent<Button>();
            var c = b.colors;
            c.normalColor = Color.white;
            c.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            c.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
            c.colorMultiplier = 1.2f;
            c.fadeDuration = 0.08f;
            b.colors = c;
            b.onClick.AddListener(() => SesYonetici.Cal(Ses.Tik));
            b.onClick.AddListener(tik);
            im.gameObject.AddComponent<ButonEfekt>();
            var t = Yazi(im.transform, s, yaziBoyut, yaziRenk, baslikFont, TextAnchor.MiddleCenter);
            Tam(t.gameObject);
            return b;
        }

        InputField Girdi(Transform ebeveyn, string yer, Vector2 konum, Vector2 boyut, bool kod)
        {
            var im = Kutu(ebeveyn, "Girdi", new Color(1, 1, 1, 0.95f));
            Yerlestir(im.rectTransform, new Vector2(0, 1), konum, boyut);
            var g = im.gameObject.AddComponent<InputField>();

            var t = Yazi(im.transform, "", kod ? 44 : 34, Koyu, baslikFont, TextAnchor.MiddleCenter);
            t.supportRichText = false;
            Tam(t.gameObject);
            var yt = Yazi(im.transform, yer, 28, new Color(0.45f, 0.45f, 0.5f), metinFont, TextAnchor.MiddleCenter);
            Tam(yt.gameObject);

            g.textComponent = t;
            g.placeholder = yt;
            g.characterLimit = kod ? 12 : 40;
            if (kod) g.onValidateInput = (metin, i, ch) => char.IsLetterOrDigit(ch) ? char.ToUpperInvariant(ch) : '\0';
            return g;
        }

        void Kaydirici(Transform ebeveyn, string ad, Vector2 konum, float deger, System.Action<float> degisti, float gen = 560f)
        {
            var kok = Bos(ebeveyn, "Ayar_" + ad).GetComponent<RectTransform>();
            Yerlestir(kok, new Vector2(0, 1), konum, new Vector2(gen, 80));

            var etiket = Yazi(kok, ad, 28, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(etiket.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -16), new Vector2(gen, 36));
            var yuzde = Yazi(kok, "", 24, Soluk, metinFont, TextAnchor.MiddleRight);
            Yerlestir(yuzde.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -16), new Vector2(gen, 36));

            var sGo = Bos(kok, "Kaydirici");
            var srt = sGo.GetComponent<RectTransform>();
            Yerlestir(srt, new Vector2(0.5f, 0f), new Vector2(0, 18), new Vector2(gen, 28));
            var slider = sGo.AddComponent<Slider>();

            var arka = Kutu(sGo.transform, "Arka", new Color(1, 1, 1, 0.12f));
            Tam(arka.gameObject);
            arka.rectTransform.offsetMin = new Vector2(0, 6);
            arka.rectTransform.offsetMax = new Vector2(0, -6);

            var dolguAlan = Bos(sGo.transform, "DolguAlan").GetComponent<RectTransform>();
            Tam(dolguAlan.gameObject);
            dolguAlan.offsetMin = new Vector2(0, 6);
            dolguAlan.offsetMax = new Vector2(0, -6);
            var dolgu = Kutu(dolguAlan, "Dolgu", Renkler.Kafa);
            dolgu.rectTransform.anchorMin = Vector2.zero;
            dolgu.rectTransform.anchorMax = new Vector2(0, 1);
            dolgu.rectTransform.sizeDelta = Vector2.zero;

            var tutAlan = Bos(sGo.transform, "TutamacAlan").GetComponent<RectTransform>();
            Tam(tutAlan.gameObject);
            tutAlan.offsetMin = new Vector2(14, 0);
            tutAlan.offsetMax = new Vector2(-14, 0);
            var tut = Kutu(tutAlan, "Tutamac", Color.white);
            tut.rectTransform.sizeDelta = new Vector2(28, 0);
            tut.rectTransform.anchorMin = new Vector2(0, 0);
            tut.rectTransform.anchorMax = new Vector2(0, 1);

            slider.fillRect = dolgu.rectTransform;
            slider.handleRect = tut.rectTransform;
            slider.targetGraphic = tut;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.value = deger;
            yuzde.text = Mathf.RoundToInt(deger * 100) + "%";
            slider.onValueChanged.AddListener(v =>
            {
                yuzde.text = Mathf.RoundToInt(v * 100) + "%";
                degisti(v);
            });
        }
    }

    /// <summary>Bu bilgisayara kaydedilen ayarlar.</summary>
    public static class Ayarlar
    {
        public static float Muzik
        {
            get => PlayerPrefs.GetFloat("kn_muzik", 0.35f);
            set { PlayerPrefs.SetFloat("kn_muzik", value); if (SesYonetici.I) SesYonetici.I.MuzikSesi = value; }
        }

        public static float Efekt
        {
            get => PlayerPrefs.GetFloat("kn_efekt", 0.85f);
            set { PlayerPrefs.SetFloat("kn_efekt", value); if (SesYonetici.I) SesYonetici.I.EfektSesi = value; }
        }

        public static bool SesliSohbet
        {
            get => PlayerPrefs.GetInt("kn_ses", 1) == 1;
            set { PlayerPrefs.SetInt("kn_ses", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>true: V'ye basılıyken konuşur. false: mikrofon hep açık.</summary>
        public static bool BasKonus
        {
            get => PlayerPrefs.GetInt("kn_baskonus", 0) == 1;
            set { PlayerPrefs.SetInt("kn_baskonus", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Karakter görünümü kodu (bkz. Gorunum). 0 = orijinal.</summary>
        public static int Gorunum
        {
            get => PlayerPrefs.GetInt("kn_gorunum", 0);
            set { PlayerPrefs.SetInt("kn_gorunum", value); PlayerPrefs.Save(); }
        }

        /// <summary>Bir bölümde alınan en iyi yıldız sayısı (0 = hiç bitirilmemiş).</summary>
        public static int EnIyiYildiz(int bolum) => PlayerPrefs.GetInt("kn_yildiz_" + bolum, 0);

        public static void YildizKaydet(int bolum, int yildiz)
        {
            if (yildiz <= EnIyiYildiz(bolum)) return;
            PlayerPrefs.SetInt("kn_yildiz_" + bolum, yildiz);
            PlayerPrefs.Save();
        }

        /// <summary>Bu bilgisayarda açılmış en ileri bölüm (geçilen bölümün bir sonrası açılır).</summary>
        public static int AcikBolum
        {
            get => PlayerPrefs.GetInt("kn_acik", 0);
            set { PlayerPrefs.SetInt("kn_acik", value); PlayerPrefs.Save(); }
        }

        public static float Fare
        {
            get => PlayerPrefs.GetFloat("kn_fare", 0.12f);
            set => PlayerPrefs.SetFloat("kn_fare", value);
        }

        /// <summary>Monitörün desteklediği (en az 1024 genişlikte) benzersiz çözünürlükler, küçükten büyüğe.</summary>
        public static System.Collections.Generic.List<Vector2Int> Cozunurlukler()
        {
            var l = new System.Collections.Generic.List<Vector2Int>();
            foreach (var r in Screen.resolutions)
            {
                var v = new Vector2Int(r.width, r.height);
                if (v.x >= 1024 && !l.Contains(v)) l.Add(v);
            }
            if (l.Count == 0) l.Add(new Vector2Int(Screen.width, Screen.height));
            l.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            return l;
        }

        /// <summary>Seçilen çözünürlük (kaydedilir, oyun açılınca uygulanır).</summary>
        public static Vector2Int Cozunurluk
        {
            get => new Vector2Int(PlayerPrefs.GetInt("kn_cozW", 0), PlayerPrefs.GetInt("kn_cozH", 0));
            set
            {
                PlayerPrefs.SetInt("kn_cozW", value.x);
                PlayerPrefs.SetInt("kn_cozH", value.y);
                PlayerPrefs.Save();
                Screen.SetResolution(value.x, value.y, Screen.fullScreenMode);
            }
        }

        /// <summary>Açılışta kayıtlı çözünürlüğü uygular (yoksa dokunmaz).</summary>
        public static void KayitliCozunurluguUygula()
        {
            var c = Cozunurluk;
            if (Application.isEditor || c.x < 640 || c.y < 360) return;
            if (c.x != Screen.width || c.y != Screen.height) Screen.SetResolution(c.x, c.y, Screen.fullScreenMode);
        }

        public static bool TamEkran
        {
            get => Screen.fullScreenMode != FullScreenMode.Windowed;
            set
            {
                var c = Cozunurluk;
                if (value)
                {
                    int w = c.x > 0 ? c.x : Display.main.systemWidth, h = c.y > 0 ? c.y : Display.main.systemHeight;
                    Screen.SetResolution(w, h, FullScreenMode.FullScreenWindow);
                }
                else
                {
                    // Pencere modunda ekrandan büyük olmasın
                    int w = Mathf.Min(c.x > 0 ? c.x : 1600, Display.main.systemWidth - 80);
                    int h = Mathf.Min(c.y > 0 ? c.y : 900, Display.main.systemHeight - 120);
                    Screen.SetResolution(w, h, FullScreenMode.Windowed);
                }
            }
        }
    }
}
