using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ktphnstakıpoto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {

            
        {
            // Arama kutusu boşsa her şeyi görünür yap
            if (string.IsNullOrEmpty(txtAra.Text))
            {
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow) row.Visible = true;
                }
                return;
            }

            // Arama kutusuna yazılan kelimeye göre tabloyu filtrele
            string arananKelime = txtAra.Text.ToLower();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    // Satırdaki "Kitap Adı" hücresine bakar (0. sütun)
                    if (row.Cells[0].Value != null && row.Cells[0].Value.ToString().ToLower().Contains(arananKelime))
                    {
                        row.Visible = true;
                    }
                    else
                    {
                        // Visual Studio'nun seçim hatası vermemesi için satırı görünmez yapmadan önce seçimi kaldırırız
                        row.Selected = false;

                        // C# Windows Forms kuralı: CurrencyManager hatası almamak için 
                        // tasarım ekranında dataGridView1'in "AllowUserToAddRows" özelliğini False yapmalısın.
                        try { row.Visible = false; } catch { }
                    }
                }
            }
        }
    }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            
        {
            // Kutulardaki verileri doğrudan sağdaki tabloya ekler
            dataGridView1.Rows.Add(txtAd.Text, txtYazar.Text, txtTür.Text, txtSayfa.Text);

            MessageBox.Show("Kitap başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Kutuları temizle
            txtAd.Clear();
            txtYazar.Clear();
            txtSayfa.Clear();
            txtTür.SelectedIndex = -1;
        }
    }

        private void btnSil_Click(object sender, EventArgs e)
        {
            
        {
            if (dataGridView1.CurrentRow != null)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
                MessageBox.Show("Kitap başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Lütfen tablodan silinecek bir satır seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        {
            dataGridView1.ColumnCount = 4;
            dataGridView1.Columns[0].Name = "Kitap Adı";
            dataGridView1.Columns[1].Name = "Yazar";
            dataGridView1.Columns[2].Name = "Tür";
            dataGridView1.Columns[3].Name = "Sayfa Sayısı";
            dataGridView1.AllowUserToAddRows = false;
        }
    }

        

        private void btnListele_Click_1(object sender, EventArgs e)
        {
            txtAra.Clear();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Visible = true;
            }
        }
    }
}
