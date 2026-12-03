// ============================================================================
// Kafa Nereye Biz Oraya · MakaraAleti.cs
// Mekanik: Odadaki ip makarasının tıklanan parçası (#47). Unity bileşeni dosya adıyla aynı olmalı,
//          o yüzden ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Odadaki ip makarasının tıklanan parçası (#47). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// Clickable part of the room's rope reel (#47). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>İp makarası (BEDEN sol tık basılı: sarar) — Rope reel (BEDEN holds left click to wind)</summary>
    public class MakaraAleti : MonoBehaviour
    {
        public MakaraAlani Alan;

        public static MakaraAleti Bul(Collider c) => c != null ? c.GetComponentInParent<MakaraAleti>() : null;
    }
}
