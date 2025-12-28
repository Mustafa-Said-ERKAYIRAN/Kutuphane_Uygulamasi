using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane_Uygulamasi
{
    public class OzelYigit
    {
        public Dugum Ust; // top

        // stack'e ekleme
        public void Push(object veri)
        {
            Dugum yeni = new Dugum(veri);
            if (Ust == null)
            {
                Ust = yeni;
            }
            else
            {
                yeni.Sonraki = Ust;
                Ust = yeni;
            }
        }

        // logları yazdırmak için
        public string LoglariGetir()
        {
            string metin = "";
            Dugum temp = Ust;
            while (temp != null)
            {
                metin += temp.Veri.ToString() + "\r\n";
                temp = temp.Sonraki;
            }
            return metin;
        }

    }
}
