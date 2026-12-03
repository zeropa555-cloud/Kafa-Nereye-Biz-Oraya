// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.OyunOdasi.cs
// Mekanik: Oyun Odası dünyası: yeni mekaniklerin bölümleri (#32 Terazi ilk bölümü, No 21, x 4600).
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Oyun Odası dünyası: yeni mekaniklerin bölümleri (#32 Terazi ilk bölümü, No 21, x 4600).
// Playroom world: levels for the new mechanics (#32 Scale is the first, No 21, x 4600).

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    const float OyunOdasiX0 = 4580f, OyunOdasiX1 = 6062f; // Yeni bölüm eklendikçe X1 büyür — X1 grows as levels are added

    static Material mTeraziPlatform, mTeraziGovde, mTeraziKefe;

    static void TeraziMateryalleri()
    {
        // Sözlük her kurulumda baştan yaratılır; malzemeler de yeniden eklenmeli (yoksa ikinci kurulumda anahtar bulunamaz)
        // The dictionary is rebuilt every build, so re-add the materials too (otherwise the second build misses keys)
        if (mTeraziPlatform != null && malzHaritasi.ContainsKey("TeraziIp")) return;
        mTeraziPlatform = Mat("2D_TeraziPlatform", new Color32(214, 170, 70, 255), true);
        mTeraziGovde = Mat("3D_TeraziGovde", new Color32(190, 150, 70, 255), false, 0.7f);
        mTeraziKefe = Mat("3D_TeraziKefe", new Color32(210, 214, 222, 255), false, 0.85f);
        // Blender modelindeki malzeme adları — Material names in the Blender model
        malzHaritasi["Pirinc"] = mTeraziGovde;
        malzHaritasi["PirincKoyu"] = Mat("3D_PirincKoyu", new Color32(140, 100, 40, 255), false, 0.6f);
        malzHaritasi["TeraziKefe"] = mTeraziKefe;
        malzHaritasi["TeraziIbre"] = Mat("3D_TeraziIbre", new Color32(214, 56, 48, 255), false, 0.4f);
        malzHaritasi["TeraziAhsap"] = Mat("3D_TeraziAhsap", new Color32(120, 72, 40, 255), false, 0.3f);
        malzHaritasi["TeraziIp"] = Mat("2D_TeraziIp", new Color32(232, 210, 158, 255), true);
        malzHaritasi["OyuncakAhsap"] = Mat("3D_OyuncakAhsap", new Color32(200, 146, 92, 255), false, 0.3f);
        malzHaritasi["OyuncakKirmizi"] = Mat("3D_OyuncakKirmizi", new Color32(222, 62, 54, 255), false, 0.45f);
        malzHaritasi["OyuncakMavi"] = Mat("3D_OyuncakMavi", new Color32(60, 118, 222, 255), false, 0.45f);
        malzHaritasi["OyuncakSari"] = Mat("3D_OyuncakSari", new Color32(246, 200, 52, 255), false, 0.45f);
        malzHaritasi["OyuncakYesil"] = Mat("3D_OyuncakYesil", new Color32(70, 180, 96, 255), false, 0.45f);
        malzHaritasi["OyuncakBeyaz"] = Mat("3D_OyuncakBeyaz", new Color32(246, 246, 240, 255), false, 0.5f);
        malzHaritasi["OyuncakKoyu"] = Mat("3D_OyuncakKoyu", new Color32(44, 44, 54, 255), false, 0.4f);
        // Vantilatör ve yelkenli (#33) — Fan and sail cart
        malzHaritasi["VantilatorMetal"] = Mat("3D_VantilatorMetal", new Color32(206, 212, 222, 255), false, 0.8f);
        malzHaritasi["VantilatorKrem"] = Mat("3D_VantilatorKrem", new Color32(238, 226, 196, 255), false, 0.45f);
        malzHaritasi["VantilatorNane"] = Mat("3D_VantilatorNane", new Color32(108, 198, 178, 255), false, 0.5f);
        malzHaritasi["YelkenKagit"] = Mat("2D_YelkenKagit", new Color32(250, 244, 230, 255), true);
        // Müzik kutusu ve nota platformu (#34) — Music box and note platform
        malzHaritasi["MuzikAhsap"] = Mat("3D_MuzikAhsap", new Color32(110, 44, 30, 255), false, 0.6f);
        malzHaritasi["MuzikKadife"] = Mat("3D_MuzikKadife", new Color32(150, 22, 40, 255), false, 0.1f);
        malzHaritasi["NotaSiyah"] = Mat("2D_NotaSiyah", new Color32(30, 30, 38, 255), true);
        // Şövale, defter ve sayfa okları (#35) — Easel, notebook and page arrows
        malzHaritasi["DefterKapak"] = Mat("3D_DefterKapak", new Color32(36, 76, 140, 255), false, 0.5f);
        malzHaritasi["DefterSayfa"] = Mat("3D_DefterSayfa", new Color32(248, 243, 226, 255), false, 0.15f);
        malzHaritasi["DefterCizgi"] = Mat("3D_DefterCizgi", new Color32(140, 178, 224, 255), false, 0.2f);
        malzHaritasi["TersOk"] = Mat("2D_TersOk", new Color32(230, 90, 70, 255), true);
        // Renkli kalemler ve kalemlik (#36) — Coloured pens and pen holder
        malzHaritasi["KalemSari"] = Mat("3D_KalemSari", new Color32(240, 228, 60, 255), false, 0.5f);
        malzHaritasi["KalemMavi"] = Mat("3D_KalemMavi", new Color32(150, 222, 246, 255), false, 0.95f);
        malzHaritasi["KalemKahve"] = Mat("3D_KalemKahve", new Color32(122, 74, 38, 255), false, 0.4f);
        malzHaritasi["KalemDesen"] = Mat("3D_KalemDesen", new Color32(36, 34, 40, 255), false, 0.4f);
        malzHaritasi["KalemParlak"] = Mat("3D_KalemParlak", new Color32(250, 255, 255, 255), false, 0.95f);
        malzHaritasi["KalemKrem"] = Mat("3D_KalemKrem", new Color32(242, 224, 184, 255), false, 0.3f);
        malzHaritasi["KalemOdun"] = Mat("3D_KalemOdun", new Color32(220, 174, 116, 255), false, 0.2f);
        malzHaritasi["KalemlikAhsap"] = Mat("3D_KalemlikAhsap", new Color32(78, 46, 26, 255), false, 0.55f);
        malzHaritasi["KalemlikDelik"] = Mat("3D_KalemlikDelik", new Color32(16, 13, 13, 255), false, 0.1f);
        malzHaritasi["LekeBeyaz"] = Mat("2D_LekeBeyaz", new Color32(255, 255, 255, 255), true);
        // Sapan ve hedef bayrağı (#37) — Slingshot and target flag
        malzHaritasi["SapanAhsap"] = Mat("3D_SapanAhsap", new Color32(158, 97, 46, 255), false, 0.45f);
        malzHaritasi["SapanDeri"] = Mat("3D_SapanDeri", new Color32(90, 46, 24, 255), false, 0.3f);
        malzHaritasi["SapanSarim"] = Mat("3D_SapanSarim", new Color32(216, 56, 46, 255), false, 0.2f);
        malzHaritasi["SapanBayrak"] = Mat("2D_SapanBayrak", new Color32(250, 200, 40, 255), true);
        // Domino (#38) — Domino
        malzHaritasi["DominoFildisi"] = Mat("3D_DominoFildisi", new Color32(245, 238, 216, 255), false, 0.7f);
        malzHaritasi["DominoPul"] = Mat("3D_DominoPul", new Color32(22, 22, 28, 255), false, 0.6f);
        malzHaritasi["DominoKece"] = Mat("3D_DominoKece", new Color32(34, 110, 74, 255), false, 0.05f);
        malzHaritasi["DominoCizgi"] = Mat("3D_DominoCizgi", new Color32(52, 52, 58, 255), false, 0.4f);
        // Balon (#40) — Balloon
        malzHaritasi["BalonKirmizi"] = Mat("3D_BalonKirmizi", new Color32(230, 40, 52, 255), false, 0.92f);
        malzHaritasi["BalonParlak"] = Mat("3D_BalonParlak", new Color32(255, 255, 255, 255), false, 0.95f);
        malzHaritasi["PompaGovde"] = Mat("3D_PompaGovde", new Color32(52, 115, 216, 255), false, 0.6f);
        malzHaritasi["PompaLastik"] = Mat("3D_PompaLastik", new Color32(26, 26, 30, 255), false, 0.25f);
        malzHaritasi["Celik"] = Mat("3D_Celik", new Color32(204, 209, 219, 255), false, 0.85f);
        malzHaritasi["SepetHasir"] = Mat("3D_SepetHasir", new Color32(200, 154, 90, 255), false, 0.15f);
        malzHaritasi["BalonIp"] = Mat("3D_BalonIp", new Color32(230, 220, 200, 255), false, 0.1f);
        malzHaritasi["IgneBas"] = Mat("3D_IgneBas", new Color32(255, 190, 26, 255), false, 0.7f);
    }

    /// <summary>Sayfada terazinin taşıdığı platform: kinematik, üstündeki KAFA'yı taşır — Page platform moved by the scale</summary>
    static Rigidbody2D TeraziPlatformu(Transform t, string ad, float x, float ustY, float gen, float kal)
    {
        var go = Kutu2D(t, ad, x, ustY - kal / 2f, gen, kal, mTeraziPlatform);
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        go.AddComponent<GolgePlatform>();
        // Halka: ipin bağlandığı yer — Eye ring where the rope ties on
        Primitif(PrimitiveType.Cylinder, go.transform, "Halka", new Vector3(0f, 0.5f + 0.12f / kal, 0f), new Vector3(0.24f / gen, 0.12f / kal, 0.3f), mTeraziGovde, d2);
        return rb;
    }

    /// <summary>Modele kabaca çarpışma kutusu ekler (model kendi çarpıştırıcısız gelir) — Adds a rough box collider to a model</summary>
    static GameObject Carpisma(GameObject go)
    {
        if (go == null) return null;
        var rs = go.GetComponentsInChildren<Renderer>();
        if (rs.Length == 0) return go;
        Bounds b = rs[0].bounds;
        foreach (var r in rs) b.Encapsulate(r.bounds);
        var c = go.AddComponent<BoxCollider>();
        c.center = go.transform.InverseTransformPoint(b.center);
        Vector3 ls = go.transform.lossyScale;
        c.size = new Vector3(b.size.x / Mathf.Max(1e-4f, Mathf.Abs(ls.x)), b.size.y / Mathf.Max(1e-4f, Mathf.Abs(ls.y)), b.size.z / Mathf.Max(1e-4f, Mathf.Abs(ls.z)));
        return go;
    }

    /// <summary>Odaya Blender oyuncağı koyar (çarpışmalı) — Places a Blender toy in the room (with collision)</summary>
    static void Oyuncak(Transform t, string model, Vector3 konum, float boy, float yaw)
    {
        var kok = new GameObject(model);
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = konum;
        var m = Model(model, kok.transform, Vector3.zero, new Vector3(0f, boy, 0f), d3);
        Carpisma(m);                                              // Dönmeden önce: kutu modele tam otursun — Before turning, so the box fits the model
        kok.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    /// <summary>Dokununca yuvarlanan top: kök topun merkezinde, küre çarpışma + Rigidbody + YuvarlananTop.
    /// A ball that rolls when touched: root at the ball's centre, sphere collider + Rigidbody + YuvarlananTop.</summary>
    static void OyuncakTop(Transform t, string model, Vector3 zemin, float boy, float yaricap, float kutle)
    {
        var kok = new GameObject(model);
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = zemin + Vector3.up * yaricap;
        Model(model, kok.transform, Vector3.down * yaricap, new Vector3(0f, boy, 0f), d3);
        kok.AddComponent<SphereCollider>().radius = yaricap;
        var rb = kok.AddComponent<Rigidbody>();
        rb.mass = kutle; rb.linearDamping = 0.35f; rb.angularDamping = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        kok.AddComponent<YuvarlananTop>().Yaricap = yaricap;
    }

    // 22. bölüm: Terazi (No 21, x 4600) — Level 22: Scale
    static void BolumTerazi()
    {
        TeraziMateryalleri();
        var b = YeniBolum(21, "Terazi",
            "Odadaki terazi sayfadaki iki platformu taşıyor. BEDEN kutuları kefelere koysun: ağır kefenin platformu iner, öbürü çıkar. KAFA yükselip duvarı aşsın, sonra kutuları öbür kefeye taşıyın.",
            new Vector3(4598f, 1.2f, 0f), true, new Vector3(4599f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | sol platform | yüksek duvar | sağ platform | raf ve çıkış — start | left platform | tall wall | right platform | shelf + exit
        Kutu2D(t, "Zemin_Bas", 4601f, -2f, 10f, 4f, mKagitZemin);          // 4596 .. 4606, üstü 0
        var sol = TeraziPlatformu(t, "Terazi_Sol", 4608f, 0f, 4f, 0.5f);    // 4606 .. 4610
        Kutu2D(t, "Duvar", 4611.5f, -2.25f, 2f, 19.5f, mKagitZemin);       // 4610,5 .. 4612,5, y -12 .. 7,5
        var sag = TeraziPlatformu(t, "Terazi_Sag", 4615f, 0f, 4f, 0.5f);    // 4613 .. 4617
        Kutu2D(t, "Raf", 4625f, 1f, 15f, 10f, mKagitZemin);                // 4617,5 .. 4632,5, üstü 6
        Cikis(b, 4629f, 6f, out GameObject _);
        KalemYasakAlan(t, 4600f, 4634f, -12f, 18f);
        Tabela(t, "SOL", new Vector3(4608f, 10f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "SAĞ", new Vector3(4615f, 10f, -0.4f), Quaternion.identity, 0.05f, new Color32(52, 100, 200, 255), d2);
        Tabela(t, "Ağır kefe iner, hafif kefe çıkar.\nBEDEN kutuları terazide taşısın", new Vector3(4601f, 5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);

        // Sayfada makara düzeneği: tavan kirişi, iki makara, aradan geçen ip — Page pulley rig: ceiling bar, two pulleys, rope over them
        const float ipTepe = 14f, mR = 0.6f;
        var mIp = malzHaritasi["TeraziIp"];
        var kiris = Kutu2D(t, "Makara_Kiris", 4611.5f, ipTepe + 1.4f, 10f, 0.4f, malzHaritasi["TeraziAhsap"]);
        Object.DestroyImmediate(kiris.GetComponent<BoxCollider2D>());
        Transform Makara(string ad, float x)
        {
            var aski = Model("OyunOdasi_MakaraAski", t, new Vector3(x, ipTepe, -0.3f), new Vector3(0f, 1.31f, 0f), d2);
            var tek = new GameObject(ad).transform;
            tek.SetParent(t, false);
            tek.position = new Vector3(x, ipTepe, -0.3f);
            tek.gameObject.layer = d2;
            if (Model("OyunOdasi_Makara", tek, Vector3.zero, new Vector3(0f, 1.32f, 0f), d2) == null)
                Primitif(PrimitiveType.Cylinder, tek, "Teker", Vector3.zero, new Vector3(1.2f, 0.1f, 1.2f), mTeraziGovde, d2).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return tek;
        }
        var solMakara = Makara("Makara_Sol", 4608f + mR);
        var sagMakara = Makara("Makara_Sag", 4615f - mR);
        var ust = Primitif(PrimitiveType.Cube, t, "Ip_Ust", new Vector3(4611.5f, ipTepe + mR, -0.35f), new Vector3(4615f - 4608f - 2f * mR, 0.08f, 0.08f), mIp, d2);
        var solIp = Primitif(PrimitiveType.Cube, t, "Ip_Sol", new Vector3(4608f, ipTepe - 7f, -0.35f), new Vector3(0.08f, 14f, 0.08f), mIp, d2).transform;
        var sagIp = Primitif(PrimitiveType.Cube, t, "Ip_Sag", new Vector3(4615f, ipTepe - 7f, -0.35f), new Vector3(0.08f, 14f, 0.08f), mIp, d2).transform;

        var a = b.gameObject.AddComponent<TeraziAlani>();
        a.Bolum = b;
        a.SolPlatform = sol; a.SagPlatform = sag;
        a.TabanY = 0f; a.Adim = 2f; a.EnFazla = 3; a.Kalinlik = 0.5f;
        a.SolMakara = solMakara; a.SagMakara = sagMakara; a.SolIp = solIp; a.SagIp = sagIp;
        a.IpTepeY = ipTepe; a.MakaraYaricap = mR;

        // 3D: oda, ortada terazi, başlangıçta 3 kutu — room, scale in the middle, 3 boxes at the start
        Oda3D(t, new Vector3(4618f, 0f, 50f), new Vector2(44f, 20f));
        const float tx = 4616f, tz = 57f, kaideY = 0.289f, gobekY = 2.7f + kaideY, kefeY = 0.5f + kaideY;   // Terazi kaidenin üstünde: ağır kefe yere gömülmez — scale on a pedestal: the heavy pan never sinks into the floor
        var terazi = new GameObject("Terazi");
        terazi.layer = d3;
        terazi.transform.SetParent(t, false);
        terazi.transform.position = new Vector3(tx, 0f, tz);
        // Gövde (Blender modeli: ahşap kaide, pirinç direk) — Body (Blender model)
        Model("Terazi_Kaide", terazi.transform, Vector3.zero, new Vector3(0f, kaideY, 0f), d3);
        if (Model("Terazi_Govde", terazi.transform, Vector3.up * kaideY, new Vector3(0f, 2.82f, 0f), d3) == null)
            Kutu3D(terazi.transform, "Direk", new Vector3(tx, 1.35f, tz), new Vector3(0.3f, 2.7f, 0.3f), mTeraziGovde);
        // Gövdeye çarpışma (ince silindir yerine kutu) — Collision for the body
        var gc = terazi.AddComponent<BoxCollider>();
        gc.center = new Vector3(0f, 1.4f + kaideY, 0f); gc.size = new Vector3(0.9f, 2.8f, 0.9f);
        var kc = terazi.AddComponent<BoxCollider>();
        kc.center = new Vector3(0f, kaideY / 2f, 0f); kc.size = new Vector3(2.2f, kaideY, 2.2f);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(terazi.transform, false);
        kol.position = new Vector3(tx, gobekY, tz);
        if (Model("Terazi_Kol", kol, Vector3.zero, new Vector3(6.38f, 0f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, kol, "Kiris", Vector3.zero, new Vector3(6.2f, 0.16f, 0.16f), mTeraziGovde, d3);
        a.Kol = kol;
        // Kefeler: kolun uçlarından zincirle asılı; kinematik, kutular üstünde durur — Pans hang from the beam ends; kinematic, boxes rest on them
        Rigidbody Kefe(string ad, float x)
        {
            var k = new GameObject(ad);
            k.layer = d3;
            k.transform.SetParent(terazi.transform, false);
            k.transform.position = new Vector3(x, kefeY, tz);
            var c = k.AddComponent<BoxCollider>();
            c.center = new Vector3(0f, -0.14f, 0f); c.size = new Vector3(2.6f, 0.28f, 2.6f);
            var rb = k.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            if (Model("Terazi_Kefe", k.transform, Vector3.zero, new Vector3(0f, 2.338f, 0f), d3) == null)
                Primitif(PrimitiveType.Cylinder, k.transform, "Tabak", new Vector3(0f, -0.12f, 0f), new Vector3(2.6f, 0.12f, 2.6f), mTeraziKefe, d3);
            return rb;
        }
        a.SolTabak = Kefe("Kefe_Sol", tx - 3f);
        a.SagTabak = Kefe("Kefe_Sag", tx + 3f);
        a.KolYari = 3f; a.AciAdim = 4f; a.EnAltY = 0.3f;
        Tabela(t, "SOL KEFE", new Vector3(tx - 3f, 0.15f, tz - 1.45f), Quaternion.identity, 0.035f, new Color32(181, 70, 52, 255), d3);
        Tabela(t, "SAĞ KEFE", new Vector3(tx + 3f, 0.15f, tz - 1.45f), Quaternion.identity, 0.035f, new Color32(52, 100, 200, 255), d3);
        Tabela(t, "TERAZİ: kefelere kutu koy\nağır taraf iner", new Vector3(tx, 4.5f, tz + 0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(4599.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        Oyuncak(t, "Oyuncak_Tren", new Vector3(4630f, 0f, 58f), 1.58f, 0f);
        Oyuncak(t, "Oyuncak_Bloklar", new Vector3(4637.5f, 0f, 56.5f), 1.4f, -20f);
        OyuncakTop(t, "Oyuncak_Top", new Vector3(4626f, 0f, 42.6f), 1.44f, 0.7f, 0.4f);
        OyunOdasiKabuk(t, 4618f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        TeraziSusleri(t, 4618f);         // Oyuncak bakkal: tezgâh, meyve kasası, sepet, ağırlık takımı — toy grocery corner
        Cikis3D(b, new Vector3(4636f, 0f, 44f));
        b.Kutular = new[]
        {
            Kutu(new Vector3(4602f, 0.6f, 53f), "Kutu_Terazi_1", b),
            Kutu(new Vector3(4604.5f, 0.6f, 53f), "Kutu_Terazi_2", b),
            Kutu(new Vector3(4607f, 0.6f, 53f), "Kutu_Terazi_3", b),
        };
    }

    // 23. bölüm: Vantilatör (No 22, x 4800) — Level 23: Fan
    static void BolumVantilator()
    {
        TeraziMateryalleri();
        var b = YeniBolum(22, "Vantilatör",
            "BEDEN odadaki vantilatörü açıp çevirsin: rüzgâr sayfadaki yelkenli arabaları rayda sürer. KAFA arabalarla boşlukları geçsin; son boşluk arkadan esen rüzgârla atlanır.",
            new Vector3(4798f, 1.2f, 0f), true, new Vector3(4799f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | ray 1 + araba | ada | ray 2 + araba | 7 m boşluk | çıkış — start | rail 1 + cart | island | rail 2 + cart | 7 m gap | exit
        Kutu2D(t, "Zemin_Bas", 4801f, -2f, 10f, 4f, mKagitZemin);       // 4796 .. 4806, üstü 0
        Kutu2D(t, "Zemin_Ada", 4825f, -2f, 6f, 4f, mKagitZemin);        // 4822 .. 4828
        Kutu2D(t, "Zemin_Son", 4856.5f, -2f, 11f, 4f, mKagitZemin);     // 4851 .. 4862 (4844'ten 7 m) — 7 m from 4844
        Cikis(b, 4858f, out GameObject _);
        KalemYasakAlan(t, 4798f, 4864f, -12f, 18f);
        Tabela(t, "Rüzgâr arkandan eserse\ndaha uzağa atlarsın", new Vector3(4847.5f, 6f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "BEDEN vantilatörü açsın:\nyelkenli rüzgârla gider", new Vector3(4801f, 5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);

        // Raylar (süs) ve yelkenli arabalar (kinematik, üstü yürünür) — Rails (decor) and sail carts (kinematic, walkable)
        void Ray(float x)
        {
            if (Model("OyunOdasi_Ray", t, new Vector3(x, -0.72f, 0.2f), new Vector3(0f, 3.165f, 0f), d2) is GameObject r)
                r.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            else Primitif(PrimitiveType.Cube, t, "Ray", new Vector3(x, -0.78f, 0.2f), new Vector3(16f, 0.12f, 0.3f), malzHaritasi["TeraziAhsap"], d2);
        }
        Ray(4814f); Ray(4836f);
        VantilatorAlani.Araba Araba(string ad, float x, float xMin, float xMax)
        {
            var go = new GameObject(ad);
            go.layer = d2;
            go.transform.SetParent(t, false);
            go.transform.position = new Vector3(x, 0f, 0f);
            var c = go.AddComponent<BoxCollider2D>();
            c.offset = new Vector2(0f, -0.18f); c.size = new Vector2(4f, 0.36f);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            if (Model("OyunOdasi_Yelkenli", go.transform, Vector3.zero, new Vector3(0f, 3.18f, 0f), d2) is GameObject m)
                m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            else Primitif(PrimitiveType.Cube, go.transform, "Govde", new Vector3(0f, -0.18f, 0f), new Vector3(4f, 0.36f, 0.6f), malzHaritasi["OyuncakAhsap"], d2);
            return new VantilatorAlani.Araba { Rb = rb, XMin = xMin, XMax = xMax, Y = 0f };
        }
        var a1 = Araba("Yelkenli_1", 4808f, 4808f, 4820f);   // 4806 .. 4822 rayı — rail
        var a2 = Araba("Yelkenli_2", 4842f, 4830f, 4842f);   // 4828 .. 4844 rayı — rail
        b.YelkenBaslangic = new Vector2(4808f, 4842f);

        // Rüzgâr çizgileri (yalnız eserken görünür) — Wind streaks (visible only while blowing)
        var cizgi = new GameObject("Ruzgar_Cizgileri").transform;
        cizgi.SetParent(t, false);
        cizgi.gameObject.layer = d2;
        var mCizgi = Mat("2D_Ruzgar", new Color32(120, 200, 186, 255), true);
        var rnd = new System.Random(33);
        for (int i = 0; i < 18; i++)
        {
            float x = 4796f + (float)rnd.NextDouble() * 66f, y = 1f + (float)rnd.NextDouble() * 9f;
            Primitif(PrimitiveType.Cube, cizgi, "Cizgi_" + i, new Vector3(x, y, -0.5f), new Vector3(1.2f + (i % 3) * 0.6f, 0.06f, 0.02f), mCizgi, d2);
        }
        cizgi.gameObject.SetActive(false);

        var v = b.gameObject.AddComponent<VantilatorAlani>();
        v.Bolum = b;
        v.Arabalar = new[] { a1, a2 };
        v.ArabaHizi = 3f; v.Itis = 4.5f;
        v.BolgeX0 = 4796f; v.BolgeX1 = 4862f;
        v.Cizgiler = cizgi;

        // 3D: oda, ortada vantilatör (Blender) — room, fan in the middle (Blender)
        Oda3D(t, new Vector3(4818f, 0f, 50f), new Vector2(44f, 20f));
        const float vx = 4818f, vz = 57f, k = 1.6f;       // k: modeli büyütme — model scale-up
        var fan = new GameObject("Vantilator");
        fan.layer = d3;
        fan.transform.SetParent(t, false);
        fan.transform.position = new Vector3(vx, 0f, vz);
        if (Model("Vantilator_Ayak", fan.transform, Vector3.zero, new Vector3(0f, 1.6f * k, 0f), d3) == null)
            Kutu3D(fan.transform, "Ayak", new Vector3(vx, 1.3f, vz), new Vector3(0.3f, 2.6f, 0.3f), malzHaritasi["VantilatorNane"]);
        var kafa = new GameObject("Kafa").transform;
        kafa.SetParent(fan.transform, false);
        kafa.localPosition = new Vector3(0f, 1.6f * k, 0f);
        kafa.gameObject.layer = d3;
        if (Model("Vantilator_Kafa", kafa, Vector3.zero, new Vector3(0f, 1.76f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, kafa, "Izgara", new Vector3(0f, 0.3f * k, 0f), new Vector3(1.7f * k, 0.15f, 1.7f * k), malzHaritasi["VantilatorMetal"], d3).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        var pervane = new GameObject("Pervane").transform;
        pervane.SetParent(kafa, false);
        pervane.localPosition = new Vector3(0f, 0.3f * k, 0.47f * k);   // Kafesin içinde, motorun önünde (ayak direği kafese girmez) — inside the cage, in front of the motor (the pole stays out of the cage)
        pervane.gameObject.layer = d3;
        Model("Vantilator_Pervane", pervane, Vector3.zero, new Vector3(0f, 1.52f * k, 0f), d3);
        kafa.localRotation = Quaternion.Euler(0f, 180f, 0f);
        // Tıklama ve çarpışma kutusu — Click and collision box
        // Kafa, direk ve taban ayrı kutular: tuşlar kafa kutusunun altında kalır, ışın onlara ulaşır
        // Head, pole and base as separate boxes: the buttons stay below the head box so the ray reaches them
        var fc = fan.AddComponent<BoxCollider>();
        fc.center = new Vector3(0f, 1.9f * k, 0f); fc.size = new Vector3(2.8f, 2.9f, 2.8f);
        var fd = fan.AddComponent<BoxCollider>();
        fd.center = new Vector3(0f, 0.95f, 0f); fd.size = new Vector3(0.35f, 1.5f, 0.35f);
        var ft = fan.AddComponent<BoxCollider>();
        ft.center = new Vector3(0f, 0.1f, 0f); ft.size = new Vector3(2.3f, 0.2f, 2.3f);
        fan.AddComponent<VantilatorAleti>().Alan = v;
        // Ayaktaki üç tuş (odaya dönük): mavi sola, kırmızı kapalı, sarı sağa; basılı olan içeri iner
        // Three base buttons facing the room: blue left, red off, yellow right; the active one sinks in
        int[] tusYon = { -1, 0, 1 };
        string[] tusModel = { "Vantilator_TusSol", "Vantilator_TusKapat", "Vantilator_TusSag" };
        var tuslar = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            var tg = new GameObject("Tus_" + tusModel[i].Substring(14));
            tg.layer = d3;
            tg.transform.SetParent(fan.transform, false);
            tg.transform.localPosition = new Vector3((i - 1) * 0.17f * k, 0.12f * k, -0.5f * k);   // Blender (x, 0.5, 0.12) → Unity (-x, 0.12, -0.5)
            Model(tusModel[i], tg.transform, Vector3.zero, new Vector3(0f, (i == 1 ? 0.082f : 0.087f) * k, 0f), d3);
            var tc = tg.AddComponent<BoxCollider>();
            tc.center = new Vector3(0f, 0.07f, 0f); tc.size = new Vector3(0.25f, 0.2f, 0.3f);
            var ta = tg.AddComponent<VantilatorAleti>();
            ta.Alan = v; ta.Tus = tusYon[i];
            tuslar[i] = tg.transform;
        }
        v.Tuslar = tuslar; v.TusYonleri = tusYon;
        v.Kafa = kafa; v.Pervane = pervane; v.KapaliYaw = 180f;
        Tabela(t, "VANTİLATÖR: tuşa bas\nmavi sola · kırmızı kapalı · sarı sağa", new Vector3(vx, 0.15f, vz - 1.6f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(4799.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        Oyuncak(t, "Oyuncak_Bloklar", new Vector3(4834f, 0f, 57f), 1.4f, 25f);
        OyuncakTop(t, "Oyuncak_Top", new Vector3(4808f, 0f, 43f), 1.44f, 0.7f, 0.4f);
        OyunOdasiKabuk(t, 4818f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        VantilatorSusleri(t, 4818f);     // Rüzgâr köşesi: havuzda yelkenliler, deniz feneri, fırıldaklar, uçurtma — wind corner
        Cikis3D(b, new Vector3(4836f, 0f, 44f));
    }

    // Not: Model() modeli DÜNYA boyutuna göre ölçekler; ölçekli bir ebeveynin (ic, k kat) altındaki modellere boyu k ile çarpıp verin.
    // Note: Model() scales to WORLD size; under a scaled parent (ic, factor k) pass the height multiplied by k.
    // 24. bölüm: Müzik Kutusu (No 23, x 5000) — Level 24: Music Box
    static void BolumMuzikKutusu()
    {
        TeraziMateryalleri();
        var b = YeniBolum(23, "Müzik Kutusu",
            "BEDEN müzik kutusunun kolunu çevirdikçe (sol tık basılı) sayfadaki nota platformları ritimle iner kalkar; bırakınca durur. KAFA \"dur!\" desin, notalardan rafa tırmansın.",
            new Vector3(4998f, 1.2f, 0f), true, new Vector3(4999f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | dört nota (boşluklu) | yüksek raf ve çıkış — start | four notes (with gaps) | tall shelf + exit
        Kutu2D(t, "Zemin_Bas", 5001f, -2f, 10f, 4f, mKagitZemin);        // 4996 .. 5006, üstü 0
        Kutu2D(t, "Raf", 5034f, -2f, 13f, 20f, mKagitZemin);             // 5027,5 .. 5040,5, üstü 8
        Cikis(b, 5036f, 8f, out GameObject _);
        KalemYasakAlan(t, 4998f, 5042f, -12f, 18f);
        Tabela(t, "Kol dönerken notalar oynar,\nbırakınca durur", new Vector3(5001f, 5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        // Nota çizgisi (süs): beş ince çizgi — Staff (decor): five thin lines
        var mCizgi = Mat("2D_NotaCizgisi", new Color32(196, 170, 140, 255), true);
        for (int i = 0; i < 5; i++)
            Primitif(PrimitiveType.Cube, t, "Porte_" + i, new Vector3(5017f, 3f + i * 1.6f, 0.6f), new Vector3(42f, 0.05f, 0.02f), mCizgi, d2);

        MuzikKutusuAlani.Nota Nota(string ad, float x, float taban, float genlik, float faz0)
        {
            var go = new GameObject(ad);
            go.layer = d2;
            go.transform.SetParent(t, false);
            float y0 = taban + genlik * (0.5f - 0.5f * Mathf.Cos(faz0));
            go.transform.position = new Vector3(x, y0, 0f);
            var c = go.AddComponent<BoxCollider2D>();
            c.offset = new Vector2(0f, -0.2f); c.size = new Vector2(3f, 0.4f);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            if (Model("MuzikNota_Platform", go.transform, Vector3.zero, new Vector3(0f, 2.77f, 0f), d2) is GameObject m)
                m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            else Primitif(PrimitiveType.Cube, go.transform, "Kiris", new Vector3(0f, -0.2f, 0f), new Vector3(3f, 0.4f, 0.5f), malzHaritasi["NotaSiyah"], d2);
            return new MuzikKutusuAlani.Nota { Rb = rb, TabanY = taban, Genlik = genlik, Faz0 = faz0 };
        }
        const float P = Mathf.PI;
        var notalar = new[]
        {
            Nota("Nota_1", 5009f, 0f, 3f, 0f),          // 0 .. 3
            Nota("Nota_2", 5014f, 1f, 4f, P / 2f),      // 1 .. 5
            Nota("Nota_3", 5019f, 2f, 5f, P),           // 2 .. 7
            Nota("Nota_4", 5024f, 3f, 5f, 3f * P / 2f), // 3 .. 8 (rafın hizası) — level with the shelf
        };

        var mz = b.gameObject.AddComponent<MuzikKutusuAlani>();
        mz.Bolum = b;
        mz.Notalar = notalar;
        mz.Tur = 4f; mz.Menzil = 3.5f;

        // 3D: oda, ortada müzik kutusu (Blender) — room, music box in the middle (Blender)
        Oda3D(t, new Vector3(5018f, 0f, 50f), new Vector2(44f, 20f));
        const float kx = 5018f, kz = 57f, k = 1.3f;        // k: modeli büyütme — model scale-up
        var kutu = new GameObject("MuzikKutusu");
        kutu.layer = d3;
        kutu.transform.SetParent(t, false);
        kutu.transform.position = new Vector3(kx, 0f, kz);
        var ic = new GameObject("Model").transform;           // Ön yüz kameraya dönsün diye 180° — Turned 180° so the front faces the camera
        ic.SetParent(kutu.transform, false);
        ic.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ic.localScale = Vector3.one * k;
        ic.gameObject.layer = d3;
        if (Model("MuzikKutusu_Govde", ic, Vector3.zero, new Vector3(0f, 2.27f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, ic, "Govde", new Vector3(0f, 0.45f, 0f), new Vector3(2.2f, 0.9f, 1.4f), malzHaritasi["MuzikAhsap"], d3);
        // Blender (x, y, z) → Unity (-x, z, -y): silindir ortada, kol sağ yanda — cylinder in the middle, crank on the side
        var sil = new GameObject("Silindir").transform;
        sil.SetParent(ic, false); sil.localPosition = new Vector3(0f, 0.75f, 0f); sil.gameObject.layer = d3;
        Model("MuzikKutusu_Silindir", sil, Vector3.zero, new Vector3(0f, 0.4f * k, 0f), d3);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(ic, false); kol.localPosition = new Vector3(-1.16f, 0.75f, 0f); kol.gameObject.layer = d3;   // Silindir ekseninde: kol mili çevirir — on the cylinder axis: the crank turns the shaft
        Model("MuzikKutusu_Kol", kol, Vector3.zero, new Vector3(0f, 0.49f * k, 0f), d3);
        var bc = kutu.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 0.5f * k, 0f); bc.size = new Vector3(2.4f * k, 1.0f * k, 1.6f * k);
        kutu.AddComponent<MuzikKutusuAleti>().Alan = mz;
        mz.Silindir = sil; mz.Kol = kol; mz.Merkez = kutu.transform;
        Tabela(t, "MÜZİK KUTUSU: sol tık basılı\nkolu çevir, bırak: durur", new Vector3(kx, 0.15f, kz - 1.5f * k), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(4999.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        Oyuncak(t, "Oyuncak_Tren", new Vector3(5032f, 0f, 58f), 1.58f, 0f);
        OyuncakTop(t, "Oyuncak_Top", new Vector3(5006f, 0f, 43f), 1.44f, 0.7f, 0.4f);
        OyunOdasiKabuk(t, 5018f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        MuzikSusleri(t, 5018f);          // Müzik köşesi: piyano, nota posteri, ksilofon, davul — music corner
        Cikis3D(b, new Vector3(5036f, 0f, 44f));
    }

    // 25. bölüm: Ters Yer Çekimi (No 24, x 5200) — Level 25: Reverse Gravity
    static void BolumTersYercekimi()
    {
        TeraziMateryalleri();
        var b = YeniBolum(24, "Ters Yer Çekimi",
            "BEDEN şövaledeki defteri ters çevirince sayfada yer çekimi tersine döner: KAFA tavana düşer, tavanda yürür. Zemin ve tavandaki boşlukları sırayla çevirerek geçin.",
            new Vector3(5198f, 1.2f, 0f), true, new Vector3(5199f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow
        b.OlumY = -12f; b.OlumUstY = 22f;      // Tavanın üstünden de düşülür — You can also "fall" off the top

        // 2D: zemin (üstü 0) ve tavan (altı 9), boşluklar sırayla — floor (top 0) and ceiling (bottom 9) with alternating gaps
        Kutu2D(t, "Zemin_1", 5204f, -2f, 16f, 4f, mKagitZemin);      // 5196 .. 5212
        Kutu2D(t, "Zemin_2", 5229f, -2f, 14f, 4f, mKagitZemin);      // 5222 .. 5236
        Kutu2D(t, "Zemin_3", 5254f, -2f, 16f, 4f, mKagitZemin);      // 5246 .. 5262
        Kutu2D(t, "Tavan_1", 5212f, 11f, 32f, 4f, mKagitZemin);      // 5196 .. 5228, altı 9
        Kutu2D(t, "Tavan_2", 5244f, 11f, 24f, 4f, mKagitZemin);      // 5232 .. 5256
        Cikis(b, 5258f, out GameObject _);
        KalemYasakAlan(t, 5198f, 5264f, -12f, 22f);
        // Silgiler: biri tavanda asılı, biri zeminde — Erasers: hanging on the ceiling and sitting on the floor
        var mSilgiT = Mat("2D_SilgiTehlike", new Color32(240, 128, 150, 255), false, 0.3f);
        foreach (var sp in new[] { new Vector2(5216f, 8.4f), new Vector2(5229f, 0.6f), new Vector2(5241f, 8.4f) })
        {
            var sg = Kutu2D(t, "Silgi", sp.x, sp.y, 1.2f, 1.2f, mSilgiT);
            sg.GetComponent<BoxCollider2D>().isTrigger = true;
            sg.AddComponent<Tehlike2D>();
        }
        Tabela(t, "Defter ters dönünce\nyer çekimi de döner", new Vector3(5203f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        // Yer çekimi okları (Blender) — Gravity arrows (Blender)
        var oklar = new System.Collections.Generic.List<Transform>();
        foreach (float ox in new[] { 5208f, 5226f, 5238f, 5252f })
        {
            var ok = new GameObject("Ok").transform;
            ok.SetParent(t, false); ok.position = new Vector3(ox, 4.5f, 0.5f); ok.gameObject.layer = d2;
            var okModel = Model("TersOk_Sayfa", ok, Vector3.zero, new Vector3(0f, 1.5f, 0f), d2);
            if (okModel != null) { okModel.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); okModel.transform.localScale *= 1f; }
            else Primitif(PrimitiveType.Cube, ok, "OkGovde", Vector3.zero, new Vector3(0.3f, 1.4f, 0.1f), malzHaritasi["TersOk"], d2);
            oklar.Add(ok);
        }

        var ta = b.gameObject.AddComponent<TersAlani>();
        ta.Bolum = b;
        ta.X0 = 5194f; ta.X1 = 5266f;
        ta.Oklar = oklar.ToArray();

        // 3D: oda, ortada şövale ve dönen defter (Blender) — room, easel with a turning notebook in the middle (Blender)
        Oda3D(t, new Vector3(5218f, 0f, 50f), new Vector2(44f, 20f));
        const float sx = 5218f, sz = 57f, k = 1.3f;          // k: modeli büyütme — model scale-up
        var sov = new GameObject("Sovale");
        sov.layer = d3;
        sov.transform.SetParent(t, false);
        sov.transform.position = new Vector3(sx, 0f, sz);
        var ic = new GameObject("Model").transform;            // Ön yüz kameraya dönsün diye 180° — Turned 180° so the front faces the camera
        ic.SetParent(sov.transform, false);
        ic.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ic.localScale = Vector3.one * k;
        ic.gameObject.layer = d3;
        if (Model("TersDefter_Sovale", ic, Vector3.zero, new Vector3(0f, 2.932f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, ic, "Ayak", new Vector3(0f, 1.4f, 0f), new Vector3(0.1f, 2.8f, 0.1f), malzHaritasi["TeraziAhsap"], d3);
        // Blender (0, -0.18, 1.9) → Unity (0, 1.9, 0.18): defter göbeğin önünde — notebook sits in front of the hub
        var defter = new GameObject("Defter").transform;
        defter.SetParent(ic, false); defter.localPosition = new Vector3(0f, 1.9f, 0.18f); defter.gameObject.layer = d3;
        if (Model("TersDefter_Defter", defter, Vector3.zero, new Vector3(0f, 1.23f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, defter, "Defter", Vector3.zero, new Vector3(1.7f, 1.15f, 0.05f), malzHaritasi["DefterKapak"], d3);
        var bc = sov.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 1.5f * k, 0f); bc.size = new Vector3(1.9f * k, 3f * k, 1.2f * k);
        sov.AddComponent<TersAleti>().Alan = ta;
        ta.Defter = defter; ta.Merkez = sov.transform;
        Tabela(t, "DEFTER: sol tık\nters çevir / düzelt", new Vector3(sx, 0.15f, sz - 1.2f * k), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(5199.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        Oyuncak(t, "Oyuncak_Bloklar", new Vector3(5232f, 0f, 57f), 1.4f, -20f);
        Oyuncak(t, "Oyuncak_Tren", new Vector3(5208f, 0f, 43f), 1.58f, 0f);
        OyunOdasiKabuk(t, 5218f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        UzaySusleri(t, 5218f);           // Uzay köşesi: gezegen mobili, tavan yıldızları, teleskop, roket — space corner
        Cikis3D(b, new Vector3(5236f, 0f, 44f));
    }

    // 26. bölüm: Renkli Kalemler (No 25, x 5400) — Level 26: Coloured Pens
    static void BolumRenkliKalemler()
    {
        TeraziMateryalleri();
        var b = YeniBolum(25, "Renkli Kalemler",
            "Bu sayfada düz kalem çizmez. BEDEN kalemlikten bir renk seçsin: sarı zikzak zıplatır, mavi parlak kaydırır, kahverengi noktalı büyür. Duvar, uzun boşluk ve geniş çukur için doğru rengi seçin.",
            new Vector3(5398f, 1.2f, 0f), true, new Vector3(5399f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | 6 m duvar ve yayla | 8,5 m boşluk | ara zemin | 14 m çukur | çıkış — start | 6 m wall and plateau | 8.5 m gap | middle | 14 m pit | exit
        Kutu2D(t, "Zemin_Bas", 5402f, -2f, 12f, 4f, mKagitZemin);       // 5396 .. 5408, üstü 0
        Kutu2D(t, "Yayla", 5420f, -3f, 24f, 18f, mKagitZemin);          // 5408 .. 5432, üstü 6
        Kutu2D(t, "Ara", 5446.25f, -3f, 11.5f, 18f, mKagitZemin);       // 5440,5 .. 5452
        Kutu2D(t, "Son", 5473f, -3f, 14f, 18f, mKagitZemin);            // 5466 .. 5480
        Cikis(b, 5476f, 6f, out GameObject _);
        // Boşlukların üstüne tavan: sarıyla boşluk aşılmasın — Low ceiling over the gap so yellow can't skip it
        Kutu2D(t, "Tavan", 5436f, 11.5f, 12f, 1f, mKagitZemin);         // 5430 .. 5442, altı 11
        Tabela(t, "Düz kalem çizmez:\nBEDEN renk seçsin", new Vector3(5401f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        // Mürekkep lekeleri: hangi rengin nerede işe yaradığını ima eder — Ink blots hint which colour helps where
        void Leke(Vector3 p, string ad, Color32 renk)
        {
            var m = Mat("2D_Leke" + ad, renk, true);
            var leke = Model("RenkliKalem_Leke", t, p, new Vector3(0f, 1.6f, 0f), d2);
            if (leke == null) { Primitif(PrimitiveType.Cylinder, t, "Leke" + ad, p, new Vector3(1.6f, 0.02f, 1.6f), m, d2).transform.localRotation = Quaternion.Euler(90f, 0f, 0f); return; }
            leke.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            foreach (var r in leke.GetComponentsInChildren<Renderer>()) r.sharedMaterial = m;
        }
        Leke(new Vector3(5405f, 3.2f, 0.5f), "Sari", new Color32(240, 228, 60, 255));
        Leke(new Vector3(5428f, 9f, 0.5f), "Mavi", new Color32(150, 222, 246, 255));
        Leke(new Vector3(5459f, 10f, 0.5f), "Kahve", new Color32(122, 74, 38, 255));

        var rk = b.gameObject.AddComponent<RenkliKalemAlani>();
        rk.Bolum = b;
        rk.NormalYasak = true;

        // 3D: oda, ortada kalemlik ve üç dev kalem (Blender) — room, pen holder with three giant pens in the middle (Blender)
        Oda3D(t, new Vector3(5418f, 0f, 50f), new Vector2(44f, 20f));
        const float kx = 5418f, kz = 57f, k = 1.3f;          // k: modeli büyütme — model scale-up
        var kok = new GameObject("Kalemlik");
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = new Vector3(kx, 0f, kz);
        var ic = new GameObject("Model").transform;            // Ön yüz kameraya dönsün diye 180° — Turned 180° so the front faces the camera
        ic.SetParent(kok.transform, false);
        ic.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ic.localScale = Vector3.one * k;
        ic.gameObject.layer = d3;
        if (Model("RenkliKalem_Kalemlik", ic, Vector3.zero, new Vector3(0f, 0.814f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, ic, "Kutu", new Vector3(0f, 0.38f, 0f), new Vector3(2f, 0.76f, 0.8f), malzHaritasi["KalemlikAhsap"], d3);
        var kutuCol = kok.AddComponent<BoxCollider>();
        kutuCol.center = new Vector3(0f, 0.4f * k, 0f); kutuCol.size = new Vector3(2.1f * k, 0.8f * k, 0.9f * k);
        // Blender x: sarı -0,62, mavi 0, kahve +0,62 → Unity yerel x ters işaret — Unity local x has the opposite sign
        string[] adlar = { "RenkliKalem_Sari", "RenkliKalem_Mavi", "RenkliKalem_Kahve" };
        string[] yedekMalz = { "KalemSari", "KalemMavi", "KalemKahve" };
        float[] bx = { -0.62f, 0f, 0.62f };
        var kalemler = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            var kl = new GameObject("Kalem_" + (i + 1)).transform;
            kl.SetParent(ic, false);
            kl.localPosition = new Vector3(-bx[i], 0.25f, 0f);
            kl.gameObject.layer = d3;
            if (Model(adlar[i], kl, Vector3.zero, new Vector3(0f, 2.3f * k, 0f), d3) == null)
                Primitif(PrimitiveType.Cylinder, kl, "Govde", new Vector3(0f, 1.15f, 0f), new Vector3(0.34f, 1.15f, 0.34f), malzHaritasi[yedekMalz[i]], d3);
            var cc = kl.gameObject.AddComponent<CapsuleCollider>();
            cc.center = new Vector3(0f, 1.2f, 0f); cc.height = 2.4f; cc.radius = 0.28f;
            var al = kl.gameObject.AddComponent<RenkliKalemAleti>();
            al.Alan = rk; al.Tur = (MurekkepTuru)(i + 1);
            kalemler[i] = kl;
        }
        rk.Kalemler = kalemler; rk.Merkez = kok.transform; rk.Kalkma = 0.7f;
        Tabela(t, "KALEMLİK: sol tık\nsarı zıplatır · mavi kaydırır · kahverengi büyür", new Vector3(kx, 0.15f, kz - 0.9f * k), Quaternion.identity, 0.03f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(5399.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        OyuncakTop(t, "Oyuncak_Top", new Vector3(5432f, 0f, 56f), 1.44f, 0.7f, 0.4f);
        Oyuncak(t, "Oyuncak_Bloklar", new Vector3(5408f, 0f, 43f), 1.4f, 15f);
        OyunOdasiKabuk(t, 5418f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        RenkliKalemSusleri(t, 5418f);    // Resim köşesi: şövale, asılı çizimler, boya masası — art corner
        Cikis3D(b, new Vector3(5436f, 0f, 44f));
    }

    // 27. bölüm: Sapan (No 26, x 5600) — Level 27: Slingshot
    static void BolumSapan()
    {
        TeraziMateryalleri();
        var b = YeniBolum(26, "Sapan",
            "BEDEN odadaki dev sapanın lastiğini sol tık basılı tutarak gersin, bıraksın: sayfadaki sapanın önünde duran KAFA o kadar uzağa fırlar. İlk atış küçük bir sütuna (biraz gerin), ikincisi uzaktaki rafa (sonuna kadar gerin).",
            new Vector3(5598f, 1.2f, 0f), true, new Vector3(5599f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç + 1. sapan | çukur | dar sütun + 2. sapan | geniş çukur | uzak raf ve çıkış — start + sling 1 | pit | narrow pillar + sling 2 | wide pit | far shelf + exit
        Kutu2D(t, "Zemin_Bas", 5601f, -2f, 10f, 4f, mKagitZemin);        // 5596 .. 5606, üstü 0
        Kutu2D(t, "Sutun", 5614f, -5.5f, 4f, 13f, mKagitZemin);           // 5612 .. 5616, üstü 1
        Kutu2D(t, "Raf", 5640f, -4.5f, 20f, 15f, mKagitZemin);            // 5630 .. 5650, üstü 3
        Cikis(b, 5645f, 3f, out GameObject _);
        KalemYasakAlan(t, 5598f, 5652f, -12f, 22f);                       // Kalemle köprü kurulmasın — No pen bridges
        Tabela(t, "Sapanın önünde dur:\nBEDEN gersin, bıraksın", new Vector3(5599f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        // Sayfadaki küçük sapanlar ve hedef bayrakları (Blender) — Small page slingshots and target flags (Blender)
        void SayfaModel(string ad, Vector3 p, float boy)
        {
            var m = Model(ad, t, p, new Vector3(0f, boy, 0f), d2);
            if (m != null) m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }
        SayfaModel("Sapan_Govde", new Vector3(5601.5f, 0f, 0.7f), 2.4f);
        SayfaModel("Sapan_Govde", new Vector3(5613.2f, 1f, 0.7f), 2.4f);
        SayfaModel("Sapan_Bayrak", new Vector3(5615.4f, 1f, 0.4f), 2.2f);
        SayfaModel("Sapan_Bayrak", new Vector3(5648f, 3f, 0.4f), 2.2f);

        var sp = b.gameObject.AddComponent<SapanAlani>();
        sp.Bolum = b;
        sp.Rampalar = new[]
        {
            new SapanAlani.Rampa { X0 = 5599f, X1 = 5606f, YMax = 3f },
            new SapanAlani.Rampa { X0 = 5612f, X1 = 5616f, YMax = 4f },
        };
        sp.MinHiz = 9f; sp.MaxHiz = 23f; sp.Aci = 50f; sp.GermeSuresi = 2f;

        // 3D: oda, ortada dev sapan (Blender); lastikler kodla uzayıp kısalır — room, giant slingshot (Blender); bands stretch in code
        Oda3D(t, new Vector3(5618f, 0f, 50f), new Vector2(44f, 20f));
        const float sx = 5618f, sz = 57f, k = 1.4f;          // k: modeli büyütme — model scale-up
        var kok = new GameObject("Sapan");
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = new Vector3(sx, 0f, sz);
        var ic = new GameObject("Model").transform;            // Ön yüz kameraya dönsün diye 180° — Turned 180° so the front faces the camera
        ic.SetParent(kok.transform, false);
        ic.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ic.localScale = Vector3.one * k;
        ic.gameObject.layer = d3;
        // Model() dünya boyutuna ölçekler: boyları k ile çarp — Model() scales to world size: multiply heights by k
        if (Model("Sapan_Govde", ic, Vector3.zero, new Vector3(0f, 2.09f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, ic, "Sap", new Vector3(0f, 1f, 0f), new Vector3(0.2f, 1f, 0.2f), malzHaritasi["SapanAhsap"], d3);
        Transform Bos(string ad, Vector3 p) { var o = new GameObject(ad).transform; o.SetParent(ic, false); o.localPosition = p; o.gameObject.layer = d3; return o; }
        var ucSol = Bos("UcSol", new Vector3(0.55f, 2.0f, 0f));
        var ucSag = Bos("UcSag", new Vector3(-0.55f, 2.0f, 0f));
        var keseDinlenme = new Vector3(0f, 1.97f, 0.05f);
        var kese = Bos("Kese", keseDinlenme);
        if (Model("Sapan_Kese", kese, Vector3.zero, new Vector3(0f, 0.374f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Sphere, kese, "Kese", Vector3.zero, new Vector3(0.6f, 0.35f, 0.25f), malzHaritasi["SapanDeri"], d3);
        var mLastik = Mat("3D_SapanLastik", new Color32(150, 40, 30, 255), false, 0.3f);
        var lSol = Primitif(PrimitiveType.Cylinder, t, "Lastik_Sol", ucSol.position, new Vector3(0.07f, 0.5f, 0.07f), mLastik, d3).transform;
        var lSag = Primitif(PrimitiveType.Cylinder, t, "Lastik_Sag", ucSag.position, new Vector3(0.07f, 0.5f, 0.07f), mLastik, d3).transform;
        var bc = kok.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 1.5f * k, 0f); bc.size = new Vector3(1.6f * k, 3f * k, 1.4f * k);
        kok.AddComponent<SapanAleti>().Alan = sp;
        sp.Kese = kese; sp.UcSol = ucSol; sp.UcSag = ucSag; sp.LastikSol = lSol; sp.LastikSag = lSag;
        sp.Merkez = kok.transform; sp.KeseDinlenme = keseDinlenme; sp.CekmeMesafesi = 0.55f;
        Tabela(t, "SAPAN: sol tık basılı tut\nger · bırak: at", new Vector3(sx, 0.15f, sz - 1.1f * k), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(5599.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        OyuncakTop(t, "Oyuncak_Top", new Vector3(5626f, 0f, 58f), 1.44f, 0.7f, 0.4f);
        Oyuncak(t, "Oyuncak_Tren", new Vector3(5608f, 0f, 43f), 1.58f, 0f);
        OyunOdasiKabuk(t, 5618f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        SapanSusleri(t, 5618f);          // Nişan köşesi: hedef tahtası, minder, top sepeti, teneke kule — target corner
        Cikis3D(b, new Vector3(5636f, 0f, 44f));
    }

    // 28. bölüm: Domino (No 27, x 5800) — Level 28: Domino
    static void BolumDomino()
    {
        TeraziMateryalleri();
        var b = YeniBolum(27, "Domino",
            "BEDEN odadaki domino dizisini itsin: devrilen her taş sayfada bir köprü parçası açar. Az sonra taşlar baştan kalkar ve köprü arkadan kaybolur. Dizideki bir taş yere düşmüş: önce onu yerine dikin.",
            new Vector3(5798f, 1.2f, 0f), true, new Vector3(5799f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | 8 domino köprü parçası (4'er m) | çıkış — start | 8 domino bridge pieces (4 m each) | exit
        Kutu2D(t, "Zemin_Bas", 5801f, -2f, 10f, 4f, mKagitZemin);        // 5796 .. 5806, üstü 0
        Kutu2D(t, "Zemin_Son", 5844f, -2f, 12f, 4f, mKagitZemin);        // 5838 .. 5850
        Cikis(b, 5846f, out GameObject _);
        KalemYasakAlan(t, 5798f, 5852f, -12f, 22f);                       // Kalemle köprü kurulmasın — No pen bridges
        Tabela(t, "Taşlar devrildikçe köprü açılır,\nkalkınca arkadan kaybolur", new Vector3(5801f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        const int n = 8;
        var parcalar = new Collider2D[n];
        var gorseller = new Transform[n];
        for (int i = 0; i < n; i++)
        {
            float cx = 5808f + 4f * i;
            var go = new GameObject("KopruParca_" + (i + 1));
            go.layer = d2;
            go.transform.SetParent(t, false);
            go.transform.position = new Vector3(cx, 0f, 0f);
            var c = go.AddComponent<BoxCollider2D>();
            c.offset = new Vector2(0f, -0.3f); c.size = new Vector2(4f, 0.6f);
            c.enabled = false;
            parcalar[i] = c;
            // Görsel: yan yatmış domino taşı; üst yüzü sabit, aşağı doğru büyür — Visual: a domino lying on its side; top edge fixed, grows downward
            var g = new GameObject("Gorsel").transform;
            g.SetParent(go.transform, false);
            g.gameObject.layer = d2;
            var m = Model(i % 2 == 0 ? "Domino_Tas" : "Domino_Tas2", g, new Vector3(2f, -0.3f, 0f), new Vector3(0.6f, 4f, 0.7f), d2, false);
            if (m != null) m.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            else Primitif(PrimitiveType.Cube, g, "Tas", new Vector3(0f, -0.3f, 0f), new Vector3(4f, 0.6f, 0.7f), malzHaritasi["DominoFildisi"], d2);
            g.localScale = new Vector3(1f, 0.001f, 1f);
            g.gameObject.SetActive(false);
            gorseller[i] = g;
        }

        var dm = b.gameObject.AddComponent<DominoAlani>();
        dm.Bolum = b;
        dm.Parcalar = parcalar;
        dm.ParcaGorselleri = gorseller;
        dm.Aralik = 0.45f; dm.Bekleme = 4.5f;

        // 3D: oda, keçe minder üstünde 8 dev domino (Blender); 6. taş yere düşmüş — room, 8 giant dominoes on a felt mat (Blender); the 6th has fallen
        Oda3D(t, new Vector3(5818f, 0f, 50f), new Vector2(44f, 20f));
        const float dz = 56f, k = 1.2f;
        Model("Domino_Zemin", t, new Vector3(5818f, 0f, dz), new Vector3(18.24f, 0f, 0f), d3);
        const int eksik = 5;
        var taslar = new Transform[n];
        for (int i = 0; i < n; i++)
        {
            var kok = new GameObject("Domino_" + (i + 1)).transform;
            kok.SetParent(t, false);
            kok.localPosition = new Vector3(5810f + 2f * i, 0.1f, dz);
            kok.gameObject.layer = d3;
            if (Model(i % 2 == 0 ? "Domino_Tas" : "Domino_Tas2", kok, Vector3.zero, new Vector3(0f, 2f * k, 0f), d3) == null)
                Primitif(PrimitiveType.Cube, kok, "Tas", new Vector3(0f, k, 0f), new Vector3(k, 2f * k, 0.43f), malzHaritasi["DominoFildisi"], d3);
            var bc = kok.gameObject.AddComponent<BoxCollider>();
            bc.center = new Vector3(0f, k, 0f); bc.size = new Vector3(1.1f * k, 2f * k, 0.5f * k);
            var al = kok.gameObject.AddComponent<DominoAleti>();
            al.Alan = dm; al.Sira = i;
            taslar[i] = kok;
        }
        dm.Taslar = taslar; dm.EksikSira = eksik;
        dm.EksikYerdeKonum = new Vector3(5810f + 2f * eksik + 0.4f, 0.22f, dz - 3.6f);   // Minderin önünde, yerde — On the floor in front of the mat
        dm.EksikYerdeAci = new Vector3(-90f, 0f, 25f);
        dm.DevrilmeAcisi = -72f;
        dm.Merkez = taslar[0];
        Tabela(t, "DOMİNO: sol tık\nyere düşen taşı dik · ilk taşı it", new Vector3(5806.5f, 0.15f, dz - 2f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(5799.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        Oyuncak(t, "Oyuncak_Bloklar", new Vector3(5832f, 0f, 58f), 1.4f, -15f);
        OyuncakTop(t, "Oyuncak_Top", new Vector3(5830f, 0f, 44f), 1.44f, 0.7f, 0.4f);
        OyunOdasiKabuk(t, 5818f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        DominoSusleri(t, 5818f);         // Oyun köşesi: domino kutusu, kara tahta, oyun rafı — games corner
        Cikis3D(b, new Vector3(5836f, 0f, 44f));
    }

    // 29. bölüm: Balon (No 28, x 6000) — Level 29: Balloon
    static void BolumBalon()
    {
        TeraziMateryalleri();
        var b = YeniBolum(28, "Balon",
            "BEDEN odadaki pompayı sol tık basılı tutarak çalıştırsın: balon şiştikçe KAFA'nın sepeti yükselir. Balon yavaşça hava kaçırır; fazla şişerse tavandaki iğneye değip patlar. Sepet rafın hizasına (8 m) gelince KAFA atlasın.",
            new Vector3(5998f, 1.2f, 0f), true, new Vector3(5999f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | balonlu sepet (çukurun üstünde) | 8 m yüksek raf ve çıkış — start | balloon basket (over a pit) | 8 m shelf and exit
        Kutu2D(t, "Zemin_Bas", 6001.75f, -2f, 11.5f, 4f, mKagitZemin);    // 5996 .. 6007,5, üstü 0
        Kutu2D(t, "Raf", 6021f, -2f, 18f, 20f, mKagitZemin);              // 6012 .. 6030, üstü 8
        Cikis(b, 6026f, 8f, out GameObject _);
        KalemYasakAlan(t, 5998f, 6032f, -12f, 22f);                       // Kalemle merdiven kurulmasın — No pen stairs
        Tabela(t, "Sepete bin: BEDEN pompalasın,\n8 metrede rafa atla", new Vector3(6001f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        // Sepet: kinematik, üstü yürünür; üstünde ipler ve balon — Basket: kinematic, walkable; ropes and balloon above
        const float sepetX = 6009f;
        var sp = new GameObject("BalonSepeti");
        sp.layer = d2;
        sp.transform.SetParent(t, false);
        sp.transform.position = new Vector3(sepetX, 0f, 0f);
        var sc = sp.AddComponent<BoxCollider2D>();
        sc.offset = new Vector2(0f, -0.15f); sc.size = new Vector2(3f, 0.3f);
        var rb = sp.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        sp.AddComponent<GolgePlatform>();
        if (Model("Balon_Sepet", sp.transform, Vector3.zero, new Vector3(0f, 4.124f, 0f), d2) is GameObject sm)
            sm.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        else Primitif(PrimitiveType.Cube, sp.transform, "Sepet", new Vector3(0f, -0.55f, 0f), new Vector3(2.8f, 1.1f, 0.9f), malzHaritasi["SepetHasir"], d2);
        var sayfaBalon = new GameObject("Balon").transform;
        sayfaBalon.SetParent(sp.transform, false);
        sayfaBalon.localPosition = new Vector3(0f, 3f, 0f);
        sayfaBalon.gameObject.layer = d2;
        if (Model("Balon", sayfaBalon, Vector3.zero, new Vector3(0f, 2.48f, 0f), d2) == null)
            Primitif(PrimitiveType.Sphere, sayfaBalon, "Balon", new Vector3(0f, 1.2f, 0f), new Vector3(2f, 2.4f, 2f), malzHaritasi["BalonKirmizi"], d2);
        // Tavandaki iğne: sepet 9,5 m'yi geçerse balon değer — Ceiling pin: the balloon touches it if the basket passes 9.5 m
        const float igneH = 9.5f;
        // İğnenin ucu modelin orijininde, başı yukarıda: tavana saplı durur — Pin tip at the model origin, head up: stuck into the ceiling
        Kutu2D(t, "Tavan", sepetX, igneH + 6.1f + 1.84f, 5f, 1.2f, mKagitZemin);
        if (Model("Balon_Igne", t, new Vector3(sepetX, igneH + 6.1f, 0f), new Vector3(0f, 1.24f, 0f), d2) == null)
            Primitif(PrimitiveType.Cylinder, t, "Igne", new Vector3(sepetX, igneH + 6.6f, 0f), new Vector3(0.05f, 0.5f, 0.05f), malzHaritasi["Celik"], d2);

        var bl = b.gameObject.AddComponent<BalonAlani>();
        bl.Bolum = b;
        bl.Sepet = rb; bl.SepetX = sepetX; bl.TabanY = 0f;
        bl.Yukseklik = 11f; bl.IgneYuksekligi = igneH;
        bl.SayfaBalonu = sayfaBalon;
        bl.Vurus = 0.06f; bl.VurusAraligi = 0.4f; bl.Kacak = 0.03f;

        // 3D: oda; pompa ve hortumla bağlı dev balon (Blender) — room; pump and a giant balloon on its hose (Blender)
        Oda3D(t, new Vector3(6018f, 0f, 50f), new Vector2(44f, 20f));
        const float px = 6015f, pz = 56f, k = 1.3f;
        var kok = new GameObject("Pompa");
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = new Vector3(px, 0f, pz);
        var ic = new GameObject("Model").transform;            // Hortum +X'e uzansın diye 180° — Turned 180° so the hose runs to +X
        ic.SetParent(kok.transform, false);
        ic.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ic.localScale = Vector3.one * k;
        ic.gameObject.layer = d3;
        // Model() dünya boyutuna ölçekler: boyları k ile çarp — Model() scales to world size: multiply heights by k
        if (Model("Balon_Pompa", ic, Vector3.zero, new Vector3(0f, 1.247f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, ic, "Pompa", new Vector3(0f, 0.6f, 0f), new Vector3(0.26f, 0.6f, 0.26f), malzHaritasi["PompaGovde"], d3);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(ic, false); kol.localPosition = new Vector3(0f, 0.65f, 0f); kol.gameObject.layer = d3;
        Model("Balon_PompaKol", kol, Vector3.zero, new Vector3(0f, 0.985f * k, 0f), d3);
        var pc = kok.AddComponent<BoxCollider>();
        pc.center = new Vector3(0f, 0.9f * k, 0f); pc.size = new Vector3(1.0f * k, 1.8f * k, 0.8f * k);
        kok.AddComponent<BalonAleti>().Alan = bl;
        // Balonun düğümü hortumun yukarı kıvrılan ağızlığına takılı (Blender ucu 2,05, -0,2, 0,3 → dünyada +X, -Z); balon düğümünden büyür
        // The balloon's knot sits on the hose's upturned nozzle (Blender tip 2.05, -0.2, 0.3 → world +X, -Z); the balloon grows from its knot
        var odaBalon = new GameObject("OdaBalonu").transform;
        odaBalon.SetParent(t, false);
        odaBalon.position = new Vector3(px + 2.05f * k, 0.3f * k, pz - 0.2f * k);
        odaBalon.gameObject.layer = d3;
        if (Model("Balon", odaBalon, Vector3.zero, new Vector3(0f, 2.48f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Sphere, odaBalon, "Balon", new Vector3(0f, 1.6f, 0f), new Vector3(2.6f, 3.1f, 2.6f), malzHaritasi["BalonKirmizi"], d3);
        bl.OdaBalonu = odaBalon; bl.PompaKol = kol; bl.Merkez = kok.transform;
        Tabela(t, "POMPA: sol tık basılı tut\npompala · balon patlamasın", new Vector3(px, 0.15f, pz - 1.2f * k), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        // Oda oyuncakları (Blender) — Room toys (Blender)
        Oyuncak(t, "Oyun_KitapRafi", new Vector3(5999.5f, 0f, 59.65f), 2.87f, 180f);   // Dolu kitap rafı, önü odaya dönük — full bookcase facing the room
        Oyuncak(t, "Oyuncak_Tren", new Vector3(6030f, 0f, 58f), 1.58f, 0f);
        OyuncakTop(t, "Oyuncak_Top", new Vector3(6008f, 0f, 44f), 1.44f, 0.7f, 0.4f);
        OyunOdasiKabuk(t, 6018f);        // Tavanlı, pencereli gerçek oda — a real room with a ceiling and windows
        DogumGunuSusleri(t, 6018f);      // Balonun sebebi: doğum günü partisi — the reason for the balloon: a birthday party
        Cikis3D(b, new Vector3(6036f, 0f, 44f));
    }

    // Gizli defter parçaları (#39): her bölüme bir tane. Tek numaralı bölümlerde sayfada (KAFA), çift numaralılarda odada (BEDEN).
    // Yerleri başlangıç noktasına göre güvenli seçilir: sayfada başlangıcın biraz gerisinde ve üstünde; odada BEDEN'in arkasında, duvara çarpmadan.
    // Hidden notebook pieces (#39): one per level. Odd levels on the page (KAFA), even levels in the room (BEDEN).
    // Spots are chosen safely from the start point: on the page a little behind and above the start; in the room behind BEDEN, short of any wall.
    static void DefterParcalariYerlestir()
    {
        malzHaritasi["ParcaSayfa"] = Mat("3D_ParcaSayfa", new Color32(250, 243, 218, 255), false, 0.2f);
        malzHaritasi["ParcaCizgi"] = Mat("3D_ParcaCizgi", new Color32(115, 158, 224, 255), false, 0.2f);
        malzHaritasi["ParcaKenar"] = Mat("3D_ParcaKenar", new Color32(224, 77, 64, 255), false, 0.2f);
        malzHaritasi["ParcaMurekkep"] = Mat("3D_ParcaMurekkep", new Color32(30, 40, 90, 255), false, 0.4f);
        Physics.SyncTransforms();
        Physics2D.SyncTransforms();
        var bolumler = Object.FindObjectsByType<Bolum>();
        foreach (var b in bolumler)
        {
            if (b == null || b.Baslangic2D == null || b.Baslangic3D == null) continue;
            bool sayfada = b.No % 2 == 0;          // 1., 3., 5. … bölüm — levels 1, 3, 5 …
            Vector3 konum;
            int katman = sayfada ? d2 : d3;
            if (sayfada)
            {
                Vector2 bas = b.Baslangic2D.position;
                konum = new Vector3(bas.x - 1.6f, bas.y + 0.9f, -0.2f);
                // Arkada zemin yoksa ya da duvar varsa önüne al — If there's no floor or there's a wall behind, put it ahead instead
                bool zeminVar = Physics2D.Raycast(new Vector2(konum.x, konum.y), Vector2.down, 4f, 1 << d2).collider != null;
                bool dolu = Physics2D.OverlapCircle(new Vector2(konum.x, konum.y), 0.45f, 1 << d2) != null;
                if (!zeminVar || dolu) konum = new Vector3(bas.x + 1.8f, bas.y + 0.9f, -0.2f);
            }
            else
            {
                Vector3 bas = b.Baslangic3D.position + Vector3.up * 0.2f;
                Vector3 yon = Quaternion.Euler(0f, b.BaslangicYaw + 180f, 0f) * Vector3.forward;   // BEDEN'in arkası — behind BEDEN
                float mesafe = 4f;
                if (Physics.Raycast(bas + Vector3.up * 0.8f, yon, out var h, 6f, 1 << d3, QueryTriggerInteraction.Ignore))
                    mesafe = Mathf.Clamp(h.distance - 1.2f, 1.5f, 4f);
                konum = bas + yon * mesafe + Vector3.up * 0.7f;
                if (!Physics.Raycast(konum + Vector3.up * 0.5f, Vector3.down, 4f, 1 << d3, QueryTriggerInteraction.Ignore))
                    konum = bas + Vector3.right * 2f + Vector3.up * 0.7f;   // Zemin yoksa yanına — No floor: beside instead
            }
            var kok = new GameObject("DefterParcasi");
            kok.layer = katman;
            kok.transform.SetParent(b.transform, true);
            kok.transform.position = konum;
            var g = new GameObject("Gorsel").transform;
            g.SetParent(kok.transform, false);
            g.gameObject.layer = katman;
            if (Model("Defter_Parcasi", g, Vector3.zero, new Vector3(0f, sayfada ? 1.1f : 0.9f, 0f), katman) == null)
                Primitif(PrimitiveType.Cube, g, "Parca", Vector3.zero, new Vector3(0.8f, 1f, 0.03f), malzHaritasi["ParcaSayfa"], katman);
            var dp = kok.AddComponent<DefterParcasi>();
            dp.Bolum = b; dp.Sayfada = sayfada; dp.Gorsel = g; dp.Menzil = sayfada ? 1.3f : 1.4f;
        }
    }

    // Oyun odası süsleri: odanın dışında dev oyuncaklar (Blender) — Playroom decor: giant toys outside the room (Blender)
    static void OyunOdasi(Transform kok)
    {
        Ortu(kok, "OyunOdasi", OyunOdasiX0, OyunOdasiX1, DunyaMat("OyunHali", new Color32(240, 186, 104, 255)));
        TeraziMateryalleri();
        void Dev(string model, Vector3 konum, float boy, float yaw)
        {
            var e = Esyakok(kok, model, konum, yaw);
            if (Model(model, e, Vector3.zero, new Vector3(0f, boy, 0f), d3) == null)
                Parca(e, PrimitiveType.Cube, new Vector3(0f, boy / 2f, 0f), Vector3.one * boy, DunyaMat("OyuncakKirmizi", new Color32(230, 70, 60, 255), 0.4f));
        }
        Dev("Oyuncak_Bloklar", new Vector3(4592f, -1f, 80f), 14f, 15f);
        Dev("Oyuncak_Top", new Vector3(4652f, -1f, 34f), 10f, 0f);
        Dev("Oyuncak_Tren", new Vector3(4645f, -1f, 84f), 9f, -10f);
        Dev("Oyuncak_Raf", new Vector3(4610f, -1f, 92f), 16f, 0f);
    }

    static Color NoktaliKagit(int x, int y)
    {
        Color zemin = new Color32(255, 246, 232, 255), nokta = new Color32(244, 170, 110, 255);
        int dx = x % 32 - 16, dy = y % 32 - 16;
        return dx * dx + dy * dy < 10 ? nokta : zemin;
    }
}
