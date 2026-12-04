using System.Collections.Generic;

namespace TheSending.Core
{
    // Barang di tangan kanan. Status hanya di Runtime (tidak disimpan). null = tangan kosong.
    public class Genggaman
    {
        static readonly string[] Bisa =
        {
            Inventaris.Linggis, Inventaris.Tang, Inventaris.Pacul, Inventaris.Galah, Inventaris.Pengait,
            Inventaris.TaliTambang, Inventaris.KunciGudang, Inventaris.KunciLaci, Inventaris.TehHangat, Inventaris.SisaMakanan,
        };

        public string Dipegang { get; private set; }

        public static bool BisaDipegang(string id) => System.Array.IndexOf(Bisa, id) >= 0;

        public static IReadOnlyList<string> Slot(GameState s)
        {
            var hasil = new List<string>();
            foreach (var b in s.Barang)
                if (BisaDipegang(b)) hasil.Add(b);
            return hasil;
        }

        // Panggil lagi bila barang bisa hilang (Inventaris.Hapus tidak mengumumkan).
        public void Periksa(GameState s)
        {
            if (Dipegang != null && !Inventaris.Punya(s, Dipegang)) Dipegang = null;
        }

        public void Gulir(GameState s, int arah)
        {
            Periksa(s);
            var slot = Slot(s);
            int n = slot.Count + 1;                      // +1 = tangan kosong (posisi 0)
            int pos = Dipegang == null ? 0 : ((List<string>)slot).IndexOf(Dipegang) + 1;
            pos = ((pos + (arah >= 0 ? 1 : -1)) % n + n) % n;
            Dipegang = pos == 0 ? null : slot[pos - 1];
        }

        public void BarangBaru(GameState s, string id)
        {
            if (BisaDipegang(id) && Inventaris.Punya(s, id)) Dipegang = id;
        }
    }
}
