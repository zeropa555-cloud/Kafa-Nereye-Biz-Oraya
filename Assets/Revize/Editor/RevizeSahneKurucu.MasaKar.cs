// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.MasaKar.cs
// Mekanik: Çalışma Masası dünyası 5. bölümü (#43 Kar Küresi): BEDEN sehpadaki dev kar küresini
//          sallar, KAFA'nın sayfasına kar yağar ve iki yığın birer kat büyür.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çalışma Masası dünyası 5. bölümü (#43 Kar Küresi): BEDEN sehpadaki dev kar küresini sallar, KAFA'nın sayfasına kar yağar ve iki yığın birer kat büyür.
// Sıcak masa lambasının altındaki yığın lamba yanarken hızla erir: BEDEN lambayı kapatmalı, ama lamba bir süre sonra yeniden yanar. KAFA yığınlardan kitap yığınlarına tırmanır.
// Desk world level 5 (#43 Snow Globe): BEDEN shakes the giant snow globe on its pedestal, snow falls on KAFA's page and both piles grow by a layer.
// The pile under the hot desk lamp melts fast while the lamp is on: BEDEN must switch it off, but it comes back on after a while. KAFA climbs the piles onto the book stacks.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void KarMateryalleri()
    {
        MutfakModelMateryalleri();   // Ahşap, kırmızı, bakır (kar küresi) — wood, red, copper (snow globe)
        MasaModelMateryalleri();
        if (malzHaritasi.ContainsKey("MutfakKar")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("MutfakKar", new Color32(244, 248, 255, 255), 0.35f);
        M("MutfakKarGolge", new Color32(190, 214, 244, 255), 0.4f);
        M("MutfakLadin", new Color32(40, 104, 66, 255), 0.2f);
        M("MasaLambaYesil", new Color32(34, 102, 74, 255), 0.75f);
        M("MasaLambaIc", new Color32(250, 240, 210, 255), 0.3f);
        malzHaritasi["MasaAmpul"] = Mat("3D_MasaAmpul", new Color32(255, 236, 160, 255), true);                         // Işıksız: hep parlak — unlit: always bright
        malzHaritasi["MutfakKureCam"] = SaydamMat("3D_MutfakKureCam", new Color32(200, 230, 255, 255), 0.2f);          // Saydam cam: içi görünür — clear glass: the scene inside shows
        malzHaritasi["MasaIsikKonisi"] = SaydamMat("2D_MasaIsikKonisi", new Color32(255, 222, 120, 255), 0.28f);      // Lamba ışığı — lamp light
    }

    // 36. bölüm: Kar Küresi (No 35, x 690..734) — Level 36: Snow Globe
    static void BolumKarKuresi()
    {
        KarMateryalleri();
        var b = YeniBolum(35, "Kar Küresi",
            "Masadaki dev kar küresini BEDEN sol tıkla sallasın: KAFA'nın sayfasına kar yağar, iki kar yığını birer kat büyür. Kar zamanla erir. Sıcak masa lambasının altındaki yığın lamba yanarken hemen erir: BEDEN lambaya tıklayıp kapatsın, ama lamba bir süre sonra kendiliğinden yeniden yanar. KAFA yığınlardan kitaplara tırmanıp çıkışa varsın.",
            new Vector3(693f, 1.2f, 0f), true, new Vector3(690f, 1.1f, 46f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // ---- 2D: başlangıç | kar yığını A | blok 1 (2,8) | lamba çukuru (1,6) ve yığın B | blok 2 (4,8) | boşluk | varış (3,6)
        // 2D: start | snow pile A | block 1 (2.8) | lamp pit (1.6) with pile B | block 2 (4.8) | gap | goal (3.6)
        Kutu2D(t, "Zemin_Bas", 696.5f, -0.5f, 13f, 1f, mKagitZemin);      // 690 .. 703, üstü 0 — top 0
        Kutu2D(t, "Blok_1", 705.5f, 1.4f, 5f, 2.8f, mKagitZemin);         // 703 .. 708, üstü 2,8
        Kutu2D(t, "Lamba_Zemin", 710f, 0.8f, 4f, 1.6f, mKagitZemin);      // 708 .. 712, üstü 1,6
        Kutu2D(t, "Blok_2", 714.5f, 2.4f, 5f, 4.8f, mKagitZemin);         // 712 .. 717, üstü 4,8
        Kutu2D(t, "Zemin_Son", 725f, 1.8f, 10f, 3.6f, mKagitZemin);       // 720 .. 730, üstü 3,6
        Cikis(b, 727f, 3.6f, out GameObject _);
        KalemYasakAlan(t, 699f, 721f, -12f, 24f);
        Tabela(t, "BEDEN kar küresini sallarsa\nsayfaya kar yağar", new Vector3(695f, 3.2f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Lamba yanarken\nkar hemen erir!", new Vector3(715f, 6.6f, -0.4f), Quaternion.identity, 0.045f, new Color32(181, 70, 52, 255), d2);

        var ka = b.gameObject.AddComponent<KarAlani>();
        ka.Bolum = b;
        Transform[] katmanA, katmanB;
        var yA = KarYigini(t, "KarYigini_A", 701.5f, 0f, out katmanA);
        var yB = KarYigini(t, "KarYigini_B", 710f, 1.6f, out katmanB);
        ka.Yiginlar = new[] { yA, yB }; ka.KatmanlarA = katmanA; ka.KatmanlarB = katmanB;
        // Sayfada yığın B'nin üstünde lamba başı ve saydam ışık konisi (yanınca görünür) — the page lamp head above pile B and a translucent light cone (shown while lit)
        var lb = new GameObject("LambaBasi2D").transform;
        lb.SetParent(t, false); lb.position = new Vector3(710f, 8.2f, 0.4f); lb.gameObject.layer = d2;
        var lbm = Model("Masa2D_LambaBasi", lb, Vector3.zero, new Vector3(0f, 4.368f, 0f), d2);
        if (lbm != null) Golgesiz(lbm);
        var isik = new GameObject("Isik2D");
        isik.layer = d2; isik.transform.SetParent(t, false); isik.transform.position = new Vector3(710f, 8.15f, -0.9f);
        var im = Model("Masa2D_IsikKonisi", isik.transform, Vector3.zero, new Vector3(0f, 6f, 0f), d2);
        if (im != null) Golgesiz(im);
        ka.Alev2D = isik;
        // Yağan kar taneleri (havuz) — falling snowflakes (pool)
        var taneler = new Transform[18];
        for (int i = 0; i < taneler.Length; i++)
        {
            var tn = new GameObject("KarTanesi_" + (i + 1)).transform;
            tn.SetParent(t, false); tn.position = new Vector3(699f + i * 0.75f, 12f, -0.8f); tn.gameObject.layer = d2;
            var m = Model("Mutfak2D_KarTanesi", tn, Vector3.zero, new Vector3(0f, 0.27f * 1.6f, 0f), d2);
            if (m != null) Golgesiz(m);
            else Primitif(PrimitiveType.Sphere, tn, "Tane", Vector3.zero, Vector3.one * 0.25f, malzHaritasi["MutfakKar"], d2);
            taneler[i] = tn;
        }
        ka.Taneler = taneler; ka.YagisX = new Vector2(699.5f, 711.5f); ka.YagisY = 9.5f;

        // ---- 3D: dev masadaki kapalı oda; arka duvarda kar küresi (sehpada) ve sıcak masa lambası, köşelerde kırtasiye
        // 3D: the closed room on the giant desk; the snow globe (on a pedestal) and the hot desk lamp by the back wall, stationery in the corners
        Oda3D(t, new Vector3(709f, 0f, 50f), new Vector2(46f, 20f));
        MasaKabuk(t, 686f, 732f, 726f);
        MasaOdaGiydir(t);
        MasaSinir(t, 686f, 732f, 39f, 61f);

        var kok = new GameObject("KarKuresi");
        kok.layer = d3; kok.transform.SetParent(t, false); kok.transform.position = new Vector3(702f, 0f, 58.2f); kok.transform.rotation = Quaternion.Euler(0f, 180f, 0f);   // "KAR" levhası odaya — the "KAR" plate faces the room
        if (Model("Mutfak_KarKuresiSehpa", kok.transform, Vector3.zero, new Vector3(0f, 1.01f, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, kok.transform, "Sehpa", new Vector3(0f, 0.5f, 0f), new Vector3(0.9f, 0.5f, 0.9f), malzHaritasi["MutfakAhsap"], d3);
        var kure = new GameObject("Kure").transform;
        kure.SetParent(kok.transform, false); kure.localPosition = new Vector3(0f, 1.0f, 0f); kure.gameObject.layer = d3;
        if (Model("Mutfak_KarKuresi", kure, Vector3.zero, new Vector3(0f, 1.44f, 0f), d3) == null)
            Primitif(PrimitiveType.Sphere, kure, "Cam", new Vector3(0f, 0.82f, 0f), Vector3.one * 1.24f, malzHaritasi["MutfakKureCam"], d3);
        var kc = kok.AddComponent<BoxCollider>();
        kc.center = new Vector3(0f, 1.2f, 0f); kc.size = new Vector3(1.25f, 2.45f, 1.25f);
        var kAl = kok.AddComponent<KarAleti>(); kAl.Alan = ka; kAl.Cesit = KarAleti.Tur.Kure;
        ka.Kure = kure;

        // Masa lambası (sayfadaki lambayla aynı hizada): kol odaya uzanır, ampul ve spot ışığı yanınca açık — the desk lamp (in line with the page lamp)
        const float s = 1.354f;   // 1,92 m'lik model 2,6 m'ye — the 1.92 m model scaled to 2.6 m
        var lamba = new GameObject("MasaLambasi");
        lamba.layer = d3; lamba.transform.SetParent(t, false); lamba.transform.position = new Vector3(710f, 0f, 58.6f); lamba.transform.rotation = Quaternion.Euler(0f, 180f, 0f);   // Ön yüzü odaya — faces the room
        if (Model("Masa_MasaLambasi", lamba.transform, Vector3.zero, new Vector3(0f, 1.92f * s, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, lamba.transform, "Ayak", new Vector3(0f, 1.2f, 0f), new Vector3(0.2f, 1.2f, 0.2f), malzHaritasi["Krom"], d3);
        var ampul = new GameObject("Ampul");
        ampul.layer = d3; ampul.transform.SetParent(lamba.transform, false); ampul.transform.localPosition = new Vector3(0f, 1.553f * s, 0.757f * s);
        var am = Model("Masa_LambaAmpul", ampul.transform, Vector3.zero, new Vector3(0f, 0.31f * s, 0f), d3);
        if (am != null) Golgesiz(am);
        var spot = new GameObject("Isik").AddComponent<Light>();
        spot.transform.SetParent(ampul.transform, false); spot.transform.localRotation = Quaternion.Euler(70f, 0f, 0f);
        spot.type = LightType.Spot; spot.spotAngle = 70f; spot.range = 7f; spot.intensity = 6f; spot.color = new Color32(255, 214, 140, 255); spot.shadows = LightShadows.None;
        var lc = lamba.AddComponent<BoxCollider>();
        lc.center = new Vector3(0f, 1.3f, 0.3f); lc.size = new Vector3(1.3f, 2.6f, 2.2f);
        var lAl = lamba.AddComponent<KarAleti>(); lAl.Alan = ka; lAl.Cesit = KarAleti.Tur.Lamba;
        ka.Alevler3D = new[] { ampul };

        // Kırtasiye: tabela bantlı notta, kalemlik, kitap yığını, zımba, ataş — stationery: the sign on a taped note, pencil cup, book stack, stapler, paper clip
        Model("Masa_NotKagidi", DuvarKok(t, "NotKagidi", new Vector3(694f, 2.2f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.444f, 0f), d3);
        Tabela(t, "KAR KÜRESİ: sol tık salla\nLAMBA: sol tık kapat", new Vector3(694f, 2.2f, 59.95f), Quaternion.identity, 0.038f, new Color32(42, 44, 51, 255), d3);
        Oyuncak(t, "Masa_Kalemlik", new Vector3(688.4f, 0f, 58.4f), 2.621f, 0f);
        Oyuncak(t, "Masa_KitapYigini", new Vector3(720f, 0f, 58.6f), 1.634f, 180f);
        Oyuncak(t, "Masa_Zimba", new Vector3(712f, 0f, 41.2f), 0.757f, 0f);
        Model("Masa_Atas", DuvarKok(t, "Atas", new Vector3(698f, 0f, 49f), 25f), Vector3.zero, new Vector3(0f, 0.09f, 0f), d3);
        Cikis3D(b, new Vector3(728f, 0f, 46f));
    }

    /// <summary>Kar yığını: tabanda kök (çarpıştırıcı karla büyür), üst üste 4 kar katmanı — a snow pile: root at the base (collider grows with the snow), 4 stacked layers</summary>
    static BoxCollider2D KarYigini(Transform t, string ad, float x, float taban, out Transform[] katmanlar)
    {
        var go = new GameObject(ad);
        go.layer = d2; go.transform.SetParent(t, false); go.transform.position = new Vector3(x, taban, 0f);
        var c = go.AddComponent<BoxCollider2D>();
        c.size = new Vector2(2.9f, 0.01f); c.offset = new Vector2(0f, 0.005f); c.enabled = false;
        var rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        katmanlar = new Transform[4];
        for (int k = 0; k < 4; k++)
        {
            var l = new GameObject("Katman_" + (k + 1)).transform;
            l.SetParent(go.transform, false); l.localPosition = new Vector3(0f, k * 0.6f, 0f); l.gameObject.layer = d2;
            var m = Model("Mutfak2D_KarKatman", l, Vector3.zero, new Vector3(0f, 0.711f, 0f), d2);
            if (m != null) Golgesiz(m);
            else Primitif(PrimitiveType.Cube, l, "Kar", new Vector3(0f, 0.3f, 0f), new Vector3(3f, 0.6f, 1.2f), malzHaritasi["MutfakKar"], d2);
            l.gameObject.SetActive(false);
            katmanlar[k] = l;
        }
        return c;
    }
}
