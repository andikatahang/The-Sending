# Rencana: Editor-Driven + Ruang Tengah Lebih Besar

Cabang: `editor-driven` (dari `finishing-1`, supaya mudah dikembalikan).

## Keputusan (dari tim, 5 Des)

- **Scene menjadi sumber asli.** Setelah satu kali Bangun Ulang Semua terakhir, scene gameplay yang di-commit adalah sumbernya. Tim bebas menambah, menggeser, dan menghapus objek apa pun di Unity Editor (dekor, perabot, dinding, lampu, benda cerita), lalu Save dan commit. Tujuannya: mendekorasi bebas tanpa menulis kode untuk setiap objek.
- Yang tetap di kode hanya yang wajib kode: skrip perilaku (Core dan Runtime), teks dialog/jurnal (data dibuat skrip pembuat data), aset yang dihasilkan skrip (gaya PSX, prefab/material pengganti, prefab tangan, ikon barang, gambar aksara).
- **Ruang tengah rumah keluarga diperbesar sekitar 1,5 m** pada lebar dan panjangnya. Kamar dan benda di sekitarnya ikut bergeser.

## Global Constraints

- Ikuti `CLAUDE.md` (Konvensi Kode) selama aturan itu tidak diubah oleh rencana ini.
- Commit: `<type>: <deskripsi>` (bahasa Indonesia), **tanpa** baris `Co-Authored-By` atau atribusi Claude/Anthropic.
- Jangan commit `Prototyping/`, `.superpowers/`, `.claude/`, `docs/~$*`, `docs/*.docx`, atau dokumen prototype-deck yang belum dilacak.
- Test: `bash tools/run-editmode-tests.sh` (editor Unity tertutup), semua lulus (415 saat mulai).
- Mesin kerja Windows (Git Bash). Unity 6000.6.4f1 di `C:\Program Files\Unity\Hub\Editor\6000.6.4f1`.
- Utamakan solusi paling sederhana (tim mahasiswa). Hapus kode yang mati, jangan biarkan kode yang menyesatkan.
- Setiap task meninggalkan proyek dalam keadaan bisa dimainkan: scene tidak boleh kehilangan objek atau referensi yang sudah ada.

---

### Task 1: Ruang tengah +1,5 m (bangun ulang terakhir lewat skrip)

Selagi scene masih dibuat skrip, perbesar ruang tengah `Scene_RumahKeluarga` sekitar 1,5 m ke dua arah (lebar dan panjang). Kerjakan di skrip pembuat supaya **semua** yang memakai koordinat rumah ikut bergeser bersama: dinding, lantai, plafon/atap, saka dan blandar, pintu dan ambangnya, kamar di sekelilingnya, perabot dari skrip, benda cerita semua malam (`PembuatRumahKeluarga`, `PembuatMalam2`–`PembuatMalam7`, dan pembuat lain yang menaruh objek di scene itu), titik pemain, zona, titik patroli Sosok, kamera adegan, dan jalur timeline (`PembuatTimeline`).

Pendekatan yang disarankan: satu fungsi pemetaan koordinat rumah, misalnya `PembuatRumahKeluarga.Rumah(Vector3 lama)`. Fungsi ini menyisipkan pita 1,5 m pada garis potong melintang ruang tengah di sumbu x dan sumbu z. Titik di luar garis potong bergeser 1,5 m, dan benda yang melintasi garis potong (dinding, lantai, plafon) diperpanjang 1,5 m. Fungsi itu diterapkan ke setiap koordinat rumah keluarga di semua pembuat. Pilih garis potong yang hanya melewati lantai/dinding polos, bukan pintu, saka, atau perabot. Pendekatan lain boleh jika lebih sederhana dan hasilnya sama.

Prefab `Prefabs/Dekor/Dekor_RumahKeluarga.prefab` berisi suntingan tim dan tidak ditimpa Bangun Ulang Semua. Geser anak-anaknya dengan pemetaan yang sama lewat satu kali migrasi skrip (sekali jalan, lalu skrip migrasinya dihapus), atau tunjukkan bahwa posisinya mengikuti sendiri.

Periksa `Scene_Desa`: jika tampak luar rumah keluarga di desa harus cocok dengan denah dalam, catat perbedaannya di laporan dan jangan ubah desa kecuali perlu.

