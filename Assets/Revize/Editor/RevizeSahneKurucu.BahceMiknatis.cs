// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.BahceMiknatis.cs
// Mekanik: Bahçe dünyası: 11. bölüm (Mıknatıs). Fikir "bahçıvanın demir köşesi": mıknatısın çektiği
//          ferforje demir çitli bir bahçe köşesi.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Bahçe dünyası: 11. bölüm (Mıknatıs). Fikir "bahçıvanın demir köşesi": arka çitin önünde ferforje bir demir çit (mıknatıs onu çeker),
// yolu kesen gül çardağı, saksı tezgâhı, alet köşesi, hortum makarası, kuş banyosu. Mıknatıs kırmızı bir at nalı.
// Sayfada perçinli demir platformlar raylarında kayar. Garden world: level 11 (Magnet). The idea is "the gardener's iron corner":
// a wrought-iron fence in front of the back hedge (the magnet pulls it), a rose trellis blocking the way, a potting bench, a tool corner,
// a hose reel, a birdbath. The magnet is a red horseshoe. On the page riveted iron platforms slide on their rails.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void BahceMiknatisMateryalleri()
    {
        BahceMateryalleri();
        if (malzHaritasi.ContainsKey("BahceMiknatis")) return; // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("BahceGul", new Color32(214, 34, 56, 255), 0.3f);
        M("BahceGulPembe", new Color32(244, 130, 160, 255), 0.3f);
        M("BahceSu", new Color32(90, 168, 226, 255), 0.85f);
        M("BahceHortum", new Color32(52, 156, 78, 255), 0.45f);
        M("BahceMiknatis", new Color32(220, 34, 38, 255), 0.45f);
        M("BahceKutup", new Color32(220, 224, 232, 255), 0.75f);
        M("BahceDemirBoya", new Color32(34, 36, 42, 255), 0.5f);
        M("BahceKus", new Color32(92, 142, 216, 255), 0.25f);
        M("BahceKusGogus", new Color32(242, 142, 76, 255), 0.25f);
    }

    /// <summary>11. bölüm (Mıknatıs) bahçesi ve sayfası; BolumMiknatis() en sonda çağırır.
    /// Level 11 (Magnet) garden and page; called at the end of BolumMiknatis().</summary>
    static void MiknatisBahce(Bolum b, KutuNet miknatis, Transform serit)
    {
        var t = b.transform;
        const float cx = 2218f;
        BahceMiknatisMateryalleri();
        BahceKabuk(t, cx, 44f);

        // Mıknatıs: kırmızı at nalı (kutu çarpıştırıcısı ve davranışı aynı) — the magnet: a red horseshoe (same box collider and behaviour)
        if (miknatis != null && Model("Bahce_Miknatis", miknatis.transform, new Vector3(0f, -0.5f, 0f), new Vector3(0f, 0.983f, 0f), d3) != null)
            foreach (var ad in new[] { "Govde", "KutupN", "KutupS" }) { var c = miknatis.transform.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }

        // Duvardaki demir şerit → ferforje çitin üst kuşağı (mıknatıs çekerken parlar); altında 14 çit modülü
        // The wall's iron strip becomes the wrought-iron fence's top rail (it glows while pulling); 14 fence modules below it
        if (serit != null)
        {
            serit.position = new Vector3(serit.position.x, 1.25f, 59.85f);
            serit.localScale = new Vector3(serit.localScale.x, 0.07f, 0.07f);
            serit.GetComponent<Renderer>().sharedMaterial = malzHaritasi["BahceDemirBoya"];
            float x0 = serit.position.x - serit.localScale.x / 2f;
            int n = Mathf.RoundToInt(serit.localScale.x / 2f);
            for (int i = 0; i < n; i++)
                Model("Bahce_DemirCit", DuvarKok(t, "DemirCit_" + (i + 1), new Vector3(x0 + 1f + 2f * i, 0f, 59.85f), 0f), Vector3.zero, new Vector3(0f, 1.56f, 0f), d3);
        }

        // Kitaplık → gül çardağı (çarpışma kutusu aynı: yolu keser) — the bookshelf becomes a rose trellis (same collider: still blocks the way)
        var kitaplik = t.Find("Kitaplik");
        if (kitaplik != null)
        {
            var k = DuvarKok(t, "GulCardagi", new Vector3(kitaplik.position.x, 0f, kitaplik.position.z), 0f);
            var s = kitaplik.localScale;
            if (Model("Bahce_GulCardagi", k, Vector3.zero, new Vector3(s.x * 1.44f / 1.4f, 3.109f, s.z * 5.3f / 5.2f), d3, false) != null)
                kitaplik.GetComponent<Renderer>().enabled = false;
        }

        // Köşeler ve kenarlar: mıknatısın yürüdüğü çit önü (x 2204..2234, z 50..60) boş kalır — corners and edges; the strip in front of the fence stays clear
        Oyuncak(t, "Bahce_SaksiTezgahi", new Vector3(2198.3f, 0f, 59.2f), 2.15f, 180f);
        Oyuncak(t, "Bahce_AletKosesi", new Vector3(2202.2f, 0f, 59.4f), 1.742f, 180f);
        Oyuncak(t, "Bahce_HortumMakarasi", new Vector3(2238.4f, 0f, 58.6f), 0.9f, 200f);
        Oyuncak(t, "Bahce_KusBanyosu", new Vector3(2238.2f, 0f, 52.5f), 1.105f, 30f);
        Oyuncak(t, "Bahce_Bank", new Vector3(2218f, 0f, 41.2f), 0.955f * 1.15f, 0f);
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2208f, 0f, 40.62f), 1.015f, 0f);
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2228f, 0f, 40.62f), 1.015f, 0f);
        Oyuncak(t, "Bahce_Aycicegi", new Vector3(2196.9f, 0f, 43.6f), 2.851f, 90f);
        Oyuncak(t, "Bahce_Aycicegi", new Vector3(2239.1f, 0f, 47.6f), 2.851f * 0.9f, -90f);
        // Yazının arkasına ahşap pano (çitin üstünde) — a wooden board behind the sign (above the fence)
        Model("Bahce_Pano", DuvarKok(t, "Pano", new Vector3(2207f, 1.6f, 59.97f), 180f), Vector3.zero, new Vector3(0f, 1.732f, 0f), d3);
        // Basamak taşları: başlangıçtan çite, çardağın önünden dolaşıp çıkışa — stepping stones: start → fence, around the trellis, to the exit
        Vector2[] taslar =
        {
            new Vector2(2201f, 49.5f), new Vector2(2204f, 52.5f), new Vector2(2207f, 55f), new Vector2(2210.5f, 56.2f), new Vector2(2214f, 55.2f), new Vector2(2216.5f, 53.4f),
            new Vector2(2219.5f, 53.2f), new Vector2(2222.5f, 55f), new Vector2(2226f, 56.2f), new Vector2(2229.5f, 56.3f), new Vector2(2232.5f, 54.6f), new Vector2(2234.6f, 51f), new Vector2(2235.6f, 47.6f),
        };
        for (int i = 0; i < taslar.Length; i++)
            Model("Bahce_BasamakTas", DuvarKok(t, "BasamakTas_" + (i + 1), new Vector3(taslar[i].x, 0.001f, taslar[i].y), i * 41f), Vector3.zero, new Vector3(0f, 0.067f * 1.3f, 0f), d3);
        // 2D demir platformlar ve raylar Dunya2DMekanik'te giydirilir (Bahçe dünyası) — the 2D iron platforms and rails are dressed in Dunya2DMekanik
    }

    /// <summary>2D: demir platform ve rayları (Dunya2DMekanik çağırır) — 2D: iron platforms and their rails (called by Dunya2DMekanik)</summary>
    static bool BahceDemir2D(Transform tr, Renderer r, Vector3 s)
    {
        if (r == null || r.sharedMaterial == null) return false;
        string mat = r.sharedMaterial.name;
        if (mat == "2D_Demir" && tr.name.StartsWith("Demir_"))
        {
            for (int i = tr.childCount - 1; i >= 0; i--) if (tr.GetChild(i).name == "Percin") Object.DestroyImmediate(tr.GetChild(i).gameObject);
            // Perçinli demir köprü tahtası; MiknatisAlani renklerini Start'ta modelden okur — riveted iron plank; MiknatisAlani reads the model's colours at Start
            Giydir(tr, "Bahce2D_DemirPlatform", Vector3.zero, new Vector3(s.x, s.y * 0.611f / 0.6f, 1.545f));
            return true;
        }
        if (mat == "2D_Ray" && tr.name.StartsWith("Ray_"))
        {
            r.sharedMaterial = malzHaritasi.TryGetValue("BahceDemirBoya", out var dm) ? dm : r.sharedMaterial;
            // Rayın iki ucuna topuzlu demir dikme — an iron post with a knob at both ends of the rail
            foreach (float u in new[] { -0.5f, 0.5f })
            {
                var p = tr.position + new Vector3(u * s.x, -0.5f, 0.05f);
                var m = Model("Bahce2D_RayUc", tr.parent, tr.parent.InverseTransformPoint(p), new Vector3(0f, 0.62f, 0f), d2);
                if (m != null) Golgesiz(m);
            }
            return true;
        }
        return false;
    }
}
