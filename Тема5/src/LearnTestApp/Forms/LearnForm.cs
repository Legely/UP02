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
            Size = new System.Drawing.Size(700, 500);
            MinimumSize = new System.Drawing.Size(540, 400);
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;
            Padding = new Padding(16);

            var lblTitle = new Label { Text = topic.Title, Dock = DockStyle.Top, Height = 36, Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold) };
            var txtTheory = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new System.Drawing.Font("Segoe UI", 10) };
            var txtExample = new TextBox { Dock = DockStyle.Fill, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Font = new System.Drawing.Font("Consolas", 10), BackColor = System.Drawing.Color.AliceBlue };

            var nav = new Panel { Dock = DockStyle.Bottom, Height = 42, Padding = new Padding(0, 8, 0, 0) };
            var btnPrev = new Button { Text = "< Предыдущая", Dock = DockStyle.Left, Width = 140 };
            var btnNext = new Button { Text = "Следующая >", Dock = DockStyle.Right, Width = 140 };
            btnPrev.Click += (s, e) => MoveTopic(-1, lblTitle, txtTheory, txtExample);
            btnNext.Click += (s, e) => MoveTopic(1, lblTitle, txtTheory, txtExample);
            nav.Controls.Add(btnPrev);
            nav.Controls.Add(btnNext);

            var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
            txtTheory.Margin = new Padding(0, 4, 0, 8);
            txtExample.Margin = new Padding(0, 4, 0, 4);
            body.Controls.Add(txtTheory, 0, 0);
            body.Controls.Add(txtExample, 0, 1);

            Action fill = () =>
            {
                lblTitle.Text = _current.Title;
                txtTheory.Text = _current.Theory;
                txtExample.Text = _current.Example;
            };
            fill();

            Controls.Add(body);
            Controls.Add(nav);
            Controls.Add(lblTitle);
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
