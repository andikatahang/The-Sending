Acceptance Criteria: testing main setelah merge finishing-1 dan editor-driven (6 Des 2026)

Formulir ini menggabungkan tiga daftar cek yang belum dites. Rincian setiap butir ada di `CLAUDE.md`, di bagian "Daftar Cek Play Mode Finishing 1", "Feedback Finishing 1 + Tangan", dan "Editor-Driven".

Cara isi:
- Kolom Hasil diisi OK, Gagal, atau Lewati.
- Jika Gagal, tulis di Catatan apa yang terlihat. Kalau ada, sertakan screenshot atau jam gim.

Prasyarat: pull `main`, lalu buka editor. "Bangun Ulang Semua" sudah tidak ada dan tidak perlu dijalankan. Tombol uji:
- F5: menyimpan checkpoint.
- F6: memajukan jam 30 menit.
- F9: membuat Raka tertangkap.
- Spasi: melewati kartu atau adegan.

Penguji: ____________  Tanggal: ____________  Mesin: Mac / Windows

## Apa yang diubah

**Finishing 1 (cabang `finishing-1`, 1–2 Des)**
- Prolog: telepon Laras tampil sebagai dialog di atas layar hitam. Ada monolog Raka di sepanjang jalan desa.
- Malam 1: aktivitas berurutan (taruh tas, mandi, makan bersama, buka lemari, tidur), cutscene 23.00 yang baru, lalu saklar listrik dan foto paku. Jam tertahan di 23.00 sampai Raka tidur.
- Malam 2: Mbah Wiryo datang tepat setelah aksara selesai dibaca. Raka menenangkan Laras, lalu kunci gudang dicari di laci.
- Malam 3: tertangkap setelah salah mencabut paku membuat Raka mulai lagi di gudang. Semua paku tertancap lagi dan tang kembali ke rak.
- Sosok setinggi 1,8 m di semua scene. Pintu kamar dan gudang punya daun pintu yang bisa dibuka-tutup, dengan suara buka dan tutup yang berbeda.

**Feedback Finishing 1 + tangan (5 Des)**
- Telepon Prolog baru: layar hitam 1 detik, dering, teks putih di tengah tanpa kotak dialog, lalu layar hitam 2 detik.
- Petunjuk "[E] lanjut" di telepon kini berada di pojok kanan bawah layar, tidak lagi di tengah bawah (perbaikan 6 Des).
- Nama malam di bawah jam, misalnya "Malam Rabu Wage (Malam ke-1)".
- Raka dan Laras duduk di sofa saat makan bersama.
- "Periksa laci" ada di 8 perabot. Laci kosong memunculkan monolog, dan laci lemari Bapak memberi kunci gudang.
- Suara jumpscare saat sosok lewat di celah gudang.
- Laras tetap ada di kamarnya setelah ditenangkan.
- Kotak interaksi paku Malam 3 dilebarkan supaya paku yang dibidik cocok dengan hari ukirannya.
- Tangan first person:
  - Tangan kanan memegang barang yang dipilih.
  - Tangan kiri memegang HP saat senter menyala.
  - Hotbar di bawah tengah layar, dan roda mouse mengganti barang.

**Editor-driven (cabang `editor-driven`, 5 Des)**
- Ruang tengah rumah keluarga sekitar 1,5 m lebih lebar dan lebih panjang. Kamar, pintu, perabot, dan benda cerita ikut bergeser.
- Scene kini disunting langsung di Unity Editor, dan perubahan tidak hilang lagi. Panduannya ada di `docs/panduan-editor.md`.
- Menu "Bangun Ulang Semua" diganti "Perbarui Aset". Menu ini hanya memperbarui aset (teks dialog, ikon, prefab pengganti) dan tidak menyentuh scene.
- Folder dirapikan: paket unduhan dipindah ke `Assets/_Project/Art/ThirdParty/` dan `Assets/_Project/Audio/ThirdParty/`, dan sisa template Unity dihapus. Root `Assets/` kini hanya berisi `_Project`, `Settings`, dan `InputSystem_Actions`.

