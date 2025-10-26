namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using Telerik.WinControls.UI;

    public class Frm_fastDCash : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox checkBox4;
        private CheckBox chkbox_Bedehkar;
        private CheckBox chkbox_Bestankar;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label lbl_rprman;
        private RadButton radButton1;
        private RadioButton rdb_forooshgah;
        private RadioButton rdb_Pozforooshgah;
        private RadioButton rdb_tamirkar;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private System.Windows.Forms.TextBox textBox1;
        private StiReportDataSource textBox1_1;
        private System.Windows.Forms.TextBox txt_Bedehkar;
        private System.Windows.Forms.TextBox txt_Cost;
        private System.Windows.Forms.TextBox txt_CtmID;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_For;
        private System.Windows.Forms.TextBox txt_MCash;
        private System.Windows.Forms.TextBox txt_Name;

        public Frm_fastDCash()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_2 = "";
            this.string_4 = "0";
            this.string_5 = "1";
            this.string_6 = "";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            Class1.string_3 = "3";
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.rdb_Pozforooshgah.Checked & (this.cmb_hesab.Text == ""))
                {
                    MessageBox.Show("لطفا حساب دستگاه کارت خوان موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else if (this.txt_Cost.Text == "")
                {
                    MessageBox.Show("مبلغ وارد نشده است", "خطا", MessageBoxButtons.OK);
                }
                else if (!this.rdb_forooshgah.Checked & !this.rdb_Pozforooshgah.Checked)
                {
                    MessageBox.Show("لطفا صندوق مورد نظر خود برای واریز این وجه را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    if (this.chkbox_Bedehkar.Checked)
                    {
                        SqlTransaction transaction = null;
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command = new SqlCommand {
                            Connection = connection
                        };
                        connection.Open();
                        transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                        if (!this.chkbox_Bestankar.Checked)
                        {
                            try
                            {
                                string str = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                string str2 = "بابت سفارش فوری شماره: " + this.string_3 + "به نام: " + this.txt_Name.Text;
                                this.class2_0.method_1("insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'" + this.txt_CtmID.Text + "', N'" + str + "', '0', N'" + this.txt_Date.GetText("yyyy/MM/dd") + "', '" + this.txt_Name.Text + "', '" + str2 + "')");
                            }
                            catch
                            {
                                transaction.Commit();
                                connection.Close();
                            }
                        }
                    }
                    int num = 0;
                    int num2 = 0;
                    do
                    {
                        num++;
                        SqlTransaction transaction2 = null;
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command2 = new SqlCommand {
                            Connection = connection2
                        };
                        connection2.Open();
                        transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                        SqlDataReader reader = null;
                        try
                        {
                            string str3 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                            if (str3 != "0")
                            {
                                if (this.rdb_forooshgah.Checked)
                                {
                                    double num3 = 0.0;
                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num3 = System.Convert.ToDouble(reader["TMoney"]);
                                    }
                                    reader.Close();
                                    double num4 = num3 + System.Convert.ToDouble(str3);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num4) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                }
                                if (this.rdb_Pozforooshgah.Checked)
                                {
                                    double num5 = 0.0;
                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_8 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num5 = System.Convert.ToDouble(reader["TMoney"]);
                                    }
                                    reader.Close();
                                    double num6 = num5 + System.Convert.ToDouble(str3);
                                    command2.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num6) + "'  WHERE ID= " + this.string_8 + " ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                }
                                string str4 = "99";
                                double num7 = 0.0;
                                int num8 = 0;
                                reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num8 = System.Convert.ToInt32(reader[0]);
                                }
                                reader.Close();
                                if (num8 > 0)
                                {
                                    string str5 = "";
                                    double num9 = 0.0;
                                    if (this.rdb_Pozforooshgah.Checked)
                                    {
                                        try
                                        {
                                            reader = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str5 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str5 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num9 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num9 = 0.0;
                                        }
                                    }
                                    else
                                    {
                                        try
                                        {
                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str5 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str5 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num9 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num9 = 0.0;
                                        }
                                    }
                                    num7 = (System.Convert.ToDouble(str3) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num9);
                                }
                                string text = this.txt_CtmID.Text;
                                command2.CommandText = string.Concat(new object[] { 
                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", text, ", N'", this.txt_Name.Text, "', '", str3, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str4, "', N'", this.txt_For.Text, "', N'", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                    "', N'0', N'", num7, "' )"
                                });
                                command2.Transaction = transaction2;
                                command2.ExecuteNonQuery();
                                transaction2.Commit();
                                num2 = 1;
                                connection2.Close();
                                PersianCalendar calendar = new PersianCalendar();
                                string str7 = "";
                                string str8 = "";
                                int month = calendar.GetMonth(DateTime.Now);
                                int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                                if (month < 10)
                                {
                                    str7 = "0";
                                }
                                if (dayOfMonth < 10)
                                {
                                    str8 = "0";
                                }
                                string str9 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str7, calendar.GetMonth(DateTime.Now), "/", str8, calendar.GetDayOfMonth(DateTime.Now) });
                                string str10 = DateTime.Now.ToString("T");
                                string str11 = "ثبت دریافت وجه بابت سفارش فوری شماره " + this.string_3;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
                                MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                Class1.string_3 = "0";
                                base.Close();
                            }
                        }
                        catch (Exception exception)
                        {
                            try
                            {
                                if (transaction2 != null)
                                {
                                    transaction2.Rollback();
                                }
                            }
                            catch
                            {
                            }
                            connection2.Close();
                            if (num > 5)
                            {
                                num2 = 1;
                                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num2 == 0);
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }

        private void chkbox_Bedehkar_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chkbox_Bedehkar.Checked)
            {
                this.txt_Bedehkar.Enabled = false;
                this.txt_Bedehkar.Text = "0";
                if (this.txt_Bedehkar.Text != "")
                {
                    this.string_10 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_10);
                    double num3 = System.Convert.ToDouble(this.string_7) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.txt_Cost.Text = this.string_9;
            }
            if (this.chkbox_Bedehkar.Checked)
            {
                this.txt_Bedehkar.Enabled = true;
            }
            this.string_7 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
        }

        private void cmb_hesab_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_hesab.Text != "")
            {
                this.string_8 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_hesab.Text + "'").ToString();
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

        private void Frm_fastDCash_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_fastDCash_Load(object sender, EventArgs e)
        {
            try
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
                this.txt_Date.Text = str3;
                this.string_7 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                this.string_9 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                string str4 = "1";
                int num3 = 0;
                do
                {
                    try
                    {
                        num3++;
                        if (this.string_4 != "0")
                        {
                            double num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= " + this.string_5 + " "));
                            this.txt_MCash.Text = System.Convert.ToString(num4);
                            this.label6.Text = "موجودی صندوق شماره " + this.string_5 + ":";
                            this.lbl_rprman.Text = "(" + this.string_4 + ")";
                            str4 = "2";
                        }
                        else
                        {
                            double num5 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= 1 "));
                            this.txt_MCash.Text = System.Convert.ToString(num5);
                            this.label6.Text = "موجودی صندوق شماره " + 1 + ":";
                            this.lbl_rprman.Text = "(صندوق فروشگاه)";
                            str4 = "2";
                        }
                    }
                    catch
                    {
                        if (num3 > 5)
                        {
                            str4 = "2";
                        }
                    }
                }
                while (str4 == "1");
            }
            catch
            {
                MessageBox.Show("برنامه قادر به آماده سازی صحیح فرم دریافت وجه نقد نیست");
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_fastDCash));
            this.stiReport_0 = new StiReport();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox1_1 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_1 = new StiReport();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.label2 = new Label();
            this.txt_For = new System.Windows.Forms.TextBox();
            this.label4 = new Label();
            this.label1 = new Label();
            this.chkbox_Bestankar = new CheckBox();
            this.label3 = new Label();
            this.txt_Cost = new System.Windows.Forms.TextBox();
            this.txt_Date = new DateTimeSelector();
            this.groupBox1 = new GroupBox();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.radButton1 = new RadButton();
            this.label6 = new Label();
            this.lbl_rprman = new Label();
            this.txt_MCash = new System.Windows.Forms.TextBox();
            this.checkBox4 = new CheckBox();
            this.rdb_forooshgah = new RadioButton();
            this.groupBox2 = new GroupBox();
            this.cmb_hesab = new ComboBox();
            this.rdb_Pozforooshgah = new RadioButton();
            this.rdb_tamirkar = new RadioButton();
            this.stiReport_2 = new StiReport();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.txt_Bedehkar = new System.Windows.Forms.TextBox();
            this.chkbox_Bedehkar = new CheckBox();
            this.groupBox1.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.radButton1.BeginInit();
            this.groupBox2.SuspendLayout();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.textBox1_1);
            this.stiReport_0.ReportGuid = "b9ede1badaa447f0822b7315362b4663";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.textBox1.Enabled = false;
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(0x274, 0xe3);
            this.textBox1.Name = "textBox1";
            this.textBox1.RightToLeft = RightToLeft.No;
            this.textBox1.Size = new Size(0x73, 30);
            this.textBox1.TabIndex = 50;
            this.textBox1.Tag = "";
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.Visible = false;
            this.textBox1_1.Item = this.textBox1;
            this.textBox1_1.Name = "textBox1";
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.textBox1_1);
            this.stiReport_1.ReportGuid = "b85e968a2caa4c748f0d46207151ddca";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.txt_CtmID.Location = new Point(0x174, 0x12);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.ReadOnly = true;
            this.txt_CtmID.Size = new Size(0x73, 0x1c);
            this.txt_CtmID.TabIndex = 6;
            this.txt_CtmID.TabStop = false;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Location = new Point(0xb2, 0x12);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.ReadOnly = true;
            this.txt_Name.Size = new Size(0x77, 0x1c);
            this.txt_Name.TabIndex = 7;
            this.txt_Name.TabStop = false;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.label5.Location = new Point(300, 0x3b);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x23, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "بابت:";
            this.label2.Location = new Point(300, 20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.txt_For.Location = new Point(6, 0x35);
            this.txt_For.Multiline = true;
            this.txt_For.Name = "txt_For";
            this.txt_For.ReadOnly = true;
            this.txt_For.Size = new Size(0x123, 70);
            this.txt_For.TabIndex = 9;
            this.txt_For.TabStop = false;
            this.label4.Location = new Point(0x85, 20);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x27, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاریخ:";
            this.label1.Location = new Point(0x1ec, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x3f, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد مشتری:";
            this.chkbox_Bestankar.AutoSize = true;
            this.chkbox_Bestankar.Location = new Point(0x31, 0x11c);
            this.chkbox_Bestankar.Name = "chkbox_Bestankar";
            this.chkbox_Bestankar.Size = new Size(0xc5, 0x19);
            this.chkbox_Bestankar.TabIndex = 4;
            this.chkbox_Bestankar.TabStop = false;
            this.chkbox_Bestankar.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.chkbox_Bestankar.UseVisualStyleBackColor = true;
            this.chkbox_Bestankar.Visible = false;
            this.label3.Location = new Point(0x1ec, 0x39);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x79, 0x15);
            this.label3.TabIndex = 12;
            this.label3.Text = "مبلغ دریافتی از مشتری:";
            this.txt_Cost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(0x174, 0x37);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.ReadOnly = true;
            this.txt_Cost.Size = new Size(0x73, 30);
            this.txt_Cost.TabIndex = 1;
            this.txt_Cost.TextAlign = HorizontalAlignment.Right;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.txt_Cost.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(7, 0x11);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x7c, 0x1d);
            this.txt_Date.TabIndex = 0x31;
            this.txt_Date.UsePersianFormat = true;
            this.groupBox1.Controls.Add(this.txt_Bedehkar);
            this.groupBox1.Controls.Add(this.chkbox_Bedehkar);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.txt_Cost);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.chkbox_Bestankar);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_For);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(620, 0x86);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x14f, 0x114);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x4a, 0x1d);
            this.btn_Sabt.TabIndex = 0x11;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x3e, 0x114);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4a, 0x1d);
            this.btn_Enseraf.TabIndex = 0x12;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Visible = false;
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0xde, 0x113);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x6b, 0x1d);
            this.radButton1.TabIndex = 20;
            this.radButton1.Text = "صدور فیش";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x83, 0x12);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x8a, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "موجودی صندوق شماره 1:";
            this.lbl_rprman.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_rprman.ForeColor = Color.Blue;
            this.lbl_rprman.Location = new Point(7, 0x30);
            this.lbl_rprman.Name = "lbl_rprman";
            this.lbl_rprman.Size = new Size(0x80, 0x15);
            this.lbl_rprman.TabIndex = 0x19;
            this.lbl_rprman.TextAlign = ContentAlignment.TopCenter;
            this.txt_MCash.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MCash.Location = new Point(12, 0x10);
            this.txt_MCash.Name = "txt_MCash";
            this.txt_MCash.ReadOnly = true;
            this.txt_MCash.Size = new Size(0x73, 0x1c);
            this.txt_MCash.TabIndex = 11;
            this.txt_MCash.TabStop = false;
            this.txt_MCash.TextAlign = HorizontalAlignment.Center;
            this.txt_MCash.TextChanged += new EventHandler(this.txt_MCash_TextChanged);
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new Point(0x31, 0x11c);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new Size(0xc5, 0x19);
            this.checkBox4.TabIndex = 4;
            this.checkBox4.TabStop = false;
            this.checkBox4.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.Visible = false;
            this.rdb_forooshgah.AutoSize = true;
            this.rdb_forooshgah.Checked = true;
            this.rdb_forooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_forooshgah.Location = new Point(0x16f, 0x2e);
            this.rdb_forooshgah.Name = "rdb_forooshgah";
            this.rdb_forooshgah.Size = new Size(0xf3, 0x18);
            this.rdb_forooshgah.TabIndex = 0x1b;
            this.rdb_forooshgah.TabStop = true;
            this.rdb_forooshgah.Text = "واریز مبلغ دریافتی به صندوق اصلی فروشگاه";
            this.rdb_forooshgah.UseVisualStyleBackColor = true;
            this.groupBox2.Controls.Add(this.cmb_hesab);
            this.groupBox2.Controls.Add(this.rdb_Pozforooshgah);
            this.groupBox2.Controls.Add(this.rdb_tamirkar);
            this.groupBox2.Controls.Add(this.rdb_forooshgah);
            this.groupBox2.Controls.Add(this.checkBox4);
            this.groupBox2.Controls.Add(this.txt_MCash);
            this.groupBox2.Controls.Add(this.lbl_rprman);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(5, 0x8d);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(620, 0x80);
            this.groupBox2.TabIndex = 0x13;
            this.groupBox2.TabStop = false;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(12, 0x48);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x126, 0x1a);
            this.cmb_hesab.TabIndex = 0x35;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.cmb_hesab_SelectedIndexChanged);
            this.rdb_Pozforooshgah.AutoSize = true;
            this.rdb_Pozforooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_Pozforooshgah.Location = new Point(0x133, 0x48);
            this.rdb_Pozforooshgah.Name = "rdb_Pozforooshgah";
            this.rdb_Pozforooshgah.Size = new Size(0x12f, 0x18);
            this.rdb_Pozforooshgah.TabIndex = 0x36;
            this.rdb_Pozforooshgah.Text = "دریافت وجه از طریق دستگاه کارت خوان(واریز به حساب)";
            this.rdb_Pozforooshgah.UseVisualStyleBackColor = true;
            this.rdb_Pozforooshgah.CheckedChanged += new EventHandler(this.rdb_Pozforooshgah_CheckedChanged);
            this.rdb_tamirkar.AutoSize = true;
            this.rdb_tamirkar.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_tamirkar.Location = new Point(0x18e, 0x13);
            this.rdb_tamirkar.Name = "rdb_tamirkar";
            this.rdb_tamirkar.Size = new Size(0xd4, 0x18);
            this.rdb_tamirkar.TabIndex = 0x33;
            this.rdb_tamirkar.Text = "واریز مبلغ دریافتی به صندوق تعمیرکار";
            this.rdb_tamirkar.UseVisualStyleBackColor = true;
            this.rdb_tamirkar.Visible = false;
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_2.ReportGuid = "08817e6b33a44d0791570de3dec71dc7";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.txt_Bedehkar.Enabled = false;
            this.txt_Bedehkar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Bedehkar.Location = new Point(0x174, 0x5b);
            this.txt_Bedehkar.Name = "txt_Bedehkar";
            this.txt_Bedehkar.RightToLeft = RightToLeft.No;
            this.txt_Bedehkar.Size = new Size(0x73, 30);
            this.txt_Bedehkar.TabIndex = 0x34;
            this.txt_Bedehkar.Tag = "";
            this.txt_Bedehkar.Text = "0";
            this.txt_Bedehkar.TextAlign = HorizontalAlignment.Center;
            this.txt_Bedehkar.TextChanged += new EventHandler(this.txt_Bedehkar_TextChanged);
            this.txt_Bedehkar.KeyPress += new KeyPressEventHandler(this.txt_Bedehkar_KeyPress);
            this.txt_Bedehkar.KeyUp += new KeyEventHandler(this.txt_Bedehkar_KeyUp);
            this.chkbox_Bedehkar.AutoSize = true;
            this.chkbox_Bedehkar.Location = new Point(0x1eb, 0x5e);
            this.chkbox_Bedehkar.Name = "chkbox_Bedehkar";
            this.chkbox_Bedehkar.Size = new Size(0x5e, 0x19);
            this.chkbox_Bedehkar.TabIndex = 0x33;
            this.chkbox_Bedehkar.Text = "ثبت بدهکاری";
            this.chkbox_Bedehkar.UseVisualStyleBackColor = true;
            this.chkbox_Bedehkar.CheckedChanged += new EventHandler(this.chkbox_Bedehkar_CheckedChanged);
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(630, 0x138);
            base.ControlBox = false;
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.groupBox2);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_fastDCash";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت دریافت وجه نقد";
            base.Load += new EventHandler(this.Frm_fastDCash_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_fastDCash_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            this.radButton1.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            try
            {
                string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                if (str == "")
                {
                    MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید");
                }
                else
                {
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
                        CommandText = "select * from Laptop where ID Like '" + this.string_3 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Laptop.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Laptop);
                    PrinterSettings printerSettings = new PrinterSettings {
                        PrinterName = str
                    };
                    this.stiReport_2.Dispose();
                    this.stiReport_2.Load(Application.StartupPath + @"\Fastservice.mrt");
                    this.stiReport_2.RegData(this.databaseDataSet_0.Laptop);
                    this.stiReport_2.Print(false, printerSettings);
                }
            }
            catch (Exception exception)
            {
                connection.Close();
                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }

        private void rdb_Pozforooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'99999'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
            }
        }

        private void txt_Bedehkar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Bedehkar_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_10 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Bedehkar.Text != "")
                {
                    if (this.txt_Bedehkar.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_10);
                        double num3 = System.Convert.ToDouble(this.string_7) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ بدهکاری وارد شده صحیح نیست.مبلغ بدهکاری باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Bedehkar.Text = "0";
                        this.string_10 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Bedehkar.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_10);
                            double num7 = System.Convert.ToDouble(this.string_7) - num5;
                            this.txt_Cost.Text = System.Convert.ToString(num7);
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_Bedehkar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_Bedehkar.Text.Contains("-") && (this.txt_Bedehkar.Text != string.Empty))
                {
                    this.txt_Bedehkar.Text = string.Format("{0:N0}", double.Parse(this.txt_Bedehkar.Text.Replace(",", "")));
                    this.txt_Bedehkar.Select(this.txt_Bedehkar.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_Cost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Cost_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Cost.Text.Contains("-") && (this.txt_Cost.Text != string.Empty))
            {
                this.txt_Cost.Text = string.Format("{0:N0}", double.Parse(this.txt_Cost.Text.Replace(",", "")));
                this.txt_Cost.Select(this.txt_Cost.TextLength, 0);
            }
        }

        private void txt_MCash_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_MCash.Text.Contains("-") && (this.txt_MCash.Text != string.Empty))
            {
                this.txt_MCash.Text = string.Format("{0:N0}", double.Parse(this.txt_MCash.Text.Replace(",", "")));
                this.txt_MCash.Select(this.txt_MCash.TextLength, 0);
            }
        }

        public string Datacashcode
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

        public string DataCost
        {
            get
            {
                return this.txt_Cost.Text;
            }
            set
            {
                this.txt_Cost.Text = value;
            }
        }

        public string Datafishprintfak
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

        public string DataFor
        {
            get
            {
                return this.txt_For.Text;
            }
            set
            {
                this.txt_For.Text = value;
            }
        }

        public string DataorderID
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

        public string Datarprid1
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

        public string Datarprname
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

        public string Datasbttahvil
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

        public string enserafdisable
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

        public string String_0
        {
            get
            {
                return this.txt_CtmID.Text;
            }
            set
            {
                this.txt_CtmID.Text = value;
            }
        }

        public string String_1
        {
            get
            {
                return this.txt_Name.Text;
            }
            set
            {
                this.txt_Name.Text = value;
            }
        }
    }
}

