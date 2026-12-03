// ============================================================================
// Kafa Nereye Biz Oraya · KarAleti.cs
// Mekanik: Kar küresi bölümünün tıklanan eşyası (#43): kar küresi (salla) ya da sıcak masa lambası
//          (kapat / aç). Unity bileşeni dosya adıyla aynı olmalı.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Kar küresi bölümünün tıklanan eşyası (#43): kar küresi (salla) ya da sıcak masa lambası (kapat / aç). Unity bileşeni dosya adıyla aynı olmalı.
// Clickable item of the snow globe level (#43): the snow globe (shake) or the hot desk lamp (off / on). A Unity component must match its file name.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Kar küresi ya da masa lambası (BEDEN sol tık) — Snow globe or desk lamp (BEDEN left-click)</summary>
    public class KarAleti : MonoBehaviour
    {
        public enum Tur { Kure = 0, Lamba = 1 }

        public KarAlani Alan;
        public Tur Cesit;

        public static KarAleti Bul(Collider c) => c != null ? c.GetComponentInParent<KarAleti>() : null;
    }
}
