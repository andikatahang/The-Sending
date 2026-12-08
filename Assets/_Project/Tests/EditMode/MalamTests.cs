using System;
using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class MalamTests
    {
        static void SelesaikanSemua(GameState s)
        {
            foreach (var id in TujuanMalam.DaftarWajib(s.MalamKe)) TujuanMalam.Selesaikan(s, id);
        }

        [Test]
        public void Malam1TidakSelesaiSebelumSemuaTujuanTermasukKursi()
        {
            var s = new GameState { MalamKe = 1 };
            foreach (var id in TujuanMalam.DaftarWajib(1))
            {
                Assert.IsFalse(TujuanMalam.MalamSelesai(s));
                TujuanMalam.Selesaikan(s, id);
            }
            Assert.IsTrue(TujuanMalam.MalamSelesai(s));
        }

        [Test]
        public void UrutanMalam1DimulaiDariTaruhTas()
        {
            var s = new GameState { MalamKe = 1 };
            Assert.AreEqual(TujuanMalam.TaruhTas, TujuanMalam.BerikutnyaBelumSelesai(s));
            CollectionAssert.AreEqual(new[] { "TaruhTas", "Mandi", "SajikanMakan", "MakanBersama", "BereskanMangkuk", "BukaLemari", "Tidur", "Cutscene23", "NyalakanListrik", "PotretPaku", "IstirahatKursi" }, TujuanMalam.DaftarWajib(1));
            CollectionAssert.AreEqual(new[] { "BacaAksara", "PilihanWiryo", "TenangkanLaras", "SembunyiPertama" }, TujuanMalam.DaftarWajib(2));
        }

        [Test]
        public void Malam4DanMalam5PunyaAktivitasHarianDiAkhir()
        {
            CollectionAssert.AreEqual(new[] { "AmbilBungkusanSumur", "LolosKejaranSumur", "Mandi", "NontonTv" }, TujuanMalam.DaftarWajib(4));
            CollectionAssert.AreEqual(new[] { "GaliKendi", "BandingkanTanah", "BicaraLaras", "BeresRumah", "Mandi", "NontonTv" }, TujuanMalam.DaftarWajib(5));
            Assert.AreEqual("Istirahat sebentar: nonton TV di ruang tengah", TujuanMalam.Teks(TujuanMalam.NontonTv));
            Assert.AreEqual("Sapu dan bereskan ruang tengah", TujuanMalam.Teks(TujuanMalam.BeresRumah));
        }

        [Test]
        public void Malam4BelumSelesaiTanpaTv()
        {
            // Save lama Malam 4: kedua tujuan sumur selesai, aktivitas harian belum.
            var s = new GameState { MalamKe = 4 };
            TujuanMalam.Selesaikan(s, TujuanMalam.AmbilBungkusanSumur);
            TujuanMalam.Selesaikan(s, TujuanMalam.LolosKejaranSumur);
            Assert.IsFalse(TujuanMalam.MalamSelesai(s));
            Assert.AreEqual(TujuanMalam.Mandi, TujuanMalam.BerikutnyaBelumSelesai(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.Mandi);
            Assert.IsFalse(TujuanMalam.MalamSelesai(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.NontonTv);
            Assert.IsTrue(TujuanMalam.MalamSelesai(s));
        }

        [Test]
        public void SaveLamaSetelahCutscene23TidakMacet()
        {
            var s = new GameState { MalamKe = 1 };
            s.TujuanSelesai.Add("BukaLemari"); s.TujuanSelesai.Add("Cutscene23");
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.AreEqual(TujuanMalam.NyalakanListrik, TujuanMalam.BerikutnyaBelumSelesai(s));
        }

        [Test]
        public void SaveLamaSetelahMakanMenandaiSajikanDanBereskan()
        {
            var s = new GameState { MalamKe = 1 };
            foreach (var id in new[] { "TaruhTas", "Mandi", "MakanBersama" }) s.TujuanSelesai.Add(id);
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.SajikanMakan));
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.BereskanMangkuk));
            Assert.AreEqual(TujuanMalam.BukaLemari, TujuanMalam.BerikutnyaBelumSelesai(s));
        }

        [Test]
        public void SaveBaruSetelahMakanTetapHarusBereskanMangkuk()
        {
            var s = new GameState { MalamKe = 1 };
            foreach (var id in new[] { "TaruhTas", "Mandi", "SajikanMakan", "MakanBersama" }) s.TujuanSelesai.Add(id);
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.AreEqual(TujuanMalam.BereskanMangkuk, TujuanMalam.BerikutnyaBelumSelesai(s));
        }

        [Test]
        public void BarisHudMangkukMi()
        {
            var s = new GameState { MalamKe = 1, MenitGim = 19 * 60f };
            foreach (var id in new[] { "TaruhTas", "Mandi" }) s.TujuanSelesai.Add(id);
            Assert.AreEqual("Masak mi di dapur, lalu bawa dua mangkuk ke meja ruang tengah", TujuanMalam.BarisHud(s));
            s.TujuanSelesai.Add("SajikanMakan"); s.TujuanSelesai.Add("MakanBersama");
            Assert.AreEqual("Bawa mangkuk kembali ke dapur", TujuanMalam.BarisHud(s));
        }

        [Test]
        public void SaveLamaSetelahPotretLangsungKeKursi()
        {
            var s = new GameState { MalamKe = 1 };
            foreach (var id in new[] { "BukaLemari", "Cutscene23", "PotretPaku" }) s.TujuanSelesai.Add(id);
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.AreEqual(TujuanMalam.IstirahatKursi, TujuanMalam.BerikutnyaBelumSelesai(s));
        }

        // Malam 3 tidak punya checkpoint di desa atau rumah Bu Sumi, jadi save dengan SceneAsal itu adalah checkpoint
        // di rumah dari sebelum Finishing 3 (AlurDesaMalam3 lama tidak mengosongkannya).
        [Test]
        public void SaveLamaMalam3SetelahBuSumiDianggapDiRumah()
        {
            var s = new GameState { MalamKe = 3, SceneAsal = PetaScene.RumahBuSumi };
            s.TujuanSelesai.Add(TujuanMalam.KunjungiSumi);
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.IsFalse(PetaScene.DiLuarRumah(s));
            var lima = new GameState { MalamKe = 5, SceneAsal = PetaScene.RumahBuSumi };
            TujuanMalam.SelaraskanSaveLama(lima);
            Assert.AreEqual(PetaScene.RumahBuSumi, lima.SceneAsal);
        }

        // Checkpoint 21.00 dari sebelum Finishing 4 tidak punya DengarKeributan; tanpa itu Malam 6 tidak bisa ditutup.
        [Test]
        public void SaveLamaMalam6Pukul21SudahMendengarKeributan()
        {
            var s = new GameState { MalamKe = 6, MenitGim = JamGim.Jam21 };
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.DengarKeributan));
            var awal = new GameState { MalamKe = 6, MenitGim = JamGim.MulaiMalam };
            TujuanMalam.SelaraskanSaveLama(awal);
            Assert.IsFalse(TujuanMalam.Sudah(awal, TujuanMalam.DengarKeributan));
        }

        [Test]
        public void SaveLamaMalam2SetelahSembunyi()
        {
            var s = new GameState { MalamKe = 2 };
            foreach (var id in new[] { "BacaAksara", "PilihanWiryo", "SembunyiPertama" }) s.TujuanSelesai.Add(id);
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.TenangkanLaras));
            Assert.IsTrue(TujuanMalam.MalamSelesai(s));
            TujuanMalam.SelaraskanSaveLama(s);
            Assert.AreEqual(1, s.TujuanSelesai.FindAll(x => x == "TenangkanLaras").Count);
        }

        [Test]
        public void SetiapMalam0Sampai6PunyaTujuanWajib()
        {
            for (int malam = 0; malam <= 6; malam++)
                Assert.IsNotEmpty(TujuanMalam.DaftarWajib(malam), $"Malam {malam}");
        }

        [Test]
        public void Malam3ButuhEmpatTujuanWajib()
        {
            CollectionAssert.AreEqual(
                new[] { TujuanMalam.PakdeDatang, TujuanMalam.CabutPaku, TujuanMalam.KunjungiSumi, TujuanMalam.RitualPertama },
                TujuanMalam.DaftarWajib(3));
        }

        [Test]
        public void Malam7TidakPernahSelesaiLewatTujuan()
        {
            Assert.IsFalse(TujuanMalam.MalamSelesai(new GameState { MalamKe = 7 }));
        }

        [Test]
        public void TujuanYangSamaTidakDicatatDuaKali()
        {
            var s = new GameState();
            TujuanMalam.Selesaikan(s, TujuanMalam.TibaDiRumah);
            TujuanMalam.Selesaikan(s, TujuanMalam.TibaDiRumah);
            Assert.AreEqual(1, s.TujuanSelesai.Count);
        }

        [Test]
        public void LanjutSebelumTujuanSelesaiDitolak()
        {
            Assert.Throws<InvalidOperationException>(() => PergantianMalam.Lanjut(new GameState()));
        }

        [Test]
        public void PrologKeMalam1TanpaPenguranganDanJamBerlanjut()
        {
            var s = new GameState { MenitGim = 1110f };
            SelesaikanSemua(s);
            PergantianMalam.Lanjut(s);
            Assert.AreEqual(1, s.MalamKe);
            Assert.AreEqual(60, s.KondisiIbu);
            Assert.AreEqual(1110f, s.MenitGim);
            Assert.IsEmpty(s.TujuanSelesai);
        }

        [Test]
        public void PergantianMalamMengurangi12DanMeresetJamDanObat()
        {
            var s = new GameState { MalamKe = 1, MenitGim = JamGim.BatasLunak, ObatSudahDiberikan = true };
            SelesaikanSemua(s);
            PergantianMalam.Lanjut(s);
            Assert.AreEqual(2, s.MalamKe);
            Assert.AreEqual(48, s.KondisiIbu);
            Assert.AreEqual(JamGim.MulaiMalam, s.MenitGim);
            Assert.IsFalse(s.ObatSudahDiberikan);
        }

        [Test]
        public void PergantianMalamMengosongkanSceneAsal()
        {
            var s = new GameState { MalamKe = 3 };
            PetaScene.CatatAsal(s, PetaScene.RumahBuSumi);
            SelesaikanSemua(s);
            PergantianMalam.Lanjut(s);
            Assert.AreEqual("", s.SceneAsal);
        }

        [Test]
        public void PergantianMalamBisaMemicuTerlambat()
        {
            var s = new GameState { MalamKe = 3, KondisiIbu = 10 };
            SelesaikanSemua(s);
            PergantianMalam.Lanjut(s);
            Assert.AreEqual(Ending.Terlambat, s.Ending);
        }
    }
}
