// ============================================================================
// Kafa Nereye Biz Oraya · Sunucu.cs
// Mekanik: Bu bilgisayarın sunucu (oda kurucu) olup olmadığını söyleyen kısa yardımcı.
// Neden:   Sunucu kontrolünü her yerde tek satırla yapmak için.
// ============================================================================

// Bu bilgisayarın sunucu (oda kurucu) olup olmadığını söyleyen kısa yardımcı.
// Small helper that tells whether this PC is the server (host).

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    static class Sunucu
    {
        public static bool Mi => NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
    }
}
