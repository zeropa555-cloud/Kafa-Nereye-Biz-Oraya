// ============================================================================
// Kafa Nereye Biz Oraya · KameraRig.cs
// Mekanik: Her bilgisayarın kamerasını yönetir: KAFA sayfayı yandan 2D, BEDEN odayı omuz üstünden
//          3D görür; sağ üstte ortağın penceresi.
// Neden:   İki oyuncunun aynı anda farklı bakış açısında oynaması oyunun asimetrik fikri; ortağın
//          penceresi iletişimi kolaylaştırıyor.
// ============================================================================

// Her bilgisayarın kamerasını yönetir: KAFA sayfayı yandan 2D, BEDEN odayı omuz üstünden 3D görür; sağ üstte ortağın penceresi.
// Drives each machine's camera: KAFA sees the page in 2D, BEDEN the room over the shoulder in 3D, plus a partner view top-right.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Ortak pencere ipuçlarının yarısını gösterir (sahte camları sadece Kafa, gizli platformları sadece Beden görür) — Partner view holds half the clues</summary>
    [RequireComponent(typeof(Camera))]
    public class KameraRig : MonoBehaviour
    {
        public static Camera Kamera { get; private set; }
        public static Camera Ortak { get; private set; }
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
            if (Intro.Aktif || AraSahne.Aktif || Bitis.Aktif) { ortak.enabled = false; return; } // Tanıtım / ara sahne / bitiş kamerayı kendisi yönetir — Intro/cutscene/ending drive the camera themselves
            if (FotoModu.Aktif && FotoModu.I != null) { ortak.enabled = false; FotoModu.I.KameraUygula(kam); return; } // Fotoğraf modu: serbest kamera — Photo mode: free camera
            var gk = GovdeKontrol.I;
            if (gk == null) return;

            if (AtolyeArayuz.Duzenleniyor) { AtolyeArayuz.Kameralar(kam, ortak); return; } // Atölye: üstte sayfa, altta oda — Workshop: page on top, room below
            var od = OyunDurumu.I;
            bool menuModu = od == null || !od.IsSpawned || od.Faz == Asama.Lobi || od.Faz == Asama.OyunSonu;
            if (menuModu)
            {
                ortak.enabled = false;
                MenuKamerasi(gk);
                return;
            }

            Rol ana = YerelGirdi.AktifRol;
            if (ana == Rol.Yok) ana = Rol.Kafa;
            if (ana == Rol.Beden)
            {
                Kamera3D(kam, gk, true);
                ortak.enabled = !Arayuz.OrtakGizle; // Paylaşım kartı fotoğrafında ortak penceresi görünmesin — Hide the partner view in the share-card photo
                Kamera2D(ortak, gk, false);
            }
            else
            {
                Kamera2D(kam, gk, true);
                ortak.enabled = !Arayuz.OrtakGizle;
                Kamera3D(ortak, gk, false);
            }
        }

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
            if ((t.position - hedef).sqrMagnitude > 400f) t.position = hedef; // Işınlanınca kaydırma, direkt atla — Snap instead of panning after a teleport
            else t.position = Vector3.Lerp(t.position, hedef, Yumusaklik2D * Time.deltaTime);
            t.rotation = Quaternion.identity;
        }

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
                // Kendi bakışımızı anında uygula (gecikme hissedilmesin) — Apply our own look instantly (no felt lag)
                Vector2 bakis = new Vector2(YerelGirdi.Yaw, YerelGirdi.Pitch);
                Quaternion don = Quaternion.Euler(bakis.y, bakis.x, 0f);
                Vector3 pivot = govde + Vector3.up * (gk.Egik.Value ? 0.6f : 1.2f);
                Vector3 geri = don * Vector3.back;
                Vector3 sag = don * Vector3.right;
                Vector3 omuz = pivot + sag * 0.6f;

                // Duvara girmesin: arkada engel varsa kamera yaklaşır — Avoid clipping: pull in if blocked behind
                float istenen = Mesafe3D;
                if (Physics.SphereCast(omuz, 0.25f, geri, out RaycastHit hit, Mesafe3D, Katman.Maske3D, QueryTriggerInteraction.Ignore)
                    && hit.collider.attachedRigidbody == null)
                    istenen = Mathf.Max(0.8f, hit.distance - 0.1f);
                kamMesafe = istenen < kamMesafe ? istenen : Mathf.Lerp(kamMesafe, istenen, 6f * Time.deltaTime);

                t.SetPositionAndRotation(omuz + geri * kamMesafe, don);
            }
            else
            {
                // Ortak pencere: Beden'i çapraz yukarıdan izleyen sakin kamera — Partner view: calm high diagonal camera on Beden
                Vector2 hedefBakis = gk.Bakis.Value;
                yumusakBakis.x = Mathf.LerpAngle(yumusakBakis.x, hedefBakis.x, 4f * Time.deltaTime);
                Quaternion yaw = Quaternion.Euler(0f, yumusakBakis.x, 0f);
                Vector3 hedef = govde + yaw * new Vector3(0f, 0f, -6.5f) + Vector3.up * 5f;
                // Çatı, tavan ya da tavanlı odanın yüksek duvarı araya girerse kamera içeride kalsın (üstü açık odalara dokunmaz)
                // If a roof, ceiling or a ceilinged room's tall wall is in the way, keep the camera inside (open-top rooms are untouched)
                Vector3 bas = govde + Vector3.up * 1.5f, fark = hedef - bas;
                if (Physics.SphereCast(bas, 0.3f, fark.normalized, out RaycastHit ch, fark.magnitude, Katman.Maske3D, QueryTriggerInteraction.Ignore)
                    && (ch.collider.name.StartsWith("Cati") || ch.collider.name.StartsWith("Tavan")
                        || (ch.collider.name.StartsWith("Duvar") && ch.point.y > 3.05f)))   // Tavanlı odaların 3 m üstü duvarı — upper walls of rooms with a ceiling
                    hedef = bas + fark.normalized * Mathf.Max(1.2f, ch.distance - 0.2f);
                if ((ortakKonum - hedef).sqrMagnitude > 400f) ortakKonum = hedef;
                ortakKonum = Vector3.Lerp(ortakKonum, hedef, 5f * Time.deltaTime);
                t.SetPositionAndRotation(ortakKonum, Quaternion.LookRotation(govde + Vector3.up * 0.5f - ortakKonum));
            }
        }

        /// <summary>Menü/lobi demo kamerası: sol taraf menü, karakter hep sağ yarıda — Menu camera; character kept on the right half</summary>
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

                Vector3 c = gk.Cc.transform.position;
                Vector3 bakis = c + Vector3.up * 0.2f;
                // 1. bölüm artık tavanlı kapalı oda: kamera tavanın (5 m) altında ve duvarların içinde kalır — level 1 is now a closed room: stay under the 5 m ceiling and inside the walls
                Vector3 hedef = c + new Vector3(-2f, 2.5f, -6f);
                if (yeniGecis) menuKonum = hedef;
                menuKonum = Vector3.Lerp(menuKonum, hedef, 2.5f * dt);
                Quaternion don = Quaternion.LookRotation(bakis - menuKonum);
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
