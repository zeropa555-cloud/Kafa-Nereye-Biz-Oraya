// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CocukKale.cs
// Mekanik: Çocuk Odası dünyası: 9. bölüm (Kapı Bekçisi). Fikir "karton kale oyunu": odayı ikiye
//          bölen boyalı, mazgallı bir karton kale suru.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çocuk Odası dünyası: 9. bölüm (Kapı Bekçisi). Fikir "karton kale oyunu": odayı ikiye bölen duvar boyalı taşlı, mazgallı bir karton kale suru,
// BEDEN'in geçtiği kapı demir kuşaklı ahşap kale kapısı, iki yanında kırmızı külahlı kuleler. Öbür tarafta hedef, duvardaki kalkan;
// yanında sancaklar. Başlangıçta sallanan at ve zırh askısı, öbür tarafta oyun çadırı, yatak ve harf blokları. Sayfada duvar, parmaklıklı bir kale burcu.
// Kids' room world: level 9 (Gatekeeper). The idea is "a cardboard castle game": the dividing wall is a cardboard castle wall with painted stones
// and battlements, the door BEDEN walks through is a wooden castle gate with iron bands, with red-roofed towers on both sides. On the far side
// the target is a shield on the wall, between two banners. A rocking horse and an armour stand at the start; a play tent, the bed and letter
// blocks on the far side. On the page the wall becomes a castle gate tower with a portcullis.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void KaleMateryalleri()
    {
        CocukMateryalleri();
        if (malzHaritasi.ContainsKey("CocukKaleGri")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        void M(string ad, Color32 r, float p = 0.2f) => malzHaritasi[ad] = Mat("3D_" + ad, r, false, p);
        M("CocukKaleGri", new Color32(190, 190, 210, 255), 0.05f);
        M("CocukKaleKoyu", new Color32(140, 140, 168, 255), 0.05f);
        M("CocukKirmizi", new Color32(220, 70, 70, 255), 0.3f);
        M("CocukYele", new Color32(246, 236, 212, 255), 0.02f);
    }

    /// <summary>9. bölüm (Kapı Bekçisi) karton kale odası; Bolum9() en sonda çağırır — Level 9 (Gatekeeper) cardboard castle room; called at the end of Bolum9()</summary>
    static void KaleCocukOdasi(Bolum b, Transform kapi)
    {
        var t = b.transform;
        const float cx = 1615f;
        KaleMateryalleri();
        // Sağ uç duvarın önünde hedef duvarı var: pencere sol duvarda; lambalar fırlatma yolunun (z 50) dışında, mobil yok
        // The target wall stands in front of the right end wall: the window goes on the left wall; lamps off the throwing path (z 50), no mobile
        CocukKabuk(t, cx, 38f, -1, 44f, false);

        // Bölme duvarları → karton kale suru (çarpışma kutuları aynı) — the partition walls become a cardboard castle wall (same colliders)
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
        // Kapı → demir kuşaklı ahşap kale kapısı (KapiInen onu yere gömer) — the door becomes a wooden castle gate (KapiInen sinks it into the floor)
        if (kapi != null && Model("Cocuk_KaleKapi", kapi, Vector3.zero, new Vector3(0.6f, 3f, 3f), d3, false) != null)
            kapi.GetComponent<Renderer>().enabled = false;
        // Kapının iki yanında kuleler — towers on both sides of the gate
        Oyuncak(t, "Cocuk_KaleKule", new Vector3(1606f, 0f, 54f), 4.905f, 0f);
        Oyuncak(t, "Cocuk_KaleKule", new Vector3(1606f, 0f, 59f), 4.905f, 0f);

        // Hedef duvarı: odanın boyunda, duvar kâğıtlı — the target wall: room height, wallpapered
        var hd = t.Find("HedefDuvari");
        if (hd != null)
        {
            var s = hd.localScale; s.y = CocukTavanY; hd.localScale = s;
            var p = hd.position; p.y = CocukTavanY / 2f; hd.position = p;
            hd.GetComponent<Renderer>().sharedMaterial = CocukDuvarDokusu(s.z / 3f);
        }
        // Hedef → duvardaki kalkan (tetik kutusu aynı); iki yanında sancaklar — the target becomes a shield on the wall (same trigger); banners on both sides
        var hedef = t.Find("Hedef");
        if (hedef != null)
        {
            var kk = new GameObject("Kalkan").transform;
            kk.SetParent(hedef, false); kk.localPosition = new Vector3(0.25f, 0f, 0f); kk.localRotation = Quaternion.Euler(0f, -90f, 0f); kk.gameObject.layer = d3;
            if (Model("Cocuk_KalkanHedef", kk, Vector3.zero, new Vector3(0f, 2.4f, 0f), d3) != null)
            {
                var eski = hedef.Find("Hedef"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
                foreach (var ad in new[] { "Disk", "Ic" }) { var c = hedef.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
            }
        }
        // Kutu → cırt cırtlı top: küre çarpıştırıcı, hafif yuvarlanır; kalkana çarpınca yapışır (HedefNet.Yapistir)
        // The box becomes a velcro ball: sphere collider, rolls a little; it sticks to the shield when it hits (HedefNet.Yapistir)
        if (b.Kutular != null && b.Kutular.Length > 0 && b.Kutular[0] != null)
        {
            var top = b.Kutular[0].transform;
            if (Model("Cocuk_CirtTop", top, Vector3.zero, new Vector3(0f, 0.8f, 0f), d3) != null)
            {
                foreach (var ad in new[] { "Kutu", "Gorsel" }) { var c = top.Find(ad); if (c != null) Object.DestroyImmediate(c.gameObject); }
                var kutuc = top.GetComponent<BoxCollider>(); if (kutuc != null) Object.DestroyImmediate(kutuc);
                top.gameObject.AddComponent<SphereCollider>().radius = 0.4f;
                var rb = top.GetComponent<Rigidbody>(); rb.angularDamping = 2f; rb.linearDamping = 0.2f;
                top.position = new Vector3(top.position.x, 0.4f, top.position.z);
            }
            if (hedef != null)
            {
                var yuzey = new GameObject("YapismaYuzeyi").transform;
                yuzey.SetParent(hedef, false);
                yuzey.position = hedef.position + new Vector3(0.125f, -0.045f, 0f);   // Kalkanın ön yüzü, halkaların ortası — the shield's front face, centre of the rings
                yuzey.rotation = Quaternion.Euler(0f, -90f, 0f);                      // İleri = -x (odaya) — forward = -x (into the room)
                var hn = hedef.GetComponent<HedefNet>();
                hn.Yapistir = true; hn.YapismaYuzeyi = yuzey; hn.YapismaYaricap = 0.6f; hn.TopYaricap = 0.36f;
            }
        }
        foreach (float z in new[] { 45.6f, 54.4f })
            Model("Cocuk_Sancak", DuvarKok(t, "Sancak", new Vector3(1632.97f, 4.6f, z), -90f), Vector3.zero, new Vector3(0f, 1.65f, 0f), d3);

        // Başlangıç tarafı: sallanan at, zırh askısı, oyuncak sandığı — the start side: rocking horse, armour stand, toy chest
        Oyuncak(t, "Cocuk_SallananAt", new Vector3(1600.5f, 0f, 57.3f), 1.444f, 20f);
        Oyuncak(t, "Cocuk_ZirhStand", new Vector3(1597.3f, 0f, 58.7f), 1.978f, 160f);
        Oyuncak(t, "Cocuk_Sandik", new Vector3(1601f, 0f, 41.2f), 1.109f, 0f);
        // Öbür taraf: oyun çadırı, yatak ve komodin, harf blokları; fırlatma yolu (z 46..54) boş — far side; the throwing path stays clear
        Oyuncak(t, "Cocuk_OyunCadiri", new Vector3(1613.5f, 0f, 58.2f), 2.422f, 180f);
        Oyuncak(t, "Cocuk_Yatak", new Vector3(1631.6f, 0f, 57.6f), 1.466f, 0f);
        Oyuncak(t, "Cocuk_Komodin", new Vector3(1632.4f, 0f, 59.5f), 1.268f, 180f);
        Oyuncak(t, "Cocuk_Bloklar", new Vector3(1617f, 0f, 42.2f), 1.08f, 10f);
        // Yazının arkasına mantar pano — a corkboard behind the sign
        Model("Cocuk_Pano", DuvarKok(t, "Pano", new Vector3(1620f, 2.2f, 59.97f), 180f), Vector3.zero, new Vector3(6f, 1.4f, 0.12f), d3, false);
    }
}
