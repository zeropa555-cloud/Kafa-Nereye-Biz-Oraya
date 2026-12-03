// ============================================================================
// Kafa Nereye Biz Oraya · Gorunum.cs
// Mekanik: Oyuncunun seçtiği gövde, kulaklık, aksesuar ve kalem rengini, hangi rolü oynuyorsa o
//          karaktere uygular.
// Neden:   Seçilen kostümün her iki rolde de görünmesi için.
// ============================================================================

// Oyuncunun seçtiği gövde, kulaklık, aksesuar ve kalem rengini, hangi rolü oynuyorsa o karaktere uygular.
// Applies the player's chosen body, headphone, accessory and pen colors to whichever character they are playing.

using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Kod: gövde | kulaklık &lt;&lt; 4 | aksesuar &lt;&lt; 8 | kalem &lt;&lt; 12, 0 = orijinal; görünüm rolle değil oyuncuyla gider — Packed look code; follows the player</summary>
    public class Gorunum : MonoBehaviour
    {
        public static readonly string[] GovdeAdlari = { "Mavi", "Kırmızı", "Yeşil", "Mor", "Sarı", "Pembe", "Turkuaz", "Gece", "Gümüş", "Altın" };
        public static readonly Color32[] GovdeRenkleri =
        {
            new Color32(77, 148, 255, 255), new Color32(235, 77, 75, 255), new Color32(72, 190, 110, 255), new Color32(150, 100, 230, 255),
            new Color32(245, 195, 60, 255), new Color32(245, 120, 180, 255), new Color32(40, 190, 200, 255), new Color32(70, 72, 84, 255),
            new Color32(186, 194, 206, 255), new Color32(214, 160, 40, 255), // dükkân: Gümüş, Altın — shop: Silver, Gold
        };
        public static readonly Color32[] KulaklikRenkleri =
        {
            new Color32(56, 230, 199, 255), new Color32(235, 77, 75, 255), new Color32(255, 213, 74, 255),
            new Color32(150, 100, 230, 255), new Color32(245, 245, 240, 255), new Color32(36, 38, 48, 255),
        };
        public static readonly string[] AksesuarAdlari = { "Yok", "Kep", "Şapka", "Gözlük", "Taç", "Çiçek", "Kask", "Kedi", "Hale" }; // son dördü dükkânda — last four are shop items
        /// <summary>KAFA'nın sayfaya çizdiği çizginin rengi (0 = kurşun kalem) — KAFA's pen line color (0 = pencil)</summary>
        public static readonly Color32[] KalemRenkleri =
        {
            new Color32(52, 56, 70, 255), new Color32(40, 90, 220, 255), new Color32(220, 50, 50, 255),
            new Color32(40, 160, 80, 255), new Color32(130, 70, 200, 255), new Color32(240, 130, 40, 255),
            new Color32(255, 60, 200, 255), new Color32(205, 150, 30, 255), // dükkân: Neon, Altın — shop: Neon, Gold
            new Color32(255, 84, 24, 255), // zor mod ödülü: Alev — hard mode reward: Flame
        };

        public static int Govde(int kod) => Mathf.Clamp(kod & 0xF, 0, GovdeRenkleri.Length - 1);
        public static int Kulaklik(int kod) => Mathf.Clamp((kod >> 4) & 0xF, 0, KulaklikRenkleri.Length - 1);
        public static int Aksesuar(int kod) => Mathf.Clamp((kod >> 8) & 0xF, 0, AksesuarAdlari.Length - 1);
        public static int Kalem(int kod) => Mathf.Clamp((kod >> 12) & 0xF, 0, KalemRenkleri.Length - 1);
        public static int Kod(int govde, int kulaklik, int aksesuar, int kalem) => govde | (kulaklik << 4) | (aksesuar << 8) | (kalem << 12);

        /// <summary>Şu an KAFA'yı oynayanın kalem rengi (menüde kendi seçimin) — Pen color of the current KAFA player</summary>
        public static Color KafaKalemRengi()
        {
            var nm = NetworkManager.Singleton;
            var od = OyunDurumu.I;
            bool bagli = nm != null && nm.IsListening && od != null && od.IsSpawned;
            int kod = bagli ? od.RolGorunumu(Rol.Kafa) : Ayarlar.Gorunum;
            return KalemRenkleri[Kalem(Mathf.Max(0, kod))];
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Olustur() => new GameObject("Gorunum").AddComponent<Gorunum>();

        GameObject kafaModel, bedenModel;
        int kafaKod = int.MinValue, bedenKod = int.MinValue, gonderilen = int.MinValue;
        string gonderilenAd;
        static readonly Dictionary<Color32, Material> malzemeler = new Dictionary<Color32, Material>();
        static MaterialPropertyBlock blok;

        void Update()
        {
            var gk = GovdeKontrol.I;
            if (gk == null) return;
            if (kafaModel == null && gk.Gorsel2D != null) kafaModel = ModelBul(gk.Gorsel2D.transform);
            if (bedenModel == null && gk.Gorsel3D != null) bedenModel = ModelBul(gk.Gorsel3D.transform);

            var nm = NetworkManager.Singleton;
            var od = OyunDurumu.I;
            bool bagli = nm != null && nm.IsListening && od != null && od.IsSpawned;

            if (!bagli) gonderilen = int.MinValue;
            else if (gonderilen != Ayarlar.Gorunum)
            {
                gonderilen = Ayarlar.Gorunum;
                od.GorunumBildirRpc(gonderilen);
            }

            // Çevrimiçi adı da bildir (sıralamada ortağın adı görünsün) — Also send online name so the partner shows on leaderboards
            string ad = Arkadaslar.I != null ? Arkadaslar.I.Adim : "";
            if (!bagli) gonderilenAd = null;
            else if (!string.IsNullOrEmpty(ad) && ad != gonderilenAd && ad.Length < 60)
            {
                gonderilenAd = ad;
                od.AdBildirRpc(new Unity.Collections.FixedString64Bytes(ad));
            }

            int k = bagli ? od.RolGorunumu(Rol.Kafa) : Ayarlar.Gorunum;
            int b = bagli ? od.RolGorunumu(Rol.Beden) : Ayarlar.Gorunum;
            if (kafaModel != null && k != kafaKod) { kafaKod = k; Uygula(kafaModel, k); }
            if (bedenModel != null && b != bedenKod) { bedenKod = b; Uygula(bedenModel, b); }
        }

        static GameObject ModelBul(Transform kok)
        {
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
                if (t.name == "Karakter" || t.name == "MenuKarakter") return t.gameObject;
            return null;
        }

        public static void Uygula(GameObject model, int kod)
        {
            if (kod < 0) kod = 0;
            if (blok == null) blok = new MaterialPropertyBlock();
            int g = Govde(kod), ku = Kulaklik(kod);
            Color govde = GovdeRenkleri[g];
            Color koyu = new Color(govde.r * 0.55f, govde.g * 0.55f, govde.b * 0.6f, 1f);
            Color kulaklik = KulaklikRenkleri[ku];

            foreach (var r in model.GetComponentsInChildren<Renderer>(true))
            {
                if (r.transform.name == "Aksesuar" || (r.transform.parent != null && r.transform.parent.name == "Aksesuar")) continue;
                var ms = r.sharedMaterials;
                for (int i = 0; i < ms.Length; i++)
                {
                    if (ms[i] == null) continue;
                    string ad = ms[i].name;
                    Color? c = ad.StartsWith("Govde_BedenKoyu") ? koyu
                             : ad.StartsWith("Govde_Beden") ? govde
                             : ad.StartsWith("Govde_KulaklikRenk") ? kulaklik
                             : (Color?)null;
                    blok.Clear();
                    if (c.HasValue && (g != 0 || ku != 0)) blok.SetColor("_BaseColor", c.Value);
                    r.SetPropertyBlock(blok, i);
                }
            }
            AksesuarTak(model, Aksesuar(kod));
        }

        static Transform Bul(GameObject m, string ad)
        {
            foreach (var t in m.GetComponentsInChildren<Transform>(true)) if (t.name == ad) return t;
            return null;
        }

        static Vector3 Merkez(Transform t)
        {
            var r = t != null ? t.GetComponent<Renderer>() : null;
            return r != null ? r.bounds.center : t != null ? t.position : Vector3.zero;
        }

        internal static void AksesuarTak(GameObject model, int tur)
        {
            var kafa = Bul(model, "Kafa");
            if (kafa == null) return;
            var eski = kafa.Find("Aksesuar");
            if (eski != null) Destroy(eski.gameObject);
            if (tur == 0) return;

            var kr = kafa.GetComponent<Renderer>();
            Bounds bb = kr != null ? kr.bounds : new Bounds(kafa.position, Vector3.one * 0.5f);
            Vector3 c = bb.center;
            float r = Mathf.Max(0.05f, bb.extents.y);
            Vector3 up = Vector3.up;
            Transform gA = Bul(model, "GozSol"), gB = Bul(model, "GozSag");
            Vector3 gozOrta = gA != null && gB != null ? (Merkez(gA) + Merkez(gB)) * 0.5f : c + model.transform.forward * r;
            Vector3 ileri = gozOrta - c; ileri.y = 0f;
            ileri = ileri.sqrMagnitude > 1e-6f ? ileri.normalized : model.transform.forward;

            var kok = new GameObject("Aksesuar");
            kok.layer = model.layer;
            kok.transform.position = c;
            int katman = model.layer;

            switch (tur)
            {
                case 1: // Kep — Cap
                {
                    var renk = new Color32(224, 56, 61, 255);
                    Parca(kok, PrimitiveType.Sphere, c + up * (r * 0.55f), Quaternion.LookRotation(ileri), new Vector3(r * 1.9f, r * 1.0f, r * 1.9f), renk, katman);
                    Parca(kok, PrimitiveType.Cylinder, c + up * (r * 0.62f) + ileri * (r * 0.75f), Quaternion.LookRotation(ileri), new Vector3(r * 1.3f, r * 0.03f, r * 1.1f), renk, katman);
                    break;
                }
                case 2:
                {
                    var renk = new Color32(36, 38, 48, 255);
                    Parca(kok, PrimitiveType.Cylinder, c + up * (r * 0.92f), Quaternion.identity, new Vector3(r * 2.3f, r * 0.04f, r * 2.3f), renk, katman);
                    Parca(kok, PrimitiveType.Cylinder, c + up * (r * 1.5f), Quaternion.identity, new Vector3(r * 1.35f, r * 0.58f, r * 1.35f), renk, katman);
                    Parca(kok, PrimitiveType.Cylinder, c + up * (r * 1.04f), Quaternion.identity, new Vector3(r * 1.38f, r * 0.08f, r * 1.38f), new Color32(224, 56, 61, 255), katman);
                    break;
                }
                case 3:
                {
                    var renk = new Color32(20, 20, 26, 255);
                    var don = Quaternion.FromToRotation(Vector3.up, ileri);
                    Vector3 yan = Vector3.Cross(up, ileri).normalized;
                    Vector3 pA = gA != null ? Merkez(gA) : gozOrta - yan * r * 0.35f;
                    Vector3 pB = gB != null ? Merkez(gB) : gozOrta + yan * r * 0.35f;
                    float cap = Mathf.Max(r * 0.5f, Vector3.Distance(pA, pB) * 0.62f);
                    Parca(kok, PrimitiveType.Cylinder, pA + ileri * (r * 0.14f), don, new Vector3(cap, r * 0.03f, cap), renk, katman);
                    Parca(kok, PrimitiveType.Cylinder, pB + ileri * (r * 0.14f), don, new Vector3(cap, r * 0.03f, cap), renk, katman);
                    Parca(kok, PrimitiveType.Cube, (pA + pB) * 0.5f + ileri * (r * 0.15f) + up * (cap * 0.15f), Quaternion.LookRotation(ileri),
                        new Vector3(Vector3.Distance(pA, pB) * 0.45f, r * 0.05f, r * 0.05f), renk, katman);
                    break;
                }
                case 4:
                {
                    var renk = new Color32(255, 200, 60, 255);
                    Vector3 taban = c + up * (r * 0.95f);
                    Parca(kok, PrimitiveType.Cylinder, taban, Quaternion.identity, new Vector3(r * 1.25f, r * 0.14f, r * 1.25f), renk, katman);
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * Mathf.PI * 2f / 5f;
                        Vector3 yon = Quaternion.LookRotation(ileri) * new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                        Parca(kok, PrimitiveType.Cube, taban + yon * (r * 0.52f) + up * (r * 0.22f), Quaternion.LookRotation(yon) * Quaternion.Euler(0f, 0f, 45f),
                            new Vector3(r * 0.24f, r * 0.24f, r * 0.08f), renk, katman);
                    }
                    break;
                }
                case 5: // Çiçek — Flower
                {
                    Vector3 yan = Vector3.Cross(up, ileri).normalized;
                    Vector3 merkez = c + up * (r * 0.78f) + yan * (r * 0.55f) + ileri * (r * 0.1f);
                    var don = Quaternion.LookRotation(ileri);
                    for (int i = 0; i < 5; i++)
                    {
                        float a = i * Mathf.PI * 2f / 5f;
                        Vector3 o = don * new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (r * 0.2f);
                        Parca(kok, PrimitiveType.Sphere, merkez + o, don, new Vector3(r * 0.24f, r * 0.24f, r * 0.1f), new Color32(245, 120, 180, 255), katman);
                    }
                    Parca(kok, PrimitiveType.Sphere, merkez + ileri * (r * 0.03f), don, new Vector3(r * 0.17f, r * 0.17f, r * 0.12f), new Color32(255, 213, 74, 255), katman);
                    break;
                }
                case 6: // İnşaat kaskı — Hard hat
                {
                    var renk = new Color32(255, 196, 30, 255);
                    Parca(kok, PrimitiveType.Sphere, c + up * (r * 0.5f), Quaternion.LookRotation(ileri), new Vector3(r * 2.05f, r * 1.25f, r * 2.05f), renk, katman);
                    Parca(kok, PrimitiveType.Cylinder, c + up * (r * 0.42f) + ileri * (r * 0.12f), Quaternion.identity, new Vector3(r * 2.35f, r * 0.03f, r * 2.45f), renk, katman);
                    Parca(kok, PrimitiveType.Cube, c + up * (r * 1.12f), Quaternion.LookRotation(ileri), new Vector3(r * 0.16f, r * 0.12f, r * 1.5f), new Color32(230, 170, 20, 255), katman);
                    break;
                }
                case 7: // Kedi kulağı (45° dönük küp) — Cat ears
                {
                    Vector3 yan = Vector3.Cross(up, ileri).normalized;
                    for (int k = -1; k <= 1; k += 2)
                    {
                        Vector3 p = c + up * (r * 0.88f) + yan * (k * r * 0.52f);
                        var don = Quaternion.LookRotation(ileri) * Quaternion.Euler(0f, 0f, 45f + k * 12f);
                        Parca(kok, PrimitiveType.Cube, p, don, new Vector3(r * 0.42f, r * 0.42f, r * 0.12f), new Color32(60, 62, 74, 255), katman);
                        Parca(kok, PrimitiveType.Cube, p + ileri * (r * 0.04f) + up * (-r * 0.03f), don, new Vector3(r * 0.24f, r * 0.24f, r * 0.08f), new Color32(245, 140, 180, 255), katman);
                    }
                    break;
                }
                case 8: // Hale (12 boncuk) — Halo
                {
                    var renk = new Color32(255, 220, 90, 255);
                    Vector3 merkez = c + up * (r * 1.45f);
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i * Mathf.PI * 2f / 14f;
                        Parca(kok, PrimitiveType.Sphere, merkez + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (r * 0.62f), Quaternion.identity,
                            Vector3.one * (r * 0.2f), renk, katman);
                    }
                    break;
                }
            }
            kok.transform.SetParent(kafa, true); // kafayla birlikte sallansın, dönsün — moves with the head
        }

        static void Parca(GameObject kok, PrimitiveType tip, Vector3 konum, Quaternion donus, Vector3 olcek, Color32 renk, int katman)
        {
            var go = GameObject.CreatePrimitive(tip);
            Destroy(go.GetComponent<Collider>());
            go.name = "Parca";
            go.layer = katman;
            go.transform.SetPositionAndRotation(konum, donus);
            go.transform.localScale = olcek;
            go.transform.SetParent(kok.transform, true);
            go.GetComponent<Renderer>().sharedMaterial = Malzeme(renk);
        }

        internal static Material Malzeme(Color32 renk)
        {
            if (malzemeler.TryGetValue(renk, out var m) && m != null) return m;
            var s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            m = new Material(s);
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", renk);
            if (m.HasProperty("_Color")) m.SetColor("_Color", renk);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.4f);
            malzemeler[renk] = m;
            return m;
        }
    }
}
