
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane_Uygulamasi
{
    public class BagliListe
    {
        public Dugum Bas; // head

        public BagliListe()
        {
            Bas = null;
        }

        public void Ekle(object veri)
        {
            Dugum eleman = new Dugum(veri);
            if (Bas == null)
            {
                Bas = eleman;
            }
            else
            {
                // sona kadar git
                Dugum temp = Bas;
                while (temp.Sonraki != null)
                {
                    temp = temp.Sonraki;
                }
                temp.Sonraki = eleman;
            }
        }
    }
}
