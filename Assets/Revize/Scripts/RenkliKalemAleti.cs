// ============================================================================
// Kafa Nereye Biz Oraya · RenkliKalemAleti.cs
// Mekanik: Kalemlikteki tıklanan renkli kalem (#36). Unity bileşeni dosya adıyla aynı olmalı, o
//          yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Kalemlikteki tıklanan renkli kalem (#36). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable coloured pen in the holder (#36). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Renkli kalem (BEDEN sol tık: bu mürekkebi seç) — Coloured pen (BEDEN left click: pick this ink)</summary>
    public class RenkliKalemAleti : MonoBehaviour
    {
        public RenkliKalemAlani Alan;
        public MurekkepTuru Tur;

        public static RenkliKalemAleti Bul(Collider c) => c != null ? c.GetComponentInParent<RenkliKalemAleti>() : null;
    }
}
