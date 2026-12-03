// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.Mutfak.cs
// Mekanik: Mutfak #31: ocak ve buzdolabı mekaniğiyle 3 yeni mutfak bölümü (19-21. bölümler, No
//          18-20, x 4000 / 4200 / 4400).
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Mutfak #31: ocak ve buzdolabı mekaniğiyle 3 yeni mutfak bölümü (19-21. bölümler, No 18-20, x 4000 / 4200 / 4400).
// Kitchen #31: three new kitchen levels with the stove and fridge mechanics (levels 19-21, No 18-20, x 4000 / 4200 / 4400).

using KafaNereye;
using UnityEngine;
using UnityEngine.Rendering;

public static partial class RevizeSahneKurucu
{
    static Material mBuz, mBuhar, mOcak, mOcakUst, mGozu, mAlev, mTencere, mDolap, mDolapIc;

    static void MutfakMateryalleri()
    {
        BanyoMateryalleri(); // su ve krom — water and chrome
        if (mBuz != null) return;
        mBuz = Mat("2D_Buz", new Color32(206, 240, 255, 255), true);
        mBuhar = SaydamMat("2D_Buhar", new Color32(255, 255, 255, 255), 0.55f);
        mOcak = Mat("3D_Ocak", new Color32(58, 60, 68, 255), false, 0.6f);
        mOcakUst = Mat("3D_OcakUst", new Color32(30, 31, 36, 255), false, 0.8f);
        mGozu = Mat("3D_OcakGozu", new Color32(20, 20, 24, 255), false, 0.3f);
        mAlev = Mat("3D_Alev", new Color32(255, 138, 40, 255), true);
        mTencere = Mat("3D_Tencere", new Color32(214, 64, 54, 255), false, 0.55f);
        mDolap = Mat("3D_Buzdolabi", new Color32(240, 244, 248, 255), false, 0.5f);
        mDolapIc = Mat("3D_BuzdolabiIc", new Color32(190, 226, 246, 255), true);
    }

    static MutfakAlani MutfakKur(Bolum b)
    {
        MutfakMateryalleri();
        var a = b.gameObject.AddComponent<MutfakAlani>();
        a.Bolum = b;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow
        return a;
    }

    /// <summary>Sayfada buhar sütunu: ocak yanınca KAFA'yı yukarı taşır — Steam column on the page</summary>
    static MutfakAlani.Buhar BuharSutunu(Transform t, float x, float yMin, float yMax, float gen = 2.6f)
    {
        var kok = new GameObject("Buhar");
        kok.layer = d2;
        kok.transform.SetParent(t, false);
        kok.transform.position = new Vector3(x, yMin, 0f);
        for (int i = 0; i < 8; i++)
        {
            var q = Primitif(PrimitiveType.Quad, kok.transform, "Bulut" + i, new Vector3(0f, i, -0.6f - i * 0.01f), Vector3.one, mBuhar, d2);
            q.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        }
        kok.SetActive(false);
        // Buharın çıktığı ızgara (her zaman görünür) — Vent the steam rises from (always visible)
        Kutu2D(t, "Buhar_Izgara", x, yMin - 0.1f, gen, 0.2f, mOcakUst);
        return new MutfakAlani.Buhar { X = x, Gen = gen, YMin = yMin, YMax = yMax, Gorsel = kok.transform };
    }

    /// <summary>Sayfada su birikintisi: buzdolabı açıkken donar (üstünde yürünür), erirse KAFA'nın mürekkebi akar — Puddle on the page</summary>
    static MutfakAlani.Birikinti SuBirikintisi(Transform t, string ad, float xMin, float xMax, float yuzey)
    {
        float cx = (xMin + xMax) / 2f, w = xMax - xMin, taban = yuzey - 3f;
        Kutu2D(t, ad + "_Taban", cx, taban - 0.25f, w, 0.5f, mKagitZemin);
        var su = new GameObject(ad + "_Su");
        su.layer = d2;
        su.transform.SetParent(t, false);
        var q = Primitif(PrimitiveType.Quad, su.transform, "Govde", new Vector3(cx, (yuzey + taban) / 2f, -0.7f), new Vector3(w, yuzey - taban, 1f), mSu, d2);
        q.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        Primitif(PrimitiveType.Cube, su.transform, "Yuzey", new Vector3(cx, yuzey, -0.72f), new Vector3(w, 0.08f, 0.05f), mSuYuzey, d2);
        var buz = Kutu2D(t, ad + "_Buz", cx, yuzey - 0.25f, w, 0.5f, mBuz);
        buz.SetActive(false);
        return new MutfakAlani.Birikinti { XMin = xMin, XMax = xMax, Y = yuzey, Su = su, Buz = buz };
    }

