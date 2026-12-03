// ============================================================================
// Kafa Nereye Biz Oraya · SapanAleti.cs
// Mekanik: Odadaki dev sapanın tıklanan parçası (#37). Unity bileşeni dosya adıyla aynı olmalı, o
//          yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Odadaki dev sapanın tıklanan parçası (#37). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the giant room slingshot (#37). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Sapan (BEDEN sol tık basılı: ger, bırak: at) — Slingshot (BEDEN holds left click to pull, lets go to fire)</summary>
    public class SapanAleti : MonoBehaviour
    {
        public SapanAlani Alan;

        public static SapanAleti Bul(Collider c) => c != null ? c.GetComponentInParent<SapanAleti>() : null;
    }
}
