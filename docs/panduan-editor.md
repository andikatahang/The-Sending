# Panduan Menyunting Scene di Editor

Sejak 5 Des 2026 scene di `Assets/_Project/Scenes/` adalah sumber asli. Tidak ada lagi skrip yang membuat atau menimpa scene, jadi apa pun yang disunting di Unity Editor dan di-Save akan tetap ada. Yang masih di kode: perilaku (Core, Runtime), teks dialog/jurnal (`PembuatDataFase1`–`7`), dan aset buatan skrip (menu **The Sending > Perbarui Aset**).

## Sebelum mulai

- **Satu scene, satu orang.** File scene sulit digabung di git. Kabari tim di grup sebelum menyunting scene, lalu commit dan push secepatnya. Jika terjadi konflik di file `.unity`, jangan digabung manual: ambil versi salah satu orang (`git checkout --theirs` atau `--ours`) lalu ulangi suntingan yang hilang.
- Pull dulu, buka editor, buka scenenya.

## Dekor dan perabot

- Seret prefab dari `Prefabs/Asli/` atau `Prefabs/Pengganti/` ke scene, lalu geser/putar/skala. Taruh di dalam objek `Dekor_<Scene>` supaya Hierarchy rapi (tidak wajib).
- Geser, hapus, atau duplikat (Ctrl+D) objek mana pun, termasuk dinding, lantai, lampu, dan benda cerita.
- Override di dalam `Dekor_<Scene>` tersimpan di scene. Apply ke prefab tidak wajib.
- Model pengganti yang mau ditukar dengan model asli: buka prefab `Prefabs/Pengganti/<nama>` di Prefab Mode dan ganti isinya. Semua scene yang memakainya ikut berubah. Catat lisensinya di `docs/aset/KREDIT.md`.

## Tekstur balok

Dinding, lantai, dan meja cor adalah balok (mesh `KubusMeter` dari `Art/Models/Kubus`) dengan tekstur per meter. Untuk balok baru, duplikat balok yang sudah ada lalu ubah Scale-nya. Setelah seretan selesai, mesh diganti otomatis supaya tekstur tidak melar. Jika tidak, pilih baloknya lalu **The Sending > Rapikan Tekstur Balok Terpilih**. File mesh baru di `Art/Models/Kubus` wajib ikut di-commit.

## Benda interaktif (tombol E)

1. Buat objek dengan **collider biasa** (Box Collider, *Is Trigger* mati). Raycast E dan kamera HP (Q) mengabaikan trigger.
2. Tambahkan komponen Runtime di Inspector, lalu isi field-nya:
   - `AmbilBarang`: barang masuk inventaris. Isi `barang` dengan id barang dari `Core/Inventaris.cs` (mis. `Linggis`) dan `dariMalam`.
   - `LaciPeriksa`: diperiksa sekali; isi `hud`, `teks` (monolog), dan `barang` (boleh kosong).
   - `PemicuDialog`: membuka dialog; isi `dialog` (aset `DataDialog`) dan `panel` (PanelDialog di objek UI scene).
   - Semua punya `prompt` (teks yang tampil di layar).
3. Hanya tampil di malam tertentu: pasang `AktifDiMalam` di objek lain yang selalu aktif, lalu masukkan benda itu ke `sasaran`.
4. Model visual taruh sebagai anak objek logika.
5. Barang baru yang punya ikon: tambahkan id dan gambarnya di field `idIkon`/`ikon` `PanelInventaris` (objek UI) di setiap scene tempat barang itu bisa dibawa.

## Teks dialog

Teks tetap di skrip `Assets/_Project/Scripts/Editor/PembuatDataFaseN.cs`. Setelah mengubahnya, jalankan **The Sending > Perbarui Aset**. Aset dialog diperbarui di tempat, jadi rujukan di scene tidak putus.

## Cutscene (Timeline)

- Pilih objek `Timeline ...` di scene, buka Window > Sequencing > Timeline. Geser klip gerak atau marker sinyal sesukanya.
- **Jangan** menghapus binding track (objek yang digerakkan) atau mengganti nama `SignalAsset`: sutradara mencari sinyal dari namanya.
- PlayableDirector tetap Update Method **Unscaled Game Time** dan Wrap Mode **None**.

## Scene baru

File > New Scene, simpan di `Assets/_Project/Scenes/`, lalu tambahkan ke File > Build Settings. `Scene_MainMenu` harus tetap indeks 0. Scene dimuat lewat nama (`Core/PetaScene.cs`), jadi daftarkan namanya di sana juga. Cara termudah membuat scene gameplay baru: duplikat scene yang ada (Ctrl+D di Project) lalu hapus isinya, supaya GameManager, rig pemain, UI, kabut, dan Volume PSX ikut.

## Yang tidak boleh diubah

- Objek `GameManager`, rig pemain (pemain, kamera, senter, tangan), dan objek UI.
- Objek yang dirujuk field sutradara (`Alur...` di objek Sutradara) atau komponen lain. Jika objeknya dihapus, field di Inspector menjadi *None* dan adegan itu rusak. Cek Inspector sutradara sebelum menghapus benda cerita.
- Pengaturan agen NavMesh di Project Settings. Jangan bake NavMesh ke scene.

## NavMesh setelah memindah perabot

NavMesh dibangun saat runtime oleh `LantaiNavMesh`, jadi perabot yang digeser langsung terhitung. Setelah memindah perabot di rumah keluarga, Bu Sumi, rumah Pakde, atau Watuireng, mainkan malam yang ada Sosok/anjing/Wiryo-nya (F5/F6/F9 membantu) dan pastikan ia tidak macet. Jika lorong jadi terlalu sempit (kurang dari sekitar 0,6 m), geser perabotnya. Benda di luar kotak `ukuran` `LantaiNavMesh` tidak masuk NavMesh.

## Commit

1. Save scene (Ctrl+S) dan File > Save Project.
2. `git status`: commit file `.unity` bersama file baru yang ikut muncul (mesh `Art/Models/Kubus`, prefab, material).
3. Format pesan: `<type>: <deskripsi>`, mis. `feat: kursi teras di Scene_Desa`.
4. Push, lalu kabari tim bahwa scene sudah bebas.
