// Oyun Odası odalarının yeniden tasarımı: tavanlı, duvar kâğıtlı, pencereli, lambalı gerçek bir çocuk odası kabuğu ve bölüme özel eşyalar.
// İlk olarak 29. bölüm (Balon): doğum günü partisi. Diğer oyun odası bölümleri teker teker bu kabuğa geçecek.
// Playroom room redesign: a real kids' room shell (ceiling, wallpaper, windows, lamps) plus level-specific props.
// First level 29 (Balloon): a birthday party. The other playroom levels will move to this shell one by one.

using KafaNereye;
using UnityEngine;

public static partial class RevizeSahneKurucu
{
    const float OyunTavanY = 5f;   // Oda yüksekliği — room height

    static void OyunOdaMateryalleri()
    {
        TeraziMateryalleri();   // Oyuncak renkleri (OyuncakKirmizi …) burada — toy colours live here
        if (malzHaritasi.ContainsKey("OyunGokyuzu")) return;   // Sözlük her kurulumda yenilenir — the dictionary is rebuilt each build
        malzHaritasi["OyunGokyuzu"] = Mat("3D_OyunGokyuzu", new Color32(150, 206, 250, 255), true);
        malzHaritasi["OyunBulut"] = Mat("3D_OyunBulut", new Color32(255, 255, 255, 255), true);
        malzHaritasi["OyunPerde"] = Mat("3D_OyunPerde", new Color32(240, 136, 156, 255), false, 0.1f);
        malzHaritasi["OyunPerdeAcik"] = Mat("3D_OyunPerdeAcik", new Color32(255, 214, 222, 255), false, 0.1f);
        malzHaritasi["OyunPasta"] = Mat("3D_OyunPasta", new Color32(250, 236, 210, 255), false, 0.4f);
        malzHaritasi["OyunCilek"] = Mat("3D_OyunCilek", new Color32(236, 98, 134, 255), false, 0.5f);
        malzHaritasi["OyunMum"] = Mat("3D_OyunMum", new Color32(255, 206, 70, 255), true);
        malzHaritasi["OyunKurdele"] = Mat("3D_OyunKurdele", new Color32(250, 214, 60, 255), false, 0.8f);
        malzHaritasi["OyunMor"] = Mat("3D_OyunMor", new Color32(154, 98, 230, 255), false, 0.45f);
        malzHaritasi["OyunTuruncu"] = Mat("3D_OyunTuruncu", new Color32(250, 140, 52, 255), false, 0.45f);
        malzHaritasi["OyunKaraTahta"] = Mat("3D_OyunKaraTahta", new Color32(42, 70, 58, 255), false, 0.05f);
        malzHaritasi["OyunTebesir"] = Mat("3D_OyunTebesir", new Color32(240, 240, 232, 255), true);
        malzHaritasi["OyunKopuk"] = Mat("3D_OyunKopuk", new Color32(250, 230, 76, 255), false, 0.05f);
        malzHaritasi["OyunTeneke"] = Mat("3D_OyunTeneke", new Color32(200, 204, 214, 255), false, 0.8f);
    }

