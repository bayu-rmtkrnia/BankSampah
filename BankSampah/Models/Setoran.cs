using System;

namespace BankSampah.Models
{
    // INHERITANCE: Setoran mewarisi Id, Validasi(), dan Info() dari Entitas
    public class Setoran : Entitas
    {
        // ENKAPSULASI: field disembunyikan (private), diakses lewat property
        private string _namaPenyetor;
        private int _idKategori;
        private decimal _beratKg;

        public string NamaPenyetor
        {
            get { return _namaPenyetor; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama penyetor tidak boleh kosong");
                _namaPenyetor = value.Trim();
            }
        }

        public int IdKategori
        {
            get { return _idKategori; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Pilih kategori sampah terlebih dahulu");
                _idKategori = value;
            }
        }

        public decimal BeratKg
        {
            get { return _beratKg; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Berat harus lebih dari 0 kg");
                _beratKg = value;
            }
        }

        // Constructor tanpa parameter
        public Setoran() { }

        // Constructor dengan parameter (Modul 7 - Lab 7.2)
        public Setoran(string namaPenyetor, int idKategori, decimal beratKg)
        {
            NamaPenyetor = namaPenyetor;   // lewat property -> validasi ikut jalan
            IdKategori = idKategori;
            BeratKg = beratKg;
        }

        // POLIMORFISME (override method abstract)
        public override void Validasi()
        {
            // property sudah memvalidasi saat di-set; di sini cek objek kosong
            if (_namaPenyetor == null || _idKategori == 0 || _beratKg == 0)
                throw new InvalidOperationException("Data setoran belum lengkap");
        }

        // POLIMORFISME (override method virtual)
        public override string Info()
        {
            return "Setoran " + NamaPenyetor + " (" + BeratKg + " kg)";
        }
    }
}
