# Bara-Suaka — panduan kerja Codex

Berlaku untuk seluruh project Unity di bawah folder ini. Gunakan bahasa Indonesia dalam penjelasan, pertahankan nama teknis yang ada di kode. Ikuti permintaan terbaru pengguna. Gunakan hasil audit di bawah sebagai titik awal dan periksa kondisi aktual sebelum mengubah sesuatu.

## Cara bekerja

1. Tentukan tujuan dan batas tugas. Untuk pertanyaan, audit, atau permintaan baca saja, batasi pekerjaan pada inspeksi. Jangan mengedit file, memanggil operasi tulis MCP, membuka scene lain, masuk Play Mode, melakukan refresh atau reimport, maupun membersihkan Console saat audit.
2. Untuk implementasi, periksa perubahan lokal yang sudah ada, baca script terkait dan telusuri pemanggil, prefab, field Inspector, serta UnityEvent yang bergantung padanya. Jika Git tersedia, gunakan `git status --short` dan periksa diff yang relevan. Lindungi pekerjaan pengguna.
3. Gunakan `unityMCP` untuk keadaan Editor dan operasi Scene, GameObject, Prefab, serta Inspector. Pastikan instance adalah Bara-Suaka, cek scene aktif, status perubahan belum disimpan, Play Mode dan kompilasi. Ambil ulang ID objek pada sesi aktif. Jika MCP gagal, jelaskan keterbatasannya dan lanjutkan pemeriksaan file yang relevan jika diizinkan.
4. Lakukan perubahan terkecil yang memenuhi tugas. Jika scene memiliki perubahan pengguna, jangan menyimpan, menutup, mengganti, atau membuang perubahan itu tanpa persetujuan. Hindari menyimpan semua scene sekaligus. Jangan menulis YAML scene atau prefab untuk melewati kegagalan MCP.
5. Minta persetujuan sebelum tindakan besar yang belum diminta, seperti menghapus atau memindahkan aset, mengganti arsitektur, mengubah banyak level, menginstal package, mengganti versi Unity, atau mengubah aturan kemenangan. Jelaskan dampaknya secara singkat. Kerjakan bagian yang sudah jelas tanpa meminta izin ulang.
6. Verifikasi hasil sesuai cakupan tugas dan laporkan bukti. Jangan menyatakan gameplay berhasil hanya karena kode berhasil dikompilasi.

## Identitas dan batas teknis

Damar adalah karakter utama dalam game petualangan pixel art 2D tampak samping tentang pemadaman kebakaran hutan dan penyelamatan satwa. Nama project adalah Bara-Suaka. Saat audit, Product Name di Player Settings masih **Bara Rimba**. Pertahankan keduanya sampai pengguna menentukan nama rilis.

- Gunakan API Unity **2022.3.22f1 LTS**, URP dengan Renderer2D, Physics2D, Legacy Input Manager, Unity UI dan TextMeshPro. Hindari migrasi sistem input atau pipeline di tengah tugas fitur.
- Pertahankan gaya pixel art, skala sprite, pivot, Pixels Per Unit, filter, sorting layer, pencahayaan 2D dan komposisi 16:9. Bandingkan aset baru dengan aset sejenis. Jangan mengubah pengaturan impor secara massal.
- Script gameplay di `Assets/Script/`, utilitas Editor di `Assets/Editor/`, scene di `Assets/Scenes/`, dan konfigurasi render di `Assets/Settings/`. Ikuti struktur yang ada. Pisahkan penggunaan UnityEditor dari kode runtime.
- Pertahankan pasangan aset dan file `.meta` agar GUID tetap stabil. Jangan membuat ulang GUID untuk mengatasi referensi hilang. Hindari mengedit folder hasil generasi seperti Library, Temp, Logs, obj dan PackageCache.
- Pertahankan nama kelas, field terserialisasi, callback tombol, state Animator, tag, layer, dan nama scene. Jika penggantian nama memang diminta, migrasikan data field dengan `FormerlySerializedAs` bila sesuai, lalu cek kembali binding di Inspector, prefab dan UnityEvent.

## Peta scene dari audit awal

| Build index | Scene | Acuan pemeriksaan |
|---|---|---|
| 0 | MainMenu | Menu, cerita pembuka, mulai permainan dan keluar. Cek callback MainMenu sebelum mengubah tombol. |
| 1 | Level1 | Acuan teknis terlengkap. Tiga orangutan, tiga slot inventory, dua pohon terbakar, tutorial, health, pause, Game Over dan panel selesai. |
| 2 | Level2 | Movement, tilemap, kamera dan finish menuju Level3. Periksa komponen Player, UI dan referensi yang belum setara dengan Level1. |
| 3 | Level3 | Movement, tilemap dan kamera. Akhir permainan belum ditemukan. Jangan memuat build index berikutnya secara otomatis. |

Pertahankan urutan Build Settings kecuali diminta mengubahnya. Gunakan Level1 sebagai contoh integrasi. Saat melengkapi level lain, pertahankan tilemap, posisi spawn, latar dan desain masing-masing. Hindari menyalin seluruh scene atau menautkan objek dari scene lain.

