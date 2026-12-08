using System;
using NUnit.Framework;
using TheSending.Core;

namespace TheSending.Tests
{
    public class MediaDanRitualTests
    {
        static readonly LangkahRitual[] UrutanBenar =
        {
            LangkahRitual.LetakkanMedia, LangkahRitual.TaburGaram, LangkahRitual.TutupKelor,
            LangkahRitual.NyalakanApi, LangkahRitual.AdukBambu, LangkahRitual.KuburAbu,
        };

        static GameState SiapRitual(int media)
        {
            var s = new GameState { MalamKe = 3, KondisiIbu = 40 };
            MediaSantet.Temukan(s, media);
            RitualPenangkal.Pelajari(s, dariBuSumi: true);
            return s;
        }

        [Test]
        public void TemukanMencatatMalamPenemuan()
        {
            var s = new GameState { MalamKe = 2 };
            MediaSantet.Temukan(s, Kode.M1);
            Assert.IsTrue(s.MediaDitemukan[Kode.M1]);
            Assert.AreEqual(2, s.MalamMediaDitemukan[Kode.M1]);
        }

        [Test]
        public void MenyerahkanMediaMengurangi8DanTidakBisaDinetralkan()
        {
            var s = new GameState { MalamKe = 2, KondisiIbu = 48 };
            MediaSantet.Temukan(s, Kode.M1);
            MediaSantet.Serahkan(s, Kode.M1);
            Assert.AreEqual(40, s.KondisiIbu);
            Assert.IsFalse(MediaSantet.BisaDinetralkan(s, Kode.M1));
            Assert.Throws<InvalidOperationException>(() => MediaSantet.Netralkan(s, Kode.M1));
        }

        [Test]
        public void MediaYangBelumDitemukanTidakBisaDiserahkan()
        {
            Assert.Throws<InvalidOperationException>(() => MediaSantet.Serahkan(new GameState(), Kode.M1));
        }

