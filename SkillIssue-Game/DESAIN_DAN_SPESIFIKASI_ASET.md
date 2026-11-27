# Skill Issue — panduan produksi aset

Game ini harus terasa seperti taman bermain pastel yang dikelola petugas pengaduan. BOB tampak ramah. THE SYSTEM mencatat setiap kegagalannya dengan sangat rapi. Identitas yang menghubungkan menu, dunia, dan hasil permainan adalah **struk kematian**: kertas krem, garis perforasi, judul tinta tebal, serta komentar pendek yang terdengar resmi sampai kata terakhir.

Menu dua kolom, judul bertumpuk, ilustrasi BOB, fokus pilihan, dan salinan teks pada revisi ini sudah dirender oleh game. Daftar di bawah adalah **brief produksi lanjutan**. Nama berformat kode adalah nama ekspor yang diusulkan. Ukuran menunjukkan piksel pada resolusi internal, kecuali ukuran ikon Windows.

## Aturan gambar bersama

- Kanvas game 320×180, tile 16×16, BOB 24×24. Rancang pada ukuran asli; cek juga pada 1280×720 (4×). PNG RGBA, tepi piksel keras, transparansi bersih, point sampling. Untuk atlas, gunakan sel berukuran tetap tanpa cropping otomatis. Titik jangkar dihitung dari kiri atas sel.
- Tinta panel **#171923**, kertas dan tubuh BOB **#FFF8E7**, outline **#45415A**, pilihan aktif dan suara sistem **#B7F76B**, bahaya **#FF7285**. Dunia memakai langit **#BCE7F5**, mint **#9CE8C0**, dan lavender **#A78BFA** sebagai palet awal. Pakai outline gelap selebar 1 px untuk memisahkan karakter dari permukaan terang.
- Setiap bahaya punya petunjuk bentuk. Duri meruncing, lantai rapuh membelah, penyerang membuka mata dan menghadap ke arah serangan. Perubahan warna memperkuat gerak tersebut. Uji setiap tanda dalam gambar abu-abu.
- Pisahkan seni dan simulasi. Gambar platform mengikuti permukaan solid; posisi kaki BOB dan hitbox 14×20 tetap menjadi acuan. Ikat frame peringatan, aktif, dan selesai pada state runtime. Respawn mengembalikan visual bersamaan dengan jebakannya.

## Identitas aplikasi dan antarmuka

**Tahap 26 · Ikon status.** [Atlas PNG 48×8](Content/ui/system_glyphs.png) dan [master OpenRaster](Art/ui/system_glyphs.ora) berisi enam sel 8×8. Tengkorak mendampingi penghitung kematian. Gembok, pintu, dan cap centang mengikuti status baris level. Speaker bergelombang atau bertanda silang mengikuti nilai MUTE pada pengaturan.

**Tahap 25 · Cap hasil.** [Atlas PNG 72×16](Content/ui/case_stamps.png) dan [master berlapis](Art/ui/case_stamps.ora) memuat tiga sel transparan 24×16. Struk kematian memakai cap bersudut pecah di kanan atas. Panel level selesai memakai satu centang dan panel ending memakai cap ganda, keduanya di kanan bawah. Renderer memberi warna tinta gelap pada kertas dan lime pada panel gelap.

**Tahap 24 · Pratinjau pilihan level.** [Atlas PNG 240×28](Content/ui/level_vignettes.png) dan [master OpenRaster berlapis](Art/ui/level_vignettes.ora) berisi lima sel 48×28 sesuai urutan L1–L5. Menu menampilkan sel pilihan pada 2×, di kiri daftar judul dan status. Motifnya berturut-turut adalah jembatan retak, peti pegas, piston, deret duri, dan Phantom Diver.

