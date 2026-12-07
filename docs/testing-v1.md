Testing: alur cerita (game story line) dan tampilan HUD

Dokumen ini satu-satunya formulir tes tim. Bagian A menguji alur cerita dari "Mulai Baru" sampai keempat ending. Bagian B menguji tampilan HUD dan panel. Rincian aturan setiap malam ada di `CLAUDE.md` dan `docs/TheSending_FullGameStory.md`.

Cara isi:
- Kolom Hasil diisi OK, Gagal, atau Lewati.
- Jika Gagal, tulis di Catatan apa yang terlihat, jam gim, dan screenshot bila ada.

Prasyarat: pull `main`, buka editor, buka `Assets/_Project/Scenes/Scene_MainMenu.unity`, tekan Play. Tombol uji (editor dan development build):
- F5: simpan checkpoint. Pakai sebelum setiap percabangan supaya cabang lain bisa diuji lewat "Lanjutkan".
- F6: jam gim +30 menit.
- F9: Raka tertangkap.
- Spasi: melewati kartu dan adegan.

Bunyi yang filenya belum ada tampil sebagai teks "(Suara: ...)" di HUD; itu dihitung lolos. Suara tokoh ditunda: semua percakapan teks.

Penguji: ____________  Tanggal: ____________  Mesin: Mac / Windows

# A. Alur cerita

## Prolog

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 1 | "Mulai Baru": layar hitam 1 detik, dering, telepon Laras teks putih di tengah, hitam 2 detik, lalu adegan mobil | | |
| 2 | Jalan desa: monolog Raka sekali per zona, kabut menebal setelah jembatan, azan sekali | | |
| 3 | Adegan jendela Bu Sumi (siluet, tirai menutup) sekali, lalu dua monolog | | |
| 4 | Pintu rumah "Masuk rumah": sambutan Laras, Bidan Wulan (barang baru), kamar Ibu, kartu "Malam 1: Paku Pertama" | | |

## Malam 1: Paku Pertama

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 5 | Tujuan berurutan: taruh tas, mandi, makan bersama di sofa, buka lemari Bapak (kode gembok, Halaman 1 dan 2) | | |
| 6 | Obat 21.00 (Kondisi +2); teguran Laras 22.00 bila obat lewat; jam tertahan di 23.00 sampai Raka tidur | | |
| 7 | Tidur, terbangun oleh teriakan Laras, cutscene di kamar Ibu (darah, paku), lampu padam lalu langkah di atap | | |
| 8 | Saklar listrik menyalakan lampu; foto paku (Q) masuk Papan Bukti sekali | | |
| 9 | Dialog penutup ("Mas, Bapak dulu juga begini. Tujuh malam, terus..."), kursi tunggu, kartu Malam 2 | | |

## Malam 2: Boneka di Bawah Lantai

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 10 | Laci (8 perabot), kunci gudang di laci Bapak; gudang terbuka, sosok lewat celah dengan jumpscare | | |
| 11 | Linggis, papan lantai, boneka (M1), panel aksara; hasil "Selasa Kliwon" dan HUD "5 malam lagi" | | |
| 12 | Mbah Wiryo datang segera; kutipan "Barang begini jangan disimpan di rumah, Le..." persis; pilih Serahkan (Kondisi −8) atau Simpan | | |
| 13 | Tenangkan Laras, lalu sekuens bersembunyi (lemari, kolong, karung, tahan napas); tertangkap = muat ulang di kamar Laras, Kondisi −5 | | |
| 14 | Sampai kamar Raka: Sosok hilang, kartu Malam 3 | | |

## Malam 3: Tujuh Paku di Saka

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 15 | Pakde datang; kutipan "Kamu itu masih anak kecil, Le..." persis; K4 masuk Papan Bukti | | |
| 16 | Kotak sepatu (Halaman 3, B1), jeritan Ibu tiap jam, kompas ke saka timur laut, ketuk saka | | |
| 17 | Tang dan Halaman 4 di gudang; paku urutan Jumat, Sabtu, Minggu, Senin, Selasa, Rabu, Kamis | | |
| 18 | Salah cabut: Kondisi −5, Sosok muncul; tertangkap = mulai lagi di gudang, paku tertancap lagi, tang di rak | | |
| 19 | Desa malam, rumah Bu Sumi: pilihan minta maaf / menuduh / menawarkan bantuan; kutipan "Aku ora tau nyantet sapa-sapa. Aku mung tau nangis." persis | | |
| 20 | Ritual dapur (anglo, garam, kelor, korek, bambu) lalu kubur abu: media dinetralkan, Kondisi +8 | | |
| 21 | Obat lalu kartu Malam 4 | | |

