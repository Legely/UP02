using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using EquipmentReplacement.Core;

namespace EquipmentReplacement
{
    /// <summary>Главное окно: ввод исходных данных и вывод оптимального плана замен.</summary>
    public class MainForm : Form
    {
        private readonly TextBox _txtN = new TextBox { Left = 180, Top = 18, Width = 70, Text = "4" };
        private readonly TextBox _txtReplace = new TextBox { Left = 180, Top = 48, Width = 70, Text = "5000" };
        private readonly TextBox _txtInitial = new TextBox { Left = 180, Top = 78, Width = 70, Text = "0" };
        private readonly TextBox _txtRunning = new TextBox { Left = 180, Top = 108, Width = 250, Text = "1000;1500;2500;4000" };
        private readonly DataGridView _grid = new DataGridView { Left = 20, Top = 150, Width = 440, Height = 260, ReadOnly = true, AllowUserToAddRows = false };
        private readonly Label _lblTotal = new Label { Left = 20, Top = 420, AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

        public MainForm()
        {
            Text = "Задача о замене оборудования";
            Size = new Size(500, 540);

            Action<Label> addLabel = l => Controls.Add(l);
            addLabel(new Label { Text = "Срок планирования N (лет):", Left = 20, Top = 21, AutoSize = true });
            addLabel(new Label { Text = "Стоимость нового оборудования:", Left = 20, Top = 51, AutoSize = true });
            addLabel(new Label { Text = "Начальный возраст:", Left = 20, Top = 81, AutoSize = true });
            addLabel(new Label { Text = "Затраты по возрастам (через ;):", Left = 20, Top = 111, AutoSize = true });
            Controls.AddRange(new Control[] { _txtN, _txtReplace, _txtInitial, _txtRunning });

            var btn = new Button { Text = "Рассчитать оптимальный план", Left = 20, Top = 118 + 30, Width = 250 };
            btn.Click += (s, e) => Calculate();
            Controls.Add(btn);
            Controls.Add(_grid);
            Controls.Add(_lblTotal);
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
                if (running.Any(v => v < 0)) throw new FormatException("Затраты на эксплуатацию не могут быть отрицательными.");

                var result = EquipmentOptimizer.Solve(n, replace, running, initial);

                _grid.Columns.Clear();
                _grid.Rows.Clear();
                _grid.Columns.Add("c0", "Год");
                _grid.Columns.Add("c1", "Возраст на начало");
                _grid.Columns.Add("c2", "Решение");
                for (int t = 0; t < n; t++)
                    _grid.Rows.Add(t + 1, t == 0 ? initial.ToString() :
                        (result.Keep[t - 1] ? "" : "0"), result.Keep[t] ? "Сохранить" : "Заменить");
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
