using System;
using System.Collections.Generic;

namespace TheSending.Core
{
    // Urutan Sidang Warga (desain 4.8, Game Story Malam 6): tiga tuduhan berurutan, satu item Papan Bukti per tuduhan.
    // "Diam saja" atau "Ikut menuduh" kapan pun langsung gagal. Tujuan SidangWarga ditandai hanya setelah hasil ditetapkan.
    // Instans per sidang, tidak disimpan (R7): keluar di tengah sidang = ulang dari checkpoint 21.00.
    public sealed class JalannyaSidang
    {
        readonly GameState s;

        public int Tuduhan { get; private set; }
        public int Benar { get; private set; }
        public bool Selesai => s.HasilSidang != HasilSidang.Belum;

        public JalannyaSidang(GameState s)
        {
            this.s = s ?? throw new ArgumentNullException(nameof(s));
            if (Selesai) throw new InvalidOperationException("Sidang Warga sudah selesai.");
        }

        // true jika jawaban untuk tuduhan saat ini benar. Tuduhan ketiga menetapkan hasil.
        public bool Jawab(ItemPapan item)
        {
            if (Selesai) throw new InvalidOperationException("Sidang Warga sudah selesai.");
            bool benar = SidangWarga.JawabanBenar(s, Tuduhan, item);
            if (benar) Benar++;
            Tuduhan++;
            if (Tuduhan == SidangWarga.JumlahTuduhan)
            {
                SidangWarga.Selesaikan(s, Benar);
                TujuanMalam.Selesaikan(s, TujuanMalam.SidangWarga);
            }
            return benar;
        }

        public void Diam()
        {
            SidangWarga.Diam(s);
            TujuanMalam.Selesaikan(s, TujuanMalam.SidangWarga);
        }

        public void IkutMenuduh()
        {
            SidangWarga.IkutMenuduh(s);
            TujuanMalam.Selesaikan(s, TujuanMalam.SidangWarga);
        }

        // Satu pilihan di dialog sidang; dipetakan ke Jawab, Diam, atau IkutMenuduh.
        public bool Pilih(PilihanSidang p)
        {
            switch (p.Jenis)
            {
                case JenisPilihanSidang.Tunjukkan: return Jawab(p.Item);
                case JenisPilihanSidang.Diam: Diam(); return false;
                case JenisPilihanSidang.IkutMenuduh: IkutMenuduh(); return false;
                default: return Jawab(ItemPapan.Katanya(0));   // "Tidak punya bukti" = jawaban salah
            }
        }

        // Butir 32: pilihan dialog per tuduhan (maks 4, PanelDialog.MaksPilihan): bukti valid yang dimiliki (maks 2),
        // satu item lain yang dimiliki (Katanya lebih dulu, lalu bukti tak relevan) atau "Tidak punya bukti" jika
        // tidak ada apa pun, digeser tetap per tuduhan supaya bukti valid tidak selalu pertama; "Ikut menuduh" hanya
        // di tuduhan pertama bila slot tersisa; "Diam saja" selalu terakhir.
        public static List<PilihanSidang> PilihanDialog(GameState s, int tuduhan)
        {
            if (tuduhan < 0 || tuduhan >= SidangWarga.JumlahTuduhan) throw new ArgumentOutOfRangeException(nameof(tuduhan));
            var bukti = new List<PilihanSidang>();
            for (int b = 0; b < Kode.JumlahBukti && bukti.Count < 2; b++)
                if (SidangWarga.JawabanBenar(s, tuduhan, ItemPapan.Bukti(b))) bukti.Add(PilihanSidang.Tunjukkan(ItemPapan.Bukti(b)));

            ItemPapan? lain = null;
            for (int k = 0; k < Kode.JumlahKatanya && lain == null; k++)
                if (s.KatanyaDiketahui[k]) lain = ItemPapan.Katanya(k);
            for (int b = 0; b < Kode.JumlahBukti && lain == null; b++)
                if (s.BuktiKunci[b] && !SidangWarga.JawabanBenar(s, tuduhan, ItemPapan.Bukti(b))) lain = ItemPapan.Bukti(b);
            if (lain != null) bukti.Add(PilihanSidang.Tunjukkan(lain.Value));
            else if (bukti.Count == 0) bukti.Add(PilihanSidang.TanpaBukti);

            int geser = (tuduhan + 1) % bukti.Count;
            var hasil = bukti.GetRange(geser, bukti.Count - geser);
            hasil.AddRange(bukti.GetRange(0, geser));
            if (tuduhan == 0 && hasil.Count < 3) hasil.Add(PilihanSidang.IkutMenuduh);
            hasil.Add(PilihanSidang.Diam);
            return hasil;
        }
    }

    public enum JenisPilihanSidang { Tunjukkan, TanpaBukti, IkutMenuduh, Diam }

    public readonly struct PilihanSidang
    {
        public readonly JenisPilihanSidang Jenis;
        public readonly ItemPapan Item;   // hanya untuk Tunjukkan

        PilihanSidang(JenisPilihanSidang jenis, ItemPapan item)
        {
            Jenis = jenis;
            Item = item;
        }

        public static PilihanSidang Tunjukkan(ItemPapan item) => new PilihanSidang(JenisPilihanSidang.Tunjukkan, item);
        public static readonly PilihanSidang TanpaBukti = new PilihanSidang(JenisPilihanSidang.TanpaBukti, default);
        public static readonly PilihanSidang IkutMenuduh = new PilihanSidang(JenisPilihanSidang.IkutMenuduh, default);
        public static readonly PilihanSidang Diam = new PilihanSidang(JenisPilihanSidang.Diam, default);
    }
}
