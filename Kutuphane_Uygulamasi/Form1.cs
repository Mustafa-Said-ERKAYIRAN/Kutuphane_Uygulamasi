using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kutuphane_Uygulamasi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        BagliListe kitaplar = new BagliListe();
        BagliListe ogrenciListesi = new BagliListe();
        OzelYigit loglar = new OzelYigit();
        private void Form1_Load(object sender, EventArgs e)
        {
            OrnekVeriYukle();
        }
        private void EkraniGuncelle()
        {
            // 1. Kitapları ListBox'a Yaz
            lstKitaplar.Items.Clear();
            Dugum temp = kitaplar.Bas;
            while (temp != null)
            {
                Kitap k = (Kitap)temp.Veri;
                lstKitaplar.Items.Add(k);
                temp = temp.Sonraki;
            }

            // 2. Öğrencileri ListBox'a Yaz
            lstOgrenciler.Items.Clear();
            Dugum tempOgr = ogrenciListesi.Bas;
            while (tempOgr != null)
            {
                
                Ogrenciler o = (Ogrenciler)tempOgr.Veri;
                lstOgrenciler.Items.Add(o);
                tempOgr = tempOgr.Sonraki;
            }
        }

        private void LoglariYazdir()
        {
            txtLogEkrani.Text = loglar.LoglariGetir();
        }

        private void OrnekVeriYukle()
        {
            kitaplar.Ekle(new Kitap("Sefiller", "Victor Hugo", "111"));
            kitaplar.Ekle(new Kitap("Nutuk", "Atatürk", "222"));
            kitaplar.Ekle(new Kitap("Hobbit", "J.R.R. Tolkien", "333"));
            kitaplar.Ekle(new Kitap("Oyunların Oyuncusu", "Ian M. Banks", "444"));
            kitaplar.Ekle(new Kitap("Kozmik Kuklalar", "Philip K. Dick", "555"));
            kitaplar.Ekle(new Kitap("İnsanın Anlam Arayışı", "Viktor E. Frankl", "666"));
            


            // Senin sınıf ismin 'Ogrenciler' olduğu için:
            ogrenciListesi.Ekle(new Ogrenciler(10, "Ahmet Yılmaz"));
            ogrenciListesi.Ekle(new Ogrenciler(20, "Fatih Dursun"));
            ogrenciListesi.Ekle(new Ogrenciler(30, "Fatma Koçuk"));
            ogrenciListesi.Ekle(new Ogrenciler(40, "Yılmaz Delen"));
            ogrenciListesi.Ekle(new Ogrenciler(50, "Kamil Güner"));
            ogrenciListesi.Ekle(new Ogrenciler(60, "Muratbek Zholonov"));

            EkraniGuncelle();
        }

        //  BUTON İŞLEMLERİ 

        // KİTAP EKLEME
        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            if (txtKitapAd.Text == "" || txtYazar.Text == "" || txtISBN.Text == "")
            {
                MessageBox.Show("Eksik bilgi!");
                return;
            }

            Kitap k = new Kitap(txtKitapAd.Text, txtYazar.Text, txtISBN.Text);
            kitaplar.Ekle(k);

            txtKitapAd.Clear(); txtYazar.Clear(); txtISBN.Clear();
            MessageBox.Show("Kitap Eklendi.");
            EkraniGuncelle();
        }

        // ÖĞRENCİ EKLEME
        private void btnOgrenciEkle_Click(object sender, EventArgs e)
        {
            if (txtOgrenciAd.Text == "" || txtOgrenciNo.Text == "") return;

            try
            {
                int no = int.Parse(txtOgrenciNo.Text);
                
                Ogrenciler o = new Ogrenciler(no, txtOgrenciAd.Text);
                ogrenciListesi.Ekle(o);

                txtOgrenciAd.Clear(); txtOgrenciNo.Clear();
                MessageBox.Show("Öğrenci Eklendi.");
                EkraniGuncelle();
            }
            catch
            {
                MessageBox.Show("Numara sadece sayı olmalı.");
            }
        }

        // ÖDÜNÇ VERME
        private void btnOduncVer_Click(object sender, EventArgs e)
        {
            if (lstKitaplar.SelectedItem == null || lstOgrenciler.SelectedItem == null)
            {
                MessageBox.Show("Seçim yapınız.");
                return;
            }

            Kitap secilenKitap = (Kitap)lstKitaplar.SelectedItem;
            Ogrenciler secilenOgrenci = (Ogrenciler)lstOgrenciler.SelectedItem;

            if (secilenKitap.Durum == true) // Müsaitse
            {
                secilenKitap.Durum = false;
                secilenKitap.OduncSayisi++;
                loglar.Push($"Ödünç: {secilenKitap.Ad}, {secilenOgrenci.Ad}'a verildi.");
                MessageBox.Show("Kitap verildi.");
            }
            else // Doluysa Kuyruğa Ekle
            {
                secilenKitap.Rezervasyon.Ekle(secilenOgrenci);
                loglar.Push($"Sıra: {secilenKitap.Ad} dolu. {secilenOgrenci.Ad} sıraya girdi.");
                MessageBox.Show("Sıraya alındınız.");
            }
            EkraniGuncelle();
            LoglariYazdir();
        }

        // İADE ALMA
        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            if (lstKitaplar.SelectedItem == null) return;
            Kitap k = (Kitap)lstKitaplar.SelectedItem;

            loglar.Push($"İade: {k.Ad} geri geldi.");

            if (!k.Rezervasyon.BosMu())
            {
                // Kuyruktan sıradaki öğrenciyi çek
                Ogrenciler siradaki = (Ogrenciler)k.Rezervasyon.Cikar();
                k.Durum = false;
                k.OduncSayisi++;
                loglar.Push($"Otomatik: Kitap {siradaki.Ad} kişisine devredildi.");
                MessageBox.Show($"Kitap iade alındı ve {siradaki.Ad} kişisine verildi.");
            }
            else
            {
                k.Durum = true;
                MessageBox.Show("Kitap rafa kondu.");
            }
            EkraniGuncelle();
            LoglariYazdir();
        }

        // SIRALAMA
        private void btnSirala_Click(object sender, EventArgs e)
        {
            if (kitaplar.Bas == null) return;

            bool degisim;
            do
            {
                degisim = false;
                Dugum gezgin = kitaplar.Bas;
                while (gezgin.Sonraki != null)
                {
                    Kitap k1 = (Kitap)gezgin.Veri;
                    Kitap k2 = (Kitap)gezgin.Sonraki.Veri;

                    if (k1.OduncSayisi < k2.OduncSayisi)
                    {
                        object temp = gezgin.Veri;
                        gezgin.Veri = gezgin.Sonraki.Veri;
                        gezgin.Sonraki.Veri = temp;
                        degisim = true;
                    }
                    gezgin = gezgin.Sonraki;
                }
            } while (degisim);

            EkraniGuncelle();
            MessageBox.Show("Sıralandı.");
        }
    }
}

