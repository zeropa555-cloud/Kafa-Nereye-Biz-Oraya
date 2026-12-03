// ============================================================================
// Kafa Nereye Biz Oraya · PencereAleti.cs
// Mekanik: Çatı penceresinin tıklanan kolu (#47). Unity bileşeni dosya adıyla aynı olmalı, o yüzden
//          ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Çatı penceresinin tıklanan kolu (#47). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable crank of the skylight (#47). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Pencere kolu (BEDEN sol tık basılı: çevirir, her basış yön değiştirir) — Window crank (BEDEN holds left click to turn; each press flips direction)</summary>
    public class PencereAleti : MonoBehaviour
    {
        public PencereAlani Alan;

        public static PencereAleti Bul(Collider c) => c != null ? c.GetComponentInParent<PencereAleti>() : null;
    }
}
