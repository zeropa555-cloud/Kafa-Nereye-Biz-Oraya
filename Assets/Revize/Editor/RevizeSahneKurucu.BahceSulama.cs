// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.BahceSulama.cs
// Mekanik: Bahçe dünyası 5. bölümü (#49 Sulama): bahçede dört fasulye tarhı, sayfada dört fasulye
//          sırığı; BEDEN kovayla tarhları sular.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Bahçe dünyası 5. bölümü (#49 Sulama): bahçede dört fasulye tarhı, sayfada dört fasulye sırığı. BEDEN sulama kovasını taşıyıp tarha
// dökünce sırık büyür, yaprağı KAFA'ya platform olur; bir süre sonra solar. Kovada iki dökümlük su var, hortum makarasında dolar.
// Garden world level 5 (#49 Watering): four bean beds in the garden, four beanstalks on the page. When BEDEN carries the can over and pours it on a bed, the stalk
// grows and its leaf becomes a platform for KAFA; after a while it wilts. The can holds two pours and is refilled at the hose reel.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void SulamaMateryalleri()
    {
        KediMateryalleri();   // Bahçe, saksı ve oyuncak renkleri — garden, pot and toy colours
        if (malzHaritasi.ContainsKey("SulamaSap")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("SulamaSap", new Color32(86, 160, 70, 255), 0.25f);
        M("SulamaYaprak", new Color32(120, 196, 88, 255), 0.35f);
        M("SulamaYaprakKoyu", new Color32(62, 128, 56, 255), 0.25f);
        M("SulamaToprak", new Color32(108, 72, 46, 255), 0.05f);
        M("SulamaCerceve", new Color32(150, 100, 62, 255), 0.15f);
        M("SulamaSirik", new Color32(196, 160, 104, 255), 0.1f);
        malzHaritasi["SulamaSuMat"] = SaydamMat("3D_SulamaSu", new Color32(90, 170, 240, 255), 0.75f);
        // Blender fasulye modellerinin malzemeleri (adla eşleşir) — materials of the Blender bean models (matched by name)
        M("SulamaCerceveKoyu", new Color32(92, 59, 33, 255), 0.1f);
        M("SulamaBogum", new Color32(148, 115, 66, 255), 0.15f);
        M("SulamaCicek", new Color32(199, 158, 235, 255), 0.3f);
        M("SulamaCicekAcik", new Color32(247, 237, 252, 255), 0.3f);
        M("SulamaBakla", new Color32(148, 209, 92, 255), 0.4f);
        M("SulamaTas", new Color32(133, 128, 120, 255), 0.1f);
        M("SulamaIp", new Color32(219, 194, 140, 255), 0.05f);
        M("SulamaDemir", new Color32(82, 84, 92, 255), 0.55f);
        M("SulamaEtiket", new Color32(247, 242, 224, 255), 0.1f);
        M("SulamaKuruOt", new Color32(189, 168, 97, 255), 0.05f);
        // Kova ve hortum makarası — the can and the hose reel
        M("SulamaKovaBoya", new Color32(44, 143, 133, 255), 0.45f);
        M("SulamaKovaKoyu", new Color32(23, 87, 82, 255), 0.4f);
        M("SulamaPirinc", new Color32(219, 158, 61, 255), 0.7f);
        M("SulamaKovaIc", new Color32(13, 20, 23, 255), 0.05f);
        M("SulamaMakaraCerceve", new Color32(41, 97, 66, 255), 0.45f);
        M("SulamaTambur", new Color32(245, 189, 46, 255), 0.35f);
        M("SulamaLastik", new Color32(20, 20, 23, 255), 0.05f);
        M("SulamaMetal", new Color32(199, 204, 209, 255), 0.75f);
        M("SulamaHortum", new Color32(56, 158, 77, 255), 0.45f);
        M("SulamaTabancaKirmizi", new Color32(217, 51, 41, 255), 0.4f);
        M("SulamaTabancaSiyah", new Color32(31, 31, 33, 255), 0.2f);
    }

    // 39. bölüm: Sulama (No 38, x 6962..7004) — Level 39: Watering
    static void BolumSulama()
    {
        SulamaMateryalleri();
        var b = YeniBolum(38, "Sulama",
            "Bahçede dört fasulye tarhı var; her tarh KAFA'nın sayfasında bir fasulye sırığına bağlı. BEDEN sulama kovasını alıp tarhın yanına taşısın ve tarha sol tıklayıp döksün: o sırık hızla büyür ve tepesindeki yaprak KAFA'ya platform olur. Sırık birkaç saniye taze kalır, sonra solup aşağı iner. Kovada iki dökümlük su var; boşalınca BEDEN kovayı hortum makarasına götürüp doldursun. KAFA sıradaki sırığı söylesin, yapraklardan tırmanıp çıkışa varsın.",
            new Vector3(6964f, 1.2f, 0f), true, new Vector3(6966f, 1.1f, 46f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;   // Gölge yok — no shadow steps

        // ---- 2D: başlangıç | dört fasulye sırığı (yapraklar kademeli yükselir) | yüksek varış
        // 2D: start | four beanstalks (leaves rise in steps) | raised goal
        Kutu2D(t, "Zemin_Bas", 6966f, -0.5f, 8f, 1f, mKagitZemin);       // 6962 .. 6970, üstü 0 — top 0
        Kutu2D(t, "Zemin_Son", 6997.5f, 2.7f, 13f, 5.4f, mKagitZemin);   // 6991 .. 7004, üstü 5,4 — top 5.4
        Cikis(b, 7001f, 5.4f, out GameObject _);
        KalemYasakAlan(t, 6970f, 6991f, -12f, 24f);
        Tabela(t, "BEDEN tarhı sularsa\nsırık büyür", new Vector3(6966f, 3.4f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Sırık birkaç saniye sonra\nsolar: acele et!", new Vector3(6997f, 8.2f, -0.4f), Quaternion.identity, 0.042f, new Color32(181, 70, 52, 255), d2);

        Oda3D(t, new Vector3(6983f, 0f, 50f), new Vector2(44f, 20f));
        SulamaKur(b, t, t, 0f, 0f);   // Sırıklar, tarhlar, makara ve kova — stalks, beds, reel and can

        // Süsler — decoration
        Oyuncak(t, "Bahce_Cuce", new Vector3(7001.5f, 0f, 58.4f), 0.9f, 200f);
        Oyuncak(t, "Bahce_ElArabasi", new Vector3(6997f, 0f, 43.4f), 0.85f, 120f);
        Oyuncak(t, "Bahce_Aycicegi", new Vector3(6962.6f, 0f, 59f), 2.85f, 90f);
        Oyuncak(t, "Bahce_Saksi_3", new Vector3(6994.5f, 0f, 58.6f), 0.74f, 0f);
        Model("Bahce_Pano", DuvarKok(t, "Pano", new Vector3(6968f, 1.6f, 59.97f), 180f), Vector3.zero, new Vector3(0f, 1.732f, 0f), d3);
        Tabela(t, "Kovayı al, tarhın yanına götür\nTarha sol tık: dök\nKova boşalınca makarada doldur", new Vector3(6968f, 2.4f, 59.88f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);

        Cikis3D(b, new Vector3(7001f, 0f, 52f));
        BahceKabuk(t, 6983f, 44f);
    }

    /// <summary>Sulama düzeneği: sayfada dört sırık (yaprak, sap, kök), toprak şeridi ve düşme alanı; odada dört tarh, hortum makarası ve
    /// kova. dx2: sayfa kayması, dx3: oda kayması (Sulama bölümünde 0; Son Sayfa'da istasyonun yerine göre). 2D parçalar t'ye, 3D parçalar odaya bağlanır.
    /// The watering rig: four stalks (leaf, stem, root), the soil strip and the fall zone on the page; four beds, the hose reel and the can in
    /// the room. dx2: page offset, dx3: room offset (0 in the Watering level; set by the station on the Last Page). 2D parts go under t, 3D under oda.</summary>
    static SulamaAlani SulamaKur(Bolum b, Transform t, Transform oda, float dx2, float dx3)
    {
        SulamaMateryalleri();
        // Düşen KAFA başa döner — a falling KAFA goes back to the start
        var dus = new GameObject("Sulama_Tehlike");
        dus.layer = d2; dus.transform.SetParent(t, false); dus.transform.position = new Vector3(6980.5f + dx2, -3.4f, 0f);
        var dc = dus.AddComponent<BoxCollider2D>(); dc.isTrigger = true; dc.size = new Vector2(21f, 0.6f);
        dus.AddComponent<Tehlike2D>();
        // Sayfanın dibinde toprak şeridi: dalgalı üst, taşlar, kökler, kuru ot (Blender) — the soil strip at the bottom of the page (Blender model)
        var toprakKok = Kok2D(t, "Toprak2D", new Vector3(6980.5f + dx2, -2.5f, 0.35f));
        if (Model("Bahce2D_ToprakSerit", toprakKok, Vector3.zero, new Vector3(21f, 0f, 0f), d2) == null)
        {
            var toprak2D = Primitif(PrimitiveType.Cube, toprakKok, "Toprak2D", new Vector3(0f, -0.4f, 0f), new Vector3(21f, 0.8f, 0.6f), malzHaritasi["SulamaToprak"], d2);
            Object.DestroyImmediate(toprak2D.GetComponent<Collider>());
        }

        float[] xler = { 6973.5f + dx2, 6978.5f + dx2, 6983.5f + dx2, 6988.5f + dx2 };
        float[] ustler = { 1.0f, 2.1f, 3.2f, 4.4f };
        var yapraklar = new Rigidbody2D[4];
        var saplar = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            // Sap: ortada gövde, çevresine sarılan iki ince sap (Blender, boyu 2 m). Kök nesne merkezdedir; oyunda dikey ölçeklenir.
            // Stem: a core stem with two twining vines (Blender, 2 m tall). The root object is its centre; scaled vertically in play.
            var sap = Kok2D(t, "Sirik_Sap_" + (i + 1), new Vector3(xler[i], -2.6f, 0.25f));
            if (Model("Bahce2D_FasulyeSap", sap, new Vector3(0f, -0.989f, 0f), new Vector3(0f, 2.044f, 0f), d2) == null)
            {
                var sc = Primitif(PrimitiveType.Cylinder, sap, "Sap", Vector3.zero, new Vector3(0.22f, 1f, 0.22f), malzHaritasi["SulamaSap"], d2);
                Object.DestroyImmediate(sc.GetComponent<Collider>());
            }
            foreach (var r in sap.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            saplar[i] = sap;
            // Sırığın dibinde toprak tümseği ve iki çıkış yaprağı — a soil mound with two seed leaves at the stalk's foot
            Model("Bahce2D_FasulyeKok", Kok2D(t, "Sirik_Kok_" + (i + 1), new Vector3(xler[i], -2.62f, 0.22f)), Vector3.zero, new Vector3(1.5f, 0f, 0f), d2);
            // Yaprak platformu: kök yürünen üst yüzde, altında iki yaprak — leaf platform: root at the walkable top, two leaves below
            var go = new GameObject("Sirik_Yaprak_" + (i + 1));
            go.layer = d2; go.transform.SetParent(t, false); go.transform.position = new Vector3(xler[i], -2.2f, 0f);
            var bc = go.AddComponent<BoxCollider2D>(); bc.size = new Vector2(2.6f, 0.4f); bc.offset = new Vector2(0f, -0.2f);
            var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            var gorsel = new GameObject("Yapraklar").transform;
            gorsel.SetParent(go.transform, false); gorsel.gameObject.layer = d2;
            // Üçlü fasulye yaprağı: iki yaprakçık sağa sola (üstü düz, yürünür), biri aşağı sarkar; damarlı, çiçekli, baklalı (Blender)
            // Trifoliate bean leaf: two leaflets left and right (flat walkable top), one hanging down; veined, with flowers and pods (Blender)
            if (Model("Bahce2D_FasulyeYaprak", gorsel, Vector3.zero, new Vector3(2.64f, 0f, 0f), d2) == null)
            {
                var y1 = Primitif(PrimitiveType.Sphere, gorsel, "Yaprak_Sol", new Vector3(-0.62f, -0.2f, 0f), new Vector3(1.45f, 0.36f, 0.5f), malzHaritasi["SulamaYaprak"], d2);
                var y2 = Primitif(PrimitiveType.Sphere, gorsel, "Yaprak_Sag", new Vector3(0.62f, -0.2f, 0f), new Vector3(1.45f, 0.36f, 0.5f), malzHaritasi["SulamaYaprak"], d2);
                foreach (var p in new[] { y1, y2 }) Object.DestroyImmediate(p.GetComponent<Collider>());
            }
            Tabela(t, (i + 1).ToString(), new Vector3(xler[i], -1.6f, -0.4f), Quaternion.identity, 0.06f, new Color32(255, 255, 255, 255), d2);
            yapraklar[i] = rb;
        }

        // ---- 3D: arka çitin önünde dört tarh, ortalarında hortum makarası, solda kova — 3D: four beds along the back hedge, the reel between them, the can on the left
        var sa = b.gameObject.AddComponent<SulamaAlani>();
        var fideler = new Transform[4];
        var tarhCarp = new Collider[4];
        for (int i = 0; i < 4; i++)
        {
            float x = 6973.5f + 5f * i + dx3;   // Tarhlar odada (sayfadaki sırıklarla aynı sırada) — the beds in the room (same order as the page stalks)
            var tarh = new GameObject("Tarh_" + (i + 1));
            tarh.layer = d3; tarh.transform.SetParent(oda, false); tarh.transform.position = new Vector3(x, 0f, 57.6f);
            // Ahşap tarh: çakılı tahtalar, köşebentler, kabarık toprak, etiket; arkada (z +0,25) iple bağlı bambu sırık (Blender)
            // Wooden bed: nailed boards, brackets, mounded soil, a label; a bamboo pole tied with twine at the back (z +0.25) (Blender)
            if (Model("Bahce_FasulyeTarhi", tarh.transform, Vector3.zero, new Vector3(2.41f, 0f, 0f), d3) == null)
            {
                Primitif(PrimitiveType.Cube, tarh.transform, "Cerceve", new Vector3(0f, 0.18f, 0f), new Vector3(2.4f, 0.36f, 1.5f), malzHaritasi["SulamaCerceve"], d3);
                Primitif(PrimitiveType.Cube, tarh.transform, "Toprak", new Vector3(0f, 0.37f, 0f), new Vector3(2.2f, 0.04f, 1.3f), malzHaritasi["SulamaToprak"], d3);
                Primitif(PrimitiveType.Cylinder, tarh.transform, "Sirik", new Vector3(0f, 1.4f, 0.25f), new Vector3(0.07f, 1.05f, 0.07f), malzHaritasi["SulamaSirik"], d3);
            }
            // Sırığa sarılan fasulye: üçlü yapraklar, lila çiçekler, baklalar; orijin sırığın dibinde, oyunda tekdüze büyür
            // The bean twining up the pole: trifoliate leaves, lilac flowers, pods; origin at the pole's foot, grows uniformly in play
            var fide = new GameObject("Fide").transform;
            fide.SetParent(tarh.transform, false); fide.gameObject.layer = d3; fide.localPosition = new Vector3(0f, 0.4f, 0.25f);
            if (Model("Bahce_FasulyeFide", fide, Vector3.zero, new Vector3(0f, 2.082f, 0f), d3) == null)
                Primitif(PrimitiveType.Cylinder, fide, "Sap", new Vector3(0f, 0.9f, 0f), new Vector3(0.09f, 0.9f, 0.09f), malzHaritasi["SulamaSap"], d3);
            foreach (var c in fide.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            fideler[i] = fide;
            var col = tarh.AddComponent<BoxCollider>(); col.center = new Vector3(0f, 0.6f, 0f); col.size = new Vector3(2.4f, 1.2f, 1.5f);
            tarhCarp[i] = col;
            tarh.AddComponent<SulamaAleti>().Alan = sa; tarh.GetComponent<SulamaAleti>().No = i;
            Tabela(oda, (i + 1).ToString(), new Vector3(x, 0.6f, 56.8f), Quaternion.identity, 0.05f, new Color32(255, 255, 255, 255), d3);
        }

        // Hortum makarası arabası (tarhların ortasında, önü oyuncuya bakar): askıda namlusu aşağı bakan bir tabanca var; BEDEN kovayı getirip
        // makaraya tıklayınca kova tabancanın altına konur ve dolar. — the hose reel cart (between the beds, facing the player): a spray gun
        // hangs nozzle-down from its holder; when BEDEN brings the can and clicks the reel, the can is set under the gun and filled.
        var makara = new GameObject("HortumMakarasi");
        makara.layer = d3; makara.transform.SetParent(oda, false); makara.transform.position = new Vector3(6981f + dx3, 0f, 55.2f);   // 2. ve 3. tarhın arasında: dolum yolu kısa — between beds 2 and 3: a short refill trip
        makara.transform.rotation = Quaternion.identity;   // Yerel -Z (ön, tabanca) oyuncuya — local -Z (front, the gun) toward the player
        if (Model("Bahce_HortumMakarasi2", makara.transform, Vector3.zero, new Vector3(0f, 1.03f, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, makara.transform, "Makara", new Vector3(0f, 0.5f, 0f), new Vector3(0.9f, 0.15f, 0.9f), malzHaritasi["SulamaHortum"], d3).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        else Model("Bahce_HortumTamburu", makara.transform, new Vector3(0f, 0.5f, -0.05f), new Vector3(0f, 0.568f, 0f), d3);
        var mcol = makara.AddComponent<BoxCollider>(); mcol.center = new Vector3(0f, 0.52f, -0.1f); mcol.size = new Vector3(1.15f, 1.05f, 1.0f);
        makara.AddComponent<SulamaAleti>().Alan = sa; makara.GetComponent<SulamaAleti>().No = -1;

        // Taşınabilir sulama kovası (kök tabanda, emzik yerel +X): yerdeyken tıklanır, BEDEN'in elinde taşınır
        // the carryable watering can (root at the base, spout local +X): clicked on the ground, carried in BEDEN's hand
        var kova = new GameObject("SulamaKovasi").transform;
        kova.SetParent(oda, false); kova.gameObject.layer = d3; kova.position = new Vector3(6969.6f + dx3, 0f, 54.6f); kova.rotation = Quaternion.Euler(0f, 200f, 0f);
        if (Model("Bahce_SulamaKovasi2", kova, Vector3.zero, new Vector3(0f, 0.501f, 0f), d3) == null)
            Object.DestroyImmediate(Primitif(PrimitiveType.Cylinder, kova, "Govde", new Vector3(0f, 0.17f, 0f), new Vector3(0.34f, 0.17f, 0.28f), malzHaritasi["SulamaKovaBoya"], d3).GetComponent<Collider>());
        var suKok = new GameObject("KovaSu").transform;   // Üst ağızdaki su yüzeyi (boşalınca iner ve kaybolur) — water surface in the filler mouth (sinks and hides when empty)
        suKok.SetParent(kova, false); suKok.gameObject.layer = d3; suKok.localPosition = new Vector3(-0.075f, 0.372f, 0f);
        var suc = Primitif(PrimitiveType.Cylinder, suKok, "Su", Vector3.zero, new Vector3(0.1f, 0.004f, 0.1f), malzHaritasi["SulamaSuMat"], d3);
        Object.DestroyImmediate(suc.GetComponent<Collider>());
        var kcol = kova.gameObject.AddComponent<BoxCollider>(); kcol.center = new Vector3(0.1f, 0.27f, 0f); kcol.size = new Vector3(0.9f, 0.6f, 0.5f);
        kova.gameObject.AddComponent<SulamaAleti>().Alan = sa; kova.GetComponent<SulamaAleti>().No = -2;

        Tabela(oda, "HORTUM MAKARASI\nkovayla sol tık: doldur", new Vector3(6981f + dx3, 1.75f, 55.6f), Quaternion.identity, 0.032f, new Color32(42, 44, 51, 255), d3);

        sa.Bolum = b; sa.Yapraklar = yapraklar; sa.Saplar = saplar; sa.YaprakX = xler; sa.UstY = ustler;
        sa.TabanY = -2.2f; sa.SapAltY = -3f; sa.Fideler = fideler; sa.TarhCarp = tarhCarp;
        sa.Kova = kova; sa.KovaCarp = kcol; sa.KovaSu = suKok; sa.KovaBasKonum = kova.position; sa.KovaBasYaw = 200f;
        sa.Makara = makara.transform; sa.SuMat = malzHaritasi["SulamaSuMat"];

        return sa;
    }

    /// <summary>2D katmanında, verilen dünya konumunda boş kök nesne — an empty 2D-layer root at a world position</summary>
    static Transform Kok2D(Transform ebeveyn, string ad, Vector3 konum)
    {
        var go = new GameObject(ad);
        go.layer = d2;
        go.transform.SetParent(ebeveyn, false); go.transform.position = konum;
        return go.transform;
    }
}
