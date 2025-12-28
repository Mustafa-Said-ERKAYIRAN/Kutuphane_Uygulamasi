using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane_Uygulamasi
{
    internal class Kitap
    {
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public string ISBN { get; set; }
        public bool Durum { get; set; } // true: müsait false: başka birinde
        public int OduncSayisi { get; set; }

        // kuyruk yapısı
        public Kuyruk Rezervasyon { get; set; }

        public Kitap(string ad, string yazar, string isbn)
        {
            Ad = ad;
            Yazar = yazar;
            ISBN = isbn;
            Durum = true;
            OduncSayisi = 0;
            Rezervasyon = new Kuyruk();
        }

        public override string ToString()
        {
            string d = Durum ? "Musait" : "Meşgul";
            return $"{Ad} - {Yazar} ({d}) - [Okunma: {OduncSayisi}]";
        }
    }
}

