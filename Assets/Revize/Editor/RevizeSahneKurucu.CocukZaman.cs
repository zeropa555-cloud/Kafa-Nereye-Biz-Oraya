// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CocukZaman.cs
// Mekanik: Çocuk Odası dünyası: 10. bölüm (Zaman). Fikir "uyku vakti, saatçi çocuğun yatak odası":
//          arka duvarda dev bir guguklu saat.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çocuk Odası dünyası: 10. bölüm (Zaman). Fikir "uyku vakti, saatçi çocuğun yatak odası": arka duvarda dev bir guguklu saat
// (BEDEN'in tıkladığı saat), yatak, komodinde çift zilli çalar saat, kum saati oyuncağı, ay ve yıldız boyalı dolap, tavanda mobil
// ve sıcak hava balonu lambalar, yerde saat yüzlü halı. Sayfada kızgın koşan çalar saatler ve pirinç çarklı platformlar var;
// KAFA'nın platformları masal kitabı yığınları. Kids' room world: level 10 (Time). The idea is "bedtime in the room of a kid who loves clocks":
// a giant cuckoo clock on the back wall (the clock BEDEN clicks), a bed, a twin-bell alarm clock on the nightstand, a toy hourglass,
// a wardrobe painted with moons and stars, a ceiling mobile and hot-air-balloon lamps, a clock-face rug. On the page angry running alarm clocks
// and brass clockwork platforms; KAFA's platforms are stacks of storybooks.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    const float CocukTavanY = 5f;   // Oda yüksekliği: dışarıdaki dev masa görünmesin — room height: hides the giant desk outside

    /// <summary>Çocuk odası modellerinin malzemeleri (Blender adı → Unity) — Kids' room model materials (Blender name → Unity)</summary>
    static void CocukMateryalleri()
    {
        OyunOdaMateryalleri();   // Oyuncak renkleri, pirinç, gökyüzü, bulut — toy colours, brass, sky, clouds
        BahceMateryalleri();     // Krom, porselen, yaprak, kiremit — chrome, porcelain, leaves, terracotta
        if (malzHaritasi.ContainsKey("CocukAhsap")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("CocukAhsap", new Color32(214, 166, 112, 255), 0.3f);
        M("CocukAhsapKoyu", new Color32(132, 86, 52, 255), 0.25f);
        M("CocukKrem", new Color32(250, 242, 222, 255), 0.2f);
        M("CocukMavi", new Color32(150, 190, 236, 255), 0.35f);
        M("CocukLacivert", new Color32(44, 60, 120, 255), 0.3f);
        M("CocukPembe", new Color32(246, 168, 186, 255), 0.25f);
        M("CocukNane", new Color32(156, 220, 200, 255), 0.35f);
        M("CocukSari", new Color32(252, 210, 96, 255), 0.4f);
        M("CocukKum", new Color32(238, 196, 120, 255), 0.05f);
        M("CocukKapak", new Color32(214, 80, 80, 255), 0.35f);
        M("CocukSayfa", new Color32(250, 244, 222, 255), 0.05f);
        M("CocukMantar", new Color32(196, 150, 104, 255), 0.05f);
        malzHaritasi["CocukCam"] = SaydamMat("3D_CocukCam", new Color32(206, 234, 250, 255), 0.28f);   // Kum saatinin camı — the hourglass glass
        malzHaritasi["CikisYesil"] = mCikis3D;
    }

    /// <summary>Duvar: altta 1,1 m beyaz lambri ve ahşap pervaz, üstünde açık mavi çizgili, yıldızlı, aylı duvar kâğıdı; tek tekrar 3 m x 5 m.
    /// Wall: 1.1 m of white beadboard and a wooden rail below, pale blue striped wallpaper with stars and moons above; one repeat 3 m x 5 m.</summary>
    static Material CocukDuvarDokusu(float tx)
    {
        const string ad = "CocukDuvarKagidi";
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int w = 256, h = 427;                    // 85,3 px = 1 m — 85.3 px per metre
            int lambri = Mathf.RoundToInt(h * 1.1f / CocukTavanY), pervaz = Mathf.RoundToInt(h * 1.22f / CocukTavanY);
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            Color kagitA = new Color32(196, 222, 246, 255), kagitB = new Color32(210, 232, 250, 255);
            Color sari = new Color32(252, 214, 110, 255), beyaz = new Color32(255, 255, 252, 255);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    if (y < lambri)
                    {
                        // Lambri: 12 cm'lik dikey tahtalar, aralarında ince oluk — beadboard: 12 cm vertical boards with a thin groove
                        int u = x % 16;
                        c = u < 1 ? new Color32(206, 210, 214, 255) : u < 3 ? new Color32(236, 238, 240, 255) : new Color32(248, 248, 246, 255);
                        if (y < 9) c = new Color32(240, 240, 236, 255);                      // Süpürgelik payı — skirting area
                    }
                    else if (y < pervaz)
                    {
                        int v = y - lambri;
                        c = v < 2 || v > pervaz - lambri - 3 ? new Color32(150, 104, 66, 255) : new Color32(214, 166, 112, 255);   // Ahşap pervaz — wooden rail
                    }
                    else
                    {
                        c = (x / 32) % 2 == 0 ? kagitA : kagitB;                              // 37 cm çizgiler — 37 cm stripes
                        if (x % 32 == 0) c = Color.Lerp(c, beyaz, 0.5f);
                        // Yıldızlar ve aylar: 64 px'lik ızgara, satır satır kaydırılmış — stars and moons on a 64 px grid, offset per row
                        int gy = (y - pervaz) / 64, gx = (x + (gy % 2) * 32) / 64;
                        float cx = (gx * 64 + 32 - (gy % 2) * 32 + 256) % 256, cy = pervaz + gy * 64 + 32;
                        float dx = Mathf.DeltaAngle(x * 360f / 256f, cx * 360f / 256f) * 256f / 360f, dy = y - cy;
                        int gxm = gx % 4;                                                     // Doku kenarında aynı hücre — the same cell across the texture edge
                        bool ay = (gxm + gy) % 3 == 0;
                        if (ay)
                        {
                            float d1 = Mathf.Sqrt(dx * dx + dy * dy), d2 = Mathf.Sqrt((dx - 4f) * (dx - 4f) + (dy - 3f) * (dy - 3f));
                            if (d1 < 9f && d2 > 7.5f) c = sari;                             // Hilal — crescent
                        }
                        else
                        {
                            float a = Mathf.Atan2(dy, dx), r = Mathf.Sqrt(dx * dx + dy * dy);
                            float yr = 4f + 4f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 2.5f + 1.57f)), 3f);   // Beş köşeli yıldız — five-pointed star
                            if (r < yr) c = (gxm + gy) % 3 == 1 ? sari : beyaz;
                        }
                        if (y > h - 6) c = new Color32(250, 250, 246, 255);                   // Tavan kornişi — ceiling cornice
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
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10), Color.white, false, 0.15f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, 1f)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, 1f);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Zemin: açık meşe balıksırtı (chevron) parke; tek tekrar 2 m — Floor: light oak chevron parquet; one repeat = 2 m</summary>
    static Material CocukZeminDokusu(float tx, float ty)
    {
        const string ad = "CocukParke";
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            Color[] ton = { new Color32(226, 186, 136, 255), new Color32(214, 172, 122, 255), new Color32(234, 198, 150, 255), new Color32(208, 166, 116, 255) };
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int sutun = x / 64, u = x % 64;
                    int kayma = sutun % 2 == 0 ? u : 63 - u;                                  // Sütunlar zıt yönde eğik — columns slant opposite ways
                    int serit = (y + kayma) / 16, v = (y + kayma) % 16;
                    int k = ((serit % 16) * 7 + sutun * 3) % 4;
                    Color c = ton[k];
                    c = Color.Lerp(c, c * 0.9f, Mathf.PerlinNoise(x * 0.4f, (serit % 16) * 3.1f) * 0.6f);   // Damar — grain
                    if (v == 0 || u == 0) c = new Color32(150, 110, 72, 255);                     // Derz — seam
                    else if (v == 1) c = Color.Lerp(c, Color.white, 0.12f);
                    c.a = 1f;
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, 0.3f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Çocuk odası kabuğu: 5 m duvar (lambri + duvar kâğıdı), parke, tavan, süpürgelik, iki pencere, iki balon lamba (ışıklı), tavan mobili.
    /// Kids' room shell: 5 m walls (beadboard + wallpaper), parquet, ceiling, skirting, two windows, two balloon lamps (lit), a ceiling mobile.</summary>
    /// <param name="yanPencere">Uç duvar penceresi: 1 sağ, -1 sol, 0 yok — end-wall window: 1 right, -1 left, 0 none</param>
    /// <param name="lambaZ">Lambaların z'si (fırlatma yolunun üstünde kalmasın) — the lamps' z (keep them off a throwing path)</param>
    static void CocukKabuk(Transform t, float cx, float genislik = 44f, int yanPencere = 1, float lambaZ = 50f, bool mobil = true)
    {
        CocukMateryalleri();
        float yari = genislik / 2f;
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            var tr = r.transform;
            var s = tr.localScale;
            if (r.name == "Zemin3D") r.sharedMaterial = CocukZeminDokusu(s.x / 2f, s.z / 2f);
            else if (r.name.StartsWith("Duvar_"))
            {
                Vector3 p = tr.position; p.y = CocukTavanY / 2f; tr.position = p;
                s.y = CocukTavanY; tr.localScale = s;
                r.sharedMaterial = CocukDuvarDokusu(Mathf.Max(s.x, s.z) / 3f);
            }
        }
        // Tavan (adı "Tavan": kameralar içinden geçmez); güneşi keser, lambalar aydınlatır
        // Ceiling (named "Tavan" so cameras don't pass through); it blocks the sun, the lamps light the room
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, CocukTavanY + 0.15f, 50f), new Vector3(genislik + 2f, 0.3f, 22f), Mat("3D_CocukTavan", new Color32(236, 244, 252, 255), false, 0.1f));
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        var supurge = Mat("3D_CocukSupurgelik", new Color32(250, 250, 246, 255), false, 0.3f);
        foreach (var (merkez, boyut) in new[] {
            (new Vector3(cx, 0.1f, 59.95f), new Vector3(genislik, 0.2f, 0.1f)), (new Vector3(cx, 0.1f, 40.05f), new Vector3(genislik, 0.2f, 0.1f)),
            (new Vector3(cx - yari + 0.05f, 0.1f, 50f), new Vector3(0.1f, 0.2f, 20f)), (new Vector3(cx + yari - 0.05f, 0.1f, 50f), new Vector3(0.1f, 0.2f, 20f)) })
        {
            var sp = Kutu3D(t, "Supurgelik", merkez, boyut, supurge);
            Object.DestroyImmediate(sp.GetComponent<Collider>());
        }
        // Pencereler: arka duvarda ve uç duvarda (taban orijin). Cam duvardan 12 cm önde, kasa duvara kadar uzanır:
        // birkaç cm'lik aralık uzaktan derinlik titremesi yapıyordu (hareket edince duvar kâğıdı camın üstüne biniyordu).
        // Windows on the back and the end wall (origin at the bottom). The glass is 12 cm in front of the wall and the frame reaches the wall:
        // a gap of only a few cm caused depth flicker at a distance (the wallpaper showed through the glass while moving).
        Model("Cocuk_Pencere", DuvarKok(t, "Pencere", new Vector3(cx + 12f, 0.9f, 60f - 0.005f), 180f), Vector3.zero, new Vector3(0f, 1.96f, 0f), d3);
        if (yanPencere != 0)
            Model("Cocuk_Pencere", DuvarKok(t, "Pencere", new Vector3(cx + yanPencere * (yari - 0.005f), 0.9f, 49f), -90f * yanPencere), Vector3.zero, new Vector3(0f, 1.96f, 0f), d3);
        // Sıcak hava balonu lambalar ve sıcak ışık — hot-air-balloon lamps and warm light
        foreach (float dx in new[] { -11f, 11f })
        {
            var a = DuvarKok(t, "Lamba", new Vector3(cx + dx, CocukTavanY, lambaZ), 0f);
            Model("Cocuk_Lamba", a, Vector3.zero, new Vector3(0f, 1.695f, 0f), d3);
            var lg = new GameObject("Isik").AddComponent<Light>();
            lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(0f, -1.9f, 0f);
            lg.type = LightType.Point; lg.color = new Color32(255, 234, 200, 255);
            lg.range = 22f; lg.intensity = 4f; lg.shadows = LightShadows.None;
        }
        // Tavandan sarkan ay ve yıldız mobili — a moon-and-stars mobile hanging from the ceiling
        if (mobil) Model("Cocuk_Mobil", DuvarKok(t, "Mobil", new Vector3(cx - 4f, CocukTavanY, 51f), 25f), Vector3.zero, new Vector3(0f, 1.662f, 0f), d3);
    }

    /// <summary>10. bölüm (Zaman) yatak odası; BolumZaman() en sonda çağırır — Level 10 (Time) bedroom; called at the end of BolumZaman()</summary>
    static void ZamanCocukOdasi(Bolum b, Transform saat)
    {
        var t = b.transform;
        const float cx = 2018f;
        CocukKabuk(t, cx, 44f);

        // Saat → guguklu saatin kadranı: ev, çatı, guguk kuşu, sarkaç ve kozalak ağırlıklar kadranın arkasında
        // The clock becomes the dial of a cuckoo clock: house, roof, cuckoo, pendulum and pine-cone weights behind the dial
        if (saat != null)
        {
            var ev = new GameObject("GugukluSaat").transform;
            ev.SetParent(saat, false); ev.localPosition = Vector3.zero; ev.localRotation = Quaternion.Euler(0f, 180f, 0f); ev.gameObject.layer = d3;
            if (Model("Cocuk_GugukluSaat", ev, Vector3.zero, new Vector3(0f, 4.725f, 0f), d3) != null)
            {
                var c = saat.Find("Cerceve"); if (c != null) Object.DestroyImmediate(c.gameObject);
            }
        }

        // Duvar eşyaları (arka duvar z 60) — wall items (back wall z 60)
        Model("Cocuk_Pano", DuvarKok(t, "Pano", new Vector3(2007f, 2.5f, 59.97f), 180f), Vector3.zero, new Vector3(7.2f, 1.62f * 1.1f, 0.12f), d3, false);
        Model("Cocuk_Raf", DuvarKok(t, "Raf", new Vector3(2007f, 3.78f, 59.98f), 180f), Vector3.zero, new Vector3(0f, 0.699f, 0f), d3);

        // Yatak köşesi: başlık uç duvara dayalı, yanında komodin ve çalar saat — the bed corner: headboard against the end wall, nightstand with the alarm clock
        Oyuncak(t, "Cocuk_Yatak", new Vector3(2038.5f, 0f, 57.6f), 1.466f, 0f);
        Oyuncak(t, "Cocuk_Komodin", new Vector3(2039.4f, 0f, 59.5f), 1.268f, 180f);
        // Sol köşe: ay ve yıldız boyalı dolap, kum saati oyuncağı — the left corner: the painted wardrobe and the toy hourglass
        Oyuncak(t, "Cocuk_Dolap", new Vector3(1998.3f, 0f, 59.5f), 3.06f, 180f);
        Oyuncak(t, "Cocuk_KumSaati", new Vector3(2001.4f, 0f, 59.1f), 1.46f, 180f);
        // Panonun altında kapağı açık oyuncak sandığı; halının yanında "SAAT" yazan harf blokları — an open toy chest under the board; letter blocks spelling "SAAT" by the rug
        Oyuncak(t, "Cocuk_Sandik", new Vector3(2007f, 0f, 59.25f), 1.109f, 180f);
        Oyuncak(t, "Cocuk_Bloklar", new Vector3(2026f, 0f, 47f), 1.08f, -20f);
        // Saat yüzlü halı (çarpışmasız: üstünde takılmadan yürünür) — clock-face rug (no collider, so nobody trips on it)
        Model("Cocuk_Hali", DuvarKok(t, "Hali", new Vector3(cx - 4f, 0.002f, 50f), 0f), Vector3.zero, new Vector3(0f, 0.047f, 0f), d3);
        // 2D çalar saatler, çark platformları ve kitap kapakları Dunya2DMekanik'te giydirilir — the 2D alarm clocks, clockwork platforms and book caps are dressed in Dunya2DMekanik
    }

    /// <summary>2D: çalar saat silgi ve çark platformu (Dunya2DMekanik çağırır) — 2D: alarm-clock eraser and clockwork platform (called by Dunya2DMekanik)</summary>
    static bool Cocuk2DMekanik(Transform tr, Renderer r, Vector3 s)
    {
        if (r == null || r.sharedMaterial == null) return false;
        if (tr.name.StartsWith("Silgi") && r.sharedMaterial.name == "2D_SilgiTehlike")
        {
            // Kızgın koşan çalar saat; ZamanHareketli zaman durunca onu maviye boyar — an angry running alarm clock; ZamanHareketli tints it blue when time stops
            Giydir(tr, "Cocuk2D_CalarSaat", Vector3.zero, new Vector3(s.x * 1.096f / 1.2f, s.y * 1.357f / 1.4f, 0.533f));
            return true;
        }
        if (tr.name.StartsWith("Platform_") && tr.GetComponent<ZamanHareketli>() != null)
        {
            // Pirinç üstlü, çarklı saat mekanizması platformu — a brass-topped clockwork platform with gears
            Giydir(tr, "Cocuk2D_ZamanPlatform", Vector3.zero, new Vector3(s.x * 2.44f / 2.4f, s.y * 0.631f / 0.6f, 1.6f));
            return true;
        }
        if (tr.name == "GizliPlatform" && tr.GetComponent<RolIpucu>() != null)
        {
            // Sadece BEDEN'in gördüğü uçan halı (RolIpucu çocuk görüntüleri de gizler) — a flying carpet only BEDEN sees (RolIpucu hides child renderers too)
            Giydir(tr, "Cocuk2D_UcanHali", Vector3.zero, new Vector3(s.x * 2.8f / 2.5f, s.y * 0.48f / 0.5f, 1.43f));
            return true;
        }
        if (tr.name == "Engel" && r.sharedMaterial == mEngel)
        {
            // Karton kale burcu: parmaklıklı kapı, mazgallar, bayrak; gövde bloğun altından başlar — cardboard castle gate tower; the body starts at the block's bottom
            Giydir(tr, "Cocuk2D_Engel", new Vector3(0f, -0.025f, 0f), new Vector3(s.x, s.y * 8.5f / 8f, 1.12f));
            return true;
        }
        return false;
    }

    // Çocuk Odası 2D gövdesi: üst üste yığılmış masal kitapları (sırtları görünür), altın şeritler, etiketler — stacked storybooks (spines showing), gold bands, labels
    static Color CocukGovdePiksel(int x, int y)
    {
        Color[] kapak = { new Color32(196, 74, 74, 255), new Color32(64, 110, 186, 255), new Color32(80, 156, 104, 255), new Color32(146, 96, 186, 255),
                          new Color32(222, 160, 60, 255), new Color32(60, 70, 120, 255) };
        // Satır kalınlıkları toplamı 256 (dikişsiz) — row heights sum to 256 (seamless)
        int[] kalin = { 36, 28, 44, 24, 40, 32, 52 };
        int yy = y, sira = 0;
        while (yy >= kalin[sira]) { yy -= kalin[sira]; sira++; }
        int h = kalin[sira];
        // Her satırda kitaplar farklı yerden biter (uzunluklar toplamı 256) — in each row the books end at different places (lengths sum to 256)
        int[][] boylar = { new[] { 120, 136 }, new[] { 90, 100, 66 }, new[] { 256 }, new[] { 70, 110, 76 }, new[] { 140, 116 }, new[] { 60, 96, 100 }, new[] { 180, 76 } };
        int[] kaydir = { 0, 40, 0, 120, 30, 200, 90 };
        int xx = (x + kaydir[sira]) % 256, kitap = 0;
        int[] bl = boylar[sira];
        while (xx >= bl[kitap]) { xx -= bl[kitap]; kitap++; }
        int L = bl[kitap];
        Color c = kapak[(sira * 2 + kitap * 3) % kapak.Length];
        if (yy < 2 || xx < 2) return new Color32(40, 30, 30, 255);                                 // Kitaplar arası — gap between books
        if (yy < 5) c *= 0.75f; else if (yy > h - 5) c = Color.Lerp(c, Color.white, 0.2f);         // Yuvarlak sırt gölgesi — rounded spine shading
        int u = xx;
        if (u > 10 && u < 14 || u > L - 14 && u < L - 10) c = new Color32(232, 196, 96, 255);       // Altın şerit — gold band
        else if (u > L / 2 - 22 && u < L / 2 + 22 && yy > h / 2 - 6 && yy < h / 2 + 6 && L > 80)
        {
            c = new Color32(246, 238, 214, 255);                                                    // Etiket — label
            if (yy == h / 2 && (u % 6) < 4) c = new Color32(120, 100, 90, 255);                      // Yazı çizgisi — title line
        }
        c.a = 1f;
        return c;
    }
}
