namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using Telerik.WinControls.UI;

    public class Frm_SelectDate : Form
    {
        private RadButton btn_mohasebe;
        private Class2 class2_0;
        private DatabaseDataSet databaseDataSet_0;
        private DateTimeSelector dateTimeSelector1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private IContainer icontainer_0;
        private Label label1;
        private Label label15;
        private StiReport stiReport_0;
        private string string_0;
        private string string_1;
        private DateTimeSelector txt_Date;

        public Frm_SelectDate()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void btn_mohasebe_Click(object sender, EventArgs e)
        {
            try
            {
                if ((((this.txt_Date.Text == "") | (this.txt_Date == null)) | (this.dateTimeSelector1.Text == "")) | (this.dateTimeSelector1 == null))
                {
                    MessageBox.Show("لطفا محدوده زمانی محاسبه گزارش را انتخاب نمایید");
                }
                else
                {
                    string text = this.txt_Date.GetText("yyyy/MM/dd");
                    string str2 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from CashAccount where Tick1 = 0 And Date_1 BETWEEN '" + text + "' And '" + str2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.databaseDataSet_0.CashAccount.Clear();
                    adapter.Fill(this.databaseDataSet_0.CashAccount);
                    this.stiReport_0.Dispose();
                    this.stiReport_0.Load(Application.StartupPath + @"\1testtest.mrt");
                    (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = "گزارش تراکنش های صندوق از  " + text + "  تا  " + str2;
                    this.stiReport_0.RegData(this.databaseDataSet_0.CashAccount);
                    this.stiReport_0.Show();
                }
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_SelectDate_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SelectDate_Load(object sender, EventArgs e)
        {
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
            this.string_0 = str3;
            this.string_1 = DateTime.Now.ToString("T");
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SelectDate));
            this.groupBox1 = new GroupBox();
            this.groupBox2 = new GroupBox();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.label1 = new Label();
            this.groupBox3 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label15 = new Label();
            this.btn_mohasebe = new RadButton();
            this.stiReport_0 = new StiReport();
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.btn_mohasebe.BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(6, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0xe2, 0x84);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox2.Controls.Add(this.dateTimeSelector1);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new Point(6, 0x43);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xd3, 0x34);
            this.groupBox2.TabIndex = 0x22;
            this.groupBox2.TabStop = false;
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(6, 0x11);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            this.dateTimeSelector1.Size = new Size(0x90, 0x1d);
            this.dateTimeSelector1.TabIndex = 0x2c;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x9c, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(50, 0x15);
            this.label1.TabIndex = 0x20;
            this.label1.Text = "تا تاریخ:";
            this.groupBox3.Controls.Add(this.txt_Date);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(6, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0xd3, 0x34);
            this.groupBox3.TabIndex = 0x21;
            this.groupBox3.TabStop = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(6, 0x11);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x90, 0x1d);
            this.txt_Date.TabIndex = 0x2c;
            this.txt_Date.UsePersianFormat = true;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x9c, 20);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.label15.Click += new EventHandler(this.label15_Click);
            this.btn_mohasebe.Cursor = Cursors.Hand;
            this.btn_mohasebe.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_mohasebe.Location = new Point(0x48, 0x94);
            this.btn_mohasebe.Name = "btn_mohasebe";
            this.btn_mohasebe.Size = new Size(0x5f, 0x1f);
            this.btn_mohasebe.TabIndex = 7;
            this.btn_mohasebe.Text = "مشاهده گزارش";
            this.btn_mohasebe.Click += new EventHandler(this.btn_mohasebe_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "84ae3bcd115241669c2876e4b514c094";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0xef, 0xb9);
            base.Controls.Add(this.btn_mohasebe);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SelectDate";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتخاب محدوده تاریخ گزارش";
            base.Load += new EventHandler(this.Frm_SelectDate_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SelectDate_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_mohasebe.EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }
    }
}

