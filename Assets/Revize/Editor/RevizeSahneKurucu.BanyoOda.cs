// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.BanyoOda.cs
// Mekanik: Banyo odalarının yeniden tasarımı: tavanlı, fayanslı, lambalı gerçek bir banyo kabuğu ve
//          bölüme özel eşyalar.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Banyo odalarının yeniden tasarımı: tavanlı, fayanslı, lambalı gerçek bir banyo kabuğu ve bölüme özel eşyalar.
// İlk olarak 18. bölüm (Minik Yazı): uzun lavabo tezgâhı ve aynası, göz muayene tablosu. Diğer banyo bölümleri teker teker bu kabuğa geçecek.
// Bathroom room redesign: a real bathroom shell (ceiling, tiles, lamps) plus level-specific props.
// First level 18 (Tiny Text): a long vanity with its mirror, an eye chart. The other bathroom levels will move to this shell one by one.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    const float BanyoTavanY = 5f;   // Banyo yüksekliği — bathroom height

    static void BanyoOdaMateryalleri()
    {
        TeraziMateryalleri();       // Oyuncak renkleri (OyuncakKirmizi …) — toy colours
        OyunOdaMateryalleri();      // OyunMor, OyunTuruncu …
        BanyoMateryalleri();
        BuyutecMateryalleri();
        if (malzHaritasi.ContainsKey("BanyoPorselen")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        malzHaritasi["BanyoPorselen"] = mPorselen;
        malzHaritasi["BanyoKrom"] = mKrom;
        malzHaritasi["BanyoMermer"] = Mat("3D_BanyoMermer", new Color32(222, 222, 232, 255), false, 0.6f);
        malzHaritasi["BanyoBuzluCam"] = Mat("3D_BanyoBuzluCam", new Color32(214, 232, 244, 255), true);           // Dışarıdan ışık alan buzlu cam — frosted glass lit from outside
        malzHaritasi["BanyoLila"] = Mat("3D_BanyoLila", new Color32(178, 160, 228, 255), false, 0.3f);
        malzHaritasi["BanyoNane"] = Mat("3D_BanyoNane", new Color32(150, 214, 192, 255), false, 0.2f);
        malzHaritasi["BanyoAmpul"] = Mat("3D_BanyoAmpul", new Color32(255, 240, 200, 255), true);
        malzHaritasi["BanyoHasir"] = Mat("3D_BanyoHasir", new Color32(200, 160, 106, 255), false, 0.1f);
        malzHaritasi["BuyutecCam"] = mBuyutecCam;
        malzHaritasi["BuyutecCerceve"] = mBuyutecCerceve;
        malzHaritasi["BuyutecSap"] = mBuyutecSap;
        malzHaritasi["BanyoAyna"] = mAyna;
        malzHaritasi["BanyoMurekkep"] = Mat("3D_BanyoMurekkep", new Color32(26, 34, 98, 255), false, 0.6f);
        malzHaritasi["BanyoMurekkepAcik"] = Mat("3D_BanyoMurekkepAcik", new Color32(128, 152, 224, 255), false, 0.3f);
    }

    /// <summary>Banyo kabuğu: duvarlar 5 m (altı lila fayans + bordür, üstü açık boya), karo zemin, tavan, iki kubbe lamba, buzlu pencere.
    /// "Bolme_" bölmeleri de tavana kadar uzar. Bathroom shell: 5 m walls (lilac tiles + border below, pale paint above),
    /// tiled floor, ceiling, two dome lamps, a frosted window. "Bolme_" partitions also reach the ceiling.</summary>
    static void BanyoKabuk(Transform t, float cx)
    {
        BanyoOdaMateryalleri();
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            if (r.name == "Zemin3D") r.sharedMaterial = BanyoDokusu("BanyoZeminKaro", r.transform.localScale.x / 2f, r.transform.localScale.z / 2f, false);
            else if (r.name.StartsWith("Duvar_") || r.name.StartsWith("Bolme_"))
            {
                var tr = r.transform;
                Vector3 p = tr.position; p.y = BanyoTavanY / 2f; tr.position = p;
                Vector3 s = tr.localScale; s.y = BanyoTavanY; tr.localScale = s;
                r.sharedMaterial = BanyoDokusu("BanyoDuvarFayans", Mathf.Max(s.x, s.z) / 2.5f, 1f, true);
            }
        }
        // Tavan (adı "Tavan": kameralar içinden geçmesin) — Ceiling (named "Tavan": cameras won't pass through)
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, BanyoTavanY + 0.15f, 50f), new Vector3(46f, 0.3f, 22f), Mat("3D_BanyoTavan", new Color32(246, 248, 252, 255), false, 0.1f));
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        // Kubbe lambalar ve serin beyaz ışık — Dome lamps and cool white light
        for (int i = 0; i < 2; i++)
        {
            var a = DuvarKok(t, "TavanLamba", new Vector3(cx - 9f + 18f * i, BanyoTavanY, 50f), 0f);
            Model("Banyo_TavanLamba", a, Vector3.zero, new Vector3(0f, 0.495f * 1.4f, 0f), d3);
            var lg = new GameObject("Isik").AddComponent<Light>();
            lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(0f, -1.3f, 0f);
            lg.type = LightType.Point; lg.color = new Color32(236, 244, 255, 255);
            lg.range = 22f; lg.intensity = 3.5f; lg.shadows = LightShadows.None;
        }
        // Buzlu pencere uç duvarda — Frosted window on the end wall
        Model("Banyo_Pencere", DuvarKok(t, "Pencere", new Vector3(cx + 22f, 1.6f, 50f), -90f), Vector3.zero, new Vector3(0f, 1.52f * 1.3f, 0f), d3);
    }

    /// <summary>Duvara asılı, çarpışmalı eşya: kutu dönmeden önce modele oturtulur (Oyuncak gibi) — A wall-mounted item with collision: the box is fitted before turning (like Oyuncak)</summary>
    static void DuvarEsyasi(Transform t, string model, Vector3 konum, float yaw, float boy)
    {
        var k = DuvarKok(t, model, konum, 0f);
        Carpisma(Model(model, k, Vector3.zero, new Vector3(0f, boy, 0f), d3));
        k.rotation = Quaternion.Euler(0f, yaw, 0f);
    }

    /// <summary>Çarpışmasız süs kökü (duvara asılan ya da tavandan sarkan eşyalar için) — A collider-free decor root (for wall or ceiling items)</summary>
    static Transform DuvarKok(Transform t, string ad, Vector3 konum, float yaw)
    {
        var k = new GameObject(ad).transform;
        k.SetParent(t, false); k.position = konum; k.rotation = Quaternion.Euler(0f, yaw, 0f); k.gameObject.layer = d3;
        return k;
    }

    /// <summary>Aynanın altına boydan boya lavabo tezgâhı (3 m'lik modüller), üstüne ampul dizisi; her üç modülde bir lavabo.
    /// A full-length vanity under the mirror (3 m modules) with a bulb bar above; a sink on every third module.</summary>
    static void LavaboTezgahi(Transform t, float xMin, float xMax, float ampulY)
    {
        BanyoOdaMateryalleri();
        int n = Mathf.Max(1, Mathf.RoundToInt((xMax - xMin) / 3f));
        float w = (xMax - xMin) / n;
        Vector3 B(float x, float y, float z) => new Vector3(-x, z, -y);   // Blender (x, y, z) → kök yereli (dönmeden önce) — Blender to root-local (before turning)
        for (int i = 0; i < n; i++)
        {
            float x = xMin + w * (i + 0.5f);
            var kok = new GameObject("Tezgah_" + (i + 1));
            kok.layer = d3; kok.transform.SetParent(t, false);
            kok.transform.position = new Vector3(x, 0f, 59.5f);
            Carpisma(Model("Banyo_TezgahModul", kok.transform, Vector3.zero, new Vector3(w, 1.09f, 1f), d3, false));
            if (i % 3 == 1) Model("Banyo_Lavabo", kok.transform, B(0f, 0f, 0.94f), new Vector3(0f, 0.375f, 0f), d3);
            else if (i % 2 == 0) Model("Banyo_TezgahEsya", kok.transform, B(i % 4 == 0 ? 0.6f : -0.6f, 0.2f, 0.94f), new Vector3(0f, 0.402f, 0f), d3);
            kok.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            Model("Banyo_AmpulDizisi", DuvarKok(t, "AmpulDizisi_" + (i + 1), new Vector3(x, ampulY, 60f), 180f), Vector3.zero, new Vector3(w, 0.21f, 0.22f), d3, false);
        }
    }

    // 18. bölüm (Minik Yazı) eşyaları: büyütecin "minik yazı" fikri — satırları küçülen göz tablosu; banyo köşesi: havlu askısı,
    // çamaşır sepeti, lavabo önünde paspas. Level 18 (Tiny Text) props: the "tiny text" idea — an eye chart whose rows shrink;
    // a bathroom corner: towel rail, laundry basket, a mat in front of the sink.
    static void MinikYaziSusleri(Transform t, float cx)
    {
        BanyoOdaMateryalleri();
        Model("Banyo_GozTablosu", DuvarKok(t, "GozTablosu", new Vector3(cx - 17.5f, 0.9f, 60f), 180f), Vector3.zero, new Vector3(0f, 2.6f, 0f), d3);
        Model("Banyo_HavluAskisi", DuvarKok(t, "HavluAskisi", new Vector3(cx - 22f, 0.75f, 54.5f), 90f), Vector3.zero, new Vector3(0f, 0.836f * 1.3f, 0f), d3);
        Oyuncak(t, "Banyo_CamasirSepeti", new Vector3(cx - 20.6f, 0f, 57.8f), 0.758f * 1.4f, 180f);
        Model("Banyo_Paspas", DuvarKok(t, "Paspas", new Vector3(cx + 0.5f, 0f, 57.9f), 180f), Vector3.zero, new Vector3(0f, 0.036f, 0f), d3);   // Ortadaki lavabonun önü — in front of the middle sink
    }

    // 17. bölüm (Büyüteç) eşyaları: büyütme fikri — duvarda akordeon kollu büyüten makyaj aynası, cam rafta minicik şişeler
    // (sayfadaki minik platformların odadaki karşılığı); banyo köşesi: köpüklü, ördekli pençe ayaklı küvet ve paspası.
    // Level 17 (Magnifier) props: the magnifying idea — a magnifying make-up mirror on an accordion arm, wee bottles on a glass shelf
    // (the room's take on the tiny platforms); a bathroom corner: a bubbly clawfoot tub with a duck, and its mat.
    static void BuyutecSusleri(Transform t, float cx)
    {
        BanyoOdaMateryalleri();
        Oyuncak(t, "Banyo_Kuvet", new Vector3(cx - 19.8f, 0f, 58.95f), 1.392f * 1.15f, 180f);   // Sol köşede, musluğu duvar tarafında — left corner, tap by the wall
        Model("Banyo_Paspas", DuvarKok(t, "Paspas", new Vector3(cx - 19.7f, 0f, 57.0f), 180f), Vector3.zero, new Vector3(0f, 0.036f, 0f), d3);
        // Duvardan uzananlar çarpışmalı: içinden geçilmez — items sticking out of the wall get collision: no walking through them
        DuvarEsyasi(t, "Banyo_MinikRaf", new Vector3(cx - 22f, 0.9f, 54f), 90f, 0.615f * 1.6f);
        DuvarEsyasi(t, "Banyo_MakyajAynasi", new Vector3(cx + 20.2f, 1.0f, 60f), 180f, 0.75f * 1.8f);
    }

    /// <summary>Küvetin görünümü: duvarları nane fayansla kaplar, üstüne yuvarlak porselen kenar (Blender) koyar. Çarpışma kutuları aynı kalır.
    /// Tub look: covers the walls with mint tiles and puts a rounded porcelain rim (Blender) on top. Colliders stay the same.</summary>
    static void KuvetGorunumu(Transform t, float cx, float w, float zM, float d, float h)
    {
        BanyoOdaMateryalleri();
        // Taban duvarların arasına çekilir: ön yüzü fayansla aynı düzlemde kalıp titreşmesin — the floor is pulled inside the walls so its face doesn't z-fight with the tiles
        var taban = t.Find("Kuvet_Taban");
        if (taban != null) taban.localScale = new Vector3(w - 0.58f, taban.localScale.y, d - 0.58f);
        foreach (var ad in new[] { "Kuvet_On", "Kuvet_Arka", "Kuvet_Sol", "Kuvet_Sag" })
        {
            var p = t.Find(ad);
            if (p == null) continue;
            Vector3 sc = p.localScale;
            p.GetComponent<Renderer>().sharedMaterial = KuvetDokusu(Mathf.Max(sc.x, sc.z), sc.y);
        }
        foreach (var (merkez, boyut) in new[] {
            (new Vector3(cx, h, zM - d / 2f + 0.15f), new Vector3(w + 0.1f, 0.14f, 0.42f)), (new Vector3(cx, h, zM + d / 2f - 0.15f), new Vector3(w + 0.1f, 0.14f, 0.42f)),
            (new Vector3(cx - w / 2f + 0.15f, h, zM), new Vector3(0.42f, 0.14f, d)), (new Vector3(cx + w / 2f - 0.15f, h, zM), new Vector3(0.42f, 0.14f, d)) })
            Model("Banyo_KuvetKenar", DuvarKok(t, "KuvetKenar", merkez, 0f), Vector3.zero, boyut, d3, false);
    }

    /// <summary>Küvette yüzen iki ördek ve bir tekne (musluk ve tıpadan uzakta) — two ducks and a boat afloat in the tub (away from the tap and plug)</summary>
    static Transform[] KuvetYuzenleri(Transform t, float xMin, float xMax, float zM, float suY)
    {
        BanyoOdaMateryalleri();
        float w = xMax - xMin;
        var liste = new System.Collections.Generic.List<Transform>();
        // Orijin su çizgisinde; ilk yer = tabana oturmuş hâli (taban üstü + su çizgisinin altında kalan kısım) — origin at the waterline; built sitting on the floor
        foreach (var (model, ux, dz, yaw, boy, altPay) in new[] {
            ("Banyo_Ordek", 0.3f, -0.35f, 150f, 0.48f * 1.6f, 0.11f * 1.6f), ("Banyo_Ordek", 0.55f, 0.45f, 220f, 0.48f * 1.3f, 0.11f * 1.3f), ("Banyo_Tekne", 0.75f, -0.1f, 170f, 0.36f * 1.6f, 0.04f * 1.6f) })
        {
            var k = DuvarKok(t, model, new Vector3(xMin + w * ux, suY + altPay + 0.01f, zM + dz), yaw);
            Model(model, k, Vector3.zero, new Vector3(0f, boy, 0f), d3);
            liste.Add(k);
        }
        return liste.ToArray();
    }

    // 16. bölüm (Taşkın) eşyaları: taşan suyun izleri — sarı "kaygan zemin" uyarısı, küvetin önünde su birikintileri, kova ve paspas;
    // banyo köşesi: havlu askısı ve çamaşır sepeti. Level 16 (Overflow) props: traces of the overflowing water — a yellow wet-floor sign,
    // puddles in front of the tub, a bucket and mop; a bathroom corner: towel rail and laundry basket.
    static void TaskinSusleri(Transform t, float cx)
    {
        BanyoOdaMateryalleri();
        Oyuncak(t, "Banyo_Uyari", new Vector3(cx - 7f, 0f, 54.6f), 0.843f * 1.6f, 200f);
        Oyuncak(t, "Banyo_KovaPaspas", new Vector3(cx + 11.6f, 0f, 58.6f), 1.454f * 1.2f, 180f);
        foreach (var (x, z, yaw) in new[] { (-8.5f, 55.1f, 10f), (0.5f, 55.3f, -15f), (6.5f, 54.9f, 30f) })
            Model("Banyo_Birikinti", DuvarKok(t, "Birikinti", new Vector3(cx + x, 0.006f, z), yaw), Vector3.zero, new Vector3(2.4f, 0.012f, 1.6f), d3, false);
        Model("Banyo_HavluAskisi", DuvarKok(t, "HavluAskisi", new Vector3(cx - 22f, 0.75f, 54.5f), 90f), Vector3.zero, new Vector3(0f, 0.836f * 1.3f, 0f), d3);
        Oyuncak(t, "Banyo_CamasirSepeti", new Vector3(cx - 20.6f, 0f, 58.6f), 0.758f * 1.4f, 180f);
    }

    // 15. bölüm (Mürekkep Duvar) eşyaları: "su mürekkebi eritir" — küvetin üstündeki fayanslara mürekkeple çizilmiş tuğla duvar
    // (alt sıraları su sıçramasıyla silinmiş, mürekkep akıyor), devrik mürekkep şişeli tabure, süngerli temizlik kovası.
    // Level 15 (Ink Wall) props: "water melts ink" — a brick wall drawn in ink on the tiles above the tub (bottom rows washed out,
    // ink running), a stool with a tipped-over ink bottle, a cleaning bucket with a sponge.
    static void MurekkepSusleri(Transform t, float cx)
    {
        BanyoOdaMateryalleri();
        Model("Banyo_MurekkepCizim", DuvarKok(t, "MurekkepCizim", new Vector3(cx - 3f, 1.45f, 60f), 180f), Vector3.zero, new Vector3(0f, 2.085f * 1.3f, 0f), d3);
        Oyuncak(t, "Banyo_MurekkepTabure", new Vector3(cx - 14.8f, 0f, 58.6f), 0.864f * 1.3f, 180f);   // Küvetin başında — at the head of the tub
        Oyuncak(t, "Banyo_SungerKova", new Vector3(cx + 11.3f, 0f, 58.4f), 0.866f * 1.3f, 160f);       // Küvetin sonunda, bölmenin önünde — at the tub's end, by the partition
        Model("Banyo_HavluAskisi", DuvarKok(t, "HavluAskisi", new Vector3(cx - 22f, 0.75f, 54.5f), 90f), Vector3.zero, new Vector3(0f, 0.836f * 1.3f, 0f), d3);
        Oyuncak(t, "Banyo_CamasirSepeti", new Vector3(cx - 20.6f, 0f, 57f), 0.758f * 1.4f, 180f);
    }

    // 14. bölüm (Musluk) eşyaları: "musluk suyu yükseltir, kâğıt gemiler de onunla" — küvette yüzen kâğıt gemiler (sayfadakilerle aynı:
    // beyaz kâğıt, mavi şerit), küvetin üstünde gemilerin demirlediği raf (sayfadaki rafın hâli), küvette renkli su ölçer,
    // kâğıt destesi ve yarım gemilerle katlama taburesi. Level 14 (Tap) props: "the tap raises the water, and the paper boats with it" —
    // paper boats afloat in the tub (like the page's), a shelf above the tub where boats are docked, a coloured water gauge, a folding stool.
    static Transform[] MuslukSusleri(Transform t, float cx, float xMin, float xMax, float zM)
    {
        BanyoOdaMateryalleri();
        Model("Banyo_GemiRafi", DuvarKok(t, "GemiRafi", new Vector3(xMax - 4.5f, 2.1f, 60f), 180f), Vector3.zero, new Vector3(0f, 0.633f * 1.3f, 0f), d3);
        Model("Banyo_SuOlcer", DuvarKok(t, "SuOlcer", new Vector3(xMax - 1.5f, 0.2f, 59.4f), 180f), Vector3.zero, new Vector3(0f, 1.2f, 0f), d3);   // Küvetin içinde, arka duvara yaslı — inside the tub, against the back wall
        Oyuncak(t, "Banyo_KagitTabure", new Vector3(xMin - 2.4f, 0f, 58.4f), 0.882f * 1.3f, 190f);
        Model("Banyo_HavluAskisi", DuvarKok(t, "HavluAskisi", new Vector3(cx - 22f, 0.75f, 54.5f), 90f), Vector3.zero, new Vector3(0f, 0.836f * 1.3f, 0f), d3);
        Oyuncak(t, "Banyo_CamasirSepeti", new Vector3(cx - 20.6f, 0f, 57f), 0.758f * 1.4f, 180f);
        // Küvette yüzen iki kâğıt gemi (tabana oturmuş kurulur, su gelince yüzer) — two paper boats in the tub (built resting on the floor, float when the water comes)
        float w = xMax - xMin;
        var gemiler = new Transform[2];
        foreach (var (i, ux, dz, yaw) in new[] { (0, 0.42f, 0.3f, 15f), (1, 0.66f, -0.45f, -20f) })
        {
            var k = DuvarKok(t, "KagitGemi", new Vector3(xMin + w * ux, 0.2f + 0.052f * 1.2f + 0.01f, zM + dz), yaw);
            Model("Banyo_KagitGemi", k, Vector3.zero, new Vector3(0f, 0.772f * 1.2f, 0f), d3);
            gemiler[i] = k;
        }
        return gemiler;
    }

    /// <summary>Şalterle yere inen bölme kapısının dünyaya özel görünümü: turuncu kutu gizlenir, yerine Blender kapı gelir.
    /// Çarpışma kutusu ve KapiInen aynı kalır; görsel kapıyla birlikte iner.
    /// World-specific look for the switch-lowered partition door: the orange box is hidden and a Blender door takes its place.
    /// The collider and KapiInen stay; the visual sinks with the door.</summary>
    static void KapiGorunumu(GameObject kapi, string model, float boy)
    {
        var r = kapi.GetComponent<Renderer>();
        var s = kapi.transform.localScale;
        // Ölçekli kutunun altında ölçeği sıfırlayan ara kök, sonra dönen kök (eğrilme olmasın) — an un-scaling middle root under the scaled box, then the turned root (no skew)
        var g = new GameObject("Gorsel").transform;
        g.SetParent(kapi.transform, false);
        g.localPosition = new Vector3(0f, -0.5f, 0f);
        g.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
        g.gameObject.layer = d3;
        var k = new GameObject(model).transform;
        k.SetParent(g, false);
        k.localRotation = Quaternion.Euler(0f, 90f, 0f);   // Kapı yüzü bölmenin iki yanına bakar — the door faces both sides of the partition
        k.gameObject.layer = d3;
        if (Model(model, k, Vector3.zero, new Vector3(0f, boy, 0f), d3) != null && r != null) r.enabled = false;
    }

    /// <summary>Küvet kaplaması: nane rengi küçük kare fayans (1 m = 4 fayans) — Tub surround: small mint square tiles (1 m = 4 tiles)</summary>
    static Material KuvetDokusu(float tx, float ty)
    {
        const string ad = "BanyoKuvetFayans";
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            Color f1 = new Color32(168, 222, 204, 255), f2 = new Color32(156, 212, 194, 255), derz = new Color32(246, 250, 248, 255);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    tex.SetPixel(x, y, (x % 64 < 3 || y % 64 < 3) ? derz : (((x / 64) + (y / 64)) % 2 == 0 ? f1 : f2));
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat; imp.mipmapEnabled = true; imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, 0.5f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku; m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Banyo dokuları: duvar = alt 1,9 m lila fayans + mor bordür + açık boya (tek tekrar = tüm yükseklik); zemin = beyaz-mavi kare karo.
    /// Bathroom textures: wall = 1.9 m lilac tiles + purple border + pale paint (one repeat = full height); floor = white/blue square tiles.</summary>
    static Material BanyoDokusu(string ad, float tx, float ty, bool duvar)
    {
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            int w = 256, h = duvar ? 512 : 256;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            Color fayans = new Color32(196, 184, 236, 255), fayans2 = new Color32(186, 172, 230, 255), derz = new Color32(246, 244, 252, 255);
            Color bordur = new Color32(122, 98, 196, 255), boya = new Color32(240, 238, 248, 255), alt = new Color32(150, 128, 214, 255);
            Color beyaz = new Color32(242, 246, 250, 255), mavi = new Color32(156, 186, 214, 255), zDerz = new Color32(200, 210, 222, 255);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    if (duvar)
                    {
                        if (y < 12) c = alt;                                                            // Süpürgelik fayansı — skirting tile
                        else if (y < 196) c = (x % 32 < 2 || (y - 12) % 32 < 2) ? derz : (((x / 32) + ((y - 12) / 32)) % 3 == 0 ? fayans2 : fayans);
                        else if (y < 210) c = (y == 199 || y == 206) ? derz : bordur;                  // Bordür — border
                        else c = Color.Lerp(boya, derz, 0.15f * Mathf.Sin(y * 0.05f) * Mathf.Sin(x * 0.05f));
                    }
                    else
                        c = (x % 64 < 2 || y % 64 < 2) ? zDerz : (((x / 64) + (y / 64)) % 2 == 0 ? beyaz : mavi);
                    tex.SetPixel(x, y, c);
                }
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            UnityEditor.AssetDatabase.ImportAsset(yol);
            var imp = (UnityEditor.TextureImporter)UnityEditor.AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        var doku = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, duvar ? 0.35f : 0.45f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku;
        m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }
}
