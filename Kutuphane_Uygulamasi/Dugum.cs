using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane_Uygulamasi
{
    //Düğüm Sınıfı
    public class Dugum
    {
        public object Veri;
        public Dugum Sonraki;

        public Dugum(object veri)
        {
            this.Veri = veri;
            this.Sonraki = null;
        }
    }
}

