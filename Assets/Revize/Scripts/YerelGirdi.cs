using UnityEngine;
using UnityEngine.InputSystem;

namespace KafaNereye
{
    /// <summary>
    /// Bu bilgisayardaki oyuncunun girdisini okur ve rolüne göre sunucuya yollar.
    /// KAFA (2D, sayfa): A/D yürü, Space zıpla, sol tık sürükle = kalemle çiz, Q ping.
    /// BEDEN (3D, oda): WASD yürü, fare bak, Space zıpla, C eğil, sol tık tut, E basılı fırlat, Shift koş, Q ping.
    /// Sunum modunda tek kişi iki karakteri Tab ile değiştirerek oynar.
    /// </summary>
    public class YerelGirdi : MonoBehaviour
    {
        public static float Yaw { get; private set; } = 90f;
        public static float Pitch { get; private set; } = 10f;
        public static bool ImlecSerbest { get; private set; }
        /// <summary>Bu ekranın ana görüntüsü hangi karakterin? (Sunum modunda Tab ile değişir.)</summary>
        public static Rol AktifRol { get; private set; } = Rol.Yok;
        /// <summary>Fırlatma şarjı (0–1), arayüzde göstermek için. Basılı değilse -1.</summary>
        public static float FirlatmaSarji { get; private set; } = -1f;

        float sonKafaGonderim, sonBedenGonderim, sonBakisGonderim;
        bool durdurdum;

        /// <summary>Duraklatma menüsünden oyuna dön.</summary>
        public static void Devam() { ImlecSerbest = false; }
        float sonKafaYatay;
        Vector2 sonBedenGirdi;
        bool sonKosu;
        bool ciziyor;
        Vector2 cizimSon;
        float eBasmaZamani = -1f;

        public static void BakisAyarla(float yaw, float pitch)
        {
            Yaw = yaw;
            Pitch = pitch;
        }

        void Update()
        {
            var od = OyunDurumu.I;
            var gk = GovdeKontrol.I;
            var kb = Keyboard.current;
            var fare = Mouse.current;

            bool oyunda = od != null && od.OyunAktif && gk != null && gk.IsSpawned;
            bool kafaBende = od != null && od.YerelOynar(Rol.Kafa);
            bool bedenBende = od != null && od.YerelOynar(Rol.Beden);

            // Hangi karakteri oynuyoruz? Sunumda Tab ile değişir.
            Rol onceki = AktifRol;
            if (kafaBende && bedenBende)
            {
                if (AktifRol != Rol.Kafa && AktifRol != Rol.Beden) AktifRol = Rol.Kafa;
                if (kb != null && kb.tabKey.wasPressedThisFrame && oyunda)
                    AktifRol = AktifRol == Rol.Kafa ? Rol.Beden : Rol.Kafa;
            }
            else AktifRol = kafaBende ? Rol.Kafa : bedenBende ? Rol.Beden : Rol.Yok;

            if (onceki != AktifRol && gk != null && gk.IsSpawned && oyunda)
            {
                // Bıraktığımız karakter yerinde dursun
                if (onceki == Rol.Kafa) { gk.KafaEksenRpc(0f); sonKafaYatay = 0f; ciziyor = false; }
                if (onceki == Rol.Beden) { gk.BedenEksenRpc(Vector2.zero, false); sonBedenGirdi = Vector2.zero; eBasmaZamani = -1f; }
            }

            // Esc: duraklatma menüsü (imleç serbest, karakter durur)
            if (kb != null && kb.escapeKey.wasPressedThisFrame && oyunda) ImlecSerbest = !ImlecSerbest;
            if (ImlecSerbest && !durdurdum && gk != null && gk.IsSpawned && oyunda)
            {
                durdurdum = true;
                if (AktifRol == Rol.Kafa) { gk.KafaEksenRpc(0f); sonKafaYatay = 0f; ciziyor = false; }
                if (AktifRol == Rol.Beden) { gk.BedenEksenRpc(Vector2.zero, false); sonBedenGirdi = Vector2.zero; eBasmaZamani = -1f; }
            }
            if (!ImlecSerbest) durdurdum = false;
            if (!oyunda) { ImlecSerbest = false; eBasmaZamani = -1f; }
            ImleciAyarla(oyunda);
            FirlatmaSarji = eBasmaZamani >= 0f ? Mathf.Clamp01(Time.unscaledTime - eBasmaZamani) : -1f;

            if (!oyunda || ImlecSerbest || AktifRol == Rol.Yok || kb == null || fare == null) return;

            if (AktifRol == Rol.Kafa) KafaGirdisi(kb, fare, gk);
            else BedenGirdisi(kb, fare, gk);

            if (kb.rKey.wasPressedThisFrame) gk.KutulariSifirlaRpc();

            // Hızlı mesajlar: 1 Bekle, 2 Buraya gel, 3 Tamam, 4 Şimdi
            if (od != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) od.HizliMesajRpc(0);
                else if (kb.digit2Key.wasPressedThisFrame) od.HizliMesajRpc(1);
                else if (kb.digit3Key.wasPressedThisFrame) od.HizliMesajRpc(2);
                else if (kb.digit4Key.wasPressedThisFrame) od.HizliMesajRpc(3);
            }
        }

