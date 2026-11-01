using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    static class Sunucu
    {
        public static bool Mi => NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
    }
}