## Malam 4: Rambut di Dasar Sumur

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 22 | Pos ronda: K1, K2, bela atau diam; dapat tali dan pengait | | |
| 23 | Kerekan sumur sampai M3; bungkusan jatuh hanya di zona merah | | |
| 24 | Kejaran Sosok, lolos lewat pintu belakang dapur; adegan warga menuduh (K3); tertangkap = ulang di sumur | | |
| 25 | Opsional: Halaman 5 di kalender, tangga kayu, plafon dan telur cemani (M4), B2 di pos ronda | | |
| 26 | Obat lalu kartu Malam 5 | | |

## Malam 5: Tanah Merah

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 27 | Pacul di pohon asem (M5), galah di kain kafan (M6, opsional) | | |
| 28 | Makam: tiga sampel tanah "Tidak cocok.", Pak Lasno "Lemah abang ngene iki dudu soko kene, Mas..." persis, B3 | | |
| 29 | Laras: lembut = B4 dan Halaman 6; keras = mengunci diri, teh membuka lagi | | |
| 30 | Bu Sumi (Kepercayaan ≥ 2): B5, B7, Halaman 7 | | |
| 31 | Rumah Pakde (opsional): anjing, sisa makanan, kunci laci, kuitansi B6 | | |
| 32 | Obat lalu kartu Malam 6 | | |

## Malam 6: Obor

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 33 | Kerasukan Ibu di awal malam; hitung mundur "Warga berkumpul pukul 21.00" | | |
| 34 | Pukul 21.00 (dari rumah, desa, atau rumah Pakde): Laras berlari masuk lalu sidang di depan rumah Bu Sumi | | |
| 35 | Sidang tiga tuduhan; pilih Bukti benar, Katanya dicemooh, "Diam saja" / "Ikut menuduh" = gagal | | |
| 36 | Berhasil (≥ 2 benar): obor padam, kutipan Pak Joko persis, Bu Sumi bergabung | | |
| 37 | Gagal: api di rumah Bu Sumi, "Aku ora salah..." persis, rumah jadi puing | | |
| 38 | Kartu "Malam 7: Malam Selasa Kliwon" | | |

## Malam 7 dan ending

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 39 | Jalur utama (sidang berhasil): lingkaran garam bersama Bu Sumi dan Laras, obat otomatis 21.00 ("Laras memberi Ibu obat") | | |
| 40 | Watuireng: Sosok membuntuti, kokok cemani (jam +5), lilin Kliwon, Legi, Pahing, Pon, Wage (salah = jam +15), M7, B8, Halaman 8 | | |
| 41 | Lontar Lapor: kejaran Wiryo, lolos di gerbang kebun, ritual terakhir di rumah, epilog **Sejati** | | |
| 42 | Lontar Balas: kejaran, lolos, epilog **Balas Dendam** | | |
| 43 | Waktu habis 00.00 (atau Kondisi 0 di malam mana pun): epilog **Terlambat** | | |
| 44 | Jalur sidang gagal: Sosok berpatroli, pintu depan menolak, bertahan sampai 00.00, epilog **Fitnah** | | |
| 45 | Epilog: kartu dan bidikan, pesan penutup, menu utama tanpa "Lanjutkan"; Daftar Ending terisi | | |

## Save dan pengulangan

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 46 | F5 di tengah tiap malam, keluar, "Lanjutkan": scene, tujuan, inventaris, dan bukti benar; cutscene tidak terulang | | |
| 47 | Pergantian malam: Kondisi Ibu −12, hitung mundur Selasa Kliwon berkurang satu | | |
| 48 | Tertangkap (F9) saat dikejar: Kondisi −5, penalti tetap setelah Stop lalu Play dan "Lanjutkan" | | |

# B. Tampilan HUD

