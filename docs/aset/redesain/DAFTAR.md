# Daftar Desain Ulang Objek 3D (Blender)

Audit 29 Des 2026. Isi: 78 objek buatan Claude yang masih tersusun dari balok, tabung, dan bola, dan benar-benar dipakai di gim. Gambar "sekarang" dirender dari data prefab dan scene, dengan cahaya studio, bukan tangkapan layar gim.

Prioritas: **1** = sering terlihat dari dekat atau penting untuk cerita (40), **2** = pendukung (33), **3** = bentuknya memang sederhana, cukup detail kecil (5).

## Aturan kerja (wajib)

1. **Preview dulu.** Setiap objek punya gambar rancangan dengan bentuk sekarang di pojoknya, dikumpulkan per lembar di `docs/aset/preview/rancangan-*.png` (satu rancangan per objek; tas dan bak punya gambar A/B sendiri).
2. **Tim menyetujui** (semua rancangan disetujui 29 Des). Tidak ada model Blender yang dibuat sebelum rancangan objek itu disetujui. Status di tabel diisi `disetujui`, atau `ubah: <catatan>`.
3. **Baru dibuat 3D** lewat Blender MCP, lalu hasil render Blender ditunjukkan sebelum dipasang di Unity.
4. **Dipasang di Unity** dengan mengganti isi prefab `Prefabs/Pengganti/<nama>` (GUID tetap). Ukuran, titik pangkal, dan collider dipertahankan supaya interaksi dan jalur Sosok tidak berubah.

Alur status: belum ada preview > menunggu pilihan > disetujui > model jadi > terpasang > dicek di Play Mode.

## Hal teknis saat memasang

