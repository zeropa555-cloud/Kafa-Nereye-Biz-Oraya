// ============================================================================
// Kafa Nereye Biz Oraya · Arayuz.cs
// Mekanik: Bütün arayüzü kodla kurar: ana menü, ayarlar, lobi, oyun içi göstergeler, bölüm sonu
//          paylaşım kartı ve oyun sonu ekranları.
// Neden:   Sahne çakışması olmadan arayüzü takım olarak kodda tutmak ve dil değişimini
//          kolaylaştırmak için.
// ============================================================================

// Bütün arayüzü kodla kurar: ana menü, ayarlar, lobi, oyun içi göstergeler, bölüm sonu paylaşım kartı ve oyun sonu ekranları.
// Builds the whole UI in code: main menu, settings, lobby, in-game HUD, level-end share card and game-over screens.

using Unity.Netcode;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace KafaNereye
{
    public partial class Arayuz : MonoBehaviour
    {
        public static Arayuz I { get; private set; }
        public static string SonrakiMesaj; // Sahne yeniden yüklenince gösterilecek hata — Error to show after the scene reloads

        [Header("Fontlar (sahne kurucu atar)")]
        public Font BaslikFont;
        public Font MetinFont;

        [Header("Menü görselleri (sahne kurucu atar)")]
        public Sprite LogoSprite;
        public Sprite IkonOnline, IkonLan, IkonSunum, IkonNasil, IkonAyar, IkonCikis, IkonGeri;

        static readonly Color Koyu = new Color32(23, 24, 29, 255);
        static readonly Color KartRenk = new Color32(32, 34, 41, 235);
        static readonly Color Soluk = new Color32(170, 172, 180, 255);
        static readonly Color Hayalet = new Color32(255, 255, 255, 22);
        static readonly Color Sari = new Color32(255, 213, 74, 255);
        /// <summary>Oyun içi paneller: mat koyu, açık defter sayfasında da yazı okunsun — HUD panels: matte dark so text reads over the light page</summary>
        static readonly Color HudPanel = new Color32(18, 19, 24, 238);

        const float LogoX = 410f, LogoY = -170f;
        Font baslikFont, metinFont;
        Image ortakCerceve;
        Text ortakBaslik;
        Sprite yuvarlak, vinyet;
        public static Sprite YuvarlakOrtak { get; private set; }
        RectTransform menuPanel;
        float menuPanelGenislik = 740f;
        RectTransform kok;

        GameObject menu, lobi, hud, bolumSonu, oyunSonu, hataPanel;
        GameObject sAna, sOnline, sLan, sNasil, sAyar, sSunum, sKarakter, sSiralama, sBasarim, sErisim;
        Text basarimSayi, basarimDetay;
        Image[] basarimKart, basarimIkon;
        Text[] basarimAd;
        Image basarimDolu;
        Text siralamaYazi;
        Button siralamaGunBtn, siralamaYildizBtn;
        string siralamaTablo = Siralama.Gunluk;
        int siralamaIstek;
        Button[] govdeBtn, kulaklikBtn, kalemBtn, aksesuarBtn;
        Text bakiyeYazi;
        string sonDunya;
        Image hizliMesajArka, hizliMesajSerit;
        Text hizliMesajYazi;
        float hizliMesajZamani = -10f;
        Text lobiBolum, lobiBolumEtiket;
        Button lobiBolumTik;
        GameObject sunumIzgara, lobiSecici;
        Button lobiGunluk;
        Text lobiGunlukYazi;
        Image lobiGunlukArka;
        Button[] lanOdaButon = new Button[4];
        Text lanAraniyor;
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
        Button lobiHikaye, lobiZor, lobiYavas;
        Text lobiZorYazi, lobiYavasYazi;
        Image lobiZorArka, lobiYavasArka;
        Text lobiHikayeYazi;
        Image lobiHikayeArka;
        GameObject aktifSayfa;
        float sayfaZamani;
        RectTransform logo;

        Text durumYazi, hataYazi, lanIpYazi;
        InputField kodGirdi, ipGirdi;

        Text cozunurlukYazi, sesHud, mikrofonYazi;
        Image sesHudArka;
        CanvasScaler olcek;

        Text lobiKod, lobiKodEtiket, lobiAlt, hazirYazi;
        Image hazirArka;
        Button kopyalaBtn;
        RolKarti kafaKart, bedenKart;

        Text hudRol, hudKontroller, hudBolum, hudSure, hudIpucu, hudKafaGoz, hudSerbest;
        Image ipucuPanel, durumPanel;
        // İpucu sistemi (#23): takılınca açılan ek ipucu kartı — Hint system (#23): extra hint card when stuck
        static readonly Color IpucuMor = new Color32(145, 70, 255, 255);
        Image ekIpucuPanel; Text ekIpucuEtiket, ekIpucuYazi;
        int sonIpucuSeviye; float ekIpucuParla = -10f;
        Image bildirimArka;
        Text bildirimYazi;
        float bildirimZamani = -10f;
        // 1. bölüm görev listesi ilerlemesi (bu bilgisayarda tutulur) — Level 1 task progress (kept on this PC)
        readonly bool[] gorevKafa = new bool[4], gorevBeden = new bool[4];
        int gorevBolum = -1;
        double gorevBaslangic = -1;
        bool kutuTutuldu;
        Image hudRolArka, nisangah;
        GameObject hudKontrolPanel;

        Text bsBaslik, bsDetay, bsRol, osDetay;
        // Paylaşım kartı: bitiş anının fotoğrafıyla kart, resim olarak kaydedilir — Share card: finish-moment photo, saved as image
        RectTransform bsKart; RawImage bsFoto; Image bsFotoPerde, bsFotoCerceve; Text bsAdlar, bsKartNot;
        Texture2D kartFotoDoku;
        bool kartFotoCekiliyor;
        /// <summary>Paylaşım kartı için arayüzsüz kare çekiliyor — A UI-less frame is being captured for the share card</summary>
        public static bool KartCekimi => I != null && I.kartFotoCekiliyor;
        /// <summary>Ortak penceresi gizlensin mi: kart çekimi ya da bölüm sonu paneli açık — Hide the partner view: card capture or level-end panel showing</summary>
        public static bool OrtakGizle => I != null && (I.kartFotoCekiliyor || (I.bolumSonu != null && I.bolumSonu.activeSelf));
        /// <summary>Bölüm sonu paneli açık (imleç serbest olsun, fotoğrafa tıklanabilsin) — Level-end panel open (free cursor to click the photo)</summary>
        public static bool BolumSonuAcik => I != null && I.bolumSonu != null && I.bolumSonu.activeSelf;
        bool bsFotoBuyuk;
        Text bsFotoIpucu;
        Button osYeniden;

        float toplamSure;
        int toplamDusme, toplamYildiz;
        GameObject duraklat;
        Button durLobiBtn;
        Button lobiAtolye;
        Text lobiAtolyeYazi;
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
            YuvarlakOrtak = yuvarlak; // Diğer arayüzler (Çift Yarışı) aynı yuvarlak köşeyi kullansın — Other UIs (Pair Race) share this rounded corner
            vinyet = VinyetSprite();
            Kur();
            gameObject.AddComponent<AraSahne>().Kur(baslikFont, metinFont);
            gameObject.AddComponent<Bitis>().Kur(baslikFont, metinFont);
            gameObject.AddComponent<AtolyeArayuz>().Kur(baslikFont, metinFont);
            gameObject.AddComponent<BasarimBildirimi>().Kur(baslikFont, metinFont);
            gameObject.AddComponent<Yayin>().Kur(baslikFont, metinFont);
            gameObject.AddComponent<DilCevirici>();
            gameObject.AddComponent<RenkKoruModu>();                                  // Renk körü: kırmızı/yeşil → macenta/camgöbeği — Colorblind: red/green → magenta/cyan
            gameObject.AddComponent<SesIsareti>().Kur(metinFont);                    // Görsel ses işareti — Visual sound cues
            gameObject.AddComponent<YuksekKontrastModu>();                            // Yüksek kontrast: etkileşimli nesnelere çerçeve — High contrast: outlines on interactive objects
            gameObject.AddComponent<Yaris>().Kur(baslikFont, metinFont);
            gameObject.AddComponent<Hayalet>();
            gameObject.AddComponent<KumandaImlec>();
            gameObject.AddComponent<FotoModu>().Kur(baslikFont, metinFont); // P: fotoğraf modu — Photo mode
            Sayfa(sAna);
            if (!string.IsNullOrEmpty(SonrakiMesaj))
            {
                Hata(SonrakiMesaj);
                SonrakiMesaj = null;
            }
        }

        // Kurulum — Setup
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

        // Ana menü — Main menu
        void MenuKur()
        {
            menu = Bos(kok, "Menu");
            Tam(menu);
            ArkaPlanKarartma(menu.transform);
            var panel = Kutu(menu.transform, "MenuPanel", new Color(0.08f, 0.085f, 0.1f, 0.93f));
            menuPanel = panel.rectTransform;
            Yerlestir(menuPanel, new Vector2(0, 1), new Vector2(430, -540), new Vector2(740, 980));
            Golge(panel, 10);
            var s1 = Kutu(panel.transform, "Serit_Kafa", Renkler.Kafa);
            s1.rectTransform.anchorMin = new Vector2(0f, 1f); s1.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            s1.rectTransform.pivot = new Vector2(0.5f, 1f);
            s1.rectTransform.offsetMin = new Vector2(28f, -10f); s1.rectTransform.offsetMax = new Vector2(-3f, -2f);
            var s2 = Kutu(panel.transform, "Serit_Beden", Renkler.Beden);
            s2.rectTransform.anchorMin = new Vector2(0.5f, 1f); s2.rectTransform.anchorMax = new Vector2(1f, 1f);
            s2.rectTransform.pivot = new Vector2(0.5f, 1f);
            s2.rectTransform.offsetMin = new Vector2(3f, -10f); s2.rectTransform.offsetMax = new Vector2(-28f, -2f);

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

            sAna = Sayfa("Ana");
            var alt = Yazi(sAna.transform, "Bir kafa, bir beden, iki dünya.", 28, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(alt.rectTransform, new Vector2(0, 1), new Vector2(x + 10, -335), new Vector2(580, 44));
            Buton(sAna.transform, "ONLINE OYNA", new Vector2(x, -420), new Vector2(560, 92), Renkler.Kafa, Koyu, () => Sayfa(sOnline), 38, null, IkonOnline);
            Buton(sAna.transform, "LAN'DA OYNA", new Vector2(x, -526), new Vector2(560, 92), Renkler.Beden, Koyu, () => Sayfa(sLan), 38, null, IkonLan);
            Buton(sAna.transform, "SUNUM MODU  ·  TEK KİŞİ", new Vector2(x, -632), new Vector2(560, 92), Sari, Koyu, () => Sayfa(sSunum), 32, null, IkonSunum);
            Buton(sAna.transform, "KARAKTER", new Vector2(x - 189, -730), new Vector2(182, 78), new Color32(185, 140, 255, 255), Koyu, () => Sayfa(sKarakter), 24);
            Buton(sAna.transform, "ATÖLYE", new Vector2(x, -730), new Vector2(182, 78), new Color32(80, 214, 120, 255), Koyu, () => AgBaglanti.I.AtolyeBaslat(), 24);
            Buton(sAna.transform, "TOPLULUK", new Vector2(x + 189, -730), new Vector2(182, 78), ToplulukMor, Koyu, () => Sayfa(sTopluluk), 24);
            Buton(sAna.transform, "NASIL OYNANIR?", new Vector2(x - 142, -818), new Vector2(276, 72), new Color32(236, 233, 224, 255), Koyu, () => Sayfa(sNasil), 24);
            Buton(sAna.transform, "AYARLAR", new Vector2(x + 142, -818), new Vector2(276, 72), new Color32(236, 233, 224, 255), Koyu, () => Sayfa(sAyar), 24);
            Buton(sAna.transform, "ÇIKIŞ", new Vector2(x - 200, -916), new Vector2(160, 62), Hayalet, Soluk, Application.Quit, 24, null, IkonCikis);
            Buton(sAna.transform, "SIRALAMA", new Vector2(x - 20, -916), new Vector2(180, 62), Sari, Koyu, () => Sayfa(sSiralama), 22);
            Buton(sAna.transform, "BAŞARIMLAR", new Vector2(x + 180, -916), new Vector2(190, 62), new Color32(255, 138, 61, 255), Koyu, () => Sayfa(sBasarim), 22);

            sBasarim = Sayfa("Basarimlar");
            SayfaBasligi(sBasarim.transform, "BAŞARIMLAR", $"{Basarim.Hepsi.Length} başarım. Steam'e çıkınca aynıları orada da açılacak.", x);
            basarimSayi = Yazi(sBasarim.transform, "", 24, Sari, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(basarimSayi.rectTransform, new Vector2(0, 1), new Vector2(x + 10, -560), new Vector2(560, 36));
            var cubukArka = Kutu(sBasarim.transform, "BasarimCubuk", new Color32(40, 42, 50, 255));
            Yerlestir(cubukArka.rectTransform, new Vector2(0, 1), new Vector2(x + 520, -560), new Vector2(540, 14));
            basarimDolu = Kutu(cubukArka.transform, "Dolu", Sari);
            basarimDolu.rectTransform.anchorMin = new Vector2(0f, 0f);
            basarimDolu.rectTransform.anchorMax = new Vector2(0f, 1f);
            basarimDolu.rectTransform.pivot = new Vector2(0f, 0.5f);
            basarimDolu.rectTransform.anchoredPosition = Vector2.zero;
            basarimDolu.rectTransform.sizeDelta = new Vector2(0f, 0f);

            // 6 sütun × 5 satır kart; üstüne gelince açıklama aşağıda yazar — 6×5 cards; hover shows description below
            int bn = Basarim.Hepsi.Length;
            basarimKart = new Image[bn]; basarimIkon = new Image[bn]; basarimAd = new Text[bn];
            for (int i = 0; i < bn; i++)
            {
                int k = i;
                // 30'dan fazlaysa 6. satır sığsın diye satırlar sıklaşır — Rows tighten when there are more than 30 so a 6th row fits
                float adimY = bn > 30 ? 58f : 68f, boyY = bn > 30 ? 54f : 62f;
                float kx = 210 + (i % 6) * 190, ky = -622 - (i / 6) * adimY;
                var kart = Kutu(sBasarim.transform, "Basarim_" + Basarim.Hepsi[i].Id, KartRenk);
                Yerlestir(kart.rectTransform, new Vector2(0, 1), new Vector2(kx, ky), new Vector2(180, boyY));
                kart.raycastTarget = true;
                var ikon = new GameObject("Ikon", typeof(RectTransform), typeof(Image));
                ikon.transform.SetParent(kart.transform, false);
                var ii = ikon.GetComponent<Image>();
                ii.preserveAspect = true;
                ii.raycastTarget = false;
                var doku = Resources.Load<Texture2D>("Basarim/" + Basarim.Hepsi[i].Id);
                if (doku != null) ii.sprite = Sprite.Create(doku, new Rect(0, 0, doku.width, doku.height), new Vector2(0.5f, 0.5f));
                Yerlestir(ii.rectTransform, new Vector2(0f, 0.5f), new Vector2(31, 0), new Vector2(38, 38));
                var ad = Yazi(kart.transform, Basarim.Hepsi[i].Ad, 16, Color.white, baslikFont, TextAnchor.MiddleLeft);
                Yerlestir(ad.rectTransform, new Vector2(0f, 0.5f), new Vector2(115, 0), new Vector2(122, 56));
                ad.horizontalOverflow = HorizontalWrapMode.Wrap;
                ad.lineSpacing = 0.85f;
                var tetik = kart.gameObject.AddComponent<EventTrigger>();
                var giris = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                giris.callback.AddListener(_ => BasarimDetay(k));
                tetik.triggers.Add(giris);
                var tik = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
                tik.callback.AddListener(_ => BasarimDetay(k));
                tetik.triggers.Add(tik);
                basarimKart[i] = kart; basarimIkon[i] = ii; basarimAd[i] = ad;
            }
            basarimDetay = Yazi(sBasarim.transform, "", 21, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(basarimDetay.rectTransform, new Vector2(0, 1), new Vector2(x + 490, -985), new Vector2(760, 40));
            basarimDetay.supportRichText = true;
            GeriButonu(sBasarim.transform, x, -985);

            ToplulukSayfasiKur(x);

            sSiralama = Sayfa("Siralama");
            SayfaBasligi(sSiralama.transform, "SIRALAMA", "Bütün oyuncular arasında (internet gerekir).", x);
            siralamaGunBtn = Buton(sSiralama.transform, "GÜNÜN BULMACASI", new Vector2(x - 142, -575), new Vector2(276, 60), Hayalet, Color.white,
                () => SiralamaGoster(Siralama.Gunluk), 22);
            siralamaYildizBtn = Buton(sSiralama.transform, "TOPLAM YILDIZ", new Vector2(x + 142, -575), new Vector2(276, 60), Hayalet, Color.white,
                () => SiralamaGoster(Siralama.Yildiz), 22);
            siralamaYazi = Yazi(sSiralama.transform, "", 19, Color.white, metinFont, TextAnchor.UpperLeft);
            Yerlestir(siralamaYazi.rectTransform, new Vector2(0, 1), new Vector2(x + 10, -772), new Vector2(560, 330));
            siralamaYazi.supportRichText = true;
            siralamaYazi.lineSpacing = 1.05f;
            Buton(sSiralama.transform, "YENİLE", new Vector2(x + 142, -985), new Vector2(220, 62), Hayalet, Color.white,
                () => SiralamaGoster(siralamaTablo), 24);
            GeriButonu(sSiralama.transform, x, -985);

            sOnline = Sayfa("Online");
            SayfaBasligi(sOnline.transform, "ONLINE", "İnternetten, iki ayrı bilgisayardan oynayın.", x);
            Buton(sOnline.transform, "ODA KUR", new Vector2(x, -580), new Vector2(560, 96), Renkler.Kafa, Koyu, () => AgBaglanti.I.OnlineKur(), 40);
            Ayrac(sOnline.transform, "ya da arkadaşının odasına katıl", new Vector2(x, -670));
            kodGirdi = Girdi(sOnline.transform, "ODA KODU", new Vector2(x, -750), new Vector2(560, 92), true);
            Buton(sOnline.transform, "KATIL", new Vector2(x, -860), new Vector2(560, 92), Renkler.Beden, Koyu, () => AgBaglanti.I.OnlineKatil(kodGirdi.text), 38);
            GeriButonu(sOnline.transform, x);
            // Sağ sütun: arkadaşlar, istekler, açık odalara tek tıkla katılma — Right column: friends, requests, one-click join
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

            sLan = Sayfa("Lan");
            SayfaBasligi(sLan.transform, "LAN", "Aynı ağdaki iki bilgisayar için. İnternet sorun çıkarırsa yedek yol.", x);
            Buton(sLan.transform, "ODA AÇ", new Vector2(x, -580), new Vector2(560, 96), Renkler.Kafa, Koyu, () => AgBaglanti.I.LanKur(), 40);
            lanIpYazi = Yazi(sLan.transform, "", 24, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(lanIpYazi.rectTransform, new Vector2(0, 1), new Vector2(x, -645), new Vector2(560, 36));
            Ayrac(sLan.transform, "ya da IP ile katıl", new Vector2(x, -690));
            ipGirdi = Girdi(sLan.transform, "Host'un IP adresi", new Vector2(x, -770), new Vector2(560, 92), false);
            Buton(sLan.transform, "KATIL", new Vector2(x, -880), new Vector2(560, 92), Renkler.Beden, Koyu, () => AgBaglanti.I.LanKatil(ipGirdi.text), 38);
            GeriButonu(sLan.transform, x);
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

            // Sunum modu: istediğin bölümü doğrudan göster — Presentation mode: jump straight to any level
            sSunum = Sayfa("Sunum");
            SayfaBasligi(sSunum.transform, "SUNUM MODU", "Tek kişi iki karakteri Tab ile değiştirerek oynar.", x);
            var bolumYazi = Yazi(sSunum.transform, "Hangi bölümden başlansın?", 24, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(bolumYazi.rectTransform, new Vector2(0, 1), new Vector2(x + 10, -560), new Vector2(560, 36));
            // Sayfa her açılışta yenilenir (yıldızlar güncel kalsın) — Rebuilt on every open (keeps stars current)
            SunumIzgarasiYenile();
            GeriButonu(sSunum.transform, x, -995);

            sNasil = Sayfa("Nasil");
            SayfaBasligi(sNasil.transform, "NASIL OYNANIR?", "Biriniz defter sayfasında (2D), diğeriniz gerçek odada (3D).", x);
            nasilKafa = KontrolKarti(sNasil.transform, new Vector2(355, -745), Renkler.Kafa, "KAFA", "2D · SAYFA");
            nasilBeden = KontrolKarti(sNasil.transform, new Vector2(855, -745), Renkler.Beden, "BEDEN", "3D · ODA");
            NasilSatirlari();
            var kural = Yazi(sNasil.transform,
                "<color=#FFD54A>Sağ üstteki pencere</color> ortağının dünyasını gösterir. İkiniz de kendi çıkışınıza varınca\nbölüm biter. Her bölümden sonra <b>roller değişir</b>.",
                21, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(kural.rectTransform, new Vector2(0, 1), new Vector2(605, -990), new Vector2(1000, 58));
            // GERİ sağ üstte: geniş sayfada kartlara binmesin — BACK top-right so it doesn't overlap cards
            Buton(sNasil.transform, "GERİ", new Vector2(1060, -455), new Vector2(180, 60), Hayalet, Soluk, () => Sayfa(sAna), 24, null, IkonGeri);

            sAyar = Sayfa("Ayar");
            SayfaBasligi(sAyar.transform, "AYARLAR", "Ayarlar bu bilgisayarda kaydedilir.", x);
            // Izgara: iki sütun, üst -542, alt -980, aralık 16 px; sol üst kart -542 .. -830, satır 76 px — Grid: 2 cols, rows 76 px
            AyarKarti(sAyar.transform, "SES VE FARE", Renkler.Kafa, new Vector2(400, -686), new Vector2(580, 288));
            Kaydirici(sAyar.transform, "Müzik", new Vector2(400, -626), Ayarlar.Muzik, v => Ayarlar.Muzik = v, 520f);
            Kaydirici(sAyar.transform, "Efektler", new Vector2(400, -702), Ayarlar.Efekt, v => Ayarlar.Efekt = v, 520f);
            Kaydirici(sAyar.transform, "Fare hassasiyeti", new Vector2(400, -778), Mathf.InverseLerp(0.03f, 0.3f, Ayarlar.Fare),
                v => Ayarlar.Fare = Mathf.Lerp(0.03f, 0.3f, v), 520f);

            // Sol alt kart: yayıncı modu (-846 .. -980) — Bottom-left card: streamer mode
            AyarKarti(sAyar.transform, "YAYINCI MODU  ·  TWITCH", new Color32(145, 70, 255, 255), new Vector2(400, -913), new Vector2(580, 134));
            var yGirdi = Girdi(sAyar.transform, "Twitch kanal adın", new Vector2(400, -912), new Vector2(540, 42), false);
            yGirdi.textComponent.fontSize = 24;
            yGirdi.placeholder.GetComponent<Text>().fontSize = 20;
            yGirdi.text = Yayin.Kanal;
            yGirdi.onEndEdit.AddListener(v => { Yayin.Kanal = v; yGirdi.text = Yayin.Kanal; });
            var yNot = Yazi(sAyar.transform, "Boşsa kapalı · izleyiciler sohbete <b>!hizli  !sessiz  !isaretsiz  !alkis</b> yazar", 17, Soluk, metinFont, TextAnchor.MiddleLeft);
            yNot.supportRichText = true;
            yNot.horizontalOverflow = HorizontalWrapMode.Wrap;
            yNot.resizeTextForBestFit = true; yNot.resizeTextMinSize = 12; yNot.resizeTextMaxSize = 17;
            Yerlestir(yNot.rectTransform, new Vector2(0, 1), new Vector2(400, -955), new Vector2(540, 24));

            // Sağ üst kart: sesli sohbet (-542 .. -772) — Top-right card: voice chat
            AyarKarti(sAyar.transform, "SESLİ SOHBET", Renkler.Beden, new Vector2(910, -657), new Vector2(390, 230));
            Anahtar(sAyar.transform, "Sesli sohbet", new Vector2(910, -610), 350f, () => Ayarlar.SesliSohbet, () => Ayarlar.SesliSohbet = !Ayarlar.SesliSohbet);
            Anahtar(sAyar.transform, "Bas-konuş (V)", new Vector2(910, -658), 350f, () => Ayarlar.BasKonus, () => Ayarlar.BasKonus = !Ayarlar.BasKonus);
            var mkEtiket = Yazi(sAyar.transform, "Mikrofon", 24, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(mkEtiket.rectTransform, new Vector2(0, 1), new Vector2(910, -706), new Vector2(350, 44));
            var mk = Buton(sAyar.transform, "", new Vector2(985, -706), new Vector2(200, 42), new Color(1f, 1f, 1f, 0.12f), Color.white, MikrofonDegistir, 18);
            mikrofonYazi = mk.GetComponentInChildren<Text>();
            mikrofonYazi.resizeTextForBestFit = true; mikrofonYazi.resizeTextMinSize = 12; mikrofonYazi.resizeTextMaxSize = 18;
            DilCevirici.Atla(mikrofonYazi); // Cihaz adları çevrilmez ("Varsayılan" elle çevrilir) — Device names aren't translated ("Default" is done by hand)
            MikrofonYaz();
            var sesYardim = Yazi(sAyar.transform, "<b>T</b> = mikrofon aç/kapat. İnternet gerekir.", 16, Soluk, metinFont, TextAnchor.MiddleLeft);
            ayarSesYardim = sesYardim;
            sesYardim.resizeTextForBestFit = true; sesYardim.resizeTextMinSize = 12; sesYardim.resizeTextMaxSize = 16;
            Yerlestir(sesYardim.rectTransform, new Vector2(0, 1), new Vector2(910, -749), new Vector2(350, 22)); // Kartın altında tek satır (kart -772'de biter) — Single line below the card (card ends at -772)

            // Sağ alt kart: ekran ve paylaşım (-788 .. -980), satırlar 48 px — Bottom-right card: display and sharing
            AyarKarti(sAyar.transform, "EKRAN VE PAYLAŞIM", Sari, new Vector2(910, -884), new Vector2(390, 192));
            Anahtar(sAyar.transform, "Tam ekran", new Vector2(910, -854), 350f, () => Ayarlar.TamEkran, () => Ayarlar.TamEkran = !Ayarlar.TamEkran);
            var czEtiket = Yazi(sAyar.transform, "Çözünürlük", 24, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(czEtiket.rectTransform, new Vector2(0, 1), new Vector2(910, -902), new Vector2(350, 44));
            var cz = Buton(sAyar.transform, "", new Vector2(1010, -902), new Vector2(150, 42), new Color(1f, 1f, 1f, 0.12f), Color.white, CozunurlukDegistir, 20);
            Anahtar(sAyar.transform, "Paylaşım kartı", new Vector2(910, -950), 350f, () => KartAcik, () => KartAcik = !KartAcik);
            cozunurlukYazi = cz.GetComponentInChildren<Text>();
            Buton(sAyar.transform, "GERİ", new Vector2(1010, -470), new Vector2(180, 60), Hayalet, Soluk, () => Sayfa(sAna), 24, null, IkonGeri);
            // Dil, altyazı, renk körü ve tuşlar ayrı sayfada (bu sayfa dolu) — Language, subtitles, colorblind, keys on a separate page (this one is full)
            Buton(sAyar.transform, "ERİŞİM VE TUŞLAR", new Vector2(770, -470), new Vector2(270, 60), new Color32(145, 70, 255, 255), Color.white, () => Sayfa(sErisim), 22);
            ErisimKur(x);
            Dil.Degisti += () => { if (this == null) return; if (nasilKafa != null) NasilSatirlari(); ErisimYenile(); MikrofonYaz(); };
            TamEkranYaz();

            // Karakter: renk ve aksesuar (sağdaki karakterde canlı) — Character: color and accessories (live preview)
            sKarakter = Sayfa("Karakter");
            SayfaBasligi(sKarakter.transform, "KARAKTER", "Seçimin oyunda ortağına da görünür.", x);
            KarakterEtiketi("GÖVDE RENGİ", -552, x);
            // Dükkân: kilitli ürünler bölümlerde kazanılan yıldızlarla açılır — Shop: locked items unlock with stars earned in levels
            bakiyeYazi = Yazi(sKarakter.transform, "", 20, Sari, baslikFont, TextAnchor.MiddleRight);
            Yerlestir(bakiyeYazi.rectTransform, new Vector2(0, 1), new Vector2(x + 23, -552), new Vector2(700, 30));
            govdeBtn = new Button[Gorunum.GovdeRenkleri.Length];
            for (int i = 0; i < govdeBtn.Length; i++)
            {
                int no = i;
                govdeBtn[i] = RenkKutusu(sKarakter.transform, new Vector2(x - 285 + i * 70, -598), Gorunum.GovdeRenkleri[i], () =>
                {
                    if (!DukkandanAl(Dukkan.Tur.Govde, no)) return;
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
                kulaklikBtn[i] = RenkKutusu(sKarakter.transform, new Vector2(x - 285 + i * 70, -693), Gorunum.KulaklikRenkleri[i], () =>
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
                kalemBtn[i] = RenkKutusu(sKarakter.transform, new Vector2(x - 285 + i * 70, -788), Gorunum.KalemRenkleri[i], () =>
                {
                    if (!DukkandanAl(Dukkan.Tur.Kalem, no)) return;
                    int k = Ayarlar.Gorunum;
                    Ayarlar.Gorunum = Gorunum.Kod(Gorunum.Govde(k), Gorunum.Kulaklik(k), Gorunum.Aksesuar(k), no);
                    KarakterSecimiYenile();
                });
            }
            KarakterEtiketi("AKSESUAR  ·  kilitliler yıldızla açılır", -837, x);
            aksesuarBtn = new Button[Gorunum.AksesuarAdlari.Length];
            for (int i = 0; i < aksesuarBtn.Length; i++)
            {
                int no = i;
                aksesuarBtn[i] = Buton(sKarakter.transform, TrMetin.Buyuk(Gorunum.AksesuarAdlari[i]), new Vector2(x - 286 + i * 79, -883), new Vector2(72, 56),
                    Hayalet, Color.white, () =>
                    {
                        if (!DukkandanAl(Dukkan.Tur.Aksesuar, no)) return;
                        int k = Ayarlar.Gorunum;
                        Ayarlar.Gorunum = Gorunum.Kod(Gorunum.Govde(k), Gorunum.Kulaklik(k), no, Gorunum.Kalem(k));
                        KarakterSecimiYenile();
                    }, 15);
            }
            GeriButonu(sKarakter.transform, x);
            KarakterSecimiYenile();

            durumYazi = Yazi(menu.transform, "", 22, Sari, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(durumYazi.rectTransform, new Vector2(0, 0), new Vector2(535, 110), new Vector2(310, 64));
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

        void BasarimYaz()
        {
            int acik = Basarim.AcikSayisi, n = Basarim.Hepsi.Length;
            basarimSayi.text = $"{acik} / {n} açık";
            basarimDolu.rectTransform.sizeDelta = new Vector2(540f * acik / Mathf.Max(1, n), 0f);
            for (int i = 0; i < n; i++)
            {
                bool a = Basarim.Acik(Basarim.Hepsi[i].Id);
                basarimKart[i].color = a ? (Color)new Color32(70, 58, 22, 255) : new Color32(30, 31, 37, 235);
                basarimIkon[i].color = a ? Sari : new Color32(90, 92, 102, 255);
                basarimAd[i].color = a ? Color.white : new Color32(120, 122, 132, 255);
                var ol = basarimKart[i].GetComponent<Outline>();
                if (ol == null) ol = basarimKart[i].gameObject.AddComponent<Outline>();
                ol.effectColor = a ? (Color)Sari : new Color(0f, 0f, 0f, 0f);
                ol.effectDistance = new Vector2(2f, -2f);
            }
            basarimDetay.text = "<color=#AAACB4>Bir başarımın üstüne gel: nasıl açıldığını gör.</color>";
        }

        void BasarimDetay(int i)
        {
            var t = Basarim.Hepsi[i];
            bool a = Basarim.Acik(t.Id);
            basarimDetay.text = (a ? "<color=#FFD54A><b>" + t.Ad + "</b>  ·  AÇIK</color>   " : "<b>" + t.Ad + "</b>  <color=#AAACB4>· kilitli</color>   ") + t.Aciklama;
        }

        async void SiralamaGoster(string tablo)
        {
            siralamaTablo = tablo;
            bool gun = tablo == Siralama.Gunluk;
            siralamaGunBtn.GetComponent<Image>().color = gun ? Sari : Hayalet;
            siralamaGunBtn.GetComponentInChildren<Text>().color = gun ? Koyu : Color.white;
            siralamaYildizBtn.GetComponent<Image>().color = gun ? Hayalet : Sari;
            siralamaYildizBtn.GetComponentInChildren<Text>().color = gun ? Color.white : Koyu;
            siralamaYazi.text = "Yükleniyor...";
            int istek = ++siralamaIstek;
            string yazi = await Siralama.Getir(tablo);
            if (this == null || istek != siralamaIstek) return; // Bu arada başka sekmeye geçildiyse eski sonucu yazma — Drop stale result if the tab changed meanwhile
            siralamaYazi.text = (gun ? $"<color=#AAACB4>{Gunluk.TarihYaz(Gunluk.Bugun())}  ·  en kısa sürede bitirenler</color>\n\n"
                                     : "<color=#AAACB4>bütün bölümlerden toplanan en iyi yıldız</color>\n\n") + yazi;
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
            if (s == sAyar) { TamEkranYaz(); MikrofonYaz(); }
            if (s == sKarakter && govdeBtn != null) KarakterSecimiYenile();
            if (s == sSiralama) SiralamaGoster(siralamaTablo);
            if (s == sBasarim) BasarimYaz();
            if (s == sNasil && nasilKafa != null) NasilSatirlari();
            if (s == sErisim) ErisimYenile();
            if (s == sSunum) SunumIzgarasiYenile();
            if (s == sTopluluk) ToplulukSayfasiAcildi();
            if (s == sAyar && ayarSesYardim != null)
                ayarSesYardim.text = $"<b>{Tuslar.Ad(Eylem.Mikrofon)}</b> = mikrofon aç/kapat. İnternet gerekir.";
            menuPanelGenislik = s == sNasil || s == sLan || s == sSunum || s == sOnline || s == sAyar || s == sErisim || s == sTopluluk ? 1120f : s == sBasarim ? 1260f : 740f;
            if (s == sOnline) arkSurum = -1;
            if (s == sOnline && kodGirdi != null && string.IsNullOrEmpty(kodGirdi.text))
                kodGirdi.text = PlayerPrefs.GetString("kn_sonkod", "");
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

        Transform KontrolKarti(Transform t, Vector2 konum, Color renk, string ad, string cihaz)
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
            var ayr = Kutu(kart.transform, "Ayrac", new Color(1f, 1f, 1f, 0.08f));
            ayr.sprite = null;
            Yerlestir(ayr.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -345), new Vector2(422, 2));
            return kart.transform;
        }

        Transform nasilKafa, nasilBeden;
        Text ayarSesYardim, erisimNot;
        readonly System.Collections.Generic.List<System.Action> erisimYenile = new System.Collections.Generic.List<System.Action>();
        int bekleyenTus = -1;
        float bekleyenZaman;

        // Erişim: sol sütun 110..560, sağ 580..1105; üst -542, alt -980 — Access page grid: left 110..560, right 580..1105
        void ErisimKur(float x)
        {
            sErisim = Sayfa("Erisim");
            var t = sErisim.transform;
            SayfaBasligi(t, "ERİŞİM", "Dil, altyazı, renk ve tuşlar.", x);
            Buton(t, "GERİ", new Vector2(1010, -470), new Vector2(180, 60), Hayalet, Soluk, () => Sayfa(sAyar), 24, null, IkonGeri);

            // DİL VE ARAYÜZ (-542 .. -650): dil başlık satırında, altında oyun içi arayüz boyutu — Language on the title row, HUD size below
            AyarKarti(t, "DİL · ARAYÜZ", Renkler.Kafa, new Vector2(335, -596), new Vector2(450, 108));
            SecimButonu(t, "Türkçe", new Vector2(404, -568), 104f, () => !Dil.Ingilizce, () => Dil.Ingilizce = false, 18);
            SecimButonu(t, "English", new Vector2(512, -568), 92f, () => Dil.Ingilizce, () => Dil.Ingilizce = true, 18);
            var ayEtiket = Yazi(t, "Arayüz boyutu", 24, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(ayEtiket.rectTransform, new Vector2(0, 1), new Vector2(235, -618), new Vector2(210, 40));
            string[] ayAd = { "%100", "%115", "%130" };
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                SecimButonu(t, ayAd[i], new Vector2(377 + i * 72, -618), 66f, () => Erisim.ArayuzBoyut == n, () => Erisim.ArayuzBoyut = n, 16);
            }

            // ALTYAZI (-666 .. -822)
            AyarKarti(t, "ALTYAZI VE SES", Renkler.Beden, new Vector2(335, -748), new Vector2(450, 164)); // -666 .. -830
            var ab = Yazi(t, "Altyazı boyutu", 24, Color.white, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(ab.rectTransform, new Vector2(0, 1), new Vector2(235, -720), new Vector2(210, 40)); // Sol kenar 130: alttaki anahtarla hizalı — Left edge 130: aligned with the toggle below
            string[] boy = { "KÜÇÜK", "ORTA", "BÜYÜK" };
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                SecimButonu(t, boy[i], new Vector2(377 + i * 72, -720), 66f, () => Erisim.AltyaziBoyut == n, () => Erisim.AltyaziBoyut = n, 16); // 344..554: kart içinde (sağ kenar 560) — inside the card (right edge 560)
            }
            Anahtar(t, "Altyazı arka planı", new Vector2(335, -763), 410f, () => Erisim.AltyaziArka, () => Erisim.AltyaziArka = !Erisim.AltyaziArka);
            Anahtar(t, "Ses işaretleri", new Vector2(335, -807), 410f, () => Erisim.SesIsaretleri, () => Erisim.SesIsaretleri = !Erisim.SesIsaretleri);

            // RENK VE KONTRAST (-838 .. -980): renk körü + yüksek kontrast — color-blind + high contrast
            AyarKarti(t, "RENK VE KONTRAST", Sari, new Vector2(335, -909), new Vector2(450, 142));
            Anahtar(t, "Renk körü modu", new Vector2(335, -906), 410f, () => Erisim.RenkKoru, () => Erisim.RenkKoru = !Erisim.RenkKoru);
            Anahtar(t, "Yüksek kontrast", new Vector2(335, -952), 410f, () => Erisim.YuksekKontrast, () => Erisim.YuksekKontrast = !Erisim.YuksekKontrast);

            // TUŞLAR (-542 .. -980): 2 sütun × 8 satır, altta VARSAYILAN — KEYS: 2×8, DEFAULT at bottom
            AyarKarti(t, "TUŞLAR", new Color32(145, 70, 255, 255), new Vector2(842, -761), new Vector2(525, 438));
            for (int i = 0; i < Tuslar.Varsayilan.Length; i++)
            {
                int e = i;
                float sx = i < 8 ? 600f : 862f, sy = -602f - (i % 8) * 40f;
                var et = Yazi(t, Tuslar.Adlar[i], 17, Color.white, metinFont, TextAnchor.MiddleLeft);
                et.resizeTextForBestFit = true; et.resizeTextMinSize = 12; et.resizeTextMaxSize = 17;
                Yerlestir(et.rectTransform, new Vector2(0, 1), new Vector2(sx + 82f, sy), new Vector2(164, 34));
                var tb = Buton(t, "", new Vector2(sx + 205f, sy), new Vector2(72, 34), new Color32(238, 236, 228, 255), Koyu, () =>
                {
                    bekleyenTus = e; bekleyenZaman = Time.unscaledTime;
                    if (erisimNot) erisimNot.text = "Bir tuşa bas...";
                    ErisimYenile();
                }, 17);
                var tyazi = tb.GetComponentInChildren<Text>();
                DilCevirici.Atla(tyazi);
                var tarka = tb.GetComponent<Image>();
                erisimYenile.Add(() =>
                {
                    bool bekliyor = bekleyenTus == e;
                    tyazi.text = bekliyor ? "..." : Tuslar.Ad((Eylem)e);
                    tarka.color = bekliyor ? (Color)Sari : (Color)new Color32(238, 236, 228, 255);
                });
            }
            // Not başlık satırının sağında; alt satırda tek basışla fırlatma — Note on the title row's right; one-press throw on the bottom row
            erisimNot = Yazi(t, "Değiştirmek için tıkla, sonra bir tuşa bas.", 16, Soluk, metinFont, TextAnchor.MiddleRight);
            erisimNot.resizeTextForBestFit = true; erisimNot.resizeTextMinSize = 11; erisimNot.resizeTextMaxSize = 16;
            Yerlestir(erisimNot.rectTransform, new Vector2(0, 1), new Vector2(925, -566), new Vector2(330, 30));
            Anahtar(t, "Tek basışla fırlat", new Vector2(770, -948), 330f, () => Erisim.TekBasisFirlat, () => Erisim.TekBasisFirlat = !Erisim.TekBasisFirlat);
            Buton(t, "VARSAYILAN", new Vector2(1017, -948), new Vector2(150, 38), Hayalet, Color.white, () =>
            {
                Tuslar.Sifirla(); bekleyenTus = -1;
                if (erisimNot) erisimNot.text = "Varsayılan tuşlara dönüldü.";
                ErisimYenile();
            }, 16);
            ErisimYenile();
        }

        void SecimButonu(Transform t, string ad, Vector2 konum, float gen, System.Func<bool> secili, System.Action sec, int punto = 20)
        {
            Button b = null;
            b = Buton(t, ad, konum, new Vector2(gen, 40), Hayalet, Color.white, () => { sec(); ErisimYenile(); }, punto);
            var y = b.GetComponentInChildren<Text>();
            y.horizontalOverflow = HorizontalWrapMode.Overflow;
            var a = b.GetComponent<Image>();
            erisimYenile.Add(() =>
            {
                bool s = secili();
                a.color = s ? (Color)new Color32(80, 214, 120, 255) : new Color(1f, 1f, 1f, 0.1f);
                y.color = s ? Koyu : Soluk;
            });
        }

        void ErisimYenile()
        {
            foreach (var y in erisimYenile) y();
            foreach (var y in anahtarYenile) y();
        }

        /// <summary>Tuş bekleniyorsa basılan ilk tuşu ata (Esc: vazgeç) — If waiting, bind the first key pressed (Esc: cancel)</summary>
        void TusBekle()
        {
            if (bekleyenTus < 0) return;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb == null) return;
            if (aktifSayfa != sErisim) { bekleyenTus = -1; return; }
            if (Time.unscaledTime - bekleyenZaman < 0.15f) return;
            if (kb.escapeKey.wasPressedThisFrame)
            {
                bekleyenTus = -1; if (erisimNot) erisimNot.text = "Değiştirmek için tıkla, sonra bir tuşa bas."; ErisimYenile(); return;
            }
            foreach (var k in kb.allKeys)
            {
                if (k == null || !k.wasPressedThisFrame) continue;
                if (Tuslar.Yasak(k.keyCode)) { if (erisimNot) erisimNot.text = "Bu tuş atanamaz (Esc, Tab, M, F1–F12, 1–4)."; return; }
                bool takas = Tuslar.Ata((Eylem)bekleyenTus, k.keyCode);
                bekleyenTus = -1;
                if (erisimNot) erisimNot.text = takas ? "Bu tuş zaten kullanılıyor, yer değiştirildi." : "Değiştirmek için tıkla, sonra bir tuşa bas.";
                ErisimYenile();
                return;
            }
        }

        void NasilSatirlari()
        {
            string T(Eylem e) => "[" + Tuslar.Ad(e) + "]";
            Transform Kap(Transform kart)
            {
                var eski = kart.Find("Satirlar");
                if (eski != null) Destroy(eski.gameObject);
                var go = Bos(kart, "Satirlar");
                Tam(go);
                return go.transform;
            }
            var k = Kap(nasilKafa);
            TusSatiri(k, -128, T(Eylem.KafaSol), T(Eylem.KafaSag), "yürü", "   ", T(Eylem.KafaZipla), "zıpla");
            TusSatiri(k, -180, "{sol}", "sürükle: kalemle çiz");
            TusSatiri(k, -232, "{sag}", "/", T(Eylem.Isaret), "işaret (ping)");
            TusSatiri(k, -284, "<salter>", "Şalter odanın kapısını açar");
            TusSatiri(k, -370, "<goz>", "~Sahte camları sadece sen görürsün.");
            var b = Kap(nasilBeden);
            TusSatiri(b, -128, T(Eylem.BedenIleri), T(Eylem.BedenSol), T(Eylem.BedenGeri), T(Eylem.BedenSag), "yürü", "   ", "{fare}", "bak");
            TusSatiri(b, -180, T(Eylem.BedenZipla), "zıpla", "   ", T(Eylem.BedenEgil), "eğil");
            TusSatiri(b, -232, "{sol}", "kutuyu tut / bırak");
            TusSatiri(b, -284, T(Eylem.BedenSabitle), "sabitle", "   ", T(Eylem.BedenFirlat), "fırlat");
            TusSatiri(b, -326, "<isik>", "Işıktaki kutu sayfaya gölge düşürür");
            TusSatiri(b, -370, "<goz>", "~Gizli platformları sadece sen görürsün.");
        }

        readonly System.Collections.Generic.Dictionary<string, Sprite> ikonOnbellek = new System.Collections.Generic.Dictionary<string, Sprite>();

        Sprite IkonYukle(string ad)
        {
            if (ikonOnbellek.TryGetValue(ad, out var sp)) return sp;
            var d = Resources.Load<Texture2D>("Ikon/" + ad);
            sp = d != null ? Sprite.Create(d, new Rect(0, 0, d.width, d.height), new Vector2(0.5f, 0.5f)) : null;
            ikonOnbellek[ad] = sp;
            return sp;
        }

        /// <summary>[X] tuş, {sol}/{sag}/{fare} fare, &lt;ad&gt; Resources/Ikon, ~metin sarı vurgu — [X] key, mouse icons, &lt;name&gt; icon, ~text yellow</summary>
        void TusSatiri(Transform kart, float y, params string[] parca)
        {
            float x = 24f;
            const float Yuk = 36f;
            foreach (var p in parca)
            {
                if (p.StartsWith("[") && p.EndsWith("]"))
                {
                    string ad = p.Substring(1, p.Length - 2);
                    var tYazi = Yazi(kart, ad, 18, Koyu, baslikFont, TextAnchor.MiddleCenter);
                    float w = Mathf.Max(Yuk, tYazi.preferredWidth + 22f);
                    var alt = Kutu(kart, "TusAlt_" + ad, new Color32(120, 122, 132, 255));
                    alt.raycastTarget = false;
                    Yerlestir(alt.rectTransform, new Vector2(0, 1), new Vector2(x + w / 2f, y - 3f), new Vector2(w, Yuk));
                    var ust = Kutu(kart, "Tus_" + ad, new Color32(238, 236, 228, 255));
                    ust.raycastTarget = false;
                    Yerlestir(ust.rectTransform, new Vector2(0, 1), new Vector2(x + w / 2f, y), new Vector2(w, Yuk - 2f));
                    tYazi.transform.SetAsLastSibling();
                    Yerlestir(tYazi.rectTransform, new Vector2(0, 1), new Vector2(x + w / 2f, y), new Vector2(w, Yuk));
                    x += w + 6f;
                }
                else if (p.StartsWith("{") && p.EndsWith("}"))
                {
                    string ad = p == "{sol}" ? "fare_sol" : p == "{sag}" ? "fare_sag" : "fare";
                    var im = Kutu(kart, "Fare", Color.white);
                    im.sprite = IkonYukle(ad); im.type = Image.Type.Simple; im.preserveAspect = true; im.raycastTarget = false;
                    Yerlestir(im.rectTransform, new Vector2(0, 1), new Vector2(x + 14f, y), new Vector2(28f, 38f));
                    x += 34f;
                }
                else if (p.StartsWith("<") && p.EndsWith(">"))
                {
                    var im = Kutu(kart, "Ikon", p == "<goz>" ? Sari : Soluk);
                    im.sprite = IkonYukle(p.Substring(1, p.Length - 2)); im.type = Image.Type.Simple; im.preserveAspect = true; im.raycastTarget = false;
                    Yerlestir(im.rectTransform, new Vector2(0, 1), new Vector2(x + 15f, y), new Vector2(30f, 30f));
                    x += 42f;
                }
                else if (string.IsNullOrWhiteSpace(p)) x += 16f;
                else
                {
                    bool vurgu = p.StartsWith("~");
                    string m = Dil.T(vurgu ? p.Substring(1) : p);
                    var t = Yazi(kart, m, vurgu ? 19 : 21, vurgu ? Sari : Color.white, metinFont, TextAnchor.MiddleLeft);
                    DilCevirici.Atla(t);
                    t.horizontalOverflow = HorizontalWrapMode.Overflow;
                    float w = t.preferredWidth + 4f;
                    Yerlestir(t.rectTransform, new Vector2(0, 1), new Vector2(x + 2f + w / 2f, y), new Vector2(w, 34f));
                    x += w + 8f;
                }
            }
        }

        readonly System.Collections.Generic.List<System.Action> anahtarYenile = new System.Collections.Generic.List<System.Action>();

        void KarakterEtiketi(string s, float y, float x)
        {
            var e = Yazi(sKarakter.transform, s, 20, Soluk, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(e.rectTransform, new Vector2(0, 1), new Vector2(x - 33, y), new Vector2(560, 30));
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
            int k = Dukkan.Dogrula(Ayarlar.Gorunum);
            if (k != Ayarlar.Gorunum) Ayarlar.Gorunum = k;
            for (int i = 0; i < govdeBtn.Length; i++)
            {
                SeciliIsaretle(govdeBtn[i], i == Gorunum.Govde(k));
                KilitGoster(govdeBtn[i], Dukkan.Tur.Govde, i, Gorunum.GovdeRenkleri[i]);
            }
            for (int i = 0; i < kulaklikBtn.Length; i++) SeciliIsaretle(kulaklikBtn[i], i == Gorunum.Kulaklik(k));
            for (int i = 0; i < kalemBtn.Length; i++)
            {
                SeciliIsaretle(kalemBtn[i], i == Gorunum.Kalem(k));
                KilitGoster(kalemBtn[i], Dukkan.Tur.Kalem, i, Gorunum.KalemRenkleri[i]);
            }
            for (int i = 0; i < aksesuarBtn.Length; i++)
            {
                bool sec = i == Gorunum.Aksesuar(k);
                bool acik = Dukkan.Acik(Dukkan.Tur.Aksesuar, i);
                aksesuarBtn[i].GetComponent<Image>().color = sec ? Sari : acik ? Hayalet : new Color(1f, 1f, 1f, 0.06f);
                var t = aksesuarBtn[i].GetComponentInChildren<Text>();
                t.color = sec ? Koyu : acik ? Color.white : Sari;
                t.text = acik ? TrMetin.Buyuk(Gorunum.AksesuarAdlari[i]) : TrMetin.Buyuk(Gorunum.AksesuarAdlari[i]) + "\n    " + Dukkan.Fiyat(Dukkan.Tur.Aksesuar, i);
                t.fontSize = acik ? 15 : 13;
                YildizRozeti(aksesuarBtn[i].transform, !acik, new Vector2(-7f, -11f), 15f);
            }
            if (bakiyeYazi) bakiyeYazi.text = $"DÜKKÂN  ·  harcanabilir {Dukkan.Bakiye} yıldızın var  (toplam {Dukkan.ToplamYildiz})";
        }

        static void KilitGoster(Button b, Dukkan.Tur tur, int no, Color renk)
        {
            bool acik = Dukkan.Acik(tur, no), zorOdul = Dukkan.ZorOdulu(tur, no);
            b.GetComponent<Image>().color = acik ? renk : Color.Lerp(renk, Koyu, 0.6f);
            var t = b.GetComponentInChildren<Text>();
            t.text = acik ? "" : zorOdul ? "ZOR" : Dukkan.Fiyat(tur, no).ToString();
            t.color = zorOdul ? (Color)new Color32(255, 150, 120, 255) : Sari;
            t.alignment = zorOdul ? TextAnchor.MiddleCenter : TextAnchor.LowerCenter;
            YildizRozeti(b.transform, !acik && !zorOdul, new Vector2(0f, 9f), 22f);
        }

        /// <summary>Kodla çizilmiş yıldız rozeti (yazı tipinde ★ olmayabilir) — Code-drawn star badge (font may lack ★)</summary>
        static void YildizRozeti(Transform t, bool goster, Vector2 konum, float boyut)
        {
            var eski = t.Find("Kilit");
            if (!goster) { if (eski) eski.gameObject.SetActive(false); return; }
            Image im;
            if (eski) { im = eski.GetComponent<Image>(); eski.gameObject.SetActive(true); }
            else
            {
                var go = new GameObject("Kilit", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(t, false);
                im = go.GetComponent<Image>();
                im.sprite = YildizSprite();
                im.preserveAspect = true;
                im.raycastTarget = false;
            }
            im.color = Sari;
            Yerlestir(im.rectTransform, new Vector2(0.5f, 0.5f), konum, new Vector2(boyut, boyut));
        }

        bool DukkandanAl(Dukkan.Tur tur, int no)
        {
            if (Dukkan.Acik(tur, no)) return true;
            if (Dukkan.ZorOdulu(tur, no))
            {
                Durum($"Alev kalem: zor modda {Zor.KalemIcin} bölüm bitir ({Zor.Sayi}/{Zor.KalemIcin}).");
                return false;
            }
            int fiyat = Dukkan.Fiyat(tur, no);
            if (!Dukkan.SatinAl(tur, no))
            {
                Durum($"{Dukkan.Ad(tur, no)}: {fiyat} yıldız lazım, sende {Dukkan.Bakiye} var.");
                return false;
            }
            Durum($"{Dukkan.Ad(tur, no)} açıldı! ({fiyat} yıldız)");
            Basarim.DukkandanAlindi();
            SesYonetici.Cal(Ses.BolumBitti, 1.3f);
            return true;
        }

        static void SeciliIsaretle(Button b, bool sec)
        {
            b.GetComponent<Outline>().enabled = sec;
            b.transform.localScale = Vector3.one * (sec ? 1.12f : 1f);
        }

        // Hızlı mesaj (1-4) — Quick messages (1-4)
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
            TakimKarnesi.Mesaj();   // Takım karnesinin iletişim notu için — for the team report card's communication grade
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
            hizliMesajArka.rectTransform.localScale = Vector3.one * (Mathf.Lerp(0.6f, 1f, 1f - Mathf.Pow(1f - giris, 3f)) * hudOlcek);
        }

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

        void MikrofonDegistir()
        {
            var liste = SesliSohbet.Mikrofonlar();
            int i = liste.IndexOf(Ayarlar.Mikrofon);
            Ayarlar.Mikrofon = liste[(i + 1) % liste.Count]; // Bulunamazsa (i = -1) varsayılana döner — If not found (i = -1) wraps to default
            MikrofonYaz();
        }

        void MikrofonYaz()
        {
            if (!mikrofonYazi) return;
            string m = Ayarlar.Mikrofon;
            if (string.IsNullOrEmpty(m)) { mikrofonYazi.text = Dil.T("Varsayılan"); mikrofonYazi.color = Color.white; return; }
            mikrofonYazi.text = SesliSohbet.KisaAd(m);
            // Kayıtlı mikrofon takılı değilse soluk (Vivox varsayılanı kullanır) — Dimmed if saved mic is unplugged (Vivox uses default)
            mikrofonYazi.color = SesliSohbet.Mikrofonlar().Contains(m) ? Color.white : Soluk;
        }

        void CozunurlukDegistir()
        {
            var liste = Ayarlar.Cozunurlukler();
            if (liste.Count == 0) return;
            int i = liste.FindIndex(v => v.x == Screen.width && v.y == Screen.height);
            var yeni = liste[(i + 1) % liste.Count];
            Ayarlar.Cozunurluk = yeni;
            if (cozunurlukYazi) cozunurlukYazi.text = $"{yeni.x} × {yeni.y}";
        }

        // Lobi — Lobby
        void LobiKur()
        {
            lobi = Bos(kok, "Lobi");
            Tam(lobi);
            ArkaPlanKarartma(lobi.transform);
            // Açık defter sayfasında beyaz yazı kayboluyordu: koyu yarı saydam perde — White text vanished on the light page: dark overlay
            var perde = Kutu(lobi.transform, "Perde", new Color(0.07f, 0.075f, 0.09f, 0.78f));
            Tam(perde.gameObject);

            var b = Yazi(lobi.transform, "LOBİ", 72, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(b.rectTransform, new Vector2(0, 1), new Vector2(400, -110), new Vector2(560, 90));
            Golge(b, 4);

            var cip = Kutu(lobi.transform, "KodCip", KartRenk);
            Yerlestir(cip.rectTransform, new Vector2(0, 1), new Vector2(520, -215), new Vector2(800, 96));
            lobiKodEtiket = Yazi(cip.transform, "ODA KODU", 20, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(lobiKodEtiket.rectTransform, new Vector2(0, 0.5f), new Vector2(150, 0), new Vector2(240, 40));
            lobiKod = Yazi(cip.transform, "", 46, Renkler.Kafa, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(lobiKod.rectTransform, new Vector2(0, 0.5f), new Vector2(590, 0), new Vector2(560, 70));
            kopyalaBtn = Buton(cip.transform, "KOPYALA", new Vector2(-95, 0), new Vector2(160, 60), Sari, Koyu, KoduKopyala, 22, new Vector2(1, 0.5f));

            // Başlangıç bölümü seçici: odayı kuran değiştirir, geçilenler açık — Start-level picker: host only, cleared levels unlocked
            var bc = Kutu(lobi.transform, "BolumCip", KartRenk);
            Yerlestir(bc.rectTransform, new Vector2(0, 1), new Vector2(1240, -215), new Vector2(560, 96));
            var be = Yazi(bc.transform, "BAŞLANGIÇ BÖLÜMÜ", 18, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(be.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(400, 26));
            lobiBolumEtiket = be;
            lobiBolum = Yazi(bc.transform, "", 32, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(lobiBolum.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(380, 50));
            lobiBolumTik = Buton(bc.transform, "", new Vector2(0, -10), new Vector2(380, 56), new Color(1f, 1f, 1f, 0.04f), Color.white,
                LobiBolumSeciciAc, 18, new Vector2(0.5f, 0.5f));
            for (int i = 0; i < 3; i++)
                lobiYildiz[i] = YildizResmi(bc.transform, new Vector2(0f, 1f), new Vector2(102 + i * 26, -19), 22f);
            lobiBolumGeri = Buton(bc.transform, "<", new Vector2(50, 0), new Vector2(64, 64), Renkler.Kafa, Koyu,
                () => OyunDurumu.I.BolumSecRpc(Bolum.Sirada(Bolum.Konum(OyunDurumu.I.SeciliBolum.Value) - 1)), 34, new Vector2(0, 0.5f));
            lobiBolumIleri = Buton(bc.transform, ">", new Vector2(-50, 0), new Vector2(64, 64), Renkler.Kafa, Koyu,
                () => OyunDurumu.I.BolumSecRpc(Bolum.Sirada(Bolum.Konum(OyunDurumu.I.SeciliBolum.Value) + 1)), 34, new Vector2(1, 0.5f));

            // Hikâye modu (kuran açar): yeni dünyalara girerken sesli konuşmalar — Story mode (host): voiced talks on entering new worlds
            var hc = Kutu(lobi.transform, "HikayeCip", KartRenk);
            // Üç çip yan yana: HİKÂYE · ZOR · YAVAŞ (1550 .. 1882) — Three chips side by side
            Yerlestir(hc.rectTransform, new Vector2(0, 1), new Vector2(1604, -215), new Vector2(108, 96));
            var he = Yazi(hc.transform, "HİKÂYE", 16, Soluk, metinFont, TextAnchor.MiddleCenter);
            he.resizeTextForBestFit = true; he.resizeTextMinSize = 12; he.resizeTextMaxSize = 16;
            Yerlestir(he.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(100, 26));
            lobiHikaye = Buton(hc.transform, "AÇIK", new Vector2(0, -12), new Vector2(96, 48), Color.white, Koyu,
                () => OyunDurumu.I.HikayeModuRpc(!OyunDurumu.I.HikayeModu.Value), 19, new Vector2(0.5f, 0.5f));
            lobiHikayeYazi = lobiHikaye.GetComponentInChildren<Text>();
            lobiHikayeArka = lobiHikaye.GetComponent<Image>();

            // Zor mod (kuran açar): yarım mürekkep, kısa hedef süre, ipucu yok — Hard mode (host): half ink, short target time, no hints
            var zc = Kutu(lobi.transform, "ZorCip", KartRenk);
            Yerlestir(zc.rectTransform, new Vector2(0, 1), new Vector2(1716, -215), new Vector2(108, 96));
            var ze = Yazi(zc.transform, "ZOR MOD", 16, new Color32(240, 110, 110, 255), metinFont, TextAnchor.MiddleCenter);
            ze.resizeTextForBestFit = true; ze.resizeTextMinSize = 12; ze.resizeTextMaxSize = 16;
            Yerlestir(ze.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(100, 26));
            lobiZor = Buton(zc.transform, "KAPALI", new Vector2(0, -12), new Vector2(96, 48), Color.white, Koyu,
                () => OyunDurumu.I.ZorModRpc(!OyunDurumu.I.ZorMod.Value), 19, new Vector2(0.5f, 0.5f));
            lobiZorYazi = lobiZor.GetComponentInChildren<Text>();
            lobiZorArka = lobiZor.GetComponent<Image>();

            // Yavaş mod (Erişim+, kuran açar): oyun %75 hızda — Slow mode (Access+, host): game at 75%
            var yc = Kutu(lobi.transform, "YavasCip", KartRenk);
            Yerlestir(yc.rectTransform, new Vector2(0, 1), new Vector2(1828, -215), new Vector2(108, 96));
            var ye = Yazi(yc.transform, "YAVAŞ %75", 16, new Color32(110, 190, 255, 255), metinFont, TextAnchor.MiddleCenter);
            ye.resizeTextForBestFit = true; ye.resizeTextMinSize = 12; ye.resizeTextMaxSize = 16;
            Yerlestir(ye.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -18), new Vector2(100, 26));
            lobiYavas = Buton(yc.transform, "KAPALI", new Vector2(0, -12), new Vector2(96, 48), Color.white, Koyu,
                () => OyunDurumu.I.YavasModRpc(!OyunDurumu.I.YavasMod.Value), 19, new Vector2(0.5f, 0.5f));
            lobiYavasYazi = lobiYavas.GetComponentInChildren<Text>();
            lobiYavasArka = lobiYavas.GetComponent<Image>();

            // Günün bulmacası (kuran açar): her gün herkese aynı bölüm ve kural — Daily puzzle (host): same level and rule for everyone
            lobiGunluk = Buton(lobi.transform, "GÜNÜN BULMACASI", new Vector2(1715, -312), new Vector2(330, 64), KartRenk, Color.white,
                () => OyunDurumu.I.GunlukRpc(!OyunDurumu.I.GunlukMod.Value), 22);
            lobiGunlukYazi = lobiGunluk.GetComponentInChildren<Text>();
            lobiGunlukArka = lobiGunluk.GetComponent<Image>();

            kafaKart = RolKartiKur(new Vector2(400, -590), Rol.Kafa, "KAFA", "2D · SAYFA",
                "Defter sayfasında yürür, zıplar\nKalemle köprü çizer\nŞalterle odanın kapısını açar\nSahte camları görür");
            bedenKart = RolKartiKur(new Vector2(960, -590), Rol.Beden, "BEDEN", "3D · ODA",
                "Gerçek odada yürür, zıplar\nKutuları taşır, fırlatır\nGölgeyle sayfaya basamak kurar\nGizli platformları görür");

            // Atölye: kuran açar, iki koltuk da dolu olmalı — Workshop: host opens it, both seats must be filled
            lobiAtolye = Buton(lobi.transform, "ATÖLYE", new Vector2(1438, -915), new Vector2(236, 100), KartRenk, Color.white,
                () => OyunDurumu.I.AtolyeAcRpc(), 28);
            LobiToplulukKur();
            lobiAtolyeYazi = lobiAtolye.GetComponentInChildren<Text>();
            lobiAtolyeYazi.supportRichText = true;

            var hz = Buton(lobi.transform, "HAZIR", new Vector2(680, -915), new Vector2(1080, 100), Color.white, Koyu, () => OyunDurumu.I.HazirRpc(), 42);
            hazirYazi = hz.GetComponentInChildren<Text>();
            hazirArka = hz.GetComponent<Image>();

            lobiAlt = Yazi(lobi.transform, "", 24, Color.white, metinFont, TextAnchor.MiddleCenter);
            lobiAlt.horizontalOverflow = HorizontalWrapMode.Overflow;
            Golge(lobiAlt, 2);
            Yerlestir(lobiAlt.rectTransform, new Vector2(0, 1), new Vector2(680, -1000), new Vector2(1080, 40));

            var lp = Kutu(lobi.transform, "ArkadasCagir", KartRenk);
            lobiArkPanel = lp.gameObject;
            Yerlestir(lp.rectTransform, new Vector2(0, 1), new Vector2(1560, -590), new Vector2(480, 476));
            Golge(lp, 8);
            var lpSerit = Kutu(lp.transform, "Serit", Renkler.Beden);
            lpSerit.raycastTarget = false;
            Yerlestir(lpSerit.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(480, 8));
            lobiArkBaslik = Yazi(lp.transform, "ARKADAŞINI ÇAĞIR", 28, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(lobiArkBaslik.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -45), new Vector2(440, 76));
            for (int i = 0; i < lobiArk.Length; i++)
                lobiArk[i] = ArkSatirKur(lp.transform, new Vector2(240, -105 - i * 72), 440f);

            Buton(lobi.transform, "AYRIL", new Vector2(-150, -70), new Vector2(200, 64), new Color32(224, 72, 80, 255), Color.white, () => AgBaglanti.I.Ayril(), 26, new Vector2(1, 1), IkonGeri);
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

        // Oyun içi — In-game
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
            Yerlestir(bp.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -62), new Vector2(820, 96)); // Dünya adı da sığsın (sağdaki panele değmeden) — Fit world name too, without touching the right panel
            hudBolum = Yazi(bp.transform, "", 26, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(hudBolum.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -32), new Vector2(800, 44));
            hudSure = Yazi(bp.transform, "", 24, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(hudSure.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 24), new Vector2(800, 36));

            ipucuPanel = Kutu(hud.transform, "IpucuPanel", HudPanel);
            // Sağ alttaki AYRIL butonuyla çakışmasın diye sola kaydırıldı — Shifted left to avoid the LEAVE button
            Yerlestir(ipucuPanel.rectTransform, new Vector2(0.5f, 0f), new Vector2(-60, 72), new Vector2(1440, 100));
            hudIpucu = Yazi(ipucuPanel.transform, "", 26, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(hudIpucu.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1390, 90));

            // Ek ipucu kartı: açıklamanın hemen üstünde (açıklama y 22..122) — Extra hint card right above the description
            ekIpucuPanel = Kutu(hud.transform, "EkIpucuPanel", HudPanel);
            Yerlestir(ekIpucuPanel.rectTransform, new Vector2(0.5f, 0f), new Vector2(-60, 166), new Vector2(1200, 68));
            var ekSerit = Kutu(ekIpucuPanel.transform, "Serit", IpucuMor);
            Yerlestir(ekSerit.rectTransform, new Vector2(0f, 0.5f), new Vector2(3, 0), new Vector2(6, 68));
            ekIpucuEtiket = Yazi(ekIpucuPanel.transform, "", 20, IpucuMor, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(ekIpucuEtiket.rectTransform, new Vector2(0f, 0.5f), new Vector2(95, 0), new Vector2(150, 50));
            ekIpucuYazi = Yazi(ekIpucuPanel.transform, "", 22, Color.white, metinFont, TextAnchor.MiddleLeft);
            ekIpucuYazi.resizeTextForBestFit = true; ekIpucuYazi.resizeTextMinSize = 15; ekIpucuYazi.resizeTextMaxSize = 22;
            ekIpucuYazi.verticalOverflow = VerticalWrapMode.Truncate;
            Yerlestir(ekIpucuYazi.rectTransform, new Vector2(0f, 0.5f), new Vector2(690, 0), new Vector2(1000, 60));
            ekIpucuPanel.gameObject.SetActive(false);

            durumPanel = Kutu(hud.transform, "DurumPanel", HudPanel);
            // Ortadaki bölüm paneline (x 580..1340) değmesin: 1370..1890 — Avoid center panel (x 580..1340): sits at 1370..1890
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
            IfadeKur();

            hudSerbest = Yazi(hud.transform, "İmleç serbest  ·  oyuna dönmek için Esc", 30, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Golge(hudSerbest, 2);
            Yerlestir(hudSerbest.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 140), new Vector2(1000, 50));

            var n = new GameObject("Nisangah", typeof(RectTransform), typeof(Image));
            n.transform.SetParent(hud.transform, false);
            nisangah = n.GetComponent<Image>();
            nisangah.sprite = yuvarlak;
            nisangah.raycastTarget = false;
            Yerlestir(n.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12, 12));

            // Ortak penceresi çerçevesi (görüntü KameraRig.OrtakAlan'da) — Partner window frame (view is in KameraRig.OrtakAlan)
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
            HudOlcekKaydet();
            Erisim.ArayuzDegisti += () => { if (this != null) HudOlcekUygula(); };
        }

        // Arayüz boyutu (Erişim+): okunacak paneller büyür, ortadaki bölüm ve sağdaki durum paneli aynı kalır (büyüyünce üst üste binerlerdi)
        // HUD size (Access+): text panels grow; the center level panel and right status panel stay (they would overlap if scaled)
        readonly System.Collections.Generic.Dictionary<RectTransform, Vector2> hudAsil = new System.Collections.Generic.Dictionary<RectTransform, Vector2>();
        float hudOlcek = 1f;

        void HudOlcekKaydet()
        {
            foreach (var r in new[] { hudRolArka.rectTransform, hudKontrolPanel.GetComponent<RectTransform>(), ipucuPanel.rectTransform, ekIpucuPanel.rectTransform,
                         bildirimArka.rectTransform, hizliMesajArka.rectTransform, ifadeArka.rectTransform, hudSerbest.rectTransform, nisangah.rectTransform })
                if (r != null) hudAsil[r] = r.anchoredPosition;
            HudOlcekUygula();
        }

        void HudOlcekUygula()
        {
            float s = Erisim.ArayuzOlcek;
            hudOlcek = s;
            void O(RectTransform r, float k, System.Func<Vector2, Vector2> konum)
            {
                if (r == null || !hudAsil.TryGetValue(r, out var asil)) return;
                r.localScale = new Vector3(k, k, 1f);
                r.anchoredPosition = konum(asil);
            }
            // Köşedeki paneller köşeye yapışık büyür — Corner panels grow away from their corner
            O(hudRolArka.rectTransform, s, a => a * s);
            O(hudKontrolPanel.GetComponent<RectTransform>(), s, a => a * s);
            // Alttaki ipucu: AYRIL düğmesine ve ekran kenarına değmesin — Bottom hint: stays clear of LEAVE and the screen edge
            float si = Mathf.Min(s, 1.13f), se = Mathf.Min(s, 1.3f);
            O(ipucuPanel.rectTransform, si, a => new Vector2(a.x, 22f + 50f * si));
            O(ekIpucuPanel.rectTransform, se, a => new Vector2(a.x, 22f + 100f * si + 10f + 34f * se));
            // Üstteki bildirim → hızlı mesaj → ifade alt alta dizilir — Notification, quick message and emote stack below each other
            float bAlt = -140f - 70f * s, hAlt = bAlt - 20f - 64f * s;
            O(bildirimArka.rectTransform, s, a => new Vector2(a.x, -140f - 35f * s));
            O(hizliMesajArka.rectTransform, s, a => new Vector2(a.x, bAlt - 20f - 32f * s));
            O(ifadeArka.rectTransform, s, a => new Vector2(a.x, hAlt - 12f - 32f * s));
            O(hudSerbest.rectTransform, s, a => a);
            O(nisangah.rectTransform, s, a => a);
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
            bsKart = kart.rectTransform;
            kart.gameObject.AddComponent<Mask>().showMaskGraphic = true; // Fotoğraf yuvarlak köşelerden taşmasın — Keep photo inside rounded corners
            // Bitiş anının fotoğrafı: sol üstte beyaz çerçeveli küçük kare (yazıların arkasına girmesin) — Finish photo: small white-framed thumbnail top-left, never behind the text
            bsFotoCerceve = Kutu(kart.transform, "FotoCerceve", new Color(0.97f, 0.96f, 0.92f, 1f));
            bsFotoCerceve.raycastTarget = true;
            // Tıklayınca büyür, bir daha tıklayınca küçülür — Click to enlarge, click again to shrink
            var fb = bsFotoCerceve.gameObject.AddComponent<Button>();
            fb.transition = Selectable.Transition.None;
            fb.onClick.AddListener(() => FotoBuyut(!bsFotoBuyuk));
            Yerlestir(bsFotoCerceve.rectTransform, new Vector2(0f, 1f), new Vector2(28 + 110, -28 - 62), new Vector2(220, 124));
            bsFotoCerceve.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 4f); // Hafif yamuk, fotoğraf gibi — Slight tilt, like a snapshot
            var fGo = new GameObject("Foto", typeof(RectTransform), typeof(RawImage));
            fGo.transform.SetParent(bsFotoCerceve.transform, false);
            bsFoto = fGo.GetComponent<RawImage>();
            bsFoto.raycastTarget = false;
            var frt = fGo.GetComponent<RectTransform>();
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one;
            frt.offsetMin = new Vector2(7f, 7f); frt.offsetMax = new Vector2(-7f, -7f);
            bsFotoIpucu = Yazi(bsFotoCerceve.transform, "büyütmek için tıkla", 15, Soluk, metinFont, TextAnchor.MiddleCenter);
            bsFotoIpucu.raycastTarget = false;
            var irt = bsFotoIpucu.rectTransform;
            irt.anchorMin = new Vector2(0f, 0f); irt.anchorMax = new Vector2(1f, 0f); irt.pivot = new Vector2(0.5f, 1f);
            irt.sizeDelta = new Vector2(0f, 22f); irt.anchoredPosition = new Vector2(0f, -4f);
            bsFotoCerceve.gameObject.SetActive(false);
            bsFotoPerde = Kutu(kart.transform, "FotoPerde", new Color(0.07f, 0.075f, 0.09f, 0.88f)); // Arka fotoğraf yazılarla karışmasın — Keep the photo from competing with the text
            bsFotoPerde.sprite = null; bsFotoPerde.raycastTarget = false;
            Tam(bsFotoPerde.gameObject);
            bsFotoPerde.gameObject.SetActive(false);
            bsBaslik = Yazi(kart.transform, "", 80, Renkler.Kafa, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(bsBaslik.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -92), new Vector2(1150, 110));
            Golge(bsBaslik, 4);
            for (int i = 0; i < 3; i++)
                bsYildiz[i] = YildizResmi(kart.transform, new Vector2(0.5f, 1f), new Vector2((i - 1) * 112, -205), 96f);
            bsYildizAciklama = Yazi(kart.transform, "", 22, Soluk, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(bsYildizAciklama.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, -278), new Vector2(1100, 34));
            bsDetay = Yazi(kart.transform, "", 32, Color.white, metinFont, TextAnchor.MiddleCenter);
            Yerlestir(bsDetay.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -80), new Vector2(1100, 170));
            bsDetay.lineSpacing = 1.15f;
            bsDetay.verticalOverflow = VerticalWrapMode.Truncate; // Taşıp yıldız satırına binmesin — Don't spill onto the star line
            bsRol = Yazi(kart.transform, "", 44, Color.white, baslikFont, TextAnchor.MiddleCenter);
            Yerlestir(bsRol.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 90), new Vector2(1150, 70));
            // Alt satır: oyun adı, oyuncular, tarih (sadece kaydedilen resimde) — Footer: title, players, date (saved image only)
            bsAdlar = Yazi(kart.transform, "", 24, new Color(1f, 1f, 1f, 0.85f), metinFont, TextAnchor.MiddleCenter);
            Yerlestir(bsAdlar.rectTransform, new Vector2(0.5f, 0f), new Vector2(0, 40), new Vector2(1150, 34));
            bsAdlar.gameObject.SetActive(false);
            bsKartNot = Yazi(kart.transform, "", 18, Soluk, metinFont, TextAnchor.MiddleRight);
            Yerlestir(bsKartNot.rectTransform, new Vector2(1f, 0f), new Vector2(-320, 26), new Vector2(600, 26));
            bsKartNot.horizontalOverflow = HorizontalWrapMode.Overflow;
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

        // Duraklatma (Esc) — Pause (Esc)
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

        /// <summary>Beş köşeli yıldız (kodla çizilir; yazı tipinde ★ olmasa da görünür) — Five-point star, code-drawn (works without ★ glyph)</summary>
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
                    int ic = 0; // 4x4 örnekle yumuşak kenar — 4x4 supersampling for smooth edges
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

        // Bölüm ızgarası: dünya renkli sütunlar, gerekirse FİNAL kartı; sunum ve lobide — Level grid: world-colored columns, optional FINAL card

        static Color DunyaRengi(string d)
        {
            switch (d)
            {
                case "Mutfak": return new Color32(80, 200, 180, 255);
                case "Çocuk Odası": return Renkler.Beden;
                case "Bahçe": return new Color32(124, 203, 90, 255);
                case "Banyo": return new Color32(180, 140, 255, 255);
                case "Oyun Odası": return new Color32(255, 160, 80, 255);
                case "Çatı Katı": return new Color32(214, 168, 120, 255);
                default: return Renkler.Kafa;
            }
        }

        /// <summary>(x0, y0): sol üst köşe (ebeveynin sol üstüne göre), gen: toplam genişlik — (x0, y0): top-left vs parent, gen: total width</summary>
        /// <param name="yukseklik">Izgaranın kullanabileceği toplam yükseklik (final kartı dahil) — Total height the grid may use (final card included)</param>
        GameObject BolumIzgarasi(Transform ebeveyn, float x0, float y0, float gen,
            System.Func<int, bool> kilitli, System.Action<int> sec, int secili, float yukseklik = 370f)
        {
            var kok = Bos(ebeveyn, "BolumIzgarasi");
            Tam(kok);
            int n = Bolum.Sayi;
            if (n == 0) return kok;
            // Son bölüm başka dünyadaysa (Son Sayfa masaya döner) finale ayrılır — Last level in another world (Last Page) gets the final card
            int final = n >= 2 && (Bolum.Get(n - 1).No == Ayar.SonSayfa || Bolum.Get(n - 1).Dunya != Bolum.Get(n - 2).Dunya) ? n - 1 : -1;
            var dunyalar = new System.Collections.Generic.List<string>();
            var gruplar = new System.Collections.Generic.List<System.Collections.Generic.List<int>>();
            for (int i = 0; i < n; i++)
            {
                if (i == final) continue;
                string d = Bolum.Get(i).Dunya ?? "";
                int k = dunyalar.IndexOf(d);
                if (k < 0) { dunyalar.Add(d); gruplar.Add(new System.Collections.Generic.List<int>()); k = dunyalar.Count - 1; }
                gruplar[k].Add(i);
            }
            // 8'den kalabalık dünya iki sütuna bölünür; ikinci sütunun başlığı boş kalır. Çatı Katı eklenince sütunlar daralmasın diye Oyun Odası (8) tek sütunda kalır
            // A world with more than 8 levels splits into two columns; the second has no header. Playroom (8) stays in one column so the attic doesn't squeeze the columns
            var devam = new System.Collections.Generic.List<bool>();
            for (int k = 0; k < gruplar.Count; k++)
            {
                devam.Add(false);
                if (gruplar[k].Count <= 8) continue;
                int yari = Mathf.CeilToInt(gruplar[k].Count / 2f);
                var ikinci = gruplar[k].GetRange(yari, gruplar[k].Count - yari);
                gruplar[k].RemoveRange(yari, gruplar[k].Count - yari);
                gruplar.Insert(k + 1, ikinci); dunyalar.Insert(k + 1, dunyalar[k]); devam.Add(true);
                k++;
            }
            int sutun = dunyalar.Count, enCok = 1;
            foreach (var g in gruplar) enCok = Mathf.Max(enCok, g.Count);
            float ara = sutun >= 5 ? 12f : 16f;
            float sg = (gen - ara * (sutun - 1)) / sutun;
            // En kalabalık sütun + final kartı verilen yüksekliğe sığsın (Oyun Odası 7 bölüm) — Tallest column + final card fit the given height (Playroom has 7)
            float adim = Mathf.Min(64f, (yukseklik - 42f) / (enCok + (final >= 0 ? 1 : 0)));
            float kartBoy = adim - (adim >= 50f ? 8f : 4f);
            for (int c = 0; c < sutun; c++)
            {
                float cx = x0 + c * (sg + ara) + sg / 2f;
                Color dr = DunyaRengi(dunyalar[c]);
                string basMetin = devam[c] ? "" : TrMetin.Buyuk(dunyalar[c]);
                // Uzun dünya adı (ÇALIŞMA MASASI) iki satıra inip çizgiye binmesin: tek satır, küçük — long world names stay on one line, smaller
                var bas = Yazi(kok.transform, basMetin, basMetin.Length > 12 ? 14 : 18, dr, baslikFont, TextAnchor.MiddleLeft);
                bas.horizontalOverflow = HorizontalWrapMode.Overflow;
                Yerlestir(bas.rectTransform, new Vector2(0, 1), new Vector2(cx, y0 - 13), new Vector2(sg, 26));
                var cizgi = Kutu(kok.transform, "Cizgi", new Color(dr.r, dr.g, dr.b, 0.55f));
                Yerlestir(cizgi.rectTransform, new Vector2(0, 1), new Vector2(cx, y0 - 30), new Vector2(sg, 3));
                for (int r = 0; r < gruplar[c].Count; r++)
                {
                    int no = gruplar[c][r];
                    BolumKarti(kok.transform, no, new Vector2(cx, y0 - 40 - kartBoy / 2f - r * adim), new Vector2(sg, kartBoy),
                        dr, kilitli(no), no == secili, () => sec(no), null);
                }
            }
            if (final >= 0)
            {
                int no = final;
                BolumKarti(kok.transform, no, new Vector2(x0 + gen / 2f, y0 - 40 - enCok * adim - 6f - kartBoy / 2f), new Vector2(gen, kartBoy),
                    Sari, kilitli(no), no == secili, () => sec(no), "FİNAL  ·  " + TrMetin.Buyuk(Bolum.Get(no).Dunya ?? ""));
            }
            return kok;
        }

        void BolumKarti(Transform t, int no, Vector2 merkez, Vector2 boyut, Color dr, bool kilit, bool secili,
            UnityEngine.Events.UnityAction tik, string ek)
        {
            var b = Buton(t, "", merkez, boyut, new Color32(44, 46, 56, 255), Color.white, tik, 18);
            b.interactable = !kilit;
            var arka = b.GetComponent<Image>();
            if (secili)
            {
                var o = b.gameObject.AddComponent<Outline>();
                o.effectColor = Sari; o.effectDistance = new Vector2(3f, -3f);
            }
            bool siki = boyut.y < 44f;   // Kalabalık sütunda kısa kart: ad üstte, yıldızlar altta sıkı — Short card in a crowded column: name above, stars below, tight
            float rb = Mathf.Min(boyut.x < 210f ? 32f : 40f, boyut.y - (siki ? 8f : 12f));
            var rozet = Kutu(b.transform, "Rozet", kilit ? new Color(1f, 1f, 1f, 0.12f) : dr);
            rozet.raycastTarget = false;
            Yerlestir(rozet.rectTransform, new Vector2(0f, 0.5f), new Vector2(12f + rb / 2f, 0f), new Vector2(rb, rb));
            var nYazi = Yazi(rozet.transform, (Bolum.Konum(no) + 1).ToString(), 20, kilit ? Soluk : Koyu, baslikFont, TextAnchor.MiddleCenter);
            Tam(nYazi.gameObject);
            // İki haneli numara (20, 22…) alt satıra kaymasın: tek satır, biraz küçük — Two-digit numbers stay on one line, slightly smaller
            nYazi.horizontalOverflow = HorizontalWrapMode.Overflow;
            nYazi.verticalOverflow = VerticalWrapMode.Overflow;
            if (Bolum.Konum(no) + 1 >= 10) nYazi.fontSize = rb < 36f ? 17 : 19;
            DilCevirici.Atla(nYazi);
            float sol = 24f + rb, genY = boyut.x - sol - 24f;   // Sağda defter parçası işaretine yer — room for the notebook-piece mark on the right
            var ad = Yazi(b.transform, TrMetin.Buyuk(Bolum.Get(no).Ad), 18, kilit ? Soluk : Color.white, baslikFont, TextAnchor.MiddleLeft);
            ad.resizeTextForBestFit = true; ad.resizeTextMinSize = 10; ad.resizeTextMaxSize = siki ? 15 : 18;
            ad.horizontalOverflow = HorizontalWrapMode.Wrap; ad.verticalOverflow = VerticalWrapMode.Truncate;
            ad.lineSpacing = 0.85f; // Dar sütunda uzun adlar iki satıra iner — Long names wrap to two lines in narrow columns
            Yerlestir(ad.rectTransform, new Vector2(0f, 0.5f), new Vector2(sol + genY / 2f, siki ? 6f : 7f), new Vector2(genY, siki ? 20f : 30f));
            if (kilit)
            {
                var k = Yazi(b.transform, "KİLİTLİ", 13, Soluk, metinFont, TextAnchor.MiddleLeft);
                Yerlestir(k.rectTransform, new Vector2(0f, 0.5f), new Vector2(sol + 60f, siki ? -10f : -13f), new Vector2(120, 18));
                arka.color = new Color32(36, 37, 44, 255);
            }
            else
            {
                var y = new Image[3];
                for (int i = 0; i < 3; i++) y[i] = siki ? YildizResmi(b.transform, new Vector2(0f, 0.5f), new Vector2(sol + 6f + i * 14f, -10f), 11f)
                                                        : YildizResmi(b.transform, new Vector2(0f, 0.5f), new Vector2(sol + 7f + i * 18f, -13f), 15f);
                YildizlariBoya(y, Ayarlar.EnIyiYildiz(no));
            }
            // Gizli defter parçası bulunduysa kartın sağ üstünde küçük yırtık sayfa — Small torn page at the card's top right if its hidden piece was found
            if (DefterParcasi.Bulundu(Bolum.Get(no).Ad))
            {
                var pc = Kutu(b.transform, "Parca", new Color32(250, 236, 196, 255));
                pc.raycastTarget = false;
                Yerlestir(pc.rectTransform, new Vector2(1f, 1f), new Vector2(-9f, -9f), new Vector2(9f, 11f));
                pc.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -12f);
            }
            if (Zor.Bitti(no) && !kilit)
            {
                var z = Yazi(b.transform, "ZOR", 12, new Color32(240, 110, 110, 255), baslikFont, TextAnchor.MiddleRight);
                Yerlestir(z.rectTransform, new Vector2(1f, 0.5f), new Vector2(-24f, -13f), new Vector2(40, 16));
            }
            if (!string.IsNullOrEmpty(ek))
            {
                var e = Yazi(b.transform, ek, 16, dr, baslikFont, TextAnchor.MiddleRight);
                Yerlestir(e.rectTransform, new Vector2(1f, 0.5f), new Vector2(-180f, 0f), new Vector2(330, 30));
            }
        }

        Text sunumParcaYazi;

        void SunumIzgarasiYenile()
        {
            if (sSunum == null) return;
            if (sunumIzgara) Destroy(sunumIzgara);
            sunumIzgara = BolumIzgarasi(sSunum.transform, 75f, -584f, 1000f, _ => false, no => AgBaglanti.I.SunumBaslat(no), -1, 368f); // GERİ butonunun üstünde biter — Ends above the BACK button
            // Gizli defter parçaları sayacı — Hidden notebook pieces counter
            if (sunumParcaYazi == null)
            {
                sunumParcaYazi = Yazi(sSunum.transform, "", 22, new Color32(250, 230, 170, 255), metinFont, TextAnchor.MiddleRight);
                Yerlestir(sunumParcaYazi.rectTransform, new Vector2(0, 1), new Vector2(75f + 1000f - 220f, -560), new Vector2(440, 36));
                DilCevirici.Atla(sunumParcaYazi);
            }
            sunumParcaYazi.text = Dil.T("Gizli defter parçaları") + ": " + DefterParcasi.Bulunan + " / " + DefterParcasi.Toplam;
        }

        void LobiBolumSeciciAc()
        {
            var od = OyunDurumu.I;
            if (od == null || lobi == null) return;
            if (lobiSecici) Destroy(lobiSecici);
            int ust = Mathf.Min(Ayarlar.AcikBolum, Bolum.Sayi - 1);
            lobiSecici = Bos(lobi.transform, "BolumSecici");
            Tam(lobiSecici);
            var perde = lobiSecici.AddComponent<Image>();
            perde.color = new Color(0f, 0f, 0f, 0.62f); // Arkadaki butonlara tıklanmasın — Block clicks to buttons behind
            var kart = Kutu(lobiSecici.transform, "Kart", new Color32(28, 29, 35, 250));
            Yerlestir(kart.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -20), new Vector2(1100, 600));
            Golge(kart, 8);
            var bas = Yazi(kart.transform, "BAŞLANGIÇ BÖLÜMÜNÜ SEÇ", 36, Color.white, baslikFont, TextAnchor.MiddleLeft);
            Yerlestir(bas.rectTransform, new Vector2(0, 1), new Vector2(65 + 380, -55), new Vector2(760, 50));
            var ac = Yazi(kart.transform, "Geçtiğiniz bölümler açılır. Yıldızlar en iyi sonucunuz.", 20, Soluk, metinFont, TextAnchor.MiddleLeft);
            Yerlestir(ac.rectTransform, new Vector2(0, 1), new Vector2(65 + 380, -95), new Vector2(760, 30));
            Buton(kart.transform, "KAPAT", new Vector2(-115, -60), new Vector2(170, 56), Hayalet, Soluk, () => { if (lobiSecici) lobiSecici.SetActive(false); }, 22, new Vector2(1f, 1f));
            BolumIzgarasi(kart.transform, 50f, -135f, 1000f, no => Bolum.Konum(no) > ust,
                no => { od.BolumSecRpc(no); if (lobiSecici) lobiSecici.SetActive(false); }, od.SeciliBolum.Value, 445f);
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

        /// <summary>Arkadaştan gelen oda daveti (menüdeyken üstte) — Room invite from a friend (top, in menu)</summary>
        void DavetKur()
        {
            var p = Kutu(kok, "Davet", new Color(0.08f, 0.085f, 0.1f, 0.97f));
            davetPanel = p.gameObject;
            Yerlestir(p.rectTransform, new Vector2(1f, 1f), new Vector2(-390, -100), new Vector2(700, 140)); // Sağ üst: logoyla çakışmasın — Top-right: avoid the logo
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
                        // Bağlantı yoksa ilk satır tekrar deneme düğmesi olur — If offline, first row becomes a retry button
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

        // Dışarıdan çağrılanlar — Public API
        public void Durum(string s) { if (durumYazi) durumYazi.text = s; }

        /// <summary>İpucu: 2 dk'da 1., 4 dk'da 2. ipucu; süre sunucudan, ikisi aynı anda görür. Yarış/atölye/ara sahnede yok — Hints at 2/4 min, server-timed</summary>
        void IpucuGuncelle(OyunDurumu od, Bolum b)
        {
            if (!ekIpucuPanel) return;
            int sev = 0; string metin = null;
            bool uygun = b != null && od.OyunAktif && !od.AraSahnede && !od.AtolyeTest.Value && !od.YarisModu.Value && !od.ZorAktif
                         && !(b.Acik.Value && !b.BaslangictaAcik);
            if (uygun)
            {
                sev = Ipuclari.Seviye(od.GecenSure);
                metin = sev > 0 ? Ipuclari.Al(b.No, sev) : null;
                if (string.IsNullOrEmpty(metin)) sev = 0;
            }
            if (sev > sonIpucuSeviye)
            {
                string m = "Takıldınız mı? İpucu açıldı, aşağıya bakın.";
                Bildir(Rol.Kafa, m, Rol.Beden, m);
                SesYonetici.Cal(Ses.Tik);
                ekIpucuParla = Time.unscaledTime;
            }
            sonIpucuSeviye = sev; // Bölüm yeniden başlayınca 0'a döner — Resets to 0 on level restart
            bool goster = sev > 0;
            if (ekIpucuPanel.gameObject.activeSelf != goster) ekIpucuPanel.gameObject.SetActive(goster);
            if (!goster) return;
            ekIpucuEtiket.text = sev == 1 ? "İPUCU 1/2" : "İPUCU 2/2";
            ekIpucuYazi.text = metin;
            // Açıldığı an kısa mor parlama — Brief purple flash on reveal
            float t = Time.unscaledTime - ekIpucuParla;
            float p = t < 1.4f ? Mathf.Sin(t / 1.4f * Mathf.PI) : 0f;
            ekIpucuPanel.color = Color.Lerp(HudPanel, IpucuMor, p * 0.55f);
        }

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
            bildirimArka.rectTransform.localScale = Vector3.one * (s * hudOlcek);
            var c = bildirimArka.color; c.a = cikis; bildirimArka.color = c;
            var yc = bildirimYazi.color; yc.a = cikis; bildirimYazi.color = yc;
        }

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
            StartCoroutine(PaylasimKarti());
            if (OyunDurumu.I != null && OyunDurumu.I.AtolyeTest.Value) { AtolyeSonuGoster(sure, dusme); return; }
            if (Gunluk.Acik) { GunlukSonuGoster(no, sure, dusme, kafaPing, bedenPing); return; }
            Ayarlar.AcikBolum = Mathf.Max(Ayarlar.AcikBolum, Bolum.Konum(no) + 1); // Sıradaki bölüm açıldı — Next level (in order) unlocked
            toplamSure += sure;
            toplamDusme += dusme;
            int yildiz = Ayar.Yildiz(no, sure, dusme);
            toplamYildiz += yildiz;
            Ayarlar.YildizKaydet(no, yildiz);
            if (Zor.Aktif)
            {
                bool kalemYoktu = Zor.Sayi < Zor.KalemIcin;
                Zor.Kaydet(no);
                if (kalemYoktu && Zor.Sayi >= Zor.KalemIcin) Durum("Alev kalem açıldı! Karakter sayfasından seç.");
            }
            if (OyunDurumu.I != null && !OyunDurumu.I.SunumModu.Value)
            {
                int toplamEnIyi = 0;
                for (int i = 0; i < Bolum.Sayi; i++) toplamEnIyi += Ayarlar.EnIyiYildiz(i);
                Siralama.YildizGonder(toplamEnIyi, OyunDurumu.I.OrtakAdi()); // Çevrimiçi sıralama (internet yoksa atlanır) — Online leaderboard (skipped offline)
            }
            Basarim.BolumBitti(no, sure, dusme, yildiz,
                OyunDurumu.I != null && !OyunDurumu.I.SunumModu.Value ? OyunDurumu.I.YerelRol : Rol.Yok);
            YildizlariBoya(bsYildiz, yildiz);
            float hedef = Ayar.Hedef(no);
            string Kosul(bool ok, string metin) => $"<color={(ok ? "#FFD54A" : "#6E7079")}>{metin}</color>";
            bsYildizAciklama.text = Kosul(true, "Bitirdin") + "   ·   " + Kosul(dusme == 0, "Hiç düşmedin") + "   ·   " +
                Kosul(sure <= hedef, "Hedef süre " + SureYaz(hedef));
            bolumSonuGosterimZamani = Time.time;
            SesYonetici.Cal(Ses.BolumBitti);

            var b = Bolum.Get(no);
            bsBaslik.text = (Bolum.Konum(no) + 1) + ". BÖLÜM TAMAM!";
            // Takım karnesi (#50): süre, düşme, iletişim ve iş bölümü notları — Team report card: timing, care, communication and teamwork grades
            var karne = TakimKarnesi.Hesapla(no, sure, dusme, kafaPing + bedenPing);
            bsDetay.text =
                $"<size=28><color=#AAACB4>{b.Ad}</color>   Süre  <b>{SureYaz(sure)}</b>     Düşme  <b>{dusme}</b>     " +
                $"Ping  <color=#FF8A3D>{kafaPing}</color>/<color=#6AA2FF>{bedenPing}</color></size>\n" + TakimKarnesi.Yazi(karne);

            Rol simdi = OyunDurumu.I != null ? OyunDurumu.I.YerelRol : Rol.Yok;
            Rol sonra = Renkler.Diger(simdi);
            bool sunum = OyunDurumu.I != null && OyunDurumu.I.SunumModu.Value;
            bsRol.text = son
                ? "Son bölümdü!"
                : sunum ? "Sıradaki bölüm geliyor..."
                : $"Roller değişiyor: artık sen <color={Renkler.Hex(sonra)}>{Renkler.Ad(sonra)}</color>{(sonra == Rol.Kafa ? "'sın" : "'sin")}!";

            osDetay.text = $"Bütün bölümler tamamlandı.\n\nYıldız   <b><color=#FFD54A>{toplamYildiz}</color></b>\nToplam süre   <b>{SureYaz(toplamSure)}</b>\nToplam düşme   <b>{toplamDusme}</b>";
        }

        /// <summary>Atölye bölümü geçildi: ilerlemeye dokunmadan göster, düzenlemeye dön — Workshop level cleared: no progress change, back to editing</summary>
        void AtolyeSonuGoster(float sure, int dusme)
        {
            YildizlariBoya(bsYildiz, 0);
            var tod = OyunDurumu.I;
            if (tod != null && tod.ToplulukOyun.Value)
            {
                // Topluluk bölümü: beğenmeye hazır, lobiye ya da menüye dönülür — Community level: ready to like, back to lobby or menu
                Topluluk.Bitirildi(tod.AtolyeKod.Value.ToString());
                bsYildizAciklama.text = "<color=#50D678>Bitirdiniz!</color>   TOPLULUK'tan bu bölümü beğenebilirsiniz.";
                bolumSonuGosterimZamani = Time.time;
                SesYonetici.Cal(Ses.BolumBitti);
                bsBaslik.text = "TOPLULUK BÖLÜMÜ TAMAM!";
                bsDetay.text = $"<color=#AAACB4>{tod.ToplulukAd.Value}</color>\n\nSüre  <b>{SureYaz(sure)}</b>        Düşme  <b>{dusme}</b>";
                bsRol.text = tod.SunumModu.Value ? "Menüye dönülüyor..." : "Lobiye dönülüyor...";
                return;
            }
            bsYildizAciklama.text = "<color=#50D678>Bölümünüz geçilebiliyor!</color>   Atölyede PAYLAŞ ile herkesle paylaşabilirsiniz.";
            if (OyunDurumu.I != null) Topluluk.Bitirildi(OyunDurumu.I.AtolyeKod.Value.ToString()); // Beğenme ve gönderme şartı — Needed to like and upload
            bolumSonuGosterimZamani = Time.time;
            SesYonetici.Cal(Ses.BolumBitti);
            bsBaslik.text = "ATÖLYE BÖLÜMÜ TAMAM!";
            bsDetay.text = $"<color=#AAACB4>Sizin bölümünüz</color>\n\nSüre  <b>{SureYaz(sure)}</b>        Düşme  <b>{dusme}</b>";
            bsRol.text = "Atölyeye dönülüyor...";
            if (OyunDurumu.I != null && !OyunDurumu.I.SunumModu.Value) Basarim.Ac("ortak_yapim");
        }

        /// <summary>Günün bulmacası: normal ilerlemeye dokunmadan sonucu ve seriyi kaydet — Daily puzzle: save result and streak, not progress</summary>
        void GunlukSonuGoster(int no, float sure, int dusme, int kafaPing, int bedenPing)
        {
            var od = OyunDurumu.I;
            int tarih = od.GunTarih.Value;
            int yildiz = Gunluk.Yildiz(no, sure, dusme);
            int seri = Gunluk.Kaydet(tarih, yildiz, sure);
            Siralama.GunlukGonder(tarih, sure, yildiz, od.OrtakAdi()); // Günün sıralaması (internet yoksa atlanır) — Daily leaderboard (skipped offline)
            Basarim.GunlukBitti(seri);
            YildizlariBoya(bsYildiz, yildiz);
            float hedef = Gunluk.HedefSure(no);
            string Kosul(bool ok, string metin) => $"<color={(ok ? "#FFD54A" : "#6E7079")}>{metin}</color>";
            bsYildizAciklama.text = Kosul(true, "Bitirdin") + "   ·   " + Kosul(dusme == 0, "Hiç düşmedin") + "   ·   " +
                Kosul(sure <= hedef, "Hedef süre " + SureYaz(hedef));
            bolumSonuGosterimZamani = Time.time;
            SesYonetici.Cal(Ses.BolumBitti);

            var b = Bolum.Get(no);
            bsBaslik.text = "GÜNÜN BULMACASI TAMAM!";
            bsDetay.text =
                $"<color=#AAACB4>{Gunluk.TarihYaz(tarih)}  ·  {b.Ad}  ·  <color=#50D678>{Gunluk.Ad((GunKurali)od.GunKuraliAg.Value)}</color></color>\n\n" +
                $"Süre  <b>{SureYaz(sure)}</b>        Düşme  <b>{dusme}</b>\n" +
                $"Ping   <color=#FF8A3D>Kafa {kafaPing}</color>   <color=#6AA2FF>Beden {bedenPing}</color>";
            bsRol.text = $"Seri: <color=#50D678>{seri} gün</color>   ·   Yarın yeni bulmaca!  Lobiye dönülüyor...";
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

        // Paylaşım kartı — Share card
        public static bool KartAcik
        {
            get => PlayerPrefs.GetInt("kn_kart", 1) == 1;
            set { PlayerPrefs.SetInt("kn_kart", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        public static string KartKlasoru
        {
            get
            {
                string v = null;
                try { v = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyPictures); } catch { }
                if (string.IsNullOrEmpty(v)) v = Application.persistentDataPath;
                return System.IO.Path.Combine(v, "Kafa Nereye Kartlar");
            }
        }

        public static void KartKlasorunuAc()
        {
            try
            {
                System.IO.Directory.CreateDirectory(KartKlasoru);
                Application.OpenURL("file:///" + KartKlasoru.Replace('\\', '/'));
            }
            catch (System.Exception e) { Debug.LogWarning("Kart klasörü açılamadı: " + e.Message); }
        }

        /// <summary>Bölüm sonu fotoğrafını büyüt/küçült: büyükken kartın ortasında, düz — Enlarge/shrink the level-end photo</summary>
        void FotoBuyut(bool buyuk)
        {
            bsFotoBuyuk = buyuk;
            var rt = bsFotoCerceve.rectTransform;
            if (buyuk)
            {
                Yerlestir(rt, new Vector2(0f, 1f), new Vector2(600, -310), new Vector2(1067, 600));
                rt.localRotation = Quaternion.identity;
                rt.SetAsLastSibling();
            }
            else
            {
                Yerlestir(rt, new Vector2(0f, 1f), new Vector2(28 + 110, -28 - 62), new Vector2(220, 124));
                rt.localRotation = Quaternion.Euler(0f, 0f, 4f);
            }
            if (bsFotoIpucu) bsFotoIpucu.text = Dil.T(buyuk ? "küçültmek için tıkla" : "büyütmek için tıkla");
            if (bsFotoIpucu) bsFotoIpucu.rectTransform.anchoredPosition = buyuk ? new Vector2(0f, 26f) : new Vector2(0f, -4f);
            if (bsFotoIpucu) bsFotoIpucu.color = buyuk ? Color.white : Soluk;
        }

        /// <summary>1) arayüzsüz kare çek, 2) kartı PNG olarak Resimler/Kafa Nereye Kartlar'a kaydet; ekranda ne varsa o — Screenshot-based, no extra camera</summary>
        System.Collections.IEnumerator PaylasimKarti()
        {
            bsKartNot.text = "";
            FotoBuyut(false);
            bsFotoCerceve.gameObject.SetActive(false);
            bsFotoPerde.gameObject.SetActive(false);
            if (!KartAcik) yield break;
            var sonKare = new WaitForEndOfFrame();

            // 1) Bitiş anı: paneli ve HUD'u bir kare gizleyip ekranı çek — 1) Finish moment: hide panel/HUD one frame and capture
            kartFotoCekiliyor = true;
            yield return null;          // Gizleme bu karede uygulansın — Let the hide apply this frame
            yield return sonKare;
            var ekran = ScreenCapture.CaptureScreenshotAsTexture();
            kartFotoCekiliyor = false;
            if (ekran == null) yield break;
            if (kartFotoDoku != null) Destroy(kartFotoDoku);
            kartFotoDoku = ekran;
            // Kart oranına göre ortadan kırp (cover) — Center-crop to card aspect (cover)
            var fr = bsFoto.rectTransform.rect;
            float kartOran = fr.width / Mathf.Max(1f, fr.height); // Küçük karenin oranına göre kırp — Crop to the thumbnail's aspect
            float ekranOran = ekran.width / (float)Mathf.Max(1, ekran.height);
            bsFoto.texture = ekran;
            bsFoto.uvRect = ekranOran > kartOran
                ? new Rect((1f - kartOran / ekranOran) / 2f, 0f, kartOran / ekranOran, 1f)
                : new Rect(0f, (1f - ekranOran / kartOran) / 2f, 1f, ekranOran / kartOran);
            bsFotoCerceve.gameObject.SetActive(true);

            // 2) Yıldızlar yerine otursun, sonra kartı kaydet — 2) Let stars settle, then save the card
            yield return new WaitForSecondsRealtime(0.8f);
            if (!bolumSonu.activeSelf) yield break;
            if (bsFotoBuyuk) { FotoBuyut(false); yield return null; } // Kart küçük fotoğrafla kaydedilsin — Save the card with the small photo
            var od = OyunDurumu.I;
            var adlar = new System.Collections.Generic.List<string>();
            if (od != null)
            {
                string h = od.HostAd.Value.ToString(), m = od.MisafirAd.Value.ToString();
                if (!string.IsNullOrWhiteSpace(h)) adlar.Add(h);
                if (!string.IsNullOrWhiteSpace(m) && !od.SunumModu.Value) adlar.Add(m);
            }
            bsAdlar.text = "<b>KAFA NEREYE BİZ ORAYA</b>" + (adlar.Count > 0 ? "   ·   " + string.Join(" & ", adlar) : "") +
                           "   ·   " + System.DateTime.Now.ToString("dd.MM.yyyy");
            bsAdlar.gameObject.SetActive(true);
            bool rolAcik = bsRol.gameObject.activeSelf;
            bsRol.gameObject.SetActive(false);   // "Roller değişiyor" yazısı karta girmesin — Keep "Roles switching" text off the card
            bsKartNot.gameObject.SetActive(false);
            yield return sonKare;

            var koseler = new Vector3[4];
            bsKart.GetWorldCorners(koseler); // Ekran üstü tuval: köşeler ekran pikseli — Overlay canvas: corners are screen pixels
            int x0 = Mathf.Clamp(Mathf.RoundToInt(koseler[0].x), 0, Screen.width - 1);
            int y0 = Mathf.Clamp(Mathf.RoundToInt(koseler[0].y), 0, Screen.height - 1);
            int x1 = Mathf.Clamp(Mathf.RoundToInt(koseler[2].x), x0 + 1, Screen.width);
            int y1 = Mathf.Clamp(Mathf.RoundToInt(koseler[2].y), y0 + 1, Screen.height);
            var tum = ScreenCapture.CaptureScreenshotAsTexture();
            bsAdlar.gameObject.SetActive(false);
            bsRol.gameObject.SetActive(rolAcik);
            bsKartNot.gameObject.SetActive(true);
            if (tum == null) yield break;
            try
            {
                var kart = new Texture2D(x1 - x0, y1 - y0, TextureFormat.RGB24, false);
                kart.SetPixels(tum.GetPixels(x0, y0, x1 - x0, y1 - y0));
                kart.Apply();
                var png = kart.EncodeToPNG();
                Destroy(kart);
                System.IO.Directory.CreateDirectory(KartKlasoru);
                string ad = "kart_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
                System.IO.File.WriteAllBytes(System.IO.Path.Combine(KartKlasoru, ad), png);
                bsKartNot.text = "Kart kaydedildi: Resimler › Kafa Nereye Kartlar  ·  F9 aç";
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("Paylaşım kartı kaydedilemedi: " + e.Message);
                bsKartNot.text = "Kart kaydedilemedi.";
            }
            Destroy(tum);
        }

        System.Collections.IEnumerator SayfalariCek()
        {
            string klasor = System.IO.Path.Combine(Application.dataPath, "..", "UI_Goruntuleri");
            System.IO.Directory.CreateDirectory(klasor);
            var sayfalar = new[] { (sAna, "1_Ana"), (sOnline, "2_Online"), (sLan, "3_LAN"), (sSunum, "4_Sunum"), (sKarakter, "5_Karakter"),
                                   (sNasil, "6_NasilOynanir"), (sAyar, "7_Ayarlar"), (sSiralama, "8_Siralama"), (sBasarim, "9_Basarimlar"), (sErisim, "10_Erisim") };
            foreach (var (s, ad) in sayfalar)
            {
                if (s == null) continue;
                Sayfa(s);
                yield return new WaitForSecondsRealtime(1.2f); // Açılış animasyonu ve panel genişliği otursun — Wait for open animation and panel width
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(klasor, ad + ".png"));
                yield return null;
            }
            Sayfa(sAna);
            Durum("Ekran görüntüleri kaydedildi: proje klasörü > UI_Goruntuleri");
            Debug.Log("UI ekran görüntüleri: " + klasor);
        }

        void Update()
        {
            var kbF = UnityEngine.InputSystem.Keyboard.current;
            if (kbF != null && kbF.f12Key.wasPressedThisFrame && menu != null && menu.activeSelf) StartCoroutine(SayfalariCek());
            if (kbF != null && kbF.f9Key.wasPressedThisFrame) KartKlasorunuAc();
            TusBekle();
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
                // Lobide sağ alt, oyunda kontrol kartının altında (ipucuyla çakışmasın) — Lobby: bottom-right; in-game: under controls card
                if (faz == Asama.Lobi) Yerlestir(sesHudArka.rectTransform, new Vector2(1f, 0f), new Vector2(-290, 60), new Vector2(540, 46));
                else Yerlestir(sesHudArka.rectTransform, new Vector2(0f, 1f), new Vector2(300, -500), new Vector2(540, 46));
            }
            duraklat.SetActive(oyunda && YerelGirdi.ImlecSerbest);
            if (duraklat.activeSelf)
            {
                bool topluluk = od.ToplulukOyun.Value;
                durLobiBtn.gameObject.SetActive((!od.SunumModu.Value || od.AtolyeTest.Value) && !(topluluk && od.SunumModu.Value));
                durLobiBtn.GetComponentInChildren<Text>().text = od.AtolyeTest.Value && !topluluk ? "ATÖLYEYE DÖN" : "LOBİYE DÖN";
            }
            // 16:9'dan darda genişliğe, genişte yüksekliğe göre ölçekle (taşma olmasın) — Match width below 16:9, height above (no overflow)
            if (olcek != null) olcek.matchWidthOrHeight = (float)Screen.width / Mathf.Max(1, Screen.height) < 1.77f ? 0f : 1f;
            ArkadaslariGuncelle(!bagli, bagli && faz == Asama.Lobi, nm);
            if (!bagli && aktifSayfa == sAyar && Time.frameCount % 15 == 0) TamEkranYaz();
            lobi.SetActive(bagli && faz == Asama.Lobi);
            bolumSonu.SetActive(bagli && faz == Asama.BolumSonu && Time.time - bolumSonuGosterimZamani < Ayar.BolumSonuBekleme + 1f && !kartFotoCekiliyor);
            // Bölüm sonu paneli açıkken HUD gizli: tuş listesi ve ortak penceresi panelin üstüne binmesin — HUD hidden behind the level-end panel so nothing overlaps
            hud.SetActive(bagli && (faz == Asama.Oyun || faz == Asama.BolumSonu) && !od.AraSahnede && !kartFotoCekiliyor && !FotoModu.Aktif && !bolumSonu.activeSelf);
            oyunSonu.SetActive(bagli && faz == Asama.OyunSonu && !Bitis.Aktif);
            if (oyunSonu.activeSelf) OyunSonuYaz(od);

            if (menu.activeSelf) MenuAnimasyon();
            LanListesi();
            if (!bagli) return;
            if (faz == Asama.Lobi) LobiGuncelle(nm, od);
            if (hud.activeSelf) HudGuncelle(od);
            if (oyunSonu.activeSelf) osYeniden.gameObject.SetActive(nm.IsServer);
        }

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

            bool gunluk = od.GunlukMod.Value;
            int ust = Mathf.Min(Ayarlar.AcikBolum, Bolum.Sayi - 1);
            if (gunluk)
            {
                int gb = Mathf.Clamp(od.GunBolum.Value, 0, Bolum.Sayi - 1);
                lobiBolumEtiket.text = "GÜNÜN BULMACASI  ·  " + Gunluk.TarihBuyuk(od.GunTarih.Value);
                lobiBolum.text = $"{Bolum.Konum(gb) + 1}  ·  {TrMetin.Buyuk(Bolum.Get(gb).Ad)}";
                YildizlariBoya(lobiYildiz, Gunluk.EnIyiYildiz(od.GunTarih.Value));
                lobiBolumGeri.gameObject.SetActive(false);
                lobiBolumIleri.gameObject.SetActive(false);
                lobiBolumTik.gameObject.SetActive(false);
                if (lobiSecici) lobiSecici.SetActive(false);
            }
            else
            {
                int sec = Mathf.Clamp(od.SeciliBolum.Value, 0, Bolum.Sayi - 1);
                lobiBolumEtiket.text = "BAŞLANGIÇ BÖLÜMÜ";
                lobiBolum.text = $"{Bolum.Konum(sec) + 1}  ·  {TrMetin.Buyuk(Bolum.Get(sec).Ad)}";
                YildizlariBoya(lobiYildiz, Ayarlar.EnIyiYildiz(sec));
                lobiBolumGeri.gameObject.SetActive(nm.IsServer && Bolum.Konum(sec) > 0);
                lobiBolumIleri.gameObject.SetActive(nm.IsServer && Bolum.Konum(sec) < ust);
                lobiBolumTik.gameObject.SetActive(nm.IsServer);
            }
            lobiGunlukYazi.text = gunluk ? "GÜNÜN BULMACASI: AÇIK" : "GÜNÜN BULMACASI";
            lobiGunlukYazi.color = Color.white;
            if (gunluk) lobiGunlukYazi.color = Koyu;
            lobiGunlukArka.color = gunluk ? (Color)new Color32(80, 214, 120, 255) : (Color)new Color32(145, 70, 255, 255);
            lobiGunluk.interactable = nm.IsServer;

            bool ikiKisi = od.KafaId.Value != OyunDurumu.Bos && od.BedenId.Value != OyunDurumu.Bos;
            lobiAtolye.interactable = nm.IsServer && ikiKisi;
            lobiAtolye.GetComponent<Image>().color = lobiAtolye.interactable ? (Color)new Color32(80, 214, 120, 255) : KartRenk;
            lobiAtolyeYazi.color = lobiAtolye.interactable ? Koyu : Color.white;
            lobiAtolyeYazi.text = !nm.IsServer ? "ATÖLYE\n<size=18>odayı kuran açar</size>"
                : ikiKisi ? "ATÖLYE\n<size=18>bölüm kurun</size>"
                : "ATÖLYE\n<size=18>önce rol seçin</size>";
            LobiToplulukGuncelle(nm.IsServer, ikiKisi);

            bool hikaye = od.HikayeModu.Value;
            lobiHikayeYazi.text = hikaye ? "AÇIK" : "KAPALI";
            lobiHikayeYazi.color = hikaye ? Koyu : Color.white;
            lobiHikayeArka.color = hikaye ? new Color32(80, 214, 120, 255) : new Color(1f, 1f, 1f, 0.18f);
            lobiHikaye.interactable = nm.IsServer;
            bool zor = od.ZorMod.Value;
            lobiZorYazi.text = zor ? "AÇIK" : "KAPALI";
            lobiZorYazi.color = Color.white;
            lobiZorArka.color = zor ? new Color32(224, 72, 80, 255) : new Color(1f, 1f, 1f, 0.18f);
            lobiZor.interactable = nm.IsServer;
            bool yavas = od.YavasMod.Value;
            lobiYavasYazi.text = yavas ? "AÇIK" : "KAPALI";
            lobiYavasYazi.color = yavas ? Koyu : Color.white;
            lobiYavasArka.color = yavas ? new Color32(110, 190, 255, 255) : new Color(1f, 1f, 1f, 0.18f);
            lobiYavas.interactable = nm.IsServer;

            ulong ben = nm.LocalClientId;
            KartGuncelle(kafaKart, Rol.Kafa, od.KafaId.Value, od.KafaHazir.Value, ben);
            KartGuncelle(bedenKart, Rol.Beden, od.BedenId.Value, od.BedenHazir.Value, ben);

            Rol r = od.YerelRol;
            bool hazir = r == Rol.Kafa ? od.KafaHazir.Value : r == Rol.Beden && od.BedenHazir.Value;
            hazirYazi.text = r == Rol.Yok ? "ÖNCE BİR ROL SEÇ" : hazir ? "HAZIRSIN  ·  iptal için tıkla" : "HAZIR";
            hazirArka.color = r == Rol.Yok ? new Color(1, 1, 1, 0.25f) : hazir ? (Color)new Color32(80, 214, 120, 255) : (Color)Sari;

            int kisi = nm.IsServer ? nm.ConnectedClientsIds.Count : 2;
            int seri = Gunluk.Seri;
            lobiAlt.text = kisi < 2
                ? "Arkadaşın bekleniyor...  Oda kodunu ona gönder."
                : gunluk
                ? $"<color=#50D678>{Gunluk.AdBuyuk((GunKurali)od.GunKuraliAg.Value)}</color>  ·  {Gunluk.Aciklama((GunKurali)od.GunKuraliAg.Value).Replace("Bugünün kuralı: ", "")}" +
                  (seri > 0 ? $"  ·  Seri: {seri} gün" : "")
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

        static string B(Eylem e) => "<b>" + Tuslar.Ad(e) + "</b>";
        const string KafaKumanda =
            "<b>Sol çubuk</b>  yürü   ·   <b>A</b>  zıpla\n<b>Sağ çubuk</b>  imleç   ·   <b>RT</b>  kalemle çiz\n<b>Y</b>  imleçle ping   ·   <b>Start</b>  menü\n<b>Yön tuşları</b>  hızlı mesaj (Bekle · Buraya gel · Tamam · Şimdi)\n<color=#AAACB4>Gri kutular, BEDEN'in odadaki kutularının gölgesi.\nSarı şalter odadaki kapıyı açar.</color>";
        const string BedenKumanda =
            "<b>Sol çubuk</b>  yürü   ·   <b>Sağ çubuk</b>  bak   ·   <b>LB</b>  koş\n<b>A</b>  zıpla   ·   <b>B</b>  eğil   ·   <b>Y</b>  ping\n<b>RB</b>  kutuyu tut / bırak   ·   <b>RT basılı</b>  fırlat\n<b>X</b>  tuttuğun kutuyu olduğu yere sabitle (havada bile)\n<b>Yön tuşları</b>  hızlı mesaj (Bekle · Buraya gel · Tamam · Şimdi)\n<color=#AAACB4>Sarı ışıklı şeritteki kutular sayfaya gölge düşürür.</color>";
        static string KafaTuslar =>
            $"{B(Eylem.KafaSol)} / {B(Eylem.KafaSag)}  yürü   ·   {B(Eylem.KafaZipla)}  zıpla\n<b>Sol tık sürükle</b>  kalemle çiz (köprü, basamak)\n<b>Sağ tık</b>  imleçle ping   ·   {B(Eylem.Isaret)}  ping\n<b>1–4</b>  hızlı mesaj (Bekle · Buraya gel · Tamam · Şimdi)\n<color=#AAACB4>Gri kutular, BEDEN'in odadaki kutularının gölgesi.\nSarı şalter odadaki kapıyı açar.</color>";
        static string BedenTuslar =>
            $"<b>{Tuslar.Ad(Eylem.BedenIleri)} {Tuslar.Ad(Eylem.BedenSol)} {Tuslar.Ad(Eylem.BedenGeri)} {Tuslar.Ad(Eylem.BedenSag)}</b>  yürü   ·   <b>Fare</b>  bak   ·   {B(Eylem.BedenKos)}  koş\n{B(Eylem.BedenZipla)}  zıpla   ·   {B(Eylem.BedenEgil)}  eğil   ·   <b>Sağ tık / {Tuslar.Ad(Eylem.Isaret)}</b>  ping\n<b>Sol tık</b>  kutuyu tut / bırak   ·   <b>{Tuslar.Ad(Eylem.BedenFirlat)}{(Erisim.TekBasisFirlat ? " iki kez" : " basılı")}</b>  fırlat\n{B(Eylem.BedenSabitle)}  tuttuğun kutuyu olduğu yere sabitle (havada bile)\n<b>Sol tık</b>  musluğu / tıpayı aç / kapat\n<b>1–4</b>  hızlı mesaj (Bekle · Buraya gel · Tamam · Şimdi)\n<color=#AAACB4>Sarı ışıklı şeritteki kutular sayfaya gölge düşürür.</color>";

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
            bool km = Kumanda.Var && Kumanda.SonKumanda;
            hudKontroller.text = r == Rol.Kafa ? (km ? KafaKumanda : KafaTuslar) : r == Rol.Beden ? (km ? BedenKumanda : BedenTuslar) : "";
            // Sessiz bölüm: Shift koşturmaz, yavaş ve sessiz yürütür (iki karakterde de) — quiet level: Shift sneaks instead of running (both characters)
            // Yeni satır eklenmez (panel taşmasın): BEDEN'de "koş" yerine yazılır, KAFA'da ilk satırın sonuna eklenir
            // No extra line (so the panel doesn't overflow): replaces "run" for BEDEN, appended to the first line for KAFA
            if (SessizBekci.Etkin)
            {
                const string sessiz = "<color=#7FD3FF>sessiz yürü</color>";
                if (r == Rol.Beden) hudKontroller.text = hudKontroller.text.Replace("  koş", "  " + sessiz);
                else if (r == Rol.Kafa)
                {
                    int sat = hudKontroller.text.IndexOf('\n');
                    string ek = $"   ·   {(km ? "<b>LB</b>" : B(Eylem.BedenKos))}  {sessiz}";
                    hudKontroller.text = sat < 0 ? hudKontroller.text + ek : hudKontroller.text.Insert(sat, ek);
                }
            }
            // 1. bölümde tuş listesi yerine adım adım görevler (öğretici) — Level 1: step-by-step tasks instead of key list (tutorial)
            if (od.BolumNo.Value == 0 && gk != null && r != Rol.Yok)
                hudKontroller.text = GorevListesi(od, bb, r, gk) + "\n<color=#AAACB4>" +
                    (r == Rol.Kafa ? $"{Tuslar.Ad(Eylem.KafaSol)}/{Tuslar.Ad(Eylem.KafaSag)} yürü · {Tuslar.Ad(Eylem.KafaZipla)} zıpla · sol tık çiz"
                                    : $"{Tuslar.Ad(Eylem.BedenIleri)}{Tuslar.Ad(Eylem.BedenSol)}{Tuslar.Ad(Eylem.BedenGeri)}{Tuslar.Ad(Eylem.BedenSag)} · sol tık tut · {Tuslar.Ad(Eylem.BedenSabitle)} sabitle · {Tuslar.Ad(Eylem.BedenFirlat)} fırlat") + "</color>";
            BildirimGuncelle();
            HizliMesajGuncelle();
            IfadeGuncelle();
            hudKontroller.text += sunum
                ? $"\n<color=#FFD54A><b>Tab</b>  diğer karaktere geç</color>   <color=#AAACB4>{B(Eylem.KutuSifirla)} kutular  <b>Esc</b> menü  <b>M</b> müzik</color>"
                : Kumanda.Var && Kumanda.SonKumanda
                    ? "\n<color=#AAACB4><b>R3</b> kutuları sıfırla   <b>Start</b> menü</color>"
                    : $"\n<color=#AAACB4>{B(Eylem.KutuSifirla)} kutuları sıfırla   <b>Esc</b> menü   {B(Eylem.Mikrofon)} mikrofon   <b>M</b> müzik   <b>H</b> hayalet   <b>P</b> fotoğraf   <b>5-8</b> ifade</color>";

            Bolum b = Bolum.Get(od.BolumNo.Value);
            hudBolum.text = od.ToplulukOyun.Value
                ? $"TOPLULUK  ·  <color=#C58BFF>{od.ToplulukAd.Value}</color>"
                : od.AtolyeTest.Value
                ? "ATÖLYE  ·  <color=#50D678>SİZİN BÖLÜMÜNÜZ</color>  ·  Esc > Atölyeye dön"
                : Gunluk.Acik
                ? $"GÜNÜN BULMACASI  ·  {TrMetin.Buyuk(b.Ad)}  ·  <color=#50D678>{Gunluk.AdBuyuk(Gunluk.Kural)}</color>"
                : $"BÖLÜM {Bolum.Konum(od.BolumNo.Value) + 1}/{Bolum.Sayi}  ·  {TrMetin.Buyuk(b.Ad)}  ·  <color=#FFD54A>{TrMetin.Buyuk(b.Dunya)}</color>"
                  + (od.ZorAktif ? "  ·  <color=#F06E6E>ZOR</color>" : "");
            if (b.Dunya != sonDunya)
            {
                if (sonDunya != null && od.OyunAktif)
                    Bildir(Rol.Kafa, $"Yeni dünya: {b.Dunya}!", Rol.Beden, $"Yeni dünya: {b.Dunya}!");
                sonDunya = b.Dunya;
            }
            hudSure.text = SureYaz(od.GecenSure) + (od.Dusme.Value > 0 ? $"   ·   düşme {od.Dusme.Value}" : "") + (od.YavasAktif ? "   ·   <color=#6EBEFF>yavaş %75</color>" : "");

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
                hudKafaGoz.text = "MÜREKKEP  " + Cubuk(gk.Murekkep.Value / GovdeKontrol.MurekkepMax) // zor modda çubuk yarıda durur — half bar on hard
                    + (b.Salter.Value ? "\n<color=#FFD54A>Şalter basılı: odadaki kapı açık</color>" : "");
                hudKafaGoz.color = Color.white;
            }
            else if (gk != null && r == Rol.Beden)
            {
                hudKafaGoz.text = gk.KutuTutuluyor.Value
                    ? (YerelGirdi.FirlatmaSarji >= 0f ? "FIRLATMA  " + Cubuk(YerelGirdi.FirlatmaSarji) : (Erisim.TekBasisFirlat ? "Kutu elinde  ·  yukarı bak: kutu yükselir\n<color=#FFD54A>F: sabitle   ·   E bas, tekrar bas: fırlat</color>" : "Kutu elinde  ·  yukarı bak: kutu yükselir\n<color=#FFD54A>F: sabitle   ·   E basılı: fırlat</color>"))
                    : (b.Salter.Value ? "<color=#FFD54A>KAFA şalterde: kapı açık!</color>" : "");
                hudKafaGoz.color = Color.white;
            }
            else hudKafaGoz.text = "";

            var suA = SuAlani.Bul(b);
            if (suA != null && SonSayfaKontrol.Gorunur(suA) && od.OyunAktif && gk != null && r != Rol.Yok)
            {
                bool iniyor = suA.TipaAcik || (!suA.MuslukAcik && suA.DogalBosalma > 0f && suA.Oran > 0.01f);
                string yon = suA.MuslukAcik && !suA.TipaAcik ? "  <color=#6AC8FF>yükseliyor</color>" : iniyor ? "  <color=#FFD54A>iniyor</color>" : "";
                string sl = r == Rol.Kafa ? "SU  " + Cubuk(suA.Oran) + yon : suA.DurumYazisi() + "\nSU  " + Cubuk(suA.Oran) + yon;
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? sl : hudKafaGoz.text + "\n" + sl;
                hudKafaGoz.color = Color.white;
            }
            var teA = TeraziAlani.Bul(b);
            if (teA != null && SonSayfaKontrol.Gorunur(teA) && od.OyunAktif && r != Rol.Yok)
            {
                string tl = r == Rol.Kafa ? teA.KafaYazisi() : teA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? tl : hudKafaGoz.text + "\n" + tl;
                hudKafaGoz.color = Color.white;
            }
            var peA = PencereAlani.Bul(b);
            if (peA != null && od.OyunAktif && r != Rol.Yok)
            {
                string pl = r == Rol.Kafa ? peA.KafaYazisi() : peA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? pl : hudKafaGoz.text + "\n" + pl;
                hudKafaGoz.color = Color.white;
            }
            var saA = SandikAlani.Bul(b);
            if (saA != null && od.OyunAktif && r != Rol.Yok)
            {
                string sl2 = r == Rol.Kafa ? saA.KafaYazisi() : saA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? sl2 : hudKafaGoz.text + "\n" + sl2;
                hudKafaGoz.color = Color.white;
            }
            var maA = MakaraAlani.Bul(b);
            if (maA != null && SonSayfaKontrol.Gorunur(maA) && od.OyunAktif && r != Rol.Yok)
            {
                string ml = r == Rol.Kafa ? maA.KafaYazisi() : maA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? ml : hudKafaGoz.text + "\n" + ml;
                hudKafaGoz.color = Color.white;
            }
            var dkA = DaktiloAlani.Bul(b);
            if (dkA != null && od.OyunAktif && r != Rol.Yok)
            {
                string dkl = r == Rol.Kafa ? dkA.KafaYazisi() : dkA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? dkl : hudKafaGoz.text + "\n" + dkl;
                hudKafaGoz.color = Color.white;
            }
            var ktA = KatlamaAlani.Bul(b);
            if (ktA != null && SonSayfaKontrol.Gorunur(ktA) && od.OyunAktif && r != Rol.Yok)
            {
                string kl = r == Rol.Kafa ? ktA.KafaYazisi() : ktA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? kl : hudKafaGoz.text + "\n" + kl;
                hudKafaGoz.color = Color.white;
            }
            var kdA = KediAlani.Bul(b);
            if (kdA != null && od.OyunAktif && r != Rol.Yok)
            {
                string kdl = r == Rol.Kafa ? kdA.KafaYazisi() : kdA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? kdl : hudKafaGoz.text + "\n" + kdl;
                hudKafaGoz.color = Color.white;
            }
            var krA = KarAlani.Bul(b);
            if (krA != null && od.OyunAktif && r != Rol.Yok)
            {
                string krl = r == Rol.Kafa ? krA.KafaYazisi() : krA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? krl : hudKafaGoz.text + "\n" + krl;
                hudKafaGoz.color = Color.white;
            }
            var trA = TrenAlani.Bul(b);
            if (trA != null && od.OyunAktif && r != Rol.Yok)
            {
                string trl = r == Rol.Kafa ? trA.KafaYazisi() : trA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? trl : hudKafaGoz.text + "\n" + trl;
                hudKafaGoz.color = Color.white;
            }
            var slA = SlaytAlani.Bul(b);
            if (slA != null && od.OyunAktif && r != Rol.Yok)
            {
                string sll = r == Rol.Kafa ? slA.KafaYazisi() : slA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? sll : hudKafaGoz.text + "\n" + sll;
                hudKafaGoz.color = Color.white;
            }
            var sulA = SulamaAlani.Bul(b);
            if (sulA != null && SonSayfaKontrol.Gorunur(sulA) && od.OyunAktif && r != Rol.Yok)
            {
                string sul = r == Rol.Kafa ? sulA.KafaYazisi() : sulA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? sul : hudKafaGoz.text + "\n" + sul;
                hudKafaGoz.color = Color.white;
            }
            var blA = BalonAlani.Bul(b);
            if (blA != null && od.OyunAktif && r != Rol.Yok)
            {
                string bll = r == Rol.Kafa ? blA.KafaYazisi() : blA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? bll : hudKafaGoz.text + "\n" + bll;
                hudKafaGoz.color = Color.white;
            }
            var dmA = DominoAlani.Bul(b);
            if (dmA != null && od.OyunAktif && r != Rol.Yok)
            {
                string dl = r == Rol.Kafa ? dmA.KafaYazisi() : dmA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? dl : hudKafaGoz.text + "\n" + dl;
                hudKafaGoz.color = Color.white;
            }
            var spA = SapanAlani.Bul(b);
            if (spA != null && od.OyunAktif && r != Rol.Yok)
            {
                string sl = r == Rol.Kafa ? spA.KafaYazisi() : spA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? sl : hudKafaGoz.text + "\n" + sl;
                hudKafaGoz.color = Color.white;
            }
            var rkA = RenkliKalemAlani.Bul(b);
            if (rkA != null && od.OyunAktif && r != Rol.Yok)
            {
                string kl = r == Rol.Kafa ? rkA.KafaYazisi() : rkA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? kl : hudKafaGoz.text + "\n" + kl;
                hudKafaGoz.color = Color.white;
            }
            var tzA = TersAlani.Bul(b);
            if (tzA != null && od.OyunAktif && r != Rol.Yok)
            {
                string tl = r == Rol.Kafa ? tzA.KafaYazisi() : tzA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? tl : hudKafaGoz.text + "\n" + tl;
                hudKafaGoz.color = Color.white;
            }
            var mzA = MuzikKutusuAlani.Bul(b);
            if (mzA != null && od.OyunAktif && r != Rol.Yok)
            {
                string zl = r == Rol.Kafa ? mzA.KafaYazisi() : mzA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? zl : hudKafaGoz.text + "\n" + zl;
                hudKafaGoz.color = Color.white;
            }
            var vaA = VantilatorAlani.Bul(b);
            if (vaA != null && od.OyunAktif && r != Rol.Yok)
            {
                string vl = r == Rol.Kafa ? vaA.KafaYazisi() : vaA.DurumYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? vl : hudKafaGoz.text + "\n" + vl;
                hudKafaGoz.color = Color.white;
            }
            var muA = MutfakAlani.Bul(b);
            if (muA != null && SonSayfaKontrol.Gorunur(muA) && od.OyunAktif && r != Rol.Yok)
            {
                string ml = r == Rol.Kafa ? muA.KafaYazisi() : muA.DurumYazisi() + "\n" + muA.KafaYazisi();
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? ml : hudKafaGoz.text + "\n" + ml;
                hudKafaGoz.color = Color.white;
            }
            var buA = BuyutecAlani.Bul(b);
            if (buA != null && od.OyunAktif && r == Rol.Beden)
            {
                string bl = buA.Yakin ? "<color=#B48CFF>Büyüteç aynada: mercek sayfada</color>" : "Büyüteci tut ve aynaya yaklaştır";
                hudKafaGoz.text = string.IsNullOrEmpty(hudKafaGoz.text) ? bl : hudKafaGoz.text + "\n" + bl;
                hudKafaGoz.color = Color.white;
            }

            if (ipucuPanel) ipucuPanel.gameObject.SetActive(!string.IsNullOrEmpty(hudIpucu.text));
            IpucuGuncelle(od, b);
            if (durumPanel) durumPanel.gameObject.SetActive(!string.IsNullOrEmpty(hudKafaGoz.text));
            nisangah.enabled = r == Rol.Beden;
            nisangah.color = Renkler.Beden;
            hudSerbest.gameObject.SetActive(false); // Esc artık duraklatma menüsünü açıyor — Esc now opens the pause menu

            if (ortakCerceve != null)
            {
                ortakCerceve.color = r == Rol.Kafa ? Renkler.Beden : Renkler.Kafa;
                ortakBaslik.text = r == Rol.Kafa ? "BEDEN'İN ODASI" : "KAFA'NIN SAYFASI";
            }
        }

        // Görsel yardımcılar — Visual helpers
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

        /// <summary>Kenarları hafif koyulaşan vinyet: dünya görünür, yazı okunur — Soft vignette: world stays visible, text readable</summary>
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
            im.raycastTarget = true; // Arkadaki dünyaya tıklanmasın — Block clicks to the world behind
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

    /// <summary>Bu bilgisayara kaydedilen ayarlar — Settings saved on this PC</summary>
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

        /// <summary>Sesli sohbet mikrofonu ("" = Windows varsayılanı) — Voice chat mic name ("" = Windows default)</summary>
        public static string Mikrofon
        {
            get => PlayerPrefs.GetString("kn_mik", "");
            set
            {
                PlayerPrefs.SetString("kn_mik", value ?? ""); PlayerPrefs.Save();
                if (KafaNereye.SesliSohbet.I != null) KafaNereye.SesliSohbet.I.MikrofonuSec();
            }
        }

        /// <summary>true: V'ye basılıyken konuşur; false: mikrofon hep açık — true: push V to talk; false: open mic</summary>
        public static bool BasKonus
        {
            get => PlayerPrefs.GetInt("kn_baskonus", 0) == 1;
            set { PlayerPrefs.SetInt("kn_baskonus", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        /// <summary>Karakter görünüm kodu (bkz. Gorunum), 0 = orijinal — Character look code (see Gorunum), 0 = original</summary>
        public static int Gorunum
        {
            get => PlayerPrefs.GetInt("kn_gorunum", 0);
            set { PlayerPrefs.SetInt("kn_gorunum", value); PlayerPrefs.Save(); }
        }

        public static int EnIyiYildiz(int bolum) => PlayerPrefs.GetInt("kn_yildiz_" + bolum, 0);

        public static void YildizKaydet(int bolum, int yildiz)
        {
            if (yildiz <= EnIyiYildiz(bolum)) return;
            PlayerPrefs.SetInt("kn_yildiz_" + bolum, yildiz);
            PlayerPrefs.Save();
        }

        /// <summary>Açılmış en ileri bölüm (geçilenin bir sonrası) — Furthest unlocked level (one after the last cleared)</summary>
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

        /// <summary>Desteklenen benzersiz çözünürlükler (en az 1024 genişlik), küçükten büyüğe — Unique supported resolutions (≥1024 wide), ascending</summary>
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
                    int w = Mathf.Min(c.x > 0 ? c.x : 1600, Display.main.systemWidth - 80);
                    int h = Mathf.Min(c.y > 0 ? c.y : 900, Display.main.systemHeight - 120);
                    Screen.SetResolution(w, h, FullScreenMode.Windowed);
                }
            }
        }
    }
}
