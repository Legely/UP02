using System.Drawing;
using System.Windows.Forms;

namespace CombinedApp
{
    /// <summary>Объединённое окно для Тем 1 и 2.</summary>
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "УП.02 — Темы 1 и 2: Замена оборудования и Кратчайшие пути в графе";
            Size = new Size(1180, 740);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;

            var tabs = new TabControl { Dock = DockStyle.Fill };

            var tab1 = new TabPage("Тема 1: Замена оборудования");
            tab1.Controls.Add(new EquipmentControl());

            var tab2 = new TabPage("Тема 2: Кратчайшие пути в графе");
            tab2.Controls.Add(new GraphPathControl());

            tabs.TabPages.Add(tab1);
            tabs.TabPages.Add(tab2);
            Controls.Add(tabs);
        }
    }
}
