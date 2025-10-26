namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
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
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SbtDCash : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private bool bool_0;
        private RadButton btn_Check;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox checkBox1;
        private CheckBox checkBox4;
        private CheckBox chk_chapfaktor;
        private CheckBox chk_Check;
        private CheckBox chkbox_Bedehkar;
        private CheckBox chkbox_Bestankar;
        private CheckBox chkbox_takhfif;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private double double_0;
        private double double_1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        public string guarantee_name;
        private IContainer icontainer_0;
        private khadamatTableAdapter khadamatTableAdapter_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lbl_rprman;
        private Label lblbestankar;
        private StiReportDataSource n_hesabdataDataSet;
        private TakHesab.n_hesabdataDataSet n_hesabdataDataSet_0;
        private OrdersTableAdapter ordersTableAdapter_0;
        private RadButton radButton1;
        private RadioButton rdb_A4Rasmi;
        private RadioButton rdb_A5;
        private RadioButton rdb_A6;
        private RadioButton rdb_forooshgah;
        private RadioButton rdb_Pozforooshgah;
        private RadioButton rdb_tamirkar;
        private CheckBox sbt_guarantee;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private StiReport stiReport_4;
        private StiReport stiReport_5;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_14;
        private string string_15;
        private string string_16;
        private string string_17;
        private string string_18;
        private string string_19;
        private string string_2;
        private string string_20;
        private string string_21;
        private string string_22;
        private string string_23;
        private string string_24;
        private string string_25;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private System.Windows.Forms.TextBox textBox1;
        private StiReportDataSource textBox1_1;
        private StiReportDataSource textBox1_2;
        private StiReportDataSource textBox1_3;
        private System.Windows.Forms.TextBox txt_Bedehkar;
        private System.Windows.Forms.TextBox txt_Checkamount;
        private System.Windows.Forms.TextBox txt_Cost;
        private System.Windows.Forms.TextBox txt_CtmID;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_For;
        private System.Windows.Forms.TextBox txt_MCash;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.TextBox txt_Takhfif;

        public Frm_SbtDCash()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.guarantee_name = "n";
            this.string_2 = "0";
            this.string_6 = "1";
            this.string_7 = "";
            this.string_8 = "0";
            this.string_10 = "0";
            this.string_16 = "0";
            this.string_22 = "";
            this.string_24 = "99999";
            this.InitializeComponent();
        }

        private void btn_Check_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.string_13 == "1")
                {
                    Frm_SbtDCheck check2 = new Frm_SbtDCheck {
                        Datacheckamount = this.string_21,
                        Dataforb = this.txt_For.Text,
                        DataIdclose = "1",
                        DataCtmName = this.string_12,
                        Datamaxfakid123 = this.string_3
                    };
                    check2.ShowDialog();
                    if (Class1.string_4 == "0")
                    {
                        this.btn_Check.Enabled = false;
                        this.chk_Check.Enabled = false;
                        this.txt_Checkamount.Enabled = false;
                        this.btn_Sabt.Focus();
                        this.btn_Enseraf.Enabled = false;
                        this.btn_Sabt.Enabled = true;
                        Class1.string_4 = "1";
                    }
                }
                else if (this.string_10 != "0")
                {
                    string str = this.class2_0.method_5("SELECT FName + ' ' + LName + '-' + TPhone AS Fullname FROM Customers where ID= " + this.txt_CtmID.Text + " ");
                    Frm_SbtDCheck check4 = new Frm_SbtDCheck {
                        Datacheckamount = this.string_21,
                        Dataforb = this.txt_For.Text,
                        DataIdclose = "3",
                        DataCtmName = str,
                        DataIdessen = this.string_10
                    };
                    check4.ShowDialog();
                    if (Class1.string_4 == "0")
                    {
                        this.btn_Check.Enabled = false;
                        this.chk_Check.Enabled = false;
                        this.txt_Checkamount.Enabled = false;
                        this.btn_Sabt.Focus();
                        this.btn_Enseraf.Enabled = false;
                        this.btn_Sabt.Enabled = true;
                        Class1.string_4 = "1";
                    }
                }
                else
                {
                    string str2 = this.class2_0.method_5("SELECT FName + ' ' + LName + '-' + TPhone AS Fullname FROM Customers where ID= " + this.txt_CtmID.Text + " ");
                    Frm_SbtDCheck check6 = new Frm_SbtDCheck {
                        Datacheckamount = this.string_21,
                        Dataforb = this.txt_For.Text,
                        DataIdclose = "2",
                        DataCtmName = str2,
                        Dataorderidc = this.string_14
                    };
                    check6.ShowDialog();
                    if (Class1.string_4 == "0")
                    {
                        this.btn_Check.Enabled = false;
                        this.chk_Check.Enabled = false;
                        this.txt_Checkamount.Enabled = false;
                        this.btn_Sabt.Focus();
                        this.btn_Enseraf.Enabled = false;
                        this.btn_Sabt.Enabled = true;
                        Class1.string_4 = "1";
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "ثبت چک انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            Class1.string_3 = "3";
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if (this.sbt_guarantee.Checked)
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
                        if (this.string_7 == "OK")
                        {
                            string str = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                            command.CommandText = string.Concat(new object[] { "update Orders set Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            connection.Close();
                            string str2 = Class1.string_2.Remove(Class1.string_2.IndexOf('-'));
                            string str3 = "بابت سفارش شماره: " + this.string_14 + "به نام: " + this.txt_Name.Text;
                            this.class2_0.method_1("insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'" + Class1.string_12 + "', N'" + str + "', '0', N'" + this.txt_Date.GetText("yyyy/MM/dd") + "', '" + str2 + "', '" + str3 + "')");
                            PersianCalendar calendar = new PersianCalendar();
                            string str4 = "";
                            string str5 = "";
                            int month = calendar.GetMonth(DateTime.Now);
                            int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                            if (month < 10)
                            {
                                str4 = "0";
                            }
                            if (dayOfMonth < 10)
                            {
                                str5 = "0";
                            }
                            string str6 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str4, calendar.GetMonth(DateTime.Now), "/", str5, calendar.GetDayOfMonth(DateTime.Now) });
                            string str7 = DateTime.Now.ToString("T");
                            string str8 = "ایجاد حساب دفتری برای شرکت گارانتی:" + this.label7.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                        }
                    }
                    catch
                    {
                        transaction.Commit();
                        connection.Close();
                    }
                    Class1.string_3 = "0";
                    base.Close();
                }
            }
            else if (this.rdb_Pozforooshgah.Checked & (this.cmb_hesab.Text == ""))
            {
                MessageBox.Show("لطفا حساب دستگاه کارت خوان موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (!this.chk_chapfaktor.Checked)
            {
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
                if ((this.string_5 != "YES") && (this.string_7 == "OK"))
                {
                    bool flag = false;
                    try
                    {
                        reader = new SqlCommand("SELECT Delivered FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                        while (reader.Read())
                        {
                            flag = System.Convert.ToBoolean(reader["Delivered"]);
                        }
                        reader.Close();
                    }
                    catch
                    {
                        transaction2.Commit();
                        connection2.Close();
                        flag = true;
                    }
                    if (flag)
                    {
                        transaction2.Commit();
                        connection2.Close();
                        MessageBox.Show("این سفارش توسط کاربر دیگری ثبت تحویل شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                        base.Close();
                        return;
                    }
                }
                if (((!this.rdb_forooshgah.Checked & !this.rdb_tamirkar.Checked) & !this.bool_0) & !this.rdb_Pozforooshgah.Checked)
                {
                    transaction2.Commit();
                    connection2.Close();
                    MessageBox.Show("لطفا صندوق مورد نظر خود برای واریز این وجه را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    if (this.txt_Cost.Text == "")
                    {
                        transaction2.Commit();
                        connection2.Close();
                        MessageBox.Show("مبلغ وارد نشده است", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        if (this.txt_Takhfif.Text == "")
                        {
                            transaction2.Commit();
                            connection2.Close();
                            MessageBox.Show("مبلغ تخفیف وارد نشده است", "خطا", MessageBoxButtons.OK);
                        }
                        else
                        {
                            try
                            {
                                string str9 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                                Class13.Class14 class3 = new Class13.Class14();
                                if (this.chkbox_Bestankar.Checked)
                                {
                                    class3.method_0(string.Concat(new object[] { "update Bedehkar_Bestankar set Vosool='", 1, "',Date_2='", this.txt_Date.GetText("yyyy/MM/dd"), "' WHERE Ctm_ID=", this.txt_CtmID.Text, " and Bestankar = ", 1, " and Order_ID = ", this.string_15, "    " }));
                                }
                                try
                                {
                                    if (this.string_13 == "1")
                                    {
                                        if (this.chkbox_Bedehkar.Checked)
                                        {
                                            string str10 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                            List<SqlParameter> list = new List<SqlParameter>();
                                            SqlParameter parameter = new SqlParameter {
                                                ParameterName = "@Ctm_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.txt_CtmID.Text
                                            };
                                            SqlParameter parameter2 = new SqlParameter {
                                                ParameterName = "@Ctm_Name1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Name.Text
                                            };
                                            SqlParameter parameter3 = new SqlParameter {
                                                ParameterName = "@Amount1",
                                                SqlDbType = SqlDbType.Float,
                                                Value = str10
                                            };
                                            SqlParameter parameter4 = new SqlParameter {
                                                ParameterName = "@Bedehkar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = true
                                            };
                                            SqlParameter parameter5 = new SqlParameter {
                                                ParameterName = "@Date_11",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Date.GetText("yyyy/MM/dd")
                                            };
                                            SqlParameter parameter6 = new SqlParameter {
                                                ParameterName = "@ForB1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_For.Text
                                            };
                                            SqlParameter parameter7 = new SqlParameter {
                                                ParameterName = "@Order_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_14
                                            };
                                            SqlParameter parameter8 = new SqlParameter {
                                                ParameterName = "@ID_Essential1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_3
                                            };
                                            SqlParameter parameter9 = new SqlParameter {
                                                ParameterName = "@Bestankar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            SqlParameter parameter10 = new SqlParameter {
                                                ParameterName = "@Vosool1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5, parameter6, parameter7, parameter8, parameter9, parameter10 });
                                            this.class2_0.method_0("insert into Bedehkar_Bestankar  \r\n                                            (Ctm_ID,Ctm_Name,Amount,Bedehkar,Date_1,ForB,Order_ID,ID_Essential, Bestankar,Vosool) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Amount1, @Bedehkar1, @Date_11, @ForB1, @Order_ID1, @ID_Essential1, @Bestankar1, @Vosool1)", list);
                                        }
                                    }
                                    else if (this.string_10 != "0")
                                    {
                                        if (this.chkbox_Bedehkar.Checked)
                                        {
                                            string str11 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                            List<SqlParameter> list2 = new List<SqlParameter>();
                                            SqlParameter parameter21 = new SqlParameter {
                                                ParameterName = "@Ctm_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.txt_CtmID.Text
                                            };
                                            SqlParameter parameter22 = new SqlParameter {
                                                ParameterName = "@Ctm_Name1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Name.Text
                                            };
                                            SqlParameter parameter23 = new SqlParameter {
                                                ParameterName = "@Amount1",
                                                SqlDbType = SqlDbType.Float,
                                                Value = str11
                                            };
                                            SqlParameter parameter24 = new SqlParameter {
                                                ParameterName = "@Bedehkar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = true
                                            };
                                            SqlParameter parameter25 = new SqlParameter {
                                                ParameterName = "@Date_11",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Date.GetText("yyyy/MM/dd")
                                            };
                                            SqlParameter parameter26 = new SqlParameter {
                                                ParameterName = "@ForB1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_For.Text
                                            };
                                            SqlParameter parameter27 = new SqlParameter {
                                                ParameterName = "@Order_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_14
                                            };
                                            SqlParameter parameter28 = new SqlParameter {
                                                ParameterName = "@ID_Essential1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_10
                                            };
                                            SqlParameter parameter29 = new SqlParameter {
                                                ParameterName = "@Bestankar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            SqlParameter parameter30 = new SqlParameter {
                                                ParameterName = "@Vosool1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            list2.AddRange(new SqlParameter[] { parameter21, parameter22, parameter23, parameter24, parameter25, parameter26, parameter27, parameter28, parameter29, parameter30 });
                                            this.class2_0.method_0("insert into Bedehkar_Bestankar  \r\n                                            (Ctm_ID,Ctm_Name,Amount,Bedehkar,Date_1,ForB,Order_ID,ID_Essential, Bestankar,Vosool) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Amount1, @Bedehkar1, @Date_11, @ForB1, @Order_ID1, @ID_Essential1, @Bestankar1, @Vosool1)", list2);
                                        }
                                    }
                                    else if (this.chkbox_Bedehkar.Checked)
                                    {
                                        string str12 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                        List<SqlParameter> list3 = new List<SqlParameter>();
                                        SqlParameter parameter41 = new SqlParameter {
                                            ParameterName = "@Ctm_ID1",
                                            SqlDbType = SqlDbType.Int,
                                            Value = this.txt_CtmID.Text
                                        };
                                        SqlParameter parameter42 = new SqlParameter {
                                            ParameterName = "@Ctm_Name1",
                                            SqlDbType = SqlDbType.NVarChar,
                                            Value = this.txt_Name.Text
                                        };
                                        SqlParameter parameter43 = new SqlParameter {
                                            ParameterName = "@Amount1",
                                            SqlDbType = SqlDbType.Float,
                                            Value = str12
                                        };
                                        SqlParameter parameter44 = new SqlParameter {
                                            ParameterName = "@Bedehkar1",
                                            SqlDbType = SqlDbType.Bit,
                                            Value = true
                                        };
                                        SqlParameter parameter45 = new SqlParameter {
                                            ParameterName = "@Date_11",
                                            SqlDbType = SqlDbType.NVarChar,
                                            Value = this.txt_Date.GetText("yyyy/MM/dd")
                                        };
                                        SqlParameter parameter46 = new SqlParameter {
                                            ParameterName = "@ForB1",
                                            SqlDbType = SqlDbType.NVarChar,
                                            Value = this.txt_For.Text
                                        };
                                        SqlParameter parameter47 = new SqlParameter {
                                            ParameterName = "@Order_ID1",
                                            SqlDbType = SqlDbType.Int,
                                            Value = this.string_14
                                        };
                                        SqlParameter parameter48 = new SqlParameter {
                                            ParameterName = "@ID_Essential1",
                                            SqlDbType = SqlDbType.Int,
                                            Value = 0
                                        };
                                        SqlParameter parameter49 = new SqlParameter {
                                            ParameterName = "@Bestankar1",
                                            SqlDbType = SqlDbType.Bit,
                                            Value = false
                                        };
                                        SqlParameter parameter50 = new SqlParameter {
                                            ParameterName = "@Vosool1",
                                            SqlDbType = SqlDbType.Bit,
                                            Value = false
                                        };
                                        list3.AddRange(new SqlParameter[] { parameter41, parameter42, parameter43, parameter44, parameter45, parameter46, parameter47, parameter48, parameter49, parameter50 });
                                        this.class2_0.method_0("insert into Bedehkar_Bestankar  \r\n                                            (Ctm_ID,Ctm_Name,Amount,Bedehkar,Date_1,ForB,Order_ID,ID_Essential, Bestankar,Vosool) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Amount1, @Bedehkar1, @Date_11, @ForB1, @Order_ID1, @ID_Essential1, @Bestankar1, @Vosool1)", list3);
                                        Class1.string_3 = "0";
                                    }
                                }
                                catch (Exception exception)
                                {
                                    MessageBox.Show(exception.Message + "برنامه قادر به ثبت بدهکاری برای این مشتری نیست.لطفا این سفارش را بدون ثبت بدهکاری تحویل نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    transaction2.Commit();
                                    connection2.Close();
                                    return;
                                }
                                string str13 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                                SqlTransaction transaction3 = null;
                                SqlConnection connection3 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command4 = new SqlCommand {
                                    Connection = connection3
                                };
                                connection3.Open();
                                transaction3 = connection3.BeginTransaction(IsolationLevel.RepeatableRead);
                                SqlDataReader reader2 = null;
                                if (str13 != "0")
                                {
                                    int num3 = int.Parse(this.class2_0.method_5("SELECT ID FROM Customers where ID=" + this.txt_CtmID.Text));
                                    string str14 = "1";
                                    if (this.string_17 == "3")
                                    {
                                        str14 = "3";
                                    }
                                    if (this.string_17 == "9")
                                    {
                                        str14 = "9";
                                    }
                                    if ((this.double_1 > 0.0) & this.chkbox_Bestankar.Checked)
                                    {
                                        double num4 = 0.0;
                                        try
                                        {
                                            num4 = System.Convert.ToDouble(str13);
                                        }
                                        catch
                                        {
                                            num4 = 0.0;
                                        }
                                        if (this.string_16 != "0")
                                        {
                                            new Class13.Class14();
                                            if (this.rdb_forooshgah.Checked)
                                            {
                                                int num5 = 0;
                                                int num6 = 0;
                                                do
                                                {
                                                    num5++;
                                                    try
                                                    {
                                                        double num7 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num7 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num8 = num7 + System.Convert.ToDouble(str13);
                                                        command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num8) + "'  WHERE ID= 1 ";
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        transaction3.Commit();
                                                        num6 = 1;
                                                        connection3.Close();
                                                    }
                                                    catch (Exception exception2)
                                                    {
                                                        try
                                                        {
                                                            if (transaction3 != null)
                                                            {
                                                                transaction3.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection3.Close();
                                                        if (num5 > 5)
                                                        {
                                                            num6 = 1;
                                                            MessageBox.Show(exception2.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num6 == 0);
                                            }
                                            else if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                int num9 = 0;
                                                int num10 = 0;
                                                do
                                                {
                                                    num9++;
                                                    try
                                                    {
                                                        double num11 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num11 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num12 = num11 + System.Convert.ToDouble(str13);
                                                        command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num12) + "'  where ID= " + this.string_25 + " ";
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        transaction3.Commit();
                                                        num10 = 1;
                                                        connection3.Close();
                                                    }
                                                    catch (Exception exception3)
                                                    {
                                                        try
                                                        {
                                                            if (transaction3 != null)
                                                            {
                                                                transaction3.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection3.Close();
                                                        if (num9 > 5)
                                                        {
                                                            num10 = 1;
                                                            MessageBox.Show(exception3.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num10 == 0);
                                            }
                                            else
                                            {
                                                string str15 = "";
                                                reader = new SqlCommand("SELECT Repairman_ID FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_16 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    str15 = reader["Repairman_ID"].ToString();
                                                }
                                                reader.Close();
                                                string str16 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + str15 + " ");
                                                int num13 = 0;
                                                int num14 = 0;
                                                do
                                                {
                                                    num13++;
                                                    try
                                                    {
                                                        double num15 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str16 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num15 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num16 = num15 + System.Convert.ToDouble(str13);
                                                        command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num16) + "'  WHERE ID= " + str16 + " ";
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        transaction3.Commit();
                                                        num14 = 1;
                                                        connection3.Close();
                                                    }
                                                    catch (Exception exception4)
                                                    {
                                                        try
                                                        {
                                                            if (transaction3 != null)
                                                            {
                                                                transaction3.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection3.Close();
                                                        if (num13 > 5)
                                                        {
                                                            num14 = 1;
                                                            MessageBox.Show(exception4.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num14 == 0);
                                            }
                                            if (num4 < 0.0)
                                            {
                                                this.txt_For.Text = "*برگشت مانده پیش پرداخت به مشتری*" + this.txt_For.Text;
                                            }
                                            double num17 = 0.0;
                                            int num18 = 0;
                                            reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                            while (reader2.Read())
                                            {
                                                num18 = System.Convert.ToInt32(reader2[0]);
                                            }
                                            reader2.Close();
                                            if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                if (num18 > 0)
                                                {
                                                    string str17 = "";
                                                    double num19 = 0.0;
                                                    try
                                                    {
                                                        reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            str17 = reader2[0].ToString();
                                                        }
                                                        reader2.Close();
                                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str17 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num19 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                        }
                                                        reader2.Close();
                                                    }
                                                    catch
                                                    {
                                                        num19 = 0.0;
                                                    }
                                                    num17 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num19);
                                                }
                                            }
                                            else if (num18 > 0)
                                            {
                                                string str18 = "";
                                                double num20 = 0.0;
                                                try
                                                {
                                                    reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        str18 = reader2[0].ToString();
                                                    }
                                                    reader2.Close();
                                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str18 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num20 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                    }
                                                    reader2.Close();
                                                }
                                                catch
                                                {
                                                    num20 = 0.0;
                                                }
                                                num17 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num20);
                                            }
                                            command4.CommandText = string.Concat(new object[] { 
                                                "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num3, "', N'", this.txt_Name.Text, "', '", str13, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str14, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                                "', '", 0, "', '", num17, "' )"
                                            });
                                            command4.Transaction = transaction3;
                                            command4.ExecuteNonQuery();
                                            transaction3.Commit();
                                            connection3.Close();
                                            Class1.string_11 = "1";
                                            if (this.string_7 == "OK")
                                            {
                                                double num21 = 0.0;
                                                SqlCommand command14 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) {
                                                    Transaction = transaction2
                                                };
                                                reader = command14.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    num21 = System.Convert.ToDouble(reader["Takhfif"]);
                                                }
                                                reader.Close();
                                                double num22 = num21 + System.Convert.ToDouble(str9);
                                                double num23 = 0.0;
                                                reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    num23 = System.Convert.ToDouble(reader["Mandeh"]);
                                                }
                                                reader.Close();
                                                double num24 = (System.Convert.ToDouble(num23) - System.Convert.ToDouble(str13)) - System.Convert.ToDouble(str9);
                                                command2.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num24, "',Takhfif='", num22, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                                command2.Transaction = transaction2;
                                                command2.ExecuteNonQuery();
                                                transaction2.Commit();
                                                connection2.Close();
                                            }
                                            Class1.string_3 = "0";
                                            double num25 = 0.0;
                                            try
                                            {
                                                num25 = System.Convert.ToDouble(str13);
                                            }
                                            catch
                                            {
                                                num25 = 0.0;
                                            }
                                            if (num25 >= 0.0)
                                            {
                                                MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                            }
                                            else
                                            {
                                                MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                            }
                                            PersianCalendar calendar2 = new PersianCalendar();
                                            string str19 = "";
                                            string str20 = "";
                                            int num26 = calendar2.GetMonth(DateTime.Now);
                                            int num27 = calendar2.GetDayOfMonth(DateTime.Now);
                                            if (num26 < 10)
                                            {
                                                str19 = "0";
                                            }
                                            if (num27 < 10)
                                            {
                                                str20 = "0";
                                            }
                                            string str21 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str19, calendar2.GetMonth(DateTime.Now), "/", str20, calendar2.GetDayOfMonth(DateTime.Now) });
                                            string str22 = DateTime.Now.ToString("T");
                                            string str23 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str21 + "', N'" + str22 + "', N'" + str23 + "' )");
                                            base.Close();
                                        }
                                        else
                                        {
                                            new Class13.Class14();
                                            if (this.rdb_forooshgah.Checked)
                                            {
                                                int num28 = 0;
                                                int num29 = 0;
                                                do
                                                {
                                                    num28++;
                                                    try
                                                    {
                                                        double num30 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num30 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num31 = num30 + System.Convert.ToDouble(str13);
                                                        command4.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num31), "'  WHERE ID= ", 1, " " });
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        num29 = 1;
                                                    }
                                                    catch (Exception exception5)
                                                    {
                                                        try
                                                        {
                                                            if (transaction3 != null)
                                                            {
                                                                transaction3.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection3.Close();
                                                        if (num28 > 5)
                                                        {
                                                            num29 = 1;
                                                            MessageBox.Show(exception5.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num29 == 0);
                                            }
                                            else if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                int num32 = 0;
                                                int num33 = 0;
                                                do
                                                {
                                                    num32++;
                                                    try
                                                    {
                                                        double num34 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num34 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num35 = num34 + System.Convert.ToDouble(str13);
                                                        command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num35) + "'  where ID= " + this.string_25 + " ";
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        num33 = 1;
                                                    }
                                                    catch (Exception exception6)
                                                    {
                                                        try
                                                        {
                                                            if (transaction3 != null)
                                                            {
                                                                transaction3.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection3.Close();
                                                        if (num32 > 5)
                                                        {
                                                            num33 = 1;
                                                            MessageBox.Show(exception6.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num33 == 0);
                                            }
                                            else
                                            {
                                                int num36 = 0;
                                                int num37 = 0;
                                                do
                                                {
                                                    num36++;
                                                    try
                                                    {
                                                        double num38 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num38 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num39 = (num38 + System.Convert.ToDouble(str13)) + this.double_1;
                                                        command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num39) + "'  WHERE ID= " + this.string_6 + " ";
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        double num40 = 0.0;
                                                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num40 = System.Convert.ToDouble(reader2["TMoney"]);
                                                        }
                                                        reader2.Close();
                                                        double num41 = System.Convert.ToDouble(num40) - this.double_1;
                                                        command4.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num41), "'  WHERE ID= ", 1, " " });
                                                        command4.Transaction = transaction3;
                                                        command4.ExecuteNonQuery();
                                                        num37 = 1;
                                                    }
                                                    catch (Exception exception7)
                                                    {
                                                        try
                                                        {
                                                            if (transaction3 != null)
                                                            {
                                                                transaction3.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection3.Close();
                                                        if (num36 > 5)
                                                        {
                                                            num37 = 1;
                                                            MessageBox.Show(exception7.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num37 == 0);
                                            }
                                            if (num4 < 0.0)
                                            {
                                                this.txt_For.Text = "*برگشت مانده پیش پرداخت به مشتری*" + this.txt_For.Text;
                                            }
                                            double num42 = 0.0;
                                            int num43 = 0;
                                            reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                            while (reader2.Read())
                                            {
                                                num43 = System.Convert.ToInt32(reader2[0]);
                                            }
                                            reader2.Close();
                                            if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                if (num43 > 0)
                                                {
                                                    string str24 = "";
                                                    double num44 = 0.0;
                                                    try
                                                    {
                                                        reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            str24 = reader2[0].ToString();
                                                        }
                                                        reader2.Close();
                                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str24 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                        while (reader2.Read())
                                                        {
                                                            num44 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                        }
                                                        reader2.Close();
                                                    }
                                                    catch
                                                    {
                                                        num44 = 0.0;
                                                    }
                                                    num42 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num44);
                                                }
                                            }
                                            else if (num43 > 0)
                                            {
                                                string str25 = "";
                                                double num45 = 0.0;
                                                try
                                                {
                                                    reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        str25 = reader2[0].ToString();
                                                    }
                                                    reader2.Close();
                                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str25 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num45 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                    }
                                                    reader2.Close();
                                                }
                                                catch
                                                {
                                                    num45 = 0.0;
                                                }
                                                num42 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num45);
                                            }
                                            command4.CommandText = string.Concat(new object[] { 
                                                "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num3, "', N'", this.txt_Name.Text, "', '", str13, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str14, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                                "', '", 0, "', '", num42, "' )"
                                            });
                                            command4.Transaction = transaction3;
                                            command4.ExecuteNonQuery();
                                            transaction3.Commit();
                                            connection3.Close();
                                            Class1.string_11 = "1";
                                            if (this.string_7 == "OK")
                                            {
                                                double num46 = 0.0;
                                                SqlCommand command24 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) {
                                                    Transaction = transaction2
                                                };
                                                reader = command24.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    num46 = System.Convert.ToDouble(reader["Takhfif"]);
                                                }
                                                reader.Close();
                                                double num47 = num46 + System.Convert.ToDouble(str9);
                                                double num48 = 0.0;
                                                reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    num48 = System.Convert.ToDouble(reader["Mandeh"]);
                                                }
                                                reader.Close();
                                                double num49 = (System.Convert.ToDouble(num48) - System.Convert.ToDouble(str13)) - System.Convert.ToDouble(str9);
                                                command2.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num49, "',Takhfif='", num47, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                                command2.Transaction = transaction2;
                                                command2.ExecuteNonQuery();
                                                transaction2.Commit();
                                                connection2.Close();
                                            }
                                            Class1.string_3 = "0";
                                            double num50 = 0.0;
                                            try
                                            {
                                                num50 = System.Convert.ToDouble(str13);
                                            }
                                            catch
                                            {
                                                num50 = 0.0;
                                            }
                                            if (num50 >= 0.0)
                                            {
                                                MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                            }
                                            else
                                            {
                                                MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                            }
                                            PersianCalendar calendar3 = new PersianCalendar();
                                            string str26 = "";
                                            string str27 = "";
                                            int num51 = calendar3.GetMonth(DateTime.Now);
                                            int num52 = calendar3.GetDayOfMonth(DateTime.Now);
                                            if (num51 < 10)
                                            {
                                                str26 = "0";
                                            }
                                            if (num52 < 10)
                                            {
                                                str27 = "0";
                                            }
                                            string str28 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str26, calendar3.GetMonth(DateTime.Now), "/", str27, calendar3.GetDayOfMonth(DateTime.Now) });
                                            string str29 = DateTime.Now.ToString("T");
                                            string str30 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str28 + "', N'" + str29 + "', N'" + str30 + "' )");
                                            base.Close();
                                        }
                                    }
                                    else if (this.string_16 != "0")
                                    {
                                        bool flag2 = false;
                                        try
                                        {
                                            reader = new SqlCommand("SELECT Receipt FROM Check1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                flag2 = System.Convert.ToBoolean(reader["Receipt"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            transaction2.Commit();
                                            connection2.Close();
                                            flag2 = true;
                                        }
                                        if (flag2)
                                        {
                                            transaction2.Commit();
                                            connection2.Close();
                                            MessageBox.Show("این چک توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                                            base.Close();
                                            return;
                                        }
                                        if (this.rdb_forooshgah.Checked)
                                        {
                                            int num53 = 0;
                                            int num54 = 0;
                                            do
                                            {
                                                num53++;
                                                try
                                                {
                                                    double num55 = 0.0;
                                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num55 = System.Convert.ToDouble(reader2["TMoney"]);
                                                    }
                                                    reader2.Close();
                                                    double num56 = num55 + System.Convert.ToDouble(str13);
                                                    command4.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num56), "'  WHERE ID= ", 1, " " });
                                                    command4.Transaction = transaction3;
                                                    command4.ExecuteNonQuery();
                                                    num54 = 1;
                                                }
                                                catch (Exception exception8)
                                                {
                                                    try
                                                    {
                                                        if (transaction3 != null)
                                                        {
                                                            transaction3.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection3.Close();
                                                    if (num53 > 5)
                                                    {
                                                        num54 = 1;
                                                        MessageBox.Show(exception8.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num54 == 0);
                                        }
                                        else if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            int num57 = 0;
                                            int num58 = 0;
                                            do
                                            {
                                                num57++;
                                                try
                                                {
                                                    double num59 = 0.0;
                                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num59 = System.Convert.ToDouble(reader2["TMoney"]);
                                                    }
                                                    reader2.Close();
                                                    double num60 = num59 + System.Convert.ToDouble(str13);
                                                    command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num60) + "'  where ID= " + this.string_25 + " ";
                                                    command4.Transaction = transaction3;
                                                    command4.ExecuteNonQuery();
                                                    num58 = 1;
                                                }
                                                catch (Exception exception9)
                                                {
                                                    try
                                                    {
                                                        if (transaction3 != null)
                                                        {
                                                            transaction3.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection3.Close();
                                                    if (num57 > 5)
                                                    {
                                                        num58 = 1;
                                                        MessageBox.Show(exception9.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num58 == 0);
                                        }
                                        else
                                        {
                                            string str31 = "";
                                            reader = new SqlCommand("SELECT Repairman_ID FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_16 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str31 = reader["Repairman_ID"].ToString();
                                            }
                                            reader.Close();
                                            string str32 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + str31 + " ");
                                            int num61 = 0;
                                            int num62 = 0;
                                            do
                                            {
                                                num61++;
                                                try
                                                {
                                                    double num63 = 0.0;
                                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str32 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num63 = System.Convert.ToDouble(reader2["TMoney"]);
                                                    }
                                                    reader2.Close();
                                                    double num64 = num63 + System.Convert.ToDouble(str13);
                                                    command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num64) + "'  WHERE ID= " + str32 + " ";
                                                    command4.Transaction = transaction3;
                                                    command4.ExecuteNonQuery();
                                                    num62 = 1;
                                                }
                                                catch (Exception exception10)
                                                {
                                                    try
                                                    {
                                                        if (transaction3 != null)
                                                        {
                                                            transaction3.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection3.Close();
                                                    if (num61 > 5)
                                                    {
                                                        num62 = 1;
                                                        MessageBox.Show(exception10.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num62 == 0);
                                        }
                                        double num65 = 0.0;
                                        int num66 = 0;
                                        reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            num66 = System.Convert.ToInt32(reader2[0]);
                                        }
                                        reader2.Close();
                                        if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            if (num66 > 0)
                                            {
                                                string str33 = "";
                                                double num67 = 0.0;
                                                try
                                                {
                                                    reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        str33 = reader2[0].ToString();
                                                    }
                                                    reader2.Close();
                                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str33 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num67 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                    }
                                                    reader2.Close();
                                                }
                                                catch
                                                {
                                                    num67 = 0.0;
                                                }
                                                num65 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num67);
                                            }
                                        }
                                        else if (num66 > 0)
                                        {
                                            string str34 = "";
                                            double num68 = 0.0;
                                            try
                                            {
                                                reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    str34 = reader2[0].ToString();
                                                }
                                                reader2.Close();
                                                reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str34 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num68 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                }
                                                reader2.Close();
                                            }
                                            catch
                                            {
                                                num68 = 0.0;
                                            }
                                            num65 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num68);
                                        }
                                        command4.CommandText = string.Concat(new object[] { 
                                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num3, "', N'", this.txt_Name.Text, "', '", str13, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str14, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                            "', '", 0, "', '", num65, "' )"
                                        });
                                        command4.Transaction = transaction3;
                                        command4.ExecuteNonQuery();
                                        transaction3.Commit();
                                        connection3.Close();
                                        command2.CommandText = string.Concat(new object[] { "update Check1 set Receipt='", 1, "',Receipt_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "'  WHERE ID = ", this.string_2 });
                                        command2.Transaction = transaction2;
                                        command2.ExecuteNonQuery();
                                        Class1.string_11 = "1";
                                        if (this.string_7 == "OK")
                                        {
                                            double num69 = 0.0;
                                            SqlCommand command35 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) {
                                                Transaction = transaction2
                                            };
                                            reader = command35.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num69 = System.Convert.ToDouble(reader["Takhfif"]);
                                            }
                                            reader.Close();
                                            double num70 = num69 + System.Convert.ToDouble(str9);
                                            double num71 = 0.0;
                                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num71 = System.Convert.ToDouble(reader["Mandeh"]);
                                            }
                                            reader.Close();
                                            double num72 = (System.Convert.ToDouble(num71) - System.Convert.ToDouble(str13)) - System.Convert.ToDouble(str9);
                                            command2.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num72, "',Takhfif='", num70, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                            command2.Transaction = transaction2;
                                            command2.ExecuteNonQuery();
                                        }
                                        Class1.string_3 = "0";
                                        double num73 = 0.0;
                                        try
                                        {
                                            num73 = System.Convert.ToDouble(str13);
                                        }
                                        catch
                                        {
                                            num73 = 0.0;
                                        }
                                        transaction2.Commit();
                                        connection2.Close();
                                        if (num73 >= 0.0)
                                        {
                                            MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                        }
                                        else
                                        {
                                            MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                        }
                                        PersianCalendar calendar4 = new PersianCalendar();
                                        string str35 = "";
                                        string str36 = "";
                                        int num74 = calendar4.GetMonth(DateTime.Now);
                                        int num75 = calendar4.GetDayOfMonth(DateTime.Now);
                                        if (num74 < 10)
                                        {
                                            str35 = "0";
                                        }
                                        if (num75 < 10)
                                        {
                                            str36 = "0";
                                        }
                                        string str37 = string.Concat(new object[] { calendar4.GetYear(DateTime.Now), "/", str35, calendar4.GetMonth(DateTime.Now), "/", str36, calendar4.GetDayOfMonth(DateTime.Now) });
                                        string str38 = DateTime.Now.ToString("T");
                                        string str39 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str37 + "', N'" + str38 + "', N'" + str39 + "' )");
                                        base.Close();
                                    }
                                    else
                                    {
                                        int num76 = 0;
                                        try
                                        {
                                            num76 = System.Convert.ToInt32(this.string_2);
                                        }
                                        catch
                                        {
                                            num76 = 0;
                                        }
                                        if (num76 > 0)
                                        {
                                            bool flag3 = false;
                                            try
                                            {
                                                reader = new SqlCommand("SELECT Receipt FROM Check1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    flag3 = System.Convert.ToBoolean(reader["Receipt"]);
                                                }
                                                reader.Close();
                                            }
                                            catch
                                            {
                                                transaction2.Commit();
                                                connection2.Close();
                                                flag3 = true;
                                            }
                                            if (flag3)
                                            {
                                                transaction2.Commit();
                                                connection2.Close();
                                                MessageBox.Show("این چک توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                                                base.Close();
                                                return;
                                            }
                                        }
                                        if (this.rdb_forooshgah.Checked)
                                        {
                                            int num77 = 0;
                                            int num78 = 0;
                                            do
                                            {
                                                num77++;
                                                try
                                                {
                                                    double num79 = 0.0;
                                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num79 = System.Convert.ToDouble(reader2["TMoney"]);
                                                    }
                                                    reader2.Close();
                                                    double num80 = num79 + System.Convert.ToDouble(str13);
                                                    command4.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num80), "'  WHERE ID= ", 1, " " });
                                                    command4.Transaction = transaction3;
                                                    command4.ExecuteNonQuery();
                                                    num78 = 1;
                                                }
                                                catch (Exception exception11)
                                                {
                                                    try
                                                    {
                                                        if (transaction3 != null)
                                                        {
                                                            transaction3.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection3.Close();
                                                    if (num77 > 5)
                                                    {
                                                        num78 = 1;
                                                        MessageBox.Show(exception11.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num78 == 0);
                                        }
                                        else if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            int num81 = 0;
                                            int num82 = 0;
                                            do
                                            {
                                                num81++;
                                                try
                                                {
                                                    double num83 = 0.0;
                                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num83 = System.Convert.ToDouble(reader2["TMoney"]);
                                                    }
                                                    reader2.Close();
                                                    double num84 = num83 + System.Convert.ToDouble(str13);
                                                    command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num84) + "'  where ID= " + this.string_25 + " ";
                                                    command4.Transaction = transaction3;
                                                    command4.ExecuteNonQuery();
                                                    num82 = 1;
                                                }
                                                catch (Exception exception12)
                                                {
                                                    try
                                                    {
                                                        if (transaction3 != null)
                                                        {
                                                            transaction3.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection3.Close();
                                                    if (num81 > 5)
                                                    {
                                                        num82 = 1;
                                                        MessageBox.Show(exception12.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num82 == 0);
                                        }
                                        else
                                        {
                                            int num85 = 0;
                                            int num86 = 0;
                                            do
                                            {
                                                num85++;
                                                try
                                                {
                                                    double num87 = 0.0;
                                                    reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num87 = System.Convert.ToDouble(reader2["TMoney"]);
                                                    }
                                                    reader2.Close();
                                                    double num88 = num87 + System.Convert.ToDouble(str13);
                                                    command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num88) + "'  WHERE ID= " + this.string_6 + " ";
                                                    command4.Transaction = transaction3;
                                                    command4.ExecuteNonQuery();
                                                    num86 = 1;
                                                }
                                                catch (Exception exception13)
                                                {
                                                    try
                                                    {
                                                        if (transaction3 != null)
                                                        {
                                                            transaction3.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection3.Close();
                                                    if (num85 > 5)
                                                    {
                                                        num86 = 1;
                                                        MessageBox.Show(exception13.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num86 == 0);
                                        }
                                        double num89 = 0.0;
                                        int num90 = 0;
                                        reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            num90 = System.Convert.ToInt32(reader2[0]);
                                        }
                                        reader2.Close();
                                        if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            if (num90 > 0)
                                            {
                                                string str40 = "";
                                                double num91 = 0.0;
                                                try
                                                {
                                                    reader2 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        str40 = reader2[0].ToString();
                                                    }
                                                    reader2.Close();
                                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str40 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num91 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                    }
                                                    reader2.Close();
                                                }
                                                catch
                                                {
                                                    num91 = 0.0;
                                                }
                                                num89 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num91);
                                            }
                                        }
                                        else if (num90 > 0)
                                        {
                                            string str41 = "";
                                            double num92 = 0.0;
                                            try
                                            {
                                                reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    str41 = reader2[0].ToString();
                                                }
                                                reader2.Close();
                                                reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str41 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num92 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                }
                                                reader2.Close();
                                            }
                                            catch
                                            {
                                                num92 = 0.0;
                                            }
                                            num89 = (System.Convert.ToDouble(str13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num92);
                                        }
                                        command4.CommandText = string.Concat(new object[] { 
                                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num3, "', N'", this.txt_Name.Text, "', '", str13, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str14, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                            "', '", 0, "', '", num89, "' )"
                                        });
                                        command4.Transaction = transaction3;
                                        command4.ExecuteNonQuery();
                                        transaction3.Commit();
                                        connection3.Close();
                                        if (num76 > 0)
                                        {
                                            command2.CommandText = string.Concat(new object[] { "update Check1 set Receipt='", 1, "',Receipt_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "'  WHERE ID = ", this.string_2 });
                                            command2.Transaction = transaction2;
                                            command2.ExecuteNonQuery();
                                        }
                                        Class1.string_11 = "1";
                                        if (this.string_7 == "OK")
                                        {
                                            double num93 = 0.0;
                                            SqlCommand command45 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) {
                                                Transaction = transaction2
                                            };
                                            reader = command45.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num93 = System.Convert.ToDouble(reader["Takhfif"]);
                                            }
                                            reader.Close();
                                            double num94 = num93 + System.Convert.ToDouble(str9);
                                            double num95 = 0.0;
                                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num95 = System.Convert.ToDouble(reader["Mandeh"]);
                                            }
                                            reader.Close();
                                            double num96 = (System.Convert.ToDouble(num95) - System.Convert.ToDouble(str13)) - System.Convert.ToDouble(str9);
                                            command2.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num96, "',Takhfif='", num94, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                            command2.Transaction = transaction2;
                                            command2.ExecuteNonQuery();
                                        }
                                        transaction2.Commit();
                                        connection2.Close();
                                        Class1.string_3 = "0";
                                        double num97 = 0.0;
                                        try
                                        {
                                            num97 = System.Convert.ToDouble(str13);
                                        }
                                        catch
                                        {
                                            num97 = 0.0;
                                        }
                                        if (num97 >= 0.0)
                                        {
                                            MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                        }
                                        else
                                        {
                                            MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                        }
                                        PersianCalendar calendar5 = new PersianCalendar();
                                        string str42 = "";
                                        string str43 = "";
                                        int num98 = calendar5.GetMonth(DateTime.Now);
                                        int num99 = calendar5.GetDayOfMonth(DateTime.Now);
                                        if (num98 < 10)
                                        {
                                            str42 = "0";
                                        }
                                        if (num99 < 10)
                                        {
                                            str43 = "0";
                                        }
                                        string str44 = string.Concat(new object[] { calendar5.GetYear(DateTime.Now), "/", str42, calendar5.GetMonth(DateTime.Now), "/", str43, calendar5.GetDayOfMonth(DateTime.Now) });
                                        string str45 = DateTime.Now.ToString("T");
                                        string str46 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str44 + "', N'" + str45 + "', N'" + str46 + "' )");
                                        base.Close();
                                    }
                                }
                                if ((str13 == "0") & this.chkbox_Bestankar.Checked)
                                {
                                    new Class13.Class14();
                                    if (this.rdb_forooshgah.Checked)
                                    {
                                        int num100 = 0;
                                        int num101 = 0;
                                        do
                                        {
                                            num100++;
                                            try
                                            {
                                                double num102 = 0.0;
                                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num102 = System.Convert.ToDouble(reader2["TMoney"]);
                                                }
                                                reader2.Close();
                                                double num103 = num102 + System.Convert.ToDouble(str13);
                                                command4.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num103), "'  WHERE ID= ", 1, " " });
                                                command4.Transaction = transaction3;
                                                command4.ExecuteNonQuery();
                                                transaction3.Commit();
                                                num101 = 1;
                                                connection3.Close();
                                            }
                                            catch (Exception exception14)
                                            {
                                                try
                                                {
                                                    if (transaction3 != null)
                                                    {
                                                        transaction3.Rollback();
                                                    }
                                                }
                                                catch
                                                {
                                                }
                                                connection3.Close();
                                                if (num100 > 5)
                                                {
                                                    num101 = 1;
                                                    MessageBox.Show(exception14.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                }
                                            }
                                        }
                                        while (num101 == 0);
                                    }
                                    else if (this.rdb_Pozforooshgah.Checked)
                                    {
                                        int num104 = 0;
                                        int num105 = 0;
                                        do
                                        {
                                            num104++;
                                            try
                                            {
                                                double num106 = 0.0;
                                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num106 = System.Convert.ToDouble(reader2["TMoney"]);
                                                }
                                                reader2.Close();
                                                double num107 = num106 + System.Convert.ToDouble(str13);
                                                command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num107) + "'  where ID= " + this.string_25 + " ";
                                                command4.Transaction = transaction3;
                                                command4.ExecuteNonQuery();
                                                transaction3.Commit();
                                                num105 = 1;
                                                connection3.Close();
                                            }
                                            catch (Exception exception15)
                                            {
                                                try
                                                {
                                                    if (transaction3 != null)
                                                    {
                                                        transaction3.Rollback();
                                                    }
                                                }
                                                catch
                                                {
                                                }
                                                connection3.Close();
                                                if (num104 > 5)
                                                {
                                                    num105 = 1;
                                                    MessageBox.Show(exception15.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                }
                                            }
                                        }
                                        while (num105 == 0);
                                    }
                                    else
                                    {
                                        int num108 = 0;
                                        int num109 = 0;
                                        do
                                        {
                                            num108++;
                                            try
                                            {
                                                double num110 = 0.0;
                                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num110 = System.Convert.ToDouble(reader2["TMoney"]);
                                                }
                                                reader2.Close();
                                                double num111 = (num110 + System.Convert.ToDouble(str13)) + this.double_1;
                                                command4.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num111) + "'  WHERE ID= " + this.string_6 + " ";
                                                command4.Transaction = transaction3;
                                                command4.ExecuteNonQuery();
                                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                                while (reader2.Read())
                                                {
                                                    num110 = System.Convert.ToDouble(reader2["TMoney"]);
                                                }
                                                reader2.Close();
                                                double num112 = (num110 + System.Convert.ToDouble(str13)) - this.double_1;
                                                command4.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num112), "'  WHERE ID= ", 1, " " });
                                                command4.Transaction = transaction3;
                                                command4.ExecuteNonQuery();
                                                transaction3.Commit();
                                                num109 = 1;
                                                connection3.Close();
                                            }
                                            catch (Exception exception16)
                                            {
                                                try
                                                {
                                                    if (transaction3 != null)
                                                    {
                                                        transaction3.Rollback();
                                                    }
                                                }
                                                catch
                                                {
                                                }
                                                connection3.Close();
                                                if (num108 > 5)
                                                {
                                                    num109 = 1;
                                                    MessageBox.Show(exception16.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                }
                                            }
                                        }
                                        while (num109 == 0);
                                    }
                                    if (this.string_7 == "OK")
                                    {
                                        double num113 = 0.0;
                                        SqlCommand command50 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) {
                                            Transaction = transaction2
                                        };
                                        reader = command50.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num113 = System.Convert.ToDouble(reader["Takhfif"]);
                                        }
                                        reader.Close();
                                        double num114 = num113 + System.Convert.ToDouble(str9);
                                        double num115 = 0.0;
                                        reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader.Read())
                                        {
                                            num115 = System.Convert.ToDouble(reader["Mandeh"]);
                                        }
                                        reader.Close();
                                        double num116 = (System.Convert.ToDouble(num115) - System.Convert.ToDouble(str13)) - System.Convert.ToDouble(str9);
                                        command2.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num116, "',Takhfif='", num114, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                        command2.Transaction = transaction2;
                                        command2.ExecuteNonQuery();
                                        transaction2.Commit();
                                        connection2.Close();
                                    }
                                    Class1.string_3 = "0";
                                    base.Close();
                                }
                                else if ((str13 == "0") & !this.chkbox_Bestankar.Checked)
                                {
                                    new Class13.Class14();
                                    try
                                    {
                                        if (this.string_7 == "OK")
                                        {
                                            double num117 = 0.0;
                                            SqlCommand command51 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) {
                                                Transaction = transaction2
                                            };
                                            reader = command51.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num117 = System.Convert.ToDouble(reader["Takhfif"]);
                                            }
                                            reader.Close();
                                            double num118 = num117 + System.Convert.ToDouble(str9);
                                            double num119 = 0.0;
                                            reader = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num119 = System.Convert.ToDouble(reader["Mandeh"]);
                                            }
                                            reader.Close();
                                            double num120 = (System.Convert.ToDouble(num119) - System.Convert.ToDouble(str13)) - System.Convert.ToDouble(str9);
                                            command2.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num120, "',Takhfif='", num118, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                            command2.Transaction = transaction2;
                                            command2.ExecuteNonQuery();
                                            transaction2.Commit();
                                            connection2.Close();
                                        }
                                    }
                                    catch
                                    {
                                        transaction2.Commit();
                                        connection2.Close();
                                    }
                                    Class1.string_3 = "0";
                                    base.Close();
                                }
                                base.Close();
                            }
                            catch (Exception exception17)
                            {
                                transaction2.Commit();
                                connection2.Close();
                                MessageBox.Show(exception17.Message + "ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                            connection2.Close();
                        }
                        connection2.Close();
                    }
                    connection2.Close();
                }
                connection2.Close();
            }
            else
            {
                SqlTransaction transaction4 = null;
                SqlConnection connection4 = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand command52 = new SqlCommand {
                    Connection = connection4
                };
                connection4.Open();
                transaction4 = connection4.BeginTransaction(IsolationLevel.RepeatableRead);
                SqlDataReader reader3 = null;
                if ((this.string_5 != "YES") && (this.string_7 == "OK"))
                {
                    bool flag4 = false;
                    try
                    {
                        reader3 = new SqlCommand("SELECT Delivered FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                        while (reader3.Read())
                        {
                            flag4 = System.Convert.ToBoolean(reader3["Delivered"]);
                        }
                        reader3.Close();
                    }
                    catch
                    {
                        transaction4.Commit();
                        connection4.Close();
                        flag4 = true;
                    }
                    if (flag4)
                    {
                        transaction4.Commit();
                        connection4.Close();
                        MessageBox.Show("این سفارش توسط کاربر دیگری ثبت تحویل شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                        base.Close();
                        return;
                    }
                }
                if (((!this.rdb_forooshgah.Checked & !this.rdb_tamirkar.Checked) & !this.bool_0) & !this.rdb_Pozforooshgah.Checked)
                {
                    transaction4.Commit();
                    connection4.Close();
                    MessageBox.Show("لطفا صندوق مورد نظر خود برای واریز این وجه را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    if (this.txt_Cost.Text == "")
                    {
                        transaction4.Commit();
                        connection4.Close();
                        MessageBox.Show("مبلغ وارد نشده است", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        if (this.txt_Takhfif.Text == "")
                        {
                            transaction4.Commit();
                            connection4.Close();
                            MessageBox.Show("مبلغ تخفیف وارد نشده است", "خطا", MessageBoxButtons.OK);
                        }
                        else
                        {
                            try
                            {
                                string str47 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                                Class13.Class14 class8 = new Class13.Class14();
                                if (this.chkbox_Bestankar.Checked)
                                {
                                    class8.method_0(string.Concat(new object[] { "update Bedehkar_Bestankar set Vosool='", 1, "',Date_2='", this.txt_Date.GetText("yyyy/MM/dd"), "' WHERE Ctm_ID=", this.txt_CtmID.Text, " and Bestankar = ", 1, " and Order_ID = ", this.string_15, "    " }));
                                }
                                try
                                {
                                    if (this.string_13 == "1")
                                    {
                                        if (this.chkbox_Bedehkar.Checked)
                                        {
                                            string str48 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                            List<SqlParameter> list4 = new List<SqlParameter>();
                                            SqlParameter parameter61 = new SqlParameter {
                                                ParameterName = "@Ctm_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.txt_CtmID.Text
                                            };
                                            SqlParameter parameter62 = new SqlParameter {
                                                ParameterName = "@Ctm_Name1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Name.Text
                                            };
                                            SqlParameter parameter63 = new SqlParameter {
                                                ParameterName = "@Amount1",
                                                SqlDbType = SqlDbType.Float,
                                                Value = str48
                                            };
                                            SqlParameter parameter64 = new SqlParameter {
                                                ParameterName = "@Bedehkar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = true
                                            };
                                            SqlParameter parameter65 = new SqlParameter {
                                                ParameterName = "@Date_11",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Date.GetText("yyyy/MM/dd")
                                            };
                                            SqlParameter parameter66 = new SqlParameter {
                                                ParameterName = "@ForB1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_For.Text
                                            };
                                            SqlParameter parameter67 = new SqlParameter {
                                                ParameterName = "@Order_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_14
                                            };
                                            SqlParameter parameter68 = new SqlParameter {
                                                ParameterName = "@ID_Essential1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_3
                                            };
                                            SqlParameter parameter69 = new SqlParameter {
                                                ParameterName = "@Bestankar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            SqlParameter parameter70 = new SqlParameter {
                                                ParameterName = "@Vosool1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            list4.AddRange(new SqlParameter[] { parameter61, parameter62, parameter63, parameter64, parameter65, parameter66, parameter67, parameter68, parameter69, parameter70 });
                                            this.class2_0.method_0("insert into Bedehkar_Bestankar  \r\n                                            (Ctm_ID,Ctm_Name,Amount,Bedehkar,Date_1,ForB,Order_ID,ID_Essential, Bestankar,Vosool) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Amount1, @Bedehkar1, @Date_11, @ForB1, @Order_ID1, @ID_Essential1, @Bestankar1, @Vosool1)", list4);
                                        }
                                    }
                                    else if (this.string_10 != "0")
                                    {
                                        if (this.chkbox_Bedehkar.Checked)
                                        {
                                            string str49 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                            List<SqlParameter> list5 = new List<SqlParameter>();
                                            SqlParameter parameter81 = new SqlParameter {
                                                ParameterName = "@Ctm_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.txt_CtmID.Text
                                            };
                                            SqlParameter parameter82 = new SqlParameter {
                                                ParameterName = "@Ctm_Name1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Name.Text
                                            };
                                            SqlParameter parameter83 = new SqlParameter {
                                                ParameterName = "@Amount1",
                                                SqlDbType = SqlDbType.Float,
                                                Value = str49
                                            };
                                            SqlParameter parameter84 = new SqlParameter {
                                                ParameterName = "@Bedehkar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = true
                                            };
                                            SqlParameter parameter85 = new SqlParameter {
                                                ParameterName = "@Date_11",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_Date.GetText("yyyy/MM/dd")
                                            };
                                            SqlParameter parameter86 = new SqlParameter {
                                                ParameterName = "@ForB1",
                                                SqlDbType = SqlDbType.NVarChar,
                                                Value = this.txt_For.Text
                                            };
                                            SqlParameter parameter87 = new SqlParameter {
                                                ParameterName = "@Order_ID1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_14
                                            };
                                            SqlParameter parameter88 = new SqlParameter {
                                                ParameterName = "@ID_Essential1",
                                                SqlDbType = SqlDbType.Int,
                                                Value = this.string_10
                                            };
                                            SqlParameter parameter89 = new SqlParameter {
                                                ParameterName = "@Bestankar1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            SqlParameter parameter90 = new SqlParameter {
                                                ParameterName = "@Vosool1",
                                                SqlDbType = SqlDbType.Bit,
                                                Value = false
                                            };
                                            list5.AddRange(new SqlParameter[] { parameter81, parameter82, parameter83, parameter84, parameter85, parameter86, parameter87, parameter88, parameter89, parameter90 });
                                            this.class2_0.method_0("insert into Bedehkar_Bestankar  \r\n                                            (Ctm_ID,Ctm_Name,Amount,Bedehkar,Date_1,ForB,Order_ID,ID_Essential, Bestankar,Vosool) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Amount1, @Bedehkar1, @Date_11, @ForB1, @Order_ID1, @ID_Essential1, @Bestankar1, @Vosool1)", list5);
                                        }
                                    }
                                    else if (this.chkbox_Bedehkar.Checked)
                                    {
                                        string str50 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                                        List<SqlParameter> list6 = new List<SqlParameter>();
                                        SqlParameter parameter101 = new SqlParameter {
                                            ParameterName = "@Ctm_ID1",
                                            SqlDbType = SqlDbType.Int,
                                            Value = this.txt_CtmID.Text
                                        };
                                        SqlParameter parameter102 = new SqlParameter {
                                            ParameterName = "@Ctm_Name1",
                                            SqlDbType = SqlDbType.NVarChar,
                                            Value = this.txt_Name.Text
                                        };
                                        SqlParameter parameter103 = new SqlParameter {
                                            ParameterName = "@Amount1",
                                            SqlDbType = SqlDbType.Float,
                                            Value = str50
                                        };
                                        SqlParameter parameter104 = new SqlParameter {
                                            ParameterName = "@Bedehkar1",
                                            SqlDbType = SqlDbType.Bit,
                                            Value = true
                                        };
                                        SqlParameter parameter105 = new SqlParameter {
                                            ParameterName = "@Date_11",
                                            SqlDbType = SqlDbType.NVarChar,
                                            Value = this.txt_Date.GetText("yyyy/MM/dd")
                                        };
                                        SqlParameter parameter106 = new SqlParameter {
                                            ParameterName = "@ForB1",
                                            SqlDbType = SqlDbType.NVarChar,
                                            Value = this.txt_For.Text
                                        };
                                        SqlParameter parameter107 = new SqlParameter {
                                            ParameterName = "@Order_ID1",
                                            SqlDbType = SqlDbType.Int,
                                            Value = this.string_14
                                        };
                                        SqlParameter parameter108 = new SqlParameter {
                                            ParameterName = "@ID_Essential1",
                                            SqlDbType = SqlDbType.Int,
                                            Value = 0
                                        };
                                        SqlParameter parameter109 = new SqlParameter {
                                            ParameterName = "@Bestankar1",
                                            SqlDbType = SqlDbType.Bit,
                                            Value = false
                                        };
                                        SqlParameter parameter110 = new SqlParameter {
                                            ParameterName = "@Vosool1",
                                            SqlDbType = SqlDbType.Bit,
                                            Value = false
                                        };
                                        list6.AddRange(new SqlParameter[] { parameter101, parameter102, parameter103, parameter104, parameter105, parameter106, parameter107, parameter108, parameter109, parameter110 });
                                        this.class2_0.method_0("insert into Bedehkar_Bestankar  \r\n                                            (Ctm_ID,Ctm_Name,Amount,Bedehkar,Date_1,ForB,Order_ID,ID_Essential, Bestankar,Vosool) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Amount1, @Bedehkar1, @Date_11, @ForB1, @Order_ID1, @ID_Essential1, @Bestankar1, @Vosool1)", list6);
                                        Class1.string_3 = "0";
                                    }
                                }
                                catch (Exception exception18)
                                {
                                    MessageBox.Show(exception18.Message + "برنامه قادر به ثبت بدهکاری برای این مشتری نیست.لطفا این سفارش را بدون ثبت بدهکاری تحویل نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    transaction4.Commit();
                                    connection4.Close();
                                    return;
                                }
                                string str51 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                                SqlTransaction transaction5 = null;
                                SqlConnection connection5 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command54 = new SqlCommand {
                                    Connection = connection5
                                };
                                connection5.Open();
                                transaction5 = connection5.BeginTransaction(IsolationLevel.RepeatableRead);
                                SqlDataReader reader4 = null;
                                if (str51 != "0")
                                {
                                    int num121 = int.Parse(this.class2_0.method_5("SELECT ID FROM Customers where ID=" + this.txt_CtmID.Text));
                                    string str52 = "1";
                                    if (this.string_17 == "3")
                                    {
                                        str52 = "3";
                                    }
                                    if (this.string_17 == "9")
                                    {
                                        str52 = "9";
                                    }
                                    if ((this.double_1 > 0.0) & this.chkbox_Bestankar.Checked)
                                    {
                                        double num122 = 0.0;
                                        try
                                        {
                                            num122 = System.Convert.ToDouble(str51);
                                        }
                                        catch
                                        {
                                            num122 = 0.0;
                                        }
                                        if (this.string_16 != "0")
                                        {
                                            new Class13.Class14();
                                            if (this.rdb_forooshgah.Checked)
                                            {
                                                int num123 = 0;
                                                int num124 = 0;
                                                do
                                                {
                                                    num123++;
                                                    try
                                                    {
                                                        double num125 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num125 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num126 = num125 + System.Convert.ToDouble(str51);
                                                        command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num126) + "'  WHERE ID= 1 ";
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        num124 = 1;
                                                    }
                                                    catch (Exception exception19)
                                                    {
                                                        try
                                                        {
                                                            if (transaction5 != null)
                                                            {
                                                                transaction5.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection5.Close();
                                                        if (num123 > 5)
                                                        {
                                                            num124 = 1;
                                                            MessageBox.Show(exception19.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num124 == 0);
                                            }
                                            else if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                int num127 = 0;
                                                int num128 = 0;
                                                do
                                                {
                                                    num127++;
                                                    try
                                                    {
                                                        double num129 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num129 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num130 = num129 + System.Convert.ToDouble(str51);
                                                        command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num130) + "'  where ID= " + this.string_25 + " ";
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        num128 = 1;
                                                    }
                                                    catch (Exception exception20)
                                                    {
                                                        try
                                                        {
                                                            if (transaction5 != null)
                                                            {
                                                                transaction5.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection5.Close();
                                                        if (num127 > 5)
                                                        {
                                                            num128 = 1;
                                                            MessageBox.Show(exception20.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num128 == 0);
                                            }
                                            else
                                            {
                                                string str53 = "";
                                                reader3 = new SqlCommand("SELECT Repairman_ID FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_16 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                                while (reader3.Read())
                                                {
                                                    str53 = reader3["Repairman_ID"].ToString();
                                                }
                                                reader3.Close();
                                                string str54 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + str53 + " ");
                                                int num131 = 0;
                                                int num132 = 0;
                                                do
                                                {
                                                    num131++;
                                                    try
                                                    {
                                                        double num133 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str54 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num133 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num134 = num133 + System.Convert.ToDouble(str51);
                                                        command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num134) + "'  WHERE ID= " + str54 + " ";
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        num132 = 1;
                                                    }
                                                    catch (Exception exception21)
                                                    {
                                                        try
                                                        {
                                                            if (transaction5 != null)
                                                            {
                                                                transaction5.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection5.Close();
                                                        if (num131 > 5)
                                                        {
                                                            num132 = 1;
                                                            MessageBox.Show(exception21.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num132 == 0);
                                            }
                                            if (num122 < 0.0)
                                            {
                                                this.txt_For.Text = "*برگشت مانده پیش پرداخت به مشتری*" + this.txt_For.Text;
                                            }
                                            double num135 = 0.0;
                                            int num136 = 0;
                                            reader4 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                            while (reader4.Read())
                                            {
                                                num136 = System.Convert.ToInt32(reader4[0]);
                                            }
                                            reader4.Close();
                                            if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                if (num136 > 0)
                                                {
                                                    string str55 = "";
                                                    double num137 = 0.0;
                                                    try
                                                    {
                                                        reader4 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            str55 = reader4[0].ToString();
                                                        }
                                                        reader4.Close();
                                                        reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str55 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num137 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                        }
                                                        reader4.Close();
                                                    }
                                                    catch
                                                    {
                                                        num137 = 0.0;
                                                    }
                                                    num135 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num137);
                                                }
                                            }
                                            else if (num136 > 0)
                                            {
                                                string str56 = "";
                                                double num138 = 0.0;
                                                try
                                                {
                                                    reader4 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        str56 = reader4[0].ToString();
                                                    }
                                                    reader4.Close();
                                                    reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str56 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num138 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                    }
                                                    reader4.Close();
                                                }
                                                catch
                                                {
                                                    num138 = 0.0;
                                                }
                                                num135 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num138);
                                            }
                                            command54.CommandText = string.Concat(new object[] { 
                                                "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num121, "', N'", this.txt_Name.Text, "', '", str51, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str52, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                                "', '", 0, "', '", num135, "' )"
                                            });
                                            command54.Transaction = transaction5;
                                            command54.ExecuteNonQuery();
                                            transaction5.Commit();
                                            connection5.Close();
                                            Class1.string_11 = "1";
                                            if (this.string_7 == "OK")
                                            {
                                                double num139 = 0.0;
                                                SqlCommand command64 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) {
                                                    Transaction = transaction4
                                                };
                                                reader3 = command64.ExecuteReader();
                                                while (reader3.Read())
                                                {
                                                    num139 = System.Convert.ToDouble(reader3["Takhfif"]);
                                                }
                                                reader3.Close();
                                                double num140 = num139 + System.Convert.ToDouble(str47);
                                                double num141 = 0.0;
                                                reader3 = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                                while (reader3.Read())
                                                {
                                                    num141 = System.Convert.ToDouble(reader3["Mandeh"]);
                                                }
                                                reader3.Close();
                                                double num142 = (System.Convert.ToDouble(num141) - System.Convert.ToDouble(str51)) - System.Convert.ToDouble(str47);
                                                command52.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num142, "',Takhfif='", num140, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                                command52.Transaction = transaction4;
                                                command52.ExecuteNonQuery();
                                                transaction4.Commit();
                                                connection4.Close();
                                            }
                                            Class1.string_3 = "0";
                                            double num143 = 0.0;
                                            try
                                            {
                                                num143 = System.Convert.ToDouble(str51);
                                            }
                                            catch
                                            {
                                                num143 = 0.0;
                                            }
                                            if (num143 >= 0.0)
                                            {
                                                MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                            }
                                            else
                                            {
                                                MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                            }
                                            PersianCalendar calendar6 = new PersianCalendar();
                                            string str57 = "";
                                            string str58 = "";
                                            int num144 = calendar6.GetMonth(DateTime.Now);
                                            int num145 = calendar6.GetDayOfMonth(DateTime.Now);
                                            if (num144 < 10)
                                            {
                                                str57 = "0";
                                            }
                                            if (num145 < 10)
                                            {
                                                str58 = "0";
                                            }
                                            string str59 = string.Concat(new object[] { calendar6.GetYear(DateTime.Now), "/", str57, calendar6.GetMonth(DateTime.Now), "/", str58, calendar6.GetDayOfMonth(DateTime.Now) });
                                            string str60 = DateTime.Now.ToString("T");
                                            string str61 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str59 + "', N'" + str60 + "', N'" + str61 + "' )");
                                            base.Close();
                                        }
                                        else
                                        {
                                            new Class13.Class14();
                                            if (this.rdb_forooshgah.Checked)
                                            {
                                                int num146 = 0;
                                                int num147 = 0;
                                                do
                                                {
                                                    num146++;
                                                    try
                                                    {
                                                        double num148 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num148 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num149 = num148 + System.Convert.ToDouble(str51);
                                                        command54.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num149), "'  WHERE ID= ", 1, " " });
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        num147 = 1;
                                                    }
                                                    catch (Exception exception22)
                                                    {
                                                        try
                                                        {
                                                            if (transaction5 != null)
                                                            {
                                                                transaction5.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection5.Close();
                                                        if (num146 > 5)
                                                        {
                                                            num147 = 1;
                                                            MessageBox.Show(exception22.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num147 == 0);
                                            }
                                            else if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                int num150 = 0;
                                                int num151 = 0;
                                                do
                                                {
                                                    num150++;
                                                    try
                                                    {
                                                        double num152 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num152 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num153 = num152 + System.Convert.ToDouble(str51);
                                                        command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num153) + "'  where ID= " + this.string_25 + " ";
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        num151 = 1;
                                                    }
                                                    catch (Exception exception23)
                                                    {
                                                        try
                                                        {
                                                            if (transaction5 != null)
                                                            {
                                                                transaction5.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection5.Close();
                                                        if (num150 > 5)
                                                        {
                                                            num151 = 1;
                                                            MessageBox.Show(exception23.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num151 == 0);
                                            }
                                            else
                                            {
                                                int num154 = 0;
                                                int num155 = 0;
                                                do
                                                {
                                                    num154++;
                                                    try
                                                    {
                                                        double num156 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num156 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num157 = (num156 + System.Convert.ToDouble(str51)) + this.double_1;
                                                        command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num157) + "'  WHERE ID= " + this.string_6 + " ";
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        double num158 = 0.0;
                                                        reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num158 = System.Convert.ToDouble(reader4["TMoney"]);
                                                        }
                                                        reader4.Close();
                                                        double num159 = System.Convert.ToDouble(num158) - this.double_1;
                                                        command54.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num159), "'  WHERE ID= ", 1, " " });
                                                        command54.Transaction = transaction5;
                                                        command54.ExecuteNonQuery();
                                                        num155 = 1;
                                                    }
                                                    catch (Exception exception24)
                                                    {
                                                        try
                                                        {
                                                            if (transaction5 != null)
                                                            {
                                                                transaction5.Rollback();
                                                            }
                                                        }
                                                        catch
                                                        {
                                                        }
                                                        connection5.Close();
                                                        if (num154 > 5)
                                                        {
                                                            num155 = 1;
                                                            MessageBox.Show(exception24.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                        }
                                                    }
                                                }
                                                while (num155 == 0);
                                            }
                                            if (num122 < 0.0)
                                            {
                                                this.txt_For.Text = "*برگشت مانده پیش پرداخت به مشتری*" + this.txt_For.Text;
                                            }
                                            double num160 = 0.0;
                                            int num161 = 0;
                                            reader4 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                            while (reader4.Read())
                                            {
                                                num161 = System.Convert.ToInt32(reader4[0]);
                                            }
                                            reader4.Close();
                                            if (this.rdb_Pozforooshgah.Checked)
                                            {
                                                if (num161 > 0)
                                                {
                                                    string str62 = "";
                                                    double num162 = 0.0;
                                                    try
                                                    {
                                                        reader4 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            str62 = reader4[0].ToString();
                                                        }
                                                        reader4.Close();
                                                        reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str62 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                        while (reader4.Read())
                                                        {
                                                            num162 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                        }
                                                        reader4.Close();
                                                    }
                                                    catch
                                                    {
                                                        num162 = 0.0;
                                                    }
                                                    num160 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num162);
                                                }
                                            }
                                            else if (num161 > 0)
                                            {
                                                string str63 = "";
                                                double num163 = 0.0;
                                                try
                                                {
                                                    reader4 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        str63 = reader4[0].ToString();
                                                    }
                                                    reader4.Close();
                                                    reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str63 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num163 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                    }
                                                    reader4.Close();
                                                }
                                                catch
                                                {
                                                    num163 = 0.0;
                                                }
                                                num160 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num163);
                                            }
                                            command54.CommandText = string.Concat(new object[] { 
                                                "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num121, "', N'", this.txt_Name.Text, "', '", str51, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str52, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                                "', '", 0, "', '", num160, "' )"
                                            });
                                            command54.Transaction = transaction5;
                                            command54.ExecuteNonQuery();
                                            transaction5.Commit();
                                            connection5.Close();
                                            Class1.string_11 = "1";
                                            if (this.string_7 == "OK")
                                            {
                                                double num164 = 0.0;
                                                SqlCommand command74 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) {
                                                    Transaction = transaction4
                                                };
                                                reader3 = command74.ExecuteReader();
                                                while (reader3.Read())
                                                {
                                                    num164 = System.Convert.ToDouble(reader3["Takhfif"]);
                                                }
                                                reader3.Close();
                                                double num165 = num164 + System.Convert.ToDouble(str47);
                                                double num166 = 0.0;
                                                reader3 = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                                while (reader3.Read())
                                                {
                                                    num166 = System.Convert.ToDouble(reader3["Mandeh"]);
                                                }
                                                reader3.Close();
                                                double num167 = (System.Convert.ToDouble(num166) - System.Convert.ToDouble(str51)) - System.Convert.ToDouble(str47);
                                                command52.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num167, "',Takhfif='", num165, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                                command52.Transaction = transaction4;
                                                command52.ExecuteNonQuery();
                                                transaction4.Commit();
                                                connection4.Close();
                                            }
                                            Class1.string_3 = "0";
                                            double num168 = 0.0;
                                            try
                                            {
                                                num168 = System.Convert.ToDouble(str51);
                                            }
                                            catch
                                            {
                                                num168 = 0.0;
                                            }
                                            if (num168 >= 0.0)
                                            {
                                                MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                            }
                                            else
                                            {
                                                MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                            }
                                            PersianCalendar calendar7 = new PersianCalendar();
                                            string str64 = "";
                                            string str65 = "";
                                            int num169 = calendar7.GetMonth(DateTime.Now);
                                            int num170 = calendar7.GetDayOfMonth(DateTime.Now);
                                            if (num169 < 10)
                                            {
                                                str64 = "0";
                                            }
                                            if (num170 < 10)
                                            {
                                                str65 = "0";
                                            }
                                            string str66 = string.Concat(new object[] { calendar7.GetYear(DateTime.Now), "/", str64, calendar7.GetMonth(DateTime.Now), "/", str65, calendar7.GetDayOfMonth(DateTime.Now) });
                                            string str67 = DateTime.Now.ToString("T");
                                            string str68 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str66 + "', N'" + str67 + "', N'" + str68 + "' )");
                                            base.Close();
                                        }
                                    }
                                    else if (this.string_16 != "0")
                                    {
                                        bool flag5 = false;
                                        try
                                        {
                                            reader3 = new SqlCommand("SELECT Receipt FROM Check1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                flag5 = System.Convert.ToBoolean(reader3["Receipt"]);
                                            }
                                            reader3.Close();
                                        }
                                        catch
                                        {
                                            transaction4.Commit();
                                            connection4.Close();
                                            flag5 = true;
                                        }
                                        if (flag5)
                                        {
                                            transaction4.Commit();
                                            connection4.Close();
                                            MessageBox.Show("این چک توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                                            base.Close();
                                            return;
                                        }
                                        if (this.rdb_forooshgah.Checked)
                                        {
                                            int num171 = 0;
                                            int num172 = 0;
                                            do
                                            {
                                                num171++;
                                                try
                                                {
                                                    double num173 = 0.0;
                                                    reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num173 = System.Convert.ToDouble(reader4["TMoney"]);
                                                    }
                                                    reader4.Close();
                                                    double num174 = num173 + System.Convert.ToDouble(str51);
                                                    command54.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num174), "'  WHERE ID= ", 1, " " });
                                                    command54.Transaction = transaction5;
                                                    command54.ExecuteNonQuery();
                                                    num172 = 1;
                                                }
                                                catch (Exception exception25)
                                                {
                                                    try
                                                    {
                                                        if (transaction5 != null)
                                                        {
                                                            transaction5.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection5.Close();
                                                    if (num171 > 5)
                                                    {
                                                        num172 = 1;
                                                        MessageBox.Show(exception25.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num172 == 0);
                                        }
                                        else if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            int num175 = 0;
                                            int num176 = 0;
                                            do
                                            {
                                                num175++;
                                                try
                                                {
                                                    double num177 = 0.0;
                                                    reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num177 = System.Convert.ToDouble(reader4["TMoney"]);
                                                    }
                                                    reader4.Close();
                                                    double num178 = num177 + System.Convert.ToDouble(str51);
                                                    command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num178) + "'  where ID= " + this.string_25 + " ";
                                                    command54.Transaction = transaction5;
                                                    command54.ExecuteNonQuery();
                                                    num176 = 1;
                                                }
                                                catch (Exception exception26)
                                                {
                                                    try
                                                    {
                                                        if (transaction5 != null)
                                                        {
                                                            transaction5.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection5.Close();
                                                    if (num175 > 5)
                                                    {
                                                        num176 = 1;
                                                        MessageBox.Show(exception26.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num176 == 0);
                                        }
                                        else
                                        {
                                            string str69 = "";
                                            reader3 = new SqlCommand("SELECT Repairman_ID FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_16 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                str69 = reader3["Repairman_ID"].ToString();
                                            }
                                            reader3.Close();
                                            string str70 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + str69 + " ");
                                            int num179 = 0;
                                            int num180 = 0;
                                            do
                                            {
                                                num179++;
                                                try
                                                {
                                                    double num181 = 0.0;
                                                    reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str70 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num181 = System.Convert.ToDouble(reader4["TMoney"]);
                                                    }
                                                    reader4.Close();
                                                    double num182 = num181 + System.Convert.ToDouble(str51);
                                                    command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num182) + "'  WHERE ID= " + str70 + " ";
                                                    command54.Transaction = transaction5;
                                                    command54.ExecuteNonQuery();
                                                    num180 = 1;
                                                }
                                                catch (Exception exception27)
                                                {
                                                    try
                                                    {
                                                        if (transaction5 != null)
                                                        {
                                                            transaction5.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection5.Close();
                                                    if (num179 > 5)
                                                    {
                                                        num180 = 1;
                                                        MessageBox.Show(exception27.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num180 == 0);
                                        }
                                        double num183 = 0.0;
                                        int num184 = 0;
                                        reader4 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                        while (reader4.Read())
                                        {
                                            num184 = System.Convert.ToInt32(reader4[0]);
                                        }
                                        reader4.Close();
                                        if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            if (num184 > 0)
                                            {
                                                string str71 = "";
                                                double num185 = 0.0;
                                                try
                                                {
                                                    reader4 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        str71 = reader4[0].ToString();
                                                    }
                                                    reader4.Close();
                                                    reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str71 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num185 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                    }
                                                    reader4.Close();
                                                }
                                                catch
                                                {
                                                    num185 = 0.0;
                                                }
                                                num183 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num185);
                                            }
                                        }
                                        else if (num184 > 0)
                                        {
                                            string str72 = "";
                                            double num186 = 0.0;
                                            try
                                            {
                                                reader4 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    str72 = reader4[0].ToString();
                                                }
                                                reader4.Close();
                                                reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str72 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    num186 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                }
                                                reader4.Close();
                                            }
                                            catch
                                            {
                                                num186 = 0.0;
                                            }
                                            num183 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num186);
                                        }
                                        command54.CommandText = string.Concat(new object[] { 
                                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num121, "', N'", this.txt_Name.Text, "', '", str51, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str52, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                            "', '", 0, "', '", num183, "' )"
                                        });
                                        command54.Transaction = transaction5;
                                        command54.ExecuteNonQuery();
                                        transaction5.Commit();
                                        connection5.Close();
                                        command52.CommandText = string.Concat(new object[] { "update Check1 set Receipt='", 1, "',Receipt_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "'  WHERE ID = ", this.string_2 });
                                        command52.Transaction = transaction4;
                                        command52.ExecuteNonQuery();
                                        Class1.string_11 = "1";
                                        if (this.string_7 == "OK")
                                        {
                                            double num187 = 0.0;
                                            SqlCommand command85 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) {
                                                Transaction = transaction4
                                            };
                                            reader3 = command85.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                num187 = System.Convert.ToDouble(reader3["Takhfif"]);
                                            }
                                            reader3.Close();
                                            double num188 = num187 + System.Convert.ToDouble(str47);
                                            double num189 = 0.0;
                                            reader3 = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                num189 = System.Convert.ToDouble(reader3["Mandeh"]);
                                            }
                                            reader3.Close();
                                            double num190 = (System.Convert.ToDouble(num189) - System.Convert.ToDouble(str51)) - System.Convert.ToDouble(str47);
                                            command52.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num190, "',Takhfif='", num188, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                            command52.Transaction = transaction4;
                                            command52.ExecuteNonQuery();
                                        }
                                        Class1.string_3 = "0";
                                        double num191 = 0.0;
                                        try
                                        {
                                            num191 = System.Convert.ToDouble(str51);
                                        }
                                        catch
                                        {
                                            num191 = 0.0;
                                        }
                                        transaction4.Commit();
                                        connection4.Close();
                                        if (num191 >= 0.0)
                                        {
                                            MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                        }
                                        else
                                        {
                                            MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                        }
                                        PersianCalendar calendar8 = new PersianCalendar();
                                        string str73 = "";
                                        string str74 = "";
                                        int num192 = calendar8.GetMonth(DateTime.Now);
                                        int num193 = calendar8.GetDayOfMonth(DateTime.Now);
                                        if (num192 < 10)
                                        {
                                            str73 = "0";
                                        }
                                        if (num193 < 10)
                                        {
                                            str74 = "0";
                                        }
                                        string str75 = string.Concat(new object[] { calendar8.GetYear(DateTime.Now), "/", str73, calendar8.GetMonth(DateTime.Now), "/", str74, calendar8.GetDayOfMonth(DateTime.Now) });
                                        string str76 = DateTime.Now.ToString("T");
                                        string str77 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str75 + "', N'" + str76 + "', N'" + str77 + "' )");
                                        base.Close();
                                    }
                                    else
                                    {
                                        int num194 = 0;
                                        try
                                        {
                                            num194 = System.Convert.ToInt32(this.string_2);
                                        }
                                        catch
                                        {
                                            num194 = 0;
                                        }
                                        if (num194 > 0)
                                        {
                                            bool flag6 = false;
                                            try
                                            {
                                                reader3 = new SqlCommand("SELECT Receipt FROM Check1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                                while (reader3.Read())
                                                {
                                                    flag6 = System.Convert.ToBoolean(reader3["Receipt"]);
                                                }
                                                reader3.Close();
                                            }
                                            catch
                                            {
                                                transaction4.Commit();
                                                connection4.Close();
                                                flag6 = true;
                                            }
                                            if (flag6)
                                            {
                                                transaction4.Commit();
                                                connection4.Close();
                                                MessageBox.Show("این چک توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                                                base.Close();
                                                return;
                                            }
                                        }
                                        if (this.rdb_forooshgah.Checked)
                                        {
                                            int num195 = 0;
                                            int num196 = 0;
                                            do
                                            {
                                                num195++;
                                                try
                                                {
                                                    double num197 = 0.0;
                                                    reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num197 = System.Convert.ToDouble(reader4["TMoney"]);
                                                    }
                                                    reader4.Close();
                                                    double num198 = num197 + System.Convert.ToDouble(str51);
                                                    command54.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num198), "'  WHERE ID= ", 1, " " });
                                                    command54.Transaction = transaction5;
                                                    command54.ExecuteNonQuery();
                                                    num196 = 1;
                                                }
                                                catch (Exception exception28)
                                                {
                                                    try
                                                    {
                                                        if (transaction5 != null)
                                                        {
                                                            transaction5.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection5.Close();
                                                    if (num195 > 5)
                                                    {
                                                        num196 = 1;
                                                        MessageBox.Show(exception28.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num196 == 0);
                                        }
                                        else if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            int num199 = 0;
                                            int num200 = 0;
                                            do
                                            {
                                                num199++;
                                                try
                                                {
                                                    double num201 = 0.0;
                                                    reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num201 = System.Convert.ToDouble(reader4["TMoney"]);
                                                    }
                                                    reader4.Close();
                                                    double num202 = num201 + System.Convert.ToDouble(str51);
                                                    command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num202) + "'  where ID= " + this.string_25 + " ";
                                                    command54.Transaction = transaction5;
                                                    command54.ExecuteNonQuery();
                                                    num200 = 1;
                                                }
                                                catch (Exception exception29)
                                                {
                                                    try
                                                    {
                                                        if (transaction5 != null)
                                                        {
                                                            transaction5.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection5.Close();
                                                    if (num199 > 5)
                                                    {
                                                        num200 = 1;
                                                        MessageBox.Show(exception29.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num200 == 0);
                                        }
                                        else
                                        {
                                            int num203 = 0;
                                            int num204 = 0;
                                            do
                                            {
                                                num203++;
                                                try
                                                {
                                                    double num205 = 0.0;
                                                    reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num205 = System.Convert.ToDouble(reader4["TMoney"]);
                                                    }
                                                    reader4.Close();
                                                    double num206 = num205 + System.Convert.ToDouble(str51);
                                                    command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num206) + "'  WHERE ID= " + this.string_6 + " ";
                                                    command54.Transaction = transaction5;
                                                    command54.ExecuteNonQuery();
                                                    num204 = 1;
                                                }
                                                catch (Exception exception30)
                                                {
                                                    try
                                                    {
                                                        if (transaction5 != null)
                                                        {
                                                            transaction5.Rollback();
                                                        }
                                                    }
                                                    catch
                                                    {
                                                    }
                                                    connection5.Close();
                                                    if (num203 > 5)
                                                    {
                                                        num204 = 1;
                                                        MessageBox.Show(exception30.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                    }
                                                }
                                            }
                                            while (num204 == 0);
                                        }
                                        double num207 = 0.0;
                                        int num208 = 0;
                                        reader4 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                        while (reader4.Read())
                                        {
                                            num208 = System.Convert.ToInt32(reader4[0]);
                                        }
                                        reader4.Close();
                                        if (this.rdb_Pozforooshgah.Checked)
                                        {
                                            if (num208 > 0)
                                            {
                                                string str78 = "";
                                                double num209 = 0.0;
                                                try
                                                {
                                                    reader4 = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        str78 = reader4[0].ToString();
                                                    }
                                                    reader4.Close();
                                                    reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str78 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                    while (reader4.Read())
                                                    {
                                                        num209 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                    }
                                                    reader4.Close();
                                                }
                                                catch
                                                {
                                                    num209 = 0.0;
                                                }
                                                num207 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num209);
                                            }
                                        }
                                        else if (num208 > 0)
                                        {
                                            string str79 = "";
                                            double num210 = 0.0;
                                            try
                                            {
                                                reader4 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    str79 = reader4[0].ToString();
                                                }
                                                reader4.Close();
                                                reader4 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str79 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    num210 = System.Convert.ToDouble(reader4["Mandeh_Final"]);
                                                }
                                                reader4.Close();
                                            }
                                            catch
                                            {
                                                num210 = 0.0;
                                            }
                                            num207 = (System.Convert.ToDouble(str51) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num210);
                                        }
                                        command54.CommandText = string.Concat(new object[] { 
                                            "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (N'", num121, "', N'", this.txt_Name.Text, "', '", str51, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str52, "', '", this.txt_For.Text, "', '", this.rdb_Pozforooshgah.Checked, "', N'", this.cmb_hesab.Text,
                                            "', '", 0, "', '", num207, "' )"
                                        });
                                        command54.Transaction = transaction5;
                                        command54.ExecuteNonQuery();
                                        transaction5.Commit();
                                        connection5.Close();
                                        if (num194 > 0)
                                        {
                                            command52.CommandText = string.Concat(new object[] { "update Check1 set Receipt='", 1, "',Receipt_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "'  WHERE ID = ", this.string_2 });
                                            command52.Transaction = transaction4;
                                            command52.ExecuteNonQuery();
                                        }
                                        Class1.string_11 = "1";
                                        if (this.string_7 == "OK")
                                        {
                                            double num211 = 0.0;
                                            SqlCommand command95 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) {
                                                Transaction = transaction4
                                            };
                                            reader3 = command95.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                num211 = System.Convert.ToDouble(reader3["Takhfif"]);
                                            }
                                            reader3.Close();
                                            double num212 = num211 + System.Convert.ToDouble(str47);
                                            double num213 = 0.0;
                                            reader3 = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                num213 = System.Convert.ToDouble(reader3["Mandeh"]);
                                            }
                                            reader3.Close();
                                            double num214 = (System.Convert.ToDouble(num213) - System.Convert.ToDouble(str51)) - System.Convert.ToDouble(str47);
                                            command52.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num214, "',Takhfif='", num212, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                            command52.Transaction = transaction4;
                                            command52.ExecuteNonQuery();
                                        }
                                        transaction4.Commit();
                                        connection4.Close();
                                        Class1.string_3 = "0";
                                        double num215 = 0.0;
                                        try
                                        {
                                            num215 = System.Convert.ToDouble(str51);
                                        }
                                        catch
                                        {
                                            num215 = 0.0;
                                        }
                                        if (num215 >= 0.0)
                                        {
                                            MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                                        }
                                        else
                                        {
                                            MessageBox.Show("وجه مورد نظر از صندوق کسر گردید");
                                        }
                                        PersianCalendar calendar9 = new PersianCalendar();
                                        string str80 = "";
                                        string str81 = "";
                                        int num216 = calendar9.GetMonth(DateTime.Now);
                                        int num217 = calendar9.GetDayOfMonth(DateTime.Now);
                                        if (num216 < 10)
                                        {
                                            str80 = "0";
                                        }
                                        if (num217 < 10)
                                        {
                                            str81 = "0";
                                        }
                                        string str82 = string.Concat(new object[] { calendar9.GetYear(DateTime.Now), "/", str80, calendar9.GetMonth(DateTime.Now), "/", str81, calendar9.GetDayOfMonth(DateTime.Now) });
                                        string str83 = DateTime.Now.ToString("T");
                                        string str84 = "ثبت دریافت وجه - " + this.txt_For.Text;
                                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str82 + "', N'" + str83 + "', N'" + str84 + "' )");
                                        base.Close();
                                    }
                                }
                                if ((str51 == "0") & this.chkbox_Bestankar.Checked)
                                {
                                    new Class13.Class14();
                                    if (this.rdb_forooshgah.Checked)
                                    {
                                        int num218 = 0;
                                        int num219 = 0;
                                        do
                                        {
                                            num218++;
                                            try
                                            {
                                                double num220 = 0.0;
                                                reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    num220 = System.Convert.ToDouble(reader4["TMoney"]);
                                                }
                                                reader4.Close();
                                                double num221 = num220 + System.Convert.ToDouble(str51);
                                                command54.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num221), "'  WHERE ID= ", 1, " " });
                                                command54.Transaction = transaction5;
                                                command54.ExecuteNonQuery();
                                                transaction5.Commit();
                                                num219 = 1;
                                                connection5.Close();
                                            }
                                            catch (Exception exception31)
                                            {
                                                try
                                                {
                                                    if (transaction5 != null)
                                                    {
                                                        transaction5.Rollback();
                                                    }
                                                }
                                                catch
                                                {
                                                }
                                                connection5.Close();
                                                if (num218 > 5)
                                                {
                                                    num219 = 1;
                                                    MessageBox.Show(exception31.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                }
                                            }
                                        }
                                        while (num219 == 0);
                                    }
                                    else if (this.rdb_Pozforooshgah.Checked)
                                    {
                                        int num222 = 0;
                                        int num223 = 0;
                                        do
                                        {
                                            num222++;
                                            try
                                            {
                                                double num224 = 0.0;
                                                reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_25 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    num224 = System.Convert.ToDouble(reader4["TMoney"]);
                                                }
                                                reader4.Close();
                                                double num225 = num224 + System.Convert.ToDouble(str51);
                                                command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num225) + "'  where ID= " + this.string_25 + " ";
                                                command54.Transaction = transaction5;
                                                command54.ExecuteNonQuery();
                                                transaction5.Commit();
                                                num223 = 1;
                                                connection5.Close();
                                            }
                                            catch (Exception exception32)
                                            {
                                                try
                                                {
                                                    if (transaction5 != null)
                                                    {
                                                        transaction5.Rollback();
                                                    }
                                                }
                                                catch
                                                {
                                                }
                                                connection5.Close();
                                                if (num222 > 5)
                                                {
                                                    num223 = 1;
                                                    MessageBox.Show(exception32.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                }
                                            }
                                        }
                                        while (num223 == 0);
                                    }
                                    else
                                    {
                                        int num226 = 0;
                                        int num227 = 0;
                                        do
                                        {
                                            num226++;
                                            try
                                            {
                                                double num228 = 0.0;
                                                reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_6 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    num228 = System.Convert.ToDouble(reader4["TMoney"]);
                                                }
                                                reader4.Close();
                                                double num229 = (num228 + System.Convert.ToDouble(str51)) + this.double_1;
                                                command54.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num229) + "'  WHERE ID= " + this.string_6 + " ";
                                                command54.Transaction = transaction5;
                                                command54.ExecuteNonQuery();
                                                reader4 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection5) { Transaction = transaction5 }.ExecuteReader();
                                                while (reader4.Read())
                                                {
                                                    num228 = System.Convert.ToDouble(reader4["TMoney"]);
                                                }
                                                reader4.Close();
                                                double num230 = (num228 + System.Convert.ToDouble(str51)) - this.double_1;
                                                command54.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", System.Convert.ToString(num230), "'  WHERE ID= ", 1, " " });
                                                command54.Transaction = transaction5;
                                                command54.ExecuteNonQuery();
                                                transaction5.Commit();
                                                num227 = 1;
                                                connection5.Close();
                                            }
                                            catch (Exception exception33)
                                            {
                                                try
                                                {
                                                    if (transaction5 != null)
                                                    {
                                                        transaction5.Rollback();
                                                    }
                                                }
                                                catch
                                                {
                                                }
                                                connection5.Close();
                                                if (num226 > 5)
                                                {
                                                    num227 = 1;
                                                    MessageBox.Show(exception33.Message + "وجه موردنظر به صندوق اضافه نگردید.لطفا وجه موردنظر را به صورت دستی به صندوق فروشگاه اضافه نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                                }
                                            }
                                        }
                                        while (num227 == 0);
                                    }
                                    if (this.string_7 == "OK")
                                    {
                                        double num231 = 0.0;
                                        SqlCommand command100 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) {
                                            Transaction = transaction4
                                        };
                                        reader3 = command100.ExecuteReader();
                                        while (reader3.Read())
                                        {
                                            num231 = System.Convert.ToDouble(reader3["Takhfif"]);
                                        }
                                        reader3.Close();
                                        double num232 = num231 + System.Convert.ToDouble(str47);
                                        double num233 = 0.0;
                                        reader3 = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                        while (reader3.Read())
                                        {
                                            num233 = System.Convert.ToDouble(reader3["Mandeh"]);
                                        }
                                        reader3.Close();
                                        double num234 = (System.Convert.ToDouble(num233) - System.Convert.ToDouble(str51)) - System.Convert.ToDouble(str47);
                                        command52.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num234, "',Takhfif='", num232, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                        command52.Transaction = transaction4;
                                        command52.ExecuteNonQuery();
                                        transaction4.Commit();
                                        connection4.Close();
                                    }
                                    Class1.string_3 = "0";
                                    base.Close();
                                }
                                else if ((str51 == "0") & !this.chkbox_Bestankar.Checked)
                                {
                                    new Class13.Class14();
                                    try
                                    {
                                        if (this.string_7 == "OK")
                                        {
                                            double num235 = 0.0;
                                            SqlCommand command101 = new SqlCommand("SELECT Takhfif FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) {
                                                Transaction = transaction4
                                            };
                                            reader3 = command101.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                num235 = System.Convert.ToDouble(reader3["Takhfif"]);
                                            }
                                            reader3.Close();
                                            double num236 = num235 + System.Convert.ToDouble(str47);
                                            double num237 = 0.0;
                                            reader3 = new SqlCommand("SELECT Mandeh FROM Orders WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_14 + " ", connection4) { Transaction = transaction4 }.ExecuteReader();
                                            while (reader3.Read())
                                            {
                                                num237 = System.Convert.ToDouble(reader3["Mandeh"]);
                                            }
                                            reader3.Close();
                                            double num238 = (System.Convert.ToDouble(num237) - System.Convert.ToDouble(str51)) - System.Convert.ToDouble(str47);
                                            command52.CommandText = string.Concat(new object[] { "update Orders set Mandeh='", num238, "',Takhfif='", num236, "',Delivered_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Delivered='", 1, "'  WHERE ID = ", this.string_14 });
                                            command52.Transaction = transaction4;
                                            command52.ExecuteNonQuery();
                                            transaction4.Commit();
                                            connection4.Close();
                                        }
                                    }
                                    catch
                                    {
                                        transaction4.Commit();
                                        connection4.Close();
                                    }
                                    Class1.string_3 = "0";
                                    base.Close();
                                }
                                base.Close();
                            }
                            catch (Exception exception34)
                            {
                                transaction4.Commit();
                                connection4.Close();
                                MessageBox.Show(exception34.Message + "ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                            connection4.Close();
                        }
                        connection4.Close();
                    }
                    connection4.Close();
                }
                connection4.Close();
                if (this.string_1 == "balehfaktor")
                {
                    try
                    {
                        this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                        string text = this.txt_CtmID.Text;
                        string str86 = this.string_14;
                        this.string_22 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                        SqlConnection connection6 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from Shop where ID = 1",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection6.Open();
                        adapter.Fill(dataTable);
                        connection6.Close();
                        SqlCommand command103 = new SqlCommand {
                            CommandText = "select * from Customers where ID Like '" + text + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command103);
                        DataTable table2 = new DataTable();
                        connection6.Open();
                        adapter2.Fill(table2);
                        connection6.Close();
                        SqlCommand command104 = new SqlCommand {
                            CommandText = "select * from Orders where ID Like '" + str86 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command104);
                        DataTable table3 = new DataTable();
                        connection6.Open();
                        adapter3.Fill(table3);
                        connection6.Close();
                        SqlCommand command105 = new SqlCommand {
                            CommandText = "select * from ResidText where ID = 1 ",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command105);
                        DataTable table4 = new DataTable();
                        connection6.Open();
                        adapter4.Fill(table4);
                        connection6.Close();
                        SqlCommand command106 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_22 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter5 = new SqlDataAdapter(command106);
                        DataTable table5 = new DataTable();
                        connection6.Open();
                        adapter5.Fill(table5);
                        connection6.Close();
                        SqlCommand command107 = new SqlCommand {
                            CommandText = "select * from Monitor where id_order = '" + str86 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter6 = new SqlDataAdapter(command107);
                        DataTable table6 = new DataTable();
                        connection6.Open();
                        adapter6.Fill(table6);
                        connection6.Close();
                        SqlCommand command108 = new SqlCommand {
                            CommandText = "select * from Khadamat where id_order = '" + str86 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection6
                        };
                        SqlDataAdapter adapter7 = new SqlDataAdapter(command108);
                        DataTable table7 = new DataTable();
                        connection6.Open();
                        adapter7.Fill(table7);
                        connection6.Close();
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
                        string str87 = this.class2_0.method_5("SELECT TotalCost FROM Orders where ID = '" + str86 + "'");
                        string str88 = this.class2_0.method_5("SELECT Takhfif FROM Orders where ID = '" + str86 + "'");
                        string str89 = this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID = '" + str86 + "'");
                        double num239 = System.Convert.ToDouble(str87) - System.Convert.ToDouble(str88);
                        double num240 = num239 - System.Convert.ToDouble(str89);
                        string str90 = this.c15d(num239.ToString()) + " ریال";
                        string str91 = this.c15d(num240.ToString()) + " ریال";
                        string str92 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str92
                        };
                        if (this.rdb_A4Rasmi.Checked)
                        {
                            this.stiReport_4.Dispose();
                            this.stiReport_4.Load(Application.StartupPath + @"\TestRprfak.mrt");
                            (this.stiReport_4.GetComponentByName("Text32") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                            (this.stiReport_4.GetComponentByName("Text35") as StiText).Text = str90;
                            (this.stiReport_4.GetComponentByName("Text55") as StiText).Text = str91;
                            this.stiReport_4.RegData(this.databaseDataSet_0.Shop);
                            this.stiReport_4.Print(false, printerSettings);
                        }
                        if (this.rdb_A6.Checked)
                        {
                            this.stiReport_5.Dispose();
                            this.stiReport_5.Load(Application.StartupPath + @"\Rpfaktora6.mrt");
                            (this.stiReport_5.GetComponentByName("Text32") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                            this.stiReport_5.RegData(this.databaseDataSet_0.Shop);
                            this.stiReport_5.Print(false, printerSettings);
                        }
                        if (this.rdb_A5.Checked)
                        {
                            this.stiReport_4.Dispose();
                            this.stiReport_4.Load(Application.StartupPath + @"\Repairfak.mrt");
                            (this.stiReport_4.GetComponentByName("Text32") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                            this.stiReport_4.RegData(this.databaseDataSet_0.Shop);
                            this.stiReport_4.Print(false, printerSettings);
                        }
                    }
                    catch (Exception exception35)
                    {
                        MessageBox.Show(exception35.Message + "  -- خطای غیر منتظره در چاپ فاکتور");
                    }
                }
                base.Close();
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

        private void chk_chapfaktor_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chk_chapfaktor.Checked)
            {
                this.rdb_A5.Enabled = true;
                this.rdb_A6.Enabled = true;
                this.rdb_A4Rasmi.Enabled = true;
            }
            else
            {
                this.rdb_A5.Enabled = false;
                this.rdb_A6.Enabled = false;
                this.rdb_A4Rasmi.Enabled = false;
            }
        }

        private void chk_Check_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chk_Check.Checked)
            {
                this.txt_Checkamount.Enabled = false;
                this.txt_Checkamount.Text = "0";
                if (this.txt_Checkamount.Text != "")
                {
                    this.string_21 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_21);
                    double num3 = System.Convert.ToDouble(this.string_20) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.chkbox_Bedehkar.Enabled = true;
                this.btn_Check.Enabled = false;
                this.btn_Sabt.Enabled = true;
                if (!this.chkbox_Bedehkar.Checked && !this.chkbox_takhfif.Checked)
                {
                    this.txt_Cost.Text = this.string_18;
                }
                if (this.chkbox_takhfif.Checked)
                {
                    this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num4 = System.Convert.ToDouble(this.string_23);
                    double num6 = System.Convert.ToDouble(this.string_18) - num4;
                    this.txt_Cost.Text = System.Convert.ToString(num6);
                }
            }
            if (this.chk_Check.Checked)
            {
                this.txt_Checkamount.Enabled = true;
                this.chkbox_Bedehkar.Enabled = false;
                this.btn_Sabt.Enabled = false;
            }
            this.string_20 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
        }

        private void chkbox_Bedehkar_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chkbox_Bedehkar.Checked)
            {
                this.txt_Bedehkar.Enabled = false;
                this.txt_Bedehkar.Text = "0";
                if (this.txt_Bedehkar.Text != "")
                {
                    this.string_19 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_19);
                    double num3 = System.Convert.ToDouble(this.string_20) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                if (!this.chkbox_takhfif.Checked && !this.chk_Check.Checked)
                {
                    this.txt_Cost.Text = this.string_18;
                }
                if (this.chkbox_takhfif.Checked)
                {
                    this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num4 = System.Convert.ToDouble(this.string_23);
                    double num6 = System.Convert.ToDouble(this.string_18) - num4;
                    this.txt_Cost.Text = System.Convert.ToString(num6);
                }
                this.chk_Check.Enabled = true;
            }
            if (this.chkbox_Bedehkar.Checked)
            {
                this.txt_Bedehkar.Enabled = true;
                this.chk_Check.Enabled = false;
            }
            this.string_20 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
        }

        private void chkbox_Bedehkar_Enter(object sender, EventArgs e)
        {
        }

        private void chkbox_Bestankar_CheckedChanged(object sender, EventArgs e)
        {
            if (this.double_1 > 0.0)
            {
                if (this.chkbox_Bestankar.Checked)
                {
                    double num = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) - this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num);
                }
                if (!this.chkbox_Bestankar.Checked)
                {
                    double num2 = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) + this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num2);
                }
            }
            if (this.double_1 < 0.0)
            {
                if (this.chkbox_Bestankar.Checked)
                {
                    double num3 = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) - this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                if (!this.chkbox_Bestankar.Checked)
                {
                    double num4 = System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) + this.double_1;
                    this.txt_Cost.Text = System.Convert.ToString(num4);
                }
            }
        }

        private void chkbox_takhfif_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.chkbox_takhfif.Checked)
            {
                this.txt_Takhfif.Text = "0";
                if (this.txt_Takhfif.Text != "")
                {
                    this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_23);
                    double num3 = System.Convert.ToDouble(this.string_20) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                if (!this.chkbox_Bedehkar.Checked && !this.chk_Check.Checked)
                {
                    this.txt_Cost.Text = this.string_18;
                }
                if (this.chkbox_Bedehkar.Checked)
                {
                    this.string_19 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num4 = System.Convert.ToDouble(this.string_19);
                    double num6 = System.Convert.ToDouble(this.string_18) - num4;
                    this.txt_Cost.Text = System.Convert.ToString(num6);
                }
                if (this.chk_Check.Checked)
                {
                    this.string_21 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num7 = System.Convert.ToDouble(this.string_21);
                    double num9 = System.Convert.ToDouble(this.string_18) - num7;
                    this.txt_Cost.Text = System.Convert.ToString(num9);
                }
                this.txt_Takhfif.Enabled = false;
            }
            if (this.chkbox_takhfif.Checked)
            {
                this.txt_Takhfif.Enabled = true;
                this.string_20 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
            }
        }

        private void cmb_hesab_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_hesab.Text != "")
            {
                this.string_25 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_hesab.Text + "'").ToString();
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

        private void EcYrrAqlxjC(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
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

        private void Frm_SbtDCash_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_SbtDCash_Load(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                    this.txt_Takhfif.MaxLength = 0x13;
                    this.txt_Bedehkar.MaxLength = 0x13;
                    this.txt_Checkamount.MaxLength = 0x13;
                    if ((this.guarantee_name == "") | (this.guarantee_name == null))
                    {
                        this.guarantee_name = "n";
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
                    this.txt_Date.Text = str3;
                    this.string_20 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                    double num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= " + 1 + " "));
                    this.txt_MCash.Text = System.Convert.ToString(num3);
                    this.label6.Text = "موجودی صندوق شماره " + 1 + ":";
                    this.lbl_rprman.Text = "(صندوق فروشگاه)";
                    if (this.double_1 > 0.0)
                    {
                        string str4 = System.Convert.ToString(this.double_1);
                        if (str4 != string.Empty)
                        {
                            str4 = string.Format("{0:N0}", double.Parse(str4.Replace(",", "")));
                        }
                        this.lblbestankar.Text = "مشتری مبلغ " + str4 + "ریال بیعانه بابت این سفارش پرداخت کرده است.این مبلغ به صورت خودکار از هزینه کل تعمیر کسر گردیده است.";
                        this.chkbox_Bestankar.Checked = true;
                        this.lblbestankar.Visible = true;
                        this.string_20 = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                    }
                    if (this.string_0 == "dis")
                    {
                        this.btn_Enseraf.Enabled = false;
                    }
                    if (this.string_0 == "disall")
                    {
                        this.btn_Enseraf.Enabled = false;
                        this.chkbox_Bedehkar.Enabled = false;
                        this.chk_Check.Enabled = false;
                    }
                    if (this.string_9 == "1")
                    {
                        this.btn_Enseraf.Enabled = false;
                    }
                    if (this.string_11 == "1")
                    {
                        this.btn_Enseraf.Enabled = false;
                    }
                    this.string_18 = this.string_20;
                    if (this.lbl_rprman.Text == "(صندوق فروشگاه)")
                    {
                        this.rdb_forooshgah.Checked = true;
                        this.rdb_tamirkar.Enabled = false;
                    }
                    if (this.bool_0)
                    {
                        this.rdb_forooshgah.Enabled = false;
                        this.rdb_tamirkar.Enabled = false;
                    }
                    if ((this.string_4 == "1") | (this.string_4 == "02"))
                    {
                        this.chkbox_takhfif.Enabled = false;
                    }
                }
                catch
                {
                    MessageBox.Show("برنامه قادر به آماده سازی صحیح فرم دریافت وجه نقد نیست");
                }
                if (this.string_1 == "balehfaktor")
                {
                    this.chk_chapfaktor.Visible = true;
                    this.rdb_A5.Visible = true;
                    this.rdb_A6.Visible = true;
                    this.rdb_A4Rasmi.Visible = true;
                    try
                    {
                        string str5 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                        if (str5.Contains("A5"))
                        {
                            this.rdb_A5.Checked = true;
                        }
                        if (str5 == "A6")
                        {
                            this.rdb_A6.Checked = true;
                        }
                        goto Label_045D;
                    }
                    catch
                    {
                        goto Label_045D;
                    }
                }
                this.chk_chapfaktor.Visible = false;
                this.rdb_A5.Visible = false;
                this.rdb_A6.Visible = false;
                this.rdb_A4Rasmi.Visible = false;
            Label_045D:
                if (this.txt_Cost.Text.Contains("-"))
                {
                    this.rdb_Pozforooshgah.Enabled = false;
                }
                if ((this.guarantee_name.Length > 2) & !this.txt_Cost.Text.Contains("---"))
                {
                    this.sbt_guarantee.Enabled = true;
                    this.label7.Text = this.guarantee_name;
                    this.label7.Visible = true;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtDCash));
            this.label1 = new Label();
            this.label2 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.txt_For = new System.Windows.Forms.TextBox();
            this.groupBox1 = new GroupBox();
            this.label7 = new Label();
            this.sbt_guarantee = new CheckBox();
            this.txt_Date = new DateTimeSelector();
            this.chkbox_takhfif = new CheckBox();
            this.txt_Takhfif = new System.Windows.Forms.TextBox();
            this.btn_Check = new RadButton();
            this.txt_Checkamount = new System.Windows.Forms.TextBox();
            this.chk_Check = new CheckBox();
            this.txt_Bedehkar = new System.Windows.Forms.TextBox();
            this.chkbox_Bedehkar = new CheckBox();
            this.txt_Cost = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.chkbox_Bestankar = new CheckBox();
            this.groupBox3 = new GroupBox();
            this.checkBox1 = new CheckBox();
            this.lblbestankar = new Label();
            this.txt_MCash = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.lbl_rprman = new Label();
            this.rdb_tamirkar = new RadioButton();
            this.rdb_forooshgah = new RadioButton();
            this.groupBox2 = new GroupBox();
            this.cmb_hesab = new ComboBox();
            this.rdb_Pozforooshgah = new RadioButton();
            this.checkBox4 = new CheckBox();
            this.radButton1 = new RadButton();
            this.stiReport_0 = new StiReport();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox1_1 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_1 = new StiReport();
            this.stiReport_2 = new StiReport();
            this.textBox1_2 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_3 = new StiReport();
            this.textBox1_3 = new StiReportDataSource("textBox1", this.textBox1);
            this.stiReport_4 = new StiReport();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.n_hesabdataDataSet_0 = new TakHesab.n_hesabdataDataSet();
            this.n_hesabdataDataSet = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_5 = new StiReport();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.chk_chapfaktor = new CheckBox();
            this.rdb_A6 = new RadioButton();
            this.rdb_A5 = new RadioButton();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.rdb_A4Rasmi = new RadioButton();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.khadamatTableAdapter_0 = new khadamatTableAdapter();
            this.groupBox1.SuspendLayout();
            this.btn_Check.BeginInit();
            this.groupBox3.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.groupBox2.SuspendLayout();
            this.radButton1.BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            base.SuspendLayout();
            this.label1.Location = new Point(0x1ec, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x3f, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "کد مشتری:";
            this.label2.Location = new Point(300, 20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x42, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "نام مشتری:";
            this.label4.Location = new Point(0x85, 20);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x27, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاریخ:";
            this.label5.Location = new Point(300, 0x3b);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x23, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "بابت:";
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
            this.txt_For.Location = new Point(6, 0x35);
            this.txt_For.Multiline = true;
            this.txt_For.Name = "txt_For";
            this.txt_For.ReadOnly = true;
            this.txt_For.Size = new Size(0x123, 70);
            this.txt_For.TabIndex = 9;
            this.txt_For.TabStop = false;
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.sbt_guarantee);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.chkbox_takhfif);
            this.groupBox1.Controls.Add(this.txt_Takhfif);
            this.groupBox1.Controls.Add(this.btn_Check);
            this.groupBox1.Controls.Add(this.txt_Checkamount);
            this.groupBox1.Controls.Add(this.chk_Check);
            this.groupBox1.Controls.Add(this.txt_Bedehkar);
            this.groupBox1.Controls.Add(this.chkbox_Bedehkar);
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
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(620, 0xfc);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.label7.ForeColor = Color.Red;
            this.label7.Location = new Point(0x133, 0xd6);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x101, 0x15);
            this.label7.TabIndex = 0x33;
            this.label7.Text = ".";
            this.label7.Visible = false;
            this.sbt_guarantee.AutoSize = true;
            this.sbt_guarantee.Enabled = false;
            this.sbt_guarantee.Location = new Point(0x174, 0xbf);
            this.sbt_guarantee.Name = "sbt_guarantee";
            this.sbt_guarantee.Size = new Size(0xd5, 0x19);
            this.sbt_guarantee.TabIndex = 50;
            this.sbt_guarantee.Text = "ثبت بدهکاری به حساب شرکت گارانتی";
            this.sbt_guarantee.UseVisualStyleBackColor = true;
            this.sbt_guarantee.CheckedChanged += new EventHandler(this.sbt_guarantee_CheckedChanged);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(7, 0x11);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x7c, 0x1d);
            this.txt_Date.TabIndex = 0x31;
            this.txt_Date.UsePersianFormat = true;
            this.chkbox_takhfif.AutoSize = true;
            this.chkbox_takhfif.Location = new Point(500, 0x59);
            this.chkbox_takhfif.Name = "chkbox_takhfif";
            this.chkbox_takhfif.Size = new Size(0x55, 0x19);
            this.chkbox_takhfif.TabIndex = 0x12;
            this.chkbox_takhfif.Text = "ثبت تخفیف";
            this.chkbox_takhfif.UseVisualStyleBackColor = true;
            this.chkbox_takhfif.CheckedChanged += new EventHandler(this.chkbox_takhfif_CheckedChanged);
            this.txt_Takhfif.Enabled = false;
            this.txt_Takhfif.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Takhfif.Location = new Point(0x174, 0x55);
            this.txt_Takhfif.Name = "txt_Takhfif";
            this.txt_Takhfif.RightToLeft = RightToLeft.No;
            this.txt_Takhfif.Size = new Size(0x73, 30);
            this.txt_Takhfif.TabIndex = 0x11;
            this.txt_Takhfif.Tag = "";
            this.txt_Takhfif.Text = "0";
            this.txt_Takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_Takhfif.TextChanged += new EventHandler(this.txt_Takhfif_TextChanged);
            this.txt_Takhfif.Enter += new EventHandler(this.txt_Takhfif_Enter);
            this.txt_Takhfif.KeyDown += new KeyEventHandler(this.txt_Takhfif_KeyDown);
            this.txt_Takhfif.KeyPress += new KeyPressEventHandler(this.txt_Takhfif_KeyPress);
            this.txt_Takhfif.KeyUp += new KeyEventHandler(this.txt_Takhfif_KeyUp);
            this.btn_Check.Cursor = Cursors.Hand;
            this.btn_Check.Enabled = false;
            this.btn_Check.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Check.Location = new Point(300, 0x99);
            this.btn_Check.Name = "btn_Check";
            this.btn_Check.Size = new Size(0x42, 0x1d);
            this.btn_Check.TabIndex = 0x10;
            this.btn_Check.Text = "ثبت چک";
            this.btn_Check.Click += new EventHandler(this.btn_Check_Click);
            this.txt_Checkamount.Enabled = false;
            this.txt_Checkamount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Checkamount.Location = new Point(0x174, 0x99);
            this.txt_Checkamount.Name = "txt_Checkamount";
            this.txt_Checkamount.RightToLeft = RightToLeft.No;
            this.txt_Checkamount.Size = new Size(0x73, 30);
            this.txt_Checkamount.TabIndex = 15;
            this.txt_Checkamount.Tag = "";
            this.txt_Checkamount.Text = "0";
            this.txt_Checkamount.TextAlign = HorizontalAlignment.Center;
            this.txt_Checkamount.TextChanged += new EventHandler(this.txt_Checkamount_TextChanged);
            this.txt_Checkamount.Enter += new EventHandler(this.txt_Checkamount_Enter);
            this.txt_Checkamount.KeyPress += new KeyPressEventHandler(this.EcYrrAqlxjC);
            this.txt_Checkamount.KeyUp += new KeyEventHandler(this.txt_Checkamount_KeyUp);
            this.txt_Checkamount.MouseEnter += new EventHandler(this.txt_Checkamount_MouseEnter);
            this.chk_Check.AutoSize = true;
            this.chk_Check.Location = new Point(0x201, 0x9c);
            this.chk_Check.Name = "chk_Check";
            this.chk_Check.Size = new Size(0x48, 0x19);
            this.chk_Check.TabIndex = 14;
            this.chk_Check.Text = "ثبت چک";
            this.chk_Check.UseVisualStyleBackColor = true;
            this.chk_Check.CheckedChanged += new EventHandler(this.chk_Check_CheckedChanged);
            this.txt_Bedehkar.Enabled = false;
            this.txt_Bedehkar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Bedehkar.Location = new Point(0x174, 0x77);
            this.txt_Bedehkar.Name = "txt_Bedehkar";
            this.txt_Bedehkar.RightToLeft = RightToLeft.No;
            this.txt_Bedehkar.Size = new Size(0x73, 30);
            this.txt_Bedehkar.TabIndex = 3;
            this.txt_Bedehkar.Tag = "";
            this.txt_Bedehkar.Text = "0";
            this.txt_Bedehkar.TextAlign = HorizontalAlignment.Center;
            this.txt_Bedehkar.TextChanged += new EventHandler(this.txt_Bedehkar_TextChanged);
            this.txt_Bedehkar.Enter += new EventHandler(this.txt_Bedehkar_Enter);
            this.txt_Bedehkar.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.txt_Bedehkar.KeyUp += new KeyEventHandler(this.txt_Bedehkar_KeyUp);
            this.txt_Bedehkar.MouseEnter += new EventHandler(this.txt_Bedehkar_MouseEnter);
            this.chkbox_Bedehkar.AutoSize = true;
            this.chkbox_Bedehkar.Location = new Point(0x1eb, 0x7a);
            this.chkbox_Bedehkar.Name = "chkbox_Bedehkar";
            this.chkbox_Bedehkar.Size = new Size(0x5e, 0x19);
            this.chkbox_Bedehkar.TabIndex = 2;
            this.chkbox_Bedehkar.Text = "ثبت بدهکاری";
            this.chkbox_Bedehkar.UseVisualStyleBackColor = true;
            this.chkbox_Bedehkar.CheckedChanged += new EventHandler(this.chkbox_Bedehkar_CheckedChanged);
            this.chkbox_Bedehkar.Enter += new EventHandler(this.chkbox_Bedehkar_Enter);
            this.txt_Cost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cost.Location = new Point(0x174, 0x33);
            this.txt_Cost.Name = "txt_Cost";
            this.txt_Cost.ReadOnly = true;
            this.txt_Cost.RightToLeft = RightToLeft.No;
            this.txt_Cost.Size = new Size(0x73, 30);
            this.txt_Cost.TabIndex = 1;
            this.txt_Cost.TextAlign = HorizontalAlignment.Right;
            this.txt_Cost.TextChanged += new EventHandler(this.txt_Cost_TextChanged);
            this.txt_Cost.KeyPress += new KeyPressEventHandler(this.txt_Cost_KeyPress);
            this.label3.Location = new Point(0x1ec, 0x35);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x79, 0x15);
            this.label3.TabIndex = 12;
            this.label3.Text = "مبلغ دریافتی از مشتری:";
            this.chkbox_Bestankar.AutoSize = true;
            this.chkbox_Bestankar.Location = new Point(0x31, 0x11c);
            this.chkbox_Bestankar.Name = "chkbox_Bestankar";
            this.chkbox_Bestankar.Size = new Size(0xc5, 0x19);
            this.chkbox_Bestankar.TabIndex = 4;
            this.chkbox_Bestankar.TabStop = false;
            this.chkbox_Bestankar.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.chkbox_Bestankar.UseVisualStyleBackColor = true;
            this.chkbox_Bestankar.Visible = false;
            this.chkbox_Bestankar.CheckedChanged += new EventHandler(this.chkbox_Bestankar_CheckedChanged);
            this.groupBox3.Controls.Add(this.checkBox1);
            this.groupBox3.Controls.Add(this.lblbestankar);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(6, 0x76);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x123, 0x81);
            this.groupBox3.TabIndex = 0x1c;
            this.groupBox3.TabStop = false;
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new Point(0x31, 0x11c);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new Size(0xc5, 0x19);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.TabStop = false;
            this.checkBox1.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            this.lblbestankar.Font = new Font("B Mitra", 9.7f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lblbestankar.ForeColor = Color.MediumBlue;
            this.lblbestankar.Location = new Point(6, 15);
            this.lblbestankar.Name = "lblbestankar";
            this.lblbestankar.Size = new Size(0x117, 0x6c);
            this.lblbestankar.TabIndex = 10;
            this.lblbestankar.TextAlign = ContentAlignment.TopCenter;
            this.lblbestankar.Visible = false;
            this.txt_MCash.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MCash.Location = new Point(12, 0x10);
            this.txt_MCash.Name = "txt_MCash";
            this.txt_MCash.ReadOnly = true;
            this.txt_MCash.RightToLeft = RightToLeft.No;
            this.txt_MCash.Size = new Size(0x73, 0x1c);
            this.txt_MCash.TabIndex = 11;
            this.txt_MCash.TabStop = false;
            this.txt_MCash.TextAlign = HorizontalAlignment.Center;
            this.txt_MCash.TextChanged += new EventHandler(this.txt_MCash_TextChanged);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x83, 0x12);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x8a, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "موجودی صندوق شماره 1:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x16e, 0x195);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x5c, 0x1d);
            this.btn_Sabt.TabIndex = 0x11;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xad, 0x195);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4a, 0x1d);
            this.btn_Enseraf.TabIndex = 20;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.lbl_rprman.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_rprman.ForeColor = Color.Blue;
            this.lbl_rprman.Location = new Point(7, 0x30);
            this.lbl_rprman.Name = "lbl_rprman";
            this.lbl_rprman.Size = new Size(0x80, 0x15);
            this.lbl_rprman.TabIndex = 0x19;
            this.lbl_rprman.TextAlign = ContentAlignment.TopCenter;
            this.rdb_tamirkar.AutoSize = true;
            this.rdb_tamirkar.Enabled = false;
            this.rdb_tamirkar.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_tamirkar.Location = new Point(0x18e, 20);
            this.rdb_tamirkar.Name = "rdb_tamirkar";
            this.rdb_tamirkar.Size = new Size(0xd4, 0x18);
            this.rdb_tamirkar.TabIndex = 0x1a;
            this.rdb_tamirkar.Text = "واریز مبلغ دریافتی به صندوق تعمیرکار";
            this.rdb_tamirkar.UseVisualStyleBackColor = true;
            this.rdb_forooshgah.AutoSize = true;
            this.rdb_forooshgah.Checked = true;
            this.rdb_forooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_forooshgah.Location = new Point(0x16f, 0x34);
            this.rdb_forooshgah.Name = "rdb_forooshgah";
            this.rdb_forooshgah.Size = new Size(0xf3, 0x18);
            this.rdb_forooshgah.TabIndex = 0x1b;
            this.rdb_forooshgah.TabStop = true;
            this.rdb_forooshgah.Text = "واریز مبلغ دریافتی به صندوق اصلی فروشگاه";
            this.rdb_forooshgah.UseVisualStyleBackColor = true;
            this.groupBox2.Controls.Add(this.cmb_hesab);
            this.groupBox2.Controls.Add(this.rdb_Pozforooshgah);
            this.groupBox2.Controls.Add(this.rdb_forooshgah);
            this.groupBox2.Controls.Add(this.checkBox4);
            this.groupBox2.Controls.Add(this.rdb_tamirkar);
            this.groupBox2.Controls.Add(this.txt_MCash);
            this.groupBox2.Controls.Add(this.lbl_rprman);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(5, 250);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(620, 0x72);
            this.groupBox2.TabIndex = 0x13;
            this.groupBox2.TabStop = false;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(12, 0x52);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x126, 0x1a);
            this.cmb_hesab.TabIndex = 0x33;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.cmb_hesab_SelectedIndexChanged);
            this.rdb_Pozforooshgah.AutoSize = true;
            this.rdb_Pozforooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_Pozforooshgah.Location = new Point(0x133, 0x52);
            this.rdb_Pozforooshgah.Name = "rdb_Pozforooshgah";
            this.rdb_Pozforooshgah.Size = new Size(0x12f, 0x18);
            this.rdb_Pozforooshgah.TabIndex = 0x34;
            this.rdb_Pozforooshgah.Text = "دریافت وجه از طریق دستگاه کارت خوان(واریز به حساب)";
            this.rdb_Pozforooshgah.UseVisualStyleBackColor = true;
            this.rdb_Pozforooshgah.CheckedChanged += new EventHandler(this.rdb_Pozforooshgah_CheckedChanged);
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new Point(0x31, 0x11c);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new Size(0xc5, 0x19);
            this.checkBox4.TabIndex = 4;
            this.checkBox4.TabStop = false;
            this.checkBox4.Text = "وصول بدهکاری/ بستانکاری مشتری";
            this.checkBox4.UseVisualStyleBackColor = true;
            this.checkBox4.Visible = false;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0xfd, 0x195);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x6b, 0x1d);
            this.radButton1.TabIndex = 0x13;
            this.radButton1.Text = "صدور فیش";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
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
            this.textBox1.Location = new Point(0x278, 0x14f);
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
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.textBox1_2);
            this.stiReport_2.ReportGuid = "aa6b11f1e6584a6d98e0f7fd19e8d7ed";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.textBox1_2.Item = this.textBox1;
            this.textBox1_2.Name = "textBox1";
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportDataSources.Add(this.textBox1_3);
            this.stiReport_3.ReportGuid = "de06ced0a4214e6aa1c4f1f05ba771da";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.textBox1_3.Item = this.textBox1;
            this.textBox1_3.Name = "textBox1";
            this.stiReport_4.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_4.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_4.ReportAlias = "Report";
            this.stiReport_4.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_4.ReportDataSources.Add(this.n_hesabdataDataSet);
            this.stiReport_4.ReportGuid = "acad5576c52b41e39d9cb38d890945fe";
            this.stiReport_4.ReportName = "Report";
            this.stiReport_4.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_4.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_4.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_4.UseProgressInThread = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.n_hesabdataDataSet.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet.Name = "n_hesabdataDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.stiReport_5.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_5.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_5.ReportAlias = "Report";
            this.stiReport_5.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_5.ReportGuid = "f4424599698e41d385efcc1ad8a2d0c8";
            this.stiReport_5.ReportName = "Report";
            this.stiReport_5.ReportSource = manager.GetString("stiReport6.ReportSource");
            this.stiReport_5.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_5.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_5.UseProgressInThread = false;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.chk_chapfaktor.AutoSize = true;
            this.chk_chapfaktor.Location = new Point(0x1d4, 0x175);
            this.chk_chapfaktor.Name = "chk_chapfaktor";
            this.chk_chapfaktor.Size = new Size(150, 0x11);
            this.chk_chapfaktor.TabIndex = 50;
            this.chk_chapfaktor.Text = "چاپ فاکتور تعمیر بعد از ثبت";
            this.chk_chapfaktor.UseVisualStyleBackColor = true;
            this.chk_chapfaktor.Visible = false;
            this.chk_chapfaktor.CheckedChanged += new EventHandler(this.chk_chapfaktor_CheckedChanged);
            this.rdb_A6.AutoSize = true;
            this.rdb_A6.Checked = true;
            this.rdb_A6.Enabled = false;
            this.rdb_A6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A6.Location = new Point(0x189, 0x175);
            this.rdb_A6.Name = "rdb_A6";
            this.rdb_A6.Size = new Size(0x3f, 0x11);
            this.rdb_A6.TabIndex = 0x1d;
            this.rdb_A6.TabStop = true;
            this.rdb_A6.Text = "سایز A6";
            this.rdb_A6.UseVisualStyleBackColor = true;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Enabled = false;
            this.rdb_A5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x13c, 0x175);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(0x3f, 0x11);
            this.rdb_A5.TabIndex = 0x1c;
            this.rdb_A5.Text = "سایز A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.rdb_A4Rasmi.AutoSize = true;
            this.rdb_A4Rasmi.Enabled = false;
            this.rdb_A4Rasmi.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A4Rasmi.Location = new Point(0xc9, 0x175);
            this.rdb_A4Rasmi.Name = "rdb_A4Rasmi";
            this.rdb_A4Rasmi.Size = new Size(0x63, 0x11);
            this.rdb_A4Rasmi.TabIndex = 0x33;
            this.rdb_A4Rasmi.Text = "سایز A4 رسمی";
            this.rdb_A4Rasmi.UseVisualStyleBackColor = true;
            this.rdb_A4Rasmi.CheckedChanged += new EventHandler(this.rdb_A4Rasmi_CheckedChanged);
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.bindingSource_1.Position = 0;
            this.bindingSource_2.DataMember = "khadamat";
            this.bindingSource_2.DataSource = this.bindingSource_1;
            this.khadamatTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(630, 0x1b7);
            base.ControlBox = false;
            base.Controls.Add(this.rdb_A4Rasmi);
            base.Controls.Add(this.rdb_A6);
            base.Controls.Add(this.chk_chapfaktor);
            base.Controls.Add(this.rdb_A5);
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
            base.Name = "Frm_SbtDCash";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت دریافت وجه نقد";
            base.Load += new EventHandler(this.Frm_SbtDCash_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtDCash_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Check.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.radButton1.EndInit();
            this.databaseDataSet_0.EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                if (str == "")
                {
                    MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید");
                }
                else
                {
                    PrinterSettings printerSettings = new PrinterSettings {
                        PrinterName = str
                    };
                    string str2 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1 ");
                    string str3 = this.class2_0.method_5("SELECT Shop_Phone FROM Shop where ID = 1 ");
                    string str4 = DateTime.Now.ToString("T");
                    string str5 = "";
                    this.textBox1.Text = this.txt_Cost.Text.Replace(",", string.Empty).Trim();
                    if (this.string_4 == "1")
                    {
                        this.stiReport_2.Load(Application.StartupPath + @"\Fishprinterfak.mrt");
                        str5 = this.string_3;
                    }
                    else
                    {
                        this.stiReport_2.Load(Application.StartupPath + @"\Fishprinter1.mrt");
                        str5 = this.string_14;
                    }
                    (this.stiReport_2.GetComponentByName("ctmname") as StiText).Text = this.txt_Name.Text;
                    (this.stiReport_2.GetComponentByName("rprcost") as StiText).Text = this.txt_Cost.Text;
                    (this.stiReport_2.GetComponentByName("settype") as StiText).Text = this.txt_For.Text;
                    (this.stiReport_2.GetComponentByName("orderid") as StiText).Text = str5;
                    (this.stiReport_2.GetComponentByName("date1") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                    (this.stiReport_2.GetComponentByName("time1") as StiText).Text = str4;
                    (this.stiReport_2.GetComponentByName("shopphone") as StiText).Text = str3;
                    (this.stiReport_2.GetComponentByName("shopname") as StiText).Text = str2;
                    this.stiReport_2.Print(false, printerSettings);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا");
            }
        }

        private void rdb_A4Rasmi_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_A4Rasmi.Checked)
            {
                int num = 0;
                int num2 = System.Convert.ToInt32(this.string_14);
                try
                {
                    num = System.Convert.ToInt32(this.class2_0.method_5("SELECT Text1 FROM Shop where ID = 1"));
                }
                catch
                {
                    num = 0;
                }
                if (num2 <= num)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("فاکتور رسمی برای سفارشات شماره  " + num + "  به بعد قابل صدور و چاپ هستند");
                    this.rdb_A5.Checked = true;
                }
            }
        }

        private void rdb_Pozforooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_24 + "'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
            }
        }

        private void sbt_guarantee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.sbt_guarantee.Checked)
                {
                    if ((this.chkbox_takhfif.Checked | this.chkbox_Bedehkar.Checked) | this.chk_Check.Checked)
                    {
                        MessageBox.Show("برای استفاده از این گزینه باید سایر گزینه ها(تخفیف-بدهکار-چک)غیر فعال باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.sbt_guarantee.Checked = false;
                        return;
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) <= 0.0)
                    {
                        MessageBox.Show("مبلغ بدهی باید بیشتر از 0 ریال باشد");
                        this.sbt_guarantee.Checked = false;
                        return;
                    }
                }
                if (!this.sbt_guarantee.Checked)
                {
                    goto Label_01CD;
                }
                this.chk_chapfaktor.Enabled = false;
                this.cmb_hesab.Visible = false;
                this.rdb_forooshgah.Visible = false;
                this.rdb_Pozforooshgah.Visible = false;
                this.chkbox_takhfif.Enabled = false;
                this.chkbox_takhfif.Checked = false;
                this.txt_Takhfif.Text = "0";
                this.chkbox_Bedehkar.Enabled = false;
                this.chkbox_Bedehkar.Checked = false;
                this.txt_Bedehkar.Text = "0";
                this.chk_Check.Enabled = false;
                this.chk_Check.Checked = false;
                this.txt_Checkamount.Text = "0";
                goto Label_018F;
            Label_0167:
                if (Class1.string_12 == "")
                {
                    goto Label_018F;
                }
                return;
            Label_017D:
                this.label7.Text = Class1.string_2;
                goto Label_0167;
            Label_018F:
                Class1.string_12 = "";
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                new Frm_Selectctm().ShowDialog();
                if (Class1.string_2 == "")
                {
                    goto Label_0167;
                }
                goto Label_017D;
            Label_01CD:
                this.chk_chapfaktor.Enabled = true;
                this.cmb_hesab.Visible = true;
                this.rdb_forooshgah.Visible = true;
                this.rdb_Pozforooshgah.Visible = true;
                this.chkbox_takhfif.Enabled = true;
                this.txt_Takhfif.Text = "0";
                this.chkbox_Bedehkar.Enabled = true;
                this.txt_Bedehkar.Text = "0";
                this.chk_Check.Enabled = true;
                this.txt_Checkamount.Text = "0";
                Class1.string_2 = "";
                this.label7.Text = Class1.string_2;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره");
            }
        }

        private void txt_Bedehkar_Enter(object sender, EventArgs e)
        {
            if (this.chkbox_takhfif.Checked)
            {
                if (this.txt_Takhfif.Text == "")
                {
                    this.txt_Takhfif.Text = "0";
                    this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_23);
                    double num3 = System.Convert.ToDouble(this.string_20) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.string_20 = (System.Convert.ToDouble(this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
            if (this.chk_Check.Checked)
            {
                if (this.txt_Checkamount.Text == "")
                {
                    this.txt_Checkamount.Text = "0";
                    this.string_21 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num5 = System.Convert.ToDouble(this.string_21);
                    double num7 = System.Convert.ToDouble(this.string_20) - num5;
                    this.txt_Cost.Text = System.Convert.ToString(num7);
                }
                this.string_20 = (System.Convert.ToDouble(this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
        }

        private void txt_Bedehkar_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_19 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Bedehkar.Text != "")
                {
                    if (this.txt_Bedehkar.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_19);
                        double num3 = System.Convert.ToDouble(this.string_20) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ بدهکاری وارد شده صحیح نیست.مبلغ بدهکاری باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Bedehkar.Text = "0";
                        this.string_19 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Bedehkar.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_19);
                            double num7 = System.Convert.ToDouble(this.string_20) - num5;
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

        private void txt_Bedehkar_MouseEnter(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.txt_Bedehkar, "مبلغ بدهکاری را وارد کنید");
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

        private void txt_Checkamount_Enter(object sender, EventArgs e)
        {
            if (this.chkbox_Bedehkar.Checked)
            {
                if (this.txt_Bedehkar.Text == "")
                {
                    this.txt_Bedehkar.Text = "0";
                    this.string_19 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_19);
                    double num3 = System.Convert.ToDouble(this.string_20) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.string_20 = (System.Convert.ToDouble(this.txt_Checkamount.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
            if (this.chkbox_takhfif.Checked)
            {
                if (this.txt_Takhfif.Text == "")
                {
                    this.txt_Takhfif.Text = "0";
                    this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                    double num5 = System.Convert.ToDouble(this.string_23);
                    double num7 = System.Convert.ToDouble(this.string_20) - num5;
                    this.txt_Cost.Text = System.Convert.ToString(num7);
                }
                this.string_20 = (System.Convert.ToDouble(this.txt_Checkamount.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
        }

        private void txt_Checkamount_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_21 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Checkamount.Text != "")
                {
                    if (this.txt_Checkamount.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_21);
                        double num3 = System.Convert.ToDouble(this.string_20) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ چک وارد شده صحیح نیست.مبلغ چک باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Checkamount.Text = "0";
                        this.string_21 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Checkamount.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_21);
                            double num7 = System.Convert.ToDouble(this.string_20) - num5;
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

        private void txt_Checkamount_MouseEnter(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.txt_Bedehkar, "مبلغ چک را وارد کنید");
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

        private void txt_Takhfif_Enter(object sender, EventArgs e)
        {
            if (this.chkbox_Bedehkar.Checked)
            {
                if (this.txt_Bedehkar.Text == "")
                {
                    this.txt_Bedehkar.Text = "0";
                    this.string_19 = this.txt_Bedehkar.Text.Replace(",", string.Empty).Trim();
                    double num = System.Convert.ToDouble(this.string_19);
                    double num3 = System.Convert.ToDouble(this.string_20) - num;
                    this.txt_Cost.Text = System.Convert.ToString(num3);
                }
                this.string_20 = (System.Convert.ToDouble(this.txt_Takhfif.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
            if (this.chk_Check.Checked)
            {
                if (this.txt_Checkamount.Text == "")
                {
                    this.txt_Checkamount.Text = "0";
                    this.string_21 = this.txt_Checkamount.Text.Replace(",", string.Empty).Trim();
                    double num5 = System.Convert.ToDouble(this.string_21);
                    double num7 = System.Convert.ToDouble(this.string_20) - num5;
                    this.txt_Cost.Text = System.Convert.ToString(num7);
                }
                this.string_20 = (System.Convert.ToDouble(this.txt_Takhfif.Text.Replace(",", string.Empty).Trim()) + System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim())).ToString();
            }
        }

        private void txt_Takhfif_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void txt_Takhfif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Takhfif_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Takhfif.Text != "")
                {
                    if (this.txt_Takhfif.Text != "")
                    {
                        double num = System.Convert.ToDouble(this.string_23);
                        double num3 = System.Convert.ToDouble(this.string_20) - num;
                        this.txt_Cost.Text = System.Convert.ToString(num3);
                    }
                    if (System.Convert.ToDouble(this.txt_Cost.Text.Replace(",", string.Empty).Trim()) < 0.0)
                    {
                        MessageBox.Show("مبلغ تخفیف وارد شده صحیح نیست.مبلغ تخفیف باید کوچکتر یا مساوی کل مبلغ سفارش باشد");
                        this.txt_Takhfif.Text = "0";
                        this.string_23 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                        if (this.txt_Takhfif.Text != "")
                        {
                            double num5 = System.Convert.ToDouble(this.string_23);
                            double num7 = System.Convert.ToDouble(this.string_20) - num5;
                            this.txt_Cost.Text = System.Convert.ToString(num7);
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Takhfif_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_Takhfif.Text.Contains("-") && (this.txt_Takhfif.Text != string.Empty))
                {
                    this.txt_Takhfif.Text = string.Format("{0:N0}", double.Parse(this.txt_Takhfif.Text.Replace(",", "")));
                    this.txt_Takhfif.Select(this.txt_Takhfif.TextLength, 0);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        public double Databedealarm
        {
            get
            {
                return this.double_0;
            }
            set
            {
                this.double_0 = value;
            }
        }

        public double DataBestankar
        {
            get
            {
                return this.double_1;
            }
            set
            {
                this.double_1 = value;
            }
        }

        public string Datacashcode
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

        public string Datachecknes
        {
            get
            {
                return this.string_9;
            }
            set
            {
                this.string_9 = value;
            }
        }

        public string datacheckorder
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

        public string datachkbedeh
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

        public string datachkmotafaid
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

        public string Datactmcheck
        {
            get
            {
                return this.string_12;
            }
            set
            {
                this.string_12 = value;
            }
        }

        public string Datafishprintfak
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

        public string Datafrmcomsale
        {
            get
            {
                return this.string_13;
            }
            set
            {
                this.string_13 = value;
            }
        }

        public string dataguarantee
        {
            get
            {
                return this.guarantee_name;
            }
            set
            {
                this.guarantee_name = value;
            }
        }

        public string Dataidessential2
        {
            get
            {
                return this.string_10;
            }
            set
            {
                this.string_10 = value;
            }
        }

        public string datamaxfakid1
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

        public string Datanaghdi
        {
            get
            {
                return this.string_11;
            }
            set
            {
                this.string_11 = value;
            }
        }

        public bool datanashod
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

        public string DataorderID
        {
            get
            {
                return this.string_14;
            }
            set
            {
                this.string_14 = value;
            }
        }

        public string DataorderIDbes
        {
            get
            {
                return this.string_15;
            }
            set
            {
                this.string_15 = value;
            }
        }

        public string DataorderIDcash
        {
            get
            {
                return this.string_16;
            }
            set
            {
                this.string_16 = value;
            }
        }

        public string Datarprname
        {
            get
            {
                return this.string_8;
            }
            set
            {
                this.string_8 = value;
            }
        }

        public string Datasbttahvil
        {
            get
            {
                return this.string_7;
            }
            set
            {
                this.string_7 = value;
            }
        }

        public string Datatyped
        {
            get
            {
                return this.string_17;
            }
            set
            {
                this.string_17 = value;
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

