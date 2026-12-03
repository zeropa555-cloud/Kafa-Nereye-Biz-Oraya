// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CatiDaktilo.cs
// Mekanik: Çatı Katı 4. bölümü (#42 Daktilo): BEDEN eski daktiloda yazar, her harf KAFA'nın
//          sayfasına basamak olarak basılır, her sütunda tek harf durur.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çatı Katı 4. bölümü (#42 Daktilo): BEDEN eski daktiloda yazar, her harf KAFA'nın sayfasına basamak olarak basılır, her sütunda tek harf durur.
// Attic level 4 (#42 Typewriter): BEDEN types on an old typewriter, each letter is stamped onto KAFA's page as a step, and the ink dries fast.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    // 34. bölüm: Daktilo (No 33, x 6796) — Level 34: Typewriter
    static void BolumDaktilo()
    {
        CatiMateryalleri();
        if (!malzHaritasi.ContainsKey("CatiMurekkep"))
        {
            malzHaritasi["CatiMurekkep"] = Mat("3D_CatiMurekkep", new Color32(22, 22, 28, 255), false, 0.65f);   // Emaye siyah ve mürekkep — enamel black and ink
            malzHaritasi["CatiTus"] = Mat("3D_CatiTus", new Color32(242, 236, 220, 255), false, 0.5f);
            malzHaritasi["CatiKrom"] = Mat("3D_CatiKrom", new Color32(214, 218, 224, 255), false, 0.9f);
        }
        var b = YeniBolum(33, "Daktilo",
            "BEDEN eski daktilonun tuşlarına bassın: her harf KAFA'nın sayfasına bir basamak olarak basılır. Boşluk çubuğu boş geçer, masanın yanındaki büyük kol bir satır yukarı çıkarır, sağ düğme başa alır. Her sütunda tek harf durur: aynı sütuna yeni harf basılırsa eskisi silinir, satır sonunda yazı baştan başlar. KAFA \"harf, harf, satır!\" diye tempo tutsun ve harflerin üstünden yükselip yüksek çıkışa varsın.",
            new Vector3(6797f, 1.2f, 0f), true, new Vector3(6799f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;

        // 2D: başlangıç | 32 m boşluk (kalem tutmaz), 21 sütun x 6 satır harf yeri | 6 m yüksekte çıkış — start | 32 m gap | exit 6 m up
        Kutu2D(t, "Zemin_Bas", 6799f, -2f, 6f, 4f, mKagitZemin);           // 6796 .. 6802, üstü 0
        Kutu2D(t, "Zemin_Son", 6837f, 1f, 6f, 10f, mKagitZemin);           // 6834 .. 6840, üstü 6
        KalemYasakAlan(t, 6801f, 6835f, -12f, 24f);
        Cikis(b, 6838f, 6f, out GameObject _);
        Tabela(t, "BEDEN tuşa bastıkça\nsayfaya bir harf basılır", new Vector3(6799f, 4.4f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);

        const float x0 = 6803.1f, adim = 1.48f;
        const string metin = "KAFANEREYEBIZORAYA";
        var yuvalar = new Transform[21];
        for (int s = 0; s < yuvalar.Length; s++)
        {
            var y = new GameObject("Harf_" + (s + 1)).transform;
            y.SetParent(t, false); y.position = new Vector3(x0 + s * adim, -0.5f, 0f); y.gameObject.layer = d2;
            // Bloklar yan yana boşluksuz: aynı satırdaki harflerin arasında KAFA'nın takılacağı aralık ve köşe kalmasın
            // Blocks sit edge to edge: no gaps or corners between letters on the same line for KAFA to snag on
            var bc = y.gameObject.AddComponent<BoxCollider2D>();
            bc.size = new Vector2(adim - 0.04f, 0.96f); bc.edgeRadius = 0.02f;
            var m = Model("Cati2D_Harf_" + metin[s % metin.Length], y, Vector3.zero, new Vector3(adim - 0.04f, 1f, 1.2f), d2, false);
            if (m != null) Golgesiz(m);
            else Primitif(PrimitiveType.Cube, y, "Blok", Vector3.zero, new Vector3(1.2f, 1f, 1.2f), malzHaritasi["CatiSayfa"], d2);
            y.gameObject.SetActive(false);   // Basılınca görünür — appears when stamped
            yuvalar[s] = y;
        }
        var imlec = new GameObject("DaktiloImlec").transform;
        imlec.SetParent(t, false); imlec.position = new Vector3(x0, 0.35f, -0.3f); imlec.gameObject.layer = d2;
        var im = Model("Cati2D_DaktiloImlec", imlec, Vector3.zero, new Vector3(0f, 1.15f, 0f), d2);
        if (im != null) Golgesiz(im);

        var da = b.gameObject.AddComponent<DaktiloAlani>();
        da.Bolum = b; da.Yuvalar = yuvalar; da.X0 = x0; da.Adim = adim; da.Y0 = 0f; da.SatirAdim = 1.2f; da.SatirSayisi = 6;
        da.Imlec = imlec; da.Omur = 0f;   // 0: harfler silinmez — letters never fade

        // 3D: çatı katı odası; arka duvarda eski yazı masası ve daktilo — attic room; an old writing desk and the typewriter by the back wall
        Oda3D(t, new Vector3(6818f, 0f, 50f), new Vector2(44f, 20f));
        CatiOdaSusleri(t, 6796f);
        Oyuncak(t, "Cati_DaktiloMasasi", new Vector3(6814f, 0f, 58.6f), 1.015f, 180f);
        var kok = DuvarKok(t, "Daktilo", new Vector3(6814f, 0.86f, 58.45f), 180f);
        Model("Cati_Daktilo", kok, Vector3.zero, new Vector3(0f, 1.14f, 0f), d3);
        var saryo = new GameObject("Saryo").transform;
        saryo.SetParent(kok, false); saryo.localPosition = new Vector3(0f, 1.15f, -0.6f); saryo.gameObject.layer = d3;
        Model("Cati_DaktiloSaryo", saryo, Vector3.zero, new Vector3(0f, 1.197f, 0f), d3);
        // Tıklanan parçalar (yerel: +x izleyenin solu çünkü kök 180° dönük) — clickable parts (local +x is the viewer's left because the root is turned 180°)
        void Parca(Transform ebeveyn, string ad, Vector3 merkez, Vector3 boyut, DaktiloAlani.Tus tur)
        {
            var p = new GameObject(ad);
            p.layer = d3;
            p.transform.SetParent(ebeveyn, false);
            p.transform.localPosition = merkez;
            p.AddComponent<BoxCollider>().size = boyut;
            var a = p.AddComponent<DaktiloAleti>(); a.Alan = da; a.Tur = tur;
        }
        Parca(kok, "Tuslar", new Vector3(0f, 0.55f, 0.4f), new Vector3(2.1f, 0.45f, 0.95f), DaktiloAlani.Tus.Harf);
        Parca(kok, "BoslukCubugu", new Vector3(0f, 0.34f, 1.05f), new Vector3(1.6f, 0.14f, 0.3f), DaktiloAlani.Tus.Bosluk);   // İnce: önündeki tuşları örtmesin — thin, so it doesn't cover the keys behind it
        Parca(saryo, "SatirKolu", new Vector3(1.5f, 0.3f, 0.18f), new Vector3(0.45f, 0.7f, 0.5f), DaktiloAlani.Tus.Satir);
        Parca(saryo, "BasaDugmesi", new Vector3(-1.42f, 0f, 0f), new Vector3(0.4f, 0.45f, 0.45f), DaktiloAlani.Tus.Basa);
        da.Saryo = saryo; da.SaryoAdim = 0.06f; da.Merkez = kok;
        // Büyük satır kolu: masanın solunda yerde duran, uzaktan görülen kol; sapın açısı hangi satırda olunduğunu gösterir (6 çentik)
        // Big line lever: stands on the floor left of the desk, visible from afar; the handle's angle shows the current line (6 notches)
        var kolKok = DuvarKok(t, "SatirKoluBuyuk", new Vector3(6811.55f, 0f, 58.4f), 180f);
        if (Model("Cati_SatirKolu", kolKok, Vector3.zero, new Vector3(0f, 1.32f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, kolKok, "Ayak", new Vector3(0f, 0.45f, 0f), new Vector3(0.4f, 0.9f, 0.35f), malzHaritasi["CatiMurekkep"], d3);
        var sap = new GameObject("Sap").transform;
        sap.SetParent(kolKok, false); sap.localPosition = new Vector3(0f, 0.98f, 0f); sap.gameObject.layer = d3;
        if (Model("Cati_SatirKoluSap", sap, Vector3.zero, new Vector3(0f, 0.93f, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, sap, "Cubuk", new Vector3(0f, 0.4f, 0f), new Vector3(0.07f, 0.4f, 0.07f), malzHaritasi["CatiKrom"], d3);
        Parca(kolKok, "SatirKoluBuyuk", new Vector3(0f, 0.9f, 0f), new Vector3(1.0f, 1.8f, 0.9f), DaktiloAlani.Tus.Satir);
        da.Kol = sap;
        Tabela(t, "DAKTİLO: tuşlar harf · çubuk boşluk\nyandaki büyük kol satır · sağ düğme başa", new Vector3(6814f, 0.45f, 57.8f), Quaternion.identity, 0.03f, new Color32(240, 226, 192, 255), d3);
        Cikis3D(b, new Vector3(6836f, 0f, 44f));
    }
}
