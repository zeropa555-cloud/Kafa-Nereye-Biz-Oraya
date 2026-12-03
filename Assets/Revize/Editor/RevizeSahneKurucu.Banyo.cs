// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.Banyo.cs
// Mekanik: Banyo dünyasını (14-16. bölümler: su, kâğıt gemiler, eriyen mürekkep duvarları) ve
//          Büyüteç bölümlerini (17-18) sahneye kurar.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Banyo dünyasını (14-16. bölümler: su, kâğıt gemiler, eriyen mürekkep duvarları) ve Büyüteç bölümlerini (17-18) sahneye kurar.
// Builds the Bathroom world (levels 14-16: water, paper boats, melting ink walls) and the Magnifier levels (17-18) into the scene.

using System.Linq;
using KafaNereye;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>Banyo #24: 14-16 (No 13-15) x 2800/3000/3200; Büyüteç #25: 17-18 (No 16-17) x 3400/3600; havuz tabanı y -3 — pool floor y -3</summary>
public static partial class RevizeSahneKurucu
{
    static Material mSu, mSuYuzey, mGemi, mGemiSerit, mYelken, mPorselen, mKrom, mMuslukKirmizi, mTipa, mKuvetSu;

    static void BanyoMateryalleri()
    {
        if (mSu != null) return;
        mSu = SaydamMat("2D_Su", new Color32(96, 176, 240, 255), 0.55f);
        mSuYuzey = Mat("2D_SuYuzey", new Color32(52, 120, 200, 255), true);
        mGemi = Mat("2D_KagitGemi", new Color32(250, 250, 246, 255), true);
        mGemiSerit = Mat("2D_KagitGemiSerit", new Color32(90, 150, 230, 255), true);
        mYelken = Mat("2D_GemiBayrak", new Color32(255, 138, 61, 255), true);
        mPorselen = Mat("3D_Porselen", new Color32(232, 234, 240, 255), false, 0.4f); // Parlama azaltıldı — Less glare
        mKrom = Mat("3D_Krom", new Color32(200, 206, 216, 255), false, 0.9f);
        mMuslukKirmizi = Mat("3D_MuslukKirmizi", new Color32(224, 70, 70, 255), false, 0.5f);
        mTipa = Mat("3D_Tipa", new Color32(40, 42, 50, 255), false, 0.4f);
        mKuvetSu = SaydamMat("3D_KuvetSu", new Color32(110, 190, 245, 255), 0.6f);
    }

