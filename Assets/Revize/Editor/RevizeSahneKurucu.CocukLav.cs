// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CocukLav.cs
// Mekanik: Çocuk Odası dünyası: 8. bölüm (Çifte Sır). Fikir "yer lav!" oyunu: odanın zemini lav,
//          adalar kapitone yer yatakları.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çocuk Odası dünyası: 8. bölüm (Çifte Sır). Fikir "yer lav!" oyunu: odanın zemini fokurdayan lav, iki ada kapitone yer yatağı,
// aradaki cam köprü renkli köpük yapboz minderleri (sahteler basınca lava gömülür). Karton "YER LAV!" tabelası, yer minderleri,
// lavda yüzen can simidi ve kabarcıklar. Sayfada gizli platformlar uçan halı; boşluğun dibinde de lav var.
// Kids' room world: level 8 (Double Secret). The idea is the "floor is lava!" game: the room's floor is bubbling lava, the two islands are
// quilted floor mattresses, the glass bridge between them is colourful foam puzzle mats (the fake ones sink into the lava). A cardboard
// "FLOOR IS LAVA!" sign, floor cushions, a swim ring floating in the lava and bubbles. On the page the hidden platforms are flying carpets,
// and there is lava at the bottom of the gap too.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static Material[] kopukRenkleri;   // Köpük minder renkleri (sırayla) — foam mat colours (cycled)

    static void LavMateryalleri()
    {
        KaleMateryalleri();
        if (malzHaritasi.ContainsKey("CocukKopuk")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("CocukKopuk", new Color32(250, 150, 84, 255), 0.05f);
        M("CocukKarton", new Color32(200, 160, 110, 255), 0.02f);
        malzHaritasi["CocukLavParlak"] = Mat("3D_CocukLavParlak", new Color32(255, 196, 70, 255), true);   // Işıksız: kendi parlar — unlit: it glows by itself
        malzHaritasi["CocukLav"] = Mat("3D_CocukLav", new Color32(244, 90, 30, 255), true);
        kopukRenkleri = new[]
        {
            malzHaritasi["CocukKopuk"],
            Mat("3D_CocukKopuk_Nane", new Color32(110, 206, 170, 255), false, 0.05f),
            Mat("3D_CocukKopuk_Mavi", new Color32(96, 156, 236, 255), false, 0.05f),
            Mat("3D_CocukKopuk_Sari", new Color32(250, 210, 80, 255), false, 0.05f),
        };
    }

    /// <summary>Kapitone yer yatağı: 1 m pastel kareler, dikiş çizgileri, köşelerde düğme; tek tekrar 2 m — quilted floor mattress; one repeat = 2 m</summary>
    static Material CocukYorganDokusu(float tx, float ty)
    {
        const string ad = "CocukYorgan";
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            Color[] renk = { new Color32(252, 214, 222, 255), new Color32(214, 232, 252, 255), new Color32(252, 240, 200, 255), new Color32(214, 244, 226, 255) };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int u = x % 128, v = y % 128;
                    Color c = renk[((x / 128) + 2 * (y / 128)) % 4];
                    // Kabarık kare: kenarlara doğru gölge — puffy square: shaded toward the edges
                    float kenar = Mathf.Min(Mathf.Min(u, 127 - u), Mathf.Min(v, 127 - v)) / 30f;
                    c = Color.Lerp(c * 0.82f, c, Mathf.Clamp01(kenar));
                    if ((u < 2 || v < 2) && ((x + y) / 6) % 2 == 0) c = new Color32(255, 255, 255, 255);   // Kesik dikiş — dashed stitch
                    float d = Vector2.Distance(new Vector2(u, v), Vector2.zero);
                    float d2 = Vector2.Distance(new Vector2(u, v), new Vector2(128, 128));
                    float d3_ = Vector2.Distance(new Vector2(u, v), new Vector2(0, 128)), d4 = Vector2.Distance(new Vector2(u, v), new Vector2(128, 0));
                    if (Mathf.Min(Mathf.Min(d, d2), Mathf.Min(d3_, d4)) < 6f) c = new Color32(240, 180, 90, 255);   // Düğme — button
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, 0.05f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Çizgi film lavı: turuncu-kırmızı akış, sarı damarlar, koyu kabuk lekeleri; ışıksız (kendi parlar), dikişsiz.
    /// Cartoon lava: orange-red flow, yellow veins, dark crust patches; unlit (glows by itself), seamless.</summary>
    static Material CocukLavDokusu(string matAd, float tx, float ty)
    {
        const string ad = "CocukLavDoku";
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float a = TPerlin(x, y, 0.03f, n, n), bN = TPerlin(x, y, 0.09f, n, n, 30f, 11f);
                    Color c = Color.Lerp(new Color32(214, 44, 20, 255), new Color32(255, 132, 30, 255), a);
                    float damar = Mathf.Abs(bN - 0.5f);
                    if (damar < 0.05f) c = Color.Lerp(new Color32(255, 230, 110, 255), c, damar / 0.05f);   // Parlak damar — glowing vein
                    if (a < 0.3f && bN > 0.62f) c = Color.Lerp(c, new Color32(90, 30, 24, 255), 0.75f);      // Soğumuş kabuk — cooled crust
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat(matAd, Color.white, true);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>8. bölüm (Çifte Sır) "yer lav!" odası; Bolum8() en sonda çağırır — Level 8 (Double Secret) "floor is lava!" room; called at the end of Bolum8()</summary>
    static void LavCocukOdasi(Bolum b)
    {
        var t = b.transform;
        const float cx = 1420f, gen = 50f;   // Oda x 1395..1445, z 40..60 — room x 1395..1445, z 40..60
        const float lavY = -2.5f;
        LavMateryalleri();
        b.OlumY = -3f;   // Lava düşen hemen baştan başlar (sayfada da) — whoever falls in the lava restarts at once (on the page too)

        // Oda: 5 m duvarlar (CocukKabuk giydirir), altlarında lav kuyusunun koyu duvarları — the room: 5 m walls, dark lava-pit walls below them
        var kuyu = Mat("3D_CocukLavKuyu", new Color32(74, 38, 34, 255), false, 0.05f);
        foreach (var (ad, merkez, boyut) in new[] {
            ("Arka", new Vector3(cx, 0f, 60.5f), new Vector3(gen + 2f, 1f, 1f)), ("On", new Vector3(cx, 0f, 39.5f), new Vector3(gen + 2f, 1f, 1f)),
            ("Sol", new Vector3(cx - gen / 2f - 0.5f, 0f, 50f), new Vector3(1f, 1f, 20f)), ("Sag", new Vector3(cx + gen / 2f + 0.5f, 0f, 50f), new Vector3(1f, 1f, 20f)) })
        {
            Kutu3D(t, "Duvar_" + ad, merkez + Vector3.up * 2.5f, new Vector3(boyut.x, 5f, boyut.z), mDuvar3D);
            Kutu3D(t, "LavKuyusu_" + ad, merkez + Vector3.up * (lavY / 2f - 0.25f), new Vector3(boyut.x, -lavY + 0.5f, boyut.z), kuyu);
        }
        CocukKabuk(t, cx, gen, 1, 50f, true);

        // Lav: akan doku, kendi parlar; adaların yanlarını turuncuya boyayan ışıklar — the lava: flowing texture that glows; lights tint the islands' sides orange
        var lav = Kutu3D(t, "Lav", new Vector3(cx, lavY, 50f), new Vector3(gen, 0.1f, 20f), CocukLavDokusu("3D_CocukLav_Akan", gen / 4f, 20f / 4f));
        Object.DestroyImmediate(lav.GetComponent<Collider>());
        lav.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lav.AddComponent<GokKaydir>().Hiz = new Vector2(0.015f, 0.008f);
        foreach (float dx in new[] { -15f, 0f, 15f })
        {
            var lg = new GameObject("LavIsigi").AddComponent<Light>();
            lg.transform.SetParent(t, false); lg.transform.position = new Vector3(cx + dx, lavY + 1f, 50f);
            lg.type = LightType.Point; lg.color = new Color32(255, 120, 50, 255);
            lg.range = 12f; lg.intensity = 3f; lg.shadows = LightShadows.None;
        }
        foreach (var (x, z) in new[] { (1400f, 42f), (1412f, 58.2f), (1418.5f, 42.3f), (1426f, 57f), (1434f, 41.8f), (1440f, 58.3f) })
            Model("Cocuk_LavKabarcik", DuvarKok(t, "LavKabarcik", new Vector3(x, lavY + 0.03f, z), x * 13f), Vector3.zero, new Vector3(0f, 0.882f, 0f), d3);
        var simit = DuvarKok(t, "CanSimidi", new Vector3(1421f, lavY - 0.08f, 42.6f), 0f);   // Lavda yüzen can simidi — a swim ring floating in the lava
        simit.rotation = Quaternion.Euler(6f, 30f, -4f);
        Model("Cocuk_CanSimidi", simit, Vector3.zero, new Vector3(0f, 0.35f, 0f), d3);

        // Adalar: kapitone yer yatağı; yanları lava kadar iner — the islands: quilted floor mattresses whose sides reach down to the lava
        foreach (var ad in new[] { "Zemin3D_Bas", "Zemin3D_Son" })
        {
            var z = t.Find(ad);
            if (z == null) continue;
            var s = z.localScale;
            z.GetComponent<Renderer>().sharedMaterial = CocukYorganDokusu(s.x / 2f, s.z / 2f);
            var etek = Kutu3D(t, "AdaEtek", new Vector3(z.position.x, (lavY - 1f) / 2f - 0.1f, z.position.z), new Vector3(s.x, -lavY - 0.8f, s.z), CocukYorganDokusu(s.x / 2f, 1f));
            Object.DestroyImmediate(etek.GetComponent<Collider>());
        }

        // Cam köprü → köpük yapboz minderleri; renkler sırayla; sahte olan kırılınca (görüntüsü kapanır) lava gömülmüş olur
        // The glass bridge becomes foam puzzle mats in cycling colours; when a fake one breaks (its renderers turn off) it has sunk into the lava
        var kopru = b.GetComponent<CamKoprusu>();
        if (kopru != null && kopru.Parcalar != null)
            foreach (var p in kopru.Parcalar)
            {
                if (p == null) continue;
                var bc = p.GetComponent<BoxCollider>();
                var m = Model("Cocuk_KopukKaro", p.transform, Vector3.zero, bc != null ? bc.size : new Vector3(3.4f, 0.2f, 2.6f), d3, false);
                if (m == null) continue;
                foreach (var ad in new[] { "Cam", "Gorsel" }) { var c = p.transform.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
                var renk = kopukRenkleri[(p.Index / 2 + p.Index % 2) % kopukRenkleri.Length];
                foreach (var rd in m.GetComponentsInChildren<Renderer>(true))
                {
                    var ms = rd.sharedMaterials;
                    for (int k = 0; k < ms.Length; k++) if (ms[k] == kopukRenkleri[0]) ms[k] = renk;
                    rd.sharedMaterials = ms;
                }
            }

        // Başlangıç adası: karton tabela, oyuncak sandığı, yer minderi — the start island: cardboard sign, toy chest, floor cushion
        var tb = DuvarKok(t, "KartonTabela", new Vector3(1404.4f, 0f, 55f), 180f);
        Model("Cocuk_KartonTabela", tb, Vector3.zero, new Vector3(0f, 2.218f, 0f), d3);
        Tabela(t, "YER LAV!", new Vector3(1404.4f, 1.92f, 54.94f), Quaternion.identity, 0.045f, new Color32(170, 34, 20, 255), d3);
        Tabela(t, "Sadece minderlere bas!", new Vector3(1404.4f, 1.6f, 54.94f), Quaternion.identity, 0.017f, new Color32(60, 40, 30, 255), d3);
        Oyuncak(t, "Cocuk_Sandik", new Vector3(1398.6f, 0f, 55.2f), 1.109f, 180f);
        Oyuncak(t, "Cocuk_Yastik", new Vector3(1397.6f, 0f, 45.4f), 0.475f, 15f);
        Oyuncak(t, "Cocuk_Yastik", new Vector3(1402f, 0f, 44.9f), 0.475f, -10f);
        // Varış adası: oyun çadırı, minderler, harf blokları, kenarda can simidi — the far island: play tent, cushions, letter blocks, a swim ring on the edge
        Oyuncak(t, "Cocuk_OyunCadiri", new Vector3(1441.5f, 0f, 56.4f), 2.422f, 180f);
        Oyuncak(t, "Cocuk_Yastik", new Vector3(1436.2f, 0f, 55.4f), 0.475f, 30f);
        Oyuncak(t, "Cocuk_Bloklar", new Vector3(1437f, 0f, 44.6f), 1.08f, 15f);
        Model("Cocuk_CanSimidi", DuvarKok(t, "CanSimidi", new Vector3(1432f, 0f, 45.2f), 0f), Vector3.zero, new Vector3(0f, 0.35f, 0f), d3);

        // 2D: boşluğun dibinde lav (görüntü; düşen OlumY'de baştan başlar) — 2D: lava at the bottom of the gap (visual only)
        var lav2 = Primitif(PrimitiveType.Quad, t, "Lav2D", new Vector3(1419f, -1.05f, 0.6f), new Vector3(26f, 1.3f, 1f), CocukLavDokusu("2D_CocukLav_Akan", 26f / 3f, 0.45f), d2);
        lav2.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        lav2.AddComponent<GokKaydir>().Hiz = new Vector2(0.03f, 0f);
        // Gizli platformlar Dunya2DMekanik'te uçan halı olur — the hidden platforms become flying carpets in Dunya2DMekanik
    }
}
