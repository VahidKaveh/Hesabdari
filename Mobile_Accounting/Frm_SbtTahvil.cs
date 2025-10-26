namespace Mobile_Accounting
{
    using AMS.Profile;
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
    using System.Drawing.Printing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SbtTahvil : Form
    {
        private RadButton add_newcom;
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private RadButton btn_Enseraf;
        private RadButton btn_faka6;
        private RadButton btn_faktor;
        private RadButton btn_Sabt;
        private CheckBox chk_zemanat;
        private CheckBox chkbox_ghabs;
        private Class2 class2_0;
        private ComboBox cmb_modat;
        private ComboBox cmb_Model;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridView dgv_Tahvil;
        private GroupBox groupBox1;
        private DataGridViewTextBoxColumn guarantycom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private khadamatTableAdapter khadamatTableAdapter_0;
        private Label label1;
        private Label label17;
        private Label label2;
        private Label label3;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private StiReportDataSource n_hesabdataDataSet;
        private TakHesab.n_hesabdataDataSet n_hesabdataDataSet_0;
        private StiReportDataSource n_hesabdataDataSet_1;
        private OrdersTableAdapter ordersTableAdapter_0;
        private DataGridViewTextBoxColumn Place_1;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private RadButton radButton1;
        private RadButton rdb_rasmifak;
        private DataGridViewTextBoxColumn repairedDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairmanIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Settype;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private StiReport stiReport_4;
        private StiReport stiReport_5;
        private string string_0;
        private string string_1;
        private string string_2;
        private System.Windows.Forms.TextBox textBox1;
        private StiReportDataSource textBox1_1;
        private StiReportDataSource textBox1_2;
        private StiReportDataSource textBox1_3;
        private StiReportDataSource textBox1_4;
        private StiReportDataSource textBox1_5;
        private StiReportDataSource textBox1_6;
        private Timer timer_0;
        private DataGridViewTextBoxColumn TotalCost;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_modat;
        private System.Windows.Forms.TextBox txt_OrderID;

        public Frm_SbtTahvil()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_1 = "";
            this.string_2 = "";
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SbtTahvil_MouseWheel);
            this.dgv_Tahvil.Columns[0].DisplayIndex = Class8.int_0;
            this.dgv_Tahvil.Columns[1].DisplayIndex = Class8.int_1;
            this.dgv_Tahvil.Columns[2].DisplayIndex = Class8.int_2;
            this.dgv_Tahvil.Columns[3].DisplayIndex = Class8.int_3;
            this.dgv_Tahvil.Columns[4].DisplayIndex = Class8.int_4;
            this.dgv_Tahvil.Columns[5].DisplayIndex = Class8.int_5;
            this.dgv_Tahvil.Columns[6].DisplayIndex = Class8.int_6;
            this.dgv_Tahvil.Columns[7].DisplayIndex = Class8.int_7;
            this.dgv_Tahvil.Columns[8].DisplayIndex = Class8.int_8;
            this.dgv_Tahvil.Columns[9].DisplayIndex = Class8.int_9;
            this.dgv_Tahvil.Columns[10].DisplayIndex = Class8.int_10;
            this.dgv_Tahvil.Columns[11].DisplayIndex = Class8.int_11;
            this.dgv_Tahvil.Columns[12].DisplayIndex = Class8.int_12;
            this.dgv_Tahvil.Columns[13].DisplayIndex = Class8.int_13;
            this.dgv_Tahvil.Columns[14].DisplayIndex = Class8.int_14;
            this.dgv_Tahvil.Columns[0].DisplayIndex = Class8.int_0;
            this.dgv_Tahvil.Columns[1].DisplayIndex = Class8.int_1;
            this.dgv_Tahvil.Columns[2].DisplayIndex = Class8.int_2;
            this.dgv_Tahvil.Columns[3].DisplayIndex = Class8.int_3;
            this.dgv_Tahvil.Columns[4].DisplayIndex = Class8.int_4;
            this.dgv_Tahvil.Columns[5].DisplayIndex = Class8.int_5;
            this.dgv_Tahvil.Columns[6].DisplayIndex = Class8.int_6;
            this.dgv_Tahvil.Columns[7].DisplayIndex = Class8.int_7;
            this.dgv_Tahvil.Columns[8].DisplayIndex = Class8.int_8;
            this.dgv_Tahvil.Columns[9].DisplayIndex = Class8.int_9;
            this.dgv_Tahvil.Columns[10].DisplayIndex = Class8.int_10;
            this.dgv_Tahvil.Columns[11].DisplayIndex = Class8.int_11;
            this.dgv_Tahvil.Columns[12].DisplayIndex = Class8.int_12;
            this.dgv_Tahvil.Columns[13].DisplayIndex = Class8.int_13;
            this.dgv_Tahvil.Columns[14].DisplayIndex = Class8.int_14;
        }

        private void add_newcom_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Tahvil.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                index = this.dgv_Tahvil.SelectedRows[0].Index;
                object obj2 = this.dgv_Tahvil.CurrentRow.Cells[0].Value;
                object obj3 = this.dgv_Tahvil.CurrentRow.Cells[9].Value;
                object obj4 = this.dgv_Tahvil.CurrentRow.Cells[8].Value;
                if (this.class2_0.method_5("SELECT Nashod FROM Orders where id= N'" + obj2 + "'") == "True")
                {
                    MessageBox.Show("این سفارش به صورت غیرقابل تعمیر ثبت شده است.شما مجاز به ثبت قطعه برای این سفارش نیستید");
                }
                else
                {
                    string str2 = this.class2_0.method_5("SELECT Repair_Cost FROM Orders where id= N'" + obj2 + "'");
                    string str3 = this.class2_0.method_5("SELECT Com_Cost FROM Orders where id= N'" + obj2 + "'");
                    string str4 = this.class2_0.method_5("SELECT Servicecost FROM Orders where id= N'" + obj2 + "'");
                    string str5 = this.class2_0.method_5("SELECT ComTSPrice FROM Orders where id= N'" + obj2 + "'");
                    string str6 = this.class2_0.method_5("SELECT TotalCost FROM Orders where id= N'" + obj2 + "'");
                    string str7 = this.class2_0.method_5("SELECT Component FROM Orders where id= N'" + obj2 + "'");
                    string str8 = this.class2_0.method_5("SELECT Takhfif FROM Orders where id= N'" + obj2 + "'");
                    string str9 = this.class2_0.method_5("SELECT Mandeh FROM Orders where id= N'" + obj2 + "'");
                    string str10 = this.class2_0.method_5("SELECT RCcost FROM Orders where id= N'" + obj2 + "'");
                    string str11 = this.class2_0.method_5("SELECT Services FROM Orders where id= N'" + obj2 + "'");
                    string str12 = this.class2_0.method_5("SELECT Servicecost FROM Orders where id= N'" + obj2 + "'");
                    string str13 = "0";
                    string str14 = "0";
                    try
                    {
                        str13 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where id= N'" + obj2 + "'");
                    }
                    catch
                    {
                        str13 = "0";
                    }
                    try
                    {
                        str14 = this.class2_0.method_5("SELECT Sood1 FROM Soodcom where id= N'" + str13 + "'");
                    }
                    catch
                    {
                        str14 = "0";
                    }
                    double num2 = System.Convert.ToDouble(str2) - System.Convert.ToDouble(str4);
                    Frm_SbtTamir1 tamir2 = new Frm_SbtTamir1 {
                        DataOrderID = obj2.ToString(),
                        Data_ojratf = num2.ToString(),
                        Data_comcostf = str3.ToString(),
                        Data_totalcostf = str6.ToString(),
                        Data_comstprice = str5.ToString(),
                        Data_servicescostf = str4.ToString(),
                        Datatakhfif1 = str8.ToString(),
                        Data_lblmakhfiCom = str7.ToString(),
                        Datamandeh1 = str9.ToString(),
                        Data_jRCcost = str10.ToString(),
                        Data_maxsoodcom = str13.ToString(),
                        Data_maxsoodcomamount = str14.ToString(),
                        DataRprman_ID = obj3.ToString(),
                        Datarprdate = obj4.ToString(),
                        Dataoldservices = str11.ToString(),
                        Dataoldservicecost = str12.ToString()
                    };
                    tamir2.ShowDialog();
                    this.timer_0.Enabled = true;
                    this.timer_0.Start();
                    try
                    {
                        this.dgv_Tahvil.Rows[index].Cells[0].Selected = true;
                    }
                    catch
                    {
                    }
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_faka6_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Tahvil.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                index = this.dgv_Tahvil.SelectedRows[0].Index;
                try
                {
                    string str = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[9].Value);
                    if ((str == "0") | (str == ""))
                    {
                        MessageBox.Show("فاکتور سفارشاتی را می توانید مشاهده و چاپ نمایید که ثبت تعمیر شده باشند", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        string str2 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[1].Value);
                        string str3 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[0].Value);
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
                            CommandText = "select * from Customers where ID Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection.Open();
                        adapter2.Fill(table2);
                        connection.Close();
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from Orders where ID Like '" + str3 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table3 = new DataTable();
                        connection.Open();
                        adapter3.Fill(table3);
                        connection.Close();
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from ResidText where ID = 1 ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table4 = new DataTable();
                        connection.Open();
                        adapter4.Fill(table4);
                        connection.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.Orders.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.databaseDataSet_0.ResidText.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.databaseDataSet_0.Orders);
                        adapter4.Fill(this.databaseDataSet_0.ResidText);
                        string str4 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        if (str4 == "")
                        {
                            MessageBox.Show("پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، پرینتر پیش فرض برنامه را مشخص نمایید ");
                            return;
                        }
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str4
                        };
                        this.stiReport_2.Dispose();
                        this.stiReport_2.Load(Application.StartupPath + @"\Rpfaktora6.mrt");
                        (this.stiReport_2.GetComponentByName("Text32") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                        this.stiReport_2.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_2.Print(false, printerSettings);
                        this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                        this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                        this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.dgv_Tahvil.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void btn_faktor_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Tahvil.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                index = this.dgv_Tahvil.SelectedRows[0].Index;
                try
                {
                    this.string_2 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    string str = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[9].Value);
                    if ((str == "0") | (str == ""))
                    {
                        MessageBox.Show("فاکتور سفارشاتی را می توانید مشاهده و چاپ نمایید که ثبت تعمیر شده باشند", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        string str2 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[1].Value);
                        string str3 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[0].Value);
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
                            CommandText = "select * from Customers where ID Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection.Open();
                        adapter2.Fill(table2);
                        connection.Close();
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from Orders where ID Like '" + str3 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table3 = new DataTable();
                        connection.Open();
                        adapter3.Fill(table3);
                        connection.Close();
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from ResidText where ID = 1 ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table4 = new DataTable();
                        connection.Open();
                        adapter4.Fill(table4);
                        connection.Close();
                        SqlCommand command5 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter5 = new SqlDataAdapter(command5);
                        DataTable table5 = new DataTable();
                        connection.Open();
                        adapter5.Fill(table5);
                        connection.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.Orders.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.databaseDataSet_0.ResidText.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.databaseDataSet_0.Orders);
                        adapter4.Fill(this.databaseDataSet_0.ResidText);
                        adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                        string str4 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        if (str4 == "")
                        {
                            MessageBox.Show("پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، پرینتر پیش فرض برنامه را مشخص نمایید ");
                            return;
                        }
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str4
                        };
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\Repairfak.mrt");
                        (this.stiReport_0.GetComponentByName("Text32") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                        this.stiReport_0.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_0.Print(false, printerSettings);
                        this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                        this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                        this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.dgv_Tahvil.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Tahvil.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                index = this.dgv_Tahvil.SelectedRows[0].Index;
                this.string_1 = this.dgv_Tahvil.CurrentRow.Cells[15].Value.ToString();
                try
                {
                    bool flag = false;
                    try
                    {
                        flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Delivered FROM Orders where ID = " + this.string_0 + "   "));
                    }
                    catch
                    {
                        flag = true;
                    }
                    if (flag)
                    {
                        MessageBox.Show("این سفارش توسط کاربر دیگری ثبت تحویل شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                        this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                        this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                        this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                        return;
                    }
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
                    string str4 = DateTime.Now.ToString("T");
                    if (this.chkbox_ghabs.Checked)
                    {
                        object obj2 = this.dgv_Tahvil.CurrentRow.Cells[2].Value;
                        object obj3 = this.dgv_Tahvil.CurrentRow.Cells[3].Value;
                        Frm_Taahod taahod2 = new Frm_Taahod {
                            Datactmname = obj2.ToString(),
                            Datamodel = obj3.ToString(),
                            Dataclose = "1"
                        };
                        taahod2.ShowDialog();
                    }
                    if (this.chk_zemanat.Checked)
                    {
                        string str5 = "";
                        string text = this.txt_Date.GetText("yyyy/MM/dd");
                        string str7 = str4;
                        string str8 = this.txt_modat.Text;
                        str5 = "دستگاه با مشخصات زیر از ساعت " + str7 + " روز " + text + " با رعایت قوانین ذکر شده در انتهای این برگ به مدت " + str8 + " " + this.cmb_modat.Text + " دارای ضمانت می باشد.";
                        string str9 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[1].Value);
                        string str10 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[0].Value);
                        this.Refresh();
                        this.Refresh();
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
                        this.Refresh();
                        SqlCommand command2 = new SqlCommand {
                            CommandText = "select * from Customers where ID Like '" + str9 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection.Open();
                        adapter2.Fill(table2);
                        connection.Close();
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from Orders where ID Like '" + str10 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table3 = new DataTable();
                        connection.Open();
                        adapter3.Fill(table3);
                        connection.Close();
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from ResidText where ID = 1 ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table4 = new DataTable();
                        connection.Open();
                        adapter4.Fill(table4);
                        connection.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.Orders.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.databaseDataSet_0.ResidText.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.databaseDataSet_0.Orders);
                        adapter4.Fill(this.databaseDataSet_0.ResidText);
                        string str11 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        if (str11 == "")
                        {
                            MessageBox.Show("پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، پرینتر پیش فرض برنامه را مشخص نمایید ");
                            return;
                        }
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str11
                        };
                        this.stiReport_5.Dispose();
                        this.stiReport_5.Load(Application.StartupPath + @"\zemanat.mrt");
                        (this.stiReport_5.GetComponentByName("Text13") as StiText).Text = str5;
                        this.stiReport_5.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_5.Print(false, printerSettings);
                    }
                    object obj4 = this.dgv_Tahvil.CurrentRow.Cells[9].Value;
                    string str12 = this.class2_0.method_5("SELECT FName + ' ' + LName As Fullname FROM Repairman where ID = " + obj4 + "   ");
                    bool flag2 = false;
                    string str13 = "";
                    double num4 = 0.0;
                    double num5 = 0.0;
                    object obj5 = this.dgv_Tahvil.CurrentRow.Cells[1].Value;
                    object obj6 = this.dgv_Tahvil.CurrentRow.Cells[2].Value;
                    object obj7 = this.dgv_Tahvil.CurrentRow.Cells[6].Value;
                    object obj8 = this.dgv_Tahvil.CurrentRow.Cells[3].Value;
                    object obj9 = this.dgv_Tahvil.CurrentRow.Cells[4].Value;
                    double num6 = 0.0;
                    string str14 = "";
                    double num7 = 0.0;
                    double num8 = 0.0;
                    string str15 = "1";
                    int num9 = 0;
                    do
                    {
                        try
                        {
                            num9++;
                            flag2 = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Nashod FROM Orders where ID = " + this.string_0 + "   "));
                            str13 = this.class2_0.method_5("SELECT Cash1 FROM Repairman  where ID = " + obj4 + "   ");
                            num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Takhfif FROM Orders  where ID= " + this.string_0 + " "));
                            try
                            {
                                num5 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID= " + this.string_0 + " "));
                            }
                            catch
                            {
                                num5 = 0.0;
                            }
                            num6 = System.Convert.ToDouble(obj7) - num4;
                            str14 = "بابت تعمیر دستگاه " + System.Convert.ToString(obj8) + " با ایراد " + System.Convert.ToString(obj9) + " و با هزینه تعمیر " + System.Convert.ToString(obj7);
                            string str16 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar where Bestankar = ", 1, " and Ctm_ID = ", obj5, " and Vosool = ", 0, " and Order_ID = ", this.string_0, "    " }));
                            string str17 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", obj5, " and Vosool = ", 0, "   " }));
                            if (str16 == "")
                            {
                                str16 = "0";
                            }
                            if (str17 == "")
                            {
                                str17 = "0";
                            }
                            num7 = System.Convert.ToDouble(str16);
                            num8 = System.Convert.ToDouble(str17);
                            str15 = "2";
                        }
                        catch
                        {
                            if (num9 > 10)
                            {
                                MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                str15 = "2";
                                return;
                            }
                        }
                    }
                    while (str15 == "1");
                    if (flag2 & (num5 == 0.0))
                    {
                        string str18 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + this.string_0 + "   ");
                        Class13.Class14 class2 = new Class13.Class14();
                        string str19 = "1";
                        string str20 = "1";
                        int num10 = 0;
                        do
                        {
                            try
                            {
                                num10++;
                                class2.method_0(string.Concat(new object[] { "update Orders set Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "' WHERE ID=", this.string_0 }));
                                str20 = "2";
                            }
                            catch
                            {
                                if (num10 > 10)
                                {
                                    str20 = "2";
                                    MessageBox.Show("خطا در پردازش اطلاعات-لطفا مجددا سعی نمایید");
                                    return;
                                }
                            }
                        }
                        while (str20 == "1");
                        if (str18 != "")
                        {
                            string str21 = "1";
                            int num11 = 0;
                            do
                            {
                                try
                                {
                                    num11 = num9 + 1;
                                    class2.method_0("update Soodcom set Type='" + str19 + "' WHERE ID=" + str18);
                                    str21 = "2";
                                }
                                catch
                                {
                                    if (num11 > 10)
                                    {
                                        str21 = "2";
                                    }
                                }
                            }
                            while (str21 == "1");
                        }
                        MessageBox.Show("ثبت تحویل این دستگاه با موفقیت انجام شد");
                        this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                        this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                        this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                        Class1.string_3 = "1";
                    }
                    else
                    {
                        Frm_SbtDCash cash2 = new Frm_SbtDCash {
                            String_0 = obj5.ToString(),
                            String_1 = obj6.ToString(),
                            DataCost = num6.ToString(),
                            DataFor = str14,
                            DataBestankar = num7,
                            DataorderID = this.string_0,
                            Datacashcode = str13,
                            Datarprname = str12,
                            datanashod = flag2,
                            DataorderIDbes = this.string_0,
                            Databedealarm = num8,
                            Datasbttahvil = "OK",
                            datacheckorder = "balehfaktor",
                            dataguarantee = this.string_1
                        };
                        cash2.ShowDialog();
                        if (Class1.string_3 == "0")
                        {
                            string str22 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + this.string_0 + "   ");
                            Class13.Class14 class3 = new Class13.Class14();
                            string str23 = "1";
                            if (str22 != "")
                            {
                                string str24 = "1";
                                int num12 = 0;
                                do
                                {
                                    try
                                    {
                                        num12++;
                                        class3.method_0("update Soodcom set Type='" + str23 + "' WHERE ID=" + str22);
                                        str24 = "2";
                                    }
                                    catch
                                    {
                                        if (num12 > 10)
                                        {
                                            str24 = "2";
                                        }
                                    }
                                }
                                while (str24 == "1");
                            }
                            string str25 = "ثبت تحویل سفارش شماره  " + this.string_0;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str25 + "' )");
                            MessageBox.Show("ثبت تحویل این دستگاه با موفقیت انجام شد");
                            Class1.string_3 = "1";
                        }
                        this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                        this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                        this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "ثبت تحویل انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.dgv_Tahvil.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        public string c15d(string s)
        {
            string str = "";
            if (s.Length == 0)
            {
                return "نامشخص";
            }
            if (s.Length == 1)
            {
                s = "00000000000000" + s;
            }
            if (s.Length == 2)
            {
                s = "0000000000000" + s;
            }
            if (s.Length == 3)
            {
                s = "000000000000" + s;
            }
            if (s.Length == 4)
            {
                s = "00000000000" + s;
            }
            if (s.Length == 5)
            {
                s = "0000000000" + s;
            }
            if (s.Length == 6)
            {
                s = "000000000" + s;
            }
            if (s.Length == 7)
            {
                s = "00000000" + s;
            }
            if (s.Length == 8)
            {
                s = "0000000" + s;
            }
            if (s.Length == 9)
            {
                s = "000000" + s;
            }
            if (s.Length == 10)
            {
                s = "00000" + s;
            }
            if (s.Length == 11)
            {
                s = "0000" + s;
            }
            if (s.Length == 12)
            {
                s = "000" + s;
            }
            if (s.Length == 13)
            {
                s = "00" + s;
            }
            if (s.Length == 14)
            {
                s = "0" + s;
            }
            if (s == "000000000000000")
            {
                return "صفر";
            }
            if (s.Substring(0, 3) != "000")
            {
                str = str + this.c3d(s.Substring(0, 3)) + " هزار";
                if ((s.Substring(3, 12) != "000000000000") && (s.Substring(3, 3) != "000"))
                {
                    str = str + " و";
                }
            }
            if (s.Substring(3, 3) != "000")
            {
                str = str + this.c3d(s.Substring(3, 3)) + " ميليارد";
                if (s.Substring(6, 9) != "000000000")
                {
                    str = str + " و ";
                }
            }
            else if (s.Substring(0, 3) != "000")
            {
                str = str + " ميليارد و";
            }
            if (s.Substring(6, 3) != "000")
            {
                str = str + this.c3d(s.Substring(6, 3)) + " ميليون";
                if (s.Substring(9, 6) != "000000")
                {
                    str = str + " و ";
                }
            }
            if (s.Substring(9, 3) != "000")
            {
                str = str + this.c3d(s.Substring(9, 3)) + " هزار";
                if (s.Substring(12, 3) != "000")
                {
                    str = str + " و ";
                }
            }
            if (s.Substring(12, 3) != "000")
            {
                str = str + this.c3d(s.Substring(12, 3));
            }
            return str;
        }

        public string c3d(string s)
        {
            if (s.Length == 0)
            {
                return "";
            }
            if (s.Length == 1)
            {
                s = "00" + s;
            }
            if (s.Length == 2)
            {
                s = "0" + s;
            }
            if (s == "000")
            {
                return "";
            }
            string str2 = "";
            if ((s.Substring(1, 2) != "00") && (s.Substring(0, 1) != "0"))
            {
                str2 = " و ";
            }
            return (this.f1(s.Substring(0, 1)) + str2 + this.f2(s.Substring(1, 2)));
        }

        private void chk_zemanat_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chk_zemanat.Checked)
            {
                this.txt_modat.Enabled = true;
                this.cmb_modat.Enabled = true;
            }
            else
            {
                this.txt_modat.Enabled = false;
                this.cmb_modat.Enabled = false;
            }
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tahvil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgv_Tahvil.Rows.Count > 0)
                {
                    this.string_0 = this.dgv_Tahvil.Rows[this.dgv_Tahvil.CurrentRow.Index].Cells[0].Value.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tahvil_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgv_Tahvil.Rows.Count > 0)
                {
                    this.string_0 = this.dgv_Tahvil.Rows[this.dgv_Tahvil.CurrentRow.Index].Cells[0].Value.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tahvil_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_Tahvil.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_Tahvil_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Tahvil.Rows.Count > 0)
                {
                    this.string_0 = this.dgv_Tahvil.Rows[this.dgv_Tahvil.CurrentRow.Index].Cells[0].Value.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tahvil_Enter(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Tahvil.Rows.Count > 0)
                {
                    this.string_0 = this.dgv_Tahvil.Rows[this.dgv_Tahvil.CurrentRow.Index].Cells[0].Value.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tahvil_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Tahvil.Focus();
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

        public string f1(string s)
        {
            switch (s)
            {
                case "0":
                    return "";

                case "1":
                    return "يكصد";

                case "2":
                    return "دويست";

                case "3":
                    return "سيصد";

                case "4":
                    return "چهارصد";

                case "5":
                    return "پانصد";

                case "6":
                    return "ششصد";

                case "7":
                    return "هفتصد";

                case "8":
                    return "هشتصد";

                case "9":
                    return "نهصد";
            }
            return "";
        }

        public string f2(string s)
        {
            if (s.Length == 0)
            {
                return "";
            }
            if (s.Length == 1)
            {
                s = "0" + s;
            }
            switch (s)
            {
                case "00":
                    return "";

                case "01":
                    return "يك";

                case "02":
                    return "دو";

                case "03":
                    return "سه";

                case "04":
                    return "چهار";

                case "05":
                    return "پنج";

                case "06":
                    return "شش";

                case "07":
                    return "هفت";

                case "08":
                    return "هشت";

                case "09":
                    return "نه";

                case "10":
                    return "ده";

                case "11":
                    return "يازده";

                case "12":
                    return "دوازده";

                case "13":
                    return "سيزده";

                case "14":
                    return "چهارده";

                case "15":
                    return "پانزده";

                case "16":
                    return "شانزده";

                case "17":
                    return "هفده";

                case "18":
                    return "هجده";

                case "19":
                    return "نوزده";

                case "20":
                    return "بيست";

                case "21":
                    return "بيست و يك";

                case "22":
                    return "بيست و دو";

                case "23":
                    return "بيست و سه";

                case "24":
                    return "بيست و چهار";

                case "25":
                    return "بيست و پنج";

                case "26":
                    return "بيست و شش";

                case "27":
                    return "بيست و هفت";

                case "28":
                    return "بيست و هشت";

                case "29":
                    return "بيست و نه";

                case "30":
                    return "سي";

                case "31":
                    return "سي و يك";

                case "32":
                    return "سي و دو";

                case "33":
                    return "سي و سه";

                case "34":
                    return "سي و چهار";

                case "35":
                    return "سي و پنج";

                case "36":
                    return "سي و شش";

                case "37":
                    return "سي و هفت";

                case "38":
                    return "سي و هشت";

                case "39":
                    return "سي و نه";

                case "40":
                    return "چهل";

                case "41":
                    return "چهل و يك";

                case "42":
                    return "چهل و دو";

                case "43":
                    return "چهل و سه";

                case "44":
                    return "چهل و چهار";

                case "45":
                    return "چهل و پنج";

                case "46":
                    return "چهل و شش";

                case "47":
                    return "چهل و هفت";

                case "48":
                    return "چهل و هشت";

                case "49":
                    return "چهل و نه";

                case "50":
                    return "پنجاه";

                case "51":
                    return "پنجاه و يك";

                case "52":
                    return "پنجاه و دو";

                case "53":
                    return "پنجاه و سه";

                case "54":
                    return "پنجاه و چهار";

                case "55":
                    return "پنجاه و پنج";

                case "56":
                    return "پنجاه و شش";

                case "57":
                    return "پنجاه و هفت";

                case "58":
                    return "پنجاه و هشت";

                case "59":
                    return "پنجاه و نه";

                case "60":
                    return "شصت";

                case "61":
                    return "شصت و يك";

                case "62":
                    return "شصت و دو";

                case "63":
                    return "شصت و سه";

                case "64":
                    return "شصت و چهار";

                case "65":
                    return "شصت و پنج";

                case "66":
                    return "شصت و شش";

                case "67":
                    return "شصت و هفت";

                case "68":
                    return "شصت و هشت";

                case "69":
                    return "شصت و نه";

                case "70":
                    return "هفتاد";

                case "71":
                    return "هفتاد و يك";

                case "72":
                    return "هفتاد و دو";

                case "73":
                    return "هفتاد و سه";

                case "74":
                    return "هفتاد و چهار";

                case "75":
                    return "هفتاد و پنج";

                case "76":
                    return "هفتاد و شش";

                case "77":
                    return "هفتاد و هفت";

                case "78":
                    return "هفتاد و هشت";

                case "79":
                    return "هفتاد و نه";

                case "80":
                    return "هشتاد";

                case "81":
                    return "هشتاد و يك";

                case "82":
                    return "هشتاد و دو";

                case "83":
                    return "هشتاد و سه";

                case "84":
                    return "هشتاد و چهار";

                case "85":
                    return "هشتاد و پنج";

                case "86":
                    return "هشتاد و شش";

                case "87":
                    return "هشتاد و هفت";

                case "88":
                    return "هشتاد و هشت";

                case "89":
                    return "هشتاد و نه";

                case "90":
                    return "نود";

                case "91":
                    return "نود و يك";

                case "92":
                    return "نود و دو";

                case "93":
                    return "نود و سه";

                case "94":
                    return "نود و چهار";

                case "95":
                    return "نود و پنج";

                case "96":
                    return "نود و شش";

                case "97":
                    return "نود و هفت";

                case "98":
                    return "نود و هشت";

                case "99":
                    return "نود و نه";
            }
            return "";
        }

        private void Frm_SbtTahvil_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtTahvil_Load(object sender, EventArgs e)
        {
            this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void Frm_SbtTahvil_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Tahvil.Focus();
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtTahvil));
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            this.groupBox1 = new GroupBox();
            this.dgv_Tahvil = new DataGridView();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_Date = new DateTimeSelector();
            this.cmb_Model = new ComboBox();
            this.label17 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.txt_OrderID = new System.Windows.Forms.TextBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.btn_faktor = new RadButton();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.radButton1 = new RadButton();
            this.stiReport_1 = new StiReport();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox1_1 = new StiReportDataSource("textBox1", this.textBox1);
            this.textBox1_2 = new StiReportDataSource("textBox1", this.textBox1);
            this.textBox1_3 = new StiReportDataSource("textBox1", this.textBox1);
            this.textBox1_4 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_2 = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.btn_faka6 = new RadButton();
            this.stiReport_3 = new StiReport();
            this.textBox1_5 = new StiReportDataSource("textBox1", this.textBox1);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.timer_0 = new Timer(this.icontainer_0);
            this.chkbox_ghabs = new CheckBox();
            this.rdb_rasmifak = new RadButton();
            this.stiReport_4 = new StiReport();
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.n_hesabdataDataSet_0 = new TakHesab.n_hesabdataDataSet();
            this.n_hesabdataDataSet = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.textBox1_6 = new StiReportDataSource("textBox1", this.textBox1);
            this.add_newcom = new RadButton();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.khadamatTableAdapter_0 = new khadamatTableAdapter();
            this.chk_zemanat = new CheckBox();
            this.txt_modat = new System.Windows.Forms.TextBox();
            this.stiReport_5 = new StiReport();
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.n_hesabdataDataSet_1 = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.cmb_modat = new ComboBox();
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.TotalCost = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairedDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairmanIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Place_1 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.Settype = new DataGridViewTextBoxColumn();
            this.guarantycom = new DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dgv_Tahvil).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            this.btn_faktor.BeginInit();
            this.radButton1.BeginInit();
            this.btn_faka6.BeginInit();
            this.rdb_rasmifak.BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            this.add_newcom.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.dgv_Tahvil);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.cmb_Model);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_OrderID);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(8, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x437, 0x1e8);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "سفارشات تحویل نشده";
            this.dgv_Tahvil.AllowUserToAddRows = false;
            this.dgv_Tahvil.AllowUserToDeleteRows = false;
            this.dgv_Tahvil.AllowUserToResizeColumns = false;
            this.dgv_Tahvil.AllowUserToResizeRows = false;
            this.dgv_Tahvil.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Tahvil.AutoGenerateColumns = false;
            this.dgv_Tahvil.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.LightYellow;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.MenuHighlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Tahvil.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Tahvil.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Tahvil.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.Ctm_ID, this.ctmFullNameDataGridViewTextBoxColumn, this.mobTypeDataGridViewTextBoxColumn, this.problemsDataGridViewTextBoxColumn, this.servicesDataGridViewTextBoxColumn, this.TotalCost, this.brdSerialDataGridViewTextBoxColumn, this.repairedDateDataGridViewTextBoxColumn, this.repairmanIDDataGridViewTextBoxColumn, this.descriptionDataGridViewTextBoxColumn, this.Place_1, this.dataGridViewTextBoxColumn1, this.Barcode, this.Settype, this.guarantycom });
            this.dgv_Tahvil.Cursor = Cursors.Default;
            this.dgv_Tahvil.DataSource = this.bindingSource_0;
            this.dgv_Tahvil.EnableHeadersVisualStyles = false;
            this.dgv_Tahvil.Location = new Point(6, 0x53);
            this.dgv_Tahvil.MultiSelect = false;
            this.dgv_Tahvil.Name = "dgv_Tahvil";
            this.dgv_Tahvil.ReadOnly = true;
            style2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.ForeColor = SystemColors.WindowText;
            style2.SelectionBackColor = Color.FromArgb(0xcc, 0x99, 0xff);
            style2.SelectionForeColor = SystemColors.HighlightText;
            style2.WrapMode = DataGridViewTriState.True;
            this.dgv_Tahvil.RowHeadersDefaultCellStyle = style2;
            style3.BackColor = Color.Lavender;
            style3.Font = new Font("Tahoma", 9.25f);
            style3.ForeColor = Color.FromArgb(0x37, 0x37, 0x37);
            style3.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style3.SelectionForeColor = Color.Black;
            this.dgv_Tahvil.RowsDefaultCellStyle = style3;
            this.dgv_Tahvil.RowTemplate.Height = 0x20;
            this.dgv_Tahvil.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Tahvil.Size = new Size(0x42b, 0x18f);
            this.dgv_Tahvil.TabIndex = 0x35;
            this.dgv_Tahvil.CellClick += new DataGridViewCellEventHandler(this.dgv_Tahvil_CellClick);
            this.dgv_Tahvil.CellEnter += new DataGridViewCellEventHandler(this.dgv_Tahvil_CellEnter);
            this.dgv_Tahvil.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Tahvil_CellFormatting);
            this.dgv_Tahvil.Click += new EventHandler(this.dgv_Tahvil_Click);
            this.dgv_Tahvil.Enter += new EventHandler(this.dgv_Tahvil_Enter);
            this.dgv_Tahvil.MouseUp += new MouseEventHandler(this.dgv_Tahvil_MouseUp);
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(10, 13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 0x34;
            this.txt_Date.UsePersianFormat = true;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(10, 0x30);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xb6, 0x1d);
            this.cmb_Model.TabIndex = 0x1a;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label17.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0xc4, 0x33);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x6a, 0x19);
            this.label17.TabIndex = 0x1b;
            this.label17.Text = "فیلتر بر اساس گروه:";
            this.label3.Font = new Font("Tahoma", 8.25f);
            this.label3.Location = new Point(390, 0x1b);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x112, 0x30);
            this.label3.TabIndex = 7;
            this.label3.Text = "شما می توانید سفارش مورد نظر خود را با وارد نمودن بارکد سفارش،کدسفارش،نام مشتری،مدل دستگاه و یا سریال دستگاه جستجو نمایید.";
            this.label2.Location = new Point(0x8a, 0x11);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x4c, 0x19);
            this.label2.TabIndex = 5;
            this.label2.Text = "تاریخ تحویل:";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Location = new Point(0x3d3, 0x24);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x31, 0x15);
            this.label1.TabIndex = 2;
            this.label1.Text = "جستجو:";
            this.txt_OrderID.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_OrderID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_OrderID.Location = new Point(0x2a4, 0x21);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.Size = new Size(300, 0x1d);
            this.txt_OrderID.TabIndex = 1;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.TextChanged += new EventHandler(this.txt_OrderID_TextChanged);
            this.txt_OrderID.Enter += new EventHandler(this.txt_OrderID_Enter);
            this.txt_OrderID.KeyPress += new KeyPressEventHandler(this.txt_OrderID_KeyPress);
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Yekan", 10f);
            this.btn_Enseraf.Location = new Point(8, 0x1f3);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x31, 0x1f);
            this.btn_Enseraf.TabIndex = 8;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Yekan", 10f);
            this.btn_Sabt.Location = new Point(0x285, 0x1f3);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x48, 0x1f);
            this.btn_Sabt.TabIndex = 7;
            this.btn_Sabt.Text = "ثبت تحویل";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_faktor.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_faktor.Cursor = Cursors.Hand;
            this.btn_faktor.Font = new Font("B Yekan", 10f);
            this.btn_faktor.Location = new Point(0x177, 0x1f3);
            this.btn_faktor.Name = "btn_faktor";
            this.btn_faktor.Size = new Size(0x5d, 0x1f);
            this.btn_faktor.TabIndex = 8;
            this.btn_faktor.Text = "چاپ فاکتور(A5)";
            this.btn_faktor.Click += new EventHandler(this.btn_faktor_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "fdb3535593094ad49604128fbc8e899d";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Yekan", 10f);
            this.radButton1.Location = new Point(0x239, 0x1f3);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x49, 0x1f);
            this.radButton1.TabIndex = 9;
            this.radButton1.Text = "صدور فیش";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.textBox1_1);
            this.stiReport_1.ReportGuid = "073429a3b0a44ee7b1d5ca86e84e3473";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.textBox1.Location = new Point(0x44c, 0x1ce);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(0x8a, 0x15);
            this.textBox1.TabIndex = 10;
            this.textBox1.Visible = false;
            this.textBox1_1.Item = this.textBox1;
            this.textBox1_1.Name = "textBox1";
            this.textBox1_2.Item = this.textBox1;
            this.textBox1_2.Name = "textBox1";
            this.textBox1_3.Item = this.textBox1;
            this.textBox1_3.Name = "textBox1";
            this.textBox1_4.Item = this.textBox1;
            this.textBox1_4.Name = "textBox1";
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_2.ReportGuid = "dad6c4dfe85e4b179f6cee0c6201dba5";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.btn_faka6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_faka6.Cursor = Cursors.Hand;
            this.btn_faka6.Font = new Font("B Yekan", 10f);
            this.btn_faka6.Location = new Point(0x1d7, 0x1f3);
            this.btn_faka6.Name = "btn_faka6";
            this.btn_faka6.Size = new Size(0x5f, 0x1f);
            this.btn_faka6.TabIndex = 9;
            this.btn_faka6.Text = "چاپ فاکتور(A6)";
            this.btn_faka6.Click += new EventHandler(this.btn_faka6_Click);
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportDataSources.Add(this.textBox1_5);
            this.stiReport_3.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_3.ReportGuid = "eeb57343a8cd4105a25f5b4227e083b9";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.textBox1_5.Item = this.textBox1;
            this.textBox1_5.Name = "textBox1";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.chkbox_ghabs.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.chkbox_ghabs.AutoSize = true;
            this.chkbox_ghabs.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_ghabs.Location = new Point(0x3e2, 0x1f9);
            this.chkbox_ghabs.Name = "chkbox_ghabs";
            this.chkbox_ghabs.Size = new Size(0x63, 0x12);
            this.chkbox_ghabs.TabIndex = 0x20;
            this.chkbox_ghabs.Text = "چاپ تعهد نامه";
            this.chkbox_ghabs.UseVisualStyleBackColor = true;
            this.rdb_rasmifak.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_rasmifak.Cursor = Cursors.Hand;
            this.rdb_rasmifak.Font = new Font("B Yekan", 10f);
            this.rdb_rasmifak.Location = new Point(0xf2, 0x1f3);
            this.rdb_rasmifak.Name = "rdb_rasmifak";
            this.rdb_rasmifak.Size = new Size(130, 0x1f);
            this.rdb_rasmifak.TabIndex = 9;
            this.rdb_rasmifak.Text = "چاپ فاکتور رسمی(A4)";
            this.rdb_rasmifak.Click += new EventHandler(this.rdb_rasmifak_Click);
            this.stiReport_4.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_4.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_4.ReportAlias = "Report";
            this.stiReport_4.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_4.ReportDataSources.Add(this.n_hesabdataDataSet);
            this.stiReport_4.ReportGuid = "eeab8efd76db443484996d6ba9fadb63";
            this.stiReport_4.ReportName = "Report";
            this.stiReport_4.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_4.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_4.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_4.UseProgressInThread = false;
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.n_hesabdataDataSet.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet.Name = "n_hesabdataDataSet";
            this.textBox1_6.Item = this.textBox1;
            this.textBox1_6.Name = "textBox1";
            this.add_newcom.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.add_newcom.Cursor = Cursors.Hand;
            this.add_newcom.Font = new Font("B Yekan", 10f);
            this.add_newcom.Location = new Point(0x3d, 0x1f3);
            this.add_newcom.Name = "add_newcom";
            this.add_newcom.Size = new Size(0xb1, 0x1f);
            this.add_newcom.TabIndex = 8;
            this.add_newcom.Text = "افزودن قطعه /کالا به این سفارش";
            this.add_newcom.Click += new EventHandler(this.add_newcom_Click);
            this.bindingSource_1.DataMember = "khadamat";
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.khadamatTableAdapter_0.ClearBeforeFill = true;
            this.chk_zemanat.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.chk_zemanat.AutoSize = true;
            this.chk_zemanat.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_zemanat.Location = new Point(0x329, 0x1f9);
            this.chk_zemanat.Name = "chk_zemanat";
            this.chk_zemanat.Size = new Size(180, 0x12);
            this.chk_zemanat.TabIndex = 0x21;
            this.chk_zemanat.Text = "چاپ ضمانت نامه(A5) به مدت:";
            this.chk_zemanat.UseVisualStyleBackColor = true;
            this.chk_zemanat.CheckedChanged += new EventHandler(this.chk_zemanat_CheckedChanged);
            this.txt_modat.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_modat.Enabled = false;
            this.txt_modat.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_modat.Location = new Point(0x30b, 0x1f5);
            this.txt_modat.Name = "txt_modat";
            this.txt_modat.Size = new Size(0x1f, 0x1d);
            this.txt_modat.TabIndex = 0x36;
            this.txt_modat.TextAlign = HorizontalAlignment.Center;
            this.stiReport_5.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_5.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_5.ReportAlias = "Report";
            this.stiReport_5.ReportDataSources.Add(this.DatabaseDataSet_4);
            this.stiReport_5.ReportDataSources.Add(this.n_hesabdataDataSet_1);
            this.stiReport_5.ReportGuid = "96fb9fee359f4b0db3489dbd1e5d38ec";
            this.stiReport_5.ReportName = "Report";
            this.stiReport_5.ReportSource = manager.GetString("stizemant.ReportSource");
            this.stiReport_5.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_5.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_5.UseProgressInThread = false;
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.n_hesabdataDataSet_1.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_1.Name = "n_hesabdataDataSet";
            this.cmb_modat.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_modat.Enabled = false;
            this.cmb_modat.Font = new Font("B Mitra", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_modat.FormattingEnabled = true;
            this.cmb_modat.Items.AddRange(new object[] { "ساعت", "روز" });
            this.cmb_modat.Location = new Point(0x2d3, 0x1f6);
            this.cmb_modat.Name = "cmb_modat";
            this.cmb_modat.Size = new Size(0x35, 0x1a);
            this.cmb_modat.TabIndex = 0x36;
            this.DatabaseDataSet_5.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_5.Name = "DatabaseDataSet";
            this.DatabaseDataSet_6.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_6.Name = "DatabaseDataSet";
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
            this.DatabaseDataSet_8.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_8.Name = "DatabaseDataSet";
            this.DatabaseDataSet_9.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_9.Name = "DatabaseDataSet";
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.HeaderText = "کد مشتری";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.Ctm_ID.Width = 90;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.Width = 140;
            this.mobTypeDataGridViewTextBoxColumn.DataPropertyName = "Mob_Type";
            this.mobTypeDataGridViewTextBoxColumn.HeaderText = "مدل دستگاه";
            this.mobTypeDataGridViewTextBoxColumn.Name = "mobTypeDataGridViewTextBoxColumn";
            this.mobTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.mobTypeDataGridViewTextBoxColumn.Width = 150;
            this.problemsDataGridViewTextBoxColumn.DataPropertyName = "Problems";
            this.problemsDataGridViewTextBoxColumn.HeaderText = "ایراد";
            this.problemsDataGridViewTextBoxColumn.Name = "problemsDataGridViewTextBoxColumn";
            this.problemsDataGridViewTextBoxColumn.ReadOnly = true;
            this.problemsDataGridViewTextBoxColumn.Width = 150;
            this.servicesDataGridViewTextBoxColumn.DataPropertyName = "Services";
            this.servicesDataGridViewTextBoxColumn.HeaderText = "سایر خدمات";
            this.servicesDataGridViewTextBoxColumn.Name = "servicesDataGridViewTextBoxColumn";
            this.servicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.TotalCost.DataPropertyName = "TotalCost";
            this.TotalCost.HeaderText = "هزینه تعمیر";
            this.TotalCost.Name = "TotalCost";
            this.TotalCost.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.DataPropertyName = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn.HeaderText = "سریال دستگاه";
            this.brdSerialDataGridViewTextBoxColumn.Name = "brdSerialDataGridViewTextBoxColumn";
            this.brdSerialDataGridViewTextBoxColumn.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.Width = 110;
            this.repairedDateDataGridViewTextBoxColumn.DataPropertyName = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn.HeaderText = "تاریخ تعمیر";
            this.repairedDateDataGridViewTextBoxColumn.Name = "repairedDateDataGridViewTextBoxColumn";
            this.repairedDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn.DataPropertyName = "Repairman_ID";
            this.repairmanIDDataGridViewTextBoxColumn.HeaderText = "کد تعمیرکار";
            this.repairmanIDDataGridViewTextBoxColumn.Name = "repairmanIDDataGridViewTextBoxColumn";
            this.repairmanIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn.Width = 90;
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "توضیحات";
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            this.Place_1.DataPropertyName = "Place_1";
            this.Place_1.HeaderText = "قفسه نگهداری";
            this.Place_1.Name = "Place_1";
            this.Place_1.ReadOnly = true;
            this.Place_1.Width = 0x73;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Richtext1";
            this.dataGridViewTextBoxColumn1.HeaderText = "موعد تحویل";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.Settype.DataPropertyName = "Settype";
            this.Settype.HeaderText = "گروه دستگاه";
            this.Settype.Name = "Settype";
            this.Settype.ReadOnly = true;
            this.guarantycom.DataPropertyName = "guarantycom";
            this.guarantycom.HeaderText = "guarantycom";
            this.guarantycom.Name = "guarantycom";
            this.guarantycom.ReadOnly = true;
            this.guarantycom.Visible = false;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x44b, 0x218);
            base.Controls.Add(this.cmb_modat);
            base.Controls.Add(this.txt_modat);
            base.Controls.Add(this.chk_zemanat);
            base.Controls.Add(this.add_newcom);
            base.Controls.Add(this.rdb_rasmifak);
            base.Controls.Add(this.chkbox_ghabs);
            base.Controls.Add(this.btn_faka6);
            base.Controls.Add(this.btn_faktor);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SbtTahvil";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تحویل سفارش";
            base.Load += new EventHandler(this.Frm_SbtTahvil_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtTahvil_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.dgv_Tahvil).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            this.btn_faktor.EndInit();
            this.radButton1.EndInit();
            this.btn_faka6.EndInit();
            this.rdb_rasmifak.EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            this.add_newcom.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Tahvil.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                index = this.dgv_Tahvil.SelectedRows[0].Index;
                double num2 = 0.0;
                string str = "";
                string str2 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[2].Value);
                System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[3].Value);
                string str3 = "";
                if (this.dgv_Tahvil.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    try
                    {
                        bool flag = false;
                        string str4 = "1";
                        int num3 = 0;
                        do
                        {
                            try
                            {
                                num3++;
                                flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Delivered FROM Orders WITH (ROWLOCK, UPDLOCK) where ID = " + this.string_0 + "   "));
                                str4 = "2";
                            }
                            catch
                            {
                                if (num3 > 10)
                                {
                                    str4 = "2";
                                    flag = true;
                                }
                            }
                        }
                        while (str4 == "1");
                        if (flag)
                        {
                            MessageBox.Show("این سفارش توسط کاربر دیگری ثبت تحویل شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                            this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                            this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                            return;
                        }
                        object obj2 = this.dgv_Tahvil.CurrentRow.Cells[1].Value;
                        string str5 = "";
                        double num4 = 0.0;
                        try
                        {
                            num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Takhfif FROM Orders where ID= " + this.string_0 + " "));
                            str5 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar where Bestankar = ", 1, " and Ctm_ID = ", obj2, " and Vosool = ", 0, " and Order_ID = ", this.string_0, "    " }));
                            if (str5 == "")
                            {
                                str5 = "0";
                            }
                        }
                        catch
                        {
                        }
                        double num5 = System.Convert.ToDouble(str5);
                        object obj3 = this.dgv_Tahvil.CurrentRow.Cells[6].Value;
                        if (num5 > 0.0)
                        {
                            num2 = (System.Convert.ToDouble(obj3) - num4) - num5;
                        }
                        else
                        {
                            num2 = System.Convert.ToDouble(obj3);
                        }
                        object obj4 = this.dgv_Tahvil.CurrentRow.Cells[3].Value;
                        object obj5 = this.dgv_Tahvil.CurrentRow.Cells[4].Value;
                        str = "بابت تعمیر دستگاه " + System.Convert.ToString(obj4) + " با ایراد " + System.Convert.ToString(obj5) + " و با هزینه تعمیر " + System.Convert.ToString(obj3);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "عملیات انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                try
                {
                    string str6 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                    if (str6 == "")
                    {
                        MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید");
                        return;
                    }
                    PrinterSettings printerSettings = new PrinterSettings {
                        PrinterName = str6
                    };
                    string str7 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1 ");
                    string str8 = this.class2_0.method_5("SELECT Shop_Phone FROM Shop where ID = 1 ");
                    string str9 = DateTime.Now.ToString("T");
                    this.textBox1.Text = num2.ToString();
                    if (!num2.ToString().Contains("-") && (num2.ToString() != string.Empty))
                    {
                        str3 = string.Format("{0:N0}", double.Parse(num2.ToString().Replace(",", "")));
                    }
                    this.stiReport_3.Load(Application.StartupPath + @"\Fishprinter1.mrt");
                    (this.stiReport_3.GetComponentByName("ctmname") as StiText).Text = str2;
                    (this.stiReport_3.GetComponentByName("rprcost") as StiText).Text = str3;
                    (this.stiReport_3.GetComponentByName("settype") as StiText).Text = str;
                    (this.stiReport_3.GetComponentByName("orderid") as StiText).Text = this.string_0;
                    (this.stiReport_3.GetComponentByName("date1") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                    (this.stiReport_3.GetComponentByName("time1") as StiText).Text = str9;
                    (this.stiReport_3.GetComponentByName("shopphone") as StiText).Text = str8;
                    (this.stiReport_3.GetComponentByName("shopname") as StiText).Text = str7;
                    this.stiReport_3.Print(false, printerSettings);
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "خطا");
                }
                try
                {
                    this.dgv_Tahvil.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
        }

        private void rdb_rasmifak_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Tahvil.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                index = this.dgv_Tahvil.SelectedRows[0].Index;
                try
                {
                    this.string_2 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    string str = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[9].Value);
                    if ((str == "0") | (str == ""))
                    {
                        MessageBox.Show("فاکتور سفارشاتی را می توانید مشاهده و چاپ نمایید که ثبت تعمیر شده باشند", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        string str2 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[1].Value);
                        string str3 = System.Convert.ToString(this.dgv_Tahvil.CurrentRow.Cells[0].Value);
                        int num2 = 0;
                        int num3 = System.Convert.ToInt32(str3);
                        try
                        {
                            num2 = System.Convert.ToInt32(this.class2_0.method_5("SELECT Text1 FROM Shop where ID = 1"));
                        }
                        catch
                        {
                            num2 = 0;
                        }
                        if (num3 <= num2)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("فاکتور رسمی برای سفارشات شماره  " + num2 + "  به بعد قابل صدور و چاپ هستند");
                            return;
                        }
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
                            CommandText = "select * from Customers where ID Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection.Open();
                        adapter2.Fill(table2);
                        connection.Close();
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from Orders where ID Like '" + str3 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table3 = new DataTable();
                        connection.Open();
                        adapter3.Fill(table3);
                        connection.Close();
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from ResidText where ID = 1 ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table4 = new DataTable();
                        connection.Open();
                        adapter4.Fill(table4);
                        connection.Close();
                        SqlCommand command5 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter5 = new SqlDataAdapter(command5);
                        DataTable table5 = new DataTable();
                        connection.Open();
                        adapter5.Fill(table5);
                        connection.Close();
                        SqlCommand command6 = new SqlCommand {
                            CommandText = "select * from Monitor where id_order = '" + str3 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter6 = new SqlDataAdapter(command6);
                        DataTable table6 = new DataTable();
                        connection.Open();
                        adapter6.Fill(table6);
                        connection.Close();
                        SqlCommand command7 = new SqlCommand {
                            CommandText = "select * from Khadamat where id_order = '" + str3 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter7 = new SqlDataAdapter(command7);
                        DataTable table7 = new DataTable();
                        connection.Open();
                        adapter7.Fill(table7);
                        connection.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.Orders.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.databaseDataSet_0.ResidText.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        this.databaseDataSet_0.Monitor.Clear();
                        this.n_hesabdataDataSet_0.khadamat.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.databaseDataSet_0.Orders);
                        adapter4.Fill(this.databaseDataSet_0.ResidText);
                        adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                        adapter6.Fill(this.databaseDataSet_0.Monitor);
                        adapter7.Fill(this.n_hesabdataDataSet_0.khadamat);
                        string str4 = this.class2_0.method_5("SELECT TotalCost FROM Orders where ID = '" + str3 + "'");
                        string str5 = this.class2_0.method_5("SELECT Takhfif FROM Orders where ID = '" + str3 + "'");
                        string str6 = this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID = '" + str3 + "'");
                        double num4 = System.Convert.ToDouble(str4) - System.Convert.ToDouble(str5);
                        double num5 = num4 - System.Convert.ToDouble(str6);
                        string str7 = this.c15d(num4.ToString()) + " ریال";
                        string str8 = this.c15d(num5.ToString()) + " ریال";
                        string str9 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        if (str9 == "")
                        {
                            MessageBox.Show("پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، پرینتر پیش فرض برنامه را مشخص نمایید ");
                            return;
                        }
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str9
                        };
                        this.stiReport_4.Dispose();
                        this.stiReport_4.Load(Application.StartupPath + @"\TestRprfak.mrt");
                        (this.stiReport_4.GetComponentByName("Text32") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                        (this.stiReport_4.GetComponentByName("Text35") as StiText).Text = str7;
                        (this.stiReport_4.GetComponentByName("Text55") as StiText).Text = str8;
                        this.stiReport_4.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_4.Print(false, printerSettings);
                        this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                        this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                        this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.dgv_Tahvil.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            this.Refresh();
            try
            {
                this.ordersTableAdapter_0.FillByrt(this.databaseDataSet_0.Orders);
                this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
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
                this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
                this.cmb_modat.SelectedIndex = 0;
                this.Refresh();
            }
            catch
            {
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_OrderID_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_OrderID_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txt_OrderID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_OrderID.Text);
                this.dgv_Tahvil.Sort(this.dgv_Tahvil.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

