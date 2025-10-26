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
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using Telerik.WinControls.UI;

    public class Frm_OrderSelectDate : Form
    {
        private CheckBox chk_date;
        private Class2 class2_0;
        private ComboBox cmb_datetype;
        private ComboBox cmb_gurantee;
        private ComboBox cmb_Model;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private IContainer icontainer_0;
        private Label label1;
        private Label label15;
        private Label label2;
        private Label label9;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private RadButton radButton1;
        private RadButton radButton2;
        private RadioButton rdb_AllD;
        private RadioButton rdb_AllR;
        private RadioButton rdb_Deliveried;
        private RadioButton rdb_nashod;
        private RadioButton rdb_NotDelivery;
        private RadioButton rdb_Notrepair;
        private RadioButton rdb_repaired;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private string string_0;
        private string string_1;
        private DateTimeSelector txt_end;
        private DateTimeSelector txt_start;

        public Frm_OrderSelectDate()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void chk_date_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chk_date.Checked)
            {
                this.groupBox2.Enabled = true;
                this.groupBox3.Enabled = true;
                this.cmb_datetype.Enabled = true;
            }
            else
            {
                this.groupBox2.Enabled = false;
                this.groupBox3.Enabled = false;
                this.cmb_datetype.Enabled = false;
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

        private void Frm_OrderSelectDate_KeyDown(object sender, KeyEventArgs e)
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

        private void Frm_OrderSelectDate_Load(object sender, EventArgs e)
        {
            this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
            this.class2_0.method_3("SELECT Namemodel FROM Television", this.cmb_gurantee);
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
            this.cmb_datetype.SelectedIndex = 0;
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_OrderSelectDate));
            this.groupBox1 = new GroupBox();
            this.chk_date = new CheckBox();
            this.groupBox3 = new GroupBox();
            this.txt_start = new DateTimeSelector();
            this.label15 = new Label();
            this.groupBox2 = new GroupBox();
            this.txt_end = new DateTimeSelector();
            this.label1 = new Label();
            this.stiReport_0 = new StiReport();
            this.groupBox4 = new GroupBox();
            this.groupBox6 = new GroupBox();
            this.rdb_nashod = new RadioButton();
            this.rdb_AllR = new RadioButton();
            this.rdb_repaired = new RadioButton();
            this.rdb_Notrepair = new RadioButton();
            this.pictureBox2 = new PictureBox();
            this.pictureBox1 = new PictureBox();
            this.radButton2 = new RadButton();
            this.radButton1 = new RadButton();
            this.cmb_gurantee = new ComboBox();
            this.label2 = new Label();
            this.cmb_Model = new ComboBox();
            this.label9 = new Label();
            this.groupBox5 = new GroupBox();
            this.rdb_AllD = new RadioButton();
            this.rdb_NotDelivery = new RadioButton();
            this.rdb_Deliveried = new RadioButton();
            this.stiReport_1 = new StiReport();
            this.stiReport_2 = new StiReport();
            this.cmb_datetype = new ComboBox();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((ISupportInitialize) this.pictureBox2).BeginInit();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            this.radButton2.BeginInit();
            this.radButton1.BeginInit();
            this.groupBox5.SuspendLayout();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.cmb_datetype);
            this.groupBox1.Controls.Add(this.chk_date);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(0xe9, 0x16);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x1c1, 0x67);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.chk_date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chk_date.AutoSize = true;
            this.chk_date.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_date.Location = new Point(0xa6, 0x12);
            this.chk_date.Name = "chk_date";
            this.chk_date.Size = new Size(0x10f, 0x18);
            this.chk_date.TabIndex = 0x10;
            this.chk_date.Text = "تعیین محدوده زمانی ثبت سفارشات بر اساس تاریخ:";
            this.chk_date.UseVisualStyleBackColor = true;
            this.chk_date.CheckedChanged += new EventHandler(this.chk_date_CheckedChanged);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.txt_start);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Enabled = false;
            this.groupBox3.Location = new Point(0xe2, 0x2b);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0xd3, 0x34);
            this.groupBox3.TabIndex = 0x21;
            this.groupBox3.TabStop = false;
            this.txt_start.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_start.Location = new Point(6, 0x11);
            this.txt_start.Name = "txt_start";
            this.txt_start.RightToLeft = RightToLeft.No;
            this.txt_start.Size = new Size(0x90, 0x1d);
            this.txt_start.TabIndex = 0x2c;
            this.txt_start.UsePersianFormat = true;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x9c, 20);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.label15.Click += new EventHandler(this.label15_Click);
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.txt_end);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Enabled = false;
            this.groupBox2.Location = new Point(6, 0x2b);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xd3, 0x34);
            this.groupBox2.TabIndex = 0x22;
            this.groupBox2.TabStop = false;
            this.txt_end.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_end.Location = new Point(6, 0x11);
            this.txt_end.Name = "txt_end";
            this.txt_end.RightToLeft = RightToLeft.No;
            this.txt_end.Size = new Size(0x90, 0x1d);
            this.txt_end.TabIndex = 0x2c;
            this.txt_end.UsePersianFormat = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x9c, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(50, 0x15);
            this.label1.TabIndex = 0x20;
            this.label1.Text = "تا تاریخ:";
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "84ae3bcd115241669c2876e4b514c094";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.groupBox4.Controls.Add(this.groupBox1);
            this.groupBox4.Controls.Add(this.groupBox6);
            this.groupBox4.Controls.Add(this.pictureBox2);
            this.groupBox4.Controls.Add(this.pictureBox1);
            this.groupBox4.Controls.Add(this.radButton2);
            this.groupBox4.Controls.Add(this.radButton1);
            this.groupBox4.Controls.Add(this.cmb_gurantee);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.cmb_Model);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.groupBox5);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(9, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(690, 0xd4);
            this.groupBox4.TabIndex = 8;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "محدوده جستجو";
            this.groupBox6.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox6.BackColor = Color.Transparent;
            this.groupBox6.Controls.Add(this.rdb_nashod);
            this.groupBox6.Controls.Add(this.rdb_AllR);
            this.groupBox6.Controls.Add(this.rdb_repaired);
            this.groupBox6.Controls.Add(this.rdb_Notrepair);
            this.groupBox6.Location = new Point(0xe9, 120);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x1c3, 0x2f);
            this.groupBox6.TabIndex = 6;
            this.groupBox6.TabStop = false;
            this.rdb_nashod.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_nashod.AutoSize = true;
            this.rdb_nashod.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_nashod.ForeColor = Color.DimGray;
            this.rdb_nashod.Location = new Point(0x63, 15);
            this.rdb_nashod.Name = "rdb_nashod";
            this.rdb_nashod.Size = new Size(0x5d, 0x19);
            this.rdb_nashod.TabIndex = 0x13;
            this.rdb_nashod.Text = "غیرقابل تعمیر";
            this.rdb_nashod.UseVisualStyleBackColor = true;
            this.rdb_AllR.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_AllR.AutoSize = true;
            this.rdb_AllR.Checked = true;
            this.rdb_AllR.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_AllR.ForeColor = Color.Black;
            this.rdb_AllR.Location = new Point(0x18e, 15);
            this.rdb_AllR.Name = "rdb_AllR";
            this.rdb_AllR.Size = new Size(0x2e, 0x19);
            this.rdb_AllR.TabIndex = 7;
            this.rdb_AllR.TabStop = true;
            this.rdb_AllR.Text = "همه";
            this.rdb_AllR.UseVisualStyleBackColor = true;
            this.rdb_repaired.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_repaired.AutoSize = true;
            this.rdb_repaired.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_repaired.ForeColor = Color.Blue;
            this.rdb_repaired.Location = new Point(0x130, 15);
            this.rdb_repaired.Name = "rdb_repaired";
            this.rdb_repaired.Size = new Size(0x4e, 0x19);
            this.rdb_repaired.TabIndex = 8;
            this.rdb_repaired.Text = "تعمیر شده";
            this.rdb_repaired.UseVisualStyleBackColor = true;
            this.rdb_Notrepair.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Notrepair.AutoSize = true;
            this.rdb_Notrepair.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Notrepair.ForeColor = Color.Red;
            this.rdb_Notrepair.Location = new Point(0xce, 15);
            this.rdb_Notrepair.Name = "rdb_Notrepair";
            this.rdb_Notrepair.Size = new Size(0x52, 0x19);
            this.rdb_Notrepair.TabIndex = 9;
            this.rdb_Notrepair.Text = "تعمیر نشده";
            this.rdb_Notrepair.UseVisualStyleBackColor = true;
            this.pictureBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pictureBox2.Cursor = Cursors.Hand;
            this.pictureBox2.Image = (System.Drawing.Image) manager.GetObject("pictureBox2.Image");
            this.pictureBox2.Location = new Point(7, 0x47);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new Size(20, 20);
            this.pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0x37;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new EventHandler(this.pictureBox2_Click);
            this.pictureBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pictureBox1.Cursor = Cursors.Hand;
            this.pictureBox1.Image = (System.Drawing.Image) manager.GetObject("pictureBox1.Image");
            this.pictureBox1.Location = new Point(7, 0x26);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(20, 20);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0x36;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
            this.radButton2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Font = new Font("B Yekan", 9.5f);
            this.radButton2.Location = new Point(0x21, 0xb1);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x90, 0x1b);
            this.radButton2.TabIndex = 0x35;
            this.radButton2.Text = "گزارش با اطلاعات کامل";
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Yekan", 9.5f);
            this.radButton1.Location = new Point(0x21, 0x91);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x90, 0x1b);
            this.radButton1.TabIndex = 0x34;
            this.radButton1.Text = "گزارش مختصر";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.cmb_gurantee.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_gurantee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_gurantee.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_gurantee.FormattingEnabled = true;
            this.cmb_gurantee.Location = new Point(0x21, 0x42);
            this.cmb_gurantee.Name = "cmb_gurantee";
            this.cmb_gurantee.Size = new Size(0x90, 0x1d);
            this.cmb_gurantee.TabIndex = 0x18;
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xb3, 0x45);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x30, 0x19);
            this.label2.TabIndex = 0x19;
            this.label2.Text = "گارانتی:";
            this.cmb_Model.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x21, 0x22);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0x90, 0x1d);
            this.cmb_Model.TabIndex = 0x16;
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0xb2, 0x25);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x25, 0x19);
            this.label9.TabIndex = 0x17;
            this.label9.Text = "گروه:";
            this.groupBox5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox5.BackColor = SystemColors.Control;
            this.groupBox5.Controls.Add(this.rdb_AllD);
            this.groupBox5.Controls.Add(this.rdb_NotDelivery);
            this.groupBox5.Controls.Add(this.rdb_Deliveried);
            this.groupBox5.Location = new Point(0xe9, 0xa1);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x1c3, 0x2d);
            this.groupBox5.TabIndex = 0x12;
            this.groupBox5.TabStop = false;
            this.rdb_AllD.AutoSize = true;
            this.rdb_AllD.Checked = true;
            this.rdb_AllD.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_AllD.ForeColor = Color.Black;
            this.rdb_AllD.Location = new Point(0x18e, 15);
            this.rdb_AllD.Name = "rdb_AllD";
            this.rdb_AllD.Size = new Size(0x2e, 0x19);
            this.rdb_AllD.TabIndex = 10;
            this.rdb_AllD.TabStop = true;
            this.rdb_AllD.Text = "همه";
            this.rdb_AllD.UseVisualStyleBackColor = true;
            this.rdb_NotDelivery.AutoSize = true;
            this.rdb_NotDelivery.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_NotDelivery.ForeColor = Color.Black;
            this.rdb_NotDelivery.Location = new Point(0xc9, 15);
            this.rdb_NotDelivery.Name = "rdb_NotDelivery";
            this.rdb_NotDelivery.Size = new Size(0x57, 0x19);
            this.rdb_NotDelivery.TabIndex = 12;
            this.rdb_NotDelivery.Text = "تحویل نشده";
            this.rdb_NotDelivery.UseVisualStyleBackColor = true;
            this.rdb_Deliveried.AutoSize = true;
            this.rdb_Deliveried.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Deliveried.ForeColor = Color.Black;
            this.rdb_Deliveried.Location = new Point(0x12b, 15);
            this.rdb_Deliveried.Name = "rdb_Deliveried";
            this.rdb_Deliveried.Size = new Size(0x53, 0x19);
            this.rdb_Deliveried.TabIndex = 11;
            this.rdb_Deliveried.Text = "تحویل شده";
            this.rdb_Deliveried.UseVisualStyleBackColor = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportGuid = "3c746162e4474577833ea2d6e231e2f3";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("sti_natijeh.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_2.ReportGuid = "9f7c64b98aca432bb8e120f5443038d8";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stigozareshkol.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.cmb_datetype.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_datetype.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_datetype.Enabled = false;
            this.cmb_datetype.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_datetype.FormattingEnabled = true;
            this.cmb_datetype.Items.AddRange(new object[] { "ثبت سفارش", "ثبت تعمیر" });
            this.cmb_datetype.Location = new Point(6, 0x10);
            this.cmb_datetype.Name = "cmb_datetype";
            this.cmb_datetype.Size = new Size(0x9d, 0x1d);
            this.cmb_datetype.TabIndex = 0x38;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2be, 0xe5);
            base.Controls.Add(this.groupBox4);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_OrderSelectDate";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتخاب محدوده تاریخ گزارش";
            base.Load += new EventHandler(this.Frm_OrderSelectDate_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_OrderSelectDate_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            ((ISupportInitialize) this.pictureBox2).EndInit();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            this.radButton2.EndInit();
            this.radButton1.EndInit();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            try
            {
                if ((((this.txt_start.Text == "") | (this.txt_start == null)) | (this.txt_end.Text == "")) | (this.txt_end == null))
                {
                    MessageBox.Show("لطفا محدوده زمانی محاسبه گزارش را انتخاب نمایید");
                }
                else
                {
                    string text = this.txt_start.GetText("yyyy/MM/dd");
                    string str2 = this.txt_end.GetText("yyyy/MM/dd");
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.cmb_Model.SelectedIndex = -1;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.cmb_gurantee.SelectedIndex = -1;
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            string str = "";
            if (this.cmb_datetype.SelectedIndex == 0)
            {
                str = "Reg_Date";
            }
            if (this.cmb_datetype.SelectedIndex == 1)
            {
                str = "Repaired_Date";
            }
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand();
                if (this.chk_date.Checked)
                {
                    if ((this.txt_start.Text == "") | (this.txt_end.Text == ""))
                    {
                        MessageBox.Show("لطفا تاریخ را وارد نمایید", "خطا", MessageBoxButtons.OK);
                        return;
                    }
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                }
                else
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' ORDER BY Reg_Date ASC  ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 ORDER BY Reg_Date ASC  ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 ORDER BY Reg_Date ASC  ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                }
                selectCommand.CommandType = CommandType.Text;
                selectCommand.Connection = connection;
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.databaseDataSet_0.Orders.Clear();
                adapter.Fill(this.databaseDataSet_0.Orders);
                this.stiReport_1.Dispose();
                if (this.chk_date.Checked)
                {
                    this.stiReport_1.Load(Application.StartupPath + @"\ordersdate.mrt");
                    (this.stiReport_1.GetComponentByName("Text12") as StiText).Text = "گزارش مختصر سفارشات از تاریخ: " + this.txt_start.GetText("yyyy/MM/dd") + "  تا  " + this.txt_end.GetText("yyyy/MM/dd");
                }
                else
                {
                    this.stiReport_1.Load(Application.StartupPath + @"\ordersdate.mrt");
                    (this.stiReport_1.GetComponentByName("Text12") as StiText).Text = "گزارش مختصر سفارشات ";
                }
                this.stiReport_1.RegData(this.databaseDataSet_0.Orders);
                this.stiReport_1.Show();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            string str = "";
            if (this.cmb_datetype.SelectedIndex == 0)
            {
                str = "Reg_Date";
            }
            if (this.cmb_datetype.SelectedIndex == 1)
            {
                str = "Repaired_Date";
            }
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand();
                if (this.chk_date.Checked)
                {
                    if ((this.txt_start.Text == "") | (this.txt_end.Text == ""))
                    {
                        MessageBox.Show("لطفا تاریخ را وارد نمایید", "خطا", MessageBoxButtons.OK);
                        return;
                    }
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where " + str + " BETWEEN '" + this.txt_start.GetText("yyyy/MM/dd") + "' And '" + this.txt_end.GetText("yyyy/MM/dd") + "' And settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                }
                else
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' ORDER BY Reg_Date ASC  ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 ORDER BY Reg_Date ASC  ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 ORDER BY Reg_Date ASC  ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ORDER BY Reg_Date ASC ";
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        selectCommand.CommandText = "select * from Orders where settype LIKE N'%" + this.cmb_Model.Text + "%' And guarantycom LIKE  N'" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ORDER BY Reg_Date ASC ";
                    }
                }
                selectCommand.CommandType = CommandType.Text;
                selectCommand.Connection = connection;
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.databaseDataSet_0.Orders.Clear();
                adapter.Fill(this.databaseDataSet_0.Orders);
                this.stiReport_2.Dispose();
                if (this.chk_date.Checked)
                {
                    this.stiReport_2.Load(Application.StartupPath + @"\ordersdate1.mrt");
                    (this.stiReport_2.GetComponentByName("Text12") as StiText).Text = "گزارش کامل سفارشات از تاریخ: " + this.txt_start.GetText("yyyy/MM/dd") + "  تا  " + this.txt_end.GetText("yyyy/MM/dd");
                }
                else
                {
                    this.stiReport_2.Load(Application.StartupPath + @"\ordersdate1.mrt");
                    (this.stiReport_2.GetComponentByName("Text12") as StiText).Text = "گزارش کامل سفارشات ";
                }
                this.stiReport_2.RegData(this.databaseDataSet_0.Orders);
                this.stiReport_2.Show();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
    }
}

