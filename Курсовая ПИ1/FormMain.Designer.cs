namespace Курсовая_ПИ1
{
    partial class FormMain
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
            panelSidebar = new Panel();
            lblDateTime = new Label();
            panelHeader = new Panel();
            btnLogout = new Button();
            lblWelcome = new Label();
            btnChildren = new Button();
            btnReports = new Button();
            btnPayments = new Button();
            btnMessages = new Button();
            btnSchedule = new Button();
            panelContent = new Panel();
            panelSidebar.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.MistyRose;
            panelSidebar.Controls.Add(lblDateTime);
            panelSidebar.Controls.Add(panelHeader);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(744, 704);
            panelSidebar.TabIndex = 0;
            panelSidebar.Paint += panelSidebar_Paint;
            // 
            // lblDateTime
            // 
            lblDateTime.AutoSize = true;
            lblDateTime.Font = new Font("Vivaldi", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblDateTime.Location = new Point(469, 20);
            lblDateTime.Name = "lblDateTime";
            lblDateTime.Size = new Size(229, 33);
            lblDateTime.TabIndex = 2;
            lblDateTime.Text = "01.01.2024 12:00:00";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.MistyRose;
            panelHeader.Controls.Add(btnLogout);
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Controls.Add(btnChildren);
            panelHeader.Controls.Add(btnReports);
            panelHeader.Controls.Add(btnPayments);
            panelHeader.Controls.Add(btnMessages);
            panelHeader.Controls.Add(btnSchedule);
            panelHeader.Dock = DockStyle.Left;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(363, 704);
            panelHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.LavenderBlush;
            btnLogout.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Italic);
            btnLogout.Location = new Point(10, 392);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(182, 47);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Выход";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Vivaldi", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblWelcome.Location = new Point(12, 20);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(290, 33);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Добро пожаловать!";
            // 
            // btnChildren
            // 
            btnChildren.BackColor = Color.LavenderBlush;
            btnChildren.FlatStyle = FlatStyle.Flat;
            btnChildren.Font = new Font("Vivaldi", 11F, FontStyle.Italic);
            btnChildren.Location = new Point(10, 109);
            btnChildren.Name = "btnChildren";
            btnChildren.Size = new Size(184, 51);
            btnChildren.TabIndex = 0;
            btnChildren.Text = "Дети";
            btnChildren.TextAlign = ContentAlignment.MiddleLeft;
            btnChildren.UseVisualStyleBackColor = false;
            btnChildren.Click += btnChildren_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.LavenderBlush;
            btnReports.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Italic);
            btnReports.Location = new Point(10, 336);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(184, 50);
            btnReports.TabIndex = 3;
            btnReports.Text = "Отчеты";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnPayments
            // 
            btnPayments.BackColor = Color.LavenderBlush;
            btnPayments.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Italic);
            btnPayments.Location = new Point(10, 281);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(184, 49);
            btnPayments.TabIndex = 2;
            btnPayments.Text = "Платежи";
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += btnPayments_Click;
            // 
            // btnMessages
            // 
            btnMessages.BackColor = Color.LavenderBlush;
            btnMessages.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnMessages.Location = new Point(10, 225);
            btnMessages.Name = "btnMessages";
            btnMessages.Size = new Size(184, 50);
            btnMessages.TabIndex = 1;
            btnMessages.Text = "Сообщения";
            btnMessages.TextAlign = ContentAlignment.MiddleLeft;
            btnMessages.UseVisualStyleBackColor = false;
            btnMessages.Click += button1_Click;
            // 
            // btnSchedule
            // 
            btnSchedule.BackColor = Color.LavenderBlush;
            btnSchedule.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnSchedule.Location = new Point(10, 166);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(184, 53);
            btnSchedule.TabIndex = 0;
            btnSchedule.Text = "Расписание";
            btnSchedule.TextAlign = ContentAlignment.MiddleLeft;
            btnSchedule.UseVisualStyleBackColor = false;
            btnSchedule.Click += btnSchedule_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.MistyRose;
            panelContent.Location = new Point(744, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(469, 660);
            panelContent.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(997, 704);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Name = "FormMain";
            Text = "KidsCare - Детский сад";
            Load += FormMain_Load;
            panelSidebar.ResumeLayout(false);
            panelSidebar.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Panel panelHeader;
        private Panel panelContent;
        private Button btnChildren;
        private Button btnSchedule;
        private Button btnLogout;
        private Button btnReports;
        private Button btnPayments;
        private Button btnMessages;
        private Label lblDateTime;
        private Label lblWelcome;
    }
}