using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using GraphPathFinder.Core;

namespace CombinedApp
{
    /// <summary>Вкладка 2: Поиск кратчайших путей в графе (Дейкстра, Флойд–Уоршелл) с визуализацией.</summary>
    public class GraphPathControl : UserControl
    {
        private GraphModel _graph;
        private readonly DataGridView _grid;
        private readonly NumericUpDown _numN;
        private readonly ComboBox _cbFrom, _cbTo;
        private readonly ListBox _lstResult;
        private readonly Panel _panel;
        private List<int> _highlightPath;
        private int _hlFrom = -1, _hlTo = -1;

        public GraphPathControl()
        {
            Dock = DockStyle.Fill;

            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Padding = new Padding(8)
            };

            top.Controls.Add(new Label { Text = "Вершин:", AutoSize = true, Margin = new Padding(0, 7, 4, 4) });
            _numN = new NumericUpDown { Minimum = 1, Maximum = 12, Value = 5, Width = 55, Margin = new Padding(0, 4, 8, 4) };
            var btnBuild = new Button { Text = "Построить матрицу", AutoSize = true, Height = 28, Margin = new Padding(0, 2, 12, 2) };
            btnBuild.Click += (s, e) => BuildGrid((int)_numN.Value);
            top.Controls.Add(_numN);
            top.Controls.Add(btnBuild);

