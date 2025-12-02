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
    public partial class FormChildren : Form
    {
        private string _userType = string.Empty;

        public FormChildren()
        {
            InitializeComponent();
            InitializeDataGrid();
            LoadChildrenData();
            SetupEvents();
        }
        public FormChildren(string userType) : this()
        {
            _userType = userType ?? string.Empty;
            SetupPermissions();
        }
        private void InitializeDataGrid()
        {
            // Очистка существующих колонок
            dgvChildren.Columns.Clear();

            // Добавление колонок
            dgvChildren.Columns.Add("Id", "ID");
            dgvChildren.Columns.Add("FullName", "ФИО ребенка");
            dgvChildren.Columns.Add("Age", "Возраст");
            dgvChildren.Columns.Add("Group", "Группа");
            dgvChildren.Columns.Add("ParentName", "Родитель");
            dgvChildren.Columns.Add("HealthStatus", "Состояние здоровья");
            dgvChildren.Columns.Add("Contacts", "Контакты");

            // Скрыть ID колонку
            dgvChildren.Columns["Id"].Visible = false;

            // Стилизация заголовков
            dgvChildren.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgvChildren.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChildren.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvChildren.EnableHeadersVisualStyles = false;

            // Автоподбор ширины колонок
            dgvChildren.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Настройка внешнего вида
            dgvChildren.RowHeadersVisible = false;
            dgvChildren.AllowUserToAddRows = false;
            dgvChildren.ReadOnly = true;
            dgvChildren.BackgroundColor = Color.White;
        }
        private void LoadChildrenData()
        {
            // Очистка данных
            dgvChildren.Rows.Clear();

            // Тестовые данные
            var children = new[]
            {
                new { Id = 1, FullName = "Иванов Петр Сергеевич", Age = "5 лет", Group = "Старшая",
                      ParentName = "Иванова Мария Ивановна", HealthStatus = "Здоров", Contacts = "+7-999-123-45-67" },
                new { Id = 2, FullName = "Петрова Мария Андреевна", Age = "4 года", Group = "Средняя",
                      ParentName = "Петров Андрей Сергеевич", HealthStatus = "Аллергия на цитрусы", Contacts = "+7-999-123-45-68" },
                new { Id = 3, FullName = "Сидоров Николай Петрович", Age = "6 лет", Group = "Подготовительная",
                      ParentName = "Сидорова Елена Владимировна", HealthStatus = "Здоров", Contacts = "+7-999-123-45-69" },
                new { Id = 4, FullName = "Козлова Анна Игоревна", Age = "3 года", Group = "Младшая",
                      ParentName = "Козлов Игорь Васильевич", HealthStatus = "Здоров", Contacts = "+7-999-123-45-70" },
                new { Id = 5, FullName = "Смирнов Алексей Дмитриевич", Age = "4 года", Group = "Средняя",
                      ParentName = "Смирнова Ольга Петровна", HealthStatus = "Частые простуды", Contacts = "+7-999-123-45-71" }
            };

            foreach (var child in children)
            {
                dgvChildren.Rows.Add(
                    child.Id,
                    child.FullName,
                    child.Age,
                    child.Group,
                    child.ParentName,
                    child.HealthStatus,
                    child.Contacts
                );
            }
        }

        private void SetupPermissions()
        {
            // Настройка прав доступа
            if (_userType == "родитель")
            {
                btnAddChild.Visible = false;
            }
            else
            {
                btnAddChild.Visible = true;
            }
        }

        private void SetupEvents()
        {
            // Установите обработчики событий
            btnAddChild.Click += btnAddChild_Click;
            btnRefresh.Click += btnRefresh_Click;
            btnSearch.Click += btnSearch_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbFilterGroup.SelectedIndexChanged += cmbFilterGroup_SelectedIndexChanged;
        }
        private void FormChildren_Load(object sender, EventArgs e)
        {
            if (cmbFilterGroup.Items.Count > 0)
                cmbFilterGroup.SelectedIndex = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.ToLower();
            if (string.IsNullOrEmpty(searchText))
            {
                MessageBox.Show("Введите текст для поиска", "Поиск",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (DataGridViewRow row in dgvChildren.Rows)
            {
                string fullName = row.Cells["FullName"].Value.ToString().ToLower();
                string parentName = row.Cells["ParentName"].Value.ToString().ToLower();
                string group = row.Cells["Group"].Value.ToString().ToLower();

                bool visible = fullName.Contains(searchText) ||
                              parentName.Contains(searchText) ||
                              group.Contains(searchText);

                row.Visible = visible;
            }
        }

        private void btnAddChild_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Открытие формы добавления ребенка", "Добавить ребенка",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadChildrenData();
            MessageBox.Show("Данные обновлены", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                foreach (DataGridViewRow row in dgvChildren.Rows)
                {
                    row.Visible = true;
                }
            }
        }

        private void cmbFilterGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedGroup = cmbFilterGroup.SelectedItem.ToString();

            if (selectedGroup == "Все группы")
            {
                // Показываем все строки
                foreach (DataGridViewRow row in dgvChildren.Rows)
                {
                    row.Visible = true;
                }
            }
            else
            {
                // Фильтруем по выбранной группе
                foreach (DataGridViewRow row in dgvChildren.Rows)
                {
                    string group = row.Cells["Group"].Value.ToString();
                    row.Visible = group == selectedGroup;
                }
            }
        }
    }
}
