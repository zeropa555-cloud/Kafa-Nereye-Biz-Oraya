// ============================================================================
// Kafa Nereye Biz Oraya · YerelGirdi.cs
// Mekanik: Bu bilgisayardaki oyuncunun klavye, fare ve kumanda girdisini okuyup rolüne (KAFA ya da
//          BEDEN) göre sunucuya yollar.
// Neden:   Girdiyi sunucuya rol bazlı göndermek hile ve senkron hatalarını önlüyor.
// ============================================================================

// Bu bilgisayardaki oyuncunun klavye, fare ve kumanda girdisini okuyup rolüne (KAFA ya da BEDEN) göre sunucuya yollar.
// Reads this machine's keyboard, mouse and gamepad input and sends it to the server according to the player's role (KAFA or BEDEN).

using UnityEngine;
using UnityEngine.InputSystem;

namespace KafaNereye
{
    /// <summary>KAFA: A/D, Space, sürükle-çiz, Q ping · BEDEN: WASD, fare, Space, C, sol tık, E fırlat, Shift, Q — Controls per role; Tab swaps in demo mode</summary>
    public class YerelGirdi : MonoBehaviour
    {
        public static float Yaw { get; private set; } = 90f;
        public static float Pitch { get; private set; } = 10f;
        public static bool ImlecSerbest { get; private set; }
        /// <summary>Ekranın ana görüntüsü hangi karakterin (sunumda Tab ile değişir) — Which character this screen shows (Tab in demo mode)</summary>
        public static Rol AktifRol { get; private set; } = Rol.Yok;
        /// <summary>Fırlatma şarjı 0–1 (arayüz için); basılı değilse -1 — Throw charge 0–1 for the UI, -1 when not held</summary>
        public static float FirlatmaSarji { get; private set; } = -1f;

        float sonKafaGonderim, sonBedenGonderim, sonBakisGonderim;
        bool durdurdum, fotoDurdu;

        public static void Devam() { ImlecSerbest = false; }
        float sonKafaYatay;
        Vector2 sonBedenGirdi;
        bool sonKosu;
        bool ciziyor;
        Vector2 cizimSon;
        float eBasmaZamani = -1f;

        /// <summary>Sunum modunda takas noktası: tek kişi öbür karaktere geçer — Demo-mode swap: single player switches character</summary>
        public static void RolDegistir()
        {
            if (AktifRol == Rol.Kafa) AktifRol = Rol.Beden;
            else if (AktifRol == Rol.Beden) AktifRol = Rol.Kafa;
        }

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
            var gp = Kumanda.G;

            bool oyunda = od != null && od.OyunAktif && gk != null && gk.IsSpawned;
            bool kafaBende = od != null && od.YerelOynar(Rol.Kafa);
            bool bedenBende = od != null && od.YerelOynar(Rol.Beden);

            Rol onceki = AktifRol;
            if (kafaBende && bedenBende)
            {
                if (AktifRol != Rol.Kafa && AktifRol != Rol.Beden) AktifRol = Rol.Kafa;
                if (((kb != null && kb.tabKey.wasPressedThisFrame) || (gp != null && gp.selectButton.wasPressedThisFrame)) && oyunda && !FotoModu.Aktif)
                    AktifRol = AktifRol == Rol.Kafa ? Rol.Beden : Rol.Kafa;
            }
            else AktifRol = kafaBende ? Rol.Kafa : bedenBende ? Rol.Beden : Rol.Yok;

            if (onceki != AktifRol && gk != null && gk.IsSpawned && oyunda)
            {
                // Bıraktığımız karakter yerinde dursun — The character we leave should stop in place
                if (onceki == Rol.Kafa) { gk.KafaEksenRpc(0f); sonKafaYatay = 0f; ciziyor = false; }
                if (onceki == Rol.Beden) { gk.BedenEksenRpc(Vector2.zero, false); sonBedenGirdi = Vector2.zero; eBasmaZamani = -1f; }
            }

