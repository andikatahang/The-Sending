# Tangan first person

Tangan Raka tampil di depan kamera pemain (objek `Tangan` dengan `TanganPemain` di bawah kamera rig pemain setiap scene; prefab pengganti dibuat `PembuatTangan`). Tangan kanan memegang barang yang dipilih (Genggaman), tangan kiri memegang HP saat senter menyala.

Pengganti sekarang: `Prefabs/Pengganti/TanganKanan.prefab` dan `TanganKiri.prefab`, kotak low-poly (kepalan, empat jari, ibu jari, pergelangan sawo matang `KulitSawo`, lengan baju gelap `BajuGelap`). Tangan kiri berisi HP (balok hitam, layar `LayarHP` berpendar redup, lampu kilat). Pembuat tidak menimpa prefab yang sudah ada.

## Model yang dicari

| Nama | Kata kunci (Inggris) | Kata kunci (Indonesia) | Sumber yang disarankan |
|---|---|---|---|
| Tangan first person (kanan dan kiri) | first person arms, FPS hands low poly, PSX arms, low poly arms rigged | tangan first person, lengan FPS low poly | Sketchfab (filter Downloadable, CC0/CC-BY), itch.io (tag "psx", "first person arms"), OpenGameArt |
| HP di tangan kiri (opsional) | low poly smartphone, PSX phone | HP low poly, ponsel | Sketchfab, itch.io |

## Spesifikasi

- Low-poly gaya PSX: sekitar 300 sampai 1.500 segitiga per lengan, tekstur maks 256 px (Filter Point).
- Kulit sawo matang, lengan baju (kaos atau kemeja) gelap. Lengan bawah saja, sampai sekitar siku.
- Pose diam: kanan mengepal seperti memegang gagang tegak (sumbu y prefab = arah gagang, kepalan di titik nol), kiri mengepal memegang HP tegak. Animasi tidak wajib (ayunan langkah dibuat skrip).
- Skala nyata (meter). Tanpa collider (skrip membuangnya dan mematikan bayangan).

## Cara memasang

Simpan sebagai `Prefabs/Asli/TanganKanan.prefab` dan `Prefabs/Asli/TanganKiri.prefab`. Objek `TanganKanan`/`TanganKiri` di scene adalah salinan biasa (bukan instance prefab), jadi tukar isinya di setiap scene gameplay (kamera pemain > `Tangan`), atau ubah satu scene lalu salin objek `Tangan`-nya ke scene lain dan isi ulang field `TanganPemain`. Tangan kanan butuh anak kosong bernama `Genggam` di titik genggam (barang di tangan ditaruh di sana; tanpa itu barang menempel di akar prefab). Posisi tangan di depan kamera diatur di Transform `TanganKanan`/`TanganKiri` di scene. Lisensi dicatat di `docs/aset/KREDIT.md`.
