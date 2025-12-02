namespace Курсовая_ПИ1
{
    partial class FormReports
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
            cmbReportType = new ComboBox();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            btnGenerateReport = new Button();
            btnExportReport = new Button();
            btnPrintReport = new Button();
            dgvReportData = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvReportData).BeginInit();
            SuspendLayout();
            // 
            // cmbReportType
            // 
            cmbReportType.FormattingEnabled = true;
            cmbReportType.Items.AddRange(new object[] { "Посещаемость", "Платежи" });
            cmbReportType.Location = new Point(230, 12);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(212, 38);
            cmbReportType.TabIndex = 1;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(230, 86);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(350, 35);
            dtpStartDate.TabIndex = 2;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(647, 86);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(350, 35);
            dtpEndDate.TabIndex = 3;
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(94, 177);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(292, 40);
            btnGenerateReport.TabIndex = 4;
            btnGenerateReport.Text = "Сформировать отчёт";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // btnExportReport
            // 
            btnExportReport.Location = new Point(449, 177);
            btnExportReport.Name = "btnExportReport";
            btnExportReport.Size = new Size(131, 40);
            btnExportReport.TabIndex = 5;
            btnExportReport.Text = "Экспорт";
            btnExportReport.UseVisualStyleBackColor = true;
            btnExportReport.Click += btnExportReport_Click;
            // 
            // btnPrintReport
            // 
            btnPrintReport.Location = new Point(647, 177);
            btnPrintReport.Name = "btnPrintReport";
            btnPrintReport.Size = new Size(131, 40);
            btnPrintReport.TabIndex = 6;
            btnPrintReport.Text = "Печать";
            btnPrintReport.UseVisualStyleBackColor = true;
            btnPrintReport.Click += btnPrintReport_Click;
            // 
            // dgvReportData
            // 
            dgvReportData.AllowUserToAddRows = false;
            dgvReportData.AllowUserToDeleteRows = false;
            dgvReportData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportData.Location = new Point(230, 254);
            dgvReportData.Name = "dgvReportData";
            dgvReportData.ReadOnly = true;
            dgvReportData.RowHeadersVisible = false;
            dgvReportData.RowHeadersWidth = 72;
            dgvReportData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReportData.Size = new Size(420, 262);
            dgvReportData.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 20);
            label1.Name = "label1";
            label1.Size = new Size(123, 30);
            label1.TabIndex = 8;
            label1.Text = "Тип отчёта:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 90);
            label2.Name = "label2";
            label2.Size = new Size(91, 30);
            label2.TabIndex = 9;
            label2.Text = "Период:";
            // 
            // FormReports
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1228, 528);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvReportData);
            Controls.Add(btnPrintReport);
            Controls.Add(btnExportReport);
            Controls.Add(btnGenerateReport);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(cmbReportType);
            Name = "FormReports";
            Text = "Отчёты";
            Load += FormReports_Load;
            ((System.ComponentModel.ISupportInitialize)dgvReportData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbReportType;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Button btnGenerateReport;
        private Button btnExportReport;
        private Button btnPrintReport;
        private DataGridView dgvReportData;
        private Label label1;
        private Label label2;
    }
}