            // Esc: duraklatma menüsü (imleç serbest, karakter durur) — Esc: pause menu
            if (((kb != null && kb.escapeKey.wasPressedThisFrame) || (gp != null && gp.startButton.wasPressedThisFrame)) && oyunda
                && !FotoModu.Aktif && FotoModu.KapanisKaresi != Time.frameCount) ImlecSerbest = !ImlecSerbest;
            if (ImlecSerbest && !durdurdum && gk != null && gk.IsSpawned && oyunda)
            {
                durdurdum = true;
                if (AktifRol == Rol.Kafa) { gk.KafaEksenRpc(0f); sonKafaYatay = 0f; ciziyor = false; }
                if (AktifRol == Rol.Beden) { gk.BedenEksenRpc(Vector2.zero, false); sonBedenGirdi = Vector2.zero; eBasmaZamani = -1f; }
            }
            if (!ImlecSerbest) durdurdum = false;
            if (!oyunda) { ImlecSerbest = false; eBasmaZamani = -1f; }
            // Fotoğraf modu: karakter yerinde bekler, girdi kameraya gider — Photo mode: character waits, input drives the camera
            if (FotoModu.Aktif)
            {
                if (!fotoDurdu && gk != null && gk.IsSpawned && oyunda)
                {
                    if (AktifRol == Rol.Kafa) { gk.KafaEksenRpc(0f); sonKafaYatay = 0f; ciziyor = false; }
                    if (AktifRol == Rol.Beden) { gk.BedenEksenRpc(Vector2.zero, false); sonBedenGirdi = Vector2.zero; eBasmaZamani = -1f; }
                }
                fotoDurdu = true;
                ImleciAyarla(oyunda);
                FirlatmaSarji = -1f;
                return;
            }
            fotoDurdu = false;
            ImleciAyarla(oyunda);
            FirlatmaSarji = eBasmaZamani >= 0f ? Mathf.Clamp01(Time.unscaledTime - eBasmaZamani) : -1f;

            if (!oyunda || ImlecSerbest || AktifRol == Rol.Yok || kb == null || fare == null) return;

            if (AktifRol == Rol.Kafa) KafaGirdisi(kb, fare, gk);
            else BedenGirdisi(kb, fare, gk);

            if (Tuslar.Basildi(kb, Eylem.KutuSifirla) || (gp != null && gp.rightStickButton.wasPressedThisFrame)) gk.KutulariSifirlaRpc();

            // Hızlı mesajlar: 1 Bekle, 2 Buraya gel, 3 Tamam, 4 Şimdi — Quick messages: Wait, Come here, OK, Now
            if (od != null)
            {
                int hm = kb.digit1Key.wasPressedThisFrame ? 0 : kb.digit2Key.wasPressedThisFrame ? 1 : kb.digit3Key.wasPressedThisFrame ? 2 : kb.digit4Key.wasPressedThisFrame ? 3 : -1;
                // Kumanda yön tuşları: ↑ Bekle · → Buraya gel · ↓ Tamam · ← Şimdi; LT basılıyken ifade — Gamepad d-pad quick messages; with LT held: emotes
                bool lt = gp != null && gp.leftTrigger.isPressed;
                int dp = gp == null ? -1 : gp.dpad.up.wasPressedThisFrame ? 0 : gp.dpad.right.wasPressedThisFrame ? 1 : gp.dpad.down.wasPressedThisFrame ? 2 : gp.dpad.left.wasPressedThisFrame ? 3 : -1;
                if (hm < 0 && !lt) hm = dp;
                if (hm >= 0) { od.HizliMesajRpc((byte)hm); Basarim.Say("konuskan", 100); }
                // Duygu ifadeleri: 5 gül · 6 şaşır · 7 alkış · 8 kalp — Emotes: laugh, surprised, cheer, heart
                int ifd = kb.digit5Key.wasPressedThisFrame ? 0 : kb.digit6Key.wasPressedThisFrame ? 1 : kb.digit7Key.wasPressedThisFrame ? 2 : kb.digit8Key.wasPressedThisFrame ? 3 : -1;
                if (ifd < 0 && lt) ifd = dp;
                if (ifd >= 0) od.IfadeRpc((byte)ifd, (byte)AktifRol);
            }
        }

