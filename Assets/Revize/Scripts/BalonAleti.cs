// ============================================================================
// Kafa Nereye Biz Oraya · BalonAleti.cs
// Mekanik: Odadaki pompanın tıklanan parçası (#40). Unity bileşeni dosya adıyla aynı olmalı, o
//          yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Odadaki pompanın tıklanan parçası (#40). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the room pump (#40). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Balon pompası (BEDEN sol tık basılı: pompala) — Balloon pump (BEDEN holds left click to pump)</summary>
    public class BalonAleti : MonoBehaviour
    {
        public BalonAlani Alan;

        public static BalonAleti Bul(Collider c) => c != null ? c.GetComponentInParent<BalonAleti>() : null;
    }
}