        // ---------------- KAFA: sayfa ----------------
        void KafaGirdisi(Keyboard kb, Mouse fare, GovdeKontrol gk)
        {
            float yatay = 0f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) yatay += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) yatay -= 1f;
            if (yatay != sonKafaYatay || Time.unscaledTime - sonKafaGonderim > 0.1f)
            {
                sonKafaYatay = yatay;
                sonKafaGonderim = Time.unscaledTime;
                gk.KafaEksenRpc(yatay);
            }
            if (kb.spaceKey.wasPressedThisFrame || kb.wKey.wasPressedThisFrame || kb.upArrowKey.wasPressedThisFrame)
                gk.KafaZiplaRpc();
            if (kb.qKey.wasPressedThisFrame) PingAt(Rol.Kafa, gk, false);
            if (!ImlecSerbest)
            {
                if (fare.rightButton.wasPressedThisFrame) PingAt(Rol.Kafa, gk, true);
                Ciz(fare, gk);
            }
        }

        /// <summary>Sol tıkla sürükleyerek çizer; parçalar sunucuya gönderilir.</summary>
        void Ciz(Mouse fare, GovdeKontrol gk)
        {
            if (!Imlec2D(fare, out Vector2 nokta)) return;

            if (fare.leftButton.wasPressedThisFrame) { ciziyor = true; cizimSon = nokta; }
            if (!fare.leftButton.isPressed) { ciziyor = false; return; }
            if (!ciziyor) return;

            float boy = Vector2.Distance(cizimSon, nokta);
            if (boy < 0.6f) return;
            if (boy > GovdeKontrol.CizgiMaxParca)
            {
                nokta = cizimSon + (nokta - cizimSon).normalized * GovdeKontrol.CizgiMaxParca;
                boy = GovdeKontrol.CizgiMaxParca;
            }
            if (gk.Murekkep.Value < boy) return; // mürekkep bitti
            gk.KafaCizRpc(cizimSon, nokta);
            cizimSon = nokta;
        }

        static bool Imlec2D(Mouse fare, out Vector2 nokta)
        {
            nokta = default;
            Camera kam = KameraRig.Kamera;
            if (kam == null) return false;
            Ray r = kam.ScreenPointToRay(fare.position.ReadValue());
            if (!new Plane(Vector3.back, Vector3.zero).Raycast(r, out float t)) return false;
            nokta = r.GetPoint(t);
            return true;
        }

        // ---------------- BEDEN: oda ----------------
        void BedenGirdisi(Keyboard kb, Mouse fare, GovdeKontrol gk)
        {
            if (!ImlecSerbest)
            {
                Vector2 d = fare.delta.ReadValue() * Ayarlar.Fare;
                Yaw += d.x;
                Pitch = Mathf.Clamp(Pitch - d.y, -60f, 70f);
            }
            if (Time.unscaledTime - sonBakisGonderim > 1f / 30f)
            {
                sonBakisGonderim = Time.unscaledTime;
                gk.BedenBakisRpc(Yaw, Pitch);
            }

            Vector2 g = Vector2.zero;
            if (kb.wKey.isPressed) g.y += 1f;
            if (kb.sKey.isPressed) g.y -= 1f;
            if (kb.dKey.isPressed) g.x += 1f;
            if (kb.aKey.isPressed) g.x -= 1f;
            bool kosu = kb.leftShiftKey.isPressed;
            if (g != sonBedenGirdi || kosu != sonKosu || Time.unscaledTime - sonBedenGonderim > 0.1f)
            {
                sonBedenGirdi = g;
                sonKosu = kosu;
                sonBedenGonderim = Time.unscaledTime;
                gk.BedenEksenRpc(g, kosu);
            }

            if (kb.spaceKey.wasPressedThisFrame) gk.BedenZiplaRpc();
            if (kb.cKey.wasPressedThisFrame) gk.BedenEgilRpc();
            if (kb.fKey.wasPressedThisFrame) gk.BedenSabitleRpc();
            if (kb.qKey.wasPressedThisFrame) PingAt(Rol.Beden, gk, false);
            if (!ImlecSerbest && fare.leftButton.wasPressedThisFrame) gk.BedenTutRpc();
            if (!ImlecSerbest && fare.rightButton.wasPressedThisFrame) PingAt(Rol.Beden, gk, true);

            // E basılı tut: ne kadar uzun, o kadar güçlü fırlatma
            if (kb.eKey.wasPressedThisFrame) eBasmaZamani = Time.unscaledTime;
            if (kb.eKey.wasReleasedThisFrame && eBasmaZamani >= 0f)
            {
                float sure = Time.unscaledTime - eBasmaZamani;
                gk.BedenFirlatRpc(0.45f + Mathf.Clamp01(sure) * 1.05f);
                eBasmaZamani = -1f;
            }
        }

        static void ImleciAyarla(bool oyunda)
        {
            // Beden'de fare kamerayı çevirir (kilitli); Kafa'da imleç kalemdir (serbest)
            bool kilitli = oyunda && !ImlecSerbest && AktifRol == Rol.Beden;
            Cursor.lockState = kilitli ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !kilitli;
        }

        /// <summary>Ping: Kafa imlecin olduğu yere ya da karakterinin üstüne, Beden nişangâhın gösterdiği yere.</summary>
        static void PingAt(Rol rol, GovdeKontrol gk, bool imlecle)
        {
            Camera kam = KameraRig.Kamera;
            if (kam == null) return;
            Vector3 konum;

            if (rol == Rol.Beden)
            {
                Ray r = new Ray(kam.transform.position, kam.transform.forward);
                konum = Physics.Raycast(r, out RaycastHit hit, 80f, Katman.Maske3D, QueryTriggerInteraction.Ignore)
                    ? hit.point
                    : r.GetPoint(10f);
            }
            else if (imlecle && Imlec2D(Mouse.current, out Vector2 n)) konum = n;
            else konum = (Vector3)gk.Rb2.position + Vector3.up * 2f;

            OyunDurumu.I.PingRpc(konum, (byte)rol);
        }
    }
}
