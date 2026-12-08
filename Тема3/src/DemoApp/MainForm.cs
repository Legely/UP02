using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MyComponents.Controls;
using MyComponents.Formatting;
using MyComponents.Logging;
using MyComponents.Validation;

namespace DemoApp
{
    /// <summary>Демонстрационное приложение-«полигон»: использует каждый компонент библиотеки MyComponents.</summary>
    public class MainForm : Form
    {
        private readonly LabeledTextBox _txtName;
        private readonly LabeledTextBox _txtCount;
        private readonly SimpleBarChart _chart;
        private readonly ListBox _lstLog;

        public MainForm()
        {
            Text = "Демонстрация библиотеки MyComponents";
            Size = new Size(780, 560);
            MinimumSize = new Size(640, 460);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            Padding = new Padding(12);

            var topPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                Padding = new Padding(0, 0, 0, 8)
            };

            _txtName = new LabeledTextBox { Caption = "Название товара:", Dock = DockStyle.Top, Margin = new Padding(0, 2, 0, 4) };
            _txtName.ValidationRule = LabeledTextBox.RequiredRule();

            _txtCount = new LabeledTextBox { Caption = "Количество:", Dock = DockStyle.Top, Margin = new Padding(0, 2, 0, 6) };
            _txtCount.ValidationRule = LabeledTextBox.IntRule(1, 1000);

            var btnRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Margin = new Padding(158, 2, 0, 4)
            };

            var btnAdd = new Button { Text = "Добавить на диаграмму", AutoSize = true, Height = 30, Margin = new Padding(0, 0, 8, 4) };
            btnAdd.Click += (s, e) => AddToChart();

            var btnConfirm = new Button { Text = "Диалог подтверждения", AutoSize = true, Height = 30, Margin = new Padding(0, 0, 8, 4) };
            btnConfirm.Click += (s, e) =>
            {
                bool ok = ConfirmHelper.Ask("Очистить диаграмму?");
                Logger.Info("Диалог подтверждения: ответ " + (ok ? "Да" : "Нет"));
                if (ok) { _chart.SetData(new KeyValuePair<string, double>[0]); RefreshChart(); }
            };

            var btnMoney = new Button { Text = "Форматирование", AutoSize = true, Height = 30, Margin = new Padding(0, 0, 0, 4) };
            btnMoney.Click += (s, e) =>
            {
                MessageBox.Show("Деньги: " + Formatter.Money(1234.5m) + Environment.NewLine +
                                "Проценты: " + Formatter.Percent(0.25) + Environment.NewLine +
                                "Дата: " + Formatter.Date(DateTime.Today));
                Logger.Info("Демонстрация Formatter");
            };

            btnRow.Controls.AddRange(new Control[] { btnAdd, btnConfirm, btnMoney });
            topPanel.Controls.Add(_txtName);
            topPanel.Controls.Add(_txtCount);
            topPanel.Controls.Add(btnRow);

            _chart = new SimpleBarChart { Dock = DockStyle.Fill, MinimumSize = new Size(200, 160) };
            _lstLog = new ListBox { Dock = DockStyle.Bottom, Height = 90, Font = new Font("Consolas", 9) };

            Controls.Add(_chart);
            Controls.Add(_lstLog);
            Controls.Add(topPanel);

            FormClosing += (s, e) => Logger.Info("Приложение закрыто");
            Logger.Info("Приложение запущено");
        }

        private void AddToChart()
        {
            bool ok1 = _txtName.ValidateInput();
            bool ok2 = _txtCount.ValidateInput();
            if (!ok1 || !ok2)
            {
                Logger.Warn("Ввод не прошёл валидацию");
                return;
            }
            var data = new List<KeyValuePair<string, double>>(_chart.Items);
            data.Add(new KeyValuePair<string, double>(
                Formatter.Truncate(_txtName.Text, 12), int.Parse(_txtCount.Text)));
            _chart.SetData(data);
            Logger.Info("Добавлена запись: " + _txtName.Text + " = " + _txtCount.Text);
        }

        private void RefreshChart()
        {
            _chart.SetData(_chart.Items);
        }
    }
}
