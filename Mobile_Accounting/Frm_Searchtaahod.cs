namespace Mobile_Accounting
{
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Searchtaahod : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Enseraf;
        private Class2 class2_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private DataGridView dgv_Com;
        private GClass12 gclass12_0;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label11;
        private Label label5;
        private DataGridViewTextBoxColumn longtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private RadioButton rdb_A5;
        private RadioButton rdb_A6;
        private RadButton rdb_chap;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text3DataGridViewTextBoxColumn;
        private TextBox txt_Component;

        public Frm_Searchtaahod()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_Searchtaahod_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از موارد را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    try
                    {
                        string str = System.Convert.ToString(this.dgv_Com.CurrentRow.Cells[0].Value);
                        this.class2_0.method_1("DELETE FROM Laptop1 where ID=" + str + " ");
                        PersianCalendar calendar = new PersianCalendar();
                        string str2 = "";
                        string str3 = "";
                        int month = calendar.GetMonth(DateTime.Now);
                        int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                        if (month < 10)
                        {
                            str2 = "0";
                        }
                        if (dayOfMonth < 10)
                        {
                            str3 = "0";
                        }
                        string str4 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                        string str5 = DateTime.Now.ToString("T");
                        string str6 = string.Concat(new object[] { "حذف تعهد شماره: ", str, "-", this.dgv_Com.CurrentRow.Cells[1].Value });
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                        try
                        {
                            this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}%' OR Namemodel LIKE '%{0}%' OR Text2 LIKE '%{0}%' OR Longtext1 LIKE '%{0}%'", this.txt_Component.Text);
                            this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("به دلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void dgv_Com_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }

        private void dgv_Com_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Com_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Com.Focus();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Searchtaahod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Searchtaahod_Load(object sender, EventArgs e)
        {
            try
            {
                this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void Frm_Searchtaahod_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Searchtaahod));
            this.dgv_Com = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.longtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_Component = new TextBox();
            this.label5 = new Label();
            this.groupBox1 = new GroupBox();
            this.label1 = new Label();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.gclass12_0 = new GClass12();
            this.label11 = new Label();
            this.rdb_A5 = new RadioButton();
            this.rdb_A6 = new RadioButton();
            this.rdb_chap = new RadButton();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_1 = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox1.SuspendLayout();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.rdb_chap.BeginInit();
            base.SuspendLayout();
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.namemodelDataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.longtext1DataGridViewTextBoxColumn, this.text3DataGridViewTextBoxColumn });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(7, 0x38);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style2;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x2ec, 0x183);
            this.dgv_Com.TabIndex = 3;
            this.dgv_Com.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Com_CellFormatting);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "شماره فرم";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 110;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.Width = 120;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "تاریخ تولد";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "کد ملی";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Width = 140;
            this.longtext1DataGridViewTextBoxColumn.DataPropertyName = "Longtext1";
            this.longtext1DataGridViewTextBoxColumn.HeaderText = "نام و مدل دستگاه";
            this.longtext1DataGridViewTextBoxColumn.Name = "longtext1DataGridViewTextBoxColumn";
            this.longtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.longtext1DataGridViewTextBoxColumn.Width = 200;
            this.text3DataGridViewTextBoxColumn.DataPropertyName = "Text3";
            this.text3DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.text3DataGridViewTextBoxColumn.Name = "text3DataGridViewTextBoxColumn";
            this.text3DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Laptop1";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Component.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x184, 0x16);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(280, 0x1d);
            this.txt_Component.TabIndex = 1;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Location = new Point(0x2a2, 0x19);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x3f, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "جستجو";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dgv_Com);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2f9, 0x1c1);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(10, 0x16);
            this.label1.Name = "label1";
            this.label1.Size = new Size(370, 0x1c);
            this.label1.TabIndex = 0x18;
            this.label1.Text = "با وارد کردن شماره فرم،نام مشتری،کد ملی و یا مدل دستگاه جستجو را انجام دهید";
            this.btn_Delete.Anchor = AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x15c, 0x1c7);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 4;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x10b, 0x1c7);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 5;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.gclass12_0.ClearBeforeFill = true;
            this.label11.Anchor = AnchorStyles.Bottom;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x2a4, 0x1cd);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x58, 0x15);
            this.label11.TabIndex = 0x16;
            this.label11.Text = "سایز برگه تعهد:";
            this.rdb_A5.Anchor = AnchorStyles.Bottom;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x235, 0x1cf);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(40, 0x11);
            this.rdb_A5.TabIndex = 0x18;
            this.rdb_A5.Text = "A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.rdb_A6.Anchor = AnchorStyles.Bottom;
            this.rdb_A6.AutoSize = true;
            this.rdb_A6.Checked = true;
            this.rdb_A6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_A6.Location = new Point(0x274, 0x1cf);
            this.rdb_A6.Name = "rdb_A6";
            this.rdb_A6.Size = new Size(40, 0x11);
            this.rdb_A6.TabIndex = 0x17;
            this.rdb_A6.TabStop = true;
            this.rdb_A6.Text = "A6";
            this.rdb_A6.UseVisualStyleBackColor = true;
            this.rdb_chap.Anchor = AnchorStyles.Bottom;
            this.rdb_chap.Cursor = Cursors.Hand;
            this.rdb_chap.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.rdb_chap.Location = new Point(0x1ad, 0x1c7);
            this.rdb_chap.Name = "rdb_chap";
            this.rdb_chap.Size = new Size(0x4b, 0x1f);
            this.rdb_chap.TabIndex = 5;
            this.rdb_chap.Text = "مشاهده";
            this.rdb_chap.Click += new EventHandler(this.rdb_chap_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "1fa02ad18a664de186df7917ad762978";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "c05e44814d2c4fa08923cad0eb5310e2";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(770, 0x1eb);
            base.Controls.Add(this.rdb_chap);
            base.Controls.Add(this.label11);
            base.Controls.Add(this.rdb_A5);
            base.Controls.Add(this.rdb_A6);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_Searchtaahod";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی فرم های تعهد";
            base.Load += new EventHandler(this.Frm_Searchtaahod_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Searchtaahod_KeyDown);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this.rdb_chap.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void rdb_chap_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از فرم ها را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                int index = this.dgv_Com.SelectedRows[0].Index;
                string str = System.Convert.ToString(this.dgv_Com.CurrentRow.Cells[0].Value);
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from Shop where ID = 1",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                SqlCommand command2 = new SqlCommand {
                    CommandText = "select * from Laptop1 where ID Like '" + str + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                DataTable table2 = new DataTable();
                connection.Open();
                adapter2.Fill(table2);
                connection.Close();
                this.databaseDataSet_0.Shop.Clear();
                this.databaseDataSet_0.Laptop1.Clear();
                adapter.Fill(this.databaseDataSet_0.Shop);
                adapter2.Fill(this.databaseDataSet_0.Laptop1);
                if (this.rdb_A5.Checked)
                {
                    this.stiReport_1.Dispose();
                    this.stiReport_1.Load(Application.StartupPath + @"\Taahoda5.mrt");
                    this.stiReport_1.RegData(this.databaseDataSet_0.Laptop1);
                    this.stiReport_1.Show();
                }
                if (this.rdb_A6.Checked)
                {
                    this.stiReport_0.Dispose();
                    this.stiReport_0.Load(Application.StartupPath + @"\Taahod.mrt");
                    this.stiReport_0.RegData(this.databaseDataSet_0.Laptop1);
                    this.stiReport_0.Show();
                }
                try
                {
                    this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}%' OR Namemodel LIKE '%{0}%' OR Text2 LIKE '%{0}%' OR Longtext1 LIKE '%{0}%'", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
                try
                {
                    this.dgv_Com.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات548121354");
            }
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}%' OR Namemodel LIKE '%{0}%' OR Text2 LIKE '%{0}%' OR Longtext1 LIKE '%{0}%'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