## Hubungan antarsistem yang perlu dijaga

### Damar, kamera dan api

- `PlayerMovement` menangani A/D atau panah kiri/kanan, Space untuk melompat, J untuk semprotan air, arah sprite dan animasi. Pertahankan gerak fisika Rigidbody2D melalui FixedUpdate dan nama state yang dipanggil Animator.Play.
- Layer `Ground` dipakai untuk deteksi tanah sekaligus penghalang air. Jika mengubah collision mask, uji lompatan dan pastikan semprotan tidak menembus dinding.
- Telusuri aliran `PlayerMovement` → `FireHazard.ApplyWater()`. Cek damage saat masuk dan tetap di area api, penghentian damage setelah api padam, collider, pergantian visual dan asap jika tersedia. Jangan mengganti semprotan dengan prefab Peluru hanya karena ada `Bullet.cs`.
- Pertahankan `CameraFollow`, `CameraAspectRatio` dan `InfiniteParallax` sesuai konfigurasi tiap level. Periksa batas kamera dan sambungan latar saat bergerak.

### Penyelamatan satwa dan UI

- `AnimalRescue` mencari `PlayerHealth` pada objek yang memasuki trigger atau parent-nya. Saat audit, Player di Level2 dan Level3 belum memiliki PlayerHealth. Periksa juga referensi health, respawn, HUD dan Game Over sebelum memasang interaksi satwa atau api.
- Telusuri trigger → `DialogueUI` → tombol Selamatkan → `InventoryUI` → dialog terima kasih → satwa dinonaktifkan. Cegah penambahan ganda ketika tombol ditekan berulang. Periksa kapasitas slot sesuai jumlah satwa di level.
- Periksa interaksi `TutorialIntro` dengan dialog satwa. Pastikan tombol dan EventSystem tetap merespons dan satu interaksi tidak menutup dialog lain secara keliru.

### Alur level dan waktu

- Telusuri `CheckpointTrigger` → `LevelFinish.SelesaikanLevel()` → `KeLevelSelanjutnya()`. Field terserialisasi `LevelFinish.Level2` menyimpan **nama scene tujuan**, termasuk Level3 pada Level2. Baca nilai Inspector tiap scene sebelum mengubah logika.
- Saat audit, finish Level1 belum memeriksa jumlah satwa. Kewajiban menyelamatkan semua satwa, memadamkan semua api, penempatan Badak atau Harimau, dan bentuk akhir Level3 masih perlu keputusan desain. Jangan menetapkannya berdasarkan dugaan.
- Jika diminta membuat progres misi, hitung peristiwa penyelamatan atau pemadaman yang unik per level. Gunakan UI untuk menampilkan progres. Hindari menjadikan jumlah ikon aktif sebagai satu-satunya sumber status.
- Tinjau `PauseMenu`, `PlayerHealth`, `LevelFinish` dan `SceneButtons` bersama saat mengubah Time.timeScale. Uji Escape saat Game Over atau level selesai. Pastikan restart, kembali ke menu dan level berikutnya memulihkan waktu dan tidak menyisakan singleton atau listener lama.

## Masalah Editor yang sudah tercatat

Audit menelusuri pesan `Calls to "AssetDatabase.SaveAssets" are restricted during asset importing` ke proses preview Unity Scene Template yang melibatkan `SampleScene.scenetemplate`. Belum ada bukti bahwa kode gameplay atau MCP memicunya. Jika muncul lagi, simpan stack trace, cek waktu kemunculan dan pisahkan dari error baru. Jangan menghapus template atau mengubah gameplay untuk menutupi pesan tersebut.

Jangan jalankan `Assets/Editor/PlatformerSceneTemplate.cs` sebagai langkah diagnosis rutin. Utilitas ini dapat menghapus, membuat, menyimpan dan mengimpor ulang aset. Periksa cakupan dan minta persetujuan sebelum menjalankannya jika belum diizinkan.

## Verifikasi dan laporan

- Catat kondisi Console sebelum perubahan. Setelah edit, tunggu kompilasi selesai dan bandingkan pesan baru dengan kondisi awal. Jangan membersihkan Console tanpa permintaan.
- Cek diff, referensi Inspector, Missing Script, prefab override dan callback tombol pada bagian yang disentuh. Hindari perubahan format atau aset di luar cakupan.
- Untuk pengujian runtime yang diizinkan, pilih skenario terkait tugas. Uji jalur normal dan satu kondisi gagal, misalnya air terhalang tembok, tombol rescue ditekan dua kali, atau Escape saat panel selesai terbuka. Kembalikan Editor ke kondisi awal sejauh aman.
- Jika perubahan berlaku lintas level, cek setiap scene terkait dan transisinya. Sebutkan scene yang hanya diperiksa lewat file. Laporkan jika Play Mode, build atau pengujian perangkat belum dijalankan.
- Akhiri dengan ringkasan perubahan, file atau objek yang disentuh, hasil pengujian, serta masalah atau keputusan yang masih terbuka. Berikan langkah uji manual singkat bila diperlukan.