**Tahap 3 · Ikon aplikasi.** Potret BOB di atas struk gelap tersedia sebagai [master PNG 256×256](Content/brand/app_icon.png) dan [sumber OpenRaster berlapis](Art/brand/app_icon.ora). [Ikon executable](Icon.ico) memuat ukuran 16, 32, 48, dan 256 px. Wajah 16 px digambar ulang agar mata dan senyum tetap terbaca. [BMP jendela DesktopGL](Icon.bmp) memakai gambar master dengan kanal alfa.

**Tahap 1 · Wordmark.** Judul pada struk menu memakai [PNG transparan 144×68](Content/brand/skill_issue_wordmark.png) pada posisi (17,37). [Master SVG](Art/brand/skill_issue_wordmark.svg) memisahkan tinta SKILL, tinta ISSUE, dan bayangan ISSUE agar tiap bagian dapat disunting sendiri.

| Berkas usulan | Spesifikasi dan tujuan |
|---|---|
| `brand/skill_issue_wordmark.png` | Kanvas transparan 144×68. Susun **SKILL** di atas **ISSUE**, rata kiri. Gambar huruf balok khusus, potong satu sudut pada kedua huruf S, beri bayangan pink turun-kanan 2 px pada ISSUE. Versi satu warna harus tetap terbaca. Tempatkan di ruang judul struk, dengan tagline terpisah agar mudah diubah. |
| `brand/app_icon` | Potret kepala BOB krem di atas struk gelap dengan satu sudut bergerigi. Ekspor master persegi 256×256, lalu gambar ulang detail pada ukuran kecil. ICO multiresolusi 16, 32, 48, 256 px untuk executable; siapkan juga BMP jendela sesuai resource DesktopGL proyek. Periksa mata dan siluet pada taskbar 16 px. Hindari tulisan pada ikon. |
| `ui/system_glyphs.png` | Strip 48×8, enam sel 8×8 berturut-turut untuk maut, kunci tertutup, pintu tersedia, cap selesai, audio aktif, dan mute. Gambar bentuk isi dan potongan negatif yang jelas pada 1×. Pasangkan dengan angka atau label hidup di HUD, level select, dan settings. Ikon mempercepat pemindaian status. |
| `ui/case_stamps.png` | Tiga sel 24×16 untuk receipt kematian (sudut pecah), level selesai (centang), dan ending (cap ganda). Tinta satu warna, transparan, hanya di tepi panel. Cap memberi penutupan visual tanpa menutupi penyebab kematian atau tombol. |
| `ui/level_vignettes.png` | Lima sel 48×28 dalam satu baris, satu vignette per level mengikuti tabel dunia di bawah. Pakai satu siluet jebakan dan satu bentuk latar. Pada level select tampilkan satu pratinjau untuk baris yang sedang fokus agar lima judul dan status tetap muat. |

**Menu dan tipografi.** Pada kanvas 320×180, struk judul menempati sisi kiri, aksi di kanan. Area kertas mulai (9,8) dengan lebar 160 px. Fokus punya blok lime dan panah; saat ada sesi berjalan, aksi pertama menjadi **CONTINUE RUN**. Sediakan ruang bawah untuk petunjuk keyboard dan peringatan save. Gunakan wordmark hanya untuk merek. Font bitmap 5×7 dengan langkah 6 px sudah sesuai untuk HUD, dialog, angka, dan label yang berubah. Pertahankan teks sebagai string. Kertas, garis putus-putus, tombol, slider volume, dan panel datar cukup digambar dengan primitive.

**Suara tulisan.** Pemain membaca UI dalam bahasa Inggris. Instruksi menyebut aksi sebenarnya (*LEVEL SELECT*, *RESTART LEVEL*). THE SYSTEM bicara seperti petugas yang menulis catatan singkat. *CHECKPOINT. KEEP YOUR RECEIPT.* mengonfirmasi keberhasilan dahulu; *THE SYSTEM REQUESTS A RECOUNT.* baru muncul setelah kemenangan. Untuk toast, targetkan satu baris maksimal 45 karakter, periksa glyph, dan sisakan area lompatan. Pesan gagal simpan atau muat harus menyebut masalah dan tindakan yang tersedia secara langsung.

