using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Ibu di ranjang. E memberi obat pada jendela obat (desain 4.4); di luar jendela hanya memberi tahu pemain.
    public class PemberiObat : Interaktif
    {
        [SerializeField] Hud hud;
        [SerializeField] PanelDialog panel;
        [SerializeField] DataDialog dialogSetelahObat;

        // Sutradara bisa mengambil alih E pada Ibu (Malam 1 setelah adegan 23.00). Mengembalikan true jika ditangani.
        public System.Func<bool> Sela { get; set; }

        public override string Prompt => "Beri obat Ibu";

        public override bool BisaDiinteraksi
        {
            get
            {
                var gm = GameManager.Instance;
                return gm != null && gm.State.MalamKe >= 1 && Inventaris.Punya(gm.State, Inventaris.ObatIbu);
            }
        }

        public override void Interaksi()
        {
            if (Sela != null && Sela()) return;
            var s = GameManager.Instance.State;
            if (KondisiIbu.BeriObat(s))
            {
                Beri("Ibu meminum obat dan oralit.");
                if (panel != null && dialogSetelahObat != null) panel.Mulai(dialogSetelahObat);
                return;
            }
            float mulai = JamGim.MulaiJendelaObat(s.MalamKe);
            string pikir = s.ObatSudahDiberikan ? "Obat Ibu malam ini sudah kuberikan."
                : s.MenitGim < mulai ? (s.MalamKe == 6 ? "Nanti saja, ada keributan di luar." : "Belum waktunya. Aku beri obatnya setelah urusanku beres.")
                : "Jam obat Ibu sudah lewat.";
            if (hud != null) hud.Pikir(pikir);
        }

        void Beri(string pesan)
        {
            if (hud != null) hud.Tampilkan(pesan);
        }
    }
}
