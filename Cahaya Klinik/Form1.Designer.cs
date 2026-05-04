namespace Cahaya_Klinik
{
    partial class FormUtama
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            dgvPasien = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvPasien).BeginInit();
            SuspendLayout();
            // 
            // btnTambah
            // 
            btnTambah.Location = new Point(102, 46);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(120, 40);
            btnTambah.TabIndex = 0;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = true;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(309, 46);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(120, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.Location = new Point(491, 46);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(120, 40);
            btnHapus.TabIndex = 2;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = true;
            btnHapus.Click += btnHapus_Click;
            // 
            // dgvPasien
            // 
            dgvPasien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPasien.Location = new Point(97, 136);
            dgvPasien.Name = "dgvPasien";
            dgvPasien.RowHeadersWidth = 51;
            dgvPasien.Size = new Size(548, 292);
            dgvPasien.TabIndex = 3;
            // 
            // FormUtama
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 503);
            Controls.Add(dgvPasien);
            Controls.Add(btnHapus);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Name = "FormUtama";
            Text = "Data Pasien Klinik";
            ((System.ComponentModel.ISupportInitialize)dgvPasien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
        private DataGridView dgvPasien;
    }
}
