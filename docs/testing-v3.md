## FEEDBACK & SARAN
### Date: 12-12-2026
1. Aku pengen ada dialog yang pada karakter di game yang memberi tahu pemain cara membuka lemari di kamar ibu. Jadi awalnya dikasih dialog lemari kamar ibu harus dibuka karena ada sesuatu, namun pemain tidak bisa membukanya langsung karena ada kuncinya. Nah setelah itu baru pemain diberi tahu untuk mencari nya dengan explore benda benda dalam rumah, berikan juga sedikit clue mengenai cara mencari kode nya dengan mencarinya di daerah yang pencahayaan kurang dan membutuhkan senter, clue ini disampaikan lewat dialog.
   → Sudah diperbaiki (Finishing 6), cek ulang. Saat makan, Laras menyebut lemari Bapak harus dibuka. E pertama di lemari memutar dialog gembok (periksa benda di rumah, tempat gelap, bawa senter) dan HUD Tujuan berganti "Cari kode gembok..."; E berikutnya membuka panel gembok.
2. aku baru tambahin background music untun lobby, gunakan itu. namanya ../Music/LobbyMusic.mpeg
   → Sudah diperbaiki (Finishing 6), cek ulang. Menu utama memutar `LobbyMusic` (diubah ke .mp3 karena Unity tidak membaca .mpeg, kenyaringan disamakan); slider Musik tetap berlaku.
3. Aku pengen aktivitas pemain dalam game ini mengalir aja dan tidak berpatok pada waktu. Tapi perubahan ini masih keinginan saja (belum saya minta eksekusi) karena aku harus berdiskusi lebih lanjut dengan anda untuk perubahan ini. Poin ini skip saja sampai saya meminta untuk brainstorming dengan anda mengenai perubahan tersebut. 
   → Sudah diperbaiki (Finishing 7, pilihan A + G), cek ulang. Di Prolog sampai Malam 6 jam tidak berjalan sendiri dan angkanya disembunyikan; jam hanya maju lewat momen cerita. Setelah langkah malam selesai muncul momen obat (layar hitam, "Sudah jam sembilan. Waktunya obat Ibu."), tanpa menunggu atau kursi tunggu. Malam 7 tetap berjam.
4. Bagian prolog aku pengen pake SFX PanggilanTelfon yang baru ditambahkan, aku pengen alurnya gini: Mulai game baru -> layar hitam kosong (2 detik) -> SFX PanggilanTelfon 2x diputarkan > Mulai dialog percakapan telfon antara Raka dan Laras -> layar hitam kosong (2 detik) -> fade out -> lanjut cutscene yang di Gapura.
   → Sudah diperbaiki (Finishing 6), cek ulang. Hitam 2 detik, `PanggilanTelfon` 2x, dialog telepon, hitam 2 detik, lalu layar terang ke cutscene Gapura. Spasi melewati dering.
5. Aku pengen setiap cutscene itu karakternya benar benar melakukan aksi nya, contohnya cutscene memasak mie berarti pov dari pihak ke-3 yang memperlihatkan raka sedang memasak mie, lengkap dengan gerakannya (hanya berdurasi 5 detik, tidak sampai selesai masak pada umumnya) sehingga tidak hanya cutscene fade in fade out hitam saja. Tetapi point ini juga sama dengan point 3, aku butuh brainstorming lebih dengan anda untuk mengeksekusinya
   → Belum dikerjakan, menunggu brainstorming.
___
## FEEDBACK & SARAN
### Date: 13-12-2026
6. SFX kesunyian malam pada Lobby game dikurangi volumenya sehingga Volume Musik Lobby lebih besar
   → Sudah diperbaiki (Finishing 8), cek ulang. Suasana malam menu turun dari 1 ke 0,15; musik lobby tetap 0,35.
7. Setiap game baru mulai, saya pengen ada intro game seperti ini: Layar blank hitam 3 detik > Fade in text "The Sending" > (delay 2 detik) > Fade in "Tujuh malam sebelum hari lahir Ibu" (ditulis di bawah The Sending) > delay 3 detik (kedua teks sudah tampil) > kedua teks hilang instan > delay 1 detik > fade in "GameLog Studio" > delay 3 detik > fade out > peringatan konten.
   → Sudah diperbaiki (Finishing 8), cek ulang. Urutan intro sesuai permintaan (fade 1 detik), sekali setiap gim dibuka; Spasi melewatinya langsung ke peringatan konten.
8. SFX PanggilanTelpon pada awal prolog sebelum dialog itu diputar hanya 1x saja
   → Sudah diperbaiki (Finishing 8), cek ulang. Dering diputar 1x.
9. Pada prolog, aku pengen setelah pemain melewati hutan bambu, kabut menjadi sangat tebal sehingga pemain harus menggunakan senter. Kasih dialog juga karna kabutnya makin tebal
   → Sudah diperbaiki (Finishing 8), cek ulang. Kabut mulai menebal di jembatan (tepat setelah kebun bambu) dan penuh dalam 6 detik, disertai pikiran Raka soal kabut dan senter.
10. Dialog "rumah itu... rumah bu sumi...." otomatis dimulai setelah cutscene rumah bu sumi, saat ini dialog mengeksekusi berurutan sehingga dialognya tidak pas setelahnya (lebih lama)
   → Sudah diperbaiki (Finishing 8), cek ulang. Pikiran lama yang masih mengantre dibuang saat cutscene jendela mulai, jadi pikiran soal Bu Sumi langsung tampil sesudahnya.
11. Setelah cutscene "Malam 1: Paku Pertama", kan tujuan gamenya "Taruh tas di kamarmu" tapi aku pengen ada dialog yang pamitan ke ibunya karna mau menyimpan tas. Pamitan di sini karena pemain mulai malam-1 itu setelah bertemu ibu, dialog pamitannya seperti "Yasudah aku simpan tas dan bebersih dulu ya ibu....."
   → Sudah diperbaiki (Finishing 8), cek ulang. Setelah kartu Malam 1, Raka berkata "Ya sudah, aku simpan tas dan bebersih dulu ya, Bu."