using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        private ToolTip loginToolTip = new ToolTip();
        private ToolTip passwordToolTip = new ToolTip();
        public Form1()
        {
            InitializeComponent();
            // Настройка ToolTip для логина
            loginToolTip.SetToolTip(textBoxLogin, "Введите ваш логин");

            // Настройка ToolTip для пароля
            passwordToolTip.SetToolTip(textBoxPassword, "Введите ваш пароль");
        }


        private void checkBoxShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            // Показать/скрыть пароль
            textBoxPassword.PasswordChar = checkBoxShowPassword.Checked ? '\0' : '*';
        }


        private void buttonLogin_Click(object sender, EventArgs e)
        {
            // Проверка логина и пароля (заглушка)
            string correctLogin = "Williams"; // Замените "your_login" на желаемый логин
            string correctPassword = "30112006"; // Замените "your_password" на желаемый пароль

            if (textBoxLogin.Text == correctLogin && textBoxPassword.Text == correctPassword)
            {
                MessageBox.Show("Login successful!");
                // Здесь можно открыть основное окно приложения
                Hide();
                OrganizerForm form = new OrganizerForm();
                form.ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("Wrong login or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            

        }


        private void buttonCancel_Click(object sender, EventArgs e)
        {
            // Закрыть форму
            this.Close();
        }
    }
}
       



