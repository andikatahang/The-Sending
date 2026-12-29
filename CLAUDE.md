# The Sending

Gim horor puzzle 3D first person tentang santet di desa Jawa. Unity 6000.6.4f1 (URP 17.6), keyboard dan mouse. Target build final **hanya Windows**. Dikerjakan oleh tim mahasiswa di Mac.

- Isi cerita, tokoh, angka: `docs/TheSending_FullGameStory.md` (Game Story) dan `docs/TheSending_GDD.md` (GDD). Baris terakhir GDD adalah gambar base64 sekitar 730 KB, jadi baca GDD sampai baris 620 saja.
- Desain pengembangan (arsitektur, aturan yang diperjelas, cutscene, jadwal): `docs/superpowers/specs/2026-11-15-the-sending-design.md`. Untuk aturan di Bagian 4 dokumen itu, desain ini mengalahkan Game Story dan GDD.
- **Memulai fase baru (siapa pun yang melanjutkan):** baca `docs/panduan-rencana-fase.md` (alur fase, bentuk rencana, aturan kerja dengan agent AI; tidak butuh skill khusus) dan `docs/roadmap-fase-4-8.md` (isi dan sumber setiap fase berikutnya). Rencana fase yang sudah ada di `docs/superpowers/plans/`.

## Catatan dari Tim (wajib diikuti)

- "Malam 1" sampai "Malam 7" adalah **bab cerita di dalam gim**, bukan tahapan proyek. Tahapan proyek disebut **Fase**.
- Proyek dipecah menjadi fase pengerjaan dengan urutan yang sudah disepakati (lihat di bawah).
- Jika butuh aset (model, tekstur, SFX, musik), beri tahu tim **nama dan kata kunci pencariannya**, tim yang mencarikan. Jika tidak ada atau tidak dapat, Claude membuatkan pengganti yang menyerupai aslinya.
- Logika gim diuji dengan **EditMode test**. Gerak, cahaya, dan suasana dicek manual oleh tim di **Play Mode**.
- Kami tim mahasiswa: **utamakan solusi yang sederhana**.
- Catat daftar fase dan progresnya di file ini.

## Keputusan yang Sudah Disepakati

- **Tenggat:** awalnya 3 minggu (16 Nov sampai 6 Des 2026); diperpanjang sampai **Minggu 20 Des 2026** (keputusan 2 Des). Finishing-1 (Prolog sampai Malam 3, `docs/superpowers/plans/2026-11-29-finishing-1.md`) dikerjakan sebelum Fase 8.
- **Pendekatan B:** setiap malam dikerjakan berurutan dan langsung dipoles.
- **Target minimal (diputuskan 18 Nov):** minimal **2 ending** (**Fitnah** dan **Sejati**) bisa diselesaikan dalam **2 minggu**. Konten penuh tetap tujuan akhir, tetapi urutan pengerjaan mendahulukan jalur ke 2 ending itu.
- **Suara (voice acting) belakangan.** Semua percakapan cukup teks di panel dialog sampai diputuskan lain.
- **Konten penuh sesuai GDD**, tidak dipadatkan. Jika satu fase melewati jatah harinya, laporkan ke tim, jangan memotong konten sendiri.
- **Gaya Retro PSX / low-fi**, wajib konsisten di semua malam. Nilai gaya ada di `docs/style-guide.md` (dipasang oleh menu The Sending > Pasang Gaya PSX) dan dikunci setelah cek Play Mode 0C.
- **Git + GitHub.** Serialisasi Force Text sudah aktif. Git LFS aktif (`.gitattributes`). Setiap anggota tim wajib menjalankan `git lfs install` sekali sebelum clone/pull.
- **Aturan ending final, jam gim, obat, ritual, sidang:** lihat Bagian 4 dokumen desain.

## Platform dan Build

- **Target build final hanya Windows** (Standalone, scripting backend Mono).
- Pekerjaan dilakukan di **Mac**. Pengetesan harian lewat **Play Mode di Mac**.
- **Build Mac hanya untuk tes internal**, tidak didistribusikan.
- **Build Windows dibuat dari Mac** dengan modul **Windows Build Support (Mono)**. Modul sudah terpasang; build Windows pertama dari Mac berhasil pada 16 Nov.
- Build Windows **wajib dites di laptop Windows anggota tim pada Fase 8**, terutama tampilan PSX, kabut, cahaya, resolusi, dan save. Daftar ceknya ada di Bagian 7.1 dokumen desain.
- Mac memakai Metal, Windows memakai DirectX, jadi tampilan bisa berbeda. Shader buatan sendiri dibuat dengan Shader Graph supaya lintas platform.
- Build uji Windows dari Mac: menu The Sending > Build Windows (uji, Mono), hasil di `Builds/Windows/` (development build).

## Konvensi Kode

