using System;
using System.Linq;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Экран входа и регистрации пользователя.</summary>
    public class AuthForm : Form
    {
        private readonly LearnTestApp.Storage.Storage _storage = new LearnTestApp.Storage.Storage();
        private readonly TextBox _txtLogin = new TextBox { Left = 130, Top = 20, Width = 180 };
        private readonly TextBox _txtPass = new TextBox { Left = 130, Top = 52, Width = 180, UseSystemPasswordChar = true };
        private readonly TextBox _txtName = new TextBox { Left = 130, Top = 84, Width = 180 };

        public AuthForm()
        {
            Text = "Обучающее приложение — вход";
            ClientSize = new System.Drawing.Size(360, 175);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(new Label { Text = "Логин:", Left = 30, Top = 23, AutoSize = true });
            Controls.Add(_txtLogin);
            Controls.Add(new Label { Text = "Пароль:", Left = 30, Top = 55, AutoSize = true });
            Controls.Add(_txtPass);
            Controls.Add(new Label { Text = "Имя (рег.):", Left = 30, Top = 87, AutoSize = true });
            Controls.Add(_txtName);
            var btnIn = new Button { Text = "Войти", Left = 30, Top = 125, Width = 130, Height = 30 };
            btnIn.Click += (s, e) => Enter(false);
            var btnReg = new Button { Text = "Регистрация", Left = 180, Top = 125, Width = 130, Height = 30 };
            btnReg.Click += (s, e) => Enter(true);
            Controls.Add(btnIn);
            Controls.Add(btnReg);
        }

        private void Enter(bool register)
        {
            if (string.IsNullOrWhiteSpace(_txtLogin.Text) || string.IsNullOrWhiteSpace(_txtPass.Text))
            {
                MessageBox.Show("Заполните логин и пароль.");
                return;
            }
            var users = _storage.LoadUsers();
            var user = users.FirstOrDefault(u => u.Login == _txtLogin.Text.Trim());
            if (register)
            {
                if (user != null) { MessageBox.Show("Такой логин уже существует."); return; }
                user = new User { Login = _txtLogin.Text.Trim(), Password = _txtPass.Text,
                                  FullName = string.IsNullOrWhiteSpace(_txtName.Text) ? _txtLogin.Text : _txtName.Text };
                users.Add(user);
                _storage.SaveUsers(users);
            }
            else
            {
                if (user == null || user.Password != _txtPass.Text)
                { MessageBox.Show("Неверный логин или пароль."); return; }
            }
            Hide();
            new MainForm(user.Login, user.FullName).ShowDialog();
            Close();
        }
    }
}
