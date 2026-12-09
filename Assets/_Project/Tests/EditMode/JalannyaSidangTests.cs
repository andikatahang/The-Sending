using System;
using System.Collections.Generic;
using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class JalannyaSidangTests
    {
        static GameState Malam6(params int[] bukti)
        {
            var s = new GameState { MalamKe = 6, MenitGim = JamGim.Jam21 };
            foreach (var b in bukti) s.BuktiKunci[b] = true;
            return s;
        }

        [Test]
        public void DuaBenarDariTigaBerhasilDanTujuanSelesai()
        {
            var s = Malam6(Kode.B4, Kode.B3);
            var j = new JalannyaSidang(s);
            Assert.IsTrue(j.Jawab(ItemPapan.Bukti(Kode.B4)));
            Assert.IsFalse(j.Jawab(ItemPapan.Bukti(Kode.B3)));   // B3 bukan bukti tuduhan kedua
            Assert.IsTrue(j.Jawab(ItemPapan.Bukti(Kode.B3)));
            Assert.AreEqual(2, j.Benar);
            Assert.IsTrue(j.Selesai);
            Assert.AreEqual(HasilSidang.Berhasil, s.HasilSidang);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.SidangWarga));
        }

        [Test]
        public void SatuBenarGagalDanMasukJalurFitnah()
        {
            var s = Malam6(Kode.B4);
            var j = new JalannyaSidang(s);
            j.Jawab(ItemPapan.Bukti(Kode.B4));
            j.Jawab(ItemPapan.Katanya(Kode.K1));
            j.Jawab(ItemPapan.Katanya(Kode.K1));
            Assert.AreEqual(HasilSidang.Gagal, s.HasilSidang);
            Assert.IsTrue(s.JalurFitnah);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.SidangWarga));
        }

        // CL Fase 0B: tujuan SidangWarga hanya ditandai setelah hasil ditetapkan.
        [Test]
        public void HasilBelumDitetapkanSebelumTuduhanKetiga()
        {
            var s = Malam6(Kode.B4, Kode.B7);
            var j = new JalannyaSidang(s);
            j.Jawab(ItemPapan.Bukti(Kode.B4));
            j.Jawab(ItemPapan.Bukti(Kode.B7));
            Assert.AreEqual(2, j.Tuduhan);
            Assert.IsFalse(j.Selesai);
            Assert.AreEqual(HasilSidang.Belum, s.HasilSidang);
            Assert.IsFalse(TujuanMalam.Sudah(s, TujuanMalam.SidangWarga));
        }

        [Test]
        public void DiamKapanPunLangsungGagal()
        {
            var s = Malam6(Kode.B4);
            var j = new JalannyaSidang(s);
            j.Jawab(ItemPapan.Bukti(Kode.B4));
            j.Diam();
            Assert.AreEqual(HasilSidang.Diam, s.HasilSidang);
            Assert.IsTrue(j.Selesai);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.SidangWarga));
        }

        [Test]
        public void IkutMenuduhLangsungGagal()
        {
            var s = Malam6();
            new JalannyaSidang(s).IkutMenuduh();
            Assert.AreEqual(HasilSidang.Menuduh, s.HasilSidang);
            Assert.IsTrue(s.JalurFitnah);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.SidangWarga));
        }

        [Test]
        public void TidakBisaMenjawabSetelahSelesai()
        {
            var s = Malam6(Kode.B4);
            var j = new JalannyaSidang(s);
            j.Diam();
            Assert.Throws<InvalidOperationException>(() => j.Jawab(ItemPapan.Bukti(Kode.B4)));
            Assert.Throws<InvalidOperationException>(() => new JalannyaSidang(s));
        }

        // Butir 32: sidang lewat dialog pilihan (maks 4): bukti valid (maks 2), satu item lain, lalu "Diam saja".
        [Test]
        public void PilihanDialogBuktiValidMaksDuaSatuLainDanDiamTerakhir()
        {
            var s = Malam6(Kode.B1, Kode.B6, Kode.B7, Kode.B4);
            s.KatanyaDiketahui[Kode.K1] = true;
            var p = JalannyaSidang.PilihanDialog(s, 1);
            Assert.AreEqual(4, p.Count);
            Assert.AreEqual(JenisPilihanSidang.Diam, p[3].Jenis);
            int valid = 0;
            foreach (var x in p)
                if (x.Jenis == JenisPilihanSidang.Tunjukkan && SidangWarga.JawabanBenar(s, 1, x.Item)) valid++;
            Assert.AreEqual(2, valid);
            Assert.IsTrue(p.Exists(x => x.Jenis == JenisPilihanSidang.Tunjukkan && x.Item.IsKatanya && x.Item.Indeks == Kode.K1));
            Assert.IsFalse(p.Exists(x => x.Jenis == JenisPilihanSidang.IkutMenuduh));
        }

        [Test]
        public void PilihanDialogTetapDanBuktiValidTidakSelaluPertama()
        {
            var s = Malam6(Kode.B1, Kode.B2, Kode.B3, Kode.B4, Kode.B5, Kode.B6, Kode.B7);
            for (int k = 0; k < Kode.JumlahKatanya; k++) s.KatanyaDiketahui[k] = true;
            bool adaYangTidakPertama = false;
            for (int t = 0; t < SidangWarga.JumlahTuduhan; t++)
            {
                var p = JalannyaSidang.PilihanDialog(s, t);
                CollectionAssert.AreEqual(p, JalannyaSidang.PilihanDialog(s, t));   // urutan tetap
                Assert.LessOrEqual(p.Count, 4);
                if (!SidangWarga.JawabanBenar(s, t, p[0].Item)) adaYangTidakPertama = true;
            }
            Assert.IsTrue(adaYangTidakPertama);
        }

        [Test]
        public void TanpaItemApaPunAdaTidakPunyaBuktiDanIkutMenuduhHanyaTuduhanPertama()
        {
            var s = Malam6();
            var p0 = JalannyaSidang.PilihanDialog(s, 0);
            CollectionAssert.AreEqual(new[] { JenisPilihanSidang.TanpaBukti, JenisPilihanSidang.IkutMenuduh, JenisPilihanSidang.Diam },
                p0.ConvertAll(x => x.Jenis));
            var p1 = JalannyaSidang.PilihanDialog(s, 1);
            CollectionAssert.AreEqual(new[] { JenisPilihanSidang.TanpaBukti, JenisPilihanSidang.Diam }, p1.ConvertAll(x => x.Jenis));
        }

        [Test]
        public void TanpaBuktiValidTetapMenawarkanItemLainYangDimiliki()
        {
            var p = JalannyaSidang.PilihanDialog(Malam6(Kode.B2), 0);
            Assert.IsTrue(p.Exists(x => x.Jenis == JenisPilihanSidang.Tunjukkan && !x.Item.IsKatanya && x.Item.Indeks == Kode.B2));
            Assert.IsFalse(p.Exists(x => x.Jenis == JenisPilihanSidang.TanpaBukti));
        }

        [Test]
        public void PilihMemetakanKeJawabDiamDanIkutMenuduh()
        {
            var s = Malam6(Kode.B4);
            var j = new JalannyaSidang(s);
            Assert.IsTrue(j.Pilih(PilihanSidang.Tunjukkan(ItemPapan.Bukti(Kode.B4))));
            Assert.IsFalse(j.Pilih(PilihanSidang.TanpaBukti));
            Assert.AreEqual(2, j.Tuduhan);
            Assert.AreEqual(1, j.Benar);
            Assert.IsFalse(j.Pilih(PilihanSidang.Diam));
            Assert.AreEqual(HasilSidang.Diam, s.HasilSidang);

            var m = Malam6();
            Assert.IsFalse(new JalannyaSidang(m).Pilih(PilihanSidang.IkutMenuduh));
            Assert.AreEqual(HasilSidang.Menuduh, m.HasilSidang);

            var g = Malam6();
            var jg = new JalannyaSidang(g);
            for (int t = 0; t < SidangWarga.JumlahTuduhan; t++) jg.Pilih(PilihanSidang.TanpaBukti);
            Assert.AreEqual(HasilSidang.Gagal, g.HasilSidang);
        }
    }
}
