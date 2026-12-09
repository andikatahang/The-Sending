using System;
using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class InventarisTests
    {
        [Test]
        public void StateBaruTanpaBarang()
        {
            Assert.IsEmpty(new GameState().Barang);
        }

        [Test]
        public void TambahMenyimpanDanMengumumkan()
        {
            var s = new GameState();
            Perubahan? terakhir = null;
            s.Berubah += p => terakhir = p;

            Inventaris.Tambah(s, Inventaris.ObatIbu);

            Assert.IsTrue(Inventaris.Punya(s, Inventaris.ObatIbu));
            Assert.IsFalse(Inventaris.Punya(s, Inventaris.MapSertifikat));
            Assert.AreEqual(Perubahan.Barang, terakhir);
        }

        [Test]
        public void TambahDuaKaliTidakMenggandakan()
        {
            var s = new GameState();
            int jumlahEvent = 0;
            s.Berubah += p => jumlahEvent++;

            Inventaris.Tambah(s, Inventaris.ObatIbu);
            Inventaris.Tambah(s, Inventaris.ObatIbu);

            Assert.AreEqual(1, s.Barang.Count);
            Assert.AreEqual(1, jumlahEvent);
        }

        [Test]
        public void BarangTidakDikenalDitolak()
        {
            var s = new GameState();
            Assert.Throws<ArgumentException>(() => Inventaris.Tambah(s, "Linggis?"));
            Assert.IsEmpty(s.Barang);
        }

        [TestCase(Inventaris.ObatIbu)]
        [TestCase(Inventaris.BukuHarianAyah)]
        [TestCase(Inventaris.MapSertifikat)]
        [TestCase(Inventaris.KunciGudang)]
        [TestCase(Inventaris.Linggis)]
        [TestCase(Inventaris.Tang)]
        [TestCase(Inventaris.Garam)]
        [TestCase(Inventaris.DaunKelor)]
        [TestCase(Inventaris.KorekApi)]
        [TestCase(Inventaris.BambuKuning)]
        [TestCase(Inventaris.Abu)]
        [TestCase(Inventaris.MangkukMie)]
        public void SetiapBarangPunyaNamaDanKeterangan(string id)
        {
            Assert.IsTrue(Inventaris.Dikenal(id));
            Assert.IsNotEmpty(Inventaris.Nama(id));
            Assert.IsNotEmpty(Inventaris.Keterangan(id));
        }

        [Test]
        public void NamaBarangTidakDikenalDitolak()
        {
            Assert.IsFalse(Inventaris.Dikenal("X"));
            Assert.IsFalse(Inventaris.Dikenal(null));
            Assert.Throws<ArgumentException>(() => Inventaris.Nama("X"));
        }

        [TestCase(Inventaris.TaliTambang)]
        [TestCase(Inventaris.Pengait)]
        [TestCase(Inventaris.TanggaBambu)]
        public void BarangMalam4Dikenal(string id)
        {
            Assert.IsTrue(Inventaris.Dikenal(id));
            Assert.IsNotEmpty(Inventaris.Nama(id));
            Assert.IsNotEmpty(Inventaris.Keterangan(id));
        }

        [Test]
        public void MenambahBarangMalam4MasukInventaris()
        {
            var s = new GameState();
            Inventaris.Tambah(s, Inventaris.TaliTambang);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.TaliTambang));
        }

        [TestCase(Inventaris.Pacul)]
        [TestCase(Inventaris.Galah)]
        [TestCase(Inventaris.TehHangat)]
        [TestCase(Inventaris.SisaMakanan)]
        [TestCase(Inventaris.KunciLaci)]
        public void BarangMalam5Dikenal(string id)
        {
            Assert.IsTrue(Inventaris.Dikenal(id));
            Assert.IsNotEmpty(Inventaris.Nama(id));
            Assert.IsNotEmpty(Inventaris.Keterangan(id));
        }

        [Test]
        public void SetiapMediaPunyaBarangDenganNamaDanKeterangan()
        {
            for (int m = 0; m < Kode.JumlahMedia; m++)
            {
                string id = Inventaris.Media(m);
                Assert.IsTrue(Inventaris.Dikenal(id), id);
                Assert.IsNotEmpty(Inventaris.Nama(id));
                Assert.IsNotEmpty(Inventaris.Keterangan(id));
            }
            Assert.AreEqual(Inventaris.MediaM1, Inventaris.Media(Kode.M1));
            Assert.AreEqual(Inventaris.MediaM7, Inventaris.Media(Kode.M7));
        }

        [Test]
        public void TambahMenaruhBarangBisaDipegangDiKotakKosong()
        {
            var s = new GameState();
            Inventaris.Tambah(s, Inventaris.ObatIbu);
            Inventaris.Tambah(s, Inventaris.Tang);
            CollectionAssert.AreEqual(new[] { Inventaris.Tang, null, null, null }, s.Hotbar);
        }

        [Test]
        public void HapusJugaMengosongkanKotakHotbar()
        {
            var s = new GameState();
            Inventaris.Tambah(s, Inventaris.Tang);
            Inventaris.Hapus(s, Inventaris.Tang);
            CollectionAssert.AreEqual(new string[4], s.Hotbar);
        }

        [Test]
        public void TehDiberikanKeLarasHilangDariHotbar()
        {
            var s = new GameState { LarasMengunciDiri = true };
            Inventaris.Tambah(s, Inventaris.TehHangat);
            Assert.IsTrue(KesaksianLaras.BeriTeh(s));
            CollectionAssert.DoesNotContain(s.Hotbar, Inventaris.TehHangat);
        }
    }
}
