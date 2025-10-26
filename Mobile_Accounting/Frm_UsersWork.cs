namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_UsersWork : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private Class2 class2_0;
        private ComboBox cmb_Rprman;
        private StiReportDataSource componentBindingSource;
        private ComponentTableAdapter componentTableAdapter_0;
        private Computer1TableAdapter computer1TableAdapter_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Com;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label10;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private RadButton radButton1;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private StiReport stiReport_0;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Text3;
        private DateTimeSelector txt_Date;

        public Frm_UsersWork()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_UsersWork_MouseWheel);
        }

        private void cmb_Rprman_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cmb_Rprman.Text == "کل کاربران")
                {
                    this.bindingSource_1.Filter = string.Format("Text1 LIKE '%%' ", new object[0]);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Descending);
                }
                else
                {
                    this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + System.Convert.ToInt32(this.cmb_Rprman.Text.Remove(this.cmb_Rprman.Text.IndexOf('-'))) + "' ", new object[0]);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Descending);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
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

        private void Frm_UsersWork_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_UsersWork_Load(object sender, EventArgs e)
        {
            try
            {
                this.computer1TableAdapter_0.Fill(this.databaseDataSet_0.Computer1);
                this.class2_0.method_4("SELECT ID , Namemodel AS Fullname FROM Laptop2", this.cmb_Rprman);
                this.cmb_Rprman.Items.AddRange(new string[] { "کل کاربران" });
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Descending);
                PersianCalendar calendar = new PersianCalendar();
                string str = "";
                string str2 = "";
                int month = calendar.GetMonth(DateTime.Now);
                int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                if (month < 10)
                {
                    str = "0";
                }
                if (dayOfMonth < 10)
                {
                    str2 = "0";
                }
                string str3 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str, calendar.GetMonth(DateTime.Now), "/", str2, calendar.GetDayOfMonth(DateTime.Now) });
                this.txt_Date.Text = str3;
            }
            catch
            {
            }
        }

        private void Frm_UsersWork_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void Frm_UsersWork_Resize(object sender, EventArgs e)
        {
            if (base.WindowState == FormWindowState.Maximized)
            {
                this.dgv_Com.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }
            else
            {
                this.dgv_Com.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_UsersWork));
            this.dgv_Com = new DataGridView();
            this.groupBox1 = new GroupBox();
            this.stiReport_0 = new StiReport();
            this.componentBindingSource = new StiReportDataSource("componentBindingSource", this.bindingSource_0);
            this.radButton1 = new RadButton();
            this.txt_Date = new DateTimeSelector();
            this.cmb_Rprman = new ComboBox();
            this.label10 = new Label();
            this.Text3 = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.computer1TableAdapter_0 = new Computer1TableAdapter();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            this.groupBox1.SuspendLayout();
            this.radButton1.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            base.SuspendLayout();
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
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
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.richtext1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.Text3 });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_1;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(7, 0x3f);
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
            this.dgv_Com.Size = new Size(0x3da, 0x191);
            this.dgv_Com.TabIndex = 3;
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.cmb_Rprman);
            this.groupBox1.Controls.Add(this.dgv_Com);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x3e7, 470);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.componentBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "4e7f4ec505ed4e798ec63159ed940bf7";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.componentBindingSource.Item = this.bindingSource_0;
            this.componentBindingSource.Name = "componentBindingSource";
            this.radButton1.Anchor = AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(870, 490);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x4b, 0x1f);
            this.radButton1.TabIndex = 5;
            this.radButton1.Text = "گزارش";
            this.radButton1.Visible = false;
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x7c, 0x1dc);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(120, 0x1d);
            this.txt_Date.TabIndex = 0x39;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Date.Visible = false;
            this.cmb_Rprman.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(0x287, 0x1c);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0xb9, 0x1d);
            this.cmb_Rprman.TabIndex = 0x3a;
            this.cmb_Rprman.SelectedIndexChanged += new EventHandler(this.cmb_Rprman_SelectedIndexChanged);
            this.label10.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x346, 0x1f);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x99, 0x15);
            this.label10.TabIndex = 0x3b;
            this.label10.Text = "فیلتر بر اساس شناسه کاربری:";
            this.Text3.DataPropertyName = "Text3";
            this.Text3.HeaderText = "ساعت";
            this.Text3.Name = "Text3";
            this.Text3.ReadOnly = true;
            this.Text3.Width = 90;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 70;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "شناسه";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.Width = 90;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "کد کاربر";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Width = 0x4b;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "شرح عملیات";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.Width = 500;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Computer1";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.computer1TableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3f0, 0x1d9);
            base.Controls.Add(this.txt_Date);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_UsersWork";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش عملیات انجام شده توسط کاربران";
            base.Load += new EventHandler(this.Frm_UsersWork_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_UsersWork_KeyDown);
            base.Resize += new EventHandler(this.Frm_UsersWork_Resize);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.radButton1.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }

        private void method_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_0.Dispose();
                string str = "گزارش قطعات موجود در تاریخ " + this.txt_Date.Text;
                this.stiReport_0.Load(Application.StartupPath + @"\ComReport.mrt");
                (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = str;
                this.stiReport_0.RegData(this.databaseDataSet_0.Component);
                this.stiReport_0.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
    }
}

