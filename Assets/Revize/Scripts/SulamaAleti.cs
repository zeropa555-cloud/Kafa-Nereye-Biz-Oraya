// ============================================================================
// Kafa Nereye Biz Oraya · SulamaAleti.cs
// Mekanik: Sulama bölümünün tıklanan parçaları (#49): fasulye tarhları (kovayla sol tık: dök),
//          hortum makarası (kovayı doldur) ve yere bırakılan kova.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Sulama bölümünün tıklanan parçaları (#49): fasulye tarhları (No 0-3, elde kovayla sol tık: dök), hortum makarası
// (No -1, elde kovayla sol tık: doldur) ve yerdeki sulama kovası (No -2, sol tık: eline al).
// Unity bileşeni dosya adıyla aynı olmalı.
// Clickable parts of the watering level (#49): bean beds (No 0-3, left-click with the can: pour), the hose reel
// (No -1, left-click with the can: refill) and the watering can on the ground (No -2, left-click: pick it up).
// A Unity component must match its file name.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Tarh, hortum makarası ya da kova (BEDEN sol tık) — Bed, hose reel or can (BEDEN left-click)</summary>
    public class SulamaAleti : MonoBehaviour
    {
        public SulamaAlani Alan;
        public int No;   // 0-3 tarh, -1 hortum, -2 kova — 0-3 bed, -1 hose, -2 can

        public static SulamaAleti Bul(Collider c) => c != null ? c.GetComponentInParent<SulamaAleti>() : null;
    }
}
