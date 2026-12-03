// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.BahceKedi.cs
// Mekanik: Bahçe dünyası 4. bölümü (#46 Ev Kedisi): bahçede dolaşan tekir saksıları devirir; her
//          saksı KAFA'nın sayfasındaki bir asma saksıya bağlı.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Bahçe dünyası 4. bölümü (#46 Ev Kedisi): bahçede dolaşan turuncu tekir tabure üstündeki saksıları devirir; her saksı KAFA'nın
// sayfasında bir asma saksıya bağlı. BEDEN yün yumağıyla kediyi oyalar, devrilen saksıyı düzeltir; KAFA asma saksılardan karşıya geçer.
// Garden world level 4 (#46 House Cat): a ginger tabby roams the garden and knocks the pots off their stools; each pot is tied to a
// hanging planter on KAFA's page. BEDEN distracts the cat with a ball of yarn and stands fallen pots back up; KAFA crosses on the planters.

using System.Linq;
using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void KediMateryalleri()
    {
        CocukMateryalleri();            // Oyuncak renkleri ve bahçe malzemeleri — toy colours and garden materials
        BahceMiknatisMateryalleri();    // Gül, pembe gül — rose, pink rose
        if (malzHaritasi.ContainsKey("BahceKediTuruncu")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("BahceKediTuruncu", new Color32(238, 136, 56, 255), 0.3f);
        M("BahceKediCizgi", new Color32(160, 72, 24, 255), 0.25f);
        M("BahceKediGoz", new Color32(112, 200, 70, 255), 0.85f);
        M("BahceSaksi", new Color32(200, 110, 68, 255), 0.15f);
        M("BahceSaksiKoyu", new Color32(156, 80, 48, 255), 0.12f);
        M("BahceYumak", new Color32(220, 44, 64, 255), 0.1f);
        M("BahceYumakKoyu", new Color32(160, 22, 44, 255), 0.1f);
        M("BahceTasma", new Color32(52, 116, 218, 255), 0.45f);
        M("BahceZil", new Color32(242, 196, 70, 255), 0.85f);
        M("BahceCicekMor", new Color32(154, 96, 220, 255), 0.35f);
        M("BahceIp", new Color32(214, 190, 142, 255), 0.05f);
    }

    // 35. bölüm: Ev Kedisi (No 34, x 2696..2740) — Level 35: House Cat
    static void BolumKedi()
    {
        KediMateryalleri();
        var b = YeniBolum(34, "Ev Kedisi",
            "Bahçedeki kedi taburelerin üstündeki saksıları tek tek devirir; her saksı KAFA'nın sayfasında bir asma saksı. Odada saksı devrilince sayfadaki saksının ipi kopar. BEDEN yün yumağını tutup gezdirsin ya da atsın: kedi yumağın peşine düşer, yumak durunca birkaç saniyede sıkılır. Devrilen saksıya sol tıklayınca saksı yerine döner. KAFA asma saksılardan geçip çıkışa varsın.",
            new Vector3(2697f, 1.2f, 0f), true, new Vector3(2700f, 1.1f, 46f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;   // Gölge yok: yumak bir kutu, sayfaya gölge düşürmesin — no shadows: the yarn is a box
        b.KediBaslangic = new Vector3(2735.5f, 0f, 44.6f);

        // ---- 2D: başlangıç | 5 asma saksı (ipleri yukarıda) | yüksek varış; üstte çitin üstünde yürüyen kedi
        // 2D: start | 5 hanging planters (cords going up) | raised goal; above, the cat walking on the fence
        Kutu2D(t, "Zemin_Bas", 2698.5f, -0.5f, 9f, 1f, mKagitZemin);       // 2694 .. 2703, üstü 0 — top 0
        Kutu2D(t, "Zemin_Son", 2734.5f, 0.6f, 10f, 2f, mKagitZemin);       // 2729.5 .. 2739.5, üstü 1,6 — top 1.6
        Cikis(b, 2737f, 1.6f, out GameObject _);
        KalemYasakAlan(t, 2702.5f, 2730f, -12f, 24f);
        Tabela(t, "Her asma saksı odadaki\nbir saksıya bağlı", new Vector3(2699f, 3.4f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Kedi saksıyı devirirse\nip kopar!", new Vector3(2734.5f, 3.6f, -0.4f), Quaternion.identity, 0.045f, new Color32(181, 70, 52, 255), d2);

        float[] ustler = { 0.4f, 1.4f, 0.8f, 1.9f, 1.2f };
        var platformlar = new Rigidbody2D[5];
        var yerler = new Vector2[5];
        var ipler = new Transform[5];
        for (int i = 0; i < 5; i++)
        {
            float x = 2706f + 5f * i;
            var go = new GameObject("AskiSaksi_" + (i + 1));
            go.layer = d2;
            go.transform.SetParent(t, false);
            go.transform.position = new Vector3(x, ustler[i], 0f);
            var bc = go.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(2.6f, 0.5f); bc.offset = new Vector2(0f, -0.25f);   // Kök yürünen üst yüzde — the root is at the walkable top
            var rb = go.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            var m = Model("Bahce2D_AskiSaksi", go.transform, Vector3.zero, new Vector3(0f, 3.05f, 0f), d2);
            if (m != null) Golgesiz(m);
            else Primitif(PrimitiveType.Cube, go.transform, "Saksilik", new Vector3(0f, -0.28f, 0f), new Vector3(2.6f, 0.56f, 1f), malzHaritasi["BahceSaksi"], d2);
            // Halkadan sayfanın tepesine ip (devrilince kopar) — a cord from the ring to the top of the page (snaps when knocked)
            float y0 = ustler[i] + 2.38f, y1 = 11f;
            var ip = Primitif(PrimitiveType.Cylinder, t, "AskiIp_" + (i + 1), new Vector3(x, (y0 + y1) / 2f, 0.42f), new Vector3(0.05f, (y1 - y0) / 2f, 0.05f), malzHaritasi["BahceIp"], d2);
            ip.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            platformlar[i] = rb; yerler[i] = new Vector2(x, ustler[i]); ipler[i] = ip.transform;
        }
        // Sayfanın üstünde beyaz bahçe çiti (çarpışmasız süs), kedi kazıkların tepesinde yürür — a white picket fence high on the page (no collision); the cat walks on the picket tips
        for (int i = 0; i < 12; i++)
        {
            var c = new GameObject("Cit2D_" + (i + 1)).transform;
            c.SetParent(t, false); c.position = new Vector3(2696f + 4f * i, 4.4f, 0.9f); c.gameObject.layer = d2;
            var m = Model("Bahce2D_Cit", c, Vector3.zero, new Vector3(0f, 1.36f, 0f), d2);
            if (m != null) Golgesiz(m);
        }
        var kedi2D = new GameObject("Kedi2D").transform;
        kedi2D.SetParent(t, false); kedi2D.position = new Vector3(b.KediBaslangic.x, 5.76f, 0.6f); kedi2D.gameObject.layer = d2;
        var k2 = Model("Bahce2D_Kedi", kedi2D, Vector3.zero, new Vector3(0f, 1.185f, 0f), d2);
        if (k2 != null) Golgesiz(k2);

        // ---- 3D: bahçe; arka çitin önünde 5 tabure ve saksı (sayfadaki saksılarla aynı x), sağ önde kedi yatağı
        // 3D: the garden; 5 stools with pots along the back hedge (same x as the page planters), the cat bed front right
        Oda3D(t, new Vector3(2718f, 0f, 50f), new Vector2(44f, 20f));
        var kedi = KediAlaniKur(b, platformlar, yerler, ipler, kedi2D);

        Oyuncak(t, "Bahce_KediYatagi", new Vector3(2737.4f, 0f, 42.3f), 0.343f * 1.3f, 20f);
        Oyuncak(t, "Bahce_MamaKabi", new Vector3(2734.6f, 0f, 41.4f), 0.146f * 1.3f, 0f);
        Oyuncak(t, "Bahce_KusBanyosu", new Vector3(2698.6f, 0f, 58.2f), 1.105f, 150f);
        Oyuncak(t, "Bahce_SulamaKovasi", new Vector3(2738.8f, 0f, 58.4f), 0.536f * 1.4f, 210f);
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2710f, 0f, 40.62f), 1.015f, 0f);
        Oyuncak(t, "Bahce_CicekTarhi", new Vector3(2724f, 0f, 40.62f), 1.015f, 0f);
        Oyuncak(t, "Bahce_Aycicegi", new Vector3(2696.9f, 0f, 41.6f), 2.851f, 90f);
        Model("Bahce_Pano", DuvarKok(t, "Pano", new Vector3(2701f, 1.6f, 59.97f), 180f), Vector3.zero, new Vector3(0f, 1.732f, 0f), d3);
        Tabela(t, "KEDİ saksıları devirir!\nYumağı gezdir ya da at\ndevrik saksıya sol tık", new Vector3(2701f, 2.4f, 59.88f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        Vector2[] taslar =
        {
            new Vector2(2702.5f, 47.5f), new Vector2(2705.5f, 49.2f), new Vector2(2709f, 50f), new Vector2(2712.5f, 49.4f), new Vector2(2716f, 48.6f),
            new Vector2(2719.5f, 48.4f), new Vector2(2723f, 49f), new Vector2(2726.5f, 49.8f), new Vector2(2730f, 50.4f), new Vector2(2733.5f, 51f),
        };
        for (int i = 0; i < taslar.Length; i++)
            Model("Bahce_BasamakTas", DuvarKok(t, "BasamakTas_" + (i + 1), new Vector3(taslar[i].x, 0.001f, taslar[i].y), i * 43f), Vector3.zero, new Vector3(0f, 0.067f * 1.3f, 0f), d3);
        Cikis3D(b, new Vector3(2737.5f, 0f, 52f));
        BahceKabuk(t, 2718f, 44f);
        _ = kedi;
    }

    /// <summary>Kedi, tabureler, saksılar ve yün yumağı; KediAlani'yi bağlar — the cat, stools, pots and yarn; wires up KediAlani</summary>
    static KediAlani KediAlaniKur(Bolum b, Rigidbody2D[] platformlar, Vector2[] yerler, Transform[] ipler, Transform kedi2D)
    {
        var t = b.transform;
        var ka = b.gameObject.AddComponent<KediAlani>();
        ka.Bolum = b;

        // Tabureler ve saksılar — stools and pots
        float[] saksiBoy = { 0.815f, 0.956f, 0.736f, 0.76f, 0.761f };
        var saksilar = new Transform[5];
        var yer = new Vector3[5];
        var devrikYer = new Vector3[5];
        var devrikAci = new Vector3[5];
        for (int i = 0; i < 5; i++)
        {
            float x = 2706f + 5f * i;
            Oyuncak(t, "Bahce_SaksiTaburesi", new Vector3(x, 0f, 58.9f), 0.705f, 180f);
            var s = new GameObject("Saksi_" + (i + 1));
            s.layer = d3;
            s.transform.SetParent(t, false);
            s.transform.position = new Vector3(x, 0.715f, 58.9f);
            if (Model("Bahce_Saksi_" + (i + 1), s.transform, Vector3.zero, new Vector3(0f, saksiBoy[i], 0f), d3) == null)
                Primitif(PrimitiveType.Cylinder, s.transform, "Saksi", new Vector3(0f, 0.22f, 0f), new Vector3(0.6f, 0.22f, 0.6f), malzHaritasi["BahceSaksi"], d3);
            var bc = s.AddComponent<BoxCollider>();
            bc.size = new Vector3(0.75f, 0.8f, 0.75f); bc.center = new Vector3(0f, 0.4f, 0f);
            var sa = s.AddComponent<SaksiAleti>(); sa.Alan = ka; sa.No = i;
            saksilar[i] = s.transform;
            yer[i] = s.transform.position;
            // Çimde, taburenin önünde yan yatar; ağzı odaya bakar — lies on its side on the grass in front of the stool, mouth toward the room
            devrikYer[i] = new Vector3(x + (i % 2 == 0 ? 0.35f : -0.35f), 0.33f, 57.55f);
            devrikAci[i] = new Vector3(-84f, i * 37f - 70f, 0f);
        }

        // Kedi: gövde, kalçadan dönen 4 bacak, sallanan kuyruk (gerçek boyutun 1,35 katı) — the cat: body, 4 legs pivoting at the hip, a swishing tail (1.35x real size)
        var kedi = new GameObject("Kedi").transform;
        kedi.SetParent(t, false); kedi.position = b.KediBaslangic; kedi.rotation = Quaternion.Euler(0f, -90f, 0f); kedi.gameObject.layer = d3;
        if (Model("Bahce_KediGovde", kedi, Vector3.zero, new Vector3(0f, 0.66f, 0f), d3) == null)
            Primitif(PrimitiveType.Capsule, kedi, "Govde", new Vector3(0f, 0.44f, 0f), new Vector3(0.5f, 0.55f, 0.5f), malzHaritasi["BahceKediTuruncu"], d3).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Vector3[] kalca = { new Vector3(0.11f, 0.42f, 0.28f), new Vector3(-0.11f, 0.42f, 0.28f), new Vector3(0.11f, 0.42f, -0.28f), new Vector3(-0.11f, 0.42f, -0.28f) };
        var bacaklar = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            var p = new GameObject("Bacak_" + (i + 1)).transform;
            p.SetParent(kedi, false); p.localPosition = kalca[i]; p.gameObject.layer = d3;
            Model("Bahce_KediBacak", p, Vector3.zero, new Vector3(0f, 0.503f, 0f), d3);
            bacaklar[i] = p;
        }
        var kuyruk = new GameObject("Kuyruk").transform;
        kuyruk.SetParent(kedi, false); kuyruk.localPosition = new Vector3(0f, 0.56f, -0.4f);   // Kök kalçanın içinde: kuyruk gövdeden kopuk görünmesin — root inside the haunch so the tail never looks detached kuyruk.gameObject.layer = d3;
        Model("Bahce_KediKuyruk", kuyruk, Vector3.zero, new Vector3(0f, 0.696f, 0f), d3);
        // Büyütme en sonda: Model() boyu dünya ölçüsüyle ayarlar; kök önceden büyütülürse parçalar küçülür, kalça ve kuyruk kökü gövdeden kopardı
        // Scale up last: Model() sizes by world bounds; scaling the root first shrank the parts and pulled the hips and tail root off the body
        kedi.localScale = Vector3.one * 1.35f;
        foreach (var rd in kedi.GetComponentsInChildren<Renderer>(true)) rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

        // Yün yumağı: tutulan kutu (çarpıştırıcı yumak boyunda) — the ball of yarn: a carryable box (collider at the yarn's size)
        var yumak = Kutu(new Vector3(2703f, 0.5f, 47f), "Yumak", b);
        foreach (Transform c in yumak.transform.Cast<Transform>().ToList()) Object.DestroyImmediate(c.gameObject);
        yumak.GetComponent<BoxCollider>().size = Vector3.one * 0.9f;
        if (Model("Bahce_Yumak", yumak.transform, new Vector3(0f, -0.45f, 0f), new Vector3(0f, 0.906f, 0f), d3) == null)
            Primitif(PrimitiveType.Sphere, yumak.transform, "Top", Vector3.zero, Vector3.one * 0.86f, malzHaritasi["BahceYumak"], d3);
        var gy = yumak.GetComponent<GolgeYansitici>();
        if (gy != null) Object.DestroyImmediate(gy);
        b.Kutular = new[] { yumak };

        ka.Kedi = kedi; ka.Bacaklar = bacaklar; ka.Kuyruk = kuyruk; ka.Yumak = yumak;
        ka.Saksilar = saksilar; ka.SaksiYer = yer; ka.SaksiDevrikYer = devrikYer; ka.SaksiDevrikAci = devrikAci;
        ka.XAralik = new Vector2(2697.5f, 2738.5f); ka.ZAralik = new Vector2(42.6f, 57.4f); ka.OnZ = 57.4f;
        ka.Platformlar = platformlar; ka.PlatformYer = yerler; ka.Ipler = ipler;
        ka.Kedi2D = kedi2D; ka.Kedi2DY = 5.76f;
        return ka;
    }
}
