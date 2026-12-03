// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.SonSayfa.cs
// Mekanik: 40. bölüm — Son Sayfa (büyük final): her dünyadan bir imza mekaniği art arda, odalar
//          zinciri hâlinde.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// 40. bölüm — Son Sayfa (büyük final): her dünyadan bir imza mekaniği art arda, odalar zinciri hâlinde.
// Sayfada KAFA soldan sağa sekiz istasyondan geçer; her istasyonun sayfası o dünyanın kâğıdı ve Blender parçalarıyla giyinir.
// Odada BEDEN birbirine kitap kemerleriyle açılan sekiz odadan geçer: masa → mutfak → çocuk odası → banyo → oyun odası → bahçe →
// çatı katı → son sayfa (açık dev kitap sahnesi, kalem kemerli final). İstasyonlar: gölge + şalter, buhar, sayfa katlama, musluk,
// terazi, sulama, ip makarası; en sonda rol takası ve gizli platformlar. Kontrol noktaları SonSayfaKontrol'de.
// Level 40 — Last Page (the grand finale): one signature mechanic from every world in a row, as a chain of rooms.
// On the page KAFA crosses eight stations left to right; each station's page wears that world's paper and Blender pieces.
// In the room BEDEN walks through eight rooms joined by book arches: desk → kitchen → kids' room → bathroom → playroom → garden →
// attic → last page (a giant open-book stage, a pencil finale arch). Stations: shadow + switch, steam, page folding, tap, scale,
// watering, rope reel; at the end the role swap and the hidden platforms. Checkpoints live in SonSayfaKontrol.

