// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CatiKati.cs
// Mekanik: Çatı Katı dünyası (#47): kendine özel üç bölüm — çatı penceresi (No 29, x 6200), eski
//          sandık (No 30, x 6400), ip makarası (No 31, x 6600).
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çatı Katı dünyası (#47): kendine özel üç bölüm — çatı penceresi (No 29, x 6200), eski sandık (No 30, x 6400), ip makarası (No 31, x 6600).
// Attic world (#47): three levels of its own — skylight (No 29, x 6200), old chest (No 30, x 6400), rope reel (No 31, x 6600).

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    const float CatiX0 = 6180f, CatiX1 = 6942f;   // 6796-6840: daktilo (#42), 6876-6926: slayt makinesi (#45) — typewriter, slide projector

    static Material mCatiIsik2D, mCatiIsik3D, mCatiIsikHuzme, mCatiIp2D, mCatiKiris2D;

    static void CatiMateryalleri()
    {
        if (mCatiIsik2D != null && malzHaritasi.ContainsKey("CatiTahta")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        // Blender modelindeki malzeme adları — Material names in the Blender models
        malzHaritasi["CatiAhsapKoyu"] = Mat("3D_CatiAhsapKoyu", new Color32(92, 56, 32, 255), false, 0.3f);
        malzHaritasi["CatiAhsapAcik"] = Mat("3D_CatiAhsapAcik", new Color32(170, 122, 78, 255), false, 0.35f);
        malzHaritasi["CatiTahta"] = Mat("3D_CatiTahta", new Color32(236, 190, 110, 255), false, 0.25f);
        malzHaritasi["CatiCam"] = Mat("3D_CatiCam", new Color32(180, 214, 236, 255), false, 0.95f);
        malzHaritasi["CatiMetal"] = Mat("3D_CatiMetal", new Color32(62, 62, 68, 255), false, 0.6f);
        malzHaritasi["CatiPirinc"] = Mat("3D_CatiPirinc", new Color32(206, 156, 70, 255), false, 0.7f);
        malzHaritasi["CatiKarton"] = Mat("3D_CatiKarton", new Color32(190, 146, 96, 255), false, 0.1f);
        malzHaritasi["CatiBant"] = Mat("3D_CatiBant", new Color32(222, 204, 150, 255), false, 0.5f);
        malzHaritasi["CatiDeri"] = Mat("3D_CatiDeri", new Color32(128, 62, 40, 255), false, 0.45f);
        malzHaritasi["CatiKitap1"] = Mat("3D_CatiKitap1", new Color32(166, 44, 44, 255), false, 0.35f);
        malzHaritasi["CatiKitap2"] = Mat("3D_CatiKitap2", new Color32(50, 110, 74, 255), false, 0.35f);
        malzHaritasi["CatiKitap3"] = Mat("3D_CatiKitap3", new Color32(52, 74, 140, 255), false, 0.35f);
        malzHaritasi["CatiSayfa"] = Mat("3D_CatiSayfa", new Color32(240, 226, 192, 255), false, 0.2f);
        malzHaritasi["CatiIp"] = Mat("3D_CatiIp", new Color32(206, 176, 122, 255), false, 0.05f);
        malzHaritasi["CatiOrtu"] = Mat("3D_CatiOrtu", new Color32(234, 230, 216, 255), false, 0.1f);
        malzHaritasi["CatiKumas"] = Mat("3D_CatiKumas", new Color32(160, 48, 52, 255), false, 0.15f);
        malzHaritasi["CatiAmpul"] = Mat("2D_CatiAmpul", new Color32(255, 226, 140, 255), true);
        mCatiIsik2D = SaydamMat("2D_CatiIsik", new Color32(255, 228, 150, 255), 0.3f);
        mCatiIsik3D = SaydamMat("3D_CatiIsik", new Color32(255, 228, 150, 255), 0.4f);
        mCatiIsikHuzme = SaydamMat("3D_CatiIsikHuzme", new Color32(255, 236, 180, 255), 0.12f);
        mCatiIp2D = Mat("2D_CatiIp", new Color32(206, 176, 122, 255), true);
        mCatiKiris2D = Mat("2D_CatiKiris", new Color32(92, 56, 32, 255), true);
    }

    /// <summary>Odaya döndürülmüş, ölçekli model kökü ekler (ön yüzü kameraya, yani -Z'ye bakar) — Adds a turned, scaled model root (front faces -Z)</summary>
    static Transform CatiModelKoku(Transform t, string ad, Vector3 konum, float k, out Transform ic)
    {
        var kok = new GameObject(ad);
        kok.layer = d3;
        kok.transform.SetParent(t, false);
        kok.transform.position = konum;
        ic = new GameObject("Model").transform;
        ic.SetParent(kok.transform, false);
        ic.localRotation = Quaternion.Euler(0f, 180f, 0f);
        ic.localScale = Vector3.one * k;
        ic.gameObject.layer = d3;
        return kok.transform;
    }

    /// <summary>Sayfada döndürülmüş model (ön yüzü kameraya bakar) — Model on the page turned to face the camera</summary>
    static GameObject SayfaModeli(string dosya, Transform ebeveyn, Vector3 yerel, Vector3 boyut, bool tekduze = true)
    {
        var m = Model(dosya, ebeveyn, yerel, boyut, d2, tekduze);
        if (m != null) m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        return m;
    }

    /// <summary>Çatı katı odası: eğik çatı (mertekler, mahya, alınlar), tahta zemin ve duvarlar, sarı ampuller, eşyalar ve örümcek ağları.
    /// Attic room: sloped roof (rafters, ridge, gables), plank floor and walls, warm bulbs, clutter and cobwebs.</summary>
    static Transform CatiOdaSusleri(Transform t, float x0, bool pencereli = false)
    {
        float cx = x0 + 22f;
        // Çatı: Blender modeli oda boyunda (45 x 22 m, saçak 2,9 m, mahya 8 m), ölçek 1 — Roof: Blender model at room size, scale 1
        var cati = new GameObject("Cati").transform;
        cati.SetParent(t, false); cati.position = new Vector3(cx, 0f, 50f); cati.gameObject.layer = d3;
        if (Model(pencereli ? "Cati_CatisiPencereli" : "Cati_Catisi", cati, Vector3.zero, new Vector3(0f, 5.554f, 0f), d3) == null)
            foreach (float sz in new[] { -1f, 1f })
                Primitif(PrimitiveType.Cube, cati, "Egim", new Vector3(0f, 5.45f, sz * 5.5f), new Vector3(45f, 0.2f, 12.1f), malzHaritasi["CatiAhsapAcik"], d3)
                    .transform.localRotation = Quaternion.Euler(sz * 24.88f, 0f, 0f);
        // Kamera çatıdan dışarı çıkmasın: iki eğik çarpıştırıcı — Keep the camera inside: two sloped colliders
        foreach (float sz in new[] { -1f, 1f })
        {
            var e = new GameObject("CatiCarpisma");
            e.layer = d3;
            e.transform.SetParent(cati, false);
            e.transform.localPosition = new Vector3(0f, 5.5f, sz * 5.55f);
            e.transform.localRotation = Quaternion.Euler(sz * 24.88f, 0f, 0f);
            e.AddComponent<BoxCollider>().size = new Vector3(46f, 0.3f, 12.4f);
        }
        // Alın duvarları (duvarın üstündeki üçgen) da kamerayı tutsun — The gables (triangle above the end walls) stop the camera too
        foreach (float sx in new[] { -1f, 1f })
        {
            var e = new GameObject("CatiAlin");
            e.layer = d3;
            e.transform.SetParent(cati, false);
            e.transform.localPosition = new Vector3(sx * 22.4f, 5.5f, 0f);
            e.AddComponent<BoxCollider>().size = new Vector3(0.4f, 5f, 22f);
        }
        // Tahta zemin ve tahta duvarlar — Plank floor and plank walls
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            if (r.name == "Zemin3D") r.sharedMaterial = CatiDokulu("Zemin", 11f, 5f, false);
            else if (r.name.StartsWith("Duvar_"))
            {
                var ls = r.transform.lossyScale;
                r.sharedMaterial = CatiDokulu("Duvar", Mathf.Max(ls.x, ls.z) / 4f, ls.y / 4f, true);
            }
        }
        // Sıcak ampuller (güneşi çatı kestiği için oda bunlarla aydınlanır) — Warm bulbs (the roof blocks the sun, so these light the room)
        for (int i = 0; i < 3; i++)
        {
            var a = new GameObject("Ampul").transform;
            a.SetParent(t, false); a.position = new Vector3(x0 + 10f + 12f * i, 7.6f, 50f); a.gameObject.layer = d3;
            Model("Cati_Ampul", a, Vector3.zero, new Vector3(0f, 1.565f, 0f), d3);
            var lg = new GameObject("Isik").AddComponent<Light>();
            lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(0f, -1.6f, 0f);
            lg.type = LightType.Point; lg.color = new Color32(255, 204, 140, 255);
            lg.range = 20f; lg.intensity = 3.5f; lg.shadows = LightShadows.None;
        }
        // Eşyalar (çarpışmalı) — Clutter (with collision)
        Oyuncak(t, "Cati_Lamba", new Vector3(x0 + 1.5f, 0f, 58.6f), 2.3f, 0f);
        Oyuncak(t, "Cati_Ortu", new Vector3(x0 + 30f, 0f, 57.6f), 1.6f, 160f);
        Oyuncak(t, "Cati_Ortu", new Vector3(x0 + 7f, 0f, 41.6f), 1.5f, 20f);
        Oyuncak(t, "Cati_Kutu", new Vector3(x0 + 36f, 0f, 58.4f), 1.1f, 8f);
        Oyuncak(t, "Cati_Bavul", new Vector3(x0 + 36.2f, 1.1f, 58.4f), 0.4f, -6f);
        Oyuncak(t, "Cati_Kutu", new Vector3(x0 + 38.6f, 0f, 58.6f), 1.4f, -4f);
        Oyuncak(t, "Cati_Kutu", new Vector3(x0 + 38.5f, 1.4f, 58.5f), 0.9f, 15f);
        Oyuncak(t, "Cati_Kutu", new Vector3(x0 + 28f, 0f, 41.5f), 1.2f, -10f);
        Oyuncak(t, "Cati_Kitaplar", new Vector3(x0 + 28.1f, 1.2f, 41.5f), 0.6f, 25f);
        Oyuncak(t, "Cati_Kitaplar", new Vector3(x0 + 24f, 0f, 42.2f), 0.7f, 20f);
        Oyuncak(t, "Cati_Bavul", new Vector3(x0 + 13f, 0f, 41.6f), 0.45f, 80f);
        Oyuncak(t, "Cati_Hali", new Vector3(x0 + 22f, 0f, 49f), 0.04f, 8f);
        // Köşelerde örümcek ağları (saçağın altında) — Cobwebs in the corners (under the eaves)
        (float x, float z, float yaw)[] koseler = { (x0 + 44f, 60f, 0f), (x0 + 44f, 40f, 90f), (x0, 60f, -90f), (x0, 40f, 180f) };
        foreach (var k in koseler)
        {
            var o = new GameObject("OrumcekAgi").transform;
            o.SetParent(t, false); o.position = new Vector3(k.x, 2.75f, k.z); o.rotation = Quaternion.Euler(0f, k.yaw, 0f); o.gameObject.layer = d3;
            Model("Cati_Orumcek", o, Vector3.zero, new Vector3(0f, 0.482f * 1.8f, 0f), d3);
        }
        return cati;
    }

    /// <summary>Çatı katı tahta dokusu: zeminde yatay döşeme, duvarda dikey lambri — Attic plank texture: floorboards or vertical panelling</summary>
    static Material CatiDokulu(string ad, float tx, float ty, bool dikey)
    {
        string dosya = "CatiTahta_" + ad;
        string yol = MatKlasor + "/" + dosya + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            Color acik = dikey ? new Color32(176, 146, 112, 255) : new Color32(150, 108, 72, 255);
            Color koyu = dikey ? new Color32(132, 104, 76, 255) : new Color32(104, 72, 46, 255);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int u = dikey ? x : y, v = dikey ? y : x;      // u: tahtaya dik, v: boyunca — across / along the board
                    int tahta = u / 32;
                    bool derz = u % 32 < 2 || ((v + tahta * 97) % 256 < 2);
                    float damar = 0.5f + 0.5f * Mathf.Sin(v * 0.05f + tahta * 1.7f + Mathf.Sin(u * 0.3f) * 1.5f);
                    Color c = Color.Lerp(koyu, acik, 0.55f + 0.25f * damar + (tahta % 3 - 1) * 0.08f);
                    tex.SetPixel(x, y, derz ? koyu * 0.7f : c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + dosya + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, 0.2f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku;
        m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    // 30. bölüm: Çatı Penceresi (No 29, x 6200) — Level 30: Skylight
    static void BolumPencere()
    {
        CatiMateryalleri();
        var b = YeniBolum(29, "Çatı Penceresi",
            "BEDEN odadaki çatı penceresinin kolunu sol tık basılı tutarak çevirsin: pencere açıldıkça içeri giren ışık sayfada ileri kayar. Karanlıktaki tahtalar sadece ışığın altındayken sağlam. Her yeni basışta kol ters döner; KAFA \"biraz daha\", \"dur\" diye yön versin.",
            new Vector3(6198f, 1.2f, 0f), true, new Vector3(6199f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f; // gölge yok — no shadow

        // 2D: başlangıç | ışıkta sağlamlaşan altı tahta (çukurun üstünde) | çıkış — start | six planks solid in the light (over a pit) | exit
        Kutu2D(t, "Zemin_Bas", 6200.5f, -2f, 9f, 4f, mKagitZemin);       // 6196 .. 6205
        Kutu2D(t, "Zemin_Son", 6237f, -2f, 10f, 4f, mKagitZemin);        // 6232 .. 6242
        Cikis(b, 6238.5f, out GameObject _);
        KalemYasakAlan(t, 6196f, 6244f, -12f, 22f);                       // Kalemle köprü kurulmasın — No pen bridges
        Tabela(t, "Tahtalar sadece ışıkta sağlam:\nBEDEN pencereyi açsın", new Vector3(6199.5f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        float[] px = { 6208f, 6212.2f, 6216.4f, 6220.6f, 6224.8f, 6229f };
        float[] py = { 0f, 0.8f, 1.6f, 1.6f, 0.8f, 0f };
        var cs = new Collider2D[px.Length];
        var rs = new System.Collections.Generic.List<Renderer>();
        for (int i = 0; i < px.Length; i++)
        {
            var p = new GameObject("IsikTahtasi_" + (i + 1));
            p.layer = d2;
            p.transform.SetParent(t, false);
            p.transform.position = new Vector3(px[i], py[i] - 0.2f, 0f);
            var c = p.AddComponent<BoxCollider2D>();
            c.size = new Vector2(2.4f, 0.4f);
            cs[i] = c;
            var m = SayfaModeli("Cati_Tahta", p.transform, new Vector3(0f, 0.2f, 0f), new Vector3(0f, 0.4f, 0f));
            if (m == null) m = Primitif(PrimitiveType.Cube, p.transform, "Tahta", Vector3.zero, new Vector3(2.4f, 0.4f, 0.9f), malzHaritasi["CatiTahta"], d2);
            rs.AddRange(m.GetComponentsInChildren<Renderer>());
        }
        // Işık hüzmesi: sayfanın tepesinden aşağı, saydam — Light shaft: from the top of the page down, transparent
        var isik = Primitif(PrimitiveType.Quad, t, "IsikHuzmesi", new Vector3(6203f, 6f, 1.5f), new Vector3(6.4f, 24f, 1f), mCatiIsik2D, d2);
        isik.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var pa = b.gameObject.AddComponent<PencereAlani>();
        pa.Bolum = b;
        pa.Isik = isik.transform; pa.IsikX0 = 6203f; pa.IsikX1 = 6231f; pa.IsikYariGenislik = 3.2f;
        pa.Platformlar = cs; pa.PlatformGorselleri = rs.ToArray();
        pa.Hiz = 0.12f;

        // 3D: oda; çatı penceresi çatının eğiminde (Blender), tavandan sarkan kollu çubukla açılır; ışık hüzmesi yere düşer
        // room; the skylight sits in the roof slope (Blender) and opens with a crank pole hanging from the ceiling; a light shaft falls to the floor
        Oda3D(t, new Vector3(6218f, 0f, 50f), new Vector2(44f, 20f));
        var cati = CatiOdaSusleri(t, 6196f, true);
        var kanat = new GameObject("Kanat").transform;            // Menteşe: Blender (0, -6,328, 5,176) → Unity (0, 5,176, 6,328) — Hinge
        kanat.SetParent(cati, false); kanat.localPosition = new Vector3(0f, 5.1764f, 6.3278f); kanat.gameObject.layer = d3;
        if (Model("Cati_CatiKanat", kanat, Vector3.zero, new Vector3(0f, 0.844f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, kanat, "Kanat", new Vector3(0f, -0.4f, 0.8f), new Vector3(1.9f, 0.08f, 1.7f), malzHaritasi["CatiCam"], d3);
        var cubuk = new GameObject("PencereCubugu").transform;    // Çubuğun alt ucu (1 m) — bottom of the pole
        cubuk.SetParent(t, false); cubuk.position = new Vector3(6218f, 0f, 57.61f); cubuk.gameObject.layer = d3;
        if (Model("Cati_PencereCubuk", cubuk, new Vector3(0f, 1f, 0f), new Vector3(0f, 3.33f, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, cubuk, "Cubuk", new Vector3(0f, 2.6f, 0f), new Vector3(0.06f, 1.6f, 0.06f), malzHaritasi["CatiMetal"], d3);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(cubuk, false); kol.localPosition = new Vector3(0f, 1f, 0f); kol.gameObject.layer = d3;
        Model("Cati_CubukKol", kol, Vector3.zero, new Vector3(0f, 0.24f, 0f), d3);
        var pc = cubuk.gameObject.AddComponent<BoxCollider>();
        pc.center = new Vector3(0f, 1.4f, 0f); pc.size = new Vector3(1.0f, 2.2f, 1.0f);
        cubuk.gameObject.AddComponent<PencereAleti>().Alan = pa;
        // Yerdeki ışık lekesi ve pencereden ona uzanan hüzme (gerçek spot ışığıyla) — Floor patch and the shaft from the window (with a real spot light)
        var leke = Primitif(PrimitiveType.Cylinder, t, "IsikLekesi", new Vector3(6204f, 0.02f, 53f), new Vector3(4.4f, 0.005f, 3.2f), mCatiIsik3D, d3);
        leke.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var huzme = new GameObject("IsikHuzmesi").transform;
        huzme.SetParent(t, false); huzme.position = new Vector3(6218f, 4.72f, 57.07f); huzme.gameObject.layer = d3;
        var govde = Primitif(PrimitiveType.Cube, huzme, "Govde", new Vector3(0f, 0f, 3f), new Vector3(1.7f, 1.5f, 6f), mCatiIsikHuzme, d3);
        govde.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var spot = new GameObject("Gunes").AddComponent<Light>();
        spot.transform.SetParent(huzme, false);
        spot.type = LightType.Spot; spot.color = new Color32(255, 232, 170, 255);
        spot.range = 14f; spot.spotAngle = 34f; spot.intensity = 9f; spot.shadows = LightShadows.None;
        pa.Kanat = kanat; pa.KanatAciAcik = 60f; pa.Kol = kol;
        pa.OdaIsigi = leke.transform; pa.OdaIsikX0 = 6204f; pa.OdaIsikX1 = 6232f;
        pa.Huzme = huzme; pa.HuzmeGovde = govde.transform;
        pa.Merkez = cubuk;
        Tabela(t, "ÇATI PENCERESİ: kolu sol tık basılı tutup çevir\nher basış yön değiştirir", new Vector3(6218f, 0.15f, 55.6f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        Cikis3D(b, new Vector3(6236f, 0f, 44f));
    }

    // 31. bölüm: Eski Sandık (No 30, x 6400) — Level 31: Old Chest
    static void BolumSandik()
    {
        CatiMateryalleri();
        var b = YeniBolum(30, "Eski Sandık",
            "BEDEN sandığın kapağını açıp içindeki eşyalardan birine tıklasın: o eşya sayfaya düşer. Kutu basamak, bavul köprü, kitap yığını yüksek basamak olur. Sayfada aynı anda tek eşya durur; yenisi gelince eskisi kaybolur. KAFA sırayı söylesin.",
            new Vector3(6398f, 1.2f, 0f), true, new Vector3(6399f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: zemin | 3 m raf | 7 m boşluk | 3 m raf | 6 m yüksek çıkış — floor | 3 m shelf | 7 m gap | 3 m shelf | 6 m high exit
        Kutu2D(t, "Zemin_Bas", 6401.5f, -2f, 11f, 4f, mKagitZemin);      // 6396 .. 6407, üstü 0
        Kutu2D(t, "Zemin_Raf1", 6410f, -1f, 6f, 8f, mKagitZemin);        // 6407 .. 6413, üstü 3
        Kutu2D(t, "Zemin_Raf2", 6423f, -1f, 6f, 8f, mKagitZemin);        // 6420 .. 6426, üstü 3
        Kutu2D(t, "Zemin_Son", 6432f, 0.5f, 12f, 11f, mKagitZemin);      // 6426 .. 6438, üstü 6
        Cikis(b, 6434f, 6f, out GameObject _);
        KalemYasakAlan(t, 6396f, 6440f, -12f, 22f);
        Tabela(t, "BEDEN sandıktan eşya atsın:\nsayfada tek eşya durur", new Vector3(6399f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);

        // Sayfadaki eşyalar: kök altta ortada, kinematik — Page items: root at the bottom centre, kinematic
        string[] modeller = { "Cati_Kutu", "Cati_Bavul", "Cati_Kitaplar" };
        Vector2[] yerler = { new Vector2(6405.6f, 0f), new Vector2(6416.5f, 3f), new Vector2(6424.6f, 3f) };
        Vector2[] boylar = { new Vector2(1.8f, 1.8f), new Vector2(8f, 0.7f), new Vector2(1.6f, 1.8f) };
        var esyalar = new Rigidbody2D[3];
        for (int i = 0; i < 3; i++)
        {
            var e = new GameObject("SandikEsyasi_" + SandikAlani.EsyaAdlari[i]);
            e.layer = d2;
            e.transform.SetParent(t, false);
            e.transform.position = new Vector3(yerler[i].x, yerler[i].y, 0f);
            var c = e.AddComponent<BoxCollider2D>();
            c.offset = new Vector2(0f, boylar[i].y / 2f); c.size = boylar[i];
            var rb = e.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            e.AddComponent<GolgePlatform>();
            if (SayfaModeli(modeller[i], e.transform, Vector3.zero, new Vector3(boylar[i].x, boylar[i].y, 1.2f), false) == null)
                Primitif(PrimitiveType.Cube, e.transform, "Esya", new Vector3(0f, boylar[i].y / 2f, 0f), new Vector3(boylar[i].x, boylar[i].y, 1.2f), malzHaritasi["CatiKarton"], d2);
            esyalar[i] = rb;
        }
        var sa = b.gameObject.AddComponent<SandikAlani>();
        sa.Bolum = b; sa.SayfaEsyalari = esyalar; sa.Yerler = yerler;
        sa.DusmeYuksekligi = 6f; sa.DusmeSuresi = 0.55f;

        // 3D: oda; sandık (Blender), kapağı menteşesinden açılır, içinde üç eşya — room; chest whose lid opens on its hinge, three items inside
        Oda3D(t, new Vector3(6418f, 0f, 50f), new Vector2(44f, 20f));
        const float k = 1.3f;
        var kok = CatiModelKoku(t, "Sandik", new Vector3(6414f, 0f, 57.6f), k, out Transform ic);
        if (Model("Cati_SandikGovde", ic, Vector3.zero, new Vector3(0f, 0.77f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, ic, "Govde", new Vector3(0f, 0.375f, 0f), new Vector3(1.6f, 0.75f, 0.9f), malzHaritasi["CatiAhsapKoyu"], d3);
        var govdeC = kok.gameObject.AddComponent<BoxCollider>();   // Engel; tıklanmaz (yedek seçim yakındakini bulur) — Blocker; the fallback picks it up
        govdeC.center = new Vector3(0f, 0.36f * k, 0f); govdeC.size = new Vector3(1.7f * k, 0.72f * k, 0.95f * k);
        var kapak = new GameObject("Kapak").transform;            // Menteşe: Blender (0, 0,45, 0,75) — Hinge
        kapak.SetParent(ic, false); kapak.localPosition = new Vector3(0f, 0.75f, -0.45f); kapak.gameObject.layer = d3;
        if (Model("Cati_SandikKapak", kapak, Vector3.zero, new Vector3(0f, 0.625f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, kapak, "Kapak", new Vector3(0f, 0.1f, 0.45f), new Vector3(1.6f, 0.2f, 0.9f), malzHaritasi["CatiAhsapKoyu"], d3);
        var kc = kapak.gameObject.AddComponent<BoxCollider>();
        kc.center = new Vector3(0f, 0.15f, 0.45f); kc.size = new Vector3(1.65f, 0.35f, 0.95f);
        var ka = kapak.gameObject.AddComponent<SandikAleti>(); ka.Alan = sa; ka.Tur = SandikAlani.Yok;
        // İçerideki eşyalar (Blender'da x: kutu -0,45, bavul 0,15, kitaplar 0,55) — Items inside
        float[] ix = { 0.46f, -0.08f, -0.55f };
        float[] ih = { 0.48f, 0.18f, 0.34f };
        var odaEsya = new Transform[3];
        for (int i = 0; i < 3; i++)
        {
            var e = new GameObject("Icindeki_" + SandikAlani.EsyaAdlari[i]).transform;
            e.SetParent(ic, false); e.localPosition = new Vector3(ix[i], 0.12f, 0f); e.gameObject.layer = d3;
            Model(modeller[i], e, Vector3.zero, new Vector3(0f, ih[i] * k, 0f), d3);
            var ec = e.gameObject.AddComponent<BoxCollider>();
            float g = i == 1 ? 0.6f : i == 0 ? 0.5f : 0.33f;
            ec.center = new Vector3(0f, ih[i] / 2f + 0.05f, 0f); ec.size = new Vector3(g, ih[i] + 0.1f, 0.5f);
            var ea = e.gameObject.AddComponent<SandikAleti>(); ea.Alan = sa; ea.Tur = i;
            odaEsya[i] = e;
        }
        sa.Kapak = kapak; sa.KapakAciAcik = 105f; sa.OdaEsyalari = odaEsya; sa.Merkez = kok;
        Tabela(t, "SANDIK: sol tık kapağı açar\neşyaya sol tık: sayfaya at", new Vector3(6414f, 0.15f, 55.4f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        CatiOdaSusleri(t, 6396f);
        Cikis3D(b, new Vector3(6436f, 0f, 44f));
    }

    // 32. bölüm: İp Makarası (No 31, x 6600) — Level 32: Rope Reel
    static void BolumMakara()
    {
        CatiMateryalleri();
        var b = YeniBolum(31, "İp Makarası",
            "BEDEN makarayı sol tık basılı tutarak sarsın: sol asansör yükselir, sağdaki iner. Bırakınca ağır sağ asansör ipi geri çeker ve yükselir. KAFA önce soldakiyle ortadaki rafa çıksın, sonra sağdaki yanından geçerken üstüne atlasın.",
            new Vector3(6598f, 1.2f, 0f), true, new Vector3(6599f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: başlangıç | A asansörü | 6 m'de asılı raf | B asansörü | 12 m yüksek çıkış — start | lift A | shelf hanging at 6 m | lift B | 12 m high exit
        Kutu2D(t, "Zemin_Bas", 6600.25f, -2f, 8.5f, 4f, mKagitZemin);    // 6596 .. 6604,5
        Kutu2D(t, "Raf", 6611.4f, 5.6f, 3.6f, 0.8f, mKagitZemin);         // 6609,6 .. 6613,2, üstü 6
        Kutu2D(t, "Zemin_Son", 6625.1f, 3.5f, 13.8f, 17f, mKagitZemin);  // 6618,2 .. 6632, üstü 12
        Cikis(b, 6628f, 12f, out GameObject _);
        KalemYasakAlan(t, 6596f, 6634f, -12f, 24f);
        Tabela(t, "BEDEN sararsa sol asansör çıkar,\nbırakırsa sağdaki", new Vector3(6599f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);

        Rigidbody2D Asansor(string ad, float x, float y)
        {
            var go = new GameObject(ad);
            go.layer = d2;
            go.transform.SetParent(t, false);
            go.transform.position = new Vector3(x, y, 0f);
            var c = go.AddComponent<BoxCollider2D>();
            c.offset = new Vector2(0f, -0.15f); c.size = new Vector2(2.6f, 0.3f);
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            if (SayfaModeli("Cati_Asansor", go.transform, Vector3.zero, new Vector3(0f, 2.025f, 0f)) == null)
                Primitif(PrimitiveType.Cube, go.transform, "Palet", new Vector3(0f, -0.15f, 0f), new Vector3(2.6f, 0.3f, 0.9f), malzHaritasi["CatiAhsapAcik"], d2);
            return rb;
        }
        const float ax = 6607f, bx = 6615.6f, kasnakY = 15f;
        var a = Asansor("Asansor_Sol", ax, 0f);
        var bb = Asansor("Asansor_Sag", bx, 12f);
        // Tavan kirişi, iki makara ve aradaki ip — Ceiling beam, two pulleys and the rope between
        var kiris = Primitif(PrimitiveType.Cube, t, "Kiris", new Vector3((ax + bx) / 2f, kasnakY + 1.6f, 0.2f), new Vector3(15f, 0.8f, 1f), mCatiKiris2D, d2);
        var kasnaklar = new Transform[2];
        float[] kx = { ax + 0.5f, bx - 0.5f };   // İpler makaranın kenarından dik iner — ropes drop straight from the rim
        for (int i = 0; i < 2; i++)
        {
            Primitif(PrimitiveType.Cube, t, "Askı", new Vector3(kx[i], kasnakY + 0.6f, 0.3f), new Vector3(0.25f, 1.4f, 0.25f), mCatiKiris2D, d2);
            var kk = new GameObject("Kasnak_" + (i + 1)).transform;
            kk.SetParent(t, false); kk.position = new Vector3(kx[i], kasnakY, -0.1f); kk.gameObject.layer = d2;
            if (Model("Cati_Kasnak", kk, Vector3.zero, new Vector3(0f, 1.1f, 0f), d2) == null)
                Primitif(PrimitiveType.Cylinder, kk, "Kasnak", Vector3.zero, new Vector3(1.1f, 0.08f, 1.1f), malzHaritasi["CatiMetal"], d2).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            kasnaklar[i] = kk;
        }
        Primitif(PrimitiveType.Cube, t, "Ip_Ust", new Vector3((ax + bx) / 2f, kasnakY + 0.5f, -0.1f), new Vector3(bx - ax - 1f, 0.09f, 0.09f), mCatiIp2D, d2);
        var ipA = Primitif(PrimitiveType.Cube, t, "Ip_Sol", new Vector3(ax, 8f, -0.1f), new Vector3(0.09f, 1f, 0.09f), mCatiIp2D, d2);
        var ipB = Primitif(PrimitiveType.Cube, t, "Ip_Sag", new Vector3(bx, 8f, -0.1f), new Vector3(0.09f, 1f, 0.09f), mCatiIp2D, d2);
        kiris.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var ma = b.gameObject.AddComponent<MakaraAlani>();
        ma.Bolum = b;
        ma.AsansorA = a; ma.AX = ax; ma.ATaban = 0f; ma.AYukseklik = 6f;
        ma.AsansorB = bb; ma.BX = bx; ma.BTaban = 3f; ma.BYukseklik = 9f;
        ma.KasnakY = kasnakY; ma.IpA = ipA.transform; ma.IpB = ipB.transform; ma.Kasnaklar = kasnaklar;
        ma.SarmaHizi = 0.2f; ma.GeriHizi = 0.12f;

        // 3D: oda; ip makarası (Blender), tambur dönüyor — room; rope reel with a turning drum
        Oda3D(t, new Vector3(6618f, 0f, 50f), new Vector2(44f, 20f));
        const float k = 1f;
        var kok = CatiModelKoku(t, "Makara", new Vector3(6610.7f, 0f, 58.6f), k, out Transform ic);   // Bir merteğin tam altı: ip mertekteki makaradan geçip duvardaki halkaya girer — right under a rafter: the rope runs over the rafter pulley into the wall ring
        if (Model("Cati_Makara", ic, Vector3.zero, new Vector3(0f, 3.679f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, ic, "Sehpa", new Vector3(0f, 0.5f, 0f), new Vector3(1.3f, 1f, 0.9f), malzHaritasi["CatiAhsapKoyu"], d3);
        var tambur = new GameObject("Tambur").transform;          // Eksen: Blender (0, 0, 1,05) — axis
        tambur.SetParent(ic, false); tambur.localPosition = new Vector3(0f, 1.05f, 0f); tambur.gameObject.layer = d3;
        if (Model("Cati_MakaraTambur", tambur, Vector3.zero, new Vector3(0f, 0.725f * k, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, tambur, "Tambur", Vector3.zero, new Vector3(0.35f, 0.5f, 0.35f), malzHaritasi["CatiAhsapAcik"], d3).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var mc = kok.gameObject.AddComponent<BoxCollider>();
        mc.center = new Vector3(0f, 0.75f * k, 0f); mc.size = new Vector3(1.9f * k, 1.5f * k, 1.0f * k);
        kok.gameObject.AddComponent<MakaraAleti>().Alan = ma;
        ma.Tambur = tambur; ma.Merkez = kok;
        Tabela(t, "MAKARA: sol tık basılı tut\nsar · bırakınca ip geri kayar", new Vector3(6610.7f, 0.15f, 55.7f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        CatiOdaSusleri(t, 6596f);
        Cikis3D(b, new Vector3(6636f, 0f, 44f));
    }

    // Çatı katı dünyası: sadece zemin örtüsü; süsler odaların içinde — Attic world: only the floor cover; the decor is inside the rooms
    static void CatiKati(Transform kok)
    {
        CatiMateryalleri();
        Ortu(kok, "CatiKati", CatiX0, CatiX1, DunyaMat("CatiDosemesi", new Color32(118, 82, 54, 255)));
        // Odaların dışına dev eşya konmaz: çatı penceresinden bakınca sadece gökyüzü görünsün
        // No giant props outside the rooms: through the skylight only the sky should show
    }

    static Color EskiKagit(int x, int y)
    {
        // Koyu, eski kâğıt: tahta damarı gibi yatay çizgiler ve lekeler — Dark old paper: plank-like lines and stains
        Color zemin = new Color32(128, 108, 88, 255), cizgi = new Color32(106, 86, 68, 255);
        int dx = x % 128 - 64, dy = y % 128 - 64;
        bool leke = dx * dx + dy * dy < 140 && (x / 128 + y / 128) % 3 == 0;
        bool damar = y % 32 < 2 || (y % 32 == 16 && x % 64 < 40);
        return damar ? cizgi : leke ? Color.Lerp(zemin, cizgi, 0.5f) : zemin;
    }
}
