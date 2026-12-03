// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.MutfakTelasi.cs
// Mekanik: Mutfak dünyası: 21. bölüm (Mutfak Telaşı). Fikir "pasta yetişmeli!": retro bir mutfakta
//          zamana karşı ortak iş.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Mutfak dünyası: 21. bölüm (Mutfak Telaşı). Fikir "pasta yetişmeli!": retro bir mutfak; bir uçta mıknatıslı, çocuk resimli nane rengi
// buzdolabı (içi dolu, kapısı açılınca ışığı yanar), öbür uçta dört gözlü emaye ocak ve tencere. Arada tezgâhlar (mikser, dökülmüş un, yumurtalar),
// lavabo ve ekose perdeli pencere, kara tahtada tarif, kavanoz rafı, kepçe askısı; masada kreması yarım kalmış pasta.
// Sayfada bloklar katlı pasta, üstleri damlayan krema; buhar ızgaraları döküm ocak gözü, buz da çatlaklı buz kalıbı.
// Kitchen world: level 21 (Kitchen Rush). The idea is "the cake must be ready!": a retro kitchen; at one end a mint fridge with magnets and a kid's
// drawing (full inside, its light comes on when the door opens), at the other an enamel stove with four burners and a pot. Between them counters
// (mixer, spilt flour, eggs), a sink and a window with gingham curtains, a recipe on the chalkboard, a jar shelf, a utensil rail; on the table a
// half-frosted cake. On the page the blocks are layer cakes with dripping icing; the steam vents are cast-iron burners, the ice is cracked ice.

