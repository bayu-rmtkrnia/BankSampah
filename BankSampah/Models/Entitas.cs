namespace BankSampah.Models
{
    // ABSTRAKSI: class abstract tidak bisa di-new langsung (new Entitas() -> error).
    // Isinya "kontrak" yang WAJIB diisi oleh class turunannya.
    public abstract class Entitas
    {
        // ENKAPSULASI: field private, hanya bisa diubah lewat property Id
        private int _id;

        public int Id
        {
            get { return _id; }
            set
            {
                if (value < 0)
                    throw new System.ArgumentException("Id tidak boleh negatif");
                _id = value;
            }
        }

        // method abstract: tidak punya isi, turunan WAJIB override
        public abstract void Validasi();

        // method virtual: punya isi default, turunan BOLEH override (POLIMORFISME)
        public virtual string Info()
        {
            return "Data dengan Id " + Id;
        }
    }
}
