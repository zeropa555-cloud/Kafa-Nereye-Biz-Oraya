// ============================================================================
// Kafa Nereye Biz Oraya · Hayalet.cs
// Mekanik: Hayalet tekrar: KAFA ile BEDEN'in yolunu kaydeder, en iyi koşuyu saklar ve aynı bölümde
//          yarı saydam hayalet olarak yanınızda koşturur.
// Neden:   Kendi en iyi koşunla yarışarak rotanı geliştirmek için.
// ============================================================================

// Hayalet tekrar: KAFA ile BEDEN'in yolunu kaydeder, en iyi koşuyu saklar ve aynı bölümde yarı saydam hayalet olarak yanınızda koşturur.
// Ghost replay: records HEAD and BODY paths, keeps the best run and plays it back as translucent ghosts on the same level.

using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace KafaNereye
{
    /// <summary>Saniyede 10 örnek; ağ trafiği yok, her bilgisayar kendi kaydını tutar. H: aç/kapat — 10 samples/s; no network, each PC keeps its own record. H: toggle</summary>
    public class Hayalet : MonoBehaviour
    {
        public const float Aralik = 0.1f;           // Kayıt aralığı (sn) — Sample interval (s)
        const int EnCokOrnek = 6000;                // 10 dk — 10 min

        public static bool Acik
        {
            get => PlayerPrefs.GetInt("kn_hayalet", 1) == 1;
            set { PlayerPrefs.SetInt("kn_hayalet", value ? 1 : 0); PlayerPrefs.Save(); }
        }

        static string Klasor => Path.Combine(Application.persistentDataPath, "Hayaletler");

        // Örnek düzeni: t, kafa x, kafa y, beden x, beden y, beden z — Sample layout: t, head x/y, body x/y/z
        readonly List<float> kayit = new List<float>(4096);
        float sonOrnek = -1f;
        string kayitAnahtari;
        bool kayitBitti;

        float[] enIyi; float enIyiSure; string enIyiAnahtar;
        GameObject h2, h3; TextMesh y2, y3;
        Material mat;

        static string Anahtar(OyunDurumu od)
        {
            if (od == null || !od.IsSpawned || od.AtolyeTest.Value) return null;
            if (od.GunlukMod.Value && !od.SunumModu.Value) return "g" + od.GunTarih.Value;
            return "b" + od.BolumNo.Value;
        }

        static string Yol(string k) => Path.Combine(Klasor, k + ".bin");

        void Update()
        {
            var od = OyunDurumu.I;
            var gk = GovdeKontrol.I;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            bool oyunda = od != null && od.IsSpawned && od.Faz == Asama.Oyun;
            if (kb != null && kb.hKey.wasPressedThisFrame && oyunda && !YerelGirdi.ImlecSerbest)
            {
                Acik = !Acik;
                if (Arayuz.I != null) Arayuz.I.Bildir(Rol.Kafa, Acik ? "Hayalet açık (H)" : "Hayalet kapalı (H)", Rol.Beden, Acik ? "Hayalet açık (H)" : "Hayalet kapalı (H)");
            }

            string k = oyunda ? Anahtar(od) : null;
            // Yeni bölüm ya da baştan alındı: kaydı sıfırla, en iyiyi yükle — New level or restart: reset recording, load best
            if (k != null && (k != kayitAnahtari || od.GecenSure + 0.5f < sonOrnek))
            {
                kayitAnahtari = k; kayit.Clear(); sonOrnek = -1f; kayitBitti = false;
                if (k != enIyiAnahtar) Yukle(k);
            }

            // Sadece ara sahne bitince ve oyun sürerken kaydet — Record only after the cutscene, while playing
            if (oyunda && gk != null && !od.AraSahnede && !kayitBitti && kayit.Count / 6 < EnCokOrnek)
            {
                float t = od.GecenSure;
                if (t - sonOrnek >= Aralik)
                {
                    sonOrnek = t;
                    Vector2 a = gk.Rb2.position; Vector3 b = gk.Cc.transform.position;
                    kayit.Add(t); kayit.Add(a.x); kayit.Add(a.y); kayit.Add(b.x); kayit.Add(b.y); kayit.Add(b.z);
                }
            }

            if (od != null && od.IsSpawned && od.Faz == Asama.BolumSonu && !kayitBitti && kayitAnahtari != null && kayit.Count >= 12)
            {
                kayitBitti = true;
                float sure = kayit[kayit.Count - 6];
                if (enIyi == null || enIyiAnahtar != kayitAnahtari || sure < enIyiSure) Kaydet(kayitAnahtari, sure);
            }

            Oynat(oyunda && Acik && enIyi != null && enIyiAnahtar == k && !od.AraSahnede ? od.GecenSure : -1f);
        }

        void Kaydet(string k, float sure)
        {
            try
            {
                Directory.CreateDirectory(Klasor);
                using (var w = new BinaryWriter(File.Open(Yol(k), FileMode.Create)))
                {
                    w.Write(1); w.Write(kayit.Count);
                    foreach (float f in kayit) w.Write(f);
                }
                enIyi = kayit.ToArray(); enIyiSure = sure; enIyiAnahtar = k;
            }
            catch (System.Exception e) { Debug.LogWarning("Hayalet kaydedilemedi: " + e.Message); }
        }

        void Yukle(string k)
        {
            enIyi = null; enIyiAnahtar = k; enIyiSure = 0f;
            try
            {
                string y = Yol(k);
                if (!File.Exists(y)) return;
                using (var r = new BinaryReader(File.OpenRead(y)))
                {
                    if (r.ReadInt32() != 1) return;
                    int n = r.ReadInt32();
                    if (n < 12 || n % 6 != 0 || n > EnCokOrnek * 6) return;
                    var d = new float[n];
                    for (int i = 0; i < n; i++) d[i] = r.ReadSingle();
                    enIyi = d; enIyiSure = d[n - 6];
                }
            }
            catch (System.Exception e) { Debug.LogWarning("Hayalet okunamadı: " + e.Message); enIyi = null; }
        }

        // Görsel — Visuals
        void Hazirla()
        {
            if (h2 != null) return;
            mat = SaydamMalzeme(new Color(0.75f, 0.85f, 1f, 0.35f));
            var gk = GovdeKontrol.I;
            // Hayalet sizin karakterinize benzesin: gerçek modeli (renk ve aksesuarlarıyla) saydam kopyala — Ghost looks like you: translucent copy of the real model with your colours and accessories
            h2 = Figur("Hayalet_KAFA", Katman.D2, new Vector3(0.9f, 1f, 0.5f), out y2,
                gk != null && gk.Gorsel2D != null ? gk.Gorsel2D.transform : null, "Karakter", true);
            h3 = Figur("Hayalet_BEDEN", Katman.D3, new Vector3(0.8f, 1f, 0.8f), out y3,
                gk != null && gk.Gorsel3D != null ? gk.Gorsel3D.transform : null, "MenuKarakter", false);
        }

        static Transform Bul(Transform kok, string ad)
        {
            if (kok == null) return null;
            foreach (var t in kok.GetComponentsInChildren<Transform>(true)) if (t.name == ad) return t;
            return null;
        }

        /// <summary>Gerçek karakter modelinin saydam kopyası; bulunamazsa kapsül — Translucent copy of the real model; capsule if missing</summary>
        GameObject Figur(string ad, int katman, Vector3 olcek, out TextMesh etiket, Transform gorsel, string modelAdi, bool ikiBoyut)
        {
            var kok = new GameObject(ad);
            kok.layer = katman;
            var model = Bul(gorsel, modelAdi);
            if (model != null)
            {
                // Gerçekteki düzen: gövde kökü > Gorsel > model — Same layout as the real body: root > Gorsel > model
                var gor = new GameObject("Gorsel").transform;
                gor.SetParent(kok.transform, false);
                gor.localPosition = gorsel.localPosition;
                gor.localRotation = gorsel.localRotation;
                if (ikiBoyut) gor.gameObject.AddComponent<YonCevir>(); // 2D'de yürüdüğü yöne döner — Turns toward walking direction in 2D
                var kopya = Instantiate(model.gameObject, gor, false);
                kopya.name = "Karakter_Hayalet";
                kopya.transform.localPosition = model.localPosition;
                kopya.transform.localRotation = model.localRotation;
                kopya.transform.localScale = model.localScale;
                kopya.SetActive(true);
                foreach (var c in kopya.GetComponentsInChildren<Collider>(true)) Destroy(c);
                foreach (var c in kopya.GetComponentsInChildren<Rigidbody>(true)) Destroy(c);
                foreach (var c in kopya.GetComponentsInChildren<AudioSource>(true)) Destroy(c);
                foreach (var t in kopya.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = katman;
                float tepe = 1.4f;
                foreach (var rd in kopya.GetComponentsInChildren<Renderer>(true))
                {
                    var ms = rd.sharedMaterials;
                    for (int i = 0; i < ms.Length; i++) ms[i] = SaydamKopya(ms[i]);
                    rd.sharedMaterials = ms;
                    rd.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    rd.receiveShadows = false;
                    tepe = Mathf.Max(tepe, rd.bounds.max.y - kok.transform.position.y); // Kök henüz orijinde — Root is still at the origin
                }
                Etiket(kok, katman, tepe + 0.35f, out etiket, !ikiBoyut);
                kok.SetActive(false);
                return kok;
            }
            var g = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Destroy(g.GetComponent<Collider>());
            g.layer = katman;
            g.transform.SetParent(kok.transform, false);
            g.transform.localScale = olcek;
            var r = g.GetComponent<Renderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            Etiket(kok, katman, 1.55f, out etiket, !ikiBoyut);
            kok.SetActive(false);
            return kok;
        }

        static void Etiket(GameObject kok, int katman, float y, out TextMesh etiket, bool kameraya)
        {
            var e = new GameObject("Etiket");
            e.layer = katman;
            e.transform.SetParent(kok.transform, false);
            e.transform.localPosition = new Vector3(0f, y, 0f);
            etiket = e.AddComponent<TextMesh>();
            etiket.fontSize = 48; etiket.characterSize = 0.05f;
            etiket.anchor = TextAnchor.MiddleCenter; etiket.alignment = TextAlignment.Center;
            etiket.color = new Color(0.85f, 0.9f, 1f, 0.8f);
            // Yazı eşyaların içine gömülmesin: en üstte çizilir — keep the label from sinking into props: drawn on top
            var mr = e.GetComponent<MeshRenderer>();
            if (mr != null && mr.sharedMaterial != null)
            {
                var m = new Material(mr.sharedMaterial);
                m.SetFloat("unity_GUIZTestMode", (float)UnityEngine.Rendering.CompareFunction.Always);
                m.renderQueue = 4000;
                mr.sharedMaterial = m;
            }
            if (kameraya) e.AddComponent<KameraYuzu>();   // 3D'de hep kameraya döner — faces the camera in 3D
        }

        /// <summary>Yazıyı her karede 3D kameraya çevirir — Turns the label toward the 3D camera every frame</summary>
        class KameraYuzu : MonoBehaviour
        {
            void LateUpdate()
            {
                // Bu katmanı çizen kamera (rol değişince ana/ortak yer değiştirir) — the camera drawing this layer (main/partner swap with the role)
                int bit = 1 << gameObject.layer;
                var k = KameraRig.Kamera != null && (KameraRig.Kamera.cullingMask & bit) != 0 ? KameraRig.Kamera : KameraRig.Ortak;
                if (k != null) transform.rotation = k.transform.rotation;
            }
        }

        /// <summary>Malzemenin rengini ve dokusunu koruyan yarı saydam kopyası — Semi-transparent copy keeping colour and texture</summary>
        static readonly Dictionary<Material, Material> saydamlar = new Dictionary<Material, Material>();
        static Material SaydamKopya(Material m)
        {
            if (m == null) return null;
            if (saydamlar.TryGetValue(m, out var v) && v != null) return v;
            Color c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.HasProperty("_Color") ? m.color : Color.white;
            c = Color.Lerp(c, new Color(0.8f, 0.9f, 1f), 0.2f); // Biraz hayaletimsi mavi — A touch of ghostly blue
            c.a = 0.42f;
            var y = SaydamMalzeme(c);
            Texture doku = m.HasProperty("_BaseMap") ? m.GetTexture("_BaseMap") : m.HasProperty("_MainTex") ? m.mainTexture : null;
            if (doku != null && y.HasProperty("_BaseMap")) y.SetTexture("_BaseMap", doku);
            saydamlar[m] = y;
            return y;
        }

        static Material SaydamMalzeme(Color c)
        {
            var sh = Shader.Find("Universal Render Pipeline/Unlit");
            Material m;
            if (sh != null)
            {
                m = new Material(sh);
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_ZWrite", 0f);
                m.SetOverrideTag("RenderType", "Transparent");
                m.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                m.SetColor("_BaseColor", c);
            }
            else
            {
                m = new Material(Shader.Find("Sprites/Default"));
                m.color = c;
            }
            return m;
        }

        void Oynat(float t)
        {
            if (t < 0f || enIyi == null)
            {
                if (h2 != null) { h2.SetActive(false); h3.SetActive(false); }
                return;
            }
            Hazirla();
            int n = enIyi.Length / 6;
            // t'yi kapsayan iki örneği ikili aramayla bul, aradan geçir — Binary-search the two samples around t and interpolate
            int lo = 0, hi = n - 1;
            if (t >= enIyi[hi * 6]) lo = hi;
            else
                while (hi - lo > 1) { int m = (lo + hi) / 2; if (enIyi[m * 6] <= t) lo = m; else hi = m; }
            int a = lo * 6, b = Mathf.Min(lo + 1, n - 1) * 6;
            float ta = enIyi[a], tb = enIyi[b];
            float u = tb > ta ? Mathf.Clamp01((t - ta) / (tb - ta)) : 0f;
            bool bitti = t > enIyiSure + 1.5f; // Hayalet bitirdi: biraz sonra kaybolur — Ghost finished: fades out shortly after
            h2.SetActive(!bitti); h3.SetActive(!bitti);
            if (bitti) return;
            h2.transform.position = new Vector3(Mathf.Lerp(enIyi[a + 1], enIyi[b + 1], u), Mathf.Lerp(enIyi[a + 2], enIyi[b + 2], u), 0.2f);
            var p3 = new Vector3(Mathf.Lerp(enIyi[a + 3], enIyi[b + 3], u), Mathf.Lerp(enIyi[a + 4], enIyi[b + 4], u), Mathf.Lerp(enIyi[a + 5], enIyi[b + 5], u));
            // BEDEN hayaleti yürüdüğü yöne döner (gerçek BEDEN gibi) — BODY ghost faces where it walks, like the real one
            Vector3 yon = p3 - h3.transform.position; yon.y = 0f;
            if (yon.sqrMagnitude > 0.0004f)
                h3.transform.rotation = Quaternion.Slerp(h3.transform.rotation, Quaternion.LookRotation(yon.normalized, Vector3.up), 12f * Time.deltaTime);
            h3.transform.position = p3;
            string yazi = (t >= enIyiSure ? "EN İYİ BİTİŞ  " : "EN İYİ  ") + SureYaz(enIyiSure);
            y2.text = yazi; y3.text = yazi;
            var kam = KameraRig.Kamera;
            if (kam != null) y3.transform.rotation = Quaternion.LookRotation(y3.transform.position - kam.transform.position);
        }

        static string SureYaz(float s) { int x = Mathf.Max(0, Mathf.FloorToInt(s)); return $"{x / 60:00}:{x % 60:00}"; }
    }
}
