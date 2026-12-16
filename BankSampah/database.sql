-- =====================================================================
--  TEMPLATE DATABASE RESPONSI  (tema contoh: Bank Sampah - Climate Action)
--  Jalankan di pgAdmin: buat database dulu (misal: db_banksampah),
--  lalu klik kanan database -> Query Tool -> paste semua -> Execute (F5)
-- =====================================================================

-- ---------- 1. TABEL (Modul 5: CREATE TABLE + constraint) ----------
DROP TABLE IF EXISTS setoran;
DROP TABLE IF EXISTS kategori;

CREATE TABLE kategori (
    id_kategori   SERIAL PRIMARY KEY,                 -- PK, auto increment
    nama_kategori VARCHAR(50)  NOT NULL UNIQUE,        -- tidak boleh kosong & kembar
    harga_per_kg  INTEGER      NOT NULL DEFAULT 0 CHECK (harga_per_kg >= 0)
);

CREATE TABLE setoran (
    id_setoran    SERIAL PRIMARY KEY,
    nama_penyetor VARCHAR(100) NOT NULL,
    id_kategori   INTEGER      NOT NULL
                  REFERENCES kategori(id_kategori)    -- FK -> relasi one-to-many
                  ON UPDATE CASCADE ON DELETE RESTRICT,
    berat_kg      NUMERIC(6,2) NOT NULL CHECK (berat_kg > 0),
    tanggal       DATE         NOT NULL DEFAULT CURRENT_DATE
);

-- ---------- 2. DATA AWAL (Modul 6: INSERT) ----------
INSERT INTO kategori (nama_kategori, harga_per_kg) VALUES
    ('Plastik', 3000),
    ('Kertas',  2000),
    ('Logam',   8000),
    ('Kaca',    1000);

INSERT INTO setoran (nama_penyetor, id_kategori, berat_kg) VALUES
    ('Budi',  1, 2.5),
    ('Sari',  2, 4.0),
    ('Andi',  3, 1.2);

-- ---------- 3. FUNGSI CRUD (pola Modul 8: st_insert / st_select / st_update / st_delete) ----------

-- CREATE: return 1 kalau berhasil, 0 kalau gagal
CREATE OR REPLACE FUNCTION st_insert(
    _nama_penyetor VARCHAR,
    _id_kategori   INTEGER,
    _berat_kg      NUMERIC
)
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO setoran (nama_penyetor, id_kategori, berat_kg)
    VALUES (_nama_penyetor, _id_kategori, _berat_kg);
    IF FOUND THEN
        RETURN 1;
    ELSE
        RETURN 0;
    END IF;
END
$$;

-- READ: pakai INNER JOIN (Modul 6) biar nama kategori & total harga ikut tampil
CREATE OR REPLACE FUNCTION st_select()
RETURNS TABLE (
    _id_setoran    INTEGER,
    _nama_penyetor VARCHAR,
    _id_kategori   INTEGER,
    _nama_kategori VARCHAR,
    _berat_kg      NUMERIC,
    _total_harga   NUMERIC,
    _tanggal       DATE
)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT s.id_setoran, s.nama_penyetor, s.id_kategori, k.nama_kategori,
           s.berat_kg, s.berat_kg * k.harga_per_kg, s.tanggal
    FROM setoran s
    INNER JOIN kategori k ON s.id_kategori = k.id_kategori
    ORDER BY s.id_setoran ASC;
END
$$;

-- UPDATE
CREATE OR REPLACE FUNCTION st_update(
    _id_setoran    INTEGER,
    _nama_penyetor VARCHAR,
    _id_kategori   INTEGER,
    _berat_kg      NUMERIC
)
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
    UPDATE setoran SET
        nama_penyetor = _nama_penyetor,
        id_kategori   = _id_kategori,
        berat_kg      = _berat_kg
    WHERE id_setoran = _id_setoran;
    IF FOUND THEN
        RETURN 1;
    ELSE
        RETURN 0;
    END IF;
END
$$;

-- DELETE
CREATE OR REPLACE FUNCTION st_delete(_id_setoran INTEGER)
RETURNS INT
LANGUAGE plpgsql
AS $$
BEGIN
    DELETE FROM setoran WHERE id_setoran = _id_setoran;
    IF FOUND THEN
        RETURN 1;
    ELSE
        RETURN 0;
    END IF;
END
$$;

-- Untuk isi ComboBox kategori di form
CREATE OR REPLACE FUNCTION st_select_kategori()
RETURNS TABLE (_id_kategori INTEGER, _nama_kategori VARCHAR)
LANGUAGE plpgsql
AS $$
BEGIN
    RETURN QUERY
    SELECT id_kategori, nama_kategori FROM kategori ORDER BY nama_kategori;
END
$$;

-- ---------- 4. TES CEPAT (jalankan satu-satu kalau mau cek) ----------
-- SELECT * FROM st_select();
-- SELECT st_insert('Rina', 1, 3.5);
-- SELECT st_update(1, 'Budi S', 2, 3.0);
-- SELECT st_delete(3);
