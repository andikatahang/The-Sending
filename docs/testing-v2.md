Testing v2: alur cerita (game story line), tampilan HUD, dan cek ulang feedback v1

Dokumen ini formulir tes tim untuk Finishing 2. Bagian A menguji alur cerita dari "Mulai Baru" sampai keempat ending. Bagian B menguji tampilan HUD dan panel. Bagian C mengecek ulang 36 feedback dari `docs/testing-v1.md` (nomor sama). Rincian aturan setiap malam ada di `CLAUDE.md` dan `docs/TheSending_FullGameStory.md`.

Cara isi:
- Kolom Hasil diisi OK, Gagal, atau Lewati.
- Jika Gagal, tulis di Catatan apa yang terlihat, jam gim, dan screenshot bila ada.

Prasyarat: pull cabang `finishing-2`, buka editor, buka `Assets/_Project/Scenes/Scene_MainMenu.unity`, tekan Play. Tombol uji (editor dan development build):
- F5: simpan checkpoint. Pakai sebelum setiap percabangan supaya cabang lain bisa diuji lewat "Lanjutkan".
- F6: jam gim +30 menit.
- F9: Raka tertangkap.
- Spasi: melewati kartu bertulisan dan cutscene.

Bunyi yang filenya belum ada tampil sebagai teks "(Suara: ...)" di HUD; itu dihitung lolos. Suara tokoh ditunda: semua percakapan teks.

Yang berubah sejak v1, supaya tidak dianggap salah:
- Kartu bertulisan hanya judul Prolog, kartu Malam N, dan epilog. Jeda lain (mandi, makan, tidur, kursi tunggu, tertangkap, pindah tempat) = layar hitam 2 detik tanpa teks dan tanpa Spasi.
- Pikiran Raka tampil di panel dialog (nama Raka, lanjut dengan E). Saat Sosok mengejar, pikiran tampil sebagai notifikasi.
- Hotbar 5 kotak tetap: 1 = tangan kosong, 2–5 = barang. Barang yang tidak muat bisa diseret dari panel [I] ke kotak 2–5.
- Ritual dikerjakan dengan memegang barang di hotbar lalu E di anglo.
- Makam ada di dalam desa (tanpa pindah scene). Sidang gagal langsung ending Fitnah, tanpa Malam 7.
- Jurnal hanya Papan Bukti dan Buku Harian.
- Setelah ending (Daftar Ending belum 4/4), "Lanjutkan" mulai dari awal malam tempat ending terjadi.

Penguji: ____________  Tanggal: ____________  Mesin: Mac / Windows

# A. Alur cerita

## Prolog

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 1 | "Mulai Baru": layar hitam 1 detik, dering, telepon Laras teks putih di tengah, hitam 2 detik, lalu adegan mobil | | |
| 2 | Kartu judul Prolog (Spasi lanjut); jalan desa: pikiran Raka sekali per zona, kabut menebal setelah jembatan, azan sekali | | |
| 3 | Adegan jendela Bu Sumi (siluet, tirai menutup) sekali, lalu dua pikiran Raka | | |
| 4 | Pintu rumah "Masuk rumah": sambutan Laras, Bidan Wulan di ambang kamar Ibu (pintunya terbuka), barang baru, kamar Ibu, kartu "Malam 1: Paku Pertama" | | |

## Malam 1: Paku Pertama

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 5 | Taruh tas di tas transparan kamar Raka; mandi (layar hitam 2 detik) | | |
| 6 | Masak mi (layar hitam), bawa dua mangkuk satu per satu ke mangkuk transparan di meja ruang tengah; makan bersama Laras (layar hitam) | | |
| 7 | Bereskan dua mangkuk satu per satu ke meja dapur dekat kompor; buka lemari Bapak (kode gembok, Halaman 1 dan 2) | | |
| 8 | Obat 21.00 (Kondisi +2); teguran Laras 22.00 bila obat lewat; jam tertahan di 23.00 sampai Raka tidur (layar hitam) | | |
| 9 | Terbangun oleh teriakan Laras, cutscene di kamar Ibu (darah, paku), lampu padam lalu langkah di atap; Laras "aku nyalakan lilin saja" | | |
| 10 | Saklar listrik menyalakan lampu; foto paku (Q) masuk Papan Bukti sekali; dialog penutup, kursi tunggu, kartu Malam 2 | | |