## BOB dan umpan balik gerak

**Tahap 29 · Cap checkpoint.** [Atlas 48×16](Content/fx/checkpoint_stamp.png) dan [master berlapis](Art/fx/checkpoint_stamp.ora) memuat tiga pose 16×16. Cap turun, menyentuh checkpoint, lalu meninggalkan centang. Efek mengikuti aktivasi selama 240 ms.

**Tahap 28 · Serpihan struk kematian.** [Atlas PNG 96×24](Content/fx/death_scraps.png) dan [master berlapis](Art/fx/death_scraps.ora) berisi empat sel 24×24. Selama 200 ms pertama setelah BOB mati, tiga sobekan kertas bertinta terpental dari posisi kematian. Pivot (12,24) sejajar dengan kaki BOB dan bagian tengah transparan menjaga wajahnya terlihat.

**Tahap 27 · Debu pendaratan.** [Atlas PNG 48×8](Content/fx/landing_dust.png) dan [master berlapis](Art/fx/landing_dust.ora) memuat empat sel 12×8 dengan pivot (6,8). Saat kaki BOB menyentuh pijakan setelah berada di udara, dua gumpal menyebar dan pecah menjadi serpih di titik kontak. Setiap frame tampil sekitar 45 ms, dengan durasi total 180 ms.

**Tahap 2 · Pose diam BOB.** [Atlas permainan](Content/actors/bob.png) dan [master berlapis OpenRaster](Art/actors/bob.ora) memakai pivot kaki (12,24). Menu menampilkan sel pertama. Saat diam, BOB menahan pose selama dua frame, turun satu piksel, lalu berkedip. Dua belas sel berikutnya membawa pose gerak dari versi sebelumnya.

| Berkas usulan | Sel, animasi, dan pemakaian |
|---|---|
| `actors/bob.png` | Strip 384×24 berisi 16 sel 24×24, pivot kaki (12,24). Urutan yang cocok dengan renderer adalah idle 4, lari 6, naik 1, jatuh 1, mati 4. Idle 250 ms/frame, lari dan mati 100 ms/frame. Bedakan pose melalui kedip, ayunan kaki, tubuh terangkat, mata membesar, dan squash saat mati. Frame mati terakhir ditahan. Hadap kanan, lalu flip untuk kiri. Gunakan idle pertama juga untuk potret menu. |
| `fx/landing_dust.png` | Empat frame 12×8, total sekitar 180 ms, pivot tengah bawah. Dua gumpal kecil bergerak ke samping dari kaki saat mendarat. Efek membantu membaca keberhasilan mendarat di pijakan sempit. |
| `fx/death_scraps.png` | Empat frame 24×24 selama sekitar 200 ms. Tiga potongan berbentuk sobekan struk terpental lalu hilang; pusat kosong memberi ruang untuk ekspresi BOB. Tempel pada posisi kematian. |
| `fx/checkpoint_stamp.png` | Tiga frame 16×16 sekitar 240 ms. Cap turun, menyentuh, lalu meninggalkan centang di checkpoint. Mainkan sekali per aktivasi. |

## Dunia dan platform

**Tahap 22 · Latar Void Neon.** [Rak arsip 320×120](Content/world/bg_void_neon_far.png) bergeser 1 px per 8 px gerak kamera horizontal. [Laci katalog 160×64](Content/world/bg_void_neon_mid.png) memakai transparansi dan bergeser 1 px per 4 px. Rak diselingi lorong kosong dan label map dibuat redup agar kilau Phantom Diver tetap terbaca. [Master rak](Art/world/bg_void_neon_far.ora) dan [master laci](Art/world/bg_void_neon_mid.ora) dapat disunting per lapisan.

