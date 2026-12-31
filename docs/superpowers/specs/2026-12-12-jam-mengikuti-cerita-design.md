# Desain: Jam mengikuti cerita (feedback `docs/testing-v3.md` butir 3)

Status: disetujui tim 12 Des 2026, dikerjakan di Finishing 7. Cabang `finishing-7` dari `finishing-6` (karena menyentuh `AlurMalam1` dan `TujuanMalam.BarisHud` yang diubah Finishing 6).

## Maksud

Pemain bosan: setelah semua tujuan malam selesai, ia harus menunggu jam tertentu (terutama obat 21.00) sebelum cerita lanjut. Kursi tunggu (lompat waktu) tidak menolong karena terasa memutus suasana. Yang diinginkan: aktivitas di Malam 1–6 mengalir, kejadian berikutnya dipicu selesainya tujuan, bukan jam.

## Tujuan

- Malam 1–6 tidak pernah menyuruh pemain menunggu jam.
- Waktu cerita tetap terasa lewat momen (aktivitas memajukan jam, obat pukul 21.00, tidur 23.00), tetapi angka jam tidak tampil di HUD.
- Malam 7 tetap memakai jam yang berjalan sungguhan (tengah malam = Ending Terlambat, kokok cemani +5, lilin salah +15).

## Bukan tujuan

- Tidak menambah aktivitas atau konten baru (butir C ditunda).
- Tidak mengubah Malam 7, Watuireng, ending, atau Kondisi Ibu selain efek tidak langsung di bawah.
- Butir 5 (cutscene beraksi) terpisah.

## Anti-tujuan

- Lompatan jam yang memotong pemain di tengah tugas.
- Pemain bingung apa yang harus dilakukan setelah tujuan habis (HUD Tujuan harus selalu menunjuk obat bila itu langkah berikutnya).

## Pendekatan yang dipertimbangkan

- **A. Cerita menggerakkan jam** (dipilih tim, bersama G): jam hanya berubah lewat momen cerita; obat jadi langkah dalam urutan.
- **G. Jam di HUD disembunyikan Malam 0–6** (dipilih tim, bersama A).
- B. Jam dipercepat otomatis saat tugas habis: masih ada jeda kosong.
- C. Tambah aktivitas pengisi: sudah dicoba, jeda sulit ditutup, konten banyak.
- D. Jam melompat saat tugas habis tapi tetap berjalan: pemain lambat tetap terpotong obat.
- E. Obat oleh Laras: menghapus mekanik merawat Ibu.
- F. Kejadian horor di jeda: konten besar, tetap menunggu.
- H. Jam dipercepat semua malam: tidak menyentuh akar masalah.

## Desain

1. **Jam berhenti sendiri di Malam 0–6.** `JamGim.Maju` (waktu nyata) hanya memajukan jam di Malam 7. Jam di Malam 0–6 hanya berubah lewat langkah cerita yang sudah ada: `LompatAktivitas` (tas, mandi, masak, mangkuk, mandi Malam 4–5), `LompatNontonTv` (21.15), `TidurSampai23`, lompatan 21.00 sesudah Mbah Wiryo, dan momen obat baru di bawah. `Majukan` tetap (dipakai Malam 7 dan alat uji F6).
2. **Momen obat.** Core `JamGim.SaatnyaObat(s)`: benar bila obat belum diberikan, jam masih sebelum 21.00, dan langkah cerita sebelum obat sudah selesai:
   - Malam 1: tujuan berikutnya `Tidur` (semua langkah sebelum tidur, termasuk lemari, selesai; keputusan saat pengerjaan supaya membuka lemari lebih awal tidak memotong aktivitas).
   - Malam 3: semua tujuan wajib selesai (`MalamSelesai`).
   - Malam 2 (lompatan 21.00 sesudah Wiryo) dan Malam 4–5 (TV melompat ke 21.15) sudah mengalir; tidak berubah. Malam 6 tanpa obat seperti sekarang (Raka keluar ke keributan sebelum jam obat).
   Sutradara malamnya (`AlurMalam1`, `AlurMalam3`) memeriksa ini saat Raka di dalam rumah dan tidak ada adegan/dialog: layar `Kedip(2f)`, jam diset 21.00, lalu pikiran Raka "Sudah jam sembilan. Waktunya obat Ibu." Pengingat HP dan dentang dari `JadwalObat` yang sudah ada ikut berbunyi karena jam masuk jendela obat. Karena jam berhenti di 21.00, jendela obat tetap terbuka sampai obat diberikan; `KondisiIbu.BeriObat` tidak perlu diubah.
3. **Kursi tunggu** tidak lagi melompatkan jam: `JamGim.KejadianBerikutnya`/`Tunggu` dihapus; kursi di kamar Ibu hanya dipakai untuk tujuan `IstirahatKursi` Malam 1.
4. **Jeritan Malam 3** (dulu tiap jam dinding berdentang): diganti tiap `JamGim.DetikNyataPerJamGim` (125) detik main nyata (tidak berjalan saat jeda), dengan dentang dan jeritan yang sama, selama paku belum tercabut semua.
5. **HUD (G).** Angka jam di tengah atas disembunyikan di Malam 0–6 dan tampil di Malam 7. Judul malam ("Malam Rabu Wage (Malam ke-1)") tetap. Baris Tujuan obat menjadi "Beri obat Ibu di kamarnya" (tanpa jam). Pikiran yang menyuruh menunggu atau menyebut kursi tunggu diganti (mis. Malam 3 "Aku tunggu di kursi kamar Ibu saja" dihapus; Malam 1 ranjang sebelum obat: "Nanti dulu. Obat Ibu belum kuberikan.").
6. **Akibat yang diterima.** Teguran Laras karena telat obat tidak pernah terjadi lagi di jalur baru (jam tidak sampai 22.00); kodenya dibiarkan untuk save lama. Obat praktis selalu diberikan di Malam 1–5 (+2 tiap malam), permainan sedikit lebih mudah. Cadangan sidang 21.00 Malam 6 hanya berlaku untuk save lama.
7. **Save lama.** Tanpa migrasi: jam yang tersimpan dipakai apa adanya; bila masih sebelum 21.00 dan langkahnya sudah selesai, momen obat terjadi setelah dimuat; bila sudah dalam jendela, obat tetap bisa diberikan karena jam berhenti.

## Diserahkan ke pembangun

- Penempatan pemeriksaan momen obat di `Update` sutradara (pola `sibuk`/`adegan` yang ada) dan syarat "Raka di dalam rumah" (`ZonaRumah.RakaDiDalam`).
- Test Core baru (TDD) untuk `Maju` yang berhenti di Malam 0–6, `SaatnyaObat`, dan `BarisHud` obat; test lama `KejadianBerikutnya`/`Tunggu` dan laju jam Malam 1–6 disesuaikan atau dihapus.
- Daftar Cek Play Mode Finishing 7 dan catatan `CLAUDE.md` (bagian "Jam gim", K4 kursi tunggu, Malam 3) diperbarui.
