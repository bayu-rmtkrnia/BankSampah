namespace BankSampah
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblNama = new System.Windows.Forms.Label();
            this.lblKategori = new System.Windows.Forms.Label();
            this.lblBerat = new System.Windows.Forms.Label();
            this.txtNama = new System.Windows.Forms.TextBox();
            this.cbKategori = new System.Windows.Forms.ComboBox();
            this.txtBerat = new System.Windows.Forms.TextBox();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnLoaddata = new System.Windows.Forms.Button();
            this.dgvData = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();
            //
            // lblJudul
            //
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblJudul.Location = new System.Drawing.Point(24, 16);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Text = "Bank Sampah - Data Setoran";
            //
            // lblNama
            //
            this.lblNama.AutoSize = true;
            this.lblNama.Location = new System.Drawing.Point(28, 78);
            this.lblNama.Name = "lblNama";
            this.lblNama.Text = "Nama Penyetor";
            //
            // lblKategori
            //
            this.lblKategori.AutoSize = true;
            this.lblKategori.Location = new System.Drawing.Point(28, 114);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Text = "Kategori Sampah";
            //
            // lblBerat
            //
            this.lblBerat.AutoSize = true;
            this.lblBerat.Location = new System.Drawing.Point(28, 150);
            this.lblBerat.Name = "lblBerat";
            this.lblBerat.Text = "Berat (kg)";
            //
            // txtNama
            //
            this.txtNama.Location = new System.Drawing.Point(150, 75);
            this.txtNama.Name = "txtNama";
            this.txtNama.Size = new System.Drawing.Size(220, 23);
            this.txtNama.TabIndex = 0;
            //
            // cbKategori
            //
            this.cbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbKategori.Location = new System.Drawing.Point(150, 111);
            this.cbKategori.Name = "cbKategori";
            this.cbKategori.Size = new System.Drawing.Size(220, 23);
            this.cbKategori.TabIndex = 1;
            //
            // txtBerat
            //
            this.txtBerat.Location = new System.Drawing.Point(150, 147);
            this.txtBerat.Name = "txtBerat";
            this.txtBerat.Size = new System.Drawing.Size(220, 23);
            this.txtBerat.TabIndex = 2;
            //
            // btnInsert
            //
            this.btnInsert.Location = new System.Drawing.Point(400, 72);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(100, 45);
            this.btnInsert.TabIndex = 3;
            this.btnInsert.Text = "Insert";
            this.btnInsert.Click += new System.EventHandler(this.btnInsert_Click);
            //
            // btnUpdate
            //
            this.btnUpdate.Location = new System.Drawing.Point(510, 72);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 45);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(620, 72);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 45);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(400, 127);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(320, 45);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Bersihkan Form";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // dgvData
            //
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.Location = new System.Drawing.Point(28, 190);
            this.dgvData.MultiSelect = false;
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvData.Size = new System.Drawing.Size(692, 260);
            this.dgvData.TabIndex = 7;
            this.dgvData.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellClick);
            //
            // btnLoaddata
            //
            this.btnLoaddata.Location = new System.Drawing.Point(600, 462);
            this.btnLoaddata.Name = "btnLoaddata";
            this.btnLoaddata.Size = new System.Drawing.Size(120, 32);
            this.btnLoaddata.TabIndex = 8;
            this.btnLoaddata.Text = "Load Data";
            this.btnLoaddata.Click += new System.EventHandler(this.btnLoaddata_Click);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(750, 510);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblNama);
            this.Controls.Add(this.lblKategori);
            this.Controls.Add(this.lblBerat);
            this.Controls.Add(this.txtNama);
            this.Controls.Add(this.cbKategori);
            this.Controls.Add(this.txtBerat);
            this.Controls.Add(this.btnInsert);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.btnLoaddata);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bank Sampah";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblJudul;
        private System.Windows.Forms.Label lblNama;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.Label lblBerat;
        private System.Windows.Forms.TextBox txtNama;
        private System.Windows.Forms.ComboBox cbKategori;
        private System.Windows.Forms.TextBox txtBerat;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnLoaddata;
        private System.Windows.Forms.DataGridView dgvData;
    }
}