**Tahap 21 · Panel Void Neon.** L5 memakai [atlas PNG 128×32](Content/world/tiles_void_neon.png) dan [master OpenRaster berlapis](Art/world/tiles_void_neon.ora). Garis mint di y=0 menandai permukaan pijakan. Jalur sirkuit putus berada di badan panel tinta. Saat platform rapuh memberi peringatan, belahan menyambung antartile dan memotong garis atas. Ketika collision dilepas, hanya serpih yang tersisa sebentar.

**Tahap 20 · Latar Coral Danger.** [Tangki dan pipa jauh 320×120](Content/world/bg_coral_danger_far.png) bergeser 1 px per 8 px gerak kamera horizontal. [Saluran dan katup 160×64](Content/world/bg_coral_danger_mid.png) memakai transparansi dan bergeser 1 px per 4 px. Roda katup memakai koral redup agar ujung duri tetap terbaca di depannya. [Master tangki](Art/world/bg_coral_danger_far.ora) dan [master katup](Art/world/bg_coral_danger_mid.ora) dapat disunting per lapisan.

**Tahap 19 · Pelat Coral Danger.** L4 memakai [atlas PNG 128×32](Content/world/tiles_coral_danger.png) dan [master OpenRaster berlapis](Art/world/tiles_coral_danger.ora). Bibir pelat rata di y=0, dengan paku keling redup pada badan logam. Pada zona duri, modul celah 8 px mengikuti posisi jebakan hingga selebar 16, 24, atau 32 px. Pada platform rapuh, retak tipis melebar melintasi sambungan sebelum pelat pecah menjadi serpih.

**Tahap 16 · Latar Lavender Sky.** [Gugus awan rendah 320×120](Content/world/bg_lavender_sky_far.png) bergeser 1 px per 8 px gerak kamera horizontal. [Penyangga dan kabut 160×64](Content/world/bg_lavender_sky_mid.png) memakai transparansi dan bergeser 1 px per 4 px. Penyangga tipis berwarna ungu redup terlihat di balik jurang. [Master awan](Art/world/bg_lavender_sky_far.ora) dan [master penyangga](Art/world/bg_lavender_sky_mid.ora) dapat disunting per lapisan.

**Tahap 15 · Batu gantung Lavender Sky.** L3 memakai [atlas PNG 128×32](Content/world/tiles_lavender_sky.png) dan [master OpenRaster](Art/world/tiles_lavender_sky.ora) dengan lapisan batu, permukaan, serta tepi dan retakan. Permukaan rata di y=0 dan bayangan ungu tua di bawahnya menegaskan tinggi pijakan. Pada platform rapuh, retak tipis berubah menjadi belahan menyamping, lalu batu pecah menjadi serpih saat collision dilepas.

**Tahap 10 · Latar Candy Pink.** [Kios hadiah 320×120](Content/world/bg_candy_pink_far.png) bergeser 1 px per 8 px gerak kamera horizontal. [Umbul-umbul 160×64](Content/world/bg_candy_pink_mid.png) memakai transparansi dan bergeser 1 px per 4 px. Pita atap dan kain memakai warna merah muda redup agar koin emas tetap menonjol. [Master kios](Art/world/bg_candy_pink_far.ora) dan [master umbul-umbul](Art/world/bg_candy_pink_mid.ora) menyimpan unsur gambar pada lapisan terpisah.

**Tahap 9 · Lantai Candy Pink.** L2 memakai [atlas wafer 128×32](Content/world/tiles_candy_pink.png) dan [master OpenRaster](Art/world/tiles_candy_pink.ora) dengan lapisan wafer, glasir, serta tepi dan retakan. Retak tipis di bawah glasir melebar melintasi dua tile saat platform memberi peringatan. Ketika pijakan runtuh, serpih wafer terlihat sebentar di atas jurang.

