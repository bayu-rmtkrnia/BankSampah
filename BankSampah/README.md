# Bank Sampah — Template CRUD Responsi (C# WinForms + PostgreSQL)

Aplikasi contoh bertema Climate Action untuk mencatat setoran sampah: Create, Read, Update, Delete
memakai fungsi PostgreSQL `st_insert`, `st_select`, `st_update`, `st_delete` (pola Modul 8).

## Struktur
```
database.sql            -> tabel kategori & setoran (relasi 1-N), data awal, fungsi CRUD
Models/Entitas.cs       -> abstract class (abstraksi), property Id (enkapsulasi), virtual Info()
Models/Setoran.cs       -> turunan Entitas (inheritance), property + validasi, override (polimorfisme)
Services/Koneksi.cs     -> connection string (private) + GetConnection() (protected)
Services/SetoranService -> turunan Koneksi, method LoadData/Insert/Update/Delete
Form1.cs                -> event button & DataGridView
```

## Cara menjalankan
1. pgAdmin -> buat database `db_banksampah` -> Query Tool -> jalankan `database.sql`.
2. Buka `BankSampah.csproj` di Visual Studio (atau buat project baru bernama **BankSampah** lalu salin file .cs).
3. Project -> Manage NuGet Packages -> install **Npgsql**.
4. Ganti `Password` / `Database` di `Services/Koneksi.cs`.
5. Run (F5).

## Konfigurasi database
`Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=db_banksampah`
