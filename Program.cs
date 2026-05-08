namespace sistem_sekolah_PR
{
    public class Program
    {
        static void Main(string[] args)
        {
            //OBJEK SEKOLAH

            Sekolah sekolah = new Sekolah();

            //BEBERAPA OBJEK ORANG

            Orang orang1 = new Orang("Dewa", 19);
            SiswaSD orang2 = new SiswaSD("Dewi", 10, "4A");
            SiswaSMA orang3 = new SiswaSMA("Sugo", 18, "12 Teknik");
            Guru orang4 = new Guru("Hamdan", 40, "Sejarah");
            GuruMatematika orang5 = new GuruMatematika("Lamda", 38);

            //TAMBAHKAN KE SEKOLAH

            sekolah.TambahOrang(orang2);
            sekolah.TambahOrang(orang3);
            sekolah.TambahOrang(orang4);
            sekolah.TambahOrang(orang5);

            //TAMPILKAN SEMUA DATA

            sekolah.DaftarOrang();

            //POLYMORPHISM
            Console.WriteLine("--POLYMORPHISM--");
            foreach (var Orang in sekolah.ListOrang)
            {
                Orang.Aktivitas();
            }// ini memanggil aktivitas orang yang ada di data sekolah sesuai dengan override yang ada di method aktivitas

            //PANGGIL METHOD KHUSUS
            Console.WriteLine("--Method khusus--");
            orang2.Main();
            orang3.UjianNasional();
            orang5.MengajarHitung();


            Console.WriteLine("No 1 ");

            orang4.Aktivitas();

            orang2.Aktivitas();


            Console.WriteLine("No 2 ");
            orang5.MengajarHitung();

            Console.WriteLine("No 3 ");
            orang5.Info_Orang();
            Console.WriteLine($"Mengajar: {orang5.MataPelajaran}");

            Console.WriteLine("No 4 ");
            orang3.UjianNasional();

            Console.WriteLine("No 5 ");
            Orang orang6 = new SiswaSD("jono", 12, "6C");
            orang6.Aktivitas();
            








        }
    }
}