**Tahap 4 · Mint Meadow.** L1 memakai [atlas 128×32](Content/world/tiles_mint_meadow.png) dan [master OpenRaster berlapis](Art/world/tiles_mint_meadow.ora). Pada platform rapuh, akar terputus menandai pose awal. Saat dipicu, belahan menyambung ke tile tetangga. Saat collision dilepas, hanya serpih yang terlihat sebentar sebelum jurang kosong. Respawn mengembalikan akar dan permukaan awal.

Buat **lima tileset** bernama `world/tiles_<tema>.png`. Setiap sheet 128×32, 8 kolom × 2 baris, sel 16×16. Baris atas dari kiri: permukaan tengah A/B, bibir kiri/kanan, pijakan tunggal, isi tanah A/B, dasar. Baris bawah: sisi kiri/kanan, sudut bawah kiri/kanan, tiga fase retakan, rongga setelah runtuh. Permukaan atas berada tepat di y=0 sel. Sambungkan tile berulang tanpa garis vertikal yang membuat lantai tampak pecah. Rongga harus memperlihatkan jurang saat platform runtuh.

Setiap tema juga mendapat `world/bg_<tema>_far.png` (320×120, horizon jauh) dan `world/bg_<tema>_mid.png` (160×64 transparan, dekorasi tengah berulang). Buat sambungan kiri/kanan mulus. Pakai kontras rendah dan kosongkan bagian langit di belakang lintasan lompatan. Detail latar memperkenalkan tempat; tepi pijakan harus tetap menjadi garis paling jelas.

**Tahap 5 · Latar Mint Meadow.** [Bukit jauh](Content/world/bg_mint_meadow_far.png) bergeser 1 px per 8 px gerak kamera horizontal. [Pagar dan padang dekat](Content/world/bg_mint_meadow_mid.png) bergeser 1 px per 4 px. Keduanya berulang mendatar dan sejajar dengan dasar layar. [Master bukit](Art/world/bg_mint_meadow_far.ora) dan [master pagar](Art/world/bg_mint_meadow_mid.ora) dapat disunting per lapisan.

| Tema dan file suffix | Motif permukaan, latar, dan tanda khas |
|---|---|
| L1 · `mint_meadow` | Rumput mint di tanah berlapis, bukit bulat dan pagar. Salah satu akar di bawah ubin rapuh terputus; dari atas masih terlihat seperti pijakan biasa. |
| L2 · `candy_pink` | Wafer berlapis dan glasir merah muda, kios hadiah di kejauhan. Simpan sorot emas tajam untuk koin interaktif agar hiasan toko tidak menjadi umpan yang keliru. |
| L3 · `lavender_sky` | Batu lavender menggantung, gugus awan rendah dan penyangga tipis. Buat bagian bawah platform lebih gelap agar ketinggian dan jurang terbaca. |
| L4 · `coral_danger` | Pelat koral bersambungan, pipa dan katup di kejauhan. Celah mekanis menjadi tempat duri muncul. Warna dasar lantai lebih redup daripada duri aktif. |
| L5 · `void_neon` | Panel tinta dengan jalur sirkuit putus, siluet rak arsip di kegelapan. Sisakan ruang gelap di sekitar exit dan penyerang melayang agar petunjuk kecil terlihat. |

## Objek dan semua keluarga jebakan

**Tahap 31 · Integrasi lintas level.** Renderer memilih sprite berdasarkan jenis objek dan statusnya di L1–L5. Bendera checkpoint, pintu, koin, blok jatuh, gerigi rel, duri, dan platform bergerak memakai atlas bersama di setiap level yang memuatnya. Tangkapan renderer pada 320×180 dan 1280×720 diperiksa untuk kelima level. Catatan tahap terdahulu menunjukkan urutan pemasangan awal.

**Tahap 30 · Papan petunjuk.** [PNG 16×16](Content/props/sign.png) dan [master OpenRaster](Art/props/sign.ora) memuat papan terminal dengan simbol prompt dan tiang pendek. Sudut kiri atas papan mengikuti posisi sign dari data level. Panel pesan berada 2 px di atas papan dan mengikuti panjang teks.

