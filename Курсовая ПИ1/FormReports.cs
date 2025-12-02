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
    public partial class FormReports : Form
    {
        public FormReports()
        {
            InitializeComponent();
            if (cmbReportType.Items.Count == 0)
            {
                cmbReportType.Items.Add("Посещаемость");
                cmbReportType.Items.Add("Платежи");
            }

            cmbReportType.SelectedIndex = 0; // по умолчанию первый вариант
        }

        private void FormReports_Load(object sender, EventArgs e)
        {

        }

        private void tabAttendance_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(reportType))
            {
                MessageBox.Show("Выберите тип отчёта!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Создаём таблицу данных
            DataTable table = new DataTable();

            if (reportType == "Посещаемость")
            {
                table.Columns.Add("Группа");
                table.Columns.Add("Посещаемость (%)");

                table.Rows.Add("Ясельная", 85);
                table.Rows.Add("Младшая", 92);
                table.Rows.Add("Средняя", 88);
                table.Rows.Add("Старшая", 95);
                table.Rows.Add("Подготовительная", 90);
            }
            else if (reportType == "Платежи")
            {
                table.Columns.Add("Месяц");
                table.Columns.Add("Оплачено (₽)");

                table.Rows.Add("Сентябрь", 55000);
                table.Rows.Add("Октябрь", 60000);
                table.Rows.Add("Ноябрь", 58000);
            }

            // Привязываем таблицу к DataGridView
            dgvReportData.DataSource = table;
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Экспорт отчёта пока не реализован.", "Информация");
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Печать отчёта пока не реализована.", "Информация");
        }
    }
}
