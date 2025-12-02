using System.Windows.Forms;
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
    public partial class FormMessages : Form
    {
        private string _userType;
        private List<Contact> contacts;
        private List<Message> messages;
        public FormMessages(string userType)
        {
            InitializeComponent();
            _userType = userType;
            LoadContacts();
            SetupEvents();
        }
        private class Contact
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Role { get; set; }
            public string LastSeen { get; set; }
        }

        private class Message
        {
            public int ContactId { get; set; }
            public string Text { get; set; }
            public DateTime Time { get; set; }
            public bool IsMyMessage { get; set; }
        }

        private void LoadContacts()
        {
            contacts = new List<Contact>
            {
                new Contact { Id = 1, Name = "Анна Петрова", Role = "Воспитатель", LastSeen = "только что" },
                new Contact { Id = 2, Name = "Мария Иванова", Role = "Родитель", LastSeen = "5 мин назад" },
                new Contact { Id = 3, Name = "Иван Сидоров", Role = "Администратор", LastSeen = "в сети" }
            };

            lstContacts.Items.Clear();
            foreach (var c in contacts)
                lstContacts.Items.Add(c.Name + " (" + c.Role + ")");
        }

        private void SetupEvents()
        {
            btnSend.Click += btnSend_Click;
            btnAttach.Click += btnAttach_Click;
            lstContacts.SelectedIndexChanged += lstContacts_SelectedIndexChanged_1;
            txtSearchContacts.TextChanged += txtSearchContacts_TextChanged;
            txtNewMessage.KeyPress += txtNewMessage_KeyPress;
        }



        private void LoadChatHistory(int contactId)
        {
            txtChatHistory.Clear();
            AddMessageToChat("Здравствуйте! Как поживает ваш ребенок?", false, DateTime.Now.AddMinutes(-20));
            AddMessageToChat("Все хорошо, спасибо!", true, DateTime.Now.AddMinutes(-15));
        }

        private void AddMessageToChat(string text, bool isMyMessage, DateTime time)
        {
            string who = isMyMessage ? "Я" : "Собеседник";
            txtChatHistory.SelectionColor = isMyMessage ? Color.DarkBlue : Color.Black;
            txtChatHistory.AppendText($"[{time:HH:mm}] {who}: {text}\n\n");
        }





        private void SendMessage()
        {
            string text = txtNewMessage.Text.Trim();
            if (text == "") return;

            AddMessageToChat(text, true, DateTime.Now);
            txtNewMessage.Clear();

            // Ответ от собеседника через 2 секунды
            System.Windows.Forms.Timer t = new System.Windows.Forms.Timer();
            t.Interval = 2000;
            t.Tick += (s, e) =>
            {
                AddMessageToChat("Спасибо за сообщение!", false, DateTime.Now);
                t.Stop();
                t.Dispose();
            };
            t.Start();
        }

        private void FormMessages_Load(object sender, EventArgs e)
        {

        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog();
            d.Filter = "Все файлы|*.*";
            if (d.ShowDialog() == DialogResult.OK)
            {
                string f = Path.GetFileName(d.FileName);
                AddMessageToChat("📎 Прикрепленный файл: " + f, true, DateTime.Now);
            }
        }
        private void lstContacts_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lstContacts.SelectedIndex >= 0)
            {
                var c = contacts[lstContacts.SelectedIndex];
                lblContactName.Text = c.Name;
                lblContactRole.Text = c.Role;
                lblLastSeen.Text = "Был(а) в сети: " + c.LastSeen;

                LoadChatHistory(c.Id);
            }
        }
        
        private void txtNewMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                SendMessage();
            }
        }
        private void txtSearchContacts_TextChanged(object sender, EventArgs e)
        {
            string search = txtSearchContacts.Text.ToLower();
            lstContacts.Items.Clear();

            foreach (var c in contacts.Where(x => x.Name.ToLower().Contains(search) || x.Role.ToLower().Contains(search)))
                lstContacts.Items.Add(c.Name + " (" + c.Role + ")");
        }
    }
}
