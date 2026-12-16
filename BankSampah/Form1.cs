using System;
using System.Globalization;
using System.Windows.Forms;
using BankSampah.Models;
using BankSampah.Services;

namespace BankSampah
{
    public partial class Form1 : Form
    {
        // Form tidak tahu apa-apa soal connstring/SQL -> semua lewat service (enkapsulasi)
        private readonly SetoranService service = new SetoranService();
        private DataGridViewRow r;   // baris yang sedang dipilih (pola Modul 8)

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                cbKategori.DataSource = service.LoadKategori();
                cbKategori.DisplayMember = "_nama_kategori";
                cbKategori.ValueMember = "_id_kategori";
                cbKategori.SelectedIndex = -1;
                btnLoaddata.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Koneksi FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= READ =================
        private void btnLoaddata_Click(object sender, EventArgs e)
        {
            try
            {
                dgvData.DataSource = null;
                dgvData.DataSource = service.LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Klik baris -> isi textbox (dibutuhkan untuk Update & Delete)
        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                r = dgvData.Rows[e.RowIndex];
                txtNama.Text = r.Cells["_nama_penyetor"].Value.ToString();
                cbKategori.SelectedValue = r.Cells["_id_kategori"].Value;
                txtBerat.Text = r.Cells["_berat_kg"].Value.ToString();
            }
        }

        // ================= CREATE =================
        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Setoran s = new Setoran(txtNama.Text, AmbilIdKategori(), AmbilBerat());
                if (service.Insert(s))
                {
                    MessageBox.Show("Data berhasil diinputkan", "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnLoaddata.PerformClick();
                    BersihkanForm();
                }
            }
            catch (ArgumentException ex)          // error validasi dari property (enkapsulasi)
            {
                MessageBox.Show(ex.Message, "Input tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)                  // error database / lainnya
            {
                MessageBox.Show("Error: " + ex.Message, "Insert FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= UPDATE =================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (r == null)
            {
                MessageBox.Show("Mohon pilih baris data yang akan diupdate", "Good!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Setoran s = new Setoran(txtNama.Text, AmbilIdKategori(), AmbilBerat());
                s.Id = Convert.ToInt32(r.Cells["_id_setoran"].Value);
                if (service.Update(s))
                {
                    MessageBox.Show("Data berhasil diupdate", "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnLoaddata.PerformClick();
                    BersihkanForm();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Input tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Update FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ================= DELETE =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (r == null)
            {
                MessageBox.Show("Mohon pilih baris data yang akan dihapus", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // POLIMORFISME: variabel bertipe Entitas, isinya Setoran -> Info() versi Setoran yang dipanggil
            Entitas data = new Setoran(
                r.Cells["_nama_penyetor"].Value.ToString(),
                Convert.ToInt32(r.Cells["_id_kategori"].Value),
                Convert.ToDecimal(r.Cells["_berat_kg"].Value));

            if (MessageBox.Show("Apakah benar anda ingin menghapus " + data.Info() + " ?", "Hapus data terkonfirmasi",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(r.Cells["_id_setoran"].Value);
                    if (service.Delete(id))
                    {
                        MessageBox.Show("Data berhasil dihapus", "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        btnLoaddata.PerformClick();
                        BersihkanForm();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Delete FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            BersihkanForm();
        }

        // ================= HELPER (private = cuma dipakai di Form ini) =================
        private int AmbilIdKategori()
        {
            if (cbKategori.SelectedValue == null)
                return 0;   // nanti ditolak oleh property IdKategori
            return Convert.ToInt32(cbKategori.SelectedValue);
        }

        private decimal AmbilBerat()
        {
            // terima "2,5" maupun "2.5"
            string teks = txtBerat.Text.Trim().Replace(',', '.');
            decimal hasil;
            if (!decimal.TryParse(teks, NumberStyles.Number, CultureInfo.InvariantCulture, out hasil))
                throw new ArgumentException("Berat harus berupa angka, contoh: 2.5");
            return hasil;
        }

        private void BersihkanForm()
        {
            txtNama.Text = txtBerat.Text = "";
            cbKategori.SelectedIndex = -1;
            r = null;
        }
    }
}
