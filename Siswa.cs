using System;
using System.Collections.Generic;
using System.Text;

namespace sistem_sekolah_PR
{
    public class Siswa : Orang
    {
        public string Kelas {  get; set; }
        public Siswa(string nama, int umur, string kelas) : base(nama, umur)
        {
            this.Kelas = kelas;
        }
        public void Belajar()
        {
            Console.WriteLine($"{Nama} sedang belajar");
        }
        public override void Aktivitas()//method aktivitas tapi versi khususnya, dan hanya dilakaukan oleh class Siswa
        {
            Console.WriteLine($"{Nama} (Siswa) sedang belajar dikelas");
        }
    }
    public class SiswaSD : Siswa
    {
        public SiswaSD(string nama, int umur, string kelas) : base(nama, umur, kelas) { 
        
        }

        public void Main()
        {
            Console.WriteLine($"{Nama} seorang siswa SD yang sedang bermain");
        }
        
        public override void Aktivitas()//method aktivitas tapi versi khususnya, dan hanya dilakaukan oleh class siswaSD
        {
            Console.WriteLine($"{Nama} seorang siswa SD yang sedang bermain kasti");
        }


    }
    public class SiswaSMA : Siswa
    {
        public SiswaSMA(string nama, int umur, string kelas) : base(nama, umur, kelas)
        {

        }
        
        public void UjianNasional()
        {
            Console.WriteLine($"{Nama} seorang siswa SMA yang sedang menempuh Ujian Nasional");
        } 
        public override void Aktivitas()//method aktivitas tapi versi khususnya, dan hanya dilakaukan oleh class siswaSMA
        {
            Console.WriteLine($"{Nama} seorang siswa SMA yang sedang sedang fokus untuk masuk perguruan tinggi");
        }
    }
}
