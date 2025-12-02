namespace Курсовая_ПИ1
{
    partial class FormMessages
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
            txtSearchContacts = new TextBox();
            lstContacts = new ListBox();
            lblContactName = new Label();
            lblContactRole = new Label();
            lblLastSeen = new Label();
            txtChatHistory = new RichTextBox();
            txtNewMessage = new TextBox();
            btnAttach = new Button();
            btnSend = new Button();
            SuspendLayout();
            // 
            // txtSearchContacts
            // 
            txtSearchContacts.Location = new Point(12, 33);
            txtSearchContacts.Name = "txtSearchContacts";
            txtSearchContacts.Size = new Size(337, 35);
            txtSearchContacts.TabIndex = 0;
            txtSearchContacts.TextChanged += txtSearchContacts_TextChanged;
            // 
            // lstContacts
            // 
            lstContacts.FormattingEnabled = true;
            lstContacts.ItemHeight = 30;
            lstContacts.Location = new Point(10, 74);
            lstContacts.Name = "lstContacts";
            lstContacts.Size = new Size(339, 484);
            lstContacts.TabIndex = 1;
            lstContacts.SelectedIndexChanged += lstContacts_SelectedIndexChanged_1;
            // 
            // lblContactName
            // 
            lblContactName.AutoSize = true;
            lblContactName.Location = new Point(474, 9);
            lblContactName.Name = "lblContactName";
            lblContactName.Size = new Size(145, 30);
            lblContactName.TabIndex = 2;
            lblContactName.Text = "Имя контакта";
            // 
            // lblContactRole
            // 
            lblContactRole.AutoSize = true;
            lblContactRole.Location = new Point(654, 9);
            lblContactRole.Name = "lblContactRole";
            lblContactRole.Size = new Size(59, 30);
            lblContactRole.TabIndex = 3;
            lblContactRole.Text = "Роль";
            // 
            // lblLastSeen
            // 
            lblLastSeen.AutoSize = true;
            lblLastSeen.Location = new Point(474, 61);
            lblLastSeen.Name = "lblLastSeen";
            lblLastSeen.Size = new Size(154, 30);
            lblLastSeen.TabIndex = 4;
            lblLastSeen.Text = "Был(а) в сети...";
            // 
            // txtChatHistory
            // 
            txtChatHistory.BackColor = SystemColors.GradientInactiveCaption;
            txtChatHistory.BorderStyle = BorderStyle.None;
            txtChatHistory.Font = new Font("Vivaldi", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            txtChatHistory.Location = new Point(366, 135);
            txtChatHistory.Name = "txtChatHistory";
            txtChatHistory.Size = new Size(590, 400);
            txtChatHistory.TabIndex = 5;
            txtChatHistory.Text = "";
            // 
            // txtNewMessage
            // 
            txtNewMessage.Location = new Point(366, 490);
            txtNewMessage.Name = "txtNewMessage";
            txtNewMessage.Size = new Size(365, 35);
            txtNewMessage.TabIndex = 6;
            txtNewMessage.KeyPress += txtNewMessage_KeyPress;
            // 
            // btnAttach
            // 
            btnAttach.Location = new Point(892, 481);
            btnAttach.Name = "btnAttach";
            btnAttach.Size = new Size(55, 55);
            btnAttach.TabIndex = 7;
            btnAttach.Text = "📎";
            btnAttach.UseVisualStyleBackColor = true;
            btnAttach.Click += btnAttach_Click;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(756, 482);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(130, 53);
            btnSend.TabIndex = 8;
            btnSend.Text = "Отправить";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // FormMessages
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(994, 608);
            Controls.Add(btnSend);
            Controls.Add(btnAttach);
            Controls.Add(txtNewMessage);
            Controls.Add(txtChatHistory);
            Controls.Add(lblLastSeen);
            Controls.Add(lblContactRole);
            Controls.Add(lblContactName);
            Controls.Add(lstContacts);
            Controls.Add(txtSearchContacts);
            Name = "FormMessages";
            Text = "Сообщения";
            Load += FormMessages_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSearchContacts;
        private ListBox lstContacts;
        private Label lblContactName;
        private Label lblContactRole;
        private Label lblLastSeen;
        private RichTextBox txtChatHistory;
        private TextBox txtNewMessage;
        private Button btnAttach;
        private Button btnSend;
    }
}