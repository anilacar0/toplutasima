namespace toplutasima
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<tasima_classlib.Metro> metrolar = new List<tasima_classlib.Metro>();
        List<tasima_classlib.Otobus> otobusler = new List<tasima_classlib.Otobus>();

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            //burda otobüs veya metro için güzergah aktarımı combobox içine
            comboBox2.Items.Clear();
            if (comboBox1.SelectedItem?.ToString() == "Otobüs") comboBox2.Items.AddRange(new object[] { "1-48", "1-65", "1-68", "1-62", "1-32" });
            else if (comboBox1.SelectedItem?.ToString() == "Metro") comboBox2.Items.AddRange(new object[] { "M1", "M2", "M3", "M4", "M5" });
            else MessageBox.Show("Lütfen bir taşıma aracı seçiniz.");
            comboBox2.SelectedIndex = 0;
            foreach (var guzergah in metrolar) comboBox3.Items.Add(guzergah.Guzergah_No);
            foreach (var guzergah in otobusler) comboBox3.Items.Add(guzergah.Guzergah_No);



        }

        private void button1_Click(object sender, EventArgs e)
        {
            //METRO VE OTUBÜS İÇİN KAPASİTE VE GÜZERGAH EKLEME YANİ ARAÇ KAYDI
            comboBox3.Items.Clear();
            if (comboBox1.SelectedItem?.ToString() == "Otobüs")
            {
                if (int.Parse(textBox1.Text) > 0)
                {
                    tasima_classlib.Otobus otobus = new tasima_classlib.Otobus();
                    otobus.Kapasite = int.Parse(textBox1.Text);
                    otobus.Guzergah_No = comboBox2.SelectedItem.ToString();
                    otobusler.Add(otobus);
                }
                else MessageBox.Show("Düzgün Kapasite giriniz . ");
            }
            else if (comboBox1.SelectedItem?.ToString() == "Metro")
            {
                if (int.Parse(textBox1.Text) > 0)//kapasite kontrolu
                {
                    tasima_classlib.Metro metro = new tasima_classlib.Metro();
                    metro.Kapasite = int.Parse(textBox1.Text);
                    metro.Guzergah_No = comboBox2.SelectedItem.ToString();
                    metrolar.Add(metro);
                }
                else MessageBox.Show("Düzgün Kapasite giriniz . ");
            }
            else MessageBox.Show("Lütfen bir taşıma aracı seçiniz.");
            foreach (var x in metrolar) comboBox3.Items.Add(x.Guzergah_No);
            foreach (var x in otobusler) comboBox3.Items.Add(x.Guzergah_No);
            listBox3.Items.Add($"Araç eklendi . Güzergah: {comboBox2.SelectedItem.ToString()}, Kapasite: {textBox1.Text}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string seciliguzergah = comboBox3.SelectedItem?.ToString();
            int kisisayisi = int.Parse(textBox2.Text);
            YolcuUcret_Al(seciliguzergah, kisisayisi);
        }
        private void YolcuUcret_Al(string guzergah, int kisisayisi)
        {
            if (guzergah == "1-48" || guzergah == "1-65" || guzergah == "1-68" || guzergah == "1-62" || guzergah == "1-32")
            {
                foreach (var item in otobusler)
                {
                    if (item.Guzergah_No == guzergah)
                    {
                        if (item.YolcuSayisi + kisisayisi < item.Kapasite)
                        {
                            int i = 0;
                            while (kisisayisi > i)
                            {
                                i++;
                                item.YolcuSayisi++;
                                item.bakiye += 20;
                            }

                            listBox1.Items.Add($" {i} Yolcu alındı . Güzergah: {item.Guzergah_No}, Yolcu sayısı: {item.YolcuSayisi}, Kapasite: {item.Kapasite} ");
                            break;
                        }
                        else listBox1.Items.Add("Kapasite yetersiz daha fazla alınamaz ");
                    }
                }
            }
            if (guzergah == "M1" || guzergah == "M2" || guzergah == "M3" || guzergah == "M4" || guzergah == "M5")
            {
                foreach (var item in metrolar)
                {
                    if (item.Guzergah_No == guzergah)
                    {
                        if (item.YolcuSayisi + kisisayisi < item.Kapasite)
                        {
                            int i = 0;
                            while (kisisayisi > i)
                            {
                                i++;
                                item.YolcuSayisi++;
                                item.bakiye += 40;
                            }

                            listBox1.Items.Add($" {i} Yolcu alındı . Güzergah: {item.Guzergah_No}, Yolcu sayısı: {item.YolcuSayisi}, Kapasite: {item.Kapasite} ");
                            break;
                        }
                        else listBox1.Items.Add("Kapasite yetersiz daha fazla alınamaz ");

                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach ( var item in otobusler)
            {
                listBox2.Items.Add($"{item.Guzergah_No} No'lu güzergah , kapasite bilgisi {item.Kapasite} , Toplam Kazanç {item.bakiye}");
            }
        }
    }
}
