using System;
using System.Collections.Generic;

namespace TheSending.Core
{
    // Tujuan wajib per malam (Game Story bab 7). Kejadian berwaktu termasuk tujuan wajib.
    // Malam 7 berakhir lewat PenentuEnding, bukan lewat tujuan.
    public static class TujuanMalam
    {
        public const string TibaDiRumah = "TibaDiRumah", BicaraBidan = "BicaraBidan", MasukKamarIbu = "MasukKamarIbu";
        public const string BukaLemari = "BukaLemari", Cutscene23 = "Cutscene23", PotretPaku = "PotretPaku";
        public const string BacaAksara = "BacaAksara", PilihanWiryo = "PilihanWiryo", SembunyiPertama = "SembunyiPertama";
        public const string PakdeDatang = "PakdeDatang", CabutPaku = "CabutPaku", KunjungiSumi = "KunjungiSumi";
        public const string RitualPertama = "RitualPertama";   // K20-A: tutorial Ritual Penangkal wajib
        public const string AmbilBungkusanSumur = "AmbilBungkusanSumur", LolosKejaranSumur = "LolosKejaranSumur";
        public const string GaliKendi = "GaliKendi", BandingkanTanah = "BandingkanTanah", BicaraLaras = "BicaraLaras";
        public const string SidangWarga = "SidangWarga", DengarKeributan = "DengarKeributan";
        public const string TaruhTas = "TaruhTas", Mandi = "Mandi", MakanBersama = "MakanBersama", Tidur = "Tidur";
        public const string NyalakanListrik = "NyalakanListrik", IstirahatKursi = "IstirahatKursi", TenangkanLaras = "TenangkanLaras";
        public const string SajikanMakan = "SajikanMakan", BereskanMangkuk = "BereskanMangkuk";
        public const string NontonTv = "NontonTv", BeresRumah = "BeresRumah";

        static readonly string[][] Wajib =
        {
            new[] { TibaDiRumah, BicaraBidan, MasukKamarIbu },        // Prolog
            new[] { TaruhTas, Mandi, SajikanMakan, MakanBersama, BereskanMangkuk, BukaLemari, Tidur, Cutscene23, NyalakanListrik, PotretPaku, IstirahatKursi },   // Malam 1
            new[] { BacaAksara, PilihanWiryo, TenangkanLaras, SembunyiPertama },      // Malam 2
            new[] { PakdeDatang, CabutPaku, KunjungiSumi, RitualPertama },   // Malam 3
            // Malam 4-5: aktivitas harian sesudah tujuan cerita; TV selalu terakhir karena melompatkan jam.
            new[] { AmbilBungkusanSumur, LolosKejaranSumur, Mandi, NontonTv },                       // Malam 4
            new[] { GaliKendi, BandingkanTanah, BicaraLaras, BeresRumah, Mandi, NontonTv },          // Malam 5
            new[] { DengarKeributan, SidangWarga },                   // Malam 6
            new string[0],                                            // Malam 7
        };

        public static IReadOnlyList<string> DaftarWajib(int malam) => Wajib[malam];

        public static bool Dikenal(string id)
        {
            foreach (var malam in Wajib)
                if (Array.IndexOf(malam, id) >= 0) return true;
            return false;
        }

        public static bool Sudah(GameState s, string id) => s.TujuanSelesai.Contains(id);

        public static void Selesaikan(GameState s, string id)
        {
            if (s.TujuanSelesai.Contains(id)) return;
            s.TujuanSelesai.Add(id);
            s.Umumkan(Perubahan.Tujuan);
        }

        public static bool MalamSelesai(GameState s)
        {
            if (s.MalamKe == 7) return false;
            foreach (var id in Wajib[s.MalamKe])
                if (!s.TujuanSelesai.Contains(id)) return false;
            return true;
        }

        // Tujuan wajib pertama malam ini yang belum selesai; null jika semua selesai (atau Malam 7).
        public static string BerikutnyaBelumSelesai(GameState s)
        {
            foreach (var id in Wajib[s.MalamKe])
                if (!s.TujuanSelesai.Contains(id)) return id;
            return null;
        }

        // Save lama: tujuan baru yang urutannya mendahului tujuan lama yang sudah selesai ikut ditandai (tanpa Umumkan).
        public static void SelaraskanSaveLama(GameState s)
        {
            void Tandai(params string[] ids) { foreach (var id in ids) if (!s.TujuanSelesai.Contains(id)) s.TujuanSelesai.Add(id); }
            if (s.MalamKe == 1)
            {
                if (Sudah(s, Cutscene23)) Tandai(TaruhTas, Mandi, MakanBersama, Tidur);
                if (Sudah(s, PotretPaku)) Tandai(NyalakanListrik);
                // Save sebelum mangkuk dibawa (tanpa SajikanMakan) yang sudah makan: kedua tugas mangkuk dianggap selesai.
                if (Sudah(s, MakanBersama) && !Sudah(s, SajikanMakan)) Tandai(SajikanMakan, BereskanMangkuk);
            }
            else if (s.MalamKe == 2 && Sudah(s, SembunyiPertama)) Tandai(TenangkanLaras);
            // Malam 3 tidak punya checkpoint di luar rumah: SceneAsal Bu Sumi di save = checkpoint rumah lama (sebelum
            // Finishing 3 tidak dikosongkan). Kepulangan baru dari Bu Sumi tidak lewat sini (tanpa memuat save).
            else if (s.MalamKe == 3 && Sudah(s, KunjungiSumi) && s.SceneAsal == PetaScene.RumahBuSumi) s.SceneAsal = "";
            // Checkpoint 21.00 Malam 6 dari sebelum Finishing 4: warga sudah berkumpul, Raka langsung ke sidang.
            else if (s.MalamKe == 6 && s.MenitGim >= JamGim.Jam21) Tandai(DengarKeributan);
        }

