# Rencana: Feedback Finishing 1 + Tangan First Person

Cabang: `finishing-1`. Sumber feedback: `docs/acceptanceCriteria_finishing-1.md` bagian "Feedback dan perbaikan" (butir 1–8; butir 7 diabaikan atas izin tim). Fitur tangan: permintaan tim 5 Des 2026.

Tidak ada dokumen spec terpisah; keputusan desain ada di bagian "Keputusan" di bawah dan mengikat.

## Keputusan (dari tim, 5 Des)

- Barang yang bisa dipegang dipilih dengan **roda mouse**. Barang itu ditampilkan di **hotbar kotak-kotak di bawah tengah layar**, dan kotak yang terpilih ditandai.
- **Tangan kiri memegang HP** saat senter menyala. Tangan kanan memegang barang terpilih, atau kosong.
- Model tangan **dibuat Claude** dari bentuk dasar (pengganti gaya PSX low-poly). Nama dan kata kunci aset aslinya dicatat untuk tim.

## Global Constraints

- Ikuti `CLAUDE.md` (Konvensi Kode). Yang paling relevan untuk rencana ini:
  - Core = C# murni tanpa MonoBehaviour, ditulis dengan TDD (test di `Assets/_Project/Tests/EditMode`). Runtime = MonoBehaviour.
  - Scene dibuat skrip. Perubahan permanen masuk ke skrip pembuat (`PembuatRig`, `PembuatMalam2`, `PembuatMalam3`, `PembuatRumahKeluarga`, `PembuatAlur...`, `PembuatDataFase1`, dst.), **bukan** suntingan scene.
  - **Jangan commit** scene, prefab di `Prefabs/Asli/`, atau timeline `.playable` hasil Bangun Ulang Semua di Task 1–10. Bangun Ulang Semua di Windows mengacak fileID. Hanya Task 11 yang membangun ulang dan meng-commit hasilnya.
  - Input hanya lewat Input System, ditambahkan di `KontrolPemain` (`Keyboard.current`/`Mouse.current` tidak dipakai di skrip baru). Kursor hanya diatur `GameManager`.
  - UI hanya lewat `UiTk` (UI Toolkit), tema `Assets/_Project/UI/Resources/TemaSending.uss`. Jangan menambah canvas uGUI.
  - Adegan: jangan memakai `WaitForSeconds`. Jeda dan penantian di adegan harus bisa dilewati Spasi (`KartuTeks.Tampilkan`, `PemutarTimeline`, atau alat sejenis yang sudah ada). Jeda = `GameManager.Jeda(true/false)` berpasangan.
  - Field `static` baru di Runtime dibersihkan (`[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`).
  - Teks dialog ada di skrip pembuat data, bukan di Inspector. Monolog Raka ditampilkan sebagai notifikasi HUD (`Hud.Tampilkan`).
  - Suara baru di `Audio/SFX` dinormalisasi dengan `bash tools/normalisasi-audio.sh <file>` jika `ffmpeg` tersedia. Jika tidak tersedia, catat di laporan dan jangan gagal.
  - Bunyi yang filenya belum ada tampil sebagai teks "(Suara: ...)" lewat mekanisme `Suara` yang sudah ada.
- Utamakan solusi paling sederhana (tim mahasiswa). Jangan menambah fitur yang tidak diminta.
- Test: `bash tools/run-editmode-tests.sh` (editor Unity harus tertutup) di akhir setiap task. Semua test lulus. Jumlah awal 405.
- Commit: format `<type>: <deskripsi>` (bahasa Indonesia), **tanpa** baris `Co-Authored-By` atau atribusi Claude/Anthropic apa pun.
- Mesin kerja: Windows (Git Bash). Unity 6000.6.4f1 di `C:\Program Files\Unity\Hub\Editor\6000.6.4f1`.

---

### Task 1: Telepon Laras di Prolog (feedback 1)

Sekarang telepon tampil sebagai `PanelDialog` di atas layar hitam (`AlurProlog`, `KartuTeks.Tampilkan(..., tetapHitam)`). Alur yang diminta:

1. Layar hitam 1 detik tanpa teks.
2. Bunyi dering telepon: slot suara baru `DeringTelepon` di `Audio/SFX`. File disediakan tim nanti; sampai ada, pakai teks pengganti "(Suara: ...)" yang sudah ada.
3. Percakapan Laras dan Raka tampil sebagai **teks putih di tengah layar hitam, tanpa latar panel dialog**, dengan efek ketik (`EfekKetik`/perilaku ketik `PanelDialog`). Nama penutur tetap terbaca. E lanjut seperti dialog biasa, dan E saat mengetik menampilkan teks penuh. Isi teks percakapan tidak berubah.
4. Setelah percakapan selesai, layar hitam bertahan 2 detik, lalu adegan mobil di gapura dimulai.

