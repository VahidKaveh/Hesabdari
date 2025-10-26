namespace Mobile_Accounting
{
    using Atf.UI;
    using DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Hesabdaftarinew : Form
    {
        private bool bool_0;
        private bool bool_1;
        private bool bool_2;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private double double_0;
        private double double_1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
        private int int_0;
        private int int_1;
        private int int_2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private LabelX labelX1;
        private RadioButton rdb_barhesab;
        private RadioButton rdb_barsand;
        private RadioButton rdb_bedehkar;
        private RadioButton rdb_Bestankar;
        private RadioButton rdb_forooshgah;
        private RadioButton rdb_kasrNO;
        private RadioButton rdb_kkasrok;
        private RadioButton rdb_Pozforooshgah;
        private RadioButton rdb_VarizNo;
        private RadioButton rdb_VarizOk;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private System.Windows.Forms.TextBox txt_Amount;
        private Label txt_ctmname;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_description;

        public Frm_Hesabdaftarinew()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.string_3 = "";
            this.string_4 = "";
            this.string_5 = "";
            this.string_6 = "";
            this.string_7 = "99999";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked & (this.cmb_hesab.Text == ""))
            {
                MessageBox.Show("لطفا حساب دستگاه کارت خوان موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (this.rdb_barhesab.Checked & (this.cmb_hesab.Text == ""))
            {
                MessageBox.Show("لطفا حساب دستگاه کارت خوان موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if ((this.rdb_bedehkar.Checked && !this.rdb_kasrNO.Checked) && !this.rdb_kkasrok.Checked)
            {
                MessageBox.Show("لطفا نحوه اعمال عملیات روی صندوق را انتخاب نمایید");
            }
            else if ((this.rdb_Bestankar.Checked && !this.rdb_VarizOk.Checked) && !this.rdb_VarizNo.Checked)
            {
                MessageBox.Show("لطفا نحوه اعمال عملیات روی صندوق را انتخاب نمایید");
            }
            else if ((this.rdb_bedehkar.Checked && this.rdb_kkasrok.Checked) && (!this.rdb_barsand.Checked && !this.rdb_barhesab.Checked))
            {
                MessageBox.Show("لطفا نحوه اعمال عملیات روی صندوق را انتخاب نمایید");
            }
            else if ((this.rdb_Bestankar.Checked && this.rdb_VarizOk.Checked) && (!this.rdb_Pozforooshgah.Checked && !this.rdb_forooshgah.Checked))
            {
                MessageBox.Show("لطفا نحوه اعمال عملیات روی صندوق را انتخاب نمایید");
            }
            else
            {
                try
                {
                    if ((this.txt_ctmname.Text == "انتخاب مشتری(کلیک کنید)") | (this.txt_ctmname.Text == ""))
                    {
                        MessageBox.Show("لطفا مشتری موردنظر را انتخاب نمایید");
                        return;
                    }
                    if ((this.txt_Amount.Text == "") | (this.txt_Amount.Text == "0"))
                    {
                        MessageBox.Show("لطفا مبلغ را وارد کنید");
                        return;
                    }
                    if (this.txt_Date.Text == "")
                    {
                        MessageBox.Show("لطفا تاریخ را انتخاب نمایید");
                        return;
                    }
                    string str = this.txt_Amount.Text.Replace(",", string.Empty).Trim();
                    string str2 = this.txt_Amount.Text.Replace(",", string.Empty).Trim();
                    string str3 = this.txt_Amount.Text.Replace(",", string.Empty).Trim();
                    if (this.rdb_Bestankar.Checked)
                    {
                        str3 = "0";
                    }
                    if (this.rdb_bedehkar.Checked)
                    {
                        str2 = "0";
                    }
                    string text = "";
                    if (this.txt_ctmname.Text.Contains("-"))
                    {
                        text = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                    }
                    else
                    {
                        text = this.txt_ctmname.Text;
                    }
                    if (this.string_1 != "")
                    {
                        if (this.rdb_Bestankar.Checked)
                        {
                            this.double_1 = Convert.ToDouble(str2) - this.double_0;
                        }
                        if (this.rdb_bedehkar.Checked)
                        {
                            this.double_1 = Convert.ToDouble(str3) - this.double_0;
                        }
                        new Class13.Class14().method_0(string.Concat(new object[] { "update ZTabel2 set Number3= N'", str3, "',Number4= N'", str2, "',Text1= N'", this.txt_Date.GetText("yyyy/MM/dd"), "',Longtext1='", this.txt_description.Text, "' WHERE ID=", int.Parse(this.string_1) }));
                        Class1.string_12 = this.string_0;
                        if (this.rdb_bedehkar.Checked && !this.rdb_kkasrok.Checked)
                        {
                            MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                            PersianCalendar calendar = new PersianCalendar();
                            string str5 = "";
                            string str6 = "";
                            int month = calendar.GetMonth(DateTime.Now);
                            int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                            if (month < 10)
                            {
                                str5 = "0";
                            }
                            if (dayOfMonth < 10)
                            {
                                str6 = "0";
                            }
                            string str7 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str5, calendar.GetMonth(DateTime.Now), "/", str6, calendar.GetDayOfMonth(DateTime.Now) });
                            string str8 = DateTime.Now.ToString("T");
                            string str9 = "ویرایش حساب دفتری برای مشتری، کد مشتری: " + this.string_0;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                            base.Close();
                        }
                        else
                        {
                            if (!this.rdb_Bestankar.Checked || this.rdb_VarizOk.Checked)
                            {
                                goto Label_0BAD;
                            }
                            MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                            PersianCalendar calendar2 = new PersianCalendar();
                            string str10 = "";
                            string str11 = "";
                            int num3 = calendar2.GetMonth(DateTime.Now);
                            int num4 = calendar2.GetDayOfMonth(DateTime.Now);
                            if (num3 < 10)
                            {
                                str10 = "0";
                            }
                            if (num4 < 10)
                            {
                                str11 = "0";
                            }
                            string str12 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str10, calendar2.GetMonth(DateTime.Now), "/", str11, calendar2.GetDayOfMonth(DateTime.Now) });
                            string str13 = DateTime.Now.ToString("T");
                            string str14 = "ویرایش حساب دفتری برای مشتری، کد مشتری: " + this.string_0;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                            base.Close();
                        }
                        return;
                    }
                    string str15 = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                    List<SqlParameter> list = new List<SqlParameter>();
                    SqlParameter parameter = new SqlParameter {
                        ParameterName = "@Number1",
                        SqlDbType = SqlDbType.Int,
                        Value = Class1.string_12
                    };
                    SqlParameter parameter2 = new SqlParameter {
                        ParameterName = "@Number3",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = str3
                    };
                    SqlParameter parameter3 = new SqlParameter {
                        ParameterName = "@Number4",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = str2
                    };
                    SqlParameter parameter4 = new SqlParameter {
                        ParameterName = "@Text1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = this.txt_Date.GetText("yyyy/MM/dd")
                    };
                    SqlParameter parameter5 = new SqlParameter {
                        ParameterName = "@Text2",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = str15
                    };
                    SqlParameter parameter6 = new SqlParameter {
                        ParameterName = "@Longtext1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = this.txt_description.Text
                    };
                    SqlParameter parameter7 = new SqlParameter {
                        ParameterName = "@Tick1",
                        SqlDbType = SqlDbType.Bit,
                        Value = false
                    };
                    list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5, parameter6, parameter7 });
                    this.int_2 = this.class2_0.method_0("insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1, Tick1)\r\n                                            VALUES (@Number1, @Number3, @Number4, @Text1, @Text2, @Longtext1, @Tick1)", list);
                    if (this.rdb_bedehkar.Checked && !this.rdb_kkasrok.Checked)
                    {
                        MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                        PersianCalendar calendar3 = new PersianCalendar();
                        string str16 = "";
                        string str17 = "";
                        int num5 = calendar3.GetMonth(DateTime.Now);
                        int num6 = calendar3.GetDayOfMonth(DateTime.Now);
                        if (num5 < 10)
                        {
                            str16 = "0";
                        }
                        if (num6 < 10)
                        {
                            str17 = "0";
                        }
                        string str18 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str16, calendar3.GetMonth(DateTime.Now), "/", str17, calendar3.GetDayOfMonth(DateTime.Now) });
                        string str19 = DateTime.Now.ToString("T");
                        string str20 = "ثبت حساب دفتری برای مشتری، کد مشتری: " + Class1.string_12;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str18 + "', N'" + str19 + "', N'" + str20 + "' )");
                        base.Close();
                        return;
                    }
                    if (this.rdb_Bestankar.Checked && !this.rdb_VarizOk.Checked)
                    {
                        MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                        PersianCalendar calendar4 = new PersianCalendar();
                        string str21 = "";
                        string str22 = "";
                        int num7 = calendar4.GetMonth(DateTime.Now);
                        int num8 = calendar4.GetDayOfMonth(DateTime.Now);
                        if (num7 < 10)
                        {
                            str21 = "0";
                        }
                        if (num8 < 10)
                        {
                            str22 = "0";
                        }
                        string str23 = string.Concat(new object[] { calendar4.GetYear(DateTime.Now), "/", str21, calendar4.GetMonth(DateTime.Now), "/", str22, calendar4.GetDayOfMonth(DateTime.Now) });
                        string str24 = DateTime.Now.ToString("T");
                        string str25 = "ثبت حساب دفتری برای مشتری، کد مشتری: " + Class1.string_12;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str23 + "', N'" + str24 + "', N'" + str25 + "' )");
                        base.Close();
                        return;
                    }
                Label_0BAD:
                    if (this.rdb_bedehkar.Checked)
                    {
                        if (this.string_1 != "")
                        {
                            str3 = Convert.ToString(this.double_1);
                        }
                        if (this.rdb_kkasrok.Checked)
                        {
                            if (this.bool_1 && (this.double_0 == Convert.ToDouble(str)))
                            {
                                base.Close();
                                return;
                            }
                            try
                            {
                                SqlCommand command6;
                                string str26 = "2";
                                string str27 = "11";
                                double num9 = 0.0;
                                double num10 = 0.0;
                                int num11 = 0;
                                int num12 = 0;
                            Label_0C36:
                                num11++;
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
                                if (!this.rdb_barsand.Checked)
                                {
                                    goto Label_175D;
                                }
                                goto Label_1216;
                            Label_0C8F:
                                command6 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_8 + " ", connection);
                                command6.Transaction = transaction;
                                reader = command6.ExecuteReader();
                                while (reader.Read())
                                {
                                    num9 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                num10 = num9 - Convert.ToDouble(str3);
                                double num19 = 0.0;
                                int num20 = 0;
                                reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num20 = Convert.ToInt32(reader[0]);
                                }
                                reader.Close();
                                if (num20 > 0)
                                {
                                    string str35 = "";
                                    double num21 = 0.0;
                                    try
                                    {
                                        reader = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            str35 = reader[0].ToString();
                                        }
                                        reader.Close();
                                        reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str35 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num21 = Convert.ToDouble(reader["Mandeh_Final"]);
                                        }
                                        reader.Close();
                                    }
                                    catch
                                    {
                                        num21 = 0.0;
                                    }
                                    if (this.bool_2)
                                    {
                                        num10 -= Convert.ToDouble(this.double_0) * 2.0;
                                        num19 = (Convert.ToDouble(0) - ((Convert.ToDouble(this.double_0) * 2.0) + this.double_1)) + Convert.ToDouble(num21);
                                    }
                                    else
                                    {
                                        num19 = (Convert.ToDouble(0) - Convert.ToDouble(str3)) + Convert.ToDouble(num21);
                                    }
                                }
                                double num22 = 0.0;
                                if (this.bool_2)
                                {
                                    num22 = (Convert.ToDouble(this.double_0) * 2.0) + this.double_1;
                                }
                                else
                                {
                                    num22 = Convert.ToDouble(str3);
                                }
                                string str36 = "حساب دفتری-" + text;
                                command.CommandText = string.Concat(new object[] { 
                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", Class1.string_12, ", N'", str36, "', '", 0, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str27, "', N'", this.txt_description.Text, "', N'", 1, "', N'", this.cmb_hesab.Text,
                                    "', N'", num22, "', N'", num19, "' )"
                                });
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                                command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num10) + "'  WHERE ID= " + this.string_8 + " ";
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                                transaction.Commit();
                                num12 = 1;
                                connection.Close();
                                new Class13.Class14().method_0(string.Concat(new object[] { "update ZTabel2 set Tick1='", 1, "' WHERE ID=", this.int_2 }));
                                PersianCalendar calendar6 = new PersianCalendar();
                                string str37 = "";
                                string str38 = "";
                                int num23 = calendar6.GetMonth(DateTime.Now);
                                int num24 = calendar6.GetDayOfMonth(DateTime.Now);
                                if (num23 < 10)
                                {
                                    str37 = "0";
                                }
                                if (num24 < 10)
                                {
                                    str38 = "0";
                                }
                                string str39 = string.Concat(new object[] { calendar6.GetYear(DateTime.Now), "/", str37, calendar6.GetMonth(DateTime.Now), "/", str38, calendar6.GetDayOfMonth(DateTime.Now) });
                                string str40 = DateTime.Now.ToString("T");
                                string str41 = "ثبت حساب دفتری برای مشتری، کد مشتری: " + Class1.string_12;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str39 + "', N'" + str40 + "', N'" + str41 + "' )");
                                MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                                base.Close();
                            Label_120A:
                                if (num12 == 0)
                                {
                                    goto Label_0C36;
                                }
                                goto Label_179D;
                            Label_1216:
                                try
                                {
                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num9 = Convert.ToDouble(reader["TMoney"]);
                                    }
                                    reader.Close();
                                    num10 = num9 - Convert.ToDouble(str3);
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
                                        string str28 = "";
                                        double num15 = 0.0;
                                        try
                                        {
                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str28 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str28 + " ", connection) { Transaction = transaction }.ExecuteReader();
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
                                        if (this.bool_2)
                                        {
                                            num10 -= Convert.ToDouble(this.double_0) * 2.0;
                                            num13 = (Convert.ToDouble(0) - ((Convert.ToDouble(this.double_0) * 2.0) + this.double_1)) + Convert.ToDouble(num15);
                                        }
                                        else
                                        {
                                            num13 = (Convert.ToDouble(0) - Convert.ToDouble(str3)) + Convert.ToDouble(num15);
                                        }
                                    }
                                    double num16 = 0.0;
                                    if (this.bool_2)
                                    {
                                        num16 = (Convert.ToDouble(this.double_0) * 2.0) + this.double_1;
                                    }
                                    else
                                    {
                                        num16 = Convert.ToDouble(str3);
                                    }
                                    string str29 = "حساب دفتری-" + text;
                                    command.CommandText = string.Concat(new object[] { 
                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", Class1.string_12, ", N'", str29, "', '", 0, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str26, "', N'", this.txt_description.Text, "', N'", 0, "', N'', N'", num16,
                                        "', N'", num13, "' )"
                                    });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num10) + "'  WHERE ID= 1 ";
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    transaction.Commit();
                                    num12 = 1;
                                    connection.Close();
                                    PersianCalendar calendar5 = new PersianCalendar();
                                    string str30 = "";
                                    string str31 = "";
                                    int num17 = calendar5.GetMonth(DateTime.Now);
                                    int num18 = calendar5.GetDayOfMonth(DateTime.Now);
                                    if (num17 < 10)
                                    {
                                        str30 = "0";
                                    }
                                    if (num18 < 10)
                                    {
                                        str31 = "0";
                                    }
                                    string str32 = string.Concat(new object[] { calendar5.GetYear(DateTime.Now), "/", str30, calendar5.GetMonth(DateTime.Now), "/", str31, calendar5.GetDayOfMonth(DateTime.Now) });
                                    string str33 = DateTime.Now.ToString("T");
                                    string str34 = "ثبت حساب دفتری برای مشتری، کد مشتری: " + Class1.string_12;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str32 + "', N'" + str33 + "', N'" + str34 + "' )");
                                    MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                                    new Class13.Class14().method_0(string.Concat(new object[] { "update ZTabel2 set Tick1='", 1, "' WHERE ID=", this.int_2 }));
                                    base.Close();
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
                                    if (num11 > 10)
                                    {
                                        num12 = 1;
                                        MessageBox.Show(exception.Message + "به دلیل پردازش های فراوان وجه مورد نظر به صندوق افزوده نگردید.لطفا به صورت دستی وجه مورد نظر را به صندوق اضافه نمایید");
                                    }
                                }
                            Label_175D:
                                if (!this.rdb_barhesab.Checked)
                                {
                                    goto Label_120A;
                                }
                                goto Label_0C8F;
                            }
                            catch (Exception exception2)
                            {
                                MessageBox.Show(exception2.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                        }
                    }
                Label_179D:
                    if (this.rdb_Bestankar.Checked)
                    {
                        if (this.string_1 != "")
                        {
                            str2 = Convert.ToString(this.double_1);
                        }
                        if (this.rdb_VarizOk.Checked)
                        {
                            if (this.bool_2 && (this.double_0 == Convert.ToDouble(str)))
                            {
                                base.Close();
                            }
                            else
                            {
                                try
                                {
                                    string str42 = "1";
                                    double num25 = 0.0;
                                    double num26 = 0.0;
                                    int num27 = 0;
                                    int num28 = 0;
                                    do
                                    {
                                        num27++;
                                        SqlTransaction transaction2 = null;
                                        SqlConnection connection2 = new SqlConnection {
                                            ConnectionString = Class2.string_1
                                        };
                                        SqlCommand command10 = new SqlCommand {
                                            Connection = connection2
                                        };
                                        connection2.Open();
                                        transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                                        SqlDataReader reader2 = null;
                                        try
                                        {
                                            if (this.rdb_forooshgah.Checked)
                                            {
                                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num25 = Convert.ToDouble(reader2["TMoney"]);
                                                }
                                                reader2.Close();
                                                num26 = num25 + Convert.ToDouble(str2);
                                                double num29 = 0.0;
                                                int num30 = 0;
                                                reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num30 = Convert.ToInt32(reader2[0]);
                                                }
                                                reader2.Close();
                                                if (num30 > 0)
                                                {
                                                    string str43 = "";
                                                    double num31 = 0.0;
                                                    try
                                                    {
                                                        reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            str43 = reader2[0].ToString();
                                                        }
                                                        reader2.Close();
                                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str43 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num31 = Convert.ToDouble(reader2["Mandeh_Final"]);
                                                        }
                                                        reader2.Close();
                                                    }
                                                    catch
                                                    {
                                                        num31 = 0.0;
                                                    }
                                                    if (this.bool_1)
                                                    {
                                                        num29 = (((Convert.ToDouble(this.double_0) * 2.0) - this.double_1) - Convert.ToDouble(0)) + Convert.ToDouble(num31);
                                                    }
                                                    else
                                                    {
                                                        num29 = (Convert.ToDouble(str2) - Convert.ToDouble(0)) + Convert.ToDouble(num31);
                                                    }
                                                }
                                                double num32 = 0.0;
                                                if (this.bool_1)
                                                {
                                                    num32 = (Convert.ToDouble(this.double_0) * 2.0) - this.double_1;
                                                }
                                                else
                                                {
                                                    num32 = Convert.ToDouble(str2);
                                                }
                                                string str44 = "حساب دفتری-" + text;
                                                command10.CommandText = string.Concat(new object[] { 
                                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", Class1.string_12, ", N'", str44, "', '", num32, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str42, "', N'", this.txt_description.Text, "', N'", 0, "', N'', N'", 0,
                                                    "', N'", num29, "' )"
                                                });
                                                command10.Transaction = transaction2;
                                                command10.ExecuteNonQuery();
                                                command10.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num26) + "'  WHERE ID= 1 ";
                                                command10.Transaction = transaction2;
                                                command10.ExecuteNonQuery();
                                                transaction2.Commit();
                                                num28 = 1;
                                                connection2.Close();
                                                new Class13.Class14().method_0(string.Concat(new object[] { "update ZTabel2 set Tick1='", 1, "' WHERE ID=", this.int_2 }));
                                                PersianCalendar calendar7 = new PersianCalendar();
                                                string str45 = "";
                                                string str46 = "";
                                                int num33 = calendar7.GetMonth(DateTime.Now);
                                                int num34 = calendar7.GetDayOfMonth(DateTime.Now);
                                                if (num33 < 10)
                                                {
                                                    str45 = "0";
                                                }
                                                if (num34 < 10)
                                                {
                                                    str46 = "0";
                                                }
                                                string str47 = string.Concat(new object[] { calendar7.GetYear(DateTime.Now), "/", str45, calendar7.GetMonth(DateTime.Now), "/", str46, calendar7.GetDayOfMonth(DateTime.Now) });
                                                string str48 = DateTime.Now.ToString("T");
                                                string str49 = "ثبت حساب دفتری برای مشتری، کد مشتری: " + Class1.string_12;
                                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str47 + "', N'" + str48 + "', N'" + str49 + "' )");
                                                MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                                                base.Close();
                                            }
                                            if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_8 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num25 = Convert.ToDouble(reader2["TMoney"]);
                                                }
                                                reader2.Close();
                                                num26 = num25 + Convert.ToDouble(str2);
                                                double num35 = 0.0;
                                                int num36 = 0;
                                                reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num36 = Convert.ToInt32(reader2[0]);
                                                }
                                                reader2.Close();
                                                if (num36 > 0)
                                                {
                                                    string str50 = "";
                                                    double num37 = 0.0;
                                                    try
                                                    {
                                                        reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection2) { Transaction = transaction2 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            str50 = reader2[0].ToString();
                                                        }
                                                        reader2.Close();
                                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str50 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num37 = Convert.ToDouble(reader2["Mandeh_Final"]);
                                                        }
                                                        reader2.Close();
                                                    }
                                                    catch
                                                    {
                                                        num37 = 0.0;
                                                    }
                                                    if (this.bool_1)
                                                    {
                                                        num35 = (((Convert.ToDouble(this.double_0) * 2.0) - this.double_1) - Convert.ToDouble(0)) + Convert.ToDouble(num37);
                                                    }
                                                    else
                                                    {
                                                        num35 = (Convert.ToDouble(str2) - Convert.ToDouble(0)) + Convert.ToDouble(num37);
                                                    }
                                                }
                                                double num38 = 0.0;
                                                if (this.bool_1)
                                                {
                                                    num38 = (Convert.ToDouble(this.double_0) * 2.0) - this.double_1;
                                                }
                                                else
                                                {
                                                    num38 = Convert.ToDouble(str2);
                                                }
                                                string str51 = "حساب دفتری-" + text;
                                                command10.CommandText = string.Concat(new object[] { 
                                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", Class1.string_12, ", N'", str51, "', '", num38, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str42, "', N'", this.txt_description.Text, "', N'", 1, "', N'", this.cmb_hesab.Text,
                                                    "', N'", 0, "', N'", num35, "' )"
                                                });
                                                command10.Transaction = transaction2;
                                                command10.ExecuteNonQuery();
                                                command10.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num26) + "'  WHERE ID= " + this.string_8 + " ";
                                                command10.Transaction = transaction2;
                                                command10.ExecuteNonQuery();
                                                transaction2.Commit();
                                                num28 = 1;
                                                connection2.Close();
                                                new Class13.Class14().method_0(string.Concat(new object[] { "update ZTabel2 set Tick1='", 1, "' WHERE ID=", this.int_2 }));
                                                PersianCalendar calendar8 = new PersianCalendar();
                                                string str52 = "";
                                                string str53 = "";
                                                int num39 = calendar8.GetMonth(DateTime.Now);
                                                int num40 = calendar8.GetDayOfMonth(DateTime.Now);
                                                if (num39 < 10)
                                                {
                                                    str52 = "0";
                                                }
                                                if (num40 < 10)
                                                {
                                                    str53 = "0";
                                                }
                                                string str54 = string.Concat(new object[] { calendar8.GetYear(DateTime.Now), "/", str52, calendar8.GetMonth(DateTime.Now), "/", str53, calendar8.GetDayOfMonth(DateTime.Now) });
                                                string str55 = DateTime.Now.ToString("T");
                                                string str56 = "ثبت حساب دفتری برای مشتری، کد مشتری: " + Class1.string_12;
                                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str54 + "', N'" + str55 + "', N'" + str56 + "' )");
                                                MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                                                base.Close();
                                            }
                                        }
                                        catch (Exception exception3)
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
                                            if (num27 > 10)
                                            {
                                                num28 = 1;
                                                MessageBox.Show(exception3.Message + "به دلیل پردازش های فراوان وجه مورد نظر به صندوق افزوده نگردید.لطفا به صورت دستی وجه مورد نظر را به صندوق اضافه نمایید");
                                            }
                                        }
                                    }
                                    while (num28 == 0);
                                }
                                catch (Exception exception4)
                                {
                                    MessageBox.Show(exception4.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                }
                            }
                        }
                    }
                }
                catch (Exception exception5)
                {
                    MessageBox.Show(exception5.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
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

        private void Frm_Hesabdaftarinew_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.int_0 == 0)
            {
                Class1.string_12 = "";
                Class1.string_2 = "";
            }
        }

        private void Frm_Hesabdaftarinew_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Hesabdaftarinew_Load(object sender, EventArgs e)
        {
            this.txt_Amount.MaxLength = 0x13;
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
            this.txt_ctmname.Text = Class1.string_2;
            if (this.string_1 != "")
            {
                this.txt_ctmname.Text = this.string_2;
                this.txt_ctmname.Enabled = false;
                this.txt_description.Text = this.string_5;
                this.txt_Date.Text = this.string_6;
                if (this.string_3 != "0")
                {
                    this.txt_Amount.Text = this.string_3;
                    this.rdb_bedehkar.Checked = true;
                    this.bool_1 = true;
                }
                if (this.string_4 != "0")
                {
                    this.txt_Amount.Text = this.string_4;
                    this.rdb_Bestankar.Checked = true;
                    this.bool_2 = true;
                }
            }
            if (this.rdb_bedehkar.Checked)
            {
                this.rdb_kasrNO.Visible = true;
                this.rdb_kkasrok.Visible = true;
                this.rdb_VarizNo.Visible = false;
                this.rdb_VarizOk.Visible = false;
                if (this.Dataupdate1 == 1)
                {
                    if (this.bool_0)
                    {
                        this.rdb_kkasrok.Enabled = false;
                        this.rdb_kkasrok.Checked = true;
                        this.rdb_kasrNO.Visible = false;
                        this.labelX1.Visible = false;
                    }
                    else
                    {
                        this.rdb_kasrNO.Enabled = false;
                        this.rdb_kkasrok.Visible = false;
                        this.rdb_kasrNO.Checked = true;
                        this.labelX1.Visible = true;
                    }
                }
            }
            if (this.rdb_Bestankar.Checked)
            {
                this.rdb_kasrNO.Visible = false;
                this.rdb_kkasrok.Visible = false;
                this.rdb_VarizNo.Visible = true;
                this.rdb_VarizOk.Visible = true;
                if (this.Dataupdate1 == 1)
                {
                    if (this.bool_0)
                    {
                        this.rdb_VarizOk.Enabled = false;
                        this.rdb_VarizOk.Checked = true;
                        this.rdb_VarizNo.Visible = false;
                        this.labelX1.Visible = false;
                    }
                    else
                    {
                        this.rdb_VarizNo.Enabled = false;
                        this.rdb_VarizOk.Visible = false;
                        this.rdb_VarizNo.Checked = true;
                        this.labelX1.Visible = true;
                    }
                }
            }
            if ((this.txt_Amount.Text == "") | (this.txt_Amount.Text == null))
            {
                this.txt_Amount.Text = "0";
            }
            this.double_0 = Convert.ToDouble(this.txt_Amount.Text.Replace(",", string.Empty).Trim());
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Hesabdaftarinew));
            this.label1 = new Label();
            this.label2 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.groupBox4 = new GroupBox();
            this.rdb_kkasrok = new RadioButton();
            this.rdb_kasrNO = new RadioButton();
            this.rdb_VarizOk = new RadioButton();
            this.rdb_VarizNo = new RadioButton();
            this.groupBox3 = new GroupBox();
            this.rdb_barsand = new RadioButton();
            this.rdb_barhesab = new RadioButton();
            this.labelX1 = new LabelX();
            this.cmb_hesab = new ComboBox();
            this.rdb_forooshgah = new RadioButton();
            this.rdb_Pozforooshgah = new RadioButton();
            this.txt_ctmname = new Label();
            this.label3 = new Label();
            this.txt_Date = new DateTimeSelector();
            this.label5 = new Label();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.txt_description = new System.Windows.Forms.TextBox();
            this.txt_Amount = new System.Windows.Forms.TextBox();
            this.groupBox2 = new GroupBox();
            this.rdb_Bestankar = new RadioButton();
            this.rdb_bedehkar = new RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.groupBox2.SuspendLayout();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x214, 0x70);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x27, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "مبلغ:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x216, 0x20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(70, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x216, 0x93);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x40, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "توضیحات:";
            this.label4.Click += new EventHandler(this.label4_Click);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.txt_ctmname);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btn_Sabt);
            this.groupBox1.Controls.Add(this.btn_Enseraf);
            this.groupBox1.Controls.Add(this.txt_description);
            this.groupBox1.Controls.Add(this.txt_Amount);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x278, 0x153);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox4.Controls.Add(this.rdb_kkasrok);
            this.groupBox4.Controls.Add(this.rdb_kasrNO);
            this.groupBox4.Controls.Add(this.rdb_VarizOk);
            this.groupBox4.Controls.Add(this.rdb_VarizNo);
            this.groupBox4.Location = new Point(8, 170);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x267, 0x33);
            this.groupBox4.TabIndex = 0x3a;
            this.groupBox4.TabStop = false;
            this.rdb_kkasrok.AutoSize = true;
            this.rdb_kkasrok.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_kkasrok.ForeColor = Color.Red;
            this.rdb_kkasrok.Location = new Point(0xd0, 20);
            this.rdb_kkasrok.Name = "rdb_kkasrok";
            this.rdb_kkasrok.Size = new Size(0x99, 0x19);
            this.rdb_kkasrok.TabIndex = 14;
            this.rdb_kkasrok.Text = "ثبت با کسر مبلغ از صندوق";
            this.rdb_kkasrok.UseVisualStyleBackColor = true;
            this.rdb_kkasrok.Visible = false;
            this.rdb_kkasrok.CheckedChanged += new EventHandler(this.rdb_kkasrok_CheckedChanged);
            this.rdb_kasrNO.AutoSize = true;
            this.rdb_kasrNO.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_kasrNO.ForeColor = Color.Blue;
            this.rdb_kasrNO.Location = new Point(0x1b3, 20);
            this.rdb_kasrNO.Name = "rdb_kasrNO";
            this.rdb_kasrNO.Size = new Size(170, 0x19);
            this.rdb_kasrNO.TabIndex = 15;
            this.rdb_kasrNO.TabStop = true;
            this.rdb_kasrNO.Text = "ثبت بدون کسر مبلغ از صندوق";
            this.rdb_kasrNO.UseVisualStyleBackColor = true;
            this.rdb_kasrNO.Visible = false;
            this.rdb_kasrNO.CheckedChanged += new EventHandler(this.rdb_kasrNO_CheckedChanged);
            this.rdb_VarizOk.AutoSize = true;
            this.rdb_VarizOk.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_VarizOk.ForeColor = Color.Red;
            this.rdb_VarizOk.Location = new Point(0xcf, 20);
            this.rdb_VarizOk.Name = "rdb_VarizOk";
            this.rdb_VarizOk.Size = new Size(0x9a, 0x19);
            this.rdb_VarizOk.TabIndex = 0x37;
            this.rdb_VarizOk.Text = "ثبت با واریز وجه به صندوق";
            this.rdb_VarizOk.UseVisualStyleBackColor = true;
            this.rdb_VarizOk.Visible = false;
            this.rdb_VarizOk.CheckedChanged += new EventHandler(this.rdb_VarizOk_CheckedChanged);
            this.rdb_VarizNo.AutoSize = true;
            this.rdb_VarizNo.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_VarizNo.ForeColor = Color.Blue;
            this.rdb_VarizNo.Location = new Point(0x1b2, 20);
            this.rdb_VarizNo.Name = "rdb_VarizNo";
            this.rdb_VarizNo.Size = new Size(0xab, 0x19);
            this.rdb_VarizNo.TabIndex = 0x38;
            this.rdb_VarizNo.TabStop = true;
            this.rdb_VarizNo.Text = "ثبت بدون واریز وجه به صندوق";
            this.rdb_VarizNo.UseVisualStyleBackColor = true;
            this.rdb_VarizNo.Visible = false;
            this.rdb_VarizNo.CheckedChanged += new EventHandler(this.rdb_VarizNo_CheckedChanged);
            this.groupBox3.Controls.Add(this.rdb_barsand);
            this.groupBox3.Controls.Add(this.rdb_barhesab);
            this.groupBox3.Controls.Add(this.labelX1);
            this.groupBox3.Controls.Add(this.cmb_hesab);
            this.groupBox3.Controls.Add(this.rdb_forooshgah);
            this.groupBox3.Controls.Add(this.rdb_Pozforooshgah);
            this.groupBox3.Location = new Point(8, 0xd7);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x267, 0x4f);
            this.groupBox3.TabIndex = 0x39;
            this.groupBox3.TabStop = false;
            this.rdb_barsand.AutoSize = true;
            this.rdb_barsand.Checked = true;
            this.rdb_barsand.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_barsand.Location = new Point(0x1e8, 0x11);
            this.rdb_barsand.Name = "rdb_barsand";
            this.rdb_barsand.Size = new Size(0x76, 0x18);
            this.rdb_barsand.TabIndex = 0x4b;
            this.rdb_barsand.TabStop = true;
            this.rdb_barsand.Text = "برداشت از صندوق";
            this.rdb_barsand.UseVisualStyleBackColor = true;
            this.rdb_barsand.Visible = false;
            this.rdb_barhesab.AutoSize = true;
            this.rdb_barhesab.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_barhesab.Location = new Point(0x1ed, 0x2f);
            this.rdb_barhesab.Name = "rdb_barhesab";
            this.rdb_barhesab.Size = new Size(0x71, 0x18);
            this.rdb_barhesab.TabIndex = 0x4c;
            this.rdb_barhesab.Text = "برداشت از حساب";
            this.rdb_barhesab.UseVisualStyleBackColor = true;
            this.rdb_barhesab.Visible = false;
            this.rdb_barhesab.CheckedChanged += new EventHandler(this.rdb_barhesab_CheckedChanged);
            this.labelX1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.labelX1.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderBottomColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX1.BackgroundStyle.BorderColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderLeftColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX1.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderRightColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderRightWidth = 1;
            this.labelX1.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderTopColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderTopWidth = 1;
            this.labelX1.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX1.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(6, 0x10);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x25b, 0x39);
            this.labelX1.TabIndex = 0x4a;
            this.labelX1.Text = "بعد از ویرایش ،در صورت نیاز به اصلاح صندوق به صورت دستی اقدام نمایید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.Visible = false;
            this.labelX1.WordWrap = true;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(9, 0x2e);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x126, 0x1a);
            this.cmb_hesab.TabIndex = 0x36;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.cmb_hesab_SelectedIndexChanged);
            this.rdb_forooshgah.AutoSize = true;
            this.rdb_forooshgah.Checked = true;
            this.rdb_forooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_forooshgah.Location = new Point(0x16c, 0x10);
            this.rdb_forooshgah.Name = "rdb_forooshgah";
            this.rdb_forooshgah.Size = new Size(0xf3, 0x18);
            this.rdb_forooshgah.TabIndex = 0x35;
            this.rdb_forooshgah.TabStop = true;
            this.rdb_forooshgah.Text = "واریز مبلغ دریافتی به صندوق اصلی فروشگاه";
            this.rdb_forooshgah.UseVisualStyleBackColor = true;
            this.rdb_forooshgah.Visible = false;
            this.rdb_forooshgah.CheckedChanged += new EventHandler(this.rdb_forooshgah_CheckedChanged);
            this.rdb_Pozforooshgah.AutoSize = true;
            this.rdb_Pozforooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_Pozforooshgah.Location = new Point(0x130, 0x2e);
            this.rdb_Pozforooshgah.Name = "rdb_Pozforooshgah";
            this.rdb_Pozforooshgah.Size = new Size(0x12f, 0x18);
            this.rdb_Pozforooshgah.TabIndex = 0x37;
            this.rdb_Pozforooshgah.Text = "دریافت وجه از طریق دستگاه کارت خوان(واریز به حساب)";
            this.rdb_Pozforooshgah.UseVisualStyleBackColor = true;
            this.rdb_Pozforooshgah.Visible = false;
            this.rdb_Pozforooshgah.CheckedChanged += new EventHandler(this.rdb_Pozforooshgah_CheckedChanged);
            this.txt_ctmname.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Enabled = false;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(290, 0x1a);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(0xec, 0x20);
            this.txt_ctmname.TabIndex = 1;
            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x117, 0x6f);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x27, 0x15);
            this.label3.TabIndex = 0x36;
            this.label3.Text = "ریال";
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(13, 0x13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 9;
            this.txt_Date.UsePersianFormat = true;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x8f, 0x17);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x3e, 0x15);
            this.label5.TabIndex = 0x34;
            this.label5.Text = "تاریخ ثبت:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x66, 0x12e);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 7;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(13, 0x12e);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 8;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.txt_description.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_description.Location = new Point(0x11, 0x92);
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new Size(0x1ff, 0x16);
            this.txt_description.TabIndex = 6;
            this.txt_description.Enter += new EventHandler(this.txt_description_Enter);
            this.txt_Amount.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Amount.Location = new Point(0x144, 0x6c);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.RightToLeft = RightToLeft.No;
            this.txt_Amount.Size = new Size(0xcc, 0x1d);
            this.txt_Amount.TabIndex = 5;
            this.txt_Amount.TextAlign = HorizontalAlignment.Right;
            this.txt_Amount.TextChanged += new EventHandler(this.txt_Amount_TextChanged);
            this.txt_Amount.Enter += new EventHandler(this.txt_Amount_Enter);
            this.txt_Amount.KeyPress += new KeyPressEventHandler(this.txt_Amount_KeyPress);
            this.groupBox2.Controls.Add(this.rdb_Bestankar);
            this.groupBox2.Controls.Add(this.rdb_bedehkar);
            this.groupBox2.Location = new Point(290, 0x35);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xec, 0x31);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.rdb_Bestankar.AutoSize = true;
            this.rdb_Bestankar.Location = new Point(12, 0x10);
            this.rdb_Bestankar.Name = "rdb_Bestankar";
            this.rdb_Bestankar.Size = new Size(0x44, 0x19);
            this.rdb_Bestankar.TabIndex = 4;
            this.rdb_Bestankar.Text = "بستانکار";
            this.rdb_Bestankar.UseVisualStyleBackColor = true;
            this.rdb_Bestankar.CheckedChanged += new EventHandler(this.rdb_Bestankar_CheckedChanged);
            this.rdb_bedehkar.AutoSize = true;
            this.rdb_bedehkar.Checked = true;
            this.rdb_bedehkar.Location = new Point(0xa1, 0x10);
            this.rdb_bedehkar.Name = "rdb_bedehkar";
            this.rdb_bedehkar.Size = new Size(60, 0x19);
            this.rdb_bedehkar.TabIndex = 3;
            this.rdb_bedehkar.TabStop = true;
            this.rdb_bedehkar.Text = "بدهکار";
            this.rdb_bedehkar.UseVisualStyleBackColor = true;
            this.rdb_bedehkar.CheckedChanged += new EventHandler(this.rdb_bedehkar_CheckedChanged);
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x27f, 0x15c);
            base.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Hesabdaftarinew";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت حساب های دفتری";
            base.FormClosing += new FormClosingEventHandler(this.Frm_Hesabdaftarinew_FormClosing);
            base.Load += new EventHandler(this.Frm_Hesabdaftarinew_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Hesabdaftarinew_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            base.ResumeLayout(false);
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void rdb_barhesab_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_barhesab.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_7 + "'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
            }
        }

        private void rdb_bedehkar_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_bedehkar.Checked)
            {
                this.rdb_Pozforooshgah.Visible = false;
                this.rdb_forooshgah.Visible = false;
                this.rdb_kasrNO.Visible = true;
                this.rdb_kkasrok.Visible = true;
                this.rdb_VarizNo.Visible = false;
                this.rdb_VarizOk.Visible = false;
                this.cmb_hesab.Visible = false;
                this.rdb_Pozforooshgah.Checked = false;
                this.rdb_forooshgah.Checked = false;
                this.rdb_kasrNO.Checked = false;
                this.rdb_kkasrok.Checked = false;
                this.rdb_VarizNo.Checked = false;
                this.rdb_VarizOk.Checked = false;
                if (this.Dataupdate1 == 1)
                {
                    if (this.bool_0)
                    {
                        this.rdb_kkasrok.Enabled = false;
                        this.rdb_kkasrok.Checked = true;
                        this.rdb_kasrNO.Visible = false;
                        this.labelX1.Visible = false;
                    }
                    else
                    {
                        this.rdb_kasrNO.Enabled = false;
                        this.rdb_kkasrok.Visible = false;
                        this.rdb_kasrNO.Checked = true;
                        this.labelX1.Visible = true;
                    }
                }
            }
        }

        private void rdb_Bestankar_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Bestankar.Checked)
            {
                this.rdb_barhesab.Visible = false;
                this.rdb_barsand.Visible = false;
                this.rdb_kasrNO.Visible = false;
                this.rdb_kkasrok.Visible = false;
                this.rdb_VarizNo.Visible = true;
                this.rdb_VarizOk.Visible = true;
                this.cmb_hesab.Visible = false;
                this.rdb_barhesab.Checked = false;
                this.rdb_barsand.Checked = false;
                this.rdb_kasrNO.Checked = false;
                this.rdb_kkasrok.Checked = false;
                this.rdb_VarizNo.Checked = false;
                this.rdb_VarizOk.Checked = false;
                if (this.Dataupdate1 == 1)
                {
                    if (this.bool_0)
                    {
                        this.rdb_VarizOk.Enabled = false;
                        this.rdb_VarizOk.Checked = true;
                        this.rdb_VarizNo.Visible = false;
                        this.labelX1.Visible = false;
                    }
                    else
                    {
                        this.rdb_VarizNo.Enabled = false;
                        this.rdb_VarizOk.Visible = false;
                        this.rdb_VarizNo.Checked = true;
                        this.labelX1.Visible = true;
                    }
                }
            }
        }

        private void rdb_forooshgah_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdb_kasrNO_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_kasrNO.Checked)
            {
                this.rdb_barhesab.Visible = false;
                this.rdb_barsand.Visible = false;
                this.cmb_hesab.Visible = false;
                this.rdb_barhesab.Checked = false;
                this.rdb_barsand.Checked = false;
            }
        }

        private void rdb_kkasrok_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_kkasrok.Checked)
            {
                this.rdb_barhesab.Visible = true;
                this.rdb_barsand.Visible = true;
                this.rdb_barhesab.Checked = false;
                this.rdb_barsand.Checked = false;
            }
        }

        private void rdb_Pozforooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_7 + "'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
            }
        }

        private void rdb_VarizNo_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_VarizNo.Checked)
            {
                this.rdb_Pozforooshgah.Visible = false;
                this.rdb_forooshgah.Visible = false;
            }
        }

        private void rdb_VarizOk_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_VarizOk.Checked)
            {
                this.rdb_Pozforooshgah.Visible = true;
                this.rdb_forooshgah.Visible = true;
            }
        }

        private void txt_Amount_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Amount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Amount.Text != string.Empty)
                {
                    this.txt_Amount.Text = string.Format("{0:N0}", double.Parse(this.txt_Amount.Text.Replace(",", "")));
                    this.txt_Amount.Select(this.txt_Amount.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                new Frm_Selectctm().ShowDialog();
                if (Class1.string_2 != "")
                {
                    this.txt_ctmname.Text = Class1.string_2;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
            }
        }

        private void txt_description_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        public string Dataamountbedeh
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

        public string Databestankar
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

        public int Dataclearclass1
        {
            get
            {
                return this.int_0;
            }
            set
            {
                this.int_0 = value;
            }
        }

        public string Datactmid1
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

        public string Datactmname1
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

        public string Datadiscrip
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

        public string Dataradifid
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

        public bool Datatashkhis
        {
            get
            {
                return this.bool_0;
            }
            set
            {
                this.bool_0 = value;
            }
        }

        public int Dataupdate1
        {
            get
            {
                return this.int_1;
            }
            set
            {
                this.int_1 = value;
            }
        }

        public string String_0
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
    }
}

