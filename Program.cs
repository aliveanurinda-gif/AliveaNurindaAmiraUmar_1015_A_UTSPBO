using System;
namespace OOPRide
{
    public abstract class PesananTransportasi
    {
        private string namaPenumpang { get; set; }
        private string idPesanan { get; set; }
        private string lokasiTujuan { get; set; }

        public float jarakKm {  get; set; }
        public float tarifPerKm {  get; set; }

        public void tampilInfo(string namaPenumpang, string idPesanan, string lokasiTujuan)
        {
            this.namaPenumpang = namaPenumpang;
            this.idPesanan = idPesanan;
            this.lokasiTujuan = lokasiTujuan;

            Console.WriteLine($"Nama: {namaPenumpang} | ID: {idPesanan} | Tujuan: {lokasiTujuan}");
        }

        public abstract void hitungTarif(float jarakKm, float tarifPerKm)
        {
            this.jarakKm = jarakKm;
            this.tarifPerKm = tarifPerKm;
            total = jarakKm * tarifPerKm;
        }
    }

    class LayananMotor : PesananTransportasi
    {
        public string namaPenumpang;
        public int idPesananan;
        public string lokasiTujuan;

        public int tarifPerKm;
    }

    class LayananMobil : PesananTransportasi
    {
        public string namaPenumpang;
        public int idPesananan;
        public string lokasiTujuan;

        public int tarifPerKm;
        public int biayaTol;
    }

    class RiwayatPerjalanan
    {
        
    }

    class Program
    {
        static void Main(string[] args)
        {
            PesananTransportasi baru1 = new PesananTransportasi();
            baru1.tampilInfo("Budi", "TRX01", "Stasiun");
            Console.WriteLine();
        }
    }
}