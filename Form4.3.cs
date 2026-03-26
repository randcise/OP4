using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP4._3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = btnConfirm;

            checkedListBox1.Items.AddRange(new string[] {"Програмування (C#)", "Бази даних", "Комп'ютерні мережі", "Операційні системи","Web-розробка","Штучний інтелект","Кібербезпека"});
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            foreach (var item in checkedListBox1.CheckedItems)
            {
                listBox1.Items.Add(item.ToString());
            }

            if (checkedListBox1.CheckedItems.Count == 0)
            {
                MessageBox.Show("Оберіть хоча б одну дисципліну!", "Увага");
            }
        }
    }
}