## Malam 2: Boneka di Bawah Lantai

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 11 | Laci (8 perabot), kunci gudang di laci Bapak; gudang terbuka, sosok lewat celah dengan musik tegang | | |
| 12 | Linggis, papan lantai, boneka (M1), panel aksara; hasil "Selasa Kliwon" dan HUD "5 malam lagi" | | |
| 13 | Mbah Wiryo datang segera, Laras menghadap Wiryo; kutipan "Barang begini jangan disimpan di rumah, Le..." persis; Serahkan (Kondisi −8) atau Simpan | | |
| 14 | Tenangkan Laras (layar hitam, Laras duduk di ranjangnya), lalu sekuens bersembunyi (lemari, kolong, karung, tahan napas); tertangkap = layar hitam, muat ulang di kamar Laras, Kondisi −5 | | |
| 15 | Sampai kamar Raka: Sosok hilang, kartu Malam 3 | | |

## Malam 3: Tujuh Paku di Saka

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 16 | Pakde datang; kutipan "Kamu itu masih anak kecil, Le..." persis; K4 masuk Papan Bukti | | |
| 17 | Kotak sepatu (Halaman 3, B1, pikiran Raka di panel dialog), jeritan Ibu tiap jam, kompas ke saka timur laut, ketuk saka | | |
| 18 | Tang dan Halaman 4 di gudang; paku urutan Jumat, Sabtu, Minggu, Senin, Selasa, Rabu, Kamis | | |
| 19 | Salah cabut: Kondisi −5, Sosok muncul; tertangkap = layar hitam, mulai lagi di gudang, paku tertancap lagi, tang di rak | | |
| 20 | Desa malam, rumah Bu Sumi: minta maaf / menuduh / menawarkan bantuan; pilihan 3: pintu belakang dapur bisa dibuka, sumur terjangkau | | |
| 21 | Bahan ritual masuk hotbar (mengganti kunci gudang lalu linggis bila penuh). Pegang media, E anglo; lalu garam, daun kelor, korek (api menyala), bambu. Salah urutan = gagal, ulang. Barang yang tidak muat diseret dari [I] | | |
| 22 | E anglo "Ambil abu"; pintu belakang dapur (terbuka mulai Malam 3) ke pekarangan; pegang abu, E di tanah: media dinetralkan, Kondisi +8, bambu kembali ke kotaknya | | |
| 23 | Obat lalu kartu Malam 4 | | |

## Malam 4: Rambut di Dasar Sumur

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 24 | Dibuka dialog Laras di ruang tengah (air sumur bau, Ibu muntah, pinjam tali di pos ronda), lalu pikiran Raka | | |
| 25 | Pos ronda: K1, K2, bela atau diam; dapat tali dan pengait | | |
| 26 | Kerekan sumur sampai M3; bungkusan jatuh hanya di zona merah | | |
| 27 | Kejaran Sosok, lolos lewat pintu belakang dapur; ketukan, kamera dari dalam lewat pintu depan: dua warga di emper menuduh (kutipan "Lho, itu rambut Mbok Sumi!..." persis, K3); tertangkap = ulang di sumur | | |
| 28 | Opsional: Halaman 5 di kalender, tangga kayu, plafon dan telur cemani (M4), B2 di pos ronda | | |
| 29 | Obat lalu kartu Malam 5 | | |

