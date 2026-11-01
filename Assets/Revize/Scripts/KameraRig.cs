using UnityEngine;

namespace KafaNereye
{
    /// <summary>
    /// Her bilgisayarın kendi kamerası. KAFA sayfayı yandan (2D), BEDEN odayı omzunun üstünden (3D) görür.
    /// Sağ üstteki küçük pencere ortağın dünyasını gösterir: ipuçlarının yarısı oradadır
    /// (ör. sahte camları sadece Kafa, gizli platformları sadece Beden görür).
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class KameraRig : MonoBehaviour
    {
        public static Camera Kamera { get; private set; }
        public static Camera Ortak { get; private set; }
        /// <summary>Ortak pencerenin ekran üstündeki yeri (0-1).</summary>
        public static readonly Rect OrtakAlan = new Rect(0.735f, 0.50f, 0.25f, 0.25f);

        public Vector3 Ofset2D = new Vector3(0f, 1.5f, -14f);
        public float Yumusaklik2D = 6f;
        public float Mesafe3D = 5.2f;

        Camera kam, ortak;
        Vector2 yumusakBakis;
        Vector3 ortakKonum;
        float kamMesafe;

        void Awake()
        {
            kam = GetComponent<Camera>();
            Kamera = kam;

            var go = new GameObject("OrtakKamera");
            go.transform.SetParent(null, false);
            ortak = go.AddComponent<Camera>();
            ortak.rect = OrtakAlan;
            ortak.depth = kam.depth + 1;
            ortak.enabled = false;
            Ortak = ortak;
            kamMesafe = Mesafe3D;
        }

        void OnDestroy() { if (ortak) Destroy(ortak.gameObject); }

        void LateUpdate()
        {
            if (Intro.Aktif || AraSahne.Aktif || Bitis.Aktif) { ortak.enabled = false; return; } // tanıtım / ara sahne kamerayı kendisi yönetir
            var gk = GovdeKontrol.I;
            if (gk == null) return;

            var od = OyunDurumu.I;
            bool menuModu = od == null || !od.IsSpawned || od.Faz == Asama.Lobi || od.Faz == Asama.OyunSonu;
            if (menuModu)
            {
                ortak.enabled = false;
                MenuKamerasi(gk);
                return;
            }

            Rol ana = YerelGirdi.AktifRol;
            if (ana == Rol.Yok) ana = Rol.Kafa; // izleyici
            if (ana == Rol.Beden)
            {
                Kamera3D(kam, gk, true);
                ortak.enabled = true;
                Kamera2D(ortak, gk, false);
            }
            else
            {
                Kamera2D(kam, gk, true);
                ortak.enabled = true;
                Kamera3D(ortak, gk, false);
            }
        }

        // ---------------- 2D: sayfa, yandan ----------------
        void Kamera2D(Camera c, GovdeKontrol gk, bool anaKamera)
        {
            c.cullingMask = (1 << 0) | Katman.Maske2D;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = Renkler.Kagit;
            c.fieldOfView = anaKamera ? 50f : 55f;
            c.nearClipPlane = 0.3f;
            c.farClipPlane = 60f;

            Vector3 hedef = gk.Rb2.transform.position + Ofset2D;
            hedef.z = Ofset2D.z;
            Transform t = c.transform;
            if ((t.position - hedef).sqrMagnitude > 400f) t.position = hedef; // ışınlanınca kaydırma
            else t.position = Vector3.Lerp(t.position, hedef, Yumusaklik2D * Time.deltaTime);
            t.rotation = Quaternion.identity;
        }

        // ---------------- 3D: oda, omuz üstünden ----------------
        void Kamera3D(Camera c, GovdeKontrol gk, bool anaKamera)
        {
            c.cullingMask = (1 << 0) | Katman.Maske3D;
            c.clearFlags = CameraClearFlags.Skybox;
            c.fieldOfView = 62f;
            c.nearClipPlane = 0.1f;
            c.farClipPlane = 900f;

            Vector3 govde = gk.Cc.transform.position;
            Transform t = c.transform;

            if (anaKamera)
            {
                // Kendi bakışımızı anında uygula (gecikme hissedilmesin)
                Vector2 bakis = new Vector2(YerelGirdi.Yaw, YerelGirdi.Pitch);
                Quaternion don = Quaternion.Euler(bakis.y, bakis.x, 0f);
                Vector3 pivot = govde + Vector3.up * (gk.Egik.Value ? 0.6f : 1.2f);
                Vector3 geri = don * Vector3.back;
                Vector3 sag = don * Vector3.right;
                Vector3 omuz = pivot + sag * 0.6f;

                // Duvara girmesin: arkada engel varsa kamera yaklaşır
                float istenen = Mesafe3D;
                if (Physics.SphereCast(omuz, 0.25f, geri, out RaycastHit hit, Mesafe3D, Katman.Maske3D, QueryTriggerInteraction.Ignore)
                    && hit.collider.attachedRigidbody == null)
                    istenen = Mathf.Max(0.8f, hit.distance - 0.1f);
                kamMesafe = istenen < kamMesafe ? istenen : Mathf.Lerp(kamMesafe, istenen, 6f * Time.deltaTime);

                t.SetPositionAndRotation(omuz + geri * kamMesafe, don);
            }
            else
            {
                // Ortak pencere: Beden'i çapraz yukarıdan izleyen sakin kamera
                Vector2 hedefBakis = gk.Bakis.Value;
                yumusakBakis.x = Mathf.LerpAngle(yumusakBakis.x, hedefBakis.x, 4f * Time.deltaTime);
                Quaternion yaw = Quaternion.Euler(0f, yumusakBakis.x, 0f);
                Vector3 hedef = govde + yaw * new Vector3(0f, 0f, -6.5f) + Vector3.up * 5f;
                if ((ortakKonum - hedef).sqrMagnitude > 400f) ortakKonum = hedef;
                ortakKonum = Vector3.Lerp(ortakKonum, hedef, 5f * Time.deltaTime);
                t.SetPositionAndRotation(ortakKonum, Quaternion.LookRotation(govde + Vector3.up * 0.5f - ortakKonum));
            }
        }

        /// <summary>
        /// Menü/lobi: arkadaki demo oynanışı gösterir. Sol tarafı menü paneli kapladığı için
        /// kamera hafif sola kaydırılır, karakter hep ekranın sağ yarısında kalır.
        /// </summary>
        void MenuKamerasi(GovdeKontrol gk)
        {
            float dt = Time.unscaledDeltaTime;
            float t = Time.unscaledTime;
            bool yeniGecis = MenuDemo.GecisZamani > menuSonGecis;
            if (yeniGecis) menuSonGecis = MenuDemo.GecisZamani;

            if (MenuDemo.Uc3D && gk.Cc != null)
            {
                kam.cullingMask = (1 << 0) | Katman.Maske3D;
                kam.clearFlags = CameraClearFlags.Skybox;
                kam.fieldOfView = 50f;
                kam.nearClipPlane = 0.1f;
                kam.farClipPlane = 900f;

                // Odanın üstünden, karakteri çapraz arkadan izleyen yavaş kamera
                Vector3 c = gk.Cc.transform.position;
                Vector3 bakis = c + Vector3.up * 0.2f;
                Vector3 hedef = c + new Vector3(-5.5f, 4.6f, -6.5f);
                if (yeniGecis) menuKonum = hedef;
                menuKonum = Vector3.Lerp(menuKonum, hedef, 2.5f * dt);
                Quaternion don = Quaternion.LookRotation(bakis - menuKonum);
                // Karakteri ekranın sağına it (sol tarafta menü var)
                Vector3 kayik = menuKonum - (don * Vector3.right) * 2.4f;
                transform.SetPositionAndRotation(kayik, don);
                return;
            }

            kam.cullingMask = (1 << 0) | Katman.Maske2D;
            kam.clearFlags = CameraClearFlags.SolidColor;
            kam.backgroundColor = Renkler.Kagit;
            kam.fieldOfView = 42f;
            kam.nearClipPlane = 0.3f;
            kam.farClipPlane = 60f;

            Vector3 k = gk.Rb2.transform.position;
            Vector3 hedef2 = new Vector3(k.x - 3.2f, Mathf.Max(3.1f, k.y + 1.6f) + Mathf.Sin(t * 0.35f) * 0.12f, -12.5f);
            if (yeniGecis || (menuKonum - hedef2).sqrMagnitude > 900f) menuKonum = hedef2;
            menuKonum.x = Mathf.Lerp(menuKonum.x, hedef2.x, 4f * dt);
            menuKonum.y = Mathf.Lerp(menuKonum.y, hedef2.y, 2.5f * dt);
            menuKonum.z = hedef2.z;
            transform.SetPositionAndRotation(menuKonum, Quaternion.Euler(6f, Mathf.Sin(t * 0.2f) * 1.2f, 0f));
        }

        Vector3 menuKonum = new Vector3(0f, 3.1f, -12.5f);
        float menuSonGecis = -100f;
    }
}