- **Struktur folder:** semua aset proyek di `Assets/_Project/` (Art, Audio, Data, Prefabs, Scenes, Scripts, Settings, Tests, Timeline, UI). Paket unduhan/Asset Store dipindah ke `Assets/_Project/Art/ThirdParty/<paket>/` (model, tekstur) atau `Assets/_Project/Audio/ThirdParty/<paket>/` (suara), dengan file `.meta`-nya (pindahkan di Unity Project window atau `git mv`, supaya GUID tetap). Root `Assets/` hanya berisi `_Project`, `Settings` (aset URP, jalurnya dipakai `PembuatGayaPsx`), dan `InputSystem_Actions`.
- `Assets/_Project/Scripts/Core`: C# murni, aturan gim, tanpa MonoBehaviour. Assembly `TheSending.Core`.
- `Assets/_Project/Scripts/Runtime`: MonoBehaviour. Assembly `TheSending.Runtime` (mereferensikan Core).
- `Assets/_Project/Tests/EditMode`: assembly `TheSending.Tests.EditMode` (mereferensikan Core). Referensi ke Runtime hanya untuk test data (`DataDialogTests` memeriksa semua aset `DataDialog`); aturan gim tetap diuji lewat Core.
- Nama domain memakai bahasa Indonesia sesuai GDD (`KondisiIbu`, `PapanBukti`, `MalamKe`). Istilah teknis bahasa Inggris.
- Logika baru di Core ditulis dengan TDD: test dulu, lalu kode.
- Hanya satu singleton: `GameManager`.
- Raycast interaksi (E) dan kamera HP (Q) memakai QueryTriggerInteraction.Ignore: objek Interaktif dan PetunjukFoto wajib memakai collider biasa (bukan trigger).
- **Jeda = `Time.timeScale` 0.** `GameManager.Jeda(true/false)` adalah penghitung dan mengatur `Time.timeScale`. Setiap panel yang menjeda wajib melepasnya tepat sekali, termasuk di `OnDisable`. UI yang bergerak saat jeda memakai `Time.unscaledDeltaTime`. Cutscene Timeline yang berjalan saat jeda memakai `PlayableDirector` dengan Update Method **Unscaled Game Time**.
- `GameManager.StateDiganti` berarti GameState diganti (Mulai Baru, Lanjutkan, Tertangkap). `Perubahan.Malam` hanya saat malam benar-benar berganti; konten pembuka malam berlangganan ke sini.
- Domain reload saat Play dimatikan. Field `static` baru di Runtime wajib dibersihkan sendiri (`OnDestroy`, atau `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`).
- Kursor diatur `GameManager` (`KunciKursor`, diisi `PemainGerak`). Skrip lain tidak menyentuh `Cursor`.
- **Adegan dan cutscene:** `KameraAdegan.Mulai()` menjeda dan menyalakan `GameManager.Sinematik`. Cutscene memakai Timeline (`Assets/_Project/Timeline/`: track gerak + `SignalEmitter`), diputar sutradara lewat `PemutarTimeline.PutarDanTunggu()`; director Unscaled Game Time, wrap None. Sinyal diteruskan sebagai nama `SignalAsset` ke sutradara (konstanta `Sinyal...`). Timeline boleh disunting di jendela Timeline; jangan menghapus binding atau mengganti nama `SignalAsset` yang dipakai sutradara. Jangan memakai `WaitForSeconds` di adegan. Jam gim hanya maju saat pemain dikendalikan.
- **Spasi melewati** cutscene Timeline (`PemutarTimeline` mengirim sisa sinyal berurutan lalu lompat ke akhir), waktu tahan `KartuTeks.Tampilkan`, dan `Guncang.Posisi` saat `Sinematik`. Adegan baru wajib memakai alat itu (bukan penantian sendiri) supaya bisa dilewati.
- **Kartu (K64, sejak 7 Des):** kartu bertulisan (`KartuTeks.Tampilkan`, menunggu Spasi) hanya judul Prolog, kartu Malam N, dan epilog/ending. Semua jeda lain (aktivitas, kursi tunggu, tertangkap, pindah tempat) memakai `KartuTeks.Kedip(2f)`: layar hitam tanpa teks, tahan 2 detik, terang lagi, tanpa Spasi; `Kedip(2f, true)` membiarkan layar hitam bila sesudahnya scene dimuat.
- **Kenyaringan suara:** setiap suara/musik baru di `Audio/SFX`, `Audio/Music`, `Audio/Resources` dijalankan lewat `bash tools/normalisasi-audio.sh [file...]` (butuh `brew install ffmpeg`; loudnorm -18 LUFS, puncak -1,5 dB; suara < 1 detik puncak -3 dBFS; aman diulang).
- **Suara tokoh ditunda:** semua percakapan teks saja (panel dialog, kartu). Grup mixer `Dialog` disiapkan untuk voice acting nanti.
- **Satu sutradara per bagian cerita** (`AlurProlog`, `AlurPrologRumah`, `AlurMalam1`, `AlurMalam2`, `AlurMalam3`, `AlurDesaMalam3`, `AlurRumahBuSumi`, `AlurMalam4`, `AlurDesaMalam4`, `AlurMalam6`, `AlurDesaMalam5` (Malam 5–6), `AlurDesaMalam6`, `AlurMalam7`, `AlurWatuireng`, `AlurEpilog`): hanya mengurutkan kejadian dan memanggil kelas aturan Core. Scene awal ditentukan `PetaScene.Untuk(state)`.
- **Malam 3:** rumah keluarga ada di dalam `Scene_Desa` (sejak Finishing 3; pintu depan = zona pemicu, tanpa pemuatan scene; sutradara desa `AlurDesaMalam3`); pintu rumah Bu Sumi di desa memuat `Scene_RumahBuSumi` (indeks build 3), yang kembali ke desa. Titik muncul di desa dari `PetaScene.DiDepanRumahBuSumi`; tidak ada checkpoint di desa atau di rumah Bu Sumi, jadi `PetaScene.Untuk` tidak pernah memilih keduanya di Malam 3. Puzzle paku di `TujuhPaku` (Core, kemajuan di `GameState.PakuDicabut`); salah cabut menyimpan checkpoint lalu memunculkan Sosok Malam 2 (K21). Ritual Penangkal dengan barang yang dipegang (K65): bahan ritual dan media adalah barang inventaris; pegang di hotbar lalu E di anglo (`RitualDapur` + `BendaRitual` di anglo saja; benda di meja dapur hanya hiasan; urutan dicek `RitualPenangkal`), media keluar dari inventaris saat diletakkan di anglo (`RitualPenangkal.Batalkan` mengembalikannya bila ritual dibatalkan atau salah langkah), setelah diaduk E "Ambil abu" (`Inventaris.Abu`), langkah keenam `KuburAbu` di pekarangan belakang sambil memegang abu (pintu belakang dapur `PintuKamar`, terkunci di Malam 1–2, bisa dibuka mulai Malam 3). Guncangan pengganti animasi tokoh: `Guncang.Posisi`.
- **Malam 2 ke 3 (Finishing 4):** Raka mengetuk pintu Laras dan meminta izin dulu (`LarasIzinMasuk`; pintu terbuka setelah izin, tanpa izin selama obat belum), Laras duduk di kasur dan tetap di situ saat diajak bicara; sesudahnya fade hitam biasa (`Kedip`), dua pikiran penutup, dan Malam 3 dimulai di kamar Raka (`titikKamarRaka`), bukan dengan Pakde di ruang tengah. Pikiran KATANYA setelah dialog Pakde dihapus.
- **Malam 4:** dibuka dialog Laras di ruang tengah (`LarasMalam4`: air sumur bau, Ibu muntah, pinjam tali di pos ronda; K63). Pintu depan keluar ke desa tanpa pindah scene (sutradara `AlurDesaMalam4`, pos ronda): K1/K2, bela/diam (`kepercayaan:BelaDiPosRonda`), tali dan pengait; kunjungan setelah M4 menawarkan B2 lebih dulu. Sumur di pekarangan belakang: `KerekanSumur` (tahan E; tampil sebagai bar Tarik dan bar Tempo berzona hijau/kuning/merah, bungkusan jatuh hanya di zona merah, batas `Core.KerekanSumur.KecepatanTarikMaks`). Setelah M3: checkpoint, Sosok muncul dekat sumur dan mengejar setelah mendeteksi Raka; lolos = masuk pintu belakang dapur, lalu dua warga mengetuk pintu depan karena mendengar ribut dan menuduh Bu Sumi saat melihat rambut (K3; sejak Finishing 3 Raka membuka pintu depan dengan E lalu bidikan dari ambang pintu `BidikTeras` menghadap kedua warga di teras; `BidikWargaDepan` dan `LantaiEmperDepan` tidak dipakai lagi). Tertangkap: ulang dari titik sumur (`titikSumur`). Halaman 5 di kalender dapur Malam 4. Aktivitas harian Malam 4 dan 5 (Finishing 4): `AktivitasRumah` (mandi di bak, nonton TV `LayarTv` dengan berita `BeritaMalam4/5`, sapu rumah hanya Malam 5); tujuan Wajib bertambah `Mandi`, `NontonTv` (Malam 5 juga `BeresRumah`), sesudah tujuan cerita (TV terakhir); TV melompatkan jam dengan `JamGim.LompatNontonTv` (ke 21.15 atau lebih, menyisakan 15 menit untuk obat). Opsional: tangga di gudang, `NaikPlafon` di dapur, telur cemani (M4); lubang plafon tertutup di Malam 1–3.
- **Malam 5:** pintu depan membuka ke desa di scene yang sama (`Scene_Desa`, sutradara `AlurDesaMalam5`) dengan pintu ke rumah Bu Sumi dan `Scene_RumahPakde` (`AlurRumahPakde`). Makam bagian dari `Scene_Desa` (objek `Makam` di barat gerbang ujung utara jalan, sutradara `Sutradara Makam` + `AlurMakam`, zona `ZonaMakam`); `Scene_Makam` dan `PetaScene.Makam` dihapus. `PalangGerbangMakam` menutup gerbang kecuali Malam 5 setelah `GaliKendi`. Indeks build: 0 MainMenu, 1 Desa, 2 Sandbox0B, 3 RumahBuSumi, 4 RumahPakde, 5 Watuireng, 6 Epilog (semua dimuat dengan nama; `Scene_RumahKeluarga` dihapus sejak Finishing 3). Titik muncul di desa dibaca dari `GameState.SceneAsal`: panggil `PetaScene.CatatAsal` sebelum `MuatScene(Desa)`; `PetaScene.DiLuarRumah` menandai Raka baru kembali dari rumah Bu Sumi/Pakde (muncul di depan rumah itu, sutradara rumah tidak menjalankan pembuka malam). Asal Desa berarti Raka di dalam rumah. Tanpa checkpoint di desa, makam, rumah Bu Sumi, dan rumah Pakde. Pakai alat pada benda (pacul di pohon asem, galah di kain kafan): `PakaiAlat`. Anjing Pakde = `SosokSantet` + `PerilakuSantet` dengan prefab anjing; ketahuan = diusir ke desa tanpa penalti. Laras: `KesaksianLaras` (bentak = mengunci diri, teh membuka lagi).
- **Malam 6:** dibuka kartu Malam 6, kerasukan Ibu, lalu Raka di kamarnya mendengar keributan warga (suara kerumunan `CrowdOfPeople` dari desa, `Suara.Lanjutkan`). Tujuan `DengarKeributan`: keluar lewat pintu depan (zona keluar `AlurDesaMalam6` menyelesaikannya) lalu `SidangWarga.SaatnyaSidang` (setelah `DengarKeributan` selesai, atau pukul 21.00 sebagai cadangan, mis. save lama); tidak ada lagi penantian 21.00, `PemanggilSidang`, atau adegan Laras berlari masuk. Kunjungan rumah Pakde dan Bu Sumi di Malam 6 dihapus (`AlurDesaMalam5` dan `AlurRumahPakde` hanya Malam 5); B6 (kuitansi Pakde) hanya didapat di Malam 5. Kerumunan berjalan 10 m dalam 7 detik (Timeline `Malam6_WargaDatang`). Raka biasanya melewatkan obat 20.00 Malam 6 (tanpa +2 dan tanpa teguran). Sidang di `AlurDesaMalam6` + `JalannyaSidang` (Core) lewat pilihan dialog di `PanelDialog` (`JalannyaSidang.PilihanDialog`, maks 4 pilihan per tuduhan: bukti, satu Katanya/bukti lain, "Ikut menuduh" di tuduhan 1, "Diam saja"). Berhasil = Malam 7. Gagal, diam, atau ikut menuduh = rumah Bu Sumi terbakar (puing `PuingRumahSumi`), lalu `PenentuEnding.SidangGagal` langsung menetapkan ending Fitnah (tanpa Malam 7). Laju jam Malam 6: 250 detik nyata per jam gim (K41). Tokoh manusia memakai model PSX dasar (`tokoh-dasar`, PR #8). Obor, api, asap, puing masih pengganti; suara tokoh ditunda.
- **Malam 7:** rumah keluarga (`AlurMalam7`; di dalam `Scene_Desa`). HUD Tujuan Watuireng diisi `TujuanMalam.BarisWatuireng` lewat `hud.TujuanSementara` (`AlurWatuireng.PerbaruiTujuan`). Laju jam Malam 7: 250 detik nyata per jam gim (`JamGim.DetikPerJamGim(7)`), tengah malam 00.00 = ending Terlambat; obat otomatis 21.00 di jalur utama (`ObatMalam7.Cek`, HUD "Laras memberi Ibu obat"). Jalur utama (`HasilSidang.Berhasil`): lingkaran garam bersama Bu Sumi dan Laras, pintu depan "Berangkat ke Watuireng" memuat `Scene_Watuireng` (indeks build 5, sutradara `AlurWatuireng`): jalan sawah dengan Sosok membuntuti (`PembuntutSosok`), kandang cemani `KokokCemani` (jam +5), lima `LilinPasaran` dengan urutan `LilinSesaji` (salah = jam +15), kendi induk M7, "Kitab primbon Wiryo" (dulu lontar; model pengganti dari balok) = pilihan akhir (`PenentuEnding.Pilih`), checkpoint lalu pikiran peringatan dan aba-aba 1,5 detik sebelum Wiryo muncul di pintu depan sanggar dan mengejar (`SosokSantet` + `KejarLangsung`, `gigih` = tidak melepas kejaran, kecepatan maks `KewaspadaanSantet.KecepatanPengejarMaks` 3,6 m/s, lebih lambat dari lari pemain; tanpa gemerincing; pemain lari lewat pintu belakang sanggar ke gerbang kebun, bertanda lampu; tertangkap = muat ulang di titik kejaran, Kondisi −5); lolos = zona gerbang kebun → `PenentuEnding.LolosDariWiryo`. Sejak Finishing 5 kebun antara pintu belakang sanggar dan gerbang adalah labirin rumpun bambu (`LabirinBambu`: grid 6 x 7 sel sekitar 2 m, dinding = BoxCollider 3 m + batang bambu kubus tanpa collider, jalur 21 sel, banyak jalan buntu; titik `PatroliWiryo` di tengah sel; pohon kelor kebun dimatikan, rumpun bambu dekor di simpul dinding). Lapor: checkpoint, pulang, ritual terakhir di rumah (`AlurMalam7`, checkpoint sebelum cutscene). Jalur Fitnah Malam 7 (tanpa Bu Sumi dan Laras, Sosok Malam 2 berpatroli, bertahan sampai 00.00) hanya tersisa untuk save lama yang sudah di Malam 7; sidang gagal kini langsung ending Fitnah. Ending apa pun: `GameManager` memuat `Scene_Epilog` sekali (indeks build 6, `AlurEpilog`, sejak Finishing 5 teks saja: layar hitam, kartu judul "Ending X: Subjudul" lalu teks tiap bidikan bergaya telepon Prolog (teks putih diketik, E lanjut) dengan suara per bidikan (`BidikanEpilog.suara`); set dan timeline hanya dipakai diam-diam untuk gambar Daftar Ending; "Ending Sejati" tampil sebagai "Ending Terbaik" (enum tetap `Sejati`); lalu `GameManager.SetelahEnding` dan menu); gerak dan input pemain berhenti setelah `State.Ending` terisi.
- **Lanjut setelah ending (K66):** awal setiap malam ditulis juga ke `awal-malam.json` (`GameManager.SimpanAwalMalam` di `GantiMalam`/`AlurPrologRumah`; checkpoint tengah malam tidak menimpanya). Setelah epilog, `Checkpoint.SetelahEnding`: selama Daftar Ending belum 4/4, save utama diganti snapshot awal malam tempat ending terjadi ("Lanjutkan" memulai malam itu lagi; setelah Terlambat Kondisi Ibu dinaikkan ke minimal 25); jika 4/4 atau tanpa snapshot, save dihapus. "Mulai Baru" menghapus keduanya.
- **Finishing 1** (urutan Malam 1 diubah Finishing 3: Laras di kamarnya sampai diajak makan, `Raka_Duduk` di sofa, dialog lilin di ambang pintu kamar Ibu): Malam 1 berurutan `TaruhTas, Mandi, SajikanMakan, MakanBersama, BereskanMangkuk, BukaLemari, Tidur, Cutscene23, NyalakanListrik, PotretPaku, IstirahatKursi` (sejak Finishing 2: tas dan dua mangkuk mi ditaruh di tempat bertanda benda transparan, `TempatTaruh` + material `Pengganti/Hantu`; mangkuk dibawa satu per satu dapur → meja ruang tengah → dapur); jam tertahan di 23.00 sebelum `Tidur` (`Batas`); obat 21.00–22.00 dan teguran 22.00 berjalan biasa, setelah tidur jam lanjut (`LompatAktivitas` dijepit ke 21.00/22.00 selama obat belum, tidur melompat ke 23.00). Mbah Wiryo datang segera setelah aksara Malam 2 (`SaatnyaWiryoDatang` tanpa syarat obat). Setelah tertangkap karena salah cabut paku Malam 3, Raka mulai lagi di gudang (flag tersimpan; `Inventaris.Hapus` mencabut tang). Pintu gudang kini `PintuKamar` (bersama Raka, Ibu, kamar mandi, Laras; dapur hanya ambang terbuka); suara `DoorOpening`/`DoorClosing`. Sejak Finishing 2 semua `PintuKamar` mulai tertutup (`mulaiTertutup`), dan rumah keluarga serta rumah Bu Sumi punya pintu belakang `PintuKamar` (rumah keluarga terkunci di Malam 1–2); sutradara yang membidik lewat ambang membuka pintunya sendiri (`AturLangsung(true)`). `TinggiSosok` 1,8 m di semua scene. `KartuTeks.Tampilkan(..., tetapHitam)` menjaga layar hitam (telepon Prolog); `PanelDialog` (urutan 45) di atas `KartuTeks` (40).
- **Tangan first person + hotbar (5 Des):** `Genggaman` (Core, diuji) mengurus daftar barang yang bisa dipegang dan pilihan; `TanganPemain` (Runtime, di bawah kamera rig pemain setiap scene; prefab tangan pengganti dari `PembuatTangan`) menampilkan tangan kanan (kosong atau barang terpilih) dan tangan kiri dengan HP saat senter menyala; hotbar 5 kotak tetap di HUD bawah tengah (K65, sejak 7 Des): tombol 1 = tangan kosong, 2–5 = barang (`GameState.Hotbar`, ikut save; `Genggaman.Taruh`/`Tukar`); barang baru mengisi kotak kosong pertama, jika penuh tetap di inventaris dan bisa diseret ke kotak 2–5 di panel [I] (atau pilih barang lalu tombol 2–5); roda mouse juga masih menggulir. Memegang barang dipakai ritual anglo, kubur abu, dan menaruh mangkuk (`Hud.Dipegang`); pengecekan lain tetap lewat inventaris. Tangan hilang saat cutscene, bersembunyi, dan ending (tetap tampil saat jeda atau dialog; hanya hotbar yang tersembunyi, dan roda mouse tidak mengganti barang saat jeda). Model tangan buatan Claude dari bentuk dasar.
- **Telepon Prolog (5 Des):** layar hitam 1 detik, dering (`DeringTelepon`, file `Audio/SFX` menyusul; tanpa file tampil teks), dialog telepon teks putih di tengah tanpa latar (`PanelDialog` mode telepon), hitam 2 detik, lalu adegan mobil. Spasi melewati jeda.
- **Laci Malam 2 (5 Des):** 8 perabot berlaci memakai "Periksa laci" dengan collider yang membungkus perabot; kosong = pikiran Raka "kosong", laci Bapak memberi kunci gudang. Nomor malam di HUD memakai `KalenderJawa.JudulMalam` (mis. "Malam Rabu Wage (Malam ke-1)").
- **Finishing 2 (7 Des):** keputusan tim K60–K66: scene disunting Claude lewat batchmode saat editor tertutup (K60); Jurnal hanya dua pembatas, Papan Bukti dan Buku Harian berisi halaman puzzle saja, tab Catatan dihapus, teks bukti diringkas (K61); pikiran Raka di panel dialog (K62); Malam 4 dibuka dialog Laras dan warga mengetuk pintu depan (K63); kartu bertulisan hanya judul Prolog, Malam N, dan epilog, sisanya `Kedip` (K64); ritual dengan barang dipegang di hotbar 5 kotak (K65); setelah ending, "Lanjutkan" dari awal malam itu selama Daftar Ending belum 4/4 (K66). Tambahan: sidang Malam 6 lewat pilihan dialog dan gagal = ending Fitnah, makam di `Scene_Desa`, tokoh NPC berjalan dengan animasi (`GerakTokoh` memakai Animator yang punya controller, jadi Animator tanpa controller yang ditambah Timeline di akar tokoh tidak mengganggu). Rencana: `docs/superpowers/plans/2026-12-07-finishing-2.md`, feedback asal: `docs/testing-v1.md`.
- **Finishing 3 (8 Des):** rumah keluarga digabung ke `Scene_Desa` (feedback `docs/testing-v2.md` butir 3–12; `Scene_RumahKeluarga` dihapus). Isi rumah di bawah akar `RumahKeluarga` digeser (0, 0,02, +100) tanpa rotasi: dinding depan pas di fasad desa dan lantai 2 cm di atas tanah (ada undakan 2 cm di pintu). Rig pemain, UI, `GameManager`, dan `KameraAdegan` milik desa dipakai bersama. Pintu depan = Core `PintuDepanRumah` + kait `PintuKamar` + zona pemicu `ZonaRumah` (menggantikan `PintuDepanMalam1–7` dan pemuatan scene); pintu terkunci saat Sosok aktif. Sutradara rumah menguasai awal scene kecuali Raka baru kembali dari rumah Bu Sumi/Pakde (`PetaScene.DiLuarRumah`); sutradara desa tidak lagi memindah pemain atau menghitamkan layar di `Start`. Jendela kaca dan atap pelana sederhana (punggung atap sumbu x, pengganti). `CahayaBulan` desa kini bayangan Hard supaya atap dan plafon menghalangi cahaya bulan di dalam rumah. Tamu (Wiryo Malam 2, Pakde Malam 3, dua warga Malam 4): ketukan dan pikiran tetap, lalu E di pintu depan membuka pintu dan adegan jalan di teras (`BidikTeras` dari ambang pintu menghadap tamu); sesudahnya `ZonaRumah.TamuPergi()` memindah Raka ke `TitikSetelahTamu` dan menutup pintu. Pikiran Raka lanjut sendiri (`EfekKetik.TahanOtomatis`, 2,5–7 detik menurut panjang teks, E mempercepat); latar `PanelDialog` 90% gelap. Malam 1: Laras di kamarnya sampai makan (pindah saat layar hitam Bidan pamit), `Raka_Duduk` di sofa, cutscene ibu muntah mulai saat Raka masuk `zonaAmbang` di pintu kamar Ibu, Laras sudah di kamar Ibu saat Raka bangun, dialog lilin mulai saat Raka kembali ke ambang itu setelah saklar gagal. Kunci gudang ada di `LaciMejaRaka` (laci lemari Bapak kosong). Prolog dan Malam 6 pukul 21.00 tetap memakai layar hitam. Rencana: `docs/superpowers/plans/2026-12-07-finishing-3.md`.
- **Finishing 4 (9 Des):** feedback `docs/testing-v2.md` butir 13–33. Keputusan tim: aktivitas Malam 5 setelah tujuan cerita (TV terakhir); Wiryo di pintu depan sanggar dan pemain kabur lewat pintu belakang; lisensi `CrowdOfPeople` di `docs/aset/KREDIT.md` diisi tim. Isi: musik menu, izin masuk kamar Laras dan Malam 3 mulai di kamar Raka, suara ketik, fade tanpa teks, NavMesh dapur, kaca, pikiran Raka-saja maju sendiri, media keluar dari inventaris di anglo, mandi dan TV Malam 4/5, Malam 6 dibuka keributan (tanpa 21.00 dan Laras berlari), kusen pintu, kerumunan mulus, tujuan dan aba-aba Watuireng, Kitab primbon Wiryo. Rencana: `docs/superpowers/plans/2026-12-09-finishing-4.md`.
- **Finishing 6 (11 Des):** feedback `docs/testing-v3.md` butir 1, 2, 4 (butir 3 aktivitas tanpa patokan waktu dan butir 5 cutscene beraksi menunggu brainstorming). Musik menu utama = `Audio/Resources/LobbyMusic.mp3` (`MusikMalam` tetap ada). Telepon Prolog: hitam 2 detik, `PanggilanTelfon` (slot `Suara DeringTelepon`) diputar 2x berurutan (`Suara.Durasi`), dialog, hitam 2 detik, lalu adegan gapura. Malam 1: Laras menyebut lemari Bapak saat makan; E pertama di lemari memutar dialog `LemariDigembok` (petunjuk: periksa benda rumah, tempat gelap, senter), menandai `GameState.LemariDicoba` dan HUD Tujuan "Cari kode gembok..."; E berikutnya membuka gembok. Rencana: `docs/superpowers/plans/2026-12-11-finishing-6.md`.
- **Finishing 7 (12 Des):** feedback `docs/testing-v3.md` butir 3 (desain `docs/superpowers/specs/2026-12-12-jam-mengikuti-cerita-design.md`, pilihan tim A + G): jam mengikuti cerita, lihat "Jam gim". Catatan lama di bawah yang menyebut jam berjalan, kursi tunggu "Duduk menunggu sampai 21.00", atau jeritan per jam di Malam 1–6 sudah tidak berlaku. Butir 5 (cutscene beraksi) masih menunggu brainstorming. Rencana: `docs/superpowers/plans/2026-12-12-finishing-7.md`.
- **Finishing 8 (29 Des):** feedback `docs/testing-v3.md` butir 6–11 (butir 5 masih menunggu brainstorming). Menu: `MenuSuasanaMalam` 0,15 (musik tetap 0,35) dan intro sekali per sesi sebelum peringatan konten (`MenuUtama.Intro`: "The Sending", tagline, "GameLog Studio"; Spasi melewati semuanya). Prolog: dering 1x; kabut mulai menebal di zona jembatan (`zonaMonolog` terakhir, zona azan cadangan) dan penuh dalam 6 detik; selama adegan jendela Bu Sumi kabut 0,06. `Hud.BuangPikiran()` membuang pikiran yang tampil dan mengantre, dipakai sebelum pikiran yang harus langsung muncul. Malam 1: Raka pamit ke Ibu setelah kartu (hanya bila `TaruhTas` belum selesai); `Ukiran blandar` 2003 pindah ke sisi blandar yang menghadap dapur. Catatan lama yang menyebut dering 2x atau kabut turun 20 detik sejak azan sudah tidak berlaku.
- **Objek dunia permanen** (pohon asem, sumur, tangga, dan sejenisnya) tampil di setiap malam; interaksinya hanya hidup mulai malamnya (`AmbilBarang.dariMalam`, `AktifPada` untuk bagian logika saja).
- **Pikiran Raka (K62, sejak 7 Des)** tampil di panel dialog (pembicara Raka, orang pertama "aku", lanjut dengan E) tanpa menjeda: pemain tetap bisa bergerak (WASD) dan jam berjalan (jam hanya berjalan sendiri di Malam 7, Finishing 7); selama pikiran tampil E hanya melanjutkan pikiran (`PanelDialog.TerbukaTanpaJeda`, tidak berinteraksi atau keluar persembunyian); di tengah adegan (`PikirDanTunggu` saat gim terjeda) pikiran ikut menjeda; dialog cerita yang dibuka langsung menggeser pikiran. Lewat `Hud.Pikir(...)` (diantre) atau `yield return hud.PikirDanTunggu(...)` di koroutin sutradara. Selama Sosok memburu (bukan `Patroli`), pikiran jatuh ke notifikasi supaya kejaran tidak terjeda. `Hud.Tampilkan` hanya untuk notifikasi sistem (barang baru, bukti, obat). Petunjuk tombol tetap kecil di pojok kiri bawah HUD. `DataDialog` yang semua barisnya berpembicara "Raka" (`PemeriksaDialog.MonologRaka`) maju sendiri seperti pikiran (baris pilihan tetap menunggu).
- **Kabut luar (Finishing 5):** `Scene_Desa` 0.13 dan `Scene_Watuireng` 0.14 supaya senter wajib di luar rumah; `ZonaRumah` memudarkan kabut ke 0.06 saat Raka di dalam rumah/pekarangan (kecuali Prolog di luar rumah, diatur `AlurProlog`). `PembuntutSosok` Watuireng kini 8 m di belakang (4 m ke samping) supaya tetap samar terlihat.
- **Jam gim (sejak Finishing 7):** di Prolog sampai Malam 6 jam **tidak berjalan sendiri** (`JamGim.Maju` hanya Malam 7); jam hanya berubah lewat momen cerita (`LompatAktivitas`, `LompatNontonTv`, `TidurSampai23`, 21.00 sesudah Wiryo, momen obat) dan angkanya disembunyikan di HUD. Momen obat: `JamGim.SaatnyaObat` (Malam 1: tujuan berikutnya `Tidur`; Malam 3–5: semua tujuan selesai) → sutradara (`AlurMalam1`, `AlurMalam3`) memudarkan layar, memajukan jam ke 21.00, pikiran "Sudah jam sembilan. Waktunya obat Ibu."; karena jam berhenti, jendela obat terbuka sampai obat diberikan (teguran Laras praktis tidak terjadi; Malam 6 tanpa obat). Kursi kamar Ibu hanya untuk `IstirahatKursi` Malam 1 (tidak ada lagi menunggu jam). Jeritan Malam 3 tiap 125 detik main (`JamGim.DetikNyataPerJamGim`). Malam 7 tetap: 250 detik nyata per jam gim, tengah malam = Terlambat.
- **HUD "Tujuan:"** diisi `TujuanMalam.BarisHud` (Core) untuk tujuan malam berikutnya yang belum selesai.
- **Input:** hanya Input System (`Keyboard.current` dan seterusnya), jangan `UnityEngine.Input` lama.
- **UI** dibangun lewat `UiTk` (UI Toolkit), tema di `Assets/_Project/UI/Resources/TemaSending.uss`; jangan menambah canvas uGUI.
- **Suara UI:** setiap tombol `UiTk` memutar `Audio/Resources/ButtonClick-OldRadio.mp3`; teks dialog yang sedang diketik (`PanelDialog`) memutar `Audio/Resources/FastTyping.mp3` berulang dengan volume 0,15 (grup SFX), berhenti saat teks penuh. Musik dari Horror Starter Pack di slot `MusikTegang` (sp-underthestairs), `MusikKejar` (sp-horroraction), `MusikMalam` (sp-lost, di `Audio/Resources`; juga diputar `MenuUtama` bersama `MenuSuasanaMalam`, volume Music 0,35); suara ketik `PanelDialog` berprioritas 0 dan 2D supaya tidak terpotong (Profiler > Audio untuk cek); suara tim: `KetukPintu.mp3`, `GerimisDiAtap.mp3`, `SuaraMauMuntah.mp3` (Ibu).
- **Kaca dan kusen (Finishing 4):** `KacaBening.mat` tanpa pantulan lingkungan dan alpha biasa (tidak lagi memantulkan langit siang); pintu rumah keluarga dan pintu belakang Bu Sumi punya `Kusen_<pintu>` (tiga balok `KayuGelap` tanpa collider, saudara engsel) yang menutup celah mengintip; celah bawah belum ditangani.
- **Sosok Santet:** otaknya `PerilakuSantet` (Core, diuji); di scene `SosokSantet` + `NavMeshAgent` (mati sampai objeknya dinyalakan). NavMesh dibangun saat runtime oleh `LantaiNavMesh` (setelan agen radius 0,25 m, trigger dan pemain diabaikan); jangan bake NavMesh ke scene dan jangan ubah setelan agen di ProjectSettings. Bersembunyi lewat `TempatSembunyi` (`PemainGerak.Sembunyi`, `Pindah` mengakhirinya). Sosok mengabaikan langkah jalan (hanya lari, 8 m; jalan hanya dalam 1,5 m) dan melihat senter dalam 6 m. Collider ambang dalam rumah (dapur, kamar Raka, Ibu, Laras, kamar mandi, gudang) mulai di y 2,20 supaya agen 2 m muat (sebelumnya 2,06 menutup bukaan di NavMesh); ambang pintu depan sengaja tetap rendah. Sosok bisa masuk kamar lewat pintu tertutup. `gigih` pada `SosokSantet` = Kejar tidak lepas karena jarak.
- **Aksara Jawa** tidak ditulis dengan `Text`/`TextMesh` (tidak bisa menyusun sandhangan). Pakai gambar dari `tools/render-aksara.sh`.
- **Raycast dan pemain:** pemain di layer Ignore Raycast dan raycast memakai `Physics.DefaultRaycastLayers`, supaya kapsul pemain tidak menghalangi foto (Q) dan interaksi (E).
- **Suara langkah** per permukaan lewat `LangkahKaki` dan `Permukaan`. Paket Footsteps dan Horror SFX ada di `Audio/ThirdParty`.
- **Editor-driven (sejak 5 Des): scene adalah sumber asli.** Tambah, geser, dan hapus objek apa pun langsung di Unity Editor (dekor, perabot, dinding, lampu, benda cerita), Save scene, lalu commit. Tidak ada lagi skrip yang membuat atau menimpa scene. Panduan: `docs/panduan-editor.md`. Jika Claude harus menyunting scene saat editor tertutup (K60): tulis metode `public static` idempoten di `Assets/_Project/Scripts/Editor/Sekali/<Nama>.cs` (`EditorSceneManager.OpenScene`, ubah, `MarkSceneDirty` + `SaveScene`), jalankan `bash tools/perbarui-aset.sh TheSending.EditorTools.<Kelas>.<Metode>`, periksa log, lalu hapus skrip sekali-jalan itu (dan `.meta`-nya) sebelum commit scene.
- **Benda interaktif baru:** pasang komponen Runtime di Inspector (mis. `AmbilBarang`, `LaciPeriksa`, `PemicuDialog`) pada objek dengan collider biasa (bukan trigger), lalu isi referensinya. Jangan ubah `GameManager` dan rig pemain, dan jangan menghapus objek yang dirujuk field sutradara (`Alur...`) atau komponen lain tanpa mengisi ulang referensinya.
- **Konflik scene:** file scene (YAML) sulit digabung. Satu orang menyunting satu scene pada satu waktu; kabari tim sebelum membuka scene untuk disunting, commit dan push secepatnya.
- **Teks dialog dan jurnal** ada di skrip pembuat data (`PembuatDataFase1`–`7`), bukan disunting di Inspector; setelah mengubahnya jalankan The Sending > Perbarui Aset (aset diperbarui di tempat, GUID tetap). Pembuat menolak teks kosong, penanda `[[...]]`, dan kode efek yang salah.
- **Aset pengganti** di `Art/Materials/Pengganti/`, `Prefabs/Pengganti/`, `Audio/SFX/`, `Audio/Music/`. Skrip tidak menimpa file yang ada. Benda di scene = objek logika (collider + skrip) dengan prefab visual sebagai anak.
- **Desain ulang objek (29 Des):** visual 60 prefab `Pengganti` dan 17 objek di scene (sanggar, labirin, sawah, atap, bak, meja dapur, tangan dan barang di tangan, dan lainnya) memakai model Blender di `Art/Models/DesainUlang/` (anak `Model`; objek balok lama tinggal collider, jangan dihapus). Daftar dan catatan pemasangan: `docs/aset/redesain/DAFTAR.md`.
- **Isi rumah keluarga (29 Des):** perabot dan hiasan baru ada di `RumahKeluarga/IsiRumah` per ruangan (hiasan saja, boleh digeser, tidak dirujuk skrip). Dinding, lantai, dan plafon tetap objek dan collider lama dengan mesh `DesainUlang/Rumah/DindingRumah.asset`.
- **Perbarui Aset** (menu The Sending > Perbarui Aset, batchmode `bash tools/perbarui-aset.sh`) hanya membuat/memperbarui aset buatan skrip: gaya PSX (aset URP/Volume), aset pengganti, prefab props Asli baru, ikon barang, prefab tangan, data dialog/jurnal. Aset yang sudah ada diperbarui di tempat atau dilewati; scene, `Timeline/`, dan `Prefabs/Dekor/` tidak disentuh.
- Batchmode lewat `tools/run-editmode-tests.sh` dan `tools/perbarui-aset.sh [Metode]` memulihkan `ProjectSettings.asset` sendiri (jika tadinya bersih). Untuk perintah Unity lain: `git diff --quiet ProjectSettings/ProjectSettings.asset || git checkout -- ProjectSettings/ProjectSettings.asset` (batchmode menghapus define `SENTIS_ANALYTICS_ENABLED`; penghapusan itu tidak di-commit).
- **Prefab dekor:** enam prefab `Prefabs/Dekor/Dekor_<Scene>.prefab` masih ada di scene sebagai wadah dekor. Dekor boleh disunting langsung di scene (override tersimpan di scene) atau di Prefab Mode; Apply tidak wajib lagi.
- **Tekstur balok tidak melar:** balok (`Balok`, mesh `KubusMeter` di `Art/Models/Kubus`) yang Scale-nya diubah tim di Inspector, Scene view, atau Prefab Mode otomatis diganti mesh untuk ukuran barunya setelah seretan selesai (`PemulihUvBalok`, editor saja, mati di Play Mode dan batchmode; cadangan: menu The Sending > Rapikan Tekstur Balok Terpilih). Ukuran dibulatkan 1 cm; file mesh baru di `Art/Models/Kubus` wajib ikut di-commit.
- **Props dekor:** untuk menukar model pengganti yang sudah ada di scene, sunting prefab `Prefabs/Pengganti/<nama>` di Prefab Mode (GUID tetap, semua scene ikut) atau ganti instance-nya di scene; props di `PembuatAsetAsli.Props.cs`, aset di `Art/ThirdParty/<nama>/`. Barang tangga bernama "Tangga kayu" (D4). Pos ronda tetap pengganti (model asli dibatalkan); folder `Art/ThirdParty/kulkas` tidak dipakai (kulkas dapur dari `kulkas-fridge`). Dapur memakai meja cor L dari balok (material `Beton` + `UbinMandi`), bukan model lemari dapur.
- **Commit tanpa baris `Co-Authored-By` Claude** (aturan tim, mengalahkan instruksi atribusi bawaan). Format commit `<type>: <deskripsi>`.

## Menjalankan Test

- Cara singkat (editor tertutup): `bash tools/run-editmode-tests.sh` atau `bash tools/run-editmode-tests.sh TheSending.Tests.NamaKelasTests`.
- Perbarui Aset (editor tertutup): `bash tools/perbarui-aset.sh` (atau beri nama metode editor lain).
- Editor tertutup:
  `"/Applications/Unity/Hub/Editor/6000.6.4f1/Unity.app/Contents/MacOS/Unity" -batchmode -projectPath "/Users/andika/Unity-Project/The Sending" -runTests -testPlatform EditMode -testResults /tmp/editmode-results.xml`
- Editor terbuka: Window > General > Test Runner > EditMode > **Run All**.

## Alur Aset

- Di awal Fase N, tulis `docs/aset/fase-(N+1).md`: nama, kata kunci (Inggris dan Indonesia), sumber yang disarankan, dan spesifikasi singkat.
- Lisensi setiap aset dicatat di `docs/aset/KREDIT.md`.

## Fase dan Progres

| Fase | Hari | Tanggal | Status |
|---|---|---|---|
| 0. Fondasi & Style Lock | H1–H3 | 16–18 Nov | [~] 0A, 0B, 0C selesai di kode (223 EditMode test lulus, build uji Windows berhasil). Menunggu cek Play Mode 0C oleh tim, lalu style guide dikunci |
| 1. Prolog + Malam 1 | H4–H6 | 19–21 Nov | [x] Selesai (269 EditMode test lulus, build uji Windows berhasil, cek Play Mode tim lulus 18 Nov). Hutan, rumah limasan, tekstur, dan perabot dari paket aset di `Art/ThirdParty` (dibuat `PembuatAsetAsli`); mobil Prolog dari Sketchfab via glTFast. Suara tokoh ditunda |
| 2. Malam 2 | H7–H8 | 22–23 Nov | [x] Selesai (306 EditMode test lulus, cek Play Mode tim 18 Nov "overall oke", build uji Windows berhasil). Gambar aksara dirender dari Noto Sans Javanese (`tools/render-aksara.sh`). Sosok Santet dari `pocong-scary`; tokoh lain dan sebagian suara masih pengganti; suara tokoh ditunda |
| 3. Malam 3 | H9–H10 | 24–25 Nov | [x] Selesai (338 EditMode test lulus, build uji Windows berhasil, cek Play Mode tim lulus 19 Nov). Pakde, Bu Sumi, dan rumah Bu Sumi masih pengganti; sofa dari `old-sofas`; suara tokoh ditunda |
| 4. Malam 4 | H11–H12 | 26–27 Nov | [~] Selesai di kode (349 EditMode test lulus, build uji Windows berhasil). Menunggu cek Play Mode Fase 4 oleh tim. Pos ronda, Pak Joko, warga, sumur, plafon, tangga, M3/M4 masih pengganti; suara tokoh ditunda |
| 5. Malam 5 | H13–H14 | 28–29 Nov | [~] Selesai di kode (364 EditMode test lulus, build uji Windows berhasil 21 Nov). Menunggu cek Play Mode Fase 5 oleh tim. Pak Lasno, anjing, rumah Pakde, pohon asem, pacul, kendi, kain kafan masih pengganti; suara tokoh ditunda |
| 6. Malam 6 | H15–H16 | 30 Nov–1 Des | [~] Selesai di kode (378 EditMode test lulus, build uji Windows berhasil 22 Nov). Menunggu cek Play Mode Fase 6 oleh tim (tim melewati cek 22 Nov). Warga, obor, api, asap, puing, kaca, tokoh pengganti; suara tokoh ditunda |
| 7. Malam 7 + Ending | H17–H19 | 2–4 Des | [~] Selesai di kode (388 EditMode test lulus, build uji Windows berhasil 24 Nov). Menunggu cek Play Mode Fase 7 oleh tim. Empat ending (Sejati, Balas Dendam, Terlambat, Fitnah) lewat `Scene_Epilog`. Sanggar, kandang, lilin, kendi, dan lontar masih bentuk pengganti; suara tokoh ditunda |
| Finishing 1 (Prolog–Malam 3) | sebelum Fase 8 | 1–2 Des | [~] Selesai di kode (405 EditMode test lulus, build uji Windows berhasil 2 Des). Menunggu cek Play Mode Finishing 1 oleh tim. Feedback Finishing 1 + tangan (5 Des) ada di Daftar Cek di bawah |
| Finishing 2 (feedback `docs/testing-v1.md`) | sebelum Fase 8 | 7 Des | [~] Selesai di kode (479 EditMode test lulus). Menunggu cek Play Mode Finishing 2 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| Finishing 3 (feedback `docs/testing-v2.md` 3–12) | sebelum Fase 8 | 8 Des | [~] Selesai di kode (495 EditMode test lulus). Menunggu cek Play Mode Finishing 3 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| Finishing 4 (feedback `docs/testing-v2.md` 13–33) | sebelum Fase 8 | 9 Des | [~] Selesai di kode (513 EditMode test lulus). Menunggu cek Play Mode Finishing 4 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| Finishing 5 (feedback `docs/testing-v2.md` 34–37) | sebelum Fase 8 | 9 Des | [~] Selesai di kode (514 EditMode test lulus). Menunggu cek Play Mode Finishing 5 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| Finishing 6 (feedback `docs/testing-v3.md` 1, 2, 4) | sebelum Fase 8 | 11 Des | [~] Selesai di kode (515 EditMode test lulus). Butir 3 dan 5 menunggu brainstorming. Menunggu cek Play Mode Finishing 6 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| Finishing 7 (feedback `docs/testing-v3.md` 3) | sebelum Fase 8 | 12 Des | [~] Selesai di kode (510 EditMode test lulus). Menunggu cek Play Mode Finishing 7 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| Finishing 8 (feedback `docs/testing-v3.md` 6–11) | sebelum Fase 8 | 29 Des | [~] Selesai di kode (510 EditMode test lulus). Menunggu cek Play Mode Finishing 8 oleh tim (daftar di bawah); build Windows belum dibuat ulang |
| 8. Polish & Rilis | H20–H21 | 5–6 Des | [ ] Belum mulai |

Isi setiap fase: lihat Bagian 6 dokumen desain.

Kriteria selesai setiap fase: semua EditMode test lulus, tim sudah mengecek daftar Play Mode fase itu, dan progres dicatat di log di bawah.

## Catatan untuk Fase 0B (dari review akhir 0A)

- Setelah `KondisiIbu.SetelahTertangkap`, Runtime wajib menyimpan ulang checkpoint, supaya penalti tidak hilang saat keluar gim (desain 4.2).
- `SaveData.DariJson` mengembalikan `GameState` baru, jadi `GameManager` harus berlangganan ulang `Berubah` setiap kali memuat save.
- `PergantianMalam.Lanjut` bisa memicu `Perubahan.Malam` lalu `Perubahan.Ending` (karena -12). Cek `s.Ending` sebelum memuat malam berikutnya.
- Malam 6: Runtime menandai tujuan `SidangWarga` hanya setelah `SidangWarga.Selesaikan`/`Diam`/`IkutMenuduh` dipanggil.
- Menahan napas hanya meredam suara saat diam (sedang bersembunyi), sesuai Game Story 6.6.
- Puzzle paku: cek `Selesai` sebelum memberi penalti -5, karena `Pilih` juga mengembalikan false setelah selesai.
- Malam 7: jika bahan ritual belum lengkap, adegan Bu Sumi memanggil `RitualPenangkal.Pelajari(s, dariBuSumi: true)` sebelum ritual terakhir.
- Balancing: tanpa menetralkan media sama sekali, Kondisi Ibu habis sekitar pergantian Malam 6 ke 7. Tutorial ritual Malam 3 praktis wajib.
- Pilihan terakhir dan lolos dari Mbah Wiryo wajib lewat `PenentuEnding.Pilih` dan `PenentuEnding.LolosDariWiryo`.

## Catatan untuk fase berikutnya (dari review 0B, keputusan 0C, dan Fase 1–4)

Semua catatan "Fase 3" sudah dikerjakan di Fase 3: `AlurMalam2.GantiMalam` memuat Malam 3, `PetaScene.RumahBuSumi` dan `DiDepanRumahBuSumi` (dengan test), boneka (M1) dinetralkan di anglo (diambil otomatis dari kotak kayu), tang dan Halaman 4 di gudang, Sosok Malam 2 dipakai ulang untuk paku salah urutan, sofa ruang tengah.

Semua catatan "Fase 4" sudah dikerjakan di Fase 4: `AlurMalam3.GantiMalam` memuat Malam 4, pos ronda (`AlurDesaMalam4`), sumur dan kejaran di pekarangan belakang, Halaman 5 di kalender, `RitualDapur` menetralkan M3/M4, `PintuDepanMalam3` hanya Malam 3.

Semua catatan "Fase 5" sudah dikerjakan di Fase 5: `AlurMalam4.GantiMalam` memuat Malam 5, `Scene_Makam` dan `Scene_RumahPakde` di `PetaScene` dan Build Settings, `AlurRumahBuSumi` mengisi Malam 5, `indonesia-grave` dipakai di `Scene_Makam`, checkpoint antara lolos dan K3 menjalankan adegan warga lagi (K38-A), naik plafon ditolak saat dikejar. (Sejak Finishing 2: `Scene_Makam` digabung ke `Scene_Desa` dan dihapus dari `PetaScene` serta Build Settings.)

Fase 6:
- `AlurMalam5.GantiMalam` berakhir di kartu "bersambung" lalu menu; ganti dengan `gm.MuatScene(gm.SceneUntukState)` dan sutradara Malam 6. Hapus notifikasi sementara "Malam 6 belum dibuat (Fase 6)." di `AlurMalam5.Start`.
- Rumah Pakde juga di awal Malam 6 (K35-A): `AlurRumahPakde.Start` dan gerbang `AlurDesaMalam5` dipindah/diulang di sutradara desa Malam 6.
- M6 (kain kafan, opsional) harus tetap bisa diambil di Malam 6.
- `PerbandinganTanah` tidak disimpan di `GameState` (R4): keluar makam sebelum tiga sampel = mulai lagi (sejak Finishing 2 makam di `Scene_Desa`: sampel bertahan selama Raka tetap di desa). Catatan Bapak tidak bergerbang (R6), "Tanah makam" terbaca sejak awal; gerbang ditunda ke Fase 8 jika tim keberatan (sejak Finishing 2 tab Catatan dihapus, K61).
- Keputusan K31–K38 (19 Nov, semua A): pohon asem di pekarangan belakang (K31), semua tujuan lewat `Scene_Desa` + `SceneAsal` (K32), anjing pakai otak Sosok (K33), panel tanah teks dua kolom (K34), rumah Pakde Malam 5 lalu Malam 6 (K35), pintu Bu Sumi ikut `KepercayaanSumi.PintuTerbuka` (K36), teh membuka pilihan Laras lagi (K37), perbaikan review Fase 4 yang jelas dari kode (K38).
- Hasil cek Play Mode Fase 4 dan Fase 5 bisa memberi perbaikan untuk malam sebelumnya; kerjakan sebelum menambah konten Malam 6 jika ada temuan berat.
- Cek Play Mode lengkap boleh dirangkum menjelang akhir proyek (beberapa fase sekaligus), tetapi aturan "Kriteria selesai setiap fase" tidak diubah kecuali rencana fase menyuruh.

Catatan "Fase 7" dan "Fase 7 (dari Fase 6)" sudah dikerjakan di Fase 7: input pemain berhenti setelah `State.Ending`, semua ending (termasuk dari `AlurMalam1`/`AlurMalam2`) ke `Scene_Epilog`, Malam 7 punya laju jam sendiri (250 detik nyata per jam gim), `AlurDesaMalam6.GantiMalam` memuat Malam 7, notifikasi "Malam 7 belum dibuat" dihapus, Bu Sumi bergabung di lingkaran garam (`HasilSidang.Berhasil`), puing jalur Fitnah dipakai epilog Fitnah. Sisanya dipindah ke catatan Fase 8 di bawah.

Fase 8: `UnityConnectSettings` m_Enabled 1 dan define `SENTIS_ANALYTICS_ENABLED` (ditambah editor sendiri) menyalakan layanan/analytics Unity; pastikan dimatikan untuk build rilis jika tidak dipakai. Pengaturan grafis baru "Layar penuh" saja; tambahkan pemilih resolusi jika tes Windows membutuhkannya. `PembuatBuild.Windows` membuat development build (tombol uji F5/F6/F9 hidup); build rilis harus non-development. Aset pengganti yang masih tersisa ditukar atau dicatat di layar kredit. Lisensi `pocong-scary`, mobil LMPV, Footsteps, Horror SFX, `old-sofas`, ButtonClick, KetukPintu, GerimisDiAtap, SuaraMauMuntah, Horror Starter Pack, dan Old Floor Linoleum (ALP) diisi di KREDIT. Model Sosok sekitar 30.000 segitiga: cek kinerja di laptop Windows. Props berat yang perlu di-decimate atau ditukar jika FPS Windows rendah: Wastafel 56k, AksesorisMandi 53k, DekorDapur 47k, Dispenser 22k, StopKontak sekitar 12k, KomporGas 12k segitiga. Lisensi props dekor diisi di KREDIT.

Fase 8 (dari Fase 7): Jalur Fitnah tertangkap menampilkan kartu Malam 7 panjang lagi (R3; sejak Finishing 2 jalur ini hanya untuk save lama). Penyimpangan epilog: kartu tampil sebelum setiap bidikan (tidak ada teks di atas gambar), `Cermin` tanpa `KacaGelap`/pantulan, tokoh tidak bisa berpose (Raka berdiri, Laras muntah/mimisan hanya teks, tanpa cincin Wiryo), tanpa suara hujan; partikel hujan bisa tampil kotak (keyword blend `MaterialPartikel`); warna pagi mungkin perlu disetel. Tata letak Watuireng disetel di scene (kandang 3,8 m dari jalan, kabut 0,1). `the-bathroom` (ganti tekstur bermerek nyata) dan `keris` (K16) ada di `Art/ThirdParty` tetapi belum dipakai skrip mana pun: pakai atau hapus. `AlurMalam3.LamaSosok` (40 detik nyata) relatif lebih panjang sejak jam 2x. Objek klik UI lama tetap ada saat `timeScale` 0 (tidak berbahaya). `AlurDesaMalam6` memeriksa `Ending` setelah `PergantianMalam.Lanjut` (pertahankan). Risiko Play Mode Fase 6 yang belum dicek: timeline `Malam6_Berhasil`/`Malam6_Gagal` (wrap None) membuat Pak Joko mundur sekitar 1 m dan dua warga melompat dari dinding saat akhir; kerumunan tampil di posisi akhir saat fade-in lalu melompat 15 m ketika timeline datang mulai (urutan di `AlurDesaMalam6.Sidang`); material partikel api (`MaterialPartikel`) bisa tampil kotak (keyword blend belum di-set); file `TeriakBakar` belum ada (tampil teks); kain obor tetap berpendar setelah `SinyalTurunkanObor`; teks `AmbilTeh` Malam 5 bisa terbaca lagi di Malam 6 (R7). Daftar Minor lengkap: `.superpowers/sdd/review-tasks-7-10.md`.

Catatan: daftar cek di bawah yang ditulis sebelum 5 Des menyebut "Bangun Ulang Semua" dan skrip pembuat scene. Sejak editor-driven, prasyarat itu cukup "buka editor", dan perbaikan tata letak dikerjakan langsung di scene. Sejak Finishing 2 (7 Des), butir lama yang menyebut `Scene_Makam`, `PanelSidang`, pesan penutup epilog, tab Catatan (Catatan Bapak/Raka), kartu "[ Spasi ]" untuk jeda kecil, monolog notifikasi, roda mouse sebagai satu-satunya cara ganti barang, benda ritual di meja, warga di pekarangan Malam 4, atau Malam 7 jalur Fitnah dari sidang gagal sudah tidak berlaku; yang berlaku adalah Daftar Cek Finishing 2.

## Daftar Cek Play Mode Fase 0B (dikerjakan tim)

Buka `Assets/_Project/Scenes/Scene_Sandbox0B.unity`, tekan Play, lalu cek:

1. Kartu teks "Sandbox Fase 0B" memudar masuk, tampil sekitar 4 detik, lalu memudar keluar. Selama tampil, pemain tidak bisa bergerak dan jam tidak berjalan.
2. W/A/S/D berjalan, Shift berlari (terasa lebih cepat), mouse memutar pandangan, dongak berhenti di sekitar 80°. Kursor terkunci saat bermain.
3. Jam di kanan atas mulai 17.30 dan naik 1 menit gim setiap sekitar 2 detik nyata.
4. F menyalakan/mematikan senter. Baterai turun sekitar 1% setiap 6 detik saat menyala. E di "Stop kontak" mengisi baterai ke 100% dan muncul notifikasi.
5. C membuka kompas di kanan bawah. Mendekati bola "Media M1" membuat jarum berputar makin cepat; menjauh lebih dari 12 m membuat jarum diam.
6. Q ke arah "Foto keluarga" memunculkan kilatan putih dan notifikasi "Foto keluarga dipotret." lalu "Papan Bukti diperbarui (Jurnal [Tab]).". Q ke arah lain hanya memunculkan kilatan.
7. E di "Meja" membuka dialog Bu Sumi; jam berhenti, terjemahan tampil miring dalam kurung. Tombol 1 lanjut ke kalimat berikutnya dan muncul notifikasi bukti; E menutup dialog.
8. Tab membuka Jurnal (jam berhenti). Tombol 1/2/3 berganti tab. Papan Bukti menampilkan "[KATANYA] K1 ..." atau "[BUKTI] B5 ...". Tab menutup Jurnal.
9. Kotak "Hanya Malam 2-3" tidak terlihat (karena sekarang Prolog, malam 0).
10. Catat hal yang terasa salah (kecepatan, sensitivitas mouse, ukuran teks) untuk disetel di 0C.

## Daftar Cek Play Mode Fase 0C (dikerjakan tim)

Prasyarat: Shader Graph `PSX_Layar`, material, dan `MixerUtama` sudah dibuat, font sudah terpasang (langkah di `docs/superpowers/plans/2026-11-16-fase-0c-gaya-dan-menu.md`, bagian "Persiapan Tim"). Buka `Assets/_Project/Scenes/Scene_MainMenu.unity`, tekan Play.

1. Peringatan konten tampil lebih dulu dan kursor terlihat. Enter atau klik "Lanjut" membuka menu. Tombol bisa dipilih dengan mouse dan dengan panah/WASD + Enter; tombol terpilih berwarna karat.
2. Jika belum ada save, tombol "Lanjutkan" tidak ada.
3. Pengaturan: ubah volume, sensitivitas, Balik sumbu Y. Stop lalu Play lagi: nilainya masih sama. Esc menutup pengaturan.
4. "Mulai Baru" memuat sandbox. Kursor terkunci, kartu teks tampil, lalu pemain bisa bergerak.
5. Tidak ada peringatan mixer atau parameter di Console.
6. Tepi objek terlihat seperti piksel besar yang tajam, bukan buram.
7. Color banding/dither terlihat di gradasi kabut dan tepi cahaya senter.
8. Warna dan kepadatan kabut sesuai gaya; dinding jauh tertelan kabut.
9. Grain dan vignette terlihat halus (tidak mengganggu).
10. Highlight tidak kusam atau abu-abu. Jika kusam, catat untuk tim: coba Tonemapping None atau matikan HDR.
11. Esc membuka menu jeda: jam berhenti, jarum kompas (C) berhenti berputar, kursor terlihat. "Lanjut" atau Esc menutupnya dan kursor terkunci lagi. Esc saat dialog atau Jurnal terbuka tidak membuka menu jeda.
12. Dari menu jeda buka Pengaturan, naikkan sensitivitas, kembali: putaran mouse terasa lebih cepat. Balik sumbu Y membalik dongak.
13. Shift kanan juga berlari.
14. Regresi 0B saat dunia berhenti: buka dialog di Meja segera setelah memotret Foto keluarga; notifikasi tetap hilang sendiri sekitar 3 detik dan kilatan kamera tetap memudar.
15. Save: tekan F5 (notifikasi "Checkpoint disimpan.", Kondisi Ibu 60 di kiri atas). Esc > "Keluar ke Menu Utama" (peringatan konten tidak tampil lagi). "Lanjutkan" kini ada; klik: Kondisi Ibu 60. Tekan F9: Kondisi Ibu 55. Stop Play. Play lagi dari `Scene_MainMenu`, "Lanjutkan": Kondisi Ibu tetap 55 (penalti tersimpan).
16. "Mulai Baru" saat ada save memunculkan konfirmasi. "Batal" kembali ke menu. "Ya, mulai baru": Kondisi Ibu 60; keluar ke menu lalu "Lanjutkan": tetap 60 (save lama tertimpa).
17. Tekstur: taruh satu gambar besar (misalnya 2048 px) di `Assets/_Project/Art/Textures/`. Di Inspector: Max Size 256, Filter Mode Point, Generate Mipmap mati.
18. Font (VT323 dan Kalam sudah terpasang): teks UI memakai VT323 (sejak 28 Nov: SyneMono/Playfair, VT323 dihapus) dan tab Buku Harian (Tab > 2) memakai Kalam. Tidak ada peringatan font di Console.
19. Catat nilai gaya yang ingin diubah (kuat dither, grain, vignette, kabut, ukuran teks). Setelah disetel, status `docs/style-guide.md` diganti dari DRAF menjadi TERKUNCI dan Fase 0 ditandai selesai.

## Daftar Cek Play Mode Fase 1 (dikerjakan tim)

Prasyarat: Task 13 selesai dan editor dibuka sesudahnya. Buka `Assets/_Project/Scenes/Scene_MainMenu.unity`, tekan Play. Tombol uji (hanya editor dan development build): **F5** simpan checkpoint, **F6** jam gim +30 menit, **F9** tertangkap. Selama file suara asli belum ada, bunyi diganti teks "(Suara: ...)" di HUD; itu dihitung lolos. Tidak ada suara tokoh di Fase 1: semua percakapan hanya teks. Tiga cutscene (butir 2, 8, 23) adalah Timeline; selama cutscene Esc tidak membuka menu jeda. Catat nomor butir yang gagal beserta apa yang terlihat.

**Menu dan Prolog di jalan desa**

1. "Mulai Baru" memuat jalan desa, bukan sandbox. Layar hitam, kartu "Telepon dari Laras" tampil sekitar 8 detik (teks saja, tanpa suara). (Sejak Finishing 1: telepon tampil sebagai dialog di atas layar hitam.)
2. Kamera adegan menampilkan gapura dan ojek. Dialog Tukang Ojek 1 baris; E menutupnya. Timeline: ojek bergerak mulus menjauh sekitar 3 detik (tidak melompat ke titik nol dunia), suara motor di awal, lalu ojek hilang dan kontrol kembali.
3. Kartu "Prolog: Pulang" tampil sekitar 4 detik, lalu pemain bisa bergerak dan muncul notifikasi cara berjalan dan berlari. Selama adegan dan kartu: pemain tidak bisa bergerak, titik bidik, jam, dan baterai tidak tampil.
4. Jam mulai 17.30 dan baru berjalan setelah pemain bisa bergerak. Esc (menu jeda) menghentikan jam.
5. Kabut awal tipis (gapura masih terlihat dari sekitar 30 m). Di kebun bambu muncul notifikasi senter (F) satu kali saja, walaupun zona dilewati bolak-balik.
6. Jembatan bambu bisa dilewati tanpa tersangkut, dan pemain tidak bisa turun ke air di kiri atau kanannya.
7. Setelah jembatan: azan terdengar satu kali (atau teks penggantinya), lalu kabut menebal selama sekitar 20 detik sampai jarak pandang sekitar 15 m.
8. Di depan rumah Bu Sumi: Timeline: kamera adegan membidik jendela dan mendekat pelan, sekitar 2,5 detik kemudian siluet hilang, tirai menutup, lampu jendela meredup (sekali, tidak meredup dua kali), lalu kontrol kembali sekitar 4 detik sejak mulai. Terjadi satu kali saja.
9. Pemain tidak bisa keluar dari jalan: ke kiri, ke kanan, atau ke belakang gapura.
10. Pintu rumah keluarga menampilkan prompt "Masuk rumah". E: suara pintu, layar memudar ke hitam, lalu rumah keluarga dimuat.

**Prolog di rumah**

11. Layar memudar dari hitam, pemain berdiri di dalam pintu depan menghadap ruang tengah, dan dialog sambutan Laras (3 baris) berjalan sendiri.
12. Bidan Wulan berdiri di ambang pintu kamar Ibu dan menghalangi jalan masuk. E: dialog 3 baris, lalu notifikasi barang baru.
13. Setelah dialog itu: layar hitam sebentar, Bidan Wulan tidak ada lagi, lalu tiga notifikasi berurutan (pamit, tombol I, tombol Tab) tanpa pesan kembar. Dialog Bidan Wulan tidak bisa diulang.
14. I membuka inventaris: 1 barang dengan nama dan keterangan, jam berhenti. I atau Esc menutupnya. Esc yang menutup panel tidak ikut membuka menu jeda.
15. Tab membuka Jurnal; Esc menutupnya. Tab Catatan: dua entri pertama Catatan Raka berisi teks.
16. Masuk kamar Ibu: kamera adegan membidik ranjang, dialog 3 baris, layar hitam, kartu "Malam 1: Paku Pertama" sekitar 5 detik. Sesudahnya pemain berdiri di samping ranjang dan muncul notifikasi jam obat.

**Malam 1**

17. E ke Ibu sebelum 21.00 (prompt "Beri obat Ibu"): pesan bahwa belum waktunya, dengan jam yang benar.
18. Laras di ruang tengah: dialog 5 baris. Foto keluarga: dialog 2 baris. Kalender di dapur: 1 baris. Pintu gudang menampilkan prompt "Pintu gudang (terkunci)" dan tidak terbuka. Stop kontak mengisi baterai HP.
19. Blandar ruang tengah: tanpa senter, angka tidak terlihat. Senter (F) diarahkan ke blandar dari jarak kurang dari 7 m: angka terlihat dan notifikasi muncul satu kali. Angka tidak terlihat menembus dinding dari ruangan lain.
20. Lemari Bapak di kamar Ibu: E membuka panel gembok. Kode salah: pesan salah, panel tetap terbuka. Backspace menghapus angka, Esc membatalkan. Kode benar: gembok hilang, inventaris bertambah 2 barang, dan Jurnal > Buku Harian menampilkan Halaman 1 dan 2 (font Kalam).
21. F6 memajukan jam 30 menit. Pukul 21.00: jam berdentang dan muncul notifikasi HP. E ke Ibu: Kondisi Ibu naik 2 (60 menjadi 62), lalu dialog Ibu 1 baris dengan terjemahan miring dalam kurung. E sekali lagi: pesan bahwa obat sudah diberikan.
22. Uji terpisah ("Mulai Baru" lagi): biarkan lewat pukul 22.00 tanpa memberi obat. Dialog teguran Laras (2 baris) muncul satu kali; E ke Ibu: pesan bahwa jam obat sudah lewat.
23. Pukul 23.00, di ruangan mana pun pemain berada, cutscene Timeline berjalan (sekitar 11,5 detik): kamera ke ranjang lalu mendekat pelan, guncangan sekitar 3 detik, dua objek muncul di lantai, lampu listrik padam, teplok menyala, kamera memotong ke plafon sekitar 5 detik, lalu kontrol kembali dengan pemain di samping ranjang. Urutan bunyi: batuk, logam jatuh, listrik padam, langkah di atap. Musik latar terus berbunyi tanpa jeda yang terdengar di sambungan loop. Esc selama cutscene tidak membuka menu jeda. Buka `Assets/_Project/Timeline/Malam1_Cutscene23.playable` di jendela Timeline (pilih objek `Timeline Malam1_Cutscene23`): satu track gerak kamera dan empat sinyal di baris marker; director Update Method **Unscaled Game Time**.
24. Setelah cutscene: Laras tidak ada lagi di ruang tengah dan berlutut di dekat ranjang. Dua notifikasi tutorial memotret muncul berurutan.
25. Q ke arah paku di lantai (jarak sampai 6 m): kilatan, notifikasi foto, dan Jurnal > Papan Bukti menampilkan satu baris `[FOTO]`. Memotret lagi tidak menambah baris dan tidak memunculkan notifikasi kembar.
26. Setelah foto: dialog penutup 2 baris. Jika lemari belum dibuka, muncul pengingat lemari dan malam baru berganti setelah lemari dibuka. Jika lemari sudah dibuka: layar hitam, kartu "Malam 2: Boneka di Bawah Lantai" sekitar 8 detik, lalu kembali ke menu utama. (Sejak Fase 2: kartu Malam 2 ditampilkan di rumah, lalu Malam 2 dimulai.) (Sejak Finishing 1: butir 17-26 berubah menjadi aktivitas, tidur, saklar, dan kursi; lihat Daftar Cek Finishing 1.)

**Save**

27. "Mulai Baru" saat sudah ada save memunculkan konfirmasi. "Batal" kembali ke menu. "Ya, mulai baru": Prolog mulai lagi dari gapura dengan Kondisi Ibu 60 dan inventaris kosong.
28. "Lanjutkan" memuat scene yang benar: keluar ke menu saat masih di jalan desa lalu "Lanjutkan" = jalan desa dari awal Prolog; setelah masuk rumah = rumah keluarga dengan sambutan Laras; setelah kartu Malam 1 = di samping ranjang pada Malam 1 dengan inventaris yang sama dan tanpa Bidan Wulan; setelah kartu Malam 2 = rumah keluarga dengan notifikasi "Malam 2 belum dibuat (Fase 2)." dan Kondisi Ibu 12 lebih rendah daripada di akhir Malam 1. (Sejak Fase 2: kartu Malam 2 ditampilkan di rumah, lalu Malam 2 dimulai.)
29. Di Malam 1 tekan F9: Kondisi Ibu turun 5 dan scene dimuat ulang dari checkpoint. Stop Play, Play lagi, "Lanjutkan": penalti tetap. Lalu setelah cutscene 23.00 tekan F5, keluar ke menu, "Lanjutkan": rumah langsung dalam keadaan sesudah cutscene (lampu listrik padam, teplok menyala, paku di lantai, Laras di dekat ranjang) dan cutscene tidak terulang.

**Gaya, suara, dan catatan**

30. Gaya PSX sama di kedua scene dan di kedua kamera (kamera pemain dan kamera adegan): piksel besar yang tajam, dither, kabut. Tidak ada bidikan adegan yang tampak lebih halus daripada tampilan bermain.
31. Esc membuka menu jeda di kedua scene. Mengubah volume di Pengaturan memengaruhi bunyi adegan dan musik latar. Tidak ada error merah di Console selama seluruh alur dari butir 1 sampai 26.
32. Waktu tunggu (K4): main tanpa F6 dan catat berapa menit nyata dari tiba di rumah sampai pukul 21.00, dari memberi obat sampai pukul 23.00, dan berapa menit di antaranya tidak ada yang bisa dikerjakan.
33. Denah (K7): nilai ukuran ruangan, lebar pintu, letak perabot, dan panjang jalan desa. Catat yang perlu digeser; perubahannya dikerjakan di `PembuatDesa.cs` dan `PembuatRumahKeluarga.cs`.
34. Teks (K5): baca semua teks yang ditulis pengembang (sambutan Laras, kronologi, adegan Ibu di Prolog, teguran obat, kalender, Halaman 1, dua Catatan Raka, notifikasi tutorial) dan catat suntingannya. Dua Catatan Raka berisi informasi kesehatan dasar: periksa isinya.
35. Catat aset pengganti yang paling mengganggu (model atau suara) supaya dicari lebih dulu.

Hasil cek 2026-11-18: secara keseluruhan benar ("overall correct"). Dua temuan sudah diperbaiki (`459b5dc` paku dipindah ke genangan darah dan target foto dilebarkan; `12f4c6c` kursi tunggu untuk K4 opsi B) dan perlu dicek ulang di Play Mode: butir 19/25 (paku di atas genangan, Q memberi [FOTO]) dan kursi di kamar Ibu melompat ke 21.00/23.00 (tidak melewati pemberian obat). Juga `ba5c411`: bawaan gaya PSX diselaraskan ke 8 bit / dither 1.5 sesuai style guide.

## Daftar Cek Play Mode Fase 2 (dikerjakan tim)

Prasyarat: Task 12 selesai dan editor dibuka sesudahnya. Tombol uji (editor dan development build): **F5** simpan checkpoint, **F6** jam gim +30 menit, **F9** tertangkap. Bunyi yang filenya belum ada tampil sebagai teks "(Suara: ...)" di HUD; itu dihitung lolos. Percakapan teks saja. Cara cepat ke Malam 2: mainkan Malam 1 sampai selesai, atau "Lanjutkan" dari save yang dibuat setelah kartu Malam 2. Catat nomor butir yang gagal beserta apa yang terlihat.

**Masuk Malam 2**

1. Akhir Malam 1 (setelah foto paku, dialog penutup, lemari sudah dibuka): layar hitam, rumah dimuat ulang (lampu listrik menyala, paku, darah, dan teplok tidak ada), kartu "Malam 2: Boneka di Bawah Lantai" sekitar 8 detik dengan "Malam Kamis Kliwon", ringkasan siang, dan tujuan. Gerimis terdengar.
2. Raka berdiri di kamar Ibu menghadap ranjang. Dua notifikasi: kamar berbau anyir, dan petunjuk kompas (C). Kondisi Ibu (teks uji kiri atas) 12 lebih rendah daripada akhir Malam 1.
3. Kompas (C): jarum berputar makin kencang saat mendekat ke sisi timur ranjang Ibu, diam jika jauh (lebih dari 12 m).
4. Laras di ruang tengah: dialog 3 baris, lalu "Barang baru masuk inventaris". Inventaris (I) berisi "Kunci gudang". Kalender di dapur: "Rabu, Malam Kamis Kliwon." Wajah Ibu sedikit lebih pucat daripada di Malam 1 (K14).

**Gudang, celah, dan linggis**

5. Pintu gudang tanpa kunci: pesan terkunci. Dengan kunci: prompt "Buka pintu gudang", E membuka (bunyi kunci dan pintu), pintu hilang, ada petunjuk senter.
6. Masuk gudang pertama kali: adegan sekitar 4 detik, kamera mendekat ke celah di dinding kanan (timur), sosok tinggi gelap lewat di luar celah dari kiri ke kanan, stinger terdengar saat sosok di depan celah, lalu kontrol kembali. Tidak terulang saat keluar-masuk gudang lagi.
7. Linggis (bersandar di dinding gudang): "Ambil linggis", linggis hilang dari scene, inventaris bertambah. Isi gudang: rak alat tani dan tumpukan karung.

**Papan, boneka, dan aksara**

8. Berjalan di atas papan dekat ranjang Ibu: bunyi kopong dan notifikasi satu kali. E sebelum punya linggis: pesan butuh alat.
9. E dengan linggis ("Bongkar papan lantai dengan linggis"): papan hilang, lubang gelap dan boneka terlihat, notifikasi foto otomatis dan media, panel aksara terbuka. Jurnal > Papan Bukti menampilkan `[MEDIA] M1` tanpa menyebut bacaannya.
10. Panel aksara: sembilan kotak dalam dua baris (3 dan 6), kotak pertama ditandai warna karat, tabel Halaman 2 di kanan. Aksara tampil sebagai aksara Jawa (bukan kotak kosong); pada SE dan WO tanda taling di kiri aksara, pada KLI pasangan la di bawah ka. (Jika gambar belum dibuat: kotak berisi `[RA]` dan seterusnya, tabel berupa teks; dihitung lolos dengan catatan.)
11. Tombol 1–4 memilih bacaan. Salah: pesan "Bukan itu", tanda tidak pindah. Benar: bacaan tampil di bawah kotak, tanda pindah ke suku berikutnya. Esc menutup panel tanpa membuka menu jeda; E di boneka membuka lagi dengan kemajuan yang sama. Jam berhenti selama panel terbuka.
12. Setelah RA-T-MI dan SE-LA-SA-KLI-WO-N: panel tertutup, boneka hilang dari lubang, dialog 4 baris (Laras: "Selasa Kliwon... itu weton Ibu, Mas."), notifikasi hitung mundur, dan HUD kanan atas menampilkan "Selasa Kliwon: 5 malam lagi". Jika belum pukul 21.00, ada petunjuk obat dan kursi.

**Obat dan Mbah Wiryo**

13. Kursi di kamar Ibu setelah aksara terbaca dan sebelum 21.00: prompt "Duduk menunggu sampai 21.00", kartu jam, lalu pengingat obat. Beri obat: Kondisi Ibu +2.
14. Segera setelah obat (atau pukul 22.00 tanpa obat, setelah teguran Laras): ketukan pintu, layar hitam, kamera membidik Mbah Wiryo di dekat pintu depan, dialog dengan dua pilihan (tombol 1 dan 2). Kutipan "Barang begini jangan disimpan di rumah, Le. Biar Mbah yang larung ke kali, supaya ibumu tenang." tampil persis. (Sejak Finishing 1: Wiryo datang segera setelah aksara, bukan setelah obat/22.00.)
15. Pilihan "Serahkan": Kondisi Ibu turun 8, notifikasi Mbah Wiryo membawa boneka; kotak kayu di kamar Raka kosong. Jurnal: M1 bertanda "(diserahkan)". Uji terpisah, pilihan "Simpan": Kondisi Ibu tidak berubah, boneka tampil di atas kotak kayu kamar Raka.
16. Setelah pilihan: kamera ke Laras, "Ingat ya, Nduk." dengan terjemahan, Laras bergetar sekitar 2 detik, layar hitam, Mbah Wiryo dan Laras hilang.

**Sekuens bersembunyi**

17. Kartu "Malam Kamis Kliwon" (Laras masuk kamar, gemerincing paku), Raka di kamar Laras menghadap pintu. Musik tegang dan gemerincing paku terdengar; gemerincing makin keras saat Sosok dekat (suara 3D). Tiga notifikasi tutorial.
18. Sosok Santet (sekitar 2,2 m) keluar dari dapur dan berpatroli berkeliling ruang tengah tanpa tersangkut di saka, meja, atau pintu. (Sejak Finishing 1: Sosok 1,8 m.)
19. Lemari pakaian di dinding barat ruang tengah: E "Bersembunyi di lemari" memindahkan pandangan ke dalam lemari; W/A/S/D tidak menggerakkan, mouse masih memutar pandangan; prompt "[E] Keluar [Spasi] Tahan napas"; detak jantung terdengar. E lagi keluar ke depan lemari (tidak langsung masuk lagi).
20. Di dalam lemari tanpa menahan napas, saat Sosok lewat paling dekat: Sosok berbelok ke lemari dan Raka tertangkap. Dengan Spasi ditahan saat Sosok lewat: aman. Bar "Napas" mengecil saat menahan dan pulih setelah dilepas; setelah sekitar 8 detik napas lepas sendiri.
21. Model Sosok menghadap arah jalannya (K9-A; jika terbalik, lihat Task 9 Step 2) dan tidak tampak gepeng atau melayang.
22. Berjalan dalam sekitar 4 m dari Sosok: ia berbalik mendatangi. Berlari: ketahuan dari sekitar 8 m. Diam sambil menahan napas di tempat terbuka: tidak ketahuan walau Sosok lewat dekat.
23. Senter (F) diarahkan ke Sosok dari kejauhan (sampai 12 m) dengan jalur pandang bebas: Sosok mendatangi. Senter ke Sosok di balik dinding: tidak bereaksi.
24. Tertangkap: stinger, kartu "Sosok itu menemukan Raka.", layar hitam, rumah dimuat ulang dengan Raka di kamar Laras (bukan di awal Malam 2), Kondisi Ibu 5 lebih rendah (K12-A). Pilihan Mbah Wiryo tetap.
25. Kolong ranjang Ibu dan balik karung gudang (K13-A): masing-masing bisa dimasuki dan dikeluari dengan E; pandangan rendah (kolong sekitar 25 cm, karung sekitar 90 cm); Sosok tidak menemukan Raka yang menahan napas di sana.
26. Sampai kamar Raka tanpa tertangkap: Sosok hilang, musik berhenti, notifikasi gemerincing menjauh, sekitar 3 detik kemudian layar hitam, kartu "Malam 3: Tujuh Paku di Saka" dengan "Malam Jumat Legi" dan "(Bersambung...)", lalu menu utama. (Sejak Fase 3: kartu Malam 3 ditampilkan di rumah, lalu Malam 3 dimulai.)
27. Catat apakah sekuens terasa terlalu mudah atau terlalu sulit (berapa kali tertangkap, berapa lama), dan apakah Sosok pernah macet atau menembus dinding.

**Save, gaya, dan catatan**

28. "Lanjutkan" dari menu setelah butir 26: rumah keluarga dengan notifikasi "Malam 3 belum dibuat (Fase 3).", HUD "Selasa Kliwon: 4 malam lagi", Kondisi Ibu 12 lebih rendah. Tekan F5 di tengah Malam 2 setelah mengambil linggis, keluar, "Lanjutkan": pintu gudang sudah terbuka, linggis tidak ada di gudang, kartu Malam 2 tampil lagi. (Sejak Fase 3: kartu Malam 3 ditampilkan di rumah, lalu Malam 3 dimulai.)
29. Gaya PSX sama di kamera pemain dan kamera adegan (celah gudang, Mbah Wiryo). Kabut dan gelap gudang membuat senter perlu. Tidak ada error merah di Console selama butir 1–26.
30. Esc membuka menu jeda saat bersembunyi; Sosok berhenti selama jeda dan melanjutkan sesudahnya.
31. Teks (K15): baca semua teks yang ditulis pengembang (dialog Laras, baris Raka saat membaca, Mbah Wiryo selain kutipan, kartu, tiga Catatan Bapak di Jurnal > Catatan, isi Media M1) dan catat suntingannya. Periksa isi budaya Catatan Bapak.
32. Catat aset pengganti yang paling mengganggu (model atau suara) supaya dicari lebih dulu.

**Jika butir 18 gagal (Sosok tidak bergerak, error "tidak berada di NavMesh"):** periksa Console untuk "NavMesh gagal dibangun". Jalan keluar: perbesar `LantaiNavMesh.ukuran` atau turunkan `agentClimb`; jika pintu tidak bisa dilewati, perkecil `RadiusAgen` ke 0,2. **Jika Sosok berjalan menembus lemari atau saka:** collider benda itu tidak terkumpul (prefab Asli tanpa collider); laporkan. **Jika Sosok macet di titik patroli:** naikkan `SosokSantet.JarakTiba`. **Jika butir 20 terlalu sulit atau mudah:** setel `PerilakuSantet.JarakTangkap`, `KewaspadaanSantet.RadiusNapas`, atau geser titik "Patroli 5" di `PembuatMalam2.Sembunyi`, lalu bangun ulang (test Core mungkin perlu ikut disesuaikan; laporkan dulu). **Jika butir 6 beku atau sosok di celah tidak bergerak:** sama dengan jalan keluar Timeline Fase 1 (Update Method, wrap mode, `removeStartOffset`). **Jika butir 10 menampilkan kotak kosong:** font tidak termuat saat render; jalankan ulang `bash tools/render-aksara.sh` dan periksa nama file font.

Hasil cek 2026-11-18: secara keseluruhan oke. Butir 10 dihitung lolos dengan catatan (teks pengganti `[RA]`, gambar aksara menunggu font). Perbaikan sesudah cek ada di `git log 6106050..HEAD`.

## Daftar Cek Play Mode Fase 3 (dikerjakan tim)

Prasyarat: Task 12 selesai dan editor dibuka sesudahnya. Tombol uji (editor dan development build): **F5** simpan checkpoint, **F6** jam gim +30 menit, **F9** tertangkap. Bunyi yang filenya belum ada tampil sebagai teks "(Suara: ...)" di HUD; itu dihitung lolos. Percakapan teks saja. Cara cepat ke Malam 3: mainkan Malam 2 sampai selesai, atau "Lanjutkan" dari save yang dibuat setelah kartu Malam 3. Untuk menguji cabang berbeda (minta maaf, menuduh, salah cabut), tekan F5 di rumah keluarga tepat sebelum percabangan lalu "Lanjutkan" (F5 di desa atau rumah Bu Sumi juga dimuat di rumah keluarga). Catat nomor butir yang gagal beserta apa yang terlihat.

**Masuk Malam 3 dan Pakde**

1. Akhir Malam 2 (sampai kamar Raka tanpa tertangkap): layar hitam, rumah dimuat ulang, kartu "Malam 3: Tujuh Paku di Saka" sekitar 8 detik dengan "Malam Jumat Legi", ringkasan siang, dan tujuan. Tidak ada lagi kartu "(Bersambung...)" Malam 3. HUD "Selasa Kliwon: 4 malam lagi"; Kondisi Ibu (teks uji kiri atas) 12 lebih rendah daripada akhir Malam 2.
2. Motor berhenti (bunyi atau teks), ketukan, layar hitam, lalu kamera membidik Pakde Darmo di samping sofa ruang tengah; buah tangan ada di meja. Dialog 7 baris; kutipan "Kamu itu masih anak kecil, Le. Nggak ngerti keadaan. Tanah itu dijual, ibumu bisa berobat, kalian bisa hidup enak." tampil persis. Muncul notifikasi Papan Bukti diperbarui.
3. Setelah dialog: layar hitam, Pakde hilang, motor menjauh, Raka berdiri di kamarnya, dua notifikasi. Jurnal > Papan Bukti menampilkan `[KATANYA] K4` (pembeli tanah). Buah tangan tetap di meja.
4. Sofa di dinding selatan ruang tengah: dudukan menghadap ke tengah ruang, tidak melayang atau tenggelam, tidak menghalangi pintu kamar Raka atau pintu depan. (Jika menghadap dinding: Task 9 Step 2.)

**Halaman 3, jeritan, dan kompas**

5. Kotak sepatu di kamar Raka: "Buka kotak sepatu lama", dialog 2 baris, notifikasi halaman ditemukan dan bukti baru (B1). Jurnal > Buku Harian: Halaman 3 berisi teks. Jurnal > Papan Bukti: B1.
6. Segera setelah dialog kotak sepatu: kamera membidik ranjang Ibu, Ibu berguncang sekitar 2,5 detik, dentang jam dan jeritan (atau teksnya), lalu dua notifikasi (jeritan dan kompas). Terjadi sekali saja.
7. Kompas (C) berputar paling kencang di dekat saka guru timur laut ruang tengah (dekat pintu kamar Laras), lebih pelan di saka lain.
8. Setiap jam penuh (F6 mempercepat) sampai paku ketujuh tercabut: dentang, jeritan, dan notifikasi "Jam berdentang...". Tidak terjadi sebelum kotak sepatu dibuka, dan tidak lagi setelah paku tercabut semua.

**Saka, tang, Halaman 4, dan paku**

9. Ketuk saka (E, "Ketuk saka guru"): tiga saka berbunyi padat dengan notifikasi; saka timur laut berbunyi berongga, dempul hitam hilang, tujuh paku muncul, notifikasi media dan petunjuk ke gudang. Saka tidak bisa diketuk lagi setelah itu.
10. Kalender di dapur: "Kamis. Malam ini malam Jumat Legi."
11. Gudang terbuka sejak awal Malam 3 (tanpa kunci, pintunya tidak ada). Tang di rak alat: "Ambil tang", tang hilang, inventaris (I) bertambah "Tang". Halaman di rak: dialog 2 baris; Jurnal > Buku Harian Halaman 4 berisi aturan mencabut paku dan enam langkah ritual dengan tempat bahannya.
12. Paku tanpa tang: prompt "Paku berukir ...", E memunculkan "Butuh tang." Dengan tang: "Cabut paku berukir ...". Ukiran dari atas ke bawah: Selasa, Jumat, Minggu, Kamis, Sabtu, Rabu, Senin. Paku bisa dibidik satu per satu dari depan saka.
13. Urutan benar Jumat, Sabtu, Minggu, Senin, Selasa, Rabu, Kamis: setiap paku hilang dengan bunyi cabut; setelah paku ketujuh muncul "Jeritan Ibu berhenti" dan petunjuk Bu Sumi. Pintu depan kini berprompt "Pergi ke rumah Bu Sumi".
14. Uji terpisah, salah urutan: paku tidak lepas, Kondisi Ibu turun 5, stinger, Sosok Santet keluar dari dapur, musik tegang, notifikasi bersembunyi. Paku yang sudah dicabut tetap hilang.
15. Selama Sosok ada: lemari pakaian ruang tengah bisa dipakai bersembunyi, detak jantung terdengar, menahan napas bekerja seperti Malam 2. Sekitar 40 detik kemudian Sosok hilang dan muncul "Gemerincing paku itu menjauh". Salah cabut lagi saat Sosok masih ada: Kondisi Ibu −5 lagi, Sosok tidak muncul dua kali.
16. Tertangkap (atau F9 saat Sosok ada): kartu "Sosok itu menemukan Raka.", rumah dimuat ulang dengan Raka di ruang tengah (tanpa kartu Malam 3 panjang dan tanpa Pakde), Kondisi Ibu 5 lebih rendah daripada saat salah cabut. Stop Play, Play, "Lanjutkan": keadaan sama. (Sejak Finishing 1: dimuat ulang di gudang, bukan ruang tengah; semua paku tertancap lagi (HUD "Paku-paku itu tertancap lagi"), tang kembali di rak, Kondisi −5.)
17. Pintu depan sebelum paku ketujuh: "Aku tak bisa pergi selama Ibu menjerit. Cabut dulu paku di saka." Saat Sosok masih ada: "Gemerincing paku masih terdengar...".

**Jalan desa malam (K17-B)**

18. E di pintu depan: bunyi pintu, layar hitam, `Scene_Desa` pada malam hari: Raka berdiri di depan emper rumah keluarga menghadap selatan, kabut tebal, lampu jalan menyala, notifikasi arah ke rumah Bu Sumi. Tidak ada mobil, kartu Prolog, azan, atau tutorial senter. Jam terus berjalan.
19. Pintu rumah keluarga di desa sebelum berkunjung: "Aku harus menemui Bu Sumi dulu. Rumahnya di selatan, kanan jalan." Berjalan ke selatan sekitar 25 m: rumah Bu Sumi di kanan jalan, jendelanya menyala. Pintunya berprompt "Ketuk pintu Bu Sumi".
20. Ketuk: bunyi ketukan, layar hitam, `Scene_RumahBuSumi`: Raka di dalam ambang pintu dapur, Bu Sumi berdiri di depannya, dapur gelap (teplok mati), cahaya redup dari pintu belakang. Gaya PSX dan kabut sama.

**Rumah Bu Sumi**

21. Pintu keluar sebelum bicara: "Aku harus bicara dulu dengan Bu Sumi [E]." Teplok dan sumur sebelum bicara: "Aku harus bicara dulu dengan Bu Sumi [E]."
22. Bicara: kalimat Jawa dengan terjemahan miring dalam kurung, lalu tiga pilihan (tombol 1–3).
23. Pilihan 1 (minta maaf): Bu Sumi melunak dan menyebut teplok dan gentong, lalu layar hitam, Raka dan Bu Sumi di bale-bale, dialog cerita 8 baris dengan kutipan "Aku ora tau nyantet sapa-sapa. Aku mung tau nangis." dan "Wong sing teka tanpa diundang, ojo dikei apa-apa." persis, lalu notifikasi bahan.
24. Teplok di meja: "Perbaiki lampu teplok", kartu sekitar 2,5 detik, dapur menjadi terang hangat. Lewat pintu belakang ke halaman: sumur "Timba air untuk Bu Sumi", kartu, bunyi timba. Setelah keduanya: "Sudah beres. Kembali dan beri tahu Bu Sumi [E]." Bicara: terima kasih. Bicara lagi: pamit.
25. Uji terpisah, pilihan 3 (menawarkan bantuan) tanpa minta maaf: teplok dan sumur, lapor ke Bu Sumi, terima kasih, lalu langsung adegan cerita di bale-bale (Kepercayaan 1).
26. Pintu keluar setelah bicara tetapi sebelum membantu: peringatan sekali, E lagi untuk keluar. Keluar: layar hitam, desa, Raka di depan pintu rumah Bu Sumi menghadap jalan, notifikasi arah pulang. Ketuk lagi: "Sudah larut. Bu Sumi tidak membuka pintunya lagi malam ini."
27. Uji terpisah, pilihan 2 (menuduh): Bu Sumi mengusir Raka; bunyi pintu dibanting, layar hitam, desa di depan pintu Bu Sumi, notifikasi pintu dibanting dan Halaman 4.
28. Pintu rumah keluarga di desa setelah berkunjung: layar hitam, rumah keluarga, Raka berdiri di dalam pintu depan, notifikasi keadaan bahan. Pintu depan lagi: "Sudah larut. Aku tidak keluar lagi malam ini." "Lanjutkan" dari menu setelah keluar di tengah jalan desa: rumah keluarga dari checkpoint terakhir (kunjungan hilang jika checkpoint dibuat sebelum berangkat).

**Ritual Penangkal (K25-B)**

29. Jalur tanpa bahan dari Bu Sumi (pilihan 2): pintu belakang dapur kini terbuka (di Malam 1–2 tertutup). Rak bumbu di meja dapur "Ambil garam", pohon kelor di pekarangan belakang "Petik daun kelor", bambu kuning di gudang "Ambil bilah bambu kuning". Sebelum Halaman 4 dibaca, ketiganya tidak berprompt. Pekarangan berpagar, tidak bisa keluar.
30. Anglo di dapur sebelum bahan lengkap: E memberi notifikasi bahan belum lengkap; meja kecil di sampingnya kosong. Setelah bahan lengkap: toples garam, ikat daun kelor, korek api di meja, bilah bambu kuning bersandar. Prompt anglo "Letakkan boneka kain di anglo" jika boneka disimpan di Malam 2, selain itu "Letakkan tujuh paku di anglo".
31. Urutan benar: anglo, garam, kelor, korek (api anglo menyala, cahaya jingga dan bunyi api), bambu: setiap langkah memberi notifikasi; setelah bambu muncul petunjuk kubur abu, dan anglo serta benda-benda itu tidak berprompt lagi. Salah langkah (misalnya korek sebelum garam): "Ritual gagal...", api padam, mulai lagi dari anglo. E pada garam sebelum anglo: "Belum ada media di atas anglo." Jam tetap berjalan selama ritual.
32. Pekarangan: tanah "Kubur abu di sini": notifikasi media dinetralkan, Kondisi Ibu +8, Jurnal media itu "(dinetralkan)", api anglo padam. Jika boneka yang dinetralkan, boneka di kotak kayu kamar Raka hilang, dan anglo kini menawarkan paku. Ritual kedua memakai bahan yang sama.

**Obat dan penutup**

33. Obat 21.00 seperti malam sebelumnya. Jika semua tujuan selesai sebelum 21.00: notifikasi jam obat dan kursi; kursi di kamar Ibu "Duduk menunggu sampai 21.00"; malam belum ditutup sebelum obat diberikan atau pukul 22.00 lewat. Jika jendela obat lewat saat Raka di desa atau rumah Bu Sumi, teguran Laras muncul setelah pulang.
34. Setelah obat (atau 22.00): layar hitam, kartu "Malam 4: Rambut di Dasar Sumur" dengan "Malam Sabtu Pahing" dan "(Bersambung...)", lalu menu utama. "Lanjutkan": rumah keluarga dengan notifikasi "Malam 4 belum dibuat (Fase 4).", HUD "3 malam lagi", Kondisi Ibu 12 lebih rendah.

**Regresi, gaya, dan catatan**

35. Prolog dan Malam 1–2 tetap berjalan: Prolog di desa sama seperti sebelumnya (mobil, azan, siluet Bu Sumi, pintu rumah "Masuk rumah"), pintu Bu Sumi di desa tidak bereaksi di Prolog; pintu belakang tertutup; Pakde, paku, benda ritual, dan pekarangan tidak muncul atau tidak bereaksi; Sosok Malam 2 berpatroli tanpa macet di sofa.
36. Tidak ada error merah di Console selama butir 1–34, di ketiga scene.
37. Teks (K24): baca semua teks yang ditulis pengembang (dialog Pakde selain kutipan, semua kalimat Jawa Bu Sumi dan terjemahannya, cerita tiga tahun lalu, kotak sepatu, Halaman 3, Halaman 4, Catatan Bapak "Rumah limasan dan saka guru" dan "Daun kelor dan bambu kuning", isi Media M2, K4, B1, notifikasi ritual dan jalan desa) dan catat suntingannya. Minta anggota tim yang fasih memeriksa bahasa Jawa.
38. Catat: apakah urutan ukiran paku terlalu mudah atau sulit, apakah 40 detik Sosok terasa pas, berapa menit nyata dari awal Malam 3 sampai kartu Malam 4 (termasuk jalan desa), apakah benda ritual mudah dibidik, dan aset pengganti yang paling mengganggu (Pakde, Bu Sumi, rumah Bu Sumi, anglo).

**Jika butir 12 gagal (prompt paku tidak muncul, yang muncul tidak ada atau "Ketuk saka guru"):** collider `KetukSaka` menutupi paku; geser paku menjauh dari saka dengan memperkecil `x - 0.02f` di `PembuatMalam3.SakaDanPaku` (misalnya `x - 0.05f`) lalu bangun ulang. **Jika butir 14 gagal (Sosok tidak muncul, error "tidak berada di NavMesh"):** titik muncul (−0,5; 10,5) di dapur terhalang anglo atau meja; geser `TitikMunculSosokMalam3` di `PembuatMalam3.Pasang`. **Jika butir 4 gagal:** arah sofa (Task 9 Step 2) atau ukuran di `Prefab("Sofa", ...)`. **Jika butir 18 atau 20 gagal (scene tidak dimuat, error "Scene ... couldn't be loaded"):** scene belum terdaftar; jalankan ulang "Bangun Ulang Semua" dan periksa `EditorBuildSettings.asset`. **Jika butir 18 menaruh Raka di dalam emper atau melayang:** geser `TitikDepanRumahMalam3` di `PembuatDesa.Malam3`. **Jika butir 19 gagal (pintu Bu Sumi tidak berprompt):** collider `PintuBuSumi` tertutup dinding depan `RumahKecil`; geser x dari 7,3 ke 7,1. **Jika butir 29 gagal (tidak bisa lewat pintu belakang):** periksa bahwa `PintuBelakang` mati di Malam 3 (`AktifDiMalam` 0–2 di objek Sutradara). **Jika butir 30–31 sulit dibidik:** perbesar ukuran collider di daftar `benda` di `PembuatMalam3.Ritual`.

Hasil cek 2026-11-19: tim mengecek Play Mode Fase 3, lulus. Perbaikan dari playtest (teks, suara, jam, Spasi melewati adegan) ada di `git log 5291e4d..78a52b2`.

(Sejak Fase 4: butir 34 menampilkan kartu Malam 4 di rumah, lalu Malam 4 dimulai.)

## Daftar Cek Play Mode Fase 4 (dikerjakan tim)

Prasyarat: Task 9 selesai dan editor dibuka sesudahnya. Tombol uji (editor dan development build): **F5** simpan checkpoint, **F6** jam gim +30 menit, **F9** tertangkap. **Spasi** melewati cutscene dan kartu. Bunyi yang filenya belum ada tampil sebagai teks "(Suara: ...)" di HUD; itu dihitung lolos. Percakapan teks saja. Cara cepat ke Malam 4: mainkan Malam 3 sampai selesai, atau "Lanjutkan" dari save setelah kartu Malam 4. Untuk menguji cabang (bela/diam, kejar), tekan F5 di rumah sebelum percabangan lalu "Lanjutkan". Catat nomor butir yang gagal beserta apa yang terlihat.

**Masuk Malam 4**

1. Akhir Malam 3 (obat/22.00): layar hitam, rumah dimuat ulang, kartu "Malam 4: Rambut di Dasar Sumur" sekitar 8 detik dengan "Malam Sabtu Pahing", ringkasan siang (air sumur berbau busuk), dan tujuan. Tidak ada lagi kartu "(Bersambung...)" Malam 4 atau notifikasi "Malam 4 belum dibuat". HUD hitung mundur "3 malam lagi"; Kondisi Ibu (teks uji kiri atas) 12 lebih rendah daripada akhir Malam 3.
2. Raka berdiri di dalam rumah. Notifikasi "Ada sesuatu di dasar sumur belakang. Pinjam tali dan pengait di pos ronda." HUD "Tujuan:" menunjukkan tujuan berikutnya. Lubang plafon dapur tertutup di Malam 1–3 dan terbuka di Malam 4.

**Pos ronda (Scene_Desa)**

3. Pintu depan: layar hitam, `Scene_Desa` malam: Raka di depan rumah keluarga, pos ronda terlihat di jalan, kabut tebal, lampu jalan menyala. Tidak ada mobil Prolog, azan, atau pintu Bu Sumi yang bereaksi. Jam terus berjalan.
4. Pos ronda: Pak Joko dan dua warga, tidak melayang, tidak menembus pos, Pak Joko menghadap jalan. Dialog warga membicarakan Bu Sumi; K1 dan K2 masuk (Jurnal > Papan Bukti `[KATANYA] K1`, `K2`). Kutipan Warga 1 "Wong tuwo kae pancen dukun. Bojone mati, saiki males." dan Pak Joko "Mas Raka, kalau memang terbukti, warga yang akan bertindak. Desa ini harus aman." tampil persis, terjemahan miring dalam kurung untuk kalimat Jawa.
5. Pilihan diam atau membela Bu Sumi (tombol 1/2). Membela: Kepercayaan bertambah. Uji terpisah, diam: Kepercayaan tidak berubah; baris terakhir jalur diam tampil.
6. Setelah bicara: Inventaris (I) bertambah "Tali tambang" dan "Pengait besi". Pintu rumah di desa: masuk lagi ke rumah (dalam `Scene_Desa`).

**Kerekan sumur dan M3**

7. Sumur di pekarangan belakang tanpa tali/pengait: "Aku butuh tali dan pengait. Pinjam di pos ronda desa." Dengan keduanya: prompt "Tahan E untuk menarik kerekan"; selama ditahan HUD menampilkan bar Tarik dan bar Tempo (zona hijau/kuning/merah; bungkusan jatuh hanya di zona merah).
8. Menarik terlalu lama tanpa melepas (tempo melewati batas): bunyi benda jatuh ke air, "Terlalu cepat! Bungkusannya jatuh lagi. Tarik lebih pelan.", ulang dari bawah. Menarik dengan lepas-tahan sampai 100%: bungkusan naik; notifikasi foto otomatis dan Media; Jurnal > Papan Bukti `[MEDIA] M3`.

**Sekuens kejar (K29-A)**

9. Setelah M3 (checkpoint otomatis): cutscene pendek, Sosok muncul dekat sumur, musik kejar. Sosok mengejar setelah mendeteksi Raka, tanpa macet di pagar, sumur, atau pintu belakang.
10. Lolos = masuk pintu belakang dapur: Sosok berhenti, musik berhenti, tujuan "Lari dari Sosok ke pintu belakang dapur" selesai. Segera sesudahnya adegan dua warga menuduh (kutipan Warga 2 "Lho, itu rambut Mbok Sumi! Siapa lagi yang rambutnya putih panjang begitu?" persis); K3 masuk (`[KATANYA] K3`).
11. Tertangkap (atau F9 saat kejar): kartu "Sosok itu menemukan Raka.", rumah dimuat ulang dengan Raka di dekat sumur (bukan di dalam rumah), Kondisi Ibu 5 lebih rendah, M3 tetap ditemukan.
12. Perhatikan: apakah Raka bisa naik ke plafon saat dikejar dan apa yang terjadi; apakah Sosok masuk rumah setelah kejaran; apakah Sosok bisa sampai ke lantai plafon.
13. Jika butir 9 gagal (Sosok tidak bergerak, error "tidak berada di NavMesh"): periksa Console "NavMesh gagal dibangun"; perbesar `LantaiNavMesh.ukuran` pekarangan atau turunkan `agentClimb`; jika macet, perkecil `RadiusAgen`. Jika cutscene beku: jalan keluar Timeline Fase 1/2 (Update Method Unscaled Game Time, wrap None, `removeStartOffset`).

**Halaman 5, plafon, B2 (opsional)**

14. Kalender dapur Malam 4: E memberi Halaman 5; Jurnal > Buku Harian Halaman 5 berisi teks (ayah menemukan paku di bantalnya sebelum sakit). Kalender malam lain tidak muncul.
15. Tangga di gudang: "Ambil tangga", Inventaris bertambah "Tangga kayu" (D4, dulu "Tangga bambu"). Plafon dapur tanpa tangga: "Terlalu tinggi. Ambil tangga kayu di gudang." Dengan tangga: layar hitam singkat, Raka di plafon; telur cemani (M4) bisa diambil (`[MEDIA] M4`). Turun: layar hitam singkat, kembali ke dapur. Collider plafon tidak menghalangi jalan di dapur.
16. Setelah M4, kembali ke pos ronda: dialog ayam cemani ditawarkan lebih dulu, B2 masuk (`[BUKTI] B2`). Sebelum M4 ditemukan, dialog ini tidak muncul.

**Obat dan penutup**

17. Obat 21.00 seperti malam lain. Jika semua tujuan selesai sebelum 21.00: notifikasi jam obat; kursi di kamar Ibu "Duduk menunggu sampai 21.00". Beri obat: Kondisi Ibu +2.
18. Setelah obat (atau 22.00): layar hitam, kartu "Malam 5: Tanah Merah" dengan "Malam Minggu Pon" dan "(Bersambung...)", lalu menu utama. "Lanjutkan": rumah keluarga dengan notifikasi "Malam 5 belum dibuat (Fase 5).", HUD "2 malam lagi", Kondisi Ibu 12 lebih rendah.

**Ritual, save, regresi, gaya**

19. Anglo dapur: M3 (lalu M4 jika ditemukan) bisa dinetralkan dengan ritual seperti Malam 3. Setiap media dinetralkan: Kondisi Ibu +8, Jurnal media "(dinetralkan)". Bahan dari Malam 3 dipakai lagi.
20. F5 di tengah Malam 4 setelah ambil tali, keluar, "Lanjutkan": tali ada di inventaris, kartu Malam 4 tampil lagi, pos ronda tidak memberi tali dua kali. Setelah M3 lalu "Lanjutkan": sumur dan kalender dalam keadaan yang benar.
21. Regresi: Prolog dan Malam 1–3 tetap berjalan (mobil/azan Prolog, Pakde, tujuh paku, rumah Bu Sumi Malam 3, Sosok Malam 2/3 tanpa macet). Pintu depan Malam 3 hanya aktif di Malam 3. Spasi melewati cutscene dan kartu di semua malam.
22. Tidak ada error merah di Console selama butir 1–19, di kedua scene. Esc membuka menu jeda; Sosok berhenti selama jeda saat kejar. Tombol UI berbunyi klik. Gaya PSX (render scale 0,8 + SMAA) sama di kamera pemain dan kamera adegan.

**Teks dan catatan**

23. Teks (R7): baca semua teks pengembang (dialog Pak Joko dan warga selain kutipan, baris Raka saat M3/Halaman 5, notifikasi pos ronda dan kerekan, isi Media M3/M4, Halaman 5) dan teks yang ditulis ulang di `docs/teks-revisi-fase4.md`. Minta anggota yang fasih memeriksa bahasa Jawa warga.
24. Catat: rasa kerekan (terlalu mudah/sulit), keadilan kejaran (berapa kali tertangkap), menit nyata dari awal Malam 4 sampai kartu Malam 5 (jam kini dua kali lebih cepat), dan aset pengganti yang paling mengganggu (pos ronda, Pak Joko, warga, sumur).

Hasil cek: belum dicek (menunggu tim sebelum merge PR Fase 4).

## Daftar Cek Play Mode Fase 5 (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua". Tombol uji: **F5** simpan checkpoint, **F6** jam +30 menit, **F9** tertangkap. **Spasi** melewati kartu. Bunyi tanpa file tampil sebagai "(Suara: ...)". Cara cepat: "Lanjutkan" dari save setelah kartu Malam 5. Untuk menguji cabang (Laras keras, Kepercayaan berbeda), F5 di rumah sebelum percabangan lalu "Lanjutkan". Catat nomor butir yang gagal.

**Pohon asem (K31-A)**

3. Kompas (C) berputar makin kencang ke arah pohon asem di ujung timur pekarangan belakang.
4. Pacul dan galah di gudang: "Ambil pacul", "Ambil galah bambu", masuk inventaris.
5. Kaki pohon tanpa pacul: "Butuh pacul dari gudang." Dengan pacul: bunyi gali, dialog kendi, `[MEDIA] M5` di Papan Bukti, tujuan berikutnya "Bandingkan tanah".
6. Kain di dahan tanpa galah: pesan butuh galah. Dengan galah: bunyi kain jatuh, `[MEDIA] M6`. Opsional; malam tetap bisa selesai tanpanya.
7. Anglo dapur: M5 lalu M6 bisa dinetralkan (Kondisi Ibu +8 masing-masing, "(dinetralkan)").

**Desa dan makam (K32-A)**

8. Pintu depan: `Scene_Desa` malam, Raka di depan rumah. Gerbang makam di ujung utara sebelum gali kendi: "Belum ada yang perlu kubandingkan di makam." Sesudahnya: masuk `Scene_Makam`.
9. Makam: kabut, cahaya bulan dingin, nisan dan kamboja, suasana makam. Tidak bisa keluar dari area makam selain lewat gerbang.
10. Nisan Pak Hadi: dialog 2 baris.
11. Titik sampel 1–3: bunyi gali, panel dua kolom (Tanah kendi | Sampel N), baris Warna/Tekstur/Bau, "Tidak cocok." Jam berhenti selama panel. E atau Esc menutup; Esc tidak membuka menu jeda. Setelah sampel ke-1 dan ke-2: "Tidak cocok. Masih ada ... titik lagi."
12. Setelah sampel ke-3: layar hitam, kamera ke Pak Lasno, dialog; kutipan "Lemah abang ngene iki dudu soko kene, Mas. Iki lemah makam Watuireng." dengan terjemahan miring persis. `[BUKTI] B3`; K1 kini "terbantahkan".
13. Gerbang keluar makam: kembali ke desa **di depan gerbang makam** (bukan depan rumah).
14. Keluar makam sebelum tiga sampel lalu masuk lagi: sampel mulai dari awal (R4), Pak Lasno belum muncul.

**Laras (K37-A)**

15. Pintu kamar Laras: dialog dengan dua pilihan (kutipan GS persis).
16. Pilihan lembut: kutipan "Aku lihat Mbah Wiryo di sumur, Mas. Tengah malam. Dia bilang kalau aku cerita, Ibu cepat mati..." persis, `[BUKTI] B4`, Jurnal Halaman 6 berisi teks, K3 "terbantahkan", tujuan BicaraLaras selesai.
17. Uji terpisah, pilihan keras: Laras menangis, HUD "Laras menangis dan mengunci pintu kamarnya." E lagi: "Pergi, Mas..." + petunjuk teh. Ke desa lalu pulang: tetap terkunci.
18. Teh di dapur: "Ambil teh hangat", inventaris "Teh hangat" dan "Sisa makanan". Pintu Laras: bunyi gelas, dialog teh, pilihan muncul lagi; teh hilang dari inventaris.

**Bu Sumi (K36-A)**

19. Kepercayaan ≥ 2 (dari Malam 3–4): pintu Bu Sumi di desa membuka `Scene_RumahBuSumi`; dialog sisir hilang (`[BUKTI] B5`), surat (Halaman 7, `[BUKTI] B7`, K2 "terbantahkan"), kutipan "Bapakmu wis njaluk ngapura. Aku wis ngapura. Sing ora ngerti mung wong sak desa." dengan terjemahan persis.
20. Kepercayaan 3: dialog minyak sereh sesudahnya; Kepercayaan < 2: hanya "Wis bengi, Le..." dan B5/B7 tidak didapat.
21. Keluar rumah Bu Sumi: desa di depan pintu Bu Sumi. E lagi pada Bu Sumi: pamit.
22. Uji terpisah (save dengan `PintuSumiTerbukaMulaiMalam` > 5, mis. menuduh lewat F5-trik bila ada): pintu "tertutup rapat".

**Rumah Pakde (K33-A, K35-A, opsional)**

23. Pagar rumah Pakde di desa: `Scene_RumahPakde`, anjing berpatroli dengan geraman 3D, tidak macet di pagar/teras.
24. Berlari dekat anjing: gonggongan, kartu, kembali ke desa di depan rumah Pakde; Kondisi Ibu tidak berubah.
25. Mangkuk dengan sisa makanan: anjing pergi ke mangkuk dan makan; tidak mengejar lagi selama kunjungan itu.
26. Pot teras: kunci laci masuk inventaris. Laci tanpa kunci: pesan; dengan kunci: dialog kuitansi, `[BUKTI] B6`, K4 berlabel Bukti.

**Obat, penutup, regresi**

27. Obat 21.00 seperti malam lain; jika tiga tujuan selesai sebelum 21.00, notifikasi obat dan kursi tunggu "Duduk menunggu sampai 21.00".
28. Setelah obat (atau 22.00): kartu "Malam 6: Obor" dengan "Malam Senin Wage" dan "(Bersambung...)", lalu menu. "Lanjutkan": rumah keluarga dengan "Malam 6 belum dibuat (Fase 6).", HUD "1 malam lagi", Kondisi Ibu 12 lebih rendah.
29. F5 di tengah Malam 5 setelah gali kendi, keluar, "Lanjutkan": M5 tetap ditemukan, pacul ada di inventaris, Raka mulai di dalam rumah tanpa kartu pembuka (karena `GaliKendi` sudah selesai).
30. Regresi Malam 4 (K38-A): F5 setelah lolos kejaran tetapi sebelum adegan warga selesai, "Lanjutkan": adegan warga (K3) berjalan. Naik plafon saat dikejar: "Tidak sempat naik sekarang!". Prolog dan Malam 1–4 tetap berjalan; pintu depan tiap malam memakai sutradara malamnya.
31. Tidak ada error merah di Console di kelima scene. Esc membuka menu jeda di makam dan rumah Pakde; anjing berhenti saat jeda. Gaya PSX sama di semua scene.
32. Teks (R7): baca semua teks pengembang (Laras, Pak Lasno, Bu Sumi Malam 5, Halaman 6/7, Catatan Bapak "Tanah makam", isi M5/M6, B3–B7, notifikasi) dan catat suntingannya. Minta anggota yang fasih memeriksa bahasa Jawa.
33. Catat: menit nyata dari awal Malam 5 sampai kartu Malam 6, keterbacaan panel tanah, keadilan anjing, letak pohon asem dan gerbang desa, aset pengganti paling mengganggu.

**Jika butir 23 gagal (anjing diam, error "tidak berada di NavMesh"):** perbesar `LantaiNavMesh.ukuran` halaman di `PembuatRumahPakde` atau geser titik patroli dari pagar. **Jika butir 11 Esc membuka menu jeda:** `PanelTanah` belum didaftarkan di cek `MenuJeda`. **Jika butir 8/13 Raka muncul di titik salah:** periksa `PetaScene.CatatAsal` dipanggil sebelum `MuatScene(Desa)` di `AlurMakam`/`AlurRumahBuSumi`/`AlurRumahPakde`. **Jika butir 5 tidak berprompt:** collider `PakaiAlat` tertutup collider prefab pohon; naikkan atau geser collider logika ke depan batang. **Jika butir 18/19/20 scene tidak dimuat:** jalankan ulang "Bangun Ulang Semua" dan periksa `EditorBuildSettings.asset`.

Hasil cek: belum dicek (menunggu tim). Perbaikan sesudah Task 11 (objek permanen, musik kartu, tekstur, monolog, jendela Bu Sumi, rumah Pakde beratap, lampu, perabot) sudah dicek tim: "aman".

## Daftar Cek Play Mode Fase 6 (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua" (Task 10). Tombol uji: **F5** simpan checkpoint, **F6** jam +30 menit, **F9** tertangkap. **Spasi** melewati kartu dan adegan. Bunyi tanpa file tampil sebagai "(Suara: ...)". Cara cepat: "Lanjutkan" dari save setelah kartu Malam 6 (dibuat di akhir Malam 5). Untuk menguji cabang sidang (berhasil, gagal, diam, menuduh), pakai "Lanjutkan" dari checkpoint 21.00 (dibuat otomatis sebelum sidang). Catat nomor butir yang gagal.

**Masuk Malam 6 dan kerasukan (K39-A)**

1. Akhir Malam 5 (obat/22.00): layar hitam, rumah dimuat ulang, kartu "Malam 6: Obor" sekitar 8 detik dengan "Malam Senin Wage", ringkasan "Warga berkumpul di balai dusun. Nama Bu Sumi disebut-sebut. Raka tidak diajak bicara." dan tujuan. Tidak ada kartu "(Bersambung...)" Malam 6 atau notifikasi "Malam 6 belum dibuat". HUD "Selasa Kliwon: 1 malam lagi"; Kondisi Ibu 12 lebih rendah daripada akhir Malam 5.
2. Sesudah kartu: kamera ke ranjang Ibu, Ibu bergetar sekitar 3 detik, lampu kamar berkedip, geram (atau teksnya), dialog 4 baris "Ibu (suara berat)" dengan terjemahan miring. Spasi melewati guncangan. Sesudahnya lampu menyala normal dan kontrol kembali.
3. HUD: petunjuk bukti/rumah Pakde; baris "Tujuan:" = "Siapkan bukti di Jurnal [Tab] sebelum warga berkumpul pukul 21.00"; baris "Warga berkumpul pukul 21.00: N menit lagi" berkurang sekitar 1 per menit nyata (dari sekitar 13).

**Persiapan sampai 21.00 (K41-A, K46-A)**

4. Jam naik 1 menit gim sekitar setiap 4 detik nyata (setengah laju Malam 5).
5. Kain kafan (jika M6 belum diambil di Malam 5): dengan galah, M6 masuk Papan Bukti. Teh dan sisa makanan di dapur bisa diambil.
6. Pintu depan → desa: Raka di depan rumah, HUD "Jalan desa sepi...". Gerbang makam: "Tidak ada lagi yang perlu kulakukan di makam." Pintu Bu Sumi: "...Bu Sumi menangis. Ia tidak membukakan pintu." Pagar Pakde: pesan Pakde di balai dusun, lalu `Scene_RumahPakde`.
7. Rumah Pakde Malam 6: anjing berpatroli jika B6 belum; pot, laci, mangkuk bekerja seperti Malam 5 (butir 23–26 Fase 5). Jika B6 sudah: anjing tidak ada.
8. Pukul 20.00: dentang/pengingat obat, baris "Tujuan:" berubah ke obat. Beri obat: Kondisi Ibu +2. Kursi kamar Ibu sebelum 20.00: "Duduk menunggu" melompat ke 20.00; setelah obat: melompat ke 21.00. Lewat 21.00 tanpa obat: **tidak ada** teguran Laras.

**Pukul 21.00 (K43-A)**

9. Di rumah: kamera ke pintu depan, Laras berlari masuk (langkah berlari), dialog 3 baris ("Warga bawa obor ke rumah Bu Sumi!"); jika obat belum, Laras menyebut obat. Layar hitam, `Scene_Desa`.
10. Uji terpisah, di desa saat 21.00: layar hitam, Raka dipindah ke depan rumah Bu Sumi, sidang mulai (tanpa adegan Laras).
11. Uji terpisah, di rumah Pakde (atau F6 sampai 21.00 di sana): kartu "Laras berlari menyusul...", lalu desa dan sidang. Sama dari makam jika dimasuki sebelum 21.00 (tidak bisa di Malam 6) dan dari rumah Bu Sumi (tidak bisa di Malam 6): cukup rumah Pakde.
12. Keluar ke menu saat sidang, "Lanjutkan": rumah keluarga sebentar lalu langsung desa dan sidang dari awal (tanpa kerasukan, tanpa adegan Laras), jam 21.00, inventaris dan bukti sama.

**Sidang (K40-A, K42-A)**

13. Kerumunan: Pak Joko + 5 warga datang dari utara dalam sekitar 5 detik, empat obor menyala dan berkedip (cahaya jingga di tanah dan dinding), teriakan; tidak ada yang melayang atau menembus rumah. Bu Sumi berdiri ketakutan di depan pintunya. Kutipan "Bakar! Bakar saja rumahnya!" persis.
14. Tuduhan 1 "Rambut di sumur itu rambut Mbok Sumi!": panel menampilkan Bukti yang dimiliki dengan label dan judul, Katanya dengan label KATANYA/TERBANTAHKAN, lalu "Diam saja" dan "Ikut menuduh". Mouse dan panah + Enter bekerja. Jam berhenti. Esc tidak menutup panel dan tidak membuka menu jeda.
15. Pilih B4 atau B5: Raka "Rambut itu dari sisir Bu Sumi yang dicuri. Adik saya lihat sendiri siapa yang ada di sumur malam itu." persis. Pilih Katanya: warga mencemooh.
16. Tuduhan 2 "Dia dendam sama keluargamu sejak suaminya mati!" dan 3 "Siapa lagi yang ngerti ilmu begituan di desa ini?" muncul berurutan; benar/salah sesuai tabel GS (B1/B6/B7; B2/B3).
17. Berhasil (minimal 2 benar): obor padam, Pak Joko "Turunkan obornya! Kalau begini, kita lapor resmi. Main hakim sendiri itu juga melanggar hukum, kita semua bisa dipidana." persis, Bu Sumi bergabung, kartu laporan Bhabinkamtibmas.
18. Uji terpisah, gagal (1 atau 0 benar): dua warga ke rumah, api muncul di dinding depan (partikel + cahaya berkedip, bunyi api), Bu Sumi "Aku ora salah... Aku ora salah..." persis dengan terjemahan, layar hitam, rumah berganti puing, kartu luka bakar dan kerabat.
19. Uji terpisah, "Diam saja" di tuduhan mana pun: sidang langsung gagal (dialog diam, lalu seperti butir 18). "Ikut menuduh": dialog menuduh, lalu seperti butir 18.
20. Sesudah hasil: kartu "Malam 7: Malam Selasa Kliwon" + "(Bersambung...)", lalu menu. "Lanjutkan": rumah keluarga dengan "Malam 7 belum dibuat (Fase 7).", HUD "Malam ini Selasa Kliwon", Kondisi Ibu 12 lebih rendah (jalur gagal: minimal 1).
21. Jalur gagal, sesudah "Lanjutkan" di Malam 7 (F5 di rumah lalu pintu depan tidak tersedia: cukup cek lewat Scene_Desa di Malam 7 bila bisa; jika tidak, cek di Fase 7): rumah Bu Sumi di desa berupa puing.
22. Panel sidang dengan banyak item (semua B1–B7 + K1–K4): semua tombol terbaca, tidak keluar layar.

**Regresi, gaya, teks**

23. Malam 5 tetap berjalan: gerbang desa Malam 5, rumah Pakde Malam 5, Bu Sumi Malam 5. Prolog: jendela Bu Sumi tetap terbuka dengan siluet; Malam 1–7: jendela berkaca gelap, tidak bolong (K47-A).
24. Tidak ada error merah di Console di kelima scene. Esc membuka menu jeda di rumah dan desa sebelum 21.00; selama sidang Esc tidak berbuat apa-apa. Gaya PSX sama.
25. `bash tools/run-editmode-tests.sh` setelah cek: `git status` tidak menampilkan `ProjectSettings/ProjectSettings.asset` (K48-A).
26. Teks (R6): baca semua teks pengembang (kerasukan, Laras, sidang selain kutipan, kartu hasil, Catatan Raka "Main hakim sendiri") dan catat suntingannya. Minta anggota yang fasih memeriksa bahasa Jawa Ibu dan Bu Sumi. Periksa isi hukum di Catatan Raka (dicek ulang Fase 8).
27. Catat: menit nyata dari awal Malam 6 sampai 21.00 (cukup atau tidak), keterbacaan panel sidang, apakah sidang terasa terlalu mudah (R9), rasa kerumunan dan api, aset pengganti paling mengganggu.

**Jika butir 13 gagal (warga melompat ke titik nol dunia atau beku):** jalan keluar Timeline Fase 1 (Update Method Unscaled Game Time, wrap None, `removeStartOffset`). **Jika butir 14 tombol tidak bisa diklik:** kursor terkunci; `PanelSidang` harus memanggil `GameManager.Jeda(true)` (kursor dibuka `GameManager` saat jeda) dan panel UI Toolkit (`UiTk`) punya `EventSystem`. **Jika butir 9/11 tidak terjadi pukul 21.00:** jam berhenti di 21.00 (`JamGim.Batas(6)`); periksa `SidangWarga.SaatnyaSidang` dipanggil di `Update` saat tidak `Dijeda`. **Jika butir 12 menampilkan kerasukan lagi:** `AlurMalam6.Start` harus memeriksa `SaatnyaSidang` sebelum `SceneAsal`. **Jika butir 18 puing tidak muncul:** `PuingRumahSumi.utuh` tidak berisi `RumahKecil`; periksa `PembuatDesa.Malam6`.

Hasil cek: belum dicek (tim melewati cek sebelum Task 11, 22 Nov). **Jika timeline akhir sidang (Berhasil/Gagal) mengembalikan tokoh ke posisi awal atau kerumunan melompat saat datang:** lihat catatan Fase 7. **Jika api tampil kotak:** `MaterialPartikel` (keyword blend). **Jika teriakan "Bakar!" tampil sebagai teks:** `TeriakBakar` belum ada.


## Daftar Cek Play Mode Props Dekor (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua". Tombol uji F5/F6/F9 seperti biasa. Catat nomor butir yang gagal.

1. Prolog: gapura baru tampil utuh, tidak melayang/tenggelam, mobil dan kamera adegan gapura tidak tertutup. Tidak bisa keluar lewat gapura.
2. Rumah keluarga: foto keluarga menampilkan gambar foto, E tetap membuka dialog, Q tetap memberi `[FOTO]` bila dipakai. Stop kontak baru: E tetap mengisi baterai. Jam dinding antik tampil di dinding (tidak menembus).
3. Gembok lemari Bapak: model gembok di tempat yang sama, panel kode tetap terbuka, gembok hilang setelah kode benar.
4. Malam 2: boneka voodoo di lubang lantai dan (jika disimpan) di kotak kayu kamar Raka; linggis baru bisa diambil. Lemari persembunyian (model lemari baru): masuk/keluar dengan E, Sosok berpatroli tanpa macet di sekitar lemari, karpet, TV, dan meja.
5. Malam 3: tang baru bisa diambil; ritual dapur tetap bisa dibidik (anglo, garam, kelor, korek, bambu) dan tidak tertutup lemari dapur/meja makan. Sosok muncul dari dapur tanpa error NavMesh dan tidak macet di meja makan atau dispenser.
6. Malam 4: sumur baru di pekarangan: tahan E kerekan bekerja; Sosok kejaran tidak macet di sumur; "Tangga kayu" di gudang bisa diambil. Pos ronda (pengganti, model asli dibatalkan): kursi plastik tidak menghalangi Pak Joko dan warga.
7. Kamar mandi: pintu bisa dilewati, ruangan berubin, ada kloset, wastafel, aksesori, bak mandi, bohlam. Tidak ada interaksi baru. Tidak tersangkut di dalam.
8. Dapur: meja cor L (kaki cor, rongga terbuka, atas ubin putih) di sudut barat daya dengan dekor dapur dan teko di atasnya, kompor di atas rongga berisi tabung gas hijau; kulkas di sudut barat laut menghadap ke dapur (bukan ke dinding); dispenser dan meja makan tampil; jalan ke pintu belakang, gudang, anglo, dan lubang plafon lapang; Sosok Malam 3 muncul tanpa macet; kalender tetap terbaca.
8a. Pintu kamar mandi memakai daun pintu kamar mandi baru, menempel dinding, bisa dilewati. Foto keluarga berbingkai model baru, gambar menghadap ruang tengah. Pengisi HP tertancap di stop kontak (tidak melayang). Tangga kayu di gudang (model ringan baru) tegak dan bisa diambil.
9. Ruang tengah: TV, remote, karpet, sakelar, kursi plastik tampil; Pakde (Malam 3) dan Laras tidak berdiri menembus perabot baru.
10. Desa: pagar kayu tidak menghalangi jalan, pintu rumah, gerbang makam, atau pagar Pakde. Kerumunan sidang Malam 6 tidak menembus pagar.
11. Rumah Bu Sumi: lilin dan teko tampil; teplok, sumur, dan pintu tetap bisa dipakai.
12. Rumah Pakde: anjing berpatroli tanpa macet di karpet/kursi; pot, laci, mangkuk tetap bekerja.
13. Makam: lilin di depan nisan; sampel tanah dan nisan Pak Hadi tetap bisa dipakai.
14. Props memakai material asli unduhan (warna per bagian + normal/metallic/AO jika ada, tekstur sampai 1024 px bilinear); efek layar PSX tetap. Tidak ada props abu-abu polos atau satu tekstur untuk semua bagian (kompor, kulkas, pengisi HP, lampu plafon, bohlam, kursi plastik, dekor dapur, bingkai foto). Catat props yang tampak terlalu tajam, mengkilap, atau berwarna mencolok.
15. Tidak ada error merah di Console di semua scene. Catat FPS kasar di rumah keluarga (props terberat: wastafel, aksesori mandi, dekor dapur, kompor).
16. Build Windows (Fase 8): cek ulang FPS di laptop Windows di dapur dan kamar mandi.
17. Luar rumah keluarga (Scene_Desa, Prolog dan Malam 3–6): dua jendela kayu di fasad (kiri-kanan pintu), lantai emper keramik putih, meja + kursi kayu di pojok barat emper (di balik pagar kisi), lampu teras menyala hangat. Pintu "Masuk rumah" tetap bisa di-E, jalan dari titik muncul ke pintu tidak terhalang, meja tidak melayang/tenggelam.
18. Lantai ruang tengah dan kamar di rumah keluarga: keramik putih kotak-kotak sekitar 35 cm, tidak terlalu terang di malam hari. Dapur tetap linoleum, kamar mandi tetap ubin, gudang tetap kayu. Bunyi langkah di keramik masih bunyi kayu (belum ada jenis `Keramik` di `JenisPermukaan`).
19. Pintu kamar (Raka, Ibu, Laras, kamar mandi, dapur): semua mulai terbuka 90° ke dalam ruangan; E pada daun pintu "Tutup pintu"/"Buka pintu", daun berputar halus di engsel tepi celah, ukuran pas celah (tinggi 2,05 m). Pintu tertutup menghalangi pemain dan bisa dibidik. Sosok (Malam 2/3/4) dan anjing Pakde dalam 1,5 m membuka pintu yang tertutup; Sosok tidak macet di ambang. Derit senyap sampai `Audio/SFX/PintuBerderit` ada. Pintu gudang tetap logika lama. Malam 5: pintu Laras terkunci tetap balok tertutup (daun PintuKamar terbuka di sampingnya).
20. Semua pintu kamar (Raka, Ibu, Laras, dapur) berbentuk sama dengan pintu Raka hasil edit manual tim, pintu dapur tegak (tidak terbalik). Di atas setiap celah pintu kamar ada ambang dinding bertekstur plester yang menyatu dengan dinding (tidak ada celah di atas pintu). Celah sisi gagang Raka/Ibu/Laras/kamar mandi lebih lebar 13 cm; daun tidak menembus dinding.
21. Satu sakelar tunggal di dinding samping setiap pintu kamar (sisi gagang, di dalam ruangan, tinggi 1,3 m): Raka, Ibu, Laras, kamar mandi, gudang, dapur; tidak menghalangi pintu.
22. Edit manual tim tetap: sofa dan karpet di ruang tengah menghadap TV di dinding timur (laci + TV z 4,08), ranjang/nakas/laci Laras, bak mandi, kompor menghadap ruangan, stop kontak (skala tim). Ukuran teko 19 cm dan gembok 8 cm.
20. Skala nyata (seragam, tidak gepeng): kursi plastik pos ronda tegak menghadap pos; pagar kayu bersambung membentuk garis (desa dan pekarangan); teras dua kursi kayu tunggal di sisi kanan (dilihat dari jalan) menghadap jalan; empat jendela kayu dekat pintu depan; kloset 0,49 x 0,76 x 0,62 m; jam dinding bulat 33 cm; lemari pakaian menghadap ruang tengah rapat ke dinding; lemari kayu kamar Raka/Bu Sumi menghadap ke ruangan tanpa laci menonjol; satu karpet di depan sofa; dispenser tegak.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Dekor Bebas (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua". Catat nomor butir yang gagal.

1. Desa, rumah keluarga, rumah Bu Sumi, rumah Pakde, makam, Watuireng, dan menu utama: dekor tampil sama seperti sebelumnya (perabot, pagar, hutan, lampu jalan, bambu, makam acak). Di Hierarchy setiap scene ada satu objek `Dekor_<Scene>` (teks biru, prefab).
2. Geser satu benda di dalam `Dekor_RumahKeluarga` di scene, pilih `Dekor_RumahKeluarga` > Overrides > Apply All, simpan, lalu The Sending > Bangun Ulang Semua: benda tetap di posisi baru. Geser lagi tanpa Apply lalu bangun ulang: benda kembali.
3. Sosok Malam 2/3/4 (ruang tengah, dapur, pekarangan) dan anjing Pakde tidak macet di perabot; kejaran Wiryo di kebun Watuireng tidak macet di bambu/kelor.
4. Build uji Windows (The Sending > Build Windows): dekor ikut tampil di build.
5. Di Prefab Mode `Dekor_RumahKeluarga`, ubah Scale balok bertekstur (misalnya `BakMandi` atau balok meja cor) lalu lepas tetikus: tekstur ubin tidak melar (tetap per meter), Ctrl+Z mengembalikan. File mesh baru muncul di `Art/Models/Kubus` dan ikut di-commit. Dapur Malam 1–3 tidak lagi memperlihatkan anyaman gedek di bawah plafon (PlafonAnyaman dihapus); naik plafon dan M4 di Malam 4 tetap bekerja.

## Daftar Cek Play Mode Fase 7 (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua" (Task 9). Tombol uji: **F5** simpan checkpoint, **F6** jam +30 menit, **F9** tertangkap. **Spasi** melewati kartu dan adegan. Cara cepat: "Lanjutkan" dari checkpoint 21.00 Malam 6, lalu selesaikan sidang (berhasil atau gagal). Catat nomor butir yang gagal.

1. Akhir sidang Malam 6 (berhasil): kartu "Malam 7: Malam Selasa Kliwon", tidak ada "(Bersambung...)". HUD "Malam ini Selasa Kliwon" + "Tengah malam: N menit lagi" (sekitar 25 dari 18.00).
2. Lingkaran garam: kamera ke ranjang, Bu Sumi dan Laras, cincin garam dan kelor di lantai, kutipan Bu Sumi persis.
3. Pintu depan "Berangkat ke Watuireng" → `Scene_Watuireng`: jalan sawah berkabut, Sosok terlihat membuntuti dari jauh dan hilang dekat rumah Wiryo.
4. Mendekati kandang: kokok, jam +5 menit, HUD; tidak berulang lebih cepat dari sekitar 20 detik.
5. Sanggar: Wiryo bersemadi diam. Buku catatan: B8 dan Halaman 8 (Jurnal). Lilin salah: jam +15 menit, lilin menyala lagi. Urutan benar Kliwon, Legi, Pahing, Pon, Wage: lilin padam satu per satu.
6. Kendi induk: M7 di Papan Bukti. Lontar: dua pilihan sesuai GS.
7. Pilih Lapor: cutscene Wiryo memergoki (kutipan persis), Wiryo mengejar, tidak macet di pintu/kebun. Tertangkap: kartu, Watuireng dimuat ulang di titik kejaran, Kondisi −5.
8. Lolos di gerbang kebun: kartu pulang, rumah keluarga, ritual terakhir (api, jeritan, Sosok lenyap), lalu epilog Sejati: 4 bidikan, kutipan Bripka Anton dan narasi Raka persis, pesan penutup, menu utama tanpa "Lanjutkan".
9. Uji terpisah, pilih Balas: kejaran, lolos → epilog Balas Dendam (cermin, Sosok di belakang Raka, suara Wiryo).
10. Uji terpisah: biarkan waktu habis di Watuireng → epilog Terlambat ("Santet belum selesai.").
11. Obat: pukul 21.00 jalur utama HUD "Laras memberi Ibu obat", Kondisi +2 sekali.
12. Jalur Fitnah (sidang gagal): kartu Malam 7 Fitnah, Sosok berpatroli, bisa bersembunyi; pintu depan menolak. F6 sampai 00.00 → epilog Fitnah (pemakaman gerimis, kutipan Pakde, Wiryo di belakang, puing).
13. Terlambat di malam lain (F9 berulang sampai Kondisi 0): langsung epilog Terlambat, tidak kembali ke menu tanpa epilog.
14. Setelah ending apa pun, gerak dan mouse pemain berhenti; kursor terlihat di epilog; Esc tidak membuka menu jeda di epilog.
15. Tidak ada error merah di Console di `Scene_Watuireng`, `Scene_Epilog`, dan rumah Malam 7. Gaya PSX sama; epilog pagi lebih terang tetapi tetap berkabut dan berpiksel.
16. Teks (R5): baca semua teks DRAF Fase 7 dan catat suntingan; minta yang fasih memeriksa bahasa Jawa.
17. Catat: menit nyata Malam 7 jalur utama dari awal sampai ritual (cukup atau tidak), rasa kejaran Wiryo, keterbacaan lilin.
18. Keluar ke menu di tengah epilog (Esc tidak ada: tutup Play Mode), Play lagi, "Lanjutkan": epilog ending yang sama diputar lagi dari awal (K52, checkpoint ditulis saat epilog dimuat).

**Jika butir 7 gagal (Wiryo diam, error NavMesh):** perbesar `LantaiNavMesh.ukuran` di `PembuatWatuireng`, geser titik muncul dari dinding. **Jika butir 8/9 tidak ke epilog:** periksa flag `keEpilog` di `GameManager` dan `PetaScene.Untuk`. **Jika timeline beku:** Update Method Unscaled Game Time, wrap None, `removeStartOffset`.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Finishing 1 (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua" (di Windows, Bangun Ulang Semua mengacak fileID prefab Asli, scene, dan timeline tanpa perubahan isi; jangan commit hasilnya kecuali ada perubahan konten). Tombol uji: **F5** checkpoint, **F6** jam +30 menit, **F9** tertangkap. **Spasi** melewati kartu dan adegan. Posisi objek baru (kotak saklar, tiga laci, Laras di kamar, zona monolog, kamera) adalah tebakan builder: cek bisa dibidik dan tidak tertutup dekor. Catat nomor butir yang gagal.

**Prolog**

1. "Mulai Baru": layar hitam, kartu "Telepon dari Laras" (judul saja), Spasi lanjut. Percakapan tampil di panel dialog di atas layar hitam (efek ketik, E lanjut); layar tidak sempat terang di antara kartu dan dialog. Sesudahnya adegan sopir.
2. Monolog HUD Prolog muncul sekali per zona dan berurutan: setelah kartu Prolog, tengah jalan, kebun bambu, jembatan, saat kabut menebal. Tidak berulang saat zona dilewati lagi dan tidak muncul di Malam 1 ke atas.
3. Selesai adegan jendela Bu Sumi: dua monolog ("Rumah itu... rumah Bu Sumi. Tadi dia menatapku?" dan "Kenapa langsung ditutup tirainya?").
4. Rumah: sambutan Laras, Bidan Wulan, kamar Ibu seperti sebelumnya; bar Keadaan Ibu tampil setelah sambutan Laras.

**Malam 1**

5. Tujuan HUD berurutan: taruh tas, mandi, makan bersama, buka lemari, tidur, dan seterusnya. Tas, bak mandi, kompor, ranjang Raka bisa dibidik dan hanya aktif di Malam 1 (tidak menghalangi kotak sepatu Malam 3 atau kotak kayu boneka).
6. Mandi: kartu teks, pintu kamar mandi bisa dilewati. Makan: E pada Laras, layar hitam, Raka dan Laras di sofa dengan dua mangkuk, dialog makan. Kutipan Raka "Gosip lagi. Aku nggak percaya hal begitu." adalah teks spec (bukan dari GS).
7. Obat 21.00: dentang, HUD, kutipan Ibu. Tidur sebelum obat: "Nanti dulu. Obat Ibu jam sembilan." Setelah obat: HUD "Ibu sudah minum obat...". Ranjang Raka berprompt "Istirahat", lalu kartu "Raka tertidur..." dan jam 23.00. Sebelum tidur jam berhenti di 23.00 (F6 tidak melewatinya); obat 21.00–22.00 berjalan seperti biasa dan teguran Laras 22.00 muncul tepat sekali; setelah tidur jam lanjut.
8. Terbangun: batuk dan teriakan Laras ("Mas! Mas Raka! Ibu, Mas!"), kontrol kembali di samping ranjang Raka. Masuk ambang pintu kamar Ibu memicu cutscene sekitar 2 detik: Ibu berguncang, Laras menunduk, darah dan paku muncul. Lalu lampu padam, SESUDAH itu langkah berat di atap. Dialog Ibu tidak bertabrakan dengan padam; jika pemain tidak bicara pada Ibu, padam sekitar 3 detik kemudian.
9. Saklar listrik: kotak saklar bisa dibidik, E menyalakan lampu (tujuan NyalakanListrik). Foto paku (Q): `[FOTO]` di Papan Bukti, tidak ganda. Foto sebelum saklar masih mungkin (catatan builder); catat apakah mengganggu.
10. Penutup: dialog `PenutupMalam1` dan baris tambahan ("Mas, Bapak dulu juga begini. Tujuh malam, terus..." dan "Ras, sudah. Besok kita bawa Ibu ke rumah sakit, mau nggak mau.") persis; kursi tunggu di kamar Ibu; kartu Malam 2.
11. Save tengah Malam 1: F5 sebelum mandi, setelah obat, setelah cutscene; keluar; "Lanjutkan": tidak macet, tujuan benar, cutscene tidak terulang. Memasak ulang setelah Lanjutkan boleh terjadi (tidak macet). Save lama dari sebelum Finishing 1 tidak punya tujuan mustahil. Tambah save lama (dibuat sebelum Finishing 1) di tengah Malam 2 dan Malam 3: "Lanjutkan" tidak macet dan tidak mengulang aktivitas yang mustahil.

**Malam 2**

12. Aksara selesai dan dialog weton: Mbah Wiryo mengetuk segera, tanpa menunggu obat. Dialog diperluas, kutipan "Barang begini jangan disimpan di rumah, Le. Biar Mbah yang larung ke kali, supaya ibumu tenang." persis, dua pilihan; "Ingat ya, Nduk." dan Laras bergetar tetap.
13. Sesudah pilihan Wiryo: tujuan TenangkanLaras (Laras di kamar), lalu sekuens bersembunyi. Sosok setinggi 1,8 m (tidak menembus plafon, tidak tampak kecil), patroli tanpa macet; lemari, kolong, dan tertangkap seperti Fase 2. Sosok berdiri di lantai (kaki tidak tenggelam), termasuk di dapur.
14. Tiga laci (kunci gudang ada di salah satunya): bisa dibidik, tidak tertutup dekor, tinggi E nyaman. Suara kunci bisa terulang setelah Lanjutkan (minor).
15. Pintu gudang kini berdaun (PintuKamar): terkunci tanpa kunci, buka-tutup dengan E, suara buka dan tutup berbeda. Celah gudang 7-8 cm saat terbuka, tidak ada ambang bolong di atasnya. Adegan celah gudang tetap jalan.

**Malam 3**

16. Kartu Malam 3 dan Pakde: kutipan "Kamu itu masih anak kecil, Le. Nggak ngerti keadaan. Tanah itu dijual, ibumu bisa berobat, kalian bisa hidup enak." persis; jembatan cerita dan hari Jawa sesuai spec.
17. Tang di rak gudang. Notifikasi "Papan Bukti diperbarui" dan "Kalender di dapur" bisa muncul sebelum baris dialog terakhir (efek terpasang di baris masuk); catat bila mengganggu.
18. Salah cabut paku lalu tertangkap (atau F9 saat Sosok ada): kartu tertangkap, Raka mulai lagi di gudang (bukan ruang tengah), tang hilang dari inventaris tanpa notifikasi "Barang baru" dan ada lagi di rak, semua paku tertancap lagi. Ambil tang lagi, lanjut. Keluar tanpa F5 lalu "Lanjutkan" (checkpoint otomatis `GameManager.Tertangkap`): mulai di gudang. Setelah paku ketujuh selesai, tidak ada pengulangan di gudang. Ulangi 2-3 kali di Malam 3: tiap kali muncul di gudang dengan semua paku tertancap lagi, tang di rak, Kondisi Ibu -5 per tangkapan; Kondisi 0 memicu epilog Terlambat.
19. Sosok Malam 3 dan 4 (dapur, pekarangan, kejaran sumur) berukuran 1,8 m, tidak macet di kusen dan perabot; anjing Pakde, Malam 7, dan epilog tidak rusak oleh skala Sosok.

**Pintu, suara, lintas malam**

20. Lima `PintuKamar` (Raka, Ibu, kamar mandi, Laras, gudang): gagang di sisi berlawanan engsel, buka ke dalam ruangan, ukuran pas celah. Dapur hanya ambang terbuka (tidak ada daun).
21. Suara pintu buka dan tutup berbeda dan 3D di posisi pintu. DoorOpening agak pelan (sekitar -24,8 LUFS karena batas puncak): nilai kenyaringannya, naikkan di mixer bila perlu.
22. Sosok dan anjing membuka pintu tertutup dalam 1,5 m tanpa macet; pintu yang terkunci (syarat buka) menampilkan pesan, bukan terbuka.

**UI dan regresi**

23. Lapisan UI: dialog selalu di atas kartu (telepon Prolog); kartu yang muncul saat dialog terbuka tidak tertutup aneh; kilatan kamera yang kini di bawah dialog tidak mengganggu.
24. HUD "Tujuan:" menunjuk tujuan yang benar di Malam 1-3, dengan petunjuk obat saat tujuan berikutnya Tidur.
25. Regresi: Malam 4-7 dan epilog masih berjalan (Sosok 1,8 m, pintu, kartu); Spasi melewati cutscene dan kartu baru; Esc tidak membuka menu jeda saat dialog atau kartu.
26. Tidak ada error merah di Console di semua scene. Gaya PSX sama.
27. Teks: baca semua teks baru (telepon, monolog, makan, terbangun, Wiryo, Laras, jembatan Malam 3) dan catat suntingan; minta anggota yang fasih memeriksa bahasa Jawa.
28. Catat: menit nyata Malam 1 dari awal sampai kartu Malam 2, apakah aktivitas membosankan, posisi objek yang perlu digeser, aset pengganti paling mengganggu.
29. Tekan Spasi cepat dan berulang saat kartu transisi dan scene baru (telepon, aktivitas, makan, Wiryo, adegan pintu): sesudahnya `timeScale` kembali 1 (jam berjalan, pemain bisa bergerak) dan kursor terkunci.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Feedback Finishing 1 + Tangan (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua" (hasil build 5 Des sudah di-commit). Catat nomor butir yang gagal.

1. Telepon Prolog: "Mulai Baru" = layar hitam 1 detik, dering (atau teks "(Suara: ...)"), dialog Laras/Raka putih di tengah tanpa latar, diketik (E menampilkan penuh, E lanjut), hitam 2 detik, adegan mobil. Spasi melewati jeda. Dialog lain (ojek dan seterusnya) tetap bergaya panel. Nilai tampilan tengah/margin.
2. HUD tengah atas: "Malam Rabu Wage (Malam ke-1)" di bawah jam, tidak terpotong; tidak tampil di Prolog. Cek lebar label di semua malam (nama hari terpanjang).
3. Makan Malam 1: Raka dan Laras duduk di sofa (pinggul tidak tenggelam atau melayang, menghadap benar); setelah kartu kembali seperti semula. Jika pose salah, geser `Laras_Duduk` / `PoseDuduk` di builder.
4. Laci Malam 2: delapan perabot menampilkan "Periksa laci" dari atas atau depan (jarak < 2,2 m); kosong = monolog "kosong", tidak bisa diulang; laci lemari Bapak memberi kunci dan tidak muncul lagi; kunci membuka gudang. Malam 1 dan 3 tanpa prompt laci. Collider laci boleh sedikit menahan gerak/NavMesh Sosok; cek tidak macet. Stop kontak (2,88; 3,5) berada di dalam collider prefab bufet: cek masih bisa dibidik (geser bila tidak).
5. Gudang Malam 2: saat sosok lewat celah terdengar jumpscare (`suaraJumpscare`). Nama sinyal `SinyalStinger` kini memutar jumpscare; cek tidak berbunyi dua kali. Spasi melewati adegan: jumpscare tetap/tidak terputar? Catat. Kenyaringan jumpscare (puncak -3,7 dBFS).
6. Laras Malam 2: setelah ditenangkan ia tetap ada di kamarnya (berdiri, tanpa prompt); F9 saat bersembunyi lalu muat ulang: Laras tetap ada. Laras tidak menutup pintu atau titik muncul; Laras tidak melubangi NavMesh sehingga Sosok macet di kamar Laras (kotak 0,5 x 1,7 x 0,5).
7. Paku Malam 3: bidik tiap paku dari 1-2 m (depan barat saka) dan dari sudut miring: prompt cocok dengan hari ukiran, tidak ada paku tanpa interaksi. Visual paku tipis (1,5 cm): nilai keterbacaan.
8. Hotbar dan roda mouse: dengan beberapa barang (linggis, tang, pacul, galah, tali, pengait, teh, sisa makanan, kunci), roda mouse mengganti pilihan; kotak tangan kosong ada di awal; kotak terpilih berbingkai merah; hotbar hilang saat dialog, kartu, jurnal, inventaris, menu jeda, sembunyi, ending. Barang baru otomatis terpilih (termasuk teh Malam 5).
9. Tangan: tangan kanan terlihat di kanan bawah (kosong atau barang); jalan mengayun pelan, lari lebih lebar, diam tenang. F menyalakan HP di tangan kiri dan menghilang saat senter mati; Sosok tetap bereaksi pada senter.
10. Barang di tangan: ukuran dan arah wajar (tang, linggis, pacul, galah tegak, tali, kunci). Angka di `PembuatTangan.Pasang` dan `VisualBarang` disetel dari penalaran saja; catat yang perlu digeser. Tidak ada bayangan tangan di lantai dari senter; E dan Q tetap bekerja saat memegang barang.
11. Tangan hilang saat cutscene, adegan, bersembunyi (lemari, kolong, karung), dan setelah ending; kembali sesudahnya. Tertangkap setelah salah cabut paku sambil memegang tang: setelah muat ulang tang tidak ada di tangan. Tangan menembus dinding saat berdiri menempel dinding (diketahui).
12. Regresi: Prolog sampai Malam 7 dan epilog tetap berjalan; Spasi melewati cutscene dan kartu; tidak ada error merah di Console; gaya PSX sama.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode UI Design (dikerjakan tim)

Prasyarat: editor dibuka setelah "Bangun Ulang Semua". Catat nomor butir yang gagal.

1. Menu utama sama dengan preview 04: judul bergaris merah darah, tagline, sapuan merah di tombol terpilih (mouse dan panah/WASD + Enter), suara klik radio. Tanpa file `MenuSuasanaMalam`: senyap tanpa peringatan.
2. Peringatan konten sekali per sesi; konfirmasi Mulai Baru; Lanjutkan hanya ada bila ada save.
3. Daftar Ending: tanpa ending = empat "?" / "???" dan "0 dari 4". Setelah menyelesaikan satu ending (F9 berulang sampai Terlambat): kartu itu bergambar dan berjudul; tetap ada setelah "Mulai Baru".
4. Kartu (Telepon dari Laras, Prolog, Malam N, tertangkap, tugas kecil, epilog, pesan penutup): tidak lanjut sendiri, "[ Spasi ] untuk melanjutkan" berkedip, Spasi melanjutkan. Cutscene Timeline tetap berjalan sendiri dan bisa dilewati Spasi.
5. Dialog mengetik huruf demi huruf; E saat mengetik menampilkan penuh, E lagi lanjut; terjemahan miring muncul setelah kalimat selesai; pilihan 1-4 bekerja.
6. HUD: bar Keadaan Ibu belum tampil saat masuk rumah, muncul setelah sambutan Laras, tetap tampil di malam berikutnya dan setelah Lanjutkan; obat (+2) dan tertangkap (-5) menggerakkan bar. Jam + nama malam di tengah atas, tujuan di kertas kanan atas, senter kanan bawah (merah <= 20%), kompas di atas senter, notifikasi kiri bawah.
7. Bersembunyi: prompt dan bar napas biru. Kerekan Malam 4: bar Tarik dan Tempo (hijau/kuning/merah), bungkusan jatuh hanya di zona merah.
8. Inventaris: ikon gambar, kertas keterangan, pilih dengan mouse dan WASD.
9. Jurnal: tiga pembatas (klik dan 1-3), ukuran teks tetap, gulir dengan roda/W/S, cap BUKTI/KATANYA/TERBANTAHKAN benar dan berubah otomatis, Buku Harian berfont Kalam. Esc menutup Jurnal tanpa membuka menu jeda.
10. Menu jeda dan pengaturan kertas; slider dan centang menyimpan nilai (cek setelah Stop/Play).
11. Gembok (roda cokelat gelap polos), tanah (cap "Tidak cocok."), aksara (aksara tinta gelap terbaca), sidang (kartu bukti, KATANYA pudar, gulir dengan semua item) sesuai preview 05; aturan puzzle sama.
12. Tidak ada teks VT323 tersisa; tidak ada error merah di Console di semua scene.
13. Build Windows (Fase 8): semua butir di atas di laptop Windows, terutama ketajaman font dan outline judul.

Hasil cek 2026-11-29: tim mengecek Play Mode UI Design, overall oke. Dua perbaikan dari `docs/acceptanceCriteria_ui-design.md` (teks kartu memudar terpisah dari layar hitam, teks tujuan mengecil dan dibungkus) sudah dicek tim. Butir 13 menunggu Fase 8.

## Daftar Cek Play Mode Editor-Driven (dikerjakan tim)

Prasyarat: pull cabang `editor-driven`, buka editor. Catat nomor butir yang gagal.

1. Menu The Sending hanya berisi Perbarui Aset, Build Windows, Rapikan Tekstur Balok Terpilih, dan menu aset (Pasang Gaya PSX, Buat Aset Pengganti/Asli, Buat Ikon Barang, Buat Data Fase N, Buat Tema UI, Siapkan Aset Luar). Tidak ada "Bangun Ulang Semua" atau "Buat Scene ...".
2. Jalankan Perbarui Aset (editor terbuka): tanpa error merah; `git status` tidak menampilkan file di `Scenes/`, `Timeline/`, atau `Prefabs/Dekor/`.
3. Ruang tengah rumah keluarga sekitar 1,5 m lebih lebar dan panjang: dinding, lantai, plafon tanpa celah; semua pintu pas; saka dan ukiran blandar utuh. Mainkan Malam 1–7 di rumah keluarga: aktivitas Malam 1 dan Cutscene23, laci/papan/celah gudang/Wiryo/patroli Sosok Malam 2, Pakde/saka dan tujuh paku/ritual dapur Malam 3, naik plafon (lubang di x 2,5..3,5, z 11..12)/sumur/kejaran Malam 4, pacul/asem/pintu Laras Malam 5, kerasukan dan Laras berlari Malam 6, lingkaran garam dan ritual terakhir Malam 7. Pagar pekarangan tidak berlubang.
4. Geser satu perabot di `Scene_RumahKeluarga`, Save, tutup lalu buka editor: perabot tetap di posisi baru. Jalankan Perbarui Aset: tetap.
5. Ubah satu baris teks di `PembuatDataFase1`, jalankan Perbarui Aset, Play: teks baru tampil, dialog di scene masih tersambung (tidak kosong).
6. Ubah Scale satu balok dinding: tekstur tidak melar, file mesh baru muncul di `Art/Models/Kubus`.
7. Setelah memindah perabot di ruang tengah: Sosok Malam 2 berpatroli tanpa macet (NavMesh runtime).
8. Catat yang perlu ditata ulang di editor (TV/laci 1,5 m lebih jauh dari sofa, lampu kamar Raka dan kamar mandi tidak di tengah, empat bidikan kamera adegan 1,5 m lebih jauh, dapur dan pekarangan lebih lebar).

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Finishing 2 (dikerjakan tim)

Prasyarat: pull cabang `finishing-2`, buka editor (scene sudah disunting Claude lewat batchmode; jangan buka scene untuk disunting sebelum cek ini selesai). Tombol uji: **F5** checkpoint, **F6** jam +30 menit, **F9** tertangkap. Butir 1–36 sama nomornya dengan feedback di `docs/testing-v1.md`. Catat nomor butir yang gagal beserta apa yang terlihat.

**Feedback 1–36**

1. Malam 1, kamar Raka: di tempat tas terlihat tas transparan. E "Taruh tas": tas padat muncul, yang transparan hilang.
2. Pikiran Raka (mis. "Ibu kelihatan jauh lebih kurus..." di Prolog rumah) tampil di panel dialog bawah dengan nama Raka, E melanjutkan; Raka tetap bisa berjalan (WASD) selama pikiran tampil, dan E tidak memicu benda di depannya. Saat Sosok mengejar (Malam 3 salah cabut, Malam 4 kejaran sumur, Wiryo), pikiran muncul sebagai notifikasi dan gim tidak terjeda.
3. Pojok kiri bawah: tiga baris petunjuk tombol kecil ([WASD]... [Esc] jeda) tampil selama bermain, hilang saat cutscene, kartu, dan ending; notifikasi tampil di atasnya, tidak bertumpuk.
4. HUD lebih ke tepi: Keadaan Ibu kiri atas, tujuan kanan atas, senter kanan bawah, jam tengah atas sekitar 24 px dari tepi; tidak terpotong.
5. Kamar mandi: dinding barat (sisi pintu) berubin seperti dinding lain, tanpa celah; sakelar tetap terlihat di depan ubin; pintu tidak menembus ubin saat dibuka.
6. Mandi: layar memudar hitam, tahan sekitar 2 detik, terang lagi; tanpa teks dan tanpa menunggu Spasi.
7. Masak mi di kompor: layar hitam 2 detik, lalu dua mangkuk mi di meja dapur. Bawa satu per satu (E "Ambil mangkuk mi", lalu E "Taruh mangkuk mi" di mangkuk transparan di meja ruang tengah). Membawa dua sekaligus ditolak. Mangkuk di tangan terlihat dan ukurannya wajar.
8. Makan bersama Laras: layar hitam 2 detik tanpa teks; Raka dan Laras duduk, lalu kembali.
9. Setelah makan: mangkuk di meja ruang tengah diambil satu per satu dan ditaruh di mangkuk transparan di meja dapur dekat kompor; setelah keduanya, tujuan berikutnya buka lemari. Ranjang Raka baru aktif sesudahnya.
10. Tidur: layar hitam 2 detik tanpa teks, lalu jam 23.00.
11. Kartu bertulisan hanya muncul untuk judul Prolog, kartu Malam N, dan epilog. Tertangkap (Malam 2/3/4/7, Wiryo), kursi tunggu, Mbah Wiryo pergi, anjing Pakde, sidang, pulang dari Watuireng: layar hitam tanpa teks, tanpa Spasi.
12. Malam 1 setelah lampu padam: Laras berkata "Nggak apa-apa, Mas, aku nyalakan lilin saja."
13. Pikiran Raka berbentuk orang pertama, mis. papan lantai Malam 2 "Papan ini kopong. Aku butuh linggis untuk membongkarnya. Mungkin ada di gudang."
14. Hotbar 5 kotak selalu tampil di bawah tengah, nomor 1–5; kotak 1 bergambar tangan (tangan kosong). Tombol 1–5 memilih kotak, kotak terpilih berbingkai putih. Barang baru mengisi kotak kosong pertama dan terpilih. Hotbar penuh: notifikasi "Kotak barang penuh. Buka [I] lalu seret ... ke kotak 2-5."; di panel [I] barang bisa diseret ke kotak 2–5 (atau pilih barang lalu tombol 2–5). Menjawab pilihan dialog dengan angka tidak mengganggu.
15. Malam 2 masuk gudang: saat sosok lewat di celah terdengar musik tegang (bukan jumpscare), memudar setelah adegan; Spasi melewati adegan dan musik tetap memudar.
16. Malam 2 adegan Mbah Wiryo: Laras menghadap Mbah Wiryo (sedikit ke kamera), bukan membelakanginya.
17. Dialog Malam 1–7 tanpa arahan pose dalam kurung. Malam 2 setelah menenangkan Laras: layar hitam singkat, Laras duduk di tepi ranjangnya (pinggul tidak tenggelam atau melayang di kasur, menghadap ke pintu). F9 atau Lanjutkan sesudahnya: Laras tetap duduk.
18. Malam 3 kotak sepatu dan pikiran lain tampil seperti dialog Raka (sama dengan butir 2).
19. Semua pintu kamar (Raka, Ibu, kamar mandi, Laras, gudang) mulai tertutup di setiap malam. Prolog: pintu kamar Ibu terbuka karena Bidan Wulan berdiri di ambangnya. Cutscene 23.00 Malam 1 membuka pintu kamar Ibu. Pintu belakang dapur: Malam 1–2 "Pintu belakang dikunci.", mulai Malam 3 bisa dibuka (membuka ke pekarangan). Sosok (Malam 2/3/4) membuka pintu tak terkunci dalam 1,5 m tanpa macet.
20. Rumah Bu Sumi (Malam 3, pilihan 3): pintu belakang dapur bisa dibuka-tutup dengan E, pekarangan dan sumur terjangkau. Rak botol kini di dinding timur, menghadap ruangan, tidak menghalangi. Rumah keluarga punya pintu belakang yang sama (butir 19).
21. Ritual Malam 3: garam, korek, daun kelor, bambu, dan media masuk inventaris dan hotbar. Pegang media lalu E di anglo "Letakkan ... di anglo", lalu pegang garam "Taburkan garam", daun kelor, korek "Nyalakan api" (api menyala), bambu "Aduk dengan bilah bambu kuning". Tangan kosong atau barang salah sebelum mulai: pikiran berisi urutan Halaman 4, tidak gagal. Salah urutan di tengah ritual: "Ritualnya gagal...", mulai lagi. Benda di meja dapur tidak bisa diklik.
22. Setelah mengaduk: anglo "Ambil abu", Abu masuk hotbar (menggantikan bambu jika penuh), pikiran "Abunya harus kukubur di pekarangan belakang." Tanah pekarangan tanpa memegang abu: "Aku pegang abunya dulu [1-5]."; dengan abu: media dinetralkan, Kondisi Ibu +8, bambu kembali ke kotaknya.
23. Kursi tunggu kamar Ibu: layar hitam 2 detik, jam melompat; tanpa teks.
24. Awal Malam 4 (setelah kartu): Laras di ruang tengah, dialog 6 baris (air sumur bau, Ibu muntah, pinjam tali di pos ronda), lalu pikiran "Tali dan pengait ada di pos ronda desa. Aku ke sana lewat pintu depan."
25. Malam 4 lolos dari kejaran: pikiran lolos, ketukan pintu, layar hitam, kamera di dalam rumah melihat lewat pintu depan yang terbuka: dua warga di luar (keduanya terlihat, cukup terang, berdiri di lantai emper), dialog 7 baris dengan kutipan "Lho, itu rambut Mbok Sumi! Siapa lagi yang rambutnya putih panjang begitu?" persis, K3 masuk. Sesudahnya pintu depan tertutup lagi, emper hilang, pikiran menetralkan bungkusan. Tidak ada warga di pekarangan belakang.
26. Jurnal (Tab) mudah dibaca: dua pembatas (1 Papan Bukti, 2 Buku Harian), kepala tab satu baris, isi bukti ringkas; media belum dinetralkan bertanda "(belum dinetralkan)". Ikuti satu malam hanya dari pikiran Raka dan HUD Tujuan: langkah berikutnya selalu jelas.
27. Malam 5 awal: pikiran menyebut kompas menunjuk pohon asem dan pacul di gudang. Kaki pohon tanpa pacul memberi pesan yang jelas.
28. Malam 5 setelah gali kendi: makam ada di `Scene_Desa` (sisi barat gerbang ujung utara jalan), tanpa layar hitam atau scene baru. Celah gerbang bisa dilewati (tidak tersangkut di palang atau dinding); sebelum gali kendi dan di malam lain gerbang tertutup dengan pikiran yang sesuai. Di dalam makam: tidak terlalu gelap, tiga titik sampel, nisan Pak Hadi, Pak Lasno setelah sampel ketiga (bidikan `BidikLasno` menampilkan wajahnya). Tidak bisa keluar menembus dinding makam (cek celah sekitar 0,3 m di dinding). Keluar-masuk makam tanpa meninggalkan desa: sampel tetap.
29. Pikiran Raka menjelaskan langkah: bandingkan tanah ("Aku ambil contoh tanah di tiga titik makam..."), pos ronda, rumah Pakde (kunci di pot teras), Laras dan teh, Watuireng (urutan lilin Kliwon, Legi, Pahing, Pon, Wage).
30. Tidak ada tab Catatan; Buku Harian hanya halaman puzzle (H1–H8) dan isinya cocok dengan kegunaannya.
31. Tokoh berjalan dengan animasi jalan, bukan meluncur: kerumunan warga dan Pak Joko berobor datang ke rumah Bu Sumi (Malam 6), Laras berlari masuk lewat pintu depan (Malam 6 pukul 21.00), Mbah Wiryo mengejar (Watuireng), tokoh yang bergerak di epilog. Berhenti = pose diam. Raka (orang pertama) hanya tangannya yang mengayun.
32. Sidang Malam 6: tiap tuduhan dialog lalu pilihan 1–4 (mis. "Tunjukkan: Sisir Bu Sumi dicuri", satu Katanya atau bukti lain, "Ikut menuduh" di tuduhan 1, "Diam saja"); urutan pilihan tidak selalu sama; tanpa bukti ada "Tidak punya bukti". Minimal 2 benar = berhasil.
33. Sidang gagal (atau Diam/Ikut menuduh): api, Bu Sumi, layar hitam, puing, lalu langsung epilog Fitnah (tidak ada Malam 7). Teks epilog pertama "Ibu meninggal malam itu juga...".
34. Epilog Fitnah: Pakde bicara di pemakaman lewat dialog bergaya telepon Prolog (teks putih di tengah, efek ketik, E lanjut), kutipan "Sudah, Le. Ikhlaskan. Urusan tanah biar Pakde yang bantu." persis. Cek keterbacaan teks putih di atas set pemakaman pagi yang terang.
35. Tidak ada kartu "Kepercayaan boleh dihormati..." dan tidak ada kartu "Pesan" di akhir keempat ending.
36. Setelah ending (Daftar Ending belum 4/4): menu menampilkan "Lanjutkan"; Lanjutkan memulai awal malam tempat ending terjadi (Fitnah = awal Malam 6 dengan kerasukan Ibu; Sejati/Balas Dendam/Terlambat di Malam 7 = awal Malam 7; Terlambat karena Kondisi 0 = awal malam itu dengan Kondisi Ibu minimal 25). Checkpoint tengah malam (F5) tidak menggeser titik itu. Setelah 4/4: save dihapus, tidak ada "Lanjutkan". "Mulai Baru" menghapus keduanya.

**Regresi**

37. Satu permainan penuh dari "Mulai Baru" (Prolog) sampai keempat ending (Sejati, Balas Dendam, Terlambat, Fitnah) tanpa macet; tujuan HUD selalu menunjuk langkah yang benar.
38. Spasi melewati cutscene Timeline dan kartu bertulisan; menekan Spasi berulang saat layar hitam `Kedip` tidak membuat jam berhenti atau kursor lepas (sesudahnya `timeScale` 1, kursor terkunci).
39. Esc tidak membuka menu jeda saat dialog, pikiran, kartu, atau layar hitam; pikiran tidak muncul di tengah cutscene atau layar hitam.
40. Save lama (dibuat sebelum Finishing 2) di Malam 1, Malam 3, dan Malam 7 jalur Fitnah: "Lanjutkan" tidak macet; hotbar terisi dari inventaris; bahan ritual menjadi barang.
41. Tidak ada error merah di Console di semua scene. Gaya PSX sama.
42. Build Windows (Fase 8): ulangi butir 1–36 yang menyangkut tampilan (HUD, hotbar, seret di [I], teks putih epilog, makam) di laptop Windows.

**Catatan Play Mode dari pengerjaan (posisi dihitung, belum dilihat)**

43. Ukuran dan arah barang baru di tangan (garam, kelor, korek, bambu, abu, media, mangkuk); ikon MediaM2 satu paku, ikon bambu tipis.
44. Tas dan mangkuk transparan terlihat wajar di bawah efek PSX; mangkuk dapur dan meja mudah dibidik.
45. Pintu belakang rumah keluarga dan Bu Sumi: arah ayun, gagang, dan tampilan; rumah Bu Sumi kini lebih gelap karena pintu belakang tertutup.
46. Malam 7 ritual terakhir: pintu belakang dibuka adegan; Sosok di pekarangan terlihat lewat ambang.
47. Malam 4: pikiran saat Sosok baru muncul (sebelum mendeteksi Raka) masih bisa menjeda sebentar; catat bila mengganggu. Kokok cemani Watuireng hanya menjeda sekali per kunjungan.
48. Makam: kanopi pohon dari luar menjuntai di atas dinding makam; pencahayaan makam cukup (cahaya bulan desa lebih redup).
49. Laras Malam 4 berdiri di ruang tengah memakai bidikan Pakde; Laras duduk Malam 2 (tinggi kasur) dan putaran Laras di adegan Wiryo.
50. Lilin Watuireng kini disebut urutannya terang-terangan; catat bila terlalu mudah.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Finishing 3 (dikerjakan tim)

Prasyarat: pull cabang `finishing-3`, buka editor (scene disunting Claude lewat batchmode; jangan buka scene untuk disunting sebelum cek ini selesai). Tombol uji: **F5** checkpoint, **F6** jam +30 menit, **F9** tertangkap. Butir 1–10 = feedback 3–12 di `docs/testing-v2.md`. Catat nomor butir yang gagal beserta apa yang terlihat.

**Feedback 3–12**

1. (Feedback 3) Prolog rumah: Laras tidak di ruang tengah saat Bidan bicara; setelah Bidan pamit (layar hitam) Laras sudah di kamarnya. Ia keluar lagi saat Raka mengajak makan mi di Malam 1. Ia tidak menghalangi isi kamarnya atau ayunan pintu.
2. (Feedback 4) Makan bersama: Raka (`Raka_Duduk`) dan Laras sama-sama terlihat duduk di sofa pada bidikan `BidikSofa`, tidak melayang atau tenggelam.
3. (Feedback 5) Latar kotak dialog gelap sekitar 90%, teks tetap terbaca di semua scene.
4. (Feedback 6) Malam 1: Raka bangun, mendekati pintu kamar Ibu: cutscene ibu muntah darah mulai otomatis begitu masuk ambang, tanpa menunggu dialog panik selesai; dialog dipotong rapi. Juga bila Raka sudah berdiri di ambang saat dialog selesai.
5. (Feedback 7) Saat Raka bangun, Laras sudah di dekat Ibu (pembicara "Laras (dari kamar Ibu)").
6. (Feedback 8) Saklar tidak menyala: pikiran "Listriknya tidak mau nyala. Aku kembali ke kamar Ibu.", HUD "Kembali ke kamar Ibu"; dialog Raka dan Laras soal lilin baru mulai saat Raka kembali ke ambang pintu kamar Ibu (tanpa batas waktu), lalu lampu padam seperti biasa.
7. (Feedback 9) Kunci gudang ada di laci meja kamar Raka (dialog "Wah, akhirnya ketemu!"), laci lemari Bapak kosong; petunjuk Laras menyebut meja kamar Raka; kunci membuka gudang.
8. (Feedback 10) Semua pikiran Raka lanjut sendiri (2,5–7 detik, lebih lama untuk teks panjang), E mempercepat; pikiran dalam cutscene (`PikirDanTunggu`) juga lanjut sendiri. Catat bila terlalu cepat atau lambat.
9. (Feedback 11) Malam 2, 3, 4: ketukan dan pikiran "Ada yang mengetuk di depan..." tetap, Raka bebas berjalan; E di pintu depan membuka pintu dan adegan mulai di teras (tanpa layar hitam di awal). Bidikan dari ambang pintu menampilkan wajah tamu dan tidak tertutup tiang, rangka jendela, atau `Bingkai`. Malam 3: Pakde membawa buah tangan (cek posisinya di tangan), setelah layar hitam buah tangan di meja ruang tengah. Malam 4: kedua warga di teras tanpa melayang atau menembus kusen.
10. (Feedback 12) Rumah ada di `Scene_Desa`: dari teras terlihat jendela yang menembus ke luar dan dari dalam jendela melihat ke teras dan jalan. Keluar-masuk lewat pintu depan tanpa pemuatan scene. Tamu ditemui di teras. Setelah tamu pergi Raka berdiri sekitar 1,5 m dari pintu tertutup menghadap pintu (z sekitar 100,45 sampai 101,95), tidak tersangkut.

**Review Focus 1–5 (rencana)**

11. "Lanjutkan", tertangkap (F9), dan pergantian malam di setiap malam (Prolog sampai 7): Raka muncul di dalam rumah di titik yang sama seperti dulu; sutradara desa tidak memindah pemain, tidak menghitamkan layar, tidak memutar suasana desa dua kali.
12. Kembali dari rumah Bu Sumi atau Pakde (Malam 3–6): Raka muncul di depan rumah itu di desa; tidak ada kartu malam, Pakde, atau dialog Laras diputar ulang. Masuk lagi ke rumah keluarga dari desa: tanpa checkpoint atau ritual ganda.
13. Prolog: telepon, mobil, kabut, azan, dan adegan jendela Bu Sumi di jalan desa tetap jalan; `TibaDiRumah` tidak selesai sendiri saat scene dimuat; E pada daun pintu dari teras saat Prolog = "Pintu terkunci." (biasanya collider `PintuRumah` desa mengambil E lebih dulu); pintu "Masuk rumah" tetap memakai layar hitam.
14. Malam 6 pukul 21.00: sidang mulai sekali, tidak berulang setelah dimuat ulang, baik Raka di dalam rumah (Laras berlari masuk lewat pintu depan yang terbuka, bidikan benar, ada layar hitam) maupun di desa.
15. Malam 2–4: Sosok tidak keluar lewat pintu depan (pintu terkunci saat Sosok aktif), tidak macet di teras atau jalan; NavMesh rumah kini ikut mengumpulkan collider desa (tanah, tiang dan pagar teras, meja teras): cek tidak ada macet.

**Catatan Play Mode dari pengerjaan (dihitung, belum dilihat)**

16. Jendela: rangka pas dengan lubang dinding, kaca terlihat di bawah efek PSX, sambungan tekstur dinding di blok baru tidak janggal, pandangan keluar dari kamar Raka dan ruang tengah wajar.
17. Atap: dari jalan, samping, pekarangan, dan loteng (Malam 4 `NaikPlafon`): tidak ada z-fighting di punggung atap, tidak ada celah di tritisan, bentuk pelana (punggung atap kiri-kanan, sumbu x) dapat diterima; bayangan cahaya bulan Hard: bagian dalam rumah tidak bocor terang lewat atap, Malam 1 setelah padam cukup gelap, cahaya lewat jendela wajar. Cek FPS di Windows (bayangan Hard).
18. Z-fighting dan undakan: lantai rumah (2 cm di atas tanah desa) tidak berkedip, undakan 2 cm di pintu tidak mengganggu; `Bingkai` luar pintu yang melayang sekitar 15 cm di depan dinding.
19. Pohon: kanopi (PlaneTree 10,8; 117,3 dan SawtoothOak 15; 115,3) tidak menembus tritisan timur atau menutupi jendela; pohon desa lain di atas rumah dan pekarangan.
20. Batas: pagar pekarangan, dinding, dan teras tidak berlubang; Raka tidak bisa keluar dari batas desa atau menembus dinding rumah; kemiringan lantai teras ke jalan wajar.
21. Kamera cutscene yang ikut digeser 100 m: `Cutscene23` Malam 1, celah gudang Malam 2, pembuka kejaran Malam 4, ritual terakhir Malam 7 dan bidikan di timeline jatuh di tempat yang benar, tidak bergeser.
22. Pintu depan: arah ayun ke dalam, sisi engsel dan gagang, daun pas di celah (x −0,479..0,511 terhadap celah ±0,525); menutup sendiri hanya setelah Raka keluar dari area ayun (tidak pernah menutup pada Raka di ambang), prompt "Buka pintu" muncul walau malam itu akan terkunci; `FindAnyObjectByType<SosokSantet>` per frame tidak terasa.
23. Posisi Raka sesudah tamu pergi (Wiryo dan warga): dekat `TitikSetelahTamu`, menghadap pintu, pintu tertutup, tidak macet.
24. Bidikan teras (`BidikTeras`, tinggi mata 1,6 m dari lantai dalam): tamu menghadap kamera, terlihat penuh dan tidak setengah tertutup; Laras terlihat lewat ambang di Malam 2 (`BidikLaras`) dengan `Guncang`; tamu terlihat dari samping bila Raka membukanya dari sisi lain.
25. Bidikan makan (`BidikSofa`, yaw 286): kedua tokoh sekitar ±7 derajat dari tengah, tinggi dan kedalaman duduk Raka di sofa wajar.
26. Laras di kamarnya (titik 6,5; 108,0, sama dengan `LarasMalam5`): tidak menembus ranjang, nakas, atau lemari, tidak menghalangi ayun pintu, collider interaksi Laras (sekitar 1,67 x 1,06 m) tidak menahan jalan dekat pintu; Laras kembali ke posisi benar setelah F5 dan "Lanjutkan".
27. Waktu tahan pikiran: untuk teks panjang tidak berganti sebelum selesai dibaca, untuk teks pendek tidak menggantung; panik Malam 1 dan pikiran selama kejaran tetap sebagai notifikasi.
28. Suara: desa dan rumah sekarang satu scene; `SuasanaMalam` dobel (duplikat `Suara`) tidak terdengar bertumpuk.
29. Malam 2–3 tanpa batas waktu menunggu: jika ketukan diabaikan, malam tetap bisa dilanjutkan dan peristiwa jam (obat, 22.00) tetap terjadi; tidak macet.
30. Regresi: Prolog sampai Malam 7 dan keempat ending bisa diselesaikan; Spasi melewati cutscene dan kartu; tidak ada error merah di Console; gaya PSX sama; Esc tidak membuka menu jeda saat dialog atau kartu.
31. Build Windows (Fase 8): butir 16–20 dan FPS (bayangan Hard) di laptop Windows.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Finishing 4 (dikerjakan tim)

Prasyarat: pull cabang `finishing-4`, buka editor (scene disunting Claude lewat batchmode; jangan buka scene untuk disunting sebelum cek ini selesai). Tombol uji: **F5** checkpoint, **F6** jam +30 menit, **F9** tertangkap. Butir 1-21 = feedback 13-33 di `docs/testing-v2.md`. Catat nomor butir yang gagal beserta apa yang terlihat.

**Feedback 13-33**

1. (13) Menu utama memutar musik malam di bawah suasana; slider Musik memengaruhinya; tanpa error bila klip tidak ada.
2. (14) Malam 2: pintu Laras tidak langsung terbuka; E mengetuk, dialog izin, pintu terbuka. Laras duduk di kasur menghadap pintu dan tetap di situ saat diajak bicara; collider Laras duduk (dipasang tangan) pas dan tidak menghalangi ayun pintu. Sebelum obat, ketukan ditolak.
3. (15) Suara ketik terdengar di dialog biasa dan di cutscene (Malam 2 dan seterusnya). Dugaan penyebab voice virtualisation; jika masih senyap, cek Profiler > Audio (Playing Sources vs Virtual Voices) dan duplikat `SuasanaMalam`.
4. (16) Sesudah bicara dengan Laras: fade hitam, jeda 2 detik, terang lagi, tanpa teks.
5. (17) Sosok Malam 2 keluar dapur dan berpatroli ke ruang tengah tanpa berputar di dapur; Malam 3 dan 4 juga. Cek Sosok masuk kamar Raka/Ibu/Laras lewat pintu tertutup (kejaran akhir Malam 2, kolong ranjang Ibu).
6. (18) Semua jendela: kaca terlihat bening dengan efek kaca tipis, tidak putih dan tidak memantulkan langit siang; cek rona (`KacaBening.mat`, alpha 0,18) dan kilau lampu teras/bulan.
7. (19) Setelah bersembunyi dari Sosok sampai kamar Raka: pikiran kaget dan ingin istirahat, lalu kartu Malam 3; Malam 3 dimulai di kamar Raka (tanpa Pakde di ruang tengah dulu).
8. (20) Dialog Pakde Malam 3 tanpa pikiran tentang KATANYA; K4 tetap masuk Papan Bukti.
9. (21) Dialog yang semua barisnya Raka (kalender, kotak sepatu, Halaman 4, telur cemani, gali kendi, kain kafan, teh, nisan, pot, laci, buku catatan, kendi induk, kitab) maju sendiri; baris pilihan tetap menunggu angka.
10. (22) Ritual: media (boneka, dan seterusnya) hilang dari inventaris/hotbar saat diletakkan di anglo; salah langkah mengembalikannya; setelah ritual berhasil tidak kembali.
11. (23) Malam 4: tujuan mandi (bak) dan nonton TV muncul sesudah tujuan cerita; mandi = layar hitam 2 detik + pikiran; TV menampilkan empat gambar berita bergantian dengan dialog pembawa berita, lalu hitam dan pikiran "keasikan nonton sampai jam ..."; jam melompat ke 21.15 atau lebih tetapi menyisakan 15 menit untuk obat. Cek arah dan ukuran gambar TV (tidak mirror), cahaya TV, bidikan `BidikTv` (sekitar 4,3 m, mungkin terlalu jauh).
12. (24) Malam 5: sapu (di dinding depan, lihat penempatannya), mandi, TV setelah tujuan cerita (TV terakhir); berita Malam 5 berbeda dari Malam 4. Save lama yang sudah melewati tujuan cerita kini wajib mandi dan TV dulu.
13. (25) Malam 6: setelah kartu dan kerasukan Ibu, Raka di kamarnya mendengar keributan; HUD "Ada keributan di luar: keluar lewat pintu depan"; sidang mulai begitu Raka keluar rumah (atau 21.00). Tidak ada hitung mundur 21.00. Suara keributan cukup keras dari kamar Raka (sekitar 26 m, maks 45).
14. (26) Tidak ada lagi adegan Laras berlari; tidak ada error atau referensi kosong terkait di Console; kunjungan Pakde dan Bu Sumi di Malam 6 tidak tersedia; B6 hanya di Malam 5.
15. (27) Pintu kamar dan pintu depan tertutup rapat tanpa celah mengintip (kusen); cek balok atas kusen tidak menembus ambang visual, celah mesh daun, dan celah bawah (belum ditangani).
16. (28) Kerumunan Malam 6 berjalan mulus dan berhenti pas di awal sidang tanpa melompat; suara kerumunan terdengar dan mengeras mendekat.
17. (29) `CrowdOfPeople` terdengar (3D, loop) dan kenyaringannya wajar; tim mengisi lisensinya di `docs/aset/KREDIT.md`.
18. (30) Malam 7 Watuireng: HUD Tujuan berubah di setiap tahap (kandang/lilin, padamkan lilin, kendi induk, kitab primbon, kabur ke gerbang kebun), tidak kosong; tidak ada akhir Terlambat karena bingung.
19. (31) Kitab primbon Wiryo terlihat di samping kendi (buku terbuka di penyangga kayu), bernama "Kitab primbon Wiryo", bisa dibaca (E).
20. (32) Setelah pilihan bakar: tujuan "kabur lewat pintu belakang ke gerbang kebun" tampil, gerbang bertanda lampu; Wiryo muncul di pintu depan sanggar, tidak glitch, tidak pernah melepas kejaran tetapi lebih lambat dari lari; tertangkap = ulang dari titik kejaran.
21. (33) Sebelum Wiryo muncul ada pikiran peringatan lalu jeda aba-aba sekitar 1,5 detik; periksa keadilan (pemain diam tertangkap sekitar 2 detik setelah Wiryo muncul) dan apakah Wiryo melompat posisi.

**Review Focus 1-5 (rencana)**

22. Dialog, suara, dan menu (butir 13, 15, 21): musik menu, suara ketik, dan dialog Raka-saja berfungsi di semua scene tanpa menjeda tidak semestinya; dialog yang dibuka lewat `PanelDialog` mode telepon tidak ikut maju sendiri.
23. Alur Malam 2 ke 3 (14, 16, 19, 20): checkpoint tengah (F5 setelah Wiryo, sebelum menenangkan Laras) lalu "Lanjutkan": pintu Laras tertutup dan Raka mengetuk lagi; Laras tetap duduk setelah F9.
24. Sosok dan NavMesh (17, 32): tidak ada macet di semua malam (2-4, anjing Pakde, Wiryo); tidak ada peringatan jaring pengaman patroli di Console.
25. Aktivitas dan Malam 6 (23-26): save lama di Malam 4, 5, dan 6 (termasuk checkpoint 21.00) bisa dilanjutkan sampai tamat tanpa tujuan mustahil; Malam 4 K3 diulang tidak mengaktifkan bak.
26. Watuireng, kaca, dan kusen (18, 27, 30-33): lihat butir 18-21 dan 6 dan 15.

**Catatan Play Mode dari laporan task (dihitung, belum dilihat)**

27. Suara keributan dari kamar Raka cukup terdengar; pikiran yang belum selesai saat Raka keluar tergeser dialog sidang (catat bila mengganggu).
28. Layar TV: arah gambar, ukuran (1,00 x 0,56 m) dan rasio gambar, cahaya biru `CahayaTv`; `BidikTv` terlalu jauh?
29. Sapu: letak di dinding depan antara jendela dan dinding kamar mandi, kemiringan, tidak menghalangi NavMesh Sosok.
30. Collider Laras duduk (tengah dipasang tangan): bidik dari berbagai sudut, tidak menahan jalan di dekat pintu.
31. Wiryo: muncul 3 m dari `TitikKejar` 1,5 detik setelah adegan, tidak melompat terlihat; timeline `Watuireng_Memergoki` mungkin masih membidik posisi Wiryo lama (dalam sanggar); penyangga kitab ikut NavMesh tanpa memutus jalur.
32. Rona kaca; letak balok kusen (tidak melayang, tidak menembus ambang) dan celah bawah pintu.
33. Sosok mengikuti ke kamar (Raka, Ibu, Laras, mandi, gudang) lewat pintu tertutup: adil atau terlalu mudah menangkap di kolong ranjang Ibu.
34. Kenyaringan suara ketik (Profiler > Audio, volume 0,15) dan musik menu (0,35) terdengar wajar di Windows.
35. Obat Malam 6 biasanya terlewat karena Raka keluar sekitar 18.10: catat apakah keseimbangan Kondisi Ibu terasa timpang.
36. Regresi: Prolog sampai Malam 7 dan keempat ending bisa diselesaikan; Spasi melewati cutscene dan kartu; tidak ada error merah di Console; gaya PSX sama; Esc tidak membuka menu jeda saat dialog atau kartu.
37. Build Windows (Fase 8): FPS dan tampilan kaca, TV, dan kusen di laptop Windows.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Finishing 5 (dikerjakan tim)

Prasyarat: pull `main`, buka editor. Tombol uji: **F5** checkpoint, **F6** jam +30 menit, **F9** tertangkap. Butir 1–4 = feedback 34–37 di `docs/testing-v2.md`. Catat nomor butir yang gagal.

1. (34) Keempat ending: layar tetap hitam, kartu judul ending (Spasi), lalu teks putih di tengah bergaya telepon Prolog dengan efek ketik dan suara ketik, E lanjut; tidak ada set atau kamera bergerak. SFX per bagian (api, kokok, gerimis, detak, paku, stinger, gemerincing, dentang, muntah) terdengar dan tidak tertutup musik. Terjemahan Wiryo tampil miring. Daftar Ending tetap bergambar.
2. (35) Kartu judul dan Daftar Ending menulis "Ending Terbaik" (bukan Sejati).
3. (36) Di luar rumah (desa, makam, pos ronda, Watuireng) jarak pandang sekitar 7–10 m, senter terasa perlu; masuk rumah kabut menipis dalam sekitar 1 detik, keluar menebal lagi. Pekarangan belakang ikut tipis (bagian dari zona rumah). Prolog: kabut naik setelah azan seperti biasa. Cek masih terbaca: adegan jendela Bu Sumi (Prolog), kerumunan dan sidang Malam 6, Sosok membuntuti di jalan sawah Watuireng (kini 8 m di belakang).
4. (37) Watuireng setelah memilih: dari pintu belakang sanggar ke gerbang kebun lewat labirin rumpun bambu (6 x 7 sel, jalur sekitar 21 sel, banyak jalan buntu). Bambu tidak bisa ditembus, lorong cukup lebar (rumpun di persimpangan menyempitkan ke sekitar 1,35 m), Wiryo tidak macet. Kebun hanya bisa dimasuki lewat pintu belakang. Catat keadilan (berapa kali tertangkap di jalan buntu) dan FPS (1.240 batang bambu berbayang).
5. Regresi: Prolog sampai Malam 7 dan keempat ending bisa diselesaikan; tidak ada error merah di Console.
6. Build Windows (Fase 8): FPS labirin dan tampilan kabut di laptop Windows.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Finishing 6 (dikerjakan tim)

Prasyarat: pull cabang `finishing-6`, buka editor. Catat nomor butir yang gagal.

1. (Butir 2) Menu utama memutar `LobbyMusic` (bukan musik malam lama), slider Musik memengaruhinya, berulang tanpa jeda yang mengganggu.
2. (Butir 4) "Mulai Baru": layar hitam kosong sekitar 2 detik, dering `PanggilanTelfon` dua kali berurutan, dialog telepon Raka–Laras, hitam 2 detik, layar terang, lalu adegan gapura. Spasi melewati jeda/dering tanpa dering bertumpuk dengan dialog. Nilai kenyaringan dering.
3. (Butir 1) Malam 1 makan bersama: Laras menyebut lemari Bapak di kamar Ibu harus dibuka. Sesudah membereskan mangkuk, pikiran Raka mengarah ke lemari.
4. (Butir 1) E pertama di lemari Bapak: gembok tidak langsung terbuka; dialog `LemariDigembok` (gembok angka, Laras dari luar kamar: periksa benda rumah, tempat gelap, bawa senter). HUD Tujuan berganti "Cari kode gembok: periksa benda di rumah, senter tempat yang gelap". E berikutnya membuka panel gembok; kode blandar tetap berlaku.
5. Save tengah Malam 1 setelah mencoba lemari, "Lanjutkan": dialog tidak terulang, HUD tetap petunjuk. Save lama: dialog tampil sekali.
6. Regresi: Prolog dan Malam 1 sampai kartu Malam 2 tanpa macet; tidak ada error merah di Console.

## Daftar Cek Play Mode Finishing 7 (dikerjakan tim)

Prasyarat: pull cabang `finishing-7` (berisi Finishing 6), buka editor. Catat nomor butir yang gagal.

1. Prolog sampai Malam 6: angka jam tidak tampil di HUD (judul malam tetap); Malam 7: jam tampil dan berjalan, hitung mundur tengah malam benar.
2. Malam 1: berdiri diam lama di tengah aktivitas tidak mengubah apa pun (jam tidak maju, obat tidak tiba-tiba muncul). Setelah lemari dibuka (dan tas, mandi, makan, mangkuk selesai): layar hitam 2 detik, pikiran "Sudah jam sembilan. Waktunya obat Ibu.", dentang dan notifikasi HP, HUD "Beri obat Ibu di kamarnya". Beri obat (+2), lalu tidur → 23.00 dan cutscene seperti biasa.
3. Malam 1: buka lemari lebih dulu sebelum tas/mandi/makan: momen obat menunggu sampai mangkuk dibereskan; tidak ada teguran Laras.
4. Malam 2: setelah Wiryo jam ke 21.00 seperti biasa; obat lalu Laras dan sekuens bersembunyi tanpa menunggu.
5. Malam 3: jeritan Ibu sekitar tiap 2 menit main setelah kotak sepatu, berhenti setelah paku ketujuh, tidak berbunyi saat jeda/adegan. Setelah semua tujuan (termasuk ritual) selesai dan Raka di dalam rumah: momen obat; tidak terjadi saat Sosok salah-cabut masih ada atau saat Raka di desa.
6. Malam 4–5: TV tetap melompatkan jam ke 21.15 lalu obat; tidak ada momen obat ganda.
7. Kursi kamar Ibu: tidak ada prompt "Duduk menunggu"; di akhir Malam 1 tetap "Istirahat di kursi".
8. Malam 6: alur keributan dan sidang tidak berubah (tanpa obat).
9. Save lama: "Lanjutkan" save tengah Malam 1/3 yang jamnya sebelum 21.00 → momen obat terjadi setelah tujuannya selesai; save yang jamnya sudah 21.00–22.00 tanpa obat → obat tetap bisa diberikan.
10. Regresi: Prolog sampai keempat ending tanpa macet; tidak ada error merah di Console.

## Daftar Cek Play Mode Finishing 8 (dikerjakan tim)

Prasyarat: buka editor di cabang `finishing-7`. Catat nomor butir yang gagal.

1. (Butir 6) Menu utama: musik lobby jelas lebih keras daripada suasana malam.
2. (Butir 7) Buka gim: hitam 3 detik, "The Sending", 2 detik, "Tujuh malam sebelum hari lahir Ibu" di bawahnya, 3 detik, keduanya hilang seketika, 1 detik, "GameLog Studio", 3 detik, memudar, peringatan konten. Tidak ada kilasan menu di awal; Esc dan klik tidak berbuat apa-apa. Kembali ke menu dari gim: intro tidak terulang.
3. (Butir 7) Spasi melewati intro ke peringatan konten dan tidak ikut menekan "Lanjut" (juga bila Spasi ditahan).
4. (Butir 8) Telepon Prolog berdering 1x; Spasi melewatinya tanpa menumpuk dengan dialog.
5. (Butir 9) Kabut tipis sampai kebun bambu, menebal sejak jembatan, senter wajib sampai rumah; pikiran soal kabut muncul di sekitar azan. Masuk rumah: kabut normal.
6. (Butir 10) Siluet Bu Sumi di jendela terbaca, perubahan kabut di awal dan akhir adegan tidak mengganggu, dan "Rumah itu... rumah Bu Sumi..." langsung tampil sesudahnya, baik saat berjalan maupun berlari.
7. (Butir 11) Setelah kartu Malam 1 Raka pamit ke Ibu, lalu notifikasi obat. "Lanjutkan" setelah tas ditaruh: pamitan tidak terulang.
8. Ukiran 2003 terbaca dengan senter dari sisi dapur (berdiri di antara blandar dan dinding dapur), tidak terlihat dari sisi pintu depan.
9. Regresi: Prolog dan Malam 1 sampai kartu Malam 2 tanpa macet; tidak ada error merah di Console.

Hasil cek: belum dicek (menunggu tim).

## Daftar Cek Play Mode Desain Ulang Rumah Keluarga (dikerjakan tim)

Prasyarat: buka editor di cabang `finishing-7`. Catat nomor butir yang gagal.

1. Luar, teras, dan setiap ruangan tampil seperti `docs/aset/preview/rumah-5-di-unity.png`; tidak ada kain hitam, benda melayang, atau dinding berkedip.
2. Raka bisa berjalan di semua ruangan, teras, dan pekarangan tanpa tersangkut perabot baru.
3. Panel daun pintu ikut berayun di semua pintu, termasuk pintu Laras Malam 5.
4. Sosok Malam 2, 3, dan 4 berpatroli dan mengejar tanpa macet di perabot baru.
5. Semua benda cerita bisa dibidik: mangkuk dan kalender, laci, stop kontak, saka dan paku, benda ritual, sapu, TV.
6. Cutscene dan bidikan: Ibu terlihat jelas di balik kelambu (Malam 1, 3, 6, 7), tamu di teras (Malam 2, 3, 4), makan di sofa, TV Malam 4 dan 5.
7. Ukiran 2003 di blandar tetap terbaca dengan senter dari sisi dapur.
8. FPS di dalam rumah dan di teras, terutama di laptop Windows.

Hasil cek: belum dicek (menunggu tim).

## Log Progres

- **2026-11-15:** Brainstorming selesai. Dokumen desain ditulis, repo git dibuat. Berikutnya: rencana implementasi Fase 0.
- **2026-11-15:** Ditambahkan keputusan platform: target final hanya Windows, kerja dan tes harian di Mac, build Windows dari Mac lalu dites di laptop Windows pada Fase 8.
- **2026-11-15:** Fase 0A selesai: Git LFS, paket (test-framework 1.8.0, ai.navigation 2.0.14, timeline 6.6.0, probuilder 6.1.2), assembly Core dan EditMode test, seluruh aturan Core. Berikutnya: rencana 0B (fondasi Runtime).
- **2026-11-16:** Fase 0B selesai di kode: GameManager, save/checkpoint ke file, kontrol pemain, interaksi, HUD, senter/kompas/kamera HP, dialog, Jurnal, kartu teks, AktifDiMalam. Scene uji: `Assets/_Project/Scenes/Scene_Sandbox0B.unity` (dibuat ulang lewat menu The Sending > Buat Scene Sandbox 0B). Menunggu cek Play Mode tim. Review akhir 0B: kegagalan tulis/baca save tidak lagi melempar exception ke gameplay.
- **2026-11-16:** Tim mengecek `Scene_Sandbox0B` di Play Mode, tidak ada error. Fase 0B selesai. Berikutnya: rencana 0C.
- **2026-11-16:** Fase 0C selesai di kode: jeda memakai `Time.timeScale`, event `StateDiganti`, pengaturan (volume, sensitivitas, balik Y, layar penuh) tersimpan di PlayerPrefs, `Scene_MainMenu` dengan peringatan konten, menu jeda, gaya PSX (render scale 0.4, point, kuantisasi warna + dither, Volume bersama, kabut, prasetel tekstur), `docs/style-guide.md` (draf), build uji Windows dari Mac berhasil. Shader full-screen memakai Shader Graph + Custom Function (`PSX_Layar.shadergraph`, dibuat tim). Inventaris pindah ke Fase 1. Menunggu cek Play Mode 0C oleh tim.
- **2026-11-17:** Graph `PSX_Layar` dibetulkan (Hasil tersambung ke Base Color; sebelumnya layar abu-abu rata) dan dither dibuat tahan terhadap posisi ternormalisasi. Tim memilih BitWarna 8 dan KuatDither 1.5 setelah cek di Play Mode.
- **2026-11-18:** Fase 1 selesai di kode: Prolog dan Malam 1 bisa dimainkan dari "Mulai Baru" sampai kartu Malam 2. Core: inventaris, `GembokLemari.Buka`, foto petunjuk di Papan Bukti, jendela obat, `PetaScene`, `PemeriksaDialog`, `JamGim.KejadianBerikutnya/Tunggu` (269 EditMode test). Runtime: panel inventaris dan gembok, alat adegan, obat Ibu, ukiran blandar, kursi tunggu, tiga sutradara, tiga cutscene Timeline yang dibuat skrip. Percakapan teks saja (suara tokoh ditunda). `Scene_Desa` dan `Scene_RumahKeluarga` dibuat skrip; semua model dan lima suara masih aset pengganti. Build uji Windows berhasil. Waktu tunggu (K4) dan denah (K7): belum dicatat tim. Berikutnya: cek ulang dua perbaikan di Play Mode, lalu rencana Fase 2 (Malam 2).
- **2026-11-18:** Ojek Prolog diganti mobil LMPV (Sketchfab, glTFast). Paket aset (Essential Nature Pack, TraditionalHouseModular, Yughues Concrete, nappin House Interior) dipindah ke `Art/ThirdParty`, dikonversi ke URP + prasetel PSX; hutan desa, rumah gaya limasan, tekstur per meter, dan perabot dipasang lewat skrip pembuat (`PembuatAsetAsli`, prefab di `Prefabs/Asli`). Tim mengecek Play Mode: lulus. Fase 1 selesai. Berikutnya: rencana Fase 2 (Malam 2).
- **2026-11-18:** Fase 2 selesai kecuali Task 10: Malam 2 bisa dimainkan dari akhir Malam 1 sampai kartu Malam 3. Core: barang Malam 2, `BacaanAksara`, hitung mundur Selasa Kliwon, `PerilakuSantet`, kedatangan Mbah Wiryo (306 EditMode test). Runtime: `TempatSembunyi` dan napas, `SosokSantet` dengan NavMesh runtime, `PanelAksara`, `PapanLantai`, `AmbilBarang`, `BonekaDiKotak`, `WajahIbu`, `AlurMalam2`. Timeline celah gudang. Tim mengecek Play Mode 18 Nov: overall oke. Perbaikan sesudah cek: mobil tetap di jalan (pivot glb), raycast mengabaikan kapsul pemain (foto paku), azan hanya `DetikAzan` dengan teks "sudah magrib", suara baru (mobil, klik senter, kilat kamera, batuk, ambience malam, langkah per permukaan, Horror SFX di slot stinger/detak/jam), Sosok mengabaikan jalan (lari 8 m, jalan 1,5 m, senter 6 m), perbaikan tertangkap saat lari, paket Footsteps dan Horror SFX dipindah ke `Audio/ThirdParty`. Build uji Windows berhasil.
- **2026-11-18:** Task 10 selesai: font Noto Sans Javanese dipasang tim, `tools/render-aksara.sh` merender 9 suku dan tabel Halaman 2 ke `Art/UI/Aksara`, `PanelAksara` memakai gambar (bukan `[RA]`). 306 EditMode test lulus. Fase 2 selesai; cek ulang butir 10 daftar Fase 2 di Play Mode. Berikutnya: rencana Fase 3 (Malam 3).
- **2026-11-19:** Fase 3 selesai di kode: Malam 3 bisa dimainkan dari akhir Malam 2 sampai kartu Malam 4. Core: `TujuhPaku` (saka dan tujuh paku), tang, tujuan `PakdeDatang`/`RitualPertama`, dentang tiap jam, penantian obat Malam 3, `PetaScene.RumahBuSumi`/`DiDepanRumahBuSumi`, `RitualPenangkal.MediaBerikutnya` (338 EditMode test). Runtime: `KetukSaka`, `PakuDiSaka`, `AmbilBahan`, `RitualDapur`, `BendaRitual`, `KuburAbu`, `Guncang`, `AlurMalam3`, `AlurDesaMalam3`, `AlurRumahBuSumi`. Jalan desa malam di `Scene_Desa`, `Scene_RumahBuSumi` baru; pintu belakang dan pekarangan rumah keluarga. Keputusan K17–K25 (18 Nov): K17-B, K25-B, sisanya A. Build uji Windows berhasil. Menunggu cek Play Mode Fase 3 (setelan Sosok dan paku, teks K24) sebelum merge. Berikutnya: rencana Fase 4 (Malam 4).
- **2026-11-19:** Tim mengecek Play Mode Fase 3: lulus. Perbaikan dari playtest: klik tombol UI, suara tim (ketuk pintu, gerimis, Ibu mau muntah), musik Horror Starter Pack, normalisasi kenyaringan (`tools/normalisasi-audio.sh`), jam gim dua kali lebih cepat, baris "Tujuan:" di HUD, Spasi melewati adegan, linoleum dapur, render scale 0,8 + SMAA, 88 teks ditulis ulang (`docs/teks-revisi-fase4.md`). Fase 3 selesai.
- **2026-11-19:** Fase 4 selesai di kode: Malam 4 bisa dimainkan dari akhir Malam 3 sampai kartu Malam 5. Core: barang Malam 4, `KerekanSumur.TarikanAman`, `TujuanMalam.BarisHud` (349 EditMode test). Runtime: `AlurMalam4`, `AlurDesaMalam4` (pos ronda), `KerekanSumur`, `NaikPlafon`, kejaran sumur dengan Timeline, adegan warga menuduh, Halaman 5, M4 di plafon, B2. Build uji Windows berhasil. Menunggu cek Play Mode Fase 4 sebelum merge. Berikutnya: rencana Fase 5 (Malam 5).
- **2026-11-21:** Fase 5 selesai di kode: Malam 5 bisa dimainkan dari akhir Malam 4 sampai kartu Malam 6. Core: barang Malam 5 (pacul, galah, teh, sisa makanan, kunci laci), penantian obat Malam 5, `PetaScene.Makam`/`RumahPakde`/`CatatAsal`, `KesaksianLaras` (364 EditMode test). Runtime: `AlurMalam5`, `AlurDesaMalam5`, `AlurMakam`, `AlurRumahPakde`, `PakaiAlat`, `PanelTanah`, kunjungan Bu Sumi Malam 5; `Scene_Makam` (dari `indonesia-grave`) dan `Scene_RumahPakde` baru. Perbaikan sesudah Task 11: objek dunia permanen tampil tiap malam dengan interaksi per malam (`AmbilBarang.dariMalam`), musik kartu malam (`KartuTeks`, sp-conjuring), tekstur BatuPutih/Terakota/BambuKuning, monolog Raka (notifikasi HUD di sutradara), jendela Bu Sumi, rumah Pakde beratap, 5 lampu jalan, lampu neon dan teras, perabot WoodInterior; tim sudah mengecek perbaikan itu: aman. Build uji Windows berhasil. Menunggu cek Play Mode Fase 5. Berikutnya: rencana Fase 6 (Malam 6).
- **2026-11-22:** Tokoh manusia PSX digabung (PR #8): model `tokoh-dasar` dengan tekstur per tokoh dilukis skrip, animator idle/jalan. K48: `tools/bangun-semua.sh` dan `tools/run-editmode-tests.sh` memulihkan `ProjectSettings.asset` sendiri (perintah `git checkout` manual hanya cadangan untuk perintah Unity lain).
- **2026-11-22:** Fase 6 selesai di kode: Malam 6 bisa dimainkan dari akhir Malam 5 sampai kartu Malam 7. Core: `SidangWarga.SaatnyaSidang`, `JalannyaSidang`, `JalurFitnah`, laju jam Malam 6 (378 EditMode test). Runtime: `AlurMalam6` (kerasukan Ibu, Laras berlari masuk), `AlurDesaMalam6` (kerumunan berobor, sidang tiga tuduhan, cabang berhasil/gagal), `PanelSidang`, `PemanggilSidang`, `PuingRumahSumi`, kaca gelap jendela Bu Sumi. Warga, obor, api, puing pengganti. Build uji Windows berhasil (catatan: `bangun-semua.sh` melaporkan GAGAL palsu karena kata "Exception" di nama file pada laporan ukuran build; log berisi "Build Finished, Result: Success"). Tim melewati cek Play Mode; menunggu cek sebelum merge. Berikutnya: rencana Fase 7 (Malam 7 dan ending).
- **2026-11-22:** Props dekor (cabang `props-dekor`): prefab Asli menggantikan visual pengganti di rumah keluarga (kamar mandi, dapur, barang modern, daun pintu terbuka, lampu plafon), desa, rumah Bu Sumi, rumah Pakde, dan makam. "Tangga bambu" jadi "Tangga kayu" (D4). Pos ronda (553k segitiga) dan kulkas dibatalkan, tetap pengganti. Tekstur/sumber props tak terpakai dihapus (props 552 MB menjadi 173 MB). 378 EditMode test lulus, build uji Windows berhasil. Menunggu cek Play Mode props dekor.
- **2026-11-23:** Perbaikan 8 temuan Play Mode props: helper `Nyata` (skala seragam dari batas renderer, rotasi impor dipertahankan; sebelumnya `Taruh` membuang rotasi impor sehingga kursi plastik dan dispenser rebah), pagar diputar ke sumbu panjangnya, teras dua kursi tunggal, empat jendela fasad, kloset/wastafel/jam ukuran nyata, `PintuKamar` (Runtime) untuk lima pintu, satu karpet. Tekstur `house-texture.jpg` belum ada di repo (temuan 8 menunggu tim). 378 EditMode test lulus.
- **2026-11-23:** Edit manual tim di `Scene_RumahKeluarga` dipindah ke skrip pembuat (sofa, karpet, laci + TV, ranjang/nakas/laci Laras, bak mandi, kompor, stop kontak, celah dan ambang pintu, daun pintu Laras Malam 5); semua pintu kamar memakai bentuk pintu Raka (`BentukPintuRaka`), ambang di atas setiap pintu kamar. Props memakai material asli per bagian (`PembuatAsetAsli.Bahan`: tekstur warna + normal/metallic/AO, tekstur props maks 1024 px bilinear, dikecualikan dari prasetel PSX 256); tekstur yang dihapus di 4a2b0eb dipulihkan. Sakelar tunggal di samping setiap pintu kamar. Audit ukuran semua scene: teko 0,15 ke 0,19 m, gembok 0,12 ke 0,08 m (seragam). 378 EditMode test lulus.
- **2026-11-24:** Fase 7 selesai di kode: Malam 7 dan keempat ending bisa dimainkan dari akhir sidang Malam 6 sampai pesan penutup. Core: laju jam Malam 7 (250 detik nyata per jam gim), `ObatMalam7`, `JamGim.Majukan`, `LilinSesaji`, `PerilakuSantet.MulaiKejar`, `PetaScene.Watuireng`/`Epilog`, hapus save (388 EditMode test). Runtime: `AlurMalam7` (lingkaran garam, ritual terakhir, jalur Fitnah), `AlurWatuireng` (Sosok membuntuti, kokok cemani, lilin pasaran, kendi induk M7, lontar, kejaran Wiryo), `AlurEpilog` (bidikan dan kartu per ending, pesan penutup, save dihapus); semua ending ke `Scene_Epilog` (dimuat sekali), input pemain berhenti setelah ending. `Scene_Watuireng` (indeks 7) dan `Scene_Epilog` (indeks 8) baru. Build uji Windows berhasil (log: "Build Finished, Result: Success."). Menunggu cek Play Mode Fase 7. Berikutnya: rencana Fase 8 (polish dan rilis).
- **2026-11-24:** Dekor bebas (cabang `dekor-bebas`): dekor murni di enam scene pindah ke prefab `Prefabs/Dekor/Dekor_<Scene>` (`PembuatDekor`); `Dekor_Desa` kini berisi gapura (override tim dipertahankan), lampu jalan, bambu, pagar kayu, dan hutan. Tim bisa menggeser dekor di scene lalu Apply ke prefab tanpa hilang saat Bangun Ulang Semua. Dump sebelum/sesudah: posisi, komponen, dan referensi semua objek sama (menu utama mendapat 7 pagar kayu dari `Dekor_Desa`); timeline sama selain fileID; 388 EditMode test lulus. Menunggu cek Play Mode dekor bebas.
- **2026-11-28:** UI design (cabang `ui-design`): seluruh UI pindah dari uGUI ke UI Toolkit (`UiTk`, tema "Buku Bapak" di `TemaSending.uss`; font SyneMono judul, Playfair teks, Kalam tulisan tangan; `UiPabrik` dan VT323 dihapus). Kartu menunggu Spasi, dialog mengetik (`EfekKetik`), HUD bar Keadaan Ibu tanpa angka (muncul setelah sambutan Laras), inventaris bergambar, Jurnal berbentuk buku dengan gulir, menu utama + Daftar Ending + slot suara latar menu, menu jeda dan pengaturan, panel gembok/tanah/aksara/sidang bertema kertas. 400 EditMode test lulus, Bangun Ulang Semua bersih, build uji Windows berhasil ("Build Finished, Result: Success."). Menunggu cek Play Mode UI Design.
- **2026-12-02:** Finishing 1 selesai di kode (cabang `finishing-1`, tenggat diperpanjang ke 20 Des): telepon Prolog di panel dialog, monolog Prolog, Malam 1 berurutan (tas, mandi, makan, tidur, cutscene 23.00 baru, saklar), Wiryo setelah aksara, Laras dan laci Malam 2, Sosok 1,8 m, ulang paku di gudang setelah tertangkap, suara dan gagang pintu, gudang `PintuKamar`. 405 EditMode test lulus, build uji Windows berhasil ("Build Finished, Result: Success."). Catatan: Bangun Ulang Semua di mesin Windows mengubah fileID prefab Asli, scene, dan timeline tanpa perubahan isi (85 file); tidak di-commit. Menunggu cek Play Mode Finishing 1.
- **2026-12-05:** Feedback Finishing 1 + tangan selesai di kode (cabang `finishing-1`): telepon Prolog baru, nomor malam HUD, pose duduk makan, laci Malam 2, jumpscare celah gudang, Laras tetap ada, kotak paku Malam 3, tangan first person + HP kiri + hotbar dengan roda mouse (`Genggaman` Core). 415 EditMode test lulus, Bangun Ulang Semua bersih, scene/timeline/prefab hasil build di-commit bersama. Menunggu cek Play Mode (daftar di atas); build Windows belum dibuat ulang.
- **2026-12-05:** Editor-driven (cabang `editor-driven`): bangun ulang terakhir dengan ruang tengah rumah keluarga 1,5 m lebih lebar dan panjang (`PetaRumah`, sekali jalan); menu "Bangun Ulang Semua" diganti "Perbarui Aset" (hanya aset, scene tidak disentuh; `tools/perbarui-aset.sh`); semua skrip pembuat scene, rig, timeline, dan dekor dihapus. Scene kini sumber asli dan disunting tim di Unity Editor (`docs/panduan-editor.md`). 415 EditMode test lulus. Menunggu cek Play Mode Editor-Driven.
- **2026-12-07:** Finishing 2 selesai di kode (cabang `finishing-2`, 36 butir feedback `docs/testing-v1.md`, keputusan K60–K66): kartu tanpa teks (`KartuTeks.Kedip`) selain judul Prolog, Malam N, dan epilog; pikiran Raka di panel dialog (`Hud.Pikir`); petunjuk tombol kiri bawah dan HUD lebih ke tepi; hotbar 5 kotak tetap dengan tombol 1–5 dan seret di [I]; bahan ritual dan media sebagai barang, ritual dengan barang dipegang di anglo, ambil abu; tas dan mangkuk mi transparan di Malam 1; musik tegang di celah gudang, Laras menghadap Wiryo dan duduk; pintu kamar tertutup, pintu belakang rumah keluarga dan Bu Sumi, ubin barat kamar mandi; pikiran dan petunjuk Malam 4–7; Malam 4 dibuka Laras dan warga di pintu depan; makam di `Scene_Desa` (`Scene_Makam` dihapus, indeks build bergeser); Jurnal dua pembatas; sidang lewat pilihan dialog, gagal = ending Fitnah; dialog Pakde di epilog, pesan penutup dihapus; "Lanjutkan" dari awal malam setelah ending (`awal-malam.json`); `GerakTokoh` memakai Animator ber-controller sehingga kerumunan Malam 6 dan Laras Malam 6 berjalan beranimasi. Scene disunting lewat skrip sekali-jalan batchmode. 479 EditMode test lulus. Menunggu cek Play Mode Finishing 2; build Windows belum dibuat ulang.
- **2026-12-08:** Finishing 3 selesai di kode (cabang `finishing-3`, feedback `docs/testing-v2.md` butir 3–12): rumah keluarga digabung ke `Scene_Desa` (`Scene_RumahKeluarga` dihapus, indeks build bergeser), jendela dan atap pelana sederhana, `CahayaBulan` bayangan Hard, pintu depan Core `PintuDepanRumah` + `ZonaRumah` menggantikan `PintuDepanMalamN`, tamu Malam 2–4 ditemui di teras setelah E di pintu, pikiran Raka lanjut sendiri (`EfekKetik.TahanOtomatis`), latar dialog 90%, Malam 1 (Laras di kamarnya, `Raka_Duduk`, cutscene dan dialog lilin di ambang pintu kamar Ibu), kunci gudang di `LaciMejaRaka`. 495 EditMode test lulus. Menunggu cek Play Mode Finishing 3; build Windows belum dibuat ulang.
- **2026-12-09:** Finishing 4 selesai di kode (cabang `finishing-4`, feedback `docs/testing-v2.md` butir 13-33): musik menu, izin masuk kamar Laras dan Malam 3 mulai di kamar Raka, prioritas suara ketik, NavMesh dapur (ambang y 2,20), kaca bening, dialog Raka-saja maju sendiri, media keluar dari inventaris di anglo, mandi dan TV Malam 4/5 (`AktivitasRumah`), Malam 6 dibuka keributan (tanpa 21.00, `PemanggilSidang`, dan Laras berlari), kusen pintu, kerumunan mulus dengan `CrowdOfPeople`, tujuan dan aba-aba Watuireng, Kitab primbon Wiryo, Wiryo gigih (maks 3,6 m/s). 513 EditMode test lulus. Menunggu cek Play Mode Finishing 4; build Windows belum dibuat ulang.
- **2026-12-09:** Finishing 5 selesai di kode (cabang `finishing-5`, feedback `docs/testing-v2.md` 34–37): epilog teks saja bergaya telepon dengan SFX per bagian, "Ending Terbaik" (enum tetap `Sejati`), kabut luar 0,13 (desa) dan 0,14 (Watuireng) dengan kabut dalam rumah 0,06 lewat `ZonaRumah`, labirin bambu di kebun Watuireng untuk kejaran Wiryo. 514 EditMode test lulus. Digabung ke `main`. Menunggu cek Play Mode Finishing 5; build Windows belum dibuat ulang.
- **2026-12-11:** Finishing 6 selesai di kode (cabang `finishing-6`, feedback `docs/testing-v3.md` butir 1, 2, 4): musik lobby `LobbyMusic` di menu utama, telepon Prolog dengan hitam 2 detik dan dering `PanggilanTelfon` 2x, petunjuk kode lemari Bapak lewat dialog Laras (`LemariDigembok`, `GameState.LemariDicoba`, HUD Tujuan). Butir 3 dan 5 menunggu brainstorming dengan tim. 515 EditMode test lulus. Menunggu cek Play Mode Finishing 6; build Windows belum dibuat ulang.
- **2026-12-12:** Finishing 7 selesai di kode (cabang `finishing-7` dari `finishing-6`, feedback `docs/testing-v3.md` butir 3, pilihan A + G): jam berhenti di Prolog–Malam 6 dan hanya maju lewat momen cerita, momen obat (`JamGim.SaatnyaObat`) menggantikan menunggu 21.00 dan kursi tunggu, jeritan Malam 3 per 125 detik main, angka jam hanya tampil di Malam 7. 510 EditMode test lulus. Menunggu cek Play Mode Finishing 7; build Windows belum dibuat ulang.
- **2026-12-29:** Finishing 8 selesai di kode (di cabang `finishing-7`, feedback `docs/testing-v3.md` butir 6–11): volume suasana menu, intro gim, dering Prolog 1x, kabut tebal sejak jembatan, pikiran Bu Sumi tepat setelah adegan (`Hud.BuangPikiran`), pamitan ke Ibu di awal Malam 1. 510 EditMode test lulus. Menunggu cek Play Mode Finishing 8; build Windows belum dibuat ulang.
- **2026-12-29:** Desain ulang objek tahap 1 (di cabang `finishing-7`): 60 prefab `Pengganti` memakai model Blender ringan, api partikel untuk anglo, obor, dan lilin, animasi jalan anjing Pakde, ukuran dan arah obor warga dibetulkan, 15 ikon barang dibuat ulang. Scene tidak diubah. 510 EditMode test lulus. Menunggu cek Play Mode.
- **2026-12-29:** Desain ulang objek tahap 2 (di cabang `finishing-7`): 17 objek di scene, tangan pemain, dan barang di tangan memakai model baru; 1.240 batang labirin Watuireng digabung menjadi 51 objek; lantai kamar Ibu benar-benar berlubang di bawah papan. Collider lama tetap. 510 EditMode test lulus. Menunggu cek Play Mode; build Windows belum dibuat ulang.
- **2026-12-29:** Desain ulang rumah keluarga (di cabang `finishing-7`): teras, tujuh ruangan, dan pekarangan `Scene_Desa` diisi perabot dan hiasan rumah Indonesia (sekitar 87 ribu segitiga, model Blender), dinding, lantai, dan plafon berganti cat, ubin, dan triplek. Denah, collider lama, dan benda cerita tetap; jalur NavMesh dan titik bidik dibandingkan sebelum dan sesudah: tidak ada yang putus atau tertutup. 510 EditMode test lulus. Menunggu cek Play Mode; FPS belum diukur dan build Windows belum dibuat ulang.