using KafaNereye;
using UnityEditor;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    const float MutfakTavanY = 5f;   // Oda yüksekliği — room height
    static Material[] mutfak2DKenarRenkleri;   // Krema renkleri (sırayla) — icing colours (cycled)

    /// <summary>Mutfak modellerinin malzemeleri (Blender adı → Unity) — Kitchen model materials (Blender name → Unity)</summary>
    static void MutfakModelMateryalleri()
    {
        CocukMateryalleri();   // Oyuncak renkleri, krom, cam, mantar, gökyüzü — toy colours, chrome, glass, cork, sky
        if (malzHaritasi.ContainsKey("MutfakKrem")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("MutfakKrem", new Color32(248, 238, 212, 255), 0.55f);
        M("MutfakNane", new Color32(150, 214, 196, 255), 0.5f);
        M("MutfakKirmizi", new Color32(220, 62, 54, 255), 0.45f);
        M("MutfakDokum", new Color32(36, 36, 40, 255), 0.35f);
        M("MutfakAhsap", new Color32(196, 140, 88, 255), 0.25f);
        M("MutfakAhsapKoyu", new Color32(110, 70, 42, 255), 0.2f);
        M("MutfakBakir", new Color32(214, 130, 80, 255), 0.75f);
        M("MutfakKek", new Color32(236, 194, 124, 255), 0.05f);
        M("MutfakKrema", new Color32(250, 180, 200, 255), 0.35f);
        M("MutfakKremaBeyaz", new Color32(252, 248, 238, 255), 0.35f);
        M("MutfakCilek", new Color32(226, 40, 52, 255), 0.5f);
        M("MutfakKaraTahta", new Color32(40, 58, 52, 255), 0.05f);
        M("MutfakTebesir", new Color32(240, 240, 230, 255), 0.02f);
        M("MutfakSari", new Color32(250, 210, 80, 255), 0.4f);
        M("MutfakYesil", new Color32(92, 158, 76, 255), 0.3f);
        malzHaritasi["MutfakAlev"] = Mat("3D_MutfakAlev", new Color32(255, 150, 40, 255), true);          // Işıksız: kendi parlar — unlit
        malzHaritasi["MutfakAlevMavi"] = Mat("3D_MutfakAlevMavi", new Color32(80, 150, 255, 255), true);
        malzHaritasi["MutfakDolapIc"] = Mat("3D_MutfakDolapIc", new Color32(214, 238, 250, 255), true);  // Buzdolabının aydınlık içi — the fridge's lit inside
        // Sayfadaki pasta kapakları sırayla bu kremalarla (ilki modeldeki MutfakKrema) — the page's cake caps cycle through these icings
        mutfak2DKenarRenkleri = new[]
        {
            malzHaritasi["MutfakKrema"],
            malzHaritasi["MutfakKremaBeyaz"],
            Mat("2D_Mutfak2DKrema_Cikolata", new Color32(122, 74, 46, 255), false, 0.4f),
            Mat("2D_Mutfak2DKrema_Nane", new Color32(160, 222, 196, 255), false, 0.35f),
        };
    }

    static Material MutfakDokuMat(string ad, int w, int h, System.Func<int, int, Color> piksel, string matAd, Vector2 tekrar, bool isiksiz = false, float parlak = 0.2f)
    {
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var c = piksel(x, y); c.a = 1f; tex.SetPixel(x, y, c); }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(yol);
            var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat(matAd, Color.white, isiksiz, parlak);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", tekrar); }
        m.mainTexture = doku; m.mainTextureScale = tekrar;
        EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Duvar: altta 1,1 m beyaz metro fayans ve kırmızı pervaz, üstünde krem zemin, nane çizgiler, minik kirazlar; tek tekrar 3 m x 5 m.
    /// Wall: 1.1 m of white subway tiles and a red rail below, cream with mint stripes and tiny cherries above; one repeat 3 m x 5 m.</summary>
    static Material MutfakDuvarDokusu(float tx)
    {
        const int w = 256, h = 427;
        int fayans = Mathf.RoundToInt(h * 1.1f / MutfakTavanY), pervaz = Mathf.RoundToInt(h * 1.2f / MutfakTavanY);
        return MutfakDokuMat("MutfakDuvar", w, h, (x, y) =>
        {
            if (y < fayans)
            {
                int sira = y / 13, u = (x + (sira % 2) * 16) % 32, v = y % 13;   // 37 x 15 cm metro fayans — subway tiles
                if (u == 0 || v == 0) return new Color32(200, 204, 206, 255);
                Color c = new Color32(250, 250, 248, 255);
                if (v > 10 || u < 3) c = Color.Lerp(c, Color.white, 0.6f); else if (u > 29) c *= 0.93f;
                return c;
            }
            if (y < pervaz) return (y - fayans) < 2 || y > pervaz - 3 ? new Color32(150, 40, 36, 255) : new Color32(220, 62, 54, 255);
            if (y > h - 6) return new Color32(250, 246, 236, 255);
            Color z = new Color32(250, 240, 214, 255);
            if (x % 64 < 10) z = Color.Lerp(z, new Color32(160, 218, 200, 255), 0.55f);                      // Nane çizgi — mint stripe
            int gy = (y - pervaz) / 48, gx = ((x + (gy % 2) * 32) / 64) % 4;
            float cx = (gx * 64 + 37 - (gy % 2) * 32 + 256) % 256, cy = pervaz + gy * 48 + 24;
            float dx = Mathf.DeltaAngle(x * 360f / 256f, cx * 360f / 256f) * 256f / 360f, dy = y - cy;
            if ((dx + 3f) * (dx + 3f) + dy * dy < 12f || (dx - 3f) * (dx - 3f) + (dy + 1f) * (dy + 1f) < 12f) return new Color32(214, 40, 48, 255);   // Kiraz çifti — cherry pair
            if (Mathf.Abs(dy - 5f + dx * 0.3f) < 0.8f && dy > 2f && dy < 9f && Mathf.Abs(dx) < 4f) return new Color32(70, 120, 60, 255);           // Sap — stem
            return z;
        }, "3D_MutfakDuvar_" + Mathf.RoundToInt(tx * 10), new Vector2(tx, 1f), false, 0.25f);
    }

    /// <summary>Zemin: 50 cm krem ve nane damalı karo, ince derz — Floor: 50 cm cream and mint checker tiles with thin grout</summary>
    static Material MutfakZeminDokusu(float tx, float ty) => MutfakDokuMat("MutfakZemin", 256, 256, (x, y) =>
    {
        int u = x % 64, v = y % 64;
        if (u < 2 || v < 2) return new Color32(170, 176, 170, 255);
        Color c = ((x / 64) + (y / 64)) % 2 == 0 ? new Color32(246, 238, 216, 255) : new Color32(132, 196, 178, 255);
        if (u < 8 && v > 50) c = Color.Lerp(c, Color.white, 0.35f);   // Parlama — sheen
        return c;
    }, "3D_MutfakZemin_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), new Vector2(tx, ty), false, 0.55f);

    /// <summary>Mutfak kabuğu: 5 m duvar (fayans + duvar kâğıdı), damalı zemin, tavan, süpürgelik, iki emaye sarkıt lamba (ışıklı).
    /// Kitchen shell: 5 m walls (tiles + wallpaper), checker floor, ceiling, skirting, two enamel pendant lamps (lit).</summary>
    static void MutfakKabuk(Transform t, float cx, float genislik = 44f)
    {
        MutfakModelMateryalleri();
        float yari = genislik / 2f;
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            var tr = r.transform; var s = tr.localScale;
            if (r.name == "Zemin3D") r.sharedMaterial = MutfakZeminDokusu(s.x / 2f, s.z / 2f);
            else if (r.name.StartsWith("Duvar_"))
            {
                Vector3 p = tr.position; p.y = MutfakTavanY / 2f; tr.position = p;
                s.y = MutfakTavanY; tr.localScale = s;
                r.sharedMaterial = MutfakDuvarDokusu(Mathf.Max(s.x, s.z) / 3f);
            }
        }
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, MutfakTavanY + 0.15f, 50f), new Vector3(genislik + 2f, 0.3f, 22f), Mat("3D_MutfakTavan", new Color32(250, 248, 240, 255), false, 0.1f));
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        var supurge = Mat("3D_MutfakSupurgelik", new Color32(150, 40, 36, 255), false, 0.3f);
        foreach (var (merkez, boyut) in new[] {
            (new Vector3(cx, 0.08f, 59.95f), new Vector3(genislik, 0.16f, 0.1f)), (new Vector3(cx, 0.08f, 40.05f), new Vector3(genislik, 0.16f, 0.1f)),
            (new Vector3(cx - yari + 0.05f, 0.08f, 50f), new Vector3(0.1f, 0.16f, 20f)), (new Vector3(cx + yari - 0.05f, 0.08f, 50f), new Vector3(0.1f, 0.16f, 20f)) })
        {
            var sp = Kutu3D(t, "Supurgelik", merkez, boyut, supurge);
            Object.DestroyImmediate(sp.GetComponent<Collider>());
        }
        foreach (float dx in new[] { -11f, 11f })
        {
            var a = DuvarKok(t, "Lamba", new Vector3(cx + dx, MutfakTavanY, 50f), 0f);
            Model("Mutfak_Lamba", a, Vector3.zero, new Vector3(0f, 1.4f, 0f), d3);
            var lg = new GameObject("Isik").AddComponent<Light>();
            lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(0f, -1.6f, 0f);
            lg.type = LightType.Point; lg.color = new Color32(255, 236, 205, 255);
            lg.range = 22f; lg.intensity = 4f; lg.shadows = LightShadows.None;
        }
        // Sol uç duvarda pencere (kat kat model, duvardan derin) — a window on the left end wall (layered model, deep off the wall)
        Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(cx - yari + 0.005f, 1.0f, 50f), 90f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
    }

    /// <summary>Ocağın kutu görüntüsünü emaye ocağa çevirir; alevler, düğme ve tıklama aynı — Turns the box stove into an enamel stove; flames, knob and click stay</summary>
    static void OcakGiydir(Transform ocak, MutfakAlani a)
    {
        if (ocak == null || Model("Mutfak_Ocak", ocak, Vector3.zero, new Vector3(0f, 1.95f, 0f), d3) == null) return;
        foreach (var ad in new[] { "Govde", "Ust", "Goz", "Tencere", "TencereKapak" })
            for (var c = ocak.Find(ad); c != null; c = ocak.Find(ad)) Object.DestroyImmediate(c.gameObject);
        if (a != null)
        {
            foreach (var alev in a.Alevler)
            {
                if (alev == null) continue;
                var mr = alev.GetComponent<MeshRenderer>(); if (mr != null) Object.DestroyImmediate(mr);
                // Alevin tabanı ızgara halkasında; MutfakAlani kökün y ölçeğini oynatır, model de titrer — the flame sits on the grate ring; MutfakAlani wobbles the root's y scale
                var f = Model("Mutfak_Alev", alev.transform, new Vector3(0f, -0.1f, 0f), new Vector3(0.5f, 0.36f, 0.5f), d3, false);
                if (f != null) Golgesiz(f);
            }
            if (a.OcakDugme != null)
            {
                foreach (var ad in new[] { "Topuz", "Ok" }) { var c = a.OcakDugme.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
                a.OcakDugme.localPosition = new Vector3(0f, 0.9f, -1.11f);   // Gövdenin ön yüzüne otursun — sits on the body's front face
                Model("Mutfak_OcakDugme", a.OcakDugme, Vector3.zero, new Vector3(0f, 0.34f, 0f), d3);
            }
        }
    }

    /// <summary>Buzdolabını retro buzdolabına çevirir; kapı menteşede döner, ışık aynı — Turns the box fridge into a retro fridge; the door still swings, same light</summary>
    static void BuzdolabiGiydir(Transform dolap, MutfakAlani a)
    {
        if (dolap == null || Model("Mutfak_Buzdolabi", dolap, Vector3.zero, new Vector3(0f, 4.082f, 0f), d3) == null) return;
        foreach (var ad in new[] { "Govde", "Ic", "Raf1", "Raf2", "Raf3" }) { var c = dolap.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
        if (a != null && a.DolapKapi != null)
        {
            foreach (var ad in new[] { "Kapi", "Kulp" }) { var c = a.DolapKapi.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
            Model("Mutfak_BuzdolabiKapi", a.DolapKapi, Vector3.zero, new Vector3(0f, 3.94f, 0f), d3);
        }
        // İç ışık: lamba ışığında kaybolmasın, açılınca belli olsun — the inside light: strong enough to notice under the room lamps
        if (a != null && a.DolapIsik != null)
        {
            a.DolapIsik.transform.localPosition = new Vector3(0f, 2.4f, -1.3f);
            a.DolapIsik.intensity = 5f; a.DolapIsik.range = 8f; a.DolapIsik.color = new Color32(180, 225, 255, 255);
        }
    }

    /// <summary>21. bölüm (Mutfak Telaşı) mutfağı; BolumMutfak3() en sonda çağırır — Level 21 (Kitchen Rush) kitchen; called at the end of BolumMutfak3()</summary>
    static void MutfakTelasiOdasi(Bolum b, MutfakAlani a)
    {
        var t = b.transform;
        const float cx = 4418f;
        MutfakKabuk(t, cx, 44f);
        OcakGiydir(t.Find("Ocak"), a);
        BuzdolabiGiydir(t.Find("Buzdolabi"), a);

        // Arka duvar: tezgâh, lavabo (üstünde pencere), kara tahta, tezgâhlar, raf ve kepçe askısı; koşu yolu (z 50..57) boş
        // Back wall: counter, sink (window above), chalkboard, counters, shelf and utensil rail; the running lane (z 50..57) stays clear
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4407.6f, 0f, 59.45f), 1.586f, 180f);
        Oyuncak(t, "Mutfak_Lavabo", new Vector3(4410.7f, 0f, 59.45f), 1.36f, 180f);
        Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(4410.7f, 1.35f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(4413.4f, 0f, 59.5f), 0.907f, 180f);
        Model("Mutfak_KaraTahta", DuvarKok(t, "KaraTahta", new Vector3(4418f, 2.6f, 59.99f), 180f), Vector3.zero, new Vector3(0f, 1.64f, 0f), d3);
        Tabela(t, "Buzdolabı bu uçta, ocak öbür uçta:\nkoşmanız gerek!", new Vector3(4418f, 2.65f, 59.7f), Quaternion.identity, 0.042f, new Color32(240, 240, 230, 255), d3);
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4424f, 0f, 59.45f), 1.586f, 180f);
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4427.1f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_Raf", DuvarKok(t, "Raf", new Vector3(4424f, 2.3f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.795f, 0f), d3);
        Model("Mutfak_KepceAskisi", DuvarKok(t, "KepceAskisi", new Vector3(4427.1f, 2.65f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        // Ön tarafta yemek masası: kreması yarım pasta — the dining table at the front: a half-frosted cake
        Oyuncak(t, "Mutfak_Masa", new Vector3(4415f, 0f, 45.4f), 1.39f, 20f);
    }

    /// <summary>7. bölüm (Adacıklar) mutfağı: "manav günü" — kutular elma ve portakal kasası, arka duvardaki pencerelerden giren güneş
    /// ışık şeridini açıklar; yan duvarlarda tezgâh, lavabo, manav standı ve raf. AdaciklarBolumu (Bolum7) en sonda çağırır.
    /// Level 7 (Islets) kitchen: "market day" — the boxes are apple and orange crates, sunlight through the back windows explains the light strip;
    /// counters, a sink, a produce stand and a shelf on the side walls. Called at the end of Bolum7().</summary>
    static void AdacikMutfakOdasi(Bolum b)
    {
        var t = b.transform;
        const float cx = 1219f;
        MutfakKabuk(t, cx, 46f);
        if (!malzHaritasi.ContainsKey("MutfakSepet"))
        {
            malzHaritasi["MutfakSepet"] = Mat("3D_MutfakSepet", new Color32(190, 140, 82, 255), false, 0.05f);
            malzHaritasi["MutfakPatlican"] = Mat("3D_MutfakPatlican", new Color32(86, 34, 96, 255), false, 0.7f);
            malzHaritasi["MutfakLimon"] = Mat("3D_MutfakLimon", new Color32(250, 222, 70, 255), false, 0.5f);
        }
        // Kutular → meyve kasaları (çarpıştırıcı, fizik ve gölge aynı) — the boxes become fruit crates (same collider, physics and shadow)
        string[] kasalar = { "Mutfak_ElmaKasasi", "Mutfak_PortakalKasasi" };
        for (int i = 0; i < b.Kutular.Length && i < kasalar.Length; i++)
        {
            var k = b.Kutular[i] != null ? b.Kutular[i].transform : null;
            if (k == null || Model(kasalar[i], k, Vector3.zero, new Vector3(0f, 1.06f * 0.96f, 0f), d3) == null) continue;
            foreach (var ad in new[] { "Kutu", "Gorsel" }) { var c = k.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
        }
        // Arka duvar: ışık şeridinin üstünde iki büyük pencere (güneş oradan girer), ortada kara tahta; şerit (z 56..60) boş kalır
        // Back wall: two large windows above the light strip (the sun comes in there), the chalkboard in the middle; the strip (z 56..60) stays clear
        foreach (float x in new[] { 1207f, 1232f })
            Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(x, 1.35f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
        Model("Mutfak_KaraTahta", DuvarKok(t, "KaraTahta", new Vector3(1220f, 2.6f, 59.99f), 180f), Vector3.zero, new Vector3(0f, 1.64f, 0f), d3);
        Tabela(t, "Kutuları KAFA'nın boşluğunun\nortasına diz", new Vector3(1220f, 2.65f, 59.7f), Quaternion.identity, 0.045f, new Color32(240, 240, 230, 255), d3);
        // Sol duvar: tezgâh + kepçe askısı, lavabo — left wall: counter + utensil rail, sink
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(1196.55f, 0f, 43.5f), 1.586f, 90f);
        Model("Mutfak_KepceAskisi", DuvarKok(t, "KepceAskisi", new Vector3(1196.02f, 2.65f, 43.5f), 90f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        Oyuncak(t, "Mutfak_Lavabo", new Vector3(1196.55f, 0f, 46.6f), 1.36f, 90f);
        // Sağ duvar: manav standı, kavanoz rafı, çöp kutusu — right wall: produce stand, jar shelf, bin
        Oyuncak(t, "Mutfak_SebzeStandi", new Vector3(1241.45f, 0f, 50.5f), 1.6f, -90f);
        Model("Mutfak_Raf", DuvarKok(t, "Raf", new Vector3(1241.98f, 2.4f, 47f), -90f), Vector3.zero, new Vector3(0f, 0.795f, 0f), d3);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(1241.5f, 0f, 53.6f), 0.907f, -90f);
        // Önde pasta masası — the cake table at the front
        Oyuncak(t, "Mutfak_Masa", new Vector3(1222f, 0f, 43.6f), 1.39f, 10f);
    }

    /// <summary>19. bölüm (Buhar) mutfağı: "pazar kahvaltısı" — pirinç semaver ve çay bardakları, simitli, peynirli, zeytinli kahvaltı sofrası.
    /// Kabuk, ocak, tezgâhlar ve kara tahta 21. bölümle ortak. BolumMutfak1() en sonda çağırır.
    /// Level 19 (Steam) kitchen: "Sunday breakfast" — a brass samovar with tea glasses, a breakfast table with simit, cheese and olives.
    /// The shell, stove, counters and chalkboard are shared with level 21. Called at the end of BolumMutfak1().</summary>
    static void BuharMutfakOdasi(Bolum b, MutfakAlani a)
    {
        var t = b.transform;
        const float cx = 4018f;
        MutfakKabuk(t, cx, 44f);
        MutfakModelMateryalleri();
        if (!malzHaritasi.ContainsKey("MutfakCay"))
        {
            malzHaritasi["MutfakCay"] = Mat("3D_MutfakCay", new Color32(170, 52, 20, 255), false, 0.7f);
            malzHaritasi["MutfakSimit"] = Mat("3D_MutfakSimit", new Color32(200, 124, 60, 255), false, 0.2f);
            malzHaritasi["MutfakSusam"] = Mat("3D_MutfakSusam", new Color32(246, 230, 180, 255), false, 0.1f);
            malzHaritasi["MutfakZeytin"] = Mat("3D_MutfakZeytin", new Color32(36, 34, 30, 255), false, 0.7f);
            malzHaritasi["MutfakPeynir"] = Mat("3D_MutfakPeynir", new Color32(250, 248, 232, 255), false, 0.2f);
        }
        OcakGiydir(t.Find("Ocak"), a);

        // Arka duvar: tezgâh + kepçe askısı, lavabo + pencere, ocak, tezgâh + raf, kara tahta, semaver, çöp kutusu — back wall
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4007.6f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_KepceAskisi", DuvarKok(t, "KepceAskisi", new Vector3(4007.6f, 2.65f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        Oyuncak(t, "Mutfak_Lavabo", new Vector3(4010.7f, 0f, 59.45f), 1.36f, 180f);
        Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(4010.7f, 1.35f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4019f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_Raf", DuvarKok(t, "Raf", new Vector3(4019f, 2.3f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.795f, 0f), d3);
        Model("Mutfak_KaraTahta", DuvarKok(t, "KaraTahta", new Vector3(4026f, 2.6f, 59.99f), 180f), Vector3.zero, new Vector3(0f, 1.64f, 0f), d3);
        Tabela(t, "Ocak yanınca KAFA'nın sayfasında buhar çıkar.\nKAFA tepeye varınca söndürebilirsin", new Vector3(4026f, 2.65f, 59.7f), Quaternion.identity, 0.033f, new Color32(240, 240, 230, 255), d3);
        Oyuncak(t, "Mutfak_Semaver", new Vector3(4031.6f, 0f, 59.2f), 1.856f, 180f);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(4033.6f, 0f, 59.5f), 0.907f, 180f);
        // Önde kahvaltı sofrası — the breakfast table at the front
        Oyuncak(t, "Mutfak_KahvaltiMasasi", new Vector3(4020f, 0f, 45.6f), 1.05f, 0f);
    }

    /// <summary>20. bölüm (Buz) mutfağı: "dondurma günü" — tenteli dondurma arabası, mermer masada kupa dondurmalar ve buz kovası.
    /// Kabuk, buzdolabı, tezgâhlar ve kara tahta 21. bölümle ortak. BolumMutfak2() en sonda çağırır.
    /// Level 20 (Ice) kitchen: "ice cream day" — an ice cream cart with an umbrella, sundaes and an ice bucket on a marble table.
    /// The shell, fridge, counters and chalkboard are shared with level 21. Called at the end of BolumMutfak2().</summary>
    static void BuzMutfakOdasi(Bolum b, MutfakAlani a)
    {
        var t = b.transform;
        const float cx = 4218f;
        MutfakKabuk(t, cx, 44f);
        MutfakModelMateryalleri();
        if (!malzHaritasi.ContainsKey("MutfakCikolata"))
        {
            malzHaritasi["MutfakCikolata"] = Mat("3D_MutfakCikolata", new Color32(122, 74, 46, 255), false, 0.35f);
            malzHaritasi["MutfakVanilya"] = Mat("3D_MutfakVanilya", new Color32(252, 240, 206, 255), false, 0.3f);
            malzHaritasi["MutfakFistik"] = Mat("3D_MutfakFistik", new Color32(168, 214, 128, 255), false, 0.3f);
            malzHaritasi["MutfakKulah"] = Mat("3D_MutfakKulah", new Color32(220, 158, 84, 255), false, 0.15f);
        }
        BuzdolabiGiydir(t.Find("Buzdolabi"), a);

        // Arka duvar: tezgâh + kepçe askısı, lavabo + pencere, çöp kutusu, kara tahta, tezgâh + kavanoz rafı — back wall
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4203.5f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_KepceAskisi", DuvarKok(t, "KepceAskisi", new Vector3(4203.5f, 2.65f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        Oyuncak(t, "Mutfak_Lavabo", new Vector3(4206.6f, 0f, 59.45f), 1.36f, 180f);
        Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(4206.6f, 1.35f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(4209.3f, 0f, 59.5f), 0.907f, 180f);
        Model("Mutfak_KaraTahta", DuvarKok(t, "KaraTahta", new Vector3(4214f, 2.6f, 59.99f), 180f), Vector3.zero, new Vector3(0f, 1.64f, 0f), d3);
        Tabela(t, "Buzdolabı açıkken sayfadaki su donar.\nKapanınca buz biraz sonra erir", new Vector3(4214f, 2.65f, 59.7f), Quaternion.identity, 0.038f, new Color32(240, 240, 230, 255), d3);
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(4220f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_Raf", DuvarKok(t, "Raf", new Vector3(4220f, 2.3f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.795f, 0f), d3);
        // Buzdolabının sağında tenteli dondurma arabası (kapı sola, odaya açılır) — the ice cream cart right of the fridge (the door swings left, into the room)
        Oyuncak(t, "Mutfak_DondurmaArabasi", new Vector3(4233.4f, 0f, 57.4f), 2.78f, 200f);
        // Önde mermer masa: kupa dondurmalar, buzlu çubuklar, buz kovası — the marble table at the front
        Oyuncak(t, "Mutfak_DondurmaMasa", new Vector3(4214f, 0f, 45.5f), 1.335f, 15f);
    }

    /// <summary>Bölmeli mutfak bölümleri (5, 6): Bolme_A/B nane fayans + ahşap kapak, Kapi3D lombozlu kiler kapısı (KapiInen aynı)
    /// Partitioned kitchen levels (5, 6): Bolme_A/B mint tiles + wooden cap, Kapi3D becomes the porthole pantry door (KapiInen unchanged)</summary>
    static void MutfakBolmeGiydir(Transform t)
    {
        // Bölme: nane metro fayans, üstte ahşap kapak — the partition: mint subway tiles, a wooden cap on top
        foreach (var ad in new[] { "Bolme_A", "Bolme_B" })
        {
            var bolme = t.Find(ad);
            if (bolme == null) continue;
            var s = bolme.localScale;
            bolme.GetComponent<Renderer>().sharedMaterial = MutfakDokuMat("MutfakBolme", 128, 128, (x, y) =>
            {
                int sira = y / 13, u = (x + (sira % 2) * 16) % 32, v = y % 13;
                if (u == 0 || v == 0) return new Color32(118, 170, 154, 255);
                Color c = new Color32(160, 218, 200, 255);
                if (v > 10 || u < 3) c = Color.Lerp(c, Color.white, 0.4f); else if (u > 29) c *= 0.92f;
                return c;
            }, "3D_MutfakBolme_" + Mathf.RoundToInt(s.z * 10), new Vector2(s.z / 1.2f, s.y / 1.2f), false, 0.5f);
            var kapak = Kutu3D(t, ad + "_Kapak", bolme.position + new Vector3(0f, s.y / 2f + 0.04f, 0f), new Vector3(s.x + 0.12f, 0.08f, s.z + 0.12f), malzHaritasi["MutfakAhsap"]);
            Object.DestroyImmediate(kapak.GetComponent<Collider>());
        }
        // Kapı → lombozlu çift kanat kiler kapısı (KapiInen onu yere gömer) — the door becomes a double pantry door with portholes (KapiInen sinks it)
        var kapi = t.Find("Kapi3D");
        if (kapi != null && Model("Mutfak_KilerKapi", kapi, Vector3.zero, new Vector3(0.6f, 3f, 3f), d3, false) != null)
            kapi.GetComponent<Renderer>().enabled = false;
    }

    /// <summary>5. bölüm (Ters Bağlantı) mutfağı: "kablolar ters bağlanmış" — sigorta panosundan çıkan kırmızı kablo plakaya (KAFA'nın duvarı),
    /// mavi kablo kapıya (BEDEN'in kapısı) gider ve panonun üstünde çaprazlanır. Kutu un kasası, sarı plaka bakkal baskülü. Kutunun kapıya
    /// giden yolu (x 804..812, z 50..57) boş kalır. Bolum5() en sonda çağırır.
    /// Level 5 (Reverse Link) kitchen: "the wires are crossed" — from the fuse box the red cable runs to the plate (KAFA's wall), the blue one
    /// to the door (BEDEN's door), crossing above the box. The box is a flour crate, the yellow plate a platform scale. The box's path to the door
    /// (x 804..812, z 50..57) stays clear. Called at the end of Bolum5().</summary>
    static void TersMutfakOdasi(Bolum b)
    {
        var t = b.transform;
        const float cx = 818f;
        MutfakKabuk(t, cx, 40f);
        if (!malzHaritasi.ContainsKey("MutfakKabloMavi"))
        {
            malzHaritasi["MutfakKabloMavi"] = Mat("3D_MutfakKabloMavi", new Color32(60, 110, 220, 255), false, 0.4f);
            malzHaritasi["MutfakCuval"] = Mat("3D_MutfakCuval", new Color32(220, 194, 148, 255), false, 0.02f);
            malzHaritasi["MutfakUn"] = Mat("3D_MutfakUn", new Color32(250, 248, 240, 255), false, 0.02f);
            malzHaritasi["MutfakPorselen"] = Mat("3D_MutfakPorselen", new Color32(248, 248, 242, 255), false, 0.75f);
        }
        if (!malzHaritasi.ContainsKey("MutfakCikolata"))
            malzHaritasi["MutfakCikolata"] = Mat("3D_MutfakCikolata", new Color32(122, 74, 46, 255), false, 0.35f);
        MutfakBolmeGiydir(t);

        // Kutu → un kasası (çarpıştırıcı, fizik ve plaka aynı) — the box becomes a flour crate (same collider, physics and plate)
        foreach (var kn in b.Kutular)
        {
            var k = kn != null ? kn.transform : null;
            if (k == null || Model("Mutfak_UnKasasi", k, Vector3.zero, new Vector3(0f, 1.124f, 0f), d3) == null) continue;
            foreach (var ad in new[] { "Kutu", "Gorsel" }) { var c = k.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
        }
        // Plaka → sarı kefeli baskül; kefe 6 cm (kutu yine kefeye oturur), kadranlı direk tetiğin arkasında — the plate becomes a platform scale
        var plaka = t.Find("Plaka");
        if (Model("Mutfak_Baskul", DuvarKok(t, "Baskul", new Vector3(826f, 0f, 50f), 0f), Vector3.zero, new Vector3(0f, 1.99f, 0f), d3) != null && plaka != null)
            foreach (var r in plaka.GetComponentsInChildren<Renderer>(true)) r.enabled = false;

        // Arka duvar, bölmenin sağında: sigorta panosu ve iki kablo (duvardan 8 cm, tavanın 1 m altından) — back wall right of the partition: fuse box and two cables
        Model("Mutfak_SigortaPanosu", DuvarKok(t, "SigortaPanosu", new Vector3(818f, 1.75f, 59.99f), 180f), Vector3.zero, new Vector3(0f, 1.83f, 0f), d3);
        void Kablo(string ad, Vector3 a, Vector3 c, Material m)
        {
            var k = Kutu3D(t, ad, (a + c) / 2f, new Vector3(Mathf.Abs(c.x - a.x) + 0.05f, Mathf.Abs(c.y - a.y) + 0.05f, Mathf.Abs(c.z - a.z) + 0.05f), m);
            Object.DestroyImmediate(k.GetComponent<Collider>());
            k.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        // Panonun kendi kabloları y 2.85'te biter: mavi x 817.35 (z 59.87), kırmızı x 818.65 (z 59.93) — the panel's own cables end at y 2.85
        var kirmizi = malzHaritasi["MutfakKirmizi"]; var mavi = malzHaritasi["MutfakKabloMavi"];
        const float ky = 2.85f, zM = 59.87f, zK = 59.93f;
        // Mavi SOLA: bölmenin sağ yüzü boyunca kapının kenarına — blue goes LEFT: along the partition's right face to the door's edge
        Kablo("Kablo_Mavi", new Vector3(817.35f, ky, zM), new Vector3(812.6f, ky, zM), mavi);
        Kablo("Kablo_Mavi", new Vector3(812.6f, ky, zM), new Vector3(812.6f, ky, 58.05f), mavi);
        // Kırmızı SAĞA: yazının sağından yere iner, yerde baskülün direğine gider — red goes RIGHT: down beside the sign, along the floor to the scale's post
        Kablo("Kablo_Kirmizi", new Vector3(818.65f, ky, zK), new Vector3(829.5f, ky, zK), kirmizi);
        Kablo("Kablo_Kirmizi", new Vector3(829.5f, ky, zK), new Vector3(829.5f, 0.035f, zK), kirmizi);
        Kablo("Kablo_Kirmizi", new Vector3(829.5f, 0.035f, zK), new Vector3(829.5f, 0.035f, 51.1f), kirmizi);
        Kablo("Kablo_Kirmizi", new Vector3(829.5f, 0.035f, 51.1f), new Vector3(826.25f, 0.035f, 51.1f), kirmizi);

        // Sol oda, arka duvar (kutu yolundan uzak): tezgâh + kepçe askısı, lavabo + pencere — left room back wall: counter + rail, sink + window
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(801f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_KepceAskisi", DuvarKok(t, "KepceAskisi", new Vector3(801f, 2.65f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        Oyuncak(t, "Mutfak_Lavabo", new Vector3(804.1f, 0f, 59.45f), 1.36f, 180f);
        Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(804.1f, 1.35f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
        // Ön duvar: masa ve çöp kutusu — front wall: table and bin
        Oyuncak(t, "Mutfak_Masa", new Vector3(806f, 0f, 43.4f), 1.39f, 8f);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(799.2f, 0f, 41f), 0.907f, 0f);
        // Sağ oda: pasta vitrini, tezgâh + raf, çöp kutusu — right room: cake display, counter + shelf
        Oyuncak(t, "Mutfak_PastaVitrini", new Vector3(819f, 0f, 40.62f), 1.57f, 0f);
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(832f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_Raf", DuvarKok(t, "Raf", new Vector3(832f, 2.3f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.795f, 0f), d3);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(837.4f, 0f, 58.6f), 0.907f, -90f);
    }

    /// <summary>6. bölüm (Ayna) mutfağı: "pastane mutfağı" — sahne feneri ve bakır çerçeveli döner ayna (mekanik aynı: tıklama çerçevede,
    /// AynaIsigi aynayı çevirir), bölme fayanslı, kapı lombozlu kiler kapısı; önde pasta vitrini. Işık yolu (z 43..45) ve arka duvardaki
    /// leke alanı (x 1004..1028) boş kalır. Bolum6() en sonda çağırır.
    /// Level 6 (Mirror) kitchen: "pastry kitchen" — a stage lantern and a copper-framed swivel mirror (same mechanic: the frame takes the click,
    /// AynaIsigi turns the mirror), a tiled partition, a pantry door with portholes; a cake display at the front. The beam path (z 43..45)
    /// and the spot area on the back wall (x 1004..1028) stay clear. Called at the end of Bolum6().</summary>
    static void AynaMutfakOdasi(Bolum b)
    {
        var t = b.transform;
        const float cx = 1016f;
        MutfakKabuk(t, cx, 40f);
        if (!malzHaritasi.ContainsKey("MutfakAynaCam"))
        {
            malzHaritasi["MutfakAynaCam"] = Mat("3D_MutfakAynaCam", new Color32(220, 230, 242, 255), false, 0.92f);   // Açık, parlak: karanlık yansımasın — light and glossy so it doesn't read black
            malzHaritasi["MutfakLambaIsik"] = Mat("3D_MutfakLambaIsik", new Color32(255, 236, 150, 255), true);        // Fenerin camı kendi parlar — the lantern lens glows (unlit)
        }
        if (!malzHaritasi.ContainsKey("MutfakCikolata"))
        {
            malzHaritasi["MutfakCikolata"] = Mat("3D_MutfakCikolata", new Color32(122, 74, 46, 255), false, 0.35f);
            malzHaritasi["MutfakFistik"] = Mat("3D_MutfakFistik", new Color32(168, 214, 128, 255), false, 0.3f);
        }

        // Fener ve ayna: eski şekillerin çizimi kapanır, çarpıştırıcılar ve tıklama kalır — lantern and mirror: the old shapes stop drawing, colliders and the click stay
        var duzenek = t.Find("AynaDuzenegi");
        if (duzenek != null)
        {
            var fener = duzenek.Find("Fener");
            if (fener != null && Model("Mutfak_Fener", fener, Vector3.zero, new Vector3(0f, 1.902f, 0f), d3) != null)
                foreach (var ad in new[] { "Ayak", "Govde", "Cam" }) { var c = fener.Find(ad); if (c != null) c.GetComponent<Renderer>().enabled = false; }
            var ayak = duzenek.Find("AynaAyagi");
            if (ayak != null && Model("Mutfak_AynaAyagi", DuvarKok(duzenek, "AynaAyagiModel", new Vector3(1015f, 0f, 44f), 0f), Vector3.zero, new Vector3(0f, 0.7f, 0f), d3) != null)
                ayak.GetComponent<Renderer>().enabled = false;
            var ayna = duzenek.Find("Ayna");
            // Model aynayla birlikte döner; yansıtan yüzü +Z (AynaIsigi'nin normali) — the model turns with the mirror; its reflective face is +Z (AynaIsigi's normal)
            if (ayna != null && Model("Mutfak_Ayna", ayna, Vector3.zero, new Vector3(0f, 1.94f, 0f), d3) != null)
                foreach (var ad in new[] { "Cerceve", "Cam" }) { var c = ayna.Find(ad); if (c != null) c.GetComponent<Renderer>().enabled = false; }
        }

        MutfakBolmeGiydir(t);   // Fayanslı bölme, lombozlu kiler kapısı — tiled partition, porthole pantry door

        // Sol duvar (pencerenin sağında): tezgâh + kepçe askısı, lavabo — left wall (right of the window): counter + utensil rail, sink
        Oyuncak(t, "Mutfak_Tezgah", new Vector3(996.55f, 0f, 53.5f), 1.586f, 90f);
        Model("Mutfak_KepceAskisi", DuvarKok(t, "KepceAskisi", new Vector3(996.02f, 2.65f, 53.5f), 90f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        Oyuncak(t, "Mutfak_Lavabo", new Vector3(996.55f, 0f, 56.6f), 1.36f, 90f);
        // Ön duvar: pasta vitrini ve masa (ışık yolunun önünde) — front wall: the cake display and a table (in front of the beam path)
        Oyuncak(t, "Mutfak_PastaVitrini", new Vector3(1008f, 0f, 40.62f), 1.57f, 0f);
        Oyuncak(t, "Mutfak_Masa", new Vector3(1023.5f, 0f, 41.9f), 1.39f, -12f);
        // Bölmenin arkası (çıkış odası): kavanoz rafı, çöp kutusu — behind the partition (exit room): jar shelf, bin
        Model("Mutfak_Raf", DuvarKok(t, "Raf", new Vector3(1035.98f, 2.4f, 52f), -90f), Vector3.zero, new Vector3(0f, 0.795f, 0f), d3);
        Oyuncak(t, "Mutfak_CopKutusu", new Vector3(1035.4f, 0f, 58.6f), 0.907f, -90f);
    }

    /// <summary>2D: buhar ızgarası ve buz (Dunya2DMekanik çağırır) — 2D: steam vent and ice (called by Dunya2DMekanik)</summary>
    static bool Mutfak2DMekanik(Transform tr, Renderer r, Vector3 s)
    {
        if (r == null || r.sharedMaterial == null) return false;
        if (tr.name == "Engel" && r.sharedMaterial == mEngel)
        {
            // Tabak-tencere kulesi, tepede çaydanlık; tava sapları yana taşar (görüntü), çarpışma bloğu aynı — a tower of plates and pots, a kettle on top; pan handles stick out (visual only)
            Giydir(tr, "Mutfak2D_Engel", Vector3.zero, new Vector3(s.x * 1.369f, s.y * 8.056f / 8f, 0.96f));
            return true;
        }
        if (tr.name == "Buhar_Izgara")
        {
            Giydir(tr, "Mutfak2D_Izgara", Vector3.zero, new Vector3(s.x, s.y, 1.435f));   // Döküm ocak gözü, önünde mavi alev sırası — a cast-iron burner with a row of blue flames
            return true;
        }
        if (tr.name.EndsWith("_Buz") && r.sharedMaterial == mBuz)
        {
            // Görüntü kalır (MutfakAlani erirken yanıp söndürür): çatlaklı, buğulu buz dokusu — the renderer stays (it blinks while melting): cracked frosty ice
            r.sharedMaterial = MutfakDokuMat("Mutfak2DBuz", 256, 64, (x, y) =>
            {
                Color c = Color.Lerp(new Color32(196, 232, 252, 255), new Color32(236, 248, 255, 255), TPerlin(x, y, 0.05f, 256, 64));
                float catlak = Mathf.Abs(Mathf.Sin(x * 0.045f + Mathf.Sin(y * 0.2f) * 1.5f) - y / 64f);
                if (catlak < 0.03f) c = Color.white;                                                  // Çatlak — crack
                if (y > 56) c = Color.Lerp(c, Color.white, 0.6f);                                     // Buzlu üst kenar — frosty top edge
                return c;
            }, "2D_Mutfak2DBuz_" + Mathf.RoundToInt(s.x * 10), new Vector2(s.x / 4f, 1f), true);
            // Buzun üstünde buz küpleri ve kırağı (buzla birlikte görünür / kaybolur) — ice cubes and frost on top (shown and hidden with the ice)
            foreach (float u in new[] { -0.3f, 0.28f })
            {
                var k = Model("Mutfak2D_BuzKristal", tr, new Vector3(u, 0.5f, 0f), new Vector3(1.147f, 0.613f, 0.522f), d2, false);
                if (k != null) Golgesiz(k);
            }
            return true;
        }
        return false;
    }

    // Mutfak 2D gövdesi: katlı pasta: 75 cm pandispanya (gözenekli), 6 cm reçel, 19 cm krema; tek tekrar 1 m — layer cake: sponge, jam, cream; repeats every 1 m
    static Color MutfakGovdePiksel(int x, int y)
    {
        int v = y % 128;
        if (v < 24)
        {
            Color k = new Color32(252, 246, 232, 255);
            if (v > 20) k = Color.Lerp(k, Color.white, 0.5f);
            return k;
        }
        if (v < 32) return Color.Lerp(new Color32(200, 40, 60, 255), new Color32(230, 70, 90, 255), Mathf.PerlinNoise(x * 0.2f, y * 0.2f));
        Color c = Color.Lerp(new Color32(226, 178, 108, 255), new Color32(244, 206, 140, 255), TPerlin(x, y, 0.08f, 256, 256));
        int hsh = (x * 73856093 ^ y * 19349663) & 255;
        if (hsh < 10) c *= 0.78f;                                        // Gözenek — pore
        if (v > 120) c = Color.Lerp(c, new Color32(190, 140, 80, 255), 0.4f);
        return c;
    }
}
