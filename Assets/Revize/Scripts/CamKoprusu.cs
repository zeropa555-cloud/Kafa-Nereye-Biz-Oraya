// ============================================================================
// Kafa Nereye Biz Oraya · CamKoprusu.cs
// Mekanik: Cam köprü bulmacası: her sırada biri sahte iki cam; sahteleri Beden görür, Kafa
//          bakışıyla yön seçer.
// Neden:   Bilgiyi biri görüp diğeri uygulasın: iletişim bulmacası.
// ============================================================================

// Cam köprü bulmacası: her sırada biri sahte iki cam; sahteleri Beden görür, Kafa bakışıyla yön seçer.
// Glass bridge puzzle: two panes per row, one fake; Beden sees the fakes, Kafa picks a side by looking.

using Unity.Netcode;
using UnityEngine;

namespace KafaNereye
{
    public class CamKoprusu : NetworkBehaviour
    {
        public CamParca[] Parcalar; // index = sira * 2 + taraf (0: sol, 1: sağ) — index = row * 2 + side (0: left, 1: right)
        /// <summary>Atölye: sahte camları rastgele değil bölümü kuran belirler (Sahte'nin i. biti) — Workshop: fakes set by the level author</summary>
        public bool SabitMaske;

        public readonly NetworkVariable<int> Sahte = new NetworkVariable<int>(0); // Bit sıra: 1 ise sağ sahte — Bit per row: 1 means right is fake
        public readonly NetworkVariable<int> Kirik = new NetworkVariable<int>(0); // Bit index — Bit per pane index

        public override void OnNetworkSpawn()
        {
            Sahte.OnValueChanged += (_, __) => Uygula();
            Kirik.OnValueChanged += (_, __) => Uygula();
            if (IsServer) Karistir();
            Uygula();
        }

        bool SahteMi(int index)
        {
            if (SabitMaske) return ((Sahte.Value >> index) & 1) == 1;
            int sira = index / 2, taraf = index % 2;
            return ((Sahte.Value >> sira) & 1) == taraf;
        }

        public void Karistir()
        {
            if (!IsServer) return;
            if (SabitMaske) { Kirik.Value = 0; return; }
            int sira = Parcalar.Length / 2;
            int maske = 0;
            for (int i = 0; i < sira; i++) if (Random.value > 0.5f) maske |= 1 << i;
            Sahte.Value = maske;
            Kirik.Value = 0;
        }

        public void Basildi(int index)
        {
            if (!IsServer || !SahteMi(index)) return;
            if ((Kirik.Value & (1 << index)) != 0) return;
            Kirik.Value |= 1 << index;
            SesYonetici.Herkese(Ses.CamKirildi);
        }

        /// <summary>Atölye (sunucu): sahte camların maskesi — Workshop (server): fake pane mask</summary>
        public void SahteAyarla(int maske)
        {
            if (!IsServer) return;
            Sahte.Value = maske;
            Kirik.Value = 0;
        }

        public void Uygula()
        {
            if (Parcalar == null) return;
            for (int i = 0; i < Parcalar.Length; i++)
            {
                var p = Parcalar[i];
                if (p == null) continue;
                bool kirik = (Kirik.Value & (1 << i)) != 0;
                foreach (var r in p.GetComponentsInChildren<Renderer>()) r.enabled = !kirik;
                foreach (var c in p.GetComponents<Collider>()) c.enabled = !kirik;
                if (p.Catlak != null) p.Catlak.SetActive(!kirik && SahteMi(i));
            }
        }
    }
}
