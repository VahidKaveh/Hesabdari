namespace Mobile_Accounting
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using PARSGREEN.API_ProfileService;
    using PARSGREEN.API_SendSMS;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Net;
    using System.Runtime.InteropServices;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using TakHesab.SMSService;
    using Telerik.WinControls.UI;

    public class Frm_SearchOrder1 : Form
    {
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Barcode;
        private DataGridViewTextBoxColumn Bestankaramount;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private RadButton btn_Delete;
        private RadButton btn_groupsend;
        private RadButton btn_ownsms;
        private RadButton btn_Resid;
        private RadButton btn_sbtrepair;
        private RadButton btn_sbtsms;
        private RadButton btn_SodoorFak;
        private RadButton btn_TotalInfo;
        private DataGridViewCheckBoxColumn chk_11;
        private Class2 class2_0;
        private ComboBox cmb_gurantee;
        private ComboBox cmb_Model;
        private ComboBox cmb_search;
        private ComboBox cmb_year;
        private DataGridViewTextBoxColumn componentDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_12;
        private StiReportDataSource DatabaseDataSet_13;
        private StiReportDataSource DatabaseDataSet_14;
        private StiReportDataSource DatabaseDataSet_15;
        private StiReportDataSource DatabaseDataSet_16;
        private StiReportDataSource DatabaseDataSet_17;
        private StiReportDataSource DatabaseDataSet_18;
        private StiReportDataSource DatabaseDataSet_19;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_20;
        private StiReportDataSource DatabaseDataSet_21;
        private StiReportDataSource DatabaseDataSet_22;
        private StiReportDataSource DatabaseDataSet_23;
        private StiReportDataSource DatabaseDataSet_24;
        private StiReportDataSource DatabaseDataSet_25;
        private StiReportDataSource DatabaseDataSet_26;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private static DateTime dateTime_0;
        private DataGridViewCheckBoxColumn Delivered;
        private DataGridViewTextBoxColumn deliveredDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridView dgv_comused;
        private StiReportDataSource dgv_TotalOrder_1;
        private StiReportDataSource dgv_TotalOrder_2;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private GroupBox groupBox9;
        private GroupBox grp_Orders;
        private DataGridViewTextBoxColumn guarantycom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn idcomDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn idorderDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idrprmanDataGridViewTextBoxColumn;
        private khadamatTableAdapter khadamatTableAdapter_0;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label9;
        private Label lbl_Count;
        private Label lbl_Number;
        private Label lbl_Wait;
        private LabelX lbl_worked;
        private RichTextBox lbl_workedasli;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private MonitorTableAdapter monitorTableAdapter_0;
        private StiReportDataSource n_hesabdataDataSet;
        private TakHesab.n_hesabdataDataSet n_hesabdataDataSet_0;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn Nashod;
        private StiReportDataSource ordersBindingSource;
        private OrdersTableAdapter ordersTableAdapter_0;
        private PictureBox pic_close;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox4;
        private DataGridViewTextBoxColumn Place_1;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn quantity1DataGridViewTextBoxColumn;
        private RadButton radButton1;
        private RadButton radButton2;
        private RadButton radButton3;
        private RadioButton radioButton_0;
        private DataGridViewTextBoxColumn RCcost;
        private RadioButton rdb_A4rasmi;
        private RadioButton rdb_A5Fak;
        private RadioButton rdb_A6Fak;
        private RadioButton rdb_AllD;
        private RadioButton rdb_AllR;
        private RadioButton rdb_Deliveried;
        private RadioButton rdb_nashod;
        private RadioButton rdb_NotDelivery;
        private RadioButton rdb_Notrepair;
        private RadioButton rdb_repaired;
        private RadioButton rdba5;
        private RadioButton rdba6;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn Repaired;
        private DataGridViewTextBoxColumn repairedDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairmanIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Richtext1;
        private DataGridView RidWmqQhaZ;
        private DataGridViewTextBoxColumn Servicecost;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Settype;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_10;
        private StiReport stiReport_11;
        private StiReport stiReport_12;
        private StiReport stiReport_13;
        private StiReport stiReport_14;
        private StiReport stiReport_15;
        private StiReport stiReport_16;
        private StiReport stiReport_17;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private StiReport stiReport_4;
        private StiReport stiReport_5;
        private StiReport stiReport_6;
        private StiReport stiReport_7;
        private StiReport stiReport_8;
        private StiReport stiReport_9;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private DataGridViewTextBoxColumn sumpriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Takhfif;
        private System.Windows.Forms.Timer timer_0;
        private DataGridViewTextBoxColumn TotalCost;
        private TextBox txt_search;

        static Frm_SearchOrder1()
        {
            Class16.AhRyqQNzr6TmT();
            dateTime_0 = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
        }

        public Frm_SearchOrder1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_2 = "";
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchOrder1_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            bool flag = false;
            int index = 0;
            try
            {
                flag = System.Convert.ToBoolean(this.RidWmqQhaZ.CurrentRow.Cells[0x10].Value);
            }
            catch
            {
                flag = false;
            }
            if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            if (flag)
            {
                MessageBox.Show("این سفارش به مشتری تحویل شده است و قادر به حذف اطلاعات آن نیستید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                object obj2 = this.RidWmqQhaZ.CurrentRow.Cells[2].Value;
                string s = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[0].Value);
                this.bindingSource_3.Filter = string.Format("Convert(id_order, 'System.String') LIKE '" + s + "' ", new object[0]);
                SqlTransaction transaction = null;
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand command = new SqlCommand {
                    Connection = connection
                };
                connection.Open();
                transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                SqlDataReader reader = null;
                double num2 = 0.0;
                try
                {
                    num2 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID = " + s));
                    if ((num2 == 0.0) & !flag)
                    {
                        index = this.RidWmqQhaZ.SelectedRows[0].Index;
                        if (MessageBox.Show("آیا برای حذف سفارش مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                        {
                            try
                            {
                                this.Cursor = Cursors.WaitCursor;
                                string str2 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + s + " ");
                                if ((str2 == "") | (str2 == null))
                                {
                                    str2 = "0";
                                }
                                this.class2_0.method_1("DELETE FROM Orders where ID=" + s + " ");
                                PersianCalendar calendar = new PersianCalendar();
                                string str3 = "";
                                string str4 = "";
                                int month = calendar.GetMonth(DateTime.Now);
                                int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                                if (month < 10)
                                {
                                    str3 = "0";
                                }
                                if (dayOfMonth < 10)
                                {
                                    str4 = "0";
                                }
                                string str5 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str3, calendar.GetMonth(DateTime.Now), "/", str4, calendar.GetDayOfMonth(DateTime.Now) });
                                string str6 = DateTime.Now.ToString("T");
                                string str7 = "حذف سفارش تعمیری شماره: " + s;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                                if (str2 != "0")
                                {
                                    this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str2 + " ");
                                }
                            }
                            catch
                            {
                                this.Cursor = Cursors.Arrow;
                                MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                        }
                    }
                    if ((num2 == 0.0) & flag)
                    {
                        object obj3 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                        int num5 = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and ID_Essential = 0  and Ctm_ID = ", obj3, " and Vosool = ", 0, " and Order_ID = ", int.Parse(s) })));
                        string str8 = "0";
                        int num6 = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Check1 where Receipt = ", 0, " and Ctm_ID = ", obj3, " and Type = 1 and ID_Essential = 0 and OrderID = ", int.Parse(s) })));
                        string str9 = "0";
                        index = this.RidWmqQhaZ.SelectedRows[0].Index;
                        if (MessageBox.Show("اگر قطعه ای در تعمیر این دستگاه به کار رفته است باید به صورت دستی ،تعداد آن را در قسمت جستجوی قطعات ویرایش و به قطعات موجود اضافه نمایید\r\nآیا برای حذف سفارش مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                        {
                            try
                            {
                                this.Cursor = Cursors.WaitCursor;
                                double num7 = 0.0;
                                double num8 = 0.0;
                                if (num5 > 0)
                                {
                                    str8 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and ID_Essential = 0  and Ctm_ID = ", obj3, " and Vosool = ", 0, " and Order_ID = ", int.Parse(s) }));
                                    num7 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Bedehkar_Bestankar where ID = " + str8));
                                    this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str8 + " ");
                                }
                                if (num6 > 0)
                                {
                                    str9 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Check1 where Receipt = ", 0, " and Ctm_ID = ", obj3, " and Type = 1 and ID_Essential = 0 and OrderID = ", int.Parse(s) }));
                                    num8 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Check1 where ID = " + str9));
                                    this.class2_0.method_1("DELETE FROM Check1 where ID=" + str9 + " ");
                                }
                                double num9 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TotalCost FROM Orders where ID = " + s));
                                double num10 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Takhfif FROM Orders where ID= " + s + " "));
                                double num11 = ((num9 - num10) - num7) - num8;
                                string str10 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + s + " ");
                                if ((str10 == "") | (str10 == null))
                                {
                                    str10 = "0";
                                }
                                this.class2_0.method_1("DELETE FROM Orders where ID=" + s + " ");
                                if (str10 != "0")
                                {
                                    this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str10 + " ");
                                }
                                try
                                {
                                    double num12 = 0.0;
                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num12 = System.Convert.ToDouble(reader["TMoney"]);
                                    }
                                    reader.Close();
                                    double num13 = num12 - num11;
                                    command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num13) + "'  WHERE ID= 1 ";
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                }
                                catch (Exception exception)
                                {
                                    try
                                    {
                                        if (transaction != null)
                                        {
                                            transaction.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection.Close();
                                    MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num11, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                }
                                string str11 = "*اصلاح صندوق بابت حذف*سفارش شماره" + s;
                                double num14 = num11 * -1.0;
                                double num15 = 0.0;
                                int num16 = 0;
                                reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num16 = System.Convert.ToInt32(reader[0]);
                                }
                                reader.Close();
                                if (num16 > 0)
                                {
                                    string str12 = "";
                                    double num17 = 0.0;
                                    try
                                    {
                                        reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            str12 = reader[0].ToString();
                                        }
                                        reader.Close();
                                        reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str12 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num17 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                        }
                                        reader.Close();
                                    }
                                    catch
                                    {
                                        num17 = 0.0;
                                    }
                                    num15 = (System.Convert.ToDouble(num14) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num17);
                                }
                                command.CommandText = string.Concat(new object[] { 
                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", obj3, ", N'", obj2, "', '", num14, "', '", this.string_3, "', '1', N'", str11, "', N'", s, "', '', N'", 0, "', '0', N'", num15,
                                    "' )"
                                });
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                                transaction.Commit();
                                connection.Close();
                                this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                                this.searchclass();
                                this.Cursor = Cursors.Arrow;
                            }
                            catch
                            {
                                this.Cursor = Cursors.Arrow;
                                MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                        }
                    }
                    if (num2 > 0.0)
                    {
                        if (!flag)
                        {
                            object obj4 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                            index = this.RidWmqQhaZ.SelectedRows[0].Index;
                            if (MessageBox.Show("آیا برای حذف سفارش مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                            {
                                try
                                {
                                    this.Cursor = Cursors.WaitCursor;
                                    string str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Bedehkar_Bestankar where Bestankar = ", 1, " and Ctm_ID = ", obj4, " and Vosool = ", 0, " and Order_ID = ", int.Parse(s) }));
                                    double num18 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Bedehkar_Bestankar where ID = " + str13));
                                    this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str13 + " ");
                                    string str14 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + s + " ");
                                    if ((str14 == "") | (str14 == null))
                                    {
                                        str14 = "0";
                                    }
                                    this.class2_0.method_1("DELETE FROM Orders where ID=" + s + " ");
                                    PersianCalendar calendar2 = new PersianCalendar();
                                    string str15 = "";
                                    string str16 = "";
                                    int num19 = calendar2.GetMonth(DateTime.Now);
                                    int num20 = calendar2.GetDayOfMonth(DateTime.Now);
                                    if (num19 < 10)
                                    {
                                        str15 = "0";
                                    }
                                    if (num20 < 10)
                                    {
                                        str16 = "0";
                                    }
                                    string str17 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str15, calendar2.GetMonth(DateTime.Now), "/", str16, calendar2.GetDayOfMonth(DateTime.Now) });
                                    string str18 = DateTime.Now.ToString("T");
                                    string str19 = "حذف سفارش تعمیری شماره: " + s;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str17 + "', N'" + str18 + "', N'" + str19 + "' )");
                                    if (str14 != "0")
                                    {
                                        this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str14 + " ");
                                    }
                                    try
                                    {
                                        double num21 = 0.0;
                                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num21 = System.Convert.ToDouble(reader["TMoney"]);
                                        }
                                        reader.Close();
                                        double num22 = num21 - num18;
                                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num22) + "'  WHERE ID= 1 ";
                                        command.Transaction = transaction;
                                        command.ExecuteNonQuery();
                                    }
                                    catch (Exception exception2)
                                    {
                                        try
                                        {
                                            if (transaction != null)
                                            {
                                                transaction.Rollback();
                                            }
                                        }
                                        catch
                                        {
                                        }
                                        connection.Close();
                                        MessageBox.Show(string.Concat(new object[] { exception2, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num18, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    }
                                    string str20 = "*اصلاح صندوق بابت حذف*سفارش شماره" + s;
                                    double num23 = num18 * -1.0;
                                    double num24 = 0.0;
                                    int num25 = 0;
                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num25 = System.Convert.ToInt32(reader[0]);
                                    }
                                    reader.Close();
                                    if (num25 > 0)
                                    {
                                        string str21 = "";
                                        double num26 = 0.0;
                                        try
                                        {
                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str21 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str21 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num26 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num26 = 0.0;
                                        }
                                        num24 = (System.Convert.ToDouble(num23) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num26);
                                    }
                                    command.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", obj4, ", N'", obj2, "', '", num23, "', '", this.string_3, "', '1', N'", str20, "', N'", s, "', '', N'", 0, "', '0', N'", num24,
                                        "' )"
                                    });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    transaction.Commit();
                                    connection.Close();
                                }
                                catch
                                {
                                    this.Cursor = Cursors.Arrow;
                                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                }
                            }
                        }
                        if (flag)
                        {
                            object obj5 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                            int num27 = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and ID_Essential = 0  and Ctm_ID = ", obj5, " and Vosool = ", 0, " and Order_ID = ", int.Parse(s) })));
                            string str22 = "0";
                            int num28 = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Check1 where Receipt = ", 0, " and Ctm_ID = ", obj5, " and Type = 1 and ID_Essential = 0 and OrderID = ", int.Parse(s) })));
                            string str23 = "0";
                            index = this.RidWmqQhaZ.SelectedRows[0].Index;
                            if (MessageBox.Show("اگر قطعه ای در تعمیر این دستگاه به کار رفته است باید به صورت دستی ،تعداد آن را در قسمت جستجوی قطعات ویرایش و به قطعات موجود اضافه نمایید\r\nآیا برای حذف سفارش مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                            {
                                try
                                {
                                    this.Cursor = Cursors.WaitCursor;
                                    double num29 = 0.0;
                                    double num30 = 0.0;
                                    if (num27 > 0)
                                    {
                                        str22 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and ID_Essential = 0  and Ctm_ID = ", obj5, " and Vosool = ", 0, " and Order_ID = ", int.Parse(s) }));
                                        num29 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Bedehkar_Bestankar where ID = " + str22));
                                        this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str22 + " ");
                                    }
                                    if (num28 > 0)
                                    {
                                        str23 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Check1 where Receipt = ", 0, " and Ctm_ID = ", obj5, " and Type = 1 and ID_Essential = 0 and OrderID = ", int.Parse(s) }));
                                        num30 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Check1 where ID = " + str23));
                                        this.class2_0.method_1("DELETE FROM Check1 where ID=" + str23 + " ");
                                    }
                                    double num31 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TotalCost FROM Orders where ID = " + s));
                                    double num32 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Takhfif FROM Orders where ID= " + s + " "));
                                    double num33 = ((num31 - num32) - num29) - num30;
                                    string str24 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + s + " ");
                                    if ((str24 == "") | (str24 == null))
                                    {
                                        str24 = "0";
                                    }
                                    this.class2_0.method_1("DELETE FROM Orders where ID=" + s + " ");
                                    if (str24 != "0")
                                    {
                                        this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str24 + " ");
                                    }
                                    try
                                    {
                                        double num34 = 0.0;
                                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num34 = System.Convert.ToDouble(reader["TMoney"]);
                                        }
                                        reader.Close();
                                        double num35 = num34 - num33;
                                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num35) + "'  WHERE ID= 1 ";
                                        command.Transaction = transaction;
                                        command.ExecuteNonQuery();
                                    }
                                    catch (Exception exception3)
                                    {
                                        try
                                        {
                                            if (transaction != null)
                                            {
                                                transaction.Rollback();
                                            }
                                        }
                                        catch
                                        {
                                        }
                                        connection.Close();
                                        MessageBox.Show(string.Concat(new object[] { exception3, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num33, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    }
                                    string str25 = "*اصلاح صندوق بابت حذف*سفارش شماره" + s;
                                    double num36 = num33 * -1.0;
                                    double num37 = 0.0;
                                    int num38 = 0;
                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num38 = System.Convert.ToInt32(reader[0]);
                                    }
                                    reader.Close();
                                    if (num38 > 0)
                                    {
                                        string str26 = "";
                                        double num39 = 0.0;
                                        try
                                        {
                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str26 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str26 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num39 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num39 = 0.0;
                                        }
                                        num37 = (System.Convert.ToDouble(num36) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num39);
                                    }
                                    command.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", obj5, ", N'", obj2, "', '", num36, "', '", this.string_3, "', '1', N'", str25, "', N'", s, "', '', N'", 0, "', '0', N'", num37,
                                        "' )"
                                    });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    transaction.Commit();
                                    connection.Close();
                                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                                    this.searchclass();
                                    this.Cursor = Cursors.Arrow;
                                }
                                catch
                                {
                                    this.Cursor = Cursors.Arrow;
                                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                }
                            }
                        }
                    }
                    try
                    {
                        if (this.dgv_comused.RowCount <= 0)
                        {
                            goto Label_1979;
                        }
                        int num40 = 0;
                    Label_1771:
                        if (num40 >= this.dgv_comused.Rows.Count)
                        {
                            goto Label_191B;
                        }
                        int num41 = System.Convert.ToInt32(this.dgv_comused.Rows[num40].Cells[2].Value);
                        int num42 = System.Convert.ToInt32(this.dgv_comused.Rows[num40].Cells[4].Value);
                        int num43 = 0;
                        int num44 = 0;
                    Label_17E0:
                        num43++;
                        connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        command = new SqlCommand {
                            Connection = connection
                        };
                        connection.Open();
                        transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                        try
                        {
                            int num45 = 0;
                            reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where id= N'" + num41 + "'", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num45 = System.Convert.ToInt32(reader["Com_Count"]);
                            }
                            reader.Close();
                            int num46 = System.Convert.ToInt32(num45) + num42;
                            command.CommandText = string.Concat(new object[] { "update Component set Com_Count= '", num46, "' WHERE ID=", num41 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            num44 = 1;
                            connection.Close();
                        }
                        catch
                        {
                            try
                            {
                                if (transaction != null)
                                {
                                    transaction.Rollback();
                                }
                            }
                            catch
                            {
                            }
                            connection.Close();
                            if (num43 > 5)
                            {
                                num44 = 1;
                            }
                        }
                        goto Label_1912;
                    Label_1907:
                        num40++;
                        goto Label_1771;
                    Label_1912:
                        if (num44 == 0)
                        {
                            goto Label_17E0;
                        }
                        goto Label_1907;
                    Label_191B:
                        this.class2_0.method_1("DELETE FROM Monitor where id_order=" + s + " ");
                    }
                    catch (Exception exception4)
                    {
                        MessageBox.Show(exception4.Message + "خطا در آپدیت تعداد قطعات استفاده شده در تعمیر");
                    }
                }
                catch (Exception exception5)
                {
                    MessageBox.Show(exception5.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
            }
        Label_1979:
            try
            {
                this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                this.searchclass();
                this.Cursor = Cursors.Arrow;
                this.RidWmqQhaZ.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void btn_groupsend_Click(object sender, EventArgs e)
        {
            try
            {
                bool flag = false;
                try
                {
                    flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                }
                catch
                {
                    flag = false;
                }
                if (!flag)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("وب سرویس فعال نیست-برای فعال سازی وب سرویس به قسمت تنظیمات وب سرویس مراجعه کنید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                if (this.RidWmqQhaZ.Rows.Count <= 0)
                {
                    MessageBox.Show("سفارشی برای ارسال پیامک وجود ندارد");
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                int index = 0;
                index = this.RidWmqQhaZ.SelectedRows[0].Index;
                try
                {
                    this.bindingSource_0.Filter = string.Format("Repaired = 1 And Delivered = 0  ", new object[0]);
                    if (this.RidWmqQhaZ.Rows.Count <= 0)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show("سفارشی برای ارسال پیامک وجود ندارد");
                        return;
                    }
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    this.Cursor = Cursors.WaitCursor;
                    this.searchclass();
                    return;
                }
                double num3 = (this.RidWmqQhaZ.Rows.Count * 2) * 150;
                string from = "";
                string signature = "";
                string password = "";
                string str4 = "";
                string text = "";
                from = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                signature = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                password = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                string newValue = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                string str7 = this.class2_0.method_5("SELECT Longtext2 FROM ZTabel1 where ID = 1");
                if (password == "parsgreensms")
                {
                    try
                    {
                        Dns.GetHostEntry("www.parsgreen.com");
                        goto Label_01F2;
                    }
                    catch
                    {
                        MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                        return;
                    }
                }
                try
                {
                    Dns.GetHostEntry("www.parsasms.com");
                }
                catch
                {
                    MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                    return;
                }
            Label_01F2:
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    string username = signature;
                    string str9 = password;
                    double credit = 0.0;
                    if (password == "parsgreensms")
                    {
                        this.Cursor = Cursors.WaitCursor;
                        credit = new ProfileService().GetCredit(signature);
                    }
                    else
                    {
                        credit = new v2().GetCredit(username, str9);
                    }
                    if (credit < num3)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show("اعتبار شما برای ارسال پیامک کافی نیست");
                        this.searchclass();
                        return;
                    }
                    this.Cursor = Cursors.Arrow;
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "\r\nخطا در برقراری ارتباط با مرکز-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                    this.searchclass();
                    return;
                }
                for (int i = 0; i < this.RidWmqQhaZ.Rows.Count; i++)
                {
                    text = str7;
                    string str10 = "";
                    string str11 = "";
                    string str12 = "";
                    string str13 = "";
                    string str14 = "";
                    str11 = System.Convert.ToString(this.RidWmqQhaZ.Rows[i].Cells[1].Value);
                    str13 = System.Convert.ToString(this.RidWmqQhaZ.Rows[i].Cells[0].Value);
                    str14 = System.Convert.ToString(this.RidWmqQhaZ.Rows[i].Cells[10].Value);
                    str4 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + str11 + "'");
                    str12 = this.class2_0.method_5("SELECT Settype FROM Orders where id= N'" + str13 + "'");
                    str10 = System.Convert.ToString(this.RidWmqQhaZ.Rows[i].Cells[3].Value);
                    try
                    {
                        string[] senderNumbers = new string[] { from };
                        string[] to = new string[] { str4 };
                        text = text.Replace("{کد سفارش}", str13).Replace("{نام تعمیرگاه}", newValue).Replace("{هزینه تعمیر}", str14 + " ریال").Replace("{نام دستگاه}", str10).Replace("{گروه دستگاه}", str12);
                        string[] messageBodies = new string[] { text };
                        DateTime now = DateTime.Now;
                        string[] sendDate = new string[] { System.Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                        if (password == "parsgreensms")
                        {
                            SendSMS dsms = new SendSMS();
                            int success = 0;
                            string[] retStr = null;
                            dsms.SendGroupSMS(signature, from, to, text, false, string.Empty, ref success, ref retStr);
                            this.Cursor = Cursors.Arrow;
                            this.Cursor = Cursors.Arrow;
                        }
                        else
                        {
                            new v2().SendSMS(signature, password, senderNumbers, to, messageBodies, sendDate, null, null);
                            messageBodies = new string[] { "" };
                            this.Cursor = Cursors.Arrow;
                        }
                        if (i == (this.RidWmqQhaZ.Rows.Count - 1))
                        {
                            MessageBox.Show("پیام ها با موفقیت ارسال شد");
                        }
                    }
                    catch (Exception exception2)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show(exception2.Message + "\r\nخطا در برقراری ارتباط با وب سرویس ارسال پیامک-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                        this.searchclass();
                        return;
                    }
                }
                this.searchclass();
                try
                {
                    this.RidWmqQhaZ.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطای غیرمنتظره999286537");
            }
        }

        private void btn_ownsms_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    string str = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[1].Value);
                    string str2 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + str + "'");
                    string str3 = this.class2_0.method_5("SELECT FName + ' ' + LName AS Fullname FROM Customers where id= N'" + str + "'");
                    Frm_Ownsms ownsms2 = new Frm_Ownsms {
                        Datactmname = str3,
                        Datactmphone = str2
                    };
                    ownsms2.ShowDialog();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیرمنتظره90901253");
            }
        }

        private void btn_Resid_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.Cursor = Cursors.WaitCursor;
                index = this.RidWmqQhaZ.SelectedRows[0].Index;
                try
                {
                    this.string_2 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    string str = "";
                    string str2 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[1].Value);
                    string str3 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[0].Value);
                    string str4 = this.class2_0.method_5("SELECT txt_ramz FROM Orders where id= N'" + str3 + "'");
                    string str5 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[8].Value);
                    if ((str5 == "") | (str5 == null))
                    {
                        str5 = "0";
                    }
                    if (System.Convert.ToInt32(str5) <= 0)
                    {
                        str = "";
                    }
                    else
                    {
                        str = this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID=" + str5 + " ");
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
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Orders.Clear();
                    this.databaseDataSet_0.Customers.Clear();
                    this.databaseDataSet_0.ResidText.Clear();
                    this.databaseDataSet_0.Sowtitasviri.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Customers);
                    adapter3.Fill(this.databaseDataSet_0.Orders);
                    adapter4.Fill(this.databaseDataSet_0.ResidText);
                    adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                    if (this.rdba6.Checked)
                    {
                        this.stiReport_10.Dispose();
                        this.stiReport_10.Load(Application.StartupPath + @"\ReportResidm.mrt");
                        (this.stiReport_10.GetComponentByName("Text34") as StiText).Text = str4;
                        this.stiReport_10.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_10.Show();
                    }
                    if (this.rdba5.Checked)
                    {
                        this.stiReport_11.Dispose();
                        this.stiReport_11.Load(Application.StartupPath + @"\ReportResidbm.mrt");
                        (this.stiReport_11.GetComponentByName("Text34") as StiText).Text = str4;
                        this.stiReport_11.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_11.Show();
                    }
                    if (this.radioButton_0.Checked)
                    {
                        this.stiReport_12.Dispose();
                        this.stiReport_12.Load(Application.StartupPath + @"\ReportResidbm2.mrt");
                        (this.stiReport_12.GetComponentByName("rpr_txtramz") as StiText).Text = str4;
                        (this.stiReport_12.GetComponentByName("txttec") as StiText).Text = str;
                        (this.stiReport_12.GetComponentByName("txttec1") as StiText).Text = str;
                        (this.stiReport_12.GetComponentByName("Text34") as StiText).Text = str4;
                        this.stiReport_12.RegData(this.databaseDataSet_0.Shop);
                        this.stiReport_12.Show();
                    }
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    if (this.cmb_search.SelectedIndex == 0)
                    {
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            foreach (DataGridViewRow row in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row.Cells[0x17].Value))
                                {
                                    row.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                                }
                            }
                            foreach (DataGridViewRow row2 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if (row2.Cells[13].Value.ToString() == "")
                                {
                                    row2.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                                }
                            }
                            foreach (DataGridViewRow row3 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row3.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row3.Cells[0x17].Value))
                                {
                                    row3.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                                }
                            }
                            this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                            this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch (Exception exception)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    if (this.cmb_search.SelectedIndex == 1)
                    {
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if ((this.txt_search.Text == "") | (this.txt_search.Text == null))
                            {
                                if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                                    }
                                    catch (Exception exception2)
                                    {
                                        MessageBox.Show(exception2.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            else
                            {
                                if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                                    }
                                    catch (Exception exception3)
                                    {
                                        MessageBox.Show(exception3.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            foreach (DataGridViewRow row4 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row4.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row4.Cells[0x17].Value))
                                {
                                    row4.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                                }
                            }
                            foreach (DataGridViewRow row5 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if (row5.Cells[13].Value.ToString() == "")
                                {
                                    row5.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                                }
                            }
                            foreach (DataGridViewRow row6 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row6.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row6.Cells[0x17].Value))
                                {
                                    row6.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                                }
                            }
                            this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                            this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("برنامه با مشکل مواجه شده است");
                        }
                    }
                    if (this.cmb_search.SelectedIndex == 2)
                    {
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                                }
                                catch (Exception exception4)
                                {
                                    MessageBox.Show(exception4.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            foreach (DataGridViewRow row7 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row7.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row7.Cells[0x17].Value))
                                {
                                    row7.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                                }
                            }
                            foreach (DataGridViewRow row8 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if (row8.Cells[13].Value.ToString() == "")
                                {
                                    row8.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                                }
                            }
                            foreach (DataGridViewRow row9 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row9.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row9.Cells[0x17].Value))
                                {
                                    row9.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                                }
                            }
                            this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                            this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("برنامه با مشکل مواجه شده است");
                        }
                    }
                    if (this.cmb_search.SelectedIndex == 3)
                    {
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                                }
                                catch (Exception exception5)
                                {
                                    MessageBox.Show(exception5.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            foreach (DataGridViewRow row10 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row10.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row10.Cells[0x17].Value))
                                {
                                    row10.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                                }
                            }
                            foreach (DataGridViewRow row11 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if (row11.Cells[13].Value.ToString() == "")
                                {
                                    row11.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                                }
                            }
                            foreach (DataGridViewRow row12 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row12.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row12.Cells[0x17].Value))
                                {
                                    row12.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                                }
                            }
                            this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                            this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("برنامه با مشکل مواجه شده است");
                        }
                    }
                    if (this.cmb_search.SelectedIndex == 4)
                    {
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                                }
                                catch (Exception exception6)
                                {
                                    MessageBox.Show(exception6.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            foreach (DataGridViewRow row13 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row13.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row13.Cells[0x17].Value))
                                {
                                    row13.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                                }
                            }
                            foreach (DataGridViewRow row14 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if (row14.Cells[13].Value.ToString() == "")
                                {
                                    row14.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                                }
                            }
                            foreach (DataGridViewRow row15 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row15.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row15.Cells[0x17].Value))
                                {
                                    row15.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                                }
                            }
                            this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                            this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("برنامه با مشکل مواجه شده است");
                        }
                    }
                    if (this.cmb_search.SelectedIndex == 5)
                    {
                        CultureInfo culture = new CultureInfo("fa-ir");
                        InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                                }
                                catch (Exception exception7)
                                {
                                    MessageBox.Show(exception7.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            foreach (DataGridViewRow row16 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row16.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row16.Cells[0x17].Value))
                                {
                                    row16.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                                }
                            }
                            foreach (DataGridViewRow row17 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if (row17.Cells[13].Value.ToString() == "")
                                {
                                    row17.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                                }
                            }
                            foreach (DataGridViewRow row18 in (IEnumerable) this.RidWmqQhaZ.Rows)
                            {
                                if ((row18.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row18.Cells[0x17].Value))
                                {
                                    row18.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                                }
                            }
                            this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                            this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("برنامه با مشکل مواجه شده است");
                        }
                    }
                    this.Cursor = Cursors.Arrow;
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.RidWmqQhaZ.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void btn_sbtrepair_Click(object sender, EventArgs e)
        {
            try
            {
                bool flag2;
                if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                if (System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[13].Value) == "")
                {
                    MessageBox.Show("این سفارش هنوز ثبت تعمیر نشده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                string str2 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[1].Value);
                string str3 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[10].Value);
                string newValue = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[0].Value);
                string str5 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + str2 + "'");
                string str6 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[3].Value);
                string str7 = this.class2_0.method_5("SELECT Settype FROM Orders where id= N'" + newValue + "'");
                bool flag = false;
                string from = "";
                string signature = "";
                string password = "";
                string text = "";
                string str12 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                try
                {
                    flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                }
                catch
                {
                    flag = false;
                }
                if (!flag)
                {
                    goto Label_0746;
                }
                from = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                signature = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                password = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                text = this.class2_0.method_5("SELECT Longtext2 FROM ZTabel1 where ID = 1");
                if (password == "parsgreensms")
                {
                    try
                    {
                        Dns.GetHostEntry("www.parsgreen.com");
                        goto Label_0233;
                    }
                    catch
                    {
                        MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                        return;
                    }
                }
                try
                {
                    Dns.GetHostEntry("www.parsasms.com");
                }
                catch
                {
                    MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                    return;
                }
            Label_0233:
                flag2 = false;
                try
                {
                    flag2 = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Nashod FROM Orders where ID= " + newValue + " "));
                }
                catch
                {
                    flag2 = false;
                }
                if (flag2)
                {
                    text = "دستگاه {نام دستگاه} با کد سفارش {کد سفارش} قابل تعمیر نیست\r\n**{نام تعمیرگاه}**";
                }
                try
                {
                    string[] senderNumbers = new string[] { from };
                    string[] to = new string[] { str5 };
                    text = text.Replace("{کد سفارش}", newValue).Replace("{نام تعمیرگاه}", str12).Replace("{هزینه تعمیر}", str3 + " ریال").Replace("{نام دستگاه}", str6).Replace("{گروه دستگاه}", str7);
                    string[] messageBodies = new string[] { text };
                    DateTime now = DateTime.Now;
                    string[] sendDate = new string[] { System.Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                    long[] numArray = new long[0];
                    if (password == "parsgreensms")
                    {
                        SendSMS dsms = new SendSMS();
                        int success = 0;
                        string[] retStr = null;
                        int num2 = 20;
                        try
                        {
                            num2 = dsms.SendGroupSMS(signature, from, to, text, false, string.Empty, ref success, ref retStr);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch (Exception exception)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception.Message + "خطا در برقراری ارتباط با وب سرویس");
                        }
                        if (num2.ToString() == "-1")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -امضا معتبر نیست");
                        }
                        if (num2.ToString() == "0")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -ارسال نشد");
                        }
                        if (num2.ToString() == "2")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -پیامک معتبر نیست");
                        }
                        if (num2.ToString() == "3")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -شماره موبایلی موجود نیست");
                        }
                        if (num2.ToString() == "4")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -فیلتر میباشد");
                        }
                        if (num2.ToString() == "5")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -اپراتور قطع است");
                        }
                        if (num2.ToString() == "6")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -ارسال مجاز نیست");
                        }
                        if (num2.ToString() == "7")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -حساب کاربری شما فعال نیست");
                        }
                        if (num2.ToString() == "8")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -اعتبار کافی موجود نیست");
                        }
                        if (num2.ToString() == "9")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -محدودیت در تعداد درخواست");
                        }
                        if (num2.ToString() == "10")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -محدودیت ارسال روزانه");
                        }
                        if (num2.ToString() == "11")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -شماره پیامک معتبر نیست");
                        }
                        if (num2.ToString() == "12")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -خطا");
                        }
                        if (num2.ToString() == "13")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -حساب کاربری منقضی شده است");
                        }
                        if (num2.ToString() == "14")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -باید به پنل لاگین کرد");
                        }
                        if (num2.ToString() == "1")
                        {
                            MessageBox.Show("پیامک با موفقیت ارسال شد");
                        }
                    }
                    else
                    {
                        v2 v = new v2();
                        string str13 = v.SendSMS(signature, password, senderNumbers, to, messageBodies, sendDate, null, null)[0];
                        double num3 = 0.0;
                        try
                        {
                            num3 = System.Convert.ToDouble(str13);
                        }
                        catch
                        {
                        }
                        if (num3 > 100.0)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("پیامک با موفقیت ارسال شد");
                        }
                        this.Cursor = Cursors.Arrow;
                        switch (str13)
                        {
                            case "1":
                                MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست");
                                break;

                            case "6":
                                MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست و یا نام کاربری غیر فعال است");
                                break;

                            case "5":
                                MessageBox.Show("خطا در ارسال پیامک-امکان گرفتن پیام جدید وجود ندارد");
                                break;

                            case "2":
                                MessageBox.Show("خطا در ارسال پیامک-آرایه ها خالی است");
                                break;

                            case "3":
                                MessageBox.Show("خطا در ارسال پیامک-طول آرایه بیشتر از 100 می باشد");
                                break;

                            case "4":
                                MessageBox.Show("خطا در ارسال پیامک-طول آرایه ها با یکدیگر تطابق ندارد");
                                break;

                            case "7":
                                MessageBox.Show("خطا در ارسال پیامک-امکان دسترسی به خط مورد نظر وجود ندارد");
                                break;

                            case "8":
                                MessageBox.Show("خطا در ارسال پیامک-شماره مشتری نامعتبر است");
                                break;

                            case "9":
                                MessageBox.Show("خطا در ارسال پیامک-لطفا حساب خود را شارژ نمایید");
                                break;

                            case "10":
                                MessageBox.Show("خطای نامشخص در ارسال پیامک");
                                break;

                            case "20":
                                MessageBox.Show("خطا در ارسال پیامک-شماره مشتری فیلتر است");
                                break;

                            case "21":
                                MessageBox.Show("خطا در ارسال پیامک-ارتباط با سرویس دهنده قطع می باشد");
                                break;
                        }
                    }
                    return;
                }
                catch (Exception exception2)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception2.Message + "\r\nخطا در برقراری ارتباط با وب سرویس ارسال پیامک-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                    return;
                }
            Label_0746:
                this.Cursor = Cursors.Arrow;
                MessageBox.Show("وب سرویس فعال نیست-برای فعال سازی وب سرویس به قسمت تنظیمات وب سرویس مراجعه کنید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطای غیرمنتظره3456412347");
            }
        }

        private void btn_sbtsms_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                string str = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[1].Value);
                string newValue = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[0].Value);
                string str3 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + str + "'");
                string str4 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[3].Value);
                string str5 = this.class2_0.method_5("SELECT Settype FROM Orders where id= N'" + newValue + "'");
                bool flag = false;
                string from = "";
                string signature = "";
                string password = "";
                string text = "";
                string str10 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                try
                {
                    flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                }
                catch
                {
                    flag = false;
                }
                if (!flag)
                {
                    goto Label_0682;
                }
                from = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                signature = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                password = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                text = this.class2_0.method_5("SELECT Longtext1 FROM ZTabel1 where ID = 1");
                if (password == "parsgreensms")
                {
                    try
                    {
                        Dns.GetHostEntry("www.parsgreen.com");
                        goto Label_01C2;
                    }
                    catch
                    {
                        MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                        return;
                    }
                }
                try
                {
                    Dns.GetHostEntry("www.parsasms.com");
                }
                catch
                {
                    MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                    return;
                }
            Label_01C2:
                try
                {
                    string[] senderNumbers = new string[] { from };
                    string[] to = new string[] { str3 };
                    text = text.Replace("{کد سفارش}", newValue).Replace("{نام تعمیرگاه}", str10).Replace("{نام دستگاه}", str4).Replace("{گروه دستگاه}", str5);
                    string[] messageBodies = new string[] { text };
                    DateTime now = DateTime.Now;
                    string[] sendDate = new string[] { System.Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                    long[] numArray = new long[0];
                    if (password == "parsgreensms")
                    {
                        SendSMS dsms = new SendSMS();
                        int success = 0;
                        string[] retStr = null;
                        int num2 = 20;
                        try
                        {
                            num2 = dsms.SendGroupSMS(signature, from, to, text, false, string.Empty, ref success, ref retStr);
                            this.Cursor = Cursors.Arrow;
                        }
                        catch (Exception exception)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception.Message + "خطا در برقراری ارتباط با وب سرویس");
                        }
                        if (num2.ToString() == "-1")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -امضا معتبر نیست");
                        }
                        if (num2.ToString() == "0")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -ارسال نشد");
                        }
                        if (num2.ToString() == "2")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -پیامک معتبر نیست");
                        }
                        if (num2.ToString() == "3")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -شماره موبایلی موجود نیست");
                        }
                        if (num2.ToString() == "4")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -فیلتر میباشد");
                        }
                        if (num2.ToString() == "5")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -اپراتور قطع است");
                        }
                        if (num2.ToString() == "6")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -ارسال مجاز نیست");
                        }
                        if (num2.ToString() == "7")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -حساب کاربری شما فعال نیست");
                        }
                        if (num2.ToString() == "8")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -اعتبار کافی موجود نیست");
                        }
                        if (num2.ToString() == "9")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -محدودیت در تعداد درخواست");
                        }
                        if (num2.ToString() == "10")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -محدودیت ارسال روزانه");
                        }
                        if (num2.ToString() == "11")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -شماره پیامک معتبر نیست");
                        }
                        if (num2.ToString() == "12")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -خطا");
                        }
                        if (num2.ToString() == "13")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -حساب کاربری منقضی شده است");
                        }
                        if (num2.ToString() == "14")
                        {
                            MessageBox.Show("خطا در ارسال پیامک -باید به پنل لاگین کرد");
                        }
                        if (num2.ToString() == "1")
                        {
                            MessageBox.Show("پیامک با موفقیت ارسال شد");
                        }
                    }
                    else
                    {
                        v2 v = new v2();
                        string str11 = v.SendSMS(signature, password, senderNumbers, to, messageBodies, sendDate, null, null)[0];
                        double num3 = 0.0;
                        try
                        {
                            num3 = System.Convert.ToDouble(str11);
                        }
                        catch
                        {
                        }
                        if (num3 > 100.0)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("پیامک با موفقیت ارسال شد");
                        }
                        this.Cursor = Cursors.Arrow;
                        switch (str11)
                        {
                            case "1":
                                MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست");
                                break;

                            case "6":
                                MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست و یا نام کاربری غیر فعال است");
                                break;

                            case "5":
                                MessageBox.Show("خطا در ارسال پیامک-امکان گرفتن پیام جدید وجود ندارد");
                                break;

                            case "2":
                                MessageBox.Show("خطا در ارسال پیامک-آرایه ها خالی است");
                                break;

                            case "3":
                                MessageBox.Show("خطا در ارسال پیامک-طول آرایه بیشتر از 100 می باشد");
                                break;

                            case "4":
                                MessageBox.Show("خطا در ارسال پیامک-طول آرایه ها با یکدیگر تطابق ندارد");
                                break;

                            case "7":
                                MessageBox.Show("خطا در ارسال پیامک-امکان دسترسی به خط مورد نظر وجود ندارد");
                                break;

                            case "8":
                                MessageBox.Show("خطا در ارسال پیامک-شماره مشتری نامعتبر است");
                                break;

                            case "9":
                                MessageBox.Show("خطا در ارسال پیامک-لطفا حساب خود را شارژ نمایید");
                                break;

                            case "10":
                                MessageBox.Show("خطای نامشخص در ارسال پیامک");
                                break;

                            case "20":
                                MessageBox.Show("خطا در ارسال پیامک-شماره مشتری فیلتر است");
                                break;

                            case "21":
                                MessageBox.Show("خطا در ارسال پیامک-ارتباط با سرویس دهنده قطع می باشد");
                                break;
                        }
                    }
                    return;
                }
                catch (Exception exception2)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception2.Message + "\r\nخطا در برقراری ارتباط با وب سرویس ارسال پیامک-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                    return;
                }
            Label_0682:
                this.Cursor = Cursors.Arrow;
                MessageBox.Show("وب سرویس فعال نیست-برای فعال سازی وب سرویس به قسمت تنظیمات وب سرویس مراجعه کنید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطای غیرمنتظره345641237");
            }
        }

        private void btn_SodoorFak_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.Cursor = Cursors.WaitCursor;
                index = this.RidWmqQhaZ.SelectedRows[0].Index;
                try
                {
                    this.string_2 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    string str = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[8].Value);
                    if ((str == "0") | (str == ""))
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show("فاکتور سفارشاتی را می توانید مشاهده و چاپ نمایید که ثبت تعمیر شده باشند", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        string str2 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[1].Value);
                        string str3 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[0].Value);
                        if (this.rdb_A4rasmi.Checked)
                        {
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
                        string str4 = this.RidWmqQhaZ.CurrentRow.Cells[10].Value.ToString();
                        string str5 = this.RidWmqQhaZ.CurrentRow.Cells[0x19].Value.ToString();
                        string str6 = this.RidWmqQhaZ.CurrentRow.Cells[0x12].Value.ToString();
                        double num4 = System.Convert.ToDouble(str4) - System.Convert.ToDouble(str5);
                        double num5 = num4 - System.Convert.ToDouble(str6);
                        string str7 = this.c15d(num4.ToString()) + " ریال";
                        string str8 = this.c15d(num5.ToString()) + " ریال";
                        if (this.rdb_A4rasmi.Checked)
                        {
                            this.stiReport_2.Dispose();
                            this.stiReport_2.Load(Application.StartupPath + @"\TestRprfak.mrt");
                            (this.stiReport_2.GetComponentByName("Text32") as StiText).Text = this.string_3;
                            (this.stiReport_2.GetComponentByName("Text35") as StiText).Text = str7;
                            (this.stiReport_2.GetComponentByName("Text55") as StiText).Text = str8;
                            this.stiReport_2.RegData(this.databaseDataSet_0.Shop);
                            this.stiReport_2.Show();
                        }
                        if (this.rdb_A6Fak.Checked)
                        {
                            this.stiReport_0.Dispose();
                            this.stiReport_0.Load(Application.StartupPath + @"\Rpfaktora6.mrt");
                            (this.stiReport_0.GetComponentByName("Text32") as StiText).Text = this.string_3;
                            this.stiReport_0.RegData(this.databaseDataSet_0.Shop);
                            this.stiReport_0.Show();
                        }
                        if (this.rdb_A5Fak.Checked)
                        {
                            this.stiReport_1.Dispose();
                            this.stiReport_1.Load(Application.StartupPath + @"\Repairfak.mrt");
                            (this.stiReport_1.GetComponentByName("Text32") as StiText).Text = this.string_3;
                            this.stiReport_1.RegData(this.databaseDataSet_0.Shop);
                            this.stiReport_1.Show();
                        }
                        this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                        this.searchclass();
                        this.Cursor = Cursors.Arrow;
                    }
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.RidWmqQhaZ.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void btn_TotalInfo_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                index = this.RidWmqQhaZ.SelectedRows[0].Index;
                try
                {
                    string str = this.class2_0.method_5("SELECT txt_124 FROM Orders where ID= " + this.RidWmqQhaZ.CurrentRow.Cells[0].Value + " ");
                    if (str == "")
                    {
                        str = "عملیاتی برای تعمیر دستگاه صورت نگرفته و یا توسط تعمیرکار ثبت نشده است";
                    }
                    string str2 = this.class2_0.method_5("SELECT TPhone FROM Customers where ID = " + this.RidWmqQhaZ.CurrentRow.Cells[1].Value + " ");
                    string str3 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[8].Value);
                    if ((str3 == "") | (str3 == null))
                    {
                        str3 = "0";
                    }
                    if (System.Convert.ToInt32(str3) <= 0)
                    {
                        string str4 = "";
                        if (System.Convert.ToBoolean(this.RidWmqQhaZ.CurrentRow.Cells[0x10].Value))
                        {
                            this.string_0 = "این سفارش به مشتری تحویل داده شده است";
                        }
                        else
                        {
                            this.string_0 = "این سفارش به مشتری تحویل داده نشده است";
                        }
                        object obj4 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                        object obj5 = this.RidWmqQhaZ.CurrentRow.Cells[2].Value;
                        string str5 = str4;
                        object obj6 = this.RidWmqQhaZ.CurrentRow.Cells[9].Value;
                        object obj7 = this.RidWmqQhaZ.CurrentRow.Cells[0].Value;
                        object obj8 = this.RidWmqQhaZ.CurrentRow.Cells[3].Value;
                        object obj9 = this.RidWmqQhaZ.CurrentRow.Cells[5].Value;
                        object obj10 = this.RidWmqQhaZ.CurrentRow.Cells[12].Value;
                        object obj11 = this.RidWmqQhaZ.CurrentRow.Cells[11].Value;
                        object obj12 = this.RidWmqQhaZ.CurrentRow.Cells[4].Value;
                        object obj13 = this.RidWmqQhaZ.CurrentRow.Cells[6].Value;
                        object obj14 = this.RidWmqQhaZ.CurrentRow.Cells[7].Value;
                        object obj15 = this.RidWmqQhaZ.CurrentRow.Cells[10].Value;
                        object obj16 = this.RidWmqQhaZ.CurrentRow.Cells[15].Value;
                        object obj17 = this.RidWmqQhaZ.CurrentRow.Cells[13].Value;
                        object obj18 = this.RidWmqQhaZ.CurrentRow.Cells[14].Value;
                        string str6 = this.string_0;
                        object obj19 = this.RidWmqQhaZ.CurrentRow.Cells[0x12].Value;
                        object obj20 = this.RidWmqQhaZ.CurrentRow.Cells[20].Value;
                        object obj21 = this.RidWmqQhaZ.CurrentRow.Cells[0x15].Value;
                        object obj22 = this.RidWmqQhaZ.CurrentRow.Cells[0x11].Value;
                        object obj23 = this.RidWmqQhaZ.CurrentRow.Cells[0x13].Value;
                        object obj24 = this.RidWmqQhaZ.CurrentRow.Cells[0x16].Value;
                        object obj25 = this.RidWmqQhaZ.CurrentRow.Cells[8].Value;
                        object obj26 = this.RidWmqQhaZ.CurrentRow.Cells[0x18].Value;
                        bool flag = false;
                        try
                        {
                            flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT chk_11 FROM Orders where ID = " + obj7 + " "));
                        }
                        catch
                        {
                        }
                        Frm_EditTotalOrderinfo1 orderinfo = new Frm_EditTotalOrderinfo1 {
                            DataCtmName = obj5.ToString(),
                            Datactmphone = str2,
                            DataRprmanName = str5,
                            DataComponent = obj6.ToString(),
                            DataId = obj7.ToString(),
                            DataMobtype = obj8.ToString(),
                            DataMobSerial = obj9.ToString(),
                            DataDate = obj10.ToString(),
                            DataTime = obj11.ToString(),
                            DataProblem = obj12.ToString(),
                            DataAccessories = obj13.ToString(),
                            DataServices = obj14.ToString(),
                            DataCost = obj15.ToString(),
                            DataDescription = obj16.ToString(),
                            DataRprDate = obj17.ToString(),
                            DataDeliveryDate = obj18.ToString(),
                            DataDelivery = str6,
                            Datapishpar = obj19.ToString(),
                            Datahazine = obj20.ToString(),
                            Dataccost = obj21.ToString(),
                            dataplace = obj22.ToString(),
                            Databarcode = obj23.ToString(),
                            String_0 = obj4.ToString(),
                            datasettype1 = obj26.ToString(),
                            Datadatetahvilmoved = obj24.ToString(),
                            Dataamaliyat = str.ToString(),
                            DataElamhazineh = flag,
                            String_1 = obj25.ToString()
                        };
                        orderinfo.ShowDialog();
                        this.Cursor = Cursors.WaitCursor;
                        this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                        this.searchclass();
                        this.Cursor = Cursors.Arrow;
                    }
                    else
                    {
                        string str7 = this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID=" + str3 + " ");
                        if (System.Convert.ToBoolean(this.RidWmqQhaZ.CurrentRow.Cells[0x10].Value))
                        {
                            this.string_0 = "این سفارش به مشتری تحویل داده شده است";
                        }
                        else
                        {
                            this.string_0 = "این سفارش به مشتری تحویل داده نشده است";
                        }
                        object obj27 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                        object obj28 = this.RidWmqQhaZ.CurrentRow.Cells[2].Value;
                        string str8 = str7;
                        object obj29 = this.RidWmqQhaZ.CurrentRow.Cells[9].Value;
                        object obj30 = this.RidWmqQhaZ.CurrentRow.Cells[0].Value;
                        object obj31 = this.RidWmqQhaZ.CurrentRow.Cells[3].Value;
                        object obj32 = this.RidWmqQhaZ.CurrentRow.Cells[5].Value;
                        object obj33 = this.RidWmqQhaZ.CurrentRow.Cells[12].Value;
                        object obj34 = this.RidWmqQhaZ.CurrentRow.Cells[11].Value;
                        object obj35 = this.RidWmqQhaZ.CurrentRow.Cells[4].Value;
                        object obj36 = this.RidWmqQhaZ.CurrentRow.Cells[6].Value;
                        object obj37 = this.RidWmqQhaZ.CurrentRow.Cells[7].Value;
                        object obj38 = this.RidWmqQhaZ.CurrentRow.Cells[10].Value;
                        object obj39 = this.RidWmqQhaZ.CurrentRow.Cells[15].Value;
                        object obj40 = this.RidWmqQhaZ.CurrentRow.Cells[13].Value;
                        object obj41 = this.RidWmqQhaZ.CurrentRow.Cells[14].Value;
                        string str9 = this.string_0;
                        object obj42 = this.RidWmqQhaZ.CurrentRow.Cells[0x12].Value;
                        object obj43 = this.RidWmqQhaZ.CurrentRow.Cells[20].Value;
                        object obj44 = this.RidWmqQhaZ.CurrentRow.Cells[0x15].Value;
                        object obj45 = this.RidWmqQhaZ.CurrentRow.Cells[0x11].Value;
                        object obj46 = this.RidWmqQhaZ.CurrentRow.Cells[0x13].Value;
                        object obj47 = this.RidWmqQhaZ.CurrentRow.Cells[0x16].Value;
                        object obj48 = this.RidWmqQhaZ.CurrentRow.Cells[8].Value;
                        object obj49 = this.RidWmqQhaZ.CurrentRow.Cells[0x18].Value;
                        bool flag2 = false;
                        try
                        {
                            flag2 = System.Convert.ToBoolean(this.class2_0.method_5("SELECT chk_11 FROM Orders where ID = " + obj30 + " "));
                        }
                        catch
                        {
                        }
                        Frm_EditTotalOrderinfo1 orderinfo3 = new Frm_EditTotalOrderinfo1 {
                            DataCtmName = obj28.ToString(),
                            Datactmphone = str2,
                            DataRprmanName = str8,
                            DataComponent = obj29.ToString(),
                            DataId = obj30.ToString(),
                            DataMobtype = obj31.ToString(),
                            DataMobSerial = obj32.ToString(),
                            DataDate = obj33.ToString(),
                            DataTime = obj34.ToString(),
                            DataProblem = obj35.ToString(),
                            DataAccessories = obj36.ToString(),
                            DataServices = obj37.ToString(),
                            DataCost = obj38.ToString(),
                            DataDescription = obj39.ToString(),
                            DataRprDate = obj40.ToString(),
                            DataDeliveryDate = obj41.ToString(),
                            DataDelivery = str9,
                            Datapishpar = obj42.ToString(),
                            Datahazine = obj43.ToString(),
                            Dataccost = obj44.ToString(),
                            dataplace = obj45.ToString(),
                            Databarcode = obj46.ToString(),
                            String_0 = obj27.ToString(),
                            datasettype1 = obj49.ToString(),
                            Datadatetahvilmoved = obj47.ToString(),
                            Dataamaliyat = str.ToString(),
                            DataElamhazineh = flag2,
                            String_1 = obj48.ToString()
                        };
                        orderinfo3.ShowDialog();
                        this.Cursor = Cursors.WaitCursor;
                        this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                        this.searchclass();
                        this.Cursor = Cursors.Arrow;
                    }
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.RidWmqQhaZ.Rows[index].Cells[0].Selected = true;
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

        private void cmb_gurantee_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void cmb_search_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.searchclass();
            this.txt_search.Focus();
            this.txt_search.SelectAll();
        }

        private void cmb_year_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.searchclass();
        }

        public static double ConvertDatetimeToUnixTimeStamp(DateTime date, [Optional, DefaultParameterValue(0)] int Time_Zone)
        {
            TimeSpan span = (TimeSpan) (date - dateTime_0);
            return (Math.Floor(span.TotalSeconds) - (Time_Zone * 0xe10));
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

        private void Frm_SearchOrder1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchOrder1_Load(object sender, EventArgs e)
        {
            this.monitorTableAdapter_0.Fill(this.databaseDataSet_0.Monitor);
            this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
            this.RidWmqQhaZ.Columns[0].DisplayIndex = Class4.int_0;
            this.RidWmqQhaZ.Columns[1].DisplayIndex = Class4.int_1;
            this.RidWmqQhaZ.Columns[2].DisplayIndex = Class4.int_2;
            this.RidWmqQhaZ.Columns[3].DisplayIndex = Class4.int_3;
            this.RidWmqQhaZ.Columns[4].DisplayIndex = Class4.int_4;
            this.RidWmqQhaZ.Columns[5].DisplayIndex = Class4.int_5;
            this.RidWmqQhaZ.Columns[6].DisplayIndex = Class4.int_6;
            this.RidWmqQhaZ.Columns[7].DisplayIndex = Class4.int_7;
            this.RidWmqQhaZ.Columns[8].DisplayIndex = Class4.int_8;
            this.RidWmqQhaZ.Columns[9].DisplayIndex = Class4.int_9;
            this.RidWmqQhaZ.Columns[10].DisplayIndex = Class4.int_10;
            this.RidWmqQhaZ.Columns[11].DisplayIndex = Class4.int_11;
            this.RidWmqQhaZ.Columns[12].DisplayIndex = Class4.int_12;
            this.RidWmqQhaZ.Columns[13].DisplayIndex = Class4.int_13;
            this.RidWmqQhaZ.Columns[14].DisplayIndex = Class4.int_14;
            this.RidWmqQhaZ.Columns[15].DisplayIndex = Class4.int_15;
            this.RidWmqQhaZ.Columns[0x10].DisplayIndex = Class4.qihrhGdcHn;
            this.RidWmqQhaZ.Columns[0x11].DisplayIndex = Class4.int_16;
            this.RidWmqQhaZ.Columns[0x12].DisplayIndex = Class4.int_17;
            this.RidWmqQhaZ.Columns[0x13].DisplayIndex = Class4.int_18;
            this.RidWmqQhaZ.Columns[20].DisplayIndex = Class4.int_19;
            this.RidWmqQhaZ.Columns[0x15].DisplayIndex = Class4.VqQrwaIlAP;
            this.RidWmqQhaZ.Columns[0x16].DisplayIndex = Class4.int_20;
            this.RidWmqQhaZ.Columns[0x17].DisplayIndex = Class4.int_21;
            this.RidWmqQhaZ.Columns[0x18].DisplayIndex = Class4.int_22;
            this.RidWmqQhaZ.Columns[0x1a].DisplayIndex = Class4.int_23;
            this.RidWmqQhaZ.Columns[0].DisplayIndex = Class4.int_0;
            this.RidWmqQhaZ.Columns[1].DisplayIndex = Class4.int_1;
            this.RidWmqQhaZ.Columns[2].DisplayIndex = Class4.int_2;
            this.RidWmqQhaZ.Columns[3].DisplayIndex = Class4.int_3;
            this.RidWmqQhaZ.Columns[4].DisplayIndex = Class4.int_4;
            this.RidWmqQhaZ.Columns[5].DisplayIndex = Class4.int_5;
            this.RidWmqQhaZ.Columns[6].DisplayIndex = Class4.int_6;
            this.RidWmqQhaZ.Columns[7].DisplayIndex = Class4.int_7;
            this.RidWmqQhaZ.Columns[8].DisplayIndex = Class4.int_8;
            this.RidWmqQhaZ.Columns[9].DisplayIndex = Class4.int_9;
            this.RidWmqQhaZ.Columns[10].DisplayIndex = Class4.int_10;
            this.RidWmqQhaZ.Columns[11].DisplayIndex = Class4.int_11;
            this.RidWmqQhaZ.Columns[12].DisplayIndex = Class4.int_12;
            this.RidWmqQhaZ.Columns[13].DisplayIndex = Class4.int_13;
            this.RidWmqQhaZ.Columns[14].DisplayIndex = Class4.int_14;
            this.RidWmqQhaZ.Columns[15].DisplayIndex = Class4.int_15;
            this.RidWmqQhaZ.Columns[0x10].DisplayIndex = Class4.qihrhGdcHn;
            this.RidWmqQhaZ.Columns[0x11].DisplayIndex = Class4.int_16;
            this.RidWmqQhaZ.Columns[0x12].DisplayIndex = Class4.int_17;
            this.RidWmqQhaZ.Columns[0x13].DisplayIndex = Class4.int_18;
            this.RidWmqQhaZ.Columns[20].DisplayIndex = Class4.int_19;
            this.RidWmqQhaZ.Columns[0x15].DisplayIndex = Class4.VqQrwaIlAP;
            this.RidWmqQhaZ.Columns[0x16].DisplayIndex = Class4.int_20;
            this.RidWmqQhaZ.Columns[0x17].DisplayIndex = Class4.int_21;
            this.RidWmqQhaZ.Columns[0x18].DisplayIndex = Class4.int_22;
            this.RidWmqQhaZ.Columns[0x1a].DisplayIndex = Class4.int_23;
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
            this.string_3 = str3;
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void Frm_SearchOrder1_MouseWheel(object sender, MouseEventArgs e)
        {
            this.RidWmqQhaZ.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchOrder1));
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            this.groupBox1 = new GroupBox();
            this.radButton2 = new RadButton();
            this.radButton1 = new RadButton();
            this.cmb_gurantee = new ComboBox();
            this.label2 = new Label();
            this.cmb_Model = new ComboBox();
            this.label9 = new Label();
            this.groupBox3 = new GroupBox();
            this.rdb_AllD = new RadioButton();
            this.rdb_NotDelivery = new RadioButton();
            this.rdb_Deliveried = new RadioButton();
            this.groupBox2 = new GroupBox();
            this.rdb_nashod = new RadioButton();
            this.rdb_AllR = new RadioButton();
            this.rdb_repaired = new RadioButton();
            this.rdb_Notrepair = new RadioButton();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.RidWmqQhaZ = new DataGridView();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.TotalCost = new DataGridViewTextBoxColumn();
            this.Delivered = new DataGridViewCheckBoxColumn();
            this.Place_1 = new DataGridViewTextBoxColumn();
            this.Bestankaramount = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.Servicecost = new DataGridViewTextBoxColumn();
            this.RCcost = new DataGridViewTextBoxColumn();
            this.Richtext1 = new DataGridViewTextBoxColumn();
            this.Nashod = new DataGridViewCheckBoxColumn();
            this.Settype = new DataGridViewTextBoxColumn();
            this.Takhfif = new DataGridViewTextBoxColumn();
            this.chk_11 = new DataGridViewCheckBoxColumn();
            this.guarantycom = new DataGridViewTextBoxColumn();
            this.Repaired = new DataGridViewCheckBoxColumn();
            this.grp_Orders = new GroupBox();
            this.txt_search = new TextBox();
            this.cmb_search = new ComboBox();
            this.label4 = new Label();
            this.cmb_year = new ComboBox();
            this.label3 = new Label();
            this.btn_Delete = new RadButton();
            this.btn_TotalInfo = new RadButton();
            this.btn_Resid = new RadButton();
            this.stiReport_0 = new StiReport();
            this.groupBox4 = new GroupBox();
            this.radioButton_0 = new RadioButton();
            this.rdba5 = new RadioButton();
            this.rdba6 = new RadioButton();
            this.rdb_A4rasmi = new RadioButton();
            this.groupBox5 = new GroupBox();
            this.groupBox6 = new GroupBox();
            this.groupBox7 = new GroupBox();
            this.btn_sbtrepair = new RadButton();
            this.btn_groupsend = new RadButton();
            this.btn_ownsms = new RadButton();
            this.btn_sbtsms = new RadButton();
            this.lbl_Wait = new Label();
            this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.lbl_workedasli = new RichTextBox();
            this.lbl_worked = new LabelX();
            this.stiReport_1 = new StiReport();
            this.stiReport_2 = new StiReport();
            this.n_hesabdataDataSet_0 = new TakHesab.n_hesabdataDataSet();
            this.n_hesabdataDataSet = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.groupBox8 = new GroupBox();
            this.groupBox9 = new GroupBox();
            this.rdb_A5Fak = new RadioButton();
            this.rdb_A6Fak = new RadioButton();
            this.btn_SodoorFak = new RadButton();
            this.stiReport_3 = new StiReport();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.khadamatTableAdapter_0 = new khadamatTableAdapter();
            this.stiReport_4 = new StiReport();
            this.stiReport_5 = new StiReport();
            this.dgv_TotalOrder_1 = new StiReportDataSource("dgv_TotalOrder", this.RidWmqQhaZ);
            this.ordersBindingSource = new StiReportDataSource("ordersBindingSource", this.bindingSource_0);
            this.dgv_TotalOrder_2 = new StiReportDataSource("dgv_TotalOrder", this.RidWmqQhaZ);
            this.stiReport_6 = new StiReport();
            this.stiReport_7 = new StiReport();
            this.stiReport_8 = new StiReport();
            this.dgv_comused = new DataGridView();
            this.stiReport_9 = new StiReport();
            this.stiReport_10 = new StiReport();
            this.stiReport_11 = new StiReport();
            this.stiReport_12 = new StiReport();
            this.stiReport_13 = new StiReport();
            this.stiReport_14 = new StiReport();
            this.stiReport_15 = new StiReport();
            this.stiReport_16 = new StiReport();
            this.stiReport_17 = new StiReport();
            this.pic_close = new PictureBox();
            this.pictureBox4 = new PictureBox();
            this.pictureBox2 = new PictureBox();
            this.pictureBox1 = new PictureBox();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idcomDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idorderDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.quantity1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.sumpriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idrprmanDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairmanIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.componentDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairedDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.deliveredDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_14 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_15 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_16 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_17 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_18 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.DatabaseDataSet_19 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_20 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_21 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_22 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_23 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_24 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_25 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_26 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.monitorTableAdapter_0 = new MonitorTableAdapter();
            this.radButton3 = new RadButton();
            this.groupBox1.SuspendLayout();
            this.radButton2.BeginInit();
            this.radButton1.BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((ISupportInitialize) this.RidWmqQhaZ).BeginInit();
            this.grp_Orders.SuspendLayout();
            this.btn_Delete.BeginInit();
            this.btn_TotalInfo.BeginInit();
            this.btn_Resid.BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.btn_sbtrepair.BeginInit();
            this.btn_groupsend.BeginInit();
            this.btn_ownsms.BeginInit();
            this.btn_sbtsms.BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            this.groupBox8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.btn_SodoorFak.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.dgv_comused).BeginInit();
            ((ISupportInitialize) this.pic_close).BeginInit();
            ((ISupportInitialize) this.pictureBox4).BeginInit();
            ((ISupportInitialize) this.pictureBox2).BeginInit();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.radButton3.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.radButton3);
            this.groupBox1.Controls.Add(this.pictureBox2);
            this.groupBox1.Controls.Add(this.pictureBox1);
            this.groupBox1.Controls.Add(this.radButton2);
            this.groupBox1.Controls.Add(this.radButton1);
            this.groupBox1.Controls.Add(this.cmb_gurantee);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cmb_Model);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(6, 0x1b);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2bd, 0xa8);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "محدوده جستجو";
            this.radButton2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Font = new Font("B Yekan", 9.5f);
            this.radButton2.Location = new Point(170, 0x88);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x90, 0x1b);
            this.radButton2.TabIndex = 0x35;
            this.radButton2.Text = "گزارش با اطلاعات کامل";
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Yekan", 9.5f);
            this.radButton1.Location = new Point(170, 0x69);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x90, 0x1b);
            this.radButton1.TabIndex = 0x34;
            this.radButton1.Text = "گزارش مختصر";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.cmb_gurantee.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_gurantee.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_gurantee.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_gurantee.FormattingEnabled = true;
            this.cmb_gurantee.Location = new Point(0x1a, 0x47);
            this.cmb_gurantee.Name = "cmb_gurantee";
            this.cmb_gurantee.Size = new Size(0x90, 0x1d);
            this.cmb_gurantee.TabIndex = 0x18;
            this.cmb_gurantee.SelectedIndexChanged += new EventHandler(this.cmb_gurantee_SelectedIndexChanged);
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xad, 0x4a);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x99, 0x19);
            this.label2.TabIndex = 0x19;
            this.label2.Text = "فیلتر بر اساس شرکت گارانتی:";
            this.cmb_Model.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x1a, 0x20);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0x90, 0x1d);
            this.cmb_Model.TabIndex = 0x16;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0xae, 0x24);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x6a, 0x19);
            this.label9.TabIndex = 0x17;
            this.label9.Text = "فیلتر بر اساس گروه:";
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.BackColor = SystemColors.Control;
            this.groupBox3.Controls.Add(this.rdb_AllD);
            this.groupBox3.Controls.Add(this.rdb_NotDelivery);
            this.groupBox3.Controls.Add(this.rdb_Deliveried);
            this.groupBox3.Location = new Point(0x14f, 0x4f);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x167, 0x2d);
            this.groupBox3.TabIndex = 0x12;
            this.groupBox3.TabStop = false;
            this.rdb_AllD.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_AllD.AutoCheck = false;
            this.rdb_AllD.AutoSize = true;
            this.rdb_AllD.Checked = true;
            this.rdb_AllD.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_AllD.ForeColor = Color.Black;
            this.rdb_AllD.Location = new Point(0x12f, 15);
            this.rdb_AllD.Name = "rdb_AllD";
            this.rdb_AllD.Size = new Size(0x2e, 0x19);
            this.rdb_AllD.TabIndex = 10;
            this.rdb_AllD.TabStop = true;
            this.rdb_AllD.Text = "همه";
            this.rdb_AllD.UseVisualStyleBackColor = true;
            this.rdb_AllD.Click += new EventHandler(this.rdb_AllD_Click);
            this.rdb_NotDelivery.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_NotDelivery.AutoCheck = false;
            this.rdb_NotDelivery.AutoSize = true;
            this.rdb_NotDelivery.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_NotDelivery.ForeColor = Color.Black;
            this.rdb_NotDelivery.Location = new Point(0x6a, 15);
            this.rdb_NotDelivery.Name = "rdb_NotDelivery";
            this.rdb_NotDelivery.Size = new Size(0x57, 0x19);
            this.rdb_NotDelivery.TabIndex = 12;
            this.rdb_NotDelivery.TabStop = true;
            this.rdb_NotDelivery.Text = "تحویل نشده";
            this.rdb_NotDelivery.UseVisualStyleBackColor = true;
            this.rdb_NotDelivery.Click += new EventHandler(this.rdb_NotDelivery_Click);
            this.rdb_Deliveried.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Deliveried.AutoCheck = false;
            this.rdb_Deliveried.AutoSize = true;
            this.rdb_Deliveried.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Deliveried.ForeColor = Color.Black;
            this.rdb_Deliveried.Location = new Point(0xcd, 15);
            this.rdb_Deliveried.Name = "rdb_Deliveried";
            this.rdb_Deliveried.Size = new Size(0x53, 0x19);
            this.rdb_Deliveried.TabIndex = 11;
            this.rdb_Deliveried.TabStop = true;
            this.rdb_Deliveried.Text = "تحویل شده";
            this.rdb_Deliveried.UseVisualStyleBackColor = true;
            this.rdb_Deliveried.Click += new EventHandler(this.rdb_Deliveried_Click);
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox2.BackColor = Color.Transparent;
            this.groupBox2.Controls.Add(this.rdb_nashod);
            this.groupBox2.Controls.Add(this.rdb_AllR);
            this.groupBox2.Controls.Add(this.rdb_repaired);
            this.groupBox2.Controls.Add(this.rdb_Notrepair);
            this.groupBox2.Location = new Point(0x14f, 0x19);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x167, 0x2f);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.rdb_nashod.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_nashod.AutoCheck = false;
            this.rdb_nashod.AutoSize = true;
            this.rdb_nashod.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_nashod.ForeColor = Color.DimGray;
            this.rdb_nashod.Location = new Point(5, 15);
            this.rdb_nashod.Name = "rdb_nashod";
            this.rdb_nashod.Size = new Size(0x5d, 0x19);
            this.rdb_nashod.TabIndex = 0x13;
            this.rdb_nashod.Text = "غیرقابل تعمیر";
            this.rdb_nashod.UseVisualStyleBackColor = true;
            this.rdb_nashod.Click += new EventHandler(this.pawWvcTgp6);
            this.rdb_AllR.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_AllR.AutoCheck = false;
            this.rdb_AllR.AutoSize = true;
            this.rdb_AllR.Checked = true;
            this.rdb_AllR.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_AllR.ForeColor = Color.Black;
            this.rdb_AllR.Location = new Point(0x130, 15);
            this.rdb_AllR.Name = "rdb_AllR";
            this.rdb_AllR.Size = new Size(0x2e, 0x19);
            this.rdb_AllR.TabIndex = 7;
            this.rdb_AllR.TabStop = true;
            this.rdb_AllR.Text = "همه";
            this.rdb_AllR.UseVisualStyleBackColor = true;
            this.rdb_AllR.Click += new EventHandler(this.rdb_AllR_Click);
            this.rdb_repaired.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_repaired.AutoCheck = false;
            this.rdb_repaired.AutoSize = true;
            this.rdb_repaired.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_repaired.ForeColor = Color.Blue;
            this.rdb_repaired.Location = new Point(210, 15);
            this.rdb_repaired.Name = "rdb_repaired";
            this.rdb_repaired.Size = new Size(0x4e, 0x19);
            this.rdb_repaired.TabIndex = 8;
            this.rdb_repaired.Text = "تعمیر شده";
            this.rdb_repaired.UseVisualStyleBackColor = true;
            this.rdb_repaired.Click += new EventHandler(this.rdb_repaired_Click);
            this.rdb_Notrepair.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Notrepair.AutoCheck = false;
            this.rdb_Notrepair.AutoSize = true;
            this.rdb_Notrepair.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Notrepair.ForeColor = Color.Red;
            this.rdb_Notrepair.Location = new Point(0x70, 15);
            this.rdb_Notrepair.Name = "rdb_Notrepair";
            this.rdb_Notrepair.Size = new Size(0x52, 0x19);
            this.rdb_Notrepair.TabIndex = 9;
            this.rdb_Notrepair.Text = "تعمیر نشده";
            this.rdb_Notrepair.UseVisualStyleBackColor = true;
            this.rdb_Notrepair.Click += new EventHandler(this.rdb_Notrepair_Click);
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.BorderStyle = BorderStyle.Fixed3D;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x19b, 0x85);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x80, 0x18);
            this.lbl_Number.TabIndex = 12;
            this.lbl_Number.Text = "0";
            this.lbl_Number.Click += new EventHandler(this.lbl_Number_Click);
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0x21f, 0x86);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x98, 0x15);
            this.lbl_Count.TabIndex = 11;
            this.lbl_Count.Text = "تعداد سفارشات جستجو شده:";
            this.RidWmqQhaZ.AllowUserToAddRows = false;
            this.RidWmqQhaZ.AllowUserToDeleteRows = false;
            this.RidWmqQhaZ.AllowUserToResizeColumns = false;
            this.RidWmqQhaZ.AllowUserToResizeRows = false;
            this.RidWmqQhaZ.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.RidWmqQhaZ.AutoGenerateColumns = false;
            this.RidWmqQhaZ.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.LightYellow;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.MenuHighlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.RidWmqQhaZ.ColumnHeadersDefaultCellStyle = style;
            this.RidWmqQhaZ.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.RidWmqQhaZ.Columns.AddRange(new DataGridViewColumn[] { 
                this.iDDataGridViewTextBoxColumn, this.Ctm_ID, this.ctmFullNameDataGridViewTextBoxColumn, this.mobTypeDataGridViewTextBoxColumn, this.problemsDataGridViewTextBoxColumn, this.brdSerialDataGridViewTextBoxColumn, this.accessoriesDataGridViewTextBoxColumn, this.servicesDataGridViewTextBoxColumn, this.repairmanIDDataGridViewTextBoxColumn, this.componentDataGridViewTextBoxColumn, this.TotalCost, this.regTimeDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn, this.repairedDateDataGridViewTextBoxColumn, this.deliveredDateDataGridViewTextBoxColumn, this.descriptionDataGridViewTextBoxColumn,
                this.Delivered, this.Place_1, this.Bestankaramount, this.Barcode, this.Servicecost, this.RCcost, this.Richtext1, this.Nashod, this.Settype, this.Takhfif, this.chk_11, this.guarantycom, this.Repaired
            });
            this.RidWmqQhaZ.Cursor = Cursors.Default;
            this.RidWmqQhaZ.DataSource = this.bindingSource_0;
            this.RidWmqQhaZ.EnableHeadersVisualStyles = false;
            this.RidWmqQhaZ.Location = new Point(7, 0xc9);
            this.RidWmqQhaZ.MultiSelect = false;
            this.RidWmqQhaZ.Name = "dgv_TotalOrder";
            this.RidWmqQhaZ.ReadOnly = true;
            style2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.ForeColor = SystemColors.WindowText;
            style2.SelectionBackColor = Color.FromArgb(0xcc, 0x99, 0xff);
            style2.SelectionForeColor = SystemColors.HighlightText;
            style2.WrapMode = DataGridViewTriState.True;
            this.RidWmqQhaZ.RowHeadersDefaultCellStyle = style2;
            style3.BackColor = Color.Lavender;
            style3.Font = new Font("Tahoma", 9.25f);
            style3.ForeColor = Color.FromArgb(0x37, 0x37, 0x37);
            style3.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style3.SelectionForeColor = Color.Black;
            this.RidWmqQhaZ.RowsDefaultCellStyle = style3;
            this.RidWmqQhaZ.RowTemplate.Height = 0x20;
            this.RidWmqQhaZ.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.RidWmqQhaZ.Size = new Size(0x3e6, 0x120);
            this.RidWmqQhaZ.TabIndex = 13;
            this.RidWmqQhaZ.CellContentClick += new DataGridViewCellEventHandler(this.RidWmqQhaZ_CellContentClick);
            this.RidWmqQhaZ.CellDoubleClick += new DataGridViewCellEventHandler(this.RidWmqQhaZ_CellDoubleClick);
            this.RidWmqQhaZ.CellEnter += new DataGridViewCellEventHandler(this.RidWmqQhaZ_CellEnter);
            this.RidWmqQhaZ.CellFormatting += new DataGridViewCellFormattingEventHandler(this.RidWmqQhaZ_CellFormatting);
            this.RidWmqQhaZ.CellMouseDoubleClick += new DataGridViewCellMouseEventHandler(this.RidWmqQhaZ_CellMouseDoubleClick);
            this.RidWmqQhaZ.ColumnSortModeChanged += new DataGridViewColumnEventHandler(this.RidWmqQhaZ_ColumnSortModeChanged);
            this.RidWmqQhaZ.Sorted += new EventHandler(this.RidWmqQhaZ_Sorted);
            this.RidWmqQhaZ.KeyPress += new KeyPressEventHandler(this.RidWmqQhaZ_KeyPress);
            this.RidWmqQhaZ.MouseEnter += new EventHandler(this.RidWmqQhaZ_MouseEnter);
            this.RidWmqQhaZ.MouseUp += new MouseEventHandler(this.RidWmqQhaZ_MouseUp);
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.HeaderText = "کد مشتری";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.Ctm_ID.Width = 90;
            this.TotalCost.DataPropertyName = "TotalCost";
            this.TotalCost.HeaderText = "هزینه تعمیر";
            this.TotalCost.Name = "TotalCost";
            this.TotalCost.ReadOnly = true;
            this.Delivered.DataPropertyName = "Delivered";
            this.Delivered.HeaderText = "وضعیت تحویل";
            this.Delivered.Name = "Delivered";
            this.Delivered.ReadOnly = true;
            this.Delivered.Width = 0x73;
            this.Place_1.DataPropertyName = "Place_1";
            this.Place_1.HeaderText = "قفسه نگهداری";
            this.Place_1.Name = "Place_1";
            this.Place_1.ReadOnly = true;
            this.Place_1.Width = 0x73;
            this.Bestankaramount.DataPropertyName = "Bestankaramount";
            this.Bestankaramount.HeaderText = "پیش پرداخت";
            this.Bestankaramount.Name = "Bestankaramount";
            this.Bestankaramount.ReadOnly = true;
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.Servicecost.DataPropertyName = "Servicecost";
            this.Servicecost.HeaderText = "هزینه خدمات";
            this.Servicecost.Name = "Servicecost";
            this.Servicecost.ReadOnly = true;
            this.RCcost.DataPropertyName = "RCcost";
            this.RCcost.HeaderText = "اجرت تعمیر و هزینه قطعات";
            this.RCcost.Name = "RCcost";
            this.RCcost.ReadOnly = true;
            this.RCcost.Width = 200;
            this.Richtext1.DataPropertyName = "Richtext1";
            this.Richtext1.HeaderText = "موعد تحویل";
            this.Richtext1.Name = "Richtext1";
            this.Richtext1.ReadOnly = true;
            this.Nashod.DataPropertyName = "Nashod";
            this.Nashod.HeaderText = "غیرقابل تعمیر";
            this.Nashod.Name = "Nashod";
            this.Nashod.ReadOnly = true;
            this.Nashod.Width = 120;
            this.Settype.DataPropertyName = "Settype";
            this.Settype.HeaderText = "گروه دستگاه";
            this.Settype.Name = "Settype";
            this.Settype.ReadOnly = true;
            this.Takhfif.DataPropertyName = "Takhfif";
            this.Takhfif.HeaderText = "تخفیف";
            this.Takhfif.Name = "Takhfif";
            this.Takhfif.ReadOnly = true;
            this.chk_11.DataPropertyName = "chk_11";
            this.chk_11.HeaderText = "اعلام هزینه";
            this.chk_11.Name = "chk_11";
            this.chk_11.ReadOnly = true;
            this.guarantycom.DataPropertyName = "guarantycom";
            this.guarantycom.HeaderText = "گارانتی";
            this.guarantycom.Name = "guarantycom";
            this.guarantycom.ReadOnly = true;
            this.guarantycom.Width = 150;
            this.Repaired.DataPropertyName = "Repaired";
            this.Repaired.HeaderText = "Repaired";
            this.Repaired.Name = "Repaired";
            this.Repaired.ReadOnly = true;
            this.Repaired.Visible = false;
            this.grp_Orders.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grp_Orders.Controls.Add(this.pictureBox4);
            this.grp_Orders.Controls.Add(this.txt_search);
            this.grp_Orders.Controls.Add(this.cmb_search);
            this.grp_Orders.Controls.Add(this.label4);
            this.grp_Orders.Controls.Add(this.cmb_year);
            this.grp_Orders.Controls.Add(this.label3);
            this.grp_Orders.Controls.Add(this.RidWmqQhaZ);
            this.grp_Orders.Controls.Add(this.groupBox1);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(2, 12);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x3fb, 0x1ee);
            this.grp_Orders.TabIndex = 0;
            this.grp_Orders.TabStop = false;
            this.grp_Orders.Text = "شما میتوانید با وارد کردن یکی از اطلاعات زیر جستجو را انجام دهید:";
            this.txt_search.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_search.Location = new Point(0x2c9, 0x68);
            this.txt_search.Name = "txt_search";
            this.txt_search.RightToLeft = RightToLeft.No;
            this.txt_search.Size = new Size(0xd0, 0x1c);
            this.txt_search.TabIndex = 0x1c;
            this.txt_search.TextAlign = HorizontalAlignment.Center;
            this.txt_search.TextChanged += new EventHandler(this.txt_search_TextChanged);
            this.txt_search.KeyPress += new KeyPressEventHandler(this.txt_search_KeyPress);
            this.cmb_search.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_search.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_search.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_search.FormattingEnabled = true;
            this.cmb_search.Items.AddRange(new object[] { "بارکد سفارش", "کد سفارش", "سریال دستگاه", "مدل دستگاه", "نام مشتری", "قطعات مصرفی" });
            this.cmb_search.Location = new Point(0x2c9, 70);
            this.cmb_search.Name = "cmb_search";
            this.cmb_search.Size = new Size(0xd0, 0x1d);
            this.cmb_search.TabIndex = 0x1a;
            this.cmb_search.SelectedIndexChanged += new EventHandler(this.cmb_search_SelectedIndexChanged);
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x394, 0x49);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x62, 0x19);
            this.label4.TabIndex = 0x1b;
            this.label4.Text = "جستجو بر اساس:";
            this.cmb_year.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_year.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_year.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_year.FormattingEnabled = true;
            this.cmb_year.Items.AddRange(new object[] { 
                "1393", "1394", "1395", "1396", "1397", "1398", "1399", "1400", "1401", "1402", "1403", "1404", "1405", "1406", "1407", "1408",
                "1409", "1410", "1411", "1412", "1413", "1414", "1415", "1416", "1417", "1418", "1419", "1420", "1421", "1422", "1423", "1424",
                "1425", "1426", "1427", "1428", "1429", "1430"
            });
            this.cmb_year.Location = new Point(0x33b, 0x25);
            this.cmb_year.Name = "cmb_year";
            this.cmb_year.Size = new Size(0x5f, 0x1d);
            this.cmb_year.TabIndex = 0x18;
            this.cmb_year.SelectedIndexChanged += new EventHandler(this.cmb_year_SelectedIndexChanged);
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x3a0, 40);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x54, 0x19);
            this.label3.TabIndex = 0x19;
            this.label3.Text = "سفارشات سال:";
            this.btn_Delete.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Yekan", 9.5f);
            this.btn_Delete.Location = new Point(6, 60);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x9d, 0x1f);
            this.btn_Delete.TabIndex = 0x10;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_TotalInfo.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_TotalInfo.Cursor = Cursors.Hand;
            this.btn_TotalInfo.Font = new Font("B Yekan", 9.5f);
            this.btn_TotalInfo.Location = new Point(6, 0x1a);
            this.btn_TotalInfo.Name = "btn_TotalInfo";
            this.btn_TotalInfo.Size = new Size(0x9d, 0x1f);
            this.btn_TotalInfo.TabIndex = 15;
            this.btn_TotalInfo.Text = "نمایش کامل اطلاعات-ویرایش";
            this.btn_TotalInfo.Click += new EventHandler(this.btn_TotalInfo_Click);
            this.btn_Resid.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Resid.Cursor = Cursors.Hand;
            this.btn_Resid.Font = new Font("B Yekan", 10f);
            this.btn_Resid.Location = new Point(9, 0x1f);
            this.btn_Resid.Name = "btn_Resid";
            this.btn_Resid.Size = new Size(0x47, 0x18);
            this.btn_Resid.TabIndex = 0x15;
            this.btn_Resid.Text = "صدور رسید";
            this.btn_Resid.Click += new EventHandler(this.btn_Resid_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "e49d719fd9ad472da42671a05f2c8e00";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiFaktorA6.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.radioButton_0);
            this.groupBox4.Controls.Add(this.rdba5);
            this.groupBox4.Controls.Add(this.rdba6);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(0x56, 20);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x6d, 0x48);
            this.groupBox4.TabIndex = 0x12;
            this.groupBox4.TabStop = false;
            this.radioButton_0.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radioButton_0.AutoSize = true;
            this.radioButton_0.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.radioButton_0.ForeColor = Color.Black;
            this.radioButton_0.Location = new Point(8, 0x21);
            this.radioButton_0.Name = "rdb5Double";
            this.radioButton_0.Size = new Size(0x62, 0x11);
            this.radioButton_0.TabIndex = 0x15;
            this.radioButton_0.Text = "A5 دو نسخه ای";
            this.radioButton_0.UseVisualStyleBackColor = true;
            this.rdba5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdba5.AutoSize = true;
            this.rdba5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdba5.ForeColor = Color.Black;
            this.rdba5.Location = new Point(4, 15);
            this.rdba5.Name = "rdba5";
            this.rdba5.Size = new Size(0x66, 0x11);
            this.rdba5.TabIndex = 20;
            this.rdba5.Text = "A5 تک نسخه ای";
            this.rdba5.UseVisualStyleBackColor = true;
            this.rdba6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdba6.AutoSize = true;
            this.rdba6.Checked = true;
            this.rdba6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdba6.ForeColor = Color.Black;
            this.rdba6.Location = new Point(0x44, 0x33);
            this.rdba6.Name = "rdba6";
            this.rdba6.Size = new Size(0x26, 0x11);
            this.rdba6.TabIndex = 0x13;
            this.rdba6.TabStop = true;
            this.rdba6.Text = "A6";
            this.rdba6.UseVisualStyleBackColor = true;
            this.rdb_A4rasmi.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A4rasmi.AutoSize = true;
            this.rdb_A4rasmi.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A4rasmi.ForeColor = Color.Black;
            this.rdb_A4rasmi.Location = new Point(0x20, 14);
            this.rdb_A4rasmi.Name = "rdb_A4rasmi";
            this.rdb_A4rasmi.Size = new Size(0x4a, 0x11);
            this.rdb_A4rasmi.TabIndex = 0x16;
            this.rdb_A4rasmi.Text = "A4 رسمی";
            this.rdb_A4rasmi.UseVisualStyleBackColor = true;
            this.groupBox5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox5.Controls.Add(this.groupBox4);
            this.groupBox5.Controls.Add(this.btn_Resid);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(0x17e, 0x1fa);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0xd8, 0x62);
            this.groupBox5.TabIndex = 0x11;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "صدور رسید تعمیرات";
            this.groupBox6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox6.Controls.Add(this.btn_TotalInfo);
            this.groupBox6.Controls.Add(this.btn_Delete);
            this.groupBox6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox6.Location = new Point(0x33d, 0x1fb);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0xc0, 0x62);
            this.groupBox6.TabIndex = 14;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "گزینه های ویرایش";
            this.groupBox7.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox7.Controls.Add(this.btn_sbtrepair);
            this.groupBox7.Controls.Add(this.btn_groupsend);
            this.groupBox7.Controls.Add(this.btn_ownsms);
            this.groupBox7.Controls.Add(this.btn_sbtsms);
            this.groupBox7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox7.Location = new Point(8, 0x1fa);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0x170, 0x62);
            this.groupBox7.TabIndex = 0x17;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "ارسال پیامک";
            this.btn_sbtrepair.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_sbtrepair.Cursor = Cursors.Hand;
            this.btn_sbtrepair.Font = new Font("B Yekan", 10f);
            this.btn_sbtrepair.Location = new Point(0xdd, 0x3a);
            this.btn_sbtrepair.Name = "btn_sbtrepair";
            this.btn_sbtrepair.Size = new Size(0x8e, 0x1f);
            this.btn_sbtrepair.TabIndex = 0x19;
            this.btn_sbtrepair.Text = "ارسال پیامک تعمیر دستگاه";
            this.btn_sbtrepair.Click += new EventHandler(this.btn_sbtrepair_Click);
            this.btn_groupsend.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_groupsend.Cursor = Cursors.Hand;
            this.btn_groupsend.Font = new Font("B Yekan", 10f);
            this.btn_groupsend.Location = new Point(6, 0x17);
            this.btn_groupsend.Name = "btn_groupsend";
            this.btn_groupsend.Size = new Size(0x79, 0x45);
            this.btn_groupsend.TabIndex = 0x1b;
            this.btn_groupsend.Text = "ارسال پیامک تعمیر دستگاه به تمامی سفارشات آماده تحویل";
            this.btn_groupsend.TextWrap = true;
            this.btn_groupsend.Click += new EventHandler(this.btn_groupsend_Click);
            this.btn_ownsms.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_ownsms.Cursor = Cursors.Hand;
            this.btn_ownsms.Font = new Font("B Yekan", 10f);
            this.btn_ownsms.Location = new Point(0x85, 0x17);
            this.btn_ownsms.Name = "btn_ownsms";
            this.btn_ownsms.Size = new Size(0x52, 0x45);
            this.btn_ownsms.TabIndex = 0x1a;
            this.btn_ownsms.Text = "ارسال پیامک با متن دلخواه";
            this.btn_ownsms.TextWrap = true;
            this.btn_ownsms.Click += new EventHandler(this.btn_ownsms_Click);
            this.btn_sbtsms.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_sbtsms.Cursor = Cursors.Hand;
            this.btn_sbtsms.Font = new Font("B Yekan", 10f);
            this.btn_sbtsms.Location = new Point(0xdd, 0x18);
            this.btn_sbtsms.Name = "btn_sbtsms";
            this.btn_sbtsms.Size = new Size(0x8e, 0x1f);
            this.btn_sbtsms.TabIndex = 0x18;
            this.btn_sbtsms.Text = "ارسال پیامک ثبت سفارش";
            this.btn_sbtsms.Click += new EventHandler(this.btn_sbtsms_Click);
            this.lbl_Wait.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.lbl_Wait.BackColor = Color.Lavender;
            this.lbl_Wait.Font = new Font("B Mitra", 15f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Wait.ForeColor = Color.MediumBlue;
            this.lbl_Wait.Location = new Point(0x12e, 0x116);
            this.lbl_Wait.Name = "lbl_Wait";
            this.lbl_Wait.Size = new Size(0x1a5, 0x69);
            this.lbl_Wait.TabIndex = 0x2d;
            this.lbl_Wait.Text = "در حال ارسال پیامک ها-لطفا تا اتمام ارسال صبر کنید";
            this.lbl_Wait.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_Wait.Visible = false;
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.lbl_workedasli.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.lbl_workedasli.BackColor = SystemColors.Control;
            this.lbl_workedasli.BorderStyle = BorderStyle.None;
            this.lbl_workedasli.Font = new Font("B Yekan", 9.6f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_workedasli.Location = new Point(0x19, 0x128);
            this.lbl_workedasli.Name = "lbl_workedasli";
            this.lbl_workedasli.ReadOnly = true;
            this.lbl_workedasli.Size = new Size(0x2e5, 120);
            this.lbl_workedasli.TabIndex = 0x33;
            this.lbl_workedasli.Text = "";
            this.lbl_workedasli.Visible = false;
            this.lbl_worked.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.lbl_worked.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderBottomColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderBottomWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderLeftColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderLeftWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderRightColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderRightWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderTopColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderTopWidth = 1;
            this.lbl_worked.BackgroundStyle.CornerType = eCornerType.Square;
            this.lbl_worked.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_worked.ForeColor = Color.Blue;
            this.lbl_worked.Location = new Point(15, 0x102);
            this.lbl_worked.Name = "lbl_worked";
            this.lbl_worked.Size = new Size(0x306, 170);
            this.lbl_worked.TabIndex = 0x31;
            this.lbl_worked.Text = "عملیات ثبت شده توسط تعمیرکار:";
            this.lbl_worked.TextAlignment = StringAlignment.Center;
            this.lbl_worked.TextLineAlignment = StringAlignment.Near;
            this.lbl_worked.Visible = false;
            this.lbl_worked.WordWrap = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "751c931009cb46478d310e90b740c65b";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiFaktorA5.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_2.ReportDataSources.Add(this.n_hesabdataDataSet);
            this.stiReport_2.ReportGuid = "10fb644d188549e89d308ef74b0dc540";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.n_hesabdataDataSet.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet.Name = "n_hesabdataDataSet";
            this.groupBox8.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox8.Controls.Add(this.groupBox9);
            this.groupBox8.Controls.Add(this.btn_SodoorFak);
            this.groupBox8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox8.Location = new Point(0x25c, 0x1fa);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new Size(0xdb, 0x62);
            this.groupBox8.TabIndex = 0x16;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "صدور فاکتور";
            this.groupBox9.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox9.Controls.Add(this.rdb_A5Fak);
            this.groupBox9.Controls.Add(this.rdb_A4rasmi);
            this.groupBox9.Controls.Add(this.rdb_A6Fak);
            this.groupBox9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox9.Location = new Point(0x56, 20);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new Size(0x6d, 0x48);
            this.groupBox9.TabIndex = 0x12;
            this.groupBox9.TabStop = false;
            this.rdb_A5Fak.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A5Fak.AutoSize = true;
            this.rdb_A5Fak.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5Fak.ForeColor = Color.Black;
            this.rdb_A5Fak.Location = new Point(0x44, 0x21);
            this.rdb_A5Fak.Name = "rdb_A5Fak";
            this.rdb_A5Fak.Size = new Size(0x26, 0x11);
            this.rdb_A5Fak.TabIndex = 20;
            this.rdb_A5Fak.Text = "A5";
            this.rdb_A5Fak.UseVisualStyleBackColor = true;
            this.rdb_A6Fak.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A6Fak.AutoSize = true;
            this.rdb_A6Fak.Checked = true;
            this.rdb_A6Fak.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A6Fak.ForeColor = Color.Black;
            this.rdb_A6Fak.Location = new Point(0x44, 0x33);
            this.rdb_A6Fak.Name = "rdb_A6Fak";
            this.rdb_A6Fak.Size = new Size(0x26, 0x11);
            this.rdb_A6Fak.TabIndex = 0x13;
            this.rdb_A6Fak.TabStop = true;
            this.rdb_A6Fak.Text = "A6";
            this.rdb_A6Fak.UseVisualStyleBackColor = true;
            this.btn_SodoorFak.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_SodoorFak.Cursor = Cursors.Hand;
            this.btn_SodoorFak.Font = new Font("B Yekan", 10f);
            this.btn_SodoorFak.Location = new Point(7, 0x1f);
            this.btn_SodoorFak.Name = "btn_SodoorFak";
            this.btn_SodoorFak.Size = new Size(0x4b, 0x18);
            this.btn_SodoorFak.TabIndex = 0x15;
            this.btn_SodoorFak.Text = "صدور فاکتور";
            this.btn_SodoorFak.Click += new EventHandler(this.btn_SodoorFak_Click);
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_3.ReportGuid = "ec9c33f4d02b4bc5b94816c234893908";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.bindingSource_1.Position = 0;
            this.bindingSource_2.DataMember = "khadamat";
            this.bindingSource_2.DataSource = this.bindingSource_1;
            this.khadamatTableAdapter_0.ClearBeforeFill = true;
            this.stiReport_4.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_4.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_4.ReportAlias = "Report";
            this.stiReport_4.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_4.ReportGuid = "4f0a3e54eff14b9cad1423f7155fb45c";
            this.stiReport_4.ReportName = "Report";
            this.stiReport_4.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_4.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_4.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_4.UseProgressInThread = false;
            this.stiReport_5.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_5.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_5.ReportAlias = "Report";
            this.stiReport_5.ReportDataSources.Add(this.dgv_TotalOrder_1);
            this.stiReport_5.ReportDataSources.Add(this.ordersBindingSource);
            this.stiReport_5.ReportDataSources.Add(this.DatabaseDataSet_4);
            this.stiReport_5.ReportGuid = "5a0d1563464441719306ebaa894b3d17";
            this.stiReport_5.ReportName = "Report";
            this.stiReport_5.ReportSource = manager.GetString("sti_natijeh.ReportSource");
            this.stiReport_5.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_5.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_5.UseProgressInThread = false;
            this.dgv_TotalOrder_1.Item = this.RidWmqQhaZ;
            this.dgv_TotalOrder_1.Name = "dgv_TotalOrder";
            this.ordersBindingSource.Item = this.bindingSource_0;
            this.ordersBindingSource.Name = "ordersBindingSource";
            this.dgv_TotalOrder_2.Item = this.RidWmqQhaZ;
            this.dgv_TotalOrder_2.Name = "dgv_TotalOrder";
            this.stiReport_6.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_6.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_6.ReportAlias = "Report";
            this.stiReport_6.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_6.ReportGuid = "1f645f9f47994f7793e4b08df31bc95f";
            this.stiReport_6.ReportName = "Report";
            this.stiReport_6.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_6.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_6.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_6.UseProgressInThread = false;
            this.stiReport_7.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_7.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_7.ReportAlias = "Report";
            this.stiReport_7.ReportDataSources.Add(this.dgv_TotalOrder_1);
            this.stiReport_7.ReportDataSources.Add(this.ordersBindingSource);
            this.stiReport_7.ReportDataSources.Add(this.DatabaseDataSet_4);
            this.stiReport_7.ReportGuid = "61cb52ab99834d9a9b9edb60ec8d5c01";
            this.stiReport_7.ReportName = "Report";
            this.stiReport_7.ReportSource = manager.GetString("stigozareshkol.ReportSource");
            this.stiReport_7.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_7.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_7.UseProgressInThread = false;
            this.stiReport_8.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_8.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_8.ReportAlias = "Report";
            this.stiReport_8.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_8.ReportGuid = "2bd6a2f07c2f4c5c94ce199760f3195b";
            this.stiReport_8.ReportName = "Report";
            this.stiReport_8.ReportSource = manager.GetString("stiReport6.ReportSource");
            this.stiReport_8.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_8.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_8.UseProgressInThread = false;
            this.dgv_comused.AllowUserToAddRows = false;
            this.dgv_comused.AllowUserToDeleteRows = false;
            this.dgv_comused.AutoGenerateColumns = false;
            this.dgv_comused.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_comused.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.namemodelDataGridViewTextBoxColumn, this.idcomDataGridViewTextBoxColumn, this.idorderDataGridViewTextBoxColumn, this.quantity1DataGridViewTextBoxColumn, this.priceDataGridViewTextBoxColumn, this.sumpriceDataGridViewTextBoxColumn, this.idrprmanDataGridViewTextBoxColumn });
            this.dgv_comused.DataSource = this.bindingSource_3;
            this.dgv_comused.Location = new Point(0x408, 0x1bc);
            this.dgv_comused.Name = "dgv_comused";
            this.dgv_comused.ReadOnly = true;
            this.dgv_comused.Size = new Size(240, 150);
            this.dgv_comused.TabIndex = 0x1a;
            this.dgv_comused.TabStop = false;
            this.dgv_comused.Visible = false;
            this.stiReport_9.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_9.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_9.ReportAlias = "Report";
            this.stiReport_9.ReportDataSources.Add(this.dgv_TotalOrder_1);
            this.stiReport_9.ReportDataSources.Add(this.ordersBindingSource);
            this.stiReport_9.ReportDataSources.Add(this.DatabaseDataSet_4);
            this.stiReport_9.ReportGuid = "feaf1e5536134f16a789d4e2aa8266c1";
            this.stiReport_9.ReportName = "Report";
            this.stiReport_9.ReportSource = manager.GetString("stiReport7.ReportSource");
            this.stiReport_9.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_9.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_9.UseProgressInThread = false;
            this.stiReport_10.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_10.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_10.ReportAlias = "Report";
            this.stiReport_10.ReportDataSources.Add(this.DatabaseDataSet_5);
            this.stiReport_10.ReportGuid = "7f9e1474af124182a03a8b481c3f594e";
            this.stiReport_10.ReportName = "Report";
            this.stiReport_10.ReportSource = manager.GetString("stiTamirA6J.ReportSource");
            this.stiReport_10.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_10.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_10.UseProgressInThread = false;
            this.stiReport_11.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_11.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_11.ReportAlias = "Report";
            this.stiReport_11.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_11.ReportGuid = "440ac07da4a4468bbe08588c3532edbc";
            this.stiReport_11.ReportName = "Report";
            this.stiReport_11.ReportSource = manager.GetString("stiTamirA5J.ReportSource");
            this.stiReport_11.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_11.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_11.UseProgressInThread = false;
            this.stiReport_12.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_12.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_12.ReportAlias = "Report";
            this.stiReport_12.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_12.ReportGuid = "51d32d4aea8b4e6f8a9436bf946c38cb";
            this.stiReport_12.ReportName = "Report";
            this.stiReport_12.ReportSource = manager.GetString("stiA5DJ.ReportSource");
            this.stiReport_12.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_12.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_12.UseProgressInThread = false;
            this.stiReport_13.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_13.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_13.ReportAlias = "Report";
            this.stiReport_13.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_13.ReportGuid = "98e77a7b14fc4d42bda2716330a6962b";
            this.stiReport_13.ReportName = "Report";
            this.stiReport_13.ReportSource = manager.GetString("stiA5Dpahna1.ReportSource");
            this.stiReport_13.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_13.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_13.UseProgressInThread = false;
            this.stiReport_14.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_14.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_14.ReportAlias = "Report";
            this.stiReport_14.ReportDataSources.Add(this.DatabaseDataSet_5);
            this.stiReport_14.ReportGuid = "7f9e1474af124182a03a8b481c3f594e";
            this.stiReport_14.ReportName = "Report";
            this.stiReport_14.ReportSource = manager.GetString("stiTamirA6pahna.ReportSource");
            this.stiReport_14.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_14.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_14.UseProgressInThread = false;
            this.stiReport_15.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_15.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_15.ReportAlias = "Report";
            this.stiReport_15.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_15.ReportGuid = "722db837c99b46e18546d8aa2aa28b9f";
            this.stiReport_15.ReportName = "Report";
            this.stiReport_15.ReportSource = manager.GetString("stiFaktorA6pah.ReportSource");
            this.stiReport_15.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_15.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_15.UseProgressInThread = false;
            this.stiReport_16.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_16.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_16.ReportAlias = "Report";
            this.stiReport_16.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_16.ReportGuid = "b15826eb7f9249e7803305f409da2001";
            this.stiReport_16.ReportName = "Report";
            this.stiReport_16.ReportSource = manager.GetString("stiFaktorA5pah.ReportSource");
            this.stiReport_16.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_16.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_16.UseProgressInThread = false;
            this.stiReport_17.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_17.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_17.ReportAlias = "Report";
            this.stiReport_17.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_17.ReportGuid = "6b9e0d9d28e5460bb291d4d10456ffb6";
            this.stiReport_17.ReportName = "Report";
            this.stiReport_17.ReportSource = manager.GetString("stiA4DB.ReportSource");
            this.stiReport_17.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_17.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_17.UseProgressInThread = false;
            this.pic_close.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pic_close.Image = (System.Drawing.Image) manager.GetObject("pic_close.Image");
            this.pic_close.Location = new Point(0x304, 0xfc);
            this.pic_close.Name = "pic_close";
            this.pic_close.Size = new Size(20, 0x12);
            this.pic_close.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_close.TabIndex = 50;
            this.pic_close.TabStop = false;
            this.pic_close.Visible = false;
            this.pic_close.Click += new EventHandler(this.pic_close_Click);
            this.pictureBox4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pictureBox4.Cursor = Cursors.Hand;
            this.pictureBox4.Image = (System.Drawing.Image) manager.GetObject("pictureBox4.Image");
            this.pictureBox4.Location = new Point(0x322, 0x29);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new Size(20, 20);
            this.pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 0x39;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new EventHandler(this.pictureBox4_Click);
            this.pictureBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pictureBox2.Cursor = Cursors.Hand;
            this.pictureBox2.Image = (System.Drawing.Image) manager.GetObject("pictureBox2.Image");
            this.pictureBox2.Location = new Point(4, 0x4a);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new Size(20, 20);
            this.pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0x37;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new EventHandler(this.pictureBox2_Click);
            this.pictureBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pictureBox1.Cursor = Cursors.Hand;
            this.pictureBox1.Image = (System.Drawing.Image) manager.GetObject("pictureBox1.Image");
            this.pictureBox1.Location = new Point(4, 0x24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(20, 20);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0x36;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.idcomDataGridViewTextBoxColumn.DataPropertyName = "id_com";
            this.idcomDataGridViewTextBoxColumn.HeaderText = "id_com";
            this.idcomDataGridViewTextBoxColumn.Name = "idcomDataGridViewTextBoxColumn";
            this.idcomDataGridViewTextBoxColumn.ReadOnly = true;
            this.idorderDataGridViewTextBoxColumn.DataPropertyName = "id_order";
            this.idorderDataGridViewTextBoxColumn.HeaderText = "id_order";
            this.idorderDataGridViewTextBoxColumn.Name = "idorderDataGridViewTextBoxColumn";
            this.idorderDataGridViewTextBoxColumn.ReadOnly = true;
            this.quantity1DataGridViewTextBoxColumn.DataPropertyName = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.HeaderText = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.Name = "quantity1DataGridViewTextBoxColumn";
            this.quantity1DataGridViewTextBoxColumn.ReadOnly = true;
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "price";
            this.priceDataGridViewTextBoxColumn.HeaderText = "price";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            this.priceDataGridViewTextBoxColumn.ReadOnly = true;
            this.sumpriceDataGridViewTextBoxColumn.DataPropertyName = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.HeaderText = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.Name = "sumpriceDataGridViewTextBoxColumn";
            this.sumpriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.idrprmanDataGridViewTextBoxColumn.DataPropertyName = "id_rprman";
            this.idrprmanDataGridViewTextBoxColumn.HeaderText = "id_rprman";
            this.idrprmanDataGridViewTextBoxColumn.Name = "idrprmanDataGridViewTextBoxColumn";
            this.idrprmanDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_3.DataMember = "Monitor";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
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
            this.brdSerialDataGridViewTextBoxColumn.DataPropertyName = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn.HeaderText = "سریال دستگاه";
            this.brdSerialDataGridViewTextBoxColumn.Name = "brdSerialDataGridViewTextBoxColumn";
            this.brdSerialDataGridViewTextBoxColumn.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.Width = 110;
            this.accessoriesDataGridViewTextBoxColumn.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn.HeaderText = "متعلقات";
            this.accessoriesDataGridViewTextBoxColumn.Name = "accessoriesDataGridViewTextBoxColumn";
            this.accessoriesDataGridViewTextBoxColumn.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn.Width = 80;
            this.servicesDataGridViewTextBoxColumn.DataPropertyName = "Services";
            this.servicesDataGridViewTextBoxColumn.HeaderText = "سایر خدمات";
            this.servicesDataGridViewTextBoxColumn.Name = "servicesDataGridViewTextBoxColumn";
            this.servicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn.DataPropertyName = "Repairman_ID";
            this.repairmanIDDataGridViewTextBoxColumn.HeaderText = "کد تعمیرکار";
            this.repairmanIDDataGridViewTextBoxColumn.Name = "repairmanIDDataGridViewTextBoxColumn";
            this.repairmanIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn.Width = 90;
            this.componentDataGridViewTextBoxColumn.DataPropertyName = "Component";
            this.componentDataGridViewTextBoxColumn.HeaderText = "قطعات مصرفی";
            this.componentDataGridViewTextBoxColumn.Name = "componentDataGridViewTextBoxColumn";
            this.componentDataGridViewTextBoxColumn.ReadOnly = true;
            this.componentDataGridViewTextBoxColumn.Width = 0x73;
            this.regTimeDataGridViewTextBoxColumn.DataPropertyName = "Reg_Time";
            this.regTimeDataGridViewTextBoxColumn.HeaderText = "ساعت ثبت";
            this.regTimeDataGridViewTextBoxColumn.Name = "regTimeDataGridViewTextBoxColumn";
            this.regTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairedDateDataGridViewTextBoxColumn.DataPropertyName = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn.HeaderText = "تاریخ تعمیر";
            this.repairedDateDataGridViewTextBoxColumn.Name = "repairedDateDataGridViewTextBoxColumn";
            this.repairedDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.deliveredDateDataGridViewTextBoxColumn.DataPropertyName = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn.HeaderText = "تاریخ تحویل";
            this.deliveredDateDataGridViewTextBoxColumn.Name = "deliveredDateDataGridViewTextBoxColumn";
            this.deliveredDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "توضیحات";
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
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
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.DatabaseDataSet_12.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_12.Name = "DatabaseDataSet";
            this.DatabaseDataSet_13.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_13.Name = "DatabaseDataSet";
            this.DatabaseDataSet_14.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_14.Name = "DatabaseDataSet";
            this.DatabaseDataSet_15.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_15.Name = "DatabaseDataSet";
            this.DatabaseDataSet_16.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_16.Name = "DatabaseDataSet";
            this.DatabaseDataSet_17.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_17.Name = "DatabaseDataSet";
            this.DatabaseDataSet_18.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_18.Name = "DatabaseDataSet";
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_19.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_19.Name = "DatabaseDataSet";
            this.DatabaseDataSet_20.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_20.Name = "DatabaseDataSet";
            this.DatabaseDataSet_21.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_21.Name = "DatabaseDataSet";
            this.DatabaseDataSet_22.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_22.Name = "DatabaseDataSet";
            this.DatabaseDataSet_23.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_23.Name = "DatabaseDataSet";
            this.DatabaseDataSet_24.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_24.Name = "DatabaseDataSet";
            this.DatabaseDataSet_25.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_25.Name = "DatabaseDataSet";
            this.DatabaseDataSet_26.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_26.Name = "DatabaseDataSet";
            this.monitorTableAdapter_0.ClearBeforeFill = true;
            this.radButton3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton3.Cursor = Cursors.Hand;
            this.radButton3.Font = new Font("B Yekan", 9.5f);
            this.radButton3.Location = new Point(0x1a, 0x88);
            this.radButton3.Name = "radButton3";
            this.radButton3.Size = new Size(0x8a, 0x1b);
            this.radButton3.TabIndex = 0x35;
            this.radButton3.Text = "گزارش بین تاریخ خاص";
            this.radButton3.Click += new EventHandler(this.radButton3_Click);
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x401, 0x261);
            base.Controls.Add(this.dgv_comused);
            base.Controls.Add(this.groupBox8);
            base.Controls.Add(this.lbl_workedasli);
            base.Controls.Add(this.pic_close);
            base.Controls.Add(this.lbl_worked);
            base.Controls.Add(this.lbl_Wait);
            base.Controls.Add(this.groupBox7);
            base.Controls.Add(this.groupBox6);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.grp_Orders);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchOrder1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی سفارشات";
            base.Load += new EventHandler(this.Frm_SearchOrder1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchOrder1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.radButton2.EndInit();
            this.radButton1.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((ISupportInitialize) this.RidWmqQhaZ).EndInit();
            this.grp_Orders.ResumeLayout(false);
            this.grp_Orders.PerformLayout();
            this.btn_Delete.EndInit();
            this.btn_TotalInfo.EndInit();
            this.btn_Resid.EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.btn_sbtrepair.EndInit();
            this.btn_groupsend.EndInit();
            this.btn_ownsms.EndInit();
            this.btn_sbtsms.EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            this.groupBox8.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.btn_SodoorFak.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.dgv_comused).EndInit();
            ((ISupportInitialize) this.pic_close).EndInit();
            ((ISupportInitialize) this.pictureBox4).EndInit();
            ((ISupportInitialize) this.pictureBox2).EndInit();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.radButton3.EndInit();
            base.ResumeLayout(false);
        }

        private void lbl_Number_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_1(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_10(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_11(object sender, EventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_3(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_4(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_5(object sender, EventArgs e)
        {
            this.searchclass();
        }

        private void method_6(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void method_7(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void method_8(object sender, EventArgs e)
        {
        }

        private string method_9(string string_4)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_4);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void pawWvcTgp6(object sender, EventArgs e)
        {
            if (!this.rdb_nashod.Checked)
            {
                this.rdb_nashod.Checked = true;
                this.rdb_AllR.Checked = false;
                this.rdb_repaired.Checked = false;
                this.rdb_Notrepair.Checked = false;
                this.searchclass();
            }
        }

        private void pic_close_Click(object sender, EventArgs e)
        {
            this.lbl_worked.Visible = false;
            this.pic_close.Visible = false;
            this.lbl_workedasli.Visible = false;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.cmb_Model.SelectedIndex = -1;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.cmb_gurantee.SelectedIndex = -1;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.cmb_year.SelectedIndex = -1;
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_5.Dispose();
                this.stiReport_5.Load(Application.StartupPath + @"\OrderReport.mrt");
                this.stiReport_5.RegData(this.databaseDataSet_0.Orders);
                this.stiReport_5.Show();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_5.Dispose();
                this.stiReport_5.Load(Application.StartupPath + @"\ReportGK.mrt");
                this.stiReport_5.RegData(this.databaseDataSet_0.Orders);
                this.stiReport_5.Show();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void radButton3_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_OrderSelectDate().ShowDialog();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void rdb_AllD_Click(object sender, EventArgs e)
        {
            if (!this.rdb_AllD.Checked)
            {
                this.rdb_AllD.Checked = true;
                this.rdb_Deliveried.Checked = false;
                this.rdb_NotDelivery.Checked = false;
                this.searchclass();
            }
        }

        private void rdb_AllR_Click(object sender, EventArgs e)
        {
            if (!this.rdb_AllR.Checked)
            {
                this.rdb_AllR.Checked = true;
                this.rdb_repaired.Checked = false;
                this.rdb_Notrepair.Checked = false;
                this.rdb_nashod.Checked = false;
                this.searchclass();
            }
        }

        private void rdb_Deliveried_Click(object sender, EventArgs e)
        {
            if (!this.rdb_Deliveried.Checked)
            {
                this.rdb_Deliveried.Checked = true;
                this.rdb_AllD.Checked = false;
                this.rdb_NotDelivery.Checked = false;
                this.searchclass();
            }
        }

        private void rdb_NotDelivery_Click(object sender, EventArgs e)
        {
            if (!this.rdb_NotDelivery.Checked)
            {
                this.rdb_NotDelivery.Checked = true;
                this.rdb_AllD.Checked = false;
                this.rdb_Deliveried.Checked = false;
                this.searchclass();
            }
        }

        private void rdb_Notrepair_Click(object sender, EventArgs e)
        {
            if (!this.rdb_Notrepair.Checked)
            {
                this.rdb_Notrepair.Checked = true;
                this.rdb_AllR.Checked = false;
                this.rdb_repaired.Checked = false;
                this.rdb_nashod.Checked = false;
                this.searchclass();
            }
        }

        private void rdb_repaired_Click(object sender, EventArgs e)
        {
            if (!this.rdb_repaired.Checked)
            {
                this.rdb_repaired.Checked = true;
                this.rdb_AllR.Checked = false;
                this.rdb_Notrepair.Checked = false;
                this.rdb_nashod.Checked = false;
                this.searchclass();
            }
        }

        private void RidWmqQhaZ_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void RidWmqQhaZ_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int index = 0;
                if (this.RidWmqQhaZ.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    index = this.RidWmqQhaZ.SelectedRows[0].Index;
                    try
                    {
                        string str = this.class2_0.method_5("SELECT txt_124 FROM Orders where ID= " + this.RidWmqQhaZ.CurrentRow.Cells[0].Value + " ");
                        if (str == "")
                        {
                            str = "عملیاتی برای تعمیر دستگاه صورت نگرفته و یا توسط تعمیرکار ثبت نشده است";
                        }
                        string str2 = this.class2_0.method_5("SELECT TPhone FROM Customers where ID = " + this.RidWmqQhaZ.CurrentRow.Cells[1].Value + " ");
                        string str3 = System.Convert.ToString(this.RidWmqQhaZ.CurrentRow.Cells[8].Value);
                        if ((str3 == "") | (str3 == null))
                        {
                            str3 = "0";
                        }
                        if (System.Convert.ToInt32(str3) <= 0)
                        {
                            string str4 = "";
                            if (System.Convert.ToBoolean(this.RidWmqQhaZ.CurrentRow.Cells[0x10].Value))
                            {
                                this.string_0 = "این سفارش به مشتری تحویل داده شده است";
                            }
                            else
                            {
                                this.string_0 = "این سفارش به مشتری تحویل داده نشده است";
                            }
                            object obj4 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                            object obj5 = this.RidWmqQhaZ.CurrentRow.Cells[2].Value;
                            string str5 = str4;
                            object obj6 = this.RidWmqQhaZ.CurrentRow.Cells[9].Value;
                            object obj7 = this.RidWmqQhaZ.CurrentRow.Cells[0].Value;
                            object obj8 = this.RidWmqQhaZ.CurrentRow.Cells[3].Value;
                            object obj9 = this.RidWmqQhaZ.CurrentRow.Cells[5].Value;
                            object obj10 = this.RidWmqQhaZ.CurrentRow.Cells[12].Value;
                            object obj11 = this.RidWmqQhaZ.CurrentRow.Cells[11].Value;
                            object obj12 = this.RidWmqQhaZ.CurrentRow.Cells[4].Value;
                            object obj13 = this.RidWmqQhaZ.CurrentRow.Cells[6].Value;
                            object obj14 = this.RidWmqQhaZ.CurrentRow.Cells[7].Value;
                            object obj15 = this.RidWmqQhaZ.CurrentRow.Cells[10].Value;
                            object obj16 = this.RidWmqQhaZ.CurrentRow.Cells[15].Value;
                            object obj17 = this.RidWmqQhaZ.CurrentRow.Cells[13].Value;
                            object obj18 = this.RidWmqQhaZ.CurrentRow.Cells[14].Value;
                            string str6 = this.string_0;
                            object obj19 = this.RidWmqQhaZ.CurrentRow.Cells[0x12].Value;
                            object obj20 = this.RidWmqQhaZ.CurrentRow.Cells[20].Value;
                            object obj21 = this.RidWmqQhaZ.CurrentRow.Cells[0x15].Value;
                            object obj22 = this.RidWmqQhaZ.CurrentRow.Cells[0x11].Value;
                            object obj23 = this.RidWmqQhaZ.CurrentRow.Cells[0x13].Value;
                            object obj24 = this.RidWmqQhaZ.CurrentRow.Cells[0x16].Value;
                            object obj25 = this.RidWmqQhaZ.CurrentRow.Cells[8].Value;
                            object obj26 = this.RidWmqQhaZ.CurrentRow.Cells[0x18].Value;
                            bool flag = false;
                            try
                            {
                                flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT chk_11 FROM Orders where ID = " + obj7 + " "));
                            }
                            catch
                            {
                            }
                            Frm_EditTotalOrderinfo1 orderinfo = new Frm_EditTotalOrderinfo1 {
                                DataCtmName = obj5.ToString(),
                                Datactmphone = str2,
                                DataRprmanName = str5,
                                DataComponent = obj6.ToString(),
                                DataId = obj7.ToString(),
                                DataMobtype = obj8.ToString(),
                                DataMobSerial = obj9.ToString(),
                                DataDate = obj10.ToString(),
                                DataTime = obj11.ToString(),
                                DataProblem = obj12.ToString(),
                                DataAccessories = obj13.ToString(),
                                DataServices = obj14.ToString(),
                                DataCost = obj15.ToString(),
                                DataDescription = obj16.ToString(),
                                DataRprDate = obj17.ToString(),
                                DataDeliveryDate = obj18.ToString(),
                                DataDelivery = str6,
                                Datapishpar = obj19.ToString(),
                                Datahazine = obj20.ToString(),
                                Dataccost = obj21.ToString(),
                                dataplace = obj22.ToString(),
                                Databarcode = obj23.ToString(),
                                String_0 = obj4.ToString(),
                                datasettype1 = obj26.ToString(),
                                Datadatetahvilmoved = obj24.ToString(),
                                Dataamaliyat = str.ToString(),
                                DataElamhazineh = flag,
                                String_1 = obj25.ToString()
                            };
                            orderinfo.ShowDialog();
                            this.Cursor = Cursors.WaitCursor;
                            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                            this.searchclass();
                            this.Cursor = Cursors.Arrow;
                        }
                        else
                        {
                            string str7 = this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID=" + str3 + " ");
                            if (System.Convert.ToBoolean(this.RidWmqQhaZ.CurrentRow.Cells[0x10].Value))
                            {
                                this.string_0 = "این سفارش به مشتری تحویل داده شده است";
                            }
                            else
                            {
                                this.string_0 = "این سفارش به مشتری تحویل داده نشده است";
                            }
                            object obj27 = this.RidWmqQhaZ.CurrentRow.Cells[1].Value;
                            object obj28 = this.RidWmqQhaZ.CurrentRow.Cells[2].Value;
                            string str8 = str7;
                            object obj29 = this.RidWmqQhaZ.CurrentRow.Cells[9].Value;
                            object obj30 = this.RidWmqQhaZ.CurrentRow.Cells[0].Value;
                            object obj31 = this.RidWmqQhaZ.CurrentRow.Cells[3].Value;
                            object obj32 = this.RidWmqQhaZ.CurrentRow.Cells[5].Value;
                            object obj33 = this.RidWmqQhaZ.CurrentRow.Cells[12].Value;
                            object obj34 = this.RidWmqQhaZ.CurrentRow.Cells[11].Value;
                            object obj35 = this.RidWmqQhaZ.CurrentRow.Cells[4].Value;
                            object obj36 = this.RidWmqQhaZ.CurrentRow.Cells[6].Value;
                            object obj37 = this.RidWmqQhaZ.CurrentRow.Cells[7].Value;
                            object obj38 = this.RidWmqQhaZ.CurrentRow.Cells[10].Value;
                            object obj39 = this.RidWmqQhaZ.CurrentRow.Cells[15].Value;
                            object obj40 = this.RidWmqQhaZ.CurrentRow.Cells[13].Value;
                            object obj41 = this.RidWmqQhaZ.CurrentRow.Cells[14].Value;
                            string str9 = this.string_0;
                            object obj42 = this.RidWmqQhaZ.CurrentRow.Cells[0x12].Value;
                            object obj43 = this.RidWmqQhaZ.CurrentRow.Cells[20].Value;
                            object obj44 = this.RidWmqQhaZ.CurrentRow.Cells[0x15].Value;
                            object obj45 = this.RidWmqQhaZ.CurrentRow.Cells[0x11].Value;
                            object obj46 = this.RidWmqQhaZ.CurrentRow.Cells[0x13].Value;
                            object obj47 = this.RidWmqQhaZ.CurrentRow.Cells[0x16].Value;
                            object obj48 = this.RidWmqQhaZ.CurrentRow.Cells[8].Value;
                            object obj49 = this.RidWmqQhaZ.CurrentRow.Cells[0x18].Value;
                            bool flag2 = false;
                            try
                            {
                                flag2 = System.Convert.ToBoolean(this.class2_0.method_5("SELECT chk_11 FROM Orders where ID = " + obj30 + " "));
                            }
                            catch
                            {
                            }
                            Frm_EditTotalOrderinfo1 orderinfo3 = new Frm_EditTotalOrderinfo1 {
                                DataCtmName = obj28.ToString(),
                                Datactmphone = str2,
                                DataRprmanName = str8,
                                DataComponent = obj29.ToString(),
                                DataId = obj30.ToString(),
                                DataMobtype = obj31.ToString(),
                                DataMobSerial = obj32.ToString(),
                                DataDate = obj33.ToString(),
                                DataTime = obj34.ToString(),
                                DataProblem = obj35.ToString(),
                                DataAccessories = obj36.ToString(),
                                DataServices = obj37.ToString(),
                                DataCost = obj38.ToString(),
                                DataDescription = obj39.ToString(),
                                DataRprDate = obj40.ToString(),
                                DataDeliveryDate = obj41.ToString(),
                                DataDelivery = str9,
                                Datapishpar = obj42.ToString(),
                                Datahazine = obj43.ToString(),
                                Dataccost = obj44.ToString(),
                                dataplace = obj45.ToString(),
                                Databarcode = obj46.ToString(),
                                String_0 = obj27.ToString(),
                                datasettype1 = obj49.ToString(),
                                Datadatetahvilmoved = obj47.ToString(),
                                Dataamaliyat = str.ToString(),
                                DataElamhazineh = flag2,
                                String_1 = obj48.ToString()
                            };
                            orderinfo3.ShowDialog();
                            this.Cursor = Cursors.WaitCursor;
                            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                            this.searchclass();
                            this.Cursor = Cursors.Arrow;
                        }
                    }
                    catch (Exception exception)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                try
                {
                    this.RidWmqQhaZ.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
        }

        private void RidWmqQhaZ_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                object obj2 = this.RidWmqQhaZ.CurrentRow.Cells[0].Value;
                foreach (DataGridViewRow row in (IEnumerable) this.RidWmqQhaZ.Rows)
                {
                    if (((row.Cells[0].Value.ToString() == obj2.ToString()) && (row.Cells[13].Value.ToString() != "")) && !System.Convert.ToBoolean(row.Cells[0x17].Value))
                    {
                        this.RidWmqQhaZ.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(120, 190, 0xff);
                    }
                }
                foreach (DataGridViewRow row2 in (IEnumerable) this.RidWmqQhaZ.Rows)
                {
                    if ((row2.Cells[0].Value.ToString() == obj2.ToString()) && (row2.Cells[13].Value.ToString() == ""))
                    {
                        this.RidWmqQhaZ.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(0xff, 150, 150);
                    }
                }
                foreach (DataGridViewRow row3 in (IEnumerable) this.RidWmqQhaZ.Rows)
                {
                    if (((row3.Cells[0].Value.ToString() == obj2.ToString()) && (row3.Cells[13].Value.ToString() != "")) && System.Convert.ToBoolean(row3.Cells[0x17].Value))
                    {
                        this.RidWmqQhaZ.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 200, 200);
                    }
                }
            }
            catch
            {
            }
        }

        private void RidWmqQhaZ_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 10) && (e.RowIndex != this.RidWmqQhaZ.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void RidWmqQhaZ_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
        }

        private void RidWmqQhaZ_ColumnSortModeChanged(object sender, DataGridViewColumnEventArgs e)
        {
        }

        private void RidWmqQhaZ_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\t')
            {
                this.btn_TotalInfo.Focus();
            }
        }

        private void RidWmqQhaZ_MouseEnter(object sender, EventArgs e)
        {
        }

        private void RidWmqQhaZ_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.RidWmqQhaZ.Focus();
            }
        }

        private void RidWmqQhaZ_Sorted(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in (IEnumerable) this.RidWmqQhaZ.Rows)
            {
                if ((row.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row.Cells[0x17].Value))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                }
            }
            foreach (DataGridViewRow row2 in (IEnumerable) this.RidWmqQhaZ.Rows)
            {
                if (row2.Cells[13].Value.ToString() == "")
                {
                    row2.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                }
            }
            foreach (DataGridViewRow row3 in (IEnumerable) this.RidWmqQhaZ.Rows)
            {
                if ((row3.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row3.Cells[0x17].Value))
                {
                    row3.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                }
            }
        }

        public void searchclass()
        {
            if (this.cmb_search.SelectedIndex == 0)
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    foreach (DataGridViewRow row in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row.Cells[0x17].Value))
                        {
                            row.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                        }
                    }
                    foreach (DataGridViewRow row2 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if (row2.Cells[13].Value.ToString() == "")
                        {
                            row2.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                        }
                    }
                    foreach (DataGridViewRow row3 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row3.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row3.Cells[0x17].Value))
                        {
                            row3.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                        }
                    }
                    this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                    this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                    this.Cursor = Cursors.Arrow;
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            if (this.cmb_search.SelectedIndex == 1)
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if ((this.txt_search.Text == "") | (this.txt_search.Text == null))
                    {
                        if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                            }
                            catch (Exception exception2)
                            {
                                MessageBox.Show(exception2.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                            }
                            catch (Exception exception3)
                            {
                                MessageBox.Show(exception3.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + this.txt_search.Text + "'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    foreach (DataGridViewRow row4 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row4.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row4.Cells[0x17].Value))
                        {
                            row4.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                        }
                    }
                    foreach (DataGridViewRow row5 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if (row5.Cells[13].Value.ToString() == "")
                        {
                            row5.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                        }
                    }
                    foreach (DataGridViewRow row6 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row6.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row6.Cells[0x17].Value))
                        {
                            row6.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                        }
                    }
                    this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                    this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                    this.Cursor = Cursors.Arrow;
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("برنامه با مشکل مواجه شده است");
                }
            }
            if (this.cmb_search.SelectedIndex == 2)
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                        }
                        catch (Exception exception4)
                        {
                            MessageBox.Show(exception4.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Brd_Serial LIKE '" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    foreach (DataGridViewRow row7 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row7.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row7.Cells[0x17].Value))
                        {
                            row7.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                        }
                    }
                    foreach (DataGridViewRow row8 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if (row8.Cells[13].Value.ToString() == "")
                        {
                            row8.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                        }
                    }
                    foreach (DataGridViewRow row9 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row9.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row9.Cells[0x17].Value))
                        {
                            row9.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                        }
                    }
                    this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                    this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                    this.Cursor = Cursors.Arrow;
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("برنامه با مشکل مواجه شده است");
                }
            }
            if (this.cmb_search.SelectedIndex == 3)
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                        }
                        catch (Exception exception5)
                        {
                            MessageBox.Show(exception5.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Mob_Type LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    foreach (DataGridViewRow row10 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row10.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row10.Cells[0x17].Value))
                        {
                            row10.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                        }
                    }
                    foreach (DataGridViewRow row11 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if (row11.Cells[13].Value.ToString() == "")
                        {
                            row11.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                        }
                    }
                    foreach (DataGridViewRow row12 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row12.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row12.Cells[0x17].Value))
                        {
                            row12.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                        }
                    }
                    this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                    this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                    this.Cursor = Cursors.Arrow;
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("برنامه با مشکل مواجه شده است");
                }
            }
            if (this.cmb_search.SelectedIndex == 4)
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                        }
                        catch (Exception exception6)
                        {
                            MessageBox.Show(exception6.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_FullName LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    foreach (DataGridViewRow row13 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row13.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row13.Cells[0x17].Value))
                        {
                            row13.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                        }
                    }
                    foreach (DataGridViewRow row14 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if (row14.Cells[13].Value.ToString() == "")
                        {
                            row14.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                        }
                    }
                    foreach (DataGridViewRow row15 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row15.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row15.Cells[0x17].Value))
                        {
                            row15.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                        }
                    }
                    this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                    this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                    this.Cursor = Cursors.Arrow;
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("برنامه با مشکل مواجه شده است");
                }
            }
            if (this.cmb_search.SelectedIndex == 5)
            {
                CultureInfo culture = new CultureInfo("fa-ir");
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (this.rdb_AllR.Checked & this.rdb_AllD.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%'  ", new object[0]);
                        }
                        catch (Exception exception7)
                        {
                            MessageBox.Show(exception7.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_nashod.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_nashod.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'   And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Nashod = 1 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_repaired.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0  ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllD.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_AllR.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%' And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_Deliveried.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_repaired.Checked & this.rdb_NotDelivery.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%'  And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 1 And Nashod = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Deliveried.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_NotDelivery.Checked & this.rdb_Notrepair.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Component LIKE '%" + this.txt_search.Text + "%'  And settype LIKE '%" + this.cmb_Model.Text + "%' And Reg_Date LIKE '" + this.cmb_year.Text + "%' And guarantycom LIKE '" + this.cmb_gurantee.Text + "%' And Repaired = 0 And Delivered = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    foreach (DataGridViewRow row16 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row16.Cells[13].Value.ToString() != "") && !System.Convert.ToBoolean(row16.Cells[0x17].Value))
                        {
                            row16.DefaultCellStyle.BackColor = Color.FromArgb(180, 210, 0xff);
                        }
                    }
                    foreach (DataGridViewRow row17 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if (row17.Cells[13].Value.ToString() == "")
                        {
                            row17.DefaultCellStyle.BackColor = Color.FromArgb(0xff, 200, 200);
                        }
                    }
                    foreach (DataGridViewRow row18 in (IEnumerable) this.RidWmqQhaZ.Rows)
                    {
                        if ((row18.Cells[13].Value.ToString() != "") && System.Convert.ToBoolean(row18.Cells[0x17].Value))
                        {
                            row18.DefaultCellStyle.BackColor = Color.FromArgb(220, 220, 220);
                        }
                    }
                    this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                    this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                    this.Cursor = Cursors.Arrow;
                }
                catch
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("برنامه با مشکل مواجه شده است");
                }
            }
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                this.lbl_Number.Text = System.Convert.ToString(this.RidWmqQhaZ.RowCount);
                this.RidWmqQhaZ.Sort(this.RidWmqQhaZ.Columns[0], ListSortDirection.Descending);
                this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
                this.class2_0.method_3("SELECT Namemodel FROM Television", this.cmb_gurantee);
                this.RidWmqQhaZ.ForeColor = Color.FromArgb(0xe5, 0xcc, 0xff);
                PersianCalendar calendar = new PersianCalendar();
                this.string_1 = calendar.GetYear(DateTime.Now).ToString();
                this.cmb_year.Text = "";
                string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Webservice", "tryactive").ToString();
                if (str != null)
                {
                    this.cmb_search.SelectedIndex = System.Convert.ToInt32(str);
                }
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
            }
            catch (Exception exception)
            {
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_search_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((this.cmb_search.SelectedIndex == 1) && !char.IsDigit(e.KeyChar)) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_search_TextChanged(object sender, EventArgs e)
        {
            this.searchclass();
        }
    }
}

