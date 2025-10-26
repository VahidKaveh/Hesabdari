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

    public class Frm_EditTotalOrderinfo : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_Save;
        private CheckBoxX chk_orderback;
        private CheckBoxX chkbox_Reset;
        private Class2 class2_0;
        private ComboBox comboBox1;
        private DatabaseDataSet databaseDataSet_0;
        private DateTimeSelector date_tahvilmoved;
        private DateTimeSelector dateTime_guarantee;
        private RadDropDownList dropdown_guaranty;
        private GroupBox groupBox1;
        private GroupBox grp_OrderInfo;
        private IContainer icontainer_0;
        private int int_0;
        private GroupBox KlxraUytakj;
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
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_Delivery;
        private OrdersTableAdapter ordersTableAdapter_0;
        private SqlConnection sqlConnection_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private System.Windows.Forms.TextBox tQwralQubiR;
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
        private System.Windows.Forms.TextBox txt_RprmanName;
        private System.Windows.Forms.TextBox txt_Services;
        private System.Windows.Forms.TextBox txt_Takhfif;
        private System.Windows.Forms.TextBox txt_Time;

        public Frm_EditTotalOrderinfo()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.string_3 = "";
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
                if ((Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Barcode= N'" + this.txt_Barcode.Text + "'")) > 0) && (this.txt_Barcode.Text != this.string_3))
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
                    string str = "";
                    if (MessageBox.Show("آيا براي تبديل اين سفارش به حالت تعمير نشده مطمئن هستيد؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                    {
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
                                "update Orders set Mob_Type= N'", this.txt_Mobtype.Text, "',Brd_Serial= N'", this.txt_MobSerial.Text, "',Accessories= N'", this.txt_Access.Text, "',Problems= N'", this.txt_Problem.Text, "',txt_ramz= N'", this.txt_ramaz.Text, "',txt_123= N'", this.dateTime_guarantee.Text, "',Services= N'", this.txt_Services.Text, "',guarantycom= N'", this.dropdown_guaranty.Text,
                                "',Description= N'", str, "',Repairman_ID='", num2, "',RCcost='", 0, "',TotalCost='", 0, "',Place_1= N'", str, "',Repaired_Date= '", str, "' ,Repaired='", 0, "',Component= N'", str,
                                "',ComTSPrice='", 0, "',Mandeh='", 0, "',Barcode= N'", this.txt_Barcode.Text, "',Takhfif='", 0, "',Richtext1= N'", this.date_tahvilmoved.Text, "' WHERE ID=", int.Parse(this.txt_OrderID.Text)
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
                        MessageBox.Show("عمليات ويرايش با موفقيت انجام گرديد");
                        base.Close();
                    }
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
                    Class13.Class14 class3 = new Class13.Class14();
                    string str3 = "";
                    if (MessageBox.Show("آيا براي تبديل اين سفارش به حالت تعمير نشده مطمئن هستيد؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                    {
                        int num3 = 0;
                        string str4 = this.class2_0.method_5("SELECT Maxsoodcom FROM Orders where ID = " + int.Parse(this.txt_OrderID.Text));
                        if ((str4 == "") | (str4 == null))
                        {
                            str4 = "0";
                        }
                        double num4 = Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim());
                        double num5 = Convert.ToDouble(this.txt_Takhfif.Text.Replace(",", string.Empty).Trim());
                        double num6 = num4 - num5;
                        string str6 = this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + (this.txt_CtmName.Text + "-" + this.txt_Ctmphone.Text) + "'");
                        string str7 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str6, " and Vosool = ", 0, " and Order_ID = ", int.Parse(this.txt_OrderID.Text) }));
                        int num7 = Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str6, " and Vosool = ", 0, " and Order_ID = ", int.Parse(this.txt_OrderID.Text) })));
                        string str8 = "0";
                        if (num7 > 0)
                        {
                            str8 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str6, " and Vosool = ", 0, " and Order_ID = ", int.Parse(this.txt_OrderID.Text) }));
                        }
                        if (str7 == "")
                        {
                            str7 = "0";
                        }
                        double num8 = Convert.ToDouble(str7);
                        if (num8 > 0.0)
                        {
                            num6 -= num8;
                            this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str8 + " ");
                        }
                        if (this.comboBox1.Text == "")
                        {
                            try
                            {
                                string str9 = "پيش پرداخت سفارش شماره " + this.txt_OrderID.Text;
                                if (num6 != 0.0)
                                {
                                    this.class2_0.method_1(string.Concat(new object[] { 
                                        "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID,Bedehkar,Vosool,ID_Essential) VALUES (", str6, ", N'", this.txt_CtmName.Text, "', '", num6, "', '", 1, "', '", this.txt_Date.Text, "', N'", str9, "', '", this.txt_OrderID.Text, "', '", 0,
                                        "', '", 0, "', '", 0, "')"
                                    }));
                                }
                            }
                            catch
                            {
                                MessageBox.Show("خطا--بستانکاری این مشتری ثبت نشد-لطفا بستانکاری این مشتری به مبلغ " + num6 + " ریال را به  صورت دستی ثبت نمایید");
                            }
                        }
                        else
                        {
                            string str10 = "پيش پرداخت سفارش شماره " + this.txt_OrderID.Text;
                            if (num6 != 0.0)
                            {
                                this.class2_0.method_1(string.Concat(new object[] { 
                                    "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID, Bedehkar,Vosool,ID_Essential) VALUES (", str6, ", N'", this.txt_CtmName.Text, "', '", num6, "', '", 1, "', '", this.txt_Date.Text, "', N'", str10, "', '", this.txt_OrderID.Text, "', '", 0,
                                    "', '", 0, "', '", 0, "')"
                                }));
                            }
                        }
                        class3.method_0(string.Concat(new object[] { 
                            "update Orders set Mob_Type= N'", this.txt_Mobtype.Text, "',Brd_Serial= N'", this.txt_MobSerial.Text, "',Accessories= N'", this.txt_Access.Text, "',Problems= N'", this.txt_Problem.Text, "',txt_ramz= N'", this.txt_ramaz.Text, "',txt_123= N'", this.dateTime_guarantee.Text, "',Services= N'", this.txt_Services.Text, "',guarantycom= N'", this.dropdown_guaranty.Text,
                            "',Description= N'", str3, "',Repairman_ID='", num3, "',RCcost='", 0, "',TotalCost='", 0, "',Place_1= N'", str3, "',Com_Cost='", 0, "',Repaired_Date='", str3, "' ,Repair_Cost='", 0,
                            "',Delivered_Date='", str3, "' ,Repaired='", 0, "',Delivered='", 0, "' ,Orderback='", 1, "',Component= N'", str3, "',ComTSPrice='", 0, "',Barcode= N'", this.txt_Barcode.Text, "',Mandeh='", 0,
                            "',Nashod='", 0, "',Bestankaramount='", num6, "',Richtext1= N'", this.date_tahvilmoved.Text, "' WHERE ID=", int.Parse(this.txt_OrderID.Text)
                        }));
                        if (str4 != "0")
                        {
                            this.class2_0.method_1("DELETE FROM Soodcom where ID=" + str4 + " ");
                        }
                        MessageBox.Show("عمليات ويرايش با موفقيت انجام گرديد");
                        base.Close();
                    }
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
                        string str11 = this.txt_pishpar.Text.Replace(",", string.Empty).Trim();
                        string str12 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                        string str13 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                        string str14 = this.txt_ccost.Text.Replace(",", string.Empty).Trim();
                        string str15 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                        if (str15 == "")
                        {
                            str15 = "0";
                        }
                        if (this.comboBox1.Text == "")
                        {
                            this.int_0 = 0;
                        }
                        else
                        {
                            this.int_0 = int.Parse(this.class2_0.method_5("SELECT id FROM Repairman where FName + ' ' + LName= N'" + this.comboBox1.Text + "'"));
                        }
                        SqlTransaction transaction = null;
                        SqlConnection connection = new SqlConnection();
                        try
                        {
                            connection.ConnectionString = Class2.string_1;
                            SqlCommand command = new SqlCommand {
                                Connection = connection
                            };
                            connection.Open();
                            transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                            SqlDataReader reader = null;
                            int num9 = 0;
                            string str16 = this.txt_pishpar.Text.Replace(",", string.Empty).Trim();
                            if (this.string_2 != str16)
                            {
                                string str17 = "";
                                double num10 = Convert.ToDouble(str16) - Convert.ToDouble(this.string_2);
                                try
                                {
                                    str17 = this.class2_0.method_5(string.Concat(new object[] { "SELECT ID FROM Bedehkar_Bestankar where Order_ID= N'", this.txt_OrderID.Text, "' And Amount= N'", this.string_2, "' And Vosool= N'", 0, "' And Bestankar= N'", 1, "' " }));
                                }
                                catch
                                {
                                }
                                try
                                {
                                    num9 = Convert.ToInt32(str17);
                                }
                                catch
                                {
                                    num9 = 0;
                                }
                                if (num9 > 0)
                                {
                                    if (str16 == "0")
                                    {
                                        this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str17 + " ");
                                    }
                                    else
                                    {
                                        command.CommandText = string.Concat(new object[] { "update Bedehkar_Bestankar set Amount= N'", str16, "' WHERE ID=", int.Parse(str17) });
                                        command.Transaction = transaction;
                                        command.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    string str18 = "ویرایش پیش پرداخت--ثبت پیش پرداخت سفارش شماره " + this.txt_OrderID.Text;
                                    if (this.string_2 == "0")
                                    {
                                        command.CommandText = string.Concat(new object[] { 
                                            "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID,Vosool,Bedehkar) VALUES (", this.string_0, ", N'", this.txt_CtmName.Text, "', '", str16, "', '", 1, "', '", this.txt_Date.Text, "', N'", str18, "', '", this.txt_OrderID.Text, "', '", 0,
                                            "', '", 0, "')"
                                        });
                                        command.Transaction = transaction;
                                        command.ExecuteNonQuery();
                                    }
                                }
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                double num11 = 0.0;
                                while (reader.Read())
                                {
                                    num11 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num12 = num11 + num10;
                                command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num12) + "'  WHERE ID= 1 ";
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                                double num13 = 0.0;
                                int num14 = 0;
                                reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num14 = Convert.ToInt32(reader[0]);
                                }
                                reader.Close();
                                if (num14 > 0)
                                {
                                    string str19 = "";
                                    double num15 = 0.0;
                                    try
                                    {
                                        reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            str19 = reader[0].ToString();
                                        }
                                        reader.Close();
                                        reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str19 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num15 = Convert.ToDouble(reader["Mandeh_Final"]);
                                        }
                                        reader.Close();
                                    }
                                    catch
                                    {
                                        num15 = 0.0;
                                    }
                                    num13 = (Convert.ToDouble(num10) - Convert.ToDouble(0)) + Convert.ToDouble(num15);
                                }
                                if (num10 < 0.0)
                                {
                                    string str20 = "*ویرایش پیش پرداخت-برگشت تمام یا قسمتی از پیش پرداخت به مشتری*سفارش شماره" + this.txt_OrderID.Text;
                                    command.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", this.string_0, ", N'", this.txt_CtmName.Text, "', '", num10, "', '", this.txt_Date.Text, "', '1', N'", str20, "', N'", this.txt_OrderID.Text, "', '', N'", 0, "', '0', N'", num13,
                                        "' )"
                                    });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                }
                                if (num10 > 0.0)
                                {
                                    string str21 = "*ویرایش پیش پرداخت-افزایش پیش پرداخت مشتری*سفارش شماره" + this.txt_OrderID.Text;
                                    command.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Number1, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", this.string_0, ", N'", this.txt_CtmName.Text, "', '", num10, "', '", this.txt_Date.Text, "', '1', N'", str21, "', N'", this.txt_OrderID.Text, "', '', N'", 0, "', '0', N'", num13,
                                        "' )"
                                    });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                }
                                transaction.Commit();
                                connection.Close();
                                MessageBox.Show("موجودی صندوق با توجه به پیش پرداخت جدید اصلاح شد");
                            }
                        }
                        catch (Exception exception3)
                        {
                            if (transaction != null)
                            {
                                transaction.Rollback();
                            }
                            connection.Close();
                            MessageBox.Show(exception3.Message + "خطا در ثبت پیش پرداخت ویرایش شده---تغییرات موردنظر بدون اعمال  تغییر در پیش پرداخت انجام می شود", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        Class13.Class14 class4 = new Class13.Class14();
                        string str22 = "1";
                        do
                        {
                            try
                            {
                                class4.method_0(string.Concat(new object[] { 
                                    "update Orders set Mob_Type= N'", this.txt_Mobtype.Text, "',Brd_Serial= N'", this.txt_MobSerial.Text, "',Accessories= N'", this.txt_Access.Text, "',Problems= N'", this.txt_Problem.Text, "',txt_ramz= N'", this.txt_ramaz.Text, "',txt_123= N'", this.dateTime_guarantee.Text, "',Barcode= N'", this.txt_Barcode.Text, "',guarantycom= N'", this.dropdown_guaranty.Text,
                                    "',Services= N'", this.txt_Services.Text, "',Description= N'", this.txt_Description.Text, "',Servicecost='", str13, "',Bestankaramount='", str11, "',Repairman_ID='", this.int_0, "',RCcost='", str14, "',TotalCost='", str12, "',Place_1= N'", this.txt_Place.Text,
                                    "',Takhfif='", str15, "',Richtext1= N'", this.date_tahvilmoved.Text, "' WHERE ID=", int.Parse(this.txt_OrderID.Text)
                                }));
                                str22 = "2";
                            }
                            catch
                            {
                            }
                        }
                        while (str22 == "1");
                        if (str12 != "")
                        {
                            if (str11 == "")
                            {
                                str11 = "0";
                            }
                            if (str12 != "0")
                            {
                                double num16 = (Convert.ToDouble(str12) - Convert.ToDouble(str15)) - Convert.ToDouble(str11);
                                string str23 = "1";
                                do
                                {
                                    try
                                    {
                                        class4.method_0(string.Concat(new object[] { "update Orders set Mandeh='", num16, "' WHERE ID=", int.Parse(this.txt_OrderID.Text) }));
                                        str23 = "2";
                                    }
                                    catch
                                    {
                                    }
                                }
                                while (str23 == "1");
                            }
                        }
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
            if (this.string_2 != this.txt_pishpar.Text.Replace(",", string.Empty).Trim())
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
                this.dateTime_guarantee.Text = this.string_1;
                this.dateTime_guarantee.Enabled = true;
            }
        }

        private void Frm_EditTotalOrderinfo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_EditTotalOrderinfo_Load(object sender, EventArgs e)
        {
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
                this.string_1 = this.dateTime_guarantee.Text;
                if ((this.dropdown_guaranty.Text == "") | (this.dropdown_guaranty.Text == null))
                {
                    this.dateTime_guarantee.Enabled = false;
                }
                else
                {
                    this.dateTime_guarantee.Enabled = true;
                }
                this.class2_0.method_3("SELECT FName + ' ' + LName AS Fullname FROM Repairman", this.comboBox1);
                this.comboBox1.Text = this.txt_RprmanName.Text;
                if (this.txt_RprmanName.Text == "")
                {
                    this.comboBox1.Enabled = false;
                }
                if (this.tQwralQubiR.Text == "")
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
                this.string_3 = this.txt_Barcode.Text;
            }
            catch (Exception exception)
            {
                this.sqlConnection_0.Close();
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                base.Close();
            }
            this.string_2 = this.txt_pishpar.Text.Replace(",", string.Empty).Trim();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_EditTotalOrderinfo));
            this.grp_OrderInfo = new GroupBox();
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
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.label10 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_Takhfif = new System.Windows.Forms.TextBox();
            this.label21 = new Label();
            this.comboBox1 = new ComboBox();
            this.txt_hazineh = new System.Windows.Forms.TextBox();
            this.label18 = new Label();
            this.txt_ccost = new System.Windows.Forms.TextBox();
            this.label17 = new Label();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.tQwralQubiR = new System.Windows.Forms.TextBox();
            this.txt_Description = new System.Windows.Forms.TextBox();
            this.txt_Cost = new System.Windows.Forms.TextBox();
            this.label11 = new Label();
            this.label12 = new Label();
            this.label14 = new Label();
            this.label13 = new Label();
            this.txt_RprmanName = new System.Windows.Forms.TextBox();
            this.KlxraUytakj = new GroupBox();
            this.txt_Place = new System.Windows.Forms.TextBox();
            this.label20 = new Label();
            this.txt_DeliveryDate = new System.Windows.Forms.TextBox();
            this.lbl_Delivery = new Label();
            this.label19 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Save = new RadButton();
            this.chkbox_Reset = new CheckBoxX();
            this.chk_orderback = new CheckBoxX();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.grp_OrderInfo.SuspendLayout();
            this.dropdown_guaranty.BeginInit();
            this.groupBox1.SuspendLayout();
            this.KlxraUytakj.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Save.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.grp_OrderInfo.Controls.Add(this.date_tahvilmoved);
            this.grp_OrderInfo.Controls.Add(this.label27);
            this.grp_OrderInfo.Controls.Add(this.txt_groupname);
            this.grp_OrderInfo.Controls.Add(this.label26);
            this.grp_OrderInfo.Controls.Add(this.dropdown_guaranty);
            this.grp_OrderInfo.Controls.Add(this.label24);
            this.grp_OrderInfo.Controls.Add(this.label25);
            this.grp_OrderInfo.Controls.Add(this.dateTime_guarantee);
            this.grp_OrderInfo.Controls.Add(this.txt_ramaz);
            this.grp_OrderInfo.Controls.Add(this.label23);
            this.grp_OrderInfo.Controls.Add(this.txt_Barcode);
            this.grp_OrderInfo.Controls.Add(this.label22);
            this.grp_OrderInfo.Controls.Add(this.txt_pishpar);
            this.grp_OrderInfo.Controls.Add(this.label16);
            this.grp_OrderInfo.Controls.Add(this.txt_Ctmphone);
            this.grp_OrderInfo.Controls.Add(this.label15);
            this.grp_OrderInfo.Controls.Add(this.txt_Time);
            this.grp_OrderInfo.Controls.Add(this.txt_Date);
            this.grp_OrderInfo.Controls.Add(this.txt_Services);
            this.grp_OrderInfo.Controls.Add(this.txt_Access);
            this.grp_OrderInfo.Controls.Add(this.txt_Problem);
            this.grp_OrderInfo.Controls.Add(this.txt_MobSerial);
            this.grp_OrderInfo.Controls.Add(this.txt_Mobtype);
            this.grp_OrderInfo.Controls.Add(this.txt_CtmName);
            this.grp_OrderInfo.Controls.Add(this.txt_OrderID);
            this.grp_OrderInfo.Controls.Add(this.label9);
            this.grp_OrderInfo.Controls.Add(this.label8);
            this.grp_OrderInfo.Controls.Add(this.label7);
            this.grp_OrderInfo.Controls.Add(this.label6);
            this.grp_OrderInfo.Controls.Add(this.label5);
            this.grp_OrderInfo.Controls.Add(this.label4);
            this.grp_OrderInfo.Controls.Add(this.label3);
            this.grp_OrderInfo.Controls.Add(this.label2);
            this.grp_OrderInfo.Controls.Add(this.label1);
            this.grp_OrderInfo.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_OrderInfo.Location = new Point(4, 5);
            this.grp_OrderInfo.Name = "grp_OrderInfo";
            this.grp_OrderInfo.Size = new Size(0x400, 0xea);
            this.grp_OrderInfo.TabIndex = 2;
            this.grp_OrderInfo.TabStop = false;
            this.grp_OrderInfo.Text = "مشخصات";
            this.date_tahvilmoved.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_tahvilmoved.Location = new Point(0xbd, 0xa5);
            this.date_tahvilmoved.Name = "date_tahvilmoved";
            this.date_tahvilmoved.RightToLeft = RightToLeft.No;
            this.date_tahvilmoved.Size = new Size(110, 0x1d);
            this.date_tahvilmoved.TabIndex = 0x3e;
            this.date_tahvilmoved.UsePersianFormat = true;
            this.label27.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label27.Location = new Point(0x12e, 0xa8);
            this.label27.Name = "label27";
            this.label27.Size = new Size(0x47, 0x15);
            this.label27.TabIndex = 0x3d;
            this.label27.Text = "موعد تحویل:";
            this.txt_groupname.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_groupname.Location = new Point(0x2c0, 0x3b);
            this.txt_groupname.Multiline = true;
            this.txt_groupname.Name = "txt_groupname";
            this.txt_groupname.ReadOnly = true;
            this.txt_groupname.Size = new Size(0xdf, 0x20);
            this.txt_groupname.TabIndex = 0x1b;
            this.txt_groupname.TextAlign = HorizontalAlignment.Center;
            this.label26.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label26.Location = new Point(0x3a7, 0x40);
            this.label26.Name = "label26";
            this.label26.Size = new Size(0x4d, 0x15);
            this.label26.TabIndex = 0x1c;
            this.label26.Text = "گروه دستگاه:";
            this.dropdown_guaranty.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.dropdown_guaranty.AutoSize = false;
            this.dropdown_guaranty.BackColor = SystemColors.Control;
            this.dropdown_guaranty.Font = new Font("B Yekan", 9f);
            this.dropdown_guaranty.ForeColor = Color.Black;
            this.dropdown_guaranty.Location = new Point(0xaf, 0xc6);
            this.dropdown_guaranty.Name = "dropdown_guaranty";
            this.dropdown_guaranty.RightToLeft = RightToLeft.Yes;
            this.dropdown_guaranty.RootElement.Alignment = ContentAlignment.TopLeft;
            this.dropdown_guaranty.RootElement.AutoSize = false;
            this.dropdown_guaranty.RootElement.CanFocus = true;
            this.dropdown_guaranty.Size = new Size(0x8d, 0x1d);
            this.dropdown_guaranty.TabIndex = 60;
            this.dropdown_guaranty.TextChanged += new EventHandler(this.dropdown_guaranty_TextChanged);
            this.dropdown_guaranty.Enter += new EventHandler(this.txt_Description_Enter);
            this.label24.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label24.Location = new Point(320, 0xc9);
            this.label24.Name = "label24";
            this.label24.Size = new Size(0x30, 0x15);
            this.label24.TabIndex = 0x3b;
            this.label24.Text = "گارانتی:";
            this.label24.Click += new EventHandler(this.label24_Click);
            this.label25.Font = new Font("B Mitra", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label25.Location = new Point(120, 0xcc);
            this.label25.Name = "label25";
            this.label25.Size = new Size(0x36, 0x15);
            this.label25.TabIndex = 0x39;
            this.label25.Text = "تاریخ اتمام:";
            this.dateTime_guarantee.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTime_guarantee.Location = new Point(8, 0xc6);
            this.dateTime_guarantee.Name = "dateTime_guarantee";
            this.dateTime_guarantee.RightToLeft = RightToLeft.No;
            this.dateTime_guarantee.Size = new Size(110, 0x1d);
            this.dateTime_guarantee.TabIndex = 0x38;
            this.dateTime_guarantee.UsePersianFormat = true;
            this.txt_ramaz.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_ramaz.Location = new Point(8, 0x72);
            this.txt_ramaz.Multiline = true;
            this.txt_ramaz.Name = "txt_ramaz";
            this.txt_ramaz.Size = new Size(0x123, 0x2f);
            this.txt_ramaz.TabIndex = 0x18;
            this.txt_ramaz.Enter += new EventHandler(this.txt_Description_Enter);
            this.label23.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label23.Location = new Point(0x12f, 0x76);
            this.label23.Name = "label23";
            this.label23.Size = new Size(0x5e, 0x15);
            this.label23.TabIndex = 0x17;
            this.label23.Text = "توضیحات متفرقه:";
            this.txt_Barcode.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Barcode.Location = new Point(0x19f, 0x19);
            this.txt_Barcode.Name = "txt_Barcode";
            this.txt_Barcode.RightToLeft = RightToLeft.No;
            this.txt_Barcode.Size = new Size(0xcb, 0x1d);
            this.txt_Barcode.TabIndex = 1;
            this.txt_Barcode.TextAlign = HorizontalAlignment.Center;
            this.txt_Barcode.TextChanged += new EventHandler(this.txt_Barcode_TextChanged);
            this.label22.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label22.Location = new Point(620, 0x1b);
            this.label22.Name = "label22";
            this.label22.Size = new Size(40, 0x15);
            this.label22.TabIndex = 0x16;
            this.label22.Text = "بارکد:";
            this.txt_pishpar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_pishpar.Location = new Point(0x19f, 0xc7);
            this.txt_pishpar.Name = "txt_pishpar";
            this.txt_pishpar.Size = new Size(0xcb, 0x1d);
            this.txt_pishpar.TabIndex = 6;
            this.txt_pishpar.TextAlign = HorizontalAlignment.Center;
            this.txt_pishpar.TextChanged += new EventHandler(this.txt_pishpar_TextChanged);
            this.txt_pishpar.KeyPress += new KeyPressEventHandler(this.txt_pishpar_KeyPress);
            this.label16.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(620, 0xcb);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x4d, 0x15);
            this.label16.TabIndex = 20;
            this.label16.Text = "پیش پرداخت:";
            this.txt_Ctmphone.BackColor = SystemColors.Control;
            this.txt_Ctmphone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Ctmphone.ForeColor = SystemColors.WindowText;
            this.txt_Ctmphone.Location = new Point(0x19f, 0x5d);
            this.txt_Ctmphone.Name = "txt_Ctmphone";
            this.txt_Ctmphone.ReadOnly = true;
            this.txt_Ctmphone.Size = new Size(0xcb, 0x1d);
            this.txt_Ctmphone.TabIndex = 0x13;
            this.txt_Ctmphone.TabStop = false;
            this.txt_Ctmphone.TextAlign = HorizontalAlignment.Center;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x26e, 0x5f);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0x23, 0x15);
            this.label15.TabIndex = 0x12;
            this.label15.Text = "تلفن:";
            this.txt_Time.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(8, 0x1b);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.ReadOnly = true;
            this.txt_Time.Size = new Size(0x7c, 0x1d);
            this.txt_Time.TabIndex = 0x11;
            this.txt_Time.TabStop = false;
            this.txt_Time.TextAlign = HorizontalAlignment.Center;
            this.txt_Date.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0xb3, 0x1b);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x8d, 0x1d);
            this.txt_Date.TabIndex = 0x10;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.txt_Services.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Services.Location = new Point(8, 60);
            this.txt_Services.Multiline = true;
            this.txt_Services.Name = "txt_Services";
            this.txt_Services.Size = new Size(0x123, 50);
            this.txt_Services.TabIndex = 7;
            this.txt_Services.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_Access.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Access.Location = new Point(0x19f, 0x7d);
            this.txt_Access.Multiline = true;
            this.txt_Access.Name = "txt_Access";
            this.txt_Access.Size = new Size(0xcb, 0x3e);
            this.txt_Access.TabIndex = 5;
            this.txt_Access.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_Problem.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Problem.Location = new Point(0x2c0, 0xac);
            this.txt_Problem.Multiline = true;
            this.txt_Problem.Name = "txt_Problem";
            this.txt_Problem.Size = new Size(0xdf, 0x38);
            this.txt_Problem.TabIndex = 4;
            this.txt_Problem.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_MobSerial.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MobSerial.Location = new Point(0x2c0, 140);
            this.txt_MobSerial.Multiline = true;
            this.txt_MobSerial.Name = "txt_MobSerial";
            this.txt_MobSerial.RightToLeft = RightToLeft.No;
            this.txt_MobSerial.Size = new Size(0xdf, 0x1d);
            this.txt_MobSerial.TabIndex = 3;
            this.txt_MobSerial.TextAlign = HorizontalAlignment.Center;
            this.txt_Mobtype.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Mobtype.Location = new Point(0x2c0, 0x5e);
            this.txt_Mobtype.Multiline = true;
            this.txt_Mobtype.Name = "txt_Mobtype";
            this.txt_Mobtype.Size = new Size(0xdf, 0x2a);
            this.txt_Mobtype.TabIndex = 2;
            this.txt_Mobtype.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x19f, 0x3b);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.ReadOnly = true;
            this.txt_CtmName.Size = new Size(0xcb, 0x1d);
            this.txt_CtmName.TabIndex = 10;
            this.txt_CtmName.TabStop = false;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_OrderID.Location = new Point(0x2c0, 0x19);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.ReadOnly = true;
            this.txt_OrderID.Size = new Size(0xdf, 0x1d);
            this.txt_OrderID.TabIndex = 9;
            this.txt_OrderID.TabStop = false;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x85, 0x1f);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x2c, 0x15);
            this.label9.TabIndex = 8;
            this.label9.Text = "ساعت:";
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x146, 0x1d);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x3e, 0x15);
            this.label8.TabIndex = 7;
            this.label8.Text = "تاریخ ثبت:";
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x130, 0x43);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x49, 0x15);
            this.label7.TabIndex = 6;
            this.label7.Text = "سایر خدمات:";
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x26e, 0x7d);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x33, 0x15);
            this.label6.TabIndex = 5;
            this.label6.Text = "متعلقات:";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x3a7, 0xad);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x22, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "ایراد:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x3a7, 0x8e);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x51, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "سریال دستگاه:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x3a7, 0x60);
            this.label3.Name = "label3";
            this.label3.Size = new Size(70, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "مدل دستگاه:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x26e, 0x3d);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x3a7, 0x1b);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x42, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد سفارش:";
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x39d, 0x47);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x55, 0x15);
            this.label10.TabIndex = 9;
            this.label10.Text = "قطعات مصرفی:";
            this.groupBox1.Controls.Add(this.txt_Takhfif);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.txt_hazineh);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.txt_ccost);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Controls.Add(this.tQwralQubiR);
            this.groupBox1.Controls.Add(this.txt_Description);
            this.groupBox1.Controls.Add(this.txt_Cost);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 0xf5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x400, 0x9c);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "وضعیت تعمیر";
            this.txt_Takhfif.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Takhfif.Location = new Point(0x139, 0x57);
            this.txt_Takhfif.Name = "txt_Takhfif";
            this.txt_Takhfif.RightToLeft = RightToLeft.No;
            this.txt_Takhfif.Size = new Size(140, 0x1d);
            this.txt_Takhfif.TabIndex = 11;
            this.txt_Takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_Takhfif.TextChanged += new EventHandler(this.txt_Takhfif_TextChanged);
            this.txt_Takhfif.KeyPress += new KeyPressEventHandler(this.txt_Takhfif_KeyPress);
            this.label21.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label21.Location = new Point(0x1c9, 0x5b);
            this.label21.Name = "label21";
            this.label21.Size = new Size(0x47, 0x15);
            this.label21.TabIndex = 0x1b;
            this.label21.Text = "مبلغ تخفیف:";
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(0x285, 0x22);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0x114, 0x1c);
            this.comboBox1.TabIndex = 8;
            this.txt_hazineh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(0x139, 0x34);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.RightToLeft = RightToLeft.No;
            this.txt_hazineh.Size = new Size(140, 0x1d);
            this.txt_hazineh.TabIndex = 10;
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.txt_hazineh.KeyUp += new KeyEventHandler(this.txt_hazineh_KeyUp);
            this.label18.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(0x1ca, 0x38);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x4c, 0x15);
            this.label18.TabIndex = 0x18;
            this.label18.Text = "هزینه خدمات:";
            this.txt_ccost.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ccost.Location = new Point(0x139, 0x11);
            this.txt_ccost.Name = "txt_ccost";
            this.txt_ccost.RightToLeft = RightToLeft.No;
            this.txt_ccost.Size = new Size(140, 0x1d);
            this.txt_ccost.TabIndex = 9;
            this.txt_ccost.TextAlign = HorizontalAlignment.Center;
            this.txt_ccost.TextChanged += new EventHandler(this.txt_ccost_TextChanged);
            this.txt_ccost.KeyPress += new KeyPressEventHandler(this.txt_ccost_KeyPress);
            this.txt_ccost.KeyUp += new KeyEventHandler(this.txt_ccost_KeyUp);
            this.label17.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0x1ca, 0x15);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x8b, 0x15);
            this.label17.TabIndex = 0x16;
            this.label17.Text = "اجرت تعمیر+هزینه قطعات:";
            this.label17.Click += new EventHandler(this.label17_Click);
            this.txt_Component.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x247, 0x47);
            this.txt_Component.Multiline = true;
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.ReadOnly = true;
            this.txt_Component.ScrollBars = ScrollBars.Both;
            this.txt_Component.Size = new Size(0x152, 0x4f);
            this.txt_Component.TabIndex = 0x15;
            this.txt_Component.TabStop = false;
            this.tQwralQubiR.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.tQwralQubiR.Location = new Point(3, 0x22);
            this.tQwralQubiR.Name = "txt_RprDate";
            this.tQwralQubiR.ReadOnly = true;
            this.tQwralQubiR.Size = new Size(0x73, 0x1d);
            this.tQwralQubiR.TabIndex = 0x12;
            this.tQwralQubiR.TabStop = false;
            this.tQwralQubiR.TextAlign = HorizontalAlignment.Center;
            this.txt_Description.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Description.Location = new Point(6, 0x44);
            this.txt_Description.Multiline = true;
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.Size = new Size(0xe9, 0x52);
            this.txt_Description.TabIndex = 12;
            this.txt_Description.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_Cost.BackColor = Color.MistyRose;
            this.txt_Cost.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(0x139, 0x79);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.ReadOnly = true;
            this.txt_Cost.RightToLeft = RightToLeft.No;
            this.txt_Cost.Size = new Size(140, 0x1d);
            this.txt_Cost.TabIndex = 0x13;
            this.txt_Cost.TabStop = false;
            this.txt_Cost.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0xf2, 70);
            this.label11.Name = "label11";
            this.label11.Size = new Size(60, 0x15);
            this.label11.TabIndex = 12;
            this.label11.Text = "توضیحات:";
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x79, 0x26);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x44, 0x15);
            this.label12.TabIndex = 11;
            this.label12.Text = "تاریخ تعمیر:";
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x39c, 0x26);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x47, 0x15);
            this.label14.TabIndex = 9;
            this.label14.Text = "نام تعمیرکار:";
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x1ca, 0x7d);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x54, 0x15);
            this.label13.TabIndex = 10;
            this.label13.Text = "هزینه کل تعمیر:";
            this.txt_RprmanName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanName.Location = new Point(0x427, 0x1a7);
            this.txt_RprmanName.Name = "txt_RprmanName";
            this.txt_RprmanName.ReadOnly = true;
            this.txt_RprmanName.Size = new Size(0x158, 0x1d);
            this.txt_RprmanName.TabIndex = 0x13;
            this.txt_RprmanName.TabStop = false;
            this.txt_RprmanName.TextAlign = HorizontalAlignment.Center;
            this.KlxraUytakj.Controls.Add(this.txt_Place);
            this.KlxraUytakj.Controls.Add(this.label20);
            this.KlxraUytakj.Controls.Add(this.txt_DeliveryDate);
            this.KlxraUytakj.Controls.Add(this.lbl_Delivery);
            this.KlxraUytakj.Controls.Add(this.label19);
            this.KlxraUytakj.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.KlxraUytakj.Location = new Point(4, 0x191);
            this.KlxraUytakj.Name = "groupBox2";
            this.KlxraUytakj.Size = new Size(0x400, 0x33);
            this.KlxraUytakj.TabIndex = 4;
            this.KlxraUytakj.TabStop = false;
            this.KlxraUytakj.Text = "وضعیت تحویل";
            this.KlxraUytakj.Enter += new EventHandler(this.KlxraUytakj_Enter);
            this.txt_Place.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Place.Location = new Point(0xcd, 0x10);
            this.txt_Place.Name = "txt_Place";
            this.txt_Place.RightToLeft = RightToLeft.No;
            this.txt_Place.Size = new Size(0x62, 0x1d);
            this.txt_Place.TabIndex = 13;
            this.txt_Place.TextAlign = HorizontalAlignment.Center;
            this.label20.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label20.Location = new Point(0x133, 20);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x54, 0x15);
            this.label20.TabIndex = 0x1a;
            this.label20.Text = "قفسه نگهداری:";
            this.txt_DeliveryDate.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_DeliveryDate.Location = new Point(7, 0x10);
            this.txt_DeliveryDate.Name = "txt_DeliveryDate";
            this.txt_DeliveryDate.ReadOnly = true;
            this.txt_DeliveryDate.Size = new Size(0x73, 0x1d);
            this.txt_DeliveryDate.TabIndex = 0x15;
            this.txt_DeliveryDate.TabStop = false;
            this.txt_DeliveryDate.TextAlign = HorizontalAlignment.Center;
            this.lbl_Delivery.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Delivery.ForeColor = Color.Red;
            this.lbl_Delivery.Location = new Point(410, 0x13);
            this.lbl_Delivery.Name = "lbl_Delivery";
            this.lbl_Delivery.Size = new Size(0x19b, 0x1a);
            this.lbl_Delivery.TabIndex = 9;
            this.lbl_Delivery.Text = "وضعیت مشخص نیست";
            this.label19.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(0x7d, 0x13);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x49, 0x15);
            this.label19.TabIndex = 10;
            this.label19.Text = "تاریخ تحویل:";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x1b2, 0x232);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 15;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Save.Cursor = Cursors.Hand;
            this.btn_Save.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Save.Location = new Point(0x20b, 0x232);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new Size(0x53, 0x1f);
            this.btn_Save.TabIndex = 14;
            this.btn_Save.Text = "ذخیره تغییرات";
            this.btn_Save.Click += new EventHandler(this.btn_Save_Click);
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
            this.chkbox_Reset.Font = new Font("B Yekan", 9.4f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_Reset.Location = new Point(0x20b, 0x1ca);
            this.chkbox_Reset.Name = "chkbox_Reset";
            this.chkbox_Reset.RightToLeft = RightToLeft.Yes;
            this.chkbox_Reset.Size = new Size(0x1f9, 0x62);
            this.chkbox_Reset.Style = eDotNetBarStyle.StyleManagerControlled;
            this.chkbox_Reset.TabIndex = 0x19;
            this.chkbox_Reset.TabStop = false;
            this.chkbox_Reset.Text = manager.GetString("chkbox_Reset.Text");
            this.chkbox_Reset.TextColor = Color.Black;
            this.chkbox_Reset.CheckedChanged += new EventHandler(this.chkbox_Reset_CheckedChanged);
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
            this.chk_orderback.Font = new Font("B Yekan", 9.4f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_orderback.Location = new Point(7, 0x1ca);
            this.chk_orderback.Name = "chk_orderback";
            this.chk_orderback.RightToLeft = RightToLeft.Yes;
            this.chk_orderback.Size = new Size(510, 0x62);
            this.chk_orderback.Style = eDotNetBarStyle.StyleManagerControlled;
            this.chk_orderback.TabIndex = 0x1a;
            this.chk_orderback.TabStop = false;
            this.chk_orderback.Text = manager.GetString("chk_orderback.Text");
            this.chk_orderback.TextColor = Color.Black;
            this.chk_orderback.CheckedChanged += new EventHandler(this.chk_orderback_CheckedChanged);
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            base.AcceptButton = this.btn_Save;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x40b, 0x257);
            base.Controls.Add(this.chk_orderback);
            base.Controls.Add(this.chkbox_Reset);
            base.Controls.Add(this.btn_Save);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.KlxraUytakj);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.grp_OrderInfo);
            base.Controls.Add(this.txt_RprmanName);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_EditTotalOrderinfo";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "اطلاعات کامل سفارش";
            base.Load += new EventHandler(this.Frm_EditTotalOrderinfo_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_EditTotalOrderinfo_KeyDown);
            this.grp_OrderInfo.ResumeLayout(false);
            this.grp_OrderInfo.PerformLayout();
            this.dropdown_guaranty.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.KlxraUytakj.ResumeLayout(false);
            this.KlxraUytakj.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Save.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void KlxraUytakj_Enter(object sender, EventArgs e)
        {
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
                    this.string_4 = this.txt_ccost.Text.Replace(",", string.Empty).Trim();
                    this.string_5 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.string_4);
                    double num2 = Convert.ToDouble(this.string_5);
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
                if ((this.txt_hazineh.Text != "") && (this.tQwralQubiR.Text != ""))
                {
                    this.string_4 = this.txt_ccost.Text.Replace(",", string.Empty).Trim();
                    this.string_5 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.string_4);
                    double num2 = Convert.ToDouble(this.string_5);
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
                return this.tQwralQubiR.Text;
            }
            set
            {
                this.tQwralQubiR.Text = value;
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
                return this.string_0;
            }
            set
            {
                this.string_0 = value;
            }
        }
    }
}

