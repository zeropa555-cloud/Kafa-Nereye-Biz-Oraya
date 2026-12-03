// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.Atolye.cs
// Mekanik: Sahne kurucuda atölye bölümünün yerini (x 3000 civarı) hazırlar ve her mekaniğin kapalı
//          bir kopyasını kurar.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Sahne kurucuda atölye bölümünün yerini (x 3000 civarı) hazırlar ve her mekaniğin kapalı bir kopyasını kurar.
// Builds the workshop area (around x 3000) in the scene builder and a disabled copy of every mechanic.

using System.Collections.Generic;
using System.Linq;
using KafaNereye;
using UnityEditor;
using UnityEngine;

/// <summary>Sayfa ızgarası 40 × 10, oda 46 × 20; içerik oyunda koddan kurulur (Atolye.cs) — Page grid 40 × 10, room 46 × 20; content built from code (Atolye.cs)</summary>
public static partial class RevizeSahneKurucu
{
    static void BolumAtolye()
    {
        // Banyonun sağında, oyun bölümlerinden ayrı (eskiden 15. bölümle aynı yerdeydi: zeminler iç içe giriyordu) — Right of the bathroom, apart from the levels (it used to overlap level 15)
        const float sayfaX0 = 3708f, odaX0 = 3705f, odaZ0 = 40f;
        float odaOrtaX = odaX0 + AtolyeVeri.OG / 2f, odaOrtaZ = odaZ0 + AtolyeVeri.OZ / 2f;
        var b = YeniBolum(Bolum.AtolyeNo, "Atölye",
            "Sizin bölümünüz! Birlikte kendi çıkışlarınıza ulaşın. (Esc > Atölyeye dön)",
            new Vector3(sayfaX0 + 1f, 1.2f, 0f), true, new Vector3(odaX0 + 1.5f, 1.1f, odaZ0 + 7.5f));
        b.gameObject.name = "Atolye";
        b.Atolye = true;
        b.Dunya = "Atölye";
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;
        b.OlumY = -10f;
        var t = b.transform;
        // Masa bu kadar uzanmıyor: atölyenin altına bir masa parçası ve kendi lambası — Table doesn't reach here: add a table piece and a light
        Kutu3D(t, "Masa_Atolye", new Vector3(3740f, -2.5f, 62.5f), new Vector3(100f, 3f, 75f), mMasa); // x 3690 .. 3790
        var isik = new GameObject("AtolyeIsigi");
        isik.transform.SetParent(t, false);
        isik.transform.position = new Vector3(odaOrtaX, 14f, odaOrtaZ - 8f);
        isik.transform.rotation = Quaternion.LookRotation(new Vector3(odaOrtaX, 0f, odaOrtaZ) - isik.transform.position);
        var il = isik.AddComponent<Light>();
        il.type = LightType.Spot;
        il.color = new Color(1f, 0.93f, 0.8f);
        il.range = 40f; il.spotAngle = 110f; il.innerSpotAngle = 70f; il.intensity = 5f;
        il.shadows = LightShadows.None;
        il.cullingMask = Katman.Maske3D | 1;
        var mSilgiT = Mat("2D_SilgiTehlike", new Color32(240, 128, 150, 255), false, 0.3f);

        // Sayfanın arkasına defter kâğıdı (ana defter 2700'de biter) — Notebook paper behind the page (main notebook ends at 2700)
        var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(MatKlasor + "/Defter.png");
        var mk = Mat("2D_Defter_Atolye", Color.white, true);
        if (doku != null)
        {
            mk.mainTexture = doku;
            if (mk.HasProperty("_BaseMap")) { mk.SetTexture("_BaseMap", doku); mk.SetTextureScale("_BaseMap", new Vector2(24f, 12f)); }
            mk.mainTextureScale = new Vector2(24f, 12f);
            EditorUtility.SetDirty(mk);
        }
        var arka = Primitif(PrimitiveType.Quad, t, "AtolyeSayfa", new Vector3(sayfaX0 + 20f, 6f, 9f), new Vector3(96f, 48f, 1f), mk, d2);
        arka.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // KAFA çıkışı tek kökte, oyunda koddaki yere taşınır — KAFA exit under one root, moved to its coded spot in play
        var cikis = new GameObject("Cikis2D");
        cikis.layer = d2;
        cikis.transform.SetParent(t, false);
        var ct = cikis.transform;
        if (Model("Kapi_Cerceve", ct, new Vector3(0f, 0f, 0.3f), new Vector3(0f, 2.6f, 0f), d2) == null)
            Primitif(PrimitiveType.Cube, ct, "Kapi_Cerceve", new Vector3(0f, 1.3f, 0.3f), new Vector3(1.6f, 2.6f, 0.2f), mKapiCerceve, d2);
        if (Model("Kapi_Panel", ct, new Vector3(0f, 0f, 0.22f), new Vector3(0f, 2.4f, 0f), d2) == null)
            Primitif(PrimitiveType.Cube, ct, "Kapi_Acik", new Vector3(0f, 1.25f, 0.1f), new Vector3(1.3f, 2.4f, 0.2f), mKapi, d2);
        var tetik = new GameObject("Cikis_Tetik");
        tetik.layer = d2;
        tetik.transform.SetParent(ct, false);
        tetik.transform.localPosition = new Vector3(0f, 1.5f, 0f);
        var c = tetik.AddComponent<BoxCollider2D>();
        c.isTrigger = true;
        c.size = new Vector2(1.5f, 3f);
        tetik.AddComponent<BolumCikisi>().Bolum = b;
        ct.position = new Vector3(sayfaX0 + AtolyeVeri.G - 2.5f, 0f, 0f);

        // BEDEN odası: duvarlar, şerit, çıkış; zemini oyun hücre hücre kurar — BEDEN room: walls, strip, exit; floor built per cell in play
        float gx = AtolyeVeri.OG, gz = AtolyeVeri.OZ;
        var om = new Vector3(odaOrtaX, 0f, odaOrtaZ);
        Kutu3D(t, "Duvar_Sol", om + new Vector3(0f, 1.5f, gz / 2f + 0.5f), new Vector3(gx, 3f, 1f), mDuvar3D);
        Kutu3D(t, "Duvar_Sag", om + new Vector3(0f, 1.5f, -gz / 2f - 0.5f), new Vector3(gx, 3f, 1f), mDuvar3D);
        Kutu3D(t, "Duvar_Arka", om + new Vector3(-gx / 2f - 0.5f, 1.5f, 0f), new Vector3(1f, 3f, gz), mDuvar3D);
        Kutu3D(t, "Duvar_On", om + new Vector3(gx / 2f + 0.5f, 1.5f, 0f), new Vector3(1f, 3f, gz), mDuvar3D);
        IsikSeridi(b, odaX0, odaX0 + gx);
        Cikis3D(b, new Vector3(odaX0 + gx - 3.5f, 0f, odaZ0 + 8.5f));
        Tabela(t, "ATÖLYE  ·  IŞIKTAKİ KUTULARIN GÖLGESİ SAYFAYA DÜŞER", new Vector3(odaOrtaX, 2.3f, 59.95f),
            Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);

        // Kutu havuzu: koddaki kutular bundan, fazlası gizlenir — Box pool: coded boxes come from it, extras hidden
        var havuz = new KutuNet[AtolyeVeri.EnCokKutu];
        for (int i = 0; i < havuz.Length; i++)
            havuz[i] = Kutu(new Vector3(odaX0 + 5f + i * 2f, 0.6f, odaZ0 + 12f), "AtolyeKutu_" + (i + 1), b);

        // Mıknatıs ağ objesi, açık kalır; kodda yoksa sunucu gizler — Magnet is a net object, stays on; server hides it if unused
        var miknatis = MiknatisKutusu(b, new Vector3(odaX0 + 20f, 0.6f, odaZ0 + 12f), "AtolyeMiknatis");
        var kutular = havuz.ToList();
        kutular.Add(miknatis);
        b.Kutular = kutular.ToArray();

        var at = b.gameObject.AddComponent<Atolye>();
        at.Bolum = b;
        at.Havuz = havuz;
        at.Miknatis = miknatis;
        at.Cikis2D = ct;
        at.SayfaX0 = sayfaX0;
        at.OdaX0 = odaX0;
        at.OdaZ0 = odaZ0;
        at.Blok = mKagitZemin;
        at.Silgi = mSilgiT;
        at.Engel = mEngel;
        at.Gizli = mGizli;
        at.Yasak = mSilgi;
        at.Duvar = mDuvar3D;
        at.Zemin = mZemin3D;
        at.Cam = mCam;
        at.Catlak = mCatlak;
        at.Izgara = Mat("Atolye_Izgara", new Color32(120, 150, 200, 255), true);
        at.Imlec = Mat("Atolye_Imlec", new Color32(255, 213, 74, 255), true);

        Salter(b, 0f);
        at.Salter = t.Find("Salter").gameObject;
        at.Kapilar = new KapiInen[AtolyeVeri.EnCokKapi];
        for (int i = 0; i < at.Kapilar.Length; i++)
        {
            var kapi = Kutu3D(t, "AtolyeKapi_" + (i + 1), new Vector3(odaOrtaX, 1.5f, odaZ0 + 2f + i * 2f), new Vector3(1f, 3f, 1f), mKapi3D);
            var ki = kapi.AddComponent<KapiInen>();
            ki.Bolum = b;
            at.Kapilar[i] = ki;
        }

        at.Plaka = Grupla(b, "AtolyePlaka", () => Plaka(b, Vector3.zero));
        Hedef(b, Vector3.zero);
        at.Hedef = t.Find("Hedef").gameObject;

        at.Saat = SaatKur(b, Vector3.zero);
        at.ZamanSilgileri = new ZamanHareketli[AtolyeVeri.EnCokZaman];
        at.ZamanPlatformlari = new ZamanHareketli[AtolyeVeri.EnCokZaman];
        for (int i = 0; i < AtolyeVeri.EnCokZaman; i++)
        {
            ZamanSilgisi(b, "AtolyeZamanSilgi_" + (i + 1), sayfaX0 + 5f, 3f, 2f, 0f, mSilgiT);
            at.ZamanSilgileri[i] = t.Find("AtolyeZamanSilgi_" + (i + 1)).GetComponent<ZamanHareketli>();
            ZamanPlatformu(b, "AtolyeZamanPlatform_" + (i + 1), sayfaX0 + 8f, 4f, 0f);
            at.ZamanPlatformlari[i] = t.Find("AtolyeZamanPlatform_" + (i + 1)).GetComponent<ZamanHareketli>();
        }

        // Ayna: fener ışığı aynaya, yansıma sayfada köprü olur — Mirror: lantern lights it, reflection becomes a bridge on the page
        var ayna = AynaKur(b, out Transform fener, out Transform aynaCam);
        at.Ayna = ayna;
        at.AynaFener = fener;
        at.AynaCam = aynaCam;

        var mDemir = Mat("2D_Demir", new Color32(120, 128, 142, 255), false, 0.55f);
        var p1 = DemirPlatform(t, "AtolyeDemir_1", sayfaX0 + 10f, 2f, 0.6f, mDemir);
        var p2 = DemirPlatform(t, "AtolyeDemir_2", sayfaX0 + 20f, 2f, 0.6f, mDemir);
        var md = new GameObject("AtolyeMiknatisAlani");
        md.transform.SetParent(t, false);
        var alan = md.AddComponent<MiknatisAlani>();
        alan.Bolum = b;
        alan.Miknatis = miknatis;
        alan.Platformlar = new[] { p1, p2 };
        alan.Raylar = new[] { new Vector2(sayfaX0 + 5f, sayfaX0 + 15f), new Vector2(sayfaX0 + 15f, sayfaX0 + 25f) };
        alan.PlatformY = new[] { 2f, 2f };
        at.MiknatisAlani = alan;
        at.Demirler = new[] { p1, p2 };

        // Bekçi ve gürültü ölçeği (sayfada bekçinin altında, odada arka duvarda) — Guard and noise meter (under guard on page, back wall in room)
        at.Bekci = BekciKur(b, out GameObject metre3);
        at.BekciMetre3D = metre3;

        var mKaranlik = Mat("2D_Karanlik", new Color32(16, 17, 24, 255), true);
        at.KaranlikPerde = Primitif(PrimitiveType.Quad, t, "AtolyeKaranlikPerde", new Vector3(sayfaX0 + 20f, 4f, 1.6f), new Vector3(46f, 20f, 1f), mKaranlik, d2);
        at.KaranlikPerde.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var ks = b.gameObject.AddComponent<KaranlikSayfa>();
        ks.Bolum = b;
        ks.Gizliler = new GameObject[0];
        ks.Sayfa = new Rect(sayfaX0 - 1f, -2f, AtolyeVeri.G + 2f, AtolyeVeri.Y + 4f);
        ks.enabled = false;
        at.Karanlik = ks;

        // Cam köprü: sahte camları bölümü kuran belirler — Glass bridge: the level maker picks the fake panes
        var kopru = b.gameObject.AddComponent<CamKoprusu>();
        kopru.Parcalar = new CamParca[0];
        kopru.SabitMaske = true;
        at.Kopru = kopru;

        AtolyeYeniParcalar(b, at);   // #48: balon, sapan, ters yer çekimi, müzik kutusu, slayt makinesi — balloon, slingshot, reverse gravity, music box, slide projector

        foreach (var go in new GameObject[] { at.Salter, at.Plaka, at.Hedef, at.Saat, at.Ayna.gameObject, md, p1.gameObject, p2.gameObject,
                                              at.Bekci, at.BekciMetre3D, at.KaranlikPerde })
            go.SetActive(false);
        foreach (var k in at.Kapilar) k.gameObject.SetActive(false);
        foreach (var z in at.ZamanSilgileri) z.gameObject.SetActive(false);
        foreach (var z in at.ZamanPlatformlari) z.gameObject.SetActive(false);
    }

