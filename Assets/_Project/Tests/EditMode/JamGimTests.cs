using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class JamGimTests
    {
        [Test]
        public void NilaiAwalGameStateSamaDenganMulaiPrologDanTengahMalamSama()
        {
            Assert.AreEqual(JamGim.MulaiProlog, new GameState().MenitGim);
            Assert.AreEqual(PenentuEnding.TengahMalam, JamGim.TengahMalam);
        }


        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)] [TestCase(5)] [TestCase(6)]
        public void JamBerhentiDiMalam0Sampai6(int malam)
        {
            var s = new GameState { MalamKe = malam, MenitGim = 19 * 60f };
            JamGim.Maju(s, 600f);
            Assert.AreEqual(19 * 60f, s.MenitGim);
        }

        [Test]
        public void JamBerjalanDiMalam7()
        {
            var s = new GameState { MalamKe = 7, MenitGim = JamGim.MulaiMalam };
            JamGim.Maju(s, 250f);
            Assert.AreEqual(JamGim.MulaiMalam + 60f, s.MenitGim, 0.001f);
        }

        [Test]
        public void LajuJamMalam6SetengahMalamLain()
        {
            Assert.AreEqual(250f, JamGim.DetikPerJamGim(6));
            Assert.AreEqual(125f, JamGim.DetikPerJamGim(5));
        }

        // Semua tujuan Malam 1 sampai BukaLemari selesai: berikutnya Tidur.
        static GameState Malam1SetelahLemari(float menit)
        {
            var s = new GameState { MalamKe = 1, MenitGim = menit };
            foreach (var id in TujuanMalam.DaftarWajib(1))
            {
                TujuanMalam.Selesaikan(s, id);
                if (id == TujuanMalam.BukaLemari) break;
            }
            return s;
        }

        // Lemari dibuka lebih awal (kode dari blandar) sebelum tas, mandi, dan makan: momen obat menunggu.
        [Test]
        public void SaatnyaObatMalam1TidakSebelumLangkahSebelumTidur()
        {
            var s = new GameState { MalamKe = 1, MenitGim = JamGim.MulaiMalam };
            TujuanMalam.Selesaikan(s, TujuanMalam.BukaLemari);
            Assert.IsFalse(JamGim.SaatnyaObat(s));
        }

        [Test]
        public void SaatnyaObatMalam1SetelahLemari()
        {
            Assert.IsTrue(JamGim.SaatnyaObat(Malam1SetelahLemari(19.5f * 60f)));
            Assert.IsFalse(JamGim.SaatnyaObat(new GameState { MalamKe = 1, MenitGim = 19.5f * 60f }));
            var tidur = Malam1SetelahLemari(19.5f * 60f);
            TujuanMalam.Selesaikan(tidur, TujuanMalam.Tidur);
            Assert.IsFalse(JamGim.SaatnyaObat(tidur));
            var obat = Malam1SetelahLemari(19.5f * 60f);
            obat.ObatSudahDiberikan = true;
            Assert.IsFalse(JamGim.SaatnyaObat(obat));
            Assert.IsFalse(JamGim.SaatnyaObat(Malam1SetelahLemari(JamGim.Jam21)));
        }

        static GameState TujuanSelesai(int malam, float menit)
        {
            var s = new GameState { MalamKe = malam, MenitGim = menit };
            foreach (var id in TujuanMalam.DaftarWajib(malam)) TujuanMalam.Selesaikan(s, id);
            return s;
        }

        [TestCase(3)] [TestCase(4)] [TestCase(5)]
        public void SaatnyaObatMalam3Sampai5SetelahSemuaTujuan(int malam)
        {
            Assert.IsTrue(JamGim.SaatnyaObat(TujuanSelesai(malam, 19 * 60f)));
            var s = new GameState { MalamKe = malam, MenitGim = 19 * 60f };
            var daftar = new System.Collections.Generic.List<string>(TujuanMalam.DaftarWajib(malam));
            for (int i = 0; i < daftar.Count - 1; i++) TujuanMalam.Selesaikan(s, daftar[i]);
            Assert.IsFalse(JamGim.SaatnyaObat(s));
        }

        [TestCase(0)] [TestCase(2)] [TestCase(6)] [TestCase(7)]
        public void SaatnyaObatTidakDiMalam0_2_6_7(int malam)
        {
            Assert.IsFalse(JamGim.SaatnyaObat(TujuanSelesai(malam, 19 * 60f)));
        }

        [Test]
        public void JendelaObatTetapTerbukaKarenaJamBerhenti()
        {
            var s = new GameState { MalamKe = 3, MenitGim = JamGim.Jam21 + 30f, KondisiIbu = 40 };
            JamGim.Maju(s, 10000f);
            Assert.IsTrue(KondisiIbu.BeriObat(s));
        }

        [TestCase(1, 1380f)]   // Malam 1 berhenti 23.00 sebelum Tidur
        [TestCase(5, 1470f)]
        [TestCase(6, 1260f)]
        [TestCase(7, 1440f)]
        public void JamBerhentiDiBatasSetiapMalam(int malam, float batas)
        {
            var s = new GameState { MalamKe = malam, MenitGim = JamGim.MulaiMalam };
            JamGim.Majukan(s, 100000f);
            Assert.AreEqual(batas, s.MenitGim);
        }

        [Test]
        public void BatasKerasHanyaMalam6Dan7()
        {
            var malam5 = new GameState { MalamKe = 5, MenitGim = JamGim.BatasLunak };
            var malam6 = new GameState { MalamKe = 6, MenitGim = JamGim.Jam21 };
            Assert.IsFalse(JamGim.BatasKerasTercapai(malam5));
            Assert.IsTrue(JamGim.BatasKerasTercapai(malam6));
        }

        [Test]
        public void WaktuHabisMalam7MemicuEnding()
        {
            var s = new GameState { MalamKe = 7, MenitGim = JamGim.Jam23, HasilSidang = HasilSidang.Berhasil };
            JamGim.Maju(s, 100000f);
            Assert.AreEqual(Ending.Terlambat, s.Ending);
        }

        [Test]
        public void SisaWaktuMalam7DalamDetikNyata()
        {
            var s = new GameState { MalamKe = 7, MenitGim = JamGim.Jam23 };
            Assert.AreEqual(250f, JamGim.SisaDetikMalam7(s), 0.001f);
        }

        [TestCase(1260f, "21.00")]
        [TestCase(1050f, "17.30")]
        [TestCase(1470f, "00.30")]
        public void FormatJam(float menit, string teks)
        {
            Assert.AreEqual(teks, JamGim.Format(menit));
        }

        [TestCase(1, 1259f, false)]
        [TestCase(1, 1260f, true)]
        [TestCase(1, 1319f, true)]
        [TestCase(1, 1320f, false)]
        [TestCase(6, 1200f, true)]
        [TestCase(6, 1260f, false)]
        [TestCase(0, 1260f, false)]
        public void JendelaObat(int malam, float menit, bool boleh)
        {
            Assert.AreEqual(boleh, JamGim.DalamJendelaObat(new GameState { MalamKe = malam, MenitGim = menit }));
        }

        [Test]
        public void ObatMenambah2HanyaSekaliSemalam()
        {
            var s = new GameState { MalamKe = 2, MenitGim = JamGim.Jam21, KondisiIbu = 40 };
            Assert.IsTrue(KondisiIbu.BeriObat(s));
            Assert.IsFalse(KondisiIbu.BeriObat(s));
            Assert.AreEqual(42, s.KondisiIbu);
        }

        [Test]
        public void ObatDiLuarJendelaTidakMenambah()
        {
            var s = new GameState { MalamKe = 2, MenitGim = JamGim.Jam22, KondisiIbu = 40 };
            Assert.IsFalse(KondisiIbu.BeriObat(s));
            Assert.AreEqual(40, s.KondisiIbu);
        }

        [TestCase(1, 1260f, 1320f)]
        [TestCase(5, 1260f, 1320f)]
        [TestCase(6, 1200f, 1260f)]
        public void MulaiDanAkhirJendelaObat(int malam, float mulai, float akhir)
        {
            Assert.AreEqual(mulai, JamGim.MulaiJendelaObat(malam));
            Assert.AreEqual(akhir, JamGim.AkhirJendelaObat(malam));
            Assert.IsTrue(JamGim.DalamJendelaObat(new GameState { MalamKe = malam, MenitGim = mulai }));
            Assert.IsFalse(JamGim.DalamJendelaObat(new GameState { MalamKe = malam, MenitGim = akhir }));
        }

        static GameState Malam1SetelahMakan(float menit, bool obat = false)
        {
            var s = new GameState { MalamKe = 1, MenitGim = menit, ObatSudahDiberikan = obat };
            TujuanMalam.Selesaikan(s, TujuanMalam.MakanBersama);
            return s;
        }


        [Test]
        public void JamMalam1BerhentiDi23SebelumTidur()
        {
            var s = new GameState { MalamKe = 1, MenitGim = JamGim.Jam23 - 1 };
            JamGim.Majukan(s, 30);
            Assert.AreEqual(JamGim.Jam23, s.MenitGim);
            TujuanMalam.Selesaikan(s, TujuanMalam.Tidur);
            JamGim.Majukan(s, 30);
            Assert.AreEqual(JamGim.Jam23 + 30, s.MenitGim);
        }

        [Test]
        public void TidurSampai23MengumumkanJam()
        {
            var s = Malam1SetelahMakan(JamGim.Jam21 + 10f, obat: true);
            bool jam = false;
            s.Berubah += p => jam |= p == Perubahan.Jam;
            JamGim.TidurSampai23(s);
            Assert.AreEqual(JamGim.Jam23, s.MenitGim);
            Assert.IsTrue(jam);
        }

        [TestCase(20 * 60 + 50f, false, 21 * 60f)]
        [TestCase(21 * 60 + 40f, false, 22 * 60f)]
        [TestCase(21 * 60 + 40f, true, 22 * 60 + 10f)]
        [TestCase(22 * 60 + 50f, true, 23 * 60f)]
        public void LompatAktivitasDijepit(float awal, bool obat, float akhir)
        {
            var s = new GameState { MalamKe = 1, MenitGim = awal, ObatSudahDiberikan = obat };
            JamGim.LompatAktivitas(s, 30);
            Assert.AreEqual(akhir, s.MenitGim);
        }

        [TestCase(19 * 60f, false, 21 * 60 + 15f)]
        [TestCase(21 * 60 + 20f, true, 21 * 60 + 35f)]
        [TestCase(21 * 60 + 40f, false, 21 * 60 + 45f)]
        [TestCase(21 * 60 + 50f, false, 21 * 60 + 50f)]
        [TestCase(22 * 60 + 10f, false, 22 * 60 + 25f)]
        public void LompatNontonTv(float awal, bool obat, float akhir)
        {
            var s = new GameState { MalamKe = 4, MenitGim = awal, ObatSudahDiberikan = obat };
            JamGim.LompatNontonTv(s);
            Assert.AreEqual(akhir, s.MenitGim);
        }


        [Test]
        public void WiryoDatangLangsungSetelahAksara()
        {
            var s = new GameState { MalamKe = 2, MenitGim = 19 * 60f };
            Assert.IsFalse(JamGim.SaatnyaWiryoDatang(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.BacaAksara);
            Assert.IsTrue(JamGim.SaatnyaWiryoDatang(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.PilihanWiryo);
            Assert.IsFalse(JamGim.SaatnyaWiryoDatang(s));
        }

        // K19-A: Malam 3 tidak ditutup sebelum obat diberikan atau jendela obat lewat.
        [TestCase(false, 1200f, false)]   // 20.00, belum waktunya
        [TestCase(true, 1265f, true)]     // obat sudah diberikan
        [TestCase(false, 1320f, true)]    // 22.00, jendela lewat
        public void ObatSelesaiSetelahDiberikanAtauJendelaLewat(bool obat, float menit, bool selesai)
        {
            var s = new GameState { MalamKe = 3, MenitGim = menit, ObatSudahDiberikan = obat };
            Assert.AreEqual(selesai, JamGim.ObatSelesai(s));
        }
    }
}
