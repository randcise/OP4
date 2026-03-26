using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace OOP4._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.AcceptButton = btnAccept;
            this.CancelButton = btnClear;
            comboBoxSkills.Items.Add("Delphi");
            comboBoxSkills.Items.Add("C++");
            comboBoxSkills.Items.Add("C#");
            comboBoxSkills.Items.Add("Java");
            comboBoxSkills.Items.Add("PHP");

            comboBoxSkills.DropDownStyle = ComboBoxStyle.DropDown;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            listBox1.Items.Add("Прізвище: " + txtSurname.Text);
            listBox1.Items.Add("Ім'я: " + txtName.Text);
            listBox1.Items.Add("По-батькові: " + txtPobatkovi.Text);
            listBox1.Items.Add("Телефон: " + txtPhone.Text);
            listBox1.Items.Add("Email: " + txtEmail.Text);
            listBox1.Items.Add("Навички: " + comboBoxSkills.Text);

            if (!comboBoxSkills.Items.Contains(comboBoxSkills.Text))
            {
                comboBoxSkills.Items.Add(comboBoxSkills.Text);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtSurname.Clear();
            txtName.Clear();
            txtPobatkovi.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            comboBoxSkills.Text = "";

            listBox1.Items.Clear();

            
        }
    }
}
