namespace TheSending.Core
{
    // Scene yang dimuat "Mulai Baru" dan "Lanjutkan" untuk sebuah GameState (desain 2.7).
    public static class PetaScene
    {
        public const string Desa = "Scene_Desa";
        // Malam 3 (K17-B): dimuat dari pintu rumah Bu Sumi di Scene_Desa. Desa dan rumah Bu Sumi tidak punya checkpoint,
        // jadi Untuk() tidak pernah memilih keduanya di Malam 3.
        public const string RumahBuSumi = "Scene_RumahBuSumi";

        // Malam 5 (K32-A): rumah Pakde dimuat dari pagarnya di Scene_Desa, tanpa checkpoint. Makam adalah bagian Scene_Desa.
        public const string RumahPakde = "Scene_RumahPakde";

        public const string Watuireng = "Scene_Watuireng", Epilog = "Scene_Epilog";

        // Dicatat sebelum kembali ke Scene_Desa; sutradara desa memilih titik muncul dari sini (tanpa field static).
        public static void CatatAsal(GameState s, string scene) => s.SceneAsal = scene ?? "";

        // Titik muncul di Scene_Desa pada Malam 3: depan rumah Bu Sumi setelah berkunjung, selain itu depan rumah keluarga.
        public static bool DiDepanRumahBuSumi(GameState s) => s.MalamKe == 3 && TujuanMalam.Sudah(s, TujuanMalam.KunjungiSumi);

        // Raka baru dimuat kembali ke desa dari rumah Bu Sumi atau rumah Pakde (bukan awal malam di rumah keluarga).
        public static bool DiLuarRumah(GameState s) => s.SceneAsal == RumahBuSumi || s.SceneAsal == RumahPakde;

        // Prolog dimulai di jalan desa sampai Raka tiba di rumah. Sesudah itu setiap malam dimulai di rumah keluarga (di dalam Scene_Desa).
        public static string Untuk(GameState s)
        {
            if (s.Ending != Ending.Belum) return Epilog;
            if (s.MalamKe == 7 && s.PilihanAkhir != PilihanAkhir.Belum && !s.LolosKejaranWiryo) return Watuireng;
            return Awal(s);
        }

        // Rumah keluarga kini bagian Scene_Desa, jadi semua awal malam dan Prolog memuat desa.
        static string Awal(GameState s) => Desa;
    }
}