## Malam 5: Tanah Merah

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 30 | Pikiran Raka menyebut kompas dan pacul; pacul di pohon asem (M5), galah di kain kafan (M6, opsional) | | |
| 31 | Gerbang makam di ujung utara jalan desa terbuka setelah gali kendi (tanpa layar hitam); tiga sampel "Tidak cocok.", Pak Lasno "Lemah abang ngene iki dudu soko kene, Mas..." persis, B3 | | |
| 32 | Laras: lembut = B4 dan Halaman 6; keras = mengunci diri, teh membuka lagi | | |
| 33 | Bu Sumi (Kepercayaan ≥ 2): B5, B7, Halaman 7 | | |
| 34 | Rumah Pakde (opsional): anjing, sisa makanan, kunci di pot teras, kuitansi B6 | | |
| 35 | Obat lalu kartu Malam 6 | | |

## Malam 6: Obor

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 36 | Kerasukan Ibu di awal malam; hitung mundur "Warga berkumpul pukul 21.00" | | |
| 37 | Pukul 21.00 (dari rumah, desa, atau rumah Pakde): Laras berlari masuk (beranimasi) lalu sidang di depan rumah Bu Sumi; kerumunan berjalan beranimasi | | |
| 38 | Sidang tiga tuduhan lewat pilihan dialog 1–4 ("Tunjukkan: ...", "Ikut menuduh" di tuduhan 1, "Diam saja"); urutan pilihan tidak selalu sama | | |
| 39 | Berhasil (≥ 2 benar): obor padam, kutipan Pak Joko persis, Bu Sumi bergabung, kartu Malam 7 | | |
| 40 | Gagal / Diam / Ikut menuduh: api di rumah Bu Sumi, "Aku ora salah..." persis, puing, lalu langsung epilog **Fitnah** | | |

## Malam 7 dan ending

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 41 | Lingkaran garam bersama Bu Sumi dan Laras, obat otomatis 21.00 ("Laras memberi Ibu obat") | | |
| 42 | Watuireng: Sosok membuntuti, kokok cemani (jam +5), lilin Kliwon, Legi, Pahing, Pon, Wage (salah = jam +15), M7, B8, Halaman 8 | | |
| 43 | Lontar Lapor: kejaran Wiryo, lolos di gerbang kebun, ritual terakhir di rumah, epilog **Sejati** | | |
| 44 | Lontar Balas: kejaran, lolos, epilog **Balas Dendam** | | |
| 45 | Waktu habis 00.00 (atau Kondisi 0 di malam mana pun): epilog **Terlambat** | | |
| 46 | Epilog Fitnah: teks pertama "Ibu meninggal malam itu juga...", Pakde bicara bergaya telepon Prolog ("Sudah, Le. Ikhlaskan. Urusan tanah biar Pakde yang bantu." persis), terbaca di atas pemakaman | | |
| 47 | Semua epilog: tanpa kartu "Kepercayaan boleh dihormati..." dan tanpa kartu "Pesan"; kembali ke menu; Daftar Ending terisi | | |

## Save dan pengulangan

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 48 | F5 di tengah tiap malam, keluar, "Lanjutkan": scene, tujuan, inventaris, hotbar, dan bukti benar; cutscene tidak terulang | | |
| 49 | Pergantian malam: Kondisi Ibu −12, hitung mundur Selasa Kliwon berkurang satu | | |
| 50 | Tertangkap (F9) saat dikejar: layar hitam tanpa teks, Kondisi −5, penalti tetap setelah Stop lalu Play dan "Lanjutkan" | | |
| 51 | Setelah ending (Daftar Ending belum 4/4): menu punya "Lanjutkan" yang mulai dari awal malam ending itu (Fitnah = awal Malam 6; ending Malam 7 = awal Malam 7; Terlambat karena Kondisi 0 = awal malam itu, Kondisi minimal 25). F5 di tengah malam tidak menggeser titik itu | | |
| 52 | Setelah 4/4 ending: tidak ada "Lanjutkan". "Mulai Baru" menghapus save | | |
| 53 | Save lama (sebelum Finishing 2) di Malam 1, 3, dan 7: "Lanjutkan" tidak macet, hotbar terisi dari inventaris | | |

