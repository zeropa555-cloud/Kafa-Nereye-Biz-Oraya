// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.cs
// Mekanik: Editör aracı: oyunun sahnelerini (menü, bölümler, dünyalar) kodla kuran ana kurucu.
// Neden:   Takımda herkes aynı sahneyle çalışsın ve 40 bölüm elle kurulmasın diye; bölümler partial
//          dosyalara bölündü.
// ============================================================================

// Revize sahnesini (bölümler, ağ, kamera, arayüz, masa ortamı) menüden tek tıkla sıfırdan kurup kaydeden editör aracı.
// Editor tool that builds and saves the whole Revize scene (levels, networking, camera, UI, desk setting) from scratch via a menu item.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using KafaNereye;
using Unity.Netcode;
using Unity.Netcode.Components;
using Unity.Netcode.Transports.UTP;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Menü: Kafa Nereye &gt; Revize Sahnesini Kur; tekrar çalıştırmak sahneyi baştan kurar — Rerunning rebuilds the scene from scratch</summary>
public static partial class RevizeSahneKurucu
{
    const string Kok = "Assets/Revize";
    const string SahneYolu = Kok + "/Sahneler/Revize.unity";
    const string MatKlasor = Kok + "/Materyaller";
    const string ModelKlasor = Kok + "/Modeller";
    const string SesKlasor = Kok + "/Sesler";

    static int d2, d3;
    static Material mKagitZemin, mMurekkep, mEngel, mKapiCerceve, mKapi, mGizli,
        mZemin3D, mDuvar3D, mKutu, mPlaka, mHedef, mHedefIc, mCam, mCatlak, mGovde, mKafa, mPingKafa, mPingBeden,
        mGoz, mGozbebek, mAyakkabi, mBedenKoyu, mAhsapKoyu, mMetal, mKapiKoyu,
        mKarin, mKas, mYanak, mParlama, mKulaklik, mKulaklikRenk, mTaban, mCizgi, mSerit,
        mIsik, mCikis3D, mKapi3D, mSalter, mGolge, mSilgi, mOnizleme, mMasa, mOdaDuvar, mHali, mPencere, mTavan;
    static Dictionary<string, Material> malzHaritasi;
    static PhysicsMaterial2D kaygan;

    [MenuItem("Kafa Nereye/Revize Sahnesini Kur")]
    public static void Kur()
    {
        if (File.Exists(SahneYolu) &&
            !EditorUtility.DisplayDialog("Revize sahnesi", "Revize sahnesi zaten var. Baştan kurulsun mu?\n(Sahnedeki elle yaptığın değişiklikler gider.)", "Baştan kur", "Vazgeç"))
            return;

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        KatmanlariHazirla();
        OyuncuAyarlari();
        Directory.CreateDirectory(Kok + "/Sahneler");
        Directory.CreateDirectory(MatKlasor);
        MateryalleriHazirla();

        Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Isik();
        DefterArkaPlani();
        AgVeSistem(out GovdeKontrol gk);
        Bolum1();
        Bolum2();
        Bolum3();
        Bolum4();
        Bolum5();
        Bolum6();
        Bolum7();
        Bolum8();
        Bolum9();
        BolumZaman();
        BolumMiknatis();
        BolumKaranlik();
        BolumSessiz();
        BolumBanyo1(); // 14-16: banyo (su, musluk, tıpa) — bathroom (water, tap, plug)
        BolumBanyo2();
        BolumBanyo3();
        BolumBuyutec1(); // 17-18: büyüteç (banyo aynası) — magnifier (bathroom mirror)
        BolumBuyutec2();
        BolumMutfak1(); // 19-21: mutfak (ocak ve buzdolabı) — kitchen (stove and fridge)
        BolumMutfak2();
        BolumMutfak3();
        BolumTerazi(); // 22: oyun odası, terazi — playroom, scale
        BolumVantilator(); // 23: oyun odası, vantilatör — playroom, fan
        BolumMuzikKutusu(); // 24: oyun odası, müzik kutusu — playroom, music box
        BolumTersYercekimi(); // 25: oyun odası, ters yer çekimi — playroom, reverse gravity
        BolumRenkliKalemler(); // 26: oyun odası, renkli kalemler — playroom, coloured pens
        BolumSapan(); // 27: oyun odası, sapan — playroom, slingshot
        BolumDomino(); // 28: oyun odası, domino — playroom, domino
        BolumBalon(); // 29: oyun odası, balon — playroom, balloon
        BolumPencere(); // 30: çatı katı, çatı penceresi — attic, skylight
        BolumSandik(); // 31: çatı katı, eski sandık — attic, old chest
        BolumMakara(); // 32: çatı katı, ip makarası — attic, rope reel
        BolumKatlama(); // 33: çocuk odası, sayfa katlama (#41) — kids' room, page folding
        BolumDaktilo(); // 34: çatı katı, daktilo (#42) — attic, typewriter
        BolumKedi(); // 35: bahçe, ev kedisi (#46) — garden, house cat
        BolumKarKuresi(); // 36: çalışma masası, kar küresi (#43) — desk, snow globe
        BolumTren(); // 37: çocuk odası, tren makası (#44) — kids' room, train switch
        BolumSlayt(); // 38: çatı katı, slayt makinesi (#45) — attic, slide projector
        BolumSulama(); // 39: bahçe, sulama (#49) — garden, watering
        BolumSonSayfa(); // 40: Son Sayfa, büyük final (RevizeSahneKurucu.SonSayfa.cs) — Last Page, the grand finale
        Ortam();
        Dunyalar(); // Bazı bölümler yeni dünyalarda: mutfak, çocuk odası, bahçe — Some levels are in new worlds: kitchen, kids' room, garden
        DefterParcalariYerlestir(); // 39: her bölüme gizli defter parçası — a hidden notebook piece in every level
        BolumAtolye(); // Atölye: oyuncuların birlikte kurduğu bölüm, normal sıraya girmez — Workshop: co-built level, not in the normal order

        EditorSceneManager.SaveScene(sahne, SahneYolu);

        // Ağ objesi kimlikleri (GlobalObjectIdHash) kayıtlı sahnede üretilsin diye yeniden aç ve kaydet — Reopen and save so network IDs are generated
        sahne = EditorSceneManager.OpenScene(SahneYolu);
        var onValidate = typeof(NetworkObject).GetMethod("OnValidate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        foreach (var no in Object.FindObjectsByType<NetworkObject>())
        {
            onValidate?.Invoke(no, null);
            EditorUtility.SetDirty(no);
        }
        EditorSceneManager.MarkSceneDirty(sahne);
        EditorSceneManager.SaveScene(sahne);

        // Build listesinde revize sahnesi ilk sırada, eski sahne kapalı — Revize scene first in build list, old scene disabled
        var liste = EditorBuildSettings.scenes.Where(s => s.path != SahneYolu)
            .Select(s => new EditorBuildSettingsScene(s.path, false)).ToList();
        liste.Insert(0, new EditorBuildSettingsScene(SahneYolu, true));
        EditorBuildSettings.scenes = liste.ToArray();

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Kafa Nereye Biz Oraya",
            "Revize sahnesi kuruldu: " + SahneYolu + "\n\nPlay'e basıp 'LAN Odası Aç' ile deneyebilirsin. İki bilgisayarda denemek için Build al.", "Tamam");
    }

