using System;

namespace TheSending.Core
{
    // Barang yang dibawa Raka (tombol I). Barang tidak habis dipakai: obat dari Bidan Wulan cukup untuk semua malam.
    public static class Inventaris
    {
        public const string ObatIbu = "ObatIbu", BukuHarianAyah = "BukuHarianAyah", MapSertifikat = "MapSertifikat";
        public const string KunciGudang = "KunciGudang", Linggis = "Linggis", Tang = "Tang";
        public const string TaliTambang = "TaliTambang", Pengait = "Pengait", TanggaBambu = "TanggaBambu";
        public const string Pacul = "Pacul", Galah = "Galah", TehHangat = "TehHangat", SisaMakanan = "SisaMakanan", KunciLaci = "KunciLaci";
        public const string Garam = "Garam", DaunKelor = "DaunKelor", KorekApi = "KorekApi", BambuKuning = "BambuKuning", Abu = "Abu";
        public const string MangkukMie = "MangkukMie";
        // Media santet yang sudah ditemukan dan belum dinetralkan/diserahkan (MediaSantet).
        public const string MediaM1 = "MediaM1", MediaM2 = "MediaM2", MediaM3 = "MediaM3", MediaM4 = "MediaM4",
            MediaM5 = "MediaM5", MediaM6 = "MediaM6", MediaM7 = "MediaM7";
        static readonly string[] IdMedia = { MediaM1, MediaM2, MediaM3, MediaM4, MediaM5, MediaM6, MediaM7 };

        // id, nama, keterangan
        static readonly string[][] Daftar =
        {
            new[] { ObatIbu, "Obat dan oralit", "Dari Bidan Wulan. Diminumkan kepada Ibu pukul 21.00." },
            new[] { BukuHarianAyah, "Buku harian Bapak", "Banyak halamannya sobek. Halaman yang sudah ditemukan bisa dibaca di Jurnal." },
            new[] { MapSertifikat, "Map fotokopi sertifikat tanah", "Fotokopi sertifikat tanah keluarga di tepi sungai." },
            new[] { KunciGudang, "Kunci gudang", "Dari Laras. Membuka pintu gudang di sebelah dapur." },
            new[] { Linggis, "Linggis", "Dari gudang. Cukup kuat untuk membongkar papan lantai." },
            new[] { Tang, "Tang", "Dari rak alat di gudang. Cukup kuat untuk mencabut paku." },
            new[] { TaliTambang, "Tali tambang", "Dipinjam dari pos ronda. Untuk kerekan sumur belakang." },
            new[] { Pengait, "Pengait besi", "Dari pos ronda. Menyangkutkan bungkusan di dasar sumur." },
            new[] { TanggaBambu, "Tangga kayu", "Dari gudang. Untuk naik ke plafon dapur." },
            new[] { Pacul, "Pacul", "Dari gudang. Untuk menggali tanah di bawah pohon asem." },
            new[] { Galah, "Galah bambu", "Dari gudang. Cukup panjang untuk menggapai dahan tinggi." },
            new[] { TehHangat, "Teh hangat", "Dibuat di dapur. Untuk menenangkan Laras." },
            new[] { SisaMakanan, "Sisa makanan", "Nasi dan tulang ayam dari dapur. Bisa mengalihkan perhatian anjing." },
            new[] { KunciLaci, "Kunci laci kecil", "Terselip di pot bunga teras rumah Pakde." },
            new[] { Garam, "Garam", "Bahan ritual penangkal. Ditaburkan di atas media santet." },
            new[] { DaunKelor, "Daun kelor", "Bahan ritual penangkal. Menutup media santet di atas anglo." },
            new[] { KorekApi, "Korek api", "Untuk menyalakan api anglo." },
            new[] { BambuKuning, "Bilah bambu kuning", "Bahan ritual penangkal. Untuk mengaduk abu di anglo." },
            new[] { Abu, "Abu ritual", "Abu media santet dari anglo. Harus dikubur di tanah pekarangan." },
            new[] { MangkukMie, "Mangkuk mi", "Mi rebus hangat buatan Laras." },
            new[] { MediaM1, "Boneka kain", "Boneka berisi rambut dan kuku dari bawah lantai kamar Ibu. Media santet." },
            new[] { MediaM2, "Tujuh paku", "Tujuh paku berukir hari dari saka guru. Media santet." },
            new[] { MediaM3, "Bungkusan rambut", "Bungkusan kain berisi rambut dari dasar sumur. Media santet." },
            new[] { MediaM4, "Telur ayam cemani", "Telur hitam dari plafon dapur. Di dalamnya jarum dan rambut Ibu. Media santet." },
            new[] { MediaM5, "Kendi tanah merah", "Kendi berisi tanah merah dari bawah pohon asem. Media santet." },
            new[] { MediaM6, "Kain kafan", "Kain kafan dari dahan pohon asem. Media santet." },
            new[] { MediaM7, "Kendi induk", "Kendi induk dari sanggar Mbah Wiryo. Media santet terakhir." },
        };

        public static bool Dikenal(string id) => Cari(id) != null;
        public static string Nama(string id) => Wajib(id)[1];
        public static string Keterangan(string id) => Wajib(id)[2];
        public static bool Punya(GameState s, string id) => s.Barang.Contains(id);
        public static string Media(int m) => IdMedia[m];

        // gantiBilaPenuh: hotbar penuh = barang baru mengambil kotak barang itu (abu menggantikan bambu kuning).
        public static void Tambah(GameState s, string id, string gantiBilaPenuh = null)
        {
            Wajib(id);
            if (s.Barang.Contains(id)) return;
            s.Barang.Add(id);
            Genggaman.TaruhGanti(s, id, gantiBilaPenuh);
            s.Umumkan(Perubahan.Barang);
        }

        public static void Hapus(GameState s, string id)
        {
            Wajib(id);
            s.Barang.Remove(id);   // tanpa Umumkan: HUD menafsirkan Barang sebagai "barang baru masuk"
            int k = Array.IndexOf(s.Hotbar, id);
            if (k < 0) return;
            // Kotak yang kosong diisi barang bisa-dipegang pertama yang belum di hotbar (abu dikubur = bambu kembali).
            s.Hotbar[k] = s.Barang.Find(b => Genggaman.BisaDipegang(b) && Array.IndexOf(s.Hotbar, b) < 0);
        }

        static string[] Cari(string id)
        {
            foreach (var b in Daftar)
                if (b[0] == id) return b;
            return null;
        }

        static string[] Wajib(string id) =>
            Cari(id) ?? throw new ArgumentException($"Barang '{id}' tidak dikenal.", nameof(id));
    }
}