        // KAFA: sayfa — KAFA: page
        void KafaGirdisi(Keyboard kb, Mouse fare, GovdeKontrol gk)
        {
            float yatay = 0f;
            if (Tuslar.Basili(kb, Eylem.KafaSag) || kb.rightArrowKey.isPressed) yatay += 1f;
            if (Tuslar.Basili(kb, Eylem.KafaSol) || kb.leftArrowKey.isPressed) yatay -= 1f;
            var gp = Kumanda.G;
            if (gp != null) yatay = Mathf.Clamp(yatay + Kumanda.Cubuk(gp.leftStick).x, -1f, 1f);
            // Sessiz bölüm: Shift (kumandada LB) basılıyken KAFA yarım hızla, sessizce yürür — quiet level: Shift (LB) makes KAFA sneak at half speed
            if (SessizBekci.Etkin && (Tuslar.Basili(kb, Eylem.BedenKos) || (gp != null && gp.leftShoulder.isPressed))) yatay *= 0.5f;
            if (Mathf.Abs(yatay - sonKafaYatay) < 0.05f) yatay = sonKafaYatay; // çubuk titremesiyle sürekli gönderme — don't resend on stick jitter
            if (yatay != sonKafaYatay || Time.unscaledTime - sonKafaGonderim > 0.1f)
            {
                sonKafaYatay = yatay;
                sonKafaGonderim = Time.unscaledTime;
                gk.KafaEksenRpc(yatay);
            }
            if (Tuslar.Basildi(kb, Eylem.KafaZipla) || kb.upArrowKey.wasPressedThisFrame ||
                (Tuslar.Al(Eylem.KafaZipla) == Key.Space && kb.wKey.wasPressedThisFrame) || // varsayılanda W de zıplatır — W also jumps with default keys
                (gp != null && gp.buttonSouth.wasPressedThisFrame))
                gk.KafaZiplaRpc();
            if (Tuslar.Basildi(kb, Eylem.Isaret)) PingAt(Rol.Kafa, gk, false);
            if (gp != null && gp.buttonNorth.wasPressedThisFrame) PingAt(Rol.Kafa, gk, true); // Y: imlecin olduğu yere — Y: ping at cursor
            if (!ImlecSerbest)
            {
                if (fare.rightButton.wasPressedThisFrame) PingAt(Rol.Kafa, gk, true);
                Ciz(fare, gk);
            }
        }

