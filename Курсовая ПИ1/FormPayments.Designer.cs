namespace Курсовая_ПИ1
{
    partial class FormPayments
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
            dgvPayments = new DataGridView();
            cmbPaymentStatus = new ComboBox();
            cmbMonthFilter = new ComboBox();
            txtSearch = new TextBox();
            btnMakePayment = new Button();
            btnPrintReceipt = new Button();
            btnRefresh = new Button();
            btnExportPayments = new Button();
            lblTotalPaid = new Label();
            lblPendingPayments = new Label();
            lblOverdue = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            SuspendLayout();
            // 
            // dgvPayments
            // 
            dgvPayments.AllowUserToAddRows = false;
            dgvPayments.AllowUserToDeleteRows = false;
            dgvPayments.AllowUserToResizeColumns = false;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayments.Location = new Point(20, 70);
            dgvPayments.MultiSelect = false;
            dgvPayments.Name = "dgvPayments";
            dgvPayments.ReadOnly = true;
            dgvPayments.RowHeadersWidth = 72;
            dgvPayments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPayments.Size = new Size(740, 300);
            dgvPayments.TabIndex = 0;
            // 
            // cmbPaymentStatus
            // 
            cmbPaymentStatus.FormattingEnabled = true;
            cmbPaymentStatus.Items.AddRange(new object[] { "Все", "Оплачено", "Ожидает", "Просрочено" });
            cmbPaymentStatus.Location = new Point(20, 20);
            cmbPaymentStatus.Name = "cmbPaymentStatus";
            cmbPaymentStatus.Size = new Size(212, 38);
            cmbPaymentStatus.TabIndex = 1;
            // 
            // cmbMonthFilter
            // 
            cmbMonthFilter.FormattingEnabled = true;
            cmbMonthFilter.Items.AddRange(new object[] { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" });
            cmbMonthFilter.Location = new Point(249, 20);
            cmbMonthFilter.Name = "cmbMonthFilter";
            cmbMonthFilter.Size = new Size(212, 38);
            cmbMonthFilter.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(482, 23);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(216, 35);
            txtSearch.TabIndex = 3;
            // 
            // btnMakePayment
            // 
            btnMakePayment.Location = new Point(20, 380);
            btnMakePayment.Name = "btnMakePayment";
            btnMakePayment.Size = new Size(215, 40);
            btnMakePayment.TabIndex = 4;
            btnMakePayment.Text = "Создать платеж";
            btnMakePayment.UseVisualStyleBackColor = true;
            btnMakePayment.Click += btnMakePayment_Click;
            // 
            // btnPrintReceipt
            // 
            btnPrintReceipt.Location = new Point(249, 380);
            btnPrintReceipt.Name = "btnPrintReceipt";
            btnPrintReceipt.Size = new Size(215, 40);
            btnPrintReceipt.TabIndex = 5;
            btnPrintReceipt.Text = "Печать квитанции";
            btnPrintReceipt.UseVisualStyleBackColor = true;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(483, 380);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(215, 40);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Обновить";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnExportPayments
            // 
            btnExportPayments.Location = new Point(720, 380);
            btnExportPayments.Name = "btnExportPayments";
            btnExportPayments.Size = new Size(215, 40);
            btnExportPayments.TabIndex = 7;
            btnExportPayments.Text = "Экспорт";
            btnExportPayments.UseVisualStyleBackColor = true;
            btnExportPayments.Click += btnExportPayments_Click;
            // 
            // lblTotalPaid
            // 
            lblTotalPaid.AutoSize = true;
            lblTotalPaid.Location = new Point(26, 440);
            lblTotalPaid.Name = "lblTotalPaid";
            lblTotalPaid.Size = new Size(149, 30);
            lblTotalPaid.TabIndex = 8;
            lblTotalPaid.Text = "Оплачено: 0 ₽";
            // 
            // lblPendingPayments
            // 
            lblPendingPayments.AutoSize = true;
            lblPendingPayments.Location = new Point(483, 440);
            lblPendingPayments.Name = "lblPendingPayments";
            lblPendingPayments.Size = new Size(121, 30);
            lblPendingPayments.TabIndex = 9;
            lblPendingPayments.Text = "Ожидает: 0";
            // 
            // lblOverdue
            // 
            lblOverdue.AutoSize = true;
            lblOverdue.Location = new Point(249, 440);
            lblOverdue.Name = "lblOverdue";
            lblOverdue.Size = new Size(155, 30);
            lblOverdue.TabIndex = 10;
            lblOverdue.Text = "Просрочено: 0";
            // 
            // FormPayments
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1094, 564);
            Controls.Add(lblOverdue);
            Controls.Add(lblPendingPayments);
            Controls.Add(lblTotalPaid);
            Controls.Add(btnExportPayments);
            Controls.Add(btnRefresh);
            Controls.Add(btnPrintReceipt);
            Controls.Add(btnMakePayment);
            Controls.Add(txtSearch);
            Controls.Add(cmbMonthFilter);
            Controls.Add(cmbPaymentStatus);
            Controls.Add(dgvPayments);
            Name = "FormPayments";
            Text = "Платежи";
            Load += FormPayments_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPayments;
        private ComboBox cmbPaymentStatus;
        private ComboBox cmbMonthFilter;
        private TextBox txtSearch;
        private Button btnMakePayment;
        private Button btnPrintReceipt;
        private Button btnRefresh;
        private Button btnExportPayments;
        private Label lblTotalPaid;
        private Label lblPendingPayments;
        private Label lblOverdue;
    }
}