| No | Yang dicek | Hasil | Catatan |
|---|---|---|---|
| 49 | Kiri atas: bar Keadaan Ibu (muncul setelah sambutan Laras) dan hitung mundur Selasa Kliwon; bar bergerak saat obat (+2) dan tertangkap (−5) | | |
| 50 | Tengah atas: jam dan nama malam ("Malam Rabu Wage (Malam ke-1)"); nama terpanjang tidak terpotong; tidak tampil di Prolog | | |
| 51 | Kanan atas: "Tujuan: ..." menunjuk tujuan yang benar di setiap malam; teks panjang terbungkus, tidak keluar layar | | |
| 52 | Kanan bawah: senter (garis tipis, merah ≤ 20%), kompas (C) di atasnya | | |
| 53 | Tengah: titik bidik dan prompt "[E] ..." terbaca di latar terang dan gelap | | |
| 54 | Bersembunyi: "[E] Keluar [Spasi] Tahan napas" dan bar napas; kerekan Malam 4: bar Tarik dan Tempo (hijau/kuning/merah) | | |
| 55 | Notifikasi kiri bawah berlatar hitam 50%, hilang sendiri sekitar 3 detik, tidak kembar | | |
| 56 | Hotbar bawah tengah: roda mouse mengganti barang, barang terpilih berbingkai putih, barang baru otomatis terpilih | | |
| 57 | Tangan kanan memegang barang terpilih; HP di tangan kiri saat senter menyala | | |
| 58 | Dialog: "Nama: ucapan" putih di atas kotak hitam 50%, efek ketik, terjemahan miring di bawahnya, pilihan 1–4 terbaca | | |
| 59 | Kartu teks: "[ Spasi ] untuk melanjutkan" berkedip; teks kartu memudar terpisah dari layar hitam | | |
| 60 | HUD, hotbar, dan tangan hilang saat cutscene, kartu, dan ending; hotbar hilang saat dialog, Jurnal, inventaris, menu jeda | | |
| 61 | Panel: inventaris (I), Jurnal (Tab, tiga pembatas, cap BUKTI/KATANYA/TERBANTAHKAN), gembok, aksara, tanah, sidang terbaca; Esc menutup tanpa membuka menu jeda | | |
| 62 | Menu jeda (Esc) dan pengaturan: nilai tersimpan setelah Stop lalu Play | | |
| 63 | Gaya PSX sama di semua scene dan di kamera adegan; tidak ada error merah di Console | | |
| 64 | Build Windows: semua butir HUD di laptop Windows, terutama ketajaman font dan resolusi | | |

## Feedback dan perbaikan

Tulis bernomor: apa yang ingin diubah dan di mana.