        /// <summary>Sol tıkla sürükleyerek çizer; parçalar sunucuya gider — Drag to draw; segments sent to server</summary>
        void Ciz(Mouse fare, GovdeKontrol gk)
        {
            if (!Imlec2D(fare, out Vector2 nokta)) return;

            var gp = Kumanda.G;
            bool bas = fare.leftButton.wasPressedThisFrame || (gp != null && gp.rightTrigger.wasPressedThisFrame);
            bool basili = fare.leftButton.isPressed || Kumanda.RT;
            if (bas) { ciziyor = true; cizimSon = nokta; }
            if (!basili) { ciziyor = false; return; }
            if (!ciziyor) return;

            float boy = Vector2.Distance(cizimSon, nokta);
            if (boy < 0.6f) return;
            if (boy > GovdeKontrol.CizgiMaxParca)
            {
                nokta = cizimSon + (nokta - cizimSon).normalized * GovdeKontrol.CizgiMaxParca;
                boy = GovdeKontrol.CizgiMaxParca;
            }
            if (gk.Murekkep.Value < boy) return;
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

        // BEDEN: oda — BEDEN: room
        void BedenGirdisi(Keyboard kb, Mouse fare, GovdeKontrol gk)
        {
            if (!ImlecSerbest)
            {
                Vector2 d = fare.delta.ReadValue() * Ayarlar.Fare;
                var gpb = Kumanda.G;
                if (gpb != null) d += Kumanda.Cubuk(gpb.rightStick) * Kumanda.BakisHizi * Time.unscaledDeltaTime * (Ayarlar.Fare / 0.12f);
                Yaw += d.x;
                Pitch = Mathf.Clamp(Pitch - d.y, -60f, 70f);
            }
            if (Time.unscaledTime - sonBakisGonderim > 1f / 30f)
            {
                sonBakisGonderim = Time.unscaledTime;
                gk.BedenBakisRpc(Yaw, Pitch);
            }

            Vector2 g = Vector2.zero;
            if (Tuslar.Basili(kb, Eylem.BedenIleri)) g.y += 1f;
            if (Tuslar.Basili(kb, Eylem.BedenGeri)) g.y -= 1f;
            if (Tuslar.Basili(kb, Eylem.BedenSag)) g.x += 1f;
            if (Tuslar.Basili(kb, Eylem.BedenSol)) g.x -= 1f;
            bool kosu = Tuslar.Basili(kb, Eylem.BedenKos);
            var gp = Kumanda.G;
            if (gp != null)
            {
                g = Vector2.ClampMagnitude(g + Kumanda.Cubuk(gp.leftStick), 1f);
                kosu |= gp.leftShoulder.isPressed || gp.leftStickButton.isPressed;
            }
            if ((g - sonBedenGirdi).sqrMagnitude > 0.0025f || kosu != sonKosu || Time.unscaledTime - sonBedenGonderim > 0.1f)
            {
                sonBedenGirdi = g;
                sonKosu = kosu;
                sonBedenGonderim = Time.unscaledTime;
                gk.BedenEksenRpc(g, kosu);
            }

            bool gA = gp != null && gp.buttonSouth.wasPressedThisFrame, gB = gp != null && gp.buttonEast.wasPressedThisFrame;
            bool gX = gp != null && gp.buttonWest.wasPressedThisFrame, gY = gp != null && gp.buttonNorth.wasPressedThisFrame;
            if (Tuslar.Basildi(kb, Eylem.BedenZipla) || gA) gk.BedenZiplaRpc();
            if (Tuslar.Basildi(kb, Eylem.BedenEgil) || gB) gk.BedenEgilRpc();
            if (Tuslar.Basildi(kb, Eylem.BedenSabitle) || gX) gk.BedenSabitleRpc();
            if (Tuslar.Basildi(kb, Eylem.Isaret) || gY) PingAt(Rol.Beden, gk, false);
            if (!ImlecSerbest && gp != null && gp.rightShoulder.wasPressedThisFrame) gk.BedenTutRpc(true, Erisim.TekBasisFirlat); // Kumandada RB musluğu da açar — On gamepad RB also works the tap
            if (!ImlecSerbest && fare.leftButton.wasPressedThisFrame) gk.BedenTutRpc(true, Erisim.TekBasisFirlat); // Fare: kutu, musluk, tıpa, müzik kutusu — Mouse: boxes, tap, plug, music box
            // Müzik kutusu: tuş bırakılınca kol durur (tek basış modunda ikinci basış durdurur) — Music box: crank stops on release (one-press mode: second press stops)
            if (!Erisim.TekBasisFirlat && (fare.leftButton.wasReleasedThisFrame || (gp != null && gp.rightShoulder.wasReleasedThisFrame))) gk.BedenSolBirakRpc();
            if (!ImlecSerbest && fare.rightButton.wasPressedThisFrame) PingAt(Rol.Beden, gk, true);

            // E veya RT basılı tut: ne kadar uzun, o kadar güçlü fırlatma — Hold E/RT longer for a stronger throw
            // Erişim+ tek basış: ilk basış gücü doldurur, ikinci basış fırlatır — Access+ one-press: first press charges, second throws
            bool firlatBas = Tuslar.Basildi(kb, Eylem.BedenFirlat) || (gp != null && gp.rightTrigger.wasPressedThisFrame);
            bool firlatBirak = Tuslar.Birakildi(kb, Eylem.BedenFirlat) || (gp != null && gp.rightTrigger.wasReleasedThisFrame);
            bool firlat;
            if (Erisim.TekBasisFirlat)
            {
                firlat = firlatBas && eBasmaZamani >= 0f;
                if (firlatBas && !firlat) eBasmaZamani = Time.unscaledTime;
            }
            else
            {
                if (firlatBas) eBasmaZamani = Time.unscaledTime;
                firlat = firlatBirak && eBasmaZamani >= 0f;
            }
            if (firlat)
            {
                float sure = Time.unscaledTime - eBasmaZamani;
                gk.BedenFirlatRpc(0.45f + Mathf.Clamp01(sure) * 1.05f);
                eBasmaZamani = -1f;
            }
        }

        static void ImleciAyarla(bool oyunda)
        {
            // BEDEN'de fare kamerayı çevirir (kilitli), KAFA'da imleç kalemdir (serbest) — Mouse locked for BEDEN camera, free cursor for KAFA pen
            bool kilitli = oyunda && !Arayuz.BolumSonuAcik && (FotoModu.Aktif || (!ImlecSerbest && AktifRol == Rol.Beden));
            Cursor.lockState = kilitli ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !kilitli;
        }

        /// <summary>Ping: KAFA imlece ya da karakterin üstüne, BEDEN nişangâha — Ping: KAFA at cursor/self, BEDEN at crosshair</summary>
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
            Basarim.Say("konuskan", 100);
        }
    }
}