    /// <summary>Oyun odası kabuğu: duvarlar 5 m'ye çıkar (duvar kâğıdı), tavan, süpürgelik, iki pencere, iki bulut lamba, parke ve gökkuşağı halı.
    /// Playroom shell: walls up to 5 m (wallpaper), ceiling, skirting, two windows, two cloud lamps, parquet and a rainbow rug.</summary>
    static void OyunOdasiKabuk(Transform t, float cx)
    {
        OyunOdaMateryalleri();
        // Duvarlar tavana kadar; duvar kâğıdı ve parke — Walls up to the ceiling; wallpaper and parquet
        foreach (var r in t.GetComponentsInChildren<Renderer>(true))
        {
            if (r.gameObject.layer != d3) continue;
            if (r.name == "Zemin3D") r.sharedMaterial = OdaDokusu("OyunParke", new Color32(222, 176, 122, 255), new Color32(184, 136, 88, 255), 11f, 5f, false);
            else if (r.name.StartsWith("Duvar_"))
            {
                var tr = r.transform;
                Vector3 p = tr.position; p.y = OyunTavanY / 2f; tr.position = p;
                Vector3 s = tr.localScale; s.y = OyunTavanY; tr.localScale = s;
                r.sharedMaterial = OdaDokusu("OyunDuvarKagidi", new Color32(255, 236, 196, 255), new Color32(255, 214, 160, 255), Mathf.Max(s.x, s.z) / 2f, OyunTavanY / 2f, true);
            }
        }
        // Tavan (adı "Tavan": kameralar içinden geçmesin) — Ceiling (named "Tavan": the cameras won't pass through it)
        var tavan = Kutu3D(t, "Tavan3D", new Vector3(cx, OyunTavanY + 0.15f, 50f), new Vector3(46f, 0.3f, 22f), Mat("3D_OyunTavan", new Color32(250, 248, 240, 255), false, 0.1f));
        tavan.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided;
        // Süpürgelik — Skirting
        var supurge = Mat("3D_OyunSupurgelik", new Color32(255, 255, 250, 255), false, 0.3f);
        foreach (var (merkez, boyut) in new[] {
            (new Vector3(cx, 0.12f, 59.95f), new Vector3(44f, 0.24f, 0.1f)), (new Vector3(cx, 0.12f, 40.05f), new Vector3(44f, 0.24f, 0.1f)),
            (new Vector3(cx - 21.95f, 0.12f, 50f), new Vector3(0.1f, 0.24f, 20f)), (new Vector3(cx + 21.95f, 0.12f, 50f), new Vector3(0.1f, 0.24f, 20f)) })
        {
            var sp = Kutu3D(t, "Supurgelik", merkez, boyut, supurge);
            Object.DestroyImmediate(sp.GetComponent<Collider>());
        }
        // Pencereler: arka duvarda ve uç duvarda; dışarıda gökyüzü ve bulut (Blender) — Windows on the back and end walls; sky and clouds outside
        void Pencere(Vector3 konum, float yaw)
        {
            var k = new GameObject("Pencere").transform;
            k.SetParent(t, false); k.position = konum; k.rotation = Quaternion.Euler(0f, yaw, 0f); k.gameObject.layer = d3;
            if (Model("Oyun_Pencere", k, Vector3.zero, new Vector3(0f, 2.38f, 0f), d3) == null)
                Primitif(PrimitiveType.Cube, k, "Cam", new Vector3(0f, 0.8f, 0f), new Vector3(1.8f, 1.6f, 0.05f), malzHaritasi["OyunGokyuzu"], d3);
        }
        Pencere(new Vector3(cx + 6f, 1.3f, 60f), 180f);
        Pencere(new Vector3(cx + 22f, 1.3f, 50f), -90f);
        // Bulut lambalar ve sıcak ışık (tavan güneşi keser) — Cloud lamps and warm light (the ceiling blocks the sun)
        for (int i = 0; i < 2; i++)
        {
            var a = new GameObject("Lamba").transform;
            a.SetParent(t, false); a.position = new Vector3(cx - 9f + 18f * i, OyunTavanY, 50f); a.gameObject.layer = d3;
            Model("Oyun_Lamba", a, Vector3.zero, new Vector3(0f, 1.4f, 0f), d3);
            var lg = new GameObject("Isik").AddComponent<Light>();
            lg.transform.SetParent(a, false); lg.transform.localPosition = new Vector3(0f, -1.5f, 0f);
            lg.type = LightType.Point; lg.color = new Color32(255, 236, 205, 255);
            lg.range = 22f; lg.intensity = 4f; lg.shadows = LightShadows.None;
        }
        Oyuncak(t, "Oyun_Hali", new Vector3(cx - 11f, 0f, 50f), 0.03f, 0f);
    }

