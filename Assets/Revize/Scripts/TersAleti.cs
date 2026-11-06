// Şövaledeki defterin tıklanan parçası (#35). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the easel notebook (#35). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Şövale ve defter (BEDEN sol tık: defteri çevir) — Easel and notebook (BEDEN left click flips it)</summary>
    public class TersAleti : MonoBehaviour
    {
        public TersAlani Alan;

        public static TersAleti Bul(Collider c) => c != null ? c.GetComponentInParent<TersAleti>() : null;
    }
}