**HUD dan dialog simpel (6 Des)**
- Dialog: teks putih "**Nama:** ucapan" di atas kotak hitam 50% di bawah layar, tanpa bingkai dan label kertas. Telepon Prolog juga memakai format "Nama: ucapan".
- HUD: semua teks putih satu font, tanpa kertas dan tulisan tangan. Tujuan berupa teks "Tujuan: ..." di kanan atas, bar Keadaan Ibu dan senter berupa garis tipis, prompt "[E] ..." berupa teks biasa, notifikasi dan hotbar berlatar hitam 50%, dan barang terpilih di hotbar berbingkai putih.
- Preview yang disetujui: https://claude.ai/artifact/Wpb6DqpBTGZSjkSNYs8eG7

## Prolog

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 1 | "Mulai Baru": layar hitam 1 detik, dering (atau teks "(Suara: ...)"), lalu dialog telepon putih di tengah tanpa kotak, diketik. E menampilkan penuh, E lagi lanjut | | |
| 2 | "[E] lanjut >" di pojok kanan bawah layar (bukan tengah bawah); teks telepon tidak terlalu mepet ke tepi | | |
| 3 | Setelah telepon: hitam 2 detik, lalu adegan mobil. Dialog lain (sopir dan seterusnya) tetap memakai kotak dialog | | |
| 4 | Monolog di jalan desa muncul sekali per zona dan berurutan; dua monolog muncul setelah adegan jendela Bu Sumi | | |
| 5 | Sambutan Laras, Bidan Wulan, dan kamar Ibu berjalan; bar Keadaan Ibu muncul setelah sambutan Laras | | |
| 6 | Nama malam di bawah jam ("Malam Rabu Wage (Malam ke-1)") tidak terpotong dan tidak tampil di Prolog | | |

## Malam 1

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 7 | Tujuan berurutan: tas, mandi, makan, lemari, tidur; benda bisa dibidik | | |
| 8 | Makan: Raka dan Laras duduk di sofa (tidak tenggelam, tidak melayang, menghadap benar), lalu dialog makan | | |
| 9 | Obat 21.00 bisa diberikan; jam tertahan di 23.00 sebelum tidur; tidur lalu kartu | | |
| 10 | Terbangun; cutscene di ambang pintu kamar Ibu; lampu padam, lalu langkah di atap | | |
| 11 | Saklar listrik menyalakan lampu; foto paku masuk Papan Bukti sekali saja | | |
| 12 | Dialog penutup, kursi tunggu, lalu kartu Malam 2 | | |
| 13 | Save tengah Malam 1 (F5) lalu Lanjutkan: tidak macet, tujuan benar, cutscene tidak terulang | | |

## Malam 2

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 14 | "Periksa laci" di 8 perabot (dari atas atau depan, jarak < 2,2 m); laci kosong = monolog, tidak bisa diulang; laci lemari Bapak memberi kunci gudang | | |
| 15 | Pintu gudang terkunci tanpa kunci, bisa dibuka dan ditutup dengan kunci | | |
| 16 | Masuk gudang: sosok lewat celah dan jumpscare terdengar sekali (catat apakah tetap terdengar saat adegan dilewati dengan Spasi) | | |
| 17 | Wiryo datang tepat setelah aksara selesai; kutipan Wiryo persis | | |
| 18 | Setelah ditenangkan, Laras tetap ada di kamarnya (juga setelah F9 lalu muat ulang) | | |
| 19 | Sekuens bersembunyi: Sosok setinggi 1,8 m, berpatroli tanpa macet (juga di ruang tengah yang lebih besar) | | |

## Malam 3

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 20 | Pakde, kutipan persis, jembatan cerita dan hari Jawa | | |
| 21 | Bidik setiap paku dari 1–2 m dan dari sudut miring: prompt cocok dengan hari ukiran, tidak ada paku tanpa interaksi | | |
| 22 | Tertangkap setelah salah mencabut paku: muncul di gudang, semua paku tertancap lagi, tang kembali ke rak | | |
| 23 | Ritual dapur (anglo, garam, kelor, korek, bambu) bisa dibidik dan bekerja | | |

## Tangan dan hotbar

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 24 | Tangan kanan terlihat di kanan bawah; jalan mengayun pelan, lari lebih lebar | | |
| 25 | F menyalakan HP di tangan kiri, dan HP hilang saat senter mati; Sosok tetap bereaksi pada senter | | |
| 26 | Roda mouse mengganti barang di hotbar; kotak terpilih berbingkai merah; barang baru otomatis terpilih | | |
| 27 | Ukuran dan arah barang di tangan wajar (tang, linggis, pacul, galah, tali, kunci) | | |
| 28 | Tangan hilang saat cutscene, bersembunyi, dan ending; hotbar hilang saat dialog, kartu, Jurnal, inventaris, dan menu jeda | | |

