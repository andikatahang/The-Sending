namespace TheSending.Core
{
    // Aturan pintu depan rumah keluarga dari dalam (pesan sama dengan pintu per malam yang lama). null = boleh keluar.
    // Dari luar: AlasanTerkunciDariLuar. Malam 7 jalur utama tidak lewat pintu: E memuat Watuireng.
    public static class PintuDepanRumah
    {
        public const string PesanMalam = "Sudah malam. Aku tidak keluar.";
        public const string PesanSosok = "Gemerincing paku masih terdengar. Aku jangan keluar sekarang.";
        public const string PesanIbuMenjerit = "Aku tak bisa pergi selama Ibu menjerit. Aku cabut dulu paku di tiang kayu.";
        public const string PesanLarut = "Sudah larut. Aku tidak keluar lagi malam ini.";
        public const string PesanFitnah = "Aku tidak boleh meninggalkan Ibu malam ini.";
        public const string PesanBuSumiMenunggu = "Bu Sumi menunggu di dapur. Kendi induk harus kubakar bersamanya sekarang.";
        public const string PesanWatuireng = "Kendi induk ada di Watuireng. Aku berangkat lewat pintu ini.";
        public const string PesanBelumTiba = "Pintu terkunci.";

        // Dari emper: hanya Prolog sebelum TibaDiRumah (masuk lewat PintuRumah desa, bukan daun pintu ini).
        public static string AlasanTerkunciDariLuar(GameState s) =>
            s.MalamKe == 0 && !TujuanMalam.Sudah(s, TujuanMalam.TibaDiRumah) ? PesanBelumTiba : null;

        public static string AlasanTerkunci(GameState s, bool sosokAktif)
        {
            if (sosokAktif) return PesanSosok;
            switch (s.MalamKe)
            {
                case 3:
                    if (!TujuanMalam.Sudah(s, TujuanMalam.CabutPaku)) return PesanIbuMenjerit;
                    return TujuanMalam.Sudah(s, TujuanMalam.KunjungiSumi) ? PesanLarut : null;
                case 4: case 5: case 6: return null;
                case 7:
                    if (s.JalurFitnah) return PesanFitnah;
                    return s.LolosKejaranWiryo ? PesanBuSumiMenunggu : PesanWatuireng;
                default: return PesanMalam;
            }
        }
    }
}
