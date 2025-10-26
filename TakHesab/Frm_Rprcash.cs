namespace TakHesab
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Rprcash : Form
    {
        private DataGridView acErwgeoHfU;
        private BindingSource bindingSource_0;
        private RadButton btn_Enteghal;
        private RadButton btn_listpar;
        private RadButton btn_rprbardasht;
        private RadButton btn_totalentegh;
        private Class2 class2_0;
        private ComboBox cmb_cash1;
        private ComboBox cmb_hesab;
        private DatabaseDataSet databaseDataSet_0;
        private double double_0;
        private double double_1;
        private double double_2;
        private double double_3;
        private double double_4;
        private double double_5;
        private double double_6;
        private double double_7;
        private double double_8;
        private double double_9;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private double hrdrtejZxMa;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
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
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_Darsad;
        private Label lbl_darsadKH;
        private Label lbl_darsadsood;
        private Label lbl_rprname;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orderidDataGridViewTextBoxColumn;
        private RadioButton rdb_forooshgah;
        private RadioButton rdb_Pozforooshgah;
        private double rGcrtyhBoj2;
        private SoodcomTableAdapter soodcomTableAdapter_0;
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
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private TextBox txt_com;
        private TextBox txt_Enteghal;
        private TextBox txt_Mpos;
        private TextBox txt_ojrat;
        private TextBox txt_rprbardasht;
        private TextBox txt_rprmande;
        private TextBox txt_rprmandeh2;
        private TextBox txt_rprparda;
        private TextBox txt_rprsahm;
        private TextBox txt_total;

        public Frm_Rprcash()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_14 = "";
            this.string_15 = "";
            this.string_16 = "";
            this.string_17 = "99999";
            this.InitializeComponent();
        }

        private void btn_Enteghal_Click(object sender, EventArgs e)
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
            this.string_15 = str3;
            this.string_16 = DateTime.Now.ToString("T");
            if (this.cmb_cash1.Text != null)
            {
                int num3 = 0;
                int num4 = 0;
                do
                {
                    num3++;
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
                        this.string_0 = this.cmb_cash1.Text.Remove(this.cmb_cash1.Text.IndexOf('-'));
                        this.string_2 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = N'" + this.string_0 + "'");
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            this.string_1 = reader["TMoney"].ToString();
                        }
                        reader.Close();
                        this.double_0 = Convert.ToDouble(this.string_1);
                        this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                        this.lbl_darsadsood.Text = this.string_12;
                        this.lbl_darsadKH.Text = this.string_13;
                        this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                        if (this.string_11 == "")
                        {
                            this.string_11 = "0";
                        }
                        if (this.string_12 == "")
                        {
                            this.string_12 = "0";
                        }
                        if (this.string_13 == "")
                        {
                            this.string_13 = "0";
                        }
                        this.lbl_Darsad.Text = this.string_3;
                        this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                        this.txt_total.Text = this.string_1;
                        this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                        this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                        this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        if (this.string_6 == "")
                        {
                            this.string_6 = "0";
                        }
                        if (this.string_4 == "")
                        {
                            this.string_4 = "0";
                        }
                        if (this.string_5 == "")
                        {
                            this.string_5 = "0";
                        }
                        if (this.string_10 == "")
                        {
                            this.string_10 = "0";
                        }
                        if (this.string_7 == "")
                        {
                            this.string_7 = "0";
                        }
                        if (this.string_9 == "")
                        {
                            this.string_9 = "0";
                        }
                        this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                        this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                        this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                        this.txt_com.Text = this.string_6;
                        this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                        this.txt_rprparda.Text = this.string_7;
                        this.double_2 = Convert.ToDouble(this.string_7);
                        this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                        this.double_3 = Convert.ToDouble(this.string_3);
                        this.double_8 = Convert.ToDouble(this.string_12);
                        this.double_9 = Convert.ToDouble(this.string_13);
                        this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                        this.txt_rprsahm.Text = this.double_4.ToString();
                        this.double_5 = this.double_4 - this.double_2;
                        this.txt_rprmande.Text = this.double_5.ToString();
                        if (this.double_0 > this.double_5)
                        {
                            this.double_6 = this.double_0 - this.double_5;
                        }
                        if (this.double_6 > this.double_0)
                        {
                            this.double_6 = this.double_0;
                        }
                        this.txt_Enteghal.Text = this.double_6.ToString();
                        string str4 = "";
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            str4 = reader["TMoney"].ToString();
                        }
                        reader.Close();
                        double num6 = Convert.ToDouble(str4) + this.double_6;
                        if (this.txt_Enteghal.Text != "0")
                        {
                            double num7 = this.double_0 - this.double_6;
                            command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num7) + "'  where ID= " + this.string_2 + " ";
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", Convert.ToString(num6), "'  where ID= ", 1, " " });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            num4 = 1;
                            connection.Close();
                            double num8 = 0.0;
                            int num9 = 0;
                            reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num9 = Convert.ToInt32(reader[0]);
                            }
                            reader.Close();
                            if (num9 > 0)
                            {
                                string str5 = "";
                                double num10 = 0.0;
                                try
                                {
                                    reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str5 = reader[0].ToString();
                                    }
                                    reader.Close();
                                    reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str5 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num10 = Convert.ToDouble(reader["Mandeh_Final"]);
                                    }
                                    reader.Close();
                                }
                                catch
                                {
                                    num10 = 0.0;
                                }
                                num8 = (Convert.ToDouble(this.double_6) - Convert.ToDouble(0)) + Convert.ToDouble(num10);
                            }
                            string str6 = "واریز به صندوق(انتقال از " + this.lbl_rprname.Text + "به صندوق اصلی فروشگاه)";
                            command.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", this.string_15, "', N'-2', '", str6, "', '", this.double_6, "', 'تراکنش صندوق', '0', '", num8, "', '", 10, "', '", 0, "' )" });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            num4 = 1;
                            connection.Close();
                            MessageBox.Show("مبلغ مورد نظر با موفقیت به صندوق اصلی فروشگاه انتقال یافت");
                        }
                        else
                        {
                            transaction.Commit();
                            num4 = 1;
                            connection.Close();
                            MessageBox.Show("مبلغی برای انتقال وجود ندارد");
                        }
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
                        if (num3 > 5)
                        {
                            num4 = 1;
                            MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
                while (num4 == 0);
            }
            if ((this.txt_Enteghal.Text != "0") && (this.cmb_cash1.Text != null))
            {
                int num11 = 0;
                int num12 = 0;
                do
                {
                    num11++;
                    SqlTransaction transaction2 = null;
                    SqlConnection connection2 = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand command7 = new SqlCommand {
                        Connection = connection2
                    };
                    connection2.Open();
                    transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                    SqlDataReader reader2 = null;
                    try
                    {
                        reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                        while (reader2.Read())
                        {
                            this.string_1 = reader2["TMoney"].ToString();
                        }
                        reader2.Close();
                        this.double_0 = Convert.ToDouble(this.string_1);
                        this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                        this.lbl_darsadsood.Text = this.string_12;
                        this.lbl_darsadKH.Text = this.string_13;
                        this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                        if (this.string_11 == "")
                        {
                            this.string_11 = "0";
                        }
                        if (this.string_12 == "")
                        {
                            this.string_12 = "0";
                        }
                        if (this.string_13 == "")
                        {
                            this.string_13 = "0";
                        }
                        this.lbl_Darsad.Text = this.string_3;
                        this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                        this.txt_total.Text = this.string_1;
                        this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                        this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                        this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        if (this.string_6 == "")
                        {
                            this.string_6 = "0";
                        }
                        if (this.string_4 == "")
                        {
                            this.string_4 = "0";
                        }
                        if (this.string_5 == "")
                        {
                            this.string_5 = "0";
                        }
                        if (this.string_10 == "")
                        {
                            this.string_10 = "0";
                        }
                        if (this.string_7 == "")
                        {
                            this.string_7 = "0";
                        }
                        if (this.string_9 == "")
                        {
                            this.string_9 = "0";
                        }
                        this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                        this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                        this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                        this.txt_com.Text = this.string_6;
                        this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                        this.txt_rprparda.Text = this.string_7;
                        this.double_2 = Convert.ToDouble(this.string_7);
                        this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                        this.double_3 = Convert.ToDouble(this.string_3);
                        this.double_8 = Convert.ToDouble(this.string_12);
                        this.double_9 = Convert.ToDouble(this.string_13);
                        this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                        this.txt_rprsahm.Text = this.double_4.ToString();
                        this.double_5 = this.double_4 - this.double_2;
                        this.txt_rprmande.Text = this.double_5.ToString();
                        if (this.double_0 >= this.double_5)
                        {
                            this.double_6 = this.double_0 - this.double_5;
                        }
                        if (this.double_6 > this.double_0)
                        {
                            this.double_6 = this.double_0;
                        }
                        this.txt_Enteghal.Text = this.double_6.ToString();
                        transaction2.Commit();
                        num12 = 1;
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
                        if (num11 > 5)
                        {
                            num12 = 1;
                        }
                    }
                }
                while (num12 == 0);
            }
        }

        private void btn_listpar_Click(object sender, EventArgs e)
        {
            Frm_Rprpardakht rprpardakht2 = new Frm_Rprpardakht {
                Datarprid = this.string_0
            };
            rprpardakht2.ShowDialog();
        }

        private void btn_rprbardasht_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.rdb_forooshgah.Checked & !this.rdb_Pozforooshgah.Checked)
                {
                    MessageBox.Show("لطفا محل برداشت وجه را مشخص نمایید");
                }
                else if (this.rdb_Pozforooshgah.Checked & (this.cmb_hesab.Text == ""))
                {
                    MessageBox.Show("لطفا حساب موردنظر را مشخص نمایید");
                }
                else if (this.rdb_Pozforooshgah.Checked & (this.cmb_hesab.Text == null))
                {
                    MessageBox.Show("لطفا حساب موردنظر را مشخص نمایید");
                }
                else if ((this.txt_rprbardasht.Text == "") | (this.txt_rprbardasht.Text == "0"))
                {
                    MessageBox.Show("مبلغی برای برداشت وارد نشده است.لطفا مبلغ مورد نظر را وارد کنید");
                }
                else
                {
                    new Class13.Class14();
                    string str = this.txt_rprbardasht.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(str);
                    int num2 = 0;
                    int num3 = 0;
                    do
                    {
                        num2++;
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
                            if (this.rdb_forooshgah.Checked)
                            {
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    this.string_1 = reader["TMoney"].ToString();
                                }
                                reader.Close();
                                this.double_0 = Convert.ToDouble(this.string_1);
                            }
                            else
                            {
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_18 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    this.string_1 = reader["TMoney"].ToString();
                                }
                                reader.Close();
                                this.double_0 = Convert.ToDouble(this.string_1);
                            }
                            if (num > this.double_0)
                            {
                                MessageBox.Show("موجودی صندوق/حساب برای پرداخت سهم اجرت کافی نیست");
                                transaction.Commit();
                                num3 = 1;
                                connection.Close();
                            }
                            else
                            {
                                string str2 = "";
                                if (this.rdb_forooshgah.Checked)
                                {
                                    double num4 = this.double_0 - num;
                                    command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", Convert.ToString(num4), "'  where ID= ", 1, " " });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    this.class2_0.method_1("insert into Otherset (Namemodel, Rprid, Date1) VALUES ('" + str + "', '" + this.string_0 + "', '" + this.string_8 + "')");
                                    double num5 = 0.0;
                                    int num6 = 0;
                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num6 = Convert.ToInt32(reader[0]);
                                    }
                                    reader.Close();
                                    if (num6 > 0)
                                    {
                                        string str3 = "";
                                        double num7 = 0.0;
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
                                                num7 = Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num7 = 0.0;
                                        }
                                        num5 = (Convert.ToDouble(0) - Convert.ToDouble(num)) + Convert.ToDouble(num7);
                                    }
                                    str2 = "برداشت از صندوق(پرداخت اجرت به تعمیرکار  " + this.lbl_rprname.Text + ")";
                                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", this.string_15, "', N'-5', '", str2, "', '0', 'تراکنش صندوق', '", num, "', '", num5, "', '", 20, "', '", 0, "' )" });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    transaction.Commit();
                                    num3 = 1;
                                    connection.Close();
                                }
                                else
                                {
                                    double num8 = this.double_0 - num;
                                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num8) + "'  where ID= " + this.string_18 + " ";
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    this.class2_0.method_1("insert into Otherset (Namemodel, Rprid, Date1) VALUES ('" + str + "', '" + this.string_0 + "', '" + this.string_8 + "')");
                                    double num9 = 0.0;
                                    int num10 = 0;
                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num10 = Convert.ToInt32(reader[0]);
                                    }
                                    reader.Close();
                                    if (num10 > 0)
                                    {
                                        string str4 = "";
                                        double num11 = 0.0;
                                        try
                                        {
                                            reader = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                str4 = reader[0].ToString();
                                            }
                                            reader.Close();
                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str4 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                            while (reader.Read())
                                            {
                                                num11 = Convert.ToDouble(reader["Mandeh_Final"]);
                                            }
                                            reader.Close();
                                        }
                                        catch
                                        {
                                            num11 = 0.0;
                                        }
                                        num9 = (Convert.ToDouble(0) - Convert.ToDouble(num)) + Convert.ToDouble(num11);
                                    }
                                    str2 = "برداشت از حساب(پرداخت اجرت به تعمیرکار  " + this.lbl_rprname.Text + ")";
                                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (-33, N'برداشت از حساب', '0', '", this.string_15, "', '11', N'", str2, "', N'", this.cmb_hesab.Text, "', N'", this.rdb_Pozforooshgah.Checked, "', '", num, "', N'", num9, "' )" });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    transaction.Commit();
                                    num3 = 1;
                                    connection.Close();
                                }
                                this.cmb_hesab.Text = null;
                                this.cmb_hesab.Enabled = false;
                                this.txt_Mpos.Text = "";
                                this.rdb_Pozforooshgah.Checked = false;
                                this.rdb_forooshgah.Checked = false;
                                MessageBox.Show("مبلغ پرداختی به این تعمیرکار با موفقیت ثبت گردید");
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
                                string str9 = str2;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                            }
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
                            if (num2 > 5)
                            {
                                num3 = 1;
                                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num3 == 0);
                    if (this.cmb_cash1.Text != null)
                    {
                        int num14 = 0;
                        int num15 = 0;
                        do
                        {
                            num14++;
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
                                reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    this.string_1 = reader2["TMoney"].ToString();
                                }
                                reader2.Close();
                                this.double_0 = Convert.ToDouble(this.string_1);
                                this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                                this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                                this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                                this.lbl_darsadsood.Text = this.string_12;
                                this.lbl_darsadKH.Text = this.string_13;
                                this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                                if (this.string_11 == "")
                                {
                                    this.string_11 = "0";
                                }
                                if (this.string_12 == "")
                                {
                                    this.string_12 = "0";
                                }
                                if (this.string_13 == "")
                                {
                                    this.string_13 = "0";
                                }
                                this.lbl_Darsad.Text = this.string_3;
                                this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                                this.txt_total.Text = this.string_1;
                                this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                                this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                                this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                if (this.string_6 == "")
                                {
                                    this.string_6 = "0";
                                }
                                if (this.string_4 == "")
                                {
                                    this.string_4 = "0";
                                }
                                if (this.string_5 == "")
                                {
                                    this.string_5 = "0";
                                }
                                if (this.string_10 == "")
                                {
                                    this.string_10 = "0";
                                }
                                if (this.string_7 == "")
                                {
                                    this.string_7 = "0";
                                }
                                if (this.string_9 == "")
                                {
                                    this.string_9 = "0";
                                }
                                this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                                this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                                this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                                this.txt_com.Text = this.string_6;
                                this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                                this.txt_rprparda.Text = this.string_7;
                                this.double_2 = Convert.ToDouble(this.string_7);
                                this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                                this.double_3 = Convert.ToDouble(this.string_3);
                                this.double_8 = Convert.ToDouble(this.string_12);
                                this.double_9 = Convert.ToDouble(this.string_13);
                                this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                                this.txt_rprsahm.Text = this.double_4.ToString();
                                this.double_5 = this.double_4 - this.double_2;
                                this.txt_rprmande.Text = this.double_5.ToString();
                                if (this.double_0 > this.double_5)
                                {
                                    this.double_6 = this.double_0 - this.double_5;
                                }
                                if (this.double_6 > this.double_0)
                                {
                                    this.double_6 = this.double_0;
                                }
                                this.txt_Enteghal.Text = this.double_6.ToString();
                                this.txt_rprbardasht.Text = "0";
                                transaction2.Commit();
                                num15 = 1;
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
                                if (num14 > 5)
                                {
                                    num15 = 1;
                                }
                            }
                        }
                        while (num15 == 0);
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا در اجرای عملیات");
            }
        }

        private void btn_totalentegh_Click(object sender, EventArgs e)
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
            this.string_15 = str3;
            this.string_16 = DateTime.Now.ToString("T");
            if (this.txt_total.Text != "0")
            {
                int num3 = 0;
                int num4 = 0;
                do
                {
                    num3++;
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
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            this.string_1 = reader["TMoney"].ToString();
                        }
                        reader.Close();
                        this.double_0 = Convert.ToDouble(this.string_1);
                        this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                        this.lbl_darsadsood.Text = this.string_12;
                        this.lbl_darsadKH.Text = this.string_13;
                        this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                        if (this.string_11 == "")
                        {
                            this.string_11 = "0";
                        }
                        if (this.string_12 == "")
                        {
                            this.string_12 = "0";
                        }
                        if (this.string_13 == "")
                        {
                            this.string_13 = "0";
                        }
                        this.lbl_Darsad.Text = this.string_3;
                        this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                        this.txt_total.Text = this.string_1;
                        this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                        this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                        this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        if (this.string_6 == "")
                        {
                            this.string_6 = "0";
                        }
                        if (this.string_4 == "")
                        {
                            this.string_4 = "0";
                        }
                        if (this.string_5 == "")
                        {
                            this.string_5 = "0";
                        }
                        if (this.string_10 == "")
                        {
                            this.string_10 = "0";
                        }
                        if (this.string_7 == "")
                        {
                            this.string_7 = "0";
                        }
                        if (this.string_9 == "")
                        {
                            this.string_9 = "0";
                        }
                        this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                        this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                        this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                        this.txt_com.Text = this.string_6;
                        this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                        this.txt_rprparda.Text = this.string_7;
                        this.double_2 = Convert.ToDouble(this.string_7);
                        this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                        this.double_3 = Convert.ToDouble(this.string_3);
                        this.double_8 = Convert.ToDouble(this.string_12);
                        this.double_9 = Convert.ToDouble(this.string_13);
                        this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                        this.txt_rprsahm.Text = this.double_4.ToString();
                        this.double_5 = this.double_4 - this.double_2;
                        this.txt_rprmande.Text = this.double_5.ToString();
                        if (this.double_0 > this.double_5)
                        {
                            this.double_6 = this.double_0 - this.double_5;
                        }
                        this.txt_Enteghal.Text = this.double_6.ToString();
                        string str4 = "";
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            str4 = reader["TMoney"].ToString();
                        }
                        reader.Close();
                        this.double_0 = Convert.ToDouble(this.string_1);
                        double num5 = Convert.ToDouble(this.txt_total.Text.Replace(",", string.Empty).Trim());
                        if (num5 > 0.0)
                        {
                            double num7 = Convert.ToDouble(str4) + num5;
                            command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", 0, "'  where ID= ", this.string_2, " " });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", Convert.ToString(num7), "'  where ID= ", 1, " " });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            double num8 = 0.0;
                            int num9 = 0;
                            reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num9 = Convert.ToInt32(reader[0]);
                            }
                            reader.Close();
                            if (num9 > 0)
                            {
                                string str5 = "";
                                double num10 = 0.0;
                                try
                                {
                                    reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str5 = reader[0].ToString();
                                    }
                                    reader.Close();
                                    reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str5 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        num10 = Convert.ToDouble(reader["Mandeh_Final"]);
                                    }
                                    reader.Close();
                                }
                                catch
                                {
                                    num10 = 0.0;
                                }
                                num8 = (Convert.ToDouble(num5) - Convert.ToDouble(0)) + Convert.ToDouble(num10);
                            }
                            string str6 = "واریز به صندوق(انتقال از " + this.lbl_rprname.Text + "به صندوق اصلی فروشگاه)";
                            command.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", this.string_15, "', N'-2', '", str6, "', '", num5, "', 'تراکنش صندوق', '0', '", num8, "', '", 10, "', '", 0, "' )" });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            num4 = 1;
                            connection.Close();
                            this.txt_Enteghal.Text = "0";
                            MessageBox.Show("مبلغ مورد نظر با موفقیت به صندوق اصلی فروشگاه انتقال یافت");
                        }
                        else
                        {
                            transaction.Commit();
                            num4 = 1;
                            connection.Close();
                            MessageBox.Show("وجه منفی قابل انتقال نیست");
                        }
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
                        if (num3 > 5)
                        {
                            num4 = 1;
                            MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
                while (num4 == 0);
                if (this.cmb_cash1.Text != null)
                {
                    int num11 = 0;
                    int num12 = 0;
                    do
                    {
                        num11++;
                        SqlTransaction transaction2 = null;
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command7 = new SqlCommand {
                            Connection = connection2
                        };
                        connection2.Open();
                        transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                        SqlDataReader reader2 = null;
                        try
                        {
                            this.string_0 = this.cmb_cash1.Text.Remove(this.cmb_cash1.Text.IndexOf('-'));
                            this.string_2 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = N'" + this.string_0 + "'");
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                this.string_1 = reader2["TMoney"].ToString();
                            }
                            reader2.Close();
                            this.double_0 = Convert.ToDouble(this.string_1);
                            this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                            this.lbl_darsadsood.Text = this.string_12;
                            this.lbl_darsadKH.Text = this.string_13;
                            this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                            if (this.string_11 == "")
                            {
                                this.string_11 = "0";
                            }
                            if (this.string_12 == "")
                            {
                                this.string_12 = "0";
                            }
                            if (this.string_13 == "")
                            {
                                this.string_13 = "0";
                            }
                            this.lbl_Darsad.Text = this.string_3;
                            this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                            this.txt_total.Text = this.string_1;
                            this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                            this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                            this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            if (this.string_6 == "")
                            {
                                this.string_6 = "0";
                            }
                            if (this.string_4 == "")
                            {
                                this.string_4 = "0";
                            }
                            if (this.string_5 == "")
                            {
                                this.string_5 = "0";
                            }
                            if (this.string_10 == "")
                            {
                                this.string_10 = "0";
                            }
                            if (this.string_7 == "")
                            {
                                this.string_7 = "0";
                            }
                            if (this.string_9 == "")
                            {
                                this.string_9 = "0";
                            }
                            this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                            this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                            this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                            this.txt_com.Text = this.string_6;
                            this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                            this.txt_rprparda.Text = this.string_7;
                            this.double_2 = Convert.ToDouble(this.string_7);
                            this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                            this.double_3 = Convert.ToDouble(this.string_3);
                            this.double_8 = Convert.ToDouble(this.string_12);
                            this.double_9 = Convert.ToDouble(this.string_13);
                            this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                            this.txt_rprsahm.Text = this.double_4.ToString();
                            this.double_5 = this.double_4 - this.double_2;
                            this.txt_rprmande.Text = this.double_5.ToString();
                            if (this.double_0 >= this.double_5)
                            {
                                this.double_6 = this.double_0 - this.double_5;
                            }
                            if (this.double_6 > this.double_0)
                            {
                                this.double_6 = this.double_0;
                            }
                            this.txt_Enteghal.Text = this.double_6.ToString();
                            transaction2.Commit();
                            num12 = 1;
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
                            if (num11 > 5)
                            {
                                num12 = 1;
                            }
                        }
                    }
                    while (num12 == 0);
                }
            }
            else
            {
                MessageBox.Show("مبلغی برای انتقال وجود ندارد");
            }
        }

        private void cmb_cash1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_cash1.Text != null)
            {
                this.txt_rprmandeh2.ReadOnly = false;
                this.txt_rprmandeh2.BackColor = Color.AliceBlue;
                this.txt_rprmandeh2.ForeColor = Color.FromArgb(0, 0, 0);
                this.txt_rprmandeh2.ReadOnly = true;
                int num = 0;
                int num2 = 0;
                do
                {
                    num++;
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
                        this.string_0 = this.cmb_cash1.Text.Remove(this.cmb_cash1.Text.IndexOf('-'));
                        this.string_2 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID= N'" + this.string_0 + "'");
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            this.string_1 = reader["TMoney"].ToString();
                        }
                        reader.Close();
                        this.double_0 = Convert.ToDouble(this.string_1);
                        this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                        this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                        this.lbl_darsadsood.Text = this.string_12;
                        this.lbl_darsadKH.Text = this.string_13;
                        this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                        if (this.string_11 == "")
                        {
                            this.string_11 = "0";
                        }
                        if (this.string_12 == "")
                        {
                            this.string_12 = "0";
                        }
                        if (this.string_13 == "")
                        {
                            this.string_13 = "0";
                        }
                        this.lbl_Darsad.Text = this.string_3;
                        this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                        this.txt_total.Text = this.string_1;
                        this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                        this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                        this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                        if (this.string_6 == "")
                        {
                            this.string_6 = "0";
                        }
                        if (this.string_4 == "")
                        {
                            this.string_4 = "0";
                        }
                        if (this.string_5 == "")
                        {
                            this.string_5 = "0";
                        }
                        if (this.string_10 == "")
                        {
                            this.string_10 = "0";
                        }
                        if (this.string_7 == "")
                        {
                            this.string_7 = "0";
                        }
                        if (this.string_9 == "")
                        {
                            this.string_9 = "0";
                        }
                        this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                        this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                        this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                        this.txt_com.Text = this.string_6;
                        this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                        this.txt_rprparda.Text = this.string_7;
                        this.double_2 = Convert.ToDouble(this.string_7);
                        this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                        this.double_3 = Convert.ToDouble(this.string_3);
                        this.double_8 = Convert.ToDouble(this.string_12);
                        this.double_9 = Convert.ToDouble(this.string_13);
                        this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                        this.txt_rprsahm.Text = this.double_4.ToString();
                        this.double_5 = this.double_4 - this.double_2;
                        this.txt_rprmande.Text = this.double_5.ToString();
                        if (this.double_0 > this.double_5)
                        {
                            this.double_6 = this.double_0 - this.double_5;
                        }
                        if (this.double_6 > this.double_0)
                        {
                            this.double_6 = this.double_0;
                        }
                        this.txt_Enteghal.Text = this.double_6.ToString();
                        this.btn_Enteghal.Enabled = true;
                        this.btn_listpar.Enabled = true;
                        this.btn_rprbardasht.Enabled = true;
                        this.btn_totalentegh.Enabled = true;
                        this.rdb_forooshgah.Enabled = true;
                        this.rdb_Pozforooshgah.Enabled = true;
                        this.cmb_hesab.Enabled = true;
                        this.txt_Mpos.Enabled = true;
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
                        }
                    }
                }
                while (num2 == 0);
            }
            if (this.txt_total.Text != "0")
            {
                double num3 = 0.0;
                try
                {
                    num3 = Convert.ToDouble(this.txt_total.Text);
                }
                catch
                {
                    num3 = 0.0;
                }
                if (num3 > 0.0)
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
                    this.string_15 = str3;
                    this.string_16 = DateTime.Now.ToString("T");
                    int num6 = 0;
                    int num7 = 0;
                    do
                    {
                        num6++;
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
                        try
                        {
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                this.string_1 = reader2["TMoney"].ToString();
                            }
                            reader2.Close();
                            this.double_0 = Convert.ToDouble(this.string_1);
                            this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                            this.lbl_darsadsood.Text = this.string_12;
                            this.lbl_darsadKH.Text = this.string_13;
                            this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                            if (this.string_11 == "")
                            {
                                this.string_11 = "0";
                            }
                            if (this.string_12 == "")
                            {
                                this.string_12 = "0";
                            }
                            if (this.string_13 == "")
                            {
                                this.string_13 = "0";
                            }
                            this.lbl_Darsad.Text = this.string_3;
                            this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                            this.txt_total.Text = this.string_1;
                            this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                            this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                            this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            if (this.string_6 == "")
                            {
                                this.string_6 = "0";
                            }
                            if (this.string_4 == "")
                            {
                                this.string_4 = "0";
                            }
                            if (this.string_5 == "")
                            {
                                this.string_5 = "0";
                            }
                            if (this.string_10 == "")
                            {
                                this.string_10 = "0";
                            }
                            if (this.string_7 == "")
                            {
                                this.string_7 = "0";
                            }
                            if (this.string_9 == "")
                            {
                                this.string_9 = "0";
                            }
                            this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                            this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                            this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                            this.txt_com.Text = this.string_6;
                            this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                            this.txt_rprparda.Text = this.string_7;
                            this.double_2 = Convert.ToDouble(this.string_7);
                            this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                            this.double_3 = Convert.ToDouble(this.string_3);
                            this.double_8 = Convert.ToDouble(this.string_12);
                            this.double_9 = Convert.ToDouble(this.string_13);
                            this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                            this.txt_rprsahm.Text = this.double_4.ToString();
                            this.double_5 = this.double_4 - this.double_2;
                            this.txt_rprmande.Text = this.double_5.ToString();
                            if (this.double_0 > this.double_5)
                            {
                                this.double_6 = this.double_0 - this.double_5;
                            }
                            this.txt_Enteghal.Text = this.double_6.ToString();
                            string str4 = "";
                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                            while (reader2.Read())
                            {
                                str4 = reader2["TMoney"].ToString();
                            }
                            reader2.Close();
                            this.double_0 = Convert.ToDouble(this.string_1);
                            double num8 = Convert.ToDouble(this.txt_total.Text.Replace(",", string.Empty).Trim());
                            if (num8 > 0.0)
                            {
                                double num10 = Convert.ToDouble(str4) + num8;
                                command3.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", 0, "'  where ID= ", this.string_2, " " });
                                command3.Transaction = transaction2;
                                command3.ExecuteNonQuery();
                                command3.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", Convert.ToString(num10), "'  where ID= ", 1, " " });
                                command3.Transaction = transaction2;
                                command3.ExecuteNonQuery();
                                transaction2.Commit();
                                num7 = 1;
                                connection2.Close();
                                double num11 = 0.0;
                                int num12 = 0;
                                reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader2.Read())
                                {
                                    num12 = Convert.ToInt32(reader2[0]);
                                }
                                reader2.Close();
                                if (num12 > 0)
                                {
                                    string str5 = "";
                                    double num13 = 0.0;
                                    try
                                    {
                                        reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            str5 = reader2[0].ToString();
                                        }
                                        reader2.Close();
                                        reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str5 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                        while (reader2.Read())
                                        {
                                            num13 = Convert.ToDouble(reader2["Mandeh_Final"]);
                                        }
                                        reader2.Close();
                                    }
                                    catch
                                    {
                                        num13 = 0.0;
                                    }
                                    num11 = (Convert.ToDouble(num8) - Convert.ToDouble(0)) + Convert.ToDouble(num13);
                                }
                                string str6 = "واریز به صندوق(انتقال از " + this.lbl_rprname.Text + "به صندوق اصلی فروشگاه)";
                                command3.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", this.string_15, "', N'-2', '", str6, "', '", num8, "', 'تراکنش صندوق', '0', '", num11, "', '", 10, "', '", 0, "' )" });
                                command3.Transaction = transaction2;
                                command3.ExecuteNonQuery();
                                transaction2.Commit();
                                num7 = 1;
                                connection2.Close();
                                this.txt_Enteghal.Text = "0";
                            }
                            else
                            {
                                transaction2.Commit();
                                num7 = 1;
                                connection2.Close();
                            }
                        }
                        catch (Exception exception2)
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
                            if (num6 > 5)
                            {
                                num7 = 1;
                                MessageBox.Show(exception2.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num7 == 0);
                    if (this.cmb_cash1.Text != null)
                    {
                        int num14 = 0;
                        int num15 = 0;
                        do
                        {
                            num14++;
                            SqlTransaction transaction3 = null;
                            SqlConnection connection3 = new SqlConnection {
                                ConnectionString = Class2.string_1
                            };
                            SqlCommand command9 = new SqlCommand {
                                Connection = connection3
                            };
                            connection3.Open();
                            transaction3 = connection3.BeginTransaction(IsolationLevel.RepeatableRead);
                            SqlDataReader reader3 = null;
                            try
                            {
                                this.string_0 = this.cmb_cash1.Text.Remove(this.cmb_cash1.Text.IndexOf('-'));
                                this.string_2 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID= N'" + this.string_0 + "'");
                                reader3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_2 + " ", connection3) { Transaction = transaction3 }.ExecuteReader();
                                while (reader3.Read())
                                {
                                    this.string_1 = reader3["TMoney"].ToString();
                                }
                                reader3.Close();
                                this.double_0 = Convert.ToDouble(this.string_1);
                                this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                                this.string_13 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                                this.string_12 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                                this.lbl_darsadsood.Text = this.string_12;
                                this.lbl_darsadKH.Text = this.string_13;
                                this.string_11 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Number1 = " + this.string_0 + " And Type = 1 ");
                                if (this.string_11 == "")
                                {
                                    this.string_11 = "0";
                                }
                                if (this.string_12 == "")
                                {
                                    this.string_12 = "0";
                                }
                                if (this.string_13 == "")
                                {
                                    this.string_13 = "0";
                                }
                                this.lbl_Darsad.Text = this.string_3;
                                this.lbl_rprname.Text = "صندوق شماره " + this.string_2;
                                this.txt_total.Text = this.string_1;
                                this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                this.string_10 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text3 = " + this.string_0 + " And Tick1 = 1 ");
                                this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Rprid = " + this.string_0 + " ");
                                this.string_9 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                                if (this.string_6 == "")
                                {
                                    this.string_6 = "0";
                                }
                                if (this.string_4 == "")
                                {
                                    this.string_4 = "0";
                                }
                                if (this.string_5 == "")
                                {
                                    this.string_5 = "0";
                                }
                                if (this.string_10 == "")
                                {
                                    this.string_10 = "0";
                                }
                                if (this.string_7 == "")
                                {
                                    this.string_7 = "0";
                                }
                                if (this.string_9 == "")
                                {
                                    this.string_9 = "0";
                                }
                                this.double_1 = Convert.ToDouble(this.string_4) - Convert.ToDouble(this.string_5);
                                this.rGcrtyhBoj2 = Convert.ToDouble(this.double_1) - Convert.ToDouble(this.string_9);
                                this.double_7 = Convert.ToDouble(this.string_5) + Convert.ToDouble(this.string_10);
                                this.txt_com.Text = this.string_6;
                                this.txt_ojrat.Text = this.rGcrtyhBoj2.ToString();
                                this.txt_rprparda.Text = this.string_7;
                                this.double_2 = Convert.ToDouble(this.string_7);
                                this.hrdrtejZxMa = Convert.ToDouble(this.rGcrtyhBoj2) + this.double_7;
                                this.double_3 = Convert.ToDouble(this.string_3);
                                this.double_8 = Convert.ToDouble(this.string_12);
                                this.double_9 = Convert.ToDouble(this.string_13);
                                this.double_4 = (((this.rGcrtyhBoj2 * this.double_3) / 100.0) + ((Convert.ToDouble(this.string_11) * this.double_8) / 100.0)) + ((Convert.ToDouble(this.double_7) * this.double_9) / 100.0);
                                this.txt_rprsahm.Text = this.double_4.ToString();
                                this.double_5 = this.double_4 - this.double_2;
                                this.txt_rprmande.Text = this.double_5.ToString();
                                if (this.double_0 >= this.double_5)
                                {
                                    this.double_6 = this.double_0 - this.double_5;
                                }
                                if (this.double_6 > this.double_0)
                                {
                                    this.double_6 = this.double_0;
                                }
                                this.txt_Enteghal.Text = this.double_6.ToString();
                                transaction3.Commit();
                                num15 = 1;
                                connection3.Close();
                            }
                            catch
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
                                if (num14 > 5)
                                {
                                    num15 = 1;
                                }
                            }
                        }
                        while (num15 == 0);
                    }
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

        private void Frm_Rprcash_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Rprcash_Load(object sender, EventArgs e)
        {
            this.txt_rprbardasht.MaxLength = 0x13;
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
            this.string_15 = str3;
            this.string_16 = DateTime.Now.ToString("T");
            try
            {
                this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_cash1);
                this.string_8 = str3;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "برنامه با مشکل مواجه شده است");
            }
            try
            {
                string str5 = this.class2_0.method_5("SELECT Number1 FROM soodcom where ID = '" + this.class2_0.method_5("SELECT TOP (1) id FROM Soodcom ") + "' ");
                if ((str5 == "") | (str5 == null))
                {
                    str5 = "0";
                }
                if (Convert.ToInt32(str5) <= 0)
                {
                    int num3 = Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Repairman "));
                    if (num3 == 1)
                    {
                        string str6 = this.class2_0.method_5("SELECT TOP (1) id FROM Repairman ");
                        new Class13.Class14().method_0("update Soodcom set Number1= N'" + str6 + "' ");
                    }
                    if (num3 > 1)
                    {
                        this.soodcomTableAdapter_0.Fill(this.databaseDataSet_0.Soodcom);
                        if (this.acErwgeoHfU.RowCount > 0)
                        {
                            for (int i = 0; i < this.acErwgeoHfU.Rows.Count; i++)
                            {
                                string s = Convert.ToString(this.acErwgeoHfU.Rows[i].Cells[0].Value);
                                string str9 = this.class2_0.method_5("SELECT Repairman_ID FROM Orders where ID = '" + Convert.ToString(this.acErwgeoHfU.Rows[i].Cells[2].Value) + "' ");
                                new Class13.Class14().method_0(string.Concat(new object[] { "update Soodcom set Number1= N'", str9, "' WHERE ID=", int.Parse(s) }));
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Rprcash));
            this.label1 = new Label();
            this.cmb_cash1 = new ComboBox();
            this.lbl_rprname = new Label();
            this.txt_total = new TextBox();
            this.label4 = new Label();
            this.groupBox3 = new GroupBox();
            this.groupBox7 = new GroupBox();
            this.groupBox6 = new GroupBox();
            this.label20 = new Label();
            this.label24 = new Label();
            this.lbl_darsadKH = new Label();
            this.label2 = new Label();
            this.label18 = new Label();
            this.label22 = new Label();
            this.lbl_darsadsood = new Label();
            this.label15 = new Label();
            this.lbl_Darsad = new Label();
            this.groupBox4 = new GroupBox();
            this.label17 = new Label();
            this.label19 = new Label();
            this.txt_rprsahm = new TextBox();
            this.groupBox5 = new GroupBox();
            this.txt_rprmandeh2 = new TextBox();
            this.btn_listpar = new RadButton();
            this.btn_rprbardasht = new RadButton();
            this.label12 = new Label();
            this.txt_rprbardasht = new TextBox();
            this.label21 = new Label();
            this.label16 = new Label();
            this.label6 = new Label();
            this.txt_rprparda = new TextBox();
            this.txt_rprmande = new TextBox();
            this.label14 = new Label();
            this.groupBox2 = new GroupBox();
            this.groupBox8 = new GroupBox();
            this.btn_totalentegh = new RadButton();
            this.label23 = new Label();
            this.label11 = new Label();
            this.groupBox1 = new GroupBox();
            this.btn_Enteghal = new RadButton();
            this.txt_Enteghal = new TextBox();
            this.label9 = new Label();
            this.label10 = new Label();
            this.label13 = new Label();
            this.txt_com = new TextBox();
            this.label8 = new Label();
            this.label3 = new Label();
            this.label5 = new Label();
            this.label7 = new Label();
            this.txt_ojrat = new TextBox();
            this.acErwgeoHfU = new DataGridView();
            this.txt_Mpos = new TextBox();
            this.label25 = new Label();
            this.cmb_hesab = new ComboBox();
            this.rdb_Pozforooshgah = new RadioButton();
            this.rdb_forooshgah = new RadioButton();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.orderidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.soodcomTableAdapter_0 = new SoodcomTableAdapter();
            this.groupBox3.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.btn_listpar.BeginInit();
            this.btn_rprbardasht.BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.btn_totalentegh.BeginInit();
            this.groupBox1.SuspendLayout();
            this.btn_Enteghal.BeginInit();
            ((ISupportInitialize) this.acErwgeoHfU).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label1.Location = new Point(0x183, 0x19);
            this.label1.Name = "label1";
            this.label1.Size = new Size(90, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "انتخاب تعمیرکار:";
            this.cmb_cash1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_cash1.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.cmb_cash1.FormattingEnabled = true;
            this.cmb_cash1.Items.AddRange(new object[] { "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            this.cmb_cash1.Location = new Point(0xe5, 0x16);
            this.cmb_cash1.Name = "cmb_cash1";
            this.cmb_cash1.Size = new Size(0x98, 0x1c);
            this.cmb_cash1.TabIndex = 1;
            this.cmb_cash1.SelectedIndexChanged += new EventHandler(this.cmb_cash1_SelectedIndexChanged);
            this.lbl_rprname.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.lbl_rprname.ForeColor = Color.Red;
            this.lbl_rprname.Location = new Point(6, 15);
            this.lbl_rprname.Name = "lbl_rprname";
            this.lbl_rprname.Size = new Size(0xcd, 0x12);
            this.lbl_rprname.TabIndex = 3;
            this.lbl_rprname.TextAlign = ContentAlignment.TopCenter;
            this.txt_total.Enabled = false;
            this.txt_total.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_total.Location = new Point(0x2c, 0x57);
            this.txt_total.Name = "txt_total";
            this.txt_total.ReadOnly = true;
            this.txt_total.Size = new Size(0x9c, 0x1d);
            this.txt_total.TabIndex = 10;
            this.txt_total.TabStop = false;
            this.txt_total.TextAlign = HorizontalAlignment.Center;
            this.txt_total.Visible = false;
            this.txt_total.TextChanged += new EventHandler(this.txt_total_TextChanged);
            this.label4.Enabled = false;
            this.label4.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label4.Location = new Point(7, 0x5b);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x1f, 0x15);
            this.label4.TabIndex = 4;
            this.label4.Text = "ریال";
            this.label4.Visible = false;
            this.groupBox3.Controls.Add(this.groupBox7);
            this.groupBox3.Controls.Add(this.groupBox6);
            this.groupBox3.Controls.Add(this.groupBox4);
            this.groupBox3.Controls.Add(this.groupBox5);
            this.groupBox3.Controls.Add(this.groupBox2);
            this.groupBox3.Controls.Add(this.cmb_cash1);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Font = new Font("Tahoma", 8f, FontStyle.Bold);
            this.groupBox3.Location = new Point(6, 6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x1eb, 0x1fd);
            this.groupBox3.TabIndex = 11;
            this.groupBox3.TabStop = false;
            this.groupBox7.Controls.Add(this.lbl_rprname);
            this.groupBox7.Location = new Point(7, 13);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0xd9, 0x29);
            this.groupBox7.TabIndex = 0x19;
            this.groupBox7.TabStop = false;
            this.groupBox6.Controls.Add(this.label20);
            this.groupBox6.Controls.Add(this.label24);
            this.groupBox6.Controls.Add(this.lbl_darsadKH);
            this.groupBox6.Controls.Add(this.label2);
            this.groupBox6.Controls.Add(this.label18);
            this.groupBox6.Controls.Add(this.label22);
            this.groupBox6.Controls.Add(this.lbl_darsadsood);
            this.groupBox6.Controls.Add(this.label15);
            this.groupBox6.Controls.Add(this.lbl_Darsad);
            this.groupBox6.Location = new Point(7, 0x3b);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x1dd, 0x80);
            this.groupBox6.TabIndex = 0x10;
            this.groupBox6.TabStop = false;
            this.label20.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label20.Location = new Point(12, 0x39);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x24, 0x15);
            this.label20.TabIndex = 30;
            this.label20.Text = "درصد";
            this.label24.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label24.Location = new Point(100, 0x39);
            this.label24.Name = "label24";
            this.label24.Size = new Size(0xb8, 0x15);
            this.label24.TabIndex = 0x1c;
            this.label24.Text = "درصد سهم تعمیرکار از سود خدمات:";
            this.lbl_darsadKH.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.lbl_darsadKH.ForeColor = Color.Red;
            this.lbl_darsadKH.Location = new Point(0x36, 0x3a);
            this.lbl_darsadKH.Name = "lbl_darsadKH";
            this.lbl_darsadKH.Size = new Size(0x26, 0x12);
            this.lbl_darsadKH.TabIndex = 0x1d;
            this.lbl_darsadKH.TextAlign = ContentAlignment.TopCenter;
            this.label2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label2.Location = new Point(12, 0x5e);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x24, 0x15);
            this.label2.TabIndex = 0x1b;
            this.label2.Text = "درصد";
            this.label18.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label18.Location = new Point(12, 0x11);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x24, 0x15);
            this.label18.TabIndex = 0x18;
            this.label18.Text = "درصد";
            this.label22.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label22.Location = new Point(0x62, 0x5e);
            this.label22.Name = "label22";
            this.label22.Size = new Size(0x121, 0x15);
            this.label22.TabIndex = 0x19;
            this.label22.Text = "درصد سهم تعمیرکار از سود قطعات استفاده شده در تعمیر:";
            this.lbl_darsadsood.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.lbl_darsadsood.ForeColor = Color.Red;
            this.lbl_darsadsood.Location = new Point(0x36, 0x5f);
            this.lbl_darsadsood.Name = "lbl_darsadsood";
            this.lbl_darsadsood.Size = new Size(0x26, 0x12);
            this.lbl_darsadsood.TabIndex = 0x1a;
            this.lbl_darsadsood.TextAlign = ContentAlignment.TopCenter;
            this.label15.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label15.Location = new Point(100, 0x11);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0xc4, 0x15);
            this.label15.TabIndex = 0x16;
            this.label15.Text = "درصد سهم تعمیرکار از اجرت تعمیرات:";
            this.lbl_Darsad.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.lbl_Darsad.ForeColor = Color.Red;
            this.lbl_Darsad.Location = new Point(0x36, 0x12);
            this.lbl_Darsad.Name = "lbl_Darsad";
            this.lbl_Darsad.Size = new Size(0x26, 0x12);
            this.lbl_Darsad.TabIndex = 0x17;
            this.lbl_Darsad.TextAlign = ContentAlignment.TopCenter;
            this.groupBox4.Controls.Add(this.label17);
            this.groupBox4.Controls.Add(this.label19);
            this.groupBox4.Controls.Add(this.txt_rprsahm);
            this.groupBox4.Location = new Point(7, 0xc1);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x1dd, 0x36);
            this.groupBox4.TabIndex = 0x15;
            this.groupBox4.TabStop = false;
            this.label17.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label17.Location = new Point(0xcf, 0x13);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0xbf, 0x15);
            this.label17.TabIndex = 0x17;
            this.label17.Text = "سهم تعمیرکار از اجرت و سود قطعات:";
            this.label19.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label19.Location = new Point(5, 0x13);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x1f, 0x15);
            this.label19.TabIndex = 0x15;
            this.label19.Text = "ریال";
            this.txt_rprsahm.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_rprsahm.Location = new Point(0x2a, 0x10);
            this.txt_rprsahm.Name = "txt_rprsahm";
            this.txt_rprsahm.ReadOnly = true;
            this.txt_rprsahm.Size = new Size(0x9e, 0x1d);
            this.txt_rprsahm.TabIndex = 0x16;
            this.txt_rprsahm.TabStop = false;
            this.txt_rprsahm.TextAlign = HorizontalAlignment.Center;
            this.txt_rprsahm.TextChanged += new EventHandler(this.txt_rprsahm_TextChanged);
            this.groupBox5.Controls.Add(this.txt_Mpos);
            this.groupBox5.Controls.Add(this.txt_rprmandeh2);
            this.groupBox5.Controls.Add(this.label25);
            this.groupBox5.Controls.Add(this.btn_listpar);
            this.groupBox5.Controls.Add(this.cmb_hesab);
            this.groupBox5.Controls.Add(this.btn_rprbardasht);
            this.groupBox5.Controls.Add(this.rdb_Pozforooshgah);
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Controls.Add(this.rdb_forooshgah);
            this.groupBox5.Controls.Add(this.txt_rprbardasht);
            this.groupBox5.Controls.Add(this.label21);
            this.groupBox5.Controls.Add(this.label16);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Controls.Add(this.txt_rprparda);
            this.groupBox5.Controls.Add(this.txt_rprmande);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Font = new Font("Tahoma", 8.2f);
            this.groupBox5.ForeColor = Color.Blue;
            this.groupBox5.Location = new Point(7, 0xfb);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x1dd, 0xfd);
            this.groupBox5.TabIndex = 20;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "عملیات پرداخت سهم تعمیرکار";
            this.groupBox5.Enter += new EventHandler(this.groupBox5_Enter);
            this.txt_rprmandeh2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_rprmandeh2.ForeColor = Color.Black;
            this.txt_rprmandeh2.Location = new Point(0x31, 0x3a);
            this.txt_rprmandeh2.Name = "txt_rprmandeh2";
            this.txt_rprmandeh2.ReadOnly = true;
            this.txt_rprmandeh2.RightToLeft = RightToLeft.No;
            this.txt_rprmandeh2.Size = new Size(0x8f, 0x1d);
            this.txt_rprmandeh2.TabIndex = 0x18;
            this.txt_rprmandeh2.TabStop = false;
            this.txt_rprmandeh2.TextAlign = HorizontalAlignment.Center;
            this.txt_rprmandeh2.TextChanged += new EventHandler(this.txt_rprmandeh2_TextChanged);
            this.btn_listpar.Cursor = Cursors.Hand;
            this.btn_listpar.Enabled = false;
            this.btn_listpar.Font = new Font("B Yekan", 9.7f);
            this.btn_listpar.Location = new Point(8, 0xd7);
            this.btn_listpar.Name = "btn_listpar";
            this.btn_listpar.Size = new Size(180, 0x1c);
            this.btn_listpar.TabIndex = 5;
            this.btn_listpar.Text = "گزارش پرداختی ها به تعمیرکار";
            this.btn_listpar.Click += new EventHandler(this.btn_listpar_Click);
            this.btn_rprbardasht.Cursor = Cursors.Hand;
            this.btn_rprbardasht.Enabled = false;
            this.btn_rprbardasht.Font = new Font("B Yekan", 9.7f);
            this.btn_rprbardasht.Location = new Point(8, 0xb2);
            this.btn_rprbardasht.Name = "btn_rprbardasht";
            this.btn_rprbardasht.Size = new Size(180, 0x1d);
            this.btn_rprbardasht.TabIndex = 4;
            this.btn_rprbardasht.Text = "ثبت مبلغ پرداخت شده به تعمیرکار";
            this.btn_rprbardasht.TextWrap = true;
            this.btn_rprbardasht.Click += new EventHandler(this.btn_rprbardasht_Click);
            this.label12.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label12.Location = new Point(12, 0x3d);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x1f, 0x15);
            this.label12.TabIndex = 0x15;
            this.label12.Text = "ریال";
            this.txt_rprbardasht.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_rprbardasht.ForeColor = Color.Black;
            this.txt_rprbardasht.Location = new Point(0xc6, 0xb3);
            this.txt_rprbardasht.Name = "txt_rprbardasht";
            this.txt_rprbardasht.RightToLeft = RightToLeft.No;
            this.txt_rprbardasht.Size = new Size(0xb8, 0x1d);
            this.txt_rprbardasht.TabIndex = 3;
            this.txt_rprbardasht.Text = "0";
            this.txt_rprbardasht.TextAlign = HorizontalAlignment.Center;
            this.txt_rprbardasht.TextChanged += new EventHandler(this.txt_rprbardasht_TextChanged);
            this.txt_rprbardasht.KeyPress += new KeyPressEventHandler(this.txt_rprbardasht_KeyPress);
            this.label21.Font = new Font("B Mitra", 9.7f, FontStyle.Bold);
            this.label21.ForeColor = Color.Black;
            this.label21.Location = new Point(0x183, 0xb6);
            this.label21.Name = "label21";
            this.label21.Size = new Size(0x52, 20);
            this.label21.TabIndex = 14;
            this.label21.Text = "مبلغ را وارد کنید:";
            this.label16.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label16.Location = new Point(12, 0x18);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x1f, 0x15);
            this.label16.TabIndex = 12;
            this.label16.Text = "ریال";
            this.label6.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label6.Location = new Point(0xc6, 0x18);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0xb7, 0x15);
            this.label6.TabIndex = 20;
            this.label6.Text = "جمع اجرت پرداخت شده به تعمیرکار:";
            this.txt_rprparda.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_rprparda.Location = new Point(0x31, 0x15);
            this.txt_rprparda.Name = "txt_rprparda";
            this.txt_rprparda.ReadOnly = true;
            this.txt_rprparda.Size = new Size(0x8f, 0x1d);
            this.txt_rprparda.TabIndex = 13;
            this.txt_rprparda.TabStop = false;
            this.txt_rprparda.TextAlign = HorizontalAlignment.Center;
            this.txt_rprparda.TextChanged += new EventHandler(this.txt_rprparda_TextChanged);
            this.txt_rprmande.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_rprmande.Location = new Point(0x31, 0x3a);
            this.txt_rprmande.Name = "txt_rprmande";
            this.txt_rprmande.ReadOnly = true;
            this.txt_rprmande.RightToLeft = RightToLeft.No;
            this.txt_rprmande.Size = new Size(0x8f, 0x1d);
            this.txt_rprmande.TabIndex = 0x16;
            this.txt_rprmande.TabStop = false;
            this.txt_rprmande.TextAlign = HorizontalAlignment.Center;
            this.txt_rprmande.TextChanged += new EventHandler(this.txt_rprmande_TextChanged);
            this.label14.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label14.Location = new Point(0xc6, 0x3d);
            this.label14.Name = "label14";
            this.label14.Size = new Size(130, 0x15);
            this.label14.TabIndex = 0x17;
            this.label14.Text = "اجرت مانده این تعمیرکار:";
            this.groupBox2.Controls.Add(this.groupBox8);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.txt_com);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txt_total);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txt_ojrat);
            this.groupBox2.Location = new Point(7, 0xcc);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x1dd, 0x19);
            this.groupBox2.TabIndex = 0x12;
            this.groupBox2.TabStop = false;
            this.groupBox8.Controls.Add(this.btn_totalentegh);
            this.groupBox8.Controls.Add(this.label23);
            this.groupBox8.Enabled = false;
            this.groupBox8.Font = new Font("Tahoma", 8.2f);
            this.groupBox8.ForeColor = Color.Blue;
            this.groupBox8.Location = new Point(11, 0x10c);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new Size(0x175, 0x3f);
            this.groupBox8.TabIndex = 0x12;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "عملیات انتقال کل موجودی صندوق تعمیرکار به صندوق اصلی فروشگاه:";
            this.groupBox8.Visible = false;
            this.btn_totalentegh.Cursor = Cursors.Hand;
            this.btn_totalentegh.Enabled = false;
            this.btn_totalentegh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_totalentegh.Location = new Point(10, 0x18);
            this.btn_totalentegh.Name = "btn_totalentegh";
            this.btn_totalentegh.Size = new Size(0x48, 0x1f);
            this.btn_totalentegh.TabIndex = 2;
            this.btn_totalentegh.Text = "انتقال";
            this.btn_totalentegh.Visible = false;
            this.btn_totalentegh.Click += new EventHandler(this.btn_totalentegh_Click);
            this.label23.Enabled = false;
            this.label23.Font = new Font("Tahoma", 8f);
            this.label23.ForeColor = Color.Black;
            this.label23.Location = new Point(90, 0x19);
            this.label23.Name = "label23";
            this.label23.Size = new Size(270, 0x21);
            this.label23.TabIndex = 11;
            this.label23.Text = "در صورت کلیک بر روی دکمه روبرو کل موجودی صندوق این تعمیرکار به صندوق اصلی فروشگاه منتقل می شود.";
            this.label23.Visible = false;
            this.label11.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label11.Location = new Point(0xce, 0x12);
            this.label11.Name = "label11";
            this.label11.Size = new Size(150, 0x15);
            this.label11.TabIndex = 20;
            this.label11.Text = "جمع اجرت های این تعمیرکار:";
            this.groupBox1.Controls.Add(this.btn_Enteghal);
            this.groupBox1.Controls.Add(this.txt_Enteghal);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Enabled = false;
            this.groupBox1.Font = new Font("Tahoma", 8.2f);
            this.groupBox1.ForeColor = Color.Blue;
            this.groupBox1.Location = new Point(11, 0x89);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x175, 0x7d);
            this.groupBox1.TabIndex = 0x11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "عملیات انتقال سهم مدیر تعمیرگاه + وجه موجود در صندوق بابت قطعات مصرفی در تعمیرات به صندوق اصلی فروشگاه";
            this.groupBox1.Visible = false;
            this.btn_Enteghal.Cursor = Cursors.Hand;
            this.btn_Enteghal.Enabled = false;
            this.btn_Enteghal.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enteghal.Location = new Point(10, 70);
            this.btn_Enteghal.Name = "btn_Enteghal";
            this.btn_Enteghal.Size = new Size(0x48, 0x1f);
            this.btn_Enteghal.TabIndex = 2;
            this.btn_Enteghal.Text = "انتقال";
            this.btn_Enteghal.Visible = false;
            this.btn_Enteghal.Click += new EventHandler(this.btn_Enteghal_Click);
            this.txt_Enteghal.Enabled = false;
            this.txt_Enteghal.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_Enteghal.ForeColor = Color.Black;
            this.txt_Enteghal.Location = new Point(90, 0x21);
            this.txt_Enteghal.Name = "txt_Enteghal";
            this.txt_Enteghal.ReadOnly = true;
            this.txt_Enteghal.Size = new Size(120, 0x1d);
            this.txt_Enteghal.TabIndex = 0x10;
            this.txt_Enteghal.TabStop = false;
            this.txt_Enteghal.TextAlign = HorizontalAlignment.Center;
            this.txt_Enteghal.Visible = false;
            this.txt_Enteghal.TextChanged += new EventHandler(this.txt_Enteghal_TextChanged);
            this.label9.Enabled = false;
            this.label9.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label9.ForeColor = Color.Black;
            this.label9.Location = new Point(0x35, 0x24);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x1f, 0x15);
            this.label9.TabIndex = 15;
            this.label9.Text = "ریال";
            this.label9.Visible = false;
            this.label10.Enabled = false;
            this.label10.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label10.ForeColor = Color.Black;
            this.label10.Location = new Point(0xd5, 0x24);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x56, 0x15);
            this.label10.TabIndex = 14;
            this.label10.Text = "مبلغ قابل انتقال:";
            this.label10.Visible = false;
            this.label13.Enabled = false;
            this.label13.Font = new Font("Tahoma", 8f);
            this.label13.ForeColor = Color.Black;
            this.label13.Location = new Point(90, 0x4a);
            this.label13.Name = "label13";
            this.label13.Size = new Size(230, 0x1d);
            this.label13.TabIndex = 11;
            this.label13.Text = "برای انتقال مبلغ فوق به صندوق اصلی فروشگاه بر روی دکمه انتقال کلیک کنید";
            this.label13.Visible = false;
            this.txt_com.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_com.Location = new Point(0x2c, 0x33);
            this.txt_com.Name = "txt_com";
            this.txt_com.ReadOnly = true;
            this.txt_com.Size = new Size(0x9c, 0x1d);
            this.txt_com.TabIndex = 0x10;
            this.txt_com.TabStop = false;
            this.txt_com.TextAlign = HorizontalAlignment.Center;
            this.txt_com.Visible = false;
            this.txt_com.TextChanged += new EventHandler(this.txt_com_TextChanged);
            this.label8.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label8.Location = new Point(0xce, 0x37);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x97, 0x15);
            this.label8.TabIndex = 0x13;
            this.label8.Text = "مجموع قیمت قطعات مصرفی:";
            this.label8.Visible = false;
            this.label3.Enabled = false;
            this.label3.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label3.Location = new Point(0xd0, 0x5b);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x69, 0x15);
            this.label3.TabIndex = 11;
            this.label3.Text = "موجودی کل صندوق:";
            this.label3.Visible = false;
            this.label5.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label5.Location = new Point(7, 0x12);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x1f, 0x15);
            this.label5.TabIndex = 12;
            this.label5.Text = "ریال";
            this.label7.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label7.Location = new Point(7, 0x37);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x1f, 0x15);
            this.label7.TabIndex = 15;
            this.label7.Text = "ریال";
            this.label7.Visible = false;
            this.txt_ojrat.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.txt_ojrat.Location = new Point(0x2c, 14);
            this.txt_ojrat.Name = "txt_ojrat";
            this.txt_ojrat.ReadOnly = true;
            this.txt_ojrat.Size = new Size(0x9c, 0x1d);
            this.txt_ojrat.TabIndex = 13;
            this.txt_ojrat.TabStop = false;
            this.txt_ojrat.TextAlign = HorizontalAlignment.Center;
            this.txt_ojrat.TextChanged += new EventHandler(this.txt_ojrat_TextChanged);
            this.acErwgeoHfU.AllowUserToAddRows = false;
            this.acErwgeoHfU.AllowUserToDeleteRows = false;
            this.acErwgeoHfU.AutoGenerateColumns = false;
            this.acErwgeoHfU.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.acErwgeoHfU.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.orderidDataGridViewTextBoxColumn });
            this.acErwgeoHfU.DataSource = this.bindingSource_0;
            this.acErwgeoHfU.Location = new Point(0x1b, 0x266);
            this.acErwgeoHfU.Name = "dataGridView1";
            this.acErwgeoHfU.ReadOnly = true;
            this.acErwgeoHfU.Size = new Size(0x162, 0x3b);
            this.acErwgeoHfU.TabIndex = 12;
            this.txt_Mpos.Enabled = false;
            this.txt_Mpos.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Mpos.Location = new Point(8, 0x8e);
            this.txt_Mpos.Name = "txt_Mpos";
            this.txt_Mpos.ReadOnly = true;
            this.txt_Mpos.RightToLeft = RightToLeft.Yes;
            this.txt_Mpos.Size = new Size(0x99, 0x1c);
            this.txt_Mpos.TabIndex = 0x39;
            this.txt_Mpos.TabStop = false;
            this.txt_Mpos.TextAlign = HorizontalAlignment.Center;
            this.txt_Mpos.TextChanged += new EventHandler(this.txt_Mpos_TextChanged);
            this.label25.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label25.Location = new Point(0xa4, 0x90);
            this.label25.Name = "label25";
            this.label25.Size = new Size(0x36, 0x15);
            this.label25.TabIndex = 0x38;
            this.label25.Text = "موجودی:";
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Enabled = false;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(8, 0x6b);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x99, 0x1a);
            this.cmb_hesab.TabIndex = 0x3b;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.wfUrtsAeopp);
            this.rdb_Pozforooshgah.AutoSize = true;
            this.rdb_Pozforooshgah.Enabled = false;
            this.rdb_Pozforooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_Pozforooshgah.Location = new Point(0xa4, 0x6c);
            this.rdb_Pozforooshgah.Name = "rdb_Pozforooshgah";
            this.rdb_Pozforooshgah.Size = new Size(0x71, 0x18);
            this.rdb_Pozforooshgah.TabIndex = 60;
            this.rdb_Pozforooshgah.Text = "برداشت از حساب";
            this.rdb_Pozforooshgah.UseVisualStyleBackColor = true;
            this.rdb_Pozforooshgah.CheckedChanged += new EventHandler(this.rdb_Pozforooshgah_CheckedChanged);
            this.rdb_forooshgah.AutoSize = true;
            this.rdb_forooshgah.Enabled = false;
            this.rdb_forooshgah.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_forooshgah.Location = new Point(0x133, 0x6c);
            this.rdb_forooshgah.Name = "rdb_forooshgah";
            this.rdb_forooshgah.Size = new Size(0xa3, 0x18);
            this.rdb_forooshgah.TabIndex = 0x3a;
            this.rdb_forooshgah.Text = "برداشت از صندوق فروشگاه";
            this.rdb_forooshgah.UseVisualStyleBackColor = true;
            this.rdb_forooshgah.CheckedChanged += new EventHandler(this.rdb_forooshgah_CheckedChanged);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.orderidDataGridViewTextBoxColumn.DataPropertyName = "Orderid";
            this.orderidDataGridViewTextBoxColumn.HeaderText = "Orderid";
            this.orderidDataGridViewTextBoxColumn.Name = "orderidDataGridViewTextBoxColumn";
            this.orderidDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Soodcom";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.soodcomTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1f7, 520);
            base.Controls.Add(this.acErwgeoHfU);
            base.Controls.Add(this.groupBox3);
            this.Font = new Font("Tahoma", 8.25f);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Rprcash";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "صندوق تعمیرکاران";
            base.Load += new EventHandler(this.Frm_Rprcash_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Rprcash_KeyDown);
            this.groupBox3.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.btn_listpar.EndInit();
            this.btn_rprbardasht.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.btn_totalentegh.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enteghal.EndInit();
            ((ISupportInitialize) this.acErwgeoHfU).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void rdb_forooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_17 + "'", this.cmb_hesab);
                this.cmb_hesab.Enabled = true;
            }
            if (this.rdb_forooshgah.Checked)
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Enabled = false;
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
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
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

        private void rdb_Pozforooshgah_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Pozforooshgah.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_17 + "'", this.cmb_hesab);
                this.cmb_hesab.Enabled = true;
                this.txt_Mpos.Text = "";
            }
            if (this.rdb_forooshgah.Checked)
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Enabled = false;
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
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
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

        private void txt_com_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_com.Text.Contains("-") && (this.txt_com.Text != string.Empty))
            {
                this.txt_com.Text = string.Format("{0:N0}", double.Parse(this.txt_com.Text.Replace(",", "")));
                this.txt_com.Select(this.txt_com.TextLength, 0);
            }
        }

        private void txt_Enteghal_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Enteghal.Text.Contains("-") && (this.txt_Enteghal.Text != string.Empty))
            {
                this.txt_Enteghal.Text = string.Format("{0:N0}", double.Parse(this.txt_Enteghal.Text.Replace(",", "")));
                this.txt_Enteghal.Select(this.txt_Enteghal.TextLength, 0);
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

        private void txt_ojrat_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_ojrat.Text.Contains("-") && (this.txt_ojrat.Text != string.Empty))
            {
                this.txt_ojrat.Text = string.Format("{0:N0}", double.Parse(this.txt_ojrat.Text.Replace(",", "")));
                this.txt_ojrat.Select(this.txt_ojrat.TextLength, 0);
            }
        }

        private void txt_rprbardasht_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_rprbardasht_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_rprbardasht.Text.Contains("-") && (this.txt_rprbardasht.Text != string.Empty))
            {
                this.txt_rprbardasht.Text = string.Format("{0:N0}", double.Parse(this.txt_rprbardasht.Text.Replace(",", "")));
                this.txt_rprbardasht.Select(this.txt_rprbardasht.TextLength, 0);
            }
        }

        private void txt_rprmande_TextChanged(object sender, EventArgs e)
        {
            this.string_14 = this.txt_rprmande.Text;
            if (!this.txt_rprmande.Text.Contains("-"))
            {
                if (this.txt_rprmande.Text != string.Empty)
                {
                    this.txt_rprmande.Text = string.Format("{0:N0}", double.Parse(this.txt_rprmande.Text.Replace(",", "")));
                    this.txt_rprmande.Select(this.txt_rprmande.TextLength, 0);
                    this.txt_rprmandeh2.Text = this.txt_rprmande.Text;
                }
                if (this.string_14 != string.Empty)
                {
                    this.string_14 = string.Format("{0:N0}", double.Parse(this.string_14.Replace(",", "")));
                }
            }
            else
            {
                this.string_14 = (Convert.ToDouble(this.string_14) * -1.0).ToString();
                if (this.string_14 != string.Empty)
                {
                    this.string_14 = string.Format("{0:N0}", double.Parse(this.string_14.Replace(",", "")));
                }
                this.txt_rprmandeh2.Text = "-" + this.string_14;
            }
        }

        private void txt_rprmandeh2_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_rprmandeh2.Text.Contains("-"))
            {
                this.txt_rprmandeh2.ReadOnly = false;
                this.txt_rprmandeh2.BackColor = Color.AliceBlue;
                this.txt_rprmandeh2.ForeColor = Color.FromArgb(0xff, 0, 0);
                this.txt_rprmandeh2.ReadOnly = true;
                this.Refresh();
            }
            if (!this.txt_rprmandeh2.Text.Contains("-") && (this.txt_rprmandeh2.Text != string.Empty))
            {
                this.txt_rprmandeh2.Text = string.Format("{0:N0}", double.Parse(this.txt_rprmandeh2.Text.Replace(",", "")));
                this.txt_rprmandeh2.Select(this.txt_rprmandeh2.TextLength, 0);
            }
        }

        private void txt_rprparda_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_rprparda.Text.Contains("-") && (this.txt_rprparda.Text != string.Empty))
            {
                this.txt_rprparda.Text = string.Format("{0:N0}", double.Parse(this.txt_rprparda.Text.Replace(",", "")));
                this.txt_rprparda.Select(this.txt_rprparda.TextLength, 0);
            }
        }

        private void txt_rprsahm_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_rprsahm.Text.Contains("-") && (this.txt_rprsahm.Text != string.Empty))
            {
                this.txt_rprsahm.Text = string.Format("{0:N0}", double.Parse(this.txt_rprsahm.Text.Replace(",", "")));
                this.txt_rprsahm.Select(this.txt_rprsahm.TextLength, 0);
            }
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_total.Text.Contains("-") && (this.txt_total.Text != string.Empty))
            {
                this.txt_total.Text = string.Format("{0:N0}", double.Parse(this.txt_total.Text.Replace(",", "")));
                this.txt_total.Select(this.txt_total.TextLength, 0);
            }
        }

        private void wfUrtsAeopp(object sender, EventArgs e)
        {
            if (this.cmb_hesab.Text != "")
            {
                this.string_18 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_hesab.Text + "'").ToString();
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
                            reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_18 + " ", connection) { Transaction = transaction }.ExecuteReader();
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
    }
}