    // 29. bölüm (Balon) teması: doğum günü partisi — balon şişirmenin bir sebebi olsun
    // Level 29 (Balloon) theme: a birthday party — so there's a reason to blow up a balloon
    static void DogumGunuSusleri(Transform t, float cx)
    {
        OyunOdaMateryalleri();
        // Bayrak dizileri arka ve ön duvar boyunca, tavanın hemen altında — Bunting along the back and front walls, just under the ceiling
        foreach (float z in new[] { 59.6f, 40.4f })
            for (int i = 0; i < 4; i++)
            {
                var b = new GameObject("Bayraklar").transform;
                b.SetParent(t, false); b.position = new Vector3(cx - 21f + i * 10.5f, OyunTavanY - 0.15f, z); b.rotation = Quaternion.Euler(0f, 180f, 0f); b.gameObject.layer = d3;
                Model("Oyun_Bayraklar", b, Vector3.zero, new Vector3(0f, 1.009f, 0f), d3);
            }
        // Pankart arka duvarda, yazısı üstünde — Banner on the back wall with its text
        var pk = new GameObject("Pankart").transform;
        pk.SetParent(t, false); pk.position = new Vector3(cx - 12f, 4.3f, 59.92f); pk.rotation = Quaternion.Euler(0f, 180f, 0f); pk.gameObject.layer = d3;
        Model("Oyun_Pankart", pk, Vector3.zero, new Vector3(0f, 0.897f, 0f), d3);
        Tabela(t, "İYİ Kİ DOĞDUN!", new Vector3(cx - 12f, 3.98f, 59.86f), Quaternion.identity, 0.07f, new Color32(60, 40, 90, 255), d3);
        // Pasta masası, hediyeler ve balon demeti (çarpışmalı) — Cake table, gifts and a bunch of balloons (with collision)
        Oyuncak(t, "Oyun_PastaMasasi", new Vector3(cx + 10f, 0f, 43.6f), 1.398f, 0f);
        Oyuncak(t, "Oyun_Hediye2", new Vector3(cx + 7.4f, 0f, 42.2f), 0.86f, 20f);
        Oyuncak(t, "Oyun_Hediye", new Vector3(cx + 12.8f, 0f, 42.4f), 0.7f, -15f);
        Oyuncak(t, "Oyun_Hediye3", new Vector3(cx + 13.4f, 0.7f, 42.4f), 0.5f, 30f);
        Oyuncak(t, "Oyun_BalonDemeti", new Vector3(cx + 15.5f, 0f, 44.5f), 2.86f, 0f);
        Oyuncak(t, "Oyun_BalonDemeti", new Vector3(cx - 19.5f, 0f, 41.5f), 2.6f, 40f);
    }

    // 28. bölüm (Domino) teması: oyun köşesi — dev dominolar kutusundan çıkmış, kara tahtada rekor yazıyor
    // Level 28 (Domino) theme: a games corner — the giant dominoes came out of their box, the chalkboard shows the record
    static void DominoSusleri(Transform t, float cx)
    {
        OyunOdaMateryalleri();
        void Duvara(string model, Vector3 konum, float yaw, float boy)
        {
            var k = new GameObject(model).transform;
            k.SetParent(t, false); k.position = konum; k.rotation = Quaternion.Euler(0f, yaw, 0f); k.gameObject.layer = d3;
            Carpisma(Model(model, k, Vector3.zero, new Vector3(0f, boy, 0f), d3));
        }
        // Dev domino kutusu dizinin başında, kapağı duvara yaslı; üstünde kara tahta — Giant domino box at the start of the row, lid against the wall; chalkboard above
        Duvara("Oyun_DominoKutusu", new Vector3(cx - 14f, 0f, 58.4f), 180f, 1.834f);
        Duvara("Oyun_KaraTahta", new Vector3(cx - 14f, 2.4f, 60f), 180f, 1.29f);
        Tabela(t, "REKOR: 8 TAŞ", new Vector3(cx - 14f, 3.38f, 59.9f), Quaternion.identity, 0.05f, new Color32(240, 240, 232, 255), d3);
        // Ön duvarda kutulu oyunlar rafı; köşede dama masası ve iki puf — Boxed-games shelf on the front wall; draughts table and two beanbags in the corner
        Duvara("Oyun_OyunRafi", new Vector3(cx - 6f, 0f, 40.27f), 0f, 2.0f);
        Oyuncak(t, "Oyun_OyunMasasi", new Vector3(cx + 4f, 0f, 44f), 0.55f, 10f);
        Oyuncak(t, "Oyun_Puf", new Vector3(cx + 2.4f, 0.03f, 43.4f), 0.599f, 0f);
        Oyuncak(t, "Oyun_Puf2", new Vector3(cx + 5.6f, 0.03f, 44.7f), 0.599f, 40f);
    }