# B. Tampilan HUD

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 54 | HUD dekat tepi layar (sekitar 24 px): Keadaan Ibu dan hitung mundur kiri atas, jam dan nama malam tengah atas, tujuan kanan atas, senter dan kompas kanan bawah; tidak terpotong | | |
| 55 | Kiri bawah: tiga baris petunjuk tombol kecil selama bermain; notifikasi tampil di atasnya, tidak bertumpuk, hilang sendiri | | |
| 56 | Pikiran Raka di panel dialog (nama Raka, efek ketik, E lanjut); Raka tetap bisa berjalan WASD selama pikiran tampil, E tidak memicu benda di depannya; saat dikejar jadi notifikasi | | |
| 56a | Setiap teks yang diketik (dialog, pikiran, telepon Prolog) berbunyi ketik pelan (FastTyping), berhenti saat teks penuh atau E ditekan | | |
| 57 | Hotbar 5 kotak bawah tengah, nomor 1–5, kotak 1 bergambar tangan; tombol 1–5 memilih, bingkai putih; roda mouse juga menggulir | | |
| 58 | Hotbar penuh: notifikasi "Kotak barang penuh. Buka [I] lalu seret ... ke kotak 2-5."; seret di [I] bekerja; menjawab pilihan dialog dengan angka tidak mengganti barang | | |
| 59 | Tangan kanan memegang barang terpilih (ukuran wajar: mangkuk, garam, kelor, korek, bambu, abu, media); HP di tangan kiri saat senter menyala | | |
| 60 | Dialog: nama dan ucapan di kotak bawah, efek ketik, terjemahan miring, pilihan 1–4 terbaca (termasuk sidang) | | |
| 61 | Kartu bertulisan (Prolog, Malam N, epilog): "[ Spasi ] untuk melanjutkan" berkedip. Layar hitam lain: tanpa teks, 2 detik, Spasi berulang tidak membuat jam berhenti atau kursor lepas | | |
| 62 | HUD, hotbar, dan tangan hilang saat cutscene, layar hitam, dan ending; Esc tidak membuka menu jeda saat dialog, pikiran, kartu, atau layar hitam | | |
| 63 | Jurnal (Tab): dua pembatas (1 Papan Bukti, 2 Buku Harian), keterangan tab satu baris, isi ringkas, media "(belum dinetralkan)"; Buku Harian hanya H1–H8 | | |
| 64 | Panel inventaris (I), gembok, aksara, tanah terbaca; Esc menutup tanpa membuka menu jeda | | |
| 65 | Gaya PSX sama di semua scene dan di kamera adegan; tidak ada error merah di Console | | |
| 66 | Build Windows (Fase 8): semua butir HUD di laptop Windows, terutama hotbar, seret di [I], teks putih epilog, dan makam | | |

# C. Cek ulang feedback v1

Nomor sama dengan "Feedback dan perbaikan" di `docs/testing-v1.md`. Isi OK bila perbaikan sesuai keinginan.