1. Placeholder taruh tas Raka pada malam pertama dibuat transparant, jadi pemain tau interaksi di situ untuk menyimpan tas.
2. Isi pikiran raka seperti "Ibu terlihat kurus..." dikategorikan sebagai dialog juga dan ikut diposisikan di tengah dialog. 
3. Teks instruksi seperti "[i] Untuk Inventaris" dan lainnya dituliskan di pojok kiri bawah dengan font yang kecil, dan muncul selama permainan.
4. Padding dari HUD dibuat lebih kecil, agar tidak terlalu tengah.
5. Pada sisi pintu Kamar mandi (yang tidak ada tekstur dinding kamar mandi) saya ingin ditambahkan tekstur kamar mandi
6. Cutscene Raka mandi pada malam pertama dibuat black fade in (jeda 2 detik) fade out, tanpa trigger spasi untuk lanjut. 
7. Cutscene Membuat mie dibuat sama seperti cutscene raka mandi. Saya juga mau setelah cutscene muncul 2 mangkok, kemudian raka angkat satu persatu dari dapur menuju meja ruang tengah. tempat mangkoknya disimpan dibuat objek mangkok juga tapi lebih transparant, sama seperti tas tadi.
8. Cutscene mereka makan dalam keadaan diam juga dibuat hitam fade in (jeda 2 detik) fade out
9. Setelah makan, mangkok mereka berdua dipindahkan raka (pemain) satu persatu dari meja ruang tengah ke dapur dekat kompor.
10. Cutscene raka tertidur juga dibuat fade in > jeda > fade out. 
11. Hanya cutscene pergantian malam yang ada teks nya
12. kata Teplok di malam pertama setelah ibu muntah itu diganti jadi lilin aja.
13. dialog isi pikiran raka kan disatukan di dialog percakapan, jadi kalo misal "Lantai ini kopong, butuh linggis untuk membukanya" diubah jadi seperti ngomong dengan diri sendiri "Lantai ini kopong, aku butuh..."
14. Items yang ada di panel HUD tengah bawah bisa diganti dengan tombol 1-5, 1 itu default (tangan kosong). Kalo dapat item baru, nanti boxnya nambah
15. SFX cutscene pocong lewat waktu baru buka gudang diganti jadi musik mencekam
16. ![gambar Scene Mbah wiryo datang](image.png) Dari scene ini, terlihat laras menghadap ke yang  salah
17. Di dialog raka dan laras setelah bertemu mbah wiryo, jangan ada pose yang ditulis ke dialog seperti "memeluk lutut", kalo memang posenya itu, mending dibuat cutscene singkat kemudian Laras berganti pose
18. Nah isi pikiran raka dituliskan dalam dialog seperti saat raka menemukan kotak sepatu bapak pada malam 3
19. Setiap pintu defaultnya tertutup.
20. Dialog dengan ibu Sumi yang opsi 3 harus ke belakang rumah bu sumi, tapi pintunya dihalangi objek. Tambahkan pintu yang bisa buka tutup pada belakang rumah bu sumi dan belakang rumah ibu raka.
21. Objek yang sudah dikumpulkan raka seperti Garam, daun kelor, media santet, korek api, bilah bambu itu ditampilkan dalam item, pemain mengganti ganti item itu sesuai urutan menggunakan panel box inventaris di tengah bawah (input 1-5). Pemain juga bisa mengganti box inventaris yang dipegang dengan membuka panel inventaris [i] dan drag item yang ingin diganti
22. Setelah raka mengaduk menggunaka bilah bambu untuk netralkan santet, tambahkan interaksi pada anglo untuk mengambil abu. kemudian raka berdialog sendiri untuk membuang abu itu ke belakang rumah
23. Cutscene nunggu di kursi samping ibu dibuat fade in > jeda > fade out. kecuali cutscene pergantian malam
24. Malam ke-4 terasa aneh karena tiba tiba pemain diminta ke sumur belakang tanpa ada dialog dengan orang rumah seperti laras atau ibu, kurang hidup storynya
25. Malam 4 ini banyak yang tidak masuk logika, seperti tiba tiba ada warga yang di belakang rumah setelah puzzle tarik sumur
26. Alur dan petunjuknya tidak terlihat mengalir, panel Tab juga akan membigungkan pemain karena memang susah dipahami dan tidak jelas buat apa saja tulisa tulisan itu. aku pengen dibuat lebih mudah dipahami aja, jangan terlalu banyak informasi agar pemain tidak frustasi dan malam memainkan game. Buat sederhana aja gamestorynya yang penting mencapai ending dan masuk logika cerita
27. Petunjuk gali kendi juga kurang jelas, pemain susah jika menebak dan membuat frustasi
28. Makam di desa dibuat satu scene utama saja, sehingga tidak ada cutscene untuk menuju maknm
29. Di petunjuk disuruh bandingkan tanah, tapi tidak jelas. saya pengen petunjuk gini diperjelas dengan dialog raka berbicara sendiri agar memudahkan pemain apa yang harus dilakukan. Lakukan yang sama untuk yang lainnya agar mudah dimainkan
30. Catatan catatan yang tidak jelas dan tidak termasuk dari puzzle game dihilangin aja biar ga bingungin pemain
31. Setiap pemain diberikan animasi berjalan ketika mereka berjalan agar tidak kaku jalannya. Kalau anda bisa buatkan, buatkan saja
32. Puzzle pada malam 6 yang warga demo ke rumah bu sumi, itu tidak jelas cara mainnya dan kurang informatif. aku pengen dibuat dialog saja seperti dialog yang bisa memilih opsi 1..n gitu.
33. Malam 7 setelah rumah bu sumi terbakar tidak jelas tujuannya ke mana, membuat pemain bingung. Tambahkan dialog agar pemain tau tujuannya ngapain. Saya pengen setelah rumah sumi terbakar, langsung aja ending Fitnah daripada malam 7 tidak ada apa apa selain dikejar pocong.
34. Saat ending fitnah, dialog pakde darmo setelah pemakaman ibu dibuat seperti percakapan pada prolog awal. 
35. Cutscene kepercayaan boleh dihomati, tapi tuduhan harus dibuktikan.... itu dihilangkan saja, terlalu aneh
36. Aku pengen jika daftar ending pemain belum penuh, maka bisa melanjutkan permainan dan mulai dari hari ending tersebut terjadi. Misal malam 6 itu endingnya fitnah, maka pemain bisa melanjutkan permainan yang dimulai dari awal malam tersebut (malam 6) sehingga tidak mengulang dari 0.

## Suntingan teks

| Tempat (adegan/tokoh) | Teks sekarang | Usulan |
|---|---|---|
| | | |
