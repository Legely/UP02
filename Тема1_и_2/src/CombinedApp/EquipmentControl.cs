using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using EquipmentReplacement.Core;

namespace CombinedApp
{
    /// <summary>Вкладка 1: Задача о замене оборудования (динамическое программирование).</summary>
    public class EquipmentControl : UserControl
    {
        private readonly TextBox _txtN = new TextBox { Width = 100, Text = "4" };
        private readonly TextBox _txtReplace = new TextBox { Width = 100, Text = "5000" };
        private readonly TextBox _txtInitial = new TextBox { Width = 100, Text = "0" };
        private readonly TextBox _txtRunning = new TextBox { Dock = DockStyle.Fill, Text = "1000;1500;2500;4000" };
        private readonly DataGridView _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false
        };
        private readonly Label _lblTotal = new Label
        {
            Dock = DockStyle.Bottom,
            Height = 36,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            Text = "Минимальные суммарные затраты: —"
        };

        public EquipmentControl()
        {
            Dock = DockStyle.Fill;
            Padding = new Padding(12);

            var inputs = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(0, 0, 0, 8)
            };
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            inputs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddRow(inputs, 0, "Срок планирования N (лет):", _txtN);
            AddRow(inputs, 1, "Стоимость нового оборудования:", _txtReplace);
            AddRow(inputs, 2, "Начальный возраст:", _txtInitial);
            AddRow(inputs, 3, "Затраты по возрастам (через ;):", _txtRunning);

            var btn = new Button
            {
                Text = "Рассчитать оптимальный план",
                AutoSize = true,
                Height = 32,
                Padding = new Padding(10, 4, 10, 4),
                Margin = new Padding(0, 6, 0, 6)
            };
            btn.Click += (s, e) => Calculate();
            inputs.Controls.Add(btn, 0, 4);
            inputs.SetColumnSpan(btn, 2);

            var gridContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 6) };
            gridContainer.Controls.Add(_grid);

            Controls.Add(gridContainer);
            Controls.Add(_lblTotal);
            Controls.Add(inputs);
        }

        private static void AddRow(TableLayoutPanel panel, int row, string caption, Control control)
        {
            var lbl = new Label
            {
                Text = caption,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 6, 12, 6)
            };
            control.Margin = new Padding(0, 4, 0, 4);
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(lbl, 0, row);
            panel.Controls.Add(control, 1, row);
        }

        private void Calculate()
        {
            try
            {
                int n = ParseInt(_txtN.Text, 1, 50);
                double replace = ParseDouble(_txtReplace.Text);
                int initial = ParseInt(_txtInitial.Text, 0, 100);
                double[] running = _txtRunning.Text.Split(';')
                    .Select(x => double.Parse(x.Trim(), CultureInfo.InvariantCulture)).ToArray();
                if (running.Any(v => v < 0))
                    throw new FormatException("Затраты на эксплуатацию не могут быть отрицательными.");

                var result = EquipmentOptimizer.Solve(n, replace, running, initial);

                _grid.Columns.Clear();
                _grid.Rows.Clear();
                _grid.Columns.Add("c0", "Год");
                _grid.Columns.Add("c1", "Возраст на начало");
                _grid.Columns.Add("c2", "Решение");
                for (int t = 0; t < n; t++)
                {
                    _grid.Rows.Add(
                        t + 1,
                        t == 0 ? initial.ToString() : (result.Keep[t - 1] ? "" : "0"),
                        result.Keep[t] ? "Сохранить" : "Заменить");
                }
                _lblTotal.Text = "Минимальные суммарные затраты: " + result.TotalCost.ToString("N2");
            }
            catch (FormatException ex) { MessageBox.Show("Ошибка ввода: " + ex.Message); }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private static int ParseInt(string s, int min, int max)
        {
            int v;
            if (!int.TryParse(s, out v) || v < min || v > max)
                throw new FormatException(string.Format("Введите целое число от {0} до {1}.", min, max));
            return v;
        }

        private static double ParseDouble(string s)
        {
            double v;
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) || v < 0)
                throw new FormatException("Введите неотрицательное число.");
            return v;
        }
    }
}
