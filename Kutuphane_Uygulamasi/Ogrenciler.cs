using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane_Uygulamasi
{
    public class Ogrenciler
    {
        public int No { get; set; }
        public string Ad { get; set; }

        public Ogrenciler(int no, string ad)
        {
            this.No = no;
            this.Ad = ad;
        }

        public override string ToString()
        {
            return No + " - " + Ad;
        }
    }
}