    /// <summary>Yardımcının eklediği parçaları tek kökte topla (birlikte taşınsın) — Group a helper's parts under one root (move together)</summary>
    static GameObject Grupla(Bolum b, string ad, System.Action yap)
    {
        var once = new HashSet<Transform>(b.transform.Cast<Transform>());
        yap();
        var kok = new GameObject(ad);
        kok.transform.SetParent(b.transform, false);
        foreach (var c in b.transform.Cast<Transform>().ToList())
            if (!once.Contains(c) && c != kok.transform) c.SetParent(kok.transform, true);
        return kok;
    }

    static KutuNet MiknatisKutusu(Bolum b, Vector3 konum, string ad)
    {
        var mMiknatis = Mat("3D_Miknatis", new Color32(222, 52, 52, 255), false, 0.35f);
        var mGumus = Mat("3D_Gumus", new Color32(205, 210, 220, 255), false, 0.7f);
        var miknatis = Kutu(konum, ad, b);
        foreach (Transform c in miknatis.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(c.gameObject);
        Primitif(PrimitiveType.Cube, miknatis.transform, "Govde", new Vector3(0f, -0.15f, 0f), new Vector3(1f, 0.7f, 1f), mMiknatis, d3);
        Primitif(PrimitiveType.Cube, miknatis.transform, "KutupN", new Vector3(-0.32f, 0.32f, 0f), new Vector3(0.34f, 0.3f, 1f), mGumus, d3);
        Primitif(PrimitiveType.Cube, miknatis.transform, "KutupS", new Vector3(0.32f, 0.32f, 0f), new Vector3(0.34f, 0.3f, 1f), mGumus, d3);
        var gy = miknatis.GetComponent<GolgeYansitici>();
        if (gy != null) Object.DestroyImmediate(gy); // Mıknatısın gölgesi sayfaya düşmez — Magnet casts no shadow on the page
        return miknatis;
    }

    static GameObject SaatKur(Bolum b, Vector3 konum)
    {
        var saat = new GameObject("AtolyeSaat");
        saat.layer = d3;
        saat.transform.SetParent(b.transform, false);
        saat.transform.position = konum;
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
        Primitif(PrimitiveType.Cylinder, saat.transform, "Ayak", new Vector3(0f, -1.0f, 0.1f), new Vector3(0.2f, 0.6f, 0.2f), mMetal, d3);
        var zs = saat.AddComponent<ZamanSaati>();
        zs.Bolum = b;
        zs.Yelkovan = pivot;
        zs.Kadran = kadran.GetComponent<Renderer>();
        zs.Periyot = 4f;
        zs.TepeFazi = 0.25f;
        return saat;
    }

    /// <summary>Ayna düzeneği (Ayna bölümündekinin aynısı) — Mirror rig (same as in the Mirror level)</summary>
    static AynaIsigi AynaKur(Bolum b, out Transform fenerT, out Transform aynaT)
    {
        var duzenek = new GameObject("AtolyeAyna");
        duzenek.layer = d3;
        duzenek.transform.SetParent(b.transform, false);
        var fener = new GameObject("Fener");
        fener.layer = d3;
        fener.transform.SetParent(duzenek.transform, false);
        Primitif(PrimitiveType.Cylinder, fener.transform, "Ayak", new Vector3(0f, 0.6f, 0f), new Vector3(0.25f, 0.6f, 0.25f), mMetal, d3);
        var govde = Primitif(PrimitiveType.Cylinder, fener.transform, "Govde", new Vector3(0f, 1.5f, 0f), new Vector3(0.7f, 0.45f, 0.7f), mMetal, d3);
        govde.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        Primitif(PrimitiveType.Cylinder, fener.transform, "Cam", new Vector3(0.46f, 1.5f, 0f), new Vector3(0.6f, 0.02f, 0.6f), mIsik, d3)
            .transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var kaynak = new GameObject("IsikAgzi").transform;
        kaynak.SetParent(fener.transform, false);
        kaynak.localPosition = new Vector3(0f, 1.5f, 0f);

        var ayna = new GameObject("Ayna");
        ayna.layer = d3;
        ayna.transform.SetParent(duzenek.transform, false);
        ayna.transform.position = new Vector3(0f, 1.5f, 0f);
        var cerceve = Primitif(PrimitiveType.Cube, ayna.transform, "Cerceve", new Vector3(0f, 0f, -0.05f), new Vector3(2.4f, 1.8f, 0.1f), mAhsapKoyu, d3);
        var tik = cerceve.AddComponent<BoxCollider>();
        tik.size = new Vector3(1f, 1f, 4f);
        Primitif(PrimitiveType.Cube, ayna.transform, "Cam", new Vector3(0f, 0f, 0.03f), new Vector3(2.2f, 1.6f, 0.04f), mCam, d3);
        Primitif(PrimitiveType.Cylinder, ayna.transform, "AynaAyagi", new Vector3(0f, -1.15f, 0f), new Vector3(0.3f, 0.35f, 0.3f), mMetal, d3);

        var ai = duzenek.AddComponent<AynaIsigi>();
        ai.Bolum = b;
        ai.Kaynak = kaynak;
        ai.Ayna = ayna.transform;
        ai.Malzeme = mIsik;
        ai.DuvarZ = 59.95f;
        fenerT = fener.transform;
        aynaT = ayna.transform;
        return ai;
    }

    /// <summary>Uyuyan bekçi (Sessiz bölümdekinin aynısı) ve gürültü ölçekleri — Sleeping guard (as in the Silent level) and noise meters</summary>
    static GameObject BekciKur(Bolum b, out GameObject metre3Kok)
    {
        var t = b.transform;
        var mBekci = Mat("2D_Bekci", new Color32(34, 36, 52, 255), false, 0.2f);
        var mGoz = Mat("2D_BekciGoz", new Color32(245, 242, 232, 255), true);
        var mBebek = Mat("2D_BekciBebek", new Color32(20, 20, 26, 255), true);
        var mMetreArka = Mat("Metre_Arka", new Color32(40, 42, 50, 255), true);
        var mMetre = Mat("Metre_Dolu", new Color32(80, 214, 120, 255), true);

        var bekci = new GameObject("AtolyeBekci");
        bekci.layer = d2;
        bekci.transform.SetParent(t, false);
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
        var metre2 = Metre(bekci.transform, "Metre2D", new Vector3(0f, -2.2f, -0.4f), new Vector3(3.4f, 0.3f, 0.2f), mMetreArka, mMetre, d2, out Renderer dolu2);
        var metre3 = Metre(t, "AtolyeMetre3D", new Vector3(3011f, 2.35f, 59.9f), new Vector3(5f, 0.35f, 0.05f), mMetreArka, mMetre, d3, out Renderer dolu3);
        metre3Kok = metre3.parent.gameObject;

        var sb = bekci.AddComponent<SessizBekci>();
        sb.Bolum = b;
        sb.GozKapagiSol = kapakSol;
        sb.GozKapagiSag = kapakSag;
        sb.Gozbebekleri = bebekler.ToArray();
        sb.Metre2D = metre2;
        sb.Metre3D = metre3;
        sb.MetreGorselleri = new[] { dolu2, dolu3 };
        return bekci;
    }
}
