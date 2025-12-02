using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Курсовая_ПИ1
{
    public partial class FormLogin : Form
    {

        public FormLogin()
        {
            InitializeComponent();

        }
        private void FormLogin_Load(object sender, EventArgs e)
        {
            // Этот метод можно оставить пустым или добавить код инициализации
            // Например:
            txtUsername.Focus(); // Установить фокус на поле логина
        }


        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (ValidateLogin())
            {
                string userType = cmbUserType.SelectedItem.ToString().ToLower();
                string username = txtUsername.Text;

                FormMain mainForm = new FormMain(userType, username);
                mainForm.Show();
                this.Hide();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
        private bool ValidateLogin()
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите логин", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin.PerformClick();
            }

        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}