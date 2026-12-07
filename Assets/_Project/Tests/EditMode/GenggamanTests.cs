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
        public void SlotLimaKotakDenganKotakPertamaTanganKosong()
        {
            var s = Punya(Inventaris.ObatIbu, Inventaris.Tang, Inventaris.TanggaBambu, Inventaris.Linggis);
            CollectionAssert.AreEqual(new[] { null, Inventaris.Tang, Inventaris.Linggis, null, null }, Genggaman.Slot(s));
        }

        [Test]
        public void GulirMajuBerputarDiLimaKotak()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            var g = new Genggaman();
            Assert.IsNull(g.Dipegang);
            Assert.AreEqual(0, g.Indeks);
            g.Gulir(s, 1); Assert.AreEqual(Inventaris.Tang, g.Dipegang);
            g.Gulir(s, 1); Assert.AreEqual(Inventaris.Linggis, g.Dipegang);
            g.Gulir(s, 1); Assert.IsNull(g.Dipegang); Assert.AreEqual(3, g.Indeks);
            g.Gulir(s, 1); g.Gulir(s, 1); Assert.AreEqual(0, g.Indeks);
            g.Gulir(s, 1); Assert.AreEqual(Inventaris.Tang, g.Dipegang);
        }

        [Test]
        public void GulirMundurBerputar()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            var g = new Genggaman();
            g.Gulir(s, -1); Assert.AreEqual(4, g.Indeks); Assert.IsNull(g.Dipegang);
            g.Gulir(s, -1); g.Gulir(s, -1); Assert.AreEqual(Inventaris.Linggis, g.Dipegang);
        }

        [Test]
        public void PilihKotak()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            var g = new Genggaman();
            g.Pilih(s, 2); Assert.AreEqual(Inventaris.Linggis, g.Dipegang);
            g.Pilih(s, 3); Assert.IsNull(g.Dipegang); Assert.AreEqual(3, g.Indeks);
            g.Pilih(s, 0); Assert.IsNull(g.Dipegang);
            g.Pilih(s, 9); Assert.AreEqual(0, g.Indeks);   // di luar 0..4 diabaikan
        }

        [Test]
        public void BarangBaruMasukKotakKosongPertamaDanDipegang()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            Inventaris.Hapus(s, Inventaris.Tang);
            var g = new Genggaman();
            Inventaris.Tambah(s, Inventaris.Pacul);
            g.BarangBaru(s, Inventaris.Pacul);
            Assert.AreEqual(Inventaris.Pacul, s.Hotbar[0]);
            Assert.AreEqual(Inventaris.Pacul, g.Dipegang);
            Assert.AreEqual(1, g.Indeks);
        }

        [Test]
        public void HotbarPenuhBarangBaruTetapDiInventaris()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis, Inventaris.Pacul, Inventaris.Galah);
            var g = new Genggaman();
            g.Pilih(s, 1);
            Inventaris.Tambah(s, Inventaris.Pengait);
            g.BarangBaru(s, Inventaris.Pengait);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.Pengait));
            CollectionAssert.DoesNotContain(s.Hotbar, Inventaris.Pengait);
            Assert.AreEqual(Inventaris.Tang, g.Dipegang);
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

        [TestCase(Inventaris.Garam)]
        [TestCase(Inventaris.DaunKelor)]
        [TestCase(Inventaris.KorekApi)]
        [TestCase(Inventaris.BambuKuning)]
        [TestCase(Inventaris.Abu)]
        [TestCase(Inventaris.MangkukMie)]
        [TestCase(Inventaris.MediaM1)]
        [TestCase(Inventaris.MediaM7)]
        public void BahanRitualMangkukDanMediaBisaDipegang(string id)
        {
            Assert.IsTrue(Genggaman.BisaDipegang(id));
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
            Assert.AreEqual(0, g.Indeks);
            Assert.IsNull(s.Hotbar[0]);
        }

        [Test]
        public void TukarMenaruhBarangInventarisKeKotak()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis, Inventaris.Pacul, Inventaris.Galah, Inventaris.Pengait);
            Assert.IsTrue(Genggaman.Tukar(s, 2, Inventaris.Pengait));
            CollectionAssert.AreEqual(new[] { null, Inventaris.Tang, Inventaris.Pengait, Inventaris.Pacul, Inventaris.Galah }, Genggaman.Slot(s));
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.Linggis));   // keluar dari hotbar, tetap di inventaris
        }

        [Test]
        public void TukarBarangDariKotakLainBertukarTempat()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            Assert.IsTrue(Genggaman.Tukar(s, 4, Inventaris.Tang));
            CollectionAssert.AreEqual(new[] { null, null, Inventaris.Linggis, null, Inventaris.Tang }, Genggaman.Slot(s));
            Assert.IsTrue(Genggaman.Tukar(s, 2, Inventaris.Tang));
            CollectionAssert.AreEqual(new[] { null, null, Inventaris.Tang, null, Inventaris.Linggis }, Genggaman.Slot(s));
        }

        [Test]
        public void TukarNullMengosongkanKotak()
        {
            var s = Punya(Inventaris.Tang);
            Assert.IsTrue(Genggaman.Tukar(s, 1, null));
            Assert.IsNull(s.Hotbar[0]);
        }

        [Test]
        public void TukarDitolakUntukBarangTakDimilikiAtauTakBisaDipegangAtauKotakSalah()
        {
            var s = Punya(Inventaris.ObatIbu, Inventaris.Tang);
            Assert.IsFalse(Genggaman.Tukar(s, 2, Inventaris.Linggis));
            Assert.IsFalse(Genggaman.Tukar(s, 2, Inventaris.ObatIbu));
            Assert.IsFalse(Genggaman.Tukar(s, 0, Inventaris.Tang));
            Assert.IsFalse(Genggaman.Tukar(s, 5, Inventaris.Tang));
            CollectionAssert.AreEqual(new[] { null, Inventaris.Tang, null, null, null }, Genggaman.Slot(s));
        }

        [Test]
        public void TukarKeKotakYangDipegangMengubahTangan()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            var g = new Genggaman();
            g.Pilih(s, 1);
            Genggaman.Tukar(s, 1, Inventaris.Linggis);
            g.Periksa(s);
            Assert.AreEqual(Inventaris.Linggis, g.Dipegang);
        }

        [Test]
        public void InventarisKosongGulirTetapKosong()
        {
            var s = new GameState();
            var g = new Genggaman();
            g.Gulir(s, 1); Assert.IsNull(g.Dipegang);
            g.Gulir(s, -1); Assert.IsNull(g.Dipegang);
        }

        [Test]
        public void TambahDenganGantiMemakaiKotakBarangItuBilaPenuh()
        {
            var s = Punya(Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.BambuKuning);
            Inventaris.Tambah(s, Inventaris.Abu, Inventaris.BambuKuning);
            CollectionAssert.AreEqual(new[] { Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.Abu }, s.Hotbar);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.BambuKuning));   // bambu tetap di inventaris
            var g = new Genggaman();
            g.BarangBaru(s, Inventaris.Abu);
            Assert.AreEqual(Inventaris.Abu, g.Dipegang);
        }

        [Test]
        public void TambahDenganGantiMemakaiKotakKosongBilaAda()
        {
            var s = Punya(Inventaris.Garam, Inventaris.BambuKuning);
            Inventaris.Tambah(s, Inventaris.Abu, Inventaris.BambuKuning);
            CollectionAssert.AreEqual(new[] { Inventaris.Garam, Inventaris.BambuKuning, Inventaris.Abu, null }, s.Hotbar);
        }

        [Test]
        public void TaruhGantiGagalBilaBarangDigantiTidakDiHotbar()
        {
            var s = Punya(Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.Tang, Inventaris.BambuKuning);
            Inventaris.Tambah(s, Inventaris.Abu, Inventaris.BambuKuning);   // bambu tidak di hotbar (penuh sebelumnya)
            Assert.AreEqual(-1, System.Array.IndexOf(s.Hotbar, Inventaris.Abu));
            Assert.AreEqual(-1, Genggaman.TaruhGanti(s, Inventaris.Abu, null));
        }

        [Test]
        public void HapusMengisiKotakKosongDenganBarangPertamaDiLuarHotbar()
        {
            var s = Punya(Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.BambuKuning);
            Inventaris.Tambah(s, Inventaris.Abu, Inventaris.BambuKuning);
            Inventaris.Hapus(s, Inventaris.Abu);
            CollectionAssert.AreEqual(new[] { Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.BambuKuning }, s.Hotbar);
        }

        [Test]
        public void HapusHanyaMengisiKotakYangDikosongkan()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis, Inventaris.Pacul, Inventaris.Galah, Inventaris.ObatIbu, Inventaris.KunciLaci, Inventaris.TaliTambang);
            Genggaman.Tukar(s, 4, null);   // kotak 4 sengaja dikosongkan pemain
            Inventaris.Hapus(s, Inventaris.Linggis);
            CollectionAssert.AreEqual(new[] { Inventaris.Tang, Inventaris.Galah, Inventaris.Pacul, null }, s.Hotbar);
        }

        [Test]
        public void HapusTanpaPenggantiMembiarkanKotakKosong()
        {
            var s = Punya(Inventaris.Tang, Inventaris.Linggis);
            Inventaris.Hapus(s, Inventaris.Tang);
            CollectionAssert.AreEqual(new[] { null, Inventaris.Linggis, null, null }, s.Hotbar);
        }
    }
}
