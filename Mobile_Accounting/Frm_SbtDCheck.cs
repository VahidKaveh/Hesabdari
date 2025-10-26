namespace Mobile_Accounting
{
    using Atf.UI;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_SbtDCheck : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_NewCtm;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private DateTimeSelector dateTimeSelector1;
        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private IContainer icontainer_0;
        private int int_0;
        private int int_1;
        private int int_2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private System.Windows.Forms.TextBox txt_AccountN;
        private System.Windows.Forms.TextBox txt_Bank;
        private System.Windows.Forms.TextBox txt_checkA;
        private System.Windows.Forms.TextBox txt_CheckN;
        private Label txt_ctmname;
        private System.Windows.Forms.TextBox txt_Date;
        private System.Windows.Forms.TextBox txt_For;
        private System.Windows.Forms.TextBox txt_Time;

        public Frm_SbtDCheck()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "0";
            this.string_1 = "0";
            this.string_3 = "0";
            this.string_4 = "0";
            this.string_7 = "";
            this.string_8 = "";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_NewCtm_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_2 = "";
                Frm_SbtMoshtari moshtari = new Frm_SbtMoshtari {
                    Datacheck = 1
                };
                moshtari.ShowDialog();
                if (Class1.string_2 != "")
                {
                    this.txt_ctmname.Text = Class1.string_2;
                }
                if (this.txt_ctmname.Text == "")
                {
                    this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if ((((((((this.txt_AccountN.Text == "") | (this.txt_Bank.Text == "")) | (this.txt_For.Text == "")) | (this.txt_checkA.Text == "")) | (this.txt_CheckN.Text == "")) | (this.txt_ctmname.Text == "")) | (this.dateTimeSelector1.Text == "")) | (this.txt_ctmname.Text == "انتخاب مشتری(کلیک کنید)"))
            {
                MessageBox.Show("لطفا تمامی فیلدها را کامل نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    if (this.string_6 == "1")
                    {
                        if (this.string_0 == "0")
                        {
                            string text = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                            string str2 = this.txt_checkA.Text.Replace(",", string.Empty).Trim();
                            int num = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone = N'" + this.txt_ctmname.Text + "'"));
                            this.txt_ctmname.Text = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                            List<SqlParameter> list = new List<SqlParameter>();
                            SqlParameter parameter = new SqlParameter {
                                ParameterName = "@Ctm_ID1",
                                SqlDbType = SqlDbType.Int,
                                Value = num
                            };
                            SqlParameter parameter2 = new SqlParameter {
                                ParameterName = "@Ctm_FullName1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_ctmname.Text
                            };
                            SqlParameter parameter3 = new SqlParameter {
                                ParameterName = "@Check_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_CheckN.Text
                            };
                            SqlParameter parameter4 = new SqlParameter {
                                ParameterName = "@Amount1",
                                SqlDbType = SqlDbType.Float,
                                Value = str2
                            };
                            SqlParameter parameter5 = new SqlParameter {
                                ParameterName = "@Bank1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Bank.Text
                            };
                            SqlParameter parameter6 = new SqlParameter {
                                ParameterName = "@Account_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_AccountN.Text
                            };
                            SqlParameter parameter7 = new SqlParameter {
                                ParameterName = "@Type1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = "1"
                            };
                            SqlParameter parameter8 = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.Text
                            };
                            SqlParameter parameter9 = new SqlParameter {
                                ParameterName = "@Time_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Time.Text
                            };
                            SqlParameter parameter10 = new SqlParameter {
                                ParameterName = "@Date_21",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = text
                            };
                            SqlParameter parameter11 = new SqlParameter {
                                ParameterName = "@ForB1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_For.Text
                            };
                            SqlParameter parameter12 = new SqlParameter {
                                ParameterName = "@ID_Essential1",
                                SqlDbType = SqlDbType.Int,
                                Value = -1
                            };
                            SqlParameter parameter13 = new SqlParameter {
                                ParameterName = "@Receipt1",
                                SqlDbType = SqlDbType.Bit,
                                Value = false
                            };
                            list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5, parameter6, parameter7, parameter8, parameter9, parameter10, parameter11, parameter12, parameter13 });
                            this.class2_0.method_0("insert into Check1  \r\n                                            (Ctm_ID,Ctm_FullName,Check_Number,Amount,Bank,Account_Number,Type,Date_1,Time_1,Date_2,ForB,ID_Essential,Receipt) \r\n                                            VALUES (@Ctm_ID1, @Ctm_FullName1, @Check_Number1, @Amount1, @Bank1, @Account_Number1, @Type1, @Date_11, @Time_11, @Date_21,\r\n                                                    @ForB1, @ID_Essential1, @Receipt1)", list);
                            Class1.string_3 = "0";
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
                            string str7 = "ثبت چک شماره" + this.txt_CheckN.Text + "-" + this.txt_For.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                            MessageBox.Show("چک مورد نظر با موفقیت ثبت شد", "پیام");
                            this.txt_AccountN.Text = "";
                            this.txt_Bank.Text = "";
                            this.txt_CheckN.Text = "";
                            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
                            this.txt_For.Text = "";
                            this.txt_checkA.Text = "";
                            Class1.string_4 = "0";
                            base.Close();
                        }
                    }
                    else if (this.string_4 == "1")
                    {
                        if (this.string_0 == "0")
                        {
                            string str8 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                            string str9 = this.txt_checkA.Text.Replace(",", string.Empty).Trim();
                            int num4 = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.txt_ctmname.Text + "'"));
                            this.txt_ctmname.Text = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                            List<SqlParameter> list2 = new List<SqlParameter>();
                            SqlParameter parameter27 = new SqlParameter {
                                ParameterName = "@Ctm_ID1",
                                SqlDbType = SqlDbType.Int,
                                Value = num4
                            };
                            SqlParameter parameter28 = new SqlParameter {
                                ParameterName = "@Ctm_FullName1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_ctmname.Text
                            };
                            SqlParameter parameter29 = new SqlParameter {
                                ParameterName = "@Check_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_CheckN.Text
                            };
                            SqlParameter parameter30 = new SqlParameter {
                                ParameterName = "@Amount1",
                                SqlDbType = SqlDbType.Float,
                                Value = str9
                            };
                            SqlParameter parameter31 = new SqlParameter {
                                ParameterName = "@Bank1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Bank.Text
                            };
                            SqlParameter parameter32 = new SqlParameter {
                                ParameterName = "@Account_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_AccountN.Text
                            };
                            SqlParameter parameter33 = new SqlParameter {
                                ParameterName = "@Type1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = "1"
                            };
                            SqlParameter parameter34 = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.Text
                            };
                            SqlParameter parameter35 = new SqlParameter {
                                ParameterName = "@Time_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Time.Text
                            };
                            SqlParameter parameter36 = new SqlParameter {
                                ParameterName = "@Date_21",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = str8
                            };
                            SqlParameter parameter37 = new SqlParameter {
                                ParameterName = "@ForB1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_For.Text
                            };
                            SqlParameter parameter38 = new SqlParameter {
                                ParameterName = "@ID_Essential1",
                                SqlDbType = SqlDbType.Int,
                                Value = this.string_1
                            };
                            SqlParameter parameter39 = new SqlParameter {
                                ParameterName = "@Receipt1",
                                SqlDbType = SqlDbType.Bit,
                                Value = false
                            };
                            list2.AddRange(new SqlParameter[] { parameter27, parameter28, parameter29, parameter30, parameter31, parameter32, parameter33, parameter34, parameter35, parameter36, parameter37, parameter38, parameter39 });
                            this.class2_0.method_0("insert into Check1  \r\n                                            (Ctm_ID,Ctm_FullName,Check_Number,Amount,Bank,Account_Number,Type,Date_1,Time_1,Date_2,ForB,ID_Essential,Receipt) \r\n                                            VALUES (@Ctm_ID1, @Ctm_FullName1, @Check_Number1, @Amount1, @Bank1, @Account_Number1, @Type1, @Date_11, @Time_11, @Date_21,\r\n                                                    @ForB1, @ID_Essential1, @Receipt1)", list2);
                            PersianCalendar calendar2 = new PersianCalendar();
                            string str10 = "";
                            string str11 = "";
                            int num5 = calendar2.GetMonth(DateTime.Now);
                            int num6 = calendar2.GetDayOfMonth(DateTime.Now);
                            if (num5 < 10)
                            {
                                str10 = "0";
                            }
                            if (num6 < 10)
                            {
                                str11 = "0";
                            }
                            string str12 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str10, calendar2.GetMonth(DateTime.Now), "/", str11, calendar2.GetDayOfMonth(DateTime.Now) });
                            string str13 = DateTime.Now.ToString("T");
                            string str14 = "ثبت چک شماره" + this.txt_CheckN.Text + "-" + this.txt_For.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                            MessageBox.Show("چک مورد نظر با موفقیت ثبت شد", "پیام");
                            this.txt_AccountN.Text = "";
                            this.txt_Bank.Text = "";
                            this.txt_CheckN.Text = "";
                            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
                            this.txt_For.Text = "";
                            this.txt_checkA.Text = "";
                            Class1.string_4 = "0";
                            base.Close();
                        }
                    }
                    else if (this.string_4 == "3")
                    {
                        if (this.string_0 == "0")
                        {
                            string str15 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                            string str16 = this.txt_checkA.Text.Replace(",", string.Empty).Trim();
                            int num7 = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.txt_ctmname.Text + "'"));
                            this.txt_ctmname.Text = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                            List<SqlParameter> list3 = new List<SqlParameter>();
                            SqlParameter parameter53 = new SqlParameter {
                                ParameterName = "@Ctm_ID1",
                                SqlDbType = SqlDbType.Int,
                                Value = num7
                            };
                            SqlParameter parameter54 = new SqlParameter {
                                ParameterName = "@Ctm_FullName1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_ctmname.Text
                            };
                            SqlParameter parameter55 = new SqlParameter {
                                ParameterName = "@Check_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_CheckN.Text
                            };
                            SqlParameter parameter56 = new SqlParameter {
                                ParameterName = "@Amount1",
                                SqlDbType = SqlDbType.Float,
                                Value = str16
                            };
                            SqlParameter parameter57 = new SqlParameter {
                                ParameterName = "@Bank1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Bank.Text
                            };
                            SqlParameter parameter58 = new SqlParameter {
                                ParameterName = "@Account_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_AccountN.Text
                            };
                            SqlParameter parameter59 = new SqlParameter {
                                ParameterName = "@Type1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = "1"
                            };
                            SqlParameter parameter60 = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.Text
                            };
                            SqlParameter parameter61 = new SqlParameter {
                                ParameterName = "@Time_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Time.Text
                            };
                            SqlParameter parameter62 = new SqlParameter {
                                ParameterName = "@Date_21",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = str15
                            };
                            SqlParameter parameter63 = new SqlParameter {
                                ParameterName = "@ForB1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_For.Text
                            };
                            SqlParameter parameter64 = new SqlParameter {
                                ParameterName = "@ID_Essential1",
                                SqlDbType = SqlDbType.Int,
                                Value = this.string_3
                            };
                            SqlParameter parameter65 = new SqlParameter {
                                ParameterName = "@Receipt1",
                                SqlDbType = SqlDbType.Bit,
                                Value = false
                            };
                            list3.AddRange(new SqlParameter[] { parameter53, parameter54, parameter55, parameter56, parameter57, parameter58, parameter59, parameter60, parameter61, parameter62, parameter63, parameter64, parameter65 });
                            this.class2_0.method_0("insert into Check1  \r\n                                            (Ctm_ID,Ctm_FullName,Check_Number,Amount,Bank,Account_Number,Type,Date_1,Time_1,Date_2,ForB,ID_Essential,Receipt) \r\n                                            VALUES (@Ctm_ID1, @Ctm_FullName1, @Check_Number1, @Amount1, @Bank1, @Account_Number1, @Type1, @Date_11, @Time_11, @Date_21,\r\n                                                    @ForB1, @ID_Essential1, @Receipt1)", list3);
                            PersianCalendar calendar3 = new PersianCalendar();
                            string str17 = "";
                            string str18 = "";
                            int num8 = calendar3.GetMonth(DateTime.Now);
                            int num9 = calendar3.GetDayOfMonth(DateTime.Now);
                            if (num8 < 10)
                            {
                                str17 = "0";
                            }
                            if (num9 < 10)
                            {
                                str18 = "0";
                            }
                            string str19 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str17, calendar3.GetMonth(DateTime.Now), "/", str18, calendar3.GetDayOfMonth(DateTime.Now) });
                            string str20 = DateTime.Now.ToString("T");
                            string str21 = "ثبت چک شماره" + this.txt_CheckN.Text + "-" + this.txt_For.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str19 + "', N'" + str20 + "', N'" + str21 + "' )");
                            MessageBox.Show("چک مورد نظر با موفقیت ثبت شد", "پیام");
                            this.txt_AccountN.Text = "";
                            this.txt_Bank.Text = "";
                            this.txt_CheckN.Text = "";
                            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
                            this.txt_For.Text = "";
                            this.txt_checkA.Text = "";
                            Class1.string_4 = "0";
                            base.Close();
                        }
                    }
                    else
                    {
                        if (this.string_0 == "0")
                        {
                            string str22 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                            string str23 = this.txt_checkA.Text.Replace(",", string.Empty).Trim();
                            int num10 = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.txt_ctmname.Text + "'"));
                            this.txt_ctmname.Text = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                            List<SqlParameter> list4 = new List<SqlParameter>();
                            SqlParameter parameter79 = new SqlParameter {
                                ParameterName = "@Ctm_ID1",
                                SqlDbType = SqlDbType.Int,
                                Value = num10
                            };
                            SqlParameter parameter80 = new SqlParameter {
                                ParameterName = "@Ctm_FullName1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_ctmname.Text
                            };
                            SqlParameter parameter81 = new SqlParameter {
                                ParameterName = "@Check_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_CheckN.Text
                            };
                            SqlParameter parameter82 = new SqlParameter {
                                ParameterName = "@Amount1",
                                SqlDbType = SqlDbType.Float,
                                Value = str23
                            };
                            SqlParameter parameter83 = new SqlParameter {
                                ParameterName = "@Bank1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Bank.Text
                            };
                            SqlParameter parameter84 = new SqlParameter {
                                ParameterName = "@Account_Number1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_AccountN.Text
                            };
                            SqlParameter parameter85 = new SqlParameter {
                                ParameterName = "@Type1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = "1"
                            };
                            SqlParameter parameter86 = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.Text
                            };
                            SqlParameter parameter87 = new SqlParameter {
                                ParameterName = "@Time_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Time.Text
                            };
                            SqlParameter parameter88 = new SqlParameter {
                                ParameterName = "@Date_21",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = str22
                            };
                            SqlParameter parameter89 = new SqlParameter {
                                ParameterName = "@ForB1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_For.Text
                            };
                            SqlParameter parameter90 = new SqlParameter {
                                ParameterName = "@OrderId1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.string_2
                            };
                            SqlParameter parameter91 = new SqlParameter {
                                ParameterName = "@Receipt1",
                                SqlDbType = SqlDbType.Bit,
                                Value = false
                            };
                            SqlParameter parameter92 = new SqlParameter {
                                ParameterName = "@ID_Essential1",
                                SqlDbType = SqlDbType.Int,
                                Value = 0
                            };
                            list4.AddRange(new SqlParameter[] { parameter79, parameter80, parameter81, parameter82, parameter83, parameter84, parameter85, parameter86, parameter87, parameter88, parameter89, parameter90, parameter91, parameter92 });
                            this.class2_0.method_0("insert into Check1  \r\n                                            (Ctm_ID,Ctm_FullName,Check_Number,Amount,Bank,Account_Number,Type,Date_1,Time_1,Date_2,ForB,OrderId,Receipt,ID_Essential) \r\n                                            VALUES (@Ctm_ID1, @Ctm_FullName1, @Check_Number1, @Amount1, @Bank1, @Account_Number1, @Type1, @Date_11, @Time_11, @Date_21,\r\n                                                    @ForB1, @OrderId1, @Receipt1, @ID_Essential1)", list4);
                            Class1.string_3 = "0";
                            PersianCalendar calendar4 = new PersianCalendar();
                            string str24 = "";
                            string str25 = "";
                            int num11 = calendar4.GetMonth(DateTime.Now);
                            int num12 = calendar4.GetDayOfMonth(DateTime.Now);
                            if (num11 < 10)
                            {
                                str24 = "0";
                            }
                            if (num12 < 10)
                            {
                                str25 = "0";
                            }
                            string str26 = string.Concat(new object[] { calendar4.GetYear(DateTime.Now), "/", str24, calendar4.GetMonth(DateTime.Now), "/", str25, calendar4.GetDayOfMonth(DateTime.Now) });
                            string str27 = DateTime.Now.ToString("T");
                            string str28 = "ثبت چک شماره" + this.txt_CheckN.Text + "-" + this.txt_For.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str26 + "', N'" + str27 + "', N'" + str28 + "' )");
                            MessageBox.Show("چک مورد نظر با موفقیت ثبت شد", "پیام");
                            this.txt_AccountN.Text = "";
                            this.txt_Bank.Text = "";
                            this.txt_CheckN.Text = "";
                            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
                            this.txt_For.Text = "";
                            this.txt_checkA.Text = "";
                            Class1.string_4 = "0";
                            base.Close();
                        }
                        if (this.string_0 == "1")
                        {
                            string str29 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                            string str30 = this.txt_checkA.Text.Replace(",", string.Empty).Trim();
                            new Class13.Class14().method_0(string.Concat(new object[] { "update Check1 set Check_Number='", this.txt_CheckN.Text, "',Amount='", str30, "',Bank='", this.txt_Bank.Text, "',Account_Number='", this.txt_AccountN.Text, "',Date_2='", str29, "',ForB= N'", this.txt_For.Text, "' WHERE ID=", int.Parse(this.string_5) }));
                            PersianCalendar calendar5 = new PersianCalendar();
                            string str31 = "";
                            string str32 = "";
                            int num13 = calendar5.GetMonth(DateTime.Now);
                            int num14 = calendar5.GetDayOfMonth(DateTime.Now);
                            if (num13 < 10)
                            {
                                str31 = "0";
                            }
                            if (num14 < 10)
                            {
                                str32 = "0";
                            }
                            string str33 = string.Concat(new object[] { calendar5.GetYear(DateTime.Now), "/", str31, calendar5.GetMonth(DateTime.Now), "/", str32, calendar5.GetDayOfMonth(DateTime.Now) });
                            string str34 = DateTime.Now.ToString("T");
                            string str35 = "ویرایش چک شماره" + this.txt_CheckN.Text + "-" + this.txt_For.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str33 + "', N'" + str34 + "', N'" + str35 + "' )");
                            MessageBox.Show("چک مورد نظر با موفقیت ویرایش شد", "پیام");
                            base.Close();
                        }
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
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

        private void Frm_SbtDCheck_Load(object sender, EventArgs e)
        {
            this.txt_checkA.MaxLength = 0x13;
            try
            {
                PersianCalendar calendar = new PersianCalendar();
                this.int_0 = calendar.GetMonth(DateTime.Now);
                this.int_1 = calendar.GetDayOfMonth(DateTime.Now);
                if (this.int_0 < 10)
                {
                    this.string_7 = "0";
                }
                if (this.int_1 < 10)
                {
                    this.string_8 = "0";
                }
                string str = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", this.string_7, calendar.GetMonth(DateTime.Now), "/", this.string_8, calendar.GetDayOfMonth(DateTime.Now) });
                this.txt_Date.Text = str;
                this.int_2 = calendar.GetYear(DateTime.Now);
                this.txt_Time.Text = DateTime.Now.ToString("T");
                bool flag1 = this.string_0 == "0";
                if (this.string_0 == "1")
                {
                    this.txt_ctmname.Enabled = false;
                    this.btn_NewCtm.Visible = false;
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.groupBox1 = new GroupBox();
            this.btn_NewCtm = new RadButton();
            this.groupBox3 = new GroupBox();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.label7 = new Label();
            this.txt_CheckN = new System.Windows.Forms.TextBox();
            this.label4 = new Label();
            this.txt_For = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.txt_Bank = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.txt_AccountN = new System.Windows.Forms.TextBox();
            this.label8 = new Label();
            this.txt_checkA = new System.Windows.Forms.TextBox();
            this.label9 = new Label();
            this.txt_Time = new System.Windows.Forms.TextBox();
            this.txt_Date = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.txt_ctmname = new Label();
            this.groupBox1.SuspendLayout();
            this.btn_NewCtm.BeginInit();
            this.groupBox3.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.txt_ctmname);
            this.groupBox1.Controls.Add(this.btn_NewCtm);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.txt_Time);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x1ca, 0x10b);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.btn_NewCtm.Cursor = Cursors.Hand;
            this.btn_NewCtm.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_NewCtm.Location = new Point(0x99, 0x37);
            this.btn_NewCtm.Name = "btn_NewCtm";
            this.btn_NewCtm.Size = new Size(0x6b, 0x1c);
            this.btn_NewCtm.TabIndex = 2;
            this.btn_NewCtm.Text = "ثبت مشتری جدید";
            this.btn_NewCtm.Click += new EventHandler(this.btn_NewCtm_Click);
            this.groupBox3.Controls.Add(this.dateTimeSelector1);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txt_CheckN);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txt_For);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txt_Bank);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.txt_AccountN);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txt_checkA);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(4, 0x59);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x1c0, 0xac);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.groupBox3.Enter += new EventHandler(this.groupBox3_Enter);
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(0xd3, 30);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            this.dateTimeSelector1.Size = new Size(0x90, 0x1d);
            this.dateTimeSelector1.TabIndex = 0x30;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x167, 0x1f);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x41, 0x15);
            this.label7.TabIndex = 0x19;
            this.label7.Text = "تاریخ چک:";
            this.txt_CheckN.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CheckN.Location = new Point(0xd3, 0x41);
            this.txt_CheckN.Name = "txt_CheckN";
            this.txt_CheckN.RightToLeft = RightToLeft.No;
            this.txt_CheckN.Size = new Size(0x90, 0x1c);
            this.txt_CheckN.TabIndex = 8;
            this.txt_CheckN.TextAlign = HorizontalAlignment.Center;
            this.txt_CheckN.Enter += new EventHandler(this.txt_checkA_Enter);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x16a, 0x44);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x41, 0x15);
            this.label4.TabIndex = 1;
            this.label4.Text = "شماره چک:";
            this.txt_For.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_For.Location = new Point(4, 0x87);
            this.txt_For.Name = "txt_For";
            this.txt_For.Size = new Size(0x15f, 0x1c);
            this.txt_For.TabIndex = 12;
            this.txt_For.Enter += new EventHandler(this.txt_checkA_Enter);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x95, 0x44);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x38, 0x15);
            this.label5.TabIndex = 13;
            this.label5.Text = "مبلغ چک:";
            this.txt_Bank.AutoCompleteCustomSource.AddRange(new string[] { "ملی", "صادرات", "ملت", "کشاورزی", "سپه", "مسکن", "توسعه تعاون", "پاسارگاد", "پارسیان", "مهر اقتصاد", "مهر رضا", "صندوق قرض الحسنه امین", "صندوق قرض الحسنه سجاد", "رفاه" });
            this.txt_Bank.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Bank.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_Bank.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Bank.Location = new Point(4, 100);
            this.txt_Bank.Name = "txt_Bank";
            this.txt_Bank.Size = new Size(0x8b, 0x1c);
            this.txt_Bank.TabIndex = 11;
            this.txt_Bank.TextAlign = HorizontalAlignment.Center;
            this.txt_Bank.Enter += new EventHandler(this.txt_checkA_Enter);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x16a, 0x67);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x4d, 0x15);
            this.label6.TabIndex = 14;
            this.label6.Text = "شماره حساب:";
            this.txt_AccountN.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_AccountN.Location = new Point(0xd3, 100);
            this.txt_AccountN.Name = "txt_AccountN";
            this.txt_AccountN.RightToLeft = RightToLeft.No;
            this.txt_AccountN.Size = new Size(0x90, 0x1c);
            this.txt_AccountN.TabIndex = 10;
            this.txt_AccountN.TextAlign = HorizontalAlignment.Center;
            this.txt_AccountN.Enter += new EventHandler(this.txt_checkA_Enter);
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x97, 0x68);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x24, 0x15);
            this.label8.TabIndex = 0x10;
            this.label8.Text = "بانک:";
            this.txt_checkA.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_checkA.Location = new Point(4, 0x41);
            this.txt_checkA.Name = "txt_checkA";
            this.txt_checkA.RightToLeft = RightToLeft.No;
            this.txt_checkA.Size = new Size(0x8b, 30);
            this.txt_checkA.TabIndex = 9;
            this.txt_checkA.Text = "0";
            this.txt_checkA.TextAlign = HorizontalAlignment.Center;
            this.txt_checkA.TextChanged += new EventHandler(this.txt_checkA_TextChanged);
            this.txt_checkA.Enter += new EventHandler(this.txt_checkA_Enter);
            this.txt_checkA.KeyPress += new KeyPressEventHandler(this.txt_checkA_KeyPress);
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x169, 0x8a);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x23, 0x15);
            this.label9.TabIndex = 0x11;
            this.label9.Text = "بابت:";
            this.txt_Time.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(3, 0x37);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.ReadOnly = true;
            this.txt_Time.Size = new Size(0x5c, 0x1c);
            this.txt_Time.TabIndex = 12;
            this.txt_Time.TabStop = false;
            this.txt_Time.TextAlign = HorizontalAlignment.Center;
            this.txt_Time.MouseClick += new MouseEventHandler(this.vmjrRaAmZkv);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(3, 0x16);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x5c, 0x1c);
            this.txt_Date.TabIndex = 10;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.txt_Date.MouseClick += new MouseEventHandler(this.txt_Date_MouseClick);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x60, 0x3b);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x2c, 0x15);
            this.label3.TabIndex = 11;
            this.label3.Text = "ساعت:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x60, 0x18);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x27, 0x15);
            this.label2.TabIndex = 9;
            this.label2.Text = "تاریخ:";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x184, 0x18);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x37, 0x15);
            this.label1.TabIndex = 7;
            this.label1.Text = "*مشتری:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0xed, 0x110);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x4c, 0x1f);
            this.btn_Sabt.TabIndex = 13;
            this.btn_Sabt.Text = "ثبت چک";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x9b, 0x110);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4c, 0x1f);
            this.btn_Enseraf.TabIndex = 14;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.txt_ctmname.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(0x99, 0x13);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(0xe5, 0x20);
            this.txt_ctmname.TabIndex = 0x36;
            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1d4, 0x133);
            base.ControlBox = false;
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtDCheck";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت چک های دریافتی";
            base.Load += new EventHandler(this.Frm_SbtDCheck_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_NewCtm.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_checkA_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_checkA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_checkA_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_checkA.Text.Contains("-") && (this.txt_checkA.Text != string.Empty))
            {
                this.txt_checkA.Text = string.Format("{0:N0}", double.Parse(this.txt_checkA.Text.Replace(",", "")));
                this.txt_checkA.Select(this.txt_checkA.TextLength, 0);
            }
        }

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            Class1.string_2 = "";
            Class1.string_1 = "NO";
            new Frm_Selectctm().ShowDialog();
            if (Class1.string_2 != "")
            {
                this.txt_ctmname.Text = Class1.string_2;
            }
        }

        private void txt_Date_MouseClick(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void vmjrRaAmZkv(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Time.Handle);
        }

        public string Dataaccountnum
        {
            get
            {
                return this.txt_AccountN.Text;
            }
            set
            {
                this.txt_AccountN.Text = value;
            }
        }

        public string Databankc
        {
            get
            {
                return this.txt_Bank.Text;
            }
            set
            {
                this.txt_Bank.Text = value;
            }
        }

        public string Datacheckamount
        {
            get
            {
                return this.txt_checkA.Text;
            }
            set
            {
                this.txt_checkA.Text = value;
            }
        }

        public string Datachecknum
        {
            get
            {
                return this.txt_CheckN.Text;
            }
            set
            {
                this.txt_CheckN.Text = value;
            }
        }

        public string DataCtmName
        {
            get
            {
                return this.txt_ctmname.Text;
            }
            set
            {
                this.txt_ctmname.Text = value;
            }
        }

        public string Datadatech
        {
            get
            {
                return this.dateTimeSelector1.Text;
            }
            set
            {
                this.dateTimeSelector1.Text = value;
            }
        }

        public string Dataforb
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

        public string DataIdcheck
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

        public string DataIdclose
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

        public string DataIdessen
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

        public string DataIdtype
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

        public string Datamaxfakid123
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

        public string Datamotafareghe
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

        public string Dataorderidc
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

