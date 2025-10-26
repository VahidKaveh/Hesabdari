namespace Mobile_Accounting
{
    using Atf.UI;
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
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

    public class Frm_EditTotalOrderinfo1 : Form
    {
        private TableLayoutPanel AjgGgrJiIf;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_Enseraf;
        private RadButton btn_Save;
        private CheckBoxX chk_orderback;
        private CheckBox chkbox_elamhazineh;
        private CheckBoxX chkbox_Reset;
        private Class2 class2_0;
        private ComboBox comboBox1;
        private Label cpwGeyBit6;
        private DatabaseDataSet databaseDataSet_0;
        private DateTimeSelector date_tahvilmoved;
        private DateTimeSelector dateTime_guarantee;
        private DataGridView dgv_comused;
        private RadDropDownList dropdown_guaranty;
        private string ggxbveaudC;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox9;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn idcomDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idrprmanDataGridViewTextBoxColumn;
        private int int_0;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label2;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
        private Label label27;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_Delivery;
        private DataGridViewTextBoxColumn lCsGoViqyG;
        private Label ldobDoGrhR;
        private ListBox listBox1;
        private MonitorTableAdapter monitorTableAdapter_0;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private OrdersTableAdapter ordersTableAdapter_0;
        private DataGridViewTextBoxColumn quantity1DataGridViewTextBoxColumn;
        private SqlConnection sqlConnection_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private DataGridViewTextBoxColumn sumpriceDataGridViewTextBoxColumn;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TextBox txt_Access;
        private System.Windows.Forms.TextBox txt_Barcode;
        private System.Windows.Forms.TextBox txt_ccost;
        private System.Windows.Forms.TextBox txt_Component;
        private System.Windows.Forms.TextBox txt_Cost;
        private System.Windows.Forms.TextBox txt_CtmName;
        private System.Windows.Forms.TextBox txt_Ctmphone;
        private System.Windows.Forms.TextBox txt_Date;
        private System.Windows.Forms.TextBox txt_DeliveryDate;
        private System.Windows.Forms.TextBox txt_Description;
        private System.Windows.Forms.TextBox txt_groupname;
        private System.Windows.Forms.TextBox txt_hazineh;
        private System.Windows.Forms.TextBox txt_MobSerial;
        private System.Windows.Forms.TextBox txt_Mobtype;
        private System.Windows.Forms.TextBox txt_OrderID;
        private System.Windows.Forms.TextBox txt_pishpar;
        private System.Windows.Forms.TextBox txt_Place;
        private System.Windows.Forms.TextBox txt_Problem;
        private System.Windows.Forms.TextBox txt_ramaz;
        private System.Windows.Forms.TextBox txt_RprDate;
        private System.Windows.Forms.TextBox txt_RprmanName;
        private System.Windows.Forms.TextBox txt_Services;
        private System.Windows.Forms.TextBox txt_Takhfif;
        private System.Windows.Forms.TextBox txt_Time;
        private DataGridViewTextBoxColumn wugGfPmJyi;

        public Frm_EditTotalOrderinfo1()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.string_4 = "";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                if ((Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Barcode= N'" + this.txt_Barcode.Text + "'")) > 0) && (this.txt_Barcode.Text != this.string_4))
                {
                    MessageBox.Show("بارکد وارد شده تکراری است.لطفا اصلاح نمایید");
                    return;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در چک کردن بارکد تکراری");
                return;
            }
            if (this.chkbox_Reset.Checked)
            {
                try
                {
                    PersianCalendar calendar;
                    string str = "";
                    if (MessageBox.Show("آيا براي تبديل اين سفارش به حالت تعمير نشده مطمئن هستيد؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) != DialogResult.Yes)
                    {
                        return;
                    }
                    int num2 = 0;
                    string str2 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + int.Parse(this.txt_OrderID.Text) + " ");
                    if ((str2 == "") | (str2 == null))
                    {
                        str2 = "0";
                    }
                    Class13.Class14 class2 = new Class13.Class14();
                    try
                    {
                        class2.method_0(string.Concat(new object[] { 
                            "update Orders set Mob_Type= N'", this.txt_Mobtype.Text, "',Brd_Serial= N'", this.txt_MobSerial.Text, "',Accessories= N'", this.txt_Access.Text, "',Problems= N'", this.txt_Problem.Text, "',txt_ramz= N'", this.txt_ramaz.Text, "',txt_123= N'", this.dateTime_guarantee.GetText("yyyy/MM/dd"), "',Services= N'", this.txt_Services.Text, "',guarantycom= N'", this.dropdown_guaranty.Text,
                            "',Description= N'", str, "',Repairman_ID='", num2, "',RCcost='", 0, "',TotalCost='", 0, "',Place_1= N'", str, "',Repaired_Date= '", str, "' ,Repaired='", 0, "',Component= N'", str,
                            "',ComTSPrice='", 0, "',Mandeh='", 0, "',Barcode= N'", this.txt_Barcode.Text, "',Takhfif='", 0, "',chk_11='", this.chkbox_elamhazineh.Checked, "',Richtext1= N'", this.date_tahvilmoved.GetText("yyyy/MM/dd"), "' WHERE ID=", int.Parse(this.txt_OrderID.Text)
                        }));
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "خطا - به دلیل درخواست های زیاد پردازش انجام نشد");
                        return;
                    }
                    if (str2 != "0")
                    {
                        try
                        {
                            this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str2 + " ");
                        }
                        catch
                        {
                        }
                    }
                    try
                    {
                        if (this.dgv_comused.RowCount <= 0)
                        {
                            goto Label_05C3;
                        }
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
                        int num3 = 0;
                    Label_03D7:
                        if (num3 >= this.dgv_comused.Rows.Count)
                        {
                            goto Label_0581;
                        }
                        int num4 = Convert.ToInt32(this.dgv_comused.Rows[num3].Cells[2].Value);
                        int num5 = Convert.ToInt32(this.dgv_comused.Rows[num3].Cells[4].Value);
                        int num6 = 0;
                        int num7 = 0;
                    Label_0446:
                        num6++;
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
                            int num8 = 0;
                            reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where id= N'" + num4 + "'", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num8 = Convert.ToInt32(reader["Com_Count"]);
                            }
                            reader.Close();
                            int num9 = Convert.ToInt32(num8) + num5;
                            command.CommandText = string.Concat(new object[] { "update Component set Com_Count= '", num9, "' WHERE ID=", num4 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            num7 = 1;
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
                            if (num6 > 5)
                            {
                                num7 = 1;
                            }
                        }
                        goto Label_0578;
                    Label_056D:
                        num3++;
                        goto Label_03D7;
                    Label_0578:
                        if (num7 == 0)
                        {
                            goto Label_0446;
                        }
                        goto Label_056D;
                    Label_0581:
                        this.class2_0.method_1("DELETE FROM Monitor where id_order=" + this.txt_OrderID.Text + " ");
                    }
                    catch (Exception exception3)
                    {
                        MessageBox.Show(exception3.Message + "ویرایش انجام شد ولی در برگشت تعداد قطعات استفاده شده به انبار خطایی رخ داده است");
                    }
                Label_05C3:
                    calendar = new PersianCalendar();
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
                    string str7 = "ویرایش سفارش تعمیری شماره " + this.txt_OrderID.Text;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                    MessageBox.Show("عمليات ويرايش با موفقيت انجام گرديد");
                    base.Close();
                    return;
                }
                catch
                {
                    MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
            }
            if (this.chk_orderback.Checked)
            {
                try
                {
                    PersianCalendar calendar2;
                    Class13.Class14 class4 = new Class13.Class14();
                    string str8 = "";
                    if (MessageBox.Show("آيا براي تبديل اين سفارش به حالت تعمير نشده مطمئن هستيد؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) != DialogResult.Yes)
                    {
                        return;
                    }
                    int num12 = 0;
                    string str9 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + int.Parse(this.txt_OrderID.Text));
                    if ((str9 == "") | (str9 == null))
                    {
                        str9 = "0";
                    }
                    double num13 = Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim());
                    double num14 = Convert.ToDouble(this.txt_Takhfif.Text.Replace(",", string.Empty).Trim());
                    double num15 = num13 - num14;
                    string str11 = this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + (this.txt_CtmName.Text + "-" + this.txt_Ctmphone.Text) + "'");
                    string str12 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str11, " and Vosool = ", 0, " and Order_ID = ", int.Parse(this.txt_OrderID.Text) }));
                    int num16 = Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str11, " and Vosool = ", 0, " and Order_ID = ", int.Parse(this.txt_OrderID.Text) })));
                    string str13 = "0";
                    if (num16 > 0)
                    {
                        str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str11, " and Vosool = ", 0, " and Order_ID = ", int.Parse(this.txt_OrderID.Text) }));
                    }
                    if (str12 == "")
                    {
                        str12 = "0";
                    }
                    double num17 = Convert.ToDouble(str12);
                    if (num17 > 0.0)
                    {
                        num15 -= num17;
                        this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str13 + " ");
                    }
                    if (this.comboBox1.Text == "")
                    {
                        try
                        {
                            string str14 = "پيش پرداخت سفارش شماره " + this.txt_OrderID.Text;
                            if (num15 != 0.0)
                            {
                                this.class2_0.method_1(string.Concat(new object[] { 
                                    "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID,Bedehkar,Vosool,ID_Essential) VALUES (", str11, ", N'", this.txt_CtmName.Text, "', '", num15, "', '", 1, "', '", this.txt_Date.Text, "', N'", str14, "', '", this.txt_OrderID.Text, "', '", 0,
                                    "', '", 0, "', '", 0, "')"
                                }));
                            }
                        }
                        catch
                        {
                            MessageBox.Show("خطا--بستانکاری این مشتری ثبت نشد-لطفا بستانکاری این مشتری به مبلغ " + num15 + " ریال را به  صورت دستی ثبت نمایید");
                        }
                    }
                    else
                    {
                        string str15 = "پيش پرداخت سفارش شماره " + this.txt_OrderID.Text;
                        if (num15 != 0.0)
                        {
                            this.class2_0.method_1(string.Concat(new object[] { 
                                "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID, Bedehkar,Vosool,ID_Essential) VALUES (", str11, ", N'", this.txt_CtmName.Text, "', '", num15, "', '", 1, "', '", this.txt_Date.Text, "', N'", str15, "', '", this.txt_OrderID.Text, "', '", 0,
                                "', '", 0, "', '", 0, "')"
                            }));
                        }
                    }
                    class4.method_0(string.Concat(new object[] { 
                        "update Orders set Mob_Type= N'", this.txt_Mobtype.Text, "',Brd_Serial= N'", this.txt_MobSerial.Text, "',Accessories= N'", this.txt_Access.Text, "',Problems= N'", this.txt_Problem.Text, "',txt_ramz= N'", this.txt_ramaz.Text, "',txt_123= N'", this.dateTime_guarantee.GetText("yyyy/MM/dd"), "',Services= N'", this.txt_Services.Text, "',guarantycom= N'", this.dropdown_guaranty.Text,
                        "',Description= N'", str8, "',Repairman_ID='", num12, "',RCcost='", 0, "',TotalCost='", 0, "',Place_1= N'", str8, "',Com_Cost='", 0, "',Repaired_Date='", str8, "' ,Repair_Cost='", 0,
                        "',Delivered_Date='", str8, "' ,Repaired='", 0, "',Delivered='", 0, "' ,Orderback='", 1, "',Component= N'", str8, "',ComTSPrice='", 0, "',Barcode= N'", this.txt_Barcode.Text, "',Mandeh='", 0,
                        "',Nashod='", 0, "',Bestankaramount='", num15, "',chk_11='", this.chkbox_elamhazineh.Checked, "',Richtext1= N'", this.date_tahvilmoved.GetText("yyyy/MM/dd"), "' WHERE ID=", int.Parse(this.txt_OrderID.Text)
                    }));
                    if (str9 != "0")
                    {
                        this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str9 + " ");
                    }
                    try
                    {
                        if (this.dgv_comused.RowCount <= 0)
                        {
                            goto Label_11C1;
                        }
                        SqlTransaction transaction2 = null;
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command3 = new SqlCommand {
                            Connection = connection2
                        };
                        connection2.Open();
                        transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                        SqlDataReader reader2 = null;
                        int num18 = 0;
                    Label_0FD5:
                        if (num18 >= this.dgv_comused.Rows.Count)
                        {
                            goto Label_117F;
                        }
                        int num19 = Convert.ToInt32(this.dgv_comused.Rows[num18].Cells[2].Value);
                        int num20 = Convert.ToInt32(this.dgv_comused.Rows[num18].Cells[4].Value);
                        int num21 = 0;
                        int num22 = 0;
                    Label_1044:
                        num21++;
                        connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        command3 = new SqlCommand {
                            Connection = connection2
                        };
                        connection2.Open();
                        transaction2 = connection2.BeginTransaction(IsolationLevel.Serializable);
                        try
                        {
                            int num23 = 0;
                            reader2 = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where id= N'" + num19 + "'", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                num23 = Convert.ToInt32(reader2["Com_Count"]);
                            }
                            reader2.Close();
                            int num24 = Convert.ToInt32(num23) + num20;
                            command3.CommandText = string.Concat(new object[] { "update Component set Com_Count= '", num24, "' WHERE ID=", num19 });
                            command3.Transaction = transaction2;
                            command3.ExecuteNonQuery();
                            transaction2.Commit();
                            num22 = 1;
                            connection2.Close();
                        }
                        catch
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
                            if (num21 > 5)
                            {
                                num22 = 1;
                            }
                        }
                        goto Label_1176;
                    Label_116B:
                        num18++;
                        goto Label_0FD5;
                    Label_1176:
                        if (num22 == 0)
                        {
                            goto Label_1044;
                        }
                        goto Label_116B;
                    Label_117F:
                        this.class2_0.method_1("DELETE FROM Monitor where id_order=" + this.txt_OrderID.Text + " ");
                    }
                    catch (Exception exception4)
                    {
                        MessageBox.Show(exception4.Message + "ویرایش انجام شد ولی در برگشت تعداد قطعات استفاده شده به انبار خطایی رخ داده است");
                    }
                Label_11C1:
                    calendar2 = new PersianCalendar();
                    string str16 = "";
                    string str17 = "";
                    int num25 = calendar2.GetMonth(DateTime.Now);
                    int num26 = calendar2.GetDayOfMonth(DateTime.Now);
                    if (num25 < 10)
                    {
                        str16 = "0";
                    }
                    if (num26 < 10)
                    {
                        str17 = "0";
                    }
                    string str18 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str16, calendar2.GetMonth(DateTime.Now), "/", str17, calendar2.GetDayOfMonth(DateTime.Now) });
                    string str19 = DateTime.Now.ToString("T");
                    string str20 = "ثبت برگشت سفارش تحویل شده شماره " + this.txt_OrderID.Text;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str18 + "', N'" + str19 + "', N'" + str20 + "' )");
                    MessageBox.Show("عمليات ويرايش با موفقيت انجام گرديد");
                    base.Close();
                    return;
                }
                catch
                {
                    MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
            }
            if (MessageBox.Show("آيا براي ذخيره تغييرات مطمئن هستيد؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                if ((((this.txt_pishpar.Text == "") | (this.txt_ccost.Text == "")) | (this.txt_hazineh.Text == "")) && this.txt_ccost.Enabled)
                {
                    MessageBox.Show("لطفا قسمت هايي که نياز به قيمت دارند را خالي نگذاريد.حداقل قيمت 0 ريال مي باشد");
                }
                else if ((this.comboBox1.Text == "") && this.comboBox1.Enabled)
                {
                    MessageBox.Show("شما تعميرکار اين سفارش را قبلا حذف نموده ايد.لطفا يکي از تعميرکاران را براي اين سفارش انتخاب نماييد");
                }
                else
                {
                    try
                    {
                        string str21 = this.txt_pishpar.Text.Replace(",", string.Empty).Trim();
                        string str22 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                        string str23 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                        string str24 = this.txt_ccost.Text.Replace(",", string.Empty).Trim();
                        string str25 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                        if (str25 == "")
                        {
                            str25 = "0";
                        }
                        if (this.comboBox1.Text == "")
                        {
                            this.int_0 = 0;
                        }
                        else
                        {
                            this.int_0 = Convert.ToInt32(this.comboBox1.Text.Remove(this.comboBox1.Text.IndexOf('-')));
                        }
                        SqlTransaction transaction3 = null;
                        SqlConnection connection3 = new SqlConnection();
                        try
                        {
                            connection3.ConnectionString = Class2.string_1;
                            SqlCommand command5 = new SqlCommand {
                                Connection = connection3
                            };
                            connection3.Open();
                            transaction3 = connection3.BeginTransaction(IsolationLevel.RepeatableRead);
                            SqlDataReader reader3 = null;
                            int num27 = 0;
                            string str26 = this.txt_pishpar.Text.Replace(",", string.Empty).Trim();
                            if (this.string_3 != str26)
                            {
                                string str27 = "";
                                double num28 = Convert.ToDouble(str26) - Convert.ToDouble(this.string_3);
                                try
                                {
                                    str27 = this.class2_0.method_5(string.Concat(new object[] { "SELECT ID FROM Bedehkar_Bestankar where Order_ID= N'", this.txt_OrderID.Text, "' And Amount= N'", this.string_3, "' And Vosool= N'", 0, "' And Bestankar= N'", 1, "' " }));
                                }
                                catch
                                {
                                }
                                try
                                {
                                    num27 = Convert.ToInt32(str27);
                                }
                                catch
                                {
                                    num27 = 0;
                                }
                                if (num27 > 0)
                                {
                                    if (str26 == "0")
                                    {
                                        this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str27 + " ");
                                    }
                                    else
                                    {
                                        command5.CommandText = string.Concat(new object[] { "update Bedehkar_Bestankar set Amount= N'", str26, "' WHERE ID=", int.Parse(str27) });
                                        command5.Transaction = transaction3;
                                        command5.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    string str28 = "ویرایش پیش پرداخت--ثبت پیش پرداخت سفارش شماره " + this.txt_OrderID.Text;
                                    if (this.string_3 == "0")
                                    {
                                        command5.CommandText = string.Concat(new object[] { 
                                            "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID,Vosool,Bedehkar) VALUES (", this.string_1, ", N'", this.txt_CtmName.Text, "', '", str26, "', '", 1, "', '", this.txt_Date.Text, "', N'", str28, "', '", this.txt_OrderID.Text, "', '", 0,
                                            "', '", 0, "')"
                                        });
                                        command5.Transaction = transaction3;
                                        command5.ExecuteNonQuery();
                                    }
                                }
                                reader3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                double num29 = 0.0;
                                while (reader3.Read())
                                {
                                    num29 = Convert.ToDouble(reader3["TMoney"]);
                                }
                                reader3.Close();
                                double num30 = num29 + num28;
                                command5.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num30) + "'  WHERE ID= 1 ";
                                command5.Transaction = transaction3;
                                command5.ExecuteNonQuery();
                                double num31 = 0.0;
                                int num32 = 0;
                                reader3 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                while (reader3.Read())
                                {
                                    num32 = Convert.ToInt32(reader3[0]);
                                }
                                reader3.Close();
                                if (num32 > 0)
                                {
                                    string str29 = "";
                                    double num33 = 0.0;
                                    try
                                    {
                                        reader3 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                        while (reader3.Read())
                                        {
                                            str29 = reader3[0].ToString();
                                        }
                                        reader3.Close();
                                        reader3 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str29 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                        while (reader3.Read())
                                        {
                                            num33 = Convert.ToDouble(reader3["Mandeh_Final"]);
                                        }
                                        reader3.Close();
                                    }
                                    catch
                                    {
                                        num33 = 0.0;
                                    }
                                    num31 = (Convert.ToDouble(num28) - Convert.ToDouble(0)) + Convert.ToDouble(num33);
                                }
                                if (num28 < 0.0)
                                {
                                    string str30 = "*ویرایش پیش پرداخت-برگشت تمام یا قسمتی از پیش پرداخت به مشتری*سفارش شماره" + this.txt_OrderID.Text;
                                    command5.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", this.string_1, ", N'", this.txt_CtmName.Text, "', '", num28, "', '", this.txt_Date.Text, "', '1', N'", str30, "', N'", this.txt_OrderID.Text, "', '', N'", 0, "', '0', N'", num31,
                                        "' )"
                                    });
                                    command5.Transaction = transaction3;
                                    command5.ExecuteNonQuery();
                                }
                                if (num28 > 0.0)
                                {
                                    string str31 = "*ویرایش پیش پرداخت-افزایش پیش پرداخت مشتری*سفارش شماره" + this.txt_OrderID.Text;
                                    command5.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", this.string_1, ", N'", this.txt_CtmName.Text, "', '", num28, "', '", this.txt_Date.Text, "', '1', N'", str31, "', N'", this.txt_OrderID.Text, "', '', N'", 0, "', '0', N'", num31,
                                        "' )"
                                    });
                                    command5.Transaction = transaction3;
                                    command5.ExecuteNonQuery();
                                }
                                transaction3.Commit();
                                connection3.Close();
                                MessageBox.Show("موجودی صندوق با توجه به پیش پرداخت جدید اصلاح شد");
                            }
                        }
                        catch (Exception exception5)
                        {
                            if (transaction3 != null)
                            {
                                transaction3.Rollback();
                            }
                            connection3.Close();
                            MessageBox.Show(exception5.Message + "خطا در ثبت پیش پرداخت ویرایش شده---تغییرات موردنظر بدون اعمال  تغییر در پیش پرداخت انجام می شود", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        Class13.Class14 class6 = new Class13.Class14();
                        string str32 = "1";
                        do
                        {
                            try
                            {
                                class6.method_0(string.Concat(new object[] { 
                                    "update Orders set Mob_Type= N'", this.txt_Mobtype.Text, "',Brd_Serial= N'", this.txt_MobSerial.Text, "',Accessories= N'", this.txt_Access.Text, "',Problems= N'", this.txt_Problem.Text, "',txt_ramz= N'", this.txt_ramaz.Text, "',txt_123= N'", this.dateTime_guarantee.GetText("yyyy/MM/dd"), "',Barcode= N'", this.txt_Barcode.Text, "',guarantycom= N'", this.dropdown_guaranty.Text,
                                    "',Services= N'", this.txt_Services.Text, "',Description= N'", this.txt_Description.Text, "',Servicecost='", str23, "',Bestankaramount='", str21, "',Repairman_ID='", this.int_0, "',RCcost='", str24, "',TotalCost='", str22, "',Place_1= N'", this.txt_Place.Text,
                                    "',Takhfif='", str25, "',chk_11='", this.chkbox_elamhazineh.Checked, "',Richtext1= N'", this.date_tahvilmoved.GetText("yyyy/MM/dd"), "' WHERE ID=", int.Parse(this.txt_OrderID.Text)
                                }));
                                str32 = "2";
                            }
                            catch
                            {
                            }
                            try
                            {
                                string str33 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + int.Parse(this.txt_OrderID.Text));
                                if ((str33 == "") | (str33 == null))
                                {
                                    str33 = "0";
                                }
                                if (str33 != "0")
                                {
                                    class6.method_0(string.Concat(new object[] { "update Soodcom set Number1= N'", this.int_0, "' WHERE ID=", str33 }));
                                }
                            }
                            catch
                            {
                            }
                        }
                        while (str32 == "1");
                        if (str22 != "")
                        {
                            if (str21 == "")
                            {
                                str21 = "0";
                            }
                            if (str22 != "0")
                            {
                                double num34 = (Convert.ToDouble(str22) - Convert.ToDouble(str25)) - Convert.ToDouble(str21);
                                string str34 = "1";
                                do
                                {
                                    try
                                    {
                                        class6.method_0(string.Concat(new object[] { "update Orders set Mandeh='", num34, "' WHERE ID=", int.Parse(this.txt_OrderID.Text) }));
                                        str34 = "2";
                                    }
                                    catch
                                    {
                                    }
                                }
                                while (str34 == "1");
                            }
                        }
                        PersianCalendar calendar3 = new PersianCalendar();
                        string str35 = "";
                        string str36 = "";
                        int num35 = calendar3.GetMonth(DateTime.Now);
                        int num36 = calendar3.GetDayOfMonth(DateTime.Now);
                        if (num35 < 10)
                        {
                            str35 = "0";
                        }
                        if (num36 < 10)
                        {
                            str36 = "0";
                        }
                        string str37 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str35, calendar3.GetMonth(DateTime.Now), "/", str36, calendar3.GetDayOfMonth(DateTime.Now) });
                        string str38 = DateTime.Now.ToString("T");
                        string str39 = "ویرایش سفارش تعمیری شماره " + this.txt_OrderID.Text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str37 + "', N'" + str38 + "', N'" + str39 + "' )");
                        MessageBox.Show("عمليات ويرايش با موفقيت انجام گرديد");
                        base.Close();
                    }
                    catch
                    {
                        MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
        }

        private void chk_orderback_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void chkbox_Reset_CheckedChanged(object sender, EventArgs e)
        {
            if (this.string_3 != this.txt_pishpar.Text.Replace(",", string.Empty).Trim())
            {
                if (this.chkbox_Reset.Checked)
                {
                    MessageBox.Show("شما با ویرایش پیش پرداخت باید ابتدا تغییرات را ذخیره نمایید و سپس برای تبدیل سفارش به تعمیر نشده از این گزینه استفاده نمایید");
                }
                this.chkbox_Reset.Checked = false;
            }
            if (this.chkbox_Reset.Checked)
            {
                this.txt_pishpar.Enabled = false;
            }
            else
            {
                this.txt_pishpar.Enabled = true;
            }
        }

        private void date_tahvilmoved_Click(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void dropdown_guaranty_TextChanged(object sender, EventArgs e)
        {
            if ((this.dropdown_guaranty.Text == "") | (this.dropdown_guaranty.Text == null))
            {
                this.dateTime_guarantee.Value = null;
                this.dateTime_guarantee.Enabled = false;
            }
            else
            {
                this.dateTime_guarantee.Text = this.ggxbveaudC;
                this.dateTime_guarantee.Enabled = true;
            }
        }

        private void Frm_EditTotalOrderinfo1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_EditTotalOrderinfo1_Load(object sender, EventArgs e)
        {
            this.monitorTableAdapter_0.Fill(this.databaseDataSet_0.Monitor);
            this.txt_pishpar.MaxLength = 0x13;
            this.txt_hazineh.MaxLength = 0x13;
            this.txt_ccost.MaxLength = 0x13;
            this.txt_Takhfif.MaxLength = 0x13;
            try
            {
                SqlCommand command = new SqlCommand("SELECT * FROM Television ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.dropdown_guaranty.DataSource = null;
                this.dropdown_guaranty.DataSource = table;
                this.dropdown_guaranty.DisplayMember = "Namemodel";
                this.dropdown_guaranty.ValueMember = "ID";
                this.dropdown_guaranty.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.dropdown_guaranty.Text = null;
                this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                this.txt_ramaz.Text = this.class2_0.method_5("SELECT txt_ramz FROM Orders where id = N'" + this.txt_OrderID.Text + "'");
                this.dropdown_guaranty.Text = this.class2_0.method_5("SELECT guarantycom FROM Orders where id = N'" + this.txt_OrderID.Text + "'");
                this.dateTime_guarantee.Text = this.class2_0.method_5("SELECT txt_123 FROM Orders where id = N'" + this.txt_OrderID.Text + "'");
                this.ggxbveaudC = this.dateTime_guarantee.GetText("yyyy/MM/dd");
                if ((this.dropdown_guaranty.Text == "") | (this.dropdown_guaranty.Text == null))
                {
                    this.dateTime_guarantee.Enabled = false;
                }
                else
                {
                    this.dateTime_guarantee.Enabled = true;
                }
                this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.comboBox1);
                this.comboBox1.Text = this.string_2 + "-" + this.txt_RprmanName.Text;
                if (this.txt_RprmanName.Text == "")
                {
                    this.comboBox1.Enabled = false;
                }
                if (this.txt_RprDate.Text == "")
                {
                    this.txt_Description.ReadOnly = true;
                    this.txt_Place.ReadOnly = true;
                    this.comboBox1.Enabled = false;
                    this.txt_ccost.Enabled = false;
                    this.txt_hazineh.Enabled = true;
                    this.txt_Cost.Enabled = true;
                    this.txt_Cost.ReadOnly = false;
                    this.txt_Takhfif.Enabled = false;
                    this.chkbox_Reset.Enabled = false;
                }
                if (this.lbl_Delivery.Text == "این سفارش به مشتری تحویل داده شده است")
                {
                    this.lbl_Delivery.ForeColor = Color.Blue;
                    this.txt_Access.ReadOnly = true;
                    this.txt_MobSerial.ReadOnly = true;
                    this.txt_Description.ReadOnly = true;
                    this.txt_Mobtype.ReadOnly = true;
                    this.txt_Place.ReadOnly = true;
                    this.txt_Problem.ReadOnly = true;
                    this.comboBox1.Enabled = false;
                    this.txt_Services.ReadOnly = true;
                    this.txt_ccost.ReadOnly = true;
                    this.txt_hazineh.ReadOnly = true;
                    this.txt_pishpar.ReadOnly = true;
                    this.chkbox_Reset.Enabled = false;
                    this.btn_Save.Enabled = true;
                    this.chk_orderback.Enabled = true;
                    this.txt_Takhfif.ReadOnly = true;
                    this.txt_ramaz.ReadOnly = true;
                    this.dropdown_guaranty.Enabled = false;
                    this.dateTime_guarantee.Enabled = false;
                }
                string str = this.class2_0.method_5("SELECT Takhfif FROM Orders where ID= " + int.Parse(this.txt_OrderID.Text) + " ");
                this.txt_Takhfif.Text = str;
                if (this.chk_orderback.Enabled)
                {
                    this.chk_orderback.Cursor = Cursors.Hand;
                }
                if (this.chkbox_Reset.Enabled)
                {
                    this.chkbox_Reset.Cursor = Cursors.Hand;
                }
                if (this.txt_Barcode.Text == "")
                {
                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + "Saeedfazelivarzaneh" + "'", new object[0]);
                }
                else
                {
                    this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_Barcode.Text + "'", new object[0]);
                }
                this.string_4 = this.txt_Barcode.Text;
            }
            catch (Exception exception)
            {
                this.sqlConnection_0.Close();
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                base.Close();
            }
            this.string_3 = this.txt_pishpar.Text.Replace(",", string.Empty).Trim();
            try
            {
                this.listBox1.Items.Clear();
                if ((this.string_0 != "") | (this.string_0 != null))
                {
                    foreach (string str3 in this.string_0.Split(new string[] { "\r\n" }, StringSplitOptions.None))
                    {
                        if ((str3 != "") | (str3 != null))
                        {
                            this.listBox1.Items.Add(str3);
                        }
                    }
                }
            }
            catch
            {
            }
            this.bindingSource_1.Filter = string.Format("Convert(id_order, 'System.String') LIKE '" + this.txt_OrderID.Text + "' ", new object[0]);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_EditTotalOrderinfo1));
            this.date_tahvilmoved = new DateTimeSelector();
            this.label27 = new Label();
            this.txt_groupname = new System.Windows.Forms.TextBox();
            this.label26 = new Label();
            this.dropdown_guaranty = new RadDropDownList();
            this.label24 = new Label();
            this.label25 = new Label();
            this.dateTime_guarantee = new DateTimeSelector();
            this.txt_ramaz = new System.Windows.Forms.TextBox();
            this.label23 = new Label();
            this.txt_Barcode = new System.Windows.Forms.TextBox();
            this.label22 = new Label();
            this.txt_pishpar = new System.Windows.Forms.TextBox();
            this.label16 = new Label();
            this.txt_Ctmphone = new System.Windows.Forms.TextBox();
            this.label15 = new Label();
            this.txt_Time = new System.Windows.Forms.TextBox();
            this.txt_Date = new System.Windows.Forms.TextBox();
            this.txt_Services = new System.Windows.Forms.TextBox();
            this.txt_Access = new System.Windows.Forms.TextBox();
            this.txt_Problem = new System.Windows.Forms.TextBox();
            this.txt_MobSerial = new System.Windows.Forms.TextBox();
            this.txt_Mobtype = new System.Windows.Forms.TextBox();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.txt_OrderID = new System.Windows.Forms.TextBox();
            this.label9 = new Label();
            this.label8 = new Label();
            this.label7 = new Label();
            this.label6 = new Label();
            this.label5 = new Label();
            this.label4 = new Label();
            this.ldobDoGrhR = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.groupBox9 = new GroupBox();
            this.chkbox_elamhazineh = new CheckBox();
            this.label10 = new Label();
            this.groupBox1 = new GroupBox();
            this.listBox1 = new ListBox();
            this.cpwGeyBit6 = new Label();
            this.txt_Description = new System.Windows.Forms.TextBox();
            this.label11 = new Label();
            this.txt_Takhfif = new System.Windows.Forms.TextBox();
            this.label21 = new Label();
            this.comboBox1 = new ComboBox();
            this.txt_hazineh = new System.Windows.Forms.TextBox();
            this.label18 = new Label();
            this.txt_ccost = new System.Windows.Forms.TextBox();
            this.label17 = new Label();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.txt_RprDate = new System.Windows.Forms.TextBox();
            this.txt_Cost = new System.Windows.Forms.TextBox();
            this.label12 = new Label();
            this.label14 = new Label();
            this.label13 = new Label();
            this.txt_RprmanName = new System.Windows.Forms.TextBox();
            this.groupBox2 = new GroupBox();
            this.txt_Place = new System.Windows.Forms.TextBox();
            this.label20 = new Label();
            this.txt_DeliveryDate = new System.Windows.Forms.TextBox();
            this.lbl_Delivery = new Label();
            this.label19 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Save = new RadButton();
            this.chkbox_Reset = new CheckBoxX();
            this.chk_orderback = new CheckBoxX();
            this.groupBox3 = new GroupBox();
            this.groupBox4 = new GroupBox();
            this.groupBox5 = new GroupBox();
            this.AjgGgrJiIf = new TableLayoutPanel();
            this.tableLayoutPanel2 = new TableLayoutPanel();
            this.tableLayoutPanel3 = new TableLayoutPanel();
            this.groupBox7 = new GroupBox();
            this.groupBox6 = new GroupBox();
            this.dgv_comused = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idcomDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.wugGfPmJyi = new DataGridViewTextBoxColumn();
            this.quantity1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.lCsGoViqyG = new DataGridViewTextBoxColumn();
            this.sumpriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idrprmanDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.monitorTableAdapter_0 = new MonitorTableAdapter();
            this.dropdown_guaranty.BeginInit();
            this.groupBox9.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Save.BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.AjgGgrJiIf.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((ISupportInitialize) this.dgv_comused).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            base.SuspendLayout();
            this.date_tahvilmoved.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_tahvilmoved.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.date_tahvilmoved.Location = new Point(0xd3, 0x9f);
            this.date_tahvilmoved.Name = "date_tahvilmoved";
            this.date_tahvilmoved.RightToLeft = RightToLeft.No;
            this.date_tahvilmoved.Size = new Size(0x87, 0x1c);
            this.date_tahvilmoved.TabIndex = 0x3e;
            this.date_tahvilmoved.UsePersianFormat = true;
            this.date_tahvilmoved.Click += new EventHandler(this.date_tahvilmoved_Click);
            this.label27.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label27.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label27.Location = new Point(0x160, 0xa3);
            this.label27.Name = "label27";
            this.label27.Size = new Size(0x47, 0x15);
            this.label27.TabIndex = 0x3d;
            this.label27.Text = "موعد تحویل:";
            this.label27.TextAlign = ContentAlignment.TopRight;
            this.txt_groupname.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_groupname.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_groupname.Location = new Point(6, 0x30);
            this.txt_groupname.Multiline = true;
            this.txt_groupname.Name = "txt_groupname";
            this.txt_groupname.ReadOnly = true;
            this.txt_groupname.Size = new Size(210, 0x20);
            this.txt_groupname.TabIndex = 0x1b;
            this.txt_groupname.TextAlign = HorizontalAlignment.Center;
            this.label26.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label26.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label26.Location = new Point(0xdb, 0x35);
            this.label26.Name = "label26";
            this.label26.Size = new Size(0x4d, 0x15);
            this.label26.TabIndex = 0x1c;
            this.label26.Text = "گروه دستگاه:";
            this.label26.TextAlign = ContentAlignment.TopRight;
            this.dropdown_guaranty.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.dropdown_guaranty.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.dropdown_guaranty.AutoSize = false;
            this.dropdown_guaranty.BackColor = SystemColors.Control;
            this.dropdown_guaranty.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.dropdown_guaranty.ForeColor = Color.Black;
            this.dropdown_guaranty.Location = new Point(0xd3, 190);
            this.dropdown_guaranty.Name = "dropdown_guaranty";
            this.dropdown_guaranty.RightToLeft = RightToLeft.Yes;
            this.dropdown_guaranty.RootElement.Alignment = ContentAlignment.TopLeft;
            this.dropdown_guaranty.RootElement.AutoSize = false;
            this.dropdown_guaranty.RootElement.CanFocus = true;
            this.dropdown_guaranty.Size = new Size(0x87, 0x1d);
            this.dropdown_guaranty.TabIndex = 60;
            this.dropdown_guaranty.TextChanged += new EventHandler(this.dropdown_guaranty_TextChanged);
            this.dropdown_guaranty.Enter += new EventHandler(this.txt_Description_Enter);
            this.label24.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label24.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label24.Location = new Point(0x160, 0xc4);
            this.label24.Name = "label24";
            this.label24.Size = new Size(0x30, 0x15);
            this.label24.TabIndex = 0x3b;
            this.label24.Text = "گارانتی:";
            this.label24.TextAlign = ContentAlignment.TopRight;
            this.label24.Click += new EventHandler(this.label24_Click);
            this.label25.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label25.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label25.Location = new Point(0x91, 0xc3);
            this.label25.Name = "label25";
            this.label25.Size = new Size(0x3a, 0x15);
            this.label25.TabIndex = 0x39;
            this.label25.Text = "تاریخ اتمام:";
            this.dateTime_guarantee.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.dateTime_guarantee.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.dateTime_guarantee.Location = new Point(0x1f, 0xbd);
            this.dateTime_guarantee.Name = "dateTime_guarantee";
            this.dateTime_guarantee.RightToLeft = RightToLeft.No;
            this.dateTime_guarantee.Size = new Size(110, 0x1c);
            this.dateTime_guarantee.TabIndex = 0x38;
            this.dateTime_guarantee.UsePersianFormat = true;
            this.txt_ramaz.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_ramaz.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_ramaz.Location = new Point(6, 0x65);
            this.txt_ramaz.Multiline = true;
            this.txt_ramaz.Name = "txt_ramaz";
            this.txt_ramaz.Size = new Size(0x14c, 0x2f);
            this.txt_ramaz.TabIndex = 0x18;
            this.txt_ramaz.Enter += new EventHandler(this.txt_Description_Enter);
            this.label23.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label23.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label23.Location = new Point(0x155, 0x69);
            this.label23.Name = "label23";
            this.label23.Size = new Size(0x57, 0x15);
            this.label23.TabIndex = 0x17;
            this.label23.Text = "توضیحات متفرقه:";
            this.label23.TextAlign = ContentAlignment.TopRight;
            this.txt_Barcode.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Barcode.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Barcode.Location = new Point(6, 14);
            this.txt_Barcode.Name = "txt_Barcode";
            this.txt_Barcode.RightToLeft = RightToLeft.No;
            this.txt_Barcode.Size = new Size(0xc0, 0x1b);
            this.txt_Barcode.TabIndex = 1;
            this.txt_Barcode.TextAlign = HorizontalAlignment.Center;
            this.txt_Barcode.TextChanged += new EventHandler(this.txt_Barcode_TextChanged);
            this.label22.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label22.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label22.Location = new Point(0xca, 0x10);
            this.label22.Name = "label22";
            this.label22.Size = new Size(40, 0x15);
            this.label22.TabIndex = 0x16;
            this.label22.Text = "بارکد:";
            this.label22.TextAlign = ContentAlignment.TopRight;
            this.txt_pishpar.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_pishpar.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_pishpar.Location = new Point(6, 0xbc);
            this.txt_pishpar.Name = "txt_pishpar";
            this.txt_pishpar.Size = new Size(0xc0, 0x1b);
            this.txt_pishpar.TabIndex = 6;
            this.txt_pishpar.TextAlign = HorizontalAlignment.Center;
            this.txt_pishpar.TextChanged += new EventHandler(this.txt_pishpar_TextChanged);
            this.txt_pishpar.KeyPress += new KeyPressEventHandler(this.txt_pishpar_KeyPress);
            this.label16.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label16.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(200, 0xbf);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x45, 0x15);
            this.label16.TabIndex = 20;
            this.label16.Text = "پیش پرداخت:";
            this.label16.TextAlign = ContentAlignment.TopRight;
            this.txt_Ctmphone.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Ctmphone.BackColor = SystemColors.Control;
            this.txt_Ctmphone.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Ctmphone.ForeColor = SystemColors.WindowText;
            this.txt_Ctmphone.Location = new Point(6, 0x52);
            this.txt_Ctmphone.Name = "txt_Ctmphone";
            this.txt_Ctmphone.ReadOnly = true;
            this.txt_Ctmphone.Size = new Size(0xc0, 0x1b);
            this.txt_Ctmphone.TabIndex = 0x13;
            this.txt_Ctmphone.TabStop = false;
            this.txt_Ctmphone.TextAlign = HorizontalAlignment.Center;
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label15.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0xca, 0x54);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0x23, 0x15);
            this.label15.TabIndex = 0x12;
            this.label15.Text = "تلفن:";
            this.label15.TextAlign = ContentAlignment.TopRight;
            this.txt_Time.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Time.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(30, 14);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.ReadOnly = true;
            this.txt_Time.Size = new Size(0x7c, 0x1b);
            this.txt_Time.TabIndex = 0x11;
            this.txt_Time.TabStop = false;
            this.txt_Time.TextAlign = HorizontalAlignment.Center;
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0xc9, 14);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x8d, 0x1b);
            this.txt_Date.TabIndex = 0x10;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.txt_Services.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Services.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Services.Location = new Point(6, 0x2f);
            this.txt_Services.Multiline = true;
            this.txt_Services.Name = "txt_Services";
            this.txt_Services.ReadOnly = true;
            this.txt_Services.Size = new Size(0x150, 50);
            this.txt_Services.TabIndex = 7;
            this.txt_Services.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_Access.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Access.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Access.Location = new Point(6, 0x72);
            this.txt_Access.Multiline = true;
            this.txt_Access.Name = "txt_Access";
            this.txt_Access.Size = new Size(0xc0, 0x3e);
            this.txt_Access.TabIndex = 5;
            this.txt_Access.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_Problem.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Problem.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Problem.Location = new Point(6, 0xa1);
            this.txt_Problem.Multiline = true;
            this.txt_Problem.Name = "txt_Problem";
            this.txt_Problem.Size = new Size(210, 0x38);
            this.txt_Problem.TabIndex = 4;
            this.txt_Problem.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_MobSerial.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_MobSerial.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_MobSerial.Location = new Point(6, 0x81);
            this.txt_MobSerial.Multiline = true;
            this.txt_MobSerial.Name = "txt_MobSerial";
            this.txt_MobSerial.RightToLeft = RightToLeft.No;
            this.txt_MobSerial.Size = new Size(210, 0x1d);
            this.txt_MobSerial.TabIndex = 3;
            this.txt_MobSerial.TextAlign = HorizontalAlignment.Center;
            this.txt_Mobtype.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Mobtype.Font = new Font("Tahoma", 9.75f);
            this.txt_Mobtype.Location = new Point(6, 0x53);
            this.txt_Mobtype.Multiline = true;
            this.txt_Mobtype.Name = "txt_Mobtype";
            this.txt_Mobtype.Size = new Size(210, 0x2a);
            this.txt_Mobtype.TabIndex = 2;
            this.txt_Mobtype.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(6, 0x30);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.ReadOnly = true;
            this.txt_CtmName.Size = new Size(0xc0, 0x1b);
            this.txt_CtmName.TabIndex = 10;
            this.txt_CtmName.TabStop = false;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_OrderID.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_OrderID.Location = new Point(6, 14);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.ReadOnly = true;
            this.txt_OrderID.Size = new Size(210, 0x1b);
            this.txt_OrderID.TabIndex = 9;
            this.txt_OrderID.TabStop = false;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label9.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x9b, 0x10);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x2c, 0x15);
            this.label9.TabIndex = 8;
            this.label9.Text = "ساعت:";
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label8.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x158, 0x10);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x34, 0x15);
            this.label8.TabIndex = 7;
            this.label8.Text = "تاریخ ثبت:";
            this.label8.TextAlign = ContentAlignment.TopRight;
            this.label7.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label7.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x158, 0x36);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x49, 0x15);
            this.label7.TabIndex = 6;
            this.label7.Text = "سایر خدمات:";
            this.label7.TextAlign = ContentAlignment.TopRight;
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xca, 0x72);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x33, 0x15);
            this.label6.TabIndex = 5;
            this.label6.Text = "متعلقات:";
            this.label6.TextAlign = ContentAlignment.TopRight;
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0xdb, 0xa2);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x25, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "ایراد:";
            this.label5.TextAlign = ContentAlignment.TopRight;
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xdb, 0x83);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x4d, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "سریال دستگاه:";
            this.label4.TextAlign = ContentAlignment.TopRight;
            this.ldobDoGrhR.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.ldobDoGrhR.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.ldobDoGrhR.Location = new Point(0xdb, 0x55);
            this.ldobDoGrhR.Name = "label3";
            this.ldobDoGrhR.Size = new Size(70, 0x15);
            this.ldobDoGrhR.TabIndex = 2;
            this.ldobDoGrhR.Text = "مدل دستگاه:";
            this.ldobDoGrhR.TextAlign = ContentAlignment.TopRight;
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xca, 50);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label2.TextAlign = ContentAlignment.TopRight;
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xdb, 0x10);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x3e, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد سفارش:";
            this.label1.TextAlign = ContentAlignment.TopRight;
            this.groupBox9.Controls.Add(this.chkbox_elamhazineh);
            this.groupBox9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox9.Location = new Point(7, 0x97);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new Size(0xa3, 0x24);
            this.groupBox9.TabIndex = 0x25;
            this.groupBox9.TabStop = false;
            this.chkbox_elamhazineh.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chkbox_elamhazineh.AutoSize = true;
            this.chkbox_elamhazineh.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_elamhazineh.Location = new Point(15, 14);
            this.chkbox_elamhazineh.Name = "chkbox_elamhazineh";
            this.chkbox_elamhazineh.Size = new Size(0x8a, 0x11);
            this.chkbox_elamhazineh.TabIndex = 0x1f;
            this.chkbox_elamhazineh.Text = "اعلام هزینه قبل از تعمیر";
            this.chkbox_elamhazineh.UseVisualStyleBackColor = true;
            this.label10.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label10.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x123, 0x47);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x51, 0x15);
            this.label10.TabIndex = 9;
            this.label10.Text = "قطعات مصرفی:";
            this.label10.TextAlign = ContentAlignment.TopRight;
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.listBox1);
            this.groupBox1.Controls.Add(this.cpwGeyBit6);
            this.groupBox1.Controls.Add(this.txt_Description);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x152, 0x9c);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.listBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.listBox1.BackColor = SystemColors.Control;
            this.listBox1.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new Point(7, 0x11);
            this.listBox1.Name = "listBox1";
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new Size(0xf7, 0x40);
            this.listBox1.TabIndex = 30;
            this.cpwGeyBit6.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cpwGeyBit6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.cpwGeyBit6.Location = new Point(0x101, 0x15);
            this.cpwGeyBit6.Name = "label28";
            this.cpwGeyBit6.Size = new Size(0x4a, 0x2f);
            this.cpwGeyBit6.TabIndex = 0x1d;
            this.cpwGeyBit6.Text = "عملیات انجام شده بر روی دستگاه:";
            this.cpwGeyBit6.TextAlign = ContentAlignment.TopRight;
            this.txt_Description.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_Description.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Description.Location = new Point(6, 0x60);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new Size(0xf8, 0x36);
            this.txt_Description.TabIndex = 12;
            this.txt_Description.Enter += new EventHandler(this.txt_Description_Enter);
            this.label11.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label11.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x100, 0x62);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x34, 0x15);
            this.label11.TabIndex = 12;
            this.label11.Text = "توضیحات:";
            this.txt_Takhfif.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Takhfif.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Takhfif.Location = new Point(10, 80);
            this.txt_Takhfif.Name = "txt_Takhfif";
            this.txt_Takhfif.RightToLeft = RightToLeft.No;
            this.txt_Takhfif.Size = new Size(0x94, 0x1b);
            this.txt_Takhfif.TabIndex = 11;
            this.txt_Takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_Takhfif.TextChanged += new EventHandler(this.txt_Takhfif_TextChanged);
            this.txt_Takhfif.KeyPress += new KeyPressEventHandler(this.txt_Takhfif_KeyPress);
            this.label21.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label21.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label21.Location = new Point(0xa2, 0x52);
            this.label21.Name = "label21";
            this.label21.Size = new Size(0x47, 0x15);
            this.label21.TabIndex = 0x1b;
            this.label21.Text = "مبلغ تخفیف:";
            this.label21.TextAlign = ContentAlignment.TopRight;
            this.comboBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(0x11, 40);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0x110, 0x1c);
            this.comboBox1.TabIndex = 8;
            this.txt_hazineh.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_hazineh.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(10, 0x2e);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.ReadOnly = true;
            this.txt_hazineh.RightToLeft = RightToLeft.No;
            this.txt_hazineh.Size = new Size(0x94, 0x1b);
            this.txt_hazineh.TabIndex = 10;
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.txt_hazineh.KeyUp += new KeyEventHandler(this.txt_hazineh_KeyUp);
            this.label18.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label18.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(0xa3, 0x2f);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x4c, 0x15);
            this.label18.TabIndex = 0x18;
            this.label18.Text = "هزینه خدمات:";
            this.label18.TextAlign = ContentAlignment.TopRight;
            this.txt_ccost.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_ccost.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_ccost.Location = new Point(10, 12);
            this.txt_ccost.Name = "txt_ccost";
            this.txt_ccost.RightToLeft = RightToLeft.No;
            this.txt_ccost.Size = new Size(0x94, 0x1b);
            this.txt_ccost.TabIndex = 9;
            this.txt_ccost.TextAlign = HorizontalAlignment.Center;
            this.txt_ccost.TextChanged += new EventHandler(this.txt_ccost_TextChanged);
            this.txt_ccost.KeyPress += new KeyPressEventHandler(this.txt_ccost_KeyPress);
            this.txt_ccost.KeyUp += new KeyEventHandler(this.txt_ccost_KeyUp);
            this.label17.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label17.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0xa2, 13);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x83, 0x15);
            this.label17.TabIndex = 0x16;
            this.label17.Text = "اجرت تعمیر+هزینه قطعات:";
            this.label17.TextAlign = ContentAlignment.TopRight;
            this.label17.Click += new EventHandler(this.label17_Click);
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.txt_Component.Font = new Font("Tahoma", 8.75f);
            this.txt_Component.Location = new Point(6, 0x47);
            this.txt_Component.Multiline = true;
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.ReadOnly = true;
            this.txt_Component.ScrollBars = ScrollBars.Both;
            this.txt_Component.Size = new Size(0x119, 0x4e);
            this.txt_Component.TabIndex = 0x15;
            this.txt_Component.TabStop = false;
            this.txt_RprDate.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprDate.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_RprDate.Location = new Point(0x11, 11);
            this.txt_RprDate.Name = "txt_RprDate";
            this.txt_RprDate.ReadOnly = true;
            this.txt_RprDate.Size = new Size(0x110, 0x1b);
            this.txt_RprDate.TabIndex = 0x12;
            this.txt_RprDate.TabStop = false;
            this.txt_RprDate.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_Cost.BackColor = Color.MistyRose;
            this.txt_Cost.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(10, 0x72);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.ReadOnly = true;
            this.txt_Cost.RightToLeft = RightToLeft.No;
            this.txt_Cost.Size = new Size(0x94, 0x1b);
            this.txt_Cost.TabIndex = 0x13;
            this.txt_Cost.TabStop = false;
            this.txt_Cost.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.label12.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label12.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(290, 15);
            this.label12.Name = "label12";
            this.label12.Size = new Size(60, 0x15);
            this.label12.TabIndex = 11;
            this.label12.Text = "تاریخ تعمیر:";
            this.label14.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label14.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(290, 40);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x47, 0x15);
            this.label14.TabIndex = 9;
            this.label14.Text = "نام تعمیرکار:";
            this.label14.TextAlign = ContentAlignment.TopRight;
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label13.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0xa3, 0x73);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x54, 0x15);
            this.label13.TabIndex = 10;
            this.label13.Text = "هزینه کل تعمیر:";
            this.label13.TextAlign = ContentAlignment.TopRight;
            this.txt_RprmanName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanName.Location = new Point(0x427, 0x1a7);
            this.txt_RprmanName.Name = "txt_RprmanName";
            this.txt_RprmanName.ReadOnly = true;
            this.txt_RprmanName.Size = new Size(0x158, 0x1d);
            this.txt_RprmanName.TabIndex = 0x13;
            this.txt_RprmanName.TabStop = false;
            this.txt_RprmanName.TextAlign = HorizontalAlignment.Center;
            this.txt_RprmanName.Visible = false;
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.txt_Place);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.txt_DeliveryDate);
            this.groupBox2.Controls.Add(this.lbl_Delivery);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(4, 0x197);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x400, 0x33);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "وضعیت تحویل";
            this.groupBox2.Enter += new EventHandler(this.groupBox2_Enter);
            this.txt_Place.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Place.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Place.Location = new Point(760, 0x11);
            this.txt_Place.Name = "txt_Place";
            this.txt_Place.RightToLeft = RightToLeft.No;
            this.txt_Place.Size = new Size(0x62, 0x1b);
            this.txt_Place.TabIndex = 13;
            this.txt_Place.TextAlign = HorizontalAlignment.Center;
            this.label20.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label20.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label20.Location = new Point(0x35b, 0x16);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x52, 0x15);
            this.label20.TabIndex = 0x1a;
            this.label20.Text = "قفسه نگهداری:";
            this.txt_DeliveryDate.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_DeliveryDate.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_DeliveryDate.Location = new Point(0x23c, 0x11);
            this.txt_DeliveryDate.Name = "txt_DeliveryDate";
            this.txt_DeliveryDate.ReadOnly = true;
            this.txt_DeliveryDate.Size = new Size(0x73, 0x1b);
            this.txt_DeliveryDate.TabIndex = 0x15;
            this.txt_DeliveryDate.TabStop = false;
            this.txt_DeliveryDate.TextAlign = HorizontalAlignment.Center;
            this.lbl_Delivery.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_Delivery.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_Delivery.ForeColor = Color.Red;
            this.lbl_Delivery.Location = new Point(8, 0x11);
            this.lbl_Delivery.Name = "lbl_Delivery";
            this.lbl_Delivery.Size = new Size(0x19b, 0x1a);
            this.lbl_Delivery.TabIndex = 9;
            this.lbl_Delivery.Text = "وضعیت مشخص نیست";
            this.label19.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label19.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(690, 0x17);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x3d, 0x15);
            this.label19.TabIndex = 10;
            this.label19.Text = "تاریخ تحویل:";
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x1b2, 0x234);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 15;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Save.Anchor = AnchorStyles.Bottom;
            this.btn_Save.Cursor = Cursors.Hand;
            this.btn_Save.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Save.Location = new Point(0x20b, 0x234);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new Size(0x53, 0x1f);
            this.btn_Save.TabIndex = 14;
            this.btn_Save.Text = "ذخیره تغییرات";
            this.btn_Save.Click += new EventHandler(this.btn_Save_Click);
            this.chkbox_Reset.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.chkbox_Reset.BackColor = SystemColors.Control;
            this.chkbox_Reset.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.chkbox_Reset.BackgroundStyle.BorderBottomWidth = 1;
            this.chkbox_Reset.BackgroundStyle.BorderColor = Color.Red;
            this.chkbox_Reset.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.chkbox_Reset.BackgroundStyle.BorderLeftWidth = 1;
            this.chkbox_Reset.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.chkbox_Reset.BackgroundStyle.BorderRightWidth = 1;
            this.chkbox_Reset.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.chkbox_Reset.BackgroundStyle.BorderTopWidth = 1;
            this.chkbox_Reset.BackgroundStyle.CornerType = eCornerType.Square;
            this.chkbox_Reset.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_Reset.Location = new Point(0x207, 3);
            this.chkbox_Reset.Name = "chkbox_Reset";
            this.chkbox_Reset.RightToLeft = RightToLeft.Yes;
            this.chkbox_Reset.Size = new Size(0x1fb, 0x49);
            this.chkbox_Reset.Style = eDotNetBarStyle.StyleManagerControlled;
            this.chkbox_Reset.TabIndex = 0x19;
            this.chkbox_Reset.TabStop = false;
            this.chkbox_Reset.Text = "تبدیل این سفارش به وضعیت تعمیر نشده >>>در صورتی می توانید از این گزینه استفاده نمایید که سفارش مورد نظر ثبت تحویل نشده باشد";
            this.chkbox_Reset.TextColor = Color.Black;
            this.chkbox_Reset.CheckedChanged += new EventHandler(this.chkbox_Reset_CheckedChanged);
            this.chk_orderback.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.chk_orderback.BackColor = SystemColors.Control;
            this.chk_orderback.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.chk_orderback.BackgroundStyle.BorderBottomWidth = 1;
            this.chk_orderback.BackgroundStyle.BorderColor = Color.Red;
            this.chk_orderback.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.chk_orderback.BackgroundStyle.BorderLeftWidth = 1;
            this.chk_orderback.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.chk_orderback.BackgroundStyle.BorderRightWidth = 1;
            this.chk_orderback.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.chk_orderback.BackgroundStyle.BorderTopWidth = 1;
            this.chk_orderback.BackgroundStyle.CornerType = eCornerType.Square;
            this.chk_orderback.Enabled = false;
            this.chk_orderback.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_orderback.Location = new Point(3, 3);
            this.chk_orderback.Name = "chk_orderback";
            this.chk_orderback.RightToLeft = RightToLeft.Yes;
            this.chk_orderback.Size = new Size(510, 0x49);
            this.chk_orderback.Style = eDotNetBarStyle.StyleManagerControlled;
            this.chk_orderback.TabIndex = 0x1a;
            this.chk_orderback.TabStop = false;
            this.chk_orderback.Text = manager.GetString("chk_orderback.Text");
            this.chk_orderback.TextColor = Color.Black;
            this.chk_orderback.CheckedChanged += new EventHandler(this.chk_orderback_CheckedChanged);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.txt_OrderID);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Controls.Add(this.txt_groupname);
            this.groupBox3.Controls.Add(this.ldobDoGrhR);
            this.groupBox3.Controls.Add(this.label26);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txt_Mobtype);
            this.groupBox3.Controls.Add(this.txt_MobSerial);
            this.groupBox3.Controls.Add(this.txt_Problem);
            this.groupBox3.Location = new Point(0x2d3, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x12e, 0xe0);
            this.groupBox3.TabIndex = 0x1b;
            this.groupBox3.TabStop = false;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox4.Controls.Add(this.txt_Barcode);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.txt_CtmName);
            this.groupBox4.Controls.Add(this.txt_Access);
            this.groupBox4.Controls.Add(this.label15);
            this.groupBox4.Controls.Add(this.txt_Ctmphone);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.txt_pishpar);
            this.groupBox4.Controls.Add(this.label22);
            this.groupBox4.Location = new Point(0x1b9, 3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x114, 0xe0);
            this.groupBox4.TabIndex = 0x1b;
            this.groupBox4.TabStop = false;
            this.groupBox5.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox5.Controls.Add(this.txt_Time);
            this.groupBox5.Controls.Add(this.groupBox9);
            this.groupBox5.Controls.Add(this.date_tahvilmoved);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.label27);
            this.groupBox5.Controls.Add(this.label8);
            this.groupBox5.Controls.Add(this.dropdown_guaranty);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label24);
            this.groupBox5.Controls.Add(this.txt_Services);
            this.groupBox5.Controls.Add(this.label25);
            this.groupBox5.Controls.Add(this.txt_Date);
            this.groupBox5.Controls.Add(this.dateTime_guarantee);
            this.groupBox5.Controls.Add(this.label23);
            this.groupBox5.Controls.Add(this.txt_ramaz);
            this.groupBox5.Location = new Point(3, 3);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x1b0, 0xe0);
            this.groupBox5.TabIndex = 0x1b;
            this.groupBox5.TabStop = false;
            this.AjgGgrJiIf.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.AjgGgrJiIf.ColumnCount = 3;
            this.AjgGgrJiIf.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52.28013f));
            this.AjgGgrJiIf.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 47.71987f));
            this.AjgGgrJiIf.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 437f));
            this.AjgGgrJiIf.Controls.Add(this.groupBox5, 2, 0);
            this.AjgGgrJiIf.Controls.Add(this.groupBox3, 0, 0);
            this.AjgGgrJiIf.Controls.Add(this.groupBox4, 1, 0);
            this.AjgGgrJiIf.Location = new Point(4, 7);
            this.AjgGgrJiIf.Name = "tableLayoutPanel1";
            this.AjgGgrJiIf.RowCount = 1;
            this.AjgGgrJiIf.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            this.AjgGgrJiIf.Size = new Size(0x404, 0xe7);
            this.AjgGgrJiIf.TabIndex = 0x1b;
            this.tableLayoutPanel2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.95141f));
            this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50.04859f));
            this.tableLayoutPanel2.Controls.Add(this.chkbox_Reset, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.chk_orderback, 1, 0);
            this.tableLayoutPanel2.Location = new Point(4, 0x1d4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            this.tableLayoutPanel2.Size = new Size(0x405, 0x4f);
            this.tableLayoutPanel2.TabIndex = 0x1c;
            this.tableLayoutPanel3.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36.95871f));
            this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29.70796f));
            this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333f));
            this.tableLayoutPanel3.Controls.Add(this.groupBox7, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.groupBox6, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.groupBox1, 2, 0);
            this.tableLayoutPanel3.Location = new Point(4, 0xf4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            this.tableLayoutPanel3.Size = new Size(0x405, 0xa2);
            this.tableLayoutPanel3.TabIndex = 0x1d;
            this.groupBox7.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox7.Controls.Add(this.txt_ccost);
            this.groupBox7.Controls.Add(this.label13);
            this.groupBox7.Controls.Add(this.txt_Takhfif);
            this.groupBox7.Controls.Add(this.txt_Cost);
            this.groupBox7.Controls.Add(this.label21);
            this.groupBox7.Controls.Add(this.label17);
            this.groupBox7.Controls.Add(this.txt_hazineh);
            this.groupBox7.Controls.Add(this.label18);
            this.groupBox7.Location = new Point(0x15b, 3);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0x12b, 0x9c);
            this.groupBox7.TabIndex = 0x1f;
            this.groupBox7.TabStop = false;
            this.groupBox6.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox6.Controls.Add(this.txt_RprDate);
            this.groupBox6.Controls.Add(this.label14);
            this.groupBox6.Controls.Add(this.label12);
            this.groupBox6.Controls.Add(this.label10);
            this.groupBox6.Controls.Add(this.comboBox1);
            this.groupBox6.Controls.Add(this.txt_Component);
            this.groupBox6.Location = new Point(0x28c, 3);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x176, 0x9c);
            this.groupBox6.TabIndex = 30;
            this.groupBox6.TabStop = false;
            this.dgv_comused.AllowUserToAddRows = false;
            this.dgv_comused.AllowUserToDeleteRows = false;
            this.dgv_comused.AutoGenerateColumns = false;
            this.dgv_comused.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_comused.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.namemodelDataGridViewTextBoxColumn, this.idcomDataGridViewTextBoxColumn, this.wugGfPmJyi, this.quantity1DataGridViewTextBoxColumn, this.lCsGoViqyG, this.sumpriceDataGridViewTextBoxColumn, this.idrprmanDataGridViewTextBoxColumn });
            this.dgv_comused.DataSource = this.bindingSource_1;
            this.dgv_comused.Location = new Point(0x5c, 0x25f);
            this.dgv_comused.Name = "dgv_comused";
            this.dgv_comused.ReadOnly = true;
            this.dgv_comused.Size = new Size(0x359, 0x57);
            this.dgv_comused.TabIndex = 30;
            this.dgv_comused.Visible = false;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.idcomDataGridViewTextBoxColumn.DataPropertyName = "id_com";
            this.idcomDataGridViewTextBoxColumn.HeaderText = "id_com";
            this.idcomDataGridViewTextBoxColumn.Name = "idcomDataGridViewTextBoxColumn";
            this.idcomDataGridViewTextBoxColumn.ReadOnly = true;
            this.wugGfPmJyi.DataPropertyName = "id_order";
            this.wugGfPmJyi.HeaderText = "id_order";
            this.wugGfPmJyi.Name = "idorderDataGridViewTextBoxColumn";
            this.wugGfPmJyi.ReadOnly = true;
            this.quantity1DataGridViewTextBoxColumn.DataPropertyName = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.HeaderText = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.Name = "quantity1DataGridViewTextBoxColumn";
            this.quantity1DataGridViewTextBoxColumn.ReadOnly = true;
            this.lCsGoViqyG.DataPropertyName = "price";
            this.lCsGoViqyG.HeaderText = "price";
            this.lCsGoViqyG.Name = "priceDataGridViewTextBoxColumn";
            this.lCsGoViqyG.ReadOnly = true;
            this.sumpriceDataGridViewTextBoxColumn.DataPropertyName = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.HeaderText = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.Name = "sumpriceDataGridViewTextBoxColumn";
            this.sumpriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.idrprmanDataGridViewTextBoxColumn.DataPropertyName = "id_rprman";
            this.idrprmanDataGridViewTextBoxColumn.HeaderText = "id_rprman";
            this.idrprmanDataGridViewTextBoxColumn.Name = "idrprmanDataGridViewTextBoxColumn";
            this.idrprmanDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Monitor";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.monitorTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x40b, 0x25d);
            base.Controls.Add(this.tableLayoutPanel3);
            base.Controls.Add(this.tableLayoutPanel2);
            base.Controls.Add(this.AjgGgrJiIf);
            base.Controls.Add(this.btn_Save);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.txt_RprmanName);
            base.Controls.Add(this.dgv_comused);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_EditTotalOrderinfo1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "اطلاعات کامل سفارش";
            base.WindowState = FormWindowState.Maximized;
            base.Load += new EventHandler(this.Frm_EditTotalOrderinfo1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_EditTotalOrderinfo1_KeyDown);
            this.dropdown_guaranty.EndInit();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Save.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.AjgGgrJiIf.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            ((ISupportInitialize) this.dgv_comused).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void label17_Click(object sender, EventArgs e)
        {
        }

        private void label24_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
        }

        private void txt_Barcode_TextChanged(object sender, EventArgs e)
        {
            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_Barcode.Text + "'", new object[0]);
        }

        private void txt_ccost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_ccost_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (this.txt_ccost.Text != "")
                {
                    this.string_5 = this.txt_ccost.Text.Replace(",", string.Empty).Trim();
                    this.string_6 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.string_5);
                    double num2 = Convert.ToDouble(this.string_6);
                    double num3 = num + num2;
                    this.txt_Cost.Text = Convert.ToString(num3);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_ccost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_hazineh.Text == "")
            {
                this.txt_hazineh.Text = "0";
            }
            if (this.txt_ccost.Text != string.Empty)
            {
                this.txt_ccost.Text = string.Format("{0:N0}", double.Parse(this.txt_ccost.Text.Replace(",", "")));
                this.txt_ccost.Select(this.txt_ccost.TextLength, 0);
            }
        }

        private void txt_Cost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_Cost.Text != string.Empty)
            {
                this.txt_Cost.Text = string.Format("{0:N0}", double.Parse(this.txt_Cost.Text.Replace(",", "")));
                this.txt_Cost.Select(this.txt_Cost.TextLength, 0);
            }
        }

        private void txt_Description_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_hazineh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_hazineh_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if ((this.txt_hazineh.Text != "") && (this.txt_RprDate.Text != ""))
                {
                    this.string_5 = this.txt_ccost.Text.Replace(",", string.Empty).Trim();
                    this.string_6 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.string_5);
                    double num2 = Convert.ToDouble(this.string_6);
                    double num3 = num + num2;
                    this.txt_Cost.Text = Convert.ToString(num3);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_hazineh_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_ccost.Text == "")
            {
                this.txt_ccost.Text = "0";
            }
            if (this.txt_hazineh.Text != string.Empty)
            {
                this.txt_hazineh.Text = string.Format("{0:N0}", double.Parse(this.txt_hazineh.Text.Replace(",", "")));
                this.txt_hazineh.Select(this.txt_hazineh.TextLength, 0);
            }
        }

        private void txt_pishpar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_pishpar_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_pishpar.Text != string.Empty) & (this.txt_pishpar.Text != "== 0 =="))
            {
                this.txt_pishpar.Text = string.Format("{0:N0}", double.Parse(this.txt_pishpar.Text.Replace(",", "")));
                this.txt_pishpar.Select(this.txt_pishpar.TextLength, 0);
            }
        }

        private void txt_Takhfif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Takhfif_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_Takhfif.Text != string.Empty)
            {
                this.txt_Takhfif.Text = string.Format("{0:N0}", double.Parse(this.txt_Takhfif.Text.Replace(",", "")));
                this.txt_Takhfif.Select(this.txt_Takhfif.TextLength, 0);
            }
        }

        public string DataAccessories
        {
            get
            {
                return this.txt_Access.Text;
            }
            set
            {
                this.txt_Access.Text = value;
            }
        }

        public string Dataamaliyat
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

        public string Databarcode
        {
            get
            {
                return this.txt_Barcode.Text;
            }
            set
            {
                this.txt_Barcode.Text = value;
            }
        }

        public string Dataccost
        {
            get
            {
                return this.txt_ccost.Text;
            }
            set
            {
                this.txt_ccost.Text = value;
            }
        }

        public string DataComponent
        {
            get
            {
                return this.txt_Component.Text;
            }
            set
            {
                this.txt_Component.Text = value;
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

        public string DataCtmName
        {
            get
            {
                return this.txt_CtmName.Text;
            }
            set
            {
                this.txt_CtmName.Text = value;
            }
        }

        public string Datactmphone
        {
            get
            {
                return this.txt_Ctmphone.Text;
            }
            set
            {
                this.txt_Ctmphone.Text = value;
            }
        }

        public string DataDate
        {
            get
            {
                return this.txt_Date.Text;
            }
            set
            {
                this.txt_Date.Text = value;
            }
        }

        public string Datadatetahvilmoved
        {
            get
            {
                return this.date_tahvilmoved.Text;
            }
            set
            {
                this.date_tahvilmoved.Text = value;
            }
        }

        public string DataDelivery
        {
            get
            {
                return this.lbl_Delivery.Text;
            }
            set
            {
                this.lbl_Delivery.Text = value;
            }
        }

        public string DataDeliveryDate
        {
            get
            {
                return this.txt_DeliveryDate.Text;
            }
            set
            {
                this.txt_DeliveryDate.Text = value;
            }
        }

        public string DataDescription
        {
            get
            {
                return this.txt_Description.Text;
            }
            set
            {
                this.txt_Description.Text = value;
            }
        }

        public bool DataElamhazineh
        {
            get
            {
                return this.chkbox_elamhazineh.Checked;
            }
            set
            {
                this.chkbox_elamhazineh.Checked = value;
            }
        }

        public string Datahazine
        {
            get
            {
                return this.txt_hazineh.Text;
            }
            set
            {
                this.txt_hazineh.Text = value;
            }
        }

        public string DataId
        {
            get
            {
                return this.txt_OrderID.Text;
            }
            set
            {
                this.txt_OrderID.Text = value;
            }
        }

        public string DataMobSerial
        {
            get
            {
                return this.txt_MobSerial.Text;
            }
            set
            {
                this.txt_MobSerial.Text = value;
            }
        }

        public string DataMobtype
        {
            get
            {
                return this.txt_Mobtype.Text;
            }
            set
            {
                this.txt_Mobtype.Text = value;
            }
        }

        public string Datapishpar
        {
            get
            {
                return this.txt_pishpar.Text;
            }
            set
            {
                this.txt_pishpar.Text = value;
            }
        }

        public string dataplace
        {
            get
            {
                return this.txt_Place.Text;
            }
            set
            {
                this.txt_Place.Text = value;
            }
        }

        public string DataProblem
        {
            get
            {
                return this.txt_Problem.Text;
            }
            set
            {
                this.txt_Problem.Text = value;
            }
        }

        public string DataRprDate
        {
            get
            {
                return this.txt_RprDate.Text;
            }
            set
            {
                this.txt_RprDate.Text = value;
            }
        }

        public string DataRprmanName
        {
            get
            {
                return this.txt_RprmanName.Text;
            }
            set
            {
                this.txt_RprmanName.Text = value;
            }
        }

        public string DataServices
        {
            get
            {
                return this.txt_Services.Text;
            }
            set
            {
                this.txt_Services.Text = value;
            }
        }

        public string datasettype1
        {
            get
            {
                return this.txt_groupname.Text;
            }
            set
            {
                this.txt_groupname.Text = value;
            }
        }

        public string DataTime
        {
            get
            {
                return this.txt_Time.Text;
            }
            set
            {
                this.txt_Time.Text = value;
            }
        }

        public string String_0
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

        public string String_1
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
    }
}

