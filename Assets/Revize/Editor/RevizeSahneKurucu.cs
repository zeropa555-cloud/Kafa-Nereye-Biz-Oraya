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

/// <summary>
/// Menü: Kafa Nereye > Revize Sahnesini Kur.
/// Revize sahnesini (10 bölüm, ağ sistemi, kamera, arayüz) sıfırdan kurar ve kaydeder.
/// Kurduktan sonra yerleşimleri editörde elle ayarlayabilirsin; tekrar çalıştırırsan sahne baştan kurulur.
/// </summary>
public static class RevizeSahneKurucu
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
        Bolum10();
        Ortam();

        EditorSceneManager.SaveScene(sahne, SahneYolu);

        // Sahnedeki ağ objelerinin kimlikleri (GlobalObjectIdHash) kayıtlı sahnede üretilsin diye yeniden aç ve kaydet
        sahne = EditorSceneManager.OpenScene(SahneYolu);
        var onValidate = typeof(NetworkObject).GetMethod("OnValidate", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        foreach (var no in Object.FindObjectsByType<NetworkObject>())
        {
            onValidate?.Invoke(no, null);
            EditorUtility.SetDirty(no);
        }
        EditorSceneManager.MarkSceneDirty(sahne);
        EditorSceneManager.SaveScene(sahne);

        // Build listesinde revize sahnesi ilk sırada, eski sahne kapalı dursun
        var liste = EditorBuildSettings.scenes.Where(s => s.path != SahneYolu)
            .Select(s => new EditorBuildSettingsScene(s.path, false)).ToList();
        liste.Insert(0, new EditorBuildSettingsScene(SahneYolu, true));
        EditorBuildSettings.scenes = liste.ToArray();

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Kafa Nereye Biz Oraya",
            "Revize sahnesi kuruldu: " + SahneYolu + "\n\nPlay'e basıp 'LAN Odası Aç' ile deneyebilirsin. İki bilgisayarda denemek için Build al.", "Tamam");
    }

    // =====================================================================
    // Proje ayarları
    // =====================================================================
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
        PlayerSettings.runInBackground = true;          // iki pencere aynı anda çalışsın
        PlayerSettings.visibleInBackground = true;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.allowFullscreenSwitch = true;

        // En yüksek kalite seviyesi + kenar yumuşatma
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

    // =====================================================================
    // Materyaller
    // =====================================================================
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

        // Blender'daki materyal adı -> Unity materyali
        malzHaritasi = new Dictionary<string, Material>
        {
            { "Beden", mGovde }, { "BedenKoyu", mBedenKoyu }, { "Kafa", mKafa }, { "Goz", mGoz },
            { "Gozbebek", mGozbebek }, { "Ayakkabi", mAyakkabi }, { "Ahsap", mKutu }, { "AhsapKoyu", mAhsapKoyu },
            { "Metal", mMetal }, { "Plaka", mPlaka }, { "Hedef", mHedef }, { "HedefIc", mHedefIc }, { "Cam", mCam },
            { "Kapi", mKapi }, { "KapiKoyu", mKapiKoyu }, { "KapiCerceve", mKapiCerceve },
            { "Karin", mKarin }, { "Kas", mKas }, { "Yanak", mYanak }, { "Parlama", mParlama },
            { "Kulaklik", mKulaklik }, { "KulaklikRenk", mKulaklikRenk }, { "Taban", mTaban }, { "Cizgi", mCizgi },
            // Masa eşyaları (Blender: modeller/ortam.py)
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

    // =====================================================================
    // Sistem
    // =====================================================================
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
        // NetworkManager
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

        // Açılış: ekip logosu + İngilizce anlatımlı, Türkçe altyazılı tanıtım
        var intro = new GameObject("Intro").AddComponent<Intro>();
        intro.LogoVideosu = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Kok + "/Intro/VARKHUN_Logo.mp4");
        intro.TanitimVideosu = AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(Kok + "/Intro/Intro_Oyun.mp4");
        intro.FilmSesi = PcmSes(SesKlasor + "/Intro_Ses.wav");
        intro.Anlatim = new AudioClip[6];
        for (int i = 0; i < 6; i++)
            intro.Anlatim[i] = PcmSes(SesKlasor + "/Intro_" + (i + 1) + ".wav");
        intro.BaslikFont = arayuz.BaslikFont;
        intro.MetinFont = arayuz.MetinFont;
        intro.LogoSprite = arayuz.LogoSprite;

        // Sesler (Assets/Revize/Sesler/*.wav, Ses enum adlarıyla)
        var ses = new GameObject("SesYonetici").AddComponent<SesYonetici>();
        ses.Kliplar = System.Enum.GetNames(typeof(Ses))
            .Select(a => AssetDatabase.LoadAssetAtPath<AudioClip>(SesKlasor + "/" + a + ".wav")).ToArray();
        ses.Muzik = AssetDatabase.LoadAssetAtPath<AudioClip>(SesKlasor + "/Muzik.wav");

        // Kamera
        var kamGo = new GameObject("YerelKamera");
        kamGo.tag = "MainCamera";
        kamGo.AddComponent<Camera>();
        kamGo.AddComponent<AudioListener>();
        kamGo.AddComponent<KameraRig>();
        kamGo.transform.position = new Vector3(2f, 2.7f, -14f);

        // 2D gövde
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

        // 3D gövde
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
        // Sadece menüdeki 3D demo için görünen karakter (oyunda 3D birinci şahıs, model görünmez)
        var menuK = Model("Karakter", gorsel3.transform, Vector3.zero, new Vector3(0f, 2f, 0f), d3);
        if (menuK != null)
        {
            menuK.name = "MenuKarakter";
            YuzuCevir(menuK, gorsel3.transform.forward); // yüzü yürüme yönüne
            AyagiYereBas(menuK, gorsel3.transform);
            menuK.AddComponent<KarakterAnim>();
            menuK.SetActive(false);
        }

        // Sistem (oyun durumu + gövde kontrolü + yerel girdi)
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

    /// <summary>Mavi gövde (Beden) + turuncu kafa (Kafa). 3D'de iki oyuncu da gövdenin içinden baktığı için görsel yok.</summary>
    static GameObject GovdeGorsel(Transform ebeveyn, int katman, bool gorunur = true)
    {
        var kok = new GameObject("Gorsel");
        kok.transform.SetParent(ebeveyn, false);
        kok.layer = katman;
        if (!gorunur) return kok;

        var model = Model("Karakter", kok.transform, Vector3.zero, new Vector3(0f, 2f, 0f), katman);
        if (model != null)
        {
            YuzuCevir(model, Vector3.back); // yüzü 2D kameraya (-Z) baksın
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

    // =====================================================================
    // Bölümler (2D dünya z = 0, 3D odalar z = 50)
    // =====================================================================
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

        // 2D (KAFA): zemin, alıştırma basamağı, aşılamaz duvar, kalemle geçilecek boşluk, şalter, çıkış
        Kutu2D(t, "Zemin", 12f, -0.5f, 28f, 1f, mKagitZemin);         // -2 .. 26
        Kutu2D(t, "Basamak", 11f, 0.6f, 2f, 1.2f, mKagitZemin);
        Kutu2D(t, "Duvar", 17.5f, 1.8f, 1f, 3.6f, mEngel);            // zıplayarak aşılmaz (gölge basamağı gerek)
        SilgiIzi(t, 9.5f, 20.5f, 9f);                                 // duvarın çevresinde kalem tutmaz
        Kutu2D(t, "Zemin_Son", 39f, -0.5f, 12f, 1f, mKagitZemin);     // 33 .. 45 (araya 7 m boşluk)
        Salter(b, 36f);
        Cikis(b, 43f, out GameObject _);
        Tabela(t, "BEDEN'in kutularının\ngölgesi lazım", new Vector3(14.5f, 5.2f, -0.4f), Quaternion.identity, 0.06f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "ŞALTER\nüstünde dur: BEDEN'in kapısı açılır", new Vector3(36f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // 3D (BEDEN): oda, ışıklı şerit, iki kutu, şalterle açılan kapılı bölme, çıkış
        Oda3D(t, new Vector3(21.5f, 0f, 50f), new Vector2(47f, 20f));
        IsikSeridi(b, 0f, 44f);
        Kutu3D(t, "Bolme_A", new Vector3(30f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);  // z 40 .. 55
        Kutu3D(t, "Bolme_B", new Vector3(30f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);     // z 58 .. 60
        var kapi = Kutu3D(t, "Kapi3D", new Vector3(30f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi.AddComponent<KapiInen>().Bolum = b;   // şalter basılıyken yere iner
        b.KapiGecisX = 30.8f;                       // Beden geçince kapı açık kalır
        Cikis3D(b, new Vector3(40f, 0f, 46f));
        Tabela(t, "Bu kapıyı KAFA açar\n(sayfadaki şaltere basınca)", new Vector3(29.35f, 2.2f, 56.5f), Quaternion.Euler(0f, 90f, 0f), 0.045f, Color.white, d3);
        Tabela(t, "IŞIKTAKİ KUTULARIN GÖLGESİ SAYFAYA DÜŞER\nkutuyu tut (sol tık), F ile sabitle", new Vector3(14f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[]
        {
            Kutu(new Vector3(6f, 0.6f, 52f), "Kutu_B1a", b),
            Kutu(new Vector3(9f, 0.6f, 54f), "Kutu_B1b", b),
        };
    }

    static void Bolum2()
    {
        var b = YeniBolum(1, "Cam Köprü",
            "BEDEN kutuyu tutup cam köprüden geçsin: kutunun gölgesi KAFA'yı karşıya taşır. Sahte camları sadece KAFA görür (sağ üstteki pencerede).",
            new Vector3(200f, 1.2f, 0f), true, new Vector3(200f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = 46.5f; b.GolgeZMax = 53.5f;

        // 2D: başlangıç zemini, 28 m boşluk, varış zemini
        Kutu2D(t, "Zemin_Bas", 202f, -0.5f, 8f, 1f, mKagitZemin);
        Kutu2D(t, "Zemin_Son", 240f, -0.5f, 12f, 1f, mKagitZemin);
        Cikis(b, 243f, out GameObject _);

        // 3D: iki zemin ve arada 8 sıra cam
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
                float z = taraf == 0 ? 52f : 48f; // +x'e bakarken sol = +z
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
    }

    static void Bolum3()
    {
        var b = YeniBolum(2, "Atış ve Gizli Yol",
            "BEDEN kutuyu hedefe fırlatsın (E'yi basılı tut): sayfadaki duvar kalkar. Gizli platformları sadece BEDEN görür, KAFA'ya tarif etsin.",
            new Vector3(400f, 1.2f, 0f), false, new Vector3(400f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: zemin, engel (hedef vurulunca kalkar), boşluk üstünde gizli platformlar, varış
        Kutu2D(t, "Zemin_Bas", 411f, -0.5f, 26f, 1f, mKagitZemin);
        var engel = Kutu2D(t, "Engel", 414.5f, 4f, 1f, 8f, mEngel);
        GizliPlatform(t, 428.5f, 0.8f);
        GizliPlatform(t, 433.5f, 1.8f);
        GizliPlatform(t, 438.5f, 0.8f);
        Kutu2D(t, "Zemin_Son", 447f, -0.5f, 10f, 1f, mKagitZemin);
        Cikis(b, 449f, out GameObject kapi3);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi3 };

        // 3D: oda, ardında geçilemeyecek bir boşluk ve uzak duvarda hedef
        Kutu3D(t, "Zemin3D", new Vector3(405f, -0.5f, 50f), new Vector3(14f, 1f, 20f), mZemin3D);
        Kutu3D(t, "Duvar_Arka", new Vector3(397.5f, 2f, 50f), new Vector3(1f, 4f, 20f), mDuvar3D);
        Kutu3D(t, "Duvar_Sol", new Vector3(405f, 1.5f, 60.5f), new Vector3(14f, 3f, 1f), mDuvar3D);
        Kutu3D(t, "Duvar_Sag", new Vector3(405f, 1.5f, 39.5f), new Vector3(14f, 3f, 1f), mDuvar3D);
        Kutu3D(t, "HedefDuvari", new Vector3(422.5f, 3f, 50f), new Vector3(1f, 10f, 20f), mDuvar3D);
        IsikSeridi(b, 398.5f, 411.5f);
        Hedef(b, new Vector3(421.7f, 3.5f, 50f));
        Cikis3D(b, new Vector3(409.5f, 0f, 43.5f));
        b.Kutular = new[] { Kutu(new Vector3(404f, 0.6f, 45f), "Kutu_B3", b) };
    }

    // =====================================================================
    // Bölüm 4-10: mekanikler birleşerek zorlaşır (her bölüm 200 m sağda)
    // =====================================================================
    static void Bolum4()
    {
        var b = YeniBolum(3, "Merdiven",
            "BEDEN kutuları ışığın içinde havaya kaldırıp F ile sabitlesin: gölgeler sayfada merdiven olur. KAFA yüksek kayalığa tırmansın.",
            new Vector3(598f, 1.2f, 0f), true, new Vector3(598f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: zemin, 5 m yüksek kayalık (gölge merdiveni olmadan çıkılmaz), üstte çıkış
        Kutu2D(t, "Zemin_Bas", 606f, -0.5f, 20f, 1f, mKagitZemin);          // 596 .. 616
        Kutu2D(t, "Zemin_Kayalik", 626f, 2.25f, 20f, 5.5f, mKagitZemin);    // 616 .. 636, üstü y = 5
        SilgiIzi(t, 599f, 617f, 12f);
        Cikis(b, 632f, 5f, out GameObject _);
        Tabela(t, "Buraya merdiven lazım:\nBEDEN kutuyu havada sabitlesin (F)", new Vector3(608f, 6.5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        // 3D: tek oda, boydan boya ışıklı şerit, iki kutu
        Oda3D(t, new Vector3(612f, 0f, 50f), new Vector2(36f, 20f));         // 594 .. 630
        IsikSeridi(b, 596f, 629f);
        Cikis3D(b, new Vector3(626f, 0f, 44f));
        Tabela(t, "Kutuyu tut, yukarı bak, F ile sabitle:\ngölgesi sayfada havada durur", new Vector3(612f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[]
        {
            Kutu(new Vector3(603f, 0.6f, 50f), "Kutu_B4a", b),
            Kutu(new Vector3(606f, 0.6f, 46f), "Kutu_B4b", b),
        };
    }

    static void Bolum5()
    {
        var b = YeniBolum(4, "Ters Bağlantı",
            "KAFA şalterde durup BEDEN'in kapısını açsın. BEDEN kutuyu sarı plakaya koyunca sayfadaki kırmızı duvar kalkar.",
            new Vector3(798f, 1.2f, 0f), false, new Vector3(800f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // bu bölümde gölge yok

        // 2D: şalter, duvar (plaka açar), kalemle geçilecek boşluk, çıkış
        Kutu2D(t, "Zemin_Bas", 808f, -0.5f, 24f, 1f, mKagitZemin);          // 796 .. 820
        Salter(b, 806f);
        var engel = Kutu2D(t, "Engel", 814f, 4f, 1f, 8f, mEngel);
        Kutu2D(t, "Zemin_Son", 833.5f, -0.5f, 13f, 1f, mKagitZemin);        // 827 .. 840 (7 m boşluk)
        Cikis(b, 837f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };
        Tabela(t, "ŞALTER\nBEDEN'in kapısını açar", new Vector3(806f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Bu duvarı BEDEN kaldırır\n(odadaki sarı plaka)", new Vector3(817.5f, 6.2f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        // 3D: bölmeli oda; kutu kapının bu yanında, plaka öbür yanında
        Oda3D(t, new Vector3(818f, 0f, 50f), new Vector2(40f, 20f));         // 798 .. 838
        Kutu3D(t, "Bolme_A", new Vector3(812f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(812f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(812f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 812.8f;
        Plaka(b, new Vector3(826f, 0f, 50f));
        Cikis3D(b, new Vector3(834f, 0f, 44f));
        Tabela(t, "Kutuyu sarı plakaya koy:\nKAFA'nın duvarı kalkar", new Vector3(826f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[] { Kutu(new Vector3(804f, 0.6f, 50f), "Kutu_B5", b) };
    }

    static void Bolum6()
    {
        var b = YeniBolum(5, "Asansör",
            "BEDEN kutuyla rampadan kürsüye çıksın; kutuyu tutup yukarı baktıkça gölge yükselir. KAFA gölgeye binip en üste çıksın.",
            new Vector3(998f, 1.2f, 0f), true, new Vector3(998f, 1.1f, 45f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: alçak basamak, 6,5 m yüksek kayalık
        Kutu2D(t, "Zemin_Bas", 1006f, -0.5f, 20f, 1f, mKagitZemin);         // 996 .. 1016
        Kutu2D(t, "Basamak", 1007f, 0.8f, 4f, 1.6f, mKagitZemin);
        Kutu2D(t, "Zemin_Kayalik", 1026f, 3f, 20f, 7f, mKagitZemin);        // 1016 .. 1036, üstü y = 6,5
        SilgiIzi(t, 999f, 1017f, 14f);
        Cikis(b, 1031f, 6.5f, out GameObject _);
        Tabela(t, "Gölgeye bin,\nBEDEN seni yukarı taşısın", new Vector3(1009f, 8f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        // 3D: oda, rampa ve şeride uzanan 2 m yüksek kürsü
        Oda3D(t, new Vector3(1016f, 0f, 50f), new Vector2(40f, 20f));        // 996 .. 1036
        IsikSeridi(b, 998f, 1035f);
        Kutu3D(t, "Kursu", new Vector3(1012f, 1f, 54.5f), new Vector3(8f, 2f, 9f), mDuvar3D);   // x 1008 .. 1016, z 50 .. 59, üstü y = 2
        var rampa = Kutu3D(t, "Rampa", new Vector3(1004.05f, 0.81f, 54f), new Vector3(8.3f, 0.4f, 4f), mZemin3D);
        rampa.transform.rotation = Quaternion.Euler(0f, 0f, 14.04f);       // (1000, 0) → (1008, 2)
        Cikis3D(b, new Vector3(1030f, 0f, 44f));
        Tabela(t, "Kürsüde kutuyu tut ve yukarı bak:\nKAFA'nın asansörü sensin", new Vector3(1024f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[] { Kutu(new Vector3(1003f, 0.6f, 47f), "Kutu_B6", b) };
    }

    static void Bolum7()
    {
        var b = YeniBolum(6, "Adacıklar",
            "20 m'lik boşluk: kenarlara kalemle köprü çizilir ama ortada kalem tutmaz. BEDEN kutuları ışığa dizsin, KAFA gölgelerden atlayarak geçsin.",
            new Vector3(1198f, 1.2f, 0f), true, new Vector3(1199f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: başlangıç, 20 m boşluk (ortası silgi izi), varış
        Kutu2D(t, "Zemin_Bas", 1203f, -0.5f, 14f, 1f, mKagitZemin);         // 1196 .. 1210
        SilgiIzi(t, 1214.5f, 1225.5f, 14f);
        Kutu2D(t, "Zemin_Son", 1236f, -0.5f, 12f, 1f, mKagitZemin);         // 1230 .. 1242
        Cikis(b, 1239f, out GameObject _);
        Tabela(t, "Mürekkep sınırlı!\nOrtada kalem tutmaz, gölgelerden atla", new Vector3(1220f, 5.5f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);

        // 3D: uzun oda, boydan boya şerit, iki kutu
        Oda3D(t, new Vector3(1219f, 0f, 50f), new Vector2(46f, 20f));        // 1196 .. 1242
        IsikSeridi(b, 1198f, 1241f);
        Cikis3D(b, new Vector3(1236f, 0f, 44f));
        Tabela(t, "Kutuları KAFA'nın boşluğunun ortasına diz", new Vector3(1220f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[]
        {
            Kutu(new Vector3(1203f, 0.6f, 50f), "Kutu_B7a", b),
            Kutu(new Vector3(1206f, 0.6f, 46f), "Kutu_B7b", b),
        };
    }

    static void Bolum8()
    {
        var b = YeniBolum(7, "Çifte Sır",
            "İkiniz de kör yürüyorsunuz: sahte camları sadece KAFA, gizli platformları sadece BEDEN görür. Birbirinize sırayla tarif edin.",
            new Vector3(1400f, 1.2f, 0f), true, new Vector3(1399f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: boşlukta gizli platformlar, kalem tutmaz
        Kutu2D(t, "Zemin_Bas", 1401f, -0.5f, 10f, 1f, mKagitZemin);         // 1396 .. 1406
        SilgiIzi(t, 1406f, 1432f, 14f);
        GizliPlatform(t, 1410f, 0.4f);
        GizliPlatform(t, 1415f, 1.4f);
        GizliPlatform(t, 1420f, 0.6f);
        GizliPlatform(t, 1425f, 1.6f);
        GizliPlatform(t, 1429.5f, 0.6f);
        Kutu2D(t, "Zemin_Son", 1438f, -0.5f, 12f, 1f, mKagitZemin);         // 1432 .. 1444
        Cikis(b, 1441f, out GameObject _);

        // 3D: iki zemin, arada 7 sıra cam (altında masa yok)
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
    }

    static void Bolum9()
    {
        var b = YeniBolum(8, "Kapı Bekçisi",
            "KAFA şalterde beklesin, BEDEN kapıdan geçsin. Öbür tarafta kutuyu yüksekteki hedefe fırlatınca sayfadaki duvar kalkar.",
            new Vector3(1598f, 1.2f, 0f), false, new Vector3(1599f, 1.1f, 50f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: şalter, duvar (hedef açar), 6 m boşluk, çıkış
        Kutu2D(t, "Zemin_Bas", 1609f, -0.5f, 26f, 1f, mKagitZemin);         // 1596 .. 1622
        Salter(b, 1605f);
        var engel = Kutu2D(t, "Engel", 1614f, 4f, 1f, 8f, mEngel);
        Kutu2D(t, "Zemin_Son", 1634f, -0.5f, 12f, 1f, mKagitZemin);         // 1628 .. 1640
        Cikis(b, 1637f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };
        Tabela(t, "BEDEN geçene kadar\nşalterden inme!", new Vector3(1605f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // 3D: bölmeli oda; kutu kapının ardında, hedef yüksekte
        Oda3D(t, new Vector3(1615f, 0f, 50f), new Vector2(38f, 20f));        // 1596 .. 1634
        Kutu3D(t, "Bolme_A", new Vector3(1606f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(1606f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(1606f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 1606.8f;
        Kutu3D(t, "HedefDuvari", new Vector3(1633.5f, 3f, 50f), new Vector3(1f, 10f, 20f), mDuvar3D);
        Hedef(b, new Vector3(1632.7f, 5.5f, 50f));
        Cikis3D(b, new Vector3(1626f, 0f, 44f));
        Tabela(t, "Hedef yüksekte: E'yi uzun bas,\nyukarı nişan al", new Vector3(1620f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[] { Kutu(new Vector3(1612f, 0.6f, 50f), "Kutu_B9", b) };
    }

    static void Bolum10()
    {
        var b = YeniBolum(9, "Son Sayfa",
            "Hepsi bir arada: gölge basamağı, şalter, plaka ve gizli platformlar. Sırayla, konuşarak ilerleyin.",
            new Vector3(1798f, 1.2f, 0f), false, new Vector3(1799f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;

        // 2D: duvar (gölge basamağı), şalter, kırmızı duvar (plaka açar), gizli platformlu boşluk, çıkış
        Kutu2D(t, "Zemin_Bas", 1811f, -0.5f, 30f, 1f, mKagitZemin);         // 1796 .. 1826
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

        // 3D: şeritli ön oda, şalterle açılan kapı, plakalı arka oda
        Oda3D(t, new Vector3(1818f, 0f, 50f), new Vector2(44f, 20f));        // 1796 .. 1840
        IsikSeridi(b, 1797f, 1812f);
        Kutu3D(t, "Bolme_A", new Vector3(1813f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(1813f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi3 = Kutu3D(t, "Kapi3D", new Vector3(1813f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi3.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 1813.8f;
        Plaka(b, new Vector3(1830f, 0f, 50f));
        Cikis3D(b, new Vector3(1836f, 0f, 44f));
        b.Kutular = new[]
        {
            Kutu(new Vector3(1800f, 0.6f, 50f), "Kutu_B10a", b),
            Kutu(new Vector3(1803f, 0.6f, 46f), "Kutu_B10b", b),
            Kutu(new Vector3(1820f, 0.6f, 46f), "Kutu_B10c", b),
        };
    }

    /// <summary>Odanın zemininde, gölgelerin sayfaya düştüğü ışıklı şerit.</summary>
    static void IsikSeridi(Bolum b, float xMin, float xMax)
    {
        float zMin = b.GolgeZMin, zMax = Mathf.Min(b.GolgeZMax, 59.9f);
        if (b.GolgeZMax < 59f) zMax = b.GolgeZMax; // köprüdeki şerit
        var s = Primitif(PrimitiveType.Cube, b.transform, "IsikSeridi",
            new Vector3((xMin + xMax) / 2f, 0.012f, (zMin + zMax) / 2f), new Vector3(xMax - xMin, 0.02f, zMax - zMin), mIsik, d3);
        s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        s.AddComponent<SeritParla>();
        // Köprü cam olduğu için şerit kenarlarına ince çizgiler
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

    // =====================================================================
    // 3D çevre: odalar dev bir çalışma masasının üstünde (defter, kalem, lamba...)
    // =====================================================================
    static void Ortam()
    {
        var kok = new GameObject("Ortam");
        var t = kok.transform;

        // Masa: iki masa yan yana, aradaki boşluk 2. bölümün cam köprüsünün altı (düşen düşer)
        Kutu3D(t, "Masa_A", new Vector3(83f, -2.5f, 62.5f), new Vector3(246f, 3f, 75f), mMasa);     // x -40 .. 206
        Kutu3D(t, "Masa_B", new Vector3(819f, -2.5f, 62.5f), new Vector3(1170f, 3f, 75f), mMasa);   // x 234 .. 1404
        Kutu3D(t, "Masa_C", new Vector3(1666f, -2.5f, 62.5f), new Vector3(468f, 3f, 75f), mMasa);   // x 1432 .. 1900 (arası 8. bölümün camları)

        // Oda: halı, duvarlar, tavan, pencere (uzakta, sis ile yumuşar)
        var hali = Kutu3D(t, "Hali", new Vector3(950f, -61f, 75f), new Vector3(2300f, 2f, 350f), mHali);
        Kutu3D(t, "Duvar_Arka", new Vector3(950f, 30f, 250f), new Vector3(2300f, 180f, 2f), mOdaDuvar);
        Kutu3D(t, "Duvar_On", new Vector3(950f, 30f, -100f), new Vector3(2300f, 180f, 2f), mOdaDuvar);
        Kutu3D(t, "Duvar_Sol", new Vector3(-200f, 30f, 75f), new Vector3(2f, 180f, 350f), mOdaDuvar);
        Kutu3D(t, "Duvar_Sag", new Vector3(2100f, 30f, 75f), new Vector3(2f, 180f, 350f), mOdaDuvar);
        Kutu3D(t, "Tavan", new Vector3(950f, 121f, 75f), new Vector3(2300f, 2f, 350f), mTavan);
        for (int i = 0; i < 10; i++)
        {
            float x = 20f + i * 210f;
            Kutu3D(t, "Pencere", new Vector3(x, 40f, 248.8f), new Vector3(110f, 70f, 0.5f), mPencere);
            Kutu3D(t, "PencereCerceveY", new Vector3(x, 40f, 248.5f), new Vector3(3f, 72f, 1f), mMasa);
            Kutu3D(t, "PencereCerceveX", new Vector3(x, 40f, 248.5f), new Vector3(112f, 3f, 1f), mMasa);
        }
        foreach (var c in kok.GetComponentsInChildren<Renderer>()) c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        hali.GetComponent<Renderer>().receiveShadows = false;

        // 1. bölüm: lamba ışığı şeride düşüyor, arkada dev defter
        Lamba(t, new Vector3(15f, -1f, 65f), new Vector3(15f, 0f, 58f));
        Esya(t, "Kitaplar", new Vector3(-14f, -1f, 50f), 6.4f, 25f);
        Esya(t, "Kupa", new Vector3(54f, -1f, 57f), 7f, -30f);
        Esya(t, "Kalem", new Vector3(22f, -1f, 71f), 0f, 12f, 24f);
        Esya(t, "Silgi", new Vector3(52f, -1f, 41f), 0f, 35f, 6f);
        Esya(t, "Defter", new Vector3(20f, -1f, 84f), 20f, 0f, 0f, Vector3.forward);

        // 2. bölüm: iki masanın arası; cetvel kenarda, kupa ve kalem
        Esya(t, "Kupa", new Vector3(192f, -1f, 40f), 7f, 60f);
        Esya(t, "Kalem", new Vector3(186f, -1f, 64f), 0f, -20f, 24f);
        Esya(t, "Kitaplar", new Vector3(252f, -1f, 64f), 6.4f, -15f);
        Esya(t, "Silgi", new Vector3(250f, -1f, 42f), 0f, 70f, 6f);
        Esya(t, "Defter", new Vector3(190f, -1f, 88f), 22f, 0f, 0f, Vector3.forward);

        // 3. bölüm
        Lamba(t, new Vector3(405f, -1f, 65f), new Vector3(405f, 0f, 58f));
        Esya(t, "Kitaplar", new Vector3(434f, -1f, 62f), 6.4f, 10f);
        Esya(t, "Kupa", new Vector3(390f, -1f, 42f), 7f, 0f);
        Esya(t, "Cetvel", new Vector3(418f, -1f, 72f), 0f, 5f, 40f);
        Esya(t, "Defter", new Vector3(412f, -1f, 84f), 20f, 0f, 0f, Vector3.forward);

        // 4-10. bölümler: ışıklı şeritli bölümlere lamba, her bölüme birkaç eşya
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

        // Sıcak oda havası: uzak duvarlar sise karışır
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

    /// <summary>Blender'dan gelen masa eşyasını koyar. yukseklik=0 ise uzunluk (x) ile ölçeklenir.
    /// arkaYon verilirse modelin ağır tarafı (ör. defterin kapağı) o yöne çevrilir.</summary>
    static GameObject Esya(Transform t, string ad, Vector3 konum, float yukseklik, float yaw, float uzunluk = 0f, Vector3? arkaYon = null)
    {
        var m = Model(ad, t, konum, new Vector3(uzunluk, yukseklik, 0f), d3);
        if (m == null) return null;
        if (arkaYon.HasValue) AgirYonuCevir(m, arkaYon.Value);
        m.transform.Rotate(Vector3.up, yaw, Space.World);
        AyagiYereBas(m, konum.y);
        foreach (var r in m.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        return m;
    }

    /// <summary>Masa lambası: başı ışıklı şeridin üstüne uzanır, sıcak bir spot ışık şeride düşer.</summary>
    static void Lamba(Transform t, Vector3 taban, Vector3 isikHedefi)
    {
        var m = Model("Lamba", t, taban, new Vector3(0f, 9.5f, 0f), d3);
        Vector3 bas = taban + new Vector3(0f, 7.6f, -5f);
        if (m != null)
        {
            // Lambanın kolu (modelin ağır tarafı) ışığın düşeceği yere doğru uzansın
            Vector3 hedefYon = isikHedefi - taban; hedefYon.y = 0f;
            AgirYonuCevir(m, hedefYon);
            AyagiYereBas(m, taban.y);
            var rs = m.GetComponentsInChildren<Renderer>();
            Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            // Lambanın başı: kolun uzandığı yönde en uç noktanın biraz gerisi, tepenin biraz altı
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
        l.shadows = LightShadows.Soft;
        l.cullingMask = Katman.Maske3D | 1;
    }

    /// <summary>Modelin ağırlık merkezi (sınır kutusunun ortası) tabana göre hangi yöndeyse, o yönü hedefe çevirir.</summary>
    static void AgirYonuCevir(GameObject m, Vector3 hedef)
    {
        var rs = m.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        Vector3 f = b.center - m.transform.position; f.y = 0f; hedef.y = 0f;
        if (f.sqrMagnitude < 1e-4f || hedef.sqrMagnitude < 1e-4f) return;
        m.transform.Rotate(Vector3.up, Vector3.SignedAngle(f, hedef, Vector3.up), Space.World);
    }

    /// <summary>Modelin tabanını verilen yüksekliğe oturtur.</summary>
    static void AyagiYereBas(GameObject m, float y)
    {
        var rs = m.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return;
        Bounds b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
        m.transform.position += Vector3.up * (y - b.min.y);
    }

    /// <summary>Dünyaya yazı (TextMesh): bölümün ne istediğini oyunun içinde söyler.</summary>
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

    /// <summary>Kalemin tutmadığı bölge (silgi izi): soluk pembe dikdörtgen + tetik.</summary>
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

    /// <summary>Sayfada basma şalteri: KAFA üstünde durdukça odadaki kapı açık.</summary>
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

    /// <summary>BEDEN'in odadaki çıkış bölgesi (yeşil zemin + bayrak direği).</summary>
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
    }

    // =====================================================================
    // Parçalar
    // =====================================================================
    /// <summary>Blender'dan gelen FBX modeli sahneye koyar, materyallerini eşler, istenen boyuta ölçekler.
    /// Model yoksa null döner (kurucu basit şekillere geri döner).</summary>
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

    /// <summary>Sesi sıkıştırmadan (PCM) içe aktarır: uzun anlatımlarda cızırtı/bozulma olmasın.</summary>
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

    /// <summary>Arayuz klasöründeki PNG'yi UI sprite'ı olarak içe aktarır ve döndürür.</summary>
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

    /// <summary>
    /// Karakterin yüzünü verilen dünya yönüne çevirir. Yüz yönünü gözlerin kafaya göre
    /// konumundan ölçer; böylece FBX eksen ayarı ne olursa olsun karakter doğru tarafa bakar.
    /// </summary>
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

    /// <summary>Modelin tabanını gövde kapsülünün altına (merkezden 1 m aşağı) oturtur: havada durmasın.</summary>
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

    /// <summary>2D platformların üstüne renkli bir şerit (çimen/kalem çizgisi gibi).</summary>
    static void UstSerit(Transform blok, float yukseklik)
    {
        float kalinlik = 0.16f / Mathf.Max(yukseklik, 0.01f);
        var s = Primitif(PrimitiveType.Cube, blok, "UstSerit", new Vector3(0f, 0.5f - kalinlik / 2f + 0.001f, 0f),
            new Vector3(1.0f, kalinlik, 1.04f), mSerit, d2);
    }

    /// <summary>2D dünyanın arkasına çizgili defter sayfası.</summary>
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
                bool kare = xx % 64 == 0 && yy % 8 < 4; // hafif dikey kesik çizgi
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
        const float gen = 2000f, yuk = 70f;
        m.mainTextureScale = new Vector2(gen / 4f, yuk / 4f);
        if (m.HasProperty("_BaseMap")) m.SetTextureScale("_BaseMap", new Vector2(gen / 4f, yuk / 4f));
        EditorUtility.SetDirty(m);

        var arka = GameObject.CreatePrimitive(PrimitiveType.Quad);
        arka.name = "DefterArkaPlani";
        Object.DestroyImmediate(arka.GetComponent<Collider>());
        arka.transform.position = new Vector3(900f, 12f, 9f); // x -100 .. 1900, 10 bölümün hepsi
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

    /// <summary>KAFA'nın çıkış kapısı; y = kapının durduğu zeminin yüksekliği.</summary>
    static void Cikis(Bolum b, float x, float y, out GameObject acikKapi)
    {
        var t = b.transform;
        var cerceve = Model("Kapi_Cerceve", t, new Vector3(x, y, 0.3f), new Vector3(0f, 2.6f, 0f), d2);
        if (cerceve == null)
            Primitif(PrimitiveType.Cube, t, "Kapi_Cerceve", new Vector3(x, y + 1.3f, 0.3f), new Vector3(1.6f, 2.6f, 0.2f), mKapiCerceve, d2);
        acikKapi = Model("Kapi_Panel", t, new Vector3(x, y, 0.22f), new Vector3(0f, 2.4f, 0f), d2);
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
        p.AddComponent<RolIpucu>().GorenRol = Rol.Beden; // sadece BEDEN görür (ortak penceresinde), Kafa'ya tarif eder
    }

    static GameObject Catlak(Transform ebeveyn, Vector3 camUstu)
    {
        // Camın üstünde kırmızı X — sadece KAFA görür (ortak penceresinde); ölçekli cama bağlanmasın diye bölüme bağlı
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
        go.AddComponent<GolgeYansitici>().Bolum = bolum; // ışıklı şeritteyken sayfaya gölgesi düşer
        return k;
    }
}