- Hemat segitiga (permintaan tim): detail kecil (serat, retak, anyaman, genteng) dibuat dengan tekstur, bukan segitiga. Jumlah nyata tiap model ada di kolom status; total 91 berkas 35.272 segitiga.
- Rancangan: `docs/aset/preview/rancangan-*.png` (dibuat ulang dengan `bash docs/aset/preview/sumber/semua.sh [A1 B2 ...]`). Hasil render model: `docs/aset/preview/hasil-*.png`.
- Yang dipasang di Unity: `docs/aset/blender/fbx/*.fbx` dan `docs/aset/blender/tekstur/` (dipakai bersama; material FBX bernama `DU_<Bahan>` = `<Bahan>_warna.png` + `<Bahan>_normal.png`). Tas dan bak punya tekstur sendiri (`TasRaka_*`, `BakMandi_*`).
- Sumber: `docs/aset/blender/ringan.py` (alat) + `model_a.py` sampai `model_e.py`; tekstur dari `tekstur.py`. Ubah model lalu `bash cek.sh <ID>` (batas segitiga + render) dan `blender -b --factory-startup -P ekspor.py -- ringkas.json <ID>`. Semua model tersusun di adegan `DesainUlang` dalam `desain-ulang.blend`. `TasRaka.fbx` dan `BakMandi.fbx` di luar `fbx/` adalah versi rinci, sumber untuk `ringan_tas_bak.py`.
- Material: `DU_Kartu` (daun, rumput, padi, tepi rumbia, ijuk) = alpha clip dua sisi; `DU_Kaca` = transparan; `DU_Bara` = emisi; sisanya satu sisi. Nyala api (`ApiAnglo`, `Obor`, `LilinSesaji`, `Teplok`) memakai partikel Unity, modelnya tanpa nyala.
- `Anjing.fbx` berangka (17 tulang) dengan klip `Jalan` (1 detik) dan `Diam` (2 detik); di Import Settings nyalakan Bake Axis Conversion dan Loop Time.
- `LubangLantai` berupa rongga 15 cm di bawah lantai: lantai kamar Ibu perlu dilubangi 30 x 120 cm. `TaliTambang` kini gulungan (dulu lurus 1 m), jadi letaknya di tangan perlu disetel.
- Model yang diulang: `PagarBesi` dan `PagarSawah_1/_2` ruas 2 m, `PetakSawah` 15 x 10 m tiap 10 m, `BatangBambu_1..3` + `DaunBambu` untuk labirin, `NisanKayu` + `_2` `_3`, `SampelTanah_1..3`, `PakuSaka_1_Selasa` sampai `_7_Senin` (urut atas ke bawah).
- Titik pangkal yang bukan pangkal lama: `MejaCorDapur` di sudut luar L, `KotakSaklar`, `LingkaranGaram`, `GerbangKebun` (tengah celah), dan `SanggarWiryo` (tengah lantai) di tengah, `AtapRumah` di bawah bubungan (Unity 0,75; 3; 111,5). `SanggarWiryo` kini beremper sampai 4,5 m di depan titik tengah dan bubungannya 4,4 m: cek benda di sekitarnya.
- **Tahap 1 (29 Des): prefab.** FBX, tekstur, dan material ada di `Assets/_Project/Art/Models/DesainUlang/`. Di tiap prefab `Pengganti`, model menjadi anak bernama `Model`; objek balok lama tinggal collider-nya saja, jadi jangan dihapus. `MangkukMi` dan `TasRansel` memakai mesh pada anak lama karena scene mengganti materialnya dengan `Hantu`; `MangkukMi` karena itu dipanggang menjadi satu material (`panggang_mangkuk.py`, jalankan lagi setelah `ekspor.py A4`).
- `Obor` diputar dan diskala di prefab: sebelumnya mengikuti skala tulang tangan (sekitar 10 m) dan mengarah ke tanah. `NampanSesaji` dan `LilinSesaji` dinaikkan 4 cm di prefab karena lantai sanggar lebih tinggi 4 cm daripada titik letaknya; kembalikan bila letak di scene diperbaiki.
- **Tahap 2 (29 Des): scene.** 17 objek sisanya, tangan pemain, dan barang di tangan dipasang di `Scene_Desa`, `Scene_RumahBuSumi`, `Scene_RumahPakde`, `Scene_Watuireng`, dan prefab `Dekor_RumahKeluarga`, `Dekor_Makam`, `Dekor_Watuireng`. Balok lama yang ber-collider tetap ada tanpa visual, jadi jangan dihapus.
- Labirin: 1.240 batang diganti satu mesh gabungan per dinding (8 variasi di `RumpunLabirin.asset`). Dinding baru: salin salah satu `DindingBambu` beserta collider-nya.
- Lubang di kamar Ibu: sisi atas `Lantai` dan `Tanah` desa memakai mesh berlubang (`LantaiKamarBerlubang.asset`, `TanahDesaBerlubang.asset`), collider-nya utuh. Bila papan digeser atau Scale kedua balok itu diubah, lubangnya tidak ikut menyesuaikan.
- `SanggarWiryo` punya empat collider baru di tiang emper. `PapanBelakangPintu` menutup celah di balik pintu Bu Sumi.
- Barang di tangan masih salinan lepas di rig `Tangan` tiap scene; barang kecil dinaikkan ke atas kepalan supaya terlihat.
- Tekstur baru di `Art/` otomatis menjadi 256 px Point; untuk model ini setel 1024 px bilinear seperti props unduhan, kalau tidak jahitan dan retaknya hilang.
- Bak mandi: titik pangkal model di lantai (balok lama di tengah), dan dinding ubin timur 3 cm lebih dekat daripada di rancangan. Geser model 3 cm ke barat supaya pangkal keran tidak tertanam.
- Barang di tangan pemain adalah salinan lepas di dalam rig `Tangan` setiap scene, bukan instance prefab. Mengganti prefab saja tidak mengubah barang di tangan; salinannya harus diganti juga.
- Ikon inventaris dirender dari prefab, jadi jalankan The Sending > Buat Ikon Barang setelah modelnya berganti.
- Mangkuk dan tas punya versi transparan (material `Hantu`) yang harus ikut berganti bentuk.
- `BakMandi`, `MejaCorDapur`, `KotakSaklar`, `PintuLarasM5`, `LingkaranGaram`, `TanahKuburAbu`, `SampelTanah`, `PintuDepanBuSumi`, `AtapRumah`, `LabirinBambu`, `PagarWatuireng`, `GerbangKebun`, `SanggarWiryo`, `PematangSawah`, dan dua kunci bukan prefab `Pengganti`, melainkan balok langsung di scene atau prefab dekor.

## A. Rumah keluarga

![Rumah keluarga: bentuk sekarang](sekarang-A-rumah-keluarga.png)