Jeda 1 detik dan 2 detik harus bisa dilewati Spasi dan tidak boleh memakai `WaitForSeconds`. Layar tidak boleh terang di antara langkah-langkahnya. Cara paling sederhana yang disarankan: mode/varian tampilan `PanelDialog` (misalnya kelas USS "telepon": latar transparan, teks di tengah) dan dipakai di atas `KartuTeks` hitam. Kartu judul "Telepon dari Laras" boleh dihapus jika tidak cocok dengan alur baru (catat keputusannya di laporan).

Cek: semua test lulus. Laporan menjelaskan cara tim mengecek di Play Mode.

### Task 2: Nomor malam di HUD (feedback 2)

HUD tengah atas di bawah jam sekarang menampilkan `KalenderJawa.NamaMalam(n)` (`Hud.cs` sekitar baris 293), misalnya "Malam Rabu Wage". Tambahkan nomor malam sehingga tampil **"Malam Rabu Wage (Malam ke-1)"**. Prolog (malam 0) tetap kosong.

TDD: fungsi Core baru `KalenderJawa.JudulMalam(int malam)` dengan test (malam 1 → "Malam Rabu Wage (Malam ke-1)"; nilai lain mengikuti `NamaMalam` + " (Malam ke-N)"). `Hud` memakai fungsi itu. Jangan mengubah `NamaMalam`, karena dipakai di tempat lain (kartu).

### Task 3: Raka dan Laras duduk saat makan (feedback 3)

Di adegan makan bersama Malam 1 (`AlurMalam1`, Raka dan Laras di sofa ruang tengah dengan dua mangkuk), tokoh tampak aneh dan tidak duduk di sofa. Buat mereka terlihat **duduk di dudukan sofa**: pinggul di atas dudukan, paha mendatar, betis turun, menghadap ke depan sofa.

Tokoh memakai model PSX `tokoh-dasar` dengan animator idle/jalan (`PembuatPengganti.Tokoh.cs`). Pilih solusi paling sederhana, misalnya komponen Runtime kecil yang memutar tulang paha/lutut ke pose duduk saat dinyalakan (di `LateUpdate`, setelah animator) dan dipasang pembuat pada tokoh adegan makan. Posisi dan arah tokoh disesuaikan dengan sofa yang sebenarnya (sofa ada di `PembuatRumahKeluarga`; posisinya dipindah dari edit manual tim). Jika Raka juga tampil sebagai tokoh di adegan ini, perlakukan sama. Perubahan masuk skrip pembuat.

### Task 4: Periksa laci (feedback 4)

Masalah: kunci gudang Malam 2 ada di laci (`PembuatMalam2.Laci`, komponen `LaciPeriksa`), tetapi di Play Mode **tidak ada laci yang bisa di-E**. Selidiki dulu penyebabnya, misalnya collider `Logika` tertutup collider prefab dekor/lemari/perabot, posisi tidak cocok dengan perabot setelah edit manual tim, atau `BisaDiinteraksi`/`AktifDiMalam` salah. Perbaiki akar masalahnya.

Lalu ubah aturannya:
- **Setiap meja/perabot berlaci** di rumah keluarga (bufet TV, nakas kamar Ibu, lemari Bapak, nakas/laci kamar Laras, meja/laci kamar Raka, dan perabot berlaci lain yang jelas terlihat) punya interaksi **"Periksa laci"** selama Malam 2.
- Laci kosong: monolog HUD Raka bernada "Yang ini kosong." (boleh divariasikan per laci, singkat).
- Laci berisi kunci gudang: monolog "Wah, akhirnya ketemu! Kunci gudang..." (teks lengkap boleh menyebut label GUDANG), lalu kunci masuk inventaris.
- Laci hanya bisa diperiksa sekali (perilaku sekarang dipertahankan). Laci kunci tidak bisa diperiksa lagi setelah kunci dimiliki.

Collider laci harus bisa dibidik dari posisi berdiri wajar (raycast E memakai `QueryTriggerInteraction.Ignore`, jadi collider bukan trigger) dan tidak tertutup collider lain. Jangan menambah laci ke prefab dekor. Laci adalah benda cerita dan tetap ada di skrip pembuat.

### Task 5: SFX jumpscare di celah gudang (feedback 5)

