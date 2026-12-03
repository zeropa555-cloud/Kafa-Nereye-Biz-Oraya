// ============================================================================
// Kafa Nereye Biz Oraya · RevizeSahneKurucu.AtolyeYeni.cs
// Mekanik: Atölyenin yeni parçaları (#48): balon, sapan, ters yer çekimi, müzik kutusu ve slayt
//          makinesi; her birinin kapalı bir kopyası kurulur.
// Neden:   Her bölümü ayrı dosyada kodla kurmak; level tasarımını tekrarlanabilir ve takımda
//          çakışmasız tutmak için.
// ============================================================================

// Atölyenin yeni parçaları (#48): balon, sapan, ters yer çekimi, müzik kutusu ve slayt makinesi. Her birinin kapalı bir kopyası kurulur;
// oyunda Atolye.cs onları koddaki yere taşır ve kodda yoksa kapatır. Modeller bölümlerdeki Blender modellerinin aynısı.
// The workshop's new parts (#48): balloon, slingshot, reverse gravity, music box and slide projector. A disabled copy of each is built;
// in play Atolye.cs moves them to their coded spots and disables them when unused. The models are the same Blender models as in the levels.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    static void AtolyeYeniParcalar(Bolum b, Atolye at)
    {
        TeraziMateryalleri();
        SlaytMateryalleri();
        var t = b.transform;
        const float uzak = -50f;   // Kapalıyken sahnede bir yerde dursun; yerini oyun belirler — parked while disabled; play sets the real spot

        // Odadaki parçalar için ortak kök: önü kameraya dönük iç model — A shared room root: inner model turned to face the camera
        Transform OdaKok(string ad, float k, out Transform ic)
        {
            var kok = new GameObject(ad).transform;
            kok.SetParent(t, false); kok.gameObject.layer = d3; kok.position = new Vector3(uzak, 0f, uzak);
            ic = new GameObject("Model").transform;
            ic.SetParent(kok, false); ic.localRotation = Quaternion.Euler(0f, 180f, 0f); ic.localScale = Vector3.one * k; ic.gameObject.layer = d3;
            return kok;
        }
        Transform Bos(Transform ebeveyn, string ad, Vector3 p) { var o = new GameObject(ad).transform; o.SetParent(ebeveyn, false); o.localPosition = p; o.gameObject.layer = ebeveyn.gameObject.layer; return o; }
        Rigidbody2D Platform2D(string ad, float gen, float kal)
        {
            var go = new GameObject(ad);
            go.layer = d2; go.transform.SetParent(t, false); go.transform.position = new Vector3(uzak, uzak, 0f);
            var c = go.AddComponent<BoxCollider2D>(); c.offset = new Vector2(0f, -kal / 2f); c.size = new Vector2(gen, kal);
            var rb = go.AddComponent<Rigidbody2D>(); rb.bodyType = RigidbodyType2D.Kinematic; rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            go.AddComponent<GolgePlatform>();
            return rb;
        }

        // ---- Balon — Balloon
        var bl = b.gameObject.AddComponent<BalonAlani>();
        bl.enabled = false;
        var sepet = Platform2D("AtolyeBalonSepeti", 3f, 0.3f);
        if (Model("Balon_Sepet", sepet.transform, Vector3.zero, new Vector3(0f, 4.124f, 0f), d2) is GameObject sm) { sm.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); Golgesiz(sm); }
        else Primitif(PrimitiveType.Cube, sepet.transform, "Sepet", new Vector3(0f, -0.55f, 0f), new Vector3(2.8f, 1.1f, 0.9f), malzHaritasi["SepetHasir"], d2);
        var sayfaBalon = Bos(sepet.transform, "Balon", new Vector3(0f, 3f, 0f));
        if (Model("Balon", sayfaBalon, Vector3.zero, new Vector3(0f, 2.48f, 0f), d2) is GameObject sb) Golgesiz(sb);
        const float kb = 1.3f;
        var pompa = OdaKok("AtolyeBalonPompa", kb, out Transform pic);
        if (Model("Balon_Pompa", pic, Vector3.zero, new Vector3(0f, 1.247f * kb, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, pic, "Pompa", new Vector3(0f, 0.6f, 0f), new Vector3(0.26f, 0.6f, 0.26f), malzHaritasi["PompaGovde"], d3);
        var pkol = Bos(pic, "Kol", new Vector3(0f, 0.65f, 0f));
        Model("Balon_PompaKol", pkol, Vector3.zero, new Vector3(0f, 0.985f * kb, 0f), d3);
        var pc = pompa.gameObject.AddComponent<BoxCollider>(); pc.center = new Vector3(0f, 0.9f * kb, 0f); pc.size = new Vector3(1.0f * kb, 1.8f * kb, 0.8f * kb);
        pompa.gameObject.AddComponent<BalonAleti>().Alan = bl;
        var odaBalon = Bos(pompa, "OdaBalonu", new Vector3(2.05f * kb, 0.3f * kb, -0.2f * kb));
        Model("Balon", odaBalon, Vector3.zero, new Vector3(0f, 2.48f * kb, 0f), d3);
        bl.Bolum = b; bl.Sepet = sepet; bl.SayfaBalonu = sayfaBalon; bl.OdaBalonu = odaBalon; bl.PompaKol = pkol; bl.Merkez = pompa;
        bl.Yukseklik = 7f; bl.IgneYuksekligi = 999f; bl.Vurus = 0.06f; bl.VurusAraligi = 0.4f; bl.Kacak = 0.03f;
        at.Balon = bl; at.BalonPompa = pompa; at.BalonSepet = sepet.transform;

        // ---- Sapan — Slingshot
        var sp = b.gameObject.AddComponent<SapanAlani>();
        sp.enabled = false;
        sp.Bolum = b; sp.Rampalar = new SapanAlani.Rampa[0];
        sp.MinHiz = 9f; sp.MaxHiz = 23f; sp.Aci = 50f; sp.GermeSuresi = 2f;
        const float ks = 1.4f;
        var sapan = OdaKok("AtolyeDevSapan", ks, out Transform sic);
        if (Model("Sapan_Govde", sic, Vector3.zero, new Vector3(0f, 2.09f * ks, 0f), d3) == null)
            Primitif(PrimitiveType.Cylinder, sic, "Sap", new Vector3(0f, 1f, 0f), new Vector3(0.2f, 1f, 0.2f), malzHaritasi["SapanAhsap"], d3);
        var ucSol = Bos(sic, "UcSol", new Vector3(0.55f, 2.0f, 0f));
        var ucSag = Bos(sic, "UcSag", new Vector3(-0.55f, 2.0f, 0f));
        var keseDinlenme = new Vector3(0f, 1.97f, 0.05f);
        var kese = Bos(sic, "Kese", keseDinlenme);
        if (Model("Sapan_Kese", kese, Vector3.zero, new Vector3(0f, 0.374f * ks, 0f), d3) == null)
            Primitif(PrimitiveType.Sphere, kese, "Kese", Vector3.zero, new Vector3(0.6f, 0.35f, 0.25f), malzHaritasi["SapanDeri"], d3);
        var mLastik = Mat("3D_SapanLastik", new Color32(150, 40, 30, 255), false, 0.3f);
        var lSol = Primitif(PrimitiveType.Cylinder, sapan, "Lastik_Sol", Vector3.zero, new Vector3(0.07f, 0.5f, 0.07f), mLastik, d3).transform;
        var lSag = Primitif(PrimitiveType.Cylinder, sapan, "Lastik_Sag", Vector3.zero, new Vector3(0.07f, 0.5f, 0.07f), mLastik, d3).transform;
        var sbc = sapan.gameObject.AddComponent<BoxCollider>(); sbc.center = new Vector3(0f, 1.5f * ks, 0f); sbc.size = new Vector3(1.6f * ks, 3f * ks, 1.4f * ks);
        sapan.gameObject.AddComponent<SapanAleti>().Alan = sp;
        sp.Kese = kese; sp.UcSol = ucSol; sp.UcSag = ucSag; sp.LastikSol = lSol; sp.LastikSag = lSag;
        sp.Merkez = sapan; sp.KeseDinlenme = keseDinlenme; sp.CekmeMesafesi = 0.55f;
        var sayfaSapan = new Transform[AtolyeVeri.EnCokSapan];
        for (int i = 0; i < sayfaSapan.Length; i++)
        {
            var s = new GameObject("AtolyeSayfaSapan_" + (i + 1)).transform;
            s.SetParent(t, false); s.gameObject.layer = d2; s.position = new Vector3(uzak, uzak, 0.7f);
            if (Model("Sapan_Govde", s, Vector3.zero, new Vector3(0f, 2.4f, 0f), d2) is GameObject m) { m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); Golgesiz(m); }
            sayfaSapan[i] = s;
        }
        at.Sapan = sp; at.SapanOda = sapan; at.SapanSayfa = sayfaSapan;

        // ---- Ters yer çekimi — Reverse gravity
        var ta = b.gameObject.AddComponent<TersAlani>();
        ta.enabled = false;
        const float kt = 1.3f;
        var sov = OdaKok("AtolyeSovale", kt, out Transform tic);
        if (Model("TersDefter_Sovale", tic, Vector3.zero, new Vector3(0f, 2.932f * kt, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, tic, "Ayak", new Vector3(0f, 1.4f, 0f), new Vector3(0.1f, 2.8f, 0.1f), malzHaritasi["TeraziAhsap"], d3);
        var defter = Bos(tic, "Defter", new Vector3(0f, 1.9f, 0.18f));
        if (Model("TersDefter_Defter", defter, Vector3.zero, new Vector3(0f, 1.23f * kt, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, defter, "Defter", Vector3.zero, new Vector3(1.7f, 1.15f, 0.05f), malzHaritasi["DefterKapak"], d3);
        var tbc = sov.gameObject.AddComponent<BoxCollider>(); tbc.center = new Vector3(0f, 1.5f * kt, 0f); tbc.size = new Vector3(1.9f * kt, 3f * kt, 1.2f * kt);
        sov.gameObject.AddComponent<TersAleti>().Alan = ta;
        ta.Bolum = b; ta.Defter = defter; ta.Merkez = sov; ta.Oklar = new Transform[0];
        at.Ters = ta; at.TersSovale = sov;

        // ---- Müzik kutusu — Music box
        var mz = b.gameObject.AddComponent<MuzikKutusuAlani>();
        mz.enabled = false;
        var notalar = new Rigidbody2D[AtolyeVeri.EnCokNota];
        for (int i = 0; i < notalar.Length; i++)
        {
            var rb = Platform2D("AtolyeNota_" + (i + 1), 3f, 0.4f);
            if (Model("MuzikNota_Platform", rb.transform, Vector3.zero, new Vector3(0f, 2.77f, 0f), d2) is GameObject m) { m.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); Golgesiz(m); }
            else Primitif(PrimitiveType.Cube, rb.transform, "Kiris", new Vector3(0f, -0.2f, 0f), new Vector3(3f, 0.4f, 0.5f), malzHaritasi["NotaSiyah"], d2);
            notalar[i] = rb;
        }
        const float km = 1.3f;
        var kutu = OdaKok("AtolyeMuzikKutusu", km, out Transform mic);
        if (Model("MuzikKutusu_Govde", mic, Vector3.zero, new Vector3(0f, 2.27f * km, 0f), d3) == null)
            Primitif(PrimitiveType.Cube, mic, "Govde", new Vector3(0f, 0.45f, 0f), new Vector3(2.2f, 0.9f, 1.4f), malzHaritasi["MuzikAhsap"], d3);
        var sil = Bos(mic, "Silindir", new Vector3(0f, 0.75f, 0f));
        Model("MuzikKutusu_Silindir", sil, Vector3.zero, new Vector3(0f, 0.4f * km, 0f), d3);
        var mkol = Bos(mic, "Kol", new Vector3(-1.16f, 0.75f, 0f));
        Model("MuzikKutusu_Kol", mkol, Vector3.zero, new Vector3(0f, 0.49f * km, 0f), d3);
        var mbc = kutu.gameObject.AddComponent<BoxCollider>(); mbc.center = new Vector3(0f, 0.5f * km, 0f); mbc.size = new Vector3(2.4f * km, 1.0f * km, 1.6f * km);
        kutu.gameObject.AddComponent<MuzikKutusuAleti>().Alan = mz;
        mz.Bolum = b; mz.Notalar = new MuzikKutusuAlani.Nota[0]; mz.Tur = 4f; mz.Menzil = 3.5f;
        mz.Silindir = sil; mz.Kol = mkol; mz.Merkez = kutu;
        at.Muzik = mz; at.MuzikOda = kutu; at.NotaHavuz = notalar;

        // ---- Slayt makinesi — Slide projector
        var sa = b.gameObject.AddComponent<SlaytAlani>();
        sa.enabled = false;
        string[] platModel = { "Cati2D_SlaytKutuk", "Cati2D_SlaytSal", "Cati2D_SlaytCati" };
        float[] platBoy = { 0.65f, 0.485f, 1.9f };
        var havuz = new GameObject[AtolyeVeri.EnCokSlayt];
        for (int i = 0; i < havuz.Length; i++)
        {
            var p = new GameObject("AtolyeSlaytPlatform_" + (i + 1));
            p.layer = d2; p.transform.SetParent(t, false); p.transform.position = new Vector3(uzak, uzak, 0f);
            var c = p.AddComponent<BoxCollider2D>(); c.size = new Vector2(3f, 0.3f); c.offset = new Vector2(0f, -0.15f);
            for (int k = 0; k < 3; k++)
            {
                var mk = Bos(p.transform, "Model_" + k, Vector3.zero);
                var m = Model(platModel[k], mk, Vector3.zero, new Vector3(0f, platBoy[k], 0f), d2);
                if (m != null) Golgesiz(m);
                else Primitif(PrimitiveType.Cube, mk, "Blok", new Vector3(0f, -0.15f, 0f), new Vector3(3f, 0.3f, 1f), malzHaritasi["CatiAhsapAcik"], d2);
                mk.gameObject.SetActive(k == 0);
            }
            havuz[i] = p;
        }
        const float K = 1.5f, sehpaBoy = 1.0f;
        var proj = new GameObject("AtolyeSlaytMakinesi").transform;
        proj.SetParent(t, false); proj.gameObject.layer = d3; proj.position = new Vector3(uzak, 0f, uzak);
        Model("Cati_SlaytSehpa", Bos(proj, "Sehpa", Vector3.zero), Vector3.zero, new Vector3(0f, sehpaBoy, 0f), d3);
        var govde = Bos(proj, "Govde", new Vector3(0f, sehpaBoy, 0f));
        Model("Cati_SlaytMakinesi", govde, Vector3.zero, new Vector3(0f, 0.431f * K, 0f), d3);
        var tepsi = Bos(govde, "Tepsi", new Vector3(0f, 0.34f * K, -0.05f * K));
        Model("Cati_SlaytTepsi", tepsi, Vector3.zero, new Vector3(0f, 0.2f * K, 0f), d3);
        var skol = Bos(govde, "Kol", new Vector3(-0.47f * K, 0.2f * K, 0.05f * K));
        Model("Cati_SlaytKol", skol, Vector3.zero, new Vector3(0f, 0.215f * K, 0f), d3);
        var pbc = proj.gameObject.AddComponent<BoxCollider>(); pbc.center = new Vector3(0f, (sehpaBoy + 0.65f * K) / 2f, 0f); pbc.size = new Vector3(1.2f * K, sehpaBoy + 0.65f * K, 1.25f * K);
        proj.gameObject.AddComponent<SlaytAleti>().Alan = sa;
        sa.Bolum = b; sa.Platformlar = new GameObject[0]; sa.PlatformSlayt = new int[0];
        sa.Manzaralar = new GameObject[0]; sa.Resimler = new GameObject[0];
        sa.Hayalet = SaydamMat("2D_SlaytHayalet", new Color32(120, 110, 100, 255), 0.22f);
        sa.Tepsi = tepsi; sa.Kol = skol; sa.Lutuf = 1.2f; sa.Bekleme = 0.5f;
        at.Slayt = sa; at.SlaytOda = proj; at.SlaytHavuz = havuz;

        // Hepsi kapalı başlar; Atolye.cs koddakileri açar — all start disabled; Atolye.cs turns on the coded ones
        foreach (var go in new GameObject[] { sepet.gameObject, pompa.gameObject, sapan.gameObject, sov.gameObject, kutu.gameObject, proj.gameObject })
            go.SetActive(false);
        foreach (var s in sayfaSapan) s.gameObject.SetActive(false);
        foreach (var n in notalar) n.gameObject.SetActive(false);
        foreach (var h in havuz) h.SetActive(false);
    }
}
