# Revisi parallax Level 2 dan Level 3

Kedua folder memuat tiga layer PNG, satu file LibreSprite yang bisa diedit, dan satu `Preview.png`. Kanvas LibreSprite dan preview tetap 256 × 146 piksel. Ukuran, posisi, dan transparansi layer mengikuti file asli.

| Layer | Ukuran PNG | Posisi X, Y di LibreSprite |
| --- | --- | --- |
| Layer_01_Sky | 256 × 146 | 0, 0 |
| Layer_02_Mountains | 262 × 142 | -3, 4 |
| Layer_03_Trees | 258 × 145 | -1, 1 |

Untuk parallax, gunakan ketiga layer terpisah. Di Unity, pertahankan Pixels Per Unit dan pivot yang sudah dipakai. Agar piksel tetap tajam, gunakan Filter Mode **Point (no filter)**, Compression **None**, dan nonaktifkan **Generate Mip Maps**.

## Proses

Imagegen bawaan digunakan sebagai acuan untuk kedua palet. Prompt untuk setiap preview asli adalah

> Edit this parallax background as a sharp pixel-art reference. Keep the original 256 x 146 canvas, layout, silhouettes, lighting and colors. Use clean clusters of solid pixels, stepped shading, crisp edges on the trees, embers and clouds. No blur, antialiasing, noise, text or added objects.

Skrip `scripts/parallax-revisi.js` menerapkan palet dan merapikan batas warna langsung pada piksel layer asli. Jalankan `node scripts/parallax-revisi.js` dari folder proyek untuk mengekspor ulang dari file asli. Ekspor ulang akan menimpa hasil revisi di dua subfolder ini.
