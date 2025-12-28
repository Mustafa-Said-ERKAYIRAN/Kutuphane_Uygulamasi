
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kutuphane_Uygulamasi
{
    public class Kuyruk
    {
        public Dugum On;  // front
        public Dugum Arka; // rear

        public void Ekle(object veri)
        {
            Dugum yeni = new Dugum(veri);
            if (On == null)
            {
                On = yeni;
                Arka = yeni;
            }
            else
            {
                Arka.Sonraki = yeni;
                Arka = yeni;
            }
        }

        public object Cikar()
        {
            if (On == null) return null;

            object veri = On.Veri;
            On = On.Sonraki;

            if (On == null) Arka = null;

            return veri;
        }

        public bool BosMu()
        {
            return On == null;
        }
    }
}
