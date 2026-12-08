using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Экран тестирования: вопросы из банка, таймер, одиночный и множественный выбор, подведение итога.</summary>
    public class TestForm : Form
    {
        private readonly LearnTestApp.Storage.Storage _storage;
        private readonly string _login, _topic;
        private readonly List<Question> _questions;
        private readonly List<HashSet<int>> _answers = new List<HashSet<int>>();
        private int _index = -1;
        private readonly Stopwatch _stopwatch = Stopwatch.StartNew();
        private readonly Timer _timer = new Timer();
        private readonly Label _lblQ, _lblTimer;
        private readonly FlowLayoutPanel _optionsPanel;
        private readonly Button _btnNext;

        public TestForm(LearnTestApp.Storage.Storage storage, string login, string topic)
        {
            _storage = storage;
            _login = login;
            _topic = topic;
            _questions = storage.LoadQuestions().FindAll(q => q.Topic == topic);
            if (_questions.Count == 0)
                _questions.AddRange(storage.LoadQuestions().Where(q => q.Topic == null));

            Text = "Тестирование: " + topic;
            Size = new System.Drawing.Size(640, 460);

            _lblQ = new Label { Left = 20, Top = 50, Width = 580, Height = 60, Font = new Font("Segoe UI", 11) };
            _lblTimer = new Label { Left = 20, Top = 14, AutoSize = true, Font = new Font("Consolas", 11, FontStyle.Bold) };
            _optionsPanel = new FlowLayoutPanel { Left = 20, Top = 115, Width = 580, Height = 220, FlowDirection = FlowDirection.TopDown, AutoScroll = true };
            _btnNext = new Button { Text = "Далее", Left = 20, Top = 355, Width = 580, Height = 40 };
            _btnNext.Click += (s, e) => NextQuestion();

            Controls.AddRange(new Control[] { _lblQ, _lblTimer, _optionsPanel, _btnNext });

            _timer.Interval = 1000;
            _timer.Tick += (s, e) =>
            {
                _lblTimer.Text = string.Format("Время: {0:mm\\:ss}   Вопрос {1} из {2}",
                    _stopwatch.Elapsed, _index + 1, _questions.Count);
            };
            _timer.Start();
            NextQuestion();
        }

        private void NextQuestion()
        {
            if (_index >= 0 && !CollectAnswer()) return;

            _index++;
            if (_index >= _questions.Count) { Finish(); return; }

            var q = _questions[_index];
            _lblQ.Text = (q.Multiple ? "[несколько ответов] " : "") + q.Text;
            _optionsPanel.Controls.Clear();
            for (int i = 0; i < q.Options.Count; i++)
            {
                var box = q.Multiple ? (Control)new CheckBox { Text = q.Options[i], AutoSize = true, Font = new Font("Segoe UI", 10) }
                                     : new RadioButton { Text = q.Options[i], AutoSize = true, Font = new Font("Segoe UI", 10) };
                box.Tag = i;
                _optionsPanel.Controls.Add(box);
            }
            _btnNext.Text = _index == _questions.Count - 1 ? "Завершить тест" : "Далее";
        }

        /// <summary>Сохраняет выбранные варианты текущего вопроса.</summary>
        private bool CollectAnswer()
        {
            var q = _questions[_index];
            var selected = new HashSet<int>();
            foreach (Control c in _optionsPanel.Controls)
            {
                bool on = c is CheckBox ? ((CheckBox)c).Checked : ((RadioButton)c).Checked;
                if (on) selected.Add((int)c.Tag);
            }
            if (selected.Count == 0)
            {
                if (MessageBox.Show("Не выбран ни один вариант. Ответить пустым?", "Подтверждение",
                    MessageBoxButtons.YesNo) != DialogResult.Yes) return false;
            }
            _answers.Add(selected);
            return true;
        }

        private void Finish()
        {
            _timer.Stop();
            _stopwatch.Stop();
            int correct = 0;
            for (int i = 0; i < _questions.Count; i++)
                if (_answers[i].SetEquals(new HashSet<int>(_questions[i].Correct))) correct++;

            _storage.AddResult(new TestResult
            {
                Login = _login,
                Topic = _topic,
                Total = _questions.Count,
                CorrectCount = correct,
                SecondsSpent = (int)_stopwatch.Elapsed.TotalSeconds,
                FinishedAt = DateTime.Now
            });

            double pct = 100.0 * correct / Math.Max(1, _questions.Count);
            MessageBox.Show(string.Format("Тест завершён!\nПравильных ответов: {0} из {1}\nРезультат: {2:0.0}%\nВремя: {3:mm\\:ss}",
                correct, _questions.Count, pct, _stopwatch.Elapsed),
                "Итог", MessageBoxButtons.OK, pct >= 60 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            Close();
        }
    }
}
