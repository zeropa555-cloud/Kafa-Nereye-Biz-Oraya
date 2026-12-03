// ============================================================================
// Kafa Nereye Biz Oraya · DominoAleti.cs
// Mekanik: Odadaki tek bir domino taşı (#38). Unity bileşeni dosya adıyla aynı olmalı, o yüzden
//          ayrı dosyada.
// Neden:   Unity her bileşeni dosya adıyla aynı ayrı bir dosyada istiyor; tıklama noktası bulmaca
//          mantığından ayrı tutuldu.
// ============================================================================

// Odadaki tek bir domino taşı (#38). Unity bileşeni dosya adıyla aynı olmalı, o yüzden ayrı dosyada.
// A single domino tile in the room (#38). A Unity component must match its file name, so it lives in its own file.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Domino taşı (BEDEN sol tık: düşmüşse dik, değilse zinciri it) — Domino tile (BEDEN left click: stand it up if fallen, else push the chain)</summary>
    public class DominoAleti : MonoBehaviour
    {
        public DominoAlani Alan;
        public int Sira;

        public static DominoAleti Bul(Collider c) => c != null ? c.GetComponentInParent<DominoAleti>() : null;
    }
}
