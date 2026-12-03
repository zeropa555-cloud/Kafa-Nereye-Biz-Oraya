// ============================================================================
// Kafa Nereye Biz Oraya · RolIpucu.cs
// Mekanik: Bir ipucunu sadece belirli roldeki oyuncunun ekranında gösterir.
// Neden:   Her rolün sadece kendine ait bilgiyi görmesi; iletişimi zorunlu kılmak için.
// ============================================================================

// Bir ipucunu sadece belirli roldeki oyuncunun ekranında gösterir.
// Shows a clue only on the screen of the player with a given role.

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    public class RolIpucu : MonoBehaviour
    {
        public Rol GorenRol = Rol.Beden;
        Renderer[] rendererlar;

        void Awake() { rendererlar = GetComponentsInChildren<Renderer>(true); }

        void LateUpdate()
        {
            // Atölyede düzenlerken herkes her şeyi görür — In workshop edit mode everyone sees everything
            bool gorunur = AtolyeArayuz.Duzenleniyor || (OyunDurumu.I != null && OyunDurumu.I.YerelOynar(GorenRol));
            foreach (var r in rendererlar) if (r) r.enabled = gorunur;
        }
    }
}