**Tahap 23 · Pintu Void Neon.** Kedua pintu palsu L5 memakai tiga sel terakhir [atlas pintu](Content/props/exit_pair.png). Takik kusen terlihat saat menyamar. Sentuhan BOB membuka mata selama 240 ms, lalu pintu padam sampai reset. Pintu asli membuka daun pintunya dalam radius 48 px. Hanya pintu asli yang menampilkan centang saat tersentuh dan pada panel ending.

**Tahap 18 · Piston Lavender Sky.** [Atlas PNG 28×16](Content/traps/piston_head.png) dan [master berlapis](Art/traps/piston_head.ora) berisi tiga segmen kepala 8×16 serta satu modul batang 4×8 di (24,0). Bibir tekan mengisi tiga baris piksel terbawah. Di L3 kepala turun dari y=80 ke y=144, sehingga bibir bawah bertemu lantai pada y=160.

**Tahap 17 · Platform bergerak dan bahaya rel L3.** [Platform](Content/props/moving_platform.png) memakai tiga segmen 16×8. Pijakan 32×8 memakai kedua ujung, dengan segmen tengah untuk bentang lebih panjang. [Gerigi rel](Content/traps/rail_hazard.png) memakai dua pose 16×16 yang berganti setiap 4 px perjalanan. Keduanya mengikuti bounds runtime. [Master platform](Art/props/moving_platform.ora) dan [master gerigi](Art/traps/rail_hazard.ora) menyimpan bentuk dasar dan detail secara terpisah.

**Tahap 14 · Phantom Diver L2 dan L5.** [Atlas PNG 64×16](Content/traps/phantom_diver.png) dan [master berlapis](Art/traps/phantom_diver.ora) memuat empat sel 16×16 berpusat di (8,8). Kilau dua piksel menandai posisi awal. Mata terbuka pada paruh pertama peringatan, lalu sayap terlipat pada paruh kedua. Saat aktif, pose menukik mengikuti posisi jebakan dan menghadap ke arah gerak horizontal.

**Tahap 13 · Peti pegas.** [Atlas PNG 48×16](Content/traps/charge_box.png) dan [master berlapis](Art/traps/charge_box.ora) memuat tiga sel 16×16. Saat peringatan, mata terbuka dan pegas tertekan. Saat serangan, pegas memanjang dan peti mengikuti posisi jebakan. Master menghadap kanan untuk L2 dan dibalik horizontal untuk serangan ke kiri di L5. Respawn mengembalikan pose terkunci.

**Tahap 12 · Blok jatuh Candy Pink.** [Atlas PNG 48×16](Content/traps/falling_block.png) dan [master berlapis](Art/traps/falling_block.ora) berisi tiga sel 16×16. Kedua blok L2 memakai baut terkunci saat diam. Baut terlepas saat peringatan dimulai dan pelat bawah penyok saat blok membentur permukaan solid. Respawn mengembalikan pose awal.

**Tahap 11 · Koin Candy Pink.** [Atlas 32×16](Content/props/coin_pair.png) dan [master berlapis](Art/props/coin_pair.ora) berisi dua baris masing-masing empat frame 8×8. Setiap frame tampil 120 ms. Koin umpan memiliki takik dan kilau samping. Saat dipicu, ujung duri muncul di posisi hazardRect, lalu duri tegak selama serangan aktif.

**Tahap 8 · Pintu keluar L1.** [Atlas PNG 96×32](Content/props/exit_pair.png) dan [master berlapis](Art/props/exit_pair.ora) memuat enam sel 16×32. Di L1 pintu terbuka saat kaki BOB berada dalam radius 48 px dari tengah ambang. Menyentuh zona exit mengonfirmasi kemenangan dan panel hasil menampilkan pintu dengan tanda centang. Tiga sel terakhir disiapkan untuk pintu palsu L5.

