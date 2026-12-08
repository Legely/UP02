using System;
using System.Windows.Forms;
using GradeApp.DAL;

namespace GradeApp.Forms
{
    /// <summary>Экран входа: проверка логина и пароля через DAL.</summary>
    public class LoginForm : Form
    {
        private readonly TextBox _txtLogin = new TextBox { Left = 130, Top = 20, Width = 180 };
        private readonly TextBox _txtPassword = new TextBox { Left = 130, Top = 55, Width = 180, UseSystemPasswordChar = true };
        private readonly Database _db = new Database();

        public LoginForm()
        {
            Text = "Вход — Учёт успеваемости";
            ClientSize = new System.Drawing.Size(360, 150);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(new Label { Text = "Логин:", Left = 30, Top = 23, AutoSize = true });
            Controls.Add(_txtLogin);
            Controls.Add(new Label { Text = "Пароль:", Left = 30, Top = 58, AutoSize = true });
            Controls.Add(_txtPassword);
            var btn = new Button { Text = "Войти", Left = 130, Top = 95, Width = 180, Height = 30 };
            btn.Click += (s, e) => Login();
            AcceptButton = btn;
            Controls.Add(btn);
        }

        private void Login()
        {
            var user = _db.Authenticate(_txtLogin.Text.Trim(), _txtPassword.Text);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль.", "Ошибка входа",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Hide();
            MessageBox.Show("Добро пожаловать, " + user.Item1 + " (" + user.Item2 + ")");
            var main = new StudentsForm(user.Item2);
            main.ShowDialog();
            Close();
        }
    }
}