| No | Objek | Dipakai di | Sekarang | Arah desain baru | Ukuran cm (l x d x t) | Prioritas | Status |
|---|---|---|---|---|---|---|---|
| A1 | Tas Raka (`TasRansel`) | Malam 1, kamar Raka (padat + transparan) | satu balok kayu | ransel dengan tutup, tali, saku | 40 x 20 x 40 | 1 | model jadi (rancangan A, `hasil-A1.png`, 1483 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A2 | Bak mandi (`BakMandi`) | kamar mandi, semua malam | balok padat tanpa air | bak berongga berisi air, keran, gayung | 100 x 100 x 80 | 1 | model jadi (rancangan B, `hasil-A1.png`, 691 segitiga), terpasang di scene, menunggu cek Play Mode |
| A3 | Meja cor dapur (L) (`MejaCorDapur`) | dapur, semua malam | papan dan kaki balok | meja cor bertepi tumpul, ubin retak, noda, rongga tabung gas | 392 x 192 x 85 | 2 | model jadi (`hasil-A1.png`, 208 segitiga), terpasang di scene, menunggu cek Play Mode |
| A4 | Mangkuk mi (`MangkukMi`) | Malam 1, dapur, ruang tengah, dan di tangan (padat + transparan) | tabung putih padat | mangkuk ayam jago berongga, mi, kuah, sendok | 18 x 18 x 8 | 1 | model jadi (`hasil-A1.png`, 428 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A5 | Ranjang Ibu (`Ranjang`) | kamar Ibu, semua malam | balok kasur dan papan | ranjang kayu jati, kasur kapuk cekung, bantal, selimut | 120 x 204 x 100 | 1 | model jadi (`hasil-A1.png`, 662 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A6 | Kotak kayu boneka (`KotakKayu`) | kamar Raka, Malam 2 | dua balok | peti kayu bertutup, engsel, sudut besi | 52 x 37 x 32 | 2 | model jadi (`hasil-A1.png`, 264 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A7 | Kotak sepatu lama (`KotakSepatu`) | kamar Raka, Malam 3 | dua balok | kardus penyok, tutup terpisah, label pudar | 33 x 21 x 13 | 2 | model jadi (`hasil-A1.png`, 146 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A8 | Lampu teplok (`Teplok`) | rumah keluarga, rumah Bu Sumi, sanggar Wiryo | dua tabung bertumpuk | tangki minyak, semprong kaca, sumbu, pemantul seng | 10 x 10 x 28 | 1 | model jadi (`hasil-A1.png`, 360 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A9 | Sapu (`Sapu`) | Malam 5, ruang tengah | tongkat dan tabung | sapu ijuk dengan serat mengembang | 16 x 16 x 160 | 2 | model jadi (`hasil-A1.png`, 281 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A10 | Rak bumbu (`RakBumbu`) | meja dapur, Malam 3 | papan dan tiga tabung | rak kayu, toples kaca berisi bumbu, tutup | 45 x 20 x 14 | 2 | model jadi (`hasil-A2.png`, 450 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A11 | Gelas teh (`GelasTeh`) | dapur Malam 5 dan di tangan | tabung putih padat | gelas belimbing berisi teh, tatakan | 7 x 7 x 10 | 2 | model jadi (`hasil-A2.png`, 276 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A12 | Sisa makanan (`SisaMakanan`) | dapur Malam 5 dan di tangan | bola di atas papan hijau | nasi dan tulang di atas daun pisang | 25 x 25 x 15 | 2 | model jadi (`hasil-A2.png`, 319 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A13 | Buah tangan Pakde (`BuahTangan`) | Malam 3, teras lalu meja | dua bola di atas balok | keranjang atau kardus oleh-oleh berisi buah | 30 x 20 x 20 | 2 | model jadi (`hasil-A2.png`, 582 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A14 | Tumpukan karung (`Karung`) | gudang (tempat sembunyi) | tiga balok | karung goni menggembung, ujung terikat, lipatan | 144 x 87 x 95 | 1 | model jadi (`hasil-A2.png`, 567 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A15 | Rak alat tani (`AlatTani`) | gudang | papan dan tongkat | rak gantung dengan sabit, garu, cangkul tua | 160 x 30 x 160 | 2 | model jadi (`hasil-A2.png`, 498 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A16 | Bale-bale bambu (`BaleBale`) | rumah keluarga dan rumah Bu Sumi | papan dan kaki balok | rangka bambu bulat, bilah berjajar, ikatan | 200 x 100 x 44 | 1 | model jadi (`hasil-A2.png`, 888 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A17 | Papan lantai kopong (`PapanLantai`) | kamar Ibu, Malam 2 | satu papan rata | papan aus, ujung patah, lubang paku | 30 x 120 x 2 | 3 | model jadi (`hasil-A2.png`, 56 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A18 | Kotak saklar (`KotakSaklar`) | Malam 1 | satu balok | kotak MCB dengan tuas, kabel, sekrup | 22 x 6 x 30 | 1 | model jadi (`hasil-A2.png`, 288 segitiga), terpasang di scene, menunggu cek Play Mode |
| A19 | Pintu Laras terkunci (`PintuLarasM5`) | Malam 5 | satu balok polos | daun pintu sama dengan pintu kamar lain (pakai model yang ada) | 6 x 88 x 210 | 2 | tidak perlu model baru: pakai daun pintu kamar yang sudah ada |
| A20 | Halaman buku Bapak (`HalamanSobek`) | gudang, Malam 3 | lembar rata | kertas melengkung, tepi sobek, tulisan tangan | 19 x 23 x 1 | 2 | model jadi (`hasil-A3.png`, 60 segitiga), terpasang di prefab, menunggu cek Play Mode |
| A21 | Lubang bawah papan (`LubangLantai`) | kamar Ibu, Malam 2 | lembar hitam | rongga tanah dengan tepi papan patah | 30 x 120 x 1 | 3 | model jadi (`hasil-A3.png`, 122 segitiga), terpasang di scene, menunggu cek Play Mode |

## B. Ritual dan media santet

![Ritual dan media santet: bentuk sekarang](sekarang-B-ritual-santet.png)

| No | Objek | Dipakai di | Sekarang | Arah desain baru | Ukuran cm (l x d x t) | Prioritas | Status |
|---|---|---|---|---|---|---|---|
| B1 | Anglo (`Anglo`) | dapur, ritual Malam 3 ke atas | dua tabung | anglo tanah liat, lubang udara, arang, jelaga | 40 x 40 x 31 | 1 | model jadi (`hasil-B1.png`, 414 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B2 | Api anglo (`ApiAnglo`) | menyala saat ritual | dua bola jingga | bara di model, nyala memakai partikel Unity | 19 x 18 x 20 | 1 | model jadi (`hasil-B1.png`, 140 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B3 | Toples garam (`GaramToples`) | dapur dan di tangan | tabung putih | toples kaca berisi garam kasar, tutup | 10 x 10 x 15 | 1 | model jadi (`hasil-B1.png`, 212 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B4 | Ikat daun kelor (`IkatKelor`) | di tangan, lingkaran garam Malam 7 | dua bola hijau | tangkai dengan daun kecil, diikat tali | 24 x 13 x 12 | 1 | model jadi (`hasil-B1.png`, 687 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B5 | Korek api (`KorekApi`) | dapur dan di tangan | dua balok | kotak korek dengan laci terbuka, batang korek, bidang gesek | 5 x 4 x 2 | 2 | model jadi (`hasil-B1.png`, 162 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B6 | Bilah bambu kuning (`BambuKuning`) | gudang dan di tangan | satu balok tipis | bilah melengkung beruas, garis hijau | 22 x 3 x 120 | 2 | model jadi (`hasil-B1.png`, 108 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B7 | Abu ritual (`Abu`) | di tangan | bola di atas tabung | gundukan abu dan arang di kain lusuh | 21 x 21 x 5 | 2 | model jadi (`hasil-B1.png`, 238 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B8 | Paku berdarah (`Paku`) | Malam 1, kamar Ibu, dan di tangan | tiga tabung merah | paku besi tempa berkarat, kepala dan ujung runcing | 29 x 21 x 2 | 1 | model jadi (`hasil-B1.png`, 216 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B9 | Paku berukir di saka (`PakuSaka`) | Malam 3, tujuh buah | tabung polos | kepala paku berukir, batang menancap | 8 x 1 x 2 | 1 | model jadi (`hasil-B1.png`, 7 x 64 segitiga), terpasang di scene, menunggu cek Play Mode |
| B10 | Dempul saka (`Dempul`) | Malam 3 | strip hitam | dempul retak tidak rata | 2 x 20 x 95 | 3 | model jadi (`hasil-B2.png`, 60 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B11 | Bungkusan sumur (M3) (`BungkusanHitam`) | Malam 4 dan di tangan | bola hitam | kain hitam terikat, rambut panjang keluar, basah | 16 x 16 x 16 | 1 | model jadi (`hasil-B2.png`, 428 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B12 | Telur cemani (M4) (`TelurCemani`) | plafon Malam 4 dan di tangan | bola dan tongkat | telur hitam retak ditusuk jarum, benang | 7 x 6 x 9 | 1 | model jadi (`hasil-B2.png`, 244 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B13 | Kendi tanah merah (M5) (`KendiTanahMerah`) | pohon asem Malam 5 dan di tangan | bola dan tabung | kendi gerabah bercucuk, tutup kain, sisa tanah | 20 x 20 x 26 | 1 | model jadi (`hasil-B2.png`, 368 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B14 | Kendi induk (M7) (`KendiInduk`) | Watuireng, ritual akhir, dan di tangan | bola dan tabung hitam | kendi hitam besar, rajah, lilitan kain kafan | 44 x 44 x 52 | 1 | model jadi (`hasil-B2.png`, 686 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B15 | Kain kafan (M6) (`KainKafan`) | dahan pohon asem Malam 5 dan di tangan | lembar rata | kain menggantung berlipat, sobek, noda tanah | 40 x 1 x 90 | 1 | model jadi (`hasil-B2.png`, 248 segitiga), terpasang di prefab, menunggu cek Play Mode |
| B16 | Lingkaran garam (`LingkaranGaram`) | kamar Ibu, Malam 7 | 14 kubus kecil | jalur garam tabur tidak rata | 170 x 258 x 5 | 1 | model jadi (`hasil-B2.png`, 208 segitiga), terpasang di scene, menunggu cek Play Mode |
| B17 | Tanah kubur abu (`TanahKuburAbu`) | pekarangan belakang | balok pipih | gundukan tanah gembur, kerikil, rumput | 90 x 90 x 6 | 2 | model jadi (`hasil-B2.png`, 194 segitiga), terpasang di scene, menunggu cek Play Mode |

## C. Tangan Raka dan alat

![Tangan Raka dan alat: bentuk sekarang](sekarang-C-tangan-alat.png)

| No | Objek | Dipakai di | Sekarang | Arah desain baru | Ukuran cm (l x d x t) | Prioritas | Status |
|---|---|---|---|---|---|---|---|
| C1 | Tangan kanan Raka (`TanganKanan`) | terlihat hampir sepanjang gim | balok bertumpuk | lengan, jari, kuku, lengan baju berlipat | 9 x 27 x 34 | 1 | model jadi (`hasil-C1.png`, 594 segitiga), terpasang di prefab dan scene, menunggu cek Play Mode |
| C2 | Tangan kiri + HP (`TanganKiri`) | setiap senter menyala | balok bertumpuk | tangan menggenggam HP, layar retak, lampu kilat | 9 x 27 x 41 | 1 | model jadi (`hasil-C1.png`, 644 segitiga), terpasang di prefab dan scene, menunggu cek Play Mode |
| C3 | Pacul (`Pacul`) | gudang dan di tangan | balok dan tongkat | mata pacul besi melengkung, gagang aus | 20 x 26 x 113 | 2 | model jadi (`hasil-C1.png`, 184 segitiga), terpasang di prefab, menunggu cek Play Mode |
| C4 | Galah bambu (`Galah`) | gudang dan di tangan | satu tabung | bambu beruas dengan kait di ujung | 4 x 4 x 400 | 2 | model jadi (`hasil-C1.png`, 166 segitiga), terpasang di prefab, menunggu cek Play Mode |
| C5 | Tali tambang (`TaliTambang`) | di tangan, Malam 4 | dua tabung | gulungan tali berpilin | 10 x 6 x 100 | 2 | model jadi (`hasil-C1.png`, 388 segitiga), terpasang di prefab, menunggu cek Play Mode |
| C6 | Pengait besi (`PengaitBesi`) | di tangan, Malam 4 | tabung dan balok | kait tempa melengkung, cincin, karat | 10 x 1 x 30 | 2 | model jadi (`hasil-C1.png`, 218 segitiga), terpasang di prefab, menunggu cek Play Mode |
| C7 | Kunci gudang (`KunciGudang`) | di tangan, Malam 2 | balok dan tabung | kunci kuningan tua dengan cincin | 2 x 4 x 7 | 2 | model jadi (`hasil-C1.png`, 212 segitiga), terpasang di scene, menunggu cek Play Mode |
| C8 | Kunci laci (`KunciLaci`) | di tangan, Malam 5 | balok dan tabung | kunci besi kecil (varian kunci gudang) | 2 x 3 x 5 | 2 | model jadi (`hasil-C1.png`, 140 segitiga), terpasang di scene, menunggu cek Play Mode |
| C9 | Obor warga (`Obor`) | sidang Malam 6 | tongkat dan bola | bambu, kain terbakar, nyala memakai partikel | 10 x 10 x 102 | 1 | model jadi (`hasil-C1.png`, 297 segitiga), terpasang di prefab, menunggu cek Play Mode |

## D. Desa, makam, rumah Bu Sumi

![Desa, makam, rumah Bu Sumi: bentuk sekarang](sekarang-D-desa-makam.png)

| No | Objek | Dipakai di | Sekarang | Arah desain baru | Ukuran cm (l x d x t) | Prioritas | Status |
|---|---|---|---|---|---|---|---|
| D1 | Pos ronda (`PosRonda`) | Malam 4 | papan dan tiang balok | gardu bambu, atap genteng, dinding setengah, papan jadwal | 340 x 290 x 266 | 1 | model jadi (`hasil-D1.png`, 1288 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D2 | Kentongan (`Kentongan`) | pos ronda | tabung dan balok | kentongan kayu bercelah, tali gantung, pemukul | 60 x 17 x 41 | 2 | model jadi (`hasil-D1.png`, 264 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D3 | Jembatan bambu (`JembatanBambu`) | Prolog dan menu utama | papan dan batang balok | bambu bulat berjajar, ikatan ijuk, pagar miring | 208 x 800 x 74 | 1 | model jadi (`hasil-D1.png`, 1398 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D4 | Pohon asem (`PohonAsem`) | pekarangan, semua malam (penting Malam 5) | tabung dan dua bola | batang besar berlekuk, akar, dahan, daun rimbun | 520 x 420 x 770 | 1 | model jadi (`hasil-D1.png`, 1098 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D5 | Pohon kelor (`PohonKelor`) | pekarangan | tabung dan dua bola | batang ramping, dahan jarang, daun majemuk | 145 x 130 x 305 | 1 | model jadi (`hasil-D1.png`, 500 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D6 | Pohon kamboja (`Kamboja`) | makam | tabung dan satu bola | dahan bercabang tumpul, daun ujung, bunga putih | 180 x 180 x 330 | 1 | model jadi (`hasil-D1.png`, 972 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D7 | Gerbang makam (`GerbangMakam`) | makam | tiga balok putih | gapura bata plester terkelupas, lumut, papan nama | 280 x 40 x 250 | 1 | model jadi (`hasil-D1.png`, 460 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D8 | Nisan Pak Hadi (`NisanHadi`) | makam Malam 5 | balok kayu | nisan bertulisan nama Pak Hadi | 30 x 5 x 80 | 1 | model jadi (`hasil-D1.png`, 123 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D9 | Nisan kayu (`NisanKayu`) | makam, tujuh buah | balok kayu | patok ujung lengkung, lapuk, miring (2-3 variasi) | 25 x 5 x 70 | 2 | model jadi (`hasil-D1.png`, 40 + 28 + 40 segitiga), terpasang di prefab dan scene, menunggu cek Play Mode |
| D10 | Tanah sampel (`SampelTanah`) | makam, tiga titik | balok pipih | gundukan tanah galian | 80 x 80 x 10 | 3 | model jadi (`hasil-D2.png`, 3 x 118 segitiga), terpasang di scene, menunggu cek Play Mode |
| D11 | Tumpukan tanah galian (`TumpukanTanah`) | bawah pohon asem Malam 5 | bola terbenam | gundukan tanah tidak rata, akar | 80 x 80 x 80 | 2 | model jadi (`hasil-D2.png`, 251 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D12 | Puing rumah Bu Sumi (`PuingRumahKecil`) | setelah sidang gagal | balok hitam | dinding gedek hangus, tiang patah, genteng jatuh | 572 x 472 x 256 | 1 | model jadi (`hasil-D2.png`, 1286 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D13 | Lumpang dan alu (`Lumpang`) | rumah Bu Sumi | tabung | lumpang batu pahat, alu kayu | 41 x 40 x 69 | 2 | model jadi (`hasil-D2.png`, 348 segitiga), terpasang di prefab, menunggu cek Play Mode |
| D14 | Pintu depan Bu Sumi (dari dalam) (`PintuDepanBuSumi`) | rumah Bu Sumi | satu balok | daun pintu papan dengan palang dan gagang | 120 x 6 x 210 | 2 | model jadi (`hasil-D2.png`, 204 segitiga), terpasang di scene, menunggu cek Play Mode |
| D15 | Atap rumah keluarga (`AtapRumah`) | desa, semua malam | dua papan miring | susunan genteng, bubungan, tritisan, kaso | 1620 x 1438 x 362 | 2 | model jadi (`hasil-D2.png`, 764 segitiga), terpasang di scene, menunggu cek Play Mode |

## E. Rumah Pakde dan Watuireng

![Rumah Pakde dan Watuireng: bentuk sekarang](sekarang-E-pakde-watuireng.png)

| No | Objek | Dipakai di | Sekarang | Arah desain baru | Ukuran cm (l x d x t) | Prioritas | Status |
|---|---|---|---|---|---|---|---|
| E1 | Anjing Pakde (`Anjing`) | rumah Pakde Malam 5 | enam balok | anjing kampung dengan rangka dan animasi jalan | 30 x 108 x 70 | 1 | model jadi (`hasil-E1.png`, 1065 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E2 | Mangkuk anjing (`MangkukAnjing`) | rumah Pakde | tabung padat | mangkuk seng penyok berongga | 25 x 25 x 8 | 3 | model jadi (`hasil-E1.png`, 108 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E3 | Meja kerja Pakde (`MejaKerjaLaci`) | rumah Pakde (kuitansi B6) | empat balok | meja kayu dengan laci, gagang, lubang kunci | 120 x 60 x 74 | 2 | model jadi (`hasil-E1.png`, 396 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E4 | Pot bunga (`PotBunga`) | teras Pakde (kunci laci) | bola di atas tabung | pot gerabah dengan tanaman daun | 70 x 70 x 115 | 2 | model jadi (`hasil-E1.png`, 444 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E5 | Pagar besi (`PagarBesi`) | rumah Pakde, 17 ruas | batang balok | pagar besi tempa, ujung tombak, karat | 200 x 5 x 123 | 2 | model jadi (`hasil-E1.png`, 444 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E6 | Kandang ayam (`KandangAyam`) | Watuireng | papan dan tiang balok | kandang bilah bambu, jerami, pintu kecil | 84 x 64 x 82 | 1 | model jadi (`hasil-E1.png`, 648 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E7 | Ayam cemani (`AyamCemani`) | Watuireng | bola dan balok | ayam hitam dengan jengger, sayap, ekor, cakar | 30 x 48 x 52 | 1 | model jadi (`hasil-E1.png`, 767 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E8 | Lilin pasaran (`LilinSesaji`) | Watuireng, lima buah | tabung dan bola | lilin meleleh, tatakan, sumbu; nyala partikel | 9 x 9 x 16 | 1 | model jadi (`hasil-E1.png`, 243 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E9 | Nampan sesaji (`NampanSesaji`) | sanggar Wiryo | bola di atas papan | tampah anyaman, bunga, telur, kemenyan, daun pisang | 30 x 30 x 11 | 1 | model jadi (`hasil-E1.png`, 793 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E10 | Buku catatan Wiryo (`BukuCatatan`) | sanggar Wiryo (B8) | dua balok | buku kulit lusuh, halaman tak rata, tali | 22 x 30 x 3 | 1 | model jadi (`hasil-E2.png`, 146 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E11 | Kitab primbon Wiryo (`KitabPrimbon`) | sanggar Wiryo (pilihan akhir) | tiga balok | kitab terbuka beraksara di penyangga ukir | 35 x 32 x 56 | 1 | model jadi (`hasil-E2.png`, 412 segitiga), terpasang di prefab, menunggu cek Play Mode |
| E12 | Labirin bambu (`LabirinBambu`) | kebun Watuireng, 1.240 batang | batang kotak | rumpun bambu bulat beruas dan berdaun, segitiga hemat | 38 x 250 x 472 (satu ruas dinding) | 1 | model jadi (`hasil-E2.png`, 36 + 36 + 36 + 16 segitiga), terpasang di scene, menunggu cek Play Mode |
| E13 | Pagar jalan sawah (`PagarWatuireng`) | Watuireng | palang kotak panjang | ruas pagar bambu dengan tiang dan ikatan | 1406 x 2600 x 56 | 2 | model jadi (`hasil-E2.png`, 2 x 166 segitiga), terpasang di scene, menunggu cek Play Mode |
| E14 | Gerbang kebun (`GerbangKebun`) | Watuireng, titik lolos | tiang dan palang kotak | gerbang bambu miring dengan lampu | 1370 x 12 x 160 | 2 | model jadi (`hasil-E2.png`, 383 segitiga), terpasang di scene, menunggu cek Play Mode |
| E15 | Sanggar Wiryo (`SanggarWiryo`) | Watuireng | kotak beratap datar | rumah gedek tua, tiang kayu, atap genteng miring | 860 x 660 x 280 | 1 | model jadi (`hasil-E2.png`, 2156 segitiga), terpasang di scene, menunggu cek Play Mode |
| E16 | Sawah dan pematang (`PematangSawah`) | Watuireng | lembar hijau datar | pematang tanah, air, rumpun padi | 3220 x 7000 x 16 | 2 | model jadi (`hasil-E2.png`, 860 segitiga), terpasang di scene, menunggu cek Play Mode |

## Rumah keluarga (`Scene_Desa`)

Rancangan: `docs/aset/preview/rumah-1-luar.png` sampai `rumah-4-malam.png`; hasil di Unity: `rumah-5-di-unity.png`. Terpasang di scene, menunggu cek Play Mode.

- **Isi baru** ada di `RumahKeluarga/IsiRumah`, satu anak per ruangan (`Rumah_luar`, `_tengah`, `_raka`, `_ibu`, `_laras`, `_mandi`, `_dapur`, `_gudang`). Setiap perabot adalah anak sendiri dan boleh digeser. Hiasan dinding (jendela tempel, lubang angin, lis) digabung menjadi `Pasangan__<ruang>`, gorden menjadi `Gorden__<ruang>`. Semuanya hiasan, tidak dirujuk skrip mana pun.
- **Dinding, lantai, plafon** tetap objek lama dengan collider lama; hanya mesh (`Art/Models/DesainUlang/Rumah/DindingRumah.asset`) dan materialnya yang baru. Jika Scale-nya diubah, cat dan ubinnya ikut melar.
- **Collider baru** hanya pada 31 perabot besar, bale-bale teras, dan kandang ayam. Denah, pintu, saka, blandar, papan lantai, dan benda cerita tidak berubah.
- **Panel daun pintu** adalah anak `Panel` pada engsel pintunya, jadi ikut berayun.
- **Dimatikan, bukan dihapus:** `JamDinding` ruang tengah, `Table_and_Chair` teras, `pd4`, `AtapEmper`, dan gambar lama kelima `Kalender` (objek kliknya tetap hidup).
- **Material kain** (`DU_Motif*`, `DU_PaletKain`, `DU_DaunLebar`) memakai mesh dua lapis. Jangan memakai Render Face Both: URP tidak membalik normal, sehingga sisi belakang tampil hitam.
- **Sumber:** `docs/aset/blender/rumah/` (`rancang.py`, `ekspor_rumah.py`, `tekstur_rumah.py`).

## Tidak masuk daftar

- **Tokoh manusia** (Raka, Laras, Ibu, Bu Sumi, Mbah Wiryo, Pakde, Bidan, warga, dan lainnya): memakai model dasar unduhan `tokoh-dasar`; hanya tekstur dan tambahan kecil (balok) yang dibuat Claude.
- **Model unduhan** di `Art/ThirdParty` (sofa, kulkas, kompor, sumur, pocong, pintu, mobil, dan lainnya), termasuk rumah Bu Sumi dan rumah Pakde dari luar yang sebagian memakai paket itu.
- **Bagian bangunan yang memang datar** di luar rumah keluarga: dinding, lantai, plafon, kusen, tanah, jalan.
- **Partikel** api besar dan asap Malam 6: efek Unity, bukan model.
- **Hanya untuk gambar Daftar Ending:** `Cermin`, `Payung`. **Dimatikan di scene:** `Lontar`.
- **Prefab pengganti yang sudah tidak dipakai** karena ada model unduhannya (`Sofa`, `Gembok`, `Tang`, `Linggis`, dan lainnya).