**Tahap 7 · Checkpoint L1.** [Atlas PNG 48×32](Content/props/checkpoint.png) dan [master OpenRaster](Art/props/checkpoint.ora) memuat tiga sel 16×32. Pivot (8,32) mengikuti titik respawn. Bendera terlipat terbuka selama 240 ms saat diaktifkan, lalu menampilkan centang selama checkpoint itu menjadi titik respawn aktif.

**Tahap 6 · Duri tersembunyi L1.** [Atlas PNG 32×16](Content/traps/spike_strip.png) dan [master OpenRaster](Art/traps/spike_strip.ora) memuat empat sel 8×16 dengan pivot (4,16). Celah datar menandai posisi duri. Saat peringatan, ujungnya mengintip. Duri tegak selama bahaya aktif, lalu menyisakan punggung logam tumpul sampai respawn.

Ukuran di tabel adalah **modul gambar**. Untuk area yang lebih lebar, ulangi segmen tengah dan pasang tutup ujung. Untuk pintu dan blok, pilih subregion yang sesuai dengan bounds level. Periksa hasil pada jalur permainan asli dengan overlay collision.

| Aset | Spesifikasi untuk ilustrator dan integrasi |
|---|---|
| `props/exit_pair.png` | Enam sel 16×32. Pintu asli tertutup, terbuka, terkonfirmasi; pintu palsu menyamar, bereaksi, padam. Kusen dan gagang sama; versi palsu punya takik di balok atas. Aktifkan animasi konfirmasi hanya pada exit asli. |
| `props/checkpoint.png` | Tiga sel 16×32, pivot tengah bawah. Tiang kecil dengan bendera terlipat, terbuka, bertanda centang. Siluet membedakan status meski tanpa warna. |
| `props/sign.png` | Satu sel 16×16 dengan simbol terminal dan kaki pendek. Letakkan pada posisi sign dan sisakan panel terpisah untuk teks petunjuk. |
| `props/coin_pair.png` | Dua baris × empat kolom, sel 8×8. Baris pertama koin asli berputar; baris kedua koin palsu dengan takik dan kilau menyamping. Loop lambat sekitar 480 ms. Saat umpan bereaksi, tampilkan celah serangan pada hazardRect, yang di L2 dapat berbeda dari posisi koin. |
| Platform rapuh | Pakai tiga tile retakan dari setiap tileset. Fase awal satu garis rambut, fase peringatan belah menyamping, fase runtuh menyisakan serpih. Sejajarkan retak antarsel pada jembatan lebar. Hilangkan permukaan saat collision dilepas. |
| `traps/spike_strip.png` | Empat sel 8×16, pivot tengah bawah. Urutan celah, ujung mengintip, duri tegak, surut. Ulangi horizontal sepanjang zona; peringatan tetap bisa dibedakan dari duri aktif saat beberapa jalur menyembul bergantian. |
| `traps/falling_block.png` | Tiga sel 16×16. Baut diam, baut terlepas, muka bawah penyok setelah benturan. Beri garis berat di bawah blok untuk menunjukkan arah jatuh. |
| `traps/rail_hazard.png` dan `props/moving_platform.png` | Bahaya memakai dua sel 16×16 dengan gerigi bergeser. Platform yang bisa dinaiki memakai tiga segmen 16×8 (ujung kiri, tengah, kanan), permukaan atas rata. Keduanya bergerak mengikuti bounds runtime; garis rel tetap prosedural. Perbedaan siluet menjelaskan mana yang bisa diinjak. |
| `traps/charge_box.png` | Tiga sel 16×16. Peti terkunci, pegas tertekan, pegas melesat. Panah dan mata menghadap kanan pada master; flip menurut arah gerak agar serangan dari belakang terbaca saat dicoba ulang. |
| `traps/piston_head.png` | Kepala 24×16 dengan bibir tekan 3 px, tiga modul 8×16 untuk panjang berbeda. Tambahkan modul batang 4×8 yang dapat diulang secara vertikal. Wajah bawah yang berat membedakannya dari platform gantung. |
| `traps/phantom_diver.png` | Empat sel 16×16 berjangkar di tengah. Kilau 2 px, mata terbuka, sayap terlipat, siluet menukik. Kilau diam tunggal dipakai saat dorman. Balik posisi mata sesuai arah serang; frame aktif mengikuti sapuan diagonal collider. |

