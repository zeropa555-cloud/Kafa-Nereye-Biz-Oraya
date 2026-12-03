// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CocukKatlama.cs
// Mekanik: Çocuk Odası 4. bölümü (#41 Sayfa Katlama): BEDEN dev masal kitabının sayfasını katlar,
//          KAFA'nın sayfası da kat çizgisinden katlanır.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çocuk Odası 4. bölümü (#41 Sayfa Katlama): BEDEN dev masal kitabının sayfasını katlar, KAFA'nın sayfası da kat çizgisinden katlanır.
// Kids' Room level 4 (#41 Page Folding): BEDEN folds the page of a giant storybook, and KAFA's page folds along its crease too.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    // 33. bölüm: Sayfa Katlama (No 32, x 1690; Çocuk Odası ile Son Sayfa arasındaki boş yer) — Level 33: Page Folding
    static void BolumKatlama()
    {
        var b = YeniBolum(32, "Sayfa Katlama",
            "BEDEN odadaki dev masal kitabının sayfasına tıklayıp katlasın: KAFA'nın sayfası da kat çizgisinden katlanır ve sağdaki basamak sol tarafa gelir. KAFA basamağa çıksın, BEDEN sayfayı geri açınca basamak KAFA'yı karşıya taşır. Karşıdaki şalter BEDEN'in kapısını açar.",
            new Vector3(1690f, 1.2f, 0f), true, new Vector3(1692f, 1.1f, 47f));   // Kilit yok (bitiş için şart): kapıyı şalter açar — no lock (required to finish); the switch opens the door
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;   // Gölge yok — no shadows

        // 2D: başlangıç | 14 m boşluk (kalem tutmaz) ve kat çizgisi x 1700 | kanatta basamak (d 4..7,5) | son zemin, şalter, çıkış
        // 2D: start | 14 m gap (no pen) with the crease at x 1700 | the step on the flap (d 4..7.5) | last floor, switch, exit
        const float katX = 1700f;
        Kutu2D(t, "Zemin_Bas", 1691f, -2f, 10f, 4f, mKagitZemin);           // 1686 .. 1696, üstü 0
        Kutu2D(t, "Zemin_Son", 1718f, -2f, 16f, 4f, mKagitZemin);           // 1710 .. 1726, üstü 0
        var basamak = Kutu2D(t, "Katlanir_Basamak", katX + 5.75f, 0.75f, 3.5f, 0.5f, mKagitZemin);   // d 4 .. 7,5; üstü 1
        var rb = basamak.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        basamak.AddComponent<GolgePlatform>();
        KalemYasakAlan(t, 1695f, 1711f, -12f, 24f);
        Salter(b, 1714f);
        Cikis(b, 1723f, out GameObject _);
        Tabela(t, "BEDEN kitabı katlarsa\nbu sayfa da katlanır", new Vector3(1691f, 4.6f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "ŞALTER\nBEDEN'in kapısını açar", new Vector3(1714f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        // Dönen kâğıt kanadı: kat çizgisinde menteşe, blokların arkasında (z 1,2), kameraya doğru kalkar — the turning paper flap: hinged at the crease, behind the blocks
        CocukMateryalleri();
        var kanat = new GameObject("KatlamaKanadi").transform;
        kanat.SetParent(t, false); kanat.position = new Vector3(katX, 0f, 1.2f); kanat.gameObject.layer = d2;
        var kg = Model("Cocuk2D_KatlamaKagidi", kanat, Vector3.zero, new Vector3(0f, 9f, 0f), d2);
        if (kg != null) Golgesiz(kg);

        var ka = b.gameObject.AddComponent<KatlamaAlani>();
        ka.Bolum = b; ka.KatX = katX;
        ka.Basamaklar = new[] { rb }; ka.Uzaklik = new[] { 5.75f };
        ka.Kanat2D = kanat; ka.Sure = 3.2f;

        // 3D: çocuk odası; masal kitabı ortada, karton kale bölmesi ve kapısı (KAFA'nın şalteri açar), çıkış bölmenin ardında
        // 3D: kids' room; the storybook in the middle, a cardboard castle partition and gate (KAFA's switch opens it), the exit behind the partition
        Oda3D(t, new Vector3(1709f, 0f, 50f), new Vector2(40f, 20f));
        CocukKabuk(t, 1709f, 40f, 1, 50f, true);
        Kutu3D(t, "Bolme_A", new Vector3(1720f, 1.5f, 47.5f), new Vector3(1f, 3f, 15f), mDuvar3D);
        Kutu3D(t, "Bolme_B", new Vector3(1720f, 1.5f, 59f), new Vector3(1f, 3f, 2f), mDuvar3D);
        var kapi = Kutu3D(t, "Kapi3D", new Vector3(1720f, 1.5f, 56.5f), new Vector3(0.6f, 3f, 3f), mKapi3D);
        kapi.AddComponent<KapiInen>().Bolum = b;
        b.KapiGecisX = 1720.8f;
        KaleMateryalleri();
        foreach (var ad in new[] { "Bolme_A", "Bolme_B" })
        {
            var bolme = t.Find(ad);
            if (bolme == null) continue;
            var s = bolme.localScale;
            int n = Mathf.Max(1, Mathf.RoundToInt(s.z / 2f));
            float boy = s.z / n, z0 = bolme.position.z - s.z / 2f;
            bool tamam = true;
            for (int i = 0; i < n; i++)
                tamam &= Model("Cocuk_KaleDuvar", DuvarKok(t, "KaleDuvar", new Vector3(bolme.position.x, 0f, z0 + (i + 0.5f) * boy), 0f), Vector3.zero, new Vector3(1.1f, 3.47f, boy), d3, false) != null;
            if (tamam) bolme.GetComponent<Renderer>().enabled = false;
        }
        if (Model("Cocuk_KaleKapi", kapi.transform, Vector3.zero, new Vector3(0.6f, 3f, 3f), d3, false) != null)
            kapi.GetComponent<Renderer>().enabled = false;
        Cikis3D(b, new Vector3(1725f, 0f, 46f));

        // Masal kitabı: sehpa + kapaklar + sol sayfa; sağ sayfa sırtın üstündeki menteşede döner — the storybook: table + covers + left page; the right page turns on the hinge above the spine
        var kitap = new GameObject("KatlamaKitabi").transform;
        kitap.SetParent(t, false); kitap.position = new Vector3(1706f, 0f, 52.5f); kitap.gameObject.layer = d3;
        Model("Cocuk_KatlamaKitabi", kitap, Vector3.zero, new Vector3(0f, 1.084f, 0f), d3);
        var mentese = new GameObject("SayfaMentese").transform;
        mentese.SetParent(kitap, false); mentese.localPosition = new Vector3(0f, 1.065f, 0f); mentese.gameObject.layer = d3;
        Model("Cocuk_KatlamaSayfa", mentese, Vector3.zero, new Vector3(2.155f, 0f, 0f), d3);
        var kc = kitap.gameObject.AddComponent<BoxCollider>();
        kc.center = new Vector3(0f, 0.6f, 0f); kc.size = new Vector3(4.8f, 1.2f, 3.2f);
        kitap.gameObject.AddComponent<KatlamaAleti>().Alan = ka;
        ka.Sayfa3D = mentese; ka.Merkez = kitap;
        Tabela(t, "KİTAP: sol tık\nsayfayı katla / aç", new Vector3(1706f, 0.2f, 50.6f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);

        // Süsler (kitabın ve kapının yolu boş) — decor (the paths to the book and the gate stay clear)
        Model("Cocuk_Pano", DuvarKok(t, "Pano", new Vector3(1702f, 2.3f, 59.97f), 180f), Vector3.zero, new Vector3(6f, 1.4f, 0.12f), d3, false);
        Tabela(t, "Kitap katlanırsa\nKAFA'nın sayfası da katlanır", new Vector3(1702f, 4.15f, 59.95f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        Oyuncak(t, "Cocuk_Dolap", new Vector3(1690.8f, 0f, 59.5f), 3.06f, 180f);
        Oyuncak(t, "Cocuk_Sandik", new Vector3(1712.5f, 0f, 59.25f), 1.109f, 180f);
        Oyuncak(t, "Cocuk_Bloklar", new Vector3(1714f, 0f, 42.5f), 1.08f, -20f);
        Model("Cocuk_Hali", DuvarKok(t, "Hali", new Vector3(1700f, 0.002f, 46f), 0f), Vector3.zero, new Vector3(0f, 0.047f, 0f), d3);
        Oyuncak(t, "Cocuk_Yatak", new Vector3(1727.5f, 0f, 57.6f), 1.466f, 0f);
    }
}
