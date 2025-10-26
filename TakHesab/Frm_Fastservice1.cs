namespace TakHesab
{
    using AMS.Profile;
    using Atf.UI;
    using Mobile_Accounting;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.Enumerations;
    using Telerik.WinControls.UI;

    public class Frm_Fastservice1 : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_Enseraf;
        private RadButton btn_newctm;
        private RadButton btn_Sbt;
        private CheckBox chkbox_direct;
        private Class2 class2_0;
        private ComboBox cmb_Rprman;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private double double_0;
        private double double_1;
        private Font font_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox grpbox_Services;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label2;
        private Label label3;
        private Label label6;
        private Label label7;
        private LaptopTableAdapter laptopTableAdapter_0;
        private Label lbl_Maxorderid;
        private ProblemsinfoTableAdapter problemsinfoTableAdapter_0;
        private RadDropDownList radDropDownList2;
        private RadioButton rdb_fishprinter;
        private RadioButton rdb_normalprinter;
        private Label savelabel1;
        private Label savelabel2;
        private Label savelabel3;
        private RadListView service_listview;
        private SqlConnection sqlConnection_0;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private string string_0;
        private string string_1;
        private Timer timer_0;
        private Label txt_ctmname;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_hazineh;
        private System.Windows.Forms.TextBox txt_OtherServices;
        private System.Windows.Forms.TextBox txt_Pish;
        private Label txt_Time;
        private System.Windows.Forms.TextBox txt_total;

        public Frm_Fastservice1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.font_0 = new Font("B Yekan", 10f);
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_newctm_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                Frm_SbtMoshtari moshtari = new Frm_SbtMoshtari {
                    Datacheck = 1
                };
                moshtari.ShowDialog();
                if (Class1.string_2 != "")
                {
                    SqlCommand command = new SqlCommand("SELECT * FROM Customers ", this.sqlConnection_0) {
                        Connection = this.sqlConnection_0
                    };
                    this.sqlConnection_0.Open();
                    DataTable table = new DataTable();
                    DataTable table2 = new DataTable();
                    table2.Columns.Add("ID", typeof(string));
                    table2.Columns.Add("FName", typeof(string));
                    table2.Columns.Add("LName", typeof(string));
                    table2.Columns.Add("TPhone", typeof(string));
                    table2.Columns.Add("FullName", typeof(string));
                    table.Load(command.ExecuteReader());
                    foreach (DataRow row in table.Rows)
                    {
                        DataRow row2 = table2.NewRow();
                        row2["ID"] = row["ID"].ToString();
                        row2["FName"] = row["FName"].ToString();
                        row2["LName"] = row["LName"].ToString();
                        row2["TPhone"] = row["TPhone"].ToString();
                        row2["FullName"] = row["FName"].ToString() + " " + row["LName"].ToString() + "-" + row["TPhone"].ToString();
                        table2.Rows.Add(row2);
                    }
                    this.sqlConnection_0.Close();
                    this.radDropDownList2.DataSource = null;
                    this.radDropDownList2.DataSource = table2;
                    this.radDropDownList2.DisplayMember = "FullName";
                    this.radDropDownList2.ValueMember = "ID";
                    this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                    this.radDropDownList2.Text = Class1.string_2;
                }
                if (this.radDropDownList2.Text == "")
                {
                    this.radDropDownList2.Text = "";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            string str = "";
            string str2 = "";
            if (this.cmb_Rprman.Text == "")
            {
                MessageBox.Show("لطفا تعمیرکار را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.cmb_Rprman.BackColor = Color.SpringGreen;
                this.cmb_Rprman.Focus();
                this.cmb_Rprman.DroppedDown = true;
            }
            else if (!this.radDropDownList2.Text.Contains("-"))
            {
                MessageBox.Show("لطفا مشتری موردنظر خود را مجددا از لیست انتخاب نمایید");
            }
            else
            {
                int num = System.Convert.ToInt32(this.cmb_Rprman.Text.Remove(this.cmb_Rprman.Text.IndexOf('-')));
                string str3 = "";
                string str4 = "";
                int num2 = 0;
                try
                {
                    if (this.rdb_fishprinter.Checked)
                    {
                        str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                        if ((str == "") && !this.chkbox_direct.Checked)
                        {
                            MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید.در صورتی که تعمیرگاه شما فاقد فیش پرینتر می باشد.گزینه انصراف از چاپ را انتخاب و سپس اقدام به ثبت این سفارش نمایید ");
                            return;
                        }
                    }
                    if (this.rdb_normalprinter.Checked)
                    {
                        str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        if ((str2 == "") && !this.chkbox_direct.Checked)
                        {
                            MessageBox.Show("پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، پرینتر پیش فرض برنامه را مشخص نمایید.در صورتی که تعمیرگاه شما فاقد پرینتر می باشد.گزینه انصراف از چاپ را انتخاب و سپس اقدام به ثبت این سفارش نمایید ");
                            return;
                        }
                    }
                    if (this.txt_Pish.Text == "")
                    {
                        this.txt_Pish.Text = "0";
                        this.double_0 = System.Convert.ToDouble(this.txt_Pish.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_hazineh.Text.Replace(",", string.Empty).Trim());
                        this.txt_total.Text = this.double_0.ToString();
                    }
                    try
                    {
                        this.string_0 = this.class2_0.method_5("SELECT MAX(id) FROM Laptop ");
                    }
                    catch
                    {
                    }
                    this.lbl_Maxorderid.Text = this.string_0;
                    if ((this.txt_total.Text == "0") | (this.txt_total.Text == ""))
                    {
                        MessageBox.Show("جمع مبلغ خدمات انتخاب شده باید بزرگتر از صفر(0) باشد", "خطا", MessageBoxButtons.OK);
                    }
                    else if (this.radDropDownList2.Text == "")
                    {
                        MessageBox.Show("لطفا مشتری موردنظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        this.savelabel1.Text = "";
                        this.savelabel2.Text = "";
                        this.savelabel3.Text = "";
                        for (int i = 0; i < this.service_listview.Items.Count; i++)
                        {
                            if (this.service_listview.Items[i].CheckState == ToggleState.On)
                            {
                                this.savelabel3.Text = this.savelabel3.Text + "-" + this.service_listview.Items[i].Text;
                            }
                        }
                        str3 = this.savelabel3.Text + "-" + this.txt_OtherServices.Text;
                        if (str3 == "-")
                        {
                            MessageBox.Show(" خدمات فوری باید انتخاب شده باشد ", "خطا", MessageBoxButtons.OK);
                            this.savelabel1.Text = "";
                            this.savelabel2.Text = "";
                            this.savelabel3.Text = "";
                        }
                        else
                        {
                            try
                            {
                                try
                                {
                                    num2 = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'"));
                                    bool flag = false;
                                    try
                                    {
                                        flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM Customers where id= N'" + num2 + "'"));
                                    }
                                    catch
                                    {
                                        flag = false;
                                    }
                                    if (flag && (MessageBox.Show("این مشتری در لیست سیاه قرار دارد.آیا مایل به ثبت این سفارش هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.No))
                                    {
                                        MessageBox.Show("عملیات کنسل شد");
                                        base.Close();
                                        return;
                                    }
                                    this.radDropDownList2.Text = this.radDropDownList2.Text.Remove(this.radDropDownList2.Text.IndexOf('-'));
                                    str4 = this.txt_total.Text.Replace(",", string.Empty).Trim();
                                    List<SqlParameter> list = new List<SqlParameter>();
                                    SqlParameter parameter = new SqlParameter {
                                        ParameterName = "@Namemodel1",
                                        SqlDbType = SqlDbType.NVarChar,
                                        Value = this.radDropDownList2.Text
                                    };
                                    SqlParameter parameter2 = new SqlParameter {
                                        ParameterName = "@Text11",
                                        SqlDbType = SqlDbType.NVarChar,
                                        Value = this.txt_Date.GetText("yyyy/MM/dd")
                                    };
                                    SqlParameter parameter3 = new SqlParameter {
                                        ParameterName = "@Text22",
                                        SqlDbType = SqlDbType.NVarChar,
                                        Value = this.txt_Time.Text
                                    };
                                    SqlParameter parameter4 = new SqlParameter {
                                        ParameterName = "@Number11",
                                        SqlDbType = SqlDbType.Float,
                                        Value = str4
                                    };
                                    SqlParameter parameter5 = new SqlParameter {
                                        ParameterName = "@Longtext11",
                                        SqlDbType = SqlDbType.NVarChar,
                                        Value = str3
                                    };
                                    SqlParameter parameter6 = new SqlParameter {
                                        ParameterName = "@Tick11",
                                        SqlDbType = SqlDbType.Bit,
                                        Value = true
                                    };
                                    SqlParameter parameter7 = new SqlParameter {
                                        ParameterName = "@ctmid1",
                                        SqlDbType = SqlDbType.NVarChar,
                                        Value = num2
                                    };
                                    SqlParameter parameter8 = new SqlParameter {
                                        ParameterName = "@Text33",
                                        SqlDbType = SqlDbType.NVarChar,
                                        Value = num
                                    };
                                    list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5, parameter6, parameter7, parameter8 });
                                    this.string_0 = this.class2_0.method_0("insert into Laptop  \r\n                                            (Namemodel,Text1,Text2,Number1,Longtext1,Tick1,ctmid,Text3) \r\n                                            VALUES (@Namemodel1, @Text11, @Text22, @Number11, @Longtext11, @Tick11, @ctmid1, @Text33)", list).ToString();
                                }
                                catch (Exception exception)
                                {
                                    MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    return;
                                }
                                try
                                {
                                    if (!this.chkbox_direct.Checked)
                                    {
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
                                            CommandText = "select * from Customers where ID Like '" + num2 + "' ",
                                            CommandType = CommandType.Text,
                                            Connection = connection
                                        };
                                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                                        DataTable table2 = new DataTable();
                                        connection.Open();
                                        adapter2.Fill(table2);
                                        connection.Close();
                                        SqlCommand command3 = new SqlCommand {
                                            CommandText = "select * from Laptop where ID Like '" + this.string_0 + "' ",
                                            CommandType = CommandType.Text,
                                            Connection = connection
                                        };
                                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                                        DataTable table3 = new DataTable();
                                        connection.Open();
                                        adapter3.Fill(table3);
                                        connection.Close();
                                        this.databaseDataSet_0.Shop.Clear();
                                        this.databaseDataSet_0.Customers.Clear();
                                        this.databaseDataSet_0.Laptop.Clear();
                                        adapter.Fill(this.databaseDataSet_0.Shop);
                                        adapter2.Fill(this.databaseDataSet_0.Customers);
                                        adapter3.Fill(this.databaseDataSet_0.Laptop);
                                        PrinterSettings printerSettings = new PrinterSettings();
                                        if (this.rdb_fishprinter.Checked)
                                        {
                                            printerSettings.PrinterName = str;
                                        }
                                        else
                                        {
                                            printerSettings.PrinterName = str2;
                                        }
                                        string str5 = "";
                                        if (this.rdb_fishprinter.Checked)
                                        {
                                            this.stiReport_0.Dispose();
                                            this.stiReport_0.Load(Application.StartupPath + @"\Fastservice.mrt");
                                            this.stiReport_0.RegData(this.databaseDataSet_0.Laptop);
                                            this.stiReport_0.Print(false, printerSettings);
                                        }
                                        else
                                        {
                                            try
                                            {
                                                str5 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                                            }
                                            catch
                                            {
                                            }
                                            if (str5.Contains("A5"))
                                            {
                                                this.stiReport_1.Dispose();
                                                this.stiReport_1.Load(Application.StartupPath + @"\FastserviceA5.mrt");
                                                this.stiReport_1.RegData(this.databaseDataSet_0.Laptop);
                                                this.stiReport_1.Print(false, printerSettings);
                                            }
                                            if (((str5 == "A6") | (str5 == "")) | (str5 == "Error"))
                                            {
                                                this.stiReport_2.Dispose();
                                                this.stiReport_2.Load(Application.StartupPath + @"\FastserviceA6.mrt");
                                                this.stiReport_2.RegData(this.databaseDataSet_0.Laptop);
                                                this.stiReport_2.Print(false, printerSettings);
                                            }
                                        }
                                    }
                                }
                                catch (Exception exception2)
                                {
                                    MessageBox.Show(exception2.Message + "خطای غیرمنتظره در آماده سازی فرم چاپ-لطفا با مراجعه به قسمت جستجو خدمات فوری، فاکتور این سفارش را چاپ کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                }
                            }
                            catch (Exception exception3)
                            {
                                MessageBox.Show(exception3.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                            PersianCalendar calendar = new PersianCalendar();
                            string str6 = "";
                            string str7 = "";
                            int month = calendar.GetMonth(DateTime.Now);
                            int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                            if (month < 10)
                            {
                                str6 = "0";
                            }
                            if (dayOfMonth < 10)
                            {
                                str7 = "0";
                            }
                            string str8 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str6, calendar.GetMonth(DateTime.Now), "/", str7, calendar.GetDayOfMonth(DateTime.Now) });
                            string str9 = DateTime.Now.ToString("T");
                            string str10 = "ثبت سفارش فوری شماره " + this.string_0;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str8 + "', N'" + str9 + "', N'" + str10 + "' )");
                            try
                            {
                                string str11 = "بابت انجام خدمات " + System.Convert.ToString(str3) + " و با هزینه  " + System.Convert.ToString(str4);
                                Frm_fastDCash cash2 = new Frm_fastDCash {
                                    String_0 = num2.ToString(),
                                    String_1 = this.radDropDownList2.Text,
                                    DataCost = str4.ToString(),
                                    DataFor = str11.ToString(),
                                    DataorderID = this.string_0.ToString(),
                                    Datacashcode = "1",
                                    Datarprname = "صندوق فروشگاه",
                                    Datarprid1 = "1",
                                    Datasbttahvil = "OK"
                                };
                                cash2.ShowDialog();
                                if (Class1.string_3 == "0")
                                {
                                    MessageBox.Show("این سفارش با موفقیت ثبت شد");
                                    Class1.string_3 = "1";
                                }
                            }
                            catch (Exception exception4)
                            {
                                MessageBox.Show(exception4.Message + "مبلغ این سفارش به صندوق اضافه نگردید-لطفا با مراجعه به صندوق فروشگاه مبلغ موردنظر را به صورت دستی اضافه نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                            this.savelabel1.Text = "";
                            this.savelabel2.Text = "";
                            this.savelabel3.Text = "";
                            this.txt_total.Text = "0";
                            str3 = "";
                            this.radDropDownList2.Text = "";
                            this.service_listview.CheckedItems.Clear();
                            this.txt_OtherServices.Text = "";
                            this.txt_Pish.Text = "0";
                            PersianCalendar calendar2 = new PersianCalendar();
                            string str12 = "";
                            string str13 = "";
                            int num7 = calendar2.GetMonth(DateTime.Now);
                            int num8 = calendar2.GetDayOfMonth(DateTime.Now);
                            if (num7 < 10)
                            {
                                str12 = "0";
                            }
                            if (num8 < 10)
                            {
                                str13 = "0";
                            }
                            string str14 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str12, calendar2.GetMonth(DateTime.Now), "/", str13, calendar2.GetDayOfMonth(DateTime.Now) });
                            this.txt_Date.Text = str14;
                            this.txt_Time.Text = DateTime.Now.ToString("T");
                            this.txt_hazineh.Text = "0";
                            this.txt_Pish.Text = "0";
                            this.txt_total.Text = "0";
                            this.lbl_Maxorderid.Text = this.string_0;
                            if (this.chkbox_direct.Checked)
                            {
                                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Fastprintcancel", "1");
                            }
                            else
                            {
                                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Fastprintcancel", "0");
                            }
                        }
                    }
                }
                catch (Exception exception5)
                {
                    MessageBox.Show(exception5.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void chkbox_direct_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkbox_direct.Checked)
            {
                this.rdb_fishprinter.Enabled = false;
                this.rdb_normalprinter.Enabled = false;
                this.rdb_fishprinter.Checked = false;
                this.rdb_normalprinter.Checked = false;
            }
            else
            {
                this.rdb_fishprinter.Enabled = true;
                this.rdb_normalprinter.Enabled = true;
                this.rdb_normalprinter.Checked = true;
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

        private void Frm_Fastservice1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Fastservice1_Load(object sender, EventArgs e)
        {
            this.txt_Pish.MaxLength = 0x13;
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Fastservice1));
            this.label15 = new Label();
            this.groupBox5 = new GroupBox();
            this.txt_total = new System.Windows.Forms.TextBox();
            this.label14 = new Label();
            this.groupBox4 = new GroupBox();
            this.txt_hazineh = new System.Windows.Forms.TextBox();
            this.label13 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.groupBox3 = new GroupBox();
            this.rdb_normalprinter = new RadioButton();
            this.chkbox_direct = new CheckBox();
            this.rdb_fishprinter = new RadioButton();
            this.label11 = new Label();
            this.groupBox2 = new GroupBox();
            this.txt_Pish = new System.Windows.Forms.TextBox();
            this.label10 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label2 = new Label();
            this.label3 = new Label();
            this.txt_Time = new Label();
            this.grpbox_Services = new GroupBox();
            this.service_listview = new RadListView();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_OtherServices = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.label1 = new Label();
            this.lbl_Maxorderid = new Label();
            this.savelabel3 = new Label();
            this.savelabel2 = new Label();
            this.savelabel1 = new Label();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.btn_newctm = new RadButton();
            this.txt_ctmname = new Label();
            this.radDropDownList2 = new RadDropDownList();
            this.stiReport_1 = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_2 = new StiReport();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.problemsinfoTableAdapter_0 = new ProblemsinfoTableAdapter();
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.laptopTableAdapter_0 = new LaptopTableAdapter();
            this.timer_0 = new Timer(this.icontainer_0);
            this.cmb_Rprman = new ComboBox();
            this.label7 = new Label();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpbox_Services.SuspendLayout();
            this.service_listview.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_newctm.BeginInit();
            this.radDropDownList2.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label15.BackColor = SystemColors.Menu;
            this.label15.Font = new Font("B Mitra", 9.8f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.ForeColor = SystemColors.ControlDarkDark;
            this.label15.Location = new Point(0x293, 0x1c7);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0xe2, 0x17);
            this.label15.TabIndex = 0x26;
            this.label15.Text = "شماره آخرین سفارش خدمت فوری ثبت شده:";
            this.groupBox5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox5.Controls.Add(this.txt_total);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.ForeColor = Color.Purple;
            this.groupBox5.Location = new Point(6, 0x13a);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x14b, 0x3e);
            this.groupBox5.TabIndex = 0x22;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "جمع کل هزینه خدمات:";
            this.txt_total.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_total.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_total.Location = new Point(0x66, 0x18);
            this.txt_total.Name = "txt_total";
            this.txt_total.ReadOnly = true;
            this.txt_total.RightToLeft = RightToLeft.No;
            this.txt_total.Size = new Size(0xc2, 30);
            this.txt_total.TabIndex = 0x12;
            this.txt_total.TabStop = false;
            this.txt_total.Text = "0";
            this.txt_total.TextAlign = HorizontalAlignment.Center;
            this.txt_total.TextChanged += new EventHandler(this.txt_total_TextChanged);
            this.txt_total.KeyPress += new KeyPressEventHandler(this.txt_total_KeyPress);
            this.label14.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label14.AutoSize = true;
            this.label14.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x40, 0x1a);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x22, 0x18);
            this.label14.TabIndex = 20;
            this.label14.Text = "ریال";
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.txt_hazineh);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.ForeColor = Color.Purple;
            this.groupBox4.Location = new Point(0x260, 0x13a);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(280, 0x3e);
            this.groupBox4.TabIndex = 0x23;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "جمع هزینه خدمات انتخاب شده:";
            this.txt_hazineh.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_hazineh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(50, 0x19);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.ReadOnly = true;
            this.txt_hazineh.Size = new Size(0xc0, 30);
            this.txt_hazineh.TabIndex = 0x12;
            this.txt_hazineh.TabStop = false;
            this.txt_hazineh.Text = "0";
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label13.AutoSize = true;
            this.label13.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(10, 0x1b);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x22, 0x18);
            this.label13.TabIndex = 20;
            this.label13.Text = "ریال";
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(360, 450);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 10;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x1c4, 450);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 9;
            this.btn_Sbt.Text = "ثبت";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox3.Controls.Add(this.cmb_Rprman);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.rdb_normalprinter);
            this.groupBox3.Controls.Add(this.chkbox_direct);
            this.groupBox3.Controls.Add(this.rdb_fishprinter);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Font = new Font("B Mitra", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(6, 0x17e);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x372, 0x37);
            this.groupBox3.TabIndex = 6;
            this.groupBox3.TabStop = false;
            this.rdb_normalprinter.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_normalprinter.AutoSize = true;
            this.rdb_normalprinter.Checked = true;
            this.rdb_normalprinter.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_normalprinter.Location = new Point(680, 0x11);
            this.rdb_normalprinter.Name = "rdb_normalprinter";
            this.rdb_normalprinter.Size = new Size(0x5e, 0x19);
            this.rdb_normalprinter.TabIndex = 6;
            this.rdb_normalprinter.TabStop = true;
            this.rdb_normalprinter.Text = "چاپگر معمولی";
            this.rdb_normalprinter.UseVisualStyleBackColor = true;
            this.chkbox_direct.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.chkbox_direct.AutoSize = true;
            this.chkbox_direct.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chkbox_direct.Location = new Point(0x1cd, 0x12);
            this.chkbox_direct.Name = "chkbox_direct";
            this.chkbox_direct.Size = new Size(100, 0x19);
            this.chkbox_direct.TabIndex = 8;
            this.chkbox_direct.Text = "انصراف از چاپ";
            this.chkbox_direct.UseVisualStyleBackColor = true;
            this.chkbox_direct.CheckedChanged += new EventHandler(this.chkbox_direct_CheckedChanged);
            this.rdb_fishprinter.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_fishprinter.AutoSize = true;
            this.rdb_fishprinter.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_fishprinter.Location = new Point(0x247, 0x11);
            this.rdb_fishprinter.Name = "rdb_fishprinter";
            this.rdb_fishprinter.Size = new Size(0x54, 0x19);
            this.rdb_fishprinter.TabIndex = 7;
            this.rdb_fishprinter.Text = "فیش پرینتر";
            this.rdb_fishprinter.UseVisualStyleBackColor = true;
            this.label11.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x303, 0x13);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x58, 0x15);
            this.label11.TabIndex = 20;
            this.label11.Text = "انتخاب چاپگر:";
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.txt_Pish);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.ForeColor = Color.Purple;
            this.groupBox2.Location = new Point(0x160, 0x13a);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xfb, 0x3e);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "افزودن مبلغ بیشتر به خدمات:";
            this.txt_Pish.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Pish.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Pish.Location = new Point(0x2c, 0x19);
            this.txt_Pish.Name = "txt_Pish";
            this.txt_Pish.RightToLeft = RightToLeft.No;
            this.txt_Pish.Size = new Size(0xc2, 30);
            this.txt_Pish.TabIndex = 5;
            this.txt_Pish.Text = "0";
            this.txt_Pish.TextAlign = HorizontalAlignment.Center;
            this.txt_Pish.TextChanged += new EventHandler(this.txt_Pish_TextChanged);
            this.txt_Pish.KeyPress += new KeyPressEventHandler(this.txt_Pish_KeyPress);
            this.txt_Pish.KeyUp += new KeyEventHandler(this.txt_Pish_KeyUp);
            this.label10.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label10.AutoSize = true;
            this.label10.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(6, 0x1b);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x22, 0x18);
            this.label10.TabIndex = 20;
            this.label10.Text = "ریال";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_Time);
            this.groupBox1.Location = new Point(6, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(390, 0x35);
            this.groupBox1.TabIndex = 0x21;
            this.groupBox1.TabStop = false;
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0xbd, 15);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 0x33;
            this.txt_Date.UsePersianFormat = true;
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x13f, 0x13);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x3e, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "تاریخ ثبت:";
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x74, 0x13);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x43, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "ساعت ثبت:";
            this.txt_Time.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Time.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(4, 0x13);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.Size = new Size(110, 0x15);
            this.txt_Time.TabIndex = 0x12;
            this.txt_Time.Text = "0";
            this.txt_Time.TextAlign = ContentAlignment.MiddleLeft;
            this.grpbox_Services.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Services.Controls.Add(this.service_listview);
            this.grpbox_Services.Controls.Add(this.txt_OtherServices);
            this.grpbox_Services.Controls.Add(this.label6);
            this.grpbox_Services.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Services.ForeColor = Color.Blue;
            this.grpbox_Services.Location = new Point(6, 0x39);
            this.grpbox_Services.Name = "grpbox_Services";
            this.grpbox_Services.Size = new Size(0x372, 0xfb);
            this.grpbox_Services.TabIndex = 3;
            this.grpbox_Services.TabStop = false;
            this.grpbox_Services.Text = "انتخاب خدمات فوری:";
            this.service_listview.AllowColumnReorder = false;
            this.service_listview.AllowColumnResize = false;
            this.service_listview.AllowEdit = false;
            this.service_listview.AllowRemove = false;
            this.service_listview.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.service_listview.DataSource = this.bindingSource_0;
            this.service_listview.DisplayMember = "Accessories";
            this.service_listview.Font = new Font("B Koodak", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.service_listview.ForeColor = Color.Black;
            this.service_listview.FullRowSelect = false;
            this.service_listview.ItemSize = new Size(270, 0x19);
            this.service_listview.ItemSpacing = 1;
            this.service_listview.Location = new Point(11, 0x18);
            this.service_listview.Name = "service_listview";
            this.service_listview.SelectLastAddedItem = false;
            this.service_listview.ShowCheckBoxes = true;
            this.service_listview.ShowColumnHeaders = false;
            this.service_listview.Size = new Size(860, 0xb8);
            this.service_listview.TabIndex = 3;
            this.service_listview.ThemeName = "ControlDefault";
            this.service_listview.ValueMember = "Accessories";
            this.service_listview.ViewType = ListViewType.IconsView;
            this.service_listview.ItemCheckedChanged += new ListViewItemEventHandler(this.service_listview_ItemCheckedChanged);
            this.service_listview.Leave += new EventHandler(this.service_listview_Leave);
            this.bindingSource_0.DataMember = "Problemsinfo";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_OtherServices.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_OtherServices.BackColor = SystemColors.Window;
            this.txt_OtherServices.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_OtherServices.Location = new Point(11, 0xd6);
            this.txt_OtherServices.Name = "txt_OtherServices";
            this.txt_OtherServices.Size = new Size(0x2f5, 0x1c);
            this.txt_OtherServices.TabIndex = 4;
            this.txt_OtherServices.Enter += new EventHandler(this.txt_OtherServices_Enter);
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label6.Font = new Font("B Mitra", 9.7f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.ForeColor = SystemColors.ControlText;
            this.label6.Location = new Point(0x300, 0xd9);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x68, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "سایر خدمات فوری:";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.ForeColor = Color.Crimson;
            this.label1.Location = new Point(0x324, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x4a, 0x18);
            this.label1.TabIndex = 0x1d;
            this.label1.Text = "نام مشتری:";
            this.lbl_Maxorderid.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_Maxorderid.BackColor = SystemColors.Menu;
            this.lbl_Maxorderid.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Maxorderid.ForeColor = Color.DimGray;
            this.lbl_Maxorderid.Location = new Point(0x227, 0x1c7);
            this.lbl_Maxorderid.Name = "lbl_Maxorderid";
            this.lbl_Maxorderid.Size = new Size(0x6c, 0x15);
            this.lbl_Maxorderid.TabIndex = 40;
            this.savelabel3.BackColor = SystemColors.Menu;
            this.savelabel3.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.savelabel3.ForeColor = Color.DimGray;
            this.savelabel3.Location = new Point(40, 0x234);
            this.savelabel3.Name = "savelabel3";
            this.savelabel3.Size = new Size(0x73, 0x15);
            this.savelabel3.TabIndex = 0x29;
            this.savelabel3.Visible = false;
            this.savelabel2.BackColor = SystemColors.Menu;
            this.savelabel2.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.savelabel2.ForeColor = Color.DimGray;
            this.savelabel2.Location = new Point(0x8f, 0x238);
            this.savelabel2.Name = "savelabel2";
            this.savelabel2.Size = new Size(0x73, 0x15);
            this.savelabel2.TabIndex = 0x2a;
            this.savelabel2.Visible = false;
            this.savelabel1.BackColor = SystemColors.Menu;
            this.savelabel1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.savelabel1.ForeColor = Color.DimGray;
            this.savelabel1.Location = new Point(0xea, 0x23b);
            this.savelabel1.Name = "savelabel1";
            this.savelabel1.Size = new Size(0x73, 0x15);
            this.savelabel1.TabIndex = 0x2b;
            this.savelabel1.Visible = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "1a4ed17585374182b18a84c149343b49";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.btn_newctm.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_newctm.Cursor = Cursors.Hand;
            this.btn_newctm.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_newctm.Location = new Point(0x19c, 0x13);
            this.btn_newctm.Name = "btn_newctm";
            this.btn_newctm.Size = new Size(0x65, 0x1c);
            this.btn_newctm.TabIndex = 2;
            this.btn_newctm.Text = "ثبت مشتری جدید";
            this.btn_newctm.Click += new EventHandler(this.btn_newctm_Click);
            this.txt_ctmname.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(0x20d, 0x11);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(0x111, 0x1b);
            this.txt_ctmname.TabIndex = 0x34;
            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Visible = false;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            this.radDropDownList2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.radDropDownList2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.radDropDownList2.AutoSize = false;
            this.radDropDownList2.BackColor = SystemColors.Control;
            this.radDropDownList2.Font = new Font("B Mitra", 11f, FontStyle.Bold);
            this.radDropDownList2.ForeColor = Color.Black;
            this.radDropDownList2.Location = new Point(520, 0x11);
            this.radDropDownList2.Name = "radDropDownList2";
            this.radDropDownList2.RightToLeft = RightToLeft.Yes;
            this.radDropDownList2.RootElement.Alignment = ContentAlignment.TopLeft;
            this.radDropDownList2.RootElement.AutoSize = false;
            this.radDropDownList2.RootElement.CanFocus = true;
            this.radDropDownList2.Size = new Size(0x117, 0x20);
            this.radDropDownList2.TabIndex = 1;
            this.radDropDownList2.VisualListItemFormatting += new VisualListItemFormattingEventHandler(this.radDropDownList2_VisualListItemFormatting);
            this.radDropDownList2.Enter += new EventHandler(this.radDropDownList2_Enter);
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "76565ec0d33c4b59b79b5277fc05c703";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_2.ReportGuid = "e2cf5573b50c41a9b81c06fcaec98da5";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.problemsinfoTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_5.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_5.Name = "DatabaseDataSet";
            this.DatabaseDataSet_6.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_6.Name = "DatabaseDataSet";
            this.bindingSource_1.DataMember = "Laptop";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.laptopTableAdapter_0.ClearBeforeFill = true;
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.cmb_Rprman.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(11, 20);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0x95, 0x1d);
            this.cmb_Rprman.TabIndex = 0x35;
            this.label7.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0xa4, 0x17);
            this.label7.Name = "label7";
            this.label7.Size = new Size(90, 0x15);
            this.label7.TabIndex = 0x36;
            this.label7.Text = "انتخاب تعمیرکار:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x37f, 0x1e5);
            base.Controls.Add(this.radDropDownList2);
            base.Controls.Add(this.txt_ctmname);
            base.Controls.Add(this.btn_newctm);
            base.Controls.Add(this.savelabel1);
            base.Controls.Add(this.savelabel2);
            base.Controls.Add(this.savelabel3);
            base.Controls.Add(this.lbl_Maxorderid);
            base.Controls.Add(this.label15);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox3);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.grpbox_Services);
            base.Controls.Add(this.label1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.Name = "Frm_Fastservice1";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت سفارش خدمات فوری";
            base.Load += new EventHandler(this.Frm_Fastservice1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Fastservice1_KeyDown);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpbox_Services.ResumeLayout(false);
            this.grpbox_Services.PerformLayout();
            this.service_listview.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_newctm.EndInit();
            this.radDropDownList2.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
        }

        private void radDropDownList2_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.radDropDownList2_VisualListItemFormatting);
        }

        private void radDropDownList2_VisualListItemFormatting(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void service_listview_ItemCheckedChanged(object sender, ListViewItemEventArgs e)
        {
            try
            {
                this.double_1 = 0.0;
                for (int i = 0; i < this.service_listview.Items.Count; i++)
                {
                    if (this.service_listview.Items[i].CheckState == ToggleState.On)
                    {
                        this.string_1 = this.service_listview.Items[i].Text;
                        string str = this.class2_0.method_5("SELECT Problems FROM Problemsinfo where Accessories= N'" + this.string_1 + "' ");
                        this.double_1 += System.Convert.ToDouble(str);
                    }
                }
                this.txt_hazineh.Text = this.double_1.ToString();
                this.double_0 = System.Convert.ToDouble(this.txt_Pish.Text.Replace(",", string.Empty).Trim()) + this.double_1;
                this.txt_total.Text = this.double_0.ToString();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در اجرای عملیات");
            }
        }

        private void service_listview_Leave(object sender, EventArgs e)
        {
            this.service_listview.SelectedItems.Clear();
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                SqlCommand command = new SqlCommand("SELECT * FROM Customers ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                DataTable table2 = new DataTable();
                table2.Columns.Add("ID", typeof(string));
                table2.Columns.Add("FName", typeof(string));
                table2.Columns.Add("LName", typeof(string));
                table2.Columns.Add("TPhone", typeof(string));
                table2.Columns.Add("FullName", typeof(string));
                table.Load(command.ExecuteReader());
                foreach (DataRow row in table.Rows)
                {
                    DataRow row2 = table2.NewRow();
                    row2["ID"] = row["ID"].ToString();
                    row2["FName"] = row["FName"].ToString();
                    row2["LName"] = row["LName"].ToString();
                    row2["TPhone"] = row["TPhone"].ToString();
                    row2["FullName"] = row["FName"].ToString() + " " + row["LName"].ToString() + "-" + row["TPhone"].ToString();
                    table2.Rows.Add(row2);
                }
                this.sqlConnection_0.Close();
                this.radDropDownList2.DataSource = null;
                this.radDropDownList2.DataSource = table2;
                this.radDropDownList2.DisplayMember = "FullName";
                this.radDropDownList2.ValueMember = "ID";
                this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                this.problemsinfoTableAdapter_0.Fill(this.databaseDataSet_0.Problemsinfo);
                string str = this.class2_0.method_5("SELECT FName + ' ' + LName + '-' + TPhone FROM Customers where ID= 1 ");
                this.radDropDownList2.Text = str;
                try
                {
                    this.savelabel1.Text = "";
                    this.savelabel2.Text = "";
                    this.savelabel3.Text = "";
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
                    this.txt_Date.Text = str4;
                    this.txt_Time.Text = DateTime.Now.ToString("T");
                    this.string_0 = this.class2_0.method_5("SELECT MAX(id) FROM Laptop");
                    this.lbl_Maxorderid.Text = this.string_0;
                    string str5 = "";
                    try
                    {
                        str5 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fastprintcancel").ToString();
                    }
                    catch
                    {
                    }
                    if (str5 == "1")
                    {
                        this.chkbox_direct.Checked = true;
                    }
                    else
                    {
                        this.chkbox_direct.Checked = false;
                    }
                    this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_Rprman);
                    string str6 = "";
                    string str7 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Webservice", "Rpractive").ToString();
                    if (str7 != null)
                    {
                        try
                        {
                            str6 = str7 + "-" + this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID= N'" + str7 + "'");
                        }
                        catch
                        {
                        }
                    }
                    this.cmb_Rprman.Text = str6;
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message);
            }
            this.radDropDownList2.SelectAllText();
        }

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            Class1.string_1 = "NO";
            new Frm_Selectctm().ShowDialog();
            if (Class1.string_2 != "")
            {
                this.txt_ctmname.Text = Class1.string_2;
            }
        }

        private void txt_hazineh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_hazineh_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_hazineh.Text.Contains("-") && (this.txt_hazineh.Text != string.Empty))
            {
                this.txt_hazineh.Text = string.Format("{0:N0}", double.Parse(this.txt_hazineh.Text.Replace(",", "")));
                this.txt_hazineh.Select(this.txt_hazineh.TextLength, 0);
            }
        }

        private void txt_OtherServices_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Pish_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Pish_KeyUp(object sender, KeyEventArgs e)
        {
            if (this.txt_Pish.Text != "")
            {
                this.double_0 = System.Convert.ToDouble(this.txt_Pish.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_hazineh.Text.Replace(",", string.Empty).Trim());
                this.txt_total.Text = this.double_0.ToString();
            }
        }

        private void txt_Pish_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Pish.Text.Contains("-") && (this.txt_Pish.Text != string.Empty))
            {
                this.txt_Pish.Text = string.Format("{0:N0}", double.Parse(this.txt_Pish.Text.Replace(",", "")));
                this.txt_Pish.Select(this.txt_Pish.TextLength, 0);
            }
        }

        private void txt_total_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_total.Text.Contains("-") && (this.txt_total.Text != string.Empty))
            {
                this.txt_total.Text = string.Format("{0:N0}", double.Parse(this.txt_total.Text.Replace(",", "")));
                this.txt_total.Select(this.txt_total.TextLength, 0);
            }
        }
    }
}