            top.Controls.Add(new Label { Text = "Из:", AutoSize = true, Margin = new Padding(4, 7, 4, 4) });
            _cbFrom = new ComboBox { Width = 65, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 3, 8, 3) };
            top.Controls.Add(_cbFrom);
            top.Controls.Add(new Label { Text = "В:", AutoSize = true, Margin = new Padding(4, 7, 4, 4) });
            _cbTo = new ComboBox { Width = 65, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 3, 12, 3) };
            top.Controls.Add(_cbTo);

            var btnDijkstra = new Button { Text = "Дейкстра (один путь)", AutoSize = true, Height = 28, Margin = new Padding(0, 2, 6, 2) };
            btnDijkstra.Click += (s, e) => RunDijkstra();
            var btnFloyd = new Button { Text = "Флойд (все пары)", AutoSize = true, Height = 28, Margin = new Padding(0, 2, 6, 2) };
            btnFloyd.Click += (s, e) => RunFloyd();
            var btnLoad = new Button { Text = "Загрузить из файла", AutoSize = true, Height = 28, Margin = new Padding(0, 2, 0, 2) };
            btnLoad.Click += (s, e) => LoadFromFile();
            top.Controls.Add(btnDijkstra);
            top.Controls.Add(btnFloyd);
            top.Controls.Add(btnLoad);

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                RowHeadersVisible = true,
                RowHeadersWidth = 55,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            _lstResult = new ListBox { Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
            _panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            _panel.Paint += Panel_Paint;
            _panel.Resize += (s, e) => _panel.Invalidate();

            var rightSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                SplitterDistance = 260,
                Panel1MinSize = 120,
                Panel2MinSize = 140
            };
            rightSplit.Panel1.Controls.Add(_lstResult);
            rightSplit.Panel2.Controls.Add(_panel);

            var mainSplit = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 580,
                Padding = new Padding(8),
                Panel1MinSize = 260,
                Panel2MinSize = 320
            };
            mainSplit.Panel1.Controls.Add(_grid);
            mainSplit.Panel2.Controls.Add(rightSplit);

            Controls.Add(mainSplit);
            Controls.Add(top);
            BuildGrid(5);
        }

        private void BuildGrid(int n)
        {
            try { _graph = new GraphModel(n); }
            catch (Exception ex) { MessageBox.Show(ex.Message); return; }

            _cbFrom.Items.Clear();
            _cbTo.Items.Clear();
            foreach (var name in _graph.Names) { _cbFrom.Items.Add(name); _cbTo.Items.Add(name); }
            if (n > 0) { _cbFrom.SelectedIndex = 0; _cbTo.SelectedIndex = n > 1 ? 1 : 0; }

            _grid.Columns.Clear();
            _grid.Rows.Clear();
            for (int j = 0; j < n; j++) _grid.Columns.Add("c" + j, _graph.Names[j]);
            for (int i = 0; i < n; i++)
            {
                var row = new DataGridViewRow();
                row.HeaderCell.Value = _graph.Names[i];
                for (int j = 0; j < n; j++) row.Cells.Add(new DataGridViewTextBoxCell());
                _grid.Rows.Add(row);
            }
            _lstResult.Items.Clear();
            _highlightPath = null;
            _panel.Invalidate();
        }

        private GraphModel ReadGrid()
        {
            int n = (int)_numN.Value;
            var g = new GraphModel(n);
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    var cell = _grid.Rows[i].Cells[j].Value;
                    if (cell == null || i == j) continue;
                    double w;
                    if (!double.TryParse(cell.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out w))
                        throw new FormatException(string.Format("Вес ребра {0}-{1} не является числом.", g.Names[i], g.Names[j]));
                    if (w < 0)
                        throw new FormatException("Отрицательные веса не допускаются (алгоритмы Дейкстры и Флойда не применимы).");
                    g.SetEdge(i, j, w, directed: false);
                }
            }
            return g;
        }

        private void RunDijkstra()
        {
            try
            {
                _graph = ReadGrid();
                int from = _cbFrom.SelectedIndex, to = _cbTo.SelectedIndex;
                int[] prev;
                double[] dist = PathFinder.Dijkstra(_graph, from, out prev);
                var path = PathFinder.RestorePath(from, to, prev);

                _lstResult.Items.Clear();
                _lstResult.Items.Add("Кратчайшие расстояния от " + _graph.Names[from] + ":");
                for (int i = 0; i < _graph.VertexCount; i++)
                    _lstResult.Items.Add(string.Format("  {0} : {1}", _graph.Names[i],
                        double.IsPositiveInfinity(dist[i]) ? "недостижима" : dist[i].ToString("0.##")));

                if (path == null)
                {
                    _lstResult.Items.Add("Путь " + _graph.Names[from] + " -> " + _graph.Names[to] + " не существует.");
                }
                else
                {
                    _lstResult.Items.Add("Маршрут " + _graph.Names[from] + " -> " + _graph.Names[to] + ": " +
                        string.Join(" -> ", ConvertAll(path, i => _graph.Names[i])) +
                        " (длина " + dist[to].ToString("0.##") + ")");
                    _highlightPath = path;
                    _hlFrom = from;
                    _hlTo = to;
                }
                _panel.Invalidate();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка ввода"); }
        }

        private static string[] ConvertAll(List<int> list, Func<int, string> f)
        {
            var r = new string[list.Count];
            for (int i = 0; i < list.Count; i++) r[i] = f(list[i]);
            return r;
        }

        private void RunFloyd()
        {
            try
            {
                _graph = ReadGrid();
                int?[,] next;
                double[,] d = PathFinder.Floyd(_graph, out next);

                _lstResult.Items.Clear();
                _lstResult.Items.Add("Таблица кратчайших расстояний (Флойд):");
                var header = "      " + string.Join(" ", PadNames());
                _lstResult.Items.Add(header);
                for (int i = 0; i < _graph.VertexCount; i++)
                {
                    var cells = new List<string>();
                    for (int j = 0; j < _graph.VertexCount; j++)
                        cells.Add(double.IsPositiveInfinity(d[i, j]) ? "  -" : d[i, j].ToString("5.##"));
                    _lstResult.Items.Add("  " + _graph.Names[i].PadLeft(3) + "  " + string.Join(" ", cells));
                }
                _highlightPath = null;
                _panel.Invalidate();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Ошибка ввода"); }
        }

        private string[] PadNames()
        {
            var r = new string[_graph.VertexCount];
            for (int i = 0; i < r.Length; i++) r[i] = _graph.Names[i].PadLeft(5);
            return r;
        }

        private void LoadFromFile()
        {
            using (var dlg = new OpenFileDialog { Filter = "Текстовые файлы|*.txt|Все файлы|*.*" })
            {
                if (dlg.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var lines = File.ReadAllLines(dlg.FileName);
                    int n = int.Parse(lines[0].Trim());
                    _numN.Value = n;
                    BuildGrid(n);
                    for (int k = 1; k < lines.Length; k++)
                    {
                        var parts = lines[k].Split(new[] { ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length < 3) continue;
                        int i = Array.IndexOf(_graph.Names, parts[0].ToUpper());
                        int j = Array.IndexOf(_graph.Names, parts[1].ToUpper());
                        if (i >= 0 && j >= 0)
                            _grid.Rows[i].Cells[j].Value = double.Parse(parts[2], CultureInfo.InvariantCulture);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки: " + ex.Message); }
            }
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            if (_graph == null) return;
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int n = _graph.VertexCount;
            var center = new PointF(_panel.Width / 2f, _panel.Height / 2f);
            float radius = Math.Min(_panel.Width, _panel.Height) / 2f - 40;
            if (radius < 40) radius = 40;
            var pos = new PointF[n];
            for (int i = 0; i < n; i++)
            {
                double ang = -Math.PI / 2 + 2 * Math.PI * i / n;
                pos[i] = new PointF(center.X + (float)(radius * Math.Cos(ang)), center.Y + (float)(radius * Math.Sin(ang)));
            }

            using (var edgePen = new Pen(Color.Gray, 1.5f))
            using (var hlPen = new Pen(Color.Red, 3.5f))
            using (var font = new Font("Arial", 8))
            using (var nodeBrush = new SolidBrush(Color.RoyalBlue))
            using (var textBrush = new SolidBrush(Color.White))
            {
                var hlSet = new HashSet<int>(_highlightPath ?? new List<int>());
                for (int i = 0; i < n; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (!_graph.HasEdge(i, j)) continue;
                        bool hl = _highlightPath != null && hlSet.Contains(i) && hlSet.Contains(j) &&
                                  Math.Abs(Array.IndexOf(_highlightPath.ToArray(), i) -
                                           Array.IndexOf(_highlightPath.ToArray(), j)) == 1;
                        g.DrawLine(hl ? hlPen : edgePen, pos[i], pos[j]);
                        var mid = new PointF((pos[i].X + pos[j].X) / 2, (pos[i].Y + pos[j].Y) / 2);
                        string w = _graph.Matrix[i, j].Value.ToString("0.##");
                        g.DrawString(w, font, Brushes.Black, mid.X - 6, mid.Y - 12);
                    }
                }
                for (int i = 0; i < n; i++)
                {
                    var r = new RectangleF(pos[i].X - 14, pos[i].Y - 14, 28, 28);
                    g.FillEllipse(i == _hlFrom ? Brushes.Green : i == _hlTo ? Brushes.Orange : nodeBrush, r);
                    var sz = g.MeasureString(_graph.Names[i], font);
                    g.DrawString(_graph.Names[i], font, textBrush, pos[i].X - sz.Width / 2, pos[i].Y - sz.Height / 2);
                }
            }
        }
    }
}
