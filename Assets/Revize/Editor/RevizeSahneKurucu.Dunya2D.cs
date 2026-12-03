// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.Dunya2D.cs
// Mekanik: KAFA'nın 2D sayfasında Banyo, Oyun Odası, Çatı Katı, Bahçe, Çocuk Odası ve Mutfak
//          bölümlerinin platformlarını ve çıkış kapılarını dünyaya özel giydirir.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// KAFA'nın 2D sayfasında Banyo, Oyun Odası, Çatı Katı, Bahçe, Çocuk Odası ve Mutfak bölümlerinin platformlarını ve çıkış kapılarını dünyaya özel giydirir.
// Dresses the 2D platforms and exit doors of the Bathroom, Playroom and Attic levels in their own world style.
// Mekanik değişmez: çarpıştırıcılar, boyutlar ve tetikler aynı kalır, sadece görünüş değişir.
// Mechanics stay the same: colliders, sizes and triggers are untouched, only the look changes.

using System.Collections.Generic;
using KafaNereye;
using UnityEditor;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    // Dünya adı → Blender model ön eki (Modeller/<önek>_Kenar, _Cerceve, _Kanat) — World name → Blender model prefix
    static readonly Dictionary<string, string> dunya2DOnEk = new Dictionary<string, string>
    {
        ["Banyo"] = "Banyo2D",
        ["Oyun Odası"] = "Oyun2D",
        ["Çatı Katı"] = "Cati2D",
        ["Bahçe"] = "Bahce2D",
        ["Çocuk Odası"] = "Cocuk2D",
        ["Mutfak"] = "Mutfak2D",
    };

    // Çalışma Masası: yalnızca yeniden tasarlanan bölümler (MasaYeni) yeni sayfa görünümünü alır — desk world: only redesigned levels get the new page look
    static string Dunya2DOnEki(float x) => dunya2DOnEk.TryGetValue(DunyaAdi(x), out var o) ? o : MasaYeni(x) ? "Masa2D" : null;

    static Material[] oyun2DKenarRenkleri;
    static Material[] cocuk2DKenarRenkleri;   // Masal kitabı kapakları — storybook covers

    /// <summary>Blender malzeme adlarını Unity malzemelerine bağlar — Maps the Blender material names to Unity materials</summary>
    static void Dunya2DMalzemeleri()
    {
        MasaModelMateryalleri();   // Çalışma masası: kalem, cetvel, kâğıt — desk: pencils, ruler, paper
        MutfakModelMateryalleri(); // Porselen, krom, nane, oyuncak, bahçe, çocuk odası ve mutfak renkleri — porcelain, chrome, mint, toy, garden, kids' room and kitchen colours
        if (malzHaritasi.ContainsKey("Banyo2DDerz")) return; // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        malzHaritasi["Banyo2DDerz"] = Mat("2D_Banyo2DDerz", new Color32(150, 164, 180, 255), false, 0.3f);
        malzHaritasi["Banyo2DBuzlu"] = Mat("2D_Banyo2DBuzlu", new Color32(200, 228, 238, 255), false, 0.6f);
        malzHaritasi["Oyun2DKapi"] = Mat("2D_Oyun2DKapi", new Color32(226, 70, 60, 255), false, 0.35f);
        malzHaritasi["Cati2DTahtaAcik"] = Mat("2D_Cati2DTahtaAcik", new Color32(166, 122, 82, 255), false, 0.1f);
        malzHaritasi["Cati2DTahtaKoyu"] = Mat("2D_Cati2DTahtaKoyu", new Color32(122, 86, 56, 255), false, 0.1f);
        malzHaritasi["Cati2DDemir"] = Mat("2D_Cati2DDemir", new Color32(48, 46, 46, 255), false, 0.45f);
        malzHaritasi["Cati2DPas"] = Mat("2D_Cati2DPas", new Color32(120, 66, 38, 255), false, 0.2f);
        malzHaritasi["Banyo2DMurekkep"] = Mat("2D_Banyo2DMurekkep", new Color32(22, 28, 84, 255), false, 0.85f);      // Islak, parlak mürekkep — wet glossy ink
        malzHaritasi["Banyo2DMurekkepAcik"] = Mat("2D_Banyo2DMurekkepAcik", new Color32(70, 86, 180, 255), false, 0.9f);
        malzHaritasi["Banyo2DDur"] = Mat("2D_Banyo2DDur", new Color32(204, 56, 50, 255), false, 0.4f);
        malzHaritasi["Oyun2DTepsi"] = Mat("2D_Oyun2DTepsi", new Color32(222, 170, 70, 255), false, 0.35f);
        malzHaritasi["Oyun2DSilgi"] = Mat("2D_Oyun2DSilgi", new Color32(242, 136, 156, 255), false, 0.2f);
        malzHaritasi["Oyun2DSilgiKilif"] = Mat("2D_Oyun2DSilgiKilif", new Color32(58, 108, 216, 255), false, 0.4f);
        malzHaritasi["Cati2DKiris"] = Mat("2D_Cati2DKiris", new Color32(96, 60, 36, 255), false, 0.1f);
        malzHaritasi["Cati2DKirisAcik"] = Mat("2D_Cati2DKirisAcik", new Color32(122, 82, 50, 255), false, 0.1f);
        // Oyun Odası tuğla kapakları sırayla bu dört renkte — playroom brick caps cycle through these four colours
        oyun2DKenarRenkleri = new[]
        {
            Mat("2D_Oyun2DKenar_Kirmizi", new Color32(222, 64, 56, 255), false, 0.45f),
            Mat("2D_Oyun2DKenar_Sari", new Color32(246, 196, 52, 255), false, 0.45f),
            Mat("2D_Oyun2DKenar_Mavi", new Color32(58, 118, 214, 255), false, 0.45f),
            Mat("2D_Oyun2DKenar_Yesil", new Color32(70, 178, 92, 255), false, 0.45f),
        };
        malzHaritasi["Oyun2DKenar"] = oyun2DKenarRenkleri[0];
        // Çocuk Odası kitap kapakları sırayla bu dört renkte (ilki modeldeki CocukKapak) — kids' room book covers cycle through these four colours
        cocuk2DKenarRenkleri = new[]
        {
            malzHaritasi["CocukKapak"],
            Mat("2D_Cocuk2DKapak_Mavi", new Color32(70, 120, 200, 255), false, 0.35f),
            Mat("2D_Cocuk2DKapak_Yesil", new Color32(84, 164, 112, 255), false, 0.35f),
            Mat("2D_Cocuk2DKapak_Mor", new Color32(150, 104, 200, 255), false, 0.35f),
        };
    }

    /// <summary>Üç dünyadaki koyu 2D blokları dünyaya özel dokuya ve Blender kapaklarına çevirir (Dunyalar() çağırır).
    /// Turns the dark 2D blocks of the three worlds into world-specific textures with Blender caps (called by Dunyalar()).</summary>
    static void Dunya2DGiydir()
    {
        Dunya2DMalzemeleri();
        foreach (var b in Object.FindObjectsByType<Bolum>())
        {
            string onEk = Dunya2DOnEki(b.Baslangic2D.position.x);
            bool xGore = b.No == Ayar.SonSayfa;   // Son Sayfa'da her istasyon kendi dünyasının görünüşünü alır — on the Last Page each station gets its own world's look
            if (onEk == null && !xGore) continue;
            var bloklar = new List<Renderer>();
            foreach (var r in b.GetComponentsInChildren<Renderer>(true))
                if (r.gameObject.layer == d2 && r.sharedMaterial == mKagitZemin && r.GetComponent<BoxCollider2D>() != null)
                    bloklar.Add(r);
            // Sabit katı bloklar: başka bir bloğun içinde kalan kapak parçası konmaz — static solid blocks: no cap piece inside another block
            var katilar = new List<Rect>();
            var katiSahip = new List<Transform>();
            foreach (var c in b.GetComponentsInChildren<BoxCollider2D>(true))
            {
                if (c.isTrigger || c.gameObject.layer != d2 || c.GetComponent<Rigidbody2D>() != null) continue;
                Vector3 p = c.transform.position, sc = c.transform.lossyScale;
                katilar.Add(new Rect(p.x - sc.x / 2f, p.y - sc.y / 2f, sc.x, sc.y));
                katiSahip.Add(c.transform);
            }
            int renkSira = 0;
            foreach (var r in bloklar)
            {
                var tr = r.transform;
                Vector3 s = tr.lossyScale;
                string oe = xGore ? Dunya2DOnEki(tr.position.x) : onEk;
                if (oe == null) continue;
                r.sharedMaterial = Govde2D(oe, s.x, s.y);
                var serit = tr.Find("UstSerit"); // Eski yeşil şerit — the old green strip
                if (serit != null) Object.DestroyImmediate(serit.gameObject);
                if (tr.name.StartsWith("Tavan")) continue; // Tavanın üstü yürünmez, kapak yok — ceilings get no cap
                if (oe == "Bahce2D" && tr.name.StartsWith("Zemin_Tas")) continue;
                if (tr.name.EndsWith("_Taban")) continue; // Su birikintisinin dibi: kapak suyun içinde kalırdı — a puddle's floor: the cap would sit inside the water // Bahçe basamak taşı: kendi modeli var — garden stepping stone has its own model
                // Havuz tabanı suyun altında; gemiler ona oturur, kapak gemilere girer — the pool floor is under water; boats rest on it and a cap would cut into them
                if (tr.name == "Havuz_Taban" || tr.name == "Zemin_Havuz")
                {
                    // Gemilerin altı tabanın 15 cm içine iner; ön yüzler çakışmasın diye taban 2 cm geride — boat hulls dip 15 cm into the floor; push the floor face 2 cm back so the faces don't fight
                    var ls = tr.localScale; tr.localScale = new Vector3(ls.x, ls.y, ls.z * 0.98f);
                    continue;
                }
                var digerleri = new List<Rect>();
                for (int i = 0; i < katilar.Count; i++) if (katiSahip[i] != tr) digerleri.Add(katilar[i]);
                Kenar2D(oe, tr, s, ref renkSira, digerleri);
            }
            Dunya2DMekanik(b, onEk, xGore);
        }
    }

    /// <summary>Mekanik eşyaların kutu görüntüsünü Blender modeliyle değiştirir; çarpıştırıcı, betik ve ölçek aynı kalır.
    /// Swaps the box look of mechanic props for Blender models; colliders, scripts and scale stay the same.</summary>
    static void Dunya2DMekanik(Bolum b, string onEkVarsayilan, bool xGore = false)
    {
        var liste = new List<Transform>(b.GetComponentsInChildren<Transform>(true));
        foreach (var tr in liste)
        {
            if (tr == null) continue;
            string onEk = xGore ? Dunya2DOnEki(tr.position.x) : onEkVarsayilan;   // Son Sayfa: parçanın x'ine göre dünya — Last Page: world by the piece's x
            if (onEk == null) continue;
            var r = tr.GetComponent<Renderer>();
            Vector3 s = tr.lossyScale;
            string ad = tr.name;
            if (ad == "Salter" && tr.GetComponent<Salter2D>() != null) { Salter2DGorunumu(tr, onEk); continue; }
            if (onEk == "Banyo2D")
            {
                if (ad.StartsWith("Gemi_") && r != null && r.sharedMaterial == mGemi)
                {
                    foreach (var c in new[] { "Serit", "Direk", "Bayrak" }) { var k = tr.Find(c); if (k != null) Object.DestroyImmediate(k.gameObject); }
                    // Orijin güverte üstünde; gövde 0,4 m + direk ve kâğıt bayrak — origin on the deck; 0.4 m hull + mast and paper flag
                    Giydir(tr, "Banyo2D_Gemi", new Vector3(0f, 0.5f, 0f), new Vector3(s.x * 2.975f / 3f, 1.88f * s.y / 0.4f, 1.816f));
                }
                else if (ad.StartsWith("MurekkepDuvar_")) Giydir(tr, "Banyo2D_Murekkep", Vector3.zero, new Vector3(s.x * 1.3f, s.y * 4.95f / 5f, 1.81f));
                else if (ad == "Engel" && r != null && r.sharedMaterial == mEngel) Giydir(tr, "Banyo2D_Engel", Vector3.zero, new Vector3(s.x, s.y, 0.22f));
                else if (ad == "Mercek")
                {
                    for (int i = tr.childCount - 1; i >= 0; i--) if (tr.GetChild(i).name == "Halka") Object.DestroyImmediate(tr.GetChild(i).gameObject);
                    var h = Model("Banyo2D_MercekHalka", tr, new Vector3(0f, 0f, -0.02f), new Vector3(2.14f, 0f, 0f), d2);
                    if (h != null) Golgesiz(h);
                }
            }
            else if (onEk == "Oyun2D")
            {
                if (r != null && r.sharedMaterial == mTeraziPlatform)
                {
                    var k = tr.Find("Halka"); if (k != null) Object.DestroyImmediate(k.gameObject);
                    Giydir(tr, "Oyun2D_TeraziPlatform", new Vector3(0f, 0.5f, 0f), new Vector3(s.x * 4.02f / 4f, 0.815f * s.y / 0.5f, 1.835f));
                }
                else if (ad == "Silgi" && r != null && r.sharedMaterial.name == "2D_SilgiTehlike") Giydir(tr, "Oyun2D_Silgi", Vector3.zero, new Vector3(s.x, s.y * 1.24f / 1.2f, 1.298f));
                else if (ad == "Makara_Kiris") Giydir(tr, "Oyun2D_Kiris", Vector3.zero, new Vector3(s.x, s.y * 0.44f / 0.4f, 0.65f));
            }
            else if (onEk == "Bahce2D")
            {
                if (BahceDemir2D(tr, r, s)) continue; // Mıknatıs bölümü: demir platform ve raylar — magnet level: iron platforms and rails
                // Kırmızı engel → demir kuşaklı tahta çit kapağı — the red barrier becomes a wooden barrier with iron bands
                if (ad == "Engel" && r != null && r.sharedMaterial == mEngel) Giydir(tr, "Bahce2D_Engel", Vector3.zero, new Vector3(s.x * 1.271f, s.y * 6.058f / 6f, 0.492f));
                // Karanlık sayfa: basamak taşları yosunlu taş, silgiler dikenli kirpi — dark page: stepping stones become mossy stones, erasers become spiky hedgehogs
                else if (ad.StartsWith("Zemin_Tas") && r != null) Giydir(tr, "Bahce2D_Tas", Vector3.zero, new Vector3(s.x * 2.188f / 2.2f, s.y * 0.49f / 0.5f, 1.413f));
                else if (ad == "Silgi" && r != null && r.sharedMaterial != null && r.sharedMaterial.name == "2D_SilgiTehlike")
                    Giydir(tr, "Bahce2D_Kirpi", Vector3.zero, new Vector3(s.x * 1.342f / 1.2f, s.y * 1.087f / 1.2f, 0.86f));
            }
            else if (onEk == "Mutfak2D")
            {
                if (Mutfak2DMekanik(tr, r, s)) continue; // Buhar ızgarası ve buz — steam vent and ice
            }
            else if (onEk == "Masa2D")
            {
                if (Masa2DMekanik(tr, r, s)) continue; // Silgi kulesi engel, kalem kutusu gizli platform — eraser tower barrier, pencil case hidden platform
            }
            else if (onEk == "Cocuk2D")
            {
                if (Cocuk2DMekanik(tr, r, s)) continue; // Zaman bölümü: çalar saatler ve çark platformları — time level: alarm clocks and clockwork platforms
            }
            else if (onEk == "Cati2D" && r != null && r.sharedMaterial == mCatiKiris2D)
            {
                if (ad == "Kiris") Giydir(tr, "Cati2D_Kiris", Vector3.zero, new Vector3(s.x * 14.98f / 15f, s.y * 0.84f / 0.8f, 1.055f));
                else if (ad == "Askı") Giydir(tr, "Cati2D_Aski", Vector3.zero, new Vector3(s.x * 0.26f / 0.25f, s.y * 1.43f / 1.4f, 0.215f));
            }
        }
    }

    /// <summary>Modeli ekler, kutunun kendi görüntüsünü kapatır (çarpıştırıcı kalır) — Adds the model and hides the box's own look (collider stays)</summary>
    static GameObject Giydir(Transform hedef, string model, Vector3 yerel, Vector3 dunyaBoyut)
    {
        var m = Model(model, hedef, yerel, dunyaBoyut, d2, false);
        if (m == null) return null;
        // Kutunun görüntüsü silinir (kapatılmaz): karanlık sayfa gibi betikler kapalı görüntüyü yeniden açamasın
        // The box's own renderer is removed (not just disabled), so scripts like the dark page can't switch it back on
        var r = hedef.GetComponent<Renderer>();
        if (r != null) Object.DestroyImmediate(r);
        Golgesiz(m);
        return m;
    }

    static void Golgesiz(GameObject m)
    {
        foreach (var rd in m.GetComponentsInChildren<Renderer>(true)) rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    /// <summary>Şalter: dünyaya özel taban ve sarı düğme; düğme Salter2D'nin indirdiği "Dugme"nin çocuğu.
    /// Switch: world-specific base and yellow button; the button is a child of "Dugme", which Salter2D presses down.</summary>
    static void Salter2DGorunumu(Transform kok, string onEk)
    {
        var taban = kok.Find("Taban");
        var dugme = kok.Find("Dugme");
        if (taban == null || dugme == null) return;
        float tabanBoy = onEk == "Banyo2D" ? 0.17f : onEk == "Oyun2D" ? 0.19f : onEk == "Bahce2D" ? 0.165f : onEk == "Cocuk2D" ? 0.17f : onEk == "Mutfak2D" ? 0.154f : onEk == "Masa2D" ? 0.155f : 0.175f;
        Vector3 dugmeBoy = onEk == "Banyo2D" ? new Vector3(1.3f, 0.2f, 1.1f) : onEk == "Oyun2D" ? new Vector3(1.3f, 0.3f, 1.1f)
            : onEk == "Bahce2D" ? new Vector3(1.3f, 0.201f, 1.1f) : onEk == "Cocuk2D" ? new Vector3(1.3f, 0.205f, 1.1f) : onEk == "Mutfak2D" ? new Vector3(1.3f, 0.22f, 1.1f) : onEk == "Masa2D" ? new Vector3(1.3f, 0.185f, 1.1f) : new Vector3(1.36f, 0.195f, 1.16f);
        var t = Model(onEk + "_SalterTaban", kok, Vector3.zero, new Vector3(0f, tabanBoy, 0f), d2);
        if (t == null) return;
        Golgesiz(t);
        taban.GetComponent<Renderer>().enabled = false;
        var d = Model(onEk + "_SalterDugme", dugme, Vector3.zero, dugmeBoy, d2, false);
        if (d == null) return;
        Golgesiz(d);
        dugme.GetComponent<Renderer>().enabled = false;
    }

    /// <summary>Blok üstüne 2 m'lik Blender kapak modüllerini dizer; genişliğe göre hafifçe esner.
    /// Lines the block top with 2 m Blender cap modules, stretched slightly to fit the width.</summary>
    static void Kenar2D(string onEk, Transform blok, Vector3 s, ref int renkSira, List<Rect> digerleri)
    {
        float ustY = blok.position.y + s.y / 2f;
        // Blender ölçüleri (OLCU): genişlik, derinlik, yükseklik — Blender sizes
        float modGen = onEk == "Oyun2D" ? 1.98f : 2f;
        float boy = onEk == "Banyo2D" ? 0.225f : onEk == "Oyun2D" ? 0.21f : onEk == "Bahce2D" ? 0.332f : onEk == "Cocuk2D" ? 0.22f : onEk == "Mutfak2D" ? 0.71f : onEk == "Masa2D" ? 0.127f : 0.242f;
        const float derin = 2.04f; // Gövde 2 m: kapak önden sadece 2 cm taşar (eski şerit gibi) — body is 2 m: the cap sticks out only 2 cm (like the old strip)
        // Kapak bloktan 1'er cm taşar ve 1,2 cm yüksekte durur: bloğun üst ve yan yüzleriyle aynı düzlemde kalıp titreşmez
        // The cap overhangs 1 cm each side and sits 1.2 cm higher, so it never shares a plane with the block's top or side faces (no z-fighting)
        const float tasma = 0.01f, yukari = 0.012f;
        float toplam = s.x + 2f * tasma;
        int n = Mathf.Max(1, Mathf.RoundToInt(toplam / 2f));
        float wm = toplam / n;
        for (int i = 0; i < n; i++)
        {
            float xw = -toplam / 2f + (i + 0.5f) * wm; // Blok merkezinden dünya uzaklığı — world offset from the block centre
            // Bu parça başka bir bloğun içinde kalıyorsa konmaz — skip the piece if it would sit inside another block
            bool gomulu = false;
            foreach (var d in digerleri)
                if (d.Contains(new Vector2(blok.position.x + xw - wm * 0.45f, ustY - 0.1f)) || d.Contains(new Vector2(blok.position.x + xw + wm * 0.45f, ustY - 0.1f))) { gomulu = true; break; }
            if (gomulu) continue;
            // Modelin orijini üst yüzeyin ortası — model origin is the top-face centre
            var m = Model(onEk + "_Kenar", blok, new Vector3(xw / s.x, 0.5f + yukari / s.y, 0f), new Vector3(wm * modGen / 2f, boy, derin), d2, false);
            if (m == null) { UstSerit(blok, s.y); return; } // Model yoksa eski şerit — fall back to the old strip
            m.name = "Kenar_" + (i + 1);
            var dizi = onEk == "Oyun2D" ? oyun2DKenarRenkleri : onEk == "Cocuk2D" ? cocuk2DKenarRenkleri : onEk == "Mutfak2D" ? mutfak2DKenarRenkleri : null;   // Sırayla renk değiştiren kapaklar — caps that cycle colours
            if (dizi != null)
            {
                var renk = dizi[renkSira++ % dizi.Length];
                foreach (var rd in m.GetComponentsInChildren<Renderer>(true))
                {
                    var ms = rd.sharedMaterials;
                    for (int k = 0; k < ms.Length; k++) if (ms[k] == dizi[0]) ms[k] = renk;
                    rd.sharedMaterials = ms;
                }
            }
            foreach (var rd in m.GetComponentsInChildren<Renderer>(true))
                rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    /// <summary>Dünya kapısı (çerçeve ya da kanat); yoksa eski kapı modeli — World door (frame or leaf); falls back to the old door model</summary>
    static GameObject Kapi2DParcasi(Transform t, float x, float y, bool cerceve)
    {
        float z = cerceve ? 0.3f : 0.22f;
        string onEk = Dunya2DOnEki(x);
        if (onEk != null)
        {
            Dunya2DMalzemeleri();
            // Banyo çerçevesinin üstünde ördek levha, Oyun Odası'nınkinde çatı var: boy tüm modeli kapsar
            // The bathroom frame has a duck plaque and the playroom one a roof on top: the height covers the whole model
            float boy = !cerceve ? 2.4f : onEk == "Banyo2D" ? 3.02f : onEk == "Oyun2D" ? 3.39f : onEk == "Bahce2D" ? 3.315f : onEk == "Cocuk2D" ? 3.31f : onEk == "Mutfak2D" ? 3.29f : onEk == "Masa2D" ? 2.95f : 2.6f;
            var go = Model(onEk + (cerceve ? "_Cerceve" : "_Kanat"), t, new Vector3(x, y, z), new Vector3(0f, boy, 0f), d2);
            if (go != null) return go;
        }
        return Model(cerceve ? "Kapi_Cerceve" : "Kapi_Panel", t, new Vector3(x, y, z), new Vector3(0f, cerceve ? 2.6f : 2.4f, 0f), d2);
    }

    /// <summary>Blok gövdesi: 256 px = 2 m tekrar eden dünya dokusu, boyuta göre ölçekli malzeme.
    /// Block body: a world texture repeating every 2 m (256 px), material scaled to the block size.</summary>
    static Material Govde2D(string onEk, float w, float h)
    {
        string dosya = onEk + "_Govde";
        string yol = MatKlasor + "/" + dosya + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                    tex.SetPixel(x, y, onEk == "Banyo2D" ? BanyoGovdePiksel(x, y) : onEk == "Oyun2D" ? OyunGovdePiksel(x, y)
                        : onEk == "Bahce2D" ? BahceGovdePiksel(x, y) : onEk == "Cocuk2D" ? CocukGovdePiksel(x, y) : onEk == "Mutfak2D" ? MutfakGovdePiksel(x, y) : onEk == "Masa2D" ? MasaGovdePiksel(x, y) : CatiGovdePiksel(x, y));
            System.IO.File.WriteAllBytes(yol, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(yol);
            var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
            imp.wrapMode = TextureWrapMode.Repeat;
            imp.mipmapEnabled = true;
            imp.SaveAndReimport();
        }
        var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
        var tekrar = new Vector2(w / 2f, h / 2f);
        var m = Mat("2D_" + dosya + "_" + Mathf.RoundToInt(w * 10) + "x" + Mathf.RoundToInt(h * 10), Color.white, false, onEk == "Banyo2D" ? 0.45f : 0.12f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", tekrar); }
        m.mainTexture = doku;
        m.mainTextureScale = tekrar;
        EditorUtility.SetDirty(m);
        return m;
    }

    // Banyo: koyu petrol mavisi 50 cm fayanslar, açık derz, üst-sol parlama — dark teal 50 cm tiles, light grout, top-left sheen
    static Color BanyoGovdePiksel(int x, int y)
    {
        int u = x % 64, v = y % 64;
        if (u < 3 || v < 3) return new Color32(196, 212, 224, 255);
        Color f = ((x / 64) + (y / 64)) % 2 == 0 ? new Color32(46, 98, 130, 255) : new Color32(56, 112, 146, 255);
        if (u < 9 || v > 56) f = Color.Lerp(f, Color.white, 0.18f);   // Parlak kenar — glossy edge
        else if (u > 58 || v < 8) f *= 0.82f;                          // Gölgeli kenar — shaded edge
        f.a = 1f;
        return f;
    }

    // Oyun Odası: 1 m'lik renkli oyuncak bloklar, kabartmalı kenar, ortada daire — 1 m toy blocks, bevelled edges, a circle in the middle
    static Color OyunGovdePiksel(int x, int y)
    {
        int bx = x / 128, by = y / 128, u = x % 128, v = y % 128;
        if (u < 2 || v < 2) return new Color32(70, 58, 52, 255);       // Blok arası — gap between blocks
        Color[] renk = { new Color32(196, 92, 84, 255), new Color32(214, 176, 82, 255), new Color32(92, 132, 190, 255), new Color32(98, 160, 108, 255) };
        Color c = renk[(bx + by * 3) % 4];
        if (u < 12 || v > 116) c = Color.Lerp(c, Color.white, 0.28f);
        else if (u > 116 || v < 12) c *= 0.74f;
        else
        {
            float d = Vector2.Distance(new Vector2(u, v), new Vector2(64f, 64f));
            if (d < 28f) c = Color.Lerp(c, Color.white, d > 23f ? 0.45f : 0.22f);
        }
        c.a = 1f;
        return c;
    }

    // Bahçe: koyu toprak, katmanlar, çakıl taşları, ince kökler — dark soil with layers, pebbles and thin roots
    static Color BahceGovdePiksel(int x, int y)
    {
        Color koyu = new Color32(70, 46, 30, 255), acik = new Color32(110, 74, 46, 255);
        float n = Mathf.PerlinNoise(x * 0.05f, y * 0.12f) * 0.6f + Mathf.PerlinNoise(x * 0.3f + 9f, y * 0.3f + 4f) * 0.4f;
        Color c = Color.Lerp(koyu, acik, n);
        if ((y + (int)(Mathf.Sin(x * 0.05f) * 6f)) % 64 < 3) c *= 0.8f;                                   // Toprak katmanı — soil layer
        for (int i = 0; i < 9; i++)                                                                       // Çakıl taşları — pebbles
        {
            float px = (i * 97 + 23) % 256, py = (i * 61 + 140) % 256, r = 6f + (i % 3) * 3f;
            float dx = Mathf.Min(Mathf.Abs(x - px), 256 - Mathf.Abs(x - px)), dy = Mathf.Min(Mathf.Abs(y - py), 256 - Mathf.Abs(y - py));
            float d = (dx * dx) / (r * r * 1.6f) + (dy * dy) / (r * r);
            if (d < 1f) return Color.Lerp(new Color32(176, 170, 160, 255), new Color32(120, 116, 110, 255), d * 0.8f + (dy < 0f ? 0.2f : 0f));
        }
        float kok = Mathf.Abs(Mathf.Sin(x * 0.07f + Mathf.Sin(y * 0.11f) * 2.2f) - (y % 128) / 128f);    // İnce kökler — thin roots
        if (kok < 0.012f && y > 150) c = Color.Lerp(c, new Color32(150, 112, 70, 255), 0.7f);
        c.a = 1f;
        return c;
    }

    // Çatı Katı: 1 m'lik eski tahta sandıklar, açık çerçeve, çapraz payanda, köşe çivileri — 1 m old crates, light frame, diagonal brace, corner nails
    static Color CatiGovdePiksel(int x, int y)
    {
        int u = x % 128, v = y % 128, plank = v / 32;
        Color koyu = new Color32(64, 45, 32, 255), cerc = new Color32(124, 92, 62, 255);
        bool kose = (u < 14 || u > 113) && (v < 14 || v > 113);
        if (kose && Mathf.Abs(u % 115 - 7) < 3 && Mathf.Abs(v % 115 - 7) < 3) return new Color32(30, 28, 28, 255); // Çivi — nail
        if (u < 14 || u > 113 || v < 14 || v > 113) return Color.Lerp(cerc, koyu, (u + v) % 7 == 0 ? 0.25f : 0f);
        if (Mathf.Abs(u - v) < 8) return Color.Lerp(cerc, Color.white, 0.06f);          // Çapraz payanda — diagonal brace
        if (v % 32 < 2) return koyu * 0.7f;                                                // Tahta arası — gap between planks
        float damar = 0.5f + 0.5f * Mathf.Sin(u * 0.09f + plank * 2.1f + Mathf.Sin(v * 0.4f));
        Color c = Color.Lerp(koyu, cerc, 0.12f + 0.12f * damar + (plank % 2) * 0.06f);
        c.a = 1f;
        return c;
    }
}