        public static string Teks(string id)
        {
            switch (id)
            {
                case TibaDiRumah: return "Pulang: masuk ke rumah di ujung jalan";
                case BicaraBidan: return "Bicara dengan Bidan Wulan di depan kamar Ibu";
                case MasukKamarIbu: return "Masuk ke kamar Ibu";
                case BukaLemari: return "Buka lemari Bapak di kamar Ibu";
                case TaruhTas: return "Taruh tas di kamarmu";
                case Mandi: return "Mandi dulu di kamar mandi";
                case SajikanMakan: return "Masak mi di dapur, lalu bawa dua mangkuk ke meja ruang tengah";
                case MakanBersama: return "Ajak Laras makan di ruang tengah";
                case BereskanMangkuk: return "Bawa mangkuk kembali ke dapur";
                case Tidur: return "Istirahat di kamarmu";
                case Cutscene23: return "";   // dipicu tidur, tidak pernah tampil
                case NyalakanListrik: return "Nyalakan saklar listrik di dekat pintu depan";
                case IstirahatKursi: return "Temani Ibu: istirahat di kursi kamar Ibu";
                case TenangkanLaras: return "Temui Laras di kamarnya";
                case PotretPaku: return "Potret paku di lantai kamar Ibu [Q]";
                case BacaAksara: return "Bongkar papan dekat ranjang Ibu, baca tulisan boneka";
                case PilihanWiryo: return "Temui Mbah Wiryo di pintu depan";
                case SembunyiPertama: return "Kembali ke kamar Raka tanpa ketahuan Sosok";
                case PakdeDatang: return "Temui Pakde Darmo";
                case CabutPaku: return "Cabut tujuh paku di tiang kayu";
                case KunjungiSumi: return "Temui Bu Sumi di desa (lewat pintu depan)";
                case RitualPertama: return "Netralkan media di anglo dapur, kubur abunya";
                case AmbilBungkusanSumur: return "Ambil bungkusan di dasar sumur belakang";
                case LolosKejaranSumur: return "Lari dari Sosok ke pintu belakang dapur";
                case GaliKendi: return "Gali kendi";
                case BandingkanTanah: return "Bandingkan tanah";
                case BicaraLaras: return "Bicara dengan Laras";
                case NontonTv: return "Istirahat sebentar: nonton TV di ruang tengah";
                case BeresRumah: return "Sapu dan bereskan ruang tengah";
                case DengarKeributan: return "Ada keributan di luar: keluar lewat pintu depan";
                case SidangWarga: return "Hadapi sidang warga di depan rumah Bu Sumi";
                default: return "";
            }
        }

        // Satu baris untuk HUD: tujuan berikutnya, atau petunjuk obat jika semua tujuan selesai. Kosong jika tidak ada.
        public static string BarisHud(GameState s)
        {
            if (s.MalamKe == 7)
            {
                if (s.JalurFitnah) return "Bertahan sampai tengah malam, sembunyi dari Sosok";
                if (!s.LolosKejaranWiryo) return "Berangkat ke Watuireng lewat pintu depan sebelum tengah malam";
                return s.RitualTerakhirSelesai ? "" : "Temui Bu Sumi di dapur untuk ritual terakhir";
            }
            var id = BerikutnyaBelumSelesai(s);
            if (id == Tidur && !s.ObatSudahDiberikan && s.MenitGim < JamGim.AkhirJendelaObat(1))
                return "Beri obat Ibu di kamarnya";
            // Malam 2: Laras tidak mau ditemui sebelum obat selesai.
            if (s.MalamKe == 2 && id == TenangkanLaras && !JamGim.ObatSelesai(s)) return "Beri obat Ibu di kamarnya";
            // Malam 4-5: selama jendela obat, obat didahulukan dari aktivitas rumah.
            if ((s.MalamKe == 4 || s.MalamKe == 5) && !s.ObatSudahDiberikan && JamGim.DalamJendelaObat(s))
                return "Beri obat Ibu di kamarnya";
            if (id == BukaLemari && s.LemariDicoba) return "Cari kode gembok: periksa benda di rumah, senter tempat yang gelap";
            if (id == CabutPaku)
                return s.MediaDitemukan[Kode.M2]
                    ? "Ambil tang di gudang, lalu cabut tujuh paku sesuai urutan hari"
                    : "Ketuk keempat tiang kayu besar di ruang tengah [E], cari yang bunyinya kosong";
            if (id != null) return Teks(id);
            if (s.MalamKe < 1 || s.MalamKe > 6 || JamGim.ObatSelesai(s)) return "";
            return "Beri obat Ibu di kamarnya";
        }

        // Baris tujuan HUD di Watuireng (AlurWatuireng): mengikuti langkah sanggar sampai kejaran Wiryo.
        public static string BarisWatuireng(GameState s, bool lilinPadam)
        {
            if (s.PilihanAkhir != PilihanAkhir.Belum && !s.LolosKejaranWiryo) return "Lari! Keluar lewat pintu belakang sanggar, cari jalan di rumpun bambu ke gerbang kebun";
            if (s.MediaDitemukan[Kode.M7]) return "Baca kitab primbon Wiryo di samping tempat kendi";
            if (lilinPadam) return "Ambil kendi induk di tengah lilin sesaji";
            return "Padamkan lilin sesaji di sanggar: Kliwon, Legi, Pahing, Pon, Wage";
        }
}
}