    // 27. bölüm (Sapan) teması: nişan köşesi — sapan arka duvardaki hedefe bakar, ıskalanan köpük toplar yerde
    // Level 27 (Slingshot) theme: a target corner — the slingshot faces the target on the back wall, missed foam balls on the floor
    static void SapanSusleri(Transform t, float cx)
    {
        OyunOdaMateryalleri();
        var hd = new GameObject("Oyun_Hedef").transform;   // Sapanın tam arkasında, duvarda — right behind the slingshot, on the wall
        hd.SetParent(t, false); hd.position = new Vector3(cx, 2.5f, 60f); hd.rotation = Quaternion.Euler(0f, 180f, 0f); hd.gameObject.layer = d3;
        Model("Oyun_Hedef", hd, Vector3.zero, new Vector3(0f, 2.34f, 0f), d3);
        Oyuncak(t, "Oyun_Minder", new Vector3(cx, 0f, 53.4f), 0.08f, 0f);          // BEDEN'in gerdiği yer: köpük minder — where BEDEN pulls: a foam mat
        Oyuncak(t, "Oyun_TopSepeti", new Vector3(cx - 3.4f, 0f, 57.6f), 0.645f, 0f);
        Oyuncak(t, "Oyun_TenekeKule", new Vector3(cx + 13f, 0f, 58.2f), 1.401f, 15f);
        foreach (var (x, z) in new[] { (cx + 4f, 59.3f), (cx - 2f, 58.9f), (cx + 9f, 52f), (cx - 8f, 55f) })
            Oyuncak(t, "Oyun_KopukTop", new Vector3(x, 0f, z), 0.258f, 0f);
    }

    /// <summary>Yinelenen tahta/duvar kâğıdı dokusu: dikey=çizgili duvar kâğıdı (yıldızlı), yatay=parke — Tiled texture: vertical = striped wallpaper with stars, horizontal = parquet</summary>
    static Material OdaDokusu(string ad, Color32 acik, Color32 koyu, float tx, float ty, bool duvarKagidi)
    {
        string yol = MatKlasor + "/" + ad + ".png";
        if (!System.IO.File.Exists(yol))
        {
            const int n = 256;
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
            Color a = acik, k = koyu, yildiz = new Color32(255, 255, 255, 255);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    Color c;
                    if (duvarKagidi)
                    {
                        c = (x / 32) % 2 == 0 ? a : k;                                  // Dikey şeritler — vertical stripes
                        int sx = (x % 64) - 48, sy = (y % 64) - ((x / 64) % 2 == 0 ? 20 : 52);
                        float r = Mathf.Sqrt(sx * sx + sy * sy), aci = Mathf.Atan2(sy, sx);
                        if (r < 5f + 2.5f * Mathf.Cos(5f * aci)) c = yildiz;           // Küçük yıldızlar — small stars
                    }
                    else
                    {
                        int tahta = y / 32;
                        bool derz = y % 32 < 2 || ((x + tahta * 83) % 128 < 2);
                        float damar = 0.5f + 0.5f * Mathf.Sin(x * 0.06f + tahta * 2.1f);
                        c = derz ? k * 0.85f : Color.Lerp(k, a, 0.6f + 0.25f * damar + (tahta % 3 - 1) * 0.06f);
                    }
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
        var m = Mat("3D_" + ad + "_" + Mathf.RoundToInt(tx * 10) + "x" + Mathf.RoundToInt(ty * 10), Color.white, false, 0.2f);
        if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", doku); m.SetTextureScale("_BaseMap", new Vector2(tx, ty)); }
        m.mainTexture = doku;
        m.mainTextureScale = new Vector2(tx, ty);
        UnityEditor.EditorUtility.SetDirty(m);
        return m;
    }
}
