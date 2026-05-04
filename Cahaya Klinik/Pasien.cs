using System;

namespace Cahaya_Klinik
{
    public class Pasien
    {
        public string? NoRM { get; set; }
        public string? Nama { get; set; }
        public int Umur { get; set; }
        public string? JenisKelamin { get; set; }
        public string? Diagnosa { get; set; }
        public string? Dokter { get; set; }
        public decimal Biaya { get; set; }
        public bool StatusRawat { get; set; }
        public string? NoHP { get; set; }
    }
}