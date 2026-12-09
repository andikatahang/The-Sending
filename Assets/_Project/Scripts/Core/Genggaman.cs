using System.Collections.Generic;

namespace TheSending.Core
{
    // Hotbar 5 kotak (K65): kotak 0 = tangan kosong, kotak 1..4 = GameState.Hotbar (disimpan).
    // Kotak yang dipilih hanya di Runtime (tidak disimpan). Dipegang null = tangan kosong.
    public class Genggaman
    {
        public const int JumlahKotak = 5;

        static readonly string[] Bisa =
        {
            Inventaris.Linggis, Inventaris.Tang, Inventaris.Pacul, Inventaris.Galah, Inventaris.Pengait,
            Inventaris.TaliTambang, Inventaris.KunciGudang, Inventaris.KunciLaci, Inventaris.TehHangat, Inventaris.SisaMakanan,
            Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.BambuKuning, Inventaris.Abu, Inventaris.MangkukMie,
            Inventaris.MediaM1, Inventaris.MediaM2, Inventaris.MediaM3, Inventaris.MediaM4,
            Inventaris.MediaM5, Inventaris.MediaM6, Inventaris.MediaM7,
        };

        public int Indeks { get; private set; }
        public string Dipegang { get; private set; }

        public static bool BisaDipegang(string id) => System.Array.IndexOf(Bisa, id) >= 0;

        // 5 entri: [0] = null (tangan kosong), [1..4] = s.Hotbar.
        public static IReadOnlyList<string> Slot(GameState s)
        {
            var hasil = new List<string>(JumlahKotak) { null };
            hasil.AddRange(s.Hotbar);
            return hasil;
        }

        // Taruh barang di kotak kosong pertama; kembalikan kotak (1..4) atau -1 bila penuh/tak bisa dipegang.
        // Dipanggil Inventaris.Tambah, jadi barang baru masuk hotbar walau tidak ada Runtime yang mendengar.
        public static int Taruh(GameState s, string id)
        {
            if (!BisaDipegang(id) || !Inventaris.Punya(s, id)) return -1;
            int ada = System.Array.IndexOf(s.Hotbar, id);
            if (ada >= 0) return ada + 1;
            int kosong = System.Array.IndexOf(s.Hotbar, null);
            if (kosong < 0) return -1;
            s.Hotbar[kosong] = id;
            return kosong + 1;
        }

        // Seperti Taruh; bila penuh, barang menggantikan kotak idDiganti (yang tetap di inventaris). -1 bila tetap tidak masuk.
        public static int TaruhGanti(GameState s, string id, string idDiganti)
        {
            int kotak = Taruh(s, id);
            if (kotak > 0 || idDiganti == null || !BisaDipegang(id) || !Inventaris.Punya(s, id)) return kotak;
            int i = System.Array.IndexOf(s.Hotbar, idDiganti);
            if (i < 0) return -1;
            s.Hotbar[i] = id;
            return i + 1;
        }

        // Taruh barang inventaris di kotak 1..4 (seret di panel inventaris). Bila sudah di kotak lain, bertukar tempat.
        // id null mengosongkan kotak. false = ditolak.
        public static bool Tukar(GameState s, int kotak, string id)
        {
            if (kotak < 1 || kotak >= JumlahKotak) return false;
            if (id != null && (!BisaDipegang(id) || !Inventaris.Punya(s, id))) return false;
            int i = kotak - 1;
            int asal = id == null ? -1 : System.Array.IndexOf(s.Hotbar, id);
            if (asal >= 0) s.Hotbar[asal] = s.Hotbar[i];
            s.Hotbar[i] = id;
            return true;
        }

        // Panggil tiap frame: kotak bisa berubah (Tukar, Inventaris.Hapus tidak mengumumkan). Barang dipegang hilang = tangan kosong.
        public void Periksa(GameState s)
        {
            string isi = Indeks == 0 ? null : s.Hotbar[Indeks - 1];
            if (isi == null && Dipegang != null) Indeks = 0;
            Dipegang = isi;
        }

        public void Pilih(GameState s, int indeks)
        {
            if (indeks < 0 || indeks >= JumlahKotak) return;
            Indeks = indeks;
            Dipegang = null;
            Periksa(s);
        }

        public void Gulir(GameState s, int arah)
        {
            int pos = ((Indeks + (arah >= 0 ? 1 : -1)) % JumlahKotak + JumlahKotak) % JumlahKotak;
            Pilih(s, pos);
        }

        public void BarangBaru(GameState s, string id)
        {
            int kotak = Taruh(s, id);
            if (kotak > 0) Pilih(s, kotak);
        }
    }
}
