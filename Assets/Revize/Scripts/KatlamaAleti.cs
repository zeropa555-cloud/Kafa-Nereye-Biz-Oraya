// ============================================================================
// Kafa Nereye Biz Oraya · KatlamaAleti.cs
// Mekanik: Odadaki katlama kitabının tıklanan parçası (#41). Unity bileşeni dosya adıyla aynı
//          olmalı, o yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Odadaki katlama kitabının tıklanan parçası (#41). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the room's folding book (#41). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Katlama kitabı (BEDEN sol tık: sayfayı katla / aç) — Folding book (BEDEN left-click: fold / unfold the page)</summary>
    public class KatlamaAleti : MonoBehaviour
    {
        public KatlamaAlani Alan;

        public static KatlamaAleti Bul(Collider c) => c != null ? c.GetComponentInParent<KatlamaAleti>() : null;
    }
}