    // Proje ayarları — Project settings
    static void KatmanlariHazirla()
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var katmanlar = tm.FindProperty("layers");
        KatmanEkle(katmanlar, Katman.Ad2D);
        KatmanEkle(katmanlar, Katman.Ad3D);
        tm.ApplyModifiedPropertiesWithoutUndo();
        d2 = LayerMask.NameToLayer(Katman.Ad2D);
        d3 = LayerMask.NameToLayer(Katman.Ad3D);
    }

    static void KatmanEkle(SerializedProperty katmanlar, string ad)
    {
        for (int i = 0; i < katmanlar.arraySize; i++)
            if (katmanlar.GetArrayElementAtIndex(i).stringValue == ad) return;
        for (int i = 8; i < katmanlar.arraySize; i++)
        {
            var e = katmanlar.GetArrayElementAtIndex(i);
            if (string.IsNullOrEmpty(e.stringValue)) { e.stringValue = ad; return; }
        }
        Debug.LogError("Boş katman yok: " + ad);
    }

    [MenuItem("Kafa Nereye/Ekran ve Grafik Ayarları (1920x1080)")]
    public static void EkranAyarlari()
    {
        OyuncuAyarlari();
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Kafa Nereye Biz Oraya",
            "Ekran 1920x1080 tam ekran, grafik kalitesi en yükseğe ayarlandı.\nOyunda Alt+Enter ile pencere/tam ekran arasında geçebilirsin.", "Tamam");
    }

    internal static void OyuncuAyarlari()
    {
        PlayerSettings.runInBackground = true;          // İki pencere aynı anda çalışsın — Keep both windows running at once
        PlayerSettings.visibleInBackground = true;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.allowFullscreenSwitch = true;

        int enIyi = QualitySettings.names.Length - 1;
        if (enIyi >= 0) QualitySettings.SetQualityLevel(enIyi, true);
        QualitySettings.vSyncCount = 1;
        QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
        var urp = UnityEngine.Rendering.GraphicsSettings.defaultRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (urp != null)
        {
            urp.msaaSampleCount = 4;
            urp.renderScale = 1f;
            urp.shadowDistance = 120f;
            EditorUtility.SetDirty(urp);
        }
        var kalite = QualitySettings.renderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (kalite != null && kalite != urp)
        {
            kalite.msaaSampleCount = 4;
            kalite.renderScale = 1f;
            kalite.shadowDistance = 120f;
            EditorUtility.SetDirty(kalite);
        }
    }

    // Materyaller — Materials
    static void MateryalleriHazirla()
    {
        mKagitZemin = Mat("2D_Zemin", new Color32(42, 44, 51, 255));
        mMurekkep = Mat("2D_Murekkep", Renkler.Murekkep);
        mEngel = Mat("2D_Engel", new Color32(181, 70, 52, 255));
        mKapiCerceve = Mat("2D_KapiCerceve", new Color32(190, 184, 170, 255));
        mKapi = Mat("Kapi_Acik", new Color32(255, 213, 74, 255));
        mGizli = Mat("2D_GizliPlatform", Renkler.Beden);
        mZemin3D = Mat("3D_Zemin", new Color32(201, 183, 156, 255));
        mDuvar3D = Mat("3D_Duvar", new Color32(143, 163, 184, 255));
        mKutu = Mat("3D_Kutu", new Color32(166, 96, 52, 255));
        mPlaka = Mat("3D_Plaka", new Color32(255, 213, 74, 255));
        mHedef = Mat("3D_Hedef", new Color32(214, 48, 49, 255));
        mHedefIc = Mat("3D_HedefIc", new Color32(245, 245, 240, 255));
        mCam = Mat("3D_Cam", new Color32(158, 216, 232, 255));
        mCatlak = Mat("3D_SahteCatlak", new Color32(230, 30, 30, 255), true);
        mGovde = Mat("Govde_Beden", new Color32(77, 148, 255, 255), false, 0.45f);
        mKafa = Mat("Govde_Kafa", new Color32(255, 140, 38, 255), false, 0.45f);
        mPingKafa = Mat("Ping_Kafa", Renkler.Kafa, true);
        mPingBeden = Mat("Ping_Beden", Renkler.Beden, true);
        mGoz = Mat("Govde_Goz", new Color32(250, 250, 245, 255), false, 0.7f);
        mGozbebek = Mat("Govde_Gozbebek", new Color32(15, 15, 23, 255), false, 0.8f);
        mAyakkabi = Mat("Govde_Ayakkabi", new Color32(224, 56, 61, 255), false, 0.45f);
        mBedenKoyu = Mat("Govde_BedenKoyu", new Color32(41, 84, 199, 255), false, 0.45f);
        mKarin = Mat("Govde_Karin", new Color32(252, 242, 219, 255), false, 0.35f);
        mKas = Mat("Govde_Kas", new Color32(71, 36, 18, 255));
        mYanak = Mat("Govde_Yanak", new Color32(255, 133, 148, 255));
        mParlama = Mat("Govde_Parlama", Color.white, true);
        mKulaklik = Mat("Govde_Kulaklik", new Color32(36, 38, 48, 255), false, 0.6f);
        mKulaklikRenk = Mat("Govde_KulaklikRenk", new Color32(56, 230, 199, 255), false, 0.6f);
        mTaban = Mat("Govde_Taban", new Color32(247, 247, 247, 255));
        mCizgi = Mat("Govde_Cizgi", new Color32(10, 10, 15, 255), true);
        mSerit = Mat("2D_UstSerit", new Color32(79, 209, 165, 255), false, 0.3f);
        mAhsapKoyu = Mat("3D_AhsapKoyu", new Color32(107, 61, 31, 255));
        mMetal = Mat("3D_Metal", new Color32(84, 89, 99, 255));
        mKapiKoyu = Mat("Kapi_Koyu", new Color32(217, 158, 38, 255));
        mIsik = Mat("3D_IsikSeridi", new Color32(255, 236, 150, 255), true);
        mCikis3D = Mat("3D_Cikis", new Color32(79, 209, 165, 255), true);
        mKapi3D = Mat("3D_Kapi", new Color32(255, 138, 61, 255), false, 0.4f);
        mSalter = Mat("2D_Salter", new Color32(255, 213, 74, 255), false, 0.4f);
        mGolge = Mat("2D_Golge", new Color32(74, 78, 102, 255), true);
        mSilgi = Mat("2D_SilgiIzi", new Color32(247, 222, 222, 255), true);
        mOnizleme = Mat("2D_GolgeOnizleme", new Color32(106, 162, 255, 255), true);
        mMasa = Mat("Oda_Masa", new Color32(196, 142, 92, 255), false, 0.35f);
        mOdaDuvar = Mat("Oda_Duvar", new Color32(236, 222, 200, 255));
        mHali = Mat("Oda_Hali", new Color32(120, 140, 160, 255));
        mPencere = Mat("Oda_Pencere", new Color32(200, 232, 255, 255), true);
        mTavan = Mat("Oda_Tavan", new Color32(245, 240, 230, 255));

        malzHaritasi = new Dictionary<string, Material>
        {
            { "Beden", mGovde }, { "BedenKoyu", mBedenKoyu }, { "Kafa", mKafa }, { "Goz", mGoz },
            { "Gozbebek", mGozbebek }, { "Ayakkabi", mAyakkabi }, { "Ahsap", mKutu }, { "AhsapKoyu", mAhsapKoyu },
            { "Metal", mMetal }, { "Plaka", mPlaka }, { "Hedef", mHedef }, { "HedefIc", mHedefIc }, { "Cam", mCam },
            { "Kapi", mKapi }, { "KapiKoyu", mKapiKoyu }, { "KapiCerceve", mKapiCerceve },
            { "Karin", mKarin }, { "Kas", mKas }, { "Yanak", mYanak }, { "Parlama", mParlama },
            { "Kulaklik", mKulaklik }, { "KulaklikRenk", mKulaklikRenk }, { "Taban", mTaban }, { "Cizgi", mCizgi },
            { "KalemSari", Mat("Esya_KalemSari", new Color32(255, 199, 46, 255), false, 0.4f) },
            { "Grafit", Mat("Esya_Grafit", new Color32(31, 31, 36, 255), false, 0.6f) },
            { "Silgi", Mat("Esya_Silgi", new Color32(255, 140, 158, 255)) },
            { "KitapKirmizi", Mat("Esya_KitapKirmizi", new Color32(204, 64, 56, 255)) },
            { "KitapMavi", Mat("Esya_KitapMavi", new Color32(64, 115, 217, 255)) },
            { "KitapYesil", Mat("Esya_KitapYesil", new Color32(64, 166, 115, 255)) },
            { "Sayfa", Mat("Esya_Sayfa", new Color32(247, 242, 224, 255)) },
            { "Kupa", Mat("Esya_Kupa", new Color32(245, 245, 240, 255), false, 0.6f) },
            { "Kahve", Mat("Esya_Kahve", new Color32(77, 43, 23, 255), false, 0.8f) },
            { "KupaSerit", Mat("Esya_KupaSerit", new Color32(56, 204, 179, 255), false, 0.5f) },
            { "Lamba", Mat("Esya_Lamba", new Color32(41, 107, 115, 255), false, 0.5f) },
            { "Ampul", Mat("Esya_Ampul", new Color32(255, 242, 178, 255), true) },
            { "Cetvel", Mat("Esya_Cetvel", new Color32(178, 230, 204, 255), false, 0.6f) },
            { "CetvelCizgi", Mat("Esya_CetvelCizgi", new Color32(38, 51, 51, 255)) },
            { "DefterKapak", Mat("Esya_DefterKapak", new Color32(242, 115, 64, 255)) },
            { "Spiral", Mat("Esya_Spiral", new Color32(140, 145, 158, 255), false, 0.7f) },
        };

        var gok = Shader.Find("Skybox/Procedural");
        if (gok != null)
        {
            var sky = Kaydet(new Material(gok) { name = "Gokyuzu" }, "Gokyuzu");
            RenderSettings.skybox = sky;
        }

        string yol = MatKlasor + "/Kaygan2D.physicsMaterial2D";
        kaygan = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(yol);
        if (kaygan == null)
        {
            kaygan = new PhysicsMaterial2D("Kaygan2D") { friction = 0f, bounciness = 0f };
            AssetDatabase.CreateAsset(kaygan, yol);
        }
    }

    static Material Mat(string ad, Color renk, bool isiksiz = false, float parlaklik = 0.15f)
    {
        Shader s = Shader.Find(isiksiz ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit");
        if (s == null) s = Shader.Find(isiksiz ? "Unlit/Color" : "Standard");
        var m = new Material(s) { name = ad };
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
        if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", parlaklik);
        return Kaydet(m, ad);
    }

    static Material Kaydet(Material m, string ad)
    {
        string yol = MatKlasor + "/" + ad + ".mat";
        var eski = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (eski != null)
        {
            eski.shader = m.shader;
            eski.CopyPropertiesFromMaterial(m);
            EditorUtility.SetDirty(eski);
            return eski;
        }
        AssetDatabase.CreateAsset(m, yol);
        return m;
    }

    // Sistem — System
    static void Isik()
    {
        var go = new GameObject("Gunes");
        var l = go.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 1.2f;
        l.shadows = LightShadows.Soft;
        go.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    static void AgVeSistem(out GovdeKontrol gk)
    {
        var nmGo = new GameObject("NetworkManager");
        var nm = nmGo.AddComponent<NetworkManager>();
        var utp = nmGo.AddComponent<UnityTransport>();
        if (nm.NetworkConfig == null) nm.NetworkConfig = new NetworkConfig();
        nm.NetworkConfig.NetworkTransport = utp;
        nm.NetworkConfig.EnableSceneManagement = true;
        nm.NetworkConfig.ConnectionApproval = false;

        new GameObject("Baglanti").AddComponent<AgBaglanti>();
        var arayuz = new GameObject("Arayuz").AddComponent<Arayuz>();
        arayuz.BaslikFont = AssetDatabase.LoadAssetAtPath<Font>(Kok + "/Fontlar/Poppins-Bold.ttf");
        arayuz.MetinFont = AssetDatabase.LoadAssetAtPath<Font>(Kok + "/Fontlar/Poppins-Medium.ttf");
        arayuz.LogoSprite = ArayuzSprite("Logo");
        arayuz.IkonOnline = ArayuzSprite("Ikon_Online");
        arayuz.IkonLan = ArayuzSprite("Ikon_Lan");
        arayuz.IkonSunum = ArayuzSprite("Ikon_Sunum");
        arayuz.IkonNasil = ArayuzSprite("Ikon_Nasil");
        arayuz.IkonAyar = ArayuzSprite("Ikon_Ayar");
        arayuz.IkonCikis = ArayuzSprite("Ikon_Cikis");
        arayuz.IkonGeri = ArayuzSprite("Ikon_Geri");

        // Açılış: ekip logosu + tanıtım filmi — Intro: team logo + intro film
        var intro = new GameObject("Intro").AddComponent<Intro>();
        intro.LogoVideosu = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Kok + "/Intro/VARKHUN_Logo.mp4");
        // Yeni tanıtım filmi (yedi dünya, Atölye); varsa o, yoksa eskisi. Anlatım dile göre: Türkçe ya da İngilizce
        // New intro film (seven worlds, Workshop); falls back to the old one. Narration follows the language: Turkish or English
        var yeniFilm = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Kok + "/Intro/Intro_Oyun_Yeni.mp4");
        if (yeniFilm != null)
        {
            intro.TanitimVideosu = yeniFilm;
            intro.FilmSesi = PcmSes(SesKlasor + "/Intro_Ses_TR.wav");
            intro.FilmSesiEN = PcmSes(SesKlasor + "/Intro_Ses_EN.wav");
        }
        else
        {
            intro.TanitimVideosu = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Kok + "/Intro/Intro_Oyun.mp4");
            intro.FilmSesi = PcmSes(SesKlasor + "/Intro_Ses.wav");
        }
        intro.Anlatim = new AudioClip[6];
        for (int i = 0; i < 6; i++)
            intro.Anlatim[i] = PcmSes(SesKlasor + "/Intro_" + (i + 1) + ".wav");
        intro.BaslikFont = arayuz.BaslikFont;
        intro.MetinFont = arayuz.MetinFont;
        intro.LogoSprite = arayuz.LogoSprite;

        // Sesler: Assets/Revize/Sesler/*.wav, Ses enum adlarıyla — Sound files named after the Ses enum
        var ses = new GameObject("SesYonetici").AddComponent<SesYonetici>();
        ses.Kliplar = System.Enum.GetNames(typeof(Ses))
            .Select(a => AssetDatabase.LoadAssetAtPath<AudioClip>(SesKlasor + "/" + a + ".wav")).ToArray();
        ses.Muzik = AssetDatabase.LoadAssetAtPath<AudioClip>(SesKlasor + "/Muzik.wav");
        // Dinamik müzik katmanları (#49) Resources'tan yüklenir; PCM: döngü dikişsiz ve dört katman aynı adımda kalsın
        // Dynamic music layers (#49) load from Resources; PCM so the loop is seamless and the four layers stay in step
        foreach (var ad in new[] { "Dinamik_Taban", "Dinamik_Ritim", "Dinamik_Melodi", "Dinamik_Gerilim" })
            PcmSes(Kok + "/Resources/" + ad + ".wav");

        var kamGo = new GameObject("YerelKamera");
        kamGo.tag = "MainCamera";
        kamGo.AddComponent<Camera>();
        kamGo.AddComponent<AudioListener>();
        kamGo.AddComponent<KameraRig>();
        kamGo.transform.position = new Vector3(2f, 2.7f, -14f);

        var g2 = new GameObject("Govde2D");
        g2.layer = d2;
        g2.transform.position = new Vector3(2f, 1.2f, 0f);
        var rb2 = g2.AddComponent<Rigidbody2D>();
        rb2.gravityScale = 2.5f;
        rb2.freezeRotation = true;
        rb2.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb2.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var kap2 = g2.AddComponent<CapsuleCollider2D>();
        kap2.size = new Vector2(0.9f, 2f);
        kap2.sharedMaterial = kaygan;
        g2.AddComponent<NetworkObject>();
        var nt2 = g2.AddComponent<NetworkTransform>();
        nt2.SyncRotAngleX = nt2.SyncRotAngleY = nt2.SyncRotAngleZ = false;
        nt2.SyncScaleX = nt2.SyncScaleY = nt2.SyncScaleZ = false;
        g2.AddComponent<NetworkRigidbody2D>();
        var gorsel2 = GovdeGorsel(g2.transform, d2);

        var g3 = new GameObject("Govde3D");
        g3.layer = d3;
        g3.transform.position = new Vector3(2f, 1.2f, 50f);
        g3.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
        var cc = g3.AddComponent<CharacterController>();
        cc.height = 2f;
        cc.radius = 0.4f;
        cc.center = Vector3.zero;
        cc.stepOffset = 0.3f;
        g3.AddComponent<NetworkObject>();
        var nt3 = g3.AddComponent<NetworkTransform>();
        nt3.SyncRotAngleX = nt3.SyncRotAngleZ = false;
        nt3.SyncScaleX = nt3.SyncScaleY = nt3.SyncScaleZ = false;
        g3.AddComponent<Govde3DTemas>();
        var gorsel3 = GovdeGorsel(g3.transform, d3, false);
        // Sadece menüdeki 3D demo için; oyunda birinci şahıs, model görünmez — Menu 3D demo only; hidden in first-person play
        var menuK = Model("Karakter", gorsel3.transform, Vector3.zero, new Vector3(0f, 2f, 0f), d3);
        if (menuK != null)
        {
            menuK.name = "MenuKarakter";
            YuzuCevir(menuK, gorsel3.transform.forward);
            AyagiYereBas(menuK, gorsel3.transform);
            menuK.AddComponent<KarakterAnim>();
            menuK.SetActive(false);
        }

        var sis = new GameObject("Sistem");
        sis.AddComponent<NetworkObject>();
        sis.AddComponent<OyunDurumu>();
        gk = sis.AddComponent<GovdeKontrol>();
        gk.Rb2 = rb2;
        gk.Nt2 = nt2;
        gk.Gorsel2D = gorsel2;
        gk.Cc = cc;
        gk.Nt3 = nt3;
        gk.Gorsel3D = gorsel3;
        sis.AddComponent<YerelGirdi>();
        sis.AddComponent<MenuDemo>();
        var kay = sis.AddComponent<Kaynaklar>();
        kay.KafaPing = mPingKafa;
        kay.BedenPing = mPingBeden;
        kay.Kalem = Mat("2D_Kalem", new Color32(52, 56, 70, 255), true);
        kay.Golge = mGolge;
        kay.Sabit = mCikis3D;
        kay.Onizleme = mOnizleme;
    }

    /// <summary>Mavi gövde (BEDEN) + turuncu kafa (KAFA); 3D'de görsel yok, ikisi de gövdenin içinden bakar — Blue body + orange head; no visual in 3D</summary>
    static GameObject GovdeGorsel(Transform ebeveyn, int katman, bool gorunur = true)
    {
        var kok = new GameObject("Gorsel");
        kok.transform.SetParent(ebeveyn, false);
        kok.layer = katman;
        if (!gorunur) return kok;

        var model = Model("Karakter", kok.transform, Vector3.zero, new Vector3(0f, 2f, 0f), katman);
        if (model != null)
        {
            YuzuCevir(model, Vector3.back);
            AyagiYereBas(model, kok.transform);
            model.AddComponent<KarakterAnim>();
        }
        if (model == null)
        {
            Primitif(PrimitiveType.Capsule, kok.transform, "Govde", Vector3.down * 0.25f, new Vector3(0.9f, 0.75f, 0.9f), mGovde, katman);
            Primitif(PrimitiveType.Sphere, kok.transform, "Kafa", Vector3.up * 0.65f, Vector3.one * 0.7f, mKafa, katman);
        }
        kok.AddComponent<YonCevir>();
        return kok;
    }

    // Bölümler (2D dünya z = 0, 3D odalar z = 50) — Levels (2D world z = 0, 3D rooms z = 50)
    static Bolum YeniBolum(int no, string ad, string ipucu, Vector3 baslangic, bool acik, Vector3 baslangic3D)
    {
        var go = new GameObject("Bolum" + (no + 1) + "_" + ad);
        go.AddComponent<NetworkObject>();
        var b = go.AddComponent<Bolum>();
        b.No = no;
        b.Ad = ad;
        b.Ipucu = ipucu;
        b.BaslangictaAcik = acik;
        b.Z3D = 50f;
        b.OlumY = -10f;
        b.BaslangicYaw = 90f;
        var s = new GameObject("Baslangic2D");
        s.transform.SetParent(go.transform, false);
        s.transform.position = baslangic;
        b.Baslangic2D = s.transform;
        var s3 = new GameObject("Baslangic3D");
        s3.transform.SetParent(go.transform, false);
        s3.transform.position = baslangic3D;
        b.Baslangic3D = s3.transform;
        return b;
    }

    static void Bolum1()
    {
        var b = YeniBolum(0, "Gölge",
            "BEDEN kutuları ışıklı şeride koysun: gölgeleri sayfada basamak olur. KAFA duvarı aşsın, boşluğa kalemle köprü çizsin, şaltere basıp Beden'e kapıyı açsın.",
            new Vector3(2f, 1.2f, 0f), true, new Vector3(3f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D (KAFA): zemin, basamak, aşılmaz duvar, kalem boşluğu, şalter, çıkış — floor, step, wall, pen gap, switch, exit
        Kutu2D(t, "Zemin", 12f, -0.5f, 28f, 1f, mKagitZemin);         // -2 .. 26
        Kutu2D(t, "Basamak", 11f, 0.6f, 2f, 1.2f, mKagitZemin);
        Kutu2D(t, "Duvar", 17.5f, 1.8f, 1f, 3.6f, mEngel);            // Zıplayarak aşılmaz, gölge basamağı gerek — Can't be jumped; needs a shadow step
        SilgiIzi(t, 9.5f, 20.5f, 9f);                                 // Duvarın çevresinde kalem tutmaz — Pen doesn't stick around the wall
        Kutu2D(t, "Zemin_Son", 39f, -0.5f, 12f, 1f, mKagitZemin);     // 33 .. 45 (7 m boşluk — 7 m gap)
        Salter(b, 36f);
        Cikis(b, 43f, out GameObject _);
        Tabela(t, "BEDEN'in kutularının\ngölgesi lazım", new Vector3(14.5f, 5.2f, -0.4f), Quaternion.identity, 0.06f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "ŞALTER\nüstünde dur: BEDEN'in kapısı açılır", new Vector3(36f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // 3D (BEDEN): oda, ışıklı şerit, iki kutu, kapılı bölme, çıkış — room, light strip, two boxes, gated partition, exit
        Oda3D(t, new Vector3(21.5f, 0f, 50f), new Vector2(47f, 20f));
        IsikSeridi(b, 0f, 44f);
        Kutu3D(t, "Bolme_A", new Vector3(30f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);  // z 40 .. 55
        Kutu3D(t, "Bolme_B", new Vector3(30f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);     // z 58 .. 60
        var kapi = Kutu3D(t, "Kapi3D", new Vector3(30f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 30.8f;                       // BEDEN geçince kapı açık kalır — Door stays open once BEDEN passes
        Cikis3D(b, new Vector3(40f, 0f, 46f));
        Tabela(t, "Bu kapıyı KAFA açar\n(sayfadaki şaltere basınca)", new Vector3(29.35f, 2.2f, 56.5f), Quaternion.Euler(0f, 90f, 0f), 0.045f, Color.white, d3);
        Tabela(t, "IŞIKTAKİ KUTULARIN GÖLGESİ SAYFAYA DÜŞER\nkutuyu tut (sol tık), F ile sabitle", new Vector3(14f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[]
        {
            Kutu(new Vector3(6f, 0.6f, 52f), "Kutu_B1a", b),
            Kutu(new Vector3(9f, 0.6f, 54f), "Kutu_B1b", b),
        };
        MasaGolgeOdasi(b); // RevizeSahneKurucu.MasaMerdiven.cs: kapalı kitap duvarlı oda, kapı dev kitap, kutular pastel kutusu ve not küpü — closed book-walled room, the door a giant book, the boxes a crayon box and a note cube
    }

    static void Bolum2()
    {
        var b = YeniBolum(1, "Cam Köprü",
            "BEDEN kutuyu tutup cam köprüden geçsin: kutunun gölgesi KAFA'yı karşıya taşır. Sahte camları sadece KAFA görür (sağ üstteki pencerede).",
            new Vector3(200f, 1.2f, 0f), true, new Vector3(200f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = 46.5f; b.GolgeZMax = 53.5f;

        // 2D: başlangıç, 28 m boşluk, varış — start, 28 m gap, goal
        Kutu2D(t, "Zemin_Bas", 202f, -0.5f, 8f, 1f, mKagitZemin);
        Kutu2D(t, "Zemin_Son", 240f, -0.5f, 12f, 1f, mKagitZemin);
        Cikis(b, 243f, out GameObject _);

        // 3D: iki zemin, arada 8 sıra cam — two floors with 8 rows of glass between
        Kutu3D(t, "Zemin3D_Bas", new Vector3(202f, -0.5f, 50f), new Vector3(8f, 1f, 12f), mZemin3D);
        Kutu3D(t, "Zemin3D_Son", new Vector3(240f, -0.5f, 50f), new Vector3(12f, 1f, 12f), mZemin3D);
        IsikSeridi(b, 198f, 246f);

        var kopru = b.gameObject.AddComponent<CamKoprusu>();
        const int sira = 8;
        const float uzunluk = 3.5f;
        var parcalar = new CamParca[sira * 2];
        for (int i = 0; i < sira; i++)
        {
            float x = 206f + uzunluk * 0.5f + uzunluk * i;
            for (int taraf = 0; taraf < 2; taraf++)
            {
                float z = taraf == 0 ? 52f : 48f; // +x'e bakarken sol = +z — Facing +x, left is +z
                var cam = CamParcasi(t, $"Cam_{i}_{(taraf == 0 ? "Sol" : "Sag")}", new Vector3(x, -0.1f, z), new Vector3(uzunluk - 0.1f, 0.2f, 2.6f));
                var p = cam.AddComponent<CamParca>();
                p.Kopru = kopru;
                p.Index = i * 2 + taraf;
                p.Catlak = Catlak(t, new Vector3(x, 0f, z));
                parcalar[p.Index] = p;
            }
        }
        kopru.Parcalar = parcalar;
        Cikis3D(b, new Vector3(242f, 0f, 50f));
        b.Kutular = new[] { Kutu(new Vector3(204f, 0.6f, 50f), "Kutu_B2", b) };
        MasaCamOdasi(b); // RevizeSahneKurucu.MasaMerdiven.cs: kitap duvarlı kapalı oda, dipsiz kuyu, şeffaf cetvel camlar, kutu kalemtıraş — closed book-walled room, bottomless pit, clear-ruler panes, the box a sharpener
    }

    static void Bolum3()
    {
        var b = YeniBolum(2, "Atış ve Gizli Yol",
            "BEDEN kutuyu hedefe fırlatsın (E'yi basılı tut): sayfadaki duvar kalkar. Gizli platformları sadece BEDEN görür, KAFA'ya tarif etsin.",
            new Vector3(400f, 1.2f, 0f), false, new Vector3(400f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: engel (hedef vurulunca kalkar), boşlukta gizli platformlar — obstacle lifts when target is hit; hidden platforms
        Kutu2D(t, "Zemin_Bas", 411f, -0.5f, 26f, 1f, mKagitZemin);
        var engel = Kutu2D(t, "Engel", 414.5f, 4f, 1f, 8f, mEngel);
        GizliPlatform(t, 428.5f, 0.8f);
        GizliPlatform(t, 433.5f, 1.8f);
        GizliPlatform(t, 438.5f, 0.8f);
        Kutu2D(t, "Zemin_Son", 447f, -0.5f, 10f, 1f, mKagitZemin);
        Cikis(b, 449f, out GameObject kapi3);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi3 };

        // 3D: oda, geçilemez boşluk, uzak duvarda hedef — room, impassable gap, target on far wall
        Kutu3D(t, "Zemin3D", new Vector3(405f, -0.5f, 50f), new Vector3(14f, 1f, 20f), mZemin3D);
        Kutu3D(t, "Duvar_Arka", new Vector3(397.5f, 2f, 50f), new Vector3(1f, 4f, 20f), mDuvar3D);
        Kutu3D(t, "Duvar_Sol", new Vector3(405f, 1.5f, 60.5f), new Vector3(14f, 3f, 1f), mDuvar3D);
        Kutu3D(t, "Duvar_Sag", new Vector3(405f, 1.5f, 39.5f), new Vector3(14f, 3f, 1f), mDuvar3D);
        Kutu3D(t, "HedefDuvari", new Vector3(422.5f, 3f, 50f), new Vector3(1f, 10f, 20f), mDuvar3D);
        IsikSeridi(b, 398.5f, 411.5f);
        Hedef(b, new Vector3(421.7f, 3.5f, 50f));
        Cikis3D(b, new Vector3(409.5f, 0f, 43.5f));
        b.Kutular = new[] { Kutu(new Vector3(404f, 0.6f, 45f), "Kutu_B3", b) };
        MasaAtisOdasi(b); // RevizeSahneKurucu.MasaMerdiven.cs: mantar pano duvarda kâğıt hedef, kutu dev silgi, sapan — paper target on a cork wall, the box is a giant eraser, a slingshot
    }

    // Bölüm 4-10: mekanikler birleşir, her bölüm 200 m sağda — Levels 4-10: mechanics combine, each 200 m further right
    static void Bolum4()
    {
        var b = YeniBolum(3, "Merdiven",
            "BEDEN kutuları ışığın içinde havaya kaldırıp F ile sabitlesin: gölgeler sayfada merdiven olur. KAFA yüksek kayalığa tırmansın.",
            new Vector3(598f, 1.2f, 0f), true, new Vector3(598f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: 5 m kayalık, gölge merdiveni olmadan çıkılmaz, üstte çıkış — 5 m cliff, needs shadow stairs
        Kutu2D(t, "Zemin_Bas", 606f, -0.5f, 20f, 1f, mKagitZemin);
        Kutu2D(t, "Zemin_Kayalik", 626f, 2.25f, 20f, 5.5f, mKagitZemin);    // 616 .. 636, üstü y = 5 — top y = 5
        SilgiIzi(t, 599f, 617f, 12f);
        Cikis(b, 632f, 5f, out GameObject _);
        Tabela(t, "Buraya merdiven lazım:\nBEDEN kutuyu havada sabitlesin (F)", new Vector3(608f, 6.5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        Oda3D(t, new Vector3(612f, 0f, 50f), new Vector2(36f, 20f));
        IsikSeridi(b, 596f, 629f);
        Cikis3D(b, new Vector3(626f, 0f, 44f));
        Tabela(t, "Kutuyu tut, yukarı bak, F ile sabitle:\ngölgesi sayfada havada durur", new Vector3(612f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[]
        {
            Kutu(new Vector3(603f, 0.6f, 50f), "Kutu_B4a", b),
            Kutu(new Vector3(606f, 0.6f, 46f), "Kutu_B4b", b),
        };
        MasaMerdivenOdasi(b); // RevizeSahneKurucu.MasaMerdiven.cs: kitap duvarlar, kareli kâğıt zemin, not küpleri, kalemlik — book walls, graph-paper floor, sticky-note cubes, pencil cup
    }

    static void Bolum5()
    {
        var b = YeniBolum(4, "Ters Bağlantı",
            "KAFA şalterde durup BEDEN'in kapısını açsın. BEDEN kutuyu sarı plakaya koyunca sayfadaki kırmızı duvar kalkar.",
            new Vector3(798f, 1.2f, 0f), false, new Vector3(800f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // Bu bölümde gölge yok (aralık sahne dışında) — No shadows here (range is off-scene)

        // 2D: şalter, duvar (plaka açar), kalem boşluğu, çıkış — switch, wall (plate opens), pen gap, exit
        Kutu2D(t, "Zemin_Bas", 808f, -0.5f, 24f, 1f, mKagitZemin);
        Salter(b, 806f);
        var engel = Kutu2D(t, "Engel", 814f, 4f, 1f, 8f, mEngel);
        Kutu2D(t, "Zemin_Son", 833.5f, -0.5f, 13f, 1f, mKagitZemin);        // 827 .. 840 (7 m boşluk — 7 m gap)
        Cikis(b, 837f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };
        Tabela(t, "ŞALTER\nBEDEN'in kapısını açar", new Vector3(806f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Bu duvarı BEDEN kaldırır\n(odadaki sarı plaka)", new Vector3(817.5f, 6.2f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        // 3D: bölmeli oda; kutu kapının bu yanında, plaka öbür yanında — box on this side of the door, plate on the other
        Oda3D(t, new Vector3(818f, 0f, 50f), new Vector2(40f, 20f));
        Kutu3D(t, "Bolme_A", new Vector3(812f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(812f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(812f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 812.8f;
        Plaka(b, new Vector3(826f, 0f, 50f));
        Cikis3D(b, new Vector3(834f, 0f, 44f));
        Tabela(t, "Kutuyu sarı plakaya koy:\nKAFA'nın duvarı kalkar", new Vector3(826f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[] { Kutu(new Vector3(804f, 0.6f, 50f), "Kutu_B5", b) };
        TersMutfakOdasi(b); // RevizeSahneKurucu.MutfakTelasi.cs: sigorta panosundan çapraz kablolar, kutu un kasası, plaka baskül — crossed cables from a fuse box, the box is a flour crate, the plate a platform scale
    }

    static void Bolum6()
    {
        var b = YeniBolum(5, "Ayna",
            "Sayfada 24 m'lik boşluk var, kalem tutmaz. BEDEN aynayı çevirdikçe yansıyan ışık sayfada köprü olur: KAFA ışığa binsin, karşıda şaltere basıp BEDEN'in kapısını açsın.",
            new Vector3(998f, 1.2f, 0f), true, new Vector3(1004f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // Gölge yok, ışık var — No shadows, light only
        b.AynaBaslangic = -36f;

        // 2D: 24 m silgi izi (kalem tutmaz), varışta şalter ve çıkış — 24 m eraser strip (no pen), switch and exit at the end
        Kutu2D(t, "Zemin_Bas", 1000f, -0.5f, 8f, 1f, mKagitZemin);
        SilgiIzi(t, 1004f, 1028f, 14f);
        Kutu2D(t, "Zemin_Son", 1032f, -0.5f, 8f, 1f, mKagitZemin);          // 1028 .. 1036
        Salter(b, 1030.3f);
        Cikis(b, 1034.3f, out GameObject _);
        Tabela(t, "Işığa bin!\nBEDEN aynayı çevirdikçe ışık seni taşır", new Vector3(1009f, 5.5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "ŞALTER\nBEDEN'in kapısını açar", new Vector3(1030.3f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // 3D: fener, ayna, bölmeli oda; kapıyı KAFA'nın şalteri açar — lantern, mirror, partition; KAFA's switch opens the door
        Oda3D(t, new Vector3(1016f, 0f, 50f), new Vector2(40f, 20f));
        Kutu3D(t, "Bolme_A", new Vector3(1030f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(1030f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(1030f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 1030.8f;
        Cikis3D(b, new Vector3(1033f, 0f, 46f));

        var duzenek = new GameObject("AynaDuzenegi");
        duzenek.layer = d3;
        duzenek.transform.SetParent(t, false);
        var fener = new GameObject("Fener");
        fener.layer = d3;
        fener.transform.SetParent(duzenek.transform, false);
        fener.transform.position = new Vector3(1000.6f, 0f, 44f);
        Primitif(PrimitiveType.Cylinder, fener.transform, "Ayak", new Vector3(0f, 0.6f, 0f), new Vector3(0.25f, 0.6f, 0.25f), mMetal, d3);
        var govde = Primitif(PrimitiveType.Cylinder, fener.transform, "Govde", new Vector3(0f, 1.5f, 0f), new Vector3(0.7f, 0.45f, 0.7f), mMetal, d3);
        govde.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Primitif(PrimitiveType.Cylinder, fener.transform, "Cam", new Vector3(0.46f, 1.5f, 0f), new Vector3(0.6f, 0.02f, 0.6f), mIsik, d3)
            .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var kaynak = new GameObject("IsikAgzi").transform;
        kaynak.SetParent(fener.transform, false);
        kaynak.localPosition = new Vector3(0.5f, 1.5f, 0f);

        // Ayna: ayak sabit, cam döner (sağına/soluna sol tıkla) — Mirror: fixed stand, glass rotates (left-click its sides)
        Primitif(PrimitiveType.Cylinder, duzenek.transform, "AynaAyagi", new Vector3(1015f, 0.35f, 44f), new Vector3(0.3f, 0.35f, 0.3f), mMetal, d3);
        var ayna = new GameObject("Ayna");
        ayna.layer = d3;
        ayna.transform.SetParent(duzenek.transform, false);
        ayna.transform.position = new Vector3(1015f, 1.5f, 44f);
        var cerceve = Primitif(PrimitiveType.Cube, ayna.transform, "Cerceve", new Vector3(0f, 0f, -0.05f), new Vector3(2.4f, 1.8f, 0.1f), mAhsapKoyu, d3);
        var tik = cerceve.AddComponent<BoxCollider>(); // Tıklamayı çerçeve alır, biraz kalın: kolay isabet — Frame takes clicks; a bit thick for easy hits
        tik.size = new Vector3(1f, 1f, 4f);
        Primitif(PrimitiveType.Cube, ayna.transform, "Cam", new Vector3(0f, 0f, 0.03f), new Vector3(2.2f, 1.6f, 0.04f), mCam, d3);

        var ai = duzenek.AddComponent<AynaIsigi>();
        ai.Bolum = b;
        ai.Kaynak = kaynak;
        ai.Ayna = ayna.transform;
        ai.Malzeme = mIsik;
        ai.DuvarZ = 59.95f;

        Tabela(t, "AYNA: sağına tıkla sağa, soluna tıkla sola döner.\nIşık lekesi KAFA'nın köprüsü", new Vector3(1012f, 2.4f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        Tabela(t, "Kapıyı KAFA açar:\nkarşıdaki şaltere bassın", new Vector3(1033f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new KutuNet[0];
        AynaMutfakOdasi(b); // RevizeSahneKurucu.MutfakTelasi.cs: pastane mutfağı, pirinç fener, bakır aynalı tuvalet aynası, kiler kapısı — pastry kitchen, brass lantern, copper mirror, pantry door
    }

    static void Bolum7()
    {
        var b = YeniBolum(6, "Adacıklar",
            "20 m'lik boşluk: kenarlara kalemle köprü çizilir ama ortada kalem tutmaz. BEDEN kutuları ışığa dizsin, KAFA gölgelerden atlayarak geçsin.",
            new Vector3(1198f, 1.2f, 0f), true, new Vector3(1199f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: 20 m boşluk, ortası silgi izi — 20 m gap, eraser strip in the middle
        Kutu2D(t, "Zemin_Bas", 1203f, -0.5f, 14f, 1f, mKagitZemin);
        SilgiIzi(t, 1214.5f, 1225.5f, 14f);
        Kutu2D(t, "Zemin_Son", 1236f, -0.5f, 12f, 1f, mKagitZemin);         // 1230 .. 1242
        Cikis(b, 1239f, out GameObject _);
        Tabela(t, "Mürekkep sınırlı!\nOrtada kalem tutmaz, gölgelerden atla", new Vector3(1220f, 5.5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        Oda3D(t, new Vector3(1219f, 0f, 50f), new Vector2(46f, 20f));
        IsikSeridi(b, 1198f, 1241f);
        Cikis3D(b, new Vector3(1236f, 0f, 44f));
        b.Kutular = new[]
        {
            Kutu(new Vector3(1203f, 0.6f, 50f), "Kutu_B7a", b),
            Kutu(new Vector3(1206f, 0.6f, 46f), "Kutu_B7b", b),
        };
        AdacikMutfakOdasi(b); // RevizeSahneKurucu.MutfakTelasi.cs: manav günü, kutular meyve kasası, yazı kara tahtada — market day, the boxes are fruit crates
    }

    static void Bolum8()
    {
        var b = YeniBolum(7, "Çifte Sır",
            "Yer lav! İkiniz de kör yürüyorsunuz: köprüdeki sahte minderleri sadece KAFA, sayfadaki gizli uçan halıları sadece BEDEN görür. Birbirinize sırayla tarif edin.",
            new Vector3(1400f, 1.2f, 0f), true, new Vector3(1399f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: boşlukta gizli platformlar, kalem tutmaz — hidden platforms over the gap, no pen
        Kutu2D(t, "Zemin_Bas", 1401f, -0.5f, 10f, 1f, mKagitZemin);
        SilgiIzi(t, 1406f, 1432f, 14f);
        GizliPlatform(t, 1410f, 0.4f);
        GizliPlatform(t, 1415f, 1.4f);
        GizliPlatform(t, 1420f, 0.6f);
        GizliPlatform(t, 1425f, 1.6f);
        GizliPlatform(t, 1429.5f, 0.6f);
        Kutu2D(t, "Zemin_Son", 1438f, -0.5f, 12f, 1f, mKagitZemin);         // 1432 .. 1444
        Cikis(b, 1441f, out GameObject _);

        // 3D: iki zemin, arada 7 sıra cam, altında masa yok — 7 rows of glass, no desk below
        Kutu3D(t, "Zemin3D_Bas", new Vector3(1401f, -0.5f, 50f), new Vector3(10f, 1f, 12f), mZemin3D);
        Kutu3D(t, "Zemin3D_Son", new Vector3(1437.25f, -0.5f, 50f), new Vector3(13.5f, 1f, 12f), mZemin3D);
        var kopru = b.gameObject.AddComponent<CamKoprusu>();
        const int sira = 7;
        const float uzunluk = 3.5f;
        var parcalar = new CamParca[sira * 2];
        for (int i = 0; i < sira; i++)
        {
            float x = 1406f + uzunluk * 0.5f + uzunluk * i;
            for (int taraf = 0; taraf < 2; taraf++)
            {
                float z = taraf == 0 ? 52f : 48f;
                var cam = CamParcasi(t, $"Cam_{i}_{(taraf == 0 ? "Sol" : "Sag")}", new Vector3(x, -0.1f, z), new Vector3(uzunluk - 0.1f, 0.2f, 2.6f));
                var p = cam.AddComponent<CamParca>();
                p.Kopru = kopru;
                p.Index = i * 2 + taraf;
                p.Catlak = Catlak(t, new Vector3(x, 0f, z));
                parcalar[p.Index] = p;
            }
        }
        kopru.Parcalar = parcalar;
        Cikis3D(b, new Vector3(1440f, 0f, 50f));
        b.Kutular = new KutuNet[0];
        LavCocukOdasi(b); // RevizeSahneKurucu.CocukLav.cs: "yer lav!" odası — "floor is lava!" room
    }

    static void Bolum9()
    {
        var b = YeniBolum(8, "Kapı Bekçisi",
            "KAFA şalterde beklesin, BEDEN karton kalenin kapısından geçsin. Öbür tarafta cırt cırtlı topu duvardaki kalkan hedefe fırlatsın: top kalkana yapışır, sayfadaki kale burcu kalkar.",
            new Vector3(1598f, 1.2f, 0f), false, new Vector3(1599f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: şalter, duvar (hedef açar), 6 m boşluk, çıkış — switch, wall (target opens), 6 m gap, exit
        Kutu2D(t, "Zemin_Bas", 1609f, -0.5f, 26f, 1f, mKagitZemin);
        Salter(b, 1605f);
        var engel = Kutu2D(t, "Engel", 1614f, 4f, 1f, 8f, mEngel);
        Kutu2D(t, "Zemin_Son", 1634f, -0.5f, 12f, 1f, mKagitZemin);         // 1628 .. 1640
        Cikis(b, 1637f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };
        Tabela(t, "BEDEN geçene kadar\nşalterden inme!", new Vector3(1605f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // 3D: bölmeli oda; kutu kapının ardında, hedef yüksekte — box behind the door, target up high
        Oda3D(t, new Vector3(1615f, 0f, 50f), new Vector2(38f, 20f));
        Kutu3D(t, "Bolme_A", new Vector3(1606f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(1606f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(1606f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 1606.8f;
        Kutu3D(t, "HedefDuvari", new Vector3(1633.5f, 3f, 50f), new Vector3(1f, 10f, 20f), mDuvar3D);
        Hedef(b, new Vector3(1632.7f, 3.7f, 50f)); // Tavan 5 m: hedef hâlâ yüksekte ama tavanın altında — 5 m ceiling: still high, but under it
        Cikis3D(b, new Vector3(1626f, 0f, 44f));
        Tabela(t, "Hedef yüksekte: E'yi uzun bas,\nyukarı nişan al", new Vector3(1620f, 2.2f, 59.84f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[] { Kutu(new Vector3(1612f, 0.6f, 50f), "Kutu_B9", b) };
        KaleCocukOdasi(b, kapi3.transform); // RevizeSahneKurucu.CocukKale.cs: karton kale oyunu — cardboard castle game
    }

    // Zaman bölümü: sahnede x 2000'de ama Son Sayfa'dan önce oynanır (sıra numarayla) — Time level: at x 2000, played before Last Page
    static void BolumZaman()
    {
        var b = YeniBolum(9, "Zaman",
            "Sayfada koşturan kızgın çalar saatler ve inip çıkan çark platformları var, kalem tutmaz. BEDEN duvardaki guguklu saate tıklayınca sayfada zaman 4 saniye durur: KAFA \"şimdi!\" desin, BEDEN durdursun.",
            new Vector3(1998f, 1.2f, 0f), true, new Vector3(1999f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // Gölge yok — No shadows
        var mSilgiT = Mat("2D_SilgiTehlike", new Color32(240, 128, 150, 255), false, 0.3f);
        const float periyot = 4f;

        // 2D: silgi koridoru, inip çıkan platformlu boşluk — eraser corridor, gap with rising/falling platforms
        Kutu2D(t, "Zemin_Bas", 2009f, -0.5f, 26f, 1f, mKagitZemin);
        SilgiIzi(t, 2008f, 2036f, 14f);                                     // Kalemle hile yok — No pen cheating
        ZamanSilgisi(b, "Silgi_1", 2015f, 4.5f, 1.7f, 0f, mSilgiT);
        ZamanSilgisi(b, "Silgi_2", 2015f, 4.5f, 2.3f, 0.5f, mSilgiT);
        ZamanPlatformu(b, "Platform_1", 2025f, periyot, 0.00f);
        ZamanPlatformu(b, "Platform_2", 2029f, periyot, 0.06f);
        ZamanPlatformu(b, "Platform_3", 2033f, periyot, 0.12f);
        Kutu2D(t, "Zemin_Son", 2041f, -0.5f, 10f, 1f, mKagitZemin);         // 2036 .. 2046
        Cikis(b, 2042.5f, out GameObject _);
        Tabela(t, "Çalar saatler çok hızlı!\nBEDEN saati durdursun, üstünden atla", new Vector3(2015f, 5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Platformlar en tepedeyken:\n\"ŞİMDİ!\"", new Vector3(2029f, 6f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        Oda3D(t, new Vector3(2018f, 0f, 50f), new Vector2(44f, 20f));
        Cikis3D(b, new Vector3(2034f, 0f, 44f));

        var saat = new GameObject("Saat");
        saat.layer = d3;
        saat.transform.SetParent(t, false);
        saat.transform.position = new Vector3(2020f, 2.2f, 59.55f); // Guguklu saatin kadranı: sarkaç altına sığsın diye yüksekte — the cuckoo clock's dial: raised so the pendulum fits below
        var tik = saat.AddComponent<BoxCollider>();
        tik.center = new Vector3(0f, 0f, -0.4f);
        tik.size = new Vector3(2.8f, 2.8f, 1.2f);
        var cerceve = Primitif(PrimitiveType.Cylinder, saat.transform, "Cerceve", new Vector3(0f, 0f, 0.05f), new Vector3(2.7f, 0.06f, 2.7f), mAhsapKoyu, d3);
        cerceve.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var kadran = Primitif(PrimitiveType.Cylinder, saat.transform, "Kadran", new Vector3(0f, 0f, -0.05f), new Vector3(2.4f, 0.05f, 2.4f), mKagitZemin, d3);
        kadran.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        for (int i = 0; i < 12; i++)
        {
            float a = i * 30f * Mathf.Deg2Rad;
            bool tepe = i == 0;
            Primitif(PrimitiveType.Cube, saat.transform, tepe ? "Tepe" : "Cizgi", new Vector3(Mathf.Sin(a) * 0.98f, Mathf.Cos(a) * 0.98f, -0.12f),
                    tepe ? new Vector3(0.2f, 0.3f, 0.04f) : new Vector3(0.06f, 0.16f, 0.03f), tepe ? mSalter : mMurekkep, d3)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -i * 30f);
        }
        var pivot = new GameObject("YelkovanPivot").transform;
        pivot.SetParent(saat.transform, false);
        pivot.localPosition = new Vector3(0f, 0f, -0.14f);
        Primitif(PrimitiveType.Cube, pivot, "Yelkovan", new Vector3(0f, 0.42f, 0f), new Vector3(0.08f, 0.9f, 0.03f), mMurekkep, d3);
        Primitif(PrimitiveType.Cylinder, saat.transform, "Gobek", new Vector3(0f, 0f, -0.16f), new Vector3(0.16f, 0.03f, 0.16f), mMetal, d3)
            .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var zs = saat.AddComponent<ZamanSaati>();
        zs.Bolum = b;
        zs.Yelkovan = pivot;
        zs.Kadran = kadran.GetComponent<Renderer>();
        zs.Periyot = periyot;
        zs.TepeFazi = 0.25f - 0.06f; // Ortadaki platform tepedeyken yelkovan sarı çizgide — Clock hand on the yellow line when the middle platform peaks

        Tabela(t, "SAAT: tıkla, sayfada zaman 4 saniye durur.\nYelkovan sarı çizgideyken\nplatformlar tepede: \"ŞİMDİ!\"", new Vector3(2007f, 2.5f, 59.84f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new KutuNet[0];
        ZamanCocukOdasi(b, saat.transform); // RevizeSahneKurucu.CocukZaman.cs: uyku vakti yatak odası — bedtime bedroom
    }

    /// <summary>Zaman bölümü: ileri geri koşan, değince başa gönderen silgi — Patrolling eraser that sends you back on touch</summary>
    static void ZamanSilgisi(Bolum b, string ad, float merkezX, float genlik, float periyot, float faz, Material m)
    {
        var go = Kutu2D(b.transform, ad, merkezX, 0.7f, 1.2f, 1.4f, m);
        go.GetComponent<BoxCollider2D>().isTrigger = true;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        go.AddComponent<Tehlike2D>();
        var zh = go.AddComponent<ZamanHareketli>();
        zh.Bolum = b;
        zh.Merkez = new Vector2(merkezX, 0.7f);
        zh.Genlik = new Vector2(genlik, 0f);
        zh.Periyot = periyot;
        zh.Faz = faz;
    }

    /// <summary>Zaman bölümü: inip çıkan tek yönlü platform (üstü y -12 .. +2) — One-way moving platform (top y -12 .. +2)</summary>
    static void ZamanPlatformu(Bolum b, string ad, float x, float periyot, float faz)
    {
        const float kalinlik = 0.6f;
        var go = Kutu2D(b.transform, ad, x, -5f - kalinlik / 2f, 2.4f, kalinlik, mMurekkep);
        go.GetComponent<BoxCollider2D>().usedByEffector = true;
        var ef = go.AddComponent<PlatformEffector2D>();
        ef.useOneWay = true;
        ef.surfaceArc = 150f;
        ef.useSideFriction = false;
        ef.useSideBounce = false;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        go.AddComponent<GolgePlatform>();
        var zh = go.AddComponent<ZamanHareketli>();
        zh.Bolum = b;
        zh.Merkez = new Vector2(x, -5f - kalinlik / 2f);
        zh.Genlik = new Vector2(0f, 7f);
        zh.Periyot = periyot;
        zh.Faz = faz;
    }

    // Mıknatıs: BEDEN mıknatısı yaklaştırınca demir platformlar kayar; x 2200, Son Sayfa'dan önce — Magnet level at x 2200
    static void BolumMiknatis()
    {
        var b = YeniBolum(10, "Mıknatıs",
            "Sayfada iki demir platform var, kalem tutmaz. BEDEN at nalı mıknatısı tutup arka duvardaki demir çite yaklaştırsın: platform peşinden kayar ve KAFA'yı taşır. Mıknatıs uzaklaşınca platform olduğu yerde kalır.",
            new Vector3(2198f, 1.2f, 0f), true, new Vector3(2200f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // Gölge yok: mıknatıs bir kutu, gölgesi sayfaya düşmesin — No shadows: the magnet is a box
        var mDemir = Mat("2D_Demir", new Color32(120, 128, 142, 255), false, 0.55f);
        var mRay = Mat("2D_Ray", new Color32(90, 96, 110, 255));
        var mMiknatis = Mat("3D_Miknatis", new Color32(222, 52, 52, 255), false, 0.35f);
        var mGumus = Mat("3D_Gumus", new Color32(205, 210, 220, 255), false, 0.7f);
        const float kal = 0.6f;
        float yA = 0f - kal / 2f, yB = 1.6f - kal / 2f; // Platform üstleri: y 0 ve y 1,6 — platform tops
        b.DemirBaslangic = new Vector2(2206.5f, 2219f);

        // 2D: 28 m silgi izi, iki raylı demir platform, yüksek varış — 28 m eraser strip, two railed iron platforms, high goal
        Kutu2D(t, "Zemin_Bas", 2200.5f, -0.5f, 9f, 1f, mKagitZemin);
        SilgiIzi(t, 2205f, 2233f, 14f);
        Kutu2D(t, "Zemin_Son", 2237f, 0.55f, 8f, 2.1f, mKagitZemin);        // 2233 .. 2241, üstü y = 1,6 — top y = 1.6
        Cikis(b, 2239f, 1.6f, out GameObject _);
        var ray1 = Kutu2D(t, "Ray_1", 2211.75f, yA - 0.45f, 13.5f, 0.08f, mRay);
        ray1.GetComponent<BoxCollider2D>().enabled = false;
        var ray2 = Kutu2D(t, "Ray_2", 2225.25f, yB - 0.45f, 15.5f, 0.08f, mRay);
        ray2.GetComponent<BoxCollider2D>().enabled = false;
        var p1 = DemirPlatform(t, "Demir_1", b.DemirBaslangic.x, yA, kal, mDemir);
        var p2 = DemirPlatform(t, "Demir_2", b.DemirBaslangic.y, yB, kal, mDemir);
        Tabela(t, "Demir platformlar mıknatısı izler.\nBEDEN mıknatısı duvara yaklaştırsın", new Vector3(2214f, 6f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Birinciden ikinciye zıpla!", new Vector3(2218f, 3.6f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // 3D: duvarda demir şerit, ortada kitaplık: mıknatısı duvardan ayırmak gerek — bookshelf forces the magnet off the wall
        Oda3D(t, new Vector3(2218f, 0f, 50f), new Vector2(44f, 20f));
        var serit = Kutu3D(t, "DemirSerit", new Vector3(2219f, 0.9f, 59.92f), new Vector3(28f, 1.2f, 0.06f), mMetal);
        Object.DestroyImmediate(serit.GetComponent<Collider>());
        Kutu3D(t, "Kitaplik", new Vector3(2218f, 1.5f, 57.4f), new Vector3(1.4f, 3f, 5.2f), mAhsapKoyu);  // z 54,8 .. 60
        Cikis3D(b, new Vector3(2236f, 0f, 44f));
        Tabela(t, "MIKNATIS: tut, demir çite yaklaştır.\nDemir platformlar peşinden gelir", new Vector3(2207f, 2.4f, 59.88f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);

        var miknatis = Kutu(new Vector3(2203f, 0.6f, 52f), "Miknatis", b);
        foreach (Transform c in miknatis.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(c.gameObject);
        Primitif(PrimitiveType.Cube, miknatis.transform, "Govde", new Vector3(0f, -0.15f, 0f), new Vector3(1f, 0.7f, 1f), mMiknatis, d3);
        Primitif(PrimitiveType.Cube, miknatis.transform, "KutupN", new Vector3(-0.32f, 0.32f, 0f), new Vector3(0.34f, 0.3f, 1f), mGumus, d3);
        Primitif(PrimitiveType.Cube, miknatis.transform, "KutupS", new Vector3(0.32f, 0.32f, 0f), new Vector3(0.34f, 0.3f, 1f), mGumus, d3);
        var gy = miknatis.GetComponent<GolgeYansitici>();
        if (gy != null) Object.DestroyImmediate(gy);
        b.Kutular = new[] { miknatis };

        var alan = b.gameObject.AddComponent<MiknatisAlani>();
        alan.Bolum = b;
        alan.Miknatis = miknatis;
        alan.Platformlar = new[] { p1, p2 };
        alan.Raylar = new[] { new Vector2(2206.5f, 2217f), new Vector2(2219f, 2231.5f) };
        alan.PlatformY = new[] { yA, yB };
        alan.DuvarSeridi = serit.GetComponent<Renderer>();
        MiknatisBahce(b, miknatis, serit.transform); // RevizeSahneKurucu.BahceMiknatis.cs: bahçıvanın demir köşesi — the gardener's iron corner
    }

    /// <summary>Mıknatıs bölümü: rayında kayan tek yönlü demir platform — One-way iron platform sliding on its rail</summary>
    static Rigidbody2D DemirPlatform(Transform t, string ad, float x, float y, float kal, Material m)
    {
        var go = Kutu2D(t, ad, x, y, 3f, kal, m);
        go.GetComponent<BoxCollider2D>().usedByEffector = true;
        var ef = go.AddComponent<PlatformEffector2D>();
        ef.useOneWay = true;
        ef.surfaceArc = 150f;
        ef.useSideFriction = false;
        ef.useSideBounce = false;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        go.AddComponent<GolgePlatform>();
        for (int i = -1; i <= 1; i++)
            Primitif(PrimitiveType.Sphere, go.transform, "Percin", new Vector3(i * 0.3f, 0f, -0.52f), new Vector3(0.05f, 0.25f, 0.05f), mMetal, d2);
        return rb;
    }

    // Karanlık Sayfa: KAFA sadece BEDEN'in fenerinin aydınlattığını görür; x 2400 — Dark Page: KAFA sees only BEDEN's lantern light
    static void BolumKaranlik()
    {
        var b = YeniBolum(11, "Karanlık Sayfa",
            "Bahçede gece oldu, sayfa karanlık. BEDEN nereye bakarsa feneri orayı aydınlatır; KAFA taşları ve kirpileri sadece ışıkta görür. Çalı ve bahçe dolabı ışığı keser: BEDEN yer değiştirsin, KAFA \"biraz sağa!\" desin.",
            new Vector3(2398f, 1.2f, 0f), true, new Vector3(2400f, 1.1f, 46f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;
        var mKaranlik = Mat("2D_Karanlik", new Color32(16, 17, 24, 255), true);
        var mSilgiT = Mat("2D_SilgiTehlike", new Color32(240, 128, 150, 255), false, 0.3f);
        var gizli = new List<GameObject>();

        // 2D: aydınlık başlangıç, karanlıkta 5 basamak taşı, iki silgili zemin — lit start, 5 stepping stones in the dark, two eraser floors
        Kutu2D(t, "Zemin_Bas", 2400f, -0.5f, 8f, 1f, mKagitZemin);
        var karanlik = Primitif(PrimitiveType.Quad, t, "KaranlikPerde", new Vector3(2424f, 2f, 1.6f), new Vector3(40f, 30f, 1f), mKaranlik, d2);
        karanlik.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var yasak = new GameObject("KalemYasak");                          // Kalemle köprü yok (karanlık: görseli yok) — No pen bridges (no visual: it's dark)
        yasak.layer = d2;
        yasak.transform.SetParent(t, false);
        yasak.transform.position = new Vector3(2424f, 7f, 0f);
        var yc = yasak.AddComponent<BoxCollider2D>();
        yc.isTrigger = true;
        yc.size = new Vector2(40f, 14f);
        yasak.AddComponent<KalemYasak>();
        float[][] taslar = { new[] { 2407f, 0.6f }, new[] { 2411.5f, 1.6f }, new[] { 2416f, 0.8f }, new[] { 2420.5f, 2.2f }, new[] { 2425f, 1.0f } };
        for (int i = 0; i < taslar.Length; i++)
            gizli.Add(Kutu2D(t, "Zemin_Tas" + (i + 1), taslar[i][0], taslar[i][1] - 0.25f, 2.2f, 0.5f, mKagitZemin));
        gizli.Add(Kutu2D(t, "Zemin_Son", 2436f, -0.5f, 16f, 1f, mKagitZemin));   // 2428 .. 2444
        foreach (float sx in new[] { 2431f, 2435f })
        {
            var sg = Kutu2D(t, "Silgi", sx, 0.6f, 1.2f, 1.2f, mSilgiT);
            sg.GetComponent<BoxCollider2D>().isTrigger = true;
            sg.AddComponent<Tehlike2D>();
            gizli.Add(sg);
        }
        Cikis(b, 2441f, out GameObject _);
        Tabela(t, "Karanlık! BEDEN'in feneri\nnereye bakarsa orası görünür", new Vector3(2400f, 4.5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        // 3D: ışığı kesen iki dolap — two cabinets block the light
        Oda3D(t, new Vector3(2420f, 0f, 50f), new Vector2(48f, 20f));
        Kutu3D(t, "Dolap_1", new Vector3(2414f, 1.4f, 55.5f), new Vector3(2.4f, 2.8f, 1.6f), mAhsapKoyu);
        Kutu3D(t, "Dolap_2", new Vector3(2430f, 1.4f, 55.5f), new Vector3(2.4f, 2.8f, 1.6f), mAhsapKoyu);
        Cikis3D(b, new Vector3(2440f, 0f, 44f));
        Tabela(t, "KAFA'nın sayfası karanlık: fenerin onun gözü.\nÇalı ve dolap ışığı keser", new Vector3(2404f, 2.4f, 59.95f), Quaternion.identity, 0.05f, new Color32(240, 230, 200, 255), d3); // Gece çitinde açık renk — light text on the night hedge
        b.Kutular = new KutuNet[0];

        var ks = b.gameObject.AddComponent<KaranlikSayfa>();
        ks.Bolum = b;
        ks.Gizliler = gizli.ToArray();
        ks.Sayfa = new Rect(2402f, -2f, 44f, 16f);
        KaranlikBahce(b); // RevizeSahneKurucu.BahceGece.cs: gece bahçesi — night garden
    }

    // Sessiz Bölüm: gürültü ölçeği dolarsa bekçi uyanır, KAFA başa döner; x 2600 — Quiet level: guard wakes if noise meter fills
    static void BolumSessiz()
    {
        var b = YeniBolum(12, "Sessiz Bölüm",
            "Sayfada bir baykuş bekçi uyuyor. Yüksek sesle konuşmak, normal yürümek, art arda zıplamak, kutu fırlatmak ya da düşürmek gürültü ölçeğini doldurur. Shift'e basılı tutup yavaş ve sessiz yürüyün, fısıldaşın. Bekçi uyanırsa ikiniz de başa dönersiniz. BEDEN kutuyu sessizce plakaya taşısın.",
            new Vector3(2598f, 1.2f, 0f), false, new Vector3(2600f, 1.1f, 48f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;
        var mBekci = Mat("2D_Bekci", new Color32(34, 36, 52, 255), false, 0.2f);
        var mGoz = Mat("2D_BekciGoz", new Color32(245, 242, 232, 255), true);
        var mBebek = Mat("2D_BekciBebek", new Color32(20, 20, 26, 255), true);
        var mMetreArka = Mat("Metre_Arka", new Color32(40, 42, 50, 255), true);
        var mMetre = Mat("Metre_Dolu", new Color32(80, 214, 120, 255), true);

        // 2D: plakayla kalkan duvar, 4 m boşluk (kalem serbest: sessiz çözüm) — 4 m gap; pen allowed as the quiet solution
        Kutu2D(t, "Zemin_A", 2612f, -0.5f, 32f, 1f, mKagitZemin);
        var engel = Kutu2D(t, "Engel", 2610f, 3f, 1f, 6f, mEngel);
        Kutu2D(t, "Zemin_B", 2639f, -0.5f, 14f, 1f, mKagitZemin);           // 2632 .. 2646
        Cikis(b, 2643f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };
        Tabela(t, "ŞŞŞT! Baykuş uyuyor.\nShift ile yavaş yürü", new Vector3(2603f, 5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Bu duvarı BEDEN kaldırır\n(odadaki sarı plaka)", new Vector3(2613.5f, 6.6f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        var bekci = new GameObject("Bekci");
        bekci.layer = d2;
        bekci.transform.SetParent(t, false);
        bekci.transform.position = new Vector3(2621f, 6.8f, 0.6f);
        Primitif(PrimitiveType.Sphere, bekci.transform, "Govde", Vector3.zero, new Vector3(4.2f, 3f, 1f), mBekci, d2);
        Transform kapakSol = null, kapakSag = null;
        var bebekler = new List<Renderer>();
        foreach (int k in new[] { -1, 1 })
        {
            Primitif(PrimitiveType.Sphere, bekci.transform, "Goz", new Vector3(k * 0.85f, 0.35f, -0.45f), new Vector3(0.95f, 0.95f, 0.3f), mGoz, d2);
            bebekler.Add(Primitif(PrimitiveType.Sphere, bekci.transform, "Gozbebek", new Vector3(k * 0.85f, 0.3f, -0.62f), new Vector3(0.38f, 0.38f, 0.12f), mBebek, d2).GetComponent<Renderer>());
            var kapak = Primitif(PrimitiveType.Cube, bekci.transform, "GozKapagi", new Vector3(k * 0.85f, 0.35f, -0.72f), new Vector3(1.05f, 1.0f, 0.08f), mBekci, d2).transform;
            if (k < 0) kapakSol = kapak; else kapakSag = kapak;
        }
        Tabela(t, "z z z", new Vector3(2623.5f, 9.2f, 0.2f), Quaternion.identity, 0.06f, new Color32(90, 96, 120, 255), d2);
        var metre2 = Metre(t, "Metre2D", new Vector3(2621f, 4.6f, 0.2f), new Vector3(3.4f, 0.3f, 0.2f), mMetreArka, mMetre, d2, out Renderer dolu2);

        // 3D: alçak duvar; üstünden zıplamak gürültü, etrafından dolaş — jumping the low wall is noisy, go around
        Oda3D(t, new Vector3(2620f, 0f, 50f), new Vector2(52f, 20f));
        Kutu3D(t, "AlcakDuvar", new Vector3(2620f, 0.5f, 48f), new Vector3(1f, 1f, 16f), mDuvar3D); // z 40 .. 56, geçit 56 .. 60 — passage 56 .. 60
        Plaka(b, new Vector3(2638f, 0f, 53f));
        Cikis3D(b, new Vector3(2642f, 0f, 44f));
        var metre3 = Metre(t, "Metre3D", new Vector3(2610f, 2.35f, 59.84f), new Vector3(5f, 0.35f, 0.05f), mMetreArka, mMetre, d3, out Renderer dolu3);
        Tabela(t, "GÜRÜLTÜ: dolarsa bekçi uyanır\nShift ile yavaş yürü, fısılda", new Vector3(2610f, 1.7f, 59.87f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3); // Panonun önünde — in front of the board
        b.Kutular = new[] { Kutu(new Vector3(2600f, 0.6f, 45f), "Kutu_Sessiz", b) };

        var sb = b.gameObject.AddComponent<SessizBekci>();
        sb.Bolum = b;
        sb.GozKapagiSol = kapakSol;
        sb.GozKapagiSag = kapakSag;
        sb.Gozbebekleri = bebekler.ToArray();
        sb.Metre2D = metre2;
        sb.Metre3D = metre3;
        sb.MetreGorselleri = new[] { dolu2, dolu3 };
        SessizBahce(b, bekci, kapakSol, kapakSag); // RevizeSahneKurucu.Bahce.cs: uyuyan bahçe ve dalda baykuş — sleeping garden, owl on a branch
    }

    /// <summary>Dolum çubuğu: iç çubuk x ölçeğiyle dolar (yerel x -0,5 .. 0,5) — Fill bar; inner bar scales on x</summary>
    static Transform Metre(Transform t, string ad, Vector3 konum, Vector3 boyut, Material arka, Material dolu, int katman, out Renderer doluR)
    {
        var kok = new GameObject(ad);
        kok.layer = katman;
        kok.transform.SetParent(t, false);
        kok.transform.position = konum;
        kok.transform.localScale = boyut;
        Primitif(PrimitiveType.Cube, kok.transform, "Arka", Vector3.zero, Vector3.one, arka, katman);
        var d = Primitif(PrimitiveType.Cube, kok.transform, "Dolu", new Vector3(-0.5f, 0f, -0.6f), new Vector3(0.001f, 0.8f, 1.2f), dolu, katman);
        doluR = d.GetComponent<Renderer>();
        return d.transform;
    }

    static void Bolum10()
    {
        var b = YeniBolum(Ayar.SonSayfa, "Son Sayfa",
            "Hepsi bir arada: gölge basamağı, şalter, plaka ve gizli platformlar. Yarı yolda mor takas noktalarına ikiniz aynı anda basın: roller değişir.",
            new Vector3(1798f, 1.2f, 0f), false, new Vector3(1799f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // Son Sayfa 2D: gölge basamağı, şalter, kırmızı duvar (plaka açar), gizli platformlu boşluk — Last Page 2D layout
        Kutu2D(t, "Zemin_Bas", 1811f, -0.5f, 30f, 1f, mKagitZemin);
        Kutu2D(t, "Duvar", 1806f, 1.8f, 1f, 3.6f, mEngel);
        SilgiIzi(t, 1800f, 1812f, 12f);
        Salter(b, 1816f);
        var engel = Kutu2D(t, "Engel", 1822f, 4f, 1f, 8f, mEngel);
        SilgiIzi(t, 1826f, 1840f, 14f);
        GizliPlatform(t, 1829f, 0.6f);
        GizliPlatform(t, 1833.5f, 1.4f);
        GizliPlatform(t, 1837.5f, 0.6f);
        Kutu2D(t, "Zemin_Son", 1846f, -0.5f, 12f, 1f, mKagitZemin);         // 1840 .. 1852
        Cikis(b, 1849f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };

        // 3D: şeritli ön oda, şalter kapısı, plakalı arka oda — striped front room, switch door, plate back room
        Oda3D(t, new Vector3(1818f, 0f, 50f), new Vector2(44f, 20f));
        IsikSeridi(b, 1797f, 1812f);
        Kutu3D(t, "Bolme_A", new Vector3(1813f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(1813f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(1813f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 1813.8f;
        Plaka(b, new Vector3(1830f, 0f, 50f));
        Cikis3D(b, new Vector3(1836f, 0f, 44f));
        // Takas olmadan çıkış sayılmaz; kalan yarıda gizli platformları öbür oyuncu görür — Exit needs the swap; then the other player sees hidden platforms
        TakasKur(b, 1819f, new Vector3(1822f, 0f, 54f));
        b.Kutular = new[]
        {
            Kutu(new Vector3(1800f, 0.6f, 50f), "Kutu_B10a", b),
            Kutu(new Vector3(1803f, 0.6f, 46f), "Kutu_B10b", b),
            Kutu(new Vector3(1820f, 0.6f, 46f), "Kutu_B10c", b),
        };
    }

    /// <summary>Rol değiştirme kapısı: ikisi aynı anda üstündeyken roller yer değiştirir — Role swap gate: roles swap when both stand on it</summary>
    static void TakasKur(Bolum b, float x2D, Vector3 konum3D)
    {
        var mTakas = Mat("Takas", new Color32(197, 139, 255, 255), true);
        var s = new GameObject("Takas2D");
        s.layer = d2;
        s.transform.SetParent(b.transform, false);
        s.transform.position = new Vector3(x2D, 0f, 0f);
        var t1 = Primitif(PrimitiveType.Cube, s.transform, "Taban", new Vector3(0f, 0.06f, 0f), new Vector3(2.2f, 0.12f, 1.4f), mTakas, d2);
        var t2 = Primitif(PrimitiveType.Cube, s.transform, "Sutun_Sol", new Vector3(-1.05f, 1.2f, 0.3f), new Vector3(0.12f, 2.4f, 0.12f), mTakas, d2);
        var t3 = Primitif(PrimitiveType.Cube, s.transform, "Sutun_Sag", new Vector3(1.05f, 1.2f, 0.3f), new Vector3(0.12f, 2.4f, 0.12f), mTakas, d2);
        var t4 = Primitif(PrimitiveType.Cube, s.transform, "Ust", new Vector3(0f, 2.4f, 0.3f), new Vector3(2.22f, 0.12f, 0.12f), mTakas, d2);
        var g2 = s.AddComponent<TakasNoktasi>();
        g2.Bolum = b; g2.Taraf = Rol.Kafa;
        g2.Parcalar = new Renderer[] { t1.GetComponent<Renderer>(), t2.GetComponent<Renderer>(), t3.GetComponent<Renderer>(), t4.GetComponent<Renderer>() };
        Tabela(b.transform, "TAKAS\nikiniz aynı anda basın: roller değişir", new Vector3(x2D, 3.3f, -0.4f), Quaternion.identity, 0.045f, new Color32(150, 80, 220, 255), d2);
        b.Takas2D = s.transform;

        var o = new GameObject("Takas3D");
        o.layer = d3;
        o.transform.SetParent(b.transform, false);
        o.transform.position = konum3D;
        var disk = Primitif(PrimitiveType.Cylinder, o.transform, "Zemin", new Vector3(0f, 0.02f, 0f), new Vector3(3f, 0.02f, 3f), mTakas, d3);
        disk.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var halka = new GameObject("Halka");
        halka.layer = d3;
        halka.transform.SetParent(o.transform, false);
        var rs = new System.Collections.Generic.List<Renderer> { disk.GetComponent<Renderer>() };
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI / 2f;
            var c = Primitif(PrimitiveType.Cube, halka.transform, "Cubuk" + i, new Vector3(Mathf.Cos(a) * 1.4f, 0.9f, Mathf.Sin(a) * 1.4f), new Vector3(0.14f, 1.8f, 0.14f), mTakas, d3);
            rs.Add(c.GetComponent<Renderer>());
        }
        var g3 = o.AddComponent<TakasNoktasi>();
        g3.Bolum = b; g3.Taraf = Rol.Beden; g3.Parcalar = rs.ToArray(); g3.Halka = halka.transform;
        Tabela(b.transform, "TAKAS: KAFA sayfadaki mor kapıdayken\nikiniz aynı anda basın, roller değişir", new Vector3(konum3D.x, 2.2f, 59.95f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d3);
        b.Takas3D = o.transform;
        b.Takas3DBoyut = new Vector3(3f, 4f, 3f);
        b.TakasGerekli = true;
    }

    /// <summary>Odanın zeminindeki ışıklı şerit: gölgeler buradan sayfaya düşer — Floor light strip that casts shadows onto the page</summary>
    static void IsikSeridi(Bolum b, float xMin, float xMax)
    {
        float zMin = b.GolgeZMin, zMax = Mathf.Min(b.GolgeZMax, 59.9f);
        if (b.GolgeZMax < 59f) zMax = b.GolgeZMax;
        var s = Primitif(PrimitiveType.Cube, b.transform, "IsikSeridi",
            new Vector3((xMin + xMax) / 2f, 0.012f, (zMin + zMax) / 2f), new Vector3(xMax - xMin, 0.02f, zMax - zMin), mIsik, d3);
        s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        s.AddComponent<SeritParla>();
        if (b.GolgeZMax < 59f)
        {
            s.transform.localScale = new Vector3(xMax - xMin, 0.02f, 0.15f);
            s.transform.position = new Vector3((xMin + xMax) / 2f, 0.05f, zMin);
            var s2 = Primitif(PrimitiveType.Cube, b.transform, "IsikSeridi2",
                new Vector3((xMin + xMax) / 2f, 0.05f, zMax), new Vector3(xMax - xMin, 0.02f, 0.15f), mIsik, d3);
            s2.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            s2.AddComponent<SeritParla>();
        }
    }

    // 3D çevre: odalar dev bir çalışma masasının üstünde — 3D setting: rooms sit on a giant desk
    static void Ortam()
    {
        var kok = new GameObject("Ortam");
        var t = kok.transform;

        // Masalar arası boşluk 2. bölümün cam köprüsünün altı: düşen düşer — Gap under level 2's glass bridge: you fall
        Kutu3D(t, "Masa_A", new Vector3(83f, -2.5f, 62.5f), new Vector3(246f, 3f, 75f), mMasa);     // x -40 .. 206
        Kutu3D(t, "Masa_B", new Vector3(819f, -2.5f, 62.5f), new Vector3(1170f, 3f, 75f), mMasa);   // x 234 .. 1404
        Kutu3D(t, "Masa_C", new Vector3(2561f, -2.5f, 62.5f), new Vector3(2258f, 3f, 75f), mMasa);   // x 1432 .. 3690 (arası 8. bölüm camları, sonu banyo — gap is level 8 glass, ends at bathroom)

        // Oda kabuğu; x -200 .. 3800 (banyo x 2800 .. 3650) — Room shell; bathroom at x 2800 .. 3650
        var hali = Kutu3D(t, "Hali", new Vector3(1800f, -61f, 75f), new Vector3(4000f, 2f, 350f), mHali);
        Kutu3D(t, "Duvar_Arka", new Vector3(1800f, 30f, 250f), new Vector3(4000f, 180f, 2f), mOdaDuvar);
        Kutu3D(t, "Duvar_On", new Vector3(1800f, 30f, -100f), new Vector3(4000f, 180f, 2f), mOdaDuvar);
        Kutu3D(t, "Duvar_Sol", new Vector3(-200f, 30f, 75f), new Vector3(2f, 180f, 350f), mOdaDuvar);
        Kutu3D(t, "Duvar_Sag", new Vector3(3800f, 30f, 75f), new Vector3(2f, 180f, 350f), mOdaDuvar);
        Kutu3D(t, "Tavan", new Vector3(1800f, 121f, 75f), new Vector3(4000f, 2f, 350f), mTavan);
        for (int i = 0; i < 18; i++)
        {
            float x = 20f + i * 210f;
            Kutu3D(t, "Pencere", new Vector3(x, 40f, 248.8f), new Vector3(110f, 70f, 0.5f), mPencere);
            Kutu3D(t, "PencereCerceveY", new Vector3(x, 40f, 248.5f), new Vector3(3f, 72f, 1f), mMasa);
            Kutu3D(t, "PencereCerceveX", new Vector3(x, 40f, 248.5f), new Vector3(112f, 3f, 1f), mMasa);
        }
        foreach (var c in kok.GetComponentsInChildren<Renderer>()) c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        hali.GetComponent<Renderer>().receiveShadows = false;

        // 1. bölüm: lamba ışığı şeride düşer, arkada dev defter — Level 1: lamp lights the strip, giant notebook behind
        Lamba(t, new Vector3(15f, -1f, 65f), new Vector3(15f, 0f, 58f));
        Esya(t, "Kitaplar", new Vector3(-14f, -1f, 50f), 6.4f, 25f);
        Esya(t, "Kupa", new Vector3(54f, -1f, 57f), 7f, -30f);
        Esya(t, "Kalem", new Vector3(22f, -1f, 71f), 0f, 12f, 24f);
        Esya(t, "Silgi", new Vector3(52f, -1f, 41f), 0f, 35f, 6f);
        Esya(t, "Defter", new Vector3(20f, -1f, 84f), 20f, 0f, 0f, Vector3.forward);

        Esya(t, "Kupa", new Vector3(192f, -1f, 40f), 7f, 60f);
        Esya(t, "Kalem", new Vector3(186f, -1f, 64f), 0f, -20f, 24f);
        Esya(t, "Kitaplar", new Vector3(252f, -1f, 64f), 6.4f, -15f);
        Esya(t, "Silgi", new Vector3(250f, -1f, 42f), 0f, 70f, 6f);
        Esya(t, "Defter", new Vector3(190f, -1f, 88f), 22f, 0f, 0f, Vector3.forward);

        Lamba(t, new Vector3(405f, -1f, 65f), new Vector3(405f, 0f, 58f));
        Esya(t, "Kitaplar", new Vector3(434f, -1f, 62f), 6.4f, 10f);
        Esya(t, "Kupa", new Vector3(390f, -1f, 42f), 7f, 0f);
        Esya(t, "Cetvel", new Vector3(418f, -1f, 72f), 0f, 5f, 40f);
        Esya(t, "Defter", new Vector3(412f, -1f, 84f), 20f, 0f, 0f, Vector3.forward);

        Lamba(t, new Vector3(612f, -1f, 65f), new Vector3(612f, 0f, 58f));
        Esya(t, "Kitaplar", new Vector3(586f, -1f, 52f), 6.4f, -20f);
        Esya(t, "Defter", new Vector3(612f, -1f, 84f), 20f, 0f, 0f, Vector3.forward);
        Esya(t, "Kupa", new Vector3(790f, -1f, 44f), 7f, 40f);
        Esya(t, "Cetvel", new Vector3(818f, -1f, 70f), 0f, -8f, 40f);
        Esya(t, "Silgi", new Vector3(846f, -1f, 42f), 0f, 20f, 6f);
        Lamba(t, new Vector3(1024f, -1f, 66f), new Vector3(1024f, 0f, 58f));
        Esya(t, "Kalem", new Vector3(1010f, -1f, 72f), 0f, -30f, 24f);
        Esya(t, "Kitaplar", new Vector3(1046f, -1f, 48f), 6.4f, 30f);
        Lamba(t, new Vector3(1220f, -1f, 65f), new Vector3(1220f, 0f, 58f));
        Esya(t, "Kupa", new Vector3(1188f, -1f, 58f), 7f, -60f);
        Esya(t, "Defter", new Vector3(1222f, -1f, 85f), 20f, 0f, 0f, Vector3.forward);
        Esya(t, "Kalem", new Vector3(1392f, -1f, 66f), 0f, 15f, 24f);
        Esya(t, "Silgi", new Vector3(1448f, -1f, 40f), 0f, -40f, 6f);
        Esya(t, "Kitaplar", new Vector3(1450f, -1f, 64f), 6.4f, 5f);
        Esya(t, "Kupa", new Vector3(1588f, -1f, 44f), 7f, 15f);
        Esya(t, "Cetvel", new Vector3(1615f, -1f, 71f), 0f, 3f, 40f);
        Lamba(t, new Vector3(1804f, -1f, 65f), new Vector3(1804f, 0f, 58f));
        Esya(t, "Kitaplar", new Vector3(1852f, -1f, 56f), 6.4f, -10f);
        Esya(t, "Defter", new Vector3(1818f, -1f, 85f), 22f, 0f, 0f, Vector3.forward);

        Lamba(t, new Vector3(2018f, -1f, 66f), new Vector3(2018f, 0f, 58f));
        Lamba(t, new Vector3(2224f, -1f, 66f), new Vector3(2224f, 0f, 58f));
        Lamba(t, new Vector3(2420f, -1f, 66f), new Vector3(2420f, 0f, 58f));
        Lamba(t, new Vector3(2626f, -1f, 66f), new Vector3(2626f, 0f, 58f));
        Lamba(t, new Vector3(2818f, -1f, 66f), new Vector3(2818f, 0f, 56f), false);
        Lamba(t, new Vector3(3018f, -1f, 66f), new Vector3(3018f, 0f, 56f), false);
        Lamba(t, new Vector3(3220f, -1f, 66f), new Vector3(3220f, 0f, 56f), false);
        Lamba(t, new Vector3(3420f, -1f, 66f), new Vector3(3420f, 0f, 56f), false);
        Lamba(t, new Vector3(3620f, -1f, 66f), new Vector3(3620f, 0f, 56f), false);

        // Sıcak oda havası: uzak duvarlar sise karışır — Warm room air: far walls fade into fog
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color32(236, 222, 200, 255);
        RenderSettings.fogStartDistance = 110f;
        RenderSettings.fogEndDistance = 650f;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color32(235, 228, 215, 255);
        RenderSettings.ambientEquatorColor = new Color32(200, 180, 150, 255);
        RenderSettings.ambientGroundColor = new Color32(110, 95, 80, 255);
    }

    /// <summary>Masa eşyası koyar; yukseklik=0 ise x uzunluğuyla ölçeklenir, arkaYon ağır tarafı çevirir — Places a desk prop</summary>
    static GameObject Esya(Transform t, string ad, Vector3 konum, float yukseklik, float yaw, float uzunluk = 0f, Vector3? arkaYon = null)
    {
        if (DunyaAdi(konum.x) != MasaDunyasi) return null; // Yeni dünyaların kendi eşyaları var, masa eşyası konmaz — New worlds have their own props
        var m = Model(ad, t, konum, new Vector3(uzunluk, yukseklik, 0f), d3);
        if (m == null) return null;
        if (arkaYon.HasValue) AgirYonuCevir(m, arkaYon.Value);
        m.transform.Rotate(Vector3.up, yaw, Space.World);
        AyagiYereBas(m, konum.y);
        foreach (var r in m.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        return m;
    }

    /// <summary>Masa lambası: başı şeridin üstüne uzanır, spot ışık şeride düşer — Desk lamp whose spotlight hits the strip</summary>
    static void Lamba(Transform t, Vector3 taban, Vector3 isikHedefi, bool golge = true)
    {
        var m = Model("Lamba", t, taban, new Vector3(0f, 9.5f, 0f), d3);
        Vector3 bas = taban + new Vector3(0f, 7.6f, -5f);
        if (m != null)
        {
            Vector3 hedefYon = isikHedefi - taban; hedefYon.y = 0f;
            AgirYonuCevir(m, hedefYon);
            AyagiYereBas(m, taban.y);
            var rs = m.GetComponentsInChildren<Renderer>();
            Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            Vector3 yon = hedefYon.normalized;
            float uzanma = Vector3.Dot(b.center - taban, yon) + Mathf.Abs(yon.x) * b.extents.x + Mathf.Abs(yon.z) * b.extents.z;
            bas = taban + yon * (uzanma * 0.78f) + Vector3.up * ((b.max.y - taban.y) * 0.74f);
        }
        var go = new GameObject("LambaIsigi");
        go.transform.SetParent(t, false);
        go.transform.position = bas;
        go.transform.rotation = Quaternion.LookRotation(isikHedefi - bas);
        var l = go.AddComponent<Light>();
        l.type = LightType.Spot;
        l.color = new Color(1f, 0.9f, 0.68f);
        l.range = 16f;
        l.spotAngle = 85f;
        l.innerSpotAngle = 40f;
        l.intensity = 9f;
        l.shadows = golge ? LightShadows.Soft : LightShadows.None; // Banyoda gölge yok: zeminde çizgili gölge bozulması olmasın — No shadows in the bathroom: avoids striped shadow acne on the floor
        l.cullingMask = Katman.Maske3D | 1;
    }

    /// <summary>Modelin ağır tarafını (sınır kutusu ortası) hedefe çevirir — Turns the model's heavy side toward the target</summary>
    static void AgirYonuCevir(GameObject m, Vector3 hedef)
    {
        var rs = m.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        Vector3 f = b.center - m.transform.position; f.y = 0f; hedef.y = 0f;
        if (f.sqrMagnitude < 1e-4f || hedef.sqrMagnitude < 1e-4f) return;
        m.transform.Rotate(Vector3.up, Vector3.SignedAngle(f, hedef, Vector3.up), Space.World);
    }

    static void AyagiYereBas(GameObject m, float y)
    {
        var rs = m.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        m.transform.position += Vector3.up * (y - b.min.y);
    }

    /// <summary>Dünyaya yazı (TextMesh): bölümün ne istediğini oyun içinde söyler — World-space sign stating the level's goal</summary>
    static void Tabela(Transform t, string yazi, Vector3 konum, Quaternion donus, float boyut, Color renk, int katman)
    {
        var go = new GameObject("Tabela");
        go.layer = katman;
        go.transform.SetParent(t, false);
        go.transform.SetPositionAndRotation(konum, donus);
        var tm = go.AddComponent<TextMesh>();
        var font = AssetDatabase.LoadAssetAtPath<Font>(Kok + "/Fontlar/Poppins-Bold.ttf");
        if (font != null)
        {
            tm.font = font;
            go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }
        tm.text = yazi;
        tm.fontSize = 64;
        tm.characterSize = boyut;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.alignment = TextAlignment.Center;
        tm.color = renk;
    }

    /// <summary>Silgi izi: kalemin tutmadığı bölge (soluk pembe + tetik) — Eraser zone where the pen won't stick</summary>
    static void SilgiIzi(Transform t, float xMin, float xMax, float yukseklik)
    {
        var go = new GameObject("SilgiIzi");
        go.layer = d2;
        go.transform.SetParent(t, false);
        go.transform.position = new Vector3((xMin + xMax) / 2f, yukseklik / 2f, 0f);
        var c = go.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        c.size = new Vector2(xMax - xMin, yukseklik);
        go.AddComponent<KalemYasak>();
        var g = Primitif(PrimitiveType.Quad, go.transform, "Gorsel", new Vector3(0f, 0f, 1.2f), new Vector3(xMax - xMin, yukseklik, 1f), mSilgi, d2);
        g.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static void Salter(Bolum b, float x)
    {
        var kok = new GameObject("Salter");
        kok.layer = d2;
        kok.transform.SetParent(b.transform, false);
        kok.transform.position = new Vector3(x, 0f, 0f);
        Primitif(PrimitiveType.Cube, kok.transform, "Taban", new Vector3(0f, 0.06f, 0f), new Vector3(1.8f, 0.12f, 1.4f), mMetal, d2);
        var dugme = Primitif(PrimitiveType.Cube, kok.transform, "Dugme", new Vector3(0f, 0.2f, 0f), new Vector3(1.3f, 0.18f, 1.1f), mSalter, d2);
        var c = kok.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        c.offset = new Vector2(0f, 0.6f);
        c.size = new Vector2(1.6f, 1.2f);
        var sl = kok.AddComponent<Salter2D>();
        sl.Bolum = b;
        sl.Dugme = dugme.transform;
    }

    static void Cikis3D(Bolum b, Vector3 konum)
    {
        var kok = new GameObject("Cikis3D");
        kok.layer = d3;
        kok.transform.SetParent(b.transform, false);
        kok.transform.position = konum + Vector3.up * 1.5f;
        var pad = Primitif(PrimitiveType.Cylinder, kok.transform, "Zemin", new Vector3(0f, -1.48f, 0f), new Vector3(3f, 0.02f, 3f), mCikis3D, d3);
        pad.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Primitif(PrimitiveType.Cylinder, kok.transform, "Direk", new Vector3(1.2f, 0f, 1.2f), new Vector3(0.08f, 1.5f, 0.08f), mMetal, d3);
        Primitif(PrimitiveType.Cube, kok.transform, "Bayrak", new Vector3(1.2f, 1.1f, 1.6f), new Vector3(0.05f, 0.5f, 0.8f), mCikis3D, d3);
        b.Cikis3D = kok.transform;
        b.Cikis3DBoyut = new Vector3(3f, 4f, 3f);
        Cikis3DGorunumu(b, kok.transform);
    }

    /// <summary>Banyo, Oyun Odası ve Çatı Katı'nda bitiş noktası dünyaya özel (Blender): paspas+havlu+ördek / gökkuşağı halı+damalı bayrak / kilim+fener.
    /// Yeşil kenar halkası hepsinde kalır (çıkış rengi). Bathroom, Playroom and Attic get a world-specific finish point (Blender);
    /// the green rim stays in all of them (the exit colour).</summary>
    static void Cikis3DGorunumu(Bolum b, Transform kok)
    {
        if (b.Baslangic2D == null) return;
        string dunya = DunyaAdi(b.Baslangic2D.position.x);
        string model = dunya == "Banyo" ? "Banyo_Cikis" : dunya == "Oyun Odası" ? "Oyun_Cikis" : dunya == "Çatı Katı" ? "Cati_Cikis" : dunya == "Bahçe" ? "Bahce_Cikis"
            : dunya == "Çocuk Odası" ? "Cocuk_Cikis" : dunya == "Mutfak" ? "Mutfak_Cikis" : MasaYeni(b.Baslangic2D.position.x) ? "Masa_Cikis" : null;
        if (model == null) return;
        MasaModelMateryalleri();
        MutfakModelMateryalleri(); // Çocuk odası, bahçe, banyo ve oyun odası malzemelerini de kurar — also sets up the kids' room, garden, bathroom and playroom materials
        malzHaritasi["CikisYesil"] = mCikis3D;
        float boy = model == "Banyo_Cikis" ? 3.007f : model == "Oyun_Cikis" ? 3.05f : model == "Bahce_Cikis" ? 2.6f : model == "Cocuk_Cikis" ? 2.71f : model == "Mutfak_Cikis" ? 2.674f : model == "Masa_Cikis" ? 2.6f : 2.941f;
        if (Model(model, kok, new Vector3(0f, -1.5f, 0f), new Vector3(0f, boy, 0f), d3) == null) return;
        foreach (var ad in new[] { "Zemin", "Direk", "Bayrak" })
        {
            var c = kok.Find(ad);
            if (c != null) Object.DestroyImmediate(c.gameObject);
        }
        if (model == "Cati_Cikis")
        {
            // Fener gerçekten ışık versin: karanlık çatıda çıkışı gösterir — the lantern really glows: it marks the exit in the dark attic
            var lg = new GameObject("FenerIsigi").AddComponent<Light>();
            lg.transform.SetParent(kok, false);
            lg.transform.localPosition = new Vector3(0.6f, 1.0f, 1.2f);
            lg.type = LightType.Point; lg.color = new Color32(255, 214, 140, 255);
            lg.range = 6f; lg.intensity = 2.5f; lg.shadows = LightShadows.None;
        }
    }

    // Parçalar — Building blocks
    /// <summary>FBX modeli koyar, materyalleri eşler, ölçekler; yoksa null (basit şekle düşülür) — Returns null if missing; falls back to primitives</summary>
    static GameObject Model(string dosya, Transform ebeveyn, Vector3 yerelKonum, Vector3 boyut, int katman, bool tekdüze = true)
    {
        var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>(ModelKlasor + "/" + dosya + ".fbx");
        if (kaynak == null) return null;
        var go = (GameObject)PrefabUtility.InstantiatePrefab(kaynak);
        PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        go.name = dosya;
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = yerelKonum;

        foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = katman;

        var rendererlar = go.GetComponentsInChildren<Renderer>(true);
        foreach (var r in rendererlar)
        {
            var ms = r.sharedMaterials;
            for (int i = 0; i < ms.Length; i++)
            {
                if (ms[i] == null) continue;
                string ad = ms[i].name.Split('.')[0].Trim();
                if (malzHaritasi.TryGetValue(ad, out Material m)) ms[i] = m;
            }
            r.sharedMaterials = ms;
        }

        if (rendererlar.Length > 0)
        {
            Bounds b = rendererlar[0].bounds;
            foreach (var r in rendererlar) b.Encapsulate(r.bounds);
            Vector3 s = go.transform.localScale;
            Vector3 olcu = b.size;
            if (tekdüze)
            {
                float k = boyut.y > 0f ? boyut.y / Mathf.Max(olcu.y, 0.0001f)
                        : boyut.x > 0f ? boyut.x / Mathf.Max(olcu.x, 0.0001f)
                        : boyut.z / Mathf.Max(olcu.z, 0.0001f);
                go.transform.localScale = s * k;
            }
            else
            {
                go.transform.localScale = new Vector3(
                    s.x * boyut.x / Mathf.Max(olcu.x, 0.0001f),
                    s.y * boyut.y / Mathf.Max(olcu.y, 0.0001f),
                    s.z * boyut.z / Mathf.Max(olcu.z, 0.0001f));
            }
        }
        return go;
    }

    /// <summary>Sesi PCM içe aktarır: uzun anlatımlarda cızırtı olmasın — PCM import to avoid crackle in long narration</summary>
    static AudioClip PcmSes(string yol)
    {
        var imp = AssetImporter.GetAtPath(yol) as AudioImporter;
        if (imp == null) return null;
        var ay = imp.defaultSampleSettings;
        if (ay.compressionFormat != AudioCompressionFormat.PCM || ay.loadType != AudioClipLoadType.DecompressOnLoad)
        {
            ay.compressionFormat = AudioCompressionFormat.PCM;
            ay.loadType = AudioClipLoadType.DecompressOnLoad;
            imp.defaultSampleSettings = ay;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<AudioClip>(yol);
    }

    static Sprite ArayuzSprite(string ad)
    {
        string yol = Kok + "/Arayuz/" + ad + ".png";
        var imp = AssetImporter.GetAtPath(yol) as TextureImporter;
        if (imp == null) return null;
        if (imp.textureType != TextureImporterType.Sprite || imp.mipmapEnabled)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
    }

    /// <summary>Yüzü hedef yöne çevirir; yönü gözlerden ölçer, FBX ekseninden bağımsız — Measures facing from the eyes, independent of FBX axes</summary>
    static void YuzuCevir(GameObject model, Vector3 hedefYon)
    {
        Transform kafa = null, gozA = null, gozB = null;
        foreach (var t in model.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Kafa") kafa = t;
            else if (t.name == "GozSol") gozA = t;
            else if (t.name == "GozSag") gozB = t;
        }
        if (kafa == null || gozA == null || gozB == null) return;
        Vector3 Merkez(Transform t) { var r = t.GetComponent<Renderer>(); return r ? r.bounds.center : t.position; }

        Vector3 yuz = (Merkez(gozA) + Merkez(gozB)) * 0.5f - Merkez(kafa);
        yuz.y = 0f;
        hedefYon.y = 0f;
        if (yuz.sqrMagnitude < 1e-6f || hedefYon.sqrMagnitude < 1e-6f) return;
        float aci = Vector3.SignedAngle(yuz, hedefYon, Vector3.up);
        model.transform.Rotate(Vector3.up, aci, Space.World);
    }

    /// <summary>Tabanı gövde kapsülünün altına (merkezden 1 m aşağı) oturtur — Seats the model at the capsule bottom</summary>
    static void AyagiYereBas(GameObject model, Transform govde)
    {
        var rs = model.GetComponentsInChildren<Renderer>(true);
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        float hedefAlt = govde.position.y - 1f;
        model.transform.position += Vector3.up * (hedefAlt - b.min.y);
    }

    static GameObject Primitif(PrimitiveType tip, Transform ebeveyn, string ad, Vector3 yerelKonum, Vector3 olcek, Material m, int katman)
    {
        var go = GameObject.CreatePrimitive(tip);
        go.name = ad;
        Object.DestroyImmediate(go.GetComponent<Collider>());
        go.transform.SetParent(ebeveyn, false);
        go.transform.localPosition = yerelKonum;
        go.transform.localScale = olcek;
        go.GetComponent<Renderer>().sharedMaterial = m;
        go.layer = katman;
        return go;
    }

    static GameObject Kutu2D(Transform ebeveyn, string ad, float x, float y, float g, float y2, Material m)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = ad;
        Object.DestroyImmediate(go.GetComponent<BoxCollider>());
        go.transform.SetParent(ebeveyn, false);
        go.transform.position = new Vector3(x, y, 0f);
        go.transform.localScale = new Vector3(g, y2, 2f);
        go.GetComponent<Renderer>().sharedMaterial = m;
        go.layer = d2;
        var c = go.AddComponent<BoxCollider2D>();
        c.size = Vector2.one;
        if (ad.StartsWith("Zemin") || ad.StartsWith("Basamak")) UstSerit(go.transform, y2);
        return go;
    }

    static void UstSerit(Transform blok, float yukseklik)
    {
        float kalinlik = 0.16f / Mathf.Max(yukseklik, 0.01f);
        var s = Primitif(PrimitiveType.Cube, blok, "UstSerit", new Vector3(0f, 0.5f - kalinlik / 2f + 0.001f, 0f),
            new Vector3(1.0f, kalinlik, 1.04f), mSerit, d2);
    }

    static void DefterArkaPlani()
    {
        string yol = MatKlasor + "/Defter.png";
        const int boyut = 256;
        var tex = new Texture2D(boyut, boyut, TextureFormat.RGB24, false);
        Color kagit = Renkler.Kagit;
        Color cizgi = new Color32(178, 205, 235, 255);
        for (int yy = 0; yy < boyut; yy++)
            for (int xx = 0; xx < boyut; xx++)
            {
                bool yatay = yy % 64 == 0 || yy % 64 == 1;
                bool kare = xx % 64 == 0 && yy % 8 < 4;
                tex.SetPixel(xx, yy, yatay ? cizgi : kare ? Color.Lerp(kagit, cizgi, 0.35f) : kagit);
            }
        File.WriteAllBytes(yol, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(yol);
        var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
        imp.wrapMode = TextureWrapMode.Repeat;
        imp.mipmapEnabled = true;
        imp.SaveAndReimport();
        var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);

        var m = Mat("2D_Defter", Color.white, true);
        if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", doku);
        m.mainTexture = doku;
        const float gen = 4000f, yuk = 70f;
        m.mainTextureScale = new Vector2(gen / 4f, yuk / 4f);
        if (m.HasProperty("_BaseMap")) m.SetTextureScale("_BaseMap", new Vector2(gen / 4f, yuk / 4f));
        EditorUtility.SetDirty(m);

        var arka = GameObject.CreatePrimitive(PrimitiveType.Quad);
        arka.name = "DefterArkaPlani";
        Object.DestroyImmediate(arka.GetComponent<Collider>());
        arka.transform.position = new Vector3(1900f, 12f, 9f); // x -100 .. 3900: 19 bölümün hepsi — covers all 19 levels
        arka.transform.localScale = new Vector3(gen, yuk, 1f);
        arka.GetComponent<Renderer>().sharedMaterial = m;
        arka.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        arka.layer = d2;
    }

    static GameObject Kutu3D(Transform ebeveyn, string ad, Vector3 merkez, Vector3 boyut, Material m)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = ad;
        go.transform.SetParent(ebeveyn, false);
        go.transform.position = merkez;
        go.transform.localScale = boyut;
        go.GetComponent<Renderer>().sharedMaterial = m;
        go.layer = d3;
        return go;
    }

    static void Oda3D(Transform t, Vector3 merkez, Vector2 boyut)
    {
        float gx = boyut.x, gz = boyut.y;
        Kutu3D(t, "Zemin3D", merkez + Vector3.down * 0.5f, new Vector3(gx, 1f, gz), mZemin3D);
        Kutu3D(t, "Duvar_Sol", merkez + new Vector3(0f, 1.5f, gz / 2f + 0.5f), new Vector3(gx, 3f, 1f), mDuvar3D);
        Kutu3D(t, "Duvar_Sag", merkez + new Vector3(0f, 1.5f, -gz / 2f - 0.5f), new Vector3(gx, 3f, 1f), mDuvar3D);
        Kutu3D(t, "Duvar_Arka", merkez + new Vector3(-gx / 2f - 0.5f, 1.5f, 0f), new Vector3(1f, 3f, gz), mDuvar3D);
        Kutu3D(t, "Duvar_On", merkez + new Vector3(gx / 2f + 0.5f, 1.5f, 0f), new Vector3(1f, 3f, gz), mDuvar3D);
    }

    static void Cikis(Bolum b, float x, out GameObject acikKapi) => Cikis(b, x, 0f, out acikKapi);

    /// <summary>KAFA'nın çıkış kapısı; y = kapının durduğu zemin yüksekliği — KAFA's exit door; y = floor height</summary>
    static void Cikis(Bolum b, float x, float y, out GameObject acikKapi)
    {
        var t = b.transform;
        var cerceve = Kapi2DParcasi(t, x, y, true); // Banyo / Oyun Odası / Çatı Katı'nda dünyaya özel kapı — world-specific door in those worlds
        if (cerceve == null)
            Primitif(PrimitiveType.Cube, t, "Kapi_Cerceve", new Vector3(x, y + 1.3f, 0.3f), new Vector3(1.6f, 2.6f, 0.2f), mKapiCerceve, d2);
        acikKapi = Kapi2DParcasi(t, x, y, false);
        if (acikKapi == null)
            acikKapi = Primitif(PrimitiveType.Cube, t, "Kapi_Acik", new Vector3(x, y + 1.25f, 0.1f), new Vector3(1.3f, 2.4f, 0.2f), mKapi, d2);

        var tetik = new GameObject("Cikis_Tetik");
        tetik.layer = d2;
        tetik.transform.SetParent(t, false);
        tetik.transform.position = new Vector3(x, y + 1.5f, 0f);
        var c = tetik.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        c.size = new Vector2(1.5f, 3f);
        tetik.AddComponent<BolumCikisi>().Bolum = b;
    }

    static void GizliPlatform(Transform t, float x, float y)
    {
        var p = Kutu2D(t, "GizliPlatform", x, y, 2.5f, 0.5f, mGizli);
        p.AddComponent<RolIpucu>().GorenRol = Rol.Beden; // Sadece BEDEN görür, KAFA'ya tarif eder — Only BEDEN sees it and describes it to KAFA
    }

    static GameObject Catlak(Transform ebeveyn, Vector3 camUstu)
    {
        // Sahte camda kırmızı X, sadece KAFA görür; ölçekli cama değil bölüme bağlı — KAFA-only X; parented to level, not scaled glass
        var kok = new GameObject("SahteIsareti");
        kok.layer = d3;
        kok.transform.SetParent(ebeveyn, false);
        kok.transform.position = camUstu + Vector3.up * 0.03f;
        var s = new Vector3(2.4f, 0.04f, 0.18f);
        var a = Primitif(PrimitiveType.Cube, kok.transform, "X1", Vector3.zero, s, mCatlak, d3);
        a.transform.localRotation = Quaternion.Euler(0f, 35f, 0f);
        var bb = Primitif(PrimitiveType.Cube, kok.transform, "X2", Vector3.zero, s, mCatlak, d3);
        bb.transform.localRotation = Quaternion.Euler(0f, -35f, 0f);
        kok.AddComponent<RolIpucu>().GorenRol = Rol.Kafa;
        return kok;
    }

    static GameObject CamParcasi(Transform ebeveyn, string ad, Vector3 merkez, Vector3 boyut)
    {
        var go = new GameObject(ad);
        go.layer = d3;
        go.transform.SetParent(ebeveyn, false);
        go.transform.position = merkez;
        go.AddComponent<BoxCollider>().size = boyut;
        if (Model("Cam", go.transform, Vector3.zero, boyut, d3, false) == null)
            Primitif(PrimitiveType.Cube, go.transform, "Gorsel", Vector3.zero, boyut, mCam, d3);
        return go;
    }

    static void Plaka(Bolum b, Vector3 konum)
    {
        if (Model("Plaka", b.transform, konum, new Vector3(2f, 0f, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, b.transform, "Plaka", konum + Vector3.up * 0.03f, new Vector3(2f, 0.03f, 2f), mPlaka, d3);
        var tetik = new GameObject("Plaka_Tetik");
        tetik.layer = d3;
        tetik.transform.SetParent(b.transform, false);
        tetik.transform.position = konum + Vector3.up * 0.6f;
        var c = tetik.AddComponent<BoxCollider>();
        c.isTrigger = true;
        c.size = new Vector3(1.8f, 1.2f, 1.8f);
        var p = tetik.AddComponent<BaskiPlakasiNet>();
        p.Bolum = b;
        p.Yukseklik = -0.02f;
    }

    static void Hedef(Bolum b, Vector3 konum)
    {
        var kok = new GameObject("Hedef");
        kok.layer = d3;
        kok.transform.SetParent(b.transform, false);
        kok.transform.position = konum;
        if (Model("Hedef", kok.transform, Vector3.zero, new Vector3(0f, 2.6f, 0f), d3) == null)
        {
            var disk = Primitif(PrimitiveType.Cylinder, kok.transform, "Disk", Vector3.zero, new Vector3(2.4f, 0.05f, 2.4f), mHedef, d3);
            disk.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            var ic = Primitif(PrimitiveType.Cylinder, kok.transform, "Ic", new Vector3(-0.03f, 0f, 0f), new Vector3(1.2f, 0.05f, 1.2f), mHedefIc, d3);
            ic.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        }

        var c = kok.AddComponent<BoxCollider>();
        c.isTrigger = true;
        c.size = new Vector3(0.8f, 2.6f, 2.6f);
        kok.AddComponent<HedefNet>().Bolum = b;
    }

    static KutuNet Kutu(Vector3 konum, string ad, Bolum bolum)
    {
        var go = new GameObject(ad);
        go.layer = d3;
        go.transform.position = konum;
        go.AddComponent<BoxCollider>().size = Vector3.one;
        if (Model("Kutu", go.transform, Vector3.zero, new Vector3(0f, 1f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, go.transform, "Gorsel", Vector3.zero, Vector3.one, mKutu, d3);
        var rb = go.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        go.AddComponent<NetworkObject>();
        var nt = go.AddComponent<NetworkTransform>();
        nt.SyncScaleX = nt.SyncScaleY = nt.SyncScaleZ = false;
        go.AddComponent<NetworkRigidbody>();
        var k = go.AddComponent<KutuNet>();
        k.OlumY = -10f;
        go.AddComponent<GolgeYansitici>().Bolum = bolum; // Işıklı şeritteyken sayfaya gölgesi düşer — Casts a shadow on the page while on the strip
        return k;
    }
}
