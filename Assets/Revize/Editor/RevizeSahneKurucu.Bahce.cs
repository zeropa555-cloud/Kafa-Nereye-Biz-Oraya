// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.Bahce.cs
// Mekanik: Bahçe dünyası: 13. bölümün (Sessiz) 3D bahçesi ve 2D sayfası. Fikir "şşşt, herkes
//          uyuyor": kulübesinde uyuyan köpekli sessiz bir bahçe.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Bahçe dünyası: 13. bölümün (Sessiz) 3D bahçesi ve 2D sayfası. Fikir "şşşt, herkes uyuyor": kulübesinde uyuyan köpek,
// bankta uyuyan kedi, başı eğik ayçiçekleri, parmağı dudağında bahçe cücesi; dokununca çınlayan rüzgâr çanı ve teneke sulama kabı.
// Sayfada bekçi, dalda uyuyan bir baykuş. Garden world: level 13 (Quiet) — 3D garden and 2D page. The idea is "shh, everyone's asleep":
// a dog asleep at its kennel, a cat asleep on the bench, drooping sunflowers, a shushing gnome; a wind chime and a tin can that would clang.
// On the page the guard is an owl asleep on a branch.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    /// <summary>Bahçe modellerinin malzemeleri (Blender adı → Unity) — Garden model materials (Blender name → Unity)</summary>
    static void BahceMateryalleri()
    {
        BanyoOdaMateryalleri(); // Oyuncak renkleri, krom, porselen — toy colours, chrome, porcelain
        if (malzHaritasi.ContainsKey("BahceYaprak")) return; // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("BahceYaprak", new Color32(66, 140, 60, 255), 0.25f);
        M("BahceYaprakKoyu", new Color32(40, 104, 46, 255), 0.25f);
        M("BahceYaprakAcik", new Color32(110, 178, 80, 255), 0.25f);
        M("BahceToprak", new Color32(92, 60, 36, 255), 0.05f);
        M("BahceTas", new Color32(160, 160, 154, 255), 0.15f);
        M("BahceYosun", new Color32(104, 136, 64, 255), 0.05f);
        M("BahceTahta", new Color32(170, 120, 72, 255), 0.2f);
        M("BahceTahtaKoyu", new Color32(108, 70, 40, 255), 0.15f);
        M("BahceKiremit", new Color32(170, 62, 48, 255), 0.3f);
        M("BahceDemir", new Color32(40, 40, 44, 255), 0.5f);
        M("BahceTeneke", new Color32(176, 184, 190, 255), 0.75f);
        M("BahcePembe", new Color32(240, 136, 176, 255), 0.35f);
        M("BahceKopek", new Color32(214, 164, 106, 255), 0.2f);
        M("BahceKopekKoyu", new Color32(122, 78, 46, 255), 0.2f);
        M("BahceKedi", new Color32(150, 150, 158, 255), 0.2f);
        M("BahceBaykus", new Color32(140, 98, 62, 255), 0.15f);
        M("BahceBaykusAcik", new Color32(224, 200, 156, 255), 0.15f);
        M("BahceBaykusKoyu", new Color32(88, 58, 36, 255), 0.15f);
        M("BahceGaga", new Color32(240, 170, 52, 255), 0.4f);
        M("BahceSakal", new Color32(246, 246, 240, 255), 0.05f);
        M("BahceTen", new Color32(250, 198, 164, 255), 0.3f);
        M("BahceAycicek", new Color32(250, 200, 36, 255), 0.3f);
        M("BahceAycicekMerkez", new Color32(86, 54, 24, 255), 0.05f);
    }

    /// <summary>Bahçe dokuları: zemin = biçilmiş çim (şeritli), duvar = budanmış çit yaprakları (tek tekrar = 3 m boy).
    /// Garden textures: floor = mown lawn with stripes, wall = clipped hedge leaves (one repeat = 3 m height).</summary>
    static Material BahceDokusu(string ad, float tx, float ty, bool duvar)
    {
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Color c;
                    if (duvar)
                    {
                        // Üst üste binen yaprak öbekleri: üç gürültü katmanı — overlapping leaf clumps: three noise layers
                        float a = TPerlin(x, y, 0.09f, 256, 256), bN = TPerlin(x, y, 0.31f, 256, 256, 40f, 17f);
                        float k = TPerlin(x, y, 0.025f, 256, 256, 7f, 3f);
                        c = Color.Lerp(new Color32(34, 92, 40, 255), new Color32(96, 164, 74, 255), Mathf.Clamp01(a * 0.65f + bN * 0.45f - 0.1f));
                        if (bN > 0.72f) c = Color.Lerp(c, new Color32(140, 196, 96, 255), 0.5f);   // Parlayan yaprak — a glossy leaf
                        if (bN < 0.22f) c *= 0.7f;                                                  // Yaprak arası gölge — shade between leaves
                        c = Color.Lerp(c, c * 0.8f, k * 0.4f);
                    }
                    else
                    {
                        bool serit = (x / 64) % 2 == 0;                                              // Çim biçme şeridi (0,5 m) — mowing stripe
                        c = serit ? new Color32(118, 182, 82, 255) : new Color32(104, 166, 72, 255);
                        float g = TPerlin(x, y, 0.6f, 256, 256);
                        c = Color.Lerp(c, g > 0.5f ? new Color32(142, 200, 98, 255) : new Color32(82, 140, 58, 255), Mathf.Abs(g - 0.5f) * 0.8f);
                        int h = (x * 73856093 ^ y * 19349663) & 1023;
                        if (h < 2) c = new Color32(250, 250, 240, 255);                               // Papatya noktası — a daisy dot
                        else if (h < 3) c = new Color32(250, 214, 70, 255);                           // Sarı çiçek — a yellow flower
                    }
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, duvar ? 0.15f : 0.08f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    const float BahceTavanY = 5f;   // Bahçe "kutusu" yüksekliği: dışarıdaki dev oda görünmesin — garden box height: hides the giant room outside
    const float BahceCitY = 3.6f;   // Çitin boyu; üstü uzak ağaçlar ve gökyüzü — hedge height; above it, distant trees and sky

    /// <summary>Bahçe kabuğu (banyo / oyun odası / çatı katı gibi kapalı): çim zemin, 5 m duvar = 3,6 m budanmış çit + üstünde uzak ağaç
    /// sırası ve gökyüzü (diorama arka planı), bulutlu gökyüzü tavanı, çit tepelerinde yaprak öbekleri. Dışarıdaki dev masa ve lamba görünmez.
    /// Garden shell (closed like the bathroom / playroom / attic): lawn floor, 5 m walls = 3.6 m clipped hedge with a distant tree line and sky
    /// above (a diorama backdrop), a cloudy-sky ceiling, leafy hedge tops. The giant desk and lamp outside are hidden.</summary>
    static void BahceKabuk(Transform t, float cx, float genislik = 52f)
    {
        float yari = genislik / 2f + 0.5f;   // Yan duvarların merkezi — side wall centres
        BahceMateryalleri();
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            var tr = r.transform;
            var s = tr.localScale;
            if (r.name == "Zemin3D") r.sharedMaterial = BahceDokusu("BahceCim2", s.x / 2f, s.z / 2f, false);
            else if (r.name.StartsWith("Duvar_"))
            {
                Vector3 p = tr.position; p.y = BahceTavanY / 2f; tr.position = p;
                s.y = BahceTavanY; tr.localScale = s;
                r.sharedMaterial = BahceDuvarDokusu(Mathf.Max(s.x, s.z) / 3f);
            }
        }
        // Gökyüzü tavanı: ışıksız, gölge düşürmez (güneş içeri girer); adı "Tavan": kameralar geçmez
        // Sky ceiling: unlit, casts no shadow (sunlight still comes in); named "Tavan" so cameras don't pass through
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, BahceTavanY + 0.15f, 50f), new Vector3(genislik + 2f, 0.3f, 22f), BahceGokDokusu());
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        tavan.AddComponent<GokKaydir>();   // Bulutlar yavaşça kayar — the clouds drift slowly
        // Çit tepeleri (kameraya en yakın ön duvar hariç) — hedge tops (not on the front wall near the camera)
        float ty = BahceCitY - 0.3f;
        float parca = genislik / 3f;
        for (int i = 0; i < 3; i++) CitTepesi(t, new Vector3(cx - parca + parca * i, ty, 60.5f), parca + 0.2f, 0f);
        CitTepesi(t, new Vector3(cx - yari, ty, 50f), 21f, 90f);
        CitTepesi(t, new Vector3(cx + yari, ty, 50f), 21f, 90f);
    }

    /// <summary>Duvar: alt 3,6 m çit yaprağı, üstünde ağaç sırası ve gökyüzü; tek dikey tekrar = 5 m (doku 256 x 427 ≈ 3 m x 5 m).
    /// Wall: 3.6 m of hedge leaves below, a tree line and sky above; one vertical repeat = 5 m (texture 256 x 427 ≈ 3 m x 5 m).</summary>
    static Material BahceDuvarDokusu(float tx)
    {
        const string ad = "BahceCitGok2";   // 2: dikişsiz sürüm — seamless version
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int w = 256, h = 427;
            int citUst = Mathf.RoundToInt(h * BahceCitY / BahceTavanY);
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    float a = TPerlin(x, y, 0.09f, w, 0), bN = TPerlin(x, y, 0.31f, w, 0, 40f, 17f);   // Yatayda dikişsiz — seamless horizontally
                    if (y < citUst)
                    {
                        c = Color.Lerp(new Color32(34, 92, 40, 255), new Color32(96, 164, 74, 255), Mathf.Clamp01(a * 0.65f + bN * 0.45f - 0.1f));
                        if (bN > 0.72f) c = Color.Lerp(c, new Color32(140, 196, 96, 255), 0.5f);
                        if (bN < 0.22f) c *= 0.7f;
                    }
                    else
                    {
                        float v = (y - citUst) / (float)(h - citUst);                           // 0 çit üstü, 1 tavan — 0 hedge top, 1 ceiling
                        c = Color.Lerp(new Color32(196, 228, 246, 255), new Color32(120, 184, 236, 255), v);
                        // Uzak ağaç sırası: yuvarlak tepeler, sisli yeşil — distant tree line: round crowns, hazy green
                        float tepe = 22f + 14f * Mathf.Abs(Mathf.Sin(x * Mathf.PI / 64f)) + 6f * Mathf.Sin(x * Mathf.PI * 2f * 9f / w) + TPerlin(x, 0, 0.08f, w, 0, 0f, 3f) * 10f;
                        // Ağaç tepesinin kenarı yumuşak (testere dişi olmasın); bulut yok: bulutlar tavanda kayar
                        // Soft edge on the tree crowns (no saw teeth); no clouds here: the clouds drift on the ceiling
                        Color agac = Color.Lerp(new Color32(92, 150, 104, 255), new Color32(130, 178, 140, 255), (y - citUst) / tepe * 0.6f + bN * 0.3f);
                        c = Color.Lerp(agac, c, Mathf.Clamp01((y - citUst) - tepe + 0.5f));
                    }
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.npotScale = UnityEditor.TextureImporterNPOTScale.None; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10), Color.white, false, 0.1f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, 1f)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, 1f);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Tavan: açık mavi gök, yumuşak beyaz bulutlar (ışıksız: hep aydınlık) — Ceiling: pale blue sky with soft clouds (unlit: always bright)</summary>
    static Material BahceGokDokusu()
    {
        const string ad = "BahceGok2";   // 2: dikişsiz sürüm — seamless version
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float b = TPerlin(x, y, 0.03f, n, n) * 0.7f + TPerlin(x, y, 0.09f, n, n, 7f, 3f) * 0.3f;
                    Color c = Color.Lerp(new Color32(126, 188, 238, 255), Color.white, Mathf.Clamp01((b - 0.5f) * 3f));
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad, Color.white, true);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(4f, 2f)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(4f, 2f);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Dikişsiz Perlin: dokunun karşı kenarlarıyla harmanlanır, tekrar eden dokuda çizgi kalmaz (pw/ph = 0: o yönde dikişsiz değil).
    /// Seamless Perlin: blended with the opposite edges so a repeating texture shows no lines (pw/ph = 0: not seamless along that axis).</summary>
    static float TPerlin(float x, float y, float f, int pw, int ph, float ox = 0f, float oy = 0f)
    {
        float P(float a, float b) => Mathf.PerlinNoise(ox + a * f, oy + b * f);
        float u = pw > 0 ? x / pw : 0f, v = ph > 0 ? y / ph : 0f;
        float ust = Mathf.Lerp(P(x, y), P(x - pw, y), u), alt = Mathf.Lerp(P(x, y - ph), P(x - pw, y - ph), u);
        return Mathf.Lerp(ust, alt, v);
    }

    static void CitTepesi(Transform t, Vector3 konum, float uzunluk, float yaw)
    {
        var k = DuvarKok(t, "CitTepesi", konum, 0f);
        var m = Model("Bahce_AlcakCit", k, Vector3.zero, new Vector3(uzunluk, 0.62f, 1.3f), d3, false);
        k.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (m != null) foreach (var rd in m.GetComponentsInChildren<Renderer>()) rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    /// <summary>13. bölüm (Sessiz) bahçesi ve sayfası; BolumSessiz() en sonda çağırır.
    /// Level 13 (Quiet) garden and page; called at the end of BolumSessiz().</summary>
    static void SessizBahce(Bolum b, GameObject bekci, Transform kapakSol, Transform kapakSag)
    {
        var t = b.transform;
        const float cx = 2620f;
        BahceMateryalleri();
        BahceKabuk(t, cx);

        // Alçak duvar → şimşir çit (çarpışma kutusu aynı kalır) — the low wall becomes a boxwood hedge (same collider)
        var alcak = t.Find("AlcakDuvar");
        if (alcak != null)
        {
            var k = DuvarKok(t, "AlcakCit", new Vector3(alcak.position.x, 0f, alcak.position.z), 0f);
            if (Model("Bahce_AlcakCit", k, Vector3.zero, new Vector3(16.2f, 1.08f, 1.25f), d3, false) != null)
                alcak.GetComponent<Renderer>().enabled = false;
            k.rotation = Quaternion.Euler(0f, 90f, 0f);
        }

        // Arka duvar (soldan sağa): kulübe ve köpek, lale tarhı, cüce, pano (gürültü ölçeği) ve altında tarh, rüzgâr çanı, geçit, bank ve kedi, baykuş yuvası
        // Back wall (left to right): kennel and dog, tulip bed, gnome, notice board (noise meter) with a bed below, wind chime, passage, bench and cat, owl house
        Oyuncak(t, "Bahce_KopekKulubesi", new Vector3(2596.6f, 0f, 57.6f), 1.84f, 135f);
        Oyuncak(t, "Bahce_Kopek", new Vector3(2598.3f, 0f, 55.9f), 1.393f, 135f);
        var kopek = t.GetChild(t.childCount - 1);   // Oyuncak kökü: bekçi uyanınca zıplar — the toy root: jumps when the guard wakes
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2602.2f, 0f, 59.35f), 1.015f, 180f);
        Oyuncak(t, "Bahce_Cuce", new Vector3(2605.1f, 0f, 59.3f), 1.085f * 1.3f, 180f);
        Model("Bahce_Pano", DuvarKok(t, "Pano", new Vector3(2610f, 1.12f, 59.97f), 180f), Vector3.zero, new Vector3(0f, 1.732f, 0f), d3);
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2610f, 0f, 59.35f), 1.015f, 180f);
        Oyuncak(t, "Bahce_RuzgarCani", new Vector3(2616.6f, 0f, 59.2f), 2.205f, 180f);
        Oyuncak(t, "Bahce_Bank", new Vector3(2628f, 0f, 59.1f), 0.955f * 1.15f, 180f);
        Oyuncak(t, "Bahce_BaykusEvi", new Vector3(2633.5f, 0f, 59.2f), 2.333f, 180f);
        Oyuncak(t, "Bahce_ElArabasi", new Vector3(2643.4f, 0f, 57.7f), 1.176f, 235f);
        // Yanlar ve ön: ayçiçekleri, teneke sulama kabı, üçüncü tarh — sides and front: sunflowers, tin watering can, a third bed
        Oyuncak(t, "Bahce_Aycicegi", new Vector3(2595.1f, 0f, 42.4f), 2.851f, 90f);
        Oyuncak(t, "Bahce_Aycicegi", new Vector3(2645.1f, 0f, 50.6f), 2.851f * 0.9f, -90f);
        Oyuncak(t, "Bahce_SulamaKovasi", new Vector3(2624.6f, 0f, 41.3f), 0.536f * 1.4f, 200f);
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2632f, 0f, 40.62f), 1.015f, 0f);
        // Basamak taşları: başlangıçtan geçide, oradan plakaya (çarpışmasız) — stepping stones: start → passage → plate (no collision)
        Vector2[] taslar =
        {
            new Vector2(2603f, 49.5f), new Vector2(2606f, 51.5f), new Vector2(2609f, 53.4f), new Vector2(2612f, 55f), new Vector2(2615f, 56.6f), new Vector2(2618f, 57.8f),
            new Vector2(2621f, 58.2f), new Vector2(2624f, 57.4f), new Vector2(2627f, 56.4f), new Vector2(2630f, 55.2f), new Vector2(2633f, 54f), new Vector2(2635.6f, 53.4f),
        };
        for (int i = 0; i < taslar.Length; i++)
            Model("Bahce_BasamakTas", DuvarKok(t, "BasamakTas_" + (i + 1), new Vector3(taslar[i].x, 0.001f, taslar[i].y), i * 47f), Vector3.zero, new Vector3(0f, 0.067f * 1.3f, 0f), d3);

        // ---- 2D: bekçi dalda uyuyan baykuş; arkada ağaç — guard is an owl asleep on a branch; a tree behind
        if (bekci == null) return;
        var bp = bekci.transform.position; bp.z = 1.25f; bekci.transform.position = bp;   // Dalın önüne otursun — sit in front of the branch
        var govde = bekci.transform.Find("Govde");
        if (Model("Bahce2D_Baykus", bekci.transform, Vector3.zero, new Vector3(0f, 3.345f, 0f), d2) != null && govde != null)
            govde.GetComponent<Renderer>().enabled = false;
        var mBaykusGoz = Mat("2D_BaykusGoz", new Color32(255, 196, 48, 255), true);       // Baykuş gözü sarı — owl eyes are amber
        foreach (Transform c in bekci.transform)
            if (c.name == "Goz") c.GetComponent<Renderer>().sharedMaterial = mBaykusGoz;
        foreach (var kapak in new[] { kapakSol, kapakSag })
        {
            if (kapak == null) continue;
            var m = Model("Bahce2D_GozKapagi", kapak, Vector3.zero, new Vector3(1.08f, 0.976f, 0.092f), d2, false);
            if (m != null) kapak.GetComponent<Renderer>().enabled = false;
        }
        var agac = Model("Bahce2D_Agac", t, new Vector3(2635f, -1f, 1.6f), new Vector3(0f, 13.427f, 0f), d2);
        if (agac != null) foreach (var rd in agac.GetComponentsInChildren<Renderer>()) rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // Bekçi uyanınca: baykuş sarsılır, köpek zıplar, iki dünyada da uyarı yazısı — when the guard wakes: the owl shakes, the dog jumps, a shout in both worlds
        var sb = b.GetComponent<SessizBekci>();
        if (sb == null) return;
        sb.Sallanan2D = bekci.transform;
        sb.Sallanan3D = kopek;
        sb.Uyari2D = UyariYazisi(t, "HUU HUU!", new Vector3(bp.x, bp.y + 3.0f, 0.1f), 0.09f, d2, Quaternion.identity);
        // Odada köpeğin üstünde, kameraya dönük (yaw 180) — in the room above the dog, facing the camera
        sb.Uyari3D = UyariYazisi(t, "HAV HAV!", kopek.position + new Vector3(0.6f, 2.0f, -0.4f), 0.06f, d3, Quaternion.identity);
    }

    /// <summary>Uyanınca çıkan büyük kırmızı yazı; ölçeği SessizBekci titretir (kök ölçeği 1) — The big red shout on waking; SessizBekci pulses its scale (root scale 1)</summary>
    static GameObject UyariYazisi(Transform t, string yazi, Vector3 konum, float boyut, int katman, Quaternion donus)
    {
        var kok = new GameObject("Uyari_" + yazi);
        kok.layer = katman;
        kok.transform.SetParent(t, false);
        kok.transform.SetPositionAndRotation(konum, donus);
        Tabela(kok.transform, yazi, konum, donus, boyut, new Color32(220, 40, 40, 255), katman);
        kok.SetActive(false);
        return kok;
    }
}
