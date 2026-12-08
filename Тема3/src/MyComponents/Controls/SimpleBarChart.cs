using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MyComponents.Controls
{
    /// <summary>Элемент управления: столбчатая диаграмма с подписями категорий и значениями.</summary>
    public class SimpleBarChart : Control
    {
        /// <summary>Пары "подпись — значение".</summary>
        public List<KeyValuePair<string, double>> Items { get; } = new List<KeyValuePair<string, double>>();

        /// <summary>Цвет столбцов.</summary>
        public Color BarColor { get; set; } = Color.SteelBlue;

        public SimpleBarChart()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        /// <summary>Задаёт данные диаграммы.</summary>
        public void SetData(IEnumerable<KeyValuePair<string, double>> items)
        {
            Items.Clear();
            Items.AddRange(new List<KeyValuePair<string, double>>(items).ToArray());
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            if (Items.Count == 0)
            {
                g.DrawString("Нет данных", Font, Brushes.Gray, 10, 10);
                return;
            }
            int n = Items.Count;
            int left = 40, bottom = Height - 24;
            int w = (Width - left - 10) / n;
            double max = 0;
            foreach (var it in Items) max = Math.Max(max, it.Value);
            if (max <= 0) max = 1;

            using (var axisPen = new Pen(Color.Gray))
            using (var barBrush = new SolidBrush(BarColor))
            {
                g.DrawLine(axisPen, left, 8, left, bottom);
                g.DrawLine(axisPen, left, bottom, Width - 5, bottom);
                int i = 0;
                foreach (var it in Items)
                {
                    int h = (int)((bottom - 12) * it.Value / max);
                    int x = left + i * w + 2;
                    g.FillRectangle(barBrush, x, bottom - h, Math.Max(6, w - 4), h);
                    g.DrawRectangle(Pens.Black, x, bottom - h, Math.Max(6, w - 4), h);
                    g.DrawString(it.Key, Font, Brushes.Black, x, bottom + 2);
                    g.DrawString(it.Value.ToString("0.##"), Font, Brushes.Black, x, bottom - h - 14);
                    i++;
                }
            }
        }
    }
}
