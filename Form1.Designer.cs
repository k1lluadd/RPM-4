namespace LoopsLab4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }

        private System.Windows.Forms.Label label1, label2, label3, label4, label5, label6, label7, labelFormula;
        private System.Windows.Forms.TextBox textBox1, textBox2, textBox3, textBox4, textBox5, textBox6;
        private System.Windows.Forms.Button button1, button2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.labelFormula = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            this.SuspendLayout();

            this.labelFormula.Location = new System.Drawing.Point(20, 20);
            this.labelFormula.Size = new System.Drawing.Size(780, 75);
            this.labelFormula.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelFormula.Text = "y = 2x + 2,        при x ≤ 0\r\ny = √(x + 3),     при 0 < x ≤ a\r\ny = cos²(x + 2), при x > a";
            this.labelFormula.Font = new System.Drawing.Font("Consolas", 10F);

            int row1 = 105;
            this.label1.Location = new System.Drawing.Point(20, row1+3);   this.label1.Size = new System.Drawing.Size(40, 22); this.label1.Text = "XN =";
            this.textBox1.Location = new System.Drawing.Point(60, row1);    this.textBox1.Size = new System.Drawing.Size(60, 22);
            this.label2.Location = new System.Drawing.Point(140, row1+3);  this.label2.Size = new System.Drawing.Size(40, 22); this.label2.Text = "XK =";
            this.textBox2.Location = new System.Drawing.Point(180, row1);   this.textBox2.Size = new System.Drawing.Size(60, 22);
            this.label3.Location = new System.Drawing.Point(260, row1+3);  this.label3.Size = new System.Drawing.Size(40, 22); this.label3.Text = "XH =";
            this.textBox3.Location = new System.Drawing.Point(300, row1);   this.textBox3.Size = new System.Drawing.Size(60, 22);
            this.label4.Location = new System.Drawing.Point(380, row1+3);  this.label4.Size = new System.Drawing.Size(30, 22); this.label4.Text = "a =";
            this.textBox4.Location = new System.Drawing.Point(410, row1);   this.textBox4.Size = new System.Drawing.Size(60, 22);

            this.button1.Location = new System.Drawing.Point(490, row1-2); this.button1.Size = new System.Drawing.Size(300, 30);
            this.button1.Text = "Показать таблицу и экстремумы функции";
            this.button1.Click += new System.EventHandler(this.button1_Click);

            this.label5.Location = new System.Drawing.Point(20, 145);
            this.label5.Size = new System.Drawing.Size(360, 22);
            this.label5.Text = "Таблица значений функции:";
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.dataGridView1.Location = new System.Drawing.Point(20, 170);
            this.dataGridView1.Size = new System.Drawing.Size(360, 300);
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.AllowUserToAddRows = false;

            this.label6.Location = new System.Drawing.Point(400, 175); this.label6.Size = new System.Drawing.Size(150, 22);
            this.label6.Text = "Макс. знач. функции:";
            this.textBox5.Location = new System.Drawing.Point(400, 200); this.textBox5.Size = new System.Drawing.Size(140, 22); this.textBox5.ReadOnly = true;
            this.label7.Location = new System.Drawing.Point(400, 235); this.label7.Size = new System.Drawing.Size(150, 22);
            this.label7.Text = "Мин. знач. функции:";
            this.textBox6.Location = new System.Drawing.Point(400, 260); this.textBox6.Size = new System.Drawing.Size(140, 22); this.textBox6.ReadOnly = true;

            this.chart1.Location = new System.Drawing.Point(555, 170);
            this.chart1.Size = new System.Drawing.Size(245, 300);
            System.Windows.Forms.DataVisualization.Charting.ChartArea ca = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            ca.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(ca);
            System.Windows.Forms.DataVisualization.Charting.Legend lg = new System.Windows.Forms.DataVisualization.Charting.Legend();
            lg.Name = "Legend1";
            this.chart1.Legends.Add(lg);
            this.chart1.Titles.Add("График y(x)");

            this.button2.Location = new System.Drawing.Point(700, 485); this.button2.Size = new System.Drawing.Size(100, 30);
            this.button2.Text = "Выход";
            this.button2.Click += new System.EventHandler(this.button2_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 530);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Controls.Add(this.labelFormula);
            this.Controls.Add(this.label1); this.Controls.Add(this.label2); this.Controls.Add(this.label3); this.Controls.Add(this.label4);
            this.Controls.Add(this.label5); this.Controls.Add(this.label6); this.Controls.Add(this.label7);
            this.Controls.Add(this.textBox1); this.Controls.Add(this.textBox2); this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox4); this.Controls.Add(this.textBox5); this.Controls.Add(this.textBox6);
            this.Controls.Add(this.button1); this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.chart1);
            this.Name = "Form1";
            this.Text = "ЛР №4 Вариант 5 — Студент гр. ИС24 ФИО Гаврилов Артём Викторович";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
