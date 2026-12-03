// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.Dunyalar.cs
// Mekanik: Bazı bölümleri mutfağa, çocuk odasına ve bahçeye taşıyan yeni dünyaların örtülerini, dev
//          eşyalarını, oda renklerini ve sayfa kâğıtlarını kurar.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Bazı bölümleri mutfağa, çocuk odasına ve bahçeye taşıyan yeni dünyaların örtülerini, dev eşyalarını, oda renklerini ve sayfa kâğıtlarını kurar.
// Builds the new worlds (kitchen, kids' room, garden): their covers, giant props, room colors and page papers.

using System.IO;
using KafaNereye;
using UnityEditor;
using UnityEngine;

/// <summary>Mekanikler değişmez: sadece bölümlerin geçtiği yer değişir — Mechanics stay the same; only the setting changes</summary>
public static partial class RevizeSahneKurucu
{
    const string MasaDunyasi = "Çalışma Masası";

    struct Bolge
    {
        public string Ad; public float XMin, XMax;
        public Bolge(string ad, float xMin, float xMax) { Ad = ad; XMin = xMin; XMax = xMax; }
    }

    // Bölümlerin x aralıkları (5-7 mutfak, 8-10 çocuk odası, 11-13 bahçe) — Level x ranges (5-7 kitchen, 8-10 kids' room, 11-13 garden)
    static readonly Bolge[] Bolgeler =
    {
        new Bolge("Mutfak", 780f, 1262f),
        new Bolge("Çocuk Odası", 1380f, 1740f),   // 1688-1729: sayfa katlama (#41) — page folding
        new Bolge("Çocuk Odası", 1980f, 2142f),   // 2088-2134: tren makası (#44) — train switch
        new Bolge("Bahçe", 2180f, 2742f),   // 2694-2740: ev kedisi (#46) — house cat
        new Bolge("Banyo", 2780f, 3662f),
        new Bolge("Mutfak", 3980f, 4462f), // #31 ocak ve buzdolabı bölümleri — stove and fridge levels
        new Bolge("Oyun Odası", 4580f, 6162f), // #32-#40 yeni mekanikler — new mechanics #32-#40
        new Bolge("Bahçe", 6950f, 7012f),   // 6962-7004: sulama (#49) — watering
        // Son Sayfa (40): her istasyon kendi dünyasında; masa istasyonu ve final masada kalır — Last Page: each station in its own world
        new Bolge("Mutfak", SonMutfakX0, SonCocukX0),
        new Bolge("Çocuk Odası", SonCocukX0, SonBanyoX0),
        new Bolge("Banyo", SonBanyoX0, SonOyunX0),
        new Bolge("Oyun Odası", SonOyunX0, SonBahceX0),
        new Bolge("Bahçe", SonBahceX0, SonCatiX0),
        new Bolge("Çatı Katı", SonCatiX0, SonFinalX0),
        new Bolge("Çatı Katı", 6180f, 6942f),   // 6796-6840: daktilo (#42), 6876-6926: slayt makinesi (#45) — typewriter, slide projector // #47 kendine özel üç bölüm — three levels of its own
    };

    static string DunyaAdi(float x)
    {
        foreach (var b in Bolgeler) if (x >= b.XMin && x <= b.XMax) return b.Ad;
        return MasaDunyasi;
    }

