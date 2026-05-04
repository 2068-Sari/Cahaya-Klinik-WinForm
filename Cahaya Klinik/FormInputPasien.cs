using System;
using System.Windows.Forms;

namespace Cahaya_Klinik
{
    public partial class FormInputPasien : Form
    {
        public FormInputPasien()
        {
            InitializeComponent();
        }

        public FormInputPasien(Pasien pasien)
        {
            InitializeComponent();

            txtNoRM.Text = pasien.NoRM;
            txtNama.Text = pasien.Nama;
            numUmur.Value = pasien.Umur;
            cbJK.Text = pasien.JenisKelamin;
            txtDiagnosa.Text = pasien.Diagnosa;
            cbDokter.Text = pasien.Dokter;
            numBiaya.Value = pasien.Biaya;
            chkStatusRawat.Checked = pasien.StatusRawat;
            txtNoHP.Text = pasien.NoHP;
        }
        public Pasien AmbilData()
        {
            return new Pasien
            {
                NoRM = txtNoRM.Text,
                Nama = txtNama.Text,
                Umur = (int)numUmur.Value,
                JenisKelamin = cbJK.Text,
                Diagnosa = txtDiagnosa.Text,
                Dokter = cbDokter.Text,
                Biaya = numBiaya.Value,
                StatusRawat = chkStatusRawat.Checked,
                NoHP = txtNoHP.Text
            };
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkStatusRawat_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}