File `Assets/_Project/Audio/SFX/JumpscareSFX.mp3` (dan `.meta`) sudah ada tetapi belum di-commit. Putar suara itu di cutscene Malam 2 saat sosok lewat di celah jendela/dinding gudang (adegan celah gudang di `AlurMalam2`/timeline celah, yang sekarang sudah memutar stinger saat sosok di depan celah). Ganti stinger momen itu dengan `JumpscareSFX`, atau tambahkan jika stinger dipakai bersama tempat lain. Normalisasi file dengan `tools/normalisasi-audio.sh` jika ffmpeg ada. Commit file audio beserta `.meta`.

### Task 6: Laras tetap ada setelah ditenangkan (feedback 6)

Malam 2: setelah tujuan TenangkanLaras (Raka menghampiri Laras di kamarnya), tokoh Laras hilang. Seharusnya Laras **tetap ada di kamarnya** (beristirahat, misalnya berbaring/duduk di ranjang atau berdiri di tempat yang sama) sampai cerita memindahkannya. Selidiki di `AlurMalam2` dan `PembuatMalam2` apa yang mematikan Laras, lalu perbaiki. Laras tidak boleh menghalangi sekuens bersembunyi (Sosok berpatroli, tempat sembunyi). Laras tetap bisa dimuat dengan benar setelah save/tertangkap (checkpoint di kamar Laras). Jika Laras perlu terlihat beristirahat, boleh memakai pose duduk dari Task 3 jika sudah ada.

### Task 7: Paku Malam 3 tepat sasaran (feedback 8)

Di saka, prompt yang muncul tidak cocok dengan paku yang dibidik (hari berbeda), dan kadang paku yang dibidik tidak berprompt sama sekali. Penyebab yang mungkin: collider tujuh paku (`PembuatMalam3.SakaDanPaku`, ukuran 0.12×0.1×0.22, jarak antar paku) saling tumpang tindih atau tidak sejajar dengan visualnya, atau collider `KetukSaka`/saka menutupinya. Perbaiki agar:
- Setiap paku punya collider yang **tidak tumpang tindih** dengan paku lain, berada tepat di visual pakunya, dan menonjol sedikit di depan permukaan saka.
- Membidik visual paku mana pun dari depan saka (jarak berdiri wajar, 1–2 m) selalu memunculkan prompt paku itu.
- `KetukSaka` tidak mencuri raycast dari paku setelah paku muncul.

Jika ukuran/jarak bisa dihitung, tambahkan assert/self-check sederhana di pembuat (misalnya `Debug.Assert` bahwa kotak paku tidak tumpang tindih), atau test EditMode jika logikanya bisa dipisah ke Core.

### Task 8: Core `Genggaman` (TDD)