    static void Dunyalar()
    {
        var kok = new GameObject("Dunyalar").transform;

        var odaRenk = new System.Collections.Generic.Dictionary<string, (Material zemin, Material duvar)>
        {
            ["Mutfak"] = (Mat("Dunya_Mutfak_Zemin", new Color32(236, 232, 222, 255), false, 0.35f), Mat("Dunya_Mutfak_Duvar", new Color32(160, 210, 196, 255))),
            ["Çocuk Odası"] = (Mat("Dunya_Cocuk_Zemin", new Color32(232, 196, 150, 255)), Mat("Dunya_Cocuk_Duvar", new Color32(158, 198, 240, 255))),
            ["Bahçe"] = (Mat("Dunya_Bahce_Zemin", new Color32(112, 172, 84, 255)), Mat("Dunya_Bahce_Duvar", new Color32(150, 106, 66, 255))),
            ["Oyun Odası"] = (Mat("Dunya_OyunOdasi_Zemin", new Color32(214, 170, 120, 255)), Mat("Dunya_OyunOdasi_Duvar", new Color32(250, 204, 130, 255))),
            ["Çatı Katı"] = (Mat("Dunya_CatiKati_Zemin", new Color32(150, 108, 72, 255)), Mat("Dunya_CatiKati_Duvar", new Color32(196, 170, 138, 255))),
            ["Banyo"] = (Mat("Dunya_Banyo_Zemin", new Color32(124, 146, 172, 255), false, 0.3f), Mat("Dunya_Banyo_Duvar", new Color32(172, 160, 220, 255))), // Gözü yormasın: beyaz yerine koyu karo — Easy on the eyes: darker tiles instead of white
        };
        foreach (var b in Object.FindObjectsByType<Bolum>())
        {
            string ad = DunyaAdi(b.Baslangic2D.position.x);
            b.Dunya = ad;
            if (!odaRenk.TryGetValue(ad, out var r)) continue;
            foreach (var rd in b.GetComponentsInChildren<Renderer>(true))
            {
                if (rd.gameObject.layer != d3) continue;
                if (rd.sharedMaterial == mZemin3D) rd.sharedMaterial = r.zemin;
                else if (rd.sharedMaterial == mDuvar3D) rd.sharedMaterial = r.duvar;
            }
        }

        Dunya2DGiydir(); // RevizeSahneKurucu.Dunya2D.cs: KAFA'nın platformları dünyaya özel — KAFA's platforms per world

        Mutfak(kok);
        CocukOdasi(kok, 1380f, 1662f, true);
        CocukOdasi(kok, 1980f, 2142f, false);
        Bahce(kok);
        Ortu(kok, "Bahce_2", 6950f, 7012f, DunyaMat("Cim", new Color32(126, 186, 92, 255)));   // Sulama bölümünün çimi — the watering level's lawn
        Banyo(kok); // RevizeSahneKurucu.Banyo.cs
        MutfakYeni(kok); // RevizeSahneKurucu.Mutfak.cs
        OyunOdasi(kok); // RevizeSahneKurucu.OyunOdasi.cs
        CatiKati(kok); // RevizeSahneKurucu.CatiKati.cs

        // KAFA'nın sayfası: her dünyanın kendi kâğıdı (defterin önünde) — KAFA's page: each world's own paper (in front of the notebook)
        SayfaKagidi(kok, "Mutfak", 780f, 1262f, "TarifKarti", (x, y) =>
        {
            Color zemin = new Color32(250, 243, 226, 255), cizgi = new Color32(226, 120, 110, 255);
            return y % 64 < 2 ? cizgi : (x % 128 < 2 ? Color.Lerp(zemin, cizgi, 0.25f) : zemin);
        });
        SayfaKagidi(kok, "Mutfak_2", 3980f, 4462f, "TarifKarti", (x, y) =>
        {
            Color zemin = new Color32(250, 243, 226, 255), cizgi = new Color32(226, 120, 110, 255);
            return y % 64 < 2 ? cizgi : (x % 128 < 2 ? Color.Lerp(zemin, cizgi, 0.25f) : zemin);
        });
        SayfaKagidi(kok, "Oyun Odası", OyunOdasiX0, OyunOdasiX1, "NoktaliKagit", NoktaliKagit);
        SayfaKagidi(kok, "Çatı Katı", CatiX0, CatiX1, "EskiKagit", EskiKagit);
        SayfaKagidi(kok, "Çocuk Odası", 1380f, 1662f, "RenkliKareli", RenkliKare);
        SayfaKagidi(kok, "Çocuk Odası", 1980f, 2142f, "RenkliKareli", RenkliKare);
        SayfaKagidi(kok, "Bahçe", 2180f, 2742f, "YaprakKagidi", (x, y) =>
        {
            Color zemin = new Color32(226, 240, 208, 255), yaprak = new Color32(170, 205, 140, 255);
            int d = (x + y) % 64, d2_ = (x - y + 256) % 64;
            return d < 3 || (d2_ < 2 && (y / 32) % 2 == 0) ? yaprak : zemin;
        });

        SayfaKagidi(kok, "Bahçe_2", 6950f, 7012f, "YaprakKagidi", (x, y) =>
        {
            Color zemin = new Color32(226, 240, 208, 255), yaprak = new Color32(170, 205, 140, 255);
            int d = (x + y) % 64, d2_ = (x - y + 256) % 64;
            return d < 3 || (d2_ < 2 && (y / 32) % 2 == 0) ? yaprak : zemin;
        });

        foreach (var c in kok.GetComponentsInChildren<Renderer>()) c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static Color RenkliKare(int x, int y)
    {
        Color[] pastel = { new Color32(255, 214, 224, 255), new Color32(214, 232, 255, 255), new Color32(255, 244, 200, 255), new Color32(214, 246, 222, 255) };
        int i = ((x / 64) + 2 * (y / 64)) % pastel.Length;
        bool cizgi = x % 64 < 2 || y % 64 < 2;
        return cizgi ? new Color32(255, 255, 255, 255) : pastel[i];
    }

    static Material DunyaMat(string ad, Color32 renk, float parlak = 0.25f) => Mat("Dunya_" + ad, renk, false, parlak);

    static Transform Esyakok(Transform kok, string ad, Vector3 konum, float yaw = 0f)
    {
        var go = new GameObject(ad);
        go.layer = d3;
        go.transform.SetParent(kok, false);
        go.transform.position = konum;
        go.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        return go.transform;
    }

    static GameObject Parca(Transform e, PrimitiveType tip, Vector3 yerel, Vector3 olcek, Material m, Vector3? donus = null)
    {
        var g = Primitif(tip, e, tip.ToString(), yerel, olcek, m, d3);
        if (donus.HasValue) g.transform.localRotation = Quaternion.Euler(donus.Value);
        return g;
    }

    static void Ortu(Transform kok, string ad, float xMin, float xMax, Material m)
    {
        var o = Kutu3D(kok, "Ortu_" + ad, new Vector3((xMin + xMax) / 2f, -0.99f, 62.5f), new Vector3(xMax - xMin, 0.02f, 75f), m);
        Object.DestroyImmediate(o.GetComponent<Collider>());
    }

    /// <summary>Dünya kâğıdı: procedural doku, defter arka planının önünde — World paper: procedural texture, in front of the notebook</summary>
    static void SayfaKagidi(Transform kok, string dunya, float xMin, float xMax, string dosya, System.Func<int, int, Color> desen)
    {
        string yol = MatKlasor + "/" + dosya + ".png";
        if (!File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) tex.SetPixel(x, y, desen(x, y));
            File.WriteAllBytes(yol, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(yol);
            var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("2D_" + dosya, Color.white, true);
        float gen = xMax - xMin, yuk = 70f;
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(gen / 4f, yuk / 4f)); }
        m.mainTexture = doku;
        m.mainTextureScale = new Vector2(gen / 4f, yuk / 4f);
        EditorUtility.SetDirty(m);
        var q = Primitif(PrimitiveType.Quad, kok, "Sayfa_" + dunya, new Vector3((xMin + xMax) / 2f, 12f, 8.8f), new Vector3(gen, yuk, 1f), m, d2);
        q.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // Mutfak (5-7. bölümler) — Kitchen (levels 5-7)
    static void Mutfak(Transform kok)
    {
        Ortu(kok, "Mutfak", 780f, 1262f, DunyaMat("Tezgah", new Color32(222, 232, 238, 255), 0.5f));
        var beyaz = DunyaMat("Porselen", new Color32(248, 248, 244, 255), 0.7f);
        var mavi = DunyaMat("TabakKenar", new Color32(70, 120, 200, 255), 0.6f);
        var elma = DunyaMat("Elma", new Color32(214, 44, 44, 255), 0.6f);
        var sap = DunyaMat("Sap", new Color32(96, 64, 40, 255));
        var yaprak = DunyaMat("Yaprak", new Color32(80, 160, 70, 255));
        var cam = DunyaMat("Bardak", new Color32(190, 222, 236, 255), 0.85f);
        var peynir = DunyaMat("Peynir", new Color32(250, 205, 70, 255), 0.3f);
        var metal = DunyaMat("Kasik", new Color32(200, 204, 212, 255), 0.9f);
        var koyu = DunyaMat("TuzlukKapak", new Color32(60, 62, 70, 255), 0.5f);
        var tahta = DunyaMat("KesmeTahtasi", new Color32(196, 150, 100, 255));

        foreach (var (x, z, yaw) in new[] { (868f, 76f, 0f), (1120f, 80f, 0f) })
        {
            var e = Esyakok(kok, "Tabaklar", new Vector3(x, -1f, z), yaw);
            for (int i = 0; i < 3; i++)
            {
                Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 0.3f + i * 0.65f, 0f), new Vector3(16f, 0.3f, 16f), beyaz);
                Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 0.32f + i * 0.65f, 0f), new Vector3(16.4f, 0.22f, 16.4f), mavi);
            }
        }
        foreach (var (x, z) in new[] { (955f, 70f), (1172f, 36f), (1268f, 70f) })
        {
            var e = Esyakok(kok, "Elma", new Vector3(x, -1f, z));
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 3f, 0f), new Vector3(6.4f, 6f, 6.4f), elma);
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 6.4f, 0f), new Vector3(0.35f, 0.9f, 0.35f), sap);
            Parca(e, PrimitiveType.Cube, new Vector3(0.9f, 6.6f, 0f), new Vector3(1.6f, 0.15f, 0.8f), yaprak, new Vector3(0f, 0f, -20f));
        }
        var b1 = Esyakok(kok, "Bardak", new Vector3(1062f, -1f, 74f));
        Parca(b1, PrimitiveType.Cylinder, new Vector3(0f, 4.5f, 0f), new Vector3(5f, 4.5f, 5f), cam);
        var pz = Esyakok(kok, "Peynir", new Vector3(905f, -1f, 34f), 25f);
        Parca(pz, PrimitiveType.Cube, new Vector3(0f, 1.6f, 0f), new Vector3(7f, 3.2f, 5f), peynir);
        var ks = Esyakok(kok, "Kasik", new Vector3(1000f, -1f, 86f), 70f);
        Parca(ks, PrimitiveType.Cylinder, new Vector3(0f, 0.4f, 0f), new Vector3(0.8f, 11f, 0.8f), metal, new Vector3(0f, 0f, 90f));
        Parca(ks, PrimitiveType.Sphere, new Vector3(13f, 0.6f, 0f), new Vector3(6f, 1.2f, 4f), metal);
        foreach (var (x, z, renk) in new[] { (790f, 36f, beyaz), (796f, 36f, koyu) })
        {
            var e = Esyakok(kok, "Tuzluk", new Vector3(x, -1f, z));
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 2.2f, 0f), new Vector3(2.6f, 2.2f, 2.6f), renk);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 4.4f, 0f), new Vector3(2.6f, 1.4f, 2.6f), metal);
        }
        var kt = Esyakok(kok, "KesmeTahtasi", new Vector3(1230f, -1f, 84f), -10f);
        Parca(kt, PrimitiveType.Cube, new Vector3(0f, 0.4f, 0f), new Vector3(20f, 0.8f, 12f), tahta);
    }

    // Çocuk odası (8-10. bölümler) — Kids' room (levels 8-10)
    static void CocukOdasi(Transform kok, float xMin, float xMax, bool ilk)
    {
        var kilim = DunyaMat("Kilim", new Color32(244, 186, 196, 255));
        if (ilk)
        {
            // 8. bölümün odasının (1395 .. 1445) altında lav kuyusu var: kilim odanın dışından başlar
            // Level 8's room (1395 .. 1445) has a lava pit below: the rug starts outside the room
            Ortu(kok, "Cocuk_1", 1446f, xMax, kilim);
        }
        else Ortu(kok, "Cocuk_2", xMin, xMax, kilim);
        Material[] blok =
        {
            DunyaMat("BlokKirmizi", new Color32(230, 70, 70, 255), 0.4f), DunyaMat("BlokMavi", new Color32(70, 130, 230, 255), 0.4f),
            DunyaMat("BlokSari", new Color32(250, 205, 60, 255), 0.4f), DunyaMat("BlokYesil", new Color32(80, 190, 110, 255), 0.4f),
        };
        var beyaz = DunyaMat("TopBant", new Color32(250, 250, 245, 255), 0.5f);
        var siyah = DunyaMat("Teker", new Color32(40, 40, 46, 255), 0.4f);
        var ayi = DunyaMat("Ayicik", new Color32(170, 120, 80, 255), 0.1f);
        var burun = DunyaMat("AyicikBurun", new Color32(230, 200, 170, 255), 0.1f);

        void Bloklar(float x, float z, int adet, int bas)
        {
            var e = Esyakok(kok, "OyuncakBloklar", new Vector3(x, -1f, z), (x * 7f) % 40f);
            for (int i = 0; i < adet; i++)
            {
                float kat = i / 2;
                Vector3 p = new Vector3((i % 2) * 5.4f - (kat % 2) * 2.7f, 2.5f + kat * 5f, 0f);
                Parca(e, PrimitiveType.Cube, p, Vector3.one * 5f, blok[(bas + i) % blok.Length], new Vector3(0f, i * 9f, 0f));
            }
        }
        void Top(float x, float z)
        {
            var e = Esyakok(kok, "Top", new Vector3(x, -1f, z));
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 3.5f, 0f), Vector3.one * 7f, blok[0]);
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 3.5f, 0f), new Vector3(7.1f, 0.6f, 7.1f), beyaz);
        }
        void Araba(float x, float z, float yaw)
        {
            var e = Esyakok(kok, "OyuncakAraba", new Vector3(x, -1f, z), yaw);
            Parca(e, PrimitiveType.Cube, new Vector3(0f, 2.4f, 0f), new Vector3(11f, 2.6f, 5.4f), blok[1]);
            Parca(e, PrimitiveType.Cube, new Vector3(-0.8f, 4.6f, 0f), new Vector3(5.5f, 2f, 4.8f), blok[2]);
            foreach (var (wx, wz) in new[] { (-3.6f, 2.8f), (3.6f, 2.8f), (-3.6f, -2.8f), (3.6f, -2.8f) })
                Parca(e, PrimitiveType.Cylinder, new Vector3(wx, 1.4f, wz), new Vector3(2.8f, 0.5f, 2.8f), siyah, new Vector3(90f, 0f, 0f));
        }
        void Ayicik(float x, float z, float yaw)
        {
            var e = Esyakok(kok, "Ayicik", new Vector3(x, -1f, z), yaw);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 3.2f, 0f), new Vector3(6.4f, 6.4f, 5.6f), ayi);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 8f, 0f), Vector3.one * 4.6f, ayi);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 7.6f, -2f), new Vector3(1.8f, 1.4f, 1.2f), burun);
            foreach (int k in new[] { -1, 1 })
            {
                Parca(e, PrimitiveType.Sphere, new Vector3(k * 1.8f, 10.1f, 0f), Vector3.one * 1.6f, ayi);
                Parca(e, PrimitiveType.Sphere, new Vector3(k * 3.4f, 3.6f, -0.6f), new Vector3(2f, 3.6f, 2f), ayi);
                Parca(e, PrimitiveType.Sphere, new Vector3(k * 1.9f, 0.8f, -1.6f), new Vector3(2.4f, 1.8f, 3f), ayi);
                Parca(e, PrimitiveType.Sphere, new Vector3(k * 0.9f, 8.6f, -2.1f), Vector3.one * 0.6f, siyah);
            }
        }

        if (ilk)
        {
            Bloklar(1452f, 72f, 5, 0);
            Top(1500f, 36f);
            Araba(1560f, 74f, 20f);
            Bloklar(1650f, 36f, 3, 2);
            Ayicik(1625f, 80f, 180f);
        }
        else
        {
            Bloklar(1988f, 72f, 4, 1);
            Ayicik(2050f, 76f, 200f);
            Top(2058f, 36f);
        }
    }

    // Bahçe (11-13. bölümler) — Garden (levels 11-13)
    static void Bahce(Transform kok)
    {
        Ortu(kok, "Bahce", 2180f, 2742f, DunyaMat("Cim", new Color32(126, 186, 92, 255)));
        var toprak = DunyaMat("Saksi", new Color32(200, 110, 70, 255), 0.2f);
        var cali = DunyaMat("Cali", new Color32(70, 150, 70, 255), 0.1f);
        var sap = DunyaMat("CicekSap", new Color32(80, 160, 80, 255));
        Material[] cicek =
        {
            DunyaMat("CicekPembe", new Color32(245, 120, 180, 255), 0.3f), DunyaMat("CicekSari", new Color32(255, 214, 70, 255), 0.3f),
            DunyaMat("CicekMor", new Color32(160, 110, 230, 255), 0.3f), DunyaMat("CicekBeyaz", new Color32(250, 250, 245, 255), 0.3f),
        };
        var cit = DunyaMat("Cit", new Color32(214, 190, 150, 255), 0.15f);
        var tas = DunyaMat("Tas", new Color32(150, 150, 156, 255), 0.2f);
        var sulama = DunyaMat("SulamaKabi", new Color32(70, 170, 140, 255), 0.6f);

        foreach (var (x, z) in new[] { (2188f, 72f), (2330f, 76f), (2470f, 70f), (2652f, 74f) })
        {
            var e = Esyakok(kok, "Saksi", new Vector3(x, -1f, z));
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, 3f, 0f), new Vector3(6.5f, 3f, 6.5f), toprak);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, 8f, 0f), new Vector3(8f, 6.5f, 8f), cali);
        }
        int ci = 0;
        foreach (var (x, z) in new[] { (2255f, 80f), (2266f, 76f), (2392f, 82f), (2404f, 79f), (2540f, 80f), (2552f, 84f), (2604f, 78f) })
        {
            var e = Esyakok(kok, "Cicek", new Vector3(x, -1f, z));
            float boy = 7f + (ci % 3) * 2f;
            Parca(e, PrimitiveType.Cylinder, new Vector3(0f, boy / 2f, 0f), new Vector3(0.5f, boy / 2f, 0.5f), sap);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, boy + 0.8f, 0f), new Vector3(3.2f, 1.6f, 3.2f), cicek[ci % cicek.Length]);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, boy + 1.3f, 0f), Vector3.one * 1.1f, cicek[1]);
            ci++;
        }
        for (float x = 2184f; x <= 2658f; x += 7f)
        {
            var p = Kutu3D(kok, "CitTahtasi", new Vector3(x, 3.5f, 95f), new Vector3(2.2f, 9f, 0.6f), cit);
            Object.DestroyImmediate(p.GetComponent<Collider>());
        }
        foreach (float y in new[] { 2f, 6f })
        {
            var r = Kutu3D(kok, "CitKusak", new Vector3(2421f, y, 94.5f), new Vector3(476f, 0.8f, 0.4f), cit);
            Object.DestroyImmediate(r.GetComponent<Collider>());
        }
        foreach (var (x, z, s) in new[] { (2238f, 36f, 3f), (2342f, 34f, 2.2f), (2448f, 37f, 2.6f), (2580f, 35f, 3.2f) })
        {
            var e = Esyakok(kok, "Tas", new Vector3(x, -1f, z), x % 90f);
            Parca(e, PrimitiveType.Sphere, new Vector3(0f, s * 0.35f, 0f), new Vector3(s * 2f, s * 0.9f, s * 1.5f), tas);
        }
        var sk = Esyakok(kok, "SulamaKabi", new Vector3(2505f, -1f, 36f), -30f);
        Parca(sk, PrimitiveType.Cylinder, new Vector3(0f, 3f, 0f), new Vector3(5f, 3f, 5f), sulama);
        Parca(sk, PrimitiveType.Cylinder, new Vector3(4.2f, 4.6f, 0f), new Vector3(0.8f, 3f, 0.8f), sulama, new Vector3(0f, 0f, -55f));
        Parca(sk, PrimitiveType.Cylinder, new Vector3(-2.6f, 6.4f, 0f), new Vector3(0.5f, 1.6f, 0.5f), sulama, new Vector3(0f, 0f, 90f));
    }
}
