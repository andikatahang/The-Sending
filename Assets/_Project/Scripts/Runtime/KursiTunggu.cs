using TheSending.Core;
using UnityEngine;

namespace TheSending.Runtime
{
    // Malam 1, setelah foto paku: kursi samping ranjang Ibu menjadi tujuan IstirahatKursi (tidak ada lagi menunggu jam).
    public class KursiTunggu : Interaktif
    {
        [SerializeField] KartuTeks kartu;

        // Malam 1, setelah foto paku: kursi menjadi tujuan IstirahatKursi (AlurMalam1 lalu menutup malam).
        // Dibuka AlurMalam1 setelah dialog penutup dan layar hitam.
        public bool IstirahatDibuka { get; set; }

        bool SiapIstirahat(GameState s) =>
            IstirahatDibuka && s.MalamKe == 1 && TujuanMalam.Sudah(s, TujuanMalam.PotretPaku) && !TujuanMalam.Sudah(s, TujuanMalam.IstirahatKursi);

        public override bool BisaDiinteraksi =>
            GameManager.Instance != null && !kartu.Tampil && SiapIstirahat(GameManager.Instance.State);

        public override string Prompt => "Istirahat di kursi";

        public override void Interaksi() =>
            TujuanMalam.Selesaikan(GameManager.Instance.State, TujuanMalam.IstirahatKursi);
    }
}
