namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Engine;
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

    public class Frm_Backfaktor : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private BindingSource bindingSource_4;
        private RadButton btn_edittakhfif;
        private RadButton btn_Enseraf;
        private RadButton btn_enstakhfif;
        private RadButton btn_hazf;
        private RadButton btn_savetakhfif;
        private RadButton btn_Sbt;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn Com_ID;
        private DataGridViewTextBoxColumn Com_TPPrice;
        private DataGridViewTextBoxColumn Com_TSPrice;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComName;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        public string ctmid1;
        public string ctmname1;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Com;
        private double double_0;
        private double double_1;
        private FaktorTabelTableAdapter faktorTabelTableAdapter_0;
        private GClass6 gclass6_0;
        private GroupBox grpbox_Component;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        public string idfaktor;
        private DataGridViewTextBoxColumn IDFaktor;
        private LabelX labelX1;
        private LabelX lbl_backtakhfif;
        private Label lbl_rial;
        private Label lbl_takhfif;
        private TextBox lblmakhfiCom;
        private ListBox listBox1;
        private DataGridViewTextBoxColumn Radif;
        private StiReport stiReport_0;
        private string string_0;
        private string string_1;
        private TextBox txt_takhfif;

        public Frm_Backfaktor()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.ctmid1 = "";
            this.ctmname1 = "";
            this.idfaktor = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void btn_edittakhfif_Click(object sender, EventArgs e)
        {
            try
            {
                this.double_1 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Text1 FROM IDFaktor where ID = " + this.string_0));
            }
            catch
            {
                this.double_1 = 0.0;
            }
            this.btn_enstakhfif.Visible = true;
            this.btn_savetakhfif.Visible = true;
            this.txt_takhfif.Visible = true;
            this.lbl_backtakhfif.Visible = true;
            this.lbl_rial.Visible = true;
            this.lbl_backtakhfif.Visible = true;
            this.txt_takhfif.Text = this.double_1.ToString();
            this.btn_Sbt.Enabled = false;
            this.btn_Enseraf.Enabled = false;
            this.btn_hazf.Enabled = false;
            this.btn_edittakhfif.Enabled = false;
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_enstakhfif_Click(object sender, EventArgs e)
        {
            this.btn_savetakhfif.Visible = false;
            this.btn_enstakhfif.Visible = false;
            this.txt_takhfif.Visible = false;
            this.lbl_backtakhfif.Visible = false;
            this.lbl_rial.Visible = false;
            this.lbl_backtakhfif.Visible = false;
            this.btn_Sbt.Enabled = true;
            this.btn_Enseraf.Enabled = true;
            this.btn_hazf.Enabled = true;
            this.btn_edittakhfif.Enabled = true;
        }

        private void btn_hazf_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("با حذف فاکتور،موجودی قطعات انبار به صورت خودکار اصلاح می گردد\r\nآیا برای حذف فاکتور مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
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
                Class13.Class14 class2 = new Class13.Class14();
                string str = "بابت اصلاح موجودی صندوق به دلیل حذف فاکتور شماره " + this.idfaktor;
                double num = 0.0;
                try
                {
                    for (int i = 0; i < this.dgv_Com.Rows.Count; i++)
                    {
                        if (this.dgv_Com.RowCount > 0)
                        {
                            string s = System.Convert.ToString(this.dgv_Com.Rows[i].Cells[1].Value);
                            int num3 = System.Convert.ToInt32(this.dgv_Com.Rows[i].Cells[8].Value);
                            int num5 = System.Convert.ToInt32(this.dgv_Com.Rows[i].Cells[3].Value);
                            if (s != "0")
                            {
                                int num6 = 0;
                                reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + int.Parse(s) + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num6 = System.Convert.ToInt32(reader["Com_Count"]);
                                }
                                reader.Close();
                                int num7 = num6 + num5;
                                command.CommandText = string.Concat(new object[] { "update Component set Com_Count='", num7, "' WHERE ID=", int.Parse(s) });
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                            }
                            command.CommandText = "DELETE FROM FaktorTabel where ID=" + num3 + " ";
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                        }
                    }
                    num = 0.0;
                    class2.method_0(string.Concat(new object[] { "update IDFaktor set FPrice='", num, "' WHERE ID=", int.Parse(this.string_0) }));
                    double num8 = 0.0;
                    try
                    {
                        num8 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Text1 FROM IDFaktor where ID = " + int.Parse(this.string_0) + " "));
                    }
                    catch
                    {
                        num8 = 0.0;
                    }
                    double num9 = (num - this.double_0) + num8;
                    double num10 = 0.0;
                    int num11 = 0;
                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num11 = System.Convert.ToInt32(reader[0]);
                    }
                    reader.Close();
                    if (num11 > 0)
                    {
                        string str3 = "";
                        double num12 = 0.0;
                        try
                        {
                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str3 = reader[0].ToString();
                            }
                            reader.Close();
                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str3 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num12 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                            }
                            reader.Close();
                        }
                        catch
                        {
                            num12 = 0.0;
                        }
                        num10 = (System.Convert.ToDouble(num9) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num12);
                    }
                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", this.ctmid1, ", N'", this.ctmname1, "', '", num9, "', '", this.string_1, "', '3', N'", str, "', '', N'", 0, "', '0', N'", num10, "' )" });
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    int num13 = 0;
                    try
                    {
                        double num14 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num14 = System.Convert.ToDouble(reader["TMoney"]);
                        }
                        reader.Close();
                        double num15 = num14 + num9;
                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num15) + "'  WHERE ID= 1 ";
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
                        if (num9 > 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num9, " ریال را به صورت دستی به صندوق اضافه نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        if (num9 < 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num9, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        num13 = 1;
                    }
                    if (num13 != 1)
                    {
                        if (num9 > 0.0)
                        {
                            MessageBox.Show("مبلغ مابه التفاوت  به صندوق اضافه شد");
                        }
                        if (num9 < 0.0)
                        {
                            MessageBox.Show("مبلغ مابه التفاوت  از صندوق کسر شد");
                        }
                    }
                    transaction.Commit();
                    connection.Close();
                    this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                    try
                    {
                        this.bindingSource_3.Filter = string.Format("Convert(IDFaktor, 'System.String') LIKE '{0}'", this.string_0);
                    }
                    catch
                    {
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
                    MessageBox.Show(exception2.Message + "خطای غیرمنتظره در ثبت تعداد قطعات-عملیات کنسل شد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                try
                {
                    connection.Open();
                    transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                    string str4 = this.string_0;
                    double num16 = 0.0;
                    string str5 = this.ctmid1;
                    string str6 = this.ctmname1;
                    double num17 = 0.0;
                    double num18 = 0.0;
                    int num19 = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str5, " and Vosool = ", 0, " and ID_Essential = ", str4, " and Order_ID = ", int.Parse(str4) })));
                    if (System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT COUNT(*) FROM Check1 where Receipt = ", 0, " and Ctm_ID = ", str5, " and Type = 1 and ID_Essential = ", str4 }))) > 0)
                    {
                        string str7 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Check1 where Receipt = ", 0, " and Ctm_ID = ", str5, " and Type = 1 and ID_Essential = ", str4 }));
                        num18 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Check1 where ID = " + str7));
                        this.class2_0.method_1("DELETE FROM Check1 where ID=" + str7 + " ");
                    }
                    if (num19 > 0)
                    {
                        string str8 = this.class2_0.method_5(string.Concat(new object[] { "SELECT id FROM Bedehkar_Bestankar where Bedehkar = ", 1, " and Ctm_ID = ", str5, " and Vosool = ", 0, " and ID_Essential = ", str4, " and Order_ID = ", int.Parse(str4) }));
                        num17 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Bedehkar_Bestankar where ID = " + str8));
                        this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + str8 + " ");
                    }
                    double num21 = (num16 - num17) - num18;
                    command.CommandText = "DELETE FROM FaktorTabel where IDFaktor=" + str4 + " ";
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    command.CommandText = "DELETE FROM IDFaktor where ID=" + str4 + " ";
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    double num22 = System.Convert.ToDouble(num21) * -1.0;
                    try
                    {
                        double num23 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num23 = System.Convert.ToDouble(reader["TMoney"]);
                        }
                        reader.Close();
                        double num24 = num23 - num21;
                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num24) + "'  WHERE ID= 1 ";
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
                        if (num21 > 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception3, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num21, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        if (num21 < 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception3, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num21, " ریال را به صورت دستی به صندوق اضافه نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    double num25 = 0.0;
                    int num26 = 0;
                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num26 = System.Convert.ToInt32(reader[0]);
                    }
                    reader.Close();
                    if (num26 > 0)
                    {
                        string str9 = "";
                        double num27 = 0.0;
                        try
                        {
                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str9 = reader[0].ToString();
                            }
                            reader.Close();
                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str9 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num27 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                            }
                            reader.Close();
                        }
                        catch
                        {
                            num27 = 0.0;
                        }
                        num25 = (System.Convert.ToDouble(num22) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num27);
                    }
                    if (num21 > 0.0)
                    {
                        command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", str5, ", N'", str6, "', '", num22, "', '", this.string_1, "', '3', N'", str, "', '', N'", 0, "', '0', N'", num25, "' )" });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                    }
                    if (num21 < 0.0)
                    {
                        command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Bestankar,Mandeh_Final) VALUES (", str5, ", N'", str6, "', '", num22, "', '", this.string_1, "', '3', N'", str, "', '0', N'", num25, "' )" });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                    }
                    transaction.Commit();
                    connection.Close();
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
                    string str14 = "حذف فاکتور فروش کالا شماره " + this.string_0;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                    MessageBox.Show("حذف فاکتور با موفقیت انجام شد");
                    base.Close();
                }
                catch
                {
                    MessageBox.Show("اقلام فاکتور حذف شد-برای حذف کل فاکتور مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_savetakhfif_Click(object sender, EventArgs e)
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
            try
            {
                string str = "اصلاح تخفیف فاکتور شماره " + this.string_0;
                string str2 = this.ctmid1;
                string str3 = this.ctmname1;
                double num = 0.0;
                try
                {
                    num = System.Convert.ToDouble(this.txt_takhfif.Text.Replace(",", string.Empty).Trim());
                }
                catch
                {
                    num = 0.0;
                }
                if (this.double_1 != num)
                {
                    double num2 = this.double_1 - num;
                    new Class13.Class14().method_0("update IDFaktor set Text1= '" + System.Convert.ToString(num) + "'  WHERE ID= " + this.string_0 + "  ");
                    try
                    {
                        double num3 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num3 = System.Convert.ToDouble(reader["TMoney"]);
                        }
                        reader.Close();
                        double num4 = num3 + num2;
                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num4) + "'  WHERE ID= 1 ";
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
                        if (num2 > 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num2, " ریال را به صورت دستی به صندوق اضافه نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        if (num2 < 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num2, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    try
                    {
                        double num5 = 0.0;
                        int num6 = 0;
                        reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num6 = System.Convert.ToInt32(reader[0]);
                        }
                        reader.Close();
                        if (num6 > 0)
                        {
                            string str4 = "";
                            double num7 = 0.0;
                            try
                            {
                                reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    str4 = reader[0].ToString();
                                }
                                reader.Close();
                                reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str4 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num7 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                }
                                reader.Close();
                            }
                            catch
                            {
                                num7 = 0.0;
                            }
                            num5 = (System.Convert.ToDouble(num2) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num7);
                        }
                        command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", str2, ", N'", str3, "', '", num2, "', '", this.string_1, "', '3', N'", str, "', '', N'", 0, "', '0', N'", num5, "' )" });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        transaction.Commit();
                        connection.Close();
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
                        if (num2 > 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception2, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num2, " ریال را به صورت دستی به صندوق اضافه نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        if (num2 < 0.0)
                        {
                            MessageBox.Show(string.Concat(new object[] { exception2, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num2, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
                MessageBox.Show("ویرایش تخفیف این فاکتور با موفقیت انجام شد\r\n////موجودی صندوق اصلاح گردید", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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
                string str9 = "اصلاح تخفیف فاکتور فروش کالا شماره " + this.string_0;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                base.Close();
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "ویرایش انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.btn_savetakhfif.Visible = false;
            this.btn_enstakhfif.Visible = false;
            this.txt_takhfif.Visible = false;
            this.lbl_backtakhfif.Visible = false;
            this.lbl_rial.Visible = false;
            this.lbl_backtakhfif.Visible = false;
            this.btn_Sbt.Enabled = true;
            this.btn_Enseraf.Enabled = true;
            this.btn_hazf.Enabled = true;
            this.btn_edittakhfif.Enabled = true;
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            Class13.Class14 class2 = new Class13.Class14();
            string str = "اصلاح سود فروش قطعه/کالا(ویرایش فاکتور) " + this.idfaktor;
            double num = 0.0;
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
            try
            {
                for (int i = 0; i < this.dgv_Com.Rows.Count; i++)
                {
                    if (this.dgv_Com.RowCount > 0)
                    {
                        System.Convert.ToInt32(this.dgv_Com.Rows[i].Cells[0].Value);
                        string s = System.Convert.ToString(this.dgv_Com.Rows[i].Cells[1].Value);
                        int num3 = System.Convert.ToInt32(this.dgv_Com.Rows[i].Cells[8].Value);
                        int num4 = System.Convert.ToInt32(this.dgv_Com.Rows[i].Cells[3].Value);
                        int num6 = System.Convert.ToInt32(this.listBox1.Items[i]) - num4;
                        double num7 = System.Convert.ToDouble(this.dgv_Com.Rows[i].Cells[5].Value);
                        double num8 = System.Convert.ToDouble(this.dgv_Com.Rows[i].Cells[7].Value);
                        double num9 = System.Convert.ToDouble(this.dgv_Com.Rows[i].Cells[6].Value);
                        if (s != "0")
                        {
                            int num10 = 0;
                            reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + int.Parse(s) + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num10 = System.Convert.ToInt32(reader["Com_Count"]);
                            }
                            reader.Close();
                            int num11 = num10 + num6;
                            command.CommandText = string.Concat(new object[] { "update Component set Com_Count='", num11, "' WHERE ID=", int.Parse(s) });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                        }
                        if (num4 == 0)
                        {
                            command.CommandText = "DELETE FROM FaktorTabel where ID=" + num3 + " ";
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                        }
                        else
                        {
                            command.CommandText = string.Concat(new object[] { "update FaktorTabel set Com_Count='", num4, "',Com_PPrice= N'", num7, "',Com_TPPrice= N'", num8, "',Com_TSPrice= N'", num9, "' WHERE ID=", num3 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                        }
                    }
                }
                for (int j = 0; j < this.dgv_Com.Rows.Count; j++)
                {
                    num += System.Convert.ToDouble(this.dgv_Com.Rows[j].Cells[7].Value);
                }
                class2.method_0(string.Concat(new object[] { "update IDFaktor set FPrice='", num, "' WHERE ID=", int.Parse(this.string_0) }));
                double num13 = num - this.double_0;
                double num14 = 0.0;
                if (System.Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM CashAccount ")) > 0)
                {
                    string str3 = "";
                    double num16 = 0.0;
                    try
                    {
                        reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            str3 = reader[0].ToString();
                        }
                        reader.Close();
                        reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str3 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num16 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                        }
                        reader.Close();
                    }
                    catch
                    {
                        num16 = 0.0;
                    }
                    num14 = (System.Convert.ToDouble(num13) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num16);
                }
                command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", this.ctmid1, ", N'", this.ctmname1, "', '", num13, "', '", this.string_1, "', '3', N'", str, "', '', N'", 0, "', '0', N'", num14, "' )" });
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                int num17 = 0;
                try
                {
                    double num18 = 0.0;
                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num18 = System.Convert.ToDouble(reader["TMoney"]);
                    }
                    reader.Close();
                    double num19 = num18 + num13;
                    command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num19) + "'  WHERE ID= 1 ";
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    transaction.Commit();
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
                    if (num13 > 0.0)
                    {
                        MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num13, " ریال را به صورت دستی به صندوق اضافه نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    if (num13 < 0.0)
                    {
                        MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num13, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    num17 = 1;
                }
                if (num17 != 1)
                {
                    if (num13 > 0.0)
                    {
                        MessageBox.Show("پردازش با موفقیت انجام شد-مبلغ مابه التفاوت  به صندوق اضافه شد");
                    }
                    if (num13 < 0.0)
                    {
                        MessageBox.Show("پردازش با موفقیت انجام شد-مبلغ مابه التفاوت  از صندوق کسر شد");
                    }
                }
                this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                try
                {
                    this.bindingSource_3.Filter = string.Format("Convert(IDFaktor, 'System.String') LIKE '{0}'", this.string_0);
                }
                catch
                {
                }
                for (int k = 0; k < this.dgv_Com.Rows.Count; k++)
                {
                    int num21 = System.Convert.ToInt32(this.dgv_Com.Rows[k].Cells[8].Value);
                    class2.method_0(string.Concat(new object[] { "update FaktorTabel set Radif='", k + 1, "' WHERE ID=", num21 }));
                }
                this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                try
                {
                    this.bindingSource_3.Filter = string.Format("Convert(IDFaktor, 'System.String') LIKE '{0}'", this.string_0);
                }
                catch
                {
                }
                this.double_0 = num;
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
                string str8 = "ویرایش فاکتور فروش کالا شماره " + this.string_0;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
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
                MessageBox.Show(exception2.Message + "خطای غیرمنتظره--عملیات انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Sbt_MouseEnter(object sender, EventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void dgv_Com_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.dgv_Com.CurrentCell.ColumnIndex == 5)
            {
                this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value = 0;
            }
        }

        private void dgv_Com_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                double num = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[3].Value);
                double num2 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[4].Value);
                double num3 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value);
                double num4 = num2 * num;
                double num5 = num3 * num;
                this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value = num4;
                this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[7].Value = num5;
            }
            catch (Exception)
            {
                MessageBox.Show("شما مقدار قابل قبولی برای این قطعه وارد ننموده اید لطفا اصلاح نمایید.در صورتی که اصلاح ننمایید با خطاهای جبران ناپذیری روبرو خواهید شد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 7) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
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

        private void Frm_Backfaktor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Backfaktor_Load(object sender, EventArgs e)
        {
            this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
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
                this.string_1 = str3;
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("لطفا قبل از ثبت تعمیر اقدامات زیر را انجام دهید:\r\n1-ثبت تعمیرکار ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                base.Close();
            }
            try
            {
                this.bindingSource_3.Filter = string.Format("Convert(IDFaktor, 'System.String') LIKE '{0}'", this.string_0);
            }
            catch
            {
            }
            try
            {
                this.listBox1.Items.Clear();
                for (int i = 0; i < this.dgv_Com.Rows.Count; i++)
                {
                    this.listBox1.Items.Add(System.Convert.ToString(this.dgv_Com.Rows[i].Cells[3].Value));
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
                base.Close();
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Backfaktor));
            this.grpbox_Component = new GroupBox();
            this.dgv_Com = new DataGridView();
            this.Radif = new DataGridViewTextBoxColumn();
            this.Com_ID = new DataGridViewTextBoxColumn();
            this.ComName = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Com_TSPrice = new DataGridViewTextBoxColumn();
            this.Com_TPPrice = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.IDFaktor = new DataGridViewTextBoxColumn();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.lblmakhfiCom = new TextBox();
            this.stiReport_0 = new StiReport();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.listBox1 = new ListBox();
            this.bindingSource_4 = new BindingSource(this.icontainer_0);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.gclass6_0 = new GClass6();
            this.faktorTabelTableAdapter_0 = new FaktorTabelTableAdapter();
            this.labelX1 = new LabelX();
            this.btn_hazf = new RadButton();
            this.btn_edittakhfif = new RadButton();
            this.lbl_backtakhfif = new LabelX();
            this.btn_enstakhfif = new RadButton();
            this.btn_savetakhfif = new RadButton();
            this.lbl_rial = new Label();
            this.txt_takhfif = new TextBox();
            this.lbl_takhfif = new Label();
            this.grpbox_Component.SuspendLayout();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.bindingSource_4).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.btn_hazf.BeginInit();
            this.btn_edittakhfif.BeginInit();
            this.btn_enstakhfif.BeginInit();
            this.btn_savetakhfif.BeginInit();
            base.SuspendLayout();
            this.grpbox_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Component.Controls.Add(this.dgv_Com);
            this.grpbox_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Component.Location = new Point(6, 0x8b);
            this.grpbox_Component.Name = "grpbox_Component";
            this.grpbox_Component.Size = new Size(0x33f, 0x1bc);
            this.grpbox_Component.TabIndex = 3;
            this.grpbox_Component.TabStop = false;
            this.grpbox_Component.Text = "ویرایش اقلام فاکتور";
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.Radif, this.Com_ID, this.ComName, this.comCountDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.Com_TSPrice, this.Com_TPPrice, this.iDDataGridViewTextBoxColumn1, this.IDFaktor });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_3;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(6, 0x1c);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.RowHeadersVisible = false;
            this.dgv_Com.RowHeadersWidth = 30;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style2;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x333, 0x196);
            this.dgv_Com.TabIndex = 4;
            this.dgv_Com.CellBeginEdit += new DataGridViewCellCancelEventHandler(this.dgv_Com_CellBeginEdit);
            this.dgv_Com.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_Com_CellEndEdit);
            this.dgv_Com.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Com_CellFormatting);
            this.Radif.DataPropertyName = "Radif";
            this.Radif.HeaderText = "ردیف";
            this.Radif.Name = "Radif";
            this.Radif.ReadOnly = true;
            this.Com_ID.DataPropertyName = "Com_ID";
            this.Com_ID.HeaderText = "کد کالا";
            this.Com_ID.Name = "Com_ID";
            this.Com_ID.ReadOnly = true;
            this.ComName.DataPropertyName = "ComName";
            this.ComName.HeaderText = "نام کالا";
            this.ComName.Name = "ComName";
            this.ComName.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comCountDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.Width = 60;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comSPriceDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.Width = 110;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPPriceDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.Com_TSPrice.DataPropertyName = "Com_TSPrice";
            this.Com_TSPrice.HeaderText = "جمع قیمت خرید";
            this.Com_TSPrice.Name = "Com_TSPrice";
            this.Com_TSPrice.ReadOnly = true;
            this.Com_TSPrice.Width = 120;
            this.Com_TPPrice.DataPropertyName = "Com_TPPrice";
            this.Com_TPPrice.HeaderText = "جمع قیمت فروش";
            this.Com_TPPrice.Name = "Com_TPPrice";
            this.Com_TPPrice.ReadOnly = true;
            this.Com_TPPrice.Width = 120;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn1.DefaultCellStyle = style6;
            this.iDDataGridViewTextBoxColumn1.HeaderText = "کد ردیف";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.IDFaktor.DataPropertyName = "IDFaktor";
            this.IDFaktor.HeaderText = "کد فاکتور";
            this.IDFaktor.Name = "IDFaktor";
            this.IDFaktor.ReadOnly = true;
            this.bindingSource_3.DataMember = "FaktorTabel";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.lblmakhfiCom.Location = new Point(0x344, 0x319);
            this.lblmakhfiCom.Multiline = true;
            this.lblmakhfiCom.Name = "lblmakhfiCom";
            this.lblmakhfiCom.Size = new Size(0x199, 0x57);
            this.lblmakhfiCom.TabIndex = 6;
            this.lblmakhfiCom.Visible = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "e38c8ec15a27495382ef9bfb7f598fd6";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xda, 0x24d);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 13;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Anchor = AnchorStyles.Bottom;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x21e, 0x24d);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 12;
            this.btn_Sbt.Text = "ذخیره تغییرات";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.btn_Sbt.MouseEnter += new EventHandler(this.btn_Sbt_MouseEnter);
            this.bindingSource_2.DataMember = "IDFaktor";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new Point(0x1ed, 0x2f3);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new Size(0xb2, 0x86);
            this.listBox1.TabIndex = 15;
            this.listBox1.Visible = false;
            this.bindingSource_4.DataMember = "FaktorTabel";
            this.bindingSource_4.DataSource = this.databaseDataSet_0;
            this.bindingSource_1.DataMember = "Customers";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.customersTableAdapter_0.ClearBeforeFill = true;
            this.gclass6_0.ClearBeforeFill = true;
            this.faktorTabelTableAdapter_0.ClearBeforeFill = true;
            this.labelX1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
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
            this.labelX1.Location = new Point(0x2a, 12);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x2f2, 0x6b);
            this.labelX1.TabIndex = 0x10;
            this.labelX1.Text = manager.GetString("labelX1.Text");
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.btn_hazf.Anchor = AnchorStyles.Bottom;
            this.btn_hazf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_hazf.Location = new Point(0x1c5, 0x24d);
            this.btn_hazf.Name = "btn_hazf";
            this.btn_hazf.Size = new Size(0x53, 0x1f);
            this.btn_hazf.TabIndex = 13;
            this.btn_hazf.Text = "حذف کل فاکتور";
            this.btn_hazf.Click += new EventHandler(this.btn_hazf_Click);
            this.btn_edittakhfif.Anchor = AnchorStyles.Bottom;
            this.btn_edittakhfif.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_edittakhfif.Location = new Point(0x133, 0x24d);
            this.btn_edittakhfif.Name = "btn_edittakhfif";
            this.btn_edittakhfif.Size = new Size(140, 0x1f);
            this.btn_edittakhfif.TabIndex = 14;
            this.btn_edittakhfif.Text = "ویرایش تخفیف این فاکتور";
            this.btn_edittakhfif.Click += new EventHandler(this.btn_edittakhfif_Click);
            this.lbl_backtakhfif.Anchor = AnchorStyles.Bottom;
            this.lbl_backtakhfif.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.lbl_backtakhfif.BackgroundStyle.BorderBottomColor = Color.Red;
            this.lbl_backtakhfif.BackgroundStyle.BorderBottomWidth = 1;
            this.lbl_backtakhfif.BackgroundStyle.BorderColor = Color.Red;
            this.lbl_backtakhfif.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.lbl_backtakhfif.BackgroundStyle.BorderLeftColor = Color.Red;
            this.lbl_backtakhfif.BackgroundStyle.BorderLeftWidth = 1;
            this.lbl_backtakhfif.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.lbl_backtakhfif.BackgroundStyle.BorderRightColor = Color.Red;
            this.lbl_backtakhfif.BackgroundStyle.BorderRightWidth = 1;
            this.lbl_backtakhfif.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.lbl_backtakhfif.BackgroundStyle.BorderTopColor = Color.Red;
            this.lbl_backtakhfif.BackgroundStyle.BorderTopWidth = 1;
            this.lbl_backtakhfif.BackgroundStyle.CornerType = eCornerType.Square;
            this.lbl_backtakhfif.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_backtakhfif.Location = new Point(0x89, 0x1d7);
            this.lbl_backtakhfif.Name = "lbl_backtakhfif";
            this.lbl_backtakhfif.Size = new Size(0x238, 0x81);
            this.lbl_backtakhfif.TabIndex = 0x40;
            this.lbl_backtakhfif.TextAlignment = StringAlignment.Center;
            this.lbl_backtakhfif.Visible = false;
            this.lbl_backtakhfif.WordWrap = true;
            this.btn_enstakhfif.Anchor = AnchorStyles.Bottom;
            this.btn_enstakhfif.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_enstakhfif.Location = new Point(0x151, 580);
            this.btn_enstakhfif.Name = "btn_enstakhfif";
            this.btn_enstakhfif.Size = new Size(0xb3, 0x1f);
            this.btn_enstakhfif.TabIndex = 0x45;
            this.btn_enstakhfif.Text = "انصراف";
            this.btn_enstakhfif.Visible = false;
            this.btn_enstakhfif.Click += new EventHandler(this.btn_enstakhfif_Click);
            this.btn_savetakhfif.Anchor = AnchorStyles.Bottom;
            this.btn_savetakhfif.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_savetakhfif.Location = new Point(0x151, 0x21e);
            this.btn_savetakhfif.Name = "btn_savetakhfif";
            this.btn_savetakhfif.Size = new Size(0xb3, 0x1f);
            this.btn_savetakhfif.TabIndex = 0x44;
            this.btn_savetakhfif.Text = "ذخیره و اعمال تخفیف وارد شده";
            this.btn_savetakhfif.Visible = false;
            this.btn_savetakhfif.Click += new EventHandler(this.btn_savetakhfif_Click);
            this.lbl_rial.Anchor = AnchorStyles.Bottom;
            this.lbl_rial.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_rial.Location = new Point(0xe1, 0x1f7);
            this.lbl_rial.Name = "lbl_rial";
            this.lbl_rial.Size = new Size(0x67, 0x15);
            this.lbl_rial.TabIndex = 0x43;
            this.lbl_rial.Text = "ریال";
            this.lbl_rial.Visible = false;
            this.txt_takhfif.Anchor = AnchorStyles.Bottom;
            this.txt_takhfif.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_takhfif.Location = new Point(0x151, 500);
            this.txt_takhfif.Name = "txt_takhfif";
            this.txt_takhfif.Size = new Size(0xb3, 30);
            this.txt_takhfif.TabIndex = 0x41;
            this.txt_takhfif.TabStop = false;
            this.txt_takhfif.Text = "0";
            this.txt_takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_takhfif.Visible = false;
            this.txt_takhfif.TextChanged += new EventHandler(this.txt_takhfif_TextChanged);
            this.lbl_takhfif.Anchor = AnchorStyles.Bottom;
            this.lbl_takhfif.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_takhfif.Location = new Point(0x20a, 0x1f7);
            this.lbl_takhfif.Name = "lbl_takhfif";
            this.lbl_takhfif.Size = new Size(0x67, 0x15);
            this.lbl_takhfif.TabIndex = 0x42;
            this.lbl_takhfif.Text = "تخفیف این فاکتور:";
            this.lbl_takhfif.Visible = false;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x34b, 0x270);
            base.Controls.Add(this.btn_enstakhfif);
            base.Controls.Add(this.btn_savetakhfif);
            base.Controls.Add(this.lbl_rial);
            base.Controls.Add(this.txt_takhfif);
            base.Controls.Add(this.lbl_takhfif);
            base.Controls.Add(this.lbl_backtakhfif);
            base.Controls.Add(this.btn_edittakhfif);
            base.Controls.Add(this.btn_hazf);
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.listBox1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.lblmakhfiCom);
            base.Controls.Add(this.grpbox_Component);
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_Backfaktor";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش فاکتورهای صادره";
            base.Load += new EventHandler(this.Frm_Backfaktor_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Backfaktor_KeyDown);
            this.grpbox_Component.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.bindingSource_4).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.btn_hazf.EndInit();
            this.btn_edittakhfif.EndInit();
            this.btn_enstakhfif.EndInit();
            this.btn_savetakhfif.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Com.Focus();
            }
        }

        private void method_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        private void method_3(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void method_4(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void txt_takhfif_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_takhfif.Text != string.Empty)
                {
                    this.txt_takhfif.Text = string.Format("{0:N0}", double.Parse(this.txt_takhfif.Text.Replace(",", "")));
                    this.txt_takhfif.Select(this.txt_takhfif.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        public string datactmid
        {
            get
            {
                return this.ctmid1;
            }
            set
            {
                this.ctmid1 = value;
            }
        }

        public string datactmname
        {
            get
            {
                return this.ctmname1;
            }
            set
            {
                this.ctmname1 = value;
            }
        }

        public string dataidfak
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

        public string dataidfaktor
        {
            get
            {
                return this.idfaktor;
            }
            set
            {
                this.idfaktor = value;
            }
        }

        public double datatotalfak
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
    }
}

