using System;
using System.Collections.Generic;
using System.Text;

namespace sistem_sekolah_PR
{
    public class Orang
    {
        public string Nama{  get; set; }
        public int Umur {  get; set; }
        public Orang(string nama, int umur)
        {
            this.Nama = nama;
            this.Umur = umur;
        }

        public virtual void Aktivitas()//ini bisa dipanggil sub class agar bisa dimodifikasi sesuai denagan aktivitas spesifik masing masing
        {
            Console.WriteLine($"{Nama} melakukan aktivitas pada umumnya");
        }
        public void Info_Orang()
        {
            Console.WriteLine($"Nama: {Nama}, Umur: {Umur}");
        }
    }
}
