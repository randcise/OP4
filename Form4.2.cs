using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOP1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.CancelButton = btnClose;
            this.AcceptButton = btnOk;

            cbMonth.Items.AddRange(new string[] {  "Січень", "Лютий", "Березень", "Квітень",
        "Травень", "Червень", "Липень", "Серпень",
        "Вересень", "Жовтень", "Листопад", "Грудень" });

            cbMonth.SelectedIndex = 0;

            cbCity.Items.AddRange(new string[] {"Київ", "Львів", "Одеса", "Харків", "Дніпро" });


        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string surname = txtSurname.Text.Trim();
            string email = txtEmail.Text.Trim();

            int year = (int)nudYear.Value;

            string monthName = cbMonth.Text;
            string city = cbCity.Text;

            string gender = "";
            if (rbMale.Checked) gender = "Чоловіча";
            else if (rbFemale.Checked) gender = "Жіноча";
            else
            {
                MessageBox.Show("Будь ласка, оберіть стать.", "Помилка вводу");
                return;
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(surname))
            {
                MessageBox.Show("Помилка: Ім'я та прізвище не можуть бути порожніми.", "Помилка вводу");
                return;
            }

            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains(".") || email.Length < 5)
            {
                MessageBox.Show("Помилка: Введіть коректну електронну адресу.", "Помилка вводу");
                return;
            }

            if (string.IsNullOrWhiteSpace(monthName))
            {
                MessageBox.Show("Оберіть місяць.", "Помилка вводу");
                return;
            }

            if (string.IsNullOrWhiteSpace(city))
            {
                MessageBox.Show("Оберіть або введіть місто.", "Помилка вводу");
                return;
            }

            txtOutput.Text = $"--- Дані реєстрації ---\r\n" +
                             $"Ім'я: {name}\r\n" +
                             $"Прізвище: {surname}\r\n" +
                             $"Дата народження: {monthName} {year}\r\n" +
                             $"Стать: {gender}\r\n" +
                             $"Місто народження: {city}\r\n" +
                             $"Email: {email}\r\n";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