## Identitas bunyi

Sintesis yang ada sudah menyediakan tujuh cue dan satu musik loop. Manfaat rekaman/aset audio paling besar ada pada motif khas yang mengikat menu, tanda terima, dan kemenangan. Gunakan motif asli tiga nada pendek. Simpan master lossless dan ekspor WAV PCM 16-bit mono 22.050 Hz untuk efek, konsisten dengan jalur audio saat ini.

| Keluaran | Brief produksi |
|---|---|
| `audio/bgm_menu.wav` | Loop chiptune 8 birama, 120 BPM, sekitar 16 detik dalam 4/4. Melodi kotak ringan, bass tipis, motif tiga nada muncul sekali per putaran. Pastikan akhir menyambung ke awal tanpa klik. Uji dahulu pada slot musik yang tersedia. |
| `audio/bgm_l1_l2.wav`, `bgm_l3_l4.wav`, `bgm_l5.wav` | Tiga aransemen 16 birama dengan motif yang sama. Untuk L1–L2, gunakan bass memantul dan jeda antarkalimat. Pada L3–L4, geser aksen perkusi untuk membangun ketegangan. Pada L5, kurangi harmoni dan pertajam warna digital. Ekspor dari downbeat ke downbeat; pemilihan track per kelompok level memerlukan perubahan pemutar musik saat integrasi. |
| `audio/menu.wav`, `jump.wav`, `land.wav` | Klik tombol seperti mesin kasir (50–90 ms), sapuan naik pendek (80–130 ms), ketukan kertas terlipat (60–100 ms). Pertahankan ruang frekuensi untuk peringatan saat pemain melompat cepat. |
| `audio/trap.wav`, `death.wav` | Kait terbuka 90–150 ms untuk telegraph; stempel menghantam kertas 180–250 ms saat mati. Bedakan ritmenya supaya peringatan terdengar sebelum benturan. |
| `audio/checkpoint.wav`, `complete.wav` | Dua nada pertama motif dengan bunyi cap 180–300 ms untuk checkpoint; motif tiga nada lengkap 600–900 ms untuk exit asli. Uji volume bersama musik, mute, dan respawn berulang. |

## Urutan produksi dan serah terima

1. **Identitas di layar.** Mulai dari wordmark, ikon aplikasi, dan BOB. Tinjau judul bersama maskot pada menu asli; cek empat pilihan, kondisi Continue, dan keterbacaan ikon kecil.
2. **Satu level untuk mengunci gaya.** Buat tileset L1, kedua lapisan latar, platform rapuh, duri, checkpoint, dan exit. Uji satu kematian dan percobaan ulang. Pemain seharusnya bisa menunjuk petunjuk visual yang terlewat pada percobaan pertama.
3. **Perluas ke L2–L5.** Kerjakan aset khas sesuai encounter masing-masing, kemudian vignette, cap, efek, dan audio. Uji pintu palsu, peti dari dua arah, piston di titik terbawah, serta penyelam pada latar terang dan gelap.
4. **Paket sumber.** Sertakan file berlayer dari editor, ekspor PNG/WAV/ICO, dan catatan nama pembuat, lisensi, ukuran sel, urutan frame, pivot, serta loop. Daftarkan ekspor yang dipakai di pipeline MonoGame dan cocokkan region atlas terhadap koordinat integer. Bandingkan hasil sebelum/sesudah pada 1× dan 4×. Simpan hanya aset yang memperjelas objek, memperkuat identitas, atau memberi informasi permainan.
