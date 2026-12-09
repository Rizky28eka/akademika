# AGENTS.md: Akademika

Ikuti aturan di `../../AGENTS.md`. Berkas ini hanya memuat yang khusus untuk produk ini dan tidak boleh bertentangan dengan aturan root.

## Model

Satu pemesan per instalasi, bukan multi-tenant. Penyesuaian oleh pemesan lewat konfigurasi (nama, logo, warna, isi). Peran (admin akademik, dosen, dosen wali, mahasiswa, pimpinan) adalah kontrol akses dalam satu institusi, bukan pemisahan antar tenant.

## Struktur

- `src/Akademika.Web/`: ASP.NET Core 9 dengan Blazor Server.
- `tests/Akademika.Tests/`: proyek tes xUnit.
- `Akademika.sln` di akar. Perintah: `dotnet build`, `dotnet test`.
- Tanpa Docker. SQL Server Express dipasang manual di VPS.

## Aturan khusus produk

- Jadwal tidak boleh melanggar kendala keras (dosen, ruang, kelompok mahasiswa, kapasitas, jenis ruang); setiap penyuntingan manual divalidasi di server.
- Solver berjalan di latar belakang dengan batas waktu dan dapat dibatalkan; hasil jadwal sebelumnya tidak boleh rusak bila penyelesaian gagal.
- Nilai terkunci tidak boleh diubah tanpa permintaan koreksi yang disetujui dan dicatat di log audit dengan alasan.
- Kursi kelas dialokasikan di dalam transaksi basis data; dilarang menghitung sisa kuota di kode aplikasi lalu menyimpan tanpa penguncian.
- Hak dosen dan mahasiswa dibatasi ke data kelas atau dirinya sendiri, diperiksa di server.
- Perhitungan IP dan IPK memakai bilangan desimal (`decimal`), bukan `double`.
- Tes tidak boleh bergantung pada SQL Server yang harus dipasang; gunakan SQLite atau basis data dalam memori, atau tandai tes integrasi secara terpisah.
- Kerangka ini ditulis di mesin yang memiliki .NET SDK 9 (Homebrew `dotnet@9`); lihat bagian Status di README untuk apa yang sudah diuji.

## Pertanyaan terbuka

- Skala nilai (huruf, angka mutu, batas lulus), batas SKS menurut IP, dan kebijakan mengulang (terbaik atau terbaru) mana yang berlaku di institusi pemesan? Nilai awal belum ditetapkan dan harus berasal dari pemesan, bukan ditebak.
- Apakah institusi memakai model semester (SKS) atau model tingkat kelas (rapor sekolah)? Rancangan saat ini memakai istilah perguruan tinggi (KRS, IPK); perlu konfirmasi pemilik.