Kelas Core baru `Genggaman` (C# murni) untuk aturan barang yang dipegang tangan kanan. Statusnya hanya di Runtime, tidak disimpan di `GameState`/save.

- Daftar barang yang **bisa dipegang** (whitelist konstanta di Core): `Linggis`, `Tang`, `Pacul`, `Galah`, `Pengait`, `TaliTambang`, `KunciGudang`, `KunciLaci`, `TehHangat`, `SisaMakanan`. Barang lain (obat, buku harian, map, tangga) tidak masuk hotbar.
- `Slot(GameState s)`: daftar barang yang bisa dipegang dan dimiliki, berurutan sesuai urutan dimiliki (`s.Barang`).
- Pilihan sekarang: indeks atau id barang, atau "tangan kosong". `Gulir(GameState s, int arah)` berpindah ke slot berikutnya/sebelumnya dan **berputar** melewati "tangan kosong" (kosong → barang 1 → ... → barang n → kosong).
- `BarangBaru(GameState s, string id)`: jika id bisa dipegang, langsung dipilih (memegang barang yang baru diambil).
- Jika barang terpilih tidak lagi dimiliki (misalnya `Inventaris.Hapus` tang setelah tertangkap Malam 3), pilihan kembali ke tangan kosong.
- Properti `Dipegang` (id atau null).

Test EditMode mencakup: urutan slot, gulir maju/mundur dengan putaran, barang baru dipilih, barang tak bisa dipegang diabaikan, barang hilang jatuh ke kosong, inventaris kosong (gulir tetap di kosong).

### Task 9: Tangan first person + HP kiri + barang di tangan

Tampilkan tangan Raka di kamera pemain seperti gim first person:

- **Pembuat** (editor, misalnya `PembuatTangan` atau bagian dari `PembuatRig`) membuat model tangan pengganti low-poly gaya PSX dari bentuk dasar: pergelangan/lengan bawah, telapak, jari sederhana, warna kulit sawo matang, dan lengan baju gelap. Hasilnya prefab di `Prefabs/Pengganti/` (aturan aset pengganti: skrip tidak menimpa file yang sudah ada). Ada tangan kanan dan tangan kiri.
- **Barang di tangan kanan**: setiap barang yang bisa dipegang (Task 8) punya visual kecil di genggaman. Pakai ulang prefab barang yang sama dengan `PembuatIkonBarang` (Asli, selain itu Pengganti) jika ada dan ukurannya bisa diskalakan wajar. Selain itu buat bentuk dasar sederhana (seperti yang dilakukan `PembuatIkonBarang` untuk barang tanpa prefab). Visual barang adalah dekorasi: tanpa collider dan tanpa bayangan (cast shadows off).
- **HP di tangan kiri**: tangan kiri memegang HP (balok tipis dengan layar) dan hanya tampil saat senter menyala. Cahaya senter tetap memakai `Light` yang sekarang (`SenterHP`); jangan mengubah deteksi senter oleh Sosok.
- **Runtime** `TanganPemain` (MonoBehaviour di bawah kamera pemain): menerapkan `Genggaman` (Task 8) ke visual, berayun halus saat berjalan/berlari (bob dari `PemainGerak.GerakSekarang`), dan **tersembunyi** saat `GameManager.Sinematik`, saat bersembunyi (`PemainGerak.Bersembunyi`), setelah `State.Ending`, dan di scene tanpa pemain. Memanggil `BarangBaru` saat `Perubahan.Barang` diumumkan.
- Tangan berada sekitar 0,3–0,5 m di depan kamera (near clip 0,05) dan di bawah tengah layar, tidak menutupi titik bidik. Tanpa kamera overlay (shortcut: tangan bisa menembus dinding saat menempel dinding; tambahkan kamera overlay hanya jika tim keberatan), dan beri komentar `shortcut:` di kode.
- Visual tangan **tidak boleh** mengganggu raycast E/Q (tanpa collider). Efek layar PSX tetap berlaku seperti benda lain.
- Dipasang `PembuatRig` sehingga ada di semua scene gameplay.

Catat di `docs/aset/` (file aset fase berikutnya yang sudah ada atau baru, misalnya `docs/aset/tangan-first-person.md`): nama, kata kunci Inggris dan Indonesia ("first person arms", "FPS hands low poly", "tangan first person"), sumber yang disarankan, dan spesifikasi singkat untuk model tangan asli.

### Task 10: Hotbar dan roda mouse

- `KontrolPemain`: aksi baru `Gulir` (`<Mouse>/scroll/y`, Value) didaftarkan ke `Semua()`.
- `TanganPemain` (atau komponen yang sama dengan Task 9) memanggil `Genggaman.Gulir` saat roda diputar, tidak saat `Dijeda`/`Sinematik`/bersembunyi. Satu notch = satu slot.
- **Hotbar** UI Toolkit di bawah tengah layar (bagian `Hud` atau panel kecil baru, lewat `UiTk`): satu kotak per slot, yaitu kotak "tangan kosong" lalu setiap barang yang bisa dipegang dan dimiliki, berisi ikon barang (ikon yang sama dengan `PanelInventaris`, `Art/UI/Ikon`). Kotak terpilih ditandai dengan warna aksen tema (karat/merah darah sesuai `TemaSending.uss`). Gaya kertas/tema konsisten. Hotbar tersembunyi saat HUD bermain tersembunyi (adegan/kartu/dialog), saat tidak ada barang yang bisa dipegang, dan di menu.
- Hotbar tidak menabrak HUD lain (senter kanan bawah, notifikasi kiri bawah, prompt interaksi).

### Task 11: Bangun ulang, test penuh, dokumentasi

1. Jalankan `bash tools/bangun-semua.sh` (Bangun Ulang Semua). Perbaiki error pembuat jika ada. Pastikan Console batchmode tanpa error merah dari pembuat baru.
2. `bash tools/run-editmode-tests.sh`: semua lulus.
3. Commit scene, `Assets/_Project/Timeline/*.playable`, `Prefabs/Asli/`, `Prefabs/Pengganti/` baru, dan mesh baru di `Art/Models/Kubus/` yang berubah karena task-task ini (bersama, jangan revert salah satunya saja, sesuai `CLAUDE.md`).
4. `CLAUDE.md`: tambahkan di "Keputusan yang Sudah Disepakati" ringkasan singkat (tangan/hotbar/`Genggaman`, telepon Prolog baru, laci Malam 2), tambahkan "Daftar Cek Play Mode Feedback Finishing 1 + Tangan" (butir bernomor untuk setiap task 1–10), dan satu baris Log Progres bertanggal 2026-12-05.
5. `docs/acceptanceCriteria_finishing-1.md`: di bawah setiap butir feedback 1–8, tambahkan status singkat ("Sudah diperbaiki, cek ulang" atau "Diabaikan (butir 7)").
6. Jangan commit `docs/~$...docx`, folder `Prototyping/`, atau `.superpowers/`.
