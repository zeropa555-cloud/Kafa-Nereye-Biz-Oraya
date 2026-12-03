// ============================================================================
// Kafa Nereye Biz Oraya · GolgePlatform.cs
// Mekanik: Gölge platformunun hızını tutar ki üstündeki 2D karakter onunla birlikte taşınsın.
// Neden:   Hareketli gölge platformda KAFA'nın kaymaması için.
// ============================================================================

// Gölge platformunun hızını tutar ki üstündeki 2D karakter onunla birlikte taşınsın.
// Stores the shadow platform's velocity so the 2D character standing on it moves along.

using UnityEngine;

namespace KafaNereye
{
    /// <summary>Gölge platformunun hızı (üstündeki karakter taşınsın) — Shadow platform velocity for carrying riders</summary>
    public class GolgePlatform : MonoBehaviour
    {
        public Vector2 Hiz;
    }
}
