using System;

namespace TheSending.Core
{
    // Game Story 6.5 dan desain 4.5. Salah langkah = ritual gagal, ulang dari langkah pertama.
    public class RitualPenangkal
    {
        static readonly LangkahRitual[] Urutan =
        {
            LangkahRitual.LetakkanMedia, LangkahRitual.TaburGaram, LangkahRitual.TutupKelor,
            LangkahRitual.NyalakanApi, LangkahRitual.AdukBambu, LangkahRitual.KuburAbu,
        };

        readonly GameState s;
        readonly int media;
        readonly PuzzleUrutan<LangkahRitual> langkah = new PuzzleUrutan<LangkahRitual>(Urutan, true);

        public int Kemajuan => langkah.Kemajuan;
        public bool Selesai => langkah.Selesai;

        public RitualPenangkal(GameState s, int media)
        {
            if (!BisaMulai(s, media)) throw new InvalidOperationException($"Ritual belum bisa dimulai untuk media {media + 1}.");
            this.s = s;
            this.media = media;
        }

        bool diletakkan;

        // Ritual terputus atau gagal: media yang sudah di anglo kembali ke inventaris. Aman diulang.
        public void Batalkan()
        {
            if (!diletakkan || Selesai) return;
            diletakkan = false;
            Inventaris.Tambah(s, Inventaris.Media(media));
        }

        public bool Lakukan(LangkahRitual l)
        {
            if (Selesai) return false;
            bool benar = langkah.Pilih(l);
            if (benar && l == LangkahRitual.LetakkanMedia && langkah.Kemajuan == 1)
            {
                diletakkan = true;
                Inventaris.Hapus(s, Inventaris.Media(media));
            }
            else if (!benar) Batalkan();
            if (Selesai)
            {
                MediaSantet.Netralkan(s, media);
                int kotakAbu = Array.IndexOf(s.Hotbar, Inventaris.Abu);
                Inventaris.Hapus(s, Inventaris.Abu);   // abu sudah dikubur; bahan lain tidak habis
                if (kotakAbu >= 0 && Array.IndexOf(s.Hotbar, Inventaris.BambuKuning) < 0)
                    Genggaman.Tukar(s, kotakAbu + 1, Inventaris.BambuKuning);   // bambu kembali ke kotak abu (ditolak bila tak dipunya)
                if (s.MalamKe == 3) TujuanMalam.Selesaikan(s, TujuanMalam.RitualPertama);   // tutorial Malam 3 (K20)
            }
            return benar;
        }

        // Dari Bu Sumi: pengetahuan + satu ikat bahan. Dari Halaman 4: pengetahuan saja.
        public static void Pelajari(GameState s, bool dariBuSumi)
        {
            s.RitualDiketahui = true;
            if (dariBuSumi)
                for (int i = 0; i < s.BahanRitual.Length; i++) BeriBahan(s, (BahanRitual)i);
            s.Umumkan(Perubahan.Ritual);
        }

        public static void AmbilBahan(GameState s, BahanRitual bahan)
        {
            BeriBahan(s, bahan);
            s.Umumkan(Perubahan.Ritual);
        }

        // Tanda lama BahanRitual tetap diisi (AmbilBahan Runtime dan save lama memakainya). Garam datang bersama korek api.
        internal static void BeriBahan(GameState s, BahanRitual bahan)
        {
            s.BahanRitual[(int)bahan] = true;
            foreach (var id in BarangBahan(bahan)) Inventaris.Tambah(s, id, TakDipakaiLagi(s));
        }

        // Hotbar penuh: bahan mengambil kotak barang yang tidak dipakai lagi (gudang sudah terbuka, papan sudah dibongkar).
        // Tang, media, dan bahan lain tidak pernah diganti.
        static string TakDipakaiLagi(GameState s) =>
            Array.IndexOf(s.Hotbar, Inventaris.KunciGudang) >= 0 ? Inventaris.KunciGudang
            : Array.IndexOf(s.Hotbar, Inventaris.Linggis) >= 0 ? Inventaris.Linggis
            : null;

        static string[] BarangBahan(BahanRitual bahan) =>
            bahan == BahanRitual.Garam ? new[] { Inventaris.Garam, Inventaris.KorekApi }
            : bahan == BahanRitual.Kelor ? new[] { Inventaris.DaunKelor }
            : new[] { Inventaris.BambuKuning };

        public static readonly string[] Bahan = { Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.BambuKuning };

        public static bool BahanLengkap(GameState s) => Array.TrueForAll(Bahan, id => Inventaris.Punya(s, id));

        // Paku (M2) baru bisa dibakar setelah ketujuhnya tercabut dari saka.
        public static bool BisaMulai(GameState s, int media) =>
            s.RitualDiketahui && BahanLengkap(s) && MediaSantet.BisaDinetralkan(s, media)
            && (media != Kode.M2 || TujuhPaku.Selesai(s));

        // K25-B: anglo memuat media dengan nomor terendah yang bisa dinetralkan; -1 jika tidak ada.
        public static int MediaBerikutnya(GameState s)
        {
            for (int m = 0; m < Kode.JumlahMedia; m++)
                if (BisaMulai(s, m)) return m;
            return -1;
        }
    }
}
