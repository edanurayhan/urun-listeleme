using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static ürünlisteleme_form.Form1.urunlerListesi;

namespace ürünlisteleme_form
{
    public partial class Form1 : Form
    {

        public urunlerListesi urunListesi = new urunlerListesi();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

            // DataGridView sütunlarını tanımlıyoruz
            dataGridView1.Columns.Clear(); // Var olan sütunları temizliyoruz
            dataGridView1.Columns.Add("Kod", "Kod");      // İlk sütun - Kod
            dataGridView1.Columns.Add("Ad", "Ad");        // İkinci sütun - Ad
            dataGridView1.Columns.Add("Fiyat", "Fiyat");  // Üçüncü sütun - Fiyat


        }
        private void button2_Click(object sender, EventArgs e)
        { //sil kısmındaki bul butonu

            // kullanıcıdan kodu burda alıyoruz
            int kod = Convert.ToInt32(textBox4.Text);

            // Ürünü burda bul metoduyla buluyoruz
            urunler urun = urunListesi.Bul(kod);

            if (urun != null)
            {
                // bulunan ürünü datagridviewe aktarıyoruz
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (Convert.ToInt32(dataGridView1.Rows[i].Cells["Kod"].Value) == kod)
                    {
                        dataGridView1.Rows[i].Selected = true;
                        break;
                    }
                }
                MessageBox.Show("Ürün bulundu: " + urun.ad);
            }
            else
            {
                MessageBox.Show("Ürün bulunamadı!");
            }
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void b_güncelle_Click(object sender, EventArgs e)
        { //fiyat güncelleme butonu
            
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    // seçtiğimiz satırdaki kodu ve güncel fiyatı alıyoruz
                    int kod = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Kod"].Value);
                    double yeniFiyat = Convert.ToDouble(textBox9.Text); // Güncel fiyatın girildiği TextBox

                    // Ürünün fiyatını burda güncelle motuduyla güncelliyoruz
                    bool guncellendi = urunListesi.guncelle(kod, yeniFiyat);
                    if (guncellendi)
                    {
                        // datagridviewdeki fiyatı güncelliyoruz
                        dataGridView1.SelectedRows[0].Cells["Fiyat"].Value = yeniFiyat;
                        MessageBox.Show("Ürün fiyatı başarıyla güncellendi!");
                    }
                    else
                    {
                        MessageBox.Show("Ürün bulunamadı!");
                    }

                    // textboxları temizliyoruz
                    textBox3.Clear();
                    textBox4.Clear(); 
                }
                else
                {
                    MessageBox.Show("Lütfen güncellemek istediğiniz ürünü seçin.");
                }
            


        }
        private void button3_Click(object sender, EventArgs e)
        {   //fiyat güncelleme panelindeki bul butonu
            
                // kullanıcıdan kodu alıyoruz
                int kod = Convert.ToInt32(textBox7.Text); 

                // kodu girilen ürünü listeden buluyoruz
                urunler urun = urunListesi.Bul(kod);

                if (urun != null)
                 {// ürünü bulduysa fiyat bilgisini textbox3 e yazdırıyoruz
                  textBox9.Text = urun.fiyat.ToString();

                     // bulunan ürünü datagridviewde seçiyoruz
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        if (Convert.ToInt32(dataGridView1.Rows[i].Cells["Kod"].Value) == kod)
                        {
                            dataGridView1.Rows[i].Selected = true;
                            break;
                        }
                    }
                    MessageBox.Show("Ürün bulundu: " + urun.ad);
                }
                else
                {
                    MessageBox.Show("Ürün bulunamadı!");
                }
            

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void b_ekle_Click(object sender, EventArgs e)
        { // ürün ekleme panelindeki ekle butonu
            int kod; 

            // kod textbox ına girilen değeri int mi string mi onu tryparse ile denetliyoruz
            if (!int.TryParse(textBox1.Text, out kod))
            {
                MessageBox.Show("Lütfen 'Kod' alanına yalnızca sayısal bir değer girin!", "Geçersiz Kod", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // yanlış değer girilmişse ekleme işlemini sonlandırıyoruz
            }

            string ad = textBox2.Text;

            double fiyat;

            //fiyat textbox ına girilen değeri double mi string mi onu tryparse ile denetliyoruz 
            if (!double.TryParse(textBox3.Text, out fiyat))
            {
                MessageBox.Show("Lütfen 'fiyat' alanına yalnızca sayısal bir değer girin!", "Geçersiz Kod", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // yanlış değer girilmişse ekleme işlemini sonlandırıyoruz
            }

            // aynı kodda bir ürün olup olmadığını kontrol metoduyla kontrol ediyoruz
            if (urunListesi.Kodkontrol(kod))
            {
                MessageBox.Show("Bu kodla zaten bir ürün mevcut! Lütfen farklı bir kod girin.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // aynı kod varsa ekleme işlemini durduruyoruz
            }

            urunler yeniUrun = new urunler(kod, ad, fiyat); // yeni ürünü burda oluşturuyoruz

            urunListesi.Ekle(yeniUrun);//yeni ürünü listeye ekler

            MessageBox.Show("Ürün başarıyla eklendi!");

            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(yeniUrun.kod, yeniUrun.ad, yeniUrun.fiyat);
            
            // daha sonraki girdiler için textboxları temizliyoruz.
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            
        }
      

        private void b_sil_Click(object sender, EventArgs e)
        {  //silme panelindeki sil butonu
            //burda çiftyönlüsilme metodu kullanıyoruz
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // seçili satırdaki 'Kod' değerini alıyoruz
                int kod = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Kod"].Value);

                // bağlı listede ürün koduna göre ürünü siliyoruz
                urunlerListesi.node prev = null;
                urunlerListesi.node temp = urunListesi.Head;

                while (temp != null)
                {
                    if (temp.Data.kod == kod)
                    {
                        // Eğer ilk eleman siliniyorsa
                        if (prev == null)
                        {
                            urunListesi.Head = temp.Next;
                        }
                        else
                        {
                            prev.Next = temp.Next;
                        }

                        // datagridviewde satırı siliyoruz
                        foreach (DataGridViewRow row in dataGridView1.Rows)
                        {
                            if (Convert.ToInt32(row.Cells["Kod"].Value) == kod)
                            {
                                dataGridView1.Rows.Remove(row);
                                break;
                            }
                        }

                        MessageBox.Show("Ürün başarıyla silindi!");
                        return;
                    }
                    prev = temp;
                    temp = temp.Next;
                }

                // ürün bulamadıysa
                MessageBox.Show("Ürün bulunamadı!");
            }
            else
            {
                MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bt_listele_Click(object sender, EventArgs e)
        {
            //ürünleri listele butonu
            ListeyiGuncelle();
        }
        private void ListeyiGuncelle()
        { 
            // datagridviewi temizleyip eklenen yeni ürünü göstermek için
            dataGridView1.Rows.Clear();

            //listeyi bağlı listeden alır
            List<urunler> urunler = urunListesi.Listele();
          
            //datagridviewde ekleme kısmı
            foreach (urunler urun in urunListesi.Listele())
            {
                dataGridView1.Rows.Add(urun.kod, urun.ad, urun.fiyat);
            }
           
        }

        public class urunler
        {
            public int kod { get; set; }
            public string ad { get; set; }
            public double fiyat { get; set; }
            
            public urunler(int kod, string ad, double fiyat)
            {
                this.kod = kod;
                this.ad = ad;
                this.fiyat = fiyat;
            }
            public override string ToString()
            {
                return $"Kod: {kod}, Ad: {ad}, Fiyat: {fiyat:C}"; ;
            }
        }
        public class urunlerListesi
        {
            public class node
            {
                public urunler Data;
                public node Next;
                public node Head { get; set; }

                public node(urunler data)
                {
                    this.Data = data;
                   this. Next = null;
                }
            }

            public node Head;

            public urunlerListesi()
            {
                Head = null;
            }

            public void Ekle(urunler urun)
            { // tek yönlü başa ekle metodu
                node Node1 = new node(urun);
                if (Head == null)
                {
                    Head = Node1;
                }
                else
                {
                    node temp = Head;
                    while (temp.Next != null)
                    {
                        temp = temp.Next;
                    }
                    temp.Next = Node1;
                }
            }

            public List<urunler> Listele()
            {
                List<urunler> urunler = new List<urunler>();
                node temp = Head;
                while (temp != null)
                {
                    urunler.Add(temp.Data);  // bağlı listedeki ürünü listeye ekle
                    temp = temp.Next;  // Sonraki düğüme geçme işlemi
                }
                return urunler;  // Tüm ürünleri döndür
            }
            public urunler Bul(int kod)
            {
                node temp = Head;
                while (temp != null)
                {
                    if (temp.Data.kod == kod)
                    {
                        return temp.Data; // ürünü buldu
                    }
                    temp = temp.Next;
                }
                return null; // ürün bulunamadıysa null gönderiyoruz
            }
            public bool guncelle(int kod, double yeniFiyat)
            {
                node temp = Head;
                while (temp != null)
                {
                    if (temp.Data.kod == kod)
                    {
                        temp.Data.fiyat = yeniFiyat; // ürünün fiyatını güncelliyoruz
                        return true;
                    }
                    temp = temp.Next;
                }
                return false; // ürün bulunamazsa false gönderiyoruz
            }

            public bool Kodkontrol(int kod)
            {
                node temp = Head;
                while (temp != null)
                {
                    if (temp.Data.kod == kod)
                    {
                        return true; // aynı kodda bir ürün bulundu true döndür
                    }
                    temp = temp.Next;
                }
                return false; // kod bulunmadı false döndür
            }
        }



    }
}
