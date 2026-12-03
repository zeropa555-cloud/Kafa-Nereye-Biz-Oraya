// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CocukTren.cs
// Mekanik: Çocuk Odası 5. bölümü (#44 Tren Makası): yerde ahşap oyuncak tren seti, iki makas kolu;
//          sayfada aynı yolu izleyen vagon.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çocuk Odası 5. bölümü (#44 Tren Makası): yerde ahşap oyuncak tren seti, iki makas kolu; sayfada aynı yolu izleyen vagon.
// Odadaki ray düzeni sayfanın yukarıdan görünüşüdür: sayfada yukarı giden kol odada arkaya (duvara doğru) gider.
// Kids' Room level 5 (#44 Train Switch): a wooden toy train set on the floor with two switch levers; on the page a wagon follows the same track.
// The room layout is the page seen from above: a branch that climbs on the page runs back (toward the wall) in the room.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    // 37. bölüm: Tren Makası (No 36, x 2088..2134) — Level 37: Train Switch
    static void BolumTren()
    {
        CocukMateryalleri();
        var b = YeniBolum(36, "Tren Makası",
            "KAFA sayfadaki vagona binsin: vagon yolun sonuna gidip bekler, sonra başa döner. Yol iki makasta ayrılır. BEDEN odadaki oyuncak tren setinin makas kollarını çevirsin: 1. makas serbest, 2. makas yaylı ve birkaç saniye sonra kendiliğinden düze döner. KAFA vagonun hangi yoldan çıkışa gideceğini görür ve \"şimdi!\" diye seslensin.",
            new Vector3(2093f, 1.2f, 0f), true, new Vector3(2091f, 1.1f, 46f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // ---- 2D: başlangıç istasyonu | raylar (iki makas) | yüksek çıkış istasyonu — start station | track (two switches) | high exit station
        Kutu2D(t, "Zemin_Bas", 2094f, -0.5f, 8f, 1f, mKagitZemin);       // 2090 .. 2098, üstü 0 — top 0
        Kutu2D(t, "Zemin_Son", 2130f, 1.5f, 8f, 3f, mKagitZemin);        // 2126 .. 2134, üstü 3 — top 3
        Cikis(b, 2131.5f, 3f, out GameObject _);
        KalemYasakAlan(t, 2097f, 2127f, -12f, 24f);
        Tabela(t, "Vagona bin! Yolu makaslar seçer:\nBEDEN kolları çevirir", new Vector3(2094f, 3.4f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Çıkmaz!", new Vector3(2116.5f, 3.6f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Köprü yıkık!", new Vector3(2121.5f, 1.4f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Makas 2 yaylı:\nkısa süre açık kalır", new Vector3(2112f, 5.2f, -0.4f), Quaternion.identity, 0.042f, new Color32(42, 44, 51, 255), d2);

        Vector2 p0 = new Vector2(2099.6f, 0f), j1 = new Vector2(2106f, 0f), j2 = new Vector2(2114f, 0f);
        Vector2[] ortak = { p0, j1 };
        Vector2[] ust1 = { j1, new Vector2(2110f, 2f), new Vector2(2116f, 2f) };
        Vector2[] duz1 = { j1, j2 };
        Vector2[] ust2 = { j2, new Vector2(2120f, 3f), new Vector2(2124f, 3f) };
        Vector2[] duz2 = { j2, new Vector2(2120f, 0f) };

        // Raylar (güvertenin 0,86 altında; yukarı kollar biraz geride: kesişen yüzler titremesin) — rails (0.86 below the deck; the up branches sit a bit back so crossing faces don't flicker)
        void Ray2D(Vector2[] p, float z)
        {
            for (int i = 1; i < p.Length; i++)
            {
                Vector2 a = p[i - 1], c = p[i], f = c - a;
                var k = new GameObject("Ray2D").transform;
                k.SetParent(t, false); k.gameObject.layer = d2;
                k.position = new Vector3((a.x + c.x) / 2f, (a.y + c.y) / 2f - 0.86f, z);
                k.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(f.y, f.x) * Mathf.Rad2Deg);
                var m = Model("Cocuk2D_Ray", k, Vector3.zero, new Vector3(f.magnitude + 0.04f, 0.34f, 0.615f), d2, false);
                if (m != null) Golgesiz(m);
            }
        }
        Ray2D(ortak, 0f); Ray2D(duz1, 0f); Ray2D(duz2, 0f); Ray2D(ust1, 0.1f); Ray2D(ust2, 0.1f);
        void Tampon2D(Vector2 uc, float z)
        {
            var k = new GameObject("Tampon2D").transform;
            k.SetParent(t, false); k.gameObject.layer = d2; k.position = new Vector3(uc.x + 1.75f, uc.y - 0.86f, z);
            var m = Model("Cocuk2D_Tampon", k, Vector3.zero, new Vector3(0f, 0.7f, 0f), d2);
            if (m != null) Golgesiz(m);
        }
        Tampon2D(ust1[2], 0.1f); Tampon2D(duz2[1], 0f); Tampon2D(ust2[2], 0.1f);
        // Raylar derenin üstünde: vagondan düşen KAFA suya düşer ve başa döner — the track runs over a stream: KAFA falling off lands in the water and goes back to the start
        BahceMiknatisMateryalleri();
        const float dereY = -3f;
        for (int i = 0; i < 12; i++)
        {
            var nh = new GameObject("Dere2D").transform;
            nh.SetParent(t, false); nh.gameObject.layer = d2; nh.position = new Vector3(2090f + 4f * i, dereY, 0f);
            var nm = Model("Cocuk2D_Nehir", nh, Vector3.zero, new Vector3(0f, 1.38f, 0f), d2);
            if (nm != null) Golgesiz(nm);
        }
        var su = new GameObject("Dere_Tehlike");
        su.layer = d2; su.transform.SetParent(t, false); su.transform.position = new Vector3(2112f, dereY - 0.35f, 0f);
        var sc = su.AddComponent<BoxCollider2D>(); sc.isTrigger = true; sc.size = new Vector2(28f, 0.6f);
        su.AddComponent<Tehlike2D>();
        // Ahşap sehpa ayakları: rayları dereye bağlar (her köşede ve uzun düzlüklerde) — wooden trestles tie the track down to the stream
        var ayakX = new System.Collections.Generic.HashSet<int>();
        foreach (var yolP in new[] { ortak, duz1, duz2, ust1, ust2 })
            for (int i = 0; i < yolP.Length; i++)
            {
                var noktalar = new System.Collections.Generic.List<Vector2> { yolP[i] };
                if (i > 0 && Vector2.Distance(yolP[i - 1], yolP[i]) > 5f) noktalar.Add((yolP[i - 1] + yolP[i]) / 2f);
                foreach (var q in noktalar)
                {
                    if (!ayakX.Add(Mathf.RoundToInt(q.x * 10f) * 100 + Mathf.RoundToInt(q.y * 10f))) continue;
                    // 1 m'lik bölümler üst üste (esnetilmez: çaprazlar diken gibi uzamasın), derenin içine kadar — 1 m sections stacked (no stretching), down into the stream
                    float ust = q.y - 0.86f - 0.33f;
                    for (float y = ust; y > dereY - 0.6f; y -= 1f)
                    {
                        var a2 = new GameObject("Ayak2D").transform;
                        a2.SetParent(t, false); a2.gameObject.layer = d2; a2.position = new Vector3(q.x, y, 0.4f);
                        var am2 = Model("Cocuk2D_Ayak", a2, Vector3.zero, new Vector3(0.84f, 1f, 0.3f), d2, false);
                        if (am2 != null) Golgesiz(am2);
                    }
                }
            }
        void Sus2D(string model, Vector3 p, float boy)
        {
            var k = new GameObject(model).transform;
            k.SetParent(t, false); k.gameObject.layer = d2; k.position = p;
            var m = Model(model, k, Vector3.zero, new Vector3(0f, boy, 0f), d2);
            if (m != null) Golgesiz(m);
        }
        Sus2D("Cocuk2D_Tepe", new Vector3(2118.6f, 2f - 0.86f, 0.3f), 2.05f);            // Çıkmazın girilmez levhası — the dead end's no-entry sign
        Sus2D("Cocuk2D_KirikKopru", new Vector3(2122.1f, -1.2f, 0.1f), 2.101f);           // Yıkık köprünün sarkan ucu — the broken bridge's hanging end
        Sus2D("Cocuk2D_Istasyon", new Vector3(2130f, 3f, 0.8f), 3.59f);                   // Çıkış istasyonu saçağı — exit station canopy
        // Makas işaretleri (ok: yukarı ya da düz) — switch signals (arrow: up or straight)
        var oklar = new Transform[2];
        float[] isaretX = { 2104f, 2112f };
        for (int i = 0; i < 2; i++)
        {
            var d = new GameObject("MakasIsareti_" + (i + 1)).transform;
            d.SetParent(t, false); d.gameObject.layer = d2; d.position = new Vector3(isaretX[i], -0.86f, 0.5f);
            var dm = Model("Cocuk2D_IsaretDirek", d, Vector3.zero, new Vector3(0f, 1.97f, 0f), d2);
            if (dm != null) Golgesiz(dm);
            var ok = new GameObject("Ok").transform;
            ok.SetParent(d, false); ok.localPosition = new Vector3(0f, 1.65f, -0.12f); ok.gameObject.layer = d2;
            ok.localRotation = Quaternion.Euler(0f, 180f, 0f);
            var om = Model("Cocuk2D_IsaretOk", ok, Vector3.zero, new Vector3(0f, 0.32f, 0f), d2);
            if (om != null) Golgesiz(om);
            oklar[i] = ok;
        }
        // Vagon: kinematik, üstü yürünür, üstündekini taşır — the wagon: kinematic, walkable top, carries whoever stands on it
        var vg = new GameObject("Vagon2D");
        vg.layer = d2; vg.transform.SetParent(t, false); vg.transform.position = new Vector3(p0.x, p0.y, 0f);
        var vc = vg.AddComponent<BoxCollider2D>(); vc.size = new Vector2(3f, 0.3f); vc.offset = new Vector2(0f, -0.15f);
        var vrb = vg.AddComponent<Rigidbody2D>(); vrb.bodyType = RigidbodyType2D.Kinematic; vrb.interpolation = RigidbodyInterpolation2D.Interpolate;
        vg.AddComponent<GolgePlatform>();
        var vm = Model("Cocuk2D_Vagon", vg.transform, Vector3.zero, new Vector3(0f, 0.905f, 0f), d2);
        if (vm != null) Golgesiz(vm);
        else Primitif(PrimitiveType.Cube, vg.transform, "Guverte", new Vector3(0f, -0.15f, 0f), new Vector3(3f, 0.3f, 1f), malzHaritasi["OyuncakSari"], d2);

        // ---- 3D: çocuk odası; ortada oyuncak tren masası (sayfanın yukarıdan görünüşü), önünde makas paneli, istasyon masada
        // 3D: kids' room; a toy train table in the middle (the page seen from above), the switch panel in front, the station on the table
        Oda3D(t, new Vector3(2110f, 0f, 50f), new Vector2(44f, 20f));
        CocukKabuk(t, 2110f, 44f, 1, 50f, true);
        BahceMiknatisMateryalleri();   // Dere suyu — stream water
        if (!malzHaritasi.ContainsKey("CocukKece"))
        {
            malzHaritasi["CocukKece"] = Mat("3D_CocukKece", new Color32(104, 168, 86, 255), false, 0.05f);
            malzHaritasi["CocukBalast"] = Mat("3D_CocukBalast", new Color32(150, 146, 140, 255), false, 0.05f);
            malzHaritasi["CocukLambaYesil"] = Mat("3D_CocukLambaYesil", new Color32(90, 255, 120, 255), true);
            malzHaritasi["CocukLambaSari"] = Mat("3D_CocukLambaSari", new Color32(255, 214, 70, 255), true);
        }
        const float S = 1.6f, z0 = 47f, zo = 1.6f, masaUst = 0.45f, rayBoy = 0.151f * 1.3f, rayUst = masaUst + rayBoy;
        var masa = new GameObject("TrenMasasi");
        masa.layer = d3; masa.transform.SetParent(t, false); masa.transform.position = new Vector3(2112f, 0f, 49.6f); masa.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        if (Model("Cocuk_TrenMasasi", masa.transform, Vector3.zero, new Vector3(0f, 2.224f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, masa.transform, "Masa", new Vector3(0f, masaUst / 2f, 0f), new Vector3(32f, masaUst, 8f), malzHaritasi["CocukKece"], d3);
        var mc = masa.AddComponent<BoxCollider>(); mc.center = new Vector3(0f, masaUst / 2f, 0f); mc.size = new Vector3(32.3f, masaUst, 8.2f);
        Vector3 Oda(Vector2 p) => new Vector3(p.x, masaUst, z0 + p.y * zo);
        // Raylar 1 m'lik parçalarla döşenir (traversler esnemez); kollar biraz yüksekte: kesişen balast yüzleri titremesin
        // Track is laid in 1 m pieces (sleepers don't stretch); branches sit slightly higher so crossing ballast faces don't flicker
        void Ray3D(Vector2[] p, float ek)
        {
            for (int i = 1; i < p.Length; i++)
            {
                Vector3 a = Oda(p[i - 1]), c = Oda(p[i]), f = c - a;
                int n = Mathf.Max(1, Mathf.CeilToInt(f.magnitude));
                float yaw = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
                for (int k = 0; k < n; k++)
                {
                    var r = DuvarKok(t, "OyuncakRay", a + f * ((k + 0.5f) / n) + Vector3.up * (ek + 0.002f * (k % 2)), yaw);
                    Model("Cocuk_RayParca", r, Vector3.zero, new Vector3(0.62f * 1.3f, rayBoy, f.magnitude / n + 0.01f), d3, false);
                }
            }
        }
        Ray3D(ortak, 0f); Ray3D(duz1, 0f); Ray3D(duz2, 0f); Ray3D(ust1, 0.008f); Ray3D(ust2, 0.016f);
        void Tampon3D(Vector2[] p)
        {
            Vector3 a = Oda(p[p.Length - 2]), c = Oda(p[p.Length - 1]), f = (c - a).normalized;
            Oyuncak(t, "Cocuk_RayTampon", c + f * 3.7f + Vector3.up * rayBoy, 0.485f * S, Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg);
        }
        Tampon3D(ust1); Tampon3D(duz2); Tampon3D(ust2);
        // Tren: lokomotif önde, yük vagonu ortada, yolcu vagonu arkada — the train: engine in front, flatcar in the middle, coach at the back
        var tren = new GameObject("OyuncakTren").transform;
        tren.SetParent(t, false); tren.position = new Vector3(p0.x, rayUst, z0); tren.rotation = Quaternion.Euler(0f, 90f, 0f); tren.gameObject.layer = d3;
        Model("Cocuk_TrenLokomotif", tren, new Vector3(0f, 0f, 1.35f * S), new Vector3(0f, 0.927f * S, 0f), d3);
        Model("Cocuk_TrenVagon", tren, Vector3.zero, new Vector3(0f, 0.632f * S, 0f), d3);
        Model("Cocuk_TrenYolcu", tren, new Vector3(0f, 0f, -1.25f * S), new Vector3(0f, 0.743f * S, 0f), d3);
        Oyuncak(t, "Cocuk_Istasyon", new Vector3(2099f, masaUst, 49f), 1.454f * S, 180f);
        // Makas paneli: masanın önünde; üstünde iki kol, önünde her kol için sarı (düz) ve yeşil (yukarı) lamba
        // The switch panel in front of the table: two levers on top, a yellow (straight) and a green (up) lamp for each lever in front
        const float P = 1.4f;
        var panel = new GameObject("MakasPaneli");
        panel.layer = d3; panel.transform.SetParent(t, false); panel.transform.position = new Vector3(2110f, 0f, 44.2f); panel.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
        Model("Cocuk_MakasPaneli", panel.transform, Vector3.zero, new Vector3(0f, 1.162f * P, 0f), d3);
        var pc = panel.AddComponent<BoxCollider>(); pc.center = new Vector3(0f, 0.6f, 0f); pc.size = new Vector3(2.7f * P, 1.2f, 1.0f * P);
        var kollar = new Transform[2];
        var yLamba = new GameObject[2]; var dLamba = new GameObject[2];
        var ta = b.gameObject.AddComponent<TrenAlani>();
        for (int i = 0; i < 2; i++)
        {
            float lx = (-0.55f + i * 1.1f) * P;   // Panelin yerelinde (yaw 180: x ve z aynı yönde) — in the panel's local space (yaw 180: x and z keep their sense)
            var kol = new GameObject("MakasKolu_" + (i + 1));
            kol.layer = d3; kol.transform.SetParent(panel.transform, false); kol.transform.localPosition = new Vector3(-lx, 1.02f * P, 0.15f * P);
            var sap = new GameObject("Sap").transform;
            sap.SetParent(kol.transform, false); sap.gameObject.layer = d3;
            Model("Cocuk_MakasKolSap", sap, Vector3.zero, new Vector3(0f, 0.96f * 1.3f, 0f), d3);
            var c = kol.AddComponent<BoxCollider>(); c.center = new Vector3(0f, 0.6f, 0f); c.size = new Vector3(0.7f, 1.3f, 0.7f);
            var al = kol.AddComponent<TrenAleti>(); al.Alan = ta; al.No = i;
            kollar[i] = sap;
            for (int d = 0; d < 2; d++)
            {
                var lm = new GameObject(d == 0 ? "LambaDuz" : "LambaYukari");
                lm.layer = d3; lm.transform.SetParent(panel.transform, false); lm.transform.localPosition = new Vector3(-(lx + (d == 0 ? -0.2f : 0.2f) * P), 0.88f * P, 0.5f * P);
                var m = Model(d == 0 ? "Cocuk_LambaSari" : "Cocuk_LambaYesil", lm.transform, Vector3.zero, new Vector3(0f, 0.12f * P, 0f), d3);
                if (m != null) Golgesiz(m);
                if (d == 0) dLamba[i] = lm; else yLamba[i] = lm;
            }
        }
        Tabela(t, "MAKAS PANELİ\nsarı: düz  ·  yeşil: yukarı", new Vector3(2110f, 2.75f, 44.2f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        Tabela(t, "KÖPRÜ YIKIK", new Vector3(2124.5f, 1.4f, z0), Quaternion.identity, 0.03f, new Color32(181, 70, 52, 255), d3);
        ta.YukariLamba = yLamba; ta.DuzLamba = dLamba;

        ta.Bolum = b; ta.Ortak = ortak; ta.Ust1 = ust1; ta.Duz1 = duz1; ta.Ust2 = ust2; ta.Duz2 = duz2;
        ta.Vagon = vrb; ta.Oklar = oklar; ta.Tren3D = tren; ta.Kollar = kollar;
        ta.RayUst = rayUst; ta.OdaZ0 = z0; ta.OdaZOlcek = zo; ta.Hiz = 3f; ta.Bekleme = 3f; ta.YayliSure = 3f;

        // Süsler: istasyon rayın başında, pano, dolap, sandık, yatak, bloklar, halı — decor
        Model("Cocuk_Pano", DuvarKok(t, "Pano", new Vector3(2110f, 2.3f, 59.97f), 180f), Vector3.zero, new Vector3(6f, 1.4f, 0.12f), d3, false);
        Tabela(t, "MAKAS: kolu çevir\nvagon yolu değiştirir", new Vector3(2110f, 4.15f, 59.95f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        Oyuncak(t, "Cocuk_Dolap", new Vector3(2090.8f, 0f, 59.5f), 3.06f, 180f);
        Oyuncak(t, "Cocuk_Sandik", new Vector3(2102f, 0f, 59.25f), 1.109f, 180f);
        Oyuncak(t, "Cocuk_Yatak", new Vector3(2127.5f, 0f, 57.6f), 1.466f, 0f);
        Oyuncak(t, "Cocuk_Bloklar", new Vector3(2120f, 0f, 42.2f), 1.08f, -20f);
        Model("Cocuk_Hali", DuvarKok(t, "Hali", new Vector3(2094f, 0.002f, 43.2f), 0f), Vector3.zero, new Vector3(0f, 0.047f, 0f), d3);
        Cikis3D(b, new Vector3(2128f, 0f, 46f));
    }
}
