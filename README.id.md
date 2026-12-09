<div align="right">

[English](README.md) · **Bahasa Indonesia**

</div>

# Akademika: sistem akademik dengan jadwal bebas bentrok, KRS, nilai, dan rapor

[![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#tech-stack)
[![Blazor](https://img.shields.io/badge/Blazor-512BD4?style=flat-square&logo=blazor&logoColor=white)](#tech-stack)
[![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](#tech-stack)

Akademika mengelola akademik satu sekolah atau kampus kecil: kurikulum, penjadwalan bebas bentrok, kartu rencana studi (KRS), nilai dan transkrip, presensi, dan rapor. Admin menyusun kurikulum dan kelas, solver menghasilkan jadwal tanpa bentrok, mahasiswa mengisi KRS dengan validasi aturan, dosen mengisi presensi dan nilai, dan sistem menghitung IPK, transkrip, dan rapor.

**Bentuk produk:** aplikasi web .NET yang dipakai lewat peramban di jaringan kampus, dengan paket dokumentasi skripsi lengkap. Dibuat untuk satu institusi atau satu sidang skripsi, bukan layanan bersama untuk banyak institusi.

## Daftar isi

- [Latar belakang](#latar-belakang)
- [Peran dan hak akses](#peran-dan-hak-akses)
- [Fitur](#fitur)
- [Manfaat](#manfaat)
- [Referensi desain](#referensi-desain)
- [Arsitektur](#arsitektur)
- [Tech stack](#tech-stack)
- [Model data](#model-data)
- [Alur utama](#alur-utama)
- [Keamanan dan keandalan](#keamanan-dan-keandalan)
- [Pengujian](#pengujian)
- [Fase pengembangan](#fase-pengembangan)
- [Penyesuaian](#penyesuaian)
- [Status](#status)
- [Memulai](#memulai)
- [Penulis](#penulis)

## Latar belakang

Mahasiswa butuh aplikasi yang substansial dengan masalah algoritmik yang jelas. Institusi kecil menyusun jadwal di spreadsheet: dosen atau ruang bentrok, KRS melebihi batas SKS, dan nilai sulit diubah menjadi transkrip yang benar.

Penjadwalan adalah masalah pemenuhan kendala yang klasik, dan aturan akademik (prasyarat, batas SKS, pembobotan nilai) memberi banyak bahan untuk dirancang dan diuji. Bagian sulitnya adalah aturannya, bukan formulirnya: dosen tidak bisa berada di dua ruang sekaligus, mahasiswa tidak bisa mengambil mata kuliah yang prasyaratnya belum lulus, nilai tidak boleh berubah diam-diam setelah dikunci, dan transkrip harus dapat direproduksi dari nilai yang tersimpan.

## Peran dan hak akses

Satu institusi per instalasi, bukan multi-tenant. Peran adalah kontrol akses di dalam satu institusi dan diperiksa di server. Menyembunyikan menu di aplikasi tidak pernah menjadi kontrolnya. Hak dosen dibatasi lagi pada kelasnya sendiri, dan hak mahasiswa pada datanya sendiri.

| Peran | Siapa | Boleh | Tidak boleh |
| --- | --- | --- | --- |
| **Admin akademik** | Staf bagian akademik | Mengelola prodi, mata kuliah, prasyarat, tahun ajaran dan semester, ruang, dosen, kelas dan kuota, skala nilai dan aturan SKS; menjalankan dan menerbitkan jadwal; membuka dan menutup masa KRS; membuka kunci semester tertutup atau nilai terkunci dengan alasan; mengelola pengguna; membaca log audit | Mengisi nilai atau presensi suatu kelas; menyetujui KRS sebagai dosen wali; mengubah atau menghapus log audit |
| **Dosen** | Tenaga pengajar | Melihat kelas dan jadwalnya sendiri; mengisi presensi dan menandai pertemuan batal; mengisi komponen dan nilai kelasnya sendiri sebelum kunci; meminta koreksi setelah kunci dengan alasan; menyatakan preferensi waktu | Melihat atau mengubah kelas dosen lain; mengubah skala nilai; membuka sendiri nilai yang terkunci |
| **Dosen wali** | Dosen yang ditugaskan untuk sekelompok mahasiswa | Melihat KRS, nilai, dan presensi mahasiswa bimbingannya; menyetujui atau menolak KRS dengan catatan; menulis catatan dosen wali pada rapor | Menyetujui KRS mahasiswa yang bukan bimbingannya; mengisi nilai kelas yang tidak diampunya |
| **Mahasiswa** | Mahasiswa terdaftar | Melihat profil, jadwal, KRS, nilai, presensi, transkrip, dan rapor sendiri; mengisi, mengubah, dan membatalkan KRS dalam masa yang ditentukan | Melihat data mahasiswa lain; mengubah nilai atau presensi; mengisi KRS di luar masa KRS atau melebihi batas SKS |
| **Pimpinan** | Pimpinan institusi atau prodi | Melihat dasbor, laporan, dan transkrip lintas prodi (hanya baca) | Mengubah data apa pun |
| **Pemeriksa publik** (tanpa login) | Siapa pun yang memegang transkrip | Memeriksa kode verifikasi transkrip dan melihat apakah cocok dengan dokumen yang diterbitkan | Melihat nilai; halaman hanya menampilkan nama mahasiswa, tanggal terbit, dan hasil sah atau tidak sah |

Aksi sensitif (membuka kunci semester, membuka kunci atau mengoreksi nilai, menerbitkan jadwal di semester berjalan, mengubah skala nilai, menerbitkan transkrip) selalu masuk log audit dengan siapa, apa, mengapa, dan kapan.

## Fitur

**Kurikulum dan data induk**
- Program studi, mata kuliah dengan SKS, semester, dan prasyarat (satu atau banyak, dengan pemeriksaan siklus).
- Prasyarat dapat mensyaratkan nilai minimum, bukan hanya "lulus"; pemeriksaan memakai hasil terbaik mahasiswa menurut kebijakan mengulang.
- Versi mata kuliah per kurikulum: mahasiswa tetap memakai kurikulum tahun masuknya, sehingga perubahan kurikulum kemudian tidak menulis ulang persyaratannya.
- Tahun ajaran dan semester dengan status (direncanakan, berjalan, ditutup); data semester tertutup tidak dapat diubah tanpa pembukaan kunci yang tercatat.
- Dosen, ruang (kapasitas, jenis seperti ruang kuliah atau laboratorium), dan kelas dengan kuota; satu kelas dapat diampu beberapa dosen (team teaching) dengan porsi masing-masing.
- Impor mahasiswa dari CSV dengan pratinjau, validasi per baris, dan laporan baris gagal; impor ulang tidak membuat duplikat (NIM sebagai kunci).

**Penjadwalan bebas bentrok**
- Kendala keras: dosen, ruang, atau kelompok mahasiswa tidak bisa dipesan ganda pada slot yang sama; kapasitas dan jenis ruang dipenuhi; kelas ditempatkan di dalam hari dan jam kuliah pada kalender; sesi satu kelas yang harus berurutan tetap berurutan.
- Kendala lunak: preferensi waktu dosen, jeda antar sesi, sebaran hari, dan batas sesi per hari, masing-masing berbobot dari konfigurasi.
- Penempatan tetap: sebagian kelas dapat dipaku ke slot atau ruang sebelum penyelesaian, dan solver bekerja di sekitarnya.
- Solver memakai pemrograman kendala dan menjelaskan kegagalan (kendala mana yang bertabrakan, misalnya "dosen X punya 14 jam kelas tetapi hanya 12 slot kosong") bila tidak ada solusi.
- Penyelesaian berjalan di latar belakang dengan batas waktu dan dapat dibatalkan; solusi terbaik yang ditemukan sejauh itu disimpan bila batas waktu tercapai, dan ditandai tidak optimal.
- Penyuntingan manual tetap divalidasi; perubahan yang melanggar kendala keras ditolak beserta alasannya. Jadwal yang sudah terbit hanya bisa diubah lewat penyuntingan yang divalidasi dan dicatat di log audit, dan mahasiswa serta dosen yang terdampak diberi tahu.

**Kartu rencana studi (KRS)**
- Masa KRS dengan tenggat; batas SKS berdasarkan IP semester sebelumnya (tabel dari konfigurasi).
- Memvalidasi prasyarat, kuota kelas, dan bentrok pada jadwal mahasiswa sendiri; kelas penuh menawarkan daftar tunggu, dan kursi yang kosong diberikan ke mahasiswa pertama di daftar yang KRS-nya masih valid.
- Persetujuan dosen wali, perubahan selama masa ubah, dan pembatalan dengan jejak.
- Kursi terakhir sebuah kelas dialokasikan secara atomik: dua mahasiswa yang mengajukan bersamaan tidak pernah sama-sama mendapatkannya.
- Mahasiswa yang punya blokir (misalnya status administrasi belum dikonfirmasi) tidak bisa mengajukan; blokir diatur admin akademik, tidak dihitung di sini.

**Nilai dan transkrip**
- Komponen berbobot (tugas, UTS, UAS) dikonversi ke huruf dan angka mutu dari tabel konfigurasi; bobot harus berjumlah 100 sebelum kelas dapat dinilai.
- Nilai terkunci setelah tenggat; koreksi setelah kunci hanya lewat permintaan dengan alasan dan persetujuan.
- IP semester, IPK, dan transkrip PDF dengan kode verifikasi; mata kuliah yang diulang memakai kebijakan (terbaik atau terbaru).
- Nilai belum lengkap (E untuk belum selesai) dipisahkan dari nilai gagal dan dikeluarkan dari IPK sampai diselesaikan.
- Transkrip dapat direproduksi: ia mencatat versi nilai yang dipakai, sehingga penerbitan ulang transkrip yang sama kemudian memberi angka yang sama kecuali ada koreksi yang disetujui.

**Presensi dan rapor**
- Presensi per pertemuan (hadir, izin, sakit, alpa) dengan ringkasan persentase dan batas minimum untuk ikut ujian.
- Rapor semester per mahasiswa berisi nilai, presensi, dan catatan dosen wali; cetak PDF.
- Pertemuan yang tidak terlaksana ditandai agar tidak masuk penyebut presensi.
- Presensi dapat dikoreksi dosen dalam jendela waktu tertentu; setelahnya hanya dengan pembukaan kunci dan alasan.

**Administrasi dan modul**
- Pengguna dan peran, dengan akun dosen dan mahasiswa terhubung ke datanya.
- Log audit yang hanya bisa ditambah untuk pembukaan kunci, koreksi nilai, penerbitan jadwal, dan penerbitan transkrip.
- Notifikasi email (keputusan KRS, perubahan jadwal, pengingat kunci nilai); email dapat dimatikan lewat konfigurasi.
- Laporan: keterisian KRS per kelas, kelengkapan pengisian nilai per dosen dan prodi, mahasiswa di bawah presensi minimum, mahasiswa mendekati batas SKS; ekspor CSV dan PDF.

**Peran dalam satu usaha:** admin akademik, dosen, dosen wali, mahasiswa, dan pimpinan (hanya lihat). Satu pemesan per instalasi, bukan multi-tenant.

**Paket dokumentasi skripsi:** spesifikasi kebutuhan, ERD, use case, diagram aktivitas KRS, model kendala penjadwalan, hasil waktu solver, dan kasus uji.

## Manfaat

**Bagi mahasiswa (penulis skripsi):** aplikasi dengan inti algoritmik yang terukur dan dokumentasi lengkap untuk sidang.

**Bagi pemesan:** jadwal bebas bentrok, KRS yang tertib, dan transkrip yang benar.

**Bagi pengguna akhir:** dosen dan mahasiswa melihat jadwal, nilai, dan presensi di satu tempat.

## Referensi desain

Mengikuti `../../refrensi-design/web/dashboard/dashboard-veltrix-business-overview.png`. Yang terlihat di gambar: bilah samping gradasi teal dengan kelompok menu (Menu, Finance, Tools) dan item aktif berlatar putih, sapaan di bagian atas dengan ikon bel dan pencarian serta tombol teal, tiga kartu angka berwarna pastel (cyan, biru, merah muda) dengan grafik mini, kartu saldo, grafik garis dengan tooltip, tabel transaksi, dan daftar target dengan bilah progres. Ditiru: dasbor akademik dengan kartu angka pastel (jumlah mahasiswa, KRS terisi, nilai belum masuk), grafik progres pengisian nilai per prodi, tabel jadwal, dan bilah progres untuk kelengkapan nilai. Acuan gaya, bukan disalin persis.

## Arsitektur

```mermaid
flowchart LR
    A["Blazor Server"] --> B["ASP.NET Core"]
    B --> C[("SQL Server Express")]
    B --> D["Modul kurikulum, KRS, nilai, presensi"]
    B --> E["Layanan penjadwalan<br/>OR-Tools CP-SAT di hosted service"]
    B --> F["QuestPDF<br/>transkrip, rapor"]
    B --> G["Adaptor email"]
    H["Pemeriksaan transkrip publik"] --> B
```

## Tech stack

Pemakainya staf akademik dan dosen di laptop dalam jaringan kampus, dan mahasiswa lewat peramban. Jaringan internal yang stabil cocok untuk Blazor Server (koneksi persisten), dan institusi berbasis Windows condong ke SQL Server.

| Lapisan | Teknologi | Alasan |
| --- | --- | --- |
| UI | Blazor Server | Satu bahasa (C#) di klien dan server; interaksi tabel dan formulir cepat di jaringan kampus. |
| Backend | ASP.NET Core 9 | Dependency injection, validasi, dan otorisasi berbasis kebijakan yang matang. |
| Basis data | SQL Server Express, satu basis data per pesanan | Umum di institusi berbasis Windows; gratis untuk beban kecil. Bukan multi-tenant. |
| ORM dan migrasi | Entity Framework Core | Skema tercatat dan dapat diulang. |
| Penjadwalan | Google OR-Tools CP-SAT | Solver kendala yang matang untuk kendala keras dan lunak. |
| Dokumen | QuestPDF | Transkrip dan rapor PDF dari kode. |
| Pekerjaan latar belakang | ASP.NET Core hosted service | Pembuatan jadwal berjalan di latar belakang tanpa memblokir pengguna. |
| Integrasi | Email lewat adaptor | Dapat dimatikan lewat konfigurasi. |

Versi pada kerangka: .NET SDK 9.0 (dipasang dengan Homebrew `dotnet@9`), ASP.NET Core 9, Entity Framework Core 9 (penyedia SQL Server), xUnit untuk tes. OR-Tools dan QuestPDF tercantum di stack tetapi belum direferensikan oleh proyek.

## Model data

StudyProgramme, Course, Prerequisite, Curriculum, AcademicYear, Semester, Class, Lecturer, Room, TimeSlot, Schedule, Student, Enrolment, EnrolmentDetail, WaitingListEntry, Meeting, Attendance, GradeComponent, Grade, GradeScale, Transcript, User, Role, AuditLog.

Belum ada entitas di kode; model data di atas adalah rencana.

## Alur utama

- **KRS:** `draf`, `diajukan`, `disetujui dosen wali`, `final`; cabang `ditolak` (perbaiki dan ajukan ulang) dan `dibatalkan`; kelas penuh memasukkan baris ke `daftar tunggu`.
- **Jadwal:** `draf`, `terselesaikan`, `ditinjau`, `terbit`, dengan cabang `tanpa solusi` (laporan kendala) dan `batas waktu tercapai` (terbaik yang ditemukan, ditandai tidak optimal).
- **Nilai:** `diisi`, `terkunci`, `koreksi diminta`, `disetujui` atau `ditolak`.
- **Semester:** `direncanakan`, `berjalan`, `ditutup`; pembukaan kembali adalah pembukaan kunci yang diaudit.
- **Transkrip:** permintaan, hitung dari versi nilai, cetak PDF dengan kode verifikasi, terbitkan, catat di log audit; pemeriksaan publik membandingkan kode dengan catatan yang diterbitkan.

## Keamanan dan keandalan

- Dosen hanya mengisi nilai dan presensi kelasnya sendiri; mahasiswa hanya melihat datanya sendiri; dosen wali hanya melihat mahasiswa bimbingannya; diperiksa di server.
- Nilai terkunci; perubahan berikutnya ditulis ke log audit dengan alasan.
- Pembuatan jadwal berjalan di latar belakang dengan batas waktu dan dapat dibatalkan; hasil sebelumnya tetap aman.
- Transkrip memuat kode verifikasi; cadangan harian dengan uji pemulihan.
- Kata sandi di-hash oleh hasher ASP.NET Core Identity; gagal masuk berulang mengunci akun untuk sementara.
- Kursi KRS dialokasikan di dalam transaksi, sehingga pengajuan serentak tidak dapat menjual kelas melebihi kuota.
- Rahasia (connection string, kredensial email) hanya ada di konfigurasi server; repositori hanya memuat `.env.example` tanpa nilai.

## Pengujian

Tes unit untuk IP semester, IPK, konversi nilai, dan batas SKS; tes solver pada data kecil dengan jawaban yang diketahui dan pada data besar untuk waktu penyelesaian; kasus tanpa solusi; tes konkurensi KRS pada kelas yang hampir penuh; prasyarat berantai dan siklus; akses lintas peran; kasus uji terdokumentasi untuk sidang.

Yang ada sekarang: satu proyek tes xUnit dengan tes asap. Selain itu belum ada yang diuji.

## Fase pengembangan

1. Data induk, kurikulum, dan peran.
2. Penjadwalan dengan solver dan penyuntingan manual.
3. KRS dengan validasi aturan.
4. Nilai, transkrip, presensi, dan rapor.

## Penyesuaian

Nama institusi, logo, warna, skala nilai, batas SKS, bobot kendala penjadwalan, format transkrip dan rapor, serta kalender akademik, lewat konfigurasi.

## Status

Kerangka proyek sudah terpasang, berhasil dibangun, dan tesnya lulus: aplikasi ASP.NET Core 9 Blazor Server (`src/Akademika.Web`) dengan `DbContext` Entity Framework Core yang baru berisi tabel log audit, serta proyek xUnit (`tests/Akademika.Tests`) dengan dua tes, plus CI. Fitur belum diimplementasikan. Belum ada migrasi, dan aplikasi belum pernah dijalankan terhadap SQL Server (tes memakai SQLite dalam memori untuk lapisan data).

## Memulai

### Prasyarat

- .NET SDK 9.0 (diuji dengan 9.0.124 yang dipasang lewat `brew install dotnet@9`)
- SQL Server Express 2022 atau lebih baru, hanya untuk menjalankan aplikasi pada basis data sungguhan (tidak perlu untuk tes)

### Build dan tes

```bash
dotnet build
dotnet test                # teruji: 2 tes lulus
```

### Menjalankan

```bash
dotnet run --project src/Akademika.Web   # teruji: menyajikan halaman beranda di http://localhost:5293
```

Isi `ConnectionStrings__Default` (lihat `.env.example`) untuk mengarah ke SQL Server. Menjalankan terhadap SQL Server belum diuji di sini: mesin pembuat tidak punya SQL Server, dan belum ada migrasi.

### Penerapan dan layanan pendukung

Belum diuji. SQL Server Express dipasang manual di VPS dan aplikasi berjalan di belakang reverse proxy. Kontainerisasi dibuat manual di VPS dan bukan bagian repositori ini.

## Penulis

**Rizky Eka Haryadi**  
[GitHub](https://github.com/Rizky28eka) · [LinkedIn](https://www.linkedin.com/in/rizky28eka/) · [Portfolio](https://heyeka.io)