| No | Perbaikan yang dicek | Hasil | Catatan |
|---|---|---|---|
| 1 | Tas transparan di tempat taruh tas | | |
| 2 | Pikiran Raka di panel dialog | | |
| 3 | Petunjuk tombol kecil di kiri bawah | | |
| 4 | HUD lebih ke tepi | | |
| 5 | Dinding sisi pintu kamar mandi berubin | | |
| 6 | Mandi = layar hitam 2 detik tanpa Spasi | | |
| 7 | Masak mi layar hitam; dua mangkuk dibawa satu per satu ke mangkuk transparan | | |
| 8 | Makan = layar hitam 2 detik | | |
| 9 | Mangkuk dibawa kembali ke dapur dekat kompor | | |
| 10 | Tidur = layar hitam 2 detik | | |
| 11 | Hanya kartu Prolog, Malam N, epilog yang bertulisan | | |
| 12 | "Teplok" diganti lilin | | |
| 13 | Pikiran Raka orang pertama ("aku ...") | | |
| 14 | Hotbar 1–5 (kotak tetap 5, bukan bertambah) | | |
| 15 | Musik tegang di celah gudang | | |
| 16 | Laras menghadap Mbah Wiryo | | |
| 17 | Tanpa arahan pose di dialog; Laras duduk lewat layar hitam | | |
| 18 | Kotak sepatu Malam 3 = pikiran di panel dialog | | |
| 19 | Semua pintu mulai tertutup | | |
| 20 | Pintu belakang rumah Bu Sumi dan rumah keluarga; rak tidak menghalangi | | |
| 21 | Ritual dengan barang dipegang di hotbar, seret di [I] | | |
| 22 | Ambil abu di anglo, pikiran kubur abu di belakang | | |
| 23 | Kursi tunggu = layar hitam 2 detik | | |
| 24 | Malam 4 dibuka dialog Laras | | |
| 25 | Warga mengetuk pintu depan (bukan di pekarangan belakang) | | |
| 26 | Jurnal sederhana, petunjuk mengalir | | |
| 27 | Petunjuk gali kendi jelas | | |
| 28 | Makam di dalam desa tanpa pindah scene | | |
| 29 | Pikiran Raka menjelaskan bandingkan tanah dan langkah lain | | |
| 30 | Catatan non-puzzle dihapus | | |
| 31 | Tokoh berjalan beranimasi (kerumunan Malam 6, Laras Malam 6, Wiryo, epilog) | | |
| 32 | Sidang lewat pilihan dialog 1–4 | | |
| 33 | Sidang gagal langsung ending Fitnah | | |
| 34 | Pakde di epilog Fitnah bergaya telepon Prolog | | |
| 35 | Kartu "Kepercayaan boleh dihormati..." dihapus | | |
| 36 | "Lanjutkan" dari awal malam ending (selama Daftar Ending belum 4/4) | | |

## Feedback dan perbaikan

Tulis bernomor: apa yang ingin diubah dan di mana.

1. setiap teks beranimasi typewriting diberikan sfx FastTyping (baru ditambahkan) dengan volume yang kecil (**SUDAH DIPERBAIKI**)
2. Subtitle dialog isi pikiran raka yang baru saja diubah itu mengganggu ketika pemain sedang menggerakkan karakter, sehingga solusinya karakter tetap bisa bergerak WASD dan subtitle tetap berjalan dengan menekan [E] (**SUDAH DIPERBAIKI**)
3. Kan waktu raka pertama kali sampai di rumah, pemain otomatis mengajak berbicara laras terlebih dahulu karna ada di tengah baru kemudian bu bidan, saya pengen ketika percakapan dengan bu bidan, laras berjalan masuk ke kamarnya. kemudian laras keluar kembali setelah raka mengajaknya makan mie bareng di ruang tengah.
   → Sudah diperbaiki (Finishing 3), cek ulang. Laras pindah ke kamarnya saat layar hitam ketika Bidan Wulan pamit, jadi jalannya tidak terlihat (dialog menjeda gim). Ia keluar lagi saat Raka mengajak makan mi.
4. ![dialog saat makan bersama laras](image-1.png)
   → Sudah diperbaiki (Finishing 3), cek ulang. Raka_Duduk ditambah di sofa dan bidikan `BidikSofa` diarahkan ke kedua tokoh.
Dari gambar itu hanya karakter laras yang terlihat, sedangkan karakter raka tidak terlihat. Saya minta perbaiki itu ya.
5. Background dialog dibuat lebih gelap, opacity 90%
   → Sudah diperbaiki (Finishing 3), cek ulang. Latar kotak dialog 90% gelap.
6. Cutscene ibu muntah darah otomatis ketika raka mendekati pintu kamar ibu. Jadi tidak perlu menunggu menunggu pemain melanjutkan dialog. 
   → Sudah diperbaiki (Finishing 3), cek ulang. Cutscene mulai begitu Raka masuk zona di ambang pintu kamar Ibu; dialog panik dipotong otomatis.
7. Saya pengen ketika raka baru bangun dan mendengar suara ibu kesakitan, laras sudah ada di dekat ibu.
   → Sudah diperbaiki (Finishing 3), cek ulang. Laras sudah di kamar Ibu (pembicara "Laras (dari kamar Ibu)") saat Raka bangun.