        [Test]
        public void IndeksMediaDiLuarRentangDitolak()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => MediaSantet.Temukan(new GameState(), 7));
        }

        [Test]
        public void RitualDariHalaman4TanpaBahanBelumBisaDimulai()
        {
            var s = new GameState { MalamKe = 3 };
            MediaSantet.Temukan(s, Kode.M1);
            RitualPenangkal.Pelajari(s, dariBuSumi: false);
            Assert.IsFalse(RitualPenangkal.BisaMulai(s, Kode.M1));

            RitualPenangkal.AmbilBahan(s, BahanRitual.Garam);
            RitualPenangkal.AmbilBahan(s, BahanRitual.Kelor);
            RitualPenangkal.AmbilBahan(s, BahanRitual.BambuKuning);
            Assert.IsTrue(RitualPenangkal.BisaMulai(s, Kode.M1));
        }

        [Test]
        public void RitualTanpaPengetahuanDitolak()
        {
            var s = new GameState();
            MediaSantet.Temukan(s, Kode.M1);
            Assert.Throws<InvalidOperationException>(() => new RitualPenangkal(s, Kode.M1));
        }

        [Test]
        public void RitualUrutanBenarMenetralkanMediaDanMenambah8()
        {
            var s = SiapRitual(Kode.M1);
            var r = new RitualPenangkal(s, Kode.M1);
            foreach (var langkah in UrutanBenar) Assert.IsTrue(r.Lakukan(langkah));
            Assert.IsTrue(r.Selesai);
            Assert.IsTrue(s.MediaDinetralkan[Kode.M1]);
            Assert.AreEqual(48, s.KondisiIbu);
        }

        [Test]
        public void RitualSalahUrutanGagalDanHarusDiulang()
        {
            var s = SiapRitual(Kode.M1);
            var r = new RitualPenangkal(s, Kode.M1);
            r.Lakukan(LangkahRitual.LetakkanMedia);
            Assert.IsFalse(r.Lakukan(LangkahRitual.NyalakanApi));
            Assert.AreEqual(0, r.Kemajuan);
            Assert.IsFalse(s.MediaDinetralkan[Kode.M1]);
        }

        [Test]
        public void MediaKeluarDariInventarisSaatDiletakkan()
        {
            var s = SiapRitual(Kode.M1);
            Inventaris.Tambah(s, Inventaris.Media(Kode.M1));
            var r = new RitualPenangkal(s, Kode.M1);
            Assert.IsTrue(r.Lakukan(LangkahRitual.LetakkanMedia));
            Assert.IsFalse(Inventaris.Punya(s, Inventaris.Media(Kode.M1)));
            CollectionAssert.DoesNotContain(s.Hotbar, Inventaris.Media(Kode.M1));
        }

        [Test]
        public void RitualGagalMengembalikanMedia()
        {
            var s = SiapRitual(Kode.M1);
            Inventaris.Tambah(s, Inventaris.Media(Kode.M1));
            var r = new RitualPenangkal(s, Kode.M1);
            r.Lakukan(LangkahRitual.LetakkanMedia);
            Assert.IsFalse(r.Lakukan(LangkahRitual.NyalakanApi));
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.Media(Kode.M1)));
        }

        [Test]
        public void BatalkanMengembalikanMedia()
        {
            var s = SiapRitual(Kode.M1);
            Inventaris.Tambah(s, Inventaris.Media(Kode.M1));
            var r = new RitualPenangkal(s, Kode.M1);
            r.Lakukan(LangkahRitual.LetakkanMedia);
            r.Batalkan();
            r.Batalkan();
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.Media(Kode.M1)));
            Assert.AreEqual(1, s.Barang.FindAll(b => b == Inventaris.Media(Kode.M1)).Count);
        }

        [Test]
        public void CheckpointSaatMediaDiAngloMemulihkanMediaSaatMuat()
        {
            var s = SiapRitual(Kode.M1);
            Inventaris.Tambah(s, Inventaris.Media(Kode.M1));
            new RitualPenangkal(s, Kode.M1).Lakukan(LangkahRitual.LetakkanMedia);
            var muat = SaveData.DariJson(SaveData.KeJson(s));
            Assert.IsTrue(Inventaris.Punya(muat, Inventaris.Media(Kode.M1)));
            Assert.IsFalse(muat.MediaDinetralkan[Kode.M1]);
        }

        [Test]
        public void RitualSelesaiTidakMengembalikanMedia()
        {
            var s = SiapRitual(Kode.M1);
            Inventaris.Tambah(s, Inventaris.Media(Kode.M1));
            var r = new RitualPenangkal(s, Kode.M1);
            foreach (var langkah in UrutanBenar) r.Lakukan(langkah);
            r.Batalkan();
            Assert.IsFalse(Inventaris.Punya(s, Inventaris.Media(Kode.M1)));
            Assert.IsTrue(s.MediaDinetralkan[Kode.M1]);
        }

        [Test]
        public void MediaYangSudahDinetralkanTidakMenambahLagi()
        {
            var s = SiapRitual(Kode.M1);
            MediaSantet.Netralkan(s, Kode.M1);
            Assert.IsFalse(RitualPenangkal.BisaMulai(s, Kode.M1));
            Assert.Throws<InvalidOperationException>(() => MediaSantet.Netralkan(s, Kode.M1));
        }

        [Test]
        public void RitualMalam3MenyelesaikanTujuanRitualPertama()
        {
            var s = SiapRitual(Kode.M1);
            var r = new RitualPenangkal(s, Kode.M1);
            foreach (var langkah in UrutanBenar) r.Lakukan(langkah);
            Assert.IsTrue(TujuanMalam.Sudah(s, TujuanMalam.RitualPertama));
        }

        [Test]
        public void PakuBaruBisaDinetralkanSetelahKetujuhnyaDicabut()
        {
            var s = SiapRitual(Kode.M2);
            Assert.IsFalse(RitualPenangkal.BisaMulai(s, Kode.M2));
            foreach (var h in KalenderJawa.UrutanPaku(TujuhPaku.MalamPaku)) TujuhPaku.Cabut(s, h);
            Assert.IsTrue(RitualPenangkal.BisaMulai(s, Kode.M2));
        }

        // K25-B: anglo memuat media dengan nomor terendah yang bisa dinetralkan.
        [Test]
        public void MediaBerikutnyaAdalahNomorTerendahYangBisaDinetralkan()
        {
            var s = SiapRitual(Kode.M1);
            MediaSantet.Temukan(s, Kode.M2);
            Assert.AreEqual(Kode.M1, RitualPenangkal.MediaBerikutnya(s));   // paku belum tercabut
            MediaSantet.Netralkan(s, Kode.M1);
            Assert.AreEqual(-1, RitualPenangkal.MediaBerikutnya(s));
            foreach (var h in KalenderJawa.UrutanPaku(TujuhPaku.MalamPaku)) TujuhPaku.Cabut(s, h);
            Assert.AreEqual(Kode.M2, RitualPenangkal.MediaBerikutnya(s));
        }

        [Test]
        public void TanpaPengetahuanTidakAdaMediaBerikutnya()
        {
            var s = new GameState { MalamKe = 3 };
            MediaSantet.Temukan(s, Kode.M1);
            Assert.AreEqual(-1, RitualPenangkal.MediaBerikutnya(s));
        }

        [Test]
        public void MenetralkanKendiIndukMenandaiRitualTerakhirSelesai()
        {
            var s = SiapRitual(Kode.M7);
            MediaSantet.Netralkan(s, Kode.M7);
            Assert.IsTrue(s.RitualTerakhirSelesai);
        }

        [Test]
        public void MediaDitemukanMasukInventarisDanHilangSaatDinetralkan()
        {
            var s = SiapRitual(Kode.M1);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.MediaM1));
            MediaSantet.Netralkan(s, Kode.M1);
            Assert.IsFalse(Inventaris.Punya(s, Inventaris.MediaM1));
        }

        [Test]
        public void MediaDiserahkanHilangDariInventaris()
        {
            var s = new GameState { MalamKe = 2 };
            MediaSantet.Temukan(s, Kode.M1);
            MediaSantet.Serahkan(s, Kode.M1);
            Assert.IsFalse(Inventaris.Punya(s, Inventaris.MediaM1));
            CollectionAssert.DoesNotContain(s.Hotbar, Inventaris.MediaM1);
        }

        [Test]
        public void AmbilGaramJugaMemberiKorekApi()
        {
            var s = new GameState();
            RitualPenangkal.AmbilBahan(s, BahanRitual.Garam);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.Garam));
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.KorekApi));
            RitualPenangkal.AmbilBahan(s, BahanRitual.Kelor);
            RitualPenangkal.AmbilBahan(s, BahanRitual.BambuKuning);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.DaunKelor));
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.BambuKuning));
        }

        [Test]
        public void BahanDariBuSumiMasukInventaris()
        {
            var s = new GameState();
            RitualPenangkal.Pelajari(s, dariBuSumi: true);
            foreach (var id in new[] { Inventaris.Garam, Inventaris.DaunKelor, Inventaris.KorekApi, Inventaris.BambuKuning })
                Assert.IsTrue(Inventaris.Punya(s, id), id);
        }

        [Test]
        public void BahanLengkapMembacaInventaris()
        {
            var s = new GameState();
            for (int i = 0; i < s.BahanRitual.Length; i++) s.BahanRitual[i] = true;
            Assert.IsFalse(RitualPenangkal.BahanLengkap(s));   // tanda lama saja tidak cukup
            RitualPenangkal.Pelajari(s, dariBuSumi: true);
            Inventaris.Hapus(s, Inventaris.KorekApi);
            Assert.IsFalse(RitualPenangkal.BahanLengkap(s));
        }

        [Test]
        public void BahanTidakHabisDanAbuHilangSaatDikubur()
        {
            var s = SiapRitual(Kode.M1);
            var r = new RitualPenangkal(s, Kode.M1);
            for (int i = 0; i < 5; i++) r.Lakukan(UrutanBenar[i]);
            Inventaris.Tambah(s, Inventaris.Abu);
            r.Lakukan(LangkahRitual.KuburAbu);
            Assert.IsFalse(Inventaris.Punya(s, Inventaris.Abu));
            Assert.IsTrue(RitualPenangkal.BahanLengkap(s));
        }

        // Malam 3: hotbar biasanya penuh (kunci gudang, linggis, tang, paku); bahan menggantikan barang yang tak dipakai lagi.
        [Test]
        public void BahanMenggantikanKunciGudangLaluLinggisSaatHotbarPenuh()
        {
            var s = new GameState { MalamKe = 3 };
            foreach (var id in new[] { Inventaris.KunciGudang, Inventaris.Linggis, Inventaris.Tang }) Inventaris.Tambah(s, id);
            MediaSantet.Temukan(s, Kode.M2);
            RitualPenangkal.AmbilBahan(s, BahanRitual.Garam);   // garam + korek
            CollectionAssert.AreEqual(new[] { Inventaris.Garam, Inventaris.KorekApi, Inventaris.Tang, Inventaris.MediaM2 }, s.Hotbar);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.KunciGudang));   // tetap di inventaris
            RitualPenangkal.AmbilBahan(s, BahanRitual.Kelor);   // tidak ada lagi yang bisa diganti: tang dan media tetap
            CollectionAssert.AreEqual(new[] { Inventaris.Garam, Inventaris.KorekApi, Inventaris.Tang, Inventaris.MediaM2 }, s.Hotbar);
            Assert.IsTrue(Inventaris.Punya(s, Inventaris.DaunKelor));
        }

        [Test]
        public void BambuKembaliKeKotakAbuSetelahDikubur()
        {
            var s = new GameState { MalamKe = 3, KondisiIbu = 40 };
            Inventaris.Tambah(s, Inventaris.Tang);
            MediaSantet.Temukan(s, Kode.M1);
            RitualPenangkal.Pelajari(s, dariBuSumi: true);   // hotbar: tang, boneka, garam, korek
            Genggaman.Tukar(s, 4, Inventaris.BambuKuning);
            var r = new RitualPenangkal(s, Kode.M1);
            for (int i = 0; i < 5; i++) r.Lakukan(UrutanBenar[i]);
            Inventaris.Tambah(s, Inventaris.Abu, Inventaris.BambuKuning);   // kelor masih di luar hotbar, sebelum bambu
            int kotak = Array.IndexOf(s.Hotbar, Inventaris.Abu);
            Assert.GreaterOrEqual(kotak, 0);
            r.Lakukan(LangkahRitual.KuburAbu);
            Assert.AreEqual(Inventaris.BambuKuning, s.Hotbar[kotak]);
        }
    }
}
