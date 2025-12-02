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
    public partial class FormSchedule : Form
    {
        private string _userType;
        public FormSchedule(string userType)
        {
            InitializeComponent();
            _userType = userType;

            InitializeScheduleTable();
            LoadScheduleData();
            SetupEvents();
        }
        private void InitializeScheduleTable()
        {
            tableSchedule.Controls.Clear();
            tableSchedule.RowStyles.Clear();

            string[] days = { "Время", "Понедельник", "Вторник", "Среда", "Четверг", "Пятница" };
            for (int i = 0; i < days.Length; i++)
            {
                Label header = new Label();
                header.Text = days[i];
                header.Dock = DockStyle.Fill;
                header.TextAlign = ContentAlignment.MiddleCenter;
                header.BackColor = Color.FromArgb(52, 152, 219);
                header.ForeColor = Color.White;
                header.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                tableSchedule.Controls.Add(header, i, 0);
            }

            string[] timeSlots = { "08:00-09:00", "09:00-10:00", "10:00-11:00",
                                   "11:00-12:00", "12:00-13:00", "13:00-15:00", "15:00-16:00" };
            for (int i = 0; i < timeSlots.Length; i++)
            {
                Label lblTime = new Label();
                lblTime.Text = timeSlots[i];
                lblTime.Dock = DockStyle.Fill;
                lblTime.TextAlign = ContentAlignment.MiddleCenter;
                lblTime.BackColor = Color.FromArgb(236, 240, 241);
                tableSchedule.Controls.Add(lblTime, 0, i + 1);
            }
        }

        private void LoadScheduleData()
        {
            string[,] schedule = {
                { "Рисование (Анна)", "Музыка (Мария)", "Физкультура (Иван)", "Лепка (Анна)", "Речь (Ольга)" },
                { "Аппликация", "Окружающий мир", "Математика", "Музыка", "Прогулка" },
                { "Прогулка", "Сон", "Сон", "Сон", "Сон" },
                { "Чтение", "Конструирование", "Рисование", "Физкультура", "Музыка" },
                { "Обед", "Обед", "Обед", "Обед", "Обед" },
                { "Игра", "Театр", "Лепка", "Рисование", "Подготовка к школе" },
                { "Прогулка", "Прогулка", "Прогулка", "Прогулка", "Прогулка" }
            };

            for (int row = 0; row < 7; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    Label lbl = new Label();
                    lbl.Text = schedule[row, col];
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.BackColor = GetActivityColor(schedule[row, col]);
                    lbl.Font = new Font("Segoe UI", 8);
                    lbl.Cursor = Cursors.Hand;

                    if (_userType != "родитель")
                    {
                        lbl.DoubleClick += delegate
                        {
                            EditScheduleItem(row, col, schedule[row, col]);
                        };
                    }

                    tableSchedule.Controls.Add(lbl, col + 1, row + 1);
                }
            }
        }
            private void EditScheduleItem(int row, int col, string current)
        {
            string newValue = Microsoft.VisualBasic.Interaction.InputBox(
                "Редактирование занятия:",
                "Изменение расписания",
                current
            );

            if (!string.IsNullOrEmpty(newValue) && newValue != current)
            {
                var control = tableSchedule.GetControlFromPosition(col + 1, row + 1);
                if (control is Label label)
                {
                    label.Text = newValue;
                    label.BackColor = GetActivityColor(newValue);
                }
            }
        }

        

        private Color GetActivityColor(string text)
        {
            if (text.Contains("Сон")) return Color.FromArgb(225, 225, 225);
            if (text.Contains("Обед")) return Color.FromArgb(255, 204, 188);
            if (text.Contains("Прогулка")) return Color.FromArgb(204, 235, 197);
            if (text.Contains("Рисование")) return Color.FromArgb(255, 235, 156);
            if (text.Contains("Музыка")) return Color.FromArgb(197, 225, 165);
            if (text.Contains("Физкультура")) return Color.FromArgb(165, 214, 225);
            return Color.White;
        }

        private void SetupEvents()
        {
            btnRefresh.Click += delegate { LoadScheduleData(); };
            btnExportExcel.Click += new EventHandler(btnExportExcel_Click);
            btnPrintSchedule.Click += new EventHandler(btnPrintSchedule_Click);
        }

        private void tableSchedule_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnPrintSchedule_Click(object sender, EventArgs e)
        {
            PrintDialog pd = new PrintDialog();
            if (pd.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Отправлено на печать!");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            tableSchedule.Controls.Clear();

            // Пересоздать структуру таблицы (заголовки и время)
            InitializeScheduleTable();

            // Загрузить расписание заново
            LoadScheduleData();

            MessageBox.Show("Расписание обновлено!", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel файлы|*.xlsx";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Экспортировано в " + sfd.FileName);
            }
        }
    }
}
