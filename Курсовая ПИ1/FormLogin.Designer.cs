namespace Курсовая_ПИ1
{
    partial class FormLogin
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
            panelMain = new Panel();
            label2 = new Label();
            label1 = new Label();
            panelLoginBox = new Panel();
            btnExit = new Button();
            lblTitle = new Label();
            lblSubtitle = new Label();
            txtUsername = new TextBox();
            btnLogin = new Button();
            txtPassword = new TextBox();
            cmbUserType = new ComboBox();
            panelMain.SuspendLayout();
            panelLoginBox.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.BackColor = SystemColors.Info;
            panelMain.Controls.Add(label2);
            panelMain.Controls.Add(label1);
            panelMain.Controls.Add(panelLoginBox);
            panelMain.Controls.Add(txtUsername);
            panelMain.Controls.Add(btnLogin);
            panelMain.Controls.Add(txtPassword);
            panelMain.Controls.Add(cmbUserType);
            panelMain.Location = new Point(12, -2);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1008, 558);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Bold | FontStyle.Italic);
            label2.Location = new Point(495, 230);
            label2.Name = "label2";
            label2.Size = new Size(113, 32);
            label2.TabIndex = 7;
            label2.Text = "Пароль:";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Vivaldi", 11.1428576F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(495, 142);
            label1.Name = "label1";
            label1.Size = new Size(95, 32);
            label1.TabIndex = 6;
            label1.Text = "Логин:";
            // 
            // panelLoginBox
            // 
            panelLoginBox.Controls.Add(btnExit);
            panelLoginBox.Controls.Add(lblTitle);
            panelLoginBox.Controls.Add(lblSubtitle);
            panelLoginBox.Location = new Point(3, 2);
            panelLoginBox.Name = "panelLoginBox";
            panelLoginBox.Size = new Size(380, 556);
            panelLoginBox.TabIndex = 0;
            // 
            // btnExit
            // 
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Location = new Point(315, 5);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(30, 30);
            btnExit.TabIndex = 6;
            btnExit.Text = "*";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Showcard Gothic", 21.8571434F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(28, 137);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(287, 63);
            lblTitle.TabIndex = 0;
            lblTitle.Text = " KidsCare";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Curlz MT", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(85, 222);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(194, 37);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Детский сад";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(641, 139);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(250, 35);
            txtUsername.TabIndex = 2;
            // 
            // btnLogin
            // 
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Location = new Point(648, 477);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(243, 52);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Войти в систему";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(641, 226);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(250, 35);
            txtPassword.TabIndex = 3;
            // 
            // cmbUserType
            // 
            cmbUserType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUserType.FormattingEnabled = true;
            cmbUserType.Items.AddRange(new object[] { "Родитель", "Воспитатель", "Администратор" });
            cmbUserType.Location = new Point(641, 320);
            cmbUserType.Name = "cmbUserType";
            cmbUserType.Size = new Size(250, 38);
            cmbUserType.TabIndex = 4;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 568);
            Controls.Add(panelMain);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "KidsCare - Вход";
            Load += FormLogin_Load;
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelLoginBox.ResumeLayout(false);
            panelLoginBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMain;
        private Panel panelLoginBox;
        private Label lblTitle;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label lblSubtitle;
        private Button btnLogin;
        private ComboBox cmbUserType;
        private Button btnExit;
        private Label label2;
        private Label label1;
    }
}