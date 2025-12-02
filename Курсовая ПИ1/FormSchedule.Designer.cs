namespace Курсовая_ПИ1
{
    partial class FormSchedule
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelHeader = new Panel();
            panelLegend = new Panel();
            btnPrintSchedule = new Button();
            tableSchedule = new TableLayoutPanel();
            btnExportExcel = new Button();
            panelFilters = new Panel();
            cmbWeekFilter = new ComboBox();
            lblWeek = new Label();
            cmbGroupFilter = new ComboBox();
            lblGroup = new Label();
            btnRefresh = new Button();
            lblTitle = new Label();
            panelHeader.SuspendLayout();
            panelFilters.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(panelLegend);
            panelHeader.Controls.Add(btnPrintSchedule);
            panelHeader.Controls.Add(tableSchedule);
            panelHeader.Controls.Add(btnExportExcel);
            panelHeader.Controls.Add(panelFilters);
            panelHeader.Controls.Add(btnRefresh);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Location = new Point(12, 12);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(762, 426);
            panelHeader.TabIndex = 0;
            // 
            // panelLegend
            // 
            panelLegend.Location = new Point(580, 180);
            panelLegend.Name = "panelLegend";
            panelLegend.Size = new Size(290, 243);
            panelLegend.TabIndex = 7;
            // 
            // btnPrintSchedule
            // 
            btnPrintSchedule.FlatStyle = FlatStyle.Flat;
            btnPrintSchedule.Location = new Point(20, 119);
            btnPrintSchedule.Name = "btnPrintSchedule";
            btnPrintSchedule.Size = new Size(132, 57);
            btnPrintSchedule.TabIndex = 6;
            btnPrintSchedule.Text = "🖨️ Печать";
            btnPrintSchedule.UseVisualStyleBackColor = true;
            btnPrintSchedule.Click += btnPrintSchedule_Click;
            // 
            // tableSchedule
            // 
            tableSchedule.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableSchedule.ColumnCount = 6;
            tableSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tableSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            tableSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            tableSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            tableSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            tableSchedule.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
            tableSchedule.Location = new Point(14, 182);
            tableSchedule.Name = "tableSchedule";
            tableSchedule.RowCount = 8;
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableSchedule.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableSchedule.Size = new Size(560, 241);
            tableSchedule.TabIndex = 2;
            tableSchedule.Paint += tableSchedule_Paint;
            // 
            // btnExportExcel
            // 
            btnExportExcel.FlatStyle = FlatStyle.Flat;
            btnExportExcel.Location = new Point(250, 121);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(131, 53);
            btnExportExcel.TabIndex = 5;
            btnExportExcel.Text = "В Excel";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // panelFilters
            // 
            panelFilters.Controls.Add(cmbWeekFilter);
            panelFilters.Controls.Add(lblWeek);
            panelFilters.Controls.Add(cmbGroupFilter);
            panelFilters.Controls.Add(lblGroup);
            panelFilters.Location = new Point(387, 15);
            panelFilters.Name = "panelFilters";
            panelFilters.Size = new Size(372, 159);
            panelFilters.TabIndex = 1;
            // 
            // cmbWeekFilter
            // 
            cmbWeekFilter.FormattingEnabled = true;
            cmbWeekFilter.Items.AddRange(new object[] { "Текущая неделя", "Следующая неделя", "Прошлая неделя" });
            cmbWeekFilter.Location = new Point(148, 108);
            cmbWeekFilter.Name = "cmbWeekFilter";
            cmbWeekFilter.Size = new Size(212, 38);
            cmbWeekFilter.TabIndex = 3;
            // 
            // lblWeek
            // 
            lblWeek.AutoSize = true;
            lblWeek.Location = new Point(20, 116);
            lblWeek.Name = "lblWeek";
            lblWeek.Size = new Size(88, 30);
            lblWeek.TabIndex = 2;
            lblWeek.Text = "Неделя:";
            // 
            // cmbGroupFilter
            // 
            cmbGroupFilter.FormattingEnabled = true;
            cmbGroupFilter.Items.AddRange(new object[] { "Все группы", "Ясельная", "Младшая", "Средняя", "Старшая", "Подготовительная" });
            cmbGroupFilter.Location = new Point(148, 31);
            cmbGroupFilter.Name = "cmbGroupFilter";
            cmbGroupFilter.Size = new Size(212, 38);
            cmbGroupFilter.TabIndex = 1;
            // 
            // lblGroup
            // 
            lblGroup.AutoSize = true;
            lblGroup.Location = new Point(20, 26);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(85, 30);
            lblGroup.TabIndex = 0;
            lblGroup.Text = "Группа:";
            // 
            // btnRefresh
            // 
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Location = new Point(158, 119);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(69, 55);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "🔁";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(243, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📅 Расписание занятий";
            // 
            // FormSchedule
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelHeader);
            Name = "FormSchedule";
            Text = "Расписание занятий";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelFilters;
        private ComboBox cmbGroupFilter;
        private Label lblGroup;
        private Label lblTitle;
        private Button btnRefresh;
        private ComboBox cmbWeekFilter;
        private Label lblWeek;
        private TableLayoutPanel tableSchedule;
        private Button btnPrintSchedule;
        private Button btnExportExcel;
        private Panel panelLegend;
    }
}