    /// <summary>Odada ocak: tıklanınca yanar; alevler ve dönen düğme — Stove in the room</summary>
    static void Ocak3D(Bolum b, MutfakAlani a, Vector3 konum)
    {
        var t = b.transform;
        var kok = new GameObject("Ocak");
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = konum;
        var c = kok.AddComponent<BoxCollider>();
        c.center = new Vector3(0f, 1.1f, -0.5f);
        c.size = new Vector3(3.4f, 2.2f, 3.2f);
        var al = kok.AddComponent<MutfakAleti>();
        al.Alan = a; al.Cesit = MutfakAleti.Tur.Ocak;

        Kutu3D(kok.transform, "Govde", konum + new Vector3(0f, 0.6f, 0f), new Vector3(3f, 1.2f, 2.2f), mOcak);
        Kutu3D(kok.transform, "Ust", konum + new Vector3(0f, 1.23f, 0f), new Vector3(3f, 0.06f, 2.2f), mOcakUst);
        var alevler = new System.Collections.Generic.List<GameObject>();
        foreach (var (x, z) in new[] { (-0.75f, -0.5f), (0.75f, -0.5f), (-0.75f, 0.5f), (0.75f, 0.5f) })
        {
            Primitif(PrimitiveType.Cylinder, kok.transform, "Goz", new Vector3(x, 1.28f, z), new Vector3(0.7f, 0.03f, 0.7f), mGozu, d3);
            var f = Primitif(PrimitiveType.Cylinder, kok.transform, "Alev", new Vector3(x, 1.34f, z), new Vector3(0.62f, 0.3f, 0.62f), mAlev, d3);
            f.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            f.SetActive(false);
            alevler.Add(f);
        }
        a.Alevler = alevler.ToArray();
        // Tencere — Pot
        Primitif(PrimitiveType.Cylinder, kok.transform, "Tencere", new Vector3(0.75f, 1.62f, 0.5f), new Vector3(0.9f, 0.3f, 0.9f), mTencere, d3);
        Primitif(PrimitiveType.Cylinder, kok.transform, "TencereKapak", new Vector3(0.75f, 1.93f, 0.5f), new Vector3(0.95f, 0.03f, 0.95f), mKrom, d3);
        // Düğme (önde, döner) — Knob at the front, turns
        var dugme = new GameObject("Dugme").transform;
        dugme.SetParent(kok.transform, false);
        dugme.localPosition = new Vector3(0f, 0.9f, -1.15f);
        var d = Primitif(PrimitiveType.Cylinder, dugme, "Topuz", Vector3.zero, new Vector3(0.38f, 0.08f, 0.38f), mKrom, d3);
        d.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Primitif(PrimitiveType.Cube, dugme, "Ok", new Vector3(0f, 0.12f, -0.09f), new Vector3(0.06f, 0.16f, 0.04f), mMuslukKirmizi, d3);
        a.OcakDugme = dugme;
        Tabela(t, "OCAK\nsol tık: yak / söndür", konum + new Vector3(0f, 2.9f, 1.2f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
    }

    /// <summary>Odada buzdolabı: tıklanınca açılır, birkaç saniye sonra kendiliğinden kapanır — Fridge in the room</summary>
    static void Buzdolabi3D(Bolum b, MutfakAlani a, Vector3 konum)
    {
        var t = b.transform;
        var kok = new GameObject("Buzdolabi");
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = konum;
        var c = kok.AddComponent<BoxCollider>();
        c.center = new Vector3(0f, 2f, -0.4f);
        c.size = new Vector3(2.6f, 4f, 2.8f);
        var al = kok.AddComponent<MutfakAleti>();
        al.Alan = a; al.Cesit = MutfakAleti.Tur.Dolap;

        Kutu3D(kok.transform, "Govde", konum + new Vector3(0f, 2f, 0f), new Vector3(2.2f, 4f, 2f), mDolap);
        var ic = Primitif(PrimitiveType.Cube, kok.transform, "Ic", new Vector3(0f, 2f, -1.005f), new Vector3(1.9f, 3.7f, 0.02f), mDolapIc, d3);
        ic.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        for (int i = 1; i <= 3; i++)
            Primitif(PrimitiveType.Cube, kok.transform, "Raf" + i, new Vector3(0f, i * 0.95f, -1.02f), new Vector3(1.9f, 0.05f, 0.04f), mKrom, d3);
        // Kapı sol kenardaki menteşeden döner — Door swings on the left hinge
        var mentese = new GameObject("Mentese").transform;
        mentese.SetParent(kok.transform, false);
        mentese.localPosition = new Vector3(-1.1f, 0f, -1.0f);
        Primitif(PrimitiveType.Cube, mentese, "Kapi", new Vector3(1.1f, 2f, -0.09f), new Vector3(2.2f, 4f, 0.16f), mDolap, d3);
        Primitif(PrimitiveType.Cube, mentese, "Kulp", new Vector3(1.95f, 2.3f, -0.22f), new Vector3(0.1f, 1.1f, 0.1f), mKrom, d3);
        a.DolapKapi = mentese;
        var isik = new GameObject("DolapIsik");
        isik.transform.SetParent(kok.transform, false);
        isik.transform.localPosition = new Vector3(0f, 2.4f, -1.6f);
        var l = isik.AddComponent<Light>();
        l.type = LightType.Point; l.color = new Color32(190, 230, 255, 255); l.range = 6f; l.intensity = 2.5f; l.shadows = LightShadows.None;
        l.enabled = false;
        a.DolapIsik = l;
        Tabela(t, "BUZDOLABI\nsol tık: aç (7 sn açık kalır)", konum + new Vector3(0f, 4.6f, 0f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
    }

    // 19. bölüm: Buhar (No 18, x 4000) — Level 19: Steam
    static void BolumMutfak1()
    {
        var b = YeniBolum(18, "Buhar",
            "BEDEN ocağı yaksın: sayfadaki ızgaralardan buhar yükselir ve KAFA'yı yukarı taşır. Buharın tepesinde süzülürken kayalığa atla.",
            new Vector3(3998f, 1.2f, 0f), true, new Vector3(3999f, 1.1f, 47f));
        var t = b.transform;
        var a = MutfakKur(b);

        Kutu2D(t, "Zemin_Bas", 4003f, -2f, 14f, 4f, mKagitZemin);          // 3996 .. 4010, üstü 0
        Kutu2D(t, "Cukur_1", 4011.5f, -2.5f, 3f, 3f, mKagitZemin);          // 4010 .. 4013, üstü -1
        Kutu2D(t, "Kayalik", 4019.5f, 2f, 13f, 8f, mKagitZemin);            // 4013 .. 4026, üstü 6
        Kutu2D(t, "Cukur_2", 4027.5f, -2f, 3f, 4f, mKagitZemin);            // 4026 .. 4029, üstü 0
        Kutu2D(t, "Raf", 4036f, 5.5f, 14f, 11f, mKagitZemin);               // 4029 .. 4043, üstü 11
        Cikis(b, 4039f, 11f, out GameObject _);
        KalemYasakAlan(t, 4000f, 4044f, -4f, 18f);
        a.Buharlar = new[] { BuharSutunu(t, 4011.5f, -1f, 8f), BuharSutunu(t, 4027.5f, 0f, 13f) };
        Tabela(t, "Mutfak kâğıdı yağlı: kalem tutmaz.\nBEDEN ocağı yaksın, buhar seni taşır", new Vector3(4004f, 5f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Buharın tepesinde süzül,\nsonra yana atla", new Vector3(4020f, 9f, -0.4f), Quaternion.identity, 0.04f, new Color32(181, 70, 52, 255), d2);

        Oda3D(t, new Vector3(4018f, 0f, 50f), new Vector2(44f, 20f));
        Ocak3D(b, a, new Vector3(4014f, 0f, 58f));
        Cikis3D(b, new Vector3(4036f, 0f, 44f));
        b.Kutular = new KutuNet[0];
        BuharMutfakOdasi(b, a); // RevizeSahneKurucu.MutfakTelasi.cs: pazar kahvaltısı, yazı kara tahtada — Sunday breakfast, the sign is on the chalkboard
    }

    // 20. bölüm: Buz (No 19, x 4200) — Level 20: Ice
    static void BolumMutfak2()
    {
        var b = YeniBolum(19, "Buz",
            "Sayfada iki su birikintisi var. BEDEN buzdolabını açınca su donar ve KAFA üstünden yürür. Buzdolabı 7 saniye sonra kendiliğinden kapanır; buz da az sonra erir, acele edin!",
            new Vector3(4198f, 1.2f, 0f), true, new Vector3(4199f, 1.1f, 47f));
        var t = b.transform;
        var a = MutfakKur(b);

        Kutu2D(t, "Zemin_Bas", 4202f, -2f, 12f, 4f, mKagitZemin);          // 4196 .. 4208, üstü 0
        Kutu2D(t, "Adacik", 4222f, -2f, 4f, 4f, mKagitZemin);              // 4220 .. 4224, üstü 0
        Kutu2D(t, "Zemin_Son", 4244f, -2f, 12f, 4f, mKagitZemin);          // 4238 .. 4250, üstü 0
        a.Birikintiler = new[] { SuBirikintisi(t, "Birikinti_1", 4208f, 4220f, 0f), SuBirikintisi(t, "Birikinti_2", 4224f, 4238f, 0f) };
        Cikis(b, 4246f, 0f, out GameObject _);
        KalemYasakAlan(t, 4200f, 4252f, -4f, 16f);
        Tabela(t, "Suya basma!\nBEDEN buzdolabını açınca su donar", new Vector3(4214f, 3.4f, -0.4f), Quaternion.identity, 0.045f, new Color32(52, 120, 200, 255), d2);
        Tabela(t, "Adacıkta bekleyebilirsin", new Vector3(4222f, 2f, -0.4f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d2);

        Oda3D(t, new Vector3(4218f, 0f, 50f), new Vector2(44f, 20f));
        Buzdolabi3D(b, a, new Vector3(4228f, 0f, 58.4f));
        Cikis3D(b, new Vector3(4236f, 0f, 44f));
        b.Kutular = new KutuNet[0];
        BuzMutfakOdasi(b, a); // RevizeSahneKurucu.MutfakTelasi.cs: dondurma günü, yazı kara tahtada — ice cream day, the sign is on the chalkboard
    }

    // 21. bölüm: Mutfak Telaşı (No 20, x 4400) — Level 21: Kitchen Rush
    static void BolumMutfak3()
    {
        var b = YeniBolum(20, "Mutfak Telaşı",
            "Önce buz, sonra buhar. Buzdolabı odanın bir ucunda, ocak öbür ucunda. BEDEN suyu dondursun, KAFA geçince ocağa koşsun; KAFA buharın önünde beklesin.",
            new Vector3(4398f, 1.2f, 0f), true, new Vector3(4399f, 1.1f, 47f));
        var t = b.transform;
        var a = MutfakKur(b);

        Kutu2D(t, "Zemin_Bas", 4402f, -2f, 12f, 4f, mKagitZemin);          // 4396 .. 4408, üstü 0
        Kutu2D(t, "Zemin_Orta", 4423f, -2f, 6f, 4f, mKagitZemin);          // 4420 .. 4426, üstü 0
        Kutu2D(t, "Cukur", 4427.5f, -2.5f, 3f, 3f, mKagitZemin);           // 4426 .. 4429, üstü -1
        Kutu2D(t, "Raf", 4436.5f, 5.5f, 15f, 11f, mKagitZemin);            // 4429 .. 4444, üstü 11
        a.Birikintiler = new[] { SuBirikintisi(t, "Birikinti", 4408f, 4420f, 0f) };
        a.Buharlar = new[] { BuharSutunu(t, 4427.5f, -1f, 13f) };
        Cikis(b, 4440f, 11f, out GameObject _);
        KalemYasakAlan(t, 4400f, 4446f, -4f, 18f);
        Tabela(t, "Önce buz…", new Vector3(4414f, 3f, -0.4f), Quaternion.identity, 0.045f, new Color32(52, 120, 200, 255), d2);
        Tabela(t, "…sonra buhar", new Vector3(4427.5f, 15f, -0.4f), Quaternion.identity, 0.045f, new Color32(181, 70, 52, 255), d2);

        Oda3D(t, new Vector3(4418f, 0f, 50f), new Vector2(44f, 20f));
        Buzdolabi3D(b, a, new Vector3(4404f, 0f, 58.4f));
        Ocak3D(b, a, new Vector3(4432f, 0f, 58f));
        Cikis3D(b, new Vector3(4436f, 0f, 44f));
        b.Kutular = new KutuNet[0];
        MutfakTelasiOdasi(b, a); // RevizeSahneKurucu.MutfakTelasi.cs: retro mutfak, yazı kara tahtada — retro kitchen, the sign is on the chalkboard
    }

    // Yeni mutfak köşesinin süsleri (x 3980 .. 4462) — Decor of the new kitchen corner
    static void MutfakYeni(Transform kok)
    {
        Ortu(kok, "Mutfak_2", 3980f, 4462f, DunyaMat("Tezgah", new Color32(222, 232, 238, 255), 0.5f));
        var beyaz = DunyaMat("Porselen", new Color32(248, 248, 244, 255), 0.7f);
        var mavi = DunyaMat("TabakKenar", new Color32(70, 120, 200, 255), 0.6f);
        var elma = DunyaMat("Elma", new Color32(214, 44, 44, 255), 0.6f);
        var sap = DunyaMat("Sap", new Color32(96, 64, 40, 255));
        var cam = DunyaMat("Bardak", new Color32(190, 222, 236, 255), 0.85f);
        var tahta = DunyaMat("KesmeTahtasi", new Color32(196, 150, 100, 255));

        var e = Esyakok(kok, "Tabaklar", new Vector3(4110f, -1f, 78f));
        for (int i = 0; i < 3; i++)
        {
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 0.3f + i * 0.65f, 0f), new Vector3(16f, 0.3f, 16f), beyaz);
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 0.32f + i * 0.65f, 0f), new Vector3(16.4f, 0.22f, 16.4f), mavi);
        }
        foreach (var (x, z) in new[] { (4160f, 34f), (4330f, 76f) })
        {
            var el = Esyakok(kok, "Elma", new Vector3(x, -1f, z));
            Parca(el, PrimitiveType.Sphere, new Vector3(0f, 3f, 0f), new Vector3(6.4f, 6f, 6.4f), elma);
            Parca(el, PrimitiveType.Cylinder, new Vector3(0f, 6.4f, 0f), new Vector3(0.35f, 0.9f, 0.35f), sap);
        }
        var bd = Esyakok(kok, "Bardak", new Vector3(4290f, -1f, 34f));
        Parca(bd, PrimitiveType.Cylinder, new Vector3(0f, 4.5f, 0f), new Vector3(5f, 4.5f, 5f), cam);
        var kt = Esyakok(kok, "KesmeTahtasi", new Vector3(4455f, -1f, 82f), -10f);
        Parca(kt, PrimitiveType.Cube, new Vector3(0f, 0.4f, 0f), new Vector3(20f, 0.8f, 12f), tahta);
    }
}
