// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.MasaMerdiven.cs
// Mekanik: Çalışma Masası dünyası, 4. bölüm (Merdiven): dev masanın üstündeki minik oda, kırtasiye
//          eşyalarıyla yeniden kuruldu.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çalışma Masası dünyası, 4. bölüm (Merdiven): dev masanın üstündeki minik oda, kırtasiye eşyalarıyla yeniden kuruldu.
// Desk world, level 4 (Stairs): the tiny room on the giant desk, rebuilt with stationery props.
// Mekanik değişmez: kutular, ışık şeridi, gölgeler, çıkış ve sayfa blokları aynı; sadece görünüş değişir.
// Mechanics stay the same: boxes, light strip, shadows, exit and page blocks are untouched; only the look changes.

using KafaNereye;
using UnityEditor;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    // Yeniden tasarlanan masa bölümlerinin x aralıkları (2D sayfa + 3D çıkış bunlara göre) — x ranges of the redesigned desk levels
    static readonly Vector2[] masaYeniAraliklar = { new Vector2(-5f, 50f), new Vector2(190f, 250f), new Vector2(390f, 455f), new Vector2(590f, 640f), new Vector2(686f, 734f), new Vector2(7290f, 7346f), new Vector2(7580f, 7660f) };   // + Son Sayfa: masa istasyonu ve final — Last Page: desk station and finale   // 1.-4. bölümler ve 5. (Kar Küresi, #43) — levels 1-4 and 5 (Snow Globe)

    static bool MasaYeni(float x)
    {
        if (DunyaAdi(x) != MasaDunyasi) return false;
        foreach (var a in masaYeniAraliklar) if (x >= a.x && x <= a.y) return true;
        return false;
    }

    /// <summary>Kırtasiye modellerinin malzemeleri (Blender adı → Unity) — Stationery model materials (Blender name → Unity)</summary>
    static void MasaModelMateryalleri()
    {
        if (malzHaritasi.ContainsKey("MasaSari")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("MasaSari", new Color32(252, 224, 92, 255), 0.1f);
        M("MasaPembe", new Color32(250, 158, 184, 255), 0.1f);
        M("MasaMavi", new Color32(122, 184, 242, 255), 0.35f);
        M("MasaKagit", new Color32(250, 247, 234, 255), 0.05f);
        M("MasaKalem", new Color32(250, 184, 30, 255), 0.45f);
        M("MasaAhsap", new Color32(224, 174, 118, 255), 0.1f);
        M("MasaGrafit", new Color32(46, 46, 52, 255), 0.6f);
        M("MasaSilgi", new Color32(245, 140, 152, 255), 0.05f);
        M("MasaKirmizi", new Color32(214, 42, 40, 255), 0.6f);
        M("MasaSiyah", new Color32(26, 26, 30, 255), 0.4f);
        M("MasaMurekkep", new Color32(40, 76, 190, 255), 0.4f);
        M("MasaBant", new Color32(242, 236, 200, 255), 0.6f);
        M("MasaCetvel", new Color32(230, 190, 128, 255), 0.45f);
        M("MasaYesil", new Color32(128, 204, 128, 255), 0.3f);
        malzHaritasi["MasaPlastik"] = SaydamMat("3D_MasaPlastik", new Color32(160, 220, 250, 255), 0.45f);   // Şeffaf cetvel plastiği — clear ruler plastic
        if (!malzHaritasi.ContainsKey("Krom")) malzHaritasi["Krom"] = Mat("3D_MasaKrom", new Color32(216, 222, 230, 255), false, 0.85f);
    }

    /// <summary>Duvar: üst üste yatırılmış dev kitaplar (yandan): renkli kapak çizgisi, krem sayfa kenarı, ince sayfa çizgileri; 3 m x 3 m tekrar.
    /// Wall: giant books stacked flat (seen from the side): coloured cover lines, cream page edges, fine page lines; one repeat 3 m x 3 m.</summary>
    static Material MasaKitapDuvarDokusu(float tx, float ty = 1f)
    {
        Color32[] kapak = { new Color32(196, 62, 58, 255), new Color32(58, 102, 178, 255), new Color32(70, 140, 92, 255), new Color32(222, 160, 50, 255), new Color32(128, 84, 160, 255), new Color32(40, 48, 62, 255) };
        int[] kalin = { 30, 44, 22, 52, 36, 28, 44 };   // Kitap kalınlıkları (px; 256 px = 3 m) — book thicknesses
        return MutfakDokuMat("MasaKitapDuvar", 256, 256, (x, y) =>
        {
            int alt = 0, i = 0;
            while (i < kalin.Length - 1 && y >= alt + kalin[i]) { alt += kalin[i]; i++; }
            int v = y - alt, h = kalin[i];
            int ek = (i * 89 + 40) % 256;                        // İki kitabın birleştiği yer (kitap başına farklı) — where two books meet
            int dx = (x - ek + 256) % 256;
            Color k = kapak[(i + (dx < 128 ? 0 : 3)) % kapak.Length];
            if (dx < 3) return new Color32(30, 24, 20, 255);    // Kitaplar arası boşluk — gap between books
            if (v < 4 || v >= h - 4) return v == 0 || v == h - 1 ? (Color)k * 0.7f : k;                      // Kapaklar — covers
            if (dx < 9 || dx > 247) return k;                   // Sırt tarafı — spine side
            Color sayfa = new Color32(246, 238, 216, 255);
            if ((v + (i % 2)) % 3 == 0) sayfa = Color.Lerp(sayfa, new Color32(200, 188, 160, 255), 0.35f);   // Sayfa çizgileri — page lines
            return sayfa;
        }, "3D_MasaKitapDuvar_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), new Vector2(tx, ty), false, 0.15f);
    }

    /// <summary>Zemin: kareli defter kâğıdı — 25 cm açık mavi kareler, her 1 m koyu çizgi — Floor: graph paper, 25 cm light blue squares, darker line every 1 m</summary>
    static Material MasaZeminDokusu(float tx, float ty) => MutfakDokuMat("MasaZemin", 256, 256, (x, y) =>
    {
        int u = x % 32, v = y % 32;
        Color c = new Color32(250, 248, 238, 255);
        if (x % 128 < 2 || y % 128 < 2) return new Color32(120, 170, 220, 255);
        if (u == 0 || v == 0) return Color.Lerp(c, new Color32(150, 196, 236, 255), 0.75f);
        return c;
    }, "3D_MasaZemin_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), new Vector2(tx, ty), false, 0.1f);

    // Çalışma Masası 2D gövdesi: mantar pano, renkli raptiyeler — desk 2D body: cork board with coloured push pins
    static Color MasaGovdePiksel(int x, int y)
    {
        float n = Mathf.PerlinNoise(x * 0.21f, y * 0.21f) * 0.55f + Mathf.PerlinNoise(x * 0.9f + 7f, y * 0.9f + 3f) * 0.45f;
        Color c = Color.Lerp(new Color32(150, 104, 62, 255), new Color32(206, 160, 108, 255), n);
        if (Mathf.PerlinNoise(x * 1.7f + 21f, y * 1.7f) > 0.78f) c *= 0.75f;          // Koyu mantar taneleri — dark cork grains
        Color32[] pin = { new Color32(220, 60, 56, 255), new Color32(60, 120, 210, 255), new Color32(250, 200, 60, 255), new Color32(80, 170, 100, 255) };
        for (int i = 0; i < 4; i++)                                                   // Raptiyeler — push pins
        {
            float px = (i * 83 + 37) % 256, py = (i * 127 + 61) % 256;
            float dx = Mathf.Min(Mathf.Abs(x - px), 256 - Mathf.Abs(x - px)), dy = Mathf.Min(Mathf.Abs(y - py), 256 - Mathf.Abs(y - py));
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d < 8f) return d < 3f && x < px && y > py ? Color.Lerp(pin[i], Color.white, 0.55f) : (Color)pin[i];
            if (d < 10f && x > px && y < py) return c * 0.6f;                          // Gölgesi — its shadow
        }
        c.a = 1f;
        return c;
    }

    /// <summary>Masa odası: kareli kâğıt zemin, kitap yığını duvarlar; malzemeleri kurar — desk room: graph-paper floor, stacked-book walls; sets up materials</summary>
    static void MasaOdaGiydir(Transform t)
    {
        MasaModelMateryalleri();
        MutfakModelMateryalleri();   // Krom, beyaz, koyu — chrome, white, dark
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            var s = r.transform.localScale;
            if (r.name == "Zemin3D") r.sharedMaterial = MasaZeminDokusu(s.x / 2f, s.z / 2f);
            else if (r.name.StartsWith("Duvar_")) r.sharedMaterial = MasaKitapDuvarDokusu(Mathf.Max(s.x, s.z) / 3f, s.y / 3f);
        }
    }

    /// <summary>Görünmez sınır: odanın duvarlarının hemen dışında 40 m'lik dört duvar. Masa odalarının üstü açık; oyuncu bir eşyaya ya da kutuya
    /// tırmanıp duvarı aşarsa dev masada öbür bölümlere yürüyordu. "Ignore Raycast" katmanında: kamera, tutma ve tıklama ışınları onu görmez.
    /// Invisible boundary: four 40 m walls just outside the room's walls. Desk rooms are open-topped; a player climbing a prop or a box over the wall
    /// walked off across the giant desk to other levels. On the "Ignore Raycast" layer, so camera, grab and click rays don't see it.</summary>
    static void MasaSinir(Transform t, float xMin, float xMax, float zMin, float zMax)
    {
        const float h = 40f, y = 19f;   // Masa yüzeyinden (y -1) yukarı — from the desk top (y -1) up
        foreach (var (merkez, boyut) in new[] {
            (new Vector3((xMin + xMax) / 2f, y, zMin - 0.5f), new Vector3(xMax - xMin + 2f, h, 1f)),
            (new Vector3((xMin + xMax) / 2f, y, zMax + 0.5f), new Vector3(xMax - xMin + 2f, h, 1f)),
            (new Vector3(xMin - 0.5f, y, (zMin + zMax) / 2f), new Vector3(1f, h, zMax - zMin)),
            (new Vector3(xMax + 0.5f, y, (zMin + zMax) / 2f), new Vector3(1f, h, zMax - zMin)) })
        {
            var go = new GameObject("GorunmezSinir");
            go.layer = 2;   // Ignore Raycast
            go.transform.SetParent(t, false);
            go.transform.position = merkez;
            go.AddComponent<BoxCollider>().size = boyut;
        }
    }

    const float MasaTavanY = 5f;   // Masa odalarının yüksekliği — desk room height

    /// <summary>Kapalı masa odası: duvarlar 5 m'ye çıkar (alt kenarları yerinde kalır), tavan, iki sarkıt lamba (ışıklı), arka duvarda pencere.
    /// Dev masada öbür bölümlere yürünmesin ve oda gerçek bir oda olsun diye. MasaOdaGiydir'den ÖNCE çağrılır (doku ölçüsü yeni boya göre).
    /// Closed desk room: walls go up to 5 m (their bottom edge stays), a ceiling, two pendant lamps (lit), a window on the back wall.
    /// So nobody walks across the giant desk to other levels and the room is a real room. Called BEFORE MasaOdaGiydir (texture scale uses the new height).</summary>
    static void MasaKabuk(Transform t, float xMin, float xMax, float pencereX, float pencereZ = 59.995f)
    {
        MutfakModelMateryalleri();
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3 || !(r.name.StartsWith("Duvar_") || r.name == "HedefDuvari") || r.name == "Duvar_Kuyu") continue;   // Kuyu duvarı kürsü altında kalır — the pit wall stays below the ledge
            var tr = r.transform; var sc = tr.localScale;
            float alt = tr.position.y - sc.y / 2f;
            sc.y = MasaTavanY - alt; tr.localScale = sc;
            var p = tr.position; p.y = alt + sc.y / 2f; tr.position = p;
        }
        float cx = (xMin + xMax) / 2f;
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, MasaTavanY + 0.15f, 50f), new Vector3(xMax - xMin + 2f, 0.3f, 22f), Mat("3D_MasaTavan", new Color32(250, 246, 234, 255), false, 0.1f));
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        foreach (float dx in new[] { -0.25f, 0.25f })
        {
            var a = DuvarKok(t, "Lamba", new Vector3(cx + (xMax - xMin) * dx, MasaTavanY, 54f), 0f);   // z 54: atış yolunun (z 45..50) dışında — out of the throw path
            Model("Mutfak_Lamba", a, Vector3.zero, new Vector3(0f, 1.4f, 0f), d3);
            var lg = new GameObject("Isik").AddComponent<Light>();
            lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(0f, -1.6f, 0f);
            lg.type = LightType.Point; lg.color = new Color32(255, 236, 205, 255);
            lg.range = 20f; lg.intensity = 4f; lg.shadows = LightShadows.None;
        }
        Model("Mutfak_Pencere", DuvarKok(t, "Pencere", new Vector3(pencereX, 1.35f, pencereZ), 180f), Vector3.zero, new Vector3(0f, 1.81f, 0f), d3);
    }

    /// <summary>Kutunun kutu görüntüsünü modelle değiştirir (çarpıştırıcı ve fizik aynı) — swaps a box's look for a model (collider and physics stay)</summary>
    static void MasaKutuGiydir(KutuNet kn, string model, float boy)
    {
        var k = kn != null ? kn.transform : null;
        if (k == null || Model(model, k, Vector3.zero, new Vector3(0f, boy, 0f), d3) == null) return;
        foreach (var ad in new[] { "Kutu", "Gorsel" }) { var c = k.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
    }

    /// <summary>1. bölüm (Gölge): kapalı kitap duvarlı oda; bölme kitap duvar + ahşap kapak, kapı ayakta dev ciltli kitap, kutular pastel kutusu
    /// ve not küpü, tabela geniş not kâğıdında; kalemlik, zımba, kitap yığını, ataş. Işık şeridi (z 56..60) boş kalır. Bolum1() en sonda çağırır.
    /// Level 1 (Shadow): a closed book-walled room; the partition is a book wall with a wooden cap, the door a giant standing hardcover,
    /// the boxes a crayon box and a note cube, the sign on a wide note; a pencil cup, a stapler, a book stack, a paper clip.
    /// The light strip (z 56..60) stays clear. Called at the end of Bolum1().</summary>
    static void MasaGolgeOdasi(Bolum b)
    {
        var t = b.transform;
        MasaKabuk(t, -3f, 46f, 4f);
        MasaOdaGiydir(t);
        MasaSinir(t, -3f, 46f, 39f, 61f);
        if (b.Kutular.Length > 0) MasaKutuGiydir(b.Kutular[0], "Masa_PastelKutu", 1.193f);
        if (b.Kutular.Length > 1) MasaKutuGiydir(b.Kutular[1], "Masa_NotKupuPembe", 1.119f);

        // Bölme: kitap duvar + ahşap kapak; kapı → ayakta dev kitap (KapiInen onu yere gömer) — partition: book wall + wooden cap; the door becomes a standing giant book
        foreach (var ad in new[] { "Bolme_A", "Bolme_B" })
        {
            var bolme = t.Find(ad);
            if (bolme == null) continue;
            var s = bolme.localScale;
            bolme.GetComponent<Renderer>().sharedMaterial = MasaKitapDuvarDokusu(s.z / 3f, s.y / 3f);
            var kapak = Kutu3D(t, ad + "_Kapak", bolme.position + new Vector3(0f, s.y / 2f + 0.04f, 0f), new Vector3(s.x + 0.12f, 0.08f, s.z + 0.12f), malzHaritasi["MasaCetvel"]);
            Object.DestroyImmediate(kapak.GetComponent<Collider>());
        }
        var kapi = t.Find("Kapi3D");
        if (kapi != null && Model("Masa_KitapKapi", kapi, Vector3.zero, new Vector3(0.6f, 3f, 3f), d3, false) != null)
            kapi.GetComponent<Renderer>().enabled = false;
        // Tabelalar: kapınınki kitabın krem etiketinde koyu yazı, arka duvarınki geniş not kâğıdında — signs: dark text on the book's label; the back one on a wide note
        foreach (var tm in t.GetComponentsInChildren<TextMesh>(true))
            if (tm.gameObject.layer == d3 && tm.text.StartsWith("Bu kapıyı")) tm.color = new Color32(42, 44, 51, 255);
        Model("Masa_NotKagidi", DuvarKok(t, "NotKagidi", new Vector3(14f, 2.2f, 59.995f), 180f), Vector3.zero, new Vector3(4.8f, 1.444f, 0.03f), d3, false);

        // Eşyalar ön duvar boyunca ve çıkış odasında — props along the front wall and in the exit room
        Oyuncak(t, "Masa_Kalemlik", new Vector3(-0.9f, 0f, 41.4f), 2.621f, 0f);
        Oyuncak(t, "Masa_Zimba", new Vector3(12f, 0f, 40.8f), 0.757f, 0f);
        Oyuncak(t, "Masa_KitapYigini", new Vector3(22f, 0f, 41.4f), 1.634f, 0f);
        Model("Masa_Atas", DuvarKok(t, "Atas", new Vector3(36.5f, 0f, 53.5f), 15f), Vector3.zero, new Vector3(0f, 0.09f, 0f), d3);
    }

    /// <summary>2. bölüm (Cam Köprü): iki kürsü arasında dipsiz kuyu, hepsi kitap duvarlı kapalı bir odada. Camlar şeffaf plastik cetvel
    /// (kırılınca CamKoprusu çocuk görüntüleri de kapatır), kutu kalemtıraş; başta kalemlik, sonda zımba ve ataş. Bolum2() en sonda çağırır.
    /// Level 2 (Glass Bridge): a bottomless pit between two ledges, all inside a closed room with book walls. The panes are clear plastic rulers
    /// (CamKoprusu hides child renderers when one breaks), the box a pencil sharpener; a pencil cup at the start, a stapler and a paper clip at the end.
    /// Called at the end of Bolum2().</summary>
    static void MasaCamOdasi(Bolum b)
    {
        var t = b.transform;
        // Oda: yan duvarlar kuyunun dibine (y -60) kadar iner, uç duvarlar kürsülerin üstünde; kuyunun iki ucu masa kenarlarından 10 cm içeride
        // Room: side walls reach down to the pit bottom (y -60), end walls stand on the ledges; the pit's two ends sit 10 cm inside the desk edges
        foreach (float z in new[] { 56.5f, 43.5f }) Kutu3D(t, "Duvar_Yan", new Vector3(222f, -27.5f, z), new Vector3(50f, 65f, 1f), mDuvar3D);
        foreach (float x in new[] { 197.5f, 246.5f }) Kutu3D(t, "Duvar_Uc", new Vector3(x, 2f, 50f), new Vector3(1f, 6f, 14f), mDuvar3D);
        foreach (float x in new[] { 206.05f, 233.95f }) Kutu3D(t, "Duvar_Kuyu", new Vector3(x, -30.51f, 50f), new Vector3(0.1f, 58.98f, 12f), mDuvar3D);
        MasaKabuk(t, 197f, 247f, 201f, 55.995f);
        MasaOdaGiydir(t);
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))   // İki kürsü de kareli kâğıt — both ledges are graph paper
            if (r.gameObject.layer == d3 && r.name.StartsWith("Zemin3D_")) { var s = r.transform.localScale; r.sharedMaterial = MasaZeminDokusu(s.x / 2f, s.z / 2f); }
        MasaSinir(t, 197f, 247f, 43f, 57f);
        foreach (var kn in b.Kutular) MasaKutuGiydir(kn, "Masa_Kalemtras", 1.048f);

        // Camlar → şeffaf cetvel (çarpıştırıcı, CamParca ve çatlak işareti aynı) — panes become clear rulers (collider, CamParca and crack mark stay)
        var kopru = b.GetComponent<CamKoprusu>();
        if (kopru != null && kopru.Parcalar != null)
            foreach (var p in kopru.Parcalar)
            {
                if (p == null) continue;
                var bc = p.GetComponent<BoxCollider>();
                if (bc == null || Model("Masa_CamCetvel", p.transform, Vector3.zero, bc.size, d3, false) == null) continue;
                foreach (var ad in new[] { "Cam", "Gorsel" }) { var c = p.transform.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
            }

        // Başta kalemlik, sonda zımba ve ataş (ışık çizgileri z 46.5 ve 53.5 boş kalır) — pencil cup at the start, stapler and clip at the end (light lines stay clear)
        Oyuncak(t, "Masa_Kalemlik", new Vector3(199.2f, 0f, 55.0f), 2.621f, 0f);
        Oyuncak(t, "Masa_Zimba", new Vector3(240.5f, 0f, 44.6f), 0.757f, 0f);
        Model("Masa_Atas", DuvarKok(t, "Atas", new Vector3(237f, 0f, 55.1f), -20f), Vector3.zero, new Vector3(0f, 0.09f, 0f), d3);
    }

    /// <summary>3. bölüm (Atış ve Gizli Yol): hedef duvarı ahşap çerçeveli dev mantar pano, hedef raptiyeli kâğıt hedef (saplanmış kalemlerle),
    /// kutu dev silgi; odada lastikli sapan ve zımba. Işık şeridi (z 56..60) boş kalır. Bolum3() en sonda çağırır.
    /// Level 3 (Throw and Hidden Path): the target wall is a giant wood-framed cork board, the target a pinned paper target (with pencils stuck in it),
    /// the box a giant eraser; a slingshot and a stapler in the room. The light strip (z 56..60) stays clear. Called at the end of Bolum3().</summary>
    static void MasaAtisOdasi(Bolum b)
    {
        var t = b.transform;
        // Boşluğun iki yanı açıktı: düşen dev masada sonsuza yürüyordu. Yan duvarlar hedef duvarına kadar uzar (masa yüzeyinden, y -1..3)
        // The gap's sides were open: whoever fell in walked off across the giant desk forever. The side walls now run to the target wall (from the desk top, y -1..3)
        foreach (float z in new[] { 60.5f, 39.5f })
            Kutu3D(t, "Duvar_Bosluk", new Vector3(417f, 1f, z), new Vector3(10f, 4f, 1f), mDuvar3D);
        MasaKabuk(t, 397f, 423f, 401.5f);   // Oda + boşluk + hedef duvarı tavanla kapanır — room + gap + target wall under one ceiling
        MasaOdaGiydir(t);
        MasaSinir(t, 397f, 423f, 39f, 61f);   // Oda + boşluk + hedef duvarı — room + gap + target wall
        foreach (var kn in b.Kutular) MasaKutuGiydir(kn, "Masa_Silgi", 1f);

        // Hedef duvarı → mantar pano + ahşap çerçeve (çerçeve duvardan 2 cm önde) — the target wall becomes a cork board + wooden frame
        var duvar = t.Find("HedefDuvari");
        if (duvar != null)
        {
            var s = duvar.localScale; float yuz = duvar.position.x - s.x / 2f, ust = duvar.position.y + s.y / 2f;
            duvar.GetComponent<Renderer>().sharedMaterial = MutfakDokuMat("MasaMantar", 256, 256, MasaGovdePiksel, "3D_MasaMantar_" + Mathf.RoundToInt(s.z * 10), new Vector2(s.z / 2.5f, s.y / 2.5f), false, 0.05f);
            var cerceve = malzHaritasi["MasaCetvel"];
            foreach (var (merkez, boyut) in new[] {
                (new Vector3(yuz - 0.08f, ust - 0.18f, duvar.position.z), new Vector3(0.12f, 0.36f, s.z)),
                (new Vector3(yuz - 0.08f, (ust - 0.36f + 0f) / 2f, duvar.position.z - s.z / 2f + 0.18f), new Vector3(0.12f, ust - 0.36f, 0.36f)),
                (new Vector3(yuz - 0.08f, (ust - 0.36f + 0f) / 2f, duvar.position.z + s.z / 2f - 0.18f), new Vector3(0.12f, ust - 0.36f, 0.36f)) })
            {
                var c = Kutu3D(t, "PanoCerceve", merkez, boyut, cerceve);
                Object.DestroyImmediate(c.GetComponent<Collider>());
            }
            // Panoya iğnelenmiş iki not (hedefin uzağında) — two notes pinned to the board (away from the target)
            Model("Masa_NotKagidi", DuvarKok(t, "PanoNotu", new Vector3(yuz - 0.005f, 3.9f, 44f), -90f), Vector3.zero, new Vector3(0f, 1.444f, 0f), d3);
            Model("Masa_NotKagidi", DuvarKok(t, "PanoNotu", new Vector3(yuz - 0.005f, 2.0f, 56.5f), -90f), Vector3.zero, new Vector3(0f, 1.444f, 0f), d3);
        }
        // Hedef → raptiyeli kâğıt hedef (tetik ve HedefNet aynı) — the target becomes a pinned paper target (trigger and HedefNet stay)
        var hedef = t.Find("Hedef");
        if (hedef != null && Model("Masa_HedefKagit", hedef, Vector3.zero, new Vector3(0f, 2.5f, 0f), d3) != null)
        {
            foreach (var ad in new[] { "Hedef", "Disk", "Ic" }) { var c = hedef.Find(ad); if (c != null) c.gameObject.SetActive(false); }
            // Atılan silgi kaybolmaz, hedefe yapışıp orada kalır: halkaların ön yüzü hedefin 18 cm arkasında, silgi yarı boyu + 2 cm önde durur
            // The thrown eraser doesn't vanish, it sticks to the target and stays: the rings' front face is 18 cm behind the target centre, the eraser sits half its size + 2 cm in front
            var yuzey = new GameObject("YapismaYuzeyi").transform;
            yuzey.SetParent(hedef, false);
            yuzey.position = hedef.position + new Vector3(0.18f, 0f, 0f);
            yuzey.rotation = Quaternion.Euler(0f, -90f, 0f);   // İleri = -x (odaya) — forward = -x (into the room)
            var hn = hedef.GetComponent<HedefNet>();
            if (hn != null) { hn.Yapistir = true; hn.YapismaYuzeyi = yuzey; hn.YapismaYaricap = 0.6f; hn.TopYaricap = 0.52f; }
        }

        // Ön duvar boyunca: sapan ve zımba (şerit ve çıkıştan uzak) — along the front wall: slingshot and stapler (away from the strip and the exit)
        Oyuncak(t, "Masa_Sapan", new Vector3(399.4f, 0f, 41.3f), 2.216f, 20f);
        Oyuncak(t, "Masa_Zimba", new Vector3(404.5f, 0f, 40.8f), 0.757f, 0f);
    }

    /// <summary>2D: silgi kulesi engel, kalem kutusu gizli platform (Dunya2DMekanik çağırır) — 2D: eraser tower barrier, pencil case hidden platform</summary>
    static bool Masa2DMekanik(Transform tr, Renderer r, Vector3 s)
    {
        if (r == null || r.sharedMaterial == null) return false;
        if (tr.name == "Engel" && r.sharedMaterial == mEngel)
        {
            Giydir(tr, "Masa2D_Engel", Vector3.zero, new Vector3(s.x * 1.075f, s.y * 7.99f / 8f, 0.94f));
            return true;
        }
        if (tr.name == "Duvar" && r.sharedMaterial == mEngel)
        {
            // 1. bölümün aşılmaz duvarı: ayakta dev kitap, sırtı öne — level 1's unclimbable wall: a giant standing book, spine forward
            Giydir(tr, "Masa2D_Duvar", Vector3.zero, new Vector3(s.x, s.y, 1.816f));
            return true;
        }
        if (tr.name == "GizliPlatform" && tr.GetComponent<RolIpucu>() != null)
        {
            // Sadece BEDEN'in gördüğü fermuarlı kalem kutusu (RolIpucu çocuk görüntüleri de gizler) — a zip pencil case only BEDEN sees
            Giydir(tr, "Masa2D_GizliPlatform", Vector3.zero, new Vector3(s.x * 2.462f / 2.5f, s.y * 0.54f / 0.5f, 0.907f));
            return true;
        }
        return false;
    }

    /// <summary>4. bölüm (Merdiven): dev masadaki minik oda — kitap yığını duvarlar, kareli kâğıt zemin, kutular yapışkan not küpü,
    /// tabela bantlı not kâğıdında; kalemlik, zımba ve ataş. Işık şeridi (z 56..60) ve kutuların yolu boş kalır. Bolum4() en sonda çağırır.
    /// Level 4 (Stairs): the tiny room on the giant desk — stacked-book walls, graph-paper floor, the boxes are sticky-note cubes,
    /// the sign is on a taped note; a pencil cup, a stapler and a paper clip. The light strip (z 56..60) and the boxes' path stay clear.
    /// Called at the end of Bolum4().</summary>
    static void MasaMerdivenOdasi(Bolum b)
    {
        var t = b.transform;
        MasaKabuk(t, 593f, 631f, 601f);
        MasaOdaGiydir(t);
        MasaSinir(t, 593f, 631f, 39f, 61f);

        // Kutular → yapışkan not küpleri (çarpıştırıcı, fizik, F ile sabitleme ve gölge aynı) — the boxes become sticky-note cubes
        string[] kupler = { "Masa_NotKupuSari", "Masa_NotKupuPembe" };
        for (int i = 0; i < b.Kutular.Length; i++) MasaKutuGiydir(b.Kutular[i], kupler[i % kupler.Length], 1.119f);

        // Tabelanın arkasında bantlı not kâğıdı (duvardan 2,5 cm, yazıdan 2,5 cm) — a taped note behind the sign (2.5 cm off the wall and the text)
        Model("Masa_NotKagidi", DuvarKok(t, "NotKagidi", new Vector3(612f, 2.2f, 59.995f), 180f), Vector3.zero, new Vector3(0f, 1.444f, 0f), d3);

        // Ön köşede kalemlik, ön duvarda zımba, yerde ataş — pencil cup in the front corner, stapler by the front wall, paper clip on the floor
        Oyuncak(t, "Masa_Kalemlik", new Vector3(596.2f, 0f, 41.8f), 2.621f, 0f);
        Oyuncak(t, "Masa_Zimba", new Vector3(612f, 0f, 40.8f), 0.757f, 0f);
        Model("Masa_Atas", DuvarKok(t, "Atas", new Vector3(618f, 0f, 49f), 25f), Vector3.zero, new Vector3(0f, 0.09f, 0f), d3);
    }
}
