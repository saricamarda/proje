using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SporSalonuVTYS_App
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
   
            const int maxLength = 40;

            if (textBox1.Text.Length > maxLength)
            {
                int selectionStart = textBox1.SelectionStart;
                textBox1.Text = textBox1.Text.Substring(0, maxLength);
                textBox1.SelectionStart = Math.Min(selectionStart, maxLength);
            }
        
    }

        private bool uyarıGosterildi = false;

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            
        
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd.MM.yyyy";
            dateTimePicker1.MaxDate = DateTime.Today;

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[] { "Kadın", "Erkek" });
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[]
            {
        "Aylık Standart",
        "3 Aylık Gold",
        "6 Aylık Platin",
        "Yıllık Premium"
            });
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList; 
            maskedTextBox2.Mask = "00000000000";
            maskedTextBox2.PromptChar = '_';


        }



        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Doğum tarihi bugünden büyük olamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimePicker1.Value = DateTime.Today;
                return;
            }

            string dogumTarihi = dateTimePicker1.Value.ToString("dd.MM.yyyy");
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            string cinsiyet = comboBox1.SelectedItem.ToString();

            if (cinsiyet != "Kadın" && cinsiyet != "Erkek")
            {
                MessageBox.Show("Lütfen sadece Kadın veya Erkek seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.SelectedIndex = -1;
            }

            

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen cinsiyet seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

      
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedItem == null)
                return;

            string secilenPaket = comboBox2.SelectedItem.ToString();
           

            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir üyelik paketi seçin.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        private bool tarihGuncelleniyor = false;

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            TarihleriGuncelle();
        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            
            if (tarihGuncelleniyor)
                return;
        }

        private void TarihleriGuncelle()
        {
            if (tarihGuncelleniyor || comboBox2.SelectedItem == null)
                return;

            tarihGuncelleniyor = true;

            DateTime baslangicTarihi = dateTimePicker2.Value.Date;
            string paket = comboBox2.SelectedItem.ToString();
            DateTime bitisTarihi = baslangicTarihi;

            if (paket == "Aylık Standart")
                bitisTarihi = baslangicTarihi.AddMonths(1);
            else if (paket == "3 Aylık Gold")
                bitisTarihi = baslangicTarihi.AddMonths(3);
            else if (paket == "6 Aylık Platin")
                bitisTarihi = baslangicTarihi.AddMonths(6);
            else if (paket == "Yıllık Premium")
                bitisTarihi = baslangicTarihi.AddYears(1);

            dateTimePicker3.Format = DateTimePickerFormat.Custom;
            dateTimePicker3.CustomFormat = "dd.MM.yyyy";

            if (bitisTarihi < dateTimePicker3.MinDate)
                bitisTarihi = dateTimePicker3.MinDate;
            if (bitisTarihi > dateTimePicker3.MaxDate)
                bitisTarihi = dateTimePicker3.MaxDate;

            dateTimePicker3.Value = bitisTarihi;
            UcretiGuncelle();
            tarihGuncelleniyor = false;
        }


        private bool ucretGuncelleniyor = false;

        private void UcretiGuncelle()
        {
            if (comboBox2.SelectedItem == null)
            {
                textBox2.Text = "";
                return;
            }

            string paket = comboBox2.SelectedItem.ToString();
            int tutar = 0;

            if (paket == "Aylık Standart")
                tutar = 2000;
            else if (paket == "3 Aylık Gold")
                tutar = 4500;
            else if (paket == "6 Aylık Platin")
                tutar = 7000;
            else if (paket == "Yıllık Premium")
                tutar = 10000; 

            ucretGuncelleniyor = true;
            textBox2.Text = tutar.ToString();
            ucretGuncelleniyor = false;
        }




        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (ucretGuncelleniyor)
                return;
        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            if (e.Position >= maskedTextBox2.Mask.Length && !uyarıGosterildi)
            {
                uyarıGosterildi = true;
                MessageBox.Show("Numara hatalı! En fazla 11 hane girebilirsiniz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                uyarıGosterildi = false;
            }
        }
    }
}
