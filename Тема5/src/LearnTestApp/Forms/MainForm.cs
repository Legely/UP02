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
        private readonly ListBox _lstTopics = new ListBox { Dock = DockStyle.Fill, Font = new System.Drawing.Font("Segoe UI", 11) };

        public MainForm(string login, string fullName)
        {
            _login = login; _fullName = fullName;
            Text = "Обучающее приложение — " + fullName;
            Size = new System.Drawing.Size(760, 440);
            MinimumSize = new System.Drawing.Size(600, 340);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            Padding = new Padding(16);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            layout.Controls.Add(new Label { Text = "Темы курса:", AutoSize = true, Margin = new Padding(0, 0, 0, 8) }, 0, 0);
            layout.Controls.Add(_lstTopics, 0, 1);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(16, 0, 0, 0)
            };

            var btnLearn = new Button { Text = "Изучить тему", Width = 260, Height = 42, Margin = new Padding(0, 0, 0, 10) };
            btnLearn.Click += (s, e) =>
            {
                if (_lstTopics.SelectedIndex < 0) { MessageBox.Show("Выберите тему."); return; }
                new LearnForm(_storage, _storage.LoadTopics()[_lstTopics.SelectedIndex]).ShowDialog();
            };

            var btnTest = new Button { Text = "Пройти тест по теме", Width = 260, Height = 42, Margin = new Padding(0, 0, 0, 10) };
            btnTest.Click += (s, e) =>
            {
                if (_lstTopics.SelectedIndex < 0) { MessageBox.Show("Выберите тему."); return; }
                new TestForm(_storage, _login, _storage.LoadTopics()[_lstTopics.SelectedIndex].Title).ShowDialog();
            };

            var btnStat = new Button { Text = "Моя статистика", Width = 260, Height = 42, Margin = new Padding(0, 0, 0, 10) };
            btnStat.Click += (s, e) => MessageBox.Show(_storage.Statistics(_login), "Статистика");

            var btnAll = new Button { Text = "Все результаты", Width = 260, Height = 42, Margin = new Padding(0, 0, 0, 10) };
            btnAll.Click += (s, e) =>
            {
                var rows = _storage.LoadResults()
                    .OrderByDescending(r => r.FinishedAt).Take(20)
                    .Select(r => string.Format("{0:dd.MM HH:mm} | {1} | {2} | {3}/{4} | {5} c",
                        r.FinishedAt, r.Login, r.Topic, r.CorrectCount, r.Total, r.SecondsSpent));
                MessageBox.Show(string.Join("\n", rows.DefaultIfEmpty("Пока нет результатов")), "Последние результаты");
            };

            buttons.Controls.AddRange(new Control[] { btnLearn, btnTest, btnStat, btnAll });
            layout.Controls.Add(buttons, 1, 1);

            Controls.Add(layout);
            Load += (s, e) => _lstTopics.Items.AddRange(_storage.LoadTopics().Select(t => t.Title).ToArray());
        }
    }
}