8. Dialog raka dan laras yang mau menyalakan lilin (taplok) dimulai juga setelah raka mencoba menyalakan lampu dan tidak bisa kemudian ia kembali ke kamar ibu, triggernya juga saat mendekati pintu kamar ibu.
   → Sudah diperbaiki (Finishing 3), cek ulang. Dialog lilin mulai saat Raka kembali ke ambang pintu kamar Ibu, tanpa batas waktu.
9. Pindahkan letak kunci gudang pada meja kamar raka
   → Sudah diperbaiki (Finishing 3), cek ulang. Kunci gudang ada di `LaciMejaRaka`; laci lemari Bapak kosong.
10. Dialog isi pikiran raka dibuat otomatis lanjut sendiri deh tetapi jangan terlalu cepat berganti antar dialog, apalagi kalau teksnya panjang
   → Sudah diperbaiki (Finishing 3), cek ulang. Semua pikiran Raka lanjut sendiri setelah 2,5 sampai 7 detik menurut panjang teks (`EfekKetik.TahanOtomatis`); E tetap melanjutkan lebih cepat.
11. Saat raka ingin menghampiri mbah wiryo yang bertamu di malam hari, pertahankan dialog "Ada yang mengetuk di depan..." tapi cutscene dialog dengan mbah wiryo dimulai saat raka membuka pintu depan dengan interaksi [E]
   → Sudah diperbaiki (Finishing 3), cek ulang. Dialog tamu mulai setelah E di pintu depan, di teras; bidikan dari ambang pintu menghadap tamu (Wiryo, Pakde, warga).
12. [***PENTING***] Aku pengen scene yang di dalam rumah ibu ini disatukan dengan scene keluarga, jadi aku ingin ditambahkan jendela yang bisa memperlihatkan ke arah luar dan begitu juga sebaliknya. Sehingga jika ada scene tamu yang mendatangi rumah keluarga raka, maka bisa berdialog di teras depan rumah.
   → Sudah diperbaiki (Finishing 3), cek ulang. Rumah kini satu scene dengan desa (`Scene_RumahKeluarga` dihapus), ada jendela, dan atap pelana dengan punggung atap kiri-kanan (sumbu x). Masuk Prolog dan Malam 6 pukul 21.00 masih memakai layar hitam.
13. Tambahkan background musik pada scene main menu agar tidak membosankan
   → Sudah diperbaiki (Finishing 4), cek ulang. Musik malam (sp-lost) diputar di menu utama; volumenya mengikuti slider Musik.
14. Pada malam ke-2 setelah mbah wiryo bertamu. Raka kan menghamiri laras di kamarnya, aku pengen saat interaksi membuka pintu kamar laras tidak langsung terbuka, melainkan dialog meminta izin kepada laras untuk masuk kamarnya. Kemudian laras posisinya sedang duduk di kasur menghadap ke pintu kamarnya, kemudian ketika interaksi dengan raka, posisinya tetap di situ.
   → Sudah diperbaiki (Finishing 4), cek ulang. Raka mengetuk dan meminta izin dulu; Laras duduk di kasur dan tetap di situ saat diajak bicara.
15. SFX Fast typing pada animasi typewriting baik di cutscene maupun di dialog itu hilang
   → Sudah diperbaiki (Finishing 4), cek ulang. Dugaan penyebab: suara ketik kalah prioritas (voice virtualisation); kini prioritas tertinggi, 2D, dan klip dimuat dulu. Belum terbukti, cek di Play Mode (Profiler > Audio).
16. Cutscene setelah ngobrol dengan laras dibuat fade in > jeda > fade out saja, tidak usah ada kata kata "laras masuk ke kamarnya. Raka menemaninya...."
   → Sudah diperbaiki (Finishing 4), cek ulang. Kini fade ke hitam, jeda 2 detik, terang lagi (tanpa teks).