Uji: Bangun Ulang Semua (`bash tools/bangun-semua.sh`) tanpa error. Asersi pembuat (misalnya paku Malam 3) tetap lulus. Semua test lulus. Commit skrip, lalu commit hasil bangun ulang (scene, `Timeline/*.playable`, `Prefabs/Asli/`, `Prefabs/Dekor/`, mesh `Art/Models/Kubus/`) **bersama**. Ini bangun ulang terakhir sebelum scene dibekukan.

### Task 2: Bekukan scene (Bangun Ulang Semua tidak lagi menimpa scene)

1. `PembuatMenuUtama.BangunSemua` (menu "Bangun Ulang Semua") diganti menjadi **"Perbarui Aset"** dan tidak lagi membuat scene apa pun. Isinya hanya pembuat aset: gaya PSX (pengaturan proyek dan aset Volume; **bukan** menerapkannya ke scene), aset pengganti, aset asli/prefab props, ikon barang, data dialog/jurnal fase 1–7, prefab tangan. Menu "Buat Scene ..." dihapus. `tools/bangun-semua.sh` tetap jalan dengan metode default baru (ganti namanya bila lebih jelas, misalnya `tools/perbarui-aset.sh`, dan perbarui semua rujukan).
2. Pastikan pembuat data dialog/jurnal memperbarui aset yang sudah ada **di tempat** (GUID tetap), sehingga referensi di scene tidak putus. Jika ada pembuat aset yang menghapus lalu membuat ulang aset yang dirujuk scene, ubah supaya memperbarui di tempat.
3. Hapus kode pembuat scene yang kini mati (pembuat scene per lokasi, pembuat per malam, `PembuatRig`, `PembuatTimeline`, `PembuatDekor`, bagian scene `PembuatMenuUtama`/`PembuatSandbox`/`PembuatEpilog`, dll.). Pindahkan dulu helper yang masih dipakai pembuat aset. Kerjakan penghapusan dalam **commit terpisah** dari perubahan menu, supaya mudah dikembalikan.
4. `PemulihUvBalok` (tekstur balok tidak melar) tetap ada dan tetap berguna.
5. Verifikasi: jalankan "Perbarui Aset" lewat batchmode, lalu `git status`. **Tidak ada** file di `Assets/_Project/Scenes/` yang berubah, dan tidak ada perubahan di `Timeline/` atau `Prefabs/Dekor/`. Semua test lulus.

### Task 3: Dokumentasi editor-driven

1. `CLAUDE.md`: tulis ulang aturan yang berkaitan dengan scene. Hapus atau ubah aturan "scene dibuat skrip", "jangan menyunting scene dengan tangan", "perubahan permanen masuk skrip pembuat", "jangan menyunting `Timeline/` dengan tangan", aturan prefab dekor (Apply All), dan rujukan ke Bangun Ulang Semua/`bangun-semua.sh`. Ganti dengan aturan editor-driven: scene adalah sumber; simpan scene lalu commit; objek interaktif ditambah dengan memasang komponen Runtime di Inspector (collider biasa, bukan trigger; isi referensi); teks dialog tetap di pembuat data lalu "Perbarui Aset"; aturan konflik merge scene (satu orang menyunting satu scene pada satu waktu, karena scene YAML sulit digabung). Pertahankan konvensi kode lain. Tambahkan satu baris Log Progres bertanggal 2026-12-05 dan bagian "Daftar Cek Play Mode Editor-Driven".
2. Panduan baru `docs/panduan-editor.md` (singkat, bahasa Indonesia, untuk tim mahasiswa): cara menambah/menggeser dekor dan perabot, cara memakai tekstur balok, cara menambah benda interaktif (contoh `AmbilBarang`, `LaciPeriksa`, `PemicuDialog`), cara menyunting cutscene di jendela Timeline (binding jangan dihapus), menambah scene ke Build Settings, apa yang tidak boleh diubah (GameManager, rig pemain, nama objek yang dicari skrip lewat `GameObject.Find`), cara cek NavMesh runtime (`LantaiNavMesh`) setelah memindah perabot, dan alur commit.
3. Perbarui `docs/panduan-rencana-fase.md` dan dokumen lain di `docs/` yang menyuruh mengubah skrip pembuat scene, supaya tidak bertentangan.
