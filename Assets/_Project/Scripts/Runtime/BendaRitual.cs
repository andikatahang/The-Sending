using UnityEngine;

namespace TheSending.Runtime
{
    // Anglo Ritual Penangkal (K65): prompt dan langkah mengikuti barang yang dipegang; alurnya di RitualDapur.
    // Benda di meja (garam, kelor, korek, bambu) memakai komponen ini juga tetapi dimatikan di scene (hanya visual).
    public class BendaRitual : Interaktif
    {
        [SerializeField] RitualDapur dapur;

        public override string Prompt => dapur != null ? dapur.PromptAnglo(base.Prompt) : base.Prompt;

        public override bool BisaDiinteraksi =>
            GameManager.Instance != null && GameManager.Instance.State.MalamKe >= 3 && dapur != null && dapur.AngloAktif;

        public override void Interaksi() => dapur.PakaiAnglo();
    }
}
