using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class GenggamanTests
    {
        static GameState Punya(params string[] ids)
        {
            var s = new GameState();
            foreach (var i in ids) Inventaris.Tambah(s, i);
            return s;
        }

        [Test]
        public void SlotHanyaBarangBisaDipegangSesuaiUrutanDimiliki()
        {
            var s = Punya(Inventaris.ObatIbu, Inventaris.Tang, Inventaris.TanggaBambu, Inventaris.Linggis);
            CollectionAssert.AreEqual(new[] { Inventaris.Tang, Inventaris.Linggis }, Genggaman.Slot(s));
        }

        [Test]
        public void GulirMajuBerputarMelewatiKosong()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            var g = new Genggaman();
            Assert.IsNull(g.Dipegang);
            g.Gulir(s, 1); Assert.AreEqual(Inventaris.Tang, g.Dipegang);
            g.Gulir(s, 1); Assert.AreEqual(Inventaris.Linggis, g.Dipegang);
            g.Gulir(s, 1); Assert.IsNull(g.Dipegang);
            g.Gulir(s, 1); Assert.AreEqual(Inventaris.Tang, g.Dipegang);
        }

        [Test]
        public void GulirMundurBerputar()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            var g = new Genggaman();
            g.Gulir(s, -1); Assert.AreEqual(Inventaris.Linggis, g.Dipegang);
            g.Gulir(s, -1); Assert.AreEqual(Inventaris.Tang, g.Dipegang);
            g.Gulir(s, -1); Assert.IsNull(g.Dipegang);
        }

        [Test]
        public void BarangBaruLangsungDipilih()
        {
            var s = Punya(Inventaris.Tang);
            var g = new Genggaman();
            Inventaris.Tambah(s, Inventaris.Pacul);
            g.BarangBaru(s, Inventaris.Pacul);
            Assert.AreEqual(Inventaris.Pacul, g.Dipegang);
        }

        [Test]
        public void BarangTakBisaDipegangDiabaikan()
        {
            var s = Punya(Inventaris.Tang, Inventaris.ObatIbu);
            var g = new Genggaman();
            g.Gulir(s, 1);
            g.BarangBaru(s, Inventaris.ObatIbu);
            Assert.AreEqual(Inventaris.Tang, g.Dipegang);
            Assert.IsFalse(Genggaman.BisaDipegang(Inventaris.ObatIbu));
            Assert.IsTrue(Genggaman.BisaDipegang(Inventaris.Tang));
        }

        [Test]
        public void BarangHilangJatuhKeKosong()
        {
            var s = Punya(Inventaris.Tang);
            var g = new Genggaman();
            g.Gulir(s, 1);
            Inventaris.Hapus(s, Inventaris.Tang);
            g.Periksa(s);
            Assert.IsNull(g.Dipegang);
        }

        [Test]
        public void InventarisKosongGulirTetapKosong()
        {
            var s = new GameState();
            var g = new Genggaman();
            g.Gulir(s, 1); Assert.IsNull(g.Dipegang);
            g.Gulir(s, -1); Assert.IsNull(g.Dipegang);
        }
    }
}
