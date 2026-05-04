namespace Cahaya_Klinik
{
    partial class FormInputPasien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNoRM = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtNama = new TextBox();
            numUmur = new NumericUpDown();
            cbJK = new ComboBox();
            txtDiagnosa = new TextBox();
            cbDokter = new ComboBox();
            numBiaya = new NumericUpDown();
            chkStatusRawat = new CheckBox();
            txtNoHP = new TextBox();
            btnSimpan = new Button();
            btnBatal = new Button();
            ((System.ComponentModel.ISupportInitialize)numUmur).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBiaya).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 43);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 0;
            label1.Text = "No RM";
            // 
            // txtNoRM
            // 
            txtNoRM.Location = new Point(212, 36);
            txtNoRM.Name = "txtNoRM";
            txtNoRM.Size = new Size(227, 27);
            txtNoRM.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 83);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 2;
            label2.Text = "Nama";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 123);
            label3.Name = "label3";
            label3.Size = new Size(45, 20);
            label3.TabIndex = 3;
            label3.Text = "Umur";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 168);
            label4.Name = "label4";
            label4.Size = new Size(98, 20);
            label4.TabIndex = 4;
            label4.Text = "Jenis Kelamin";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 209);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 5;
            label5.Text = "Diagnosa";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 244);
            label6.Name = "label6";
            label6.Size = new Size(54, 20);
            label6.TabIndex = 6;
            label6.Text = "Dokter";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(33, 287);
            label7.Name = "label7";
            label7.Size = new Size(45, 20);
            label7.TabIndex = 7;
            label7.Text = "Biaya";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(33, 371);
            label8.Name = "label8";
            label8.Size = new Size(94, 20);
            label8.TabIndex = 8;
            label8.Text = "Status Rawat";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(33, 331);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 9;
            label9.Text = "No HP";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(212, 80);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(226, 27);
            txtNama.TabIndex = 10;
            // 
            // numUmur
            // 
            numUmur.Location = new Point(213, 121);
            numUmur.Name = "numUmur";
            numUmur.Size = new Size(227, 27);
            numUmur.TabIndex = 11;
            // 
            // cbJK
            // 
            cbJK.FormattingEnabled = true;
            cbJK.Items.AddRange(new object[] { "Laki-laki", "Perempuan" });
            cbJK.Location = new Point(213, 165);
            cbJK.Name = "cbJK";
            cbJK.Size = new Size(226, 28);
            cbJK.TabIndex = 12;
            // 
            // txtDiagnosa
            // 
            txtDiagnosa.Location = new Point(214, 202);
            txtDiagnosa.Name = "txtDiagnosa";
            txtDiagnosa.Size = new Size(226, 27);
            txtDiagnosa.TabIndex = 13;
            // 
            // cbDokter
            // 
            cbDokter.FormattingEnabled = true;
            cbDokter.Items.AddRange(new object[] { "Dr. Mark", "Dr. Anna", "Dr. Louis", "Dr.Cahya" });
            cbDokter.Location = new Point(214, 236);
            cbDokter.Name = "cbDokter";
            cbDokter.Size = new Size(226, 28);
            cbDokter.TabIndex = 14;
            // 
            // numBiaya
            // 
            numBiaya.Increment = new decimal(new int[] { 150000, 0, 0, 0 });
            numBiaya.Location = new Point(213, 280);
            numBiaya.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numBiaya.Name = "numBiaya";
            numBiaya.Size = new Size(227, 27);
            numBiaya.TabIndex = 15;
            numBiaya.ThousandsSeparator = true;
            // 
            // chkStatusRawat
            // 
            chkStatusRawat.AutoSize = true;
            chkStatusRawat.Location = new Point(214, 367);
            chkStatusRawat.Name = "chkStatusRawat";
            chkStatusRawat.Size = new Size(105, 24);
            chkStatusRawat.TabIndex = 16;
            chkStatusRawat.Text = "Rawat Inap";
            chkStatusRawat.UseVisualStyleBackColor = true;
            chkStatusRawat.CheckedChanged += chkStatusRawat_CheckedChanged;
            // 
            // txtNoHP
            // 
            txtNoHP.Location = new Point(213, 324);
            txtNoHP.Name = "txtNoHP";
            txtNoHP.Size = new Size(227, 27);
            txtNoHP.TabIndex = 17;
            // 
            // btnSimpan
            // 
            btnSimpan.Location = new Point(417, 433);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(103, 39);
            btnSimpan.TabIndex = 18;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = true;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnBatal
            // 
            btnBatal.Location = new Point(294, 433);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(106, 39);
            btnBatal.TabIndex = 19;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = true;
            btnBatal.Click += btnSimpan_Click;
            // 
            // FormInputPasien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 603);
            Controls.Add(btnBatal);
            Controls.Add(btnSimpan);
            Controls.Add(txtNoHP);
            Controls.Add(chkStatusRawat);
            Controls.Add(numBiaya);
            Controls.Add(cbDokter);
            Controls.Add(txtDiagnosa);
            Controls.Add(cbJK);
            Controls.Add(numUmur);
            Controls.Add(txtNama);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtNoRM);
            Controls.Add(label1);
            Name = "FormInputPasien";
            Text = "Input Data Pasien";
            ((System.ComponentModel.ISupportInitialize)numUmur).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBiaya).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNoRM;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtNama;
        private NumericUpDown numUmur;
        private ComboBox cbJK;
        private TextBox txtDiagnosa;
        private ComboBox cbDokter;
        private NumericUpDown numBiaya;
        private CheckBox chkStatusRawat;
        private TextBox txtNoHP;
        private Button btnSimpan;
        private Button btnBatal;
    }
}