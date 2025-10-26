namespace Mobile_Accounting
{
    using Atf.UI;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_SbtPCash : Form
    {
        private RadButton btn_Check;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox chk_Check;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private double iFirvzecyxv;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lbl_Makhfi;
        private RadioButton rdb_forooshgah;
        private RadioButton rdb_Pozforooshgah;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private System.Windows.Forms.TextBox txt_Checkamount;
        private System.Windows.Forms.TextBox txt_Cost;
        private System.Windows.Forms.TextBox txt_CtmID;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_For;
        private System.Windows.Forms.TextBox txt_ghabelbar;
        private System.Windows.Forms.TextBox txt_MCash;
        private System.Windows.Forms.TextBox txt_Mpos;
        private System.Windows.Forms.TextBox txt_Name;

        public Frm_SbtPCash()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "0";
            this.string_1 = "0";
            this.string_2 = "0";
            this.string_5 = "99999";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if (this.rdb_forooshgah.Checked)
            {
                try
                {
                    if (this.txt_Cost.Text == "")
                    {
                        MessageBox.Show("مبلغ وارد نشده است.حداقل مبلغ 0 ریال می باشد", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        SqlCommand command2;
                        SqlTransaction transaction = null;
                        SqlDataReader reader = null;
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command = new SqlCommand {
                            Connection = connection
                        };
                        int num = 0;
                        int num2 = 0;
                        do
                        {
                            num++;
                            connection.Close();
                            connection.Open();
                            transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                            try
                            {
                                command2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) {
                                    Transaction = transaction
                                };
                                reader = command2.ExecuteReader();
                                while (reader.Read())
                                {
                                    this.iFirvzecyxv = (double) reader["TMoney"];
                                }
                                reader.Close();
                                this.txt_MCash.Text = Convert.ToString(this.iFirvzecyxv);
                                if (this.iFirvzecyxv < 0.0)
                                {
                                    this.txt_ghabelbar.Text = "0";
                                }
                                else
                                {
                                    this.txt_ghabelbar.Text = this.iFirvzecyxv.ToString();
                                }
                                this.string_4 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                                if (this.string_1 == "2")
                                {
                                    this.btn_Enseraf.Enabled = false;
                                }
                                transaction.Commit();
                                num2 = 1;
                                connection.Close();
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
                                if (num > 5)
                                {
                                    num2 = 1;
                                    MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            }
                        }
                        while (num2 == 0);
                        double num3 = Convert.ToDouble(this.txt_ghabelbar.Text.Replace(",", string.Empty).Trim());
                        double num4 = Convert.ToDouble(this.txt_MCash.Text.Replace(",", string.Empty).Trim());
                        string str = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                        double num5 = Convert.ToDouble(str);
                        if (num3 < num5)
                        {
                            if (MessageBox.Show("موجودی صندوق برای پرداخت این مبلغ کافی نیست.آیا مایل به افزایش موجودی صندوق فروشگاه هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                            {
                                new Frm_Sarmaye().ShowDialog();
                                int num6 = 0;
                                int num7 = 0;
                                do
                                {
                                    try
                                    {
                                        num6++;
                                        connection.Close();
                                        connection.Open();
                                        transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                                        command2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) {
                                            Transaction = transaction
                                        };
                                        reader = command2.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            this.iFirvzecyxv = (double) reader["TMoney"];
                                        }
                                        reader.Close();
                                        this.txt_MCash.Text = Convert.ToString(this.iFirvzecyxv);
                                        if (this.iFirvzecyxv < 0.0)
                                        {
                                            this.txt_ghabelbar.Text = "0";
                                        }
                                        else
                                        {
                                            this.txt_ghabelbar.Text = this.iFirvzecyxv.ToString();
                                        }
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
                                }
                                while (num7 == 0);
                            }
                        }
                        else
                        {
                            try
                            {
                                connection.Close();
                                connection.Open();
                                transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                                try
                                {
                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        this.iFirvzecyxv = (double) reader["TMoney"];
                                    }
                                    reader.Close();
                                    this.txt_MCash.Text = Convert.ToString(this.iFirvzecyxv);
                                    if (this.iFirvzecyxv < 0.0)
                                    {
                                        this.txt_ghabelbar.Text = "0";
                                    }
                                    else
                                    {
                                        this.txt_ghabelbar.Text = this.iFirvzecyxv.ToString();
                                    }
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
                                    MessageBox.Show(exception2.Message + "خطا-پردازش انجام نشد- مجددا سعی نمایید");
                                    return;
                                }
                                if ((this.string_2 == "0") & (this.txt_Cost.Text != "0"))
                                {
                                    int num8 = Convert.ToInt32(this.txt_CtmID.Text);
                                    double num9 = num4 - Convert.ToDouble(str);
                                    num9 += Convert.ToDouble(this.lbl_Makhfi.Text);
                                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num9) + "'  WHERE ID= 1 ";
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    double num10 = 0.0;
                                    int num11 = 0;
                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num11 = Convert.ToInt32(reader[0]);
                                    }
                                    reader.Close();
                                    if (num11 > 0)
                                    {
                                        string str2 = "";
                                        double num12 = 0.0;
                                        try
                                        {
                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str2 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num12 = Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num12 = 0.0;
                                        }
                                        num10 = (Convert.ToDouble(0) - Convert.ToDouble(str)) + Convert.ToDouble(num12);
                                    }
                                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", num8, ", N'", this.txt_Name.Text, "', '0', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '2', N'", this.txt_For.Text, "', '', N'", 0, "', '", str, "', N'", num10, "' )" });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    Class1.string_11 = "1";
                                    transaction.Commit();
                                    connection.Close();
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
                                    string str7 = "پرداخت وجه از صندوق یا حساب" + this.txt_For.Text;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                                    MessageBox.Show("وجه موردنظر با موفقیت از صندوق کسر گردید");
                                    base.Close();
                                }
                                else if (this.string_2 != "0")
                                {
                                    int num15 = Convert.ToInt32(this.txt_CtmID.Text);
                                    double num16 = num4 - Convert.ToDouble(str);
                                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num16) + "'  WHERE ID= 1 ";
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    double num17 = 0.0;
                                    int num18 = 0;
                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num18 = Convert.ToInt32(reader[0]);
                                    }
                                    reader.Close();
                                    if (num18 > 0)
                                    {
                                        string str8 = "";
                                        double num19 = 0.0;
                                        try
                                        {
                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str8 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str8 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num19 = Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num19 = 0.0;
                                        }
                                        num17 = (Convert.ToDouble(0) - Convert.ToDouble(str)) + Convert.ToDouble(num19);
                                    }
                                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", num15, ", N'", this.txt_Name.Text, "', '0', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '13', N'", this.txt_For.Text, "', '', N'", 0, "', '", str, "', N'", num17, "' )" });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    Class1.string_3 = "0";
                                    transaction.Commit();
                                    connection.Close();
                                    PersianCalendar calendar2 = new PersianCalendar();
                                    string str9 = "";
                                    string str10 = "";
                                    int num20 = calendar2.GetMonth(DateTime.Now);
                                    int num21 = calendar2.GetDayOfMonth(DateTime.Now);
                                    if (num20 < 10)
                                    {
                                        str9 = "0";
                                    }
                                    if (num21 < 10)
                                    {
                                        str10 = "0";
                                    }
                                    string str11 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str9, calendar2.GetMonth(DateTime.Now), "/", str10, calendar2.GetDayOfMonth(DateTime.Now) });
                                    string str12 = DateTime.Now.ToString("T");
                                    string str13 = "پرداخت وجه از صندوق یا حساب" + this.txt_For.Text;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str11 + "', N'" + str12 + "', N'" + str13 + "' )");
                                    MessageBox.Show("وجه موردنظر با موفقیت از صندوق کسر گردید");
                                    base.Close();
                                }
                                else
                                {
                                    Class1.string_3 = "0";
                                    transaction.Commit();
                                    connection.Close();
                                    base.Close();
                                }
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
                                MessageBox.Show(exception3.Message + "خطا-پردازش انجام نشد- مجددا سعی نمایید");
                            }
                        }
                    }
                }
                catch (Exception exception4)
                {
                    MessageBox.Show(exception4.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    base.Close();
                }
            }
            else if (this.rdb_Pozforooshgah.Checked & (this.cmb_hesab.Text == ""))
            {
                MessageBox.Show("لطفا حساب دستگاه کارت خوان موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                try
                {
                    if (this.txt_Cost.Text == "")
                    {
                        MessageBox.Show("مبلغ وارد نشده است.حداقل مبلغ 0 ریال می باشد", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        SqlTransaction transaction2 = null;
                        SqlDataReader reader2 = null;
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command9 = new SqlCommand {
                            Connection = connection2
                        };
                        int num22 = 0;
                        int num23 = 0;
                        do
                        {
                            num22++;
                            connection2.Close();
                            connection2.Open();
                            transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                            try
                            {
                                SqlCommand command10 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection2) {
                                    Transaction = transaction2
                                };
                                reader2 = command10.ExecuteReader();
                                while (reader2.Read())
                                {
                                    this.iFirvzecyxv = Convert.ToDouble(reader2["TMoney"]);
                                }
                                reader2.Close();
                                this.txt_Mpos.Text = Convert.ToString(this.iFirvzecyxv);
                                this.string_4 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                                if (this.string_1 == "2")
                                {
                                    this.btn_Enseraf.Enabled = false;
                                }
                                transaction2.Commit();
                                num23 = 1;
                                connection2.Close();
                            }
                            catch (Exception exception5)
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
                                if (num22 > 5)
                                {
                                    num23 = 1;
                                    MessageBox.Show(exception5.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            }
                        }
                        while (num23 == 0);
                        string str14 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                        try
                        {
                            connection2.Close();
                            connection2.Open();
                            transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                            try
                            {
                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    this.iFirvzecyxv = Convert.ToDouble(reader2["TMoney"]);
                                }
                                reader2.Close();
                                this.txt_Mpos.Text = Convert.ToString(this.iFirvzecyxv);
                            }
                            catch (Exception exception6)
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
                                MessageBox.Show(exception6.Message + "خطا-پردازش انجام نشد- مجددا سعی نمایید");
                                return;
                            }
                            if ((this.string_2 == "0") & (this.txt_Cost.Text != "0"))
                            {
                                int num24 = Convert.ToInt32(this.txt_CtmID.Text);
                                double num25 = this.iFirvzecyxv - Convert.ToDouble(str14);
                                num25 += Convert.ToDouble(this.lbl_Makhfi.Text);
                                command9.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num25) + "'  where ID= " + this.string_6 + " ";
                                command9.Transaction = transaction2;
                                command9.ExecuteNonQuery();
                                double num26 = 0.0;
                                int num27 = 0;
                                reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num27 = Convert.ToInt32(reader2[0]);
                                }
                                reader2.Close();
                                if (num27 > 0)
                                {
                                    string str15 = "";
                                    double num28 = 0.0;
                                    try
                                    {
                                        reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            str15 = reader2[0].ToString();
                                        }
                                        reader2.Close();
                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str15 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            num28 = Convert.ToDouble(reader2["Mandeh_Final"]);
                                        }
                                        reader2.Close();
                                    }
                                    catch
                                    {
                                        num28 = 0.0;
                                    }
                                    num26 = (Convert.ToDouble(0) - Convert.ToDouble(str14)) + Convert.ToDouble(num28);
                                }
                                command9.CommandText = string.Concat(new object[] { 
                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", num24, ", N'", this.txt_Name.Text, "', '0', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '2', N'", this.txt_For.Text, "', N'", this.cmb_hesab.Text, "', N'", this.rdb_Pozforooshgah.Checked, "', '", str14, "', N'", num26,
                                    "' )"
                                });
                                command9.Transaction = transaction2;
                                command9.ExecuteNonQuery();
                                Class1.string_11 = "1";
                                transaction2.Commit();
                                connection2.Close();
                                PersianCalendar calendar3 = new PersianCalendar();
                                string str16 = "";
                                string str17 = "";
                                int num29 = calendar3.GetMonth(DateTime.Now);
                                int num30 = calendar3.GetDayOfMonth(DateTime.Now);
                                if (num29 < 10)
                                {
                                    str16 = "0";
                                }
                                if (num30 < 10)
                                {
                                    str17 = "0";
                                }
                                string str18 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str16, calendar3.GetMonth(DateTime.Now), "/", str17, calendar3.GetDayOfMonth(DateTime.Now) });
                                string str19 = DateTime.Now.ToString("T");
                                string str20 = "پرداخت وجه از صندوق یا حساب" + this.txt_For.Text;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str18 + "', N'" + str19 + "', N'" + str20 + "' )");
                                MessageBox.Show("وجه موردنظر با موفقیت از حساب کسر گردید");
                                base.Close();
                            }
                            else if (this.string_2 != "0")
                            {
                                int num31 = Convert.ToInt32(this.txt_CtmID.Text);
                                double num32 = this.iFirvzecyxv - Convert.ToDouble(str14);
                                num32 += Convert.ToDouble(this.lbl_Makhfi.Text);
                                command9.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num32) + "'  where ID= " + this.string_6 + " ";
                                command9.Transaction = transaction2;
                                command9.ExecuteNonQuery();
                                double num33 = 0.0;
                                int num34 = 0;
                                reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num34 = Convert.ToInt32(reader2[0]);
                                }
                                reader2.Close();
                                if (num34 > 0)
                                {
                                    string str21 = "";
                                    double num35 = 0.0;
                                    try
                                    {
                                        reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            str21 = reader2[0].ToString();
                                        }
                                        reader2.Close();
                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str21 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            num35 = Convert.ToDouble(reader2["Mandeh_Final"]);
                                        }
                                        reader2.Close();
                                    }
                                    catch
                                    {
                                        num35 = 0.0;
                                    }
                                    num33 = (Convert.ToDouble(0) - Convert.ToDouble(str14)) + Convert.ToDouble(num35);
                                }
                                command9.CommandText = string.Concat(new object[] { 
                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", num31, ", N'", this.txt_Name.Text, "', '0', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '13', N'", this.txt_For.Text, "', N'", this.cmb_hesab.Text, "', N'", this.rdb_Pozforooshgah.Checked, "', '", str14, "', N'", num33,
                                    "' )"
                                });
                                command9.Transaction = transaction2;
                                command9.ExecuteNonQuery();
                                Class1.string_3 = "0";
                                transaction2.Commit();
                                connection2.Close();
                                PersianCalendar calendar4 = new PersianCalendar();
                                string str22 = "";
                                string str23 = "";
                                int num36 = calendar4.GetMonth(DateTime.Now);
                                int num37 = calendar4.GetDayOfMonth(DateTime.Now);
                                if (num36 < 10)
                                {
                                    str22 = "0";
                                }
                                if (num37 < 10)
                                {
                                    str23 = "0";
                                }
                                string str24 = string.Concat(new object[] { calendar4.GetYear(DateTime.Now), "/", str22, calendar4.GetMonth(DateTime.Now), "/", str23, calendar4.GetDayOfMonth(DateTime.Now) });
                                string str25 = DateTime.Now.ToString("T");
                                string str26 = "پرداخت وجه از صندوق یا حساب" + this.txt_For.Text;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str24 + "', N'" + str25 + "', N'" + str26 + "' )");
                                MessageBox.Show("وجه موردنظر با موفقیت از حساب کسر گردید");
                                base.Close();
                            }
                            else
                            {
                                Class1.string_3 = "0";
                                transaction2.Commit();
                                connection2.Close();
                                base.Close();
                            }
                        }
                        catch (Exception exception7)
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
                            MessageBox.Show(exception7.Message + "خطا-پردازش انجام نشد- مجددا سعی نمایید");
                        }
                    }
                }
                catch (Exception exception8)
                {
                    MessageBox.Show(exception8.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    base.Close();
                }
            }
        }

        private void chk_Check_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chk_Check.Checked)
            {
                this.txt_Checkamount.Enabled = false;
                this.txt_Checkamount.Text = "";
                this.btn_Check.Enabled = false;
                this.btn_Sabt.Enabled = true;
            }
            if (this.chk_Check.Checked)
            {
                this.txt_Checkamount.Enabled = true;
                this.btn_Sabt.Enabled = false;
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

        private void EsgrvjwXbug(object sender, EventArgs e)
        {
            if (this.cmb_hesab.Text != "")
            {
                this.string_6 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_hesab.Text + "'").ToString();
                if (this.rdb_Pozforooshgah.Checked)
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
                    SqlDataReader reader = null;
                    int num = 0;
                    int num2 = 0;
                    do
                    {
                        num++;
                        try
                        {
                            double num3 = 0.0;
                            reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num3 = Convert.ToDouble(reader["TMoney"]);
                            }
                            reader.Close();
                            this.txt_Mpos.Text = num3.ToString();
                            transaction.Commit();
                            num2 = 1;
                            connection.Close();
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
                            if (num > 5)
                            {
                                num2 = 1;
                                MessageBox.Show(exception.Message + "خطا در دریافت مانده حساب", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num2 == 0);
                }
            }
        }

        private void Frm_SbtPCash_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_SbtPCash_Load(object sender, EventArgs e)
        {
            this.txt_Cost.MaxLength = 0x13;
            this.txt_Checkamount.MaxLength = 0x13;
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
                string str4 = "1";
                int num3 = 0;
                do
                {
                    try
                    {
                        num3++;
                        this.iFirvzecyxv = Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK) where ID= 1  "));
                        this.txt_MCash.Text = Convert.ToString(this.iFirvzecyxv);
                        this.string_4 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                        if (this.string_1 == "2")
                        {
                            this.btn_Enseraf.Enabled = false;
                        }
                        if (this.iFirvzecyxv < 0.0)
                        {
                            this.txt_ghabelbar.Text = "0";
                        }
                        else
                        {
                            this.txt_ghabelbar.Text = this.iFirvzecyxv.ToString();
                        }
                        str4 = "2";
                    }
                    catch
                    {
                        if (num3 > 10)
                        {
                            MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            str4 = "2";
                            return;
                        }
                    }
                }
                while (str4 == "1");
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.txt_Cost = new System.Windows.Forms.TextBox();
            this.txt_For = new System.Windows.Forms.TextBox();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.txt_Checkamount = new System.Windows.Forms.TextBox();
            this.btn_Check = new RadButton();
            this.chk_Check = new CheckBox();
            this.txt_MCash = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.lbl_Makhfi = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.txt_ghabelbar = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.cmb_hesab = new ComboBox();
            this.rdb_Pozforooshgah = new RadioButton();
            this.rdb_forooshgah = new RadioButton();
            this.txt_Mpos = new System.Windows.Forms.TextBox();
            this.label8 = new Label();
            this.groupBox1.SuspendLayout();
            this.btn_Check.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x20d, 0x10);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x3f, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد مشتری:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x131, 0x11);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x20d, 0x33);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x21, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "مبلغ:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x84, 0x12);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x27, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاریخ:";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x131, 0x34);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x23, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "بابت:";
            this.txt_CtmID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(400, 14);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.ReadOnly = true;
            this.txt_CtmID.RightToLeft = RightToLeft.No;
            this.txt_CtmID.Size = new Size(0x7a, 0x1c);
            this.txt_CtmID.TabIndex = 6;
            this.txt_CtmID.TabStop = false;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0xb1, 15);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.ReadOnly = true;
            this.txt_Name.Size = new Size(0x7f, 0x1c);
            this.txt_Name.TabIndex = 7;
            this.txt_Name.TabStop = false;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(400, 0x31);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.RightToLeft = RightToLeft.No;
            this.txt_Cost.Size = new Size(0x7a, 30);
            this.txt_Cost.TabIndex = 1;
            this.txt_Cost.TextAlign = HorizontalAlignment.Center;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.txt_Cost.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.txt_For.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_For.Location = new Point(6, 50);
            this.txt_For.Multiline = true;
            this.txt_For.Name = "txt_For";
            this.txt_For.ReadOnly = true;
            this.txt_For.Size = new Size(0x12a, 0x59);
            this.txt_For.TabIndex = 9;
            this.txt_For.TabStop = false;
            this.groupBox1.Controls.Add(this.txt_Mpos);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.cmb_hesab);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.rdb_Pozforooshgah);
            this.groupBox1.Controls.Add(this.txt_Checkamount);
            this.groupBox1.Controls.Add(this.rdb_forooshgah);
            this.groupBox1.Controls.Add(this.btn_Check);
            this.groupBox1.Controls.Add(this.chk_Check);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_Cost);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_For);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x259, 0xf4);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(7, 15);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x7c, 0x1d);
            this.txt_Date.TabIndex = 50;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Checkamount.Enabled = false;
            this.txt_Checkamount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Checkamount.Location = new Point(400, 0x55);
            this.txt_Checkamount.Name = "txt_Checkamount";
            this.txt_Checkamount.Size = new Size(0x7a, 30);
            this.txt_Checkamount.TabIndex = 3;
            this.txt_Checkamount.Tag = "";
            this.txt_Checkamount.Text = "0";
            this.txt_Checkamount.TextAlign = HorizontalAlignment.Center;
            this.txt_Checkamount.TextChanged += new EventHandler(this.txt_Checkamount_TextChanged);
            this.txt_Checkamount.KeyPress += new KeyPressEventHandler(this.txt_Checkamount_KeyPress);
            this.txt_Checkamount.KeyUp += new KeyEventHandler(this.txt_Checkamount_KeyUp);
            this.btn_Check.Cursor = Cursors.Hand;
            this.btn_Check.Enabled = false;
            this.btn_Check.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Check.Location = new Point(400, 0x79);
            this.btn_Check.Name = "btn_Check";
            this.btn_Check.Size = new Size(0x7a, 0x20);
            this.btn_Check.TabIndex = 4;
            this.btn_Check.Text = "ثبت چک";
            this.btn_Check.Click += new EventHandler(this.Nnarvfflian);
            this.chk_Check.AutoSize = true;
            this.chk_Check.Location = new Point(0x20b, 0x58);
            this.chk_Check.Name = "chk_Check";
            this.chk_Check.Size = new Size(0x48, 0x19);
            this.chk_Check.TabIndex = 2;
            this.chk_Check.Text = "ثبت چک";
            this.chk_Check.UseVisualStyleBackColor = true;
            this.chk_Check.CheckedChanged += new EventHandler(this.chk_Check_CheckedChanged);
            this.txt_MCash.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MCash.Location = new Point(0x110, 0xfe);
            this.txt_MCash.Name = "txt_MCash";
            this.txt_MCash.ReadOnly = true;
            this.txt_MCash.RightToLeft = RightToLeft.No;
            this.txt_MCash.Size = new Size(0xad, 30);
            this.txt_MCash.TabIndex = 11;
            this.txt_MCash.TabStop = false;
            this.txt_MCash.TextAlign = HorizontalAlignment.Center;
            this.txt_MCash.TextChanged += new EventHandler(this.txt_MCash_TextChanged);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x1c1, 0x101);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x95, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "کل موجودی صندوق فروشگاه:";
            this.lbl_Makhfi.AutoSize = true;
            this.lbl_Makhfi.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Makhfi.Location = new Point(0x30, 340);
            this.lbl_Makhfi.Name = "lbl_Makhfi";
            this.lbl_Makhfi.Size = new Size(0x11, 0x15);
            this.lbl_Makhfi.TabIndex = 12;
            this.lbl_Makhfi.Text = "0";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(9, 0x11c);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x58, 0x20);
            this.btn_Enseraf.TabIndex = 6;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x67, 0x11c);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x58, 0x20);
            this.btn_Sabt.TabIndex = 5;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.txt_ghabelbar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ghabelbar.Location = new Point(0x110, 0x120);
            this.txt_ghabelbar.Name = "txt_ghabelbar";
            this.txt_ghabelbar.ReadOnly = true;
            this.txt_ghabelbar.RightToLeft = RightToLeft.Yes;
            this.txt_ghabelbar.Size = new Size(0xad, 30);
            this.txt_ghabelbar.TabIndex = 14;
            this.txt_ghabelbar.TabStop = false;
            this.txt_ghabelbar.TextAlign = HorizontalAlignment.Center;
            this.txt_ghabelbar.TextChanged += new EventHandler(this.txt_ghabelbar_TextChanged);
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x1c0, 0x125);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x74, 0x15);
            this.label7.TabIndex = 13;
            this.label7.Text = "موجودی قابل برداشت:";
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(0xe9, 0xc6);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0xf3, 0x1a);
            this.cmb_hesab.TabIndex = 0x36;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.EsgrvjwXbug);
            this.rdb_Pozforooshgah.AutoSize = true;
            this.rdb_Pozforooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_Pozforooshgah.Location = new Point(0x1e2, 0xc7);
            this.rdb_Pozforooshgah.Name = "rdb_Pozforooshgah";
            this.rdb_Pozforooshgah.Size = new Size(0x71, 0x18);
            this.rdb_Pozforooshgah.TabIndex = 0x37;
            this.rdb_Pozforooshgah.Text = "برداشت از حساب";
            this.rdb_Pozforooshgah.UseVisualStyleBackColor = true;
            this.rdb_Pozforooshgah.CheckedChanged += new EventHandler(this.rdb_Pozforooshgah_CheckedChanged);
            this.rdb_forooshgah.AutoSize = true;
            this.rdb_forooshgah.Checked = true;
            this.rdb_forooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_forooshgah.Location = new Point(0x1b0, 0xa6);
            this.rdb_forooshgah.Name = "rdb_forooshgah";
            this.rdb_forooshgah.Size = new Size(0xa3, 0x18);
            this.rdb_forooshgah.TabIndex = 0x35;
            this.rdb_forooshgah.TabStop = true;
            this.rdb_forooshgah.Text = "برداشت از صندوق فروشگاه";
            this.rdb_forooshgah.UseVisualStyleBackColor = true;
            this.txt_Mpos.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Mpos.Location = new Point(6, 0xc5);
            this.txt_Mpos.Name = "txt_Mpos";
            this.txt_Mpos.ReadOnly = true;
            this.txt_Mpos.RightToLeft = RightToLeft.Yes;
            this.txt_Mpos.Size = new Size(160, 0x1c);
            this.txt_Mpos.TabIndex = 0x10;
            this.txt_Mpos.TabStop = false;
            this.txt_Mpos.TextAlign = HorizontalAlignment.Center;
            this.txt_Mpos.Visible = false;
            this.txt_Mpos.TextChanged += new EventHandler(this.txt_Mpos_TextChanged);
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(170, 200);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x36, 0x15);
            this.label8.TabIndex = 15;
            this.label8.Text = "موجودی:";
            this.label8.Visible = false;
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x261, 0x146);
            base.ControlBox = false;
            base.Controls.Add(this.txt_ghabelbar);
            base.Controls.Add(this.label7);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.lbl_Makhfi);
            base.Controls.Add(this.txt_MCash);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtPCash";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت پرداخت وجه نقد";
            base.Load += new EventHandler(this.Frm_SbtPCash_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtPCash_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Check.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void Nnarvfflian(object sender, EventArgs e)
        {
            try
            {
                string str = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                Frm_SbtPCheck check2 = new Frm_SbtPCheck {
                    Datacheckamount = str,
                    Dataforb = this.txt_For.Text,
                    DataIdclose = "1"
                };
                check2.ShowDialog();
                if (Class1.string_4 == "0")
                {
                    this.btn_Check.Enabled = false;
                    this.chk_Check.Enabled = false;
                    this.txt_Checkamount.Enabled = false;
                    this.btn_Sabt.Enabled = true;
                    this.btn_Sabt.Focus();
                    this.btn_Enseraf.Enabled = false;
                    Class1.string_4 = "1";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void rdb_Pozforooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_5 + "'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
                this.label8.Visible = true;
                this.txt_Mpos.Visible = true;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
                this.label8.Visible = false;
                this.txt_Mpos.Visible = false;
                this.txt_Mpos.Text = "";
            }
        }

        private void txt_Checkamount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Checkamount_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_3 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Checkamount.Text != "")
                {
                    double num = Convert.ToDouble(this.string_3);
                    double num3 = Convert.ToDouble(this.string_4) - num;
                    this.txt_Cost.Text = Convert.ToString(num3);
                }
                if ((this.txt_Checkamount.Text != "") && (Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0))
                {
                    MessageBox.Show("مبلغ چک وارد شده صحیح نیست.مبلغ چک باید کوچکتر یا مساوی مبلغ کل پرداختی باشد");
                    this.txt_Checkamount.Text = "0";
                    this.string_3 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    if (this.txt_Checkamount.Text != "")
                    {
                        double num5 = Convert.ToDouble(this.string_3);
                        double num7 = Convert.ToDouble(this.string_4) - num5;
                        this.txt_Cost.Text = Convert.ToString(num7);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void txt_Checkamount_TextChanged(object sender, EventArgs e)
        {
            this.btn_Check.Enabled = true;
            if (!this.txt_Checkamount.Text.Contains("-") && (this.txt_Checkamount.Text != string.Empty))
            {
                this.txt_Checkamount.Text = string.Format("{0:N0}", double.Parse(this.txt_Checkamount.Text.Replace(",", "")));
                this.txt_Checkamount.Select(this.txt_Checkamount.TextLength, 0);
            }
        }

        private void txt_Cost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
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

        private void txt_ghabelbar_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_ghabelbar.Text.Contains("-") && (this.txt_ghabelbar.Text != string.Empty))
            {
                this.txt_ghabelbar.Text = string.Format("{0:N0}", double.Parse(this.txt_ghabelbar.Text.Replace(",", "")));
                this.txt_ghabelbar.Select(this.txt_ghabelbar.TextLength, 0);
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

        private void txt_Mpos_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Mpos.Text.Contains("-") && (this.txt_Mpos.Text != string.Empty))
            {
                this.txt_Mpos.Text = string.Format("{0:N0}", double.Parse(this.txt_Mpos.Text.Replace(",", "")));
                this.txt_Mpos.Select(this.txt_Mpos.TextLength, 0);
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

        public string Dataenserafcom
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

        public string Datahazineh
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

        public string Datavosoll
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
                return this.lbl_Makhfi.Text;
            }
            set
            {
                this.lbl_Makhfi.Text = value;
            }
        }

        public string String_2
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

