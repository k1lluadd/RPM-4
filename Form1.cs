using System;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LoopsLab4
{
    public partial class Form1 : Form
    {
        public Form1() { InitializeComponent(); }

        private double Func(double x, double a)
        {
            if (x <= 0) return 2 * x + 2;
            if (x <= a) return Math.Sqrt(x + 3);
            return Math.Pow(Math.Cos(x + 2), 2);
        }

        private double ParseD(string s) => Convert.ToDouble(s.Replace('.', ','), CultureInfo.GetCultureInfo("ru-RU"));

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text)
                || string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Заполните, пожалуйста, все данные", "Ошибка ввода данных",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            double xn, xk, xh, a;
            try
            {
                xn = ParseD(textBox1.Text);
                xk = ParseD(textBox2.Text);
                xh = ParseD(textBox3.Text);
                a = ParseD(textBox4.Text);
            }
            catch
            {
                MessageBox.Show("Некорректный числовой ввод", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xn >= xk) { MessageBox.Show("Должно выполняться XN < XK"); return; }
            if (xh <= 0) { MessageBox.Show("Шаг XH должен быть > 0"); return; }
            if (a <= 0 || a >= xk) { MessageBox.Show("Параметр a должен удовлетворять 0 < a < XK"); return; }

            dataGridView1.Columns.Clear();
            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "X";
            dataGridView1.Columns[1].Name = "Y";

            chart1.Series.Clear();
            Series s = chart1.Series.Add("y(x)");
            s.ChartType = SeriesChartType.Line;
            s.BorderWidth = 2;

            double ymax = double.MinValue, ymin = double.MaxValue;
            double x = xn;
            int i = 0;
            while (x <= xk + 1e-9)
            {
                double y = Func(x, a);
                double yr = Math.Round(y, 4);
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells[0].Value = Math.Round(x, 4).ToString(CultureInfo.GetCultureInfo("ru-RU"));
                dataGridView1.Rows[i].Cells[1].Value = yr.ToString(CultureInfo.GetCultureInfo("ru-RU"));
                if (y > ymax) ymax = y;
                if (y < ymin) ymin = y;
                s.Points.AddXY(x, y);
                x += xh;
                i++;
            }
            textBox5.Text = Math.Round(ymax, 4).ToString(CultureInfo.GetCultureInfo("ru-RU"));
            textBox6.Text = Math.Round(ymin, 4).ToString(CultureInfo.GetCultureInfo("ru-RU"));
        }

        private void button2_Click(object sender, EventArgs e) { Close(); }
    }
}
