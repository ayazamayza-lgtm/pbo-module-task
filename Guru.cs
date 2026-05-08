using System;
using System.Collections.Generic;
using System.Text;

namespace sistem_sekolah_PR
{
    public class Guru : Orang
    {
        public Guru(string nama, int umur, string mata_pelajaran) : base(nama, umur)
        {
            this.MataPelajaran = mata_pelajaran;
        }
        public string MataPelajaran { get; set; }
        public void Mengajar()
        {
            Console.WriteLine($"{Nama} sedang mengajar {MataPelajaran}");
        }
        public override void Aktivitas()//method aktivitas tapi versi khususnya, dan hanya dilakaukan oleh class Guru
        {
            Console.WriteLine($"{Nama} merupakan seorang guru yang sedang memberikan materi");
        }
    }
    public class GuruMatematika : Guru
    {
        public GuruMatematika(string nama, int umur) : base(nama, umur, "Matematika")
        {

        }

        public void MengajarHitung()
        {
            Console.WriteLine($"{Nama} seorang guru Matematika yang sedang mengajar perkalian dan pembagian");
        }
        public override void Aktivitas()//method aktivitas tapi versi khususnya, dan hanya dilakaukan oleh class GuruMatematika
        {
            Console.WriteLine($"{Nama} seorang guru matematika yang sedang memecahkan teka teki matematika yang mustahil dipecahkan");
        }
    }

    public class GuruBahasa : Guru
    {
        public GuruBahasa(string nama, int umur) : base(nama, umur, "Bahasa Indonesia")
        {

        }
        public void MengajarBahasa()
        {
            Console.WriteLine($"{Nama} seorang guru bahasa yang sedang mengajarkan tata bahasa yang benar");
        }
         public override void Aktivitas()//method aktivitas tapi versi khususnya, dan hanya dilakaukan oleh class GuruBahasa
        {
            Console.WriteLine($"{Nama} seorang guru bahasa sedang merangkai syair ");
        }
    }

}
