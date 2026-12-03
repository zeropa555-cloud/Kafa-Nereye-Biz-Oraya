// ============================================================================
// Kafa Nereye Biz Oraya · Kumanda.cs
// Mekanik: Xbox/PlayStation kumandasıyla KAFA ve BEDEN'i oynatır; menülerde kumandayla oynayan
//          sanal bir imleç sağlar.
// Neden:   Oyunu kumandayla ve Steam Deck'te oynanabilir yapmak için.
// ============================================================================

// Xbox/PlayStation kumandasıyla KAFA ve BEDEN'i oynatır; menülerde kumandayla oynayan sanal bir imleç sağlar.
// Lets KAFA and BEDEN be played with an Xbox/PlayStation gamepad and provides a gamepad-driven virtual cursor for menus.

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace KafaNereye
{
    /// <summary>KAFA: RT çiz, sağ çubuk imleç · BEDEN: RB tut, RT fırlat, X sabitle, LB koş · Y ping, Start duraklat — Gamepad bindings</summary>
    public static class Kumanda
    {
        public const float Olu = 0.2f;
        public const float BakisHizi = 220f;    // Tam itişte derece/sn, fare hassasiyetiyle ölçeklenir — Deg/sec at full tilt, scaled by mouse sensitivity

        public static Gamepad G => Gamepad.current;
        public static bool Var => Gamepad.current != null;

        /// <summary>Son girdi kumanda mı? Arayüz tuş listesi buna göre — Was the last input a gamepad? UI hints follow it</summary>
        public static bool SonKumanda { get; private set; }

        public static void SonGirdiyiGuncelle()
        {
            var g = G;
            if (g != null && (g.leftStick.ReadValue().sqrMagnitude > 0.25f || g.rightStick.ReadValue().sqrMagnitude > 0.25f ||
                              g.buttonSouth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame || g.startButton.wasPressedThisFrame ||
                              g.rightTrigger.wasPressedThisFrame))
                SonKumanda = true;
            var kb = Keyboard.current; var m = Mouse.current;
            if ((kb != null && kb.anyKey.wasPressedThisFrame) || (m != null && (m.delta.ReadValue().sqrMagnitude > 4f || m.leftButton.wasPressedThisFrame)))
                SonKumanda = false;
        }

        public static Vector2 Cubuk(UnityEngine.InputSystem.Controls.StickControl c)
        {
            var v = c.ReadValue();
            float b = v.magnitude;
            if (b < Olu) return Vector2.zero;
            return v / b * Mathf.InverseLerp(Olu, 1f, b);
        }

        /// <summary>Hikâye/bitiş/intro geçişi için 'bir tuşa bas': A, B ya da Start — 'Press any button' for skips</summary>
        public static bool GecBasildi()
        {
            var g = G;
            return g != null && (g.buttonSouth.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame || g.startButton.wasPressedThisFrame);
        }

        public static bool RT => G != null && G.rightTrigger.ReadValue() > 0.4f;
    }

    /// <summary>Kumandayla sanal imleç; gerçek fare taşınır (WarpCursorPosition), fare kodu aynen çalışır — Warps the real cursor so mouse code just works</summary>
    public class KumandaImlec : MonoBehaviour
    {
        public const float Hiz = 1400f; // Piksel/sn (1080p'de) — Pixels/sec at 1080p
        readonly List<RaycastResult> sonuc = new List<RaycastResult>();

        void Update()
        {
            Kumanda.SonGirdiyiGuncelle();
            var g = Kumanda.G;
            var m = Mouse.current;
            if (g == null || m == null) return;
            if (Cursor.lockState == CursorLockMode.Locked) return; // BEDEN oynarken imleç kilitli, bakış YerelGirdi'de — Locked while BEDEN plays; look is handled in YerelGirdi

            var od = OyunDurumu.I;
            bool oynuyor = od != null && od.OyunAktif && !YerelGirdi.ImlecSerbest && YerelGirdi.AktifRol != Rol.Yok && !od.AraSahnede;
            Vector2 c = oynuyor ? Kumanda.Cubuk(g.rightStick) : Kumanda.Cubuk(g.leftStick) + Kumanda.Cubuk(g.rightStick);
            if (c.sqrMagnitude > 0f)
            {
                float olcek = Screen.height / 1080f;
                Vector2 p = m.position.ReadValue() + c * Hiz * olcek * Time.unscaledDeltaTime;
                p.x = Mathf.Clamp(p.x, 0f, Screen.width - 1f);
                p.y = Mathf.Clamp(p.y, 0f, Screen.height - 1f);
                m.WarpCursorPosition(p);
            }
            if (oynuyor) return;

            var es = EventSystem.current;
            if (es == null) return;
            var ped = new PointerEventData(es) { position = m.position.ReadValue(), button = PointerEventData.InputButton.Left };
            sonuc.Clear();
            es.RaycastAll(ped, sonuc);
            if (sonuc.Count == 0) return;
            var hedef = sonuc[0].gameObject;

            if (g.buttonSouth.wasPressedThisFrame)
            {
                ped.pointerPressRaycast = sonuc[0];
                ped.pointerCurrentRaycast = sonuc[0];
                var tik = ExecuteEvents.GetEventHandler<IPointerClickHandler>(hedef);
                if (tik != null) ExecuteEvents.Execute(tik, ped, ExecuteEvents.pointerClickHandler);
                var giris = hedef.GetComponentInParent<InputField>();
                if (giris != null) { giris.Select(); giris.ActivateInputField(); }
            }

            var kay = hedef.GetComponentInParent<Slider>();
            if (kay != null)
            {
                float d = 0f;
                if (g.dpad.right.isPressed) d += 1f;
                if (g.dpad.left.isPressed) d -= 1f;
                if (d != 0f) kay.value = Mathf.Clamp(kay.value + d * 0.6f * Time.unscaledDeltaTime * (kay.maxValue - kay.minValue), kay.minValue, kay.maxValue);
            }
        }
    }
}
