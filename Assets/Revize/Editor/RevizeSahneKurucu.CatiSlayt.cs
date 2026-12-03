// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.CatiSlayt.cs
// Mekanik: Çatı Katı 5. bölümü (#45 Slayt Makinesi): odada eski bir slayt makinesi perdeye manzara
//          yansıtır; KAFA'nın sayfası o manzaraya döner.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Çatı Katı 5. bölümü (#45 Slayt Makinesi): odada eski bir slayt makinesi perdeye manzara yansıtır; KAFA'nın sayfası o manzaraya döner
// ve yalnızca o manzaranın platformları katıdır. BEDEN makineye tıklayıp slaydı ilerletir; KAFA "şimdi!" der.
// Attic level 5 (#45 Slide Projector): an old slide projector in the room throws a landscape on the screen; KAFA's page turns into that landscape
// and only that landscape's platforms are solid. BEDEN clicks the projector to advance the slide; KAFA calls "now!".

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    /// <summary>Slayt makinesinin malzemeleri (atölye de kullanır) — The slide projector's materials (the workshop uses them too)</summary>
    static void SlaytMateryalleri()
    {
        CatiMateryalleri();
        BahceMateryalleri();            // Yaprak, kiremit, koyu tahta — leaf, roof tile, dark wood
        BahceMiknatisMateryalleri();    // Deniz suyu — sea water
        OyunOdaMateryalleri();          // Oyuncak renkleri, mor, turuncu — toy colours, purple, orange
        if (!malzHaritasi.ContainsKey("CatiBej"))
        {
            malzHaritasi["CatiBej"] = Mat("3D_CatiBej", new Color32(228, 214, 180, 255), false, 0.55f);          // Projektörün emaye gövdesi — the projector's enamel body
            malzHaritasi["CatiKanvas"] = Mat("3D_CatiKanvas", new Color32(246, 243, 232, 255), false, 0.05f);   // Perde — screen canvas
            malzHaritasi["CatiLens"] = Mat("3D_CatiLens", new Color32(255, 236, 170, 255), true);                // Yanan objektif — the lit lens
            malzHaritasi["CatiSlaytCerceve"] = Mat("3D_CatiSlaytCerceve", new Color32(42, 32, 26, 255), false, 0.2f);
            malzHaritasi["CatiSlaytGok1"] = Mat("2D_CatiSlaytGok1", new Color32(160, 214, 242, 255), true);      // Orman göğü — forest sky
            malzHaritasi["CatiSlaytGok2"] = Mat("2D_CatiSlaytGok2", new Color32(118, 184, 242, 255), true);      // Deniz göğü — sea sky
            malzHaritasi["CatiSlaytGok3"] = Mat("2D_CatiSlaytGok3", new Color32(250, 160, 110, 255), true);      // Şehir gün batımı — city sunset
            malzHaritasi["CatiHuzme"] = SaydamMat("3D_CatiHuzme", new Color32(255, 240, 190, 255), 0.13f);      // Işık hüzmesi — light beam
        }
    }

    // 38. bölüm: Slayt Makinesi (No 37, x 6876..6926) — Level 38: Slide Projector
    static void BolumSlayt()
    {
        SlaytMateryalleri();
        var hayalet = SaydamMat("2D_SlaytHayalet", new Color32(120, 110, 100, 255), 0.22f);

        var b = YeniBolum(37, "Slayt Makinesi",
            "Çatı katındaki eski slayt makinesi perdeye bir manzara yansıtır; KAFA'nın sayfası da o manzaraya döner. Her manzaranın kendi platformları var: yalnızca perdedeki slaydın platformları katıdır, ötekiler soluk birer hayalettir. BEDEN makineye sol tıklayıp slaydı ilerletsin: orman, deniz, şehir, yeniden orman. Geçişten sonra eski platformlar kısa süre yanıp söner ama tutar: KAFA \"şimdi!\" desin ve hemen yeni platforma zıplasın.",
            new Vector3(6879f, 1.2f, 0f), true, new Vector3(6913f, 1.1f, 46f));
        var t = b.transform;
        b.GolgeZMin = -100f; b.GolgeZMax = -99f;
        b.BaslangicYaw = -90f;   // BEDEN makineye ve perdeye bakarak başlar — BEDEN starts facing the projector and the screen

        // ---- 2D: başlangıç | beş slayt platformu (orman, deniz, şehir, orman, deniz) | yüksek çıkış
        // 2D: start | five slide platforms (forest, sea, city, forest, sea) | high exit
        Kutu2D(t, "Zemin_Bas", 6880f, -0.5f, 8f, 1f, mKagitZemin);       // 6876 .. 6884, üstü 0 — top 0
        Kutu2D(t, "Zemin_Son", 6922f, 1.6f, 8f, 4f, mKagitZemin);        // 6918 .. 6926, üstü 3,6 — top 3.6
        Cikis(b, 6923.5f, 3.6f, out GameObject _);
        KalemYasakAlan(t, 6884f, 6918f, -12f, 24f);
        Tabela(t, "BEDEN makineyi ilerletince\nslayt değişir", new Vector3(6880f, 3.4f, -0.4f), Quaternion.identity, 0.042f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Yalnızca perdedeki slaydın\nplatformları tutar", new Vector3(6900f, 6.6f, -0.4f), Quaternion.identity, 0.042f, new Color32(42, 44, 51, 255), d2);
        Tabela(t, "Eskisi bir an yanıp söner:\nhemen zıpla!", new Vector3(6913.5f, 6.0f, -0.4f), Quaternion.identity, 0.04f, new Color32(181, 70, 52, 255), d2);

        // Slayt manzaraları sayfanın arkasında (yalnızca o anki görünür) — slide landscapes behind the page (only the current one shows)
        string[] manzaraModel = { "Cati2D_SlaytOrman", "Cati2D_SlaytDeniz", "Cati2D_SlaytSehir" };
        var manzaralar = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            var m = new GameObject("Manzara_" + SlaytAlani.Adlar[i]);
            m.layer = d2; m.transform.SetParent(t, false); m.transform.position = new Vector3(6900f, -3f, 6f);
            var mm = Model(manzaraModel[i], m.transform, Vector3.zero, new Vector3(0f, 13f, 0f), d2);
            if (mm != null) Golgesiz(mm);
            m.SetActive(i == 0);
            manzaralar[i] = m;
        }
        // Düşen KAFA başa döner — a falling KAFA goes back to the start
        var dus = new GameObject("Slayt_Tehlike");
        dus.layer = d2; dus.transform.SetParent(t, false); dus.transform.position = new Vector3(6901f, -3f, 0f);
        var dc = dus.AddComponent<BoxCollider2D>(); dc.isTrigger = true; dc.size = new Vector2(34f, 0.6f);
        dus.AddComponent<Tehlike2D>();

        // Platformlar: (x, üst, slayt) — platforms: (x, top, slide)
        (float x, float y, int s)[] pl = { (6887.5f, 0.6f, 0), (6894f, 1.4f, 1), (6900.5f, 2.2f, 2), (6907f, 3.0f, 0), (6913.5f, 3.6f, 1) };
        string[] platModel = { "Cati2D_SlaytKutuk", "Cati2D_SlaytSal", "Cati2D_SlaytCati" };
        float[] platBoy = { 0.65f, 0.485f, 1.9f };
        var platlar = new GameObject[pl.Length];
        var platSlayt = new int[pl.Length];
        for (int i = 0; i < pl.Length; i++)
        {
            var p = new GameObject("SlaytPlatform_" + (i + 1) + "_" + SlaytAlani.Adlar[pl[i].s]);
            p.layer = d2; p.transform.SetParent(t, false); p.transform.position = new Vector3(pl[i].x, pl[i].y, 0f);
            var c = p.AddComponent<BoxCollider2D>(); c.size = new Vector2(3f, 0.3f); c.offset = new Vector2(0f, -0.15f);
            var pm = Model(platModel[pl[i].s], p.transform, Vector3.zero, new Vector3(0f, platBoy[pl[i].s], 0f), d2);
            if (pm != null) Golgesiz(pm);
            else Primitif(PrimitiveType.Cube, p.transform, "Blok", new Vector3(0f, -0.15f, 0f), new Vector3(3f, 0.3f, 1f), malzHaritasi["CatiAhsapAcik"], d2);
            platlar[i] = p; platSlayt[i] = pl[i].s;
        }

        // ---- 3D: çatı katı; ortada sandığın üstünde slayt makinesi, sol alın duvarında perde
        // 3D: attic; the slide projector on a crate in the middle, the screen on the left gable wall
        Oda3D(t, new Vector3(6900f, 0f, 50f), new Vector2(44f, 20f));
        CatiOdaSusleri(t, 6878f);
        const float K = 1.5f, sehpaBoy = 1.0f;
        Oyuncak(t, "Cati_SlaytSehpa", new Vector3(6903f, 0f, 50f), sehpaBoy, -90f);
        var pr = new GameObject("SlaytMakinesi").transform;
        pr.SetParent(t, false); pr.gameObject.layer = d3; pr.position = new Vector3(6903f, sehpaBoy, 50f); pr.rotation = Quaternion.Euler(0f, -90f, 0f);
        Model("Cati_SlaytMakinesi", pr, Vector3.zero, new Vector3(0f, 0.431f * K, 0f), d3);
        // Yerel eksenler: +z makinenin önü (objektif), +x izleyenin solu — local axes: +z is the front (lens), +x the viewer's left
        var tepsi = new GameObject("Tepsi").transform;
        tepsi.SetParent(pr, false); tepsi.gameObject.layer = d3; tepsi.localPosition = new Vector3(0f, 0.34f * K, -0.05f * K);
        Model("Cati_SlaytTepsi", tepsi, Vector3.zero, new Vector3(0f, 0.2f * K, 0f), d3);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(pr, false); kol.gameObject.layer = d3; kol.localPosition = new Vector3(-0.47f * K, 0.2f * K, 0.05f * K);
        Model("Cati_SlaytKol", kol, Vector3.zero, new Vector3(0f, 0.215f * K, 0f), d3);
        var prc = pr.gameObject.AddComponent<BoxCollider>(); prc.center = new Vector3(0f, 0.3f * K, 0f); prc.size = new Vector3(1.1f * K, 0.65f * K, 1.25f * K);
        var sa = b.gameObject.AddComponent<SlaytAlani>();
        pr.gameObject.AddComponent<SlaytAleti>().Alan = sa;

        // Perde ve üstündeki görüntüler (2D manzaraların küçük kopyası) — the screen and its pictures (small copies of the 2D landscapes)
        const float perdeX = 6878.35f, perdeTaban = 0.6f;
        var perde = DuvarKok(t, "Perde", new Vector3(perdeX, perdeTaban, 50f), 90f);
        Model("Cati_Perde", perde, Vector3.zero, new Vector3(0f, 4.22f, 0f), d3);
        Vector3 resimMerkez = new Vector3(perdeX + 0.08f, perdeTaban + 1.72f, 50f);
        var resimler = new GameObject[3];
        for (int i = 0; i < 3; i++)
        {
            var r = DuvarKok(t, "PerdeResmi_" + SlaytAlani.Adlar[i], resimMerkez - Vector3.up * 1.15f, -90f);
            var rm = Model(manzaraModel[i], r, Vector3.zero, new Vector3(0f, 2.3f, 0f), d3);
            if (rm != null) Golgesiz(rm);
            r.gameObject.SetActive(i == 0);
            resimler[i] = r.gameObject;
        }
        // Objektiften perdeye saydam ışık hüzmesi ve spot ışık — a translucent beam and a spot light from the lens to the screen
        Vector3 lens = pr.TransformPoint(new Vector3(0f, 0.17f * K, 0.57f * K));
        Vector3 yon = resimMerkez - lens;
        var hz = new GameObject("IsikHuzmesi").transform;
        hz.SetParent(t, false); hz.gameObject.layer = d3; hz.position = lens;
        var hm = Model("Cati_IsikHuzmesi", hz, Vector3.zero, new Vector3(6.15f, 2.3f, yon.magnitude - 0.05f), d3, false);
        if (hm != null) Golgesiz(hm);
        hz.rotation = Quaternion.LookRotation(yon.normalized, Vector3.up);   // Ölçekten sonra döndür: dünya sınırları eğilmesin — rotate after scaling so world bounds aren't skewed
        var sp = new GameObject("ProjektorIsigi").AddComponent<Light>();
        sp.transform.SetParent(hz, false); sp.type = LightType.Spot; sp.color = new Color32(255, 240, 200, 255);
        sp.spotAngle = 16f; sp.range = 32f; sp.intensity = 6f; sp.shadows = LightShadows.None;

        Tabela(t, "SLAYT MAKİNESİ\nsol tık: sonraki slayt", new Vector3(6903f, 2.35f, 50f), Quaternion.Euler(0f, -90f, 0f), 0.032f, new Color32(42, 44, 51, 255), d3);
        Tabela(t, "orman → deniz → şehir → orman", new Vector3(perdeX + 0.1f, perdeTaban + 4.0f, 50f), Quaternion.Euler(0f, -90f, 0f), 0.032f, new Color32(42, 44, 51, 255), d3);

        sa.Bolum = b; sa.Platformlar = platlar; sa.PlatformSlayt = platSlayt; sa.Manzaralar = manzaralar; sa.Hayalet = hayalet;
        sa.Resimler = resimler; sa.Tepsi = tepsi; sa.Kol = kol; sa.Lutuf = 1.2f; sa.Bekleme = 0.5f;

        Cikis3D(b, new Vector3(6919.5f, 0f, 54f));
    }
}
