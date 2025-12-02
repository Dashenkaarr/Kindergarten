using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Курсовая_ПИ1
{
    public partial class FormMain : Form
    {
        private string _userType = "";
        private string _userName = "";
        private System.Windows.Forms.Timer timerClock;

        public FormMain(string userType, string userName)
        {
            InitializeComponent();
            _userType = userType;
            _userName = userName;
            InitializeForm();
        }

        private void InitializeForm()
        {
            if (lblWelcome != null)
                lblWelcome.Text = $"Добро пожаловать, {_userName}!";

            this.Text = $"KidsCare - Детский сад";

            StartClock();
        }
        private void StartClock()
        {
            timerClock = new System.Windows.Forms.Timer(); // Явно указываем какой Timer
            timerClock.Interval = 1000;
            timerClock.Tick += (s, e) =>
            {
                if (lblDateTime != null)
                    lblDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            };
            timerClock.Start();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            if (lblDateTime != null)
                lblDateTime.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");

        }

        private void btnSchedule_Click(object sender, EventArgs e)
        {
            FormSchedule fs = new FormSchedule(_userType);
            fs.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormMessages formMessages = new FormMessages("User"); // Можно передать нужный userType
            formMessages.Show(); // Показывает модельно (не блокирует)
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            FormPayments paymentsForm = new FormPayments(_userType);
            paymentsForm.ShowDialog(); // или Show() для немодального окна
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            FormReports formReports = new FormReports();

            // Показываем форму как диалоговое окно
            formReports.ShowDialog();

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Открытие формы Профиль");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnChildren_Click(object sender, EventArgs e)
        {
    FormChildren formChildren = new FormChildren(_userType);

            // Открываем как модальное окно
            formChildren.ShowDialog();

            // Или если хотите открыть немодально:
            // formChildren.Show();
        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