## Rumah keluarga setelah diperbesar

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 29 | Ruang tengah lebih luas; dinding, lantai, dan plafon tanpa celah; semua pintu pas; saka dan ukiran blandar utuh | | |
| 30 | Malam 4: naik plafon dapur, sumur, dan kejaran bekerja; pagar pekarangan tidak berlubang | | |
| 31 | Malam 5–7: pacul dan pohon asem, pintu Laras, kerasukan Malam 6, lingkaran garam dan ritual terakhir Malam 7 | | |
| 32 | Catat yang perlu ditata ulang: TV/laci terlalu jauh dari sofa, letak lampu kamar Raka dan kamar mandi, bidikan kamera adegan | | |

## Pintu dan suara

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 33 | Gagang pintu di sisi berlawanan engsel; pintu pas dengan celahnya; dapur tanpa daun pintu | | |
| 34 | Suara pintu buka dan tutup berbeda; kenyaringan pas | | |
| 35 | Sosok dan anjing bisa membuka pintu; pintu terkunci menampilkan pesan | | |

## Editor-driven

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 36 | Menu The Sending tidak lagi berisi "Bangun Ulang Semua" atau "Buat Scene ..."; ada "Perbarui Aset" | | |
| 37 | Jalankan Perbarui Aset: tidak ada error merah, dan `git status` tidak menampilkan file di `Scenes/`, `Timeline/`, atau `Prefabs/Dekor/` | | |
| 38 | Geser satu perabot di `Scene_RumahKeluarga`, lalu Save, tutup, dan buka lagi editornya: perabot tetap di posisi baru. Jalankan Perbarui Aset: posisinya tetap | | |
| 39 | Ubah satu baris teks di `PembuatDataFase1`, Perbarui Aset, Play: teks baru tampil, dialog tidak kosong | | |
| 40 | Ubah Scale satu balok dinding: tekstur tidak melar, file mesh baru muncul di `Art/Models/Kubus` | | |
| 41 | Folder: root `Assets/` hanya `_Project`, `Settings`, `InputSystem_Actions`; tidak ada model atau tekstur merah muda (hilang) di scene mana pun | | |

## HUD dan dialog simpel

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 46 | Dialog (sopir, Laras, dan lainnya): "Nama: ucapan" putih di atas kotak hitam 50%, terbaca di latar terang dan gelap; terjemahan miring di bawahnya; pilihan 1–4 terbaca | | |
| 47 | Telepon Prolog: "Laras: ..." putih di tengah tanpa latar, "[E] lanjut" di pojok kanan bawah | | |
| 48 | HUD: Keadaan Ibu dan hitung mundur (kiri atas), jam dan nama malam (tengah atas), "Tujuan: ..." (kanan atas, tujuan panjang terbungkus tanpa keluar layar), senter (kanan bawah) | | |
| 49 | Prompt "[E] ..." terbaca di tengah; saat bersembunyi "[E] Keluar [Spasi] Tahan napas"; kerekan Malam 4 "[Tahan E] menarik kerekan" | | |
| 50 | Notifikasi dan hotbar berlatar hitam 50%; barang terpilih berbingkai putih | | |

## Regresi

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 42 | Prolog sampai Malam 7 dan epilog masih berjalan; Spasi melewati cutscene dan kartu; Esc tidak membuka menu jeda saat dialog atau kartu | | |
| 43 | Tidak ada error merah di Console di semua scene; gaya PSX sama | | |
| 44 | Menekan Spasi cepat berulang tidak membuat gim terjeda atau kursor lepas | | |
| 45 | Waktu main Malam 1 (menit nyata), aktivitas membosankan atau tidak | | |

## Feedback dan perbaikan

Tulis bernomor: apa yang ingin diubah dan di mana.

1.

## Suntingan teks

| Tempat (adegan/tokoh) | Teks sekarang | Usulan |
|---|---|---|
| | | |

## Posisi objek yang perlu digeser

Sejak editor-driven, objek boleh digeser langsung di editor (lihat `docs/panduan-editor.md`). Catat di sini objek yang belum sempat digeser.

| Objek | Scene | Masalah (tertutup dekor, melayang, sulit dibidik) |
|---|---|---|
| | | |
