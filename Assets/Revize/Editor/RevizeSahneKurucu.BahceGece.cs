// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.BahceGece.cs
// Mekanik: Bahçe dünyası: 12. bölüm (Karanlık Sayfa) gece bahçesi. Fikir "bahçede kamp gecesi": ay,
//          yıldızlı gökyüzü ve ateş böcekleri.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Bahçe dünyası: 12. bölüm (Karanlık Sayfa) gece bahçesi. Fikir "bahçede kamp gecesi": ay ve yıldızlı gökyüzü, ateş böcekleri,
// parlayan mantarlar, çadır ve fenerler. BEDEN'in kafa feneri sayfayı aydınlatır; ışığı budanmış çalı ve bahçe dolabı keser.
// Sayfada karanlıkta saklanan basamak taşları ve dikenli kirpiler. Garden world: level 12 (Dark Page) — a night garden.
// The idea is "a camping night in the garden": moon and starry sky, fireflies, glowing mushrooms, a tent and lanterns.
// BEDEN's headlamp lights the page; a clipped bush and a garden cabinet block it. On the page: stepping stones and spiky hedgehogs hide in the dark.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void BahceGeceMateryalleri()
    {
        BahceMateryalleri();
        if (malzHaritasi.ContainsKey("BahceFenerCam")) return; // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        void I(string ad, Color32 r) => malzHaritasi[ad] = Mat("3D_" + ad, r, true);   // Kendi ışığıyla parlar (ışıksız) — glows on its own (unlit)
        I("BahceFenerCam", new Color32(255, 214, 120, 255));
        I("BahceMantarIsik", new Color32(120, 250, 230, 255));
        I("BahceMantarPembe", new Color32(250, 140, 220, 255));
        I("BahceAtesBocegi", new Color32(220, 255, 90, 255));
        I("BahceAy", new Color32(255, 248, 214, 255));
        M("BahceAyKrater", new Color32(214, 208, 184, 255), 0.1f);
        M("BahceCadir", new Color32(232, 112, 46, 255), 0.25f);
        M("BahceCadirAcik", new Color32(244, 230, 196, 255), 0.25f);
        M("BahceKirpi", new Color32(128, 92, 62, 255), 0.15f);
        M("BahceKirpiDiken", new Color32(76, 52, 34, 255), 0.2f);
        M("BahceKirpiYuz", new Color32(220, 190, 150, 255), 0.2f);
    }

    /// <summary>Gece kabuğu: koyu çim, gece çiti ve yıldızlı arka plan, gölge düşüren yıldızlı gök tavanı (güneşi keser), ay ışığı.
    /// Night shell: dark lawn, night hedge with a starry backdrop, a starry sky ceiling that casts shadow (blocks the sun), moonlight.</summary>
    static void GeceBahceKabuk(Transform t, float cx)
    {
        BahceGeceMateryalleri();
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            var tr = r.transform;
            var s = tr.localScale;
            if (r.name == "Zemin3D") r.sharedMaterial = GeceCimi(s.x / 2f, s.z / 2f);
            else if (r.name.StartsWith("Duvar_"))
            {
                Vector3 p = tr.position; p.y = BahceTavanY / 2f; tr.position = p;
                s.y = BahceTavanY; tr.localScale = s;
                r.sharedMaterial = GeceDuvarDokusu(Mathf.Max(s.x, s.z) / 3f);
            }
        }
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, BahceTavanY + 0.15f, 50f), new Vector3(50f, 0.3f, 22f), GeceGokDokusu());
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided; // Güneşi keser: gece — blocks the sun: night
        tavan.AddComponent<GokKaydir>().Hiz = new Vector2(0.004f, 0.0015f);                                   // Yıldızlar çok yavaş kayar — the stars drift very slowly
        // Gece çit tepesi modeli yok: karanlıkta havada uçan diskler gibi duruyordu; çitin dalgalı üst kenarı dokuda
        // No hedge-top models at night: in the dark they looked like floating discs; the hedge's wavy top edge is in the texture
        // Ay ışığı: soğuk mavi, yumuşak — moonlight: cool blue, soft
        for (int i = 0; i < 2; i++) Isik(t, "AyIsigi", new Vector3(cx - 10f + 20f * i, 4.6f, 50f), new Color32(150, 172, 255, 255), 30f, 1.3f);
    }

    static Light Isik(Transform t, string ad, Vector3 konum, Color renk, float menzil, float guc)
    {
        var lg = new GameObject(ad).AddComponent<Light>();
        lg.transform.SetParent(t, false); lg.transform.position = konum;
        lg.type = LightType.Point; lg.color = renk; lg.range = menzil; lg.intensity = guc; lg.shadows = LightShadows.None;
        return lg;
    }

    /// <summary>Gece çimi: gündüz çim dokusu, koyu mavi-yeşil tonla — Night lawn: the day lawn texture with a dark blue-green tint</summary>
    static Material GeceCimi(float tx, float ty)
    {
        var gunduz = BahceDokusu("BahceCim2", tx, ty, false);   // Dokuyu üretir — makes sure the texture exists
        var m = Mat("3D_BahceCimGece_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), new Color(0.42f, 0.55f, 0.7f), false, 0.1f);
        var doku = gunduz.mainTexture;
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    static Texture2D DokuYaz(string ad, int w, int h, System.Func<int, int, Color> f, bool npot)
    {
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) { var c = f(x, y); c.a = 1f; tex.SetPixel(x, y, c); }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true;
            if (npot) imp.npotScale = UnityEditor.TextureImporterNPOTScale.None;
            imp.SaveAndReimport();
        }
        return UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
    }

    static Material DokuluMat(string ad, Texture2D doku, Vector2 tekrar, bool isiksiz)
    {
        var m = Mat(ad, Color.white, isiksiz, 0.1f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", tekrar); }
        m.mainTexture = doku; m.mainTextureScale = tekrar;
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    // Yumuşak yıldız: doku hücrelere bölünür, bazı hücrelerin içinde 1-2 piksellik yumuşak bir nokta; tek piksel yıldızlar
    // uzaktan çizgi gibi görünüyordu. Soft star: the texture is split into cells, some hold a soft 1-2 px dot (single-pixel
    // stars smeared into dashes at a distance). hucre must divide the texture width so the stars tile seamlessly.
    static float Yildiz(int x, int y, int hucre, int olasilik)
    {
        int hx = x / hucre, hy = y / hucre;
        int h = (hx * 73856093 ^ hy * 19349663 ^ 83492791) & 0x7fffffff;
        if (h % 100 >= olasilik) return 0f;
        float px = hx * hucre + 3 + (h / 100 % (hucre - 6)), py = hy * hucre + 3 + (h / 7919 % (hucre - 6));
        float r = 1.1f + (h / 13 % 10) / 10f;                        // 1.1 .. 2 piksel — px
        float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(px, py));
        return Mathf.Clamp01(1f - d / r) * (0.6f + (h / 31 % 40) / 100f);
    }

    /// <summary>Gece duvarı: alt 3,6 m koyu çit, üstünde kara ağaç silueti ve yıldızlı lacivert gök (256 x 427 ≈ 3 m x 5 m)
    /// Night wall: 3.6 m of dark hedge, a black tree silhouette and a starry navy sky above (256 x 427 ≈ 3 m x 5 m)</summary>
    static Material GeceDuvarDokusu(float tx)
    {
        const int w = 256, h = 427;
        int citUst = Mathf.RoundToInt(h * BahceCitY / BahceTavanY);
        var doku = DokuYaz("BahceCitGece2", w, h, (x, y) =>
        {
            float a = TPerlin(x, y, 0.09f, w, 0), bN = TPerlin(x, y, 0.31f, w, 0, 40f, 17f);
            // Çitin üst kenarı dalgalı ve yapraklı (düz çizgi değil) — the hedge's top edge is wavy and leafy, not a straight line
            int kenar = citUst + Mathf.RoundToInt((TPerlin(x, 0, 0.12f, w, 0, 5f, 9f) - 0.5f) * 18f + Mathf.Abs(Mathf.Sin(x * Mathf.PI / 16f)) * 6f - 4f);
            if (y < kenar)
            {
                Color c = Color.Lerp(new Color32(14, 38, 30, 255), new Color32(44, 84, 66, 255), Mathf.Clamp01(a * 0.65f + bN * 0.45f - 0.1f));
                if (bN > 0.72f) c = Color.Lerp(c, new Color32(76, 120, 110, 255), 0.45f);   // Ay ışığında parlayan yaprak — a leaf catching the moonlight
                if (bN < 0.22f) c *= 0.7f;
                return c;
            }
            // Üstü: ufukta sisli koyu mavi, yukarı doğru lacivert; seyrek yumuşak yıldızlar (ağaç silueti yok)
            // Above: hazy dark blue at the horizon, navy higher up; sparse soft stars (no tree silhouette)
            float v = (y - kenar) / (float)(h - kenar);
            Color sonuc = Color.Lerp(new Color32(34, 44, 82, 255), new Color32(12, 18, 44, 255), Mathf.Sqrt(Mathf.Clamp01(v)));
            float yz = Yildiz(x, y, 16, 22) * Mathf.Clamp01(v * 3f);
            return Color.Lerp(sonuc, new Color32(235, 238, 255, 255), yz);
        }, true);
        return DokuluMat("3D_BahceCitGece_" + Mathf.RoundToInt(tx * 10), doku, new Vector2(tx, 1f), false);
    }

    /// <summary>Gece göğü tavanı: lacivert, ince bulut, yıldızlar (ışıksız) — Night sky ceiling: navy, faint clouds, stars (unlit)</summary>
    static Material GeceGokDokusu()
    {
        const int n = 256;
        var doku = DokuYaz("BahceGeceGok2", n, n, (x, y) =>
        {
            float b = TPerlin(x, y, 0.03f, n, n) * 0.7f + TPerlin(x, y, 0.09f, n, n, 7f, 3f) * 0.3f;
            Color c = Color.Lerp(new Color32(12, 18, 44, 255), new Color32(40, 52, 96, 255), Mathf.Clamp01((b - 0.45f) * 2f));
            return Color.Lerp(c, new Color32(240, 242, 255, 255), Yildiz(x, y, 16, 30));
        }, false);
        return DokuluMat("3D_BahceGeceGok2", doku, new Vector2(6f, 3f), true);
    }

    /// <summary>Sayfanın karanlık perdesi: yıldızlı gece kâğıdı — the page's dark curtain: a starry night paper</summary>
    static Material GeceSayfaDokusu(Vector2 olcu)
    {
        const int n = 256;
        var doku = DokuYaz("BahceGeceSayfa2", n, n, (x, y) =>
        {
            Color c = Color.Lerp(new Color32(14, 18, 34, 255), new Color32(24, 30, 56, 255), TPerlin(x, y, 0.04f, n, n) * 0.8f);
            if (y % 64 < 2) c = Color.Lerp(c, new Color32(40, 52, 90, 255), 0.6f);   // Defter çizgisi, karanlıkta soluk — notebook line, faint in the dark
            return Color.Lerp(c, new Color32(220, 226, 255, 255), Yildiz(x, y, 32, 25) * 0.8f);
        }, false);
        return DokuluMat("2D_BahceGeceSayfa", doku, olcu / 8f, true);
    }

    /// <summary>Çarpışmalı süs, ama ışığı kesmez: kutu çarpıştırıcısı Default katmanına taşınır (fener ışını yalnız 3D katmanına bakar).
    /// A prop with collision that doesn't block the light: its box collider moves to the Default layer (the lamp ray only checks the 3D layer).</summary>
    static Transform IsikGecirenEsya(Transform t, string model, Vector3 konum, float boy, float yaw)
    {
        Oyuncak(t, model, konum, boy, yaw);
        var kok = t.GetChild(t.childCount - 1);
        foreach (var bc in kok.GetComponentsInChildren<BoxCollider>(true))
        {
            var c = new GameObject("Carpisma") { layer = 0 };
            c.transform.SetParent(bc.transform, false);
            var yeni = c.AddComponent<BoxCollider>();
            yeni.center = bc.center; yeni.size = bc.size;
            Object.DestroyImmediate(bc);
        }
        return kok;
    }

    /// <summary>12. bölüm (Karanlık Sayfa) gece bahçesi ve sayfası; BolumKaranlik() en sonda çağırır.
    /// Level 12 (Dark Page) night garden and page; called at the end of BolumKaranlik().</summary>
    static void KaranlikBahce(Bolum b)
    {
        var t = b.transform;
        const float cx = 2420f;
        BahceGeceMateryalleri();
        GeceBahceKabuk(t, cx);

        // Işığı kesen iki engel: dolapların çarpıştırıcısı aynı kalır, görüntüsü değişir — the two light blockers keep their colliders, only the look changes
        foreach (var (ad, model, boy, yaw) in new[] { ("Dolap_1", "Bahce_Topiyer", 2.823f, 0f), ("Dolap_2", "Bahce_BahceDolabi", 3.275f, 180f) })
        {
            var d = t.Find(ad);
            if (d == null) continue;
            var k = DuvarKok(t, model, new Vector3(d.position.x, 0f, d.position.z), 0f);
            var s = d.localScale;
            // Gövde kutuya oturur (çatı ve saksı kutunun üstünde taşar) — the body fits the box (roof and pot rise above it)
            float gen = model == "Bahce_Topiyer" ? s.x : s.x * 2.5f / 2.4f, der = model == "Bahce_Topiyer" ? s.z : s.z * 1.715f / 1.6f;
            if (Model(model, k, Vector3.zero, new Vector3(gen, boy * s.y / 2.8f, der), d3, false) != null)
                d.GetComponent<Renderer>().enabled = false;
            k.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        // Kamp köşesi: çadır, yanında kirpi; fenerler, ayçiçekleri, tarh — camp corner: tent with a hedgehog nearby; lanterns, sunflowers, a bed
        var cadir = IsikGecirenEsya(t, "Bahce_Cadir", new Vector3(2399.6f, 0f, 41.9f), 1.667f, 20f);
        Isik(cadir, "CadirFeneri", cadir.TransformPoint(new Vector3(-0.95f, 0.75f, 1.5f)), new Color32(255, 196, 110, 255), 4f, 1.6f); // Kapının önündeki sopada asılı fener — the lantern hanging on the stick by the door
        IsikGecirenEsya(t, "Bahce_Kirpi3D", new Vector3(2403.6f, 0f, 41.3f), 0.52f * 1.3f, 200f);
        foreach (var p in new[] { new Vector3(2397.2f, 0f, 52f), new Vector3(2442.8f, 0f, 52f), new Vector3(2416f, 0f, 40.8f), new Vector3(2428f, 0f, 40.8f) })
        {
            var f = IsikGecirenEsya(t, "Bahce_Fener", p, 1.93f, 0f);
            Isik(f, "FenerIsigi", p + Vector3.up * 1.58f, new Color32(255, 200, 120, 255), 7f, 2.2f);
        }
        IsikGecirenEsya(t, "Bahce_Aycicegi", new Vector3(2443.3f, 0f, 41.6f), 2.851f * 0.85f, -90f);
        IsikGecirenEsya(t, "Bahce_Aycicegi", new Vector3(2396.8f, 0f, 56.5f), 2.851f * 0.9f, 90f);
        IsikGecirenEsya(t, "Bahce_CicekTarhi", new Vector3(2434f, 0f, 40.62f), 1.015f, 0f);
        // Çarpışmasız süsler: arka duvar dibinde parlayan mantarlar, ay, basamak taşları — collision-free decor: glowing mushrooms, the moon, stepping stones
        foreach (var (x, z, yaw) in new[] { (2400f, 59.5f, 0f), (2409f, 59.6f, 70f), (2421f, 59.5f, 140f), (2437f, 59.6f, 30f), (2444f, 47f, 90f), (2396f, 45f, 200f) })
            Model("Bahce_Mantar", DuvarKok(t, "Mantar", new Vector3(x, 0f, z), yaw), Vector3.zero, new Vector3(0f, 0.362f * 1.6f, 0f), d3);
        // Ay: odada uçan top değil, sağ duvarın gök kısmına yapışık yassı bir disk (boyalı dekor gibi) — the moon: not a ball floating in the room
        // but a flat disc on the sky part of the right wall (like painted scenery)
        var ay = DuvarKok(t, "Ay", new Vector3(2443.95f, 4.25f, 55f), 0f);
        Model("Bahce_Ay", ay, Vector3.zero, new Vector3(1.2f, 1.2f, 0.06f), d3, false);
        ay.rotation = Quaternion.Euler(0f, -90f, 0f);
        Vector2[] taslar = { new Vector2(2403f, 48.5f), new Vector2(2406.5f, 50.5f), new Vector2(2410f, 52f), new Vector2(2414f, 52.6f), new Vector2(2418f, 52.2f),
                             new Vector2(2422f, 52.6f), new Vector2(2426f, 52.4f), new Vector2(2430f, 52.6f), new Vector2(2434f, 51.2f), new Vector2(2437.6f, 48.2f) };
        for (int i = 0; i < taslar.Length; i++)
            Model("Bahce_BasamakTas", DuvarKok(t, "BasamakTas_" + (i + 1), new Vector3(taslar[i].x, 0.001f, taslar[i].y), i * 53f), Vector3.zero, new Vector3(0f, 0.067f * 1.3f, 0f), d3);
        // Ateş böcekleri: çalıların ve çadırın çevresinde süzülür — fireflies drift around the bushes and the tent
        var bocekKok = new GameObject("AtesBocekleri").transform;
        bocekKok.SetParent(t, false); bocekKok.gameObject.layer = d3;
        var rnd = new System.Random(12);
        for (int i = 0; i < 22; i++)
        {
            var p = new Vector3(2398f + (float)rnd.NextDouble() * 44f, 0.7f + (float)rnd.NextDouble() * 2.2f, 42f + (float)rnd.NextDouble() * 16f);
            Model("Bahce_AtesBocegi", DuvarKok(bocekKok, "AtesBocegi", p, (float)rnd.NextDouble() * 360f), Vector3.zero, new Vector3(0f, 0.1f * 1.6f, 0f), d3);
        }
        bocekKok.gameObject.AddComponent<AtesBocekleri>();

        // ---- 2D: karanlık perde yıldızlı gece kâğıdı olur — the dark curtain becomes a starry night paper
        var perde = t.Find("KaranlikPerde");
        if (perde != null) perde.GetComponent<Renderer>().sharedMaterial = GeceSayfaDokusu(new Vector2(perde.localScale.x, perde.localScale.y));
        // Basamak taşları ve kirpiler Dunya2DGiydir'de modellenir (Bahçe dünyası) — stepping stones and hedgehogs are modelled in Dunya2DGiydir (garden world)
    }
}
