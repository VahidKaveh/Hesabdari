namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;
    using Telerik.WinControls.UI;

    public class Frm_Chart : Form
    {
        private RadButton btn_exit;
        private Chart chart1;
        private Chart chart2;
        private TableLayoutPanel gyyrQbXasBB;
        private IContainer icontainer_0;
        private Label label4;
        private Label label5;
        private Label label6;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private TextBox txt_fsoodyear;
        private TextBox txt_Year;

        public Frm_Chart()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.string_3 = "";
            this.string_4 = "";
            this.string_5 = "";
            this.string_6 = "";
            this.string_7 = "";
            this.string_8 = "";
            this.string_9 = "";
            this.string_10 = "";
            this.string_11 = "";
            this.InitializeComponent();
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Chart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Chart_Load(object sender, EventArgs e)
        {
            try
            {
                double num = ((((((((((Convert.ToDouble(this.string_0) + Convert.ToDouble(this.string_1)) + Convert.ToDouble(this.string_2)) + Convert.ToDouble(this.string_4)) + Convert.ToDouble(this.string_3)) + Convert.ToDouble(this.string_5)) + Convert.ToDouble(this.string_6)) + Convert.ToDouble(this.string_7)) + Convert.ToDouble(this.string_8)) + Convert.ToDouble(this.string_9)) + Convert.ToDouble(this.string_10)) + Convert.ToDouble(this.string_11);
                this.chart1.Palette = ChartColorPalette.Berry;
                this.chart1.Titles.Clear();
                this.chart1.Titles.Add(new Title("نمودار سود شش ماهه اول سال", Docking.Top, new Font("B Mitra", 14f, FontStyle.Bold), Color.Indigo));
                this.chart1.Series.Clear();
                this.chart1.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                this.chart1.ChartAreas[0].AxisX.MinorGrid.Enabled = false;
                this.chart1.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
                this.chart1.ChartAreas[0].AxisY.MinorGrid.Enabled = false;
                this.chart1.ChartAreas[0].BackColor = Color.Lavender;
                this.chart1.BackColor = Color.Lavender;
                this.chart1.ChartAreas[0].AxisX.LabelStyle.Font = new Font("B Mitra", 11f, FontStyle.Bold);
                this.chart1.ChartAreas[0].AxisY.LabelStyle.Font = new Font("B Mitra", 11f, FontStyle.Bold);
                Series item = new Series {
                    ChartType = SeriesChartType.Column
                };
                item.Points.AddXY("فروردین", new object[] { this.string_0 });
                item.Points.AddXY("اردیبهشت", new object[] { this.string_1 });
                item.Points.AddXY("خرداد", new object[] { this.string_2 });
                item.Points.AddXY("تیر", new object[] { this.string_3 });
                item.Points.AddXY("مرداد", new object[] { this.string_4 });
                item.Points.AddXY("شهریور", new object[] { this.string_5 });
                item.IsValueShownAsLabel = true;
                item.LabelFormat = "{#,#}";
                item.Font = new Font("B Mitra", 11f, FontStyle.Bold);
                item.IsVisibleInLegend = false;
                item.Color = Color.LightSteelBlue;
                item.Points[0].Color = Color.CornflowerBlue;
                item.Points[1].Color = Color.RoyalBlue;
                item.Points[2].Color = Color.CornflowerBlue;
                item.Points[3].Color = Color.RoyalBlue;
                item.Points[4].Color = Color.CornflowerBlue;
                item.Points[5].Color = Color.RoyalBlue;
                this.chart1.Series.Add(item);
                this.chart2.Palette = ChartColorPalette.Berry;
                this.chart2.Titles.Clear();
                this.chart2.Titles.Add(new Title("نمودار سود شش ماهه دوم سال", Docking.Top, new Font("B Mitra", 14f, FontStyle.Bold), Color.Indigo));
                this.chart2.Series.Clear();
                this.chart2.ChartAreas[0].AxisX.MajorGrid.Enabled = false;
                this.chart2.ChartAreas[0].AxisX.MinorGrid.Enabled = false;
                this.chart2.ChartAreas[0].AxisY.MajorGrid.Enabled = false;
                this.chart2.ChartAreas[0].AxisY.MinorGrid.Enabled = false;
                this.chart2.ChartAreas[0].BackColor = Color.Lavender;
                this.chart2.BackColor = Color.Lavender;
                this.chart2.ChartAreas[0].AxisX.LabelStyle.Font = new Font("B Mitra", 11f, FontStyle.Bold);
                this.chart2.ChartAreas[0].AxisY.LabelStyle.Font = new Font("B Mitra", 11f, FontStyle.Bold);
                Series series2 = new Series {
                    ChartType = SeriesChartType.Column
                };
                series2.Points.AddXY("مهر", new object[] { this.string_6 });
                series2.Points.AddXY("آبان", new object[] { this.string_7 });
                series2.Points.AddXY("آذر", new object[] { this.string_8 });
                series2.Points.AddXY("دی", new object[] { this.string_9 });
                series2.Points.AddXY("بهمن", new object[] { this.string_10 });
                series2.Points.AddXY("اسفند", new object[] { this.string_11 });
                series2.IsValueShownAsLabel = true;
                series2.LabelFormat = "{#,#}";
                series2.Font = new Font("B Mitra", 11f, FontStyle.Bold);
                series2.IsVisibleInLegend = false;
                series2.Color = Color.LightSteelBlue;
                series2.Points[0].Color = Color.CornflowerBlue;
                series2.Points[1].Color = Color.RoyalBlue;
                series2.Points[2].Color = Color.CornflowerBlue;
                series2.Points[3].Color = Color.RoyalBlue;
                series2.Points[4].Color = Color.CornflowerBlue;
                series2.Points[5].Color = Color.RoyalBlue;
                this.chart2.Series.Add(series2);
                this.txt_fsoodyear.Text = Convert.ToString(num);
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void InitializeComponent()
        {
            ChartArea item = new ChartArea();
            Legend legend = new Legend();
            ChartArea area2 = new ChartArea();
            Legend legend2 = new Legend();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Chart));
            this.txt_Year = new TextBox();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_fsoodyear = new TextBox();
            this.chart1 = new Chart();
            this.label6 = new Label();
            this.chart2 = new Chart();
            this.btn_exit = new RadButton();
            this.gyyrQbXasBB = new TableLayoutPanel();
            this.chart1.BeginInit();
            this.chart2.BeginInit();
            this.btn_exit.BeginInit();
            this.gyyrQbXasBB.SuspendLayout();
            base.SuspendLayout();
            this.txt_Year.Anchor = AnchorStyles.Top;
            this.txt_Year.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Year.Location = new Point(0x213, 15);
            this.txt_Year.Name = "txt_Year";
            this.txt_Year.ReadOnly = true;
            this.txt_Year.Size = new Size(100, 30);
            this.txt_Year.TabIndex = 0x11;
            this.txt_Year.TabStop = false;
            this.txt_Year.TextAlign = HorizontalAlignment.Center;
            this.label4.Anchor = AnchorStyles.Top;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x27a, 0x12);
            this.label4.Name = "label4";
            this.label4.Size = new Size(90, 0x15);
            this.label4.TabIndex = 0x12;
            this.label4.Text = "نمودار سود سال:";
            this.label5.Anchor = AnchorStyles.Top;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x166, 0x12);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x8f, 0x15);
            this.label5.TabIndex = 0x18;
            this.label5.Text = "میزان سود خالص این سال:";
            this.txt_fsoodyear.Anchor = AnchorStyles.Top;
            this.txt_fsoodyear.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_fsoodyear.Location = new Point(0xd7, 15);
            this.txt_fsoodyear.Name = "txt_fsoodyear";
            this.txt_fsoodyear.ReadOnly = true;
            this.txt_fsoodyear.Size = new Size(0x8b, 30);
            this.txt_fsoodyear.TabIndex = 0x17;
            this.txt_fsoodyear.TabStop = false;
            this.txt_fsoodyear.TextAlign = HorizontalAlignment.Center;
            this.txt_fsoodyear.TextChanged += new EventHandler(this.txt_fsoodyear_TextChanged);
            this.chart1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.chart1.BackColor = Color.Transparent;
            this.chart1.BorderlineColor = Color.Empty;
            this.chart1.BorderSkin.BackColor = Color.Empty;
            this.chart1.BorderSkin.PageColor = Color.Transparent;
            item.BackColor = Color.Transparent;
            item.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(item);
            legend.Enabled = false;
            legend.Name = "Legend1";
            this.chart1.Legends.Add(legend);
            this.chart1.Location = new Point(3, 3);
            this.chart1.Name = "chart1";
            this.chart1.Size = new Size(0x3a1, 0x11b);
            this.chart1.TabIndex = 0x1f;
            this.chart1.Text = "chart1";
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x1de, 0x99);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0, 13);
            this.label6.TabIndex = 0x22;
            this.label6.TextAlign = ContentAlignment.TopCenter;
            this.label6.Visible = false;
            this.chart2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.chart2.BackColor = Color.Transparent;
            area2.BackColor = Color.Transparent;
            area2.Name = "ChartArea1";
            this.chart2.ChartAreas.Add(area2);
            legend2.Enabled = false;
            legend2.Name = "Legend1";
            this.chart2.Legends.Add(legend2);
            this.chart2.Location = new Point(3, 0x124);
            this.chart2.Name = "chart2";
            this.chart2.Size = new Size(0x3a1, 0x11b);
            this.chart2.TabIndex = 0x23;
            this.chart2.Text = "chart2";
            this.btn_exit.Anchor = AnchorStyles.Bottom;
            this.btn_exit.Cursor = Cursors.Hand;
            this.btn_exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_exit.Location = new Point(0x1ab, 0x29d);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new Size(0x56, 0x1f);
            this.btn_exit.TabIndex = 0x25;
            this.btn_exit.Text = "خروج";
            this.btn_exit.Click += new EventHandler(this.btn_exit_Click);
            this.gyyrQbXasBB.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.gyyrQbXasBB.ColumnCount = 1;
            this.gyyrQbXasBB.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            this.gyyrQbXasBB.Controls.Add(this.chart2, 0, 1);
            this.gyyrQbXasBB.Controls.Add(this.chart1, 0, 0);
            this.gyyrQbXasBB.Location = new Point(3, 0x38);
            this.gyyrQbXasBB.Name = "tableLayoutPanel1";
            this.gyyrQbXasBB.RowCount = 2;
            this.gyyrQbXasBB.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            this.gyyrQbXasBB.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            this.gyyrQbXasBB.Size = new Size(0x3a7, 0x242);
            this.gyyrQbXasBB.TabIndex = 0x26;
            base.AcceptButton = this.btn_exit;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(940, 0x2c2);
            base.Controls.Add(this.gyyrQbXasBB);
            base.Controls.Add(this.btn_exit);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.label5);
            base.Controls.Add(this.txt_fsoodyear);
            base.Controls.Add(this.label4);
            base.Controls.Add(this.txt_Year);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MinimizeBox = false;
            base.Name = "Frm_Chart";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "نمودار سود خالص سالانه";
            base.Load += new EventHandler(this.Frm_Chart_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Chart_KeyDown);
            this.chart1.EndInit();
            this.chart2.EndInit();
            this.btn_exit.EndInit();
            this.gyyrQbXasBB.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_fsoodyear_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_fsoodyear.Text.Contains("-") && (this.txt_fsoodyear.Text != string.Empty))
            {
                this.txt_fsoodyear.Text = string.Format("{0:N0}", double.Parse(this.txt_fsoodyear.Text.Replace(",", "")));
                this.txt_fsoodyear.Select(this.txt_fsoodyear.TextLength, 0);
            }
        }

        public string DataYear
        {
            get
            {
                return this.txt_Year.Text;
            }
            set
            {
                this.txt_Year.Text = value;
            }
        }

        public string finalsood1
        {
            get
            {
                return this.string_0;
            }
            set
            {
                this.string_0 = value;
            }
        }

        public string finalsoodaban8
        {
            get
            {
                return this.string_7;
            }
            set
            {
                this.string_7 = value;
            }
        }

        public string finalsoodazar9
        {
            get
            {
                return this.string_8;
            }
            set
            {
                this.string_8 = value;
            }
        }

        public string finalsoodbah11
        {
            get
            {
                return this.string_10;
            }
            set
            {
                this.string_10 = value;
            }
        }

        public string finalsooddey10
        {
            get
            {
                return this.string_9;
            }
            set
            {
                this.string_9 = value;
            }
        }

        public string finalsoodesf12
        {
            get
            {
                return this.string_11;
            }
            set
            {
                this.string_11 = value;
            }
        }

        public string finalsoodkhor3
        {
            get
            {
                return this.string_2;
            }
            set
            {
                this.string_2 = value;
            }
        }

        public string finalsoodmehr7
        {
            get
            {
                return this.string_6;
            }
            set
            {
                this.string_6 = value;
            }
        }

        public string finalsoodmor5
        {
            get
            {
                return this.string_4;
            }
            set
            {
                this.string_4 = value;
            }
        }

        public string finalsoodord2
        {
            get
            {
                return this.string_1;
            }
            set
            {
                this.string_1 = value;
            }
        }

        public string finalsoodshah6
        {
            get
            {
                return this.string_5;
            }
            set
            {
                this.string_5 = value;
            }
        }

        public string finalsoodtir4
        {
            get
            {
                return this.string_3;
            }
            set
            {
                this.string_3 = value;
            }
        }
    }
}