using System.Linq;
using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    // İstasyonların sayfadaki başlangıç x'leri (Dunyalar'daki bölgeler de bunları kullanır) — station start x on the page (regions use them too)
    const float SonMasaX0 = 7296f, SonMutfakX0 = 7345f, SonCocukX0 = 7388f, SonBanyoX0 = 7437f, SonOyunX0 = 7466f,
                SonBahceX0 = 7502.5f, SonCatiX0 = 7546f, SonFinalX0 = 7582f, SonBitisX = 7628f;

    static void BolumSonSayfa()
    {
        SonMateryalleri();
        var b = YeniBolum(Ayar.SonSayfa, "Son Sayfa",
            "Büyük final: her dünyadan bir mekanik art arda. Masada gölge ve şalter, mutfakta buhar, çocuk odasında sayfa katlama, banyoda musluk, oyun odasında terazi, bahçede sulama, çatı katında ip makarası. En sonda mor takas noktalarına ikiniz aynı anda basın: roller değişir, gizli platformları artık öbürünüz tarif eder.",
            // Çıkış baştan açık: bu bölümde çıkışı açan plaka/hedef yok (masadaki şalter yalnız kapıyı indirir); bitiş takas + iki çıkışla olur
            // Exit open from the start: no plate/target opens it in this level (the desk switch only lowers the door); it ends via the swap + both exits
            new Vector3(7299f, 1.2f, 0f), true, new Vector3(7300f, 1.1f, 47f));
        var t = b.transform;
        b.GolgeZMin = 56f; b.GolgeZMax = 60f;   // Gölge yalnız masa istasyonunun kutularında (kutuların x aralığı) — shadows only for the desk station's boxes

        // Odalar zinciri: her oda kendi kökünde (dünya kabukları yalnız kendi odasını giydirsin); aralarda 4 m'lik kapı boşluğu
        // The chain of rooms: each room has its own root (so each world shell dresses only its own room); 4 m doorways between them
        var r1 = SonOda(b, "Masa", 7294f, 7345f, true, false, true);   // Yalnız masa kapısının üstü lentolu (kapı 4 m) — only the desk door has a lintel (4 m door)
        var r2 = SonOda(b, "Mutfak", 7346f, 7390f, false, false);
        var r3 = SonOda(b, "Cocuk", 7391f, 7435f, false, false);
        var r4 = SonOda(b, "Banyo", 7436f, 7480f, false, false);
        var r5 = SonOda(b, "Oyun", 7481f, 7525f, false, false);
        var r6 = SonOda(b, "Bahce", 7526f, 7570f, false, false);
        var r7 = SonOda(b, "Cati", 7571f, 7615f, false, false);
        var r8 = SonOda(b, "Son", 7616f, 7660f, false, true);

        SonMasaIstasyonu(b, r1);
        var mu = SonMutfakIstasyonu(b, r2);
        var ka = SonCocukIstasyonu(b, r3);
        var su = SonBanyoIstasyonu(b, r4);
        var te = SonOyunIstasyonu(b, r5);
        var sul = SonBahceIstasyonu(b, r6);
        var ma = SonCatiIstasyonu(b, r7);
        SonFinalIstasyonu(b, r8);

        // Odalar arası kitap kemerleri (Blender) — the book arches between rooms (Blender)
        foreach (float x in new[] { 7345.5f, 7390.5f, 7435.5f, 7480.5f, 7525.5f, 7570.5f, 7615.5f })
        {
            var kemer = DuvarKok(t, "GecisKemeri", new Vector3(x, 0f, 43.5f), 0f);
            Model("Son_GecisKemeri", kemer, Vector3.zero, new Vector3(0f, 3.98f, 0f), d3);
            foreach (float dz in new[] { -2.3f, 2.3f })   // Kitap sütunlarına çarpışma: BEDEN içlerine girmesin — collision on the book pillars so BEDEN can't walk into them
            {
                var c = kemer.gameObject.AddComponent<BoxCollider>();
                c.center = new Vector3(0f, 1.95f, dz); c.size = new Vector3(1.45f, 3.9f, 0.65f);
            }
        }

        // Sayfa: istasyon kâğıtları, aralarda yırtık sayfa kenarı ve başlıklar — the page: station papers, torn seams and titles between them
        SonSayfaKagitlari();
        float[] sinir = { SonMutfakX0, SonCocukX0, SonBanyoX0, SonOyunX0, SonBahceX0, SonCatiX0, SonFinalX0 };
        foreach (float x in sinir)
        {
            var k = Model("Son2D_SayfaKenari", Kok2D(t, "SayfaKenari", new Vector3(x, -8f, 1.3f)), Vector3.zero, new Vector3(0f, 30f, 0f), d2);
            if (k != null) Golgesiz(k);
        }
        var basliklar = new (float x, string ad)[] {
            (SonMasaX0 + 7f, "1 · ÇALIŞMA MASASI"), (SonMutfakX0 + 6f, "2 · MUTFAK"), (SonCocukX0 + 6f, "3 · ÇOCUK ODASI"), (SonBanyoX0 + 6f, "4 · BANYO"),
            (SonOyunX0 + 5f, "5 · OYUN ODASI"), (SonBahceX0 + 5f, "6 · BAHÇE"), (SonCatiX0 + 5f, "7 · ÇATI KATI"), (SonFinalX0 + 6f, "8 · SON SAYFA") };
        foreach (var (x, ad) in basliklar)
            Tabela(t, ad, new Vector3(x, 17f, -0.4f), Quaternion.identity, 0.07f, new Color32(60, 52, 90, 255), d2);

        // Kontrol noktaları ve istasyon yazıları — checkpoints and station HUD lines
        var kn = b.gameObject.AddComponent<SonSayfaKontrol>();
        kn.Bolum = b;
        kn.EsikX = new[] { 7346f, 7389f, 7436f, 7467f, 7503f, 7547f, 7583f };
        kn.Kafa2D = new[] { new Vector3(7348f, 1.2f, 0f), new Vector3(7391f, 1.2f, 0f), new Vector3(7435f, 1.2f, 0f), new Vector3(7469f, 1.2f, 0f),
                            new Vector3(7505f, 1.2f, 0f), new Vector3(7549f, 1.2f, 0f), new Vector3(7585f, 1.2f, 0f) };
        kn.Beden3D = new[] { new Vector3(7349f, 1.1f, 46f), new Vector3(7393f, 1.1f, 46f), new Vector3(7438f, 1.1f, 46f), new Vector3(7484f, 1.1f, 46f),
                             new Vector3(7529f, 1.1f, 46f), new Vector3(7574f, 1.1f, 46f), new Vector3(7619f, 1.1f, 46f) };
        kn.Turler = new[] { nameof(MutfakAlani), nameof(KatlamaAlani), nameof(SuAlani), nameof(TeraziAlani), nameof(SulamaAlani), nameof(MakaraAlani) };
        kn.Araliklar = new[] { new Vector2(7345f, 7390f), new Vector2(7388f, 7435f), new Vector2(7436f, 7480f), new Vector2(7466f, 7525f),
                               new Vector2(7502f, 7570f), new Vector2(7546f, 7615f) };
        // Derleyici uyarısı olmasın diye alanlar burada kullanılır (istasyonlar kendi içinde bağlandı) — keep the areas referenced
        if (mu == null || ka == null || su == null || te == null || sul == null || ma == null) Debug.LogWarning("Son Sayfa: bir istasyon eksik kuruldu — a station was not built fully");
    }

    /// <summary>Son Sayfa Blender modellerinin malzemeleri (adla eşleşir) — materials of the Last Page Blender models (matched by name)</summary>
    static void SonMateryalleri()
    {
        if (malzHaritasi.ContainsKey("SonKagit")) return;
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("SonKagit", new Color32(247, 242, 224, 255), 0.05f);
        M("SonKagitKoyu", new Color32(219, 209, 184, 255), 0.05f);
        M("SonYazi", new Color32(51, 56, 77, 255), 0.1f);
        M("SonKapakKirmizi", new Color32(168, 41, 46, 255), 0.35f);
        M("SonKapakMavi", new Color32(46, 82, 158, 255), 0.35f);
        M("SonKapakYesil", new Color32(51, 128, 87, 255), 0.35f);
        M("SonKapakSari", new Color32(235, 179, 56, 255), 0.35f);
        M("SonAltin", new Color32(237, 184, 71, 255), 0.75f);
        M("SonKurdele", new Color32(199, 31, 51, 255), 0.4f);
        M("SonMor", new Color32(120, 70, 200, 255), 0.35f);
        M("SonKalemSari", new Color32(250, 199, 51, 255), 0.4f);
        M("SonKalemAhsap", new Color32(235, 189, 133, 255), 0.1f);
        M("SonKalemUc", new Color32(41, 41, 46, 255), 0.3f);
        M("SonSilgi", new Color32(242, 140, 158, 255), 0.1f);
        M("SonMetal", new Color32(199, 204, 209, 255), 0.7f);
        M("SonIp", new Color32(219, 194, 140, 255), 0.05f);
    }

    /// <summary>Odalar zincirinin bir odası: zemin (kapı boşluğunun altına uzanır), uzun duvarlar, uç duvarlar; sağ uçta (son oda hariç)
    /// z 41,5..45,5 arası 4 m kapı boşluğu (masa odasında üstünde 4 m'den başlayan lento). Adlar dünya kabuklarının beklediği gibi (Zemin3D, Duvar_*).
    /// One room of the chain: a floor (running under the doorway), long walls, end walls; at the right end (except the last room) a 4 m doorway
    /// at z 41.5..45.5 (in the desk room with a lintel from 4 m up). Names match what the world shells expect (Zemin3D, Duvar_*).</summary>
    static Transform SonOda(Bolum b, string ad, float x0, float x1, bool solDuvar, bool sonOda, bool lento = false)
    {
        var kok = new GameObject("Oda_" + ad).transform;
        kok.SetParent(b.transform, false); kok.gameObject.layer = d3;
        float sag = sonOda ? x1 : x1 + 1f;   // Zemin kapı boşluğunun altına uzanır — the floor runs under the doorway
        float gx = x1 - x0, cx = (x0 + x1) / 2f;
        Kutu3D(kok, "Zemin3D", new Vector3((x0 + sag) / 2f, -0.5f, 50f), new Vector3(sag - x0, 1f, 20f), mZemin3D);
        Kutu3D(kok, "Duvar_Sol", new Vector3(cx, 1.5f, 60.5f), new Vector3(gx + 1f, 3f, 1f), mDuvar3D);
        Kutu3D(kok, "Duvar_Sag", new Vector3(cx, 1.5f, 39.5f), new Vector3(gx + 1f, 3f, 1f), mDuvar3D);
        if (solDuvar) Kutu3D(kok, "Duvar_Arka", new Vector3(x0 - 0.5f, 1.5f, 50f), new Vector3(1f, 3f, 20f), mDuvar3D);
        if (sonOda) Kutu3D(kok, "Duvar_On", new Vector3(x1 + 0.5f, 1.5f, 50f), new Vector3(1f, 3f, 20f), mDuvar3D);
        else
        {
            const float k0 = 41.5f, k1 = 45.5f;
            Kutu3D(kok, "Duvar_On_A", new Vector3(x1 + 0.5f, 1.5f, (40f + k0) / 2f), new Vector3(1f, 3f, k0 - 40f), mDuvar3D);
            Kutu3D(kok, "Duvar_On_B", new Vector3(x1 + 0.5f, 1.5f, (k1 + 60f) / 2f), new Vector3(1f, 3f, 60f - k1), mDuvar3D);
            // Lento yalnız masa odasında: öbür dünya kabukları her "Duvar_" parçasını yerden tavana uzatıyor, lento kapıyı kapatıyordu
            // A lintel only in the desk room: the other world shells stretch every "Duvar_" piece floor to ceiling, so the lintel sealed the doorway
            if (lento) Kutu3D(kok, "Duvar_On_Lento", new Vector3(x1 + 0.5f, 4.5f, (k0 + k1) / 2f), new Vector3(1f, 1f, k1 - k0), mDuvar3D);   // Masa kabuğu alt kenarı korur — the desk shell keeps its bottom edge
        }
        return kok;
    }

    // ---------------- 1 · Çalışma Masası: gölge basamağı, kalem köprüsü, şalter (BEDEN'in kapısı) ----------------
    // 1 · Desk: the shadow step, the pen bridge, the switch (BEDEN's door)
    static void SonMasaIstasyonu(Bolum b, Transform oda)
    {
        var t = b.transform;
        Kutu2D(t, "Zemin", 7310f, -0.5f, 28f, 1f, mKagitZemin);          // 7296 .. 7324
        Kutu2D(t, "Basamak", 7309f, 0.6f, 2f, 1.2f, mKagitZemin);
        Kutu2D(t, "Duvar", 7315.5f, 1.8f, 1f, 3.6f, mEngel);              // Zıplayarak aşılmaz: gölge basamağı gerek — can't be jumped: needs a shadow step
        SilgiIzi(t, 7307.5f, 7318.5f, 9f);
        Kutu2D(t, "Zemin_Son", 7338f, -0.5f, 14f, 1f, mKagitZemin);       // 7331 .. 7345 (7 m boşluk: kalemle köprü — a 7 m gap: draw a bridge)
        Salter(b, 7334f);
        Tabela(t, "BEDEN'in kutularının\ngölgesi lazım", new Vector3(7312.5f, 5.2f, -0.4f), Quaternion.identity, 0.06f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "ŞALTER\nüstünde dur: BEDEN'in kapısı açılır", new Vector3(7334f, 3f, -0.4f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d2);

        IsikSeridi(b, 7296f, 7330f);
        var k1 = Kutu(new Vector3(7302f, 0.6f, 52f), "Kutu_Son_a", b);
        var k2 = Kutu(new Vector3(7305f, 0.6f, 54f), "Kutu_Son_b", b);
        foreach (var k in new[] { k1, k2 })
        {
            var gy = k.GetComponent<GolgeYansitici>();
            if (gy != null) { gy.XMin = SonMasaX0; gy.XMax = SonMutfakX0; }   // Gölge yalnız bu istasyonda — shadow only at this station
        }
        b.Kutular = new[] { k1, k2 };

        // Kapı: oda 1'in sağ ucundaki boşlukta, KAFA şaltere basınca iner — the door in room 1's right doorway, sinks when KAFA is on the switch
        var kapi = Kutu3D(t, "Kapi3D", new Vector3(7345.5f, 2f, 43.5f), new Vector3(0.6f, 4f, 4f), mKapi3D);
        var ki = kapi.AddComponent<KapiInen>(); ki.Bolum = b; ki.Derinlik = 4.05f;
        b.KapiGecisX = 7346.3f;

        MasaKabuk(oda, 7294f, 7345f, 7320f);
        MasaOdaGiydir(oda);
        MasaKutuGiydir(k1, "Masa_PastelKutu", 1.193f);
        MasaKutuGiydir(k2, "Masa_NotKupuPembe", 1.119f);
        if (Model("Masa_KitapKapi", kapi.transform, Vector3.zero, new Vector3(0.6f, 4f, 4f), d3, false) != null)
            kapi.GetComponent<Renderer>().enabled = false;
        Tabela(t, "Bu kapıyı KAFA açar\n(sayfadaki şaltere basınca)", new Vector3(7344.6f, 2.6f, 43.5f), Quaternion.Euler(0f, 90f, 0f), 0.045f, new Color32(42, 44, 51, 255), d3);
        Model("Masa_NotKagidi", DuvarKok(oda, "NotKagidi", new Vector3(7312f, 2.2f, 59.995f), 180f), Vector3.zero, new Vector3(4.8f, 1.444f, 0.03f), d3, false);
        Tabela(t, "IŞIKTAKİ KUTULARIN GÖLGESİ SAYFAYA DÜŞER\nkutuyu tut (sol tık), F ile sabitle", new Vector3(7312f, 2.2f, 59.95f), Quaternion.identity, 0.05f, new Color32(42, 44, 51, 255), d3);
        Oyuncak(oda, "Masa_Kalemlik", new Vector3(7296f, 0f, 41.4f), 2.621f, 0f);
        Oyuncak(oda, "Masa_Zimba", new Vector3(7322f, 0f, 41f), 0.757f, 0f);
        Oyuncak(oda, "Masa_KitapYigini", new Vector3(7336f, 0f, 58.6f), 1.634f, 0f);
    }

    // ---------------- 2 · Mutfak: ocak yanınca ızgaralardan buhar yükselir ----------------
    // 2 · Kitchen: when the stove is lit, steam rises from the vents
    static MutfakAlani SonMutfakIstasyonu(Bolum b, Transform oda)
    {
        var t = b.transform;
        MutfakMateryalleri();
        var a = b.gameObject.AddComponent<MutfakAlani>();
        a.Bolum = b;
        Kutu2D(t, "Zemin_Bas", 7352f, -2f, 14f, 4f, mKagitZemin);         // 7345 .. 7359, üstü 0
        Kutu2D(t, "Cukur_1", 7360.5f, -2.5f, 3f, 3f, mKagitZemin);        // 7359 .. 7362, üstü -1
        Kutu2D(t, "Kayalik", 7368.5f, 2f, 13f, 8f, mKagitZemin);          // 7362 .. 7375, üstü 6
        Kutu2D(t, "Cukur_2", 7376.5f, -2f, 3f, 4f, mKagitZemin);          // 7375 .. 7378, üstü 0
        Kutu2D(t, "Raf", 7383f, 5.5f, 10f, 11f, mKagitZemin);             // 7378 .. 7388, üstü 11
        KalemYasakAlan(t, 7346f, 7389f, -4f, 18f);
        a.Buharlar = new[] { BuharSutunu(t, 7360.5f, -1f, 8f), BuharSutunu(t, 7376.5f, 0f, 13f) };
        Tabela(t, "Buharın tepesinde süzül,\nsonra yana atla", new Vector3(7368.5f, 9f, -0.4f), Quaternion.identity, 0.04f, new Color32(181, 70, 52, 255), d2);

        Ocak3D(b, a, new Vector3(7365f, 0f, 58f));
        var ocak = t.Find("Ocak");
        if (ocak != null) ocak.SetParent(oda, true);
        MutfakKabuk(oda, 7368f, 44f);
        MutfakModelMateryalleri();
        if (!malzHaritasi.ContainsKey("MutfakCay"))
        {
            malzHaritasi["MutfakCay"] = Mat("3D_MutfakCay", new Color32(170, 52, 20, 255), false, 0.7f);
            malzHaritasi["MutfakSimit"] = Mat("3D_MutfakSimit", new Color32(200, 124, 60, 255), false, 0.2f);
            malzHaritasi["MutfakSusam"] = Mat("3D_MutfakSusam", new Color32(246, 230, 180, 255), false, 0.1f);
            malzHaritasi["MutfakZeytin"] = Mat("3D_MutfakZeytin", new Color32(36, 34, 30, 255), false, 0.7f);
            malzHaritasi["MutfakPeynir"] = Mat("3D_MutfakPeynir", new Color32(250, 248, 232, 255), false, 0.2f);
        }
        if (ocak != null) OcakGiydir(ocak, a);
        Oyuncak(oda, "Mutfak_Tezgah", new Vector3(7357.6f, 0f, 59.45f), 1.586f, 180f);
        Model("Mutfak_KepceAskisi", DuvarKok(oda, "KepceAskisi", new Vector3(7357.6f, 2.65f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.75f, 0f), d3);
        Oyuncak(oda, "Mutfak_Lavabo", new Vector3(7360.7f, 0f, 59.45f), 1.36f, 180f);
        Model("Mutfak_KaraTahta", DuvarKok(oda, "KaraTahta", new Vector3(7375f, 2.6f, 59.99f), 180f), Vector3.zero, new Vector3(0f, 1.64f, 0f), d3);
        Tabela(t, "Ocak yanınca KAFA'nın sayfasında buhar çıkar.\nKAFA tepeye varınca söndürebilirsin", new Vector3(7375f, 2.65f, 59.7f), Quaternion.identity, 0.033f, new Color32(240, 240, 230, 255), d3);
        Oyuncak(oda, "Mutfak_Semaver", new Vector3(7381.6f, 0f, 59.2f), 1.856f, 180f);
        Oyuncak(oda, "Mutfak_KahvaltiMasasi", new Vector3(7370f, 0f, 49f), 1.05f, 0f);
        return a;
    }

    // ---------------- 3 · Çocuk Odası: masal kitabının sayfası katlanınca KAFA'nın sayfası da katlanır ----------------
    // 3 · Kids' room: folding the storybook page folds KAFA's page too
    static KatlamaAlani SonCocukIstasyonu(Bolum b, Transform oda)
    {
        var t = b.transform;
        const float katX = 7404f;
        Kutu2D(t, "Zemin_Bas", 7394f, -2f, 12f, 4f, mKagitZemin);           // 7388 .. 7400, üstü 0
        Kutu2D(t, "Zemin_Son", 7425.5f, -2f, 23f, 4f, mKagitZemin);         // 7414 .. 7437, üstü 0
        var basamak = Kutu2D(t, "Katlanir_Basamak", katX + 5.75f, 0.75f, 3.5f, 0.5f, mKagitZemin);
        var rb = basamak.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        basamak.AddComponent<GolgePlatform>();
        KalemYasakAlan(t, 7399f, 7415f, -12f, 24f);
        Tabela(t, "BEDEN kitabı katlarsa\nbu sayfa da katlanır", new Vector3(7393f, 4.6f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);

        CocukMateryalleri();
        var kanat = new GameObject("KatlamaKanadi").transform;
        kanat.SetParent(t, false); kanat.position = new Vector3(katX, 0f, 1.2f); kanat.gameObject.layer = d2;
        var kg = Model("Cocuk2D_KatlamaKagidi", kanat, Vector3.zero, new Vector3(0f, 9f, 0f), d2);
        if (kg != null) Golgesiz(kg);
        var ka = b.gameObject.AddComponent<KatlamaAlani>();
        ka.Bolum = b; ka.KatX = katX;
        ka.Basamaklar = new[] { rb }; ka.Uzaklik = new[] { 5.75f };
        ka.Kanat2D = kanat; ka.Sure = 3.2f;

        CocukKabuk(oda, 7413f, 44f, 1, 50f, true);
        var kitap = new GameObject("KatlamaKitabi").transform;
        kitap.SetParent(oda, false); kitap.position = new Vector3(7410f, 0f, 52.5f); kitap.gameObject.layer = d3;
        Model("Cocuk_KatlamaKitabi", kitap, Vector3.zero, new Vector3(0f, 1.084f, 0f), d3);
        var mentese = new GameObject("SayfaMentese").transform;
        mentese.SetParent(kitap, false); mentese.localPosition = new Vector3(0f, 1.065f, 0f); mentese.gameObject.layer = d3;
        Model("Cocuk_KatlamaSayfa", mentese, Vector3.zero, new Vector3(2.155f, 0f, 0f), d3);
        var kc = kitap.gameObject.AddComponent<BoxCollider>();
        kc.center = new Vector3(0f, 0.6f, 0f); kc.size = new Vector3(4.8f, 1.2f, 3.2f);
        kitap.gameObject.AddComponent<KatlamaAleti>().Alan = ka;
        ka.Sayfa3D = mentese; ka.Merkez = kitap;
        Tabela(t, "KİTAP: sol tık\nsayfayı katla / aç", new Vector3(7410f, 0.2f, 50.6f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        Model("Cocuk_Pano", DuvarKok(oda, "Pano", new Vector3(7406f, 2.3f, 59.97f), 180f), Vector3.zero, new Vector3(6f, 1.4f, 0.12f), d3, false);
        Tabela(t, "Kitap katlanırsa\nKAFA'nın sayfası da katlanır", new Vector3(7406f, 4.15f, 59.95f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        Oyuncak(oda, "Cocuk_Dolap", new Vector3(7394f, 0f, 59.5f), 3.06f, 180f);
        Oyuncak(oda, "Cocuk_Bloklar", new Vector3(7420f, 0f, 42.5f), 1.08f, -20f);
        Oyuncak(oda, "Cocuk_SallananAt", new Vector3(7428f, 0f, 57.5f), 1.3f, 200f);
        Model("Cocuk_Hali", DuvarKok(oda, "Hali", new Vector3(7404f, 0.002f, 46f), 0f), Vector3.zero, new Vector3(0f, 0.047f, 0f), d3);
        return ka;
    }

    // ---------------- 4 · Banyo: musluk açılınca sayfada su ve kâğıt gemiler yükselir ----------------
    // 4 · Bathroom: opening the tap raises the water and the paper boats on the page
    static SuAlani SonBanyoIstasyonu(Bolum b, Transform oda)
    {
        var t = b.transform;
        Kutu2D(t, "Havuz_Taban", 7444.5f, -3.5f, 15f, 1f, mKagitZemin);     // 7437 .. 7452
        Kutu2D(t, "Zemin_Ucurum", 7459f, 0.25f, 14f, 8.5f, mKagitZemin);   // 7452 .. 7466, üstü 4,5
        Kutu2D(t, "Raf_Tavan", 7455f, 10.75f, 6f, 6.5f, mKagitZemin);      // 7452 .. 7458, y 7,5 .. 14 (raf ağzı 3 m — shelf gap 3 m)
        KalemYasakAlan(t, 7434f, 7467f, -4f, 16f);
        var a = SuKur(b, 7437f, 7452f, -3f, 5f, 0.8f, 0f, 0.35f, false);
        a.Gemiler = new[] { KagitGemi(t, "Gemi_1", 7440.5f, -2.75f, 3f), KagitGemi(t, "Gemi_2", 7446.5f, -2.75f, 3f) };
        a.GemiTaban = new[] { -2.75f, -2.75f };
        Tabela(t, "Rafa girmek için\ngemi tam hizada olmalı", new Vector3(7455f, 9.2f, -1.2f), Quaternion.identity, 0.045f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "Suya düşme!", new Vector3(7444.5f, -1.4f, -0.9f), Quaternion.identity, 0.045f, new Color32(52, 120, 200, 255), d2);

        Kuvet(b, a, 7440f, 7457f);
        BanyoKabuk(oda, 7458f);
        a.Yuzenler = a.Yuzenler.Concat(MuslukSusleri(oda, 7458f, 7440f, 7457f, 58f)).ToArray();
        Tabela(t, "Sayfadaki su küvetle birlikte yükselir.\nKAFA \"DUR!\" deyince musluğu kapat", new Vector3(7470f, 2.2f, 59.95f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d3);
        return a;
    }

    // ---------------- 5 · Oyun Odası: terazi sayfadaki iki platformu taşır ----------------
    // 5 · Playroom: the scale carries two platforms on the page
    static TeraziAlani SonOyunIstasyonu(Bolum b, Transform oda)
    {
        TeraziMateryalleri();
        var t = b.transform;
        Kutu2D(t, "Zemin_Bas", 7471f, -2f, 10f, 4f, mKagitZemin);         // 7466 .. 7476, üstü 0
        var sol = TeraziPlatformu(t, "Terazi_Sol", 7478f, 0f, 4f, 0.5f);   // 7476 .. 7480
        Kutu2D(t, "Duvar", 7481.5f, -2.25f, 2f, 19.5f, mKagitZemin);      // 7480,5 .. 7482,5, y -12 .. 7,5
        var sag = TeraziPlatformu(t, "Terazi_Sag", 7485f, 0f, 4f, 0.5f);   // 7483 .. 7487
        Kutu2D(t, "Raf", 7495f, 1f, 15f, 10f, mKagitZemin);               // 7487,5 .. 7502,5, üstü 6
        KalemYasakAlan(t, 7470f, 7504f, -12f, 18f);
        Tabela(t, "SOL", new Vector3(7478f, 10f, -0.4f), Quaternion.identity, 0.05f, new Color32(181, 70, 52, 255), d2);
        Tabela(t, "SAĞ", new Vector3(7485f, 10f, -0.4f), Quaternion.identity, 0.05f, new Color32(52, 100, 200, 255), d2);

        const float ipTepe = 14f, mR = 0.6f;
        var mIp = malzHaritasi["TeraziIp"];
        var kiris = Kutu2D(t, "Makara_Kiris", 7481.5f, ipTepe + 1.4f, 10f, 0.4f, malzHaritasi["TeraziAhsap"]);
        Object.DestroyImmediate(kiris.GetComponent<BoxCollider2D>());
        Transform Makara(string ad, float x)
        {
            Model("OyunOdasi_MakaraAski", t, new Vector3(x, ipTepe, -0.3f), new Vector3(0f, 1.31f, 0f), d2);
            var tek = new GameObject(ad).transform;
            tek.SetParent(t, false); tek.position = new Vector3(x, ipTepe, -0.3f); tek.gameObject.layer = d2;
            if (Model("OyunOdasi_Makara", tek, Vector3.zero, new Vector3(0f, 1.32f, 0f), d2) == null)
                Primitif(PrimitiveType.Cylinder, tek, "Teker", Vector3.zero, new Vector3(1.2f, 0.1f, 1.2f), mTeraziGovde, d2).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return tek;
        }
        var solMakara = Makara("Makara_Sol", 7478f + mR);
        var sagMakara = Makara("Makara_Sag", 7485f - mR);
        Primitif(PrimitiveType.Cube, t, "Ip_Ust", new Vector3(7481.5f, ipTepe + mR, -0.35f), new Vector3(7f - 2f * mR, 0.08f, 0.08f), mIp, d2);
        var solIp = Primitif(PrimitiveType.Cube, t, "Ip_Sol", new Vector3(7478f, ipTepe - 7f, -0.35f), new Vector3(0.08f, 14f, 0.08f), mIp, d2).transform;
        var sagIp = Primitif(PrimitiveType.Cube, t, "Ip_Sag", new Vector3(7485f, ipTepe - 7f, -0.35f), new Vector3(0.08f, 14f, 0.08f), mIp, d2).transform;

        var a = b.gameObject.AddComponent<TeraziAlani>();
        a.Bolum = b;
        a.SolPlatform = sol; a.SagPlatform = sag;
        a.TabanY = 0f; a.Adim = 2f; a.EnFazla = 3; a.Kalinlik = 0.5f;
        a.SolMakara = solMakara; a.SagMakara = sagMakara; a.SolIp = solIp; a.SagIp = sagIp;
        a.IpTepeY = ipTepe; a.MakaraYaricap = mR;

        const float cx = 7503f, tx = cx - 2f, tz = 57f, kaideY = 0.289f, gobekY = 2.7f + kaideY, kefeY = 0.5f + kaideY;
        var terazi = new GameObject("Terazi");
        terazi.layer = d3; terazi.transform.SetParent(oda, false); terazi.transform.position = new Vector3(tx, 0f, tz);
        Model("Terazi_Kaide", terazi.transform, Vector3.zero, new Vector3(0f, kaideY, 0f), d3);
        if (Model("Terazi_Govde", terazi.transform, Vector3.up * kaideY, new Vector3(0f, 2.82f, 0f), d3) == null)
            Kutu3D(terazi.transform, "Direk", new Vector3(tx, 1.35f, tz), new Vector3(0.3f, 2.7f, 0.3f), mTeraziGovde);
        var gc = terazi.AddComponent<BoxCollider>(); gc.center = new Vector3(0f, 1.4f + kaideY, 0f); gc.size = new Vector3(0.9f, 2.8f, 0.9f);
        var kcol = terazi.AddComponent<BoxCollider>(); kcol.center = new Vector3(0f, kaideY / 2f, 0f); kcol.size = new Vector3(2.2f, kaideY, 2.2f);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(terazi.transform, false); kol.position = new Vector3(tx, gobekY, tz);
        if (Model("Terazi_Kol", kol, Vector3.zero, new Vector3(6.38f, 0f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, kol, "Kiris", Vector3.zero, new Vector3(6.2f, 0.16f, 0.16f), mTeraziGovde, d3);
        a.Kol = kol;
        Rigidbody Kefe(string ad, float x)
        {
            var k = new GameObject(ad);
            k.layer = d3; k.transform.SetParent(terazi.transform, false); k.transform.position = new Vector3(x, kefeY, tz);
            var c = k.AddComponent<BoxCollider>(); c.center = new Vector3(0f, -0.14f, 0f); c.size = new Vector3(2.6f, 0.28f, 2.6f);
            var rbk = k.AddComponent<Rigidbody>(); rbk.isKinematic = true; rbk.interpolation = RigidbodyInterpolation.Interpolate;
            if (Model("Terazi_Kefe", k.transform, Vector3.zero, new Vector3(0f, 2.338f, 0f), d3) == null)
                Primitif(PrimitiveType.Cylinder, k.transform, "Tabak", new Vector3(0f, -0.12f, 0f), new Vector3(2.6f, 0.12f, 2.6f), mTeraziKefe, d3);
            return rbk;
        }
        a.SolTabak = Kefe("Kefe_Sol", tx - 3f);
        a.SagTabak = Kefe("Kefe_Sag", tx + 3f);
        a.KolYari = 3f; a.AciAdim = 4f; a.EnAltY = 0.3f;
        Tabela(t, "SOL KEFE", new Vector3(tx - 3f, 0.15f, tz - 1.45f), Quaternion.identity, 0.035f, new Color32(181, 70, 52, 255), d3);
        Tabela(t, "SAĞ KEFE", new Vector3(tx + 3f, 0.15f, tz - 1.45f), Quaternion.identity, 0.035f, new Color32(52, 100, 200, 255), d3);
        Tabela(t, "TERAZİ: kefelere kutu koy\nağır taraf iner", new Vector3(tx, 4.5f, tz + 0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d3);
        OyunOdasiKabuk(oda, cx);
        TeraziSusleri(oda, cx);
        Oyuncak(oda, "Oyun_KitapRafi", new Vector3(cx - 18.5f, 0f, 59.65f), 2.87f, 180f);

        // Terazi kutuları: gölgesi sayfaya düşmez (gölge masa istasyonuna özel) — the scale boxes cast no shadow (shadows belong to the desk station)
        var kutular = new[]
        {
            Kutu(new Vector3(cx - 16f, 0.6f, 53f), "Kutu_SonTerazi_1", b),
            Kutu(new Vector3(cx - 13.5f, 0.6f, 53f), "Kutu_SonTerazi_2", b),
            Kutu(new Vector3(cx - 11f, 0.6f, 53f), "Kutu_SonTerazi_3", b),
        };
        foreach (var k in kutular)
        {
            var gy = k.GetComponent<GolgeYansitici>();
            if (gy != null) { gy.XMin = 1f; gy.XMax = 0f; }
        }
        b.Kutular = b.Kutular.Concat(kutular).ToArray();
        return a;
    }

    // ---------------- 6 · Bahçe: kovayla tarhı sula, sayfadaki fasulye sırığı büyüsün ----------------
    // 6 · Garden: water a bed with the can, the beanstalk on the page grows
    static SulamaAlani SonBahceIstasyonu(Bolum b, Transform oda)
    {
        var t = b.transform;
        Kutu2D(t, "Zemin_Bas", 7507.25f, -2f, 9.5f, 4f, mKagitZemin);     // 7502,5 .. 7512, üstü 0
        Kutu2D(t, "Zemin_Son", 7539.5f, 2.7f, 13f, 5.4f, mKagitZemin);    // 7533 .. 7546, üstü 5,4
        KalemYasakAlan(t, 7512f, 7533f, -12f, 24f);
        Tabela(t, "BEDEN tarhı sularsa\nsırık büyür", new Vector3(7507f, 3.4f, -0.4f), Quaternion.identity, 0.045f, new Color32(42, 44, 51, 255), d2);
        var sa = SulamaKur(b, t, oda, 542f, 565f);   // Sayfa 6970 → 7512, oda 6983 → 7548 — page and room offsets
        BahceKabuk(oda, 7548f, 44f);
        Model("Bahce_Pano", DuvarKok(oda, "Pano", new Vector3(7533f, 1.6f, 59.97f), 180f), Vector3.zero, new Vector3(0f, 1.732f, 0f), d3);
        Tabela(t, "Kovayı al, tarhın yanına götür\nTarha sol tık: dök\nKova boşalınca makarada doldur", new Vector3(7533f, 2.4f, 59.88f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d3);
        Oyuncak(oda, "Bahce_Cuce", new Vector3(7566.5f, 0f, 58.4f), 0.9f, 200f);
        Oyuncak(oda, "Bahce_Aycicegi", new Vector3(7528f, 0f, 59f), 2.85f, 90f);
        return sa;
    }

    // ---------------- 7 · Çatı Katı: makarayı sar, iki asansör ipte birbirini dengeler ----------------
    // 7 · Attic: wind the reel, the two lifts balance each other on the rope
    static MakaraAlani SonCatiIstasyonu(Bolum b, Transform oda)
    {
        CatiMateryalleri();
        var t = b.transform;
        Kutu2D(t, "Zemin_Bas", 7550.25f, -2f, 8.5f, 4f, mKagitZemin);     // 7546 .. 7554,5
        Kutu2D(t, "Raf", 7561.4f, 5.6f, 3.6f, 0.8f, mKagitZemin);         // 7559,6 .. 7563,2, üstü 6
        Kutu2D(t, "Zemin_Son", 7575.1f, 3.5f, 13.8f, 17f, mKagitZemin);   // 7568,2 .. 7582, üstü 12
        KalemYasakAlan(t, 7546f, 7584f, -12f, 24f);
        Tabela(t, "BEDEN sararsa sol asansör çıkar,\nbırakırsa sağdaki", new Vector3(7550f, 4.5f, -0.4f), Quaternion.identity, 0.04f, new Color32(42, 44, 51, 255), d2);
        Rigidbody2D Asansor(string ad, float x, float y)
        {
            var go = new GameObject(ad);
            go.layer = d2; go.transform.SetParent(t, false); go.transform.position = new Vector3(x, y, 0f);
            var c = go.AddComponent<BoxCollider2D>(); c.offset = new Vector2(0f, -0.15f); c.size = new Vector2(2.6f, 0.3f);
            var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            if (SayfaModeli("Cati_Asansor", go.transform, Vector3.zero, new Vector3(0f, 2.025f, 0f)) == null)
                Primitif(PrimitiveType.Cube, go.transform, "Palet", new Vector3(0f, -0.15f, 0f), new Vector3(2.6f, 0.3f, 0.9f), malzHaritasi["CatiAhsapAcik"], d2);
            return rb;
        }
        const float ax = 7557f, bx = 7565.6f, kasnakY = 15f;
        var aa = Asansor("Asansor_Sol", ax, 0f);
        var bb = Asansor("Asansor_Sag", bx, 12f);
        var kiris = Primitif(PrimitiveType.Cube, t, "Kiris", new Vector3((ax + bx) / 2f, kasnakY + 1.6f, 0.2f), new Vector3(15f, 0.8f, 1f), mCatiKiris2D, d2);
        kiris.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var kasnaklar = new Transform[2];
        float[] kx = { ax + 0.5f, bx - 0.5f };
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
        var ma = b.gameObject.AddComponent<MakaraAlani>();
        ma.Bolum = b;
        ma.AsansorA = aa; ma.AX = ax; ma.ATaban = 0f; ma.AYukseklik = 6f;
        ma.AsansorB = bb; ma.BX = bx; ma.BTaban = 3f; ma.BYukseklik = 9f;
        ma.KasnakY = kasnakY; ma.IpA = ipA.transform; ma.IpB = ipB.transform; ma.Kasnaklar = kasnaklar;
        ma.SarmaHizi = 0.2f; ma.GeriHizi = 0.12f;

        const float x0 = 7571f;
        var kok = CatiModelKoku(oda, "Makara", new Vector3(x0 + 14.7f, 0f, 58.6f), 1f, out Transform ic);
        if (Model("Cati_Makara", ic, Vector3.zero, new Vector3(0f, 3.679f, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, ic, "Sehpa", new Vector3(0f, 0.5f, 0f), new Vector3(1.3f, 1f, 0.9f), malzHaritasi["CatiAhsapKoyu"], d3);
        var tambur = new GameObject("Tambur").transform;
        tambur.SetParent(ic, false); tambur.localPosition = new Vector3(0f, 1.05f, 0f); tambur.gameObject.layer = d3;
        if (Model("Cati_MakaraTambur", tambur, Vector3.zero, new Vector3(0f, 0.725f, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, tambur, "Tambur", Vector3.zero, new Vector3(0.35f, 0.5f, 0.35f), malzHaritasi["CatiAhsapAcik"], d3).transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        var mc = kok.gameObject.AddComponent<BoxCollider>();
        mc.center = new Vector3(0f, 0.75f, 0f); mc.size = new Vector3(1.9f, 1.5f, 1.0f);
        kok.gameObject.AddComponent<MakaraAleti>().Alan = ma;
        ma.Tambur = tambur; ma.Merkez = kok;
        Tabela(t, "MAKARA: sol tık basılı tut\nsar · bırakınca ip geri kayar", new Vector3(x0 + 14.7f, 0.15f, 55.7f), Quaternion.identity, 0.035f, new Color32(42, 44, 51, 255), d3);
        CatiOdaSusleri(oda, x0);
        return ma;
    }

    // ---------------- 8 · Son Sayfa: rol takası, gizli platformlar, final ----------------
    // 8 · Last Page: the role swap, the hidden platforms, the finale
    static void SonFinalIstasyonu(Bolum b, Transform oda)
    {
        var t = b.transform;
        Kutu2D(t, "Zemin_Takas", 7590f, -2f, 16f, 4f, mKagitZemin);       // 7582 .. 7598, üstü 0
        SilgiIzi(t, 7597f, 7613f, 14f);                                     // Kalem tutmaz: gizli platformlarla geçilir — no pen: cross on the hidden platforms
        GizliPlatform(t, 7601f, 0.6f);
        GizliPlatform(t, 7605.5f, 1.4f);
        GizliPlatform(t, 7609.5f, 0.6f);
        Kutu2D(t, "Zemin_Son", 7620f, -2f, 16f, 4f, mKagitZemin);         // 7612 .. 7628, üstü 0
        Cikis(b, 7624f, out GameObject _);
        var pankart = Model("Son2D_Pankart", Kok2D(t, "Pankart", new Vector3(7624f, 5.2f, 0.6f)), Vector3.zero, new Vector3(6.47f, 0f, 0f), d2);
        if (pankart != null) Golgesiz(pankart);
        foreach (var (x, y) in new[] { (7586f, 7.5f), (7603f, 9f), (7616f, 7f), (7630f, 8.5f) })
        {
            var y2 = Model("Son_KagitYildiz", Kok2D(t, "Yildiz2D", new Vector3(x, y, 0.8f)), Vector3.zero, new Vector3(0f, 0.9f, 0f), d2);
            if (y2 != null) Golgesiz(y2);
        }

        // Oda: masa odası gibi kitap duvarlı; ortada açık dev kitap sahnesi, sonda kalem kemerli çıkış, tavandan kurdeleler
        // The room: book-walled like the desk rooms; the giant open-book stage in the middle, the pencil-arch exit at the end, ribbons from the ceiling
        MasaKabuk(oda, 7616f, 7660f, 7630f);
        MasaOdaGiydir(oda);
        TakasKur(b, 7590f, new Vector3(7624f, 0f, 50f));
        var sahne = DuvarKok(oda, "KitapSahne", new Vector3(7641f, 0f, 52f), 0f);
        if (Model("Son_KitapSahne", sahne, Vector3.zero, new Vector3(10.2f, 0f, 0f), d3) != null)
        {
            var sc = sahne.gameObject.AddComponent<BoxCollider>();
            sc.center = new Vector3(0f, 0.14f, 0f); sc.size = new Vector3(10.2f, 0.28f, 7.2f);   // Üstüne çıkılır (basamak 0,3) — walkable (step 0.3)
        }
        Cikis3D(b, new Vector3(7654f, 0f, 46f));
        var kemer = Model("Son_FinalKemer", DuvarKok(oda, "FinalKemer", new Vector3(7654f, 0f, 48.2f), 0f), Vector3.zero, new Vector3(0f, 4.629f, 0f), d3);
        if (kemer != null)
            foreach (float s in new[] { -2.2f, 2.2f })   // Kalem sütunlarına çarpışma — collision on the pencil pillars
            {
                var c = kemer.AddComponent<BoxCollider>();
                c.center = kemer.transform.InverseTransformPoint(new Vector3(7654f + s, 2.2f, 48.2f));
                c.size = new Vector3(0.5f, 4.4f, 0.5f) / Mathf.Max(0.001f, kemer.transform.lossyScale.y);
            }
        foreach (var (x, z) in new[] { (7622f, 46f), (7634f, 56f), (7646f, 44f), (7650f, 57f) })
            Model("Son_Kurdele", DuvarKok(oda, "Kurdele", new Vector3(x, MasaTavanY, z), Random.Range(0f, 360f)), Vector3.zero, new Vector3(0f, 3.561f, 0f), d3);
        foreach (var (x, y, z, yaw) in new[] { (7620f, 3.2f, 59.9f, 180f), (7628f, 2.6f, 59.9f, 180f), (7638f, 3.4f, 59.9f, 180f), (7659.4f, 2.8f, 52f, -90f) })
            Model("Son_KagitYildiz", DuvarKok(oda, "Yildiz", new Vector3(x, y, z), yaw), Vector3.zero, new Vector3(0f, 0.8f, 0f), d3);
        Oyuncak(oda, "Masa_KitapYigini", new Vector3(7632f, 0f, 58.4f), 1.634f, 0f);
        Oyuncak(oda, "Masa_Kalemlik", new Vector3(7618f, 0f, 58.6f), 2.621f, 0f);
    }

    /// <summary>Son Sayfa istasyonlarının sayfa kâğıtları (dünyaların kendi kâğıdı; masa ve final için çizgili defter ve yıldızlı son sayfa)
    /// The Last Page stations' page papers (each world's own paper; ruled notebook for the desk and a starry last page for the finale)</summary>
    static void SonSayfaKagitlari()
    {
        var kok = new GameObject("SonSayfaKagitlari").transform;
        SayfaKagidi(kok, "Son_Masa", 7270f, SonMutfakX0, "SonDefter", (x, y) =>
        {
            Color zemin = new Color32(250, 247, 236, 255), cizgi = new Color32(170, 196, 230, 255), kenar = new Color32(232, 120, 120, 255);
            return x % 256 >= 40 && x % 256 < 43 ? kenar : y % 32 < 2 ? cizgi : zemin;
        });
        SayfaKagidi(kok, "Son_Mutfak", SonMutfakX0, SonCocukX0, "TarifKarti", (x, y) =>
        {
            Color zemin = new Color32(250, 243, 226, 255), cizgi = new Color32(226, 120, 110, 255);
            return y % 64 < 2 ? cizgi : (x % 128 < 2 ? Color.Lerp(zemin, cizgi, 0.25f) : zemin);
        });
        SayfaKagidi(kok, "Son_Cocuk", SonCocukX0, SonBanyoX0, "RenkliKareli", RenkliKare);
        SayfaKagidi(kok, "Son_Banyo", SonBanyoX0, SonOyunX0, "BanyoKaro", (x, y) =>
        {
            Color zemin = new Color32(214, 232, 242, 255), derz = new Color32(176, 200, 218, 255);
            return x % 64 < 3 || y % 64 < 3 ? derz : zemin;
        });
        SayfaKagidi(kok, "Son_Oyun", SonOyunX0, SonBahceX0, "NoktaliKagit", NoktaliKagit);
        SayfaKagidi(kok, "Son_Bahce", SonBahceX0, SonCatiX0, "YaprakKagidi", (x, y) =>
        {
            Color zemin = new Color32(226, 240, 208, 255), yaprak = new Color32(170, 205, 140, 255);
            int d = (x + y) % 64, d2_ = (x - y + 256) % 64;
            return d < 3 || (d2_ < 2 && (y / 32) % 2 == 0) ? yaprak : zemin;
        });
        SayfaKagidi(kok, "Son_Cati", SonCatiX0, SonFinalX0, "EskiKagit", EskiKagit);
        SayfaKagidi(kok, "Son_Final", SonFinalX0, 7690f, "SonSayfaYildizli", (x, y) =>
        {
            // Krem kâğıt, ince altın çizgiler ve seyrek küçük yıldızlar — cream paper, thin gold lines and sparse little stars
            Color zemin = new Color32(250, 244, 226, 255), altin = new Color32(232, 196, 120, 255);
            int sx = x % 128 - 64, sy = y % 128 - 64;
            bool yildiz = (Mathf.Abs(sx) < 2 && Mathf.Abs(sy) < 9) || (Mathf.Abs(sy) < 2 && Mathf.Abs(sx) < 9);
            return yildiz || y % 32 < 1 ? altin : zemin;
        });
        foreach (var r in kok.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
