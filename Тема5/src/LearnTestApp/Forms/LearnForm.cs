using System;
using System.Windows.Forms;
using LearnTestApp.Storage;

namespace LearnTestApp.Forms
{
    /// <summary>Экран обучения: теория и пример по выбранной теме, навигация по темам.</summary>
    public class LearnForm : Form
    {
        private readonly LearnTestApp.Storage.Storage _storage;
        private Topic _current;

        public LearnForm(LearnTestApp.Storage.Storage storage, Topic topic)
        {
            _storage = storage;
            _current = topic;
            Text = "Обучение";
            Size = new System.Drawing.Size(640, 460);

            var lblTitle = new Label { Text = topic.Title, Left = 20, Top = 12, AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold) };
            var txtTheory = new TextBox { Left = 20, Top = 48, Width = 580, Height = 180, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new System.Drawing.Font("Segoe UI", 10) };
            var txtExample = new TextBox { Left = 20, Top = 258, Width = 580, Height = 110, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Font = new System.Drawing.Font("Consolas", 10), BackColor = System.Drawing.Color.AliceBlue };

            var btnPrev = new Button { Text = "< Предыдущая", Left = 20, Top = 380, Width = 130 };
            var btnNext = new Button { Text = "Следующая >", Left = 470, Top = 380, Width = 130 };
            btnPrev.Click += (s, e) => MoveTopic(-1, lblTitle, txtTheory, txtExample);
            btnNext.Click += (s, e) => MoveTopic(1, lblTitle, txtTheory, txtExample);

            Action fill = () =>
            {
                lblTitle.Text = _current.Title;
                txtTheory.Text = _current.Theory;
                txtExample.Text = _current.Example;
            };
            fill();

            Controls.AddRange(new Control[] { lblTitle, txtTheory, txtExample, btnPrev, btnNext });
        }

        private void MoveTopic(int delta, Label lblTitle, TextBox txtTheory, TextBox txtExample)
        {
            var topics = _storage.LoadTopics();
            int idx = topics.FindIndex(t => t.Title == _current.Title);
            idx = (idx + delta + topics.Count) % topics.Count;
            _current = topics[idx];
            lblTitle.Text = _current.Title;
            txtTheory.Text = _current.Theory;
            txtExample.Text = _current.Example;
        }
    }
}
