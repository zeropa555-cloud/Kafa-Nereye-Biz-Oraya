// ============================================================================
// Kafa Nereye Biz Oraya · Kaynaklar.cs
// Mekanik: Oyun çalışırken gereken materyalleri tutar; sahne kurucu bunları atar.
// Neden:   Çalışma anında gereken materyalleri sahne kurucu üzerinden bağlamak için.
// ============================================================================

// Oyun çalışırken gereken materyalleri tutar; sahne kurucu bunları atar.
// Holds materials needed at runtime; the scene builder assigns them.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Çalışma anında lazım olan materyaller (sahne kurucu atar) — Runtime materials, set by the scene builder</summary>
    public class Kaynaklar : MonoBehaviour
    {
        public static Kaynaklar I { get; private set; }
        public Material KafaPing;
        public Material BedenPing;
        public Material Kalem;
        public Material Golge;
        public Material Sabit;
        public Material Onizleme;

        void Awake() { I = this; }
    }
}