    /// <summary>URP Unlit, yarı saydam malzeme (su için) — Transparent unlit material for water</summary>
    static Material SaydamMat(string ad, Color renk, float alfa)
    {
        var s = Shader.Find("Universal Render Pipeline/Unlit");
        if (s == null) s = Shader.Find("Unlit/Transparent");
        var m = new Material(s) { name = ad };
        renk.a = alfa;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
        if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
        if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1f);
        if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0f);
        if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0f);
        m.SetOverrideTag("RenderType", "Transparent");
        m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        m.renderQueue = (int)RenderQueue.Transparent;
        return Kaydet(m, ad);
    }

    // Parçalar — Parts
    /// <summary>Islak kâğıtta kalem tutmaz: havuzun üstüne köprü çizilemesin — Pen ban so no bridge can be drawn over the pool</summary>
    static void KalemYasakAlan(Transform t, float xMin, float xMax, float yMin, float yMax)
    {
        var go = new GameObject("KalemYasak_Islak");
        go.layer = d2;
        go.transform.SetParent(t, false);
        go.transform.position = new Vector3((xMin + xMax) / 2f, (yMin + yMax) / 2f, 0f);
        var c = go.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        c.size = new Vector2(xMax - xMin, yMax - yMin);
        go.AddComponent<KalemYasak>();
    }

    /// <summary>Kâğıt gemi: suyla iner-kalkar, tek yönlü platform; deckTop kuru havuzdaki güverte — Paper boat: one-way platform riding the water</summary>
    static Rigidbody2D KagitGemi(Transform t, string ad, float x, float deckTop, float gen)
    {
        const float kal = 0.4f;
        var go = Kutu2D(t, ad, x, deckTop - kal / 2f, gen, kal, mGemi);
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
        // Ebeveyn ölçeği (gen, 0,4, 2): çocukların yerel ölçüleri buna bölünür — Child local scales are divided by the parent scale
        Primitif(PrimitiveType.Cube, go.transform, "Serit", new Vector3(0f, -0.2f, -0.02f), new Vector3(1.005f, 0.25f, 1.02f), mGemiSerit, d2);
        Primitif(PrimitiveType.Cube, go.transform, "Direk", new Vector3(0f, 0.5f + 0.7f / kal, 0f), new Vector3(0.12f / gen, 1.4f / kal, 0.05f), mMurekkep, d2);
        Primitif(PrimitiveType.Cube, go.transform, "Bayrak", new Vector3(0.42f / gen, 0.5f + 1.1f / kal, 0f), new Vector3(0.7f / gen, 0.5f / kal, 0.05f), mYelken, d2);
        return rb;
    }

    static GameObject MurekkepDuvar(Transform t, string ad, float x, float yMin, float yMax, float gen = 1f)
    {
        return Kutu2D(t, ad, x, (yMin + yMax) / 2f, gen, yMax - yMin, mMurekkep);
    }

    static SuAlani SuKur(Bolum b, float xMin, float xMax, float taban, float tavan, float dolma, float tipaHizi, float dogal, bool tipa)
    {
        BanyoMateryalleri();
        var t = b.transform;
        var su = Primitif(PrimitiveType.Quad, t, "Su", new Vector3((xMin + xMax) / 2f, taban + 0.5f, -0.7f), new Vector3(xMax - xMin, 1f, 1f), mSu, d2);
        su.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        var yuzey = Primitif(PrimitiveType.Cube, t, "SuYuzey", new Vector3((xMin + xMax) / 2f, taban, -0.72f), new Vector3(xMax - xMin, 0.08f, 0.05f), mSuYuzey, d2);
        yuzey.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

        var a = b.gameObject.AddComponent<SuAlani>();
        a.Bolum = b;
        a.Havuzlar = new[] { new SuAlani.Havuz { XMin = xMin, XMax = xMax, TabanY = taban, Su = su.transform, Yuzey = yuzey.transform } };
        a.Taban = taban; a.Tavan = tavan;
        a.DolmaHizi = dolma; a.BosalmaHizi = tipaHizi; a.DogalBosalma = dogal; a.TipaVar = tipa;
        b.SuBaslangic = taban;
        return a;
    }

    /// <summary>Odadaki küvet: arka duvar boyunca, başta musluk, isteğe bağlı tıpa — Room bathtub along the back wall, tap first, optional plug</summary>
    static void Kuvet(Bolum b, SuAlani a, float xMin, float xMax, float tipaX = float.NaN)
    {
        BanyoMateryalleri();
        var t = b.transform;
        float cx = (xMin + xMax) / 2f, w = xMax - xMin;
        const float zM = 58f, d = 3.4f, h = 1f;
        Kutu3D(t, "Kuvet_Taban", new Vector3(cx, 0.1f, zM), new Vector3(w, 0.2f, d), mPorselen);
        Kutu3D(t, "Kuvet_On", new Vector3(cx, h / 2f, zM - d / 2f + 0.15f), new Vector3(w, h, 0.3f), mPorselen);
        Kutu3D(t, "Kuvet_Arka", new Vector3(cx, h / 2f, zM + d / 2f - 0.15f), new Vector3(w, h, 0.3f), mPorselen);
        Kutu3D(t, "Kuvet_Sol", new Vector3(xMin + 0.15f, h / 2f, zM), new Vector3(0.3f, h, d), mPorselen);
        Kutu3D(t, "Kuvet_Sag", new Vector3(xMax - 0.15f, h / 2f, zM), new Vector3(0.3f, h, d), mPorselen);
        KuvetGorunumu(t, cx, w, zM, d, h);   // Fayans kaplama ve yuvarlak porselen kenar (Blender) — tiled surround and rounded porcelain rim
        var kok = new GameObject("Kuvet");
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = new Vector3(cx, 0f, zM);
        var suyu = Primitif(PrimitiveType.Cube, kok.transform, "KuvetSu", new Vector3(0f, 0.15f, 0f), new Vector3(w - 0.6f, 0.06f, d - 0.6f), mKuvetSu, d3);
        suyu.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        a.KuvetSu = suyu.transform;
        a.KuvetMinY = 0.15f; a.KuvetMaxY = 0.92f;
        // Yüzen oyuncaklar: su yükselince onlar da yükselir — floating toys: they rise with the water
        a.Yuzenler = KuvetYuzenleri(t, xMin, xMax, zM, 0.2f);   // 0,2 = küvet tabanının üstü — top of the tub floor

        // Tıklama kutusu öne/yukarı taşar ki küvet kenarından önce musluğa çarpsın — Click box sticks out so the tap is hit before the tub rim
        float mx = xMin + 1.1f;
        var m = new GameObject("Musluk");
        m.layer = d3;
        m.transform.SetParent(t, false);
        m.transform.position = new Vector3(mx, 0f, zM + d / 2f - 0.3f);
        var mc = m.AddComponent<BoxCollider>();
        mc.center = new Vector3(0f, 1.55f, -0.5f);
        mc.size = new Vector3(1.6f, 1.5f, 1.8f);
        m.AddComponent<SuMuslugu>().Alan = a;
        // Blender batarya: kenara oturan boru, küvete uzanan ağız, taşma deliği kapağı — Blender tap: riser on the rim, spout into the tub, overflow plate
        bool modelli = Model("Banyo_Musluk", m.transform, Vector3.zero, new Vector3(0f, 1.49f, 0f), d3) != null;
        if (!modelli)
        {
            Primitif(PrimitiveType.Cylinder, m.transform, "Boru", new Vector3(0f, 1.25f, 0.05f), new Vector3(0.22f, 0.25f, 0.22f), mKrom, d3);
            var agiz = Primitif(PrimitiveType.Cylinder, m.transform, "Agiz", new Vector3(0f, 1.5f, -0.35f), new Vector3(0.18f, 0.4f, 0.18f), mKrom, d3);
            agiz.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }
        var kol = new GameObject("Kol").transform;
        kol.SetParent(m.transform, false);
        kol.localPosition = new Vector3(0f, modelli ? 1.7f : 1.8f, modelli ? 0.05f : 0.05f);
        if (Model("Banyo_MuslukKol", kol, Vector3.zero, new Vector3(0f, 0.237f, 0f), d3) == null)
        {
            Primitif(PrimitiveType.Cylinder, kol, "Mil", Vector3.zero, new Vector3(0.12f, 0.12f, 0.12f), mKrom, d3);
            Primitif(PrimitiveType.Cube, kol, "KolX", new Vector3(0f, 0.12f, 0f), new Vector3(0.7f, 0.12f, 0.14f), mMuslukKirmizi, d3);
            Primitif(PrimitiveType.Cube, kol, "KolZ", new Vector3(0f, 0.12f, 0f), new Vector3(0.14f, 0.12f, 0.7f), mMuslukKirmizi, d3);
        }
        a.MuslukKolu = kol;
        // Su akışı ağzın ucundan suya iner — the stream falls from the spout mouth into the water
        var akis = Primitif(PrimitiveType.Cylinder, m.transform, "Akis", modelli ? new Vector3(0f, 0.85f, -0.74f) : new Vector3(0f, 1.0f, -0.72f), new Vector3(0.1f, 0.45f, 0.1f), mKuvetSu, d3);
        akis.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        akis.SetActive(false);
        a.MuslukAkis = akis;
        Tabela(t, "MUSLUK\nsol tık: aç / kapat", new Vector3(mx, 2.7f, zM + d / 2f + 0.25f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);

        if (!float.IsNaN(tipaX))
        {
            var tp = new GameObject("Tipa");
            tp.layer = d3;
            tp.transform.SetParent(t, false);
            tp.transform.position = new Vector3(tipaX, 0f, zM - d / 2f + 0.15f);
            var tc = tp.AddComponent<BoxCollider>();
            tc.center = new Vector3(0f, 1.35f, 0f);
            tc.size = new Vector3(1.4f, 1.1f, 1.2f);
            var sm = tp.AddComponent<SuMuslugu>();
            sm.Alan = a; sm.Tipa = true;
            var topuz = new GameObject("Topuz").transform;
            topuz.SetParent(tp.transform, false);
            // Blender tıpa: küvetin dibindeki giderde durur; çekilince zinciriyle kenarın üstüne çıkar
            // Blender plug: sits in the drain on the tub floor; when pulled it comes up onto the rim on its chain
            bool tipaModel = Model("Banyo_Tipa", topuz, Vector3.zero, new Vector3(0f, 0.33f, 0f), d3) != null;
            topuz.localPosition = tipaModel ? new Vector3(0f, 0.29f, 1.1f) : new Vector3(0f, 1.15f, 0f);
            if (tipaModel)
            {
                Model("Banyo_Gider", DuvarKok(t, "Gider", tp.transform.position + new Vector3(0f, 0.2f, 1.1f), 0f), Vector3.zero, new Vector3(0f, 0.02f, 0f), d3);
                a.TipaAcikOfset = new Vector3(0f, 0.94f, -0.85f);                        // Kenarın üstüne — onto the rim
                var zincir = Primitif(PrimitiveType.Cylinder, t, "TipaZinciri", Vector3.zero, new Vector3(0.035f, 0.5f, 0.035f), mKrom, d3);
                var zc = zincir.GetComponent<Collider>(); if (zc != null) Object.DestroyImmediate(zc);
                a.TipaZincir = zincir.transform;
                a.TipaZincirUcu = tp.transform.position + new Vector3(0f, 1.14f, 0.36f);  // Kenarın iç ucu — the rim's inner edge
            }
            if (!tipaModel)
            {
                Primitif(PrimitiveType.Sphere, topuz, "Top", Vector3.zero, Vector3.one * 0.38f, mTipa, d3);
                Primitif(PrimitiveType.Cylinder, topuz, "Zincir", new Vector3(0f, -0.35f, 0.25f), new Vector3(0.05f, 0.35f, 0.05f), mKrom, d3);
            }
            a.TipaTopuz = topuz;
            Tabela(t, "TIPA\nsol tık: suyu boşalt", new Vector3(tipaX, 2.3f, zM - d / 2f + 0.1f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        }
    }

    static void SalterY(Bolum b, float x, float y)
    {
        Salter(b, x);
        var s = b.transform.GetChild(b.transform.childCount - 1);
        s.position = new Vector3(x, y, 0f);
    }

    // 14. bölüm: Musluk (No 13, x 2800) — Level 14: Tap
    static void BolumBanyo1()
    {
        var b = YeniBolum(13, "Musluk",
            "BEDEN musluğu açınca sayfada su yükselir, kâğıt gemiler de onunla. KAFA gemiye binsin; gemi rafın hizasına gelince \"DUR!\" desin. Suya düşen KAFA'nın mürekkebi akar.",
            new Vector3(2796f, 1.2f, 0f), true, new Vector3(2799f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç, 15 m havuz (iki gemi), yüksek uçurum, önünde alçak tavanlı raf — 2D: start, 15 m pool, cliff, low shelf
        Kutu2D(t, "Zemin_Bas", 2799f, -2f, 14f, 4f, mKagitZemin);
        Kutu2D(t, "Havuz_Taban", 2813.5f, -3.5f, 15f, 1f, mKagitZemin);
        Kutu2D(t, "Zemin_Ucurum", 2830.5f, 0.25f, 19f, 8.5f, mKagitZemin); // 2821 .. 2840, üstü 4,5
        Kutu2D(t, "Raf_Tavan", 2824f, 10.75f, 6f, 6.5f, mKagitZemin);       // 2821 .. 2827, y 7,5 .. 14 (raf ağzı 3 m) — shelf gap 3 m
        Cikis(b, 2836f, 4.5f, out GameObject _);
        KalemYasakAlan(t, 2800f, 2842f, -4f, 16f);

        var a = SuKur(b, 2806f, 2821f, -3f, 5f, 0.8f, 0f, 0.35f, false);
        a.Gemiler = new[] { KagitGemi(t, "Gemi_1", 2809.5f, -2.75f, 3f), KagitGemi(t, "Gemi_2", 2815.5f, -2.75f, 3f) };
        a.GemiTaban = new[] { -2.75f, -2.75f };
        Tabela(t, "Islak kâğıtta kalem tutmaz.\nBEDEN musluğu açsın: gemiler yükselir", new Vector3(2812f, 7f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Rafa girmek için\ngemi tam hizada olmalı", new Vector3(2824f, 9.2f, -1.2f), Quaternion.identity, 0.045f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Suya düşme!", new Vector3(2813.5f, -1.4f, -0.9f), Quaternion.identity, 0.045f, new Color32(52, 120, 200, 255), d2);

        Oda3D(t, new Vector3(2816f, 0f, 50f), new Vector2(44f, 20f));
        Kuvet(b, a, 2805f, 2822f);
        BanyoKabuk(t, 2816f);            // Tavanlı, fayanslı gerçek banyo — a real tiled bathroom with a ceiling
        // Kâğıt gemiler, gemi rafı, su ölçer, katlama taburesi; gemiler de suyla yükselir — paper boats, boat shelf, water gauge, folding stool; the boats ride the water too
        a.Yuzenler = a.Yuzenler.Concat(MuslukSusleri(t, 2816f, 2805f, 2822f, 58f)).ToArray();
        Cikis3D(b, new Vector3(2834f, 0f, 44f));
        Tabela(t, "Sayfadaki su küvetle birlikte yükselir.\nKAFA \"DUR!\" deyince musluğu kapat", new Vector3(2828f, 2.2f, 59.95f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new KutuNet[0];
    }

    // 15. bölüm: Mürekkep Duvar (No 14, x 3000) — Level 15: Ink Wall
    static void BolumBanyo2()
    {
        var b = YeniBolum(14, "Mürekkep Duvar",
            "Su mürekkep duvarlarını eritir. KAFA yüksekte beklesin, BEDEN suyu yükseltip duvarları eritsin, sonra tıpayı çekip suyu boşaltsın. Aşağıdaki şalter BEDEN'in kapısını açar.",
            new Vector3(2998f, 3.2f, 0f), true, new Vector3(2999f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: kule (su çıkamaz), 30 m havuz, iki mürekkep duvarı, dipte şalter ve çıkış — 2D: dry tower, pool, ink walls, switch at bottom
        Kutu2D(t, "Zemin_Kule", 3000f, -1f, 12f, 6f, mKagitZemin);          // 2994 .. 3006, üstü 2
        Kutu2D(t, "Zemin_Havuz", 3021f, -3.5f, 30f, 1f, mKagitZemin);
        Kutu2D(t, "Havuz_SagDuvar", 3041f, 2f, 10f, 12f, mKagitZemin);       // 3036 .. 3046, üstü 8
        var w1 = MurekkepDuvar(t, "MurekkepDuvar_1", 3015f, -3f, 2f);
        var w2 = MurekkepDuvar(t, "MurekkepDuvar_2", 3026f, -3f, 2f);
        SalterY(b, 3030f, -3f);
        Cikis(b, 3033.5f, -3f, out GameObject _);
        KalemYasakAlan(t, 3000f, 3046f, -4f, 16f);

        var a = SuKur(b, 3006f, 3036f, -3f, 1.6f, 1.0f, 1.5f, 0f, true);
        a.Duvarlar = new[] { w1, w2 };
        a.ErimeY = new[] { -1.0f, 1.2f };
        Tabela(t, "Mürekkep duvarlar\nsu değince erir", new Vector3(3020.5f, 4.6f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Kulede bekle:\nsu buraya çıkamaz", new Vector3(3000f, 5f, -0.4f), Quaternion.identity, 0.045f, new Color32(52, 120, 200, 255), d2);
        Tabela(t, "ŞALTER\nBEDEN'in kapısını açar", new Vector3(3030f, 0f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);

        // 3D: küvet (musluk solda, tıpa sağda), şalterle açılan bölme kapısı — 3D: tub, switch-opened partition door
        Oda3D(t, new Vector3(3018f, 0f, 50f), new Vector2(44f, 20f));
        Kuvet(b, a, 3005f, 3028f, 3026.5f);
        Kutu3D(t, "Bolme_A", new Vector3(3031f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);  // z 40 .. 55
        Kutu3D(t, "Bolme_B", new Vector3(3031f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);     // z 58 .. 60
        var kapi = Kutu3D(t, "Kapi3D", new Vector3(3031f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi.AddComponent<KapiInen>().Bolum = b;
        KapiGorunumu(kapi, "Banyo_Kapi", 3f);   // Buzlu camlı, ördek levhalı banyo kapısı — a bathroom door with frosted glass and a duck plaque
        b.KapiGecisX = 3031.8f;
        BanyoKabuk(t, 3018f);            // Tavanlı, fayanslı gerçek banyo; bölmeler tavana uzar — a real tiled bathroom; partitions reach the ceiling
        Kutu3D(t, "Lento", new Vector3(3031f, 4f, 56.5f), new Vector3(1f, 2f, 3f), Mat("3D_BanyoBoya", new Color32(240, 238, 248, 255), false, 0.2f));   // Kapının üstü — above the door
        MurekkepSusleri(t, 3018f);       // Mürekkep çizimli duvar, mürekkep taburesi, sünger kovası — ink-drawn wall, ink stool, sponge bucket
        Cikis3D(b, new Vector3(3036f, 0f, 44f));
        Tabela(t, "Bu kapıyı KAFA açar\n(sayfanın dibindeki şalter)", new Vector3(3030.35f, 2.2f, 52f), Quaternion.Euler(0f, 90f, 0f), 0.045f, Color.white, d3);
        b.Kutular = new KutuNet[0];
    }

    // 16. bölüm: Taşkın (No 15, x 3200) — Level 16: Flood
    static void BolumBanyo3()
    {
        var b = YeniBolum(15, "Taşkın",
            "Hepsi bir arada: gemiler, eriyen duvar, tıpa ve sarı plaka. Su çok yükselirse ortadaki adacık batar; kırmızı duvarı BEDEN plakayla kaldırmadan KAFA'yı orada bekletmeyin.",
            new Vector3(3196f, 1.2f, 0f), false, new Vector3(3199f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: 2 gemi | eriyen duvar | adacık | kırmızı duvar (plaka) | 3. gemi | uçurum — 2D layout left to right
        Kutu2D(t, "Zemin_Bas", 3199f, -2f, 14f, 4f, mKagitZemin);
        Kutu2D(t, "Havuz_Taban", 3221.5f, -3.5f, 31f, 1f, mKagitZemin);
        Kutu2D(t, "Zemin_Adacik", 3223.5f, -0.5f, 5f, 7f, mKagitZemin);     // 3221 .. 3226, üstü 3
        Kutu2D(t, "Zemin_Ucurum", 3243.5f, 1.25f, 13f, 10.5f, mKagitZemin); // 3237 .. 3250, üstü 6,5
        var w1 = MurekkepDuvar(t, "MurekkepDuvar_1", 3219.5f, -3f, 10f);
        var engel = Kutu2D(t, "Engel", 3227f, 3.5f, 1f, 13f, mEngel);       // y -3 .. 10: altından da geçilmez — cannot pass underneath either
        Cikis(b, 3246f, 6.5f, out GameObject kapi);
        b.AcilincaGizle = new[] { engel };
        b.AcilincaGoster = new[] { kapi };
        KalemYasakAlan(t, 3200f, 3252f, -4f, 18f);

        var a = SuKur(b, 3206f, 3237f, -3f, 5f, 0.9f, 1.6f, 0f, true);
        a.Gemiler = new[]
        {
            KagitGemi(t, "Gemi_1", 3209.5f, -2.75f, 3f),
            KagitGemi(t, "Gemi_2", 3215.5f, -2.75f, 3f),
            KagitGemi(t, "Gemi_3", 3231.5f, -2.75f, 4f),
        };
        a.GemiTaban = new[] { -2.75f, -2.75f, -2.75f };
        a.Duvarlar = new[] { w1 };
        a.ErimeY = new[] { 2.5f };
        Tabela(t, "Bu duvarı BEDEN kaldırır\n(odadaki sarı plaka)", new Vector3(3229.5f, 8.6f, -0.4f), Quaternion.identity, 0.045f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Adacık su yükselince batar!", new Vector3(3223.5f, 4.4f, -0.4f), Quaternion.identity, 0.04f, new Color32(52, 120, 200, 255), d2);

        Oda3D(t, new Vector3(3218f, 0f, 50f), new Vector2(44f, 20f));
        Kuvet(b, a, 3205f, 3227f, 3225.5f);
        Plaka(b, new Vector3(3232f, 0f, 50f));
        BanyoKabuk(t, 3218f);            // Tavanlı, fayanslı gerçek banyo — a real tiled bathroom with a ceiling
        TaskinSusleri(t, 3218f);         // Kaygan zemin uyarısı, su birikintileri, kova ve paspas — wet-floor sign, puddles, bucket and mop
        Cikis3D(b, new Vector3(3236f, 0f, 44f));
        Tabela(t, "Kutuyu sarı plakaya koy:\nKAFA'nın kırmızı duvarı kalkar", new Vector3(3233f, 2.2f, 59.95f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d3);
        b.Kutular = new[] { Kutu(new Vector3(3201f, 0.6f, 51f), "Kutu_Banyo", b) };
    }

    // Büyüteç #25: 17-18. bölümler (No 16-17), x 3400 ve 3600 — Magnifier: levels 17-18
    static Material mAyna, mMercek, mMercekHalka, mBuyutecSap, mBuyutecCerceve, mBuyutecCam;

    static void BuyutecMateryalleri()
    {
        if (mAyna != null) return;
        mAyna = Mat("3D_BanyoAynasi", new Color32(206, 222, 238, 255), false, 0.95f);
        mMercek = SaydamMat("2D_Mercek", new Color32(200, 170, 255, 255), 0.16f);
        mMercekHalka = Mat("2D_MercekHalka", new Color32(150, 110, 230, 255), true);
        mBuyutecSap = Mat("3D_BuyutecSap", new Color32(70, 52, 40, 255), false, 0.3f);
        mBuyutecCerceve = Mat("3D_BuyutecCerceve", new Color32(220, 180, 70, 255), false, 0.8f);
        mBuyutecCam = SaydamMat("3D_BuyutecCam", new Color32(190, 225, 255, 255), 0.45f);
    }

    /// <summary>Sayfadaki mercek: yarı saydam disk + mor halka (yarıçap 1; BuyutecAlani ölçekler) — Lens on the page, radius 1</summary>
    static Transform MercekKur(Transform t)
    {
        var kok = new GameObject("Mercek");
        kok.layer = d2;
        kok.transform.SetParent(t, false);
        kok.transform.position = new Vector3(0f, 0f, -0.9f);
        var disk = Primitif(PrimitiveType.Quad, kok.transform, "Disk", Vector3.zero, Vector3.one * 2f, mMercek, d2);
        disk.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        const int n = 24;
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            var p = Primitif(PrimitiveType.Cube, kok.transform, "Halka", new Vector3(Mathf.Cos(a), Mathf.Sin(a), -0.02f),
                new Vector3(0.28f, 0.05f, 0.02f), mMercekHalka, d2);
            p.transform.localRotation = Quaternion.Euler(0f, 0f, a * Mathf.Rad2Deg + 90f);
            p.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
        return kok.transform;
    }

    /// <summary>Minik platform: asıl boyutunda kurulur, oyunda küçük başlar — Built full size, starts shrunk in play</summary>
    static Transform MinikPlatform(Transform t, string ad, float x, float ustY, float gen = 3f)
    {
        return Kutu2D(t, "Basamak_" + ad, x, ustY - 0.25f, gen, 0.5f, mKagitZemin).transform;
    }

    static Transform MinikYazi(Transform t, string yazi, Vector3 konum)
    {
        Tabela(t, yazi, konum, Quaternion.identity, 0.012f, new Color32(120, 70, 220, 255), d2);
        return t.GetChild(t.childCount - 1);
    }

    /// <summary>Büyüteç (tutulan kutu) + banyo aynası + BuyutecAlani — Magnifier (holdable box), mirror and lens area</summary>
    static BuyutecAlani BuyutecKur(Bolum b, Vector3 kutuYeri, float aynaXMin, float aynaXMax)
    {
        BuyutecMateryalleri();
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // büyüteç bir kutu: gölgesi sayfaya düşmesin — magnifier is a box; keep its shadow off the page
        // Ayna lavabo tezgâhının üstünde (1,1 .. 2,8 m), çerçeveli; üstünde ampul dizisi — Mirror above the vanity (1.1 .. 2.8 m), framed; bulb bar above
        var ayna = Kutu3D(t, "BanyoAynasi", new Vector3((aynaXMin + aynaXMax) / 2f, 1.95f, 59.94f), new Vector3(aynaXMax - aynaXMin, 1.7f, 0.05f), mAyna);
        Object.DestroyImmediate(ayna.GetComponent<Collider>());
        var cerceve = Kutu3D(t, "AynaCerceve", new Vector3((aynaXMin + aynaXMax) / 2f, 1.95f, 59.97f), new Vector3(aynaXMax - aynaXMin + 0.3f, 2.0f, 0.03f), mBuyutecCerceve);
        Object.DestroyImmediate(cerceve.GetComponent<Collider>());
        LavaboTezgahi(t, aynaXMin, aynaXMax, 2.98f);

        var k = Kutu(kutuYeri, "Buyutec", b);
        foreach (Transform c in k.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(c.gameObject);
        // Blender büyüteç: pirinç çerçeve, cam, ahşap sap; mercek aynaya bakar — Blender magnifier: brass rim, glass, wooden handle; the lens faces the mirror
        if (Model("Banyo_Buyutec", k.transform, new Vector3(0f, 0.18f, 0f), new Vector3(0f, 1.15f, 0f), d3) == null)   // Sap kutunun tabanına kadar — the handle reaches the box bottom
        {
            Primitif(PrimitiveType.Cylinder, k.transform, "Sap", new Vector3(0f, -0.3f, 0f), new Vector3(0.18f, 0.22f, 0.18f), mBuyutecSap, d3);
            var cr = Primitif(PrimitiveType.Cylinder, k.transform, "Cerceve", new Vector3(0f, 0.2f, 0f), new Vector3(0.95f, 0.06f, 0.95f), mBuyutecCerceve, d3);
            cr.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var cam = Primitif(PrimitiveType.Cylinder, k.transform, "Cam", new Vector3(0f, 0.2f, 0f), new Vector3(0.82f, 0.07f, 0.82f), mBuyutecCam, d3);
            cam.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }
        var gy = k.GetComponent<GolgeYansitici>();
        if (gy != null) Object.DestroyImmediate(gy);
        b.Kutular = new[] { k };

        var a = b.gameObject.AddComponent<BuyutecAlani>();
        a.Bolum = b;
        a.Buyutec = k;
        a.Mercek = MercekKur(t);
        a.AynaSerit = ayna.GetComponent<Renderer>();
        a.AynaXMin = aynaXMin - 0.5f; a.AynaXMax = aynaXMax + 0.5f;
        return a;
    }

    // 17. bölüm: Büyüteç (No 16, x 3400) — Level 17: Magnifier
    static void BolumBuyutec1()
    {
        var b = YeniBolum(16, "Büyüteç",
            "Sayfadaki minik platformlar çok küçük, üstlerinde durulmaz. BEDEN büyüteci tutup aynaya yaklaştırsın: merceğin içindeki platformlar büyür. Büyüteç uzaklaşınca küçülürler, KAFA \"kıpırdama!\" desin.",
            new Vector3(3396f, 1.2f, 0f), true, new Vector3(3399f, 1.1f, 47f));
        var t = b.transform;

        // 2D: 29 m boşluk, beş minik platform (aralar 2 m) — 2D: 29 m gap with five tiny platforms
        Kutu2D(t, "Zemin_Bas", 3399f, -2f, 14f, 4f, mKagitZemin);
        Kutu2D(t, "Zemin_Son", 3441f, -2f, 12f, 4f, mKagitZemin);           // 3435 .. 3447
        SilgiIzi(t, 3406f, 3435f, 9f);
        KalemYasakAlan(t, 3406f, 3435f, -9f, 12f);
        Cikis(b, 3444f, 0f, out GameObject _);
        var ps = new Transform[5];
        for (int i = 0; i < 5; i++) ps[i] = MinikPlatform(t, "Minik_" + (i + 1), 3410.5f + i * 5f, 0f);
        var yazi = MinikYazi(t, "AFERİN! Şimdi yavaşça sağa.", new Vector3(3409f, 2.2f, -0.5f));
        Tabela(t, "Minik platformların üstünde durulmaz.\nBEDEN'in büyüteci onları büyütür", new Vector3(3420.5f, 5.6f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        Oda3D(t, new Vector3(3418f, 0f, 50f), new Vector2(44f, 20f));
        var a = BuyutecKur(b, new Vector3(3401f, 0.6f, 52f), 3405f, 3436f);
        a.Platformlar = ps;
        a.Yazilar = new[] { yazi };
        a.Yaricap = 3.6f;
        a.LensY0 = 0f; a.LensYOlcek = 0f; // tek sıra: mercek hep platformların hizasında — single row: lens stays at platform height
        BanyoKabuk(t, 3418f);            // Tavanlı, fayanslı gerçek banyo — a real tiled bathroom with a ceiling
        BuyutecSusleri(t, 3418f);        // Küvet, paspas, minik şişeler rafı, makyaj aynası — tub, mat, wee-bottle shelf, make-up mirror
        Cikis3D(b, new Vector3(3436f, 0f, 44f));
        Tabela(t, "BÜYÜTEÇ: tut ve aynaya yaklaştır.\nSayfada merceğin içi büyür", new Vector3(3401f, 3.6f, 59.9f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
    }

    // 18. bölüm: Minik Yazı (No 17, x 3600) — Level 18: Tiny Text
    static void BolumBuyutec2()
    {
        var b = YeniBolum(17, "Minik Yazı",
            "İki yol var ama biri yanlış. Doğru yolu sadece büyüteçle okunan minik yazı söylüyor. BEDEN yukarı bakınca mercek de yukarı çıkar. Doğru kapının önündeki şalter BEDEN'in kapısını açar.",
            new Vector3(3596f, 1.2f, 0f), true, new Vector3(3599f, 1.1f, 47f));
        var t = b.transform;

        // 2D: üst sıra (üstü 1,6) gerçek çıkışa, alt sıra (üstü -3,4) sahte kapıya — upper row real exit, lower row fake door
        Kutu2D(t, "Zemin_Bas", 3599f, -2f, 14f, 4f, mKagitZemin);
        Kutu2D(t, "Zemin_Gercek", 3641f, 0.6f, 14f, 2f, mKagitZemin);       // 3634 .. 3648, y -0,4 .. 1,6
        Kutu2D(t, "Zemin_Sahte", 3637f, -4.4f, 6f, 2f, mKagitZemin);        // 3634 .. 3640, üstü -3,4
        SilgiIzi(t, 3606f, 3634f, 9f);
        KalemYasakAlan(t, 3600f, 3650f, -9f, 12f);
        Cikis(b, 3645f, 1.6f, out GameObject _);
        SalterY(b, 3639f, 1.6f);
        // Sahte kapı: çıkış tetiği yok — Fake door: no exit trigger
        if (Kapi2DParcasi(t, 3638f, -3.4f, true) == null)
            Primitif(PrimitiveType.Cube, t, "SahteKapi_Cerceve", new Vector3(3638f, -2.1f, 0.3f), new Vector3(1.6f, 2.6f, 0.2f), mKapiCerceve, d2);
        if (Kapi2DParcasi(t, 3638f, -3.4f, false) == null)
            Primitif(PrimitiveType.Cube, t, "SahteKapi_Panel", new Vector3(3638f, -2.15f, 0.1f), new Vector3(1.3f, 2.4f, 0.2f), mKapi, d2);
        var ps = new Transform[10];
        for (int i = 0; i < 5; i++)
        {
            ps[i] = MinikPlatform(t, "Ust_" + (i + 1), 3610.5f + i * 5f, 1.6f);
            ps[5 + i] = MinikPlatform(t, "Alt_" + (i + 1), 3610.5f + i * 5f, -3.4f);
        }
        var yazi = MinikYazi(t, "ÜSTTEN GİT!\nAlttaki kapı sahte.", new Vector3(3608.5f, -1.2f, -0.5f));
        Tabela(t, "Hangi yol?", new Vector3(3603f, 3.4f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        Oda3D(t, new Vector3(3618f, 0f, 50f), new Vector2(44f, 20f));
        var a = BuyutecKur(b, new Vector3(3600f, 0.6f, 52f), 3605f, 3632f);
        a.Platformlar = ps;
        a.Yazilar = new[] { yazi };
        a.Yaricap = 3f;
        // Göğüs hizasında (y ≈ 1,4) mercek alt sırada, yukarı bakınca (y ≈ 3) üst sırada — Chest height = lower row, looking up = upper row
        a.LensY0 = -2.4f; a.LensYOlcek = 2f; a.LensYMin = -3.6f; a.LensYMax = 2f;
        Kutu3D(t, "Bolme_A", new Vector3(3633f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);  // z 40 .. 55
        Kutu3D(t, "Bolme_B", new Vector3(3633f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);     // z 58 .. 60
        var kapi = Kutu3D(t, "Kapi3D", new Vector3(3633f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi.AddComponent<KapiInen>().Bolum = b;
        KapiGorunumu(kapi, "Banyo_Kapi", 3f);   // Buzlu camlı, ördek levhalı banyo kapısı — a bathroom door with frosted glass and a duck plaque
        b.KapiGecisX = 3633.8f;
        BanyoKabuk(t, 3618f);            // Tavanlı, fayanslı gerçek banyo; bölmeler tavana uzar — a real tiled bathroom with a ceiling; partitions reach the ceiling
        Kutu3D(t, "Lento", new Vector3(3633f, 4f, 56.5f), new Vector3(1f, 2f, 3f), Mat("3D_BanyoBoya", new Color32(240, 238, 248, 255), false, 0.2f));   // Kapının üstü: duvarın boyalı kısmı — above the door: the painted part of the wall
        MinikYaziSusleri(t, 3618f);      // Göz tablosu, havlu askısı, çamaşır sepeti, paspas — eye chart, towel rail, laundry basket, mat
        Cikis3D(b, new Vector3(3637f, 0f, 44f));
        Tabela(t, "Yukarı bakarak tutarsan\nmercek de yukarı çıkar", new Vector3(3610f, 3.75f, 59.9f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        Tabela(t, "Bu kapıyı KAFA açar\n(doğru kapının önündeki şalter)", new Vector3(3632.35f, 2.2f, 52f), Quaternion.Euler(0f, 90f, 0f), 0.045f, Color.white, d3);
    }

    // Dünya teması: banyo (karo, lastik ördek, sabun, diş fırçası, havlu) — World theme: bathroom
    static void Banyo(Transform kok)
    {
        Ortu(kok, "Banyo", 2780f, 3662f, DunyaMat("BanyoKaro", new Color32(112, 170, 182, 255), 0.3f)); // Gözü yormasın: beyaz yerine camgöbeği karo, beyaz küvet öne çıkar — Easy on the eyes: teal tiles, the white tub stands out
        var sari = DunyaMat("Ordek", new Color32(255, 214, 60, 255), 0.5f);
        var turuncu = DunyaMat("OrdekGaga", new Color32(255, 138, 61, 255), 0.4f);
        var siyah = DunyaMat("OrdekGoz", new Color32(30, 30, 36, 255), 0.4f);
        var sabun = DunyaMat("Sabun", new Color32(246, 170, 200, 255), 0.6f);
        var bardak = DunyaMat("DisBardagi", new Color32(150, 210, 230, 255), 0.7f);
        var firca = DunyaMat("DisFircasi", new Color32(180, 140, 255, 255), 0.4f);
        var havlu = DunyaMat("Havlu", new Color32(200, 186, 240, 255), 0.05f);
        var havluSerit = DunyaMat("HavluSerit", new Color32(250, 250, 250, 255), 0.05f);

        foreach (var (x, z, yaw) in new[] { (2848f, 74f, 20f), (3058f, 36f, -40f), (3262f, 76f, 160f), (3452f, 40f, 60f), (3655f, 76f, -120f) })
        {
            var e = Esyakok(kok, "LastikOrdek", new Vector3(x, -1f, z), yaw);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 2.6f, 0f), new Vector3(7f, 5f, 5.4f), sari);
            Parca(e, PrimitiveType.Sphere, new Vector3(2.4f, 5.6f, 0f), Vector3.one * 3.6f, sari);
            Parca(e, PrimitiveType.Sphere, new Vector3(4.3f, 5.3f, 0f), new Vector3(1.8f, 0.8f, 1.4f), turuncu);
            foreach (int k in new[] { -1, 1 })
                Parca(e, PrimitiveType.Sphere, new Vector3(3.4f, 6.3f, k * 1.1f), Vector3.one * 0.5f, siyah);
            Parca(e, PrimitiveType.Sphere, new Vector3(-3.3f, 3.6f, 0f), new Vector3(1.6f, 2f, 2.4f), sari);
        }
        foreach (var (x, z) in new[] { (2878f, 38f), (3140f, 80f), (3520f, 82f) })
        {
            var e = Esyakok(kok, "Sabun", new Vector3(x, -1f, z), x % 50f);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 1.4f, 0f), new Vector3(8f, 2.8f, 5f), sabun);
        }
        foreach (var (x, z) in new[] { (2950f, 78f), (3180f, 36f), (3580f, 36f) })
        {
            var e = Esyakok(kok, "DisFircasi", new Vector3(x, -1f, z));
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 3f, 0f), new Vector3(4f, 3f, 4f), bardak);
            Parca(e, PrimitiveType.Cylinder, new Vector3(0.6f, 7f, 0f), new Vector3(0.5f, 4f, 0.5f), firca, new Vector3(0f, 0f, -10f));
            Parca(e, PrimitiveType.Cube, new Vector3(1.1f, 10.8f, 0f), new Vector3(0.8f, 1.6f, 0.9f), havluSerit, new Vector3(0f, 0f, -10f));
        }
        var hv = Esyakok(kok, "Havlu", new Vector3(3105f, -1f, 34f), 15f);
        Parca(hv, PrimitiveType.Cube, new Vector3(0f, 1f, 0f), new Vector3(14f, 2f, 9f), havlu);
        Parca(hv, PrimitiveType.Cube, new Vector3(0f, 1.02f, 3.2f), new Vector3(14.1f, 2.02f, 0.8f), havluSerit);

        // KAFA'nın sayfası: ıslak, lavanta karolu kâğıt — KAFA's page: wet, lavender-tiled paper
        SayfaKagidi(kok, "Banyo", 2780f, 3662f, "BanyoKaro", (x, y) =>
        {
            Color zemin = new Color32(238, 234, 250, 255), derz = new Color32(206, 196, 238, 255);
            return x % 64 < 2 || y % 64 < 2 ? derz : ((x / 64 + y / 64) % 2 == 0 ? zemin : Color.Lerp(zemin, Color.white, 0.5f));
        });
    }
}