17. Perbaiki Sosok pocong yang muncul setelah dari kamar Laras itu stuck dan hanya berputar putar di dapur, tidak bisa masuk ke ruang tengah.
   → Sudah diperbaiki (Finishing 4), cek ulang. Penyebabnya collider ambang pintu terlalu rendah sehingga NavMesh dapur terputus; ambang dalam rumah dinaikkan ke y 2,20. Catatan: Sosok kini juga bisa masuk kamar lewat pintu tertutup; cek kejaran ke kamar Raka.
18. ![jendela dekat pintu utama rumah](image-2.png) Jendela dekat pintu utama rumah ibu itu hanya putih, tidak benar benar transparant dan ada efek kaca. Perbaiki ya semua jendelanya
   → Sudah diperbaiki (Finishing 4), cek ulang. Kaca tidak lagi memantulkan langit siang (pantulan lingkungan dimatikan, alpha biasa).
19. Kan setelah dari kamar laras itu raka harus hati hati menuju kamar nya sendiri, nah aku pengen setelah tiba di kamarnya dia berdialog sendiri seperti kaget dengan yang dia lewati, kemudian dialognya dilanjut dengan dia pengen istirahat dan dilanjut cutscene masuk malam 3. Malam 3 kan dimulai dari ada ketukan pakde Darmo, nah aku pengen Malam 3 ini dimulai dari kamar raka, sesuai dengan malam sebelumnya di mana dia terakhir.
   → Sudah diperbaiki (Finishing 4), cek ulang. Raka berpikir sendiri di kamarnya, lalu Malam 3 mulai di kamar Raka.
20. Isi pikiran raka saat berbicara dengan Pakde tentang catat di buku KATANYA itu ikut ke cutscene obrolan pakde, perbaiki itu, kalo bisa gausah dituliskan isi pikiran raka itu agar tidak membuat gamestory jadi aneh
   → Sudah diperbaiki (Finishing 4), cek ulang. Dua pikiran KATANYA dihapus; efek `katanya:K4` di data tetap.
21. Isi pikiran raka aku pengen lanjut aja dialognya tanpa perlu menekan [E]. 
   → Sudah diperbaiki (Finishing 4), cek ulang. Dialog yang pembicaranya hanya Raka kini juga maju sendiri (`PemeriksaDialog.MonologRaka`); baris pilihan tetap menunggu.
22. Kan ada ritual menetralkan santet, nah media yang udah dimasukkan ke anglo itu hilang dari inventaris, contohnya kaya boneka
   → Sudah diperbaiki (Finishing 4), cek ulang. Media keluar dari inventaris saat diletakkan di anglo (kembali bila ritual dibatalkan atau salah langkah).
23. Malam 4 ini terlalu kosong hanya ada puzzle timba sumur belakang rumah, aku pengen nambahin aktivitas biasa aja kaya mandi bebersih, kemudian menonton tv. Dulu sudah pernah ada folder yang isinya 4 gambar berita untuk membuat efek tv nyala menyiarkan berita. Sambil diberikan dialog suara pembawa acara tv nya. Kemudian Setelah nonton tv, muncul cutscene gelap doang biasa terus raka berdialog sendiri ternyata keasikan nonton sampai jam 21.15 malam (time skip)
   → Sudah diperbaiki (Finishing 4), cek ulang. Malam 4 kini punya mandi dan nonton TV (berita bergambar); TV melompat ke 21.15 atau lebih, tetapi menyisakan 15 menit untuk obat.
24. Malam 5 juga sama cepatnya seperti malam 4, kurang dapet vibes kehidupan sehari harinya
   → Sudah diperbaiki (Finishing 4), cek ulang. Malam 5 memakai mekanisme yang sama: sapu rumah, mandi, nonton TV, setelah tujuan cerita (TV terakhir).
25. Malam 6 juga sama, terlalu kosong kegiatan pemain kalau hanya menunggu sampai jam 21.00. Solusinya percepat saja warga berkumpul menjadi langsung di awal malam ke 6 saat raka di kamarnya dan mendengar suara keributan lalu dia keluar.
   → Sudah diperbaiki (Finishing 4), cek ulang. Sidang mulai begitu Raka keluar rumah setelah mendengar keributan, atau pukul 21.00; tidak ada lagi penantian 21.00.
