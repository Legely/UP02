using System;
using System.Linq;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Главный экран: выбор темы для обучения, запуск теста, статистика.</summary>
    public class MainForm : Form
    {
        private readonly LearnTestApp.Storage.Storage _storage = new LearnTestApp.Storage.Storage();
        private readonly string _login, _fullName;
        private readonly ListBox _lstTopics = new ListBox { Left = 20, Top = 40, Width = 340, Height = 240, Font = new System.Drawing.Font("Segoe UI", 11) };

        public MainForm(string login, string fullName)
        {
            _login = login; _fullName = fullName;
            Text = "Обучающее приложение — " + fullName;
            Size = new System.Drawing.Size(740, 420);

            Controls.Add(new Label { Text = "Темы курса:", Left = 20, Top = 12, AutoSize = true });
            Controls.Add(_lstTopics);

            var btnLearn = new Button { Text = "Изучить тему", Left = 400, Top = 60, Width = 280, Height = 40 };
            btnLearn.Click += (s, e) =>
            {
                if (_lstTopics.SelectedIndex < 0) { MessageBox.Show("Выберите тему."); return; }
                new LearnForm(_storage, _storage.LoadTopics()[_lstTopics.SelectedIndex]).ShowDialog();
            };

            var btnTest = new Button { Text = "Пройти тест по теме", Left = 400, Top = 110, Width = 280, Height = 40 };
            btnTest.Click += (s, e) =>
            {
                if (_lstTopics.SelectedIndex < 0) { MessageBox.Show("Выберите тему."); return; }
                new TestForm(_storage, _login, _storage.LoadTopics()[_lstTopics.SelectedIndex].Title).ShowDialog();
            };

            var btnStat = new Button { Text = "Моя статистика", Left = 400, Top = 160, Width = 280, Height = 40 };
            btnStat.Click += (s, e) => MessageBox.Show(_storage.Statistics(_login), "Статистика");

            var btnAll = new Button { Text = "Все результаты", Left = 400, Top = 210, Width = 280, Height = 40 };
            btnAll.Click += (s, e) =>
            {
                var rows = _storage.LoadResults()
                    .OrderByDescending(r => r.FinishedAt).Take(20)
                    .Select(r => string.Format("{0:dd.MM HH:mm} | {1} | {2} | {3}/{4} | {5} c",
                        r.FinishedAt, r.Login, r.Topic, r.CorrectCount, r.Total, r.SecondsSpent));
                MessageBox.Show(string.Join("\n", rows.DefaultIfEmpty("Пока нет результатов")), "Последние результаты");
            };

            Controls.AddRange(new Control[] { btnLearn, btnTest, btnStat, btnAll });
            Load += (s, e) => _lstTopics.Items.AddRange(_storage.LoadTopics().Select(t => t.Title).ToArray());
        }
    }
}
