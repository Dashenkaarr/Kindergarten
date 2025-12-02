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
    public partial class FormPayments : Form
    {
        private string _userType;
        public FormPayments(string userType)
        {
            InitializeComponent();
            _userType = userType;
            InitializeDataGrid();
            LoadPaymentsData();
            UpdateStatistics();
            SetupEvents();
        }
        private class Payment
        {
            public int Id { get; set; }
            public string ChildName { get; set; }
            public decimal Amount { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? PaidDate { get; set; }
            public string Status { get; set; }
            public string Description { get; set; }
        }

        private List<Payment> payments = new List<Payment>
        {
            new Payment { Id=1, ChildName="Иванов Петр", Amount=8500, DueDate=new DateTime(2024,1,10), PaidDate=new DateTime(2024,1,8), Status="Оплачено", Description="Оплата за январь" },
            new Payment { Id=2, ChildName="Петрова Мария", Amount=8500, DueDate=new DateTime(2024,1,10), PaidDate=null, Status="Ожидает", Description="Оплата за январь" },
            new Payment { Id=3, ChildName="Сидоров Николай", Amount=8500, DueDate=new DateTime(2024,1,10), PaidDate=null, Status="Просрочено", Description="Оплата за январь" },
            new Payment { Id=4, ChildName="Иванов Петр", Amount=1200, DueDate=new DateTime(2024,1,15), PaidDate=new DateTime(2024,1,14), Status="Оплачено", Description="Доп. занятия: рисование" }
        };

        private void InitializeDataGrid()
        {
            dgvPayments.Columns.Clear();
            dgvPayments.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Visible = false },
                new DataGridViewTextBoxColumn { Name = "ChildName", HeaderText = "Ребенок", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Amount", HeaderText = "Сумма", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "DueDate", HeaderText = "Срок оплаты", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "PaidDate", HeaderText = "Дата оплаты", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Статус", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Description", HeaderText = "Назначение", Width = 200 }
            );
        }

        private void LoadPaymentsData()
        {
            dgvPayments.Rows.Clear();

            foreach (var payment in payments)
            {
                dgvPayments.Rows.Add(
                    payment.Id,
                    payment.ChildName,
                    $"{payment.Amount} ₽",
                    payment.DueDate.ToString("dd.MM.yyyy"),
                    payment.PaidDate?.ToString("dd.MM.yyyy") ?? "-",
                    payment.Status,
                    payment.Description
                );

                int rowIndex = dgvPayments.Rows.Count - 1;
                Color rowColor = payment.Status switch
                {
                    "Оплачено" => Color.FromArgb(220, 255, 220),
                    "Просрочено" => Color.FromArgb(255, 220, 220),
                    "Ожидает" => Color.FromArgb(255, 255, 200),
                    _ => Color.White
                };
                dgvPayments.Rows[rowIndex].DefaultCellStyle.BackColor = rowColor;
            }
        }

        private void UpdateStatistics()
        {
            decimal totalPaid = 0;
            int pendingCount = 0;
            int overdueCount = 0;

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (row == null || row.IsNewRow || row.Cells.Count == 0)
                    continue;

                // Проверяем наличие колонки "Status"
                if (!dgvPayments.Columns.Contains("Status"))
                    continue;

                string status = row.Cells["Status"]?.Value?.ToString() ?? "";

                if (status == "Оплачено")
                {
                    string amountStr = row.Cells["Amount"]?.Value?.ToString()?.Replace(" ₽", "") ?? "0";
                    if (decimal.TryParse(amountStr, out decimal amount))
                    {
                        totalPaid += amount;
                    }
                }
                else if (status == "Ожидает")
                {
                    pendingCount++;
                }
                else if (status == "Просрочено")
                {
                    overdueCount++;
                }
            }

            lblTotalPaid.Text = $"{totalPaid} ₽";
            lblPendingPayments.Text = pendingCount.ToString();
            lblOverdue.Text = overdueCount.ToString();
        }
        private void SetupEvents()
        {
            btnMakePayment.Click += btnMakePayment_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            btnExportPayments.Click += btnExportPayments_Click;

            cmbPaymentStatus.SelectedIndexChanged += FiltersChanged;
            cmbMonthFilter.SelectedIndexChanged += FiltersChanged;
            txtSearch.TextChanged += FiltersChanged;
        }
        private void FiltersChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            string statusFilter = cmbPaymentStatus.SelectedItem?.ToString();
            string monthFilter = cmbMonthFilter.SelectedItem?.ToString();
            string searchText = txtSearch.Text.ToLower();

            foreach (DataGridViewRow row in dgvPayments.Rows)
            {
                if (row.IsNewRow) continue;

                bool visible = true;

                if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "Все")
                    visible &= (row.Cells["Status"].Value?.ToString() == statusFilter);

                if (!string.IsNullOrEmpty(monthFilter) && monthFilter != "Все")
                {
                    if (DateTime.TryParse(row.Cells["DueDate"].Value?.ToString(), out DateTime dueDate))
                        visible &= dueDate.ToString("MMMM", new System.Globalization.CultureInfo("ru-RU")) == monthFilter;
                }

                if (!string.IsNullOrEmpty(searchText))
                    visible &= (row.Cells["ChildName"].Value?.ToString().ToLower().Contains(searchText) ?? false);

                row.Visible = visible;
            }

            UpdateStatistics();
        }



        private void FormPayments_Load(object sender, EventArgs e)
        {

        }

        private void btnMakePayment_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Окно создания платежа откроется здесь.");
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count > 0)
            {
                string childName = dgvPayments.SelectedRows[0].Cells["ChildName"].Value?.ToString();
                string amount = dgvPayments.SelectedRows[0].Cells["Amount"].Value?.ToString();
                MessageBox.Show($"Печать квитанции для {childName} на сумму {amount}");
            }
            else
            {
                MessageBox.Show("Выберите платеж для печати квитанции");
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPaymentsData();
            ApplyFilters();
        }

        private void btnExportPayments_Click(object sender, EventArgs e)
        {
            if (dgvPayments.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                sfd.FileName = "PaymentsExport.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<string> lines = new List<string>();

                        var headers = dgvPayments.Columns.Cast<DataGridViewColumn>()
                                         .Where(c => c.Visible)
                                         .Select(c => c.HeaderText);
                        lines.Add(string.Join(";", headers));

                        foreach (DataGridViewRow row in dgvPayments.Rows)
                        {
                            if (row.IsNewRow || !row.Visible) continue;

                            var cells = row.Cells.Cast<DataGridViewCell>()
                                           .Where(c => c.OwningColumn.Visible)
                                           .Select(c => c.Value?.ToString() ?? "");
                            lines.Add(string.Join(";", cells));
                        }

                        System.IO.File.WriteAllLines(sfd.FileName, lines, System.Text.Encoding.UTF8);
                        MessageBox.Show("Экспорт выполнен успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                }

            }
        }
        private void cmbPaymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbMonthFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        

    }
}

