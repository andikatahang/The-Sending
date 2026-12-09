using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class PintuDepanRumahTests
    {
        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        public void MalamAwalTerkunci(int malam)
        {
            Assert.AreEqual(PintuDepanRumah.PesanMalam, PintuDepanRumah.AlasanTerkunci(new GameState { MalamKe = malam }, false));
        }

        [Test]
        public void Malam3HanyaTerbukaSetelahPakuSampaiBerkunjung()
        {
            var s = new GameState { MalamKe = 3 };
            Assert.AreEqual(PintuDepanRumah.PesanIbuMenjerit, PintuDepanRumah.AlasanTerkunci(s, false));
            TujuanMalam.Selesaikan(s, TujuanMalam.CabutPaku);
            Assert.IsNull(PintuDepanRumah.AlasanTerkunci(s, false));
            TujuanMalam.Selesaikan(s, TujuanMalam.KunjungiSumi);
            Assert.AreEqual(PintuDepanRumah.PesanLarut, PintuDepanRumah.AlasanTerkunci(s, false));
        }

        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        public void Malam4Sampai6Terbuka(int malam)
        {
            Assert.IsNull(PintuDepanRumah.AlasanTerkunci(new GameState { MalamKe = malam }, false));
        }

        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void SosokAktifMengunci(int malam)
        {
            var s = new GameState { MalamKe = malam };
            TujuanMalam.Selesaikan(s, TujuanMalam.CabutPaku);
            Assert.AreEqual(PintuDepanRumah.PesanSosok, PintuDepanRumah.AlasanTerkunci(s, true));
        }

        [Test]
        public void Malam7TidakPernahLewatPintuBiasa()
        {
            var s = new GameState { MalamKe = 7 };
            Assert.AreEqual(PintuDepanRumah.PesanWatuireng, PintuDepanRumah.AlasanTerkunci(s, false));
            s.LolosKejaranWiryo = true;
            Assert.AreEqual(PintuDepanRumah.PesanBuSumiMenunggu, PintuDepanRumah.AlasanTerkunci(s, false));
        }

        [Test]
        public void DariLuarTerkunciHanyaDiPrologSebelumTiba()
        {
            var s = new GameState { MalamKe = 0 };
            Assert.AreEqual(PintuDepanRumah.PesanBelumTiba, PintuDepanRumah.AlasanTerkunciDariLuar(s));
            TujuanMalam.Selesaikan(s, TujuanMalam.TibaDiRumah);
            Assert.IsNull(PintuDepanRumah.AlasanTerkunciDariLuar(s));
            Assert.IsNull(PintuDepanRumah.AlasanTerkunciDariLuar(new GameState { MalamKe = 3 }));
        }
    }
}
