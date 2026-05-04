using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Cahaya_Klinik
{
    public partial class FormUtama : Form
    {
        private List<Pasien> daftarPasien = new List<Pasien>();


        public FormUtama()
        {
            InitializeComponent();

            dgvPasien.ColumnHeadersDefaultCellStyle.Font =
        new Font("Segoe UI", 10, FontStyle.Bold);

        daftarPasien.Add(new Pasien
            {
                NoRM = "RM001",
                Nama = "Budi Santoso",
                Umur = 35,
                JenisKelamin = "Laki-laki",
                Diagnosa = "Demam",
                Dokter = "Dr. Mark",
                Biaya = 150000,
                StatusRawat = false,
                NoHP = "081234567890"
            });

            daftarPasien.Add(new Pasien
            {
                NoRM = "RM002",
                Nama = "Siti Aminah",
                Umur = 28,
                JenisKelamin = "Perempuan",
                Diagnosa = "Batuk",
                Dokter = "Dr. Anna",
                Biaya = 200000,
                StatusRawat = false,
                NoHP = "082345678901"
            });

            daftarPasien.Add(new Pasien
            {
                NoRM = "RM003",
                Nama = "Andi Wijaya",
                Umur = 42,
                JenisKelamin = "Laki-laki",
                Diagnosa = "Asam Lambung",
                Dokter = "Dr. Louis",
                Biaya = 350000,
                StatusRawat = true,
                NoHP = "083456789012"
            });

            dgvPasien.DataSource = daftarPasien;
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            using (FormInputPasien frm = new FormInputPasien())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    Pasien pasienBaru = frm.AmbilData();

                    daftarPasien.Add(pasienBaru);

                    dgvPasien.DataSource = null;
                    dgvPasien.DataSource = daftarPasien;
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPasien.CurrentRow != null &&
                dgvPasien.CurrentRow.DataBoundItem is Pasien pasienDipilih)
            {
                using (FormInputPasien frm = new FormInputPasien(pasienDipilih))
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        Pasien dataBaru = frm.AmbilData();

                        pasienDipilih.NoRM = dataBaru.NoRM;
                        pasienDipilih.Nama = dataBaru.Nama;
                        pasienDipilih.Umur = dataBaru.Umur;
                        pasienDipilih.JenisKelamin = dataBaru.JenisKelamin;
                        pasienDipilih.Diagnosa = dataBaru.Diagnosa;
                        pasienDipilih.Dokter = dataBaru.Dokter;
                        pasienDipilih.Biaya = dataBaru.Biaya;
                        pasienDipilih.StatusRawat = dataBaru.StatusRawat;
                        pasienDipilih.NoHP = dataBaru.NoHP;

                        dgvPasien.DataSource = null;
                        dgvPasien.DataSource = daftarPasien;
                    }
                }
            }
        }


        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvPasien.CurrentRow != null &&
                dgvPasien.CurrentRow.DataBoundItem is Pasien pasienDipilih)
            {
                daftarPasien.Remove(pasienDipilih);

                dgvPasien.DataSource = null;
                dgvPasien.DataSource = daftarPasien;
            }
        }

    }
}