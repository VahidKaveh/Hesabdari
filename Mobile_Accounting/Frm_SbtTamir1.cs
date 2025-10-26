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
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.Properties;

    public class Frm_SbtTamir1 : Form
    {
        private Button add_comnew;
        private DataGridViewTextBoxColumn ayPfunyatm;
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private Button btn_Enseraf;
        private Button btn_Sbt;
        private Button button1;
        private Class2 class2_0;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn ComCount;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComID;
        private DataGridViewTextBoxColumn ComName;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;
        private static DateTime dateTime_0;
        private DataGridViewTextBoxColumn DeMfiRcyTV;
        private DataGridView dgv_Com;
        private DataGridView dgv_UsedCom;
        private double double_0;
        private double double_1;
        private DataGridViewTextBoxColumn gjRfIfrkuw;
        private GroupBox grpbox_Component;
        private GroupBox grpbox_Count;
        private GroupBox grpbox_Sbtrepaire;
        private GroupBox grpbox_UsedCom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private int int_0;
        private int int_1;
        private DataGridViewTextBoxColumn jpprice;
        private DataGridViewTextBoxColumn jspricef;
        private Label label12;
        private Label label2;
        private Label label5;
        private Label lbl_Count;
        private System.Windows.Forms.TextBox lblmakhfiCom;
        private OrdersTableAdapter ordersTableAdapter_0;
        private PictureBox pic_Insert;
        private PictureBox pic_Unsert;
        private DataGridViewTextBoxColumn Radif;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_14;
        private string string_15;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private Timer timer_0;
        private System.Windows.Forms.TextBox txt_ComCost;
        private System.Windows.Forms.TextBox txt_Component;
        private System.Windows.Forms.TextBox txt_Count;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_servicecost;

        static Frm_SbtTamir1()
        {
            Class16.AhRyqQNzr6TmT();
            dateTime_0 = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
        }

        public Frm_SbtTamir1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_15 = "0";
            this.InitializeComponent();
        }

        private void add_comnew_Click(object sender, EventArgs e)
        {
            new Frm_SbtComponent1().ShowDialog();
            this.Refresh();
            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '%" + int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'")) + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void ahePsiNrrE(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Com.Focus();
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            if (this.dgv_UsedCom.RowCount <= 0)
            {
                base.Close();
            }
            else
            {
                try
                {
                    int num8;
                    SqlTransaction transaction = null;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand command = new SqlCommand {
                        Connection = connection
                    };
                    connection.Close();
                    connection.Open();
                    transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                    int num = 0;
                Label_004B:
                    if (num >= this.dgv_UsedCom.Rows.Count)
                    {
                        goto Label_0245;
                    }
                    if (this.dgv_UsedCom.RowCount <= 0)
                    {
                        goto Label_0233;
                    }
                    int num2 = Convert.ToInt32(this.dgv_UsedCom.Rows[num].Cells[0].Value);
                    int num3 = Convert.ToInt32(this.dgv_UsedCom.Rows[num].Cells[1].Value);
                    if (num3 <= 0)
                    {
                        goto Label_0233;
                    }
                    string str = this.dgv_UsedCom.Rows[num].Cells[1].Value.ToString();
                    this.txt_Component.Text = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}'", str);
                    this.Refresh();
                    this.dgv_Com.CurrentCell = this.dgv_Com[0, 0];
                    this.dgv_Com.Rows[0].Selected = true;
                    int num4 = Convert.ToInt32(this.dgv_UsedCom.Rows[num].Cells[3].Value);
                    int num5 = 0;
                    int num6 = 0;
                    int num7 = 0;
                Label_017F:
                    num6++;
                    SqlDataReader reader = null;
                    try
                    {
                        reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + num3 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num5 = Convert.ToInt32(reader["Com_Count"]);
                        }
                        reader.Close();
                        num7 = 1;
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
                        if (num6 > 10)
                        {
                            num7 = 1;
                            MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            return;
                        }
                    }
                    goto Label_023C;
                Label_0227:
                    num8 = num5 - num4;
                    if (num8 < 0)
                    {
                        goto Label_0274;
                    }
                Label_0233:
                    num++;
                    goto Label_004B;
                Label_023C:
                    if (num7 == 0)
                    {
                        goto Label_017F;
                    }
                    goto Label_0227;
                Label_0245:
                    transaction.Commit();
                    connection.Close();
                    string str2 = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str2);
                    try
                    {
                        string str4 = "";
                        if (this.dgv_UsedCom.RowCount <= 0)
                        {
                            str4 = "هیچ قطعه ای در تعمیر این دستگاه استفاده نشده است ";
                            this.lblmakhfiCom.Text = str4;
                        }
                        else
                        {
                            this.lblmakhfiCom.Text = "";
                            for (int k = 0; k < this.dgv_UsedCom.Rows.Count; k++)
                            {
                                if (this.dgv_UsedCom.RowCount > 0)
                                {
                                    str4 = " نام قطعه: " + Convert.ToString(this.dgv_UsedCom.Rows[k].Cells[2].Value) + "  تعداد: " + Convert.ToString(this.dgv_UsedCom.Rows[k].Cells[3].Value) + " قیمت واحد: " + Convert.ToString(this.dgv_UsedCom.Rows[k].Cells[4].Value) + "  ریال \r\n" + this.lblmakhfiCom.Text;
                                    this.lblmakhfiCom.Text = str4;
                                }
                            }
                        }
                        this.dgv_Com.Focus();
                        try
                        {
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
                            int num10 = 0;
                        Label_04C9:
                            if (num10 >= this.dgv_UsedCom.Rows.Count)
                            {
                                goto Label_0676;
                            }
                            if (this.dgv_UsedCom.RowCount <= 0)
                            {
                                goto Label_0662;
                            }
                            int num11 = Convert.ToInt32(this.dgv_UsedCom.Rows[num10].Cells[1].Value);
                            int num12 = Convert.ToInt32(this.dgv_UsedCom.Rows[num10].Cells[3].Value);
                            int num13 = 0;
                            int num14 = 0;
                            int num15 = 0;
                        Label_054C:
                            num14++;
                            try
                            {
                                reader2 = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + num11 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num13 = Convert.ToInt32(reader2["Com_Count"]);
                                }
                                reader2.Close();
                                int num16 = num13 - num12;
                                command3.CommandText = string.Concat(new object[] { "update Component set Com_Count='", num16, "'  WHERE ID=", num11 });
                                command3.Transaction = transaction2;
                                command3.ExecuteNonQuery();
                                num15 = 1;
                                goto Label_066D;
                            }
                            catch (Exception exception3)
                            {
                                if (num14 <= 5)
                                {
                                    goto Label_066D;
                                }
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
                                num15 = 1;
                                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                                MessageBox.Show(exception3.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                return;
                            }
                        Label_0662:
                            num10++;
                            goto Label_04C9;
                        Label_066D:
                            if (num15 == 0)
                            {
                                goto Label_054C;
                            }
                            goto Label_0662;
                        Label_0676:
                            transaction2.Commit();
                            connection2.Close();
                        }
                        catch (Exception exception4)
                        {
                            MessageBox.Show(exception4.Message + "ثبت تعداد قطعات به درستی انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            return;
                        }
                        double num17 = 0.0;
                        for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                        {
                            if (this.dgv_UsedCom.Rows[i].Cells[7].Value.ToString() != "")
                            {
                                num17 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[7].Value.ToString());
                            }
                        }
                        this.string_6 = (num17 + Convert.ToDouble(this.string_6)).ToString();
                        double num20 = 0.0;
                        for (int j = 0; j < this.dgv_UsedCom.Rows.Count; j++)
                        {
                            if (this.dgv_UsedCom.Rows[j].Cells[6].Value.ToString() != "")
                            {
                                num20 += Convert.ToDouble(this.dgv_UsedCom.Rows[j].Cells[6].Value.ToString());
                            }
                        }
                        string str5 = ((num20 - num17) + Convert.ToDouble(this.string_13)).ToString();
                        double num23 = Convert.ToDouble(this.string_15) + Convert.ToDouble(this.string_4);
                        double num24 = Convert.ToDouble(this.string_3) + num23;
                        double num25 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_15);
                        string str6 = "1";
                        double num26 = 0.0;
                        do
                        {
                            try
                            {
                                num26 = Convert.ToDouble(this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID= " + this.string_0 + " "));
                                str6 = "2";
                            }
                            catch
                            {
                                num26 = 0.0;
                                str6 = "2";
                            }
                        }
                        while (str6 == "1");
                        double num27 = (Convert.ToDouble(num25) - Convert.ToDouble(this.string_8)) - num26;
                        if (Convert.ToInt32(this.string_12) > 0)
                        {
                            try
                            {
                                Class13.Class14 class2 = new Class13.Class14();
                                class2.method_0("update Soodcom set Sood1='" + str5 + "' WHERE ID=" + this.string_12);
                                for (int m = 0; m < this.dgv_UsedCom.Rows.Count; m++)
                                {
                                    if (this.dgv_UsedCom.RowCount > 0)
                                    {
                                        int num29 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[1].Value);
                                        string str7 = Convert.ToString(this.dgv_UsedCom.Rows[m].Cells[2].Value);
                                        int num30 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[3].Value);
                                        double num31 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[4].Value);
                                        double num32 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[6].Value);
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into Monitor ( id_com, id_order, quantity1, price, sumprice, Namemodel, id_rprman) VALUES (", num29, ", '", this.string_0, "', '", num30, "', '", num31, "', '", num32, "', N'", str7, "', N'", this.string_14, "' )" }));
                                    }
                                }
                                if (this.string_9 == "هیچ قطعه ای در تعمیر این دستگاه استفاده نشده است ")
                                {
                                    this.string_9 = "";
                                }
                                string str8 = this.string_9 + this.lblmakhfiCom.Text;
                                string str9 = "1";
                                do
                                {
                                    try
                                    {
                                        class2.method_0(string.Concat(new object[] { "update Orders set Com_Cost='", num23, "',ComTSPrice='", this.string_6, "',TotalCost='", num25, "',Component= N'", str8, "',Mandeh='", num27, "',RCcost='", num24, "' WHERE ID=", this.string_0 }));
                                        str9 = "2";
                                        PersianCalendar calendar = new PersianCalendar();
                                        string str10 = "";
                                        string str11 = "";
                                        int month = calendar.GetMonth(DateTime.Now);
                                        int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                                        if (month < 10)
                                        {
                                            str10 = "0";
                                        }
                                        if (dayOfMonth < 10)
                                        {
                                            str11 = "0";
                                        }
                                        string str12 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str10, calendar.GetMonth(DateTime.Now), "/", str11, calendar.GetDayOfMonth(DateTime.Now) });
                                        string str13 = DateTime.Now.ToString("T");
                                        string str14 = "ثبت قطعات جدید در تعمیر سفارش شماره " + this.string_0;
                                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                                        base.Close();
                                    }
                                    catch
                                    {
                                    }
                                }
                                while (str9 == "1");
                                return;
                            }
                            catch (Exception exception5)
                            {
                                MessageBox.Show(exception5.Message + "ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                return;
                            }
                        }
                        try
                        {
                            List<SqlParameter> list = new List<SqlParameter>();
                            SqlParameter parameter = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.GetText("yyyy/MM/dd")
                            };
                            SqlParameter parameter2 = new SqlParameter {
                                ParameterName = "@Sood11",
                                SqlDbType = SqlDbType.Float,
                                Value = str5
                            };
                            SqlParameter parameter3 = new SqlParameter {
                                ParameterName = "@Type1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = ""
                            };
                            SqlParameter parameter4 = new SqlParameter {
                                ParameterName = "@Orderid1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.string_0
                            };
                            SqlParameter parameter5 = new SqlParameter {
                                ParameterName = "@rprid",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.string_14
                            };
                            list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5 });
                            int num35 = this.class2_0.method_0("insert into Soodcom (Number1, Date_1, Sood1, Type, Orderid) \r\n                                            VALUES (@rprid, @Date_11, @Sood11, @Type1, @Orderid1)", list);
                            for (int n = 0; n < this.dgv_UsedCom.Rows.Count; n++)
                            {
                                if (this.dgv_UsedCom.RowCount > 0)
                                {
                                    int num37 = Convert.ToInt32(this.dgv_UsedCom.Rows[n].Cells[1].Value);
                                    string str15 = Convert.ToString(this.dgv_UsedCom.Rows[n].Cells[2].Value);
                                    int num38 = Convert.ToInt32(this.dgv_UsedCom.Rows[n].Cells[3].Value);
                                    double num39 = Convert.ToInt32(this.dgv_UsedCom.Rows[n].Cells[4].Value);
                                    double num40 = Convert.ToInt32(this.dgv_UsedCom.Rows[n].Cells[6].Value);
                                    this.class2_0.method_1(string.Concat(new object[] { "insert into Monitor ( id_com, id_order, quantity1, price, sumprice, Namemodel , id_rprman) VALUES (", num37, ", '", this.string_0, "', '", num38, "', '", num39, "', '", num40, "', N'", str15, "', N'", this.string_14, "' )" }));
                                }
                            }
                            string str16 = this.string_9 + this.lblmakhfiCom.Text;
                            string str17 = num35.ToString();
                            Class13.Class14 class4 = new Class13.Class14();
                            string str18 = "1";
                            do
                            {
                                try
                                {
                                    class4.method_0(string.Concat(new object[] { "update Orders set Com_Cost='", num23, "',ComTSPrice='", this.string_6, "',TotalCost='", num25, "',Component= N'", str16, "',Mandeh='", num27, "',RCcost='", num24, "',Maxsoodcom='", str17, "' WHERE ID=", this.string_0 }));
                                    str18 = "2";
                                    PersianCalendar calendar2 = new PersianCalendar();
                                    string str19 = "";
                                    string str20 = "";
                                    int num41 = calendar2.GetMonth(DateTime.Now);
                                    int num42 = calendar2.GetDayOfMonth(DateTime.Now);
                                    if (num41 < 10)
                                    {
                                        str19 = "0";
                                    }
                                    if (num42 < 10)
                                    {
                                        str20 = "0";
                                    }
                                    string str21 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str19, calendar2.GetMonth(DateTime.Now), "/", str20, calendar2.GetDayOfMonth(DateTime.Now) });
                                    string str22 = DateTime.Now.ToString("T");
                                    string str23 = "ثبت قطعات جدید در تعمیر سفارش شماره " + this.string_0;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str21 + "', N'" + str22 + "', N'" + str23 + "' )");
                                    base.Close();
                                }
                                catch
                                {
                                }
                            }
                            while (str18 == "1");
                        }
                        catch (Exception exception6)
                        {
                            MessageBox.Show(exception6.Message + "ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    catch (Exception exception7)
                    {
                        MessageBox.Show(exception7.Message + "ثبت انجام نشد", "خطای غیر منتظره", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    return;
                Label_0274:
                    this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                    MessageBox.Show(string.Concat(new object[] { "موجودی کالای ردیف ", num2, "با کد", num3, "،کمتر از تعداد اضافه شده برای فروش می باشد لطفا کالای مورد نظر را از لیست *قطعات استفاده شده در تعمیر* حذف نمایید(پیشنهاد می شود فرم ثبت تعمیر را بسته و سپس مجددا برای ثبت تعمیر دستگاه اقدام نمایید).ممکن است کاربر دیگری در شبکه کالای مورد نظر را به فروش رسانده باشد" }));
                    connection.Close();
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "خطا در بررسی تعداد قطعات موجود", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    string str3 = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str3);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.class2_0.method_5("SELECT Settype FROM Orders where ID= " + this.string_0 + " ");
                Frm_sbtsnewserv _sbtsnewserv2 = new Frm_sbtsnewserv {
                    Datasettype = str,
                    Dataidorder = this.string_0.ToString(),
                    Dataoldservice = this.string_1
                };
                _sbtsnewserv2.ShowDialog();
                string str2 = this.class2_0.method_5("SELECT Servicecost FROM Orders where id= N'" + this.string_0 + "'");
                this.txt_servicecost.Text = str2;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "\r\nخطا در دریافت اطلاعات");
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_1.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    this.int_0 = 0;
                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                    this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch
            {
            }
        }

        public static double ConvertDatetimeToUnixTimeStamp(DateTime date, [Optional, DefaultParameterValue(0)] int Time_Zone)
        {
            TimeSpan span = (TimeSpan) (date - dateTime_0);
            return (Math.Floor(span.TotalSeconds) - (Time_Zone * 0xe10));
        }

        private void dgv_Com_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.dgv_UsedCom.ClearSelection();
                this.double_0 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                this.double_1 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.dgv_UsedCom.ClearSelection();
                    this.double_0 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                    this.double_1 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه/کالا مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Count.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.txt_Count.Focus();
            }
            else if (int.Parse(this.txt_Count.Text) <= 0)
            {
                MessageBox.Show("تعداد قطعه/کالا مورد نیاز باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                int num = 0;
                try
                {
                    int num2 = Convert.ToInt32(this.dgv_Com.CurrentRow.Cells[1].Value);
                    int num3 = int.Parse(Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value)) - int.Parse(this.txt_Count.Text);
                    string str = "1";
                    int num4 = 0;
                    do
                    {
                        try
                        {
                            num4++;
                            num = Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK) where ID =" + num2));
                            str = "2";
                        }
                        catch
                        {
                            if (num4 > 10)
                            {
                                MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                str = "2";
                                return;
                            }
                        }
                    }
                    while (str == "1");
                    if (num3 < 0)
                    {
                        MessageBox.Show("تعداد موجود این قطعه/کالا 0 عدد می باشد.موجودی این کالا برای فروش کافی نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        if (num <= 0)
                        {
                            MessageBox.Show("این کالا توسط کاربر دیگری در شبکه فروخته شده است و تعداد موجود فعلی آن در بانک اطلاعاتی 0 عدد میباشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                        }
                        else
                        {
                            this.dgv_Com.Focus();
                            double num5 = this.double_0 * Convert.ToDouble(this.txt_Count.Text);
                            double num6 = this.double_1 * Convert.ToDouble(this.txt_Count.Text);
                            this.dgv_UsedCom.Rows.Add();
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[2].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[6].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[6].Value = Convert.ToString(num5);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[7].Value = Convert.ToString(num6);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = num3;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                            double num7 = 0.0;
                            for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                            {
                                if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                                {
                                    num7 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                                }
                            }
                            this.txt_ComCost.Text = num7.ToString();
                        }
                        this.string_15 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void dgv_Com_Enter(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.double_0 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                    this.double_1 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            double num = Convert.ToDouble(this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[3].Value);
            double num3 = Convert.ToDouble(this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[4].Value) * num;
            this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[6].Value = num3;
            double num4 = 0.0;
            for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
            {
                if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                {
                    num4 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                }
            }
            this.txt_ComCost.Text = num4.ToString();
            this.string_4 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
            Convert.ToDouble(this.string_3);
            Convert.ToDouble(this.string_7);
            Convert.ToDouble(this.string_4);
        }

        private void dgv_UsedCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                this.dgv_UsedCom.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_UsedCom_DoubleClick(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_UsedCom.Focus();
            }
        }

        private void dgv_UsedCom_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                if (this.dgv_UsedCom.RowCount > 0)
                {
                    this.dgv_UsedCom.FirstDisplayedScrollingRowIndex = this.dgv_UsedCom.RowCount - 1;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_SbtTamir1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtTamir1_Load(object sender, EventArgs e)
        {
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void grpbox_Sbtrepaire_Enter(object sender, EventArgs e)
        {
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            DataGridViewCellStyle style10 = new DataGridViewCellStyle();
            DataGridViewCellStyle style11 = new DataGridViewCellStyle();
            DataGridViewCellStyle style12 = new DataGridViewCellStyle();
            DataGridViewCellStyle style13 = new DataGridViewCellStyle();
            DataGridViewCellStyle style14 = new DataGridViewCellStyle();
            DataGridViewCellStyle style15 = new DataGridViewCellStyle();
            DataGridViewCellStyle style16 = new DataGridViewCellStyle();
            DataGridViewCellStyle style17 = new DataGridViewCellStyle();
            DataGridViewCellStyle style18 = new DataGridViewCellStyle();
            DataGridViewCellStyle style19 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtTamir1));
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.grpbox_Sbtrepaire = new GroupBox();
            this.btn_Enseraf = new Button();
            this.btn_Sbt = new Button();
            this.label12 = new Label();
            this.button1 = new Button();
            this.txt_Date = new DateTimeSelector();
            this.txt_servicecost = new System.Windows.Forms.TextBox();
            this.txt_ComCost = new System.Windows.Forms.TextBox();
            this.label2 = new Label();
            this.grpbox_Count = new GroupBox();
            this.pic_Unsert = new PictureBox();
            this.pic_Insert = new PictureBox();
            this.txt_Count = new System.Windows.Forms.TextBox();
            this.lbl_Count = new Label();
            this.grpbox_UsedCom = new GroupBox();
            this.dgv_UsedCom = new DataGridView();
            this.Radif = new DataGridViewTextBoxColumn();
            this.ComID = new DataGridViewTextBoxColumn();
            this.ComName = new DataGridViewTextBoxColumn();
            this.ComCount = new DataGridViewTextBoxColumn();
            this.DeMfiRcyTV = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
            this.jpprice = new DataGridViewTextBoxColumn();
            this.jspricef = new DataGridViewTextBoxColumn();
            this.grpbox_Component = new GroupBox();
            this.comboBox1 = new ComboBox();
            this.add_comnew = new Button();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.dgv_Com = new DataGridView();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.lblmakhfiCom = new System.Windows.Forms.TextBox();
            this.timer_0 = new Timer(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.gjRfIfrkuw = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ayPfunyatm = new DataGridViewTextBoxColumn();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.grpbox_Sbtrepaire.SuspendLayout();
            this.grpbox_Count.SuspendLayout();
            ((ISupportInitialize) this.pic_Unsert).BeginInit();
            ((ISupportInitialize) this.pic_Insert).BeginInit();
            this.grpbox_UsedCom.SuspendLayout();
            ((ISupportInitialize) this.dgv_UsedCom).BeginInit();
            this.grpbox_Component.SuspendLayout();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_Enseraf);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_Sbt);
            this.grpbox_Sbtrepaire.Controls.Add(this.label12);
            this.grpbox_Sbtrepaire.Controls.Add(this.button1);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Date);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_servicecost);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_ComCost);
            this.grpbox_Sbtrepaire.Controls.Add(this.label2);
            this.grpbox_Sbtrepaire.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Sbtrepaire.Location = new Point(6, 0xfd);
            this.grpbox_Sbtrepaire.Name = "grpbox_Sbtrepaire";
            this.grpbox_Sbtrepaire.RightToLeft = RightToLeft.Yes;
            this.grpbox_Sbtrepaire.Size = new Size(0x3e0, 0x61);
            this.grpbox_Sbtrepaire.TabIndex = 10;
            this.grpbox_Sbtrepaire.TabStop = false;
            this.grpbox_Sbtrepaire.Enter += new EventHandler(this.grpbox_Sbtrepaire_Enter);
            this.btn_Enseraf.BackColor = Color.FromArgb(0xff, 190, 190);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_Enseraf.Location = new Point(9, 0x3b);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x63, 0x20);
            this.btn_Enseraf.TabIndex = 0x3d;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.UseVisualStyleBackColor = false;
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.BackColor = Color.FromArgb(120, 0xff, 200);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_Sbt.Location = new Point(0x72, 0x3b);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(100, 0x20);
            this.btn_Sbt.TabIndex = 60;
            this.btn_Sbt.Text = "ثبت";
            this.btn_Sbt.UseVisualStyleBackColor = false;
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x383, 0x17);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x4c, 0x15);
            this.label12.TabIndex = 0x39;
            this.label12.Text = "هزینه خدمات:";
            this.label12.Visible = false;
            this.button1.Cursor = Cursors.Hand;
            this.button1.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.button1.Location = new Point(0x2e0, 0x13);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x1b, 0x1c);
            this.button1.TabIndex = 0x38;
            this.button1.Text = "+";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x349, 0x44);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x8b, 0x1d);
            this.txt_Date.TabIndex = 0x36;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Date.Visible = false;
            this.txt_servicecost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_servicecost.Location = new Point(0x301, 0x12);
            this.txt_servicecost.Name = "txt_servicecost";
            this.txt_servicecost.ReadOnly = true;
            this.txt_servicecost.RightToLeft = RightToLeft.No;
            this.txt_servicecost.Size = new Size(0x7c, 30);
            this.txt_servicecost.TabIndex = 0x37;
            this.txt_servicecost.TabStop = false;
            this.txt_servicecost.Text = "0";
            this.txt_servicecost.TextAlign = HorizontalAlignment.Center;
            this.txt_servicecost.Visible = false;
            this.txt_servicecost.TextChanged += new EventHandler(this.txt_servicecost_TextChanged);
            this.txt_ComCost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComCost.Location = new Point(9, 0x13);
            this.txt_ComCost.Name = "txt_ComCost";
            this.txt_ComCost.ReadOnly = true;
            this.txt_ComCost.Size = new Size(0xaf, 30);
            this.txt_ComCost.TabIndex = 3;
            this.txt_ComCost.TabStop = false;
            this.txt_ComCost.Text = "0";
            this.txt_ComCost.TextAlign = HorizontalAlignment.Center;
            this.txt_ComCost.TextChanged += new EventHandler(this.txt_ComCost_TextChanged);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xbc, 0x17);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0xb0, 0x15);
            this.label2.TabIndex = 5;
            this.label2.Text = "جمع کل قطعات افزوده شده جدید:";
            this.grpbox_Count.Controls.Add(this.pic_Unsert);
            this.grpbox_Count.Controls.Add(this.pic_Insert);
            this.grpbox_Count.Controls.Add(this.txt_Count);
            this.grpbox_Count.Controls.Add(this.lbl_Count);
            this.grpbox_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Count.Location = new Point(0x1b7, 0x33);
            this.grpbox_Count.Name = "grpbox_Count";
            this.grpbox_Count.Size = new Size(0x6b, 0x9c);
            this.grpbox_Count.TabIndex = 6;
            this.grpbox_Count.TabStop = false;
            this.pic_Unsert.Cursor = Cursors.Hand;
            this.pic_Unsert.Image = Resources.smethod_25();
            this.pic_Unsert.Location = new Point(0x23, 0x6a);
            this.pic_Unsert.Name = "pic_Unsert";
            this.pic_Unsert.Size = new Size(0x23, 0x1c);
            this.pic_Unsert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Unsert.TabIndex = 5;
            this.pic_Unsert.TabStop = false;
            this.pic_Unsert.Click += new EventHandler(this.pic_Unsert_Click);
            this.pic_Insert.Cursor = Cursors.Hand;
            this.pic_Insert.Image = Resources.smethod_12();
            this.pic_Insert.Location = new Point(0x23, 0x43);
            this.pic_Insert.Name = "pic_Insert";
            this.pic_Insert.Size = new Size(0x23, 0x1c);
            this.pic_Insert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Insert.TabIndex = 4;
            this.pic_Insert.TabStop = false;
            this.pic_Insert.Click += new EventHandler(this.pic_Insert_Click);
            this.txt_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(0x12, 0x16);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.Size = new Size(0x22, 0x1c);
            this.txt_Count.TabIndex = 7;
            this.txt_Count.Text = "1";
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Count.Location = new Point(0x36, 0x19);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x23, 0x15);
            this.lbl_Count.TabIndex = 0;
            this.lbl_Count.Text = "تعداد";
            this.grpbox_UsedCom.Controls.Add(this.dgv_UsedCom);
            this.grpbox_UsedCom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_UsedCom.Location = new Point(6, 12);
            this.grpbox_UsedCom.Name = "grpbox_UsedCom";
            this.grpbox_UsedCom.Size = new Size(0x19e, 0xeb);
            this.grpbox_UsedCom.TabIndex = 8;
            this.grpbox_UsedCom.TabStop = false;
            this.grpbox_UsedCom.Text = "قطعات جدید استفاده شده در تعمیر";
            this.dgv_UsedCom.AllowUserToAddRows = false;
            this.dgv_UsedCom.AllowUserToDeleteRows = false;
            this.dgv_UsedCom.AllowUserToResizeColumns = false;
            this.dgv_UsedCom.AllowUserToResizeRows = false;
            this.dgv_UsedCom.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_UsedCom.ColumnHeadersDefaultCellStyle = style;
            this.dgv_UsedCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_UsedCom.Columns.AddRange(new DataGridViewColumn[] { this.Radif, this.ComID, this.ComName, this.ComCount, this.DeMfiRcyTV, this.dataGridViewTextBoxColumn_0, this.jpprice, this.jspricef });
            this.dgv_UsedCom.Cursor = Cursors.Default;
            this.dgv_UsedCom.EnableHeadersVisualStyles = false;
            this.dgv_UsedCom.Location = new Point(6, 50);
            this.dgv_UsedCom.MultiSelect = false;
            this.dgv_UsedCom.Name = "dgv_UsedCom";
            this.dgv_UsedCom.RowHeadersVisible = false;
            this.dgv_UsedCom.RowHeadersWidth = 20;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style2.SelectionForeColor = Color.Black;
            this.dgv_UsedCom.RowsDefaultCellStyle = style2;
            this.dgv_UsedCom.RowTemplate.Height = 0x20;
            this.dgv_UsedCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_UsedCom.Size = new Size(0x192, 0xb5);
            this.dgv_UsedCom.TabIndex = 9;
            this.dgv_UsedCom.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_UsedCom_CellEndEdit);
            this.dgv_UsedCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_UsedCom_CellFormatting);
            this.dgv_UsedCom.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgv_UsedCom_RowsAdded);
            this.dgv_UsedCom.DoubleClick += new EventHandler(this.dgv_UsedCom_DoubleClick);
            this.dgv_UsedCom.MouseEnter += new EventHandler(this.dgv_UsedCom_MouseEnter);
            this.dgv_UsedCom.MouseUp += new MouseEventHandler(this.dgv_UsedCom_MouseUp);
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.Radif.DefaultCellStyle = style3;
            this.Radif.HeaderText = "ردیف";
            this.Radif.Name = "Radif";
            this.Radif.ReadOnly = true;
            this.Radif.Width = 40;
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComID.DefaultCellStyle = style4;
            this.ComID.HeaderText = "کد";
            this.ComID.Name = "ComID";
            this.ComID.ReadOnly = true;
            this.ComID.Width = 50;
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComName.DefaultCellStyle = style5;
            this.ComName.HeaderText = "نام قطعه";
            this.ComName.Name = "ComName";
            this.ComName.ReadOnly = true;
            this.ComName.Width = 170;
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCount.DefaultCellStyle = style6;
            this.ComCount.HeaderText = "تعداد";
            this.ComCount.Name = "ComCount";
            this.ComCount.ReadOnly = true;
            this.ComCount.Width = 50;
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.DeMfiRcyTV.DefaultCellStyle = style7;
            this.DeMfiRcyTV.HeaderText = "قیمت فروش";
            this.DeMfiRcyTV.Name = "ComCost";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_0.DefaultCellStyle = style8;
            this.dataGridViewTextBoxColumn_0.HeaderText = "قیمت خرید";
            this.dataGridViewTextBoxColumn_0.Name = "ComTSPrice";
            this.dataGridViewTextBoxColumn_0.ReadOnly = true;
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.jpprice.DefaultCellStyle = style9;
            this.jpprice.HeaderText = "جمع کل";
            this.jpprice.Name = "jpprice";
            this.jpprice.ReadOnly = true;
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.jspricef.DefaultCellStyle = style10;
            this.jspricef.HeaderText = "جمع قیمت خرید";
            this.jspricef.Name = "jspricef";
            this.jspricef.ReadOnly = true;
            this.jspricef.Width = 120;
            this.grpbox_Component.Controls.Add(this.comboBox1);
            this.grpbox_Component.Controls.Add(this.add_comnew);
            this.grpbox_Component.Controls.Add(this.txt_Component);
            this.grpbox_Component.Controls.Add(this.label5);
            this.grpbox_Component.Controls.Add(this.dgv_Com);
            this.grpbox_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Component.Location = new Point(0x234, 12);
            this.grpbox_Component.Name = "grpbox_Component";
            this.grpbox_Component.Size = new Size(0x1b2, 0xeb);
            this.grpbox_Component.TabIndex = 3;
            this.grpbox_Component.TabStop = false;
            this.grpbox_Component.Text = "قطعات";
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(8, 0x12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0xa5, 0x1d);
            this.comboBox1.TabIndex = 0x38;
            this.comboBox1.SelectedIndexChanged += new EventHandler(this.comboBox1_SelectedIndexChanged);
            this.add_comnew.Cursor = Cursors.Hand;
            this.add_comnew.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.add_comnew.Location = new Point(0xb5, 0x12);
            this.add_comnew.Name = "add_comnew";
            this.add_comnew.Size = new Size(20, 0x1c);
            this.add_comnew.TabIndex = 0x37;
            this.add_comnew.Text = "+";
            this.add_comnew.UseVisualStyleBackColor = true;
            this.add_comnew.Click += new EventHandler(this.add_comnew_Click);
            this.txt_Component.Location = new Point(0xca, 0x12);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(0xad, 0x1c);
            this.txt_Component.TabIndex = 4;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x179, 0x15);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x31, 0x15);
            this.label5.TabIndex = 1;
            this.label5.Text = "جستجو:";
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style11.BackColor = Color.PapayaWhip;
            style11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style11.ForeColor = SystemColors.WindowText;
            style11.Padding = new Padding(0, 4, 0, 4);
            style11.SelectionBackColor = SystemColors.Highlight;
            style11.SelectionForeColor = SystemColors.HighlightText;
            style11.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style11;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.Barcode, this.iDDataGridViewTextBoxColumn1, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.gjRfIfrkuw, this.comSPriceDataGridViewTextBoxColumn, this.ayPfunyatm });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_1;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(6, 50);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            this.dgv_Com.RowHeadersVisible = false;
            this.dgv_Com.RowHeadersWidth = 30;
            style12.BackColor = Color.Lavender;
            style12.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style12.ForeColor = Color.DimGray;
            style12.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style12.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style12;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x1a6, 0xb5);
            this.dgv_Com.TabIndex = 5;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.dgv_Com_CellClick);
            this.dgv_Com.Click += new EventHandler(this.dgv_Com_Click);
            this.dgv_Com.DoubleClick += new EventHandler(this.dgv_Com_DoubleClick);
            this.dgv_Com.Enter += new EventHandler(this.dgv_Com_Enter);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.ahePsiNrrE);
            this.bindingSource_1.DataMember = "Component";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.lblmakhfiCom.Location = new Point(0x428, 0x27a);
            this.lblmakhfiCom.Multiline = true;
            this.lblmakhfiCom.Name = "lblmakhfiCom";
            this.lblmakhfiCom.Size = new Size(0x192, 0x5e);
            this.lblmakhfiCom.TabIndex = 6;
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn1.DefaultCellStyle = style13;
            this.iDDataGridViewTextBoxColumn1.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Width = 60;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comNameDataGridViewTextBoxColumn.DefaultCellStyle = style14;
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام قطعه";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 190;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comCountDataGridViewTextBoxColumn.DefaultCellStyle = style15;
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد موجود";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comShopDataGridViewTextBoxColumn.DefaultCellStyle = style16;
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.Width = 90;
            this.gjRfIfrkuw.DataPropertyName = "Com_PPrice";
            style17.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.gjRfIfrkuw.DefaultCellStyle = style17;
            this.gjRfIfrkuw.HeaderText = "قیمت خرید";
            this.gjRfIfrkuw.Name = "comPPriceDataGridViewTextBoxColumn";
            this.gjRfIfrkuw.ReadOnly = true;
            this.gjRfIfrkuw.Width = 90;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            style18.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comSPriceDataGridViewTextBoxColumn.DefaultCellStyle = style18;
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.Width = 110;
            this.ayPfunyatm.DataPropertyName = "Com_PDate";
            style19.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ayPfunyatm.DefaultCellStyle = style19;
            this.ayPfunyatm.HeaderText = "تاریخ خرید";
            this.ayPfunyatm.Name = "comPDateDataGridViewTextBoxColumn";
            this.ayPfunyatm.ReadOnly = true;
            this.ayPfunyatm.Width = 90;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3ef, 0x16a);
            base.Controls.Add(this.lblmakhfiCom);
            base.Controls.Add(this.grpbox_Count);
            base.Controls.Add(this.grpbox_UsedCom);
            base.Controls.Add(this.grpbox_Component);
            base.Controls.Add(this.grpbox_Sbtrepaire);
            this.Cursor = Cursors.Default;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_SbtTamir1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "افزودن قطعات جدید به سفارش تعمیر شده";
            base.Load += new EventHandler(this.Frm_SbtTamir1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtTamir1_KeyDown);
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.grpbox_Sbtrepaire.ResumeLayout(false);
            this.grpbox_Sbtrepaire.PerformLayout();
            this.grpbox_Count.ResumeLayout(false);
            this.grpbox_Count.PerformLayout();
            ((ISupportInitialize) this.pic_Unsert).EndInit();
            ((ISupportInitialize) this.pic_Insert).EndInit();
            this.grpbox_UsedCom.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_UsedCom).EndInit();
            this.grpbox_Component.ResumeLayout(false);
            this.grpbox_Component.PerformLayout();
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void pic_Insert_Click(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه/کالا مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Count.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.txt_Count.Focus();
            }
            else if (int.Parse(this.txt_Count.Text) <= 0)
            {
                MessageBox.Show("تعداد قطعه/کالا مورد نیاز باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    int num = Convert.ToInt32(this.dgv_Com.CurrentRow.Cells[1].Value);
                    int num2 = int.Parse(Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value)) - int.Parse(this.txt_Count.Text);
                    int num3 = Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component where ID =" + num));
                    if (num2 < 0)
                    {
                        MessageBox.Show("تعداد موجود این قطعه/کالا 0 عدد می باشد.موجودی این کالا برای فروش کافی نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        if (num3 <= 0)
                        {
                            MessageBox.Show("این کالا توسط کاربر دیگری در شبکه فروخته شده است و تعداد موجود فعلی آن در بانک اطلاعاتی 0 عدد میباشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                        }
                        else
                        {
                            this.dgv_Com.Focus();
                            double num4 = this.double_0 * Convert.ToDouble(this.txt_Count.Text);
                            double num5 = this.double_1 * Convert.ToDouble(this.txt_Count.Text);
                            this.dgv_UsedCom.Rows.Add();
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[2].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[6].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[6].Value = Convert.ToString(num4);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[7].Value = Convert.ToString(num5);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = num2;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                            double num6 = 0.0;
                            for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                            {
                                if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                                {
                                    num6 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                                }
                            }
                            this.txt_ComCost.Text = num6.ToString();
                        }
                        this.string_15 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void pic_Unsert_Click(object sender, EventArgs e)
        {
            if (this.dgv_UsedCom.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه مورد نظر برای برگرداندن را از لیست قطعات انتخابی برای فروش مشخص نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    string str = this.dgv_UsedCom.SelectedRows[0].Cells[1].Value.ToString();
                    this.dgv_Com.Focus();
                    this.txt_Component.Text = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}'", str);
                    this.Refresh();
                    this.dgv_Com.CurrentCell = this.dgv_Com[0, 0];
                    this.dgv_Com.Rows[0].Selected = true;
                    int num = int.Parse(Convert.ToString(this.dgv_UsedCom.SelectedRows[0].Cells[3].Value)) + int.Parse(Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value));
                    int num2 = Convert.ToInt32(this.dgv_UsedCom.CurrentRow.Cells[1].Value);
                    string str2 = "1";
                    int num3 = 0;
                    int num4 = 0;
                    do
                    {
                        try
                        {
                            num3++;
                            num4 = Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK) where ID =" + num2));
                            str2 = "2";
                        }
                        catch
                        {
                            if (num3 > 10)
                            {
                                MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                str2 = "2";
                                return;
                            }
                        }
                    }
                    while (str2 == "1");
                    this.dgv_Com.SelectedRows[0].Cells[3].Value = num;
                    if (num4 <= 0)
                    {
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                    }
                    this.dgv_UsedCom.Rows.Remove(this.dgv_UsedCom.CurrentRow);
                    this.dgv_UsedCom.ClearSelection();
                    this.dgv_Com.ClearSelection();
                    this.dgv_Com.Refresh();
                    double num5 = 0.0;
                    for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                    {
                        if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                        {
                            num5 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                        }
                    }
                    this.txt_ComCost.Text = num5.ToString();
                    this.string_15 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str);
                }
                catch (Exception exception)
                {
                    string str3 = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str3);
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                this.Refresh();
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.comboBox1);
                this.comboBox1.Items.AddRange(new string[] { "تمامی قطعات" });
                this.txt_servicecost.Text = this.string_2;
                this.Refresh();
            }
            catch (Exception exception)
            {
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                this.Refresh();
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_ComCost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_ComCost.Text != string.Empty)
            {
                this.txt_ComCost.Text = string.Format("{0:N0}", double.Parse(this.txt_ComCost.Text.Replace(",", "")));
                this.txt_ComCost.Select(this.txt_ComCost.TextLength, 0);
            }
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.Text == "")
                {
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_1.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    if (this.int_0 == 0)
                    {
                        this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                        this.int_0 = 1;
                    }
                    this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_servicecost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_servicecost.Text != string.Empty)
            {
                this.txt_servicecost.Text = string.Format("{0:N0}", double.Parse(this.txt_servicecost.Text.Replace(",", "")));
                this.txt_servicecost.Select(this.txt_servicecost.TextLength, 0);
            }
        }

        public string Data_comcostf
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

        public string Data_comstprice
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

        public string Data_jRCcost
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

        public string Data_lblmakhfiCom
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

        public string Data_maxsoodcom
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

        public string Data_maxsoodcomamount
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

        public string Data_ojratf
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

        public string Data_servicescostf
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

        public string Data_totalcostf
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

        public string Datamandeh1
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

        public string Dataoldservicecost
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

        public string Dataoldservices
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

        public string DataOrderID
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

        public string Datarprdate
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

        public string DataRprman_ID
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

        public string Datatakhfif1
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
    }
}

