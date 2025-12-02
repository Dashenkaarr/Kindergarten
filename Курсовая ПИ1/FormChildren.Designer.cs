namespace Курсовая_ПИ1
{
    partial class FormChildren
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
            panelControls = new Panel();
            dgvChildren = new DataGridView();
            btnSearch = new Button();
            btnRefresh = new Button();
            btnAddChild = new Button();
            cmbFilterGroup = new ComboBox();
            txtSearch = new TextBox();
            lblTitle = new Label();
            panelControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChildren).BeginInit();
            SuspendLayout();
            // 
            // panelControls
            // 
            panelControls.Controls.Add(dgvChildren);
            panelControls.Controls.Add(btnSearch);
            panelControls.Controls.Add(btnRefresh);
            panelControls.Controls.Add(btnAddChild);
            panelControls.Controls.Add(cmbFilterGroup);
            panelControls.Controls.Add(txtSearch);
            panelControls.Controls.Add(lblTitle);
            panelControls.Location = new Point(12, 39);
            panelControls.Name = "panelControls";
            panelControls.Size = new Size(936, 472);
            panelControls.TabIndex = 0;
            // 
            // dgvChildren
            // 
            dgvChildren.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChildren.Location = new Point(30, 150);
            dgvChildren.Name = "dgvChildren";
            dgvChildren.RowHeadersWidth = 72;
            dgvChildren.Size = new Size(875, 292);
            dgvChildren.TabIndex = 6;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(642, 27);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(131, 40);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "Найти";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(360, 27);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(43, 40);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "🔄";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnAddChild
            // 
            btnAddChild.Location = new Point(30, 90);
            btnAddChild.Name = "btnAddChild";
            btnAddChild.Size = new Size(131, 40);
            btnAddChild.TabIndex = 3;
            btnAddChild.Text = "Добавить";
            btnAddChild.UseVisualStyleBackColor = true;
            btnAddChild.Click += btnAddChild_Click;
            // 
            // cmbFilterGroup
            // 
            cmbFilterGroup.FormattingEnabled = true;
            cmbFilterGroup.Items.AddRange(new object[] { "Все группы ", "Ясельная", "Младшая", "Средняя", "Старшая", "Подготовительная" });
            cmbFilterGroup.Location = new Point(420, 27);
            cmbFilterGroup.Name = "cmbFilterGroup";
            cmbFilterGroup.Size = new Size(212, 38);
            cmbFilterGroup.TabIndex = 2;
            cmbFilterGroup.SelectedIndexChanged += cmbFilterGroup_SelectedIndexChanged;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(179, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(175, 35);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(0, 37);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(184, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "👥 Воспитанники";
            // 
            // FormChildren
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 523);
            Controls.Add(panelControls);
            Name = "FormChildren";
            Text = "Дети";
            Load += FormChildren_Load;
            panelControls.ResumeLayout(false);
            panelControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChildren).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelControls;
        private Label lblTitle;
        private Button btnSearch;
        private Button btnRefresh;
        private Button btnAddChild;
        private ComboBox cmbFilterGroup;
        private TextBox txtSearch;
        private DataGridView dgvChildren;
    }
}