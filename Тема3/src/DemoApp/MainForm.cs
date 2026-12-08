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
            Size = new Size(760, 520);

            _txtName = new LabeledTextBox { Caption = "Название товара:", Left = 20, Top = 20, Width = 400 };
            _txtName.ValidationRule = LabeledTextBox.RequiredRule();

            _txtCount = new LabeledTextBox { Caption = "Количество:", Left = 20, Top = 55, Width = 400 };
            _txtCount.ValidationRule = LabeledTextBox.IntRule(1, 1000);

            var btnAdd = new Button { Text = "Добавить на диаграмму", Left = 20, Top = 95, Width = 200 };
            btnAdd.Click += (s, e) => AddToChart();

            var btnConfirm = new Button { Text = "Диалог подтверждения", Left = 235, Top = 95, Width = 185 };
            btnConfirm.Click += (s, e) =>
            {
                bool ok = ConfirmHelper.Ask("Очистить диаграмму?");
                Logger.Info("Диалог подтверждения: ответ " + (ok ? "Да" : "Нет"));
                if (ok) { _chart.SetData(new KeyValuePair<string, double>[0]); RefreshChart(); }
            };

            var btnMoney = new Button { Text = "Форматирование", Left = 20, Top = 130, Width = 200 };
            btnMoney.Click += (s, e) =>
            {
                MessageBox.Show("Деньги: " + Formatter.Money(1234.5m) + Environment.NewLine +
                                "Проценты: " + Formatter.Percent(0.25) + Environment.NewLine +
                                "Дата: " + Formatter.Date(DateTime.Today));
                Logger.Info("Демонстрация Formatter");
            };

            _chart = new SimpleBarChart { Left = 20, Top = 175, Width = 700, Height = 220 };
            _lstLog = new ListBox { Left = 20, Top = 405, Width = 700, Height = 70, Font = new Font("Consolas", 9) };

            Controls.AddRange(new Control[] { _txtName, _txtCount, btnAdd, btnConfirm, btnMoney, _chart, _lstLog });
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
