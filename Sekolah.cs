using System;
using System.Collections.Generic;
using System.Text;

namespace sistem_sekolah_PR
{
    public class Sekolah
    {
        public List<Orang> ListOrang = new List<Orang>();
        public void TambahOrang(Orang orang)
        {
            ListOrang.Add(orang);
        }
        public void DaftarOrang()
        {
            Console.WriteLine("=== Daftar Orang di Sekolah ===");
            foreach (var orang in ListOrang)
            {
                orang.Info_Orang();
            }
        }
    }
}