26. Scene laras berlari pada malam ke-6 itu masih bug ada glitch. 
   → Sudah diperbaiki (Finishing 4), cek ulang. Adegan Laras berlari dihapus bersama butir 25.
27. Masih ada beberapa bug pada objek seperti pintu yang sela selanya masih bisa mengintip (kurang rapat)
   → Sudah diperbaiki (Finishing 4), cek ulang. Kusen (tiga balok tanpa collider) ditambahkan di pintu rumah keluarga dan pintu belakang Bu Sumi; celah bawah belum ditangani.
28. Scene saat warga menghampiri rumah bu sumi di malam ke 6 juga masih gtlich kurang smooth jalan berpindah lokasinya
   → Sudah diperbaiki (Finishing 4), cek ulang. Kerumunan berjalan 10 m dalam 7 detik dengan kurva halus; suara keributan terdengar dari kamar Raka.
29. Aku udah nambahin sfx CrowdOfPeople untuk sfx warga yang ramai ramai pada malam 6
   → Sudah diperbaiki (Finishing 4), cek ulang. `CrowdOfPeople.mp3` dipasang dan dinormalisasi. Lisensinya di `docs/aset/KREDIT.md` diisi tim.
30. Saat malam-7 raka menuju watuireng, petunjuk tujuan di kanan atas tidak ada. Tidak ada instruksi harus ngapain setelah raka memadamkan lilin dan mengambil benda kendi. Malah ending terlambat karna tidak jelas harus ngapain setelah ambil kendi induk, tidak ada interaksi yang bisa dilakuin lain
   → Sudah diperbaiki (Finishing 4), cek ulang. HUD Tujuan Watuireng diisi di setiap tahap (lilin, kendi, kitab, kejaran).
31. Ternyata penyebabnya point 30 objek lontar yang di samping kendi ini tidak terlihat, hanya ada interaksinya. Aku pengen diperbaiki agar objeknya ada kemudian namanya dibuat ulang jangan lontar.
   → Sudah diperbaiki (Finishing 4), cek ulang. Objek kini terlihat dan bernama "Kitab primbon Wiryo" (pengganti dari balok).
32. Saat interaksi dengan lontar dan memilih opsi membawa pulang dan dibakar dengan ritual bu sumi. Mbah wiryo mengejar tapi pemain tidak diberikan instruksi harus ke mana. Kemudian pergerakan mbah wiryo mengejar juga suka glitch. 
   → Sudah diperbaiki (Finishing 4), cek ulang. Wiryo muncul di pintu depan sanggar; pemain diarahkan lari lewat pintu belakang ke gerbang kebun. Wiryo gigih (tidak melepas kejaran) tetapi maks 3,6 m/s, lebih lambat dari lari.
33. Pemain juga merasa tiba tiba dan tidak ada aba aba kalo akan dikejar oleh mbah wiryo saat memilih opsi bakar kendi dengan bu sumi
   → Sudah diperbaiki (Finishing 4), cek ulang. Ada pikiran peringatan dan aba-aba 1,5 detik sebelum Wiryo muncul.

34. Sekarang aku pengen setiap ending kan ada cutscene kata kata dan adegan kamera bergerak pelan. Nah sekarang aku pengen hanya kata kata aja yang ditulis dengan style seperti prolog. Jadi pake animasi typewriting yang menceritakan setiap endingnya, sertakan juga SFX nya
35. Aku pengen ubah kata kata "Ending Sejati" menjadi "Ending Terbaik"
36. Aku pengen kabut lebih tebal dan jarak pandang lebih pendek, jadi pemain benar benar harus mengandalkan senter ketika keluar rumah
37. Aku pengen tantangan di akhir dibuat lebih sulit, jadi saat dikejar mbah wiryo, pemain melewati labirin hutan bambu yang hampir menutupi jalan langsung menuju pintu belakang, jadi pemain harus mencari jalan seperti labirin hutan bambu
38

## Suntingan teks

| Tempat (adegan/tokoh) | Teks sekarang | Usulan |
|---|---|---|
| | | |
