namespace Mobile_Accounting
{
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

    public class Frm_CashTotalbill : Form
    {
        private Button button1;
        private Button button2;
        private Class2 class2_0;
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
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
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
        private Label label2;
        private Label label23;
        private Label label29;
        private Label label3;
        private Label label30;
        private Label label4;
        private Label label5;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_blue;
        private Label lbl_red;
        private StiReport stiReport_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private TextBox txt_bardashtkharid;
        private TextBox txt_bardashtkol;
        private TextBox txt_bardashtmodir;
        private TextBox txt_bardashtrprman;
        private TextBox txt_cash;
        private TextBox txt_cashfeli;
        private TextBox txt_pass;
        private TextBox txt_posbar;
        private TextBox txt_varizkol;
        private TextBox txt_varizmodir;
        private TextBox txt_varizorder;
        private TextBox txt_varizrprman;

        public Frm_CashTotalbill()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "0";
            this.string_1 = "0";
            this.string_2 = "0";
            this.string_3 = "0";
            this.string_4 = "0";
            this.string_5 = "0";
            this.string_6 = "0";
            this.string_7 = "";
            this.string_8 = "";
            this.InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SelectDate().ShowDialog();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (this.txt_pass.Text == "333580321")
            {
                string str = "";
                str = "اصلاح ریزتراکنشها و اصلاح و تراز موجودی صندوق -توسط کد دریافتی از پشتیبانی نرم افزار";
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
                        double num3 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num3 = System.Convert.ToDouble(reader["TMoney"].ToString());
                        }
                        reader.Close();
                        double num4 = 0.0;
                        int num5 = 0;
                        reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num5 = System.Convert.ToInt32(reader[0]);
                        }
                        reader.Close();
                        double num6 = 0.0;
                        if (num5 > 0)
                        {
                            string str2 = "";
                            double num7 = 0.0;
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
                                    num7 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                }
                                reader.Close();
                            }
                            catch
                            {
                                num7 = 0.0;
                            }
                            num6 = num3 - num7;
                            num4 = num3;
                        }
                        command.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", this.string_7, "', N'-67', '", str, "', '", num6, "', 'تراکنش صندوق-با کد پشتیبانی', '0', '", num4, "', '", 0x43, "', '", 0, "' )" });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        transaction.Commit();
                        num2 = 1;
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
                        string str7 = "اصلاح و تراز موجودی صندوق با کد پشتیبانی";
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                        MessageBox.Show("ریز تراکنش ها اصلاح شد");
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
                        if (num > 5)
                        {
                            num2 = 1;
                            MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
                while (num2 == 0);
            }
            else
            {
                MessageBox.Show("خطا-کد وارد شده صحیح نیست-لطفا برای دریافت کد از ساعت 14 تا 20 با پشتیبانی نرم افزار(09139667484)تماس بگیرید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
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

        private void Frm_CashTotalbill_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_CashTotalbill_Load(object sender, EventArgs e)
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
            this.string_7 = str3;
            this.string_8 = DateTime.Now.ToString("T");
            this.string_3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Bestankar) FROM CashAccount where Type = '", 2, "' Or Type = '", 13, "' Or Type = '", 4, "'    " }));
            this.string_6 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Bestankar) FROM CashAccount where Tick1 = 1 And (Type = '", 2, "' Or Type = '", 13, "' Or Type = '", 4, "') " }));
            this.string_0 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 1, "' Or Type = '", 3, "' Or Type = '", 9, "' Or Type = '", 0x63, "' Or Type = '", 11, "'  " }));
            string str4 = this.class2_0.method_5("SELECT Sum(Bestankar) FROM CashAccount where Tick1 = 1 ");
            if ((str4 == "") | (str4 == null))
            {
                str4 = "0";
            }
            if ((this.string_3 == "") | (this.string_3 == null))
            {
                this.string_3 = "0";
            }
            if ((this.string_6 == "") | (this.string_6 == null))
            {
                this.string_6 = "0";
            }
            if ((this.string_0 == "") | (this.string_0 == null))
            {
                this.string_0 = "0";
            }
            this.double_3 = System.Convert.ToDouble(this.string_3) - System.Convert.ToDouble(this.string_6);
            this.double_0 = System.Convert.ToDouble(this.string_0) - System.Convert.ToDouble(str4);
            this.txt_varizorder.Text = this.string_0;
            this.txt_bardashtkharid.Text = this.double_3.ToString();
            this.string_2 = this.class2_0.method_5("SELECT Sum(Amount) FROM CashAccount where Ctm_ID = '" + -2 + "' ");
            this.string_1 = this.class2_0.method_5("SELECT Sum(Amount) FROM CashAccount where Ctm_ID = '" + -3 + "' ");
            this.string_4 = this.class2_0.method_5("SELECT Sum(Bestankar) FROM CashAccount where Ctm_ID = '" + -4 + "' ");
            this.string_5 = this.class2_0.method_5("SELECT Sum(Bestankar) FROM CashAccount where Ctm_ID = '" + -5 + "' ");
            if ((this.string_2 == "") | (this.string_2 == null))
            {
                this.string_2 = "0";
            }
            if ((this.string_1 == "") | (this.string_1 == null))
            {
                this.string_1 = "0";
            }
            if ((this.string_4 == "") | (this.string_4 == null))
            {
                this.string_4 = "0";
            }
            if ((this.string_5 == "") | (this.string_5 == null))
            {
                this.string_5 = "0";
            }
            this.double_2 = System.Convert.ToDouble(this.string_2);
            this.double_1 = System.Convert.ToDouble(this.string_1);
            this.double_4 = System.Convert.ToDouble(this.string_4);
            this.double_5 = System.Convert.ToDouble(this.string_5);
            this.txt_varizrprman.Text = this.string_2;
            this.txt_varizmodir.Text = this.string_1;
            this.txt_bardashtmodir.Text = this.string_4;
            this.txt_bardashtrprman.Text = this.string_5;
            double num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
            double num4 = 0.0;
            try
            {
                num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Amount) FROM CashAccount where Tick1= 1"));
            }
            catch (Exception)
            {
                num4 = 0.0;
            }
            double num5 = 0.0;
            try
            {
                num5 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Bestankar) FROM CashAccount where Tick1= 1"));
            }
            catch (Exception)
            {
                num5 = 0.0;
            }
            double num6 = num4 - num5;
            this.double_6 = (this.double_1 + this.double_0) + this.double_2;
            this.double_7 = ((this.double_3 + this.double_4) + this.double_5) + num6;
            this.txt_varizkol.Text = this.double_6.ToString();
            this.txt_bardashtkol.Text = this.double_7.ToString();
            this.double_8 = this.double_6 - this.double_7;
            this.txt_posbar.Text = num6.ToString();
            double num7 = this.double_8 - num3;
            int textLength = this.txt_varizkol.TextLength;
            int num9 = this.txt_bardashtkol.TextLength;
            if ((textLength >= 0x11) | (num9 >= 0x11))
            {
                if (num7 < 0.0)
                {
                    num7 *= -1.0;
                }
                if ((num7 > 0.0) && (num7 < 100000.0))
                {
                    this.txt_cash.Text = num3.ToString();
                    this.txt_cashfeli.Text = num3.ToString();
                }
                else
                {
                    this.txt_cash.Text = this.double_8.ToString();
                    this.txt_cashfeli.Text = num3.ToString();
                }
            }
            else
            {
                this.txt_cash.Text = this.double_8.ToString();
                this.txt_cashfeli.Text = num3.ToString();
            }
            if (this.txt_cash.Text == this.txt_cashfeli.Text)
            {
                this.lbl_blue.Visible = true;
            }
            else
            {
                try
                {
                    SqlTransaction transaction = null;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand command = new SqlCommand {
                        Connection = connection
                    };
                    connection.Open();
                    transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                    command.CommandText = "update Cash1 set TMoney='" + this.double_8 + "'  WHERE ID= 1 ";
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                    connection.Close();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در محاسبه");
                    base.Close();
                }
                this.lbl_blue.Visible = true;
                this.txt_cashfeli.Text = this.double_8.ToString();
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_CashTotalbill));
            this.groupBox1 = new GroupBox();
            this.txt_varizkol = new TextBox();
            this.label13 = new Label();
            this.label14 = new Label();
            this.txt_varizrprman = new TextBox();
            this.label11 = new Label();
            this.label12 = new Label();
            this.txt_varizmodir = new TextBox();
            this.label9 = new Label();
            this.label10 = new Label();
            this.txt_varizorder = new TextBox();
            this.label7 = new Label();
            this.label8 = new Label();
            this.groupBox2 = new GroupBox();
            this.txt_posbar = new TextBox();
            this.label29 = new Label();
            this.label30 = new Label();
            this.txt_bardashtkol = new TextBox();
            this.label2 = new Label();
            this.label3 = new Label();
            this.txt_bardashtrprman = new TextBox();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_bardashtmodir = new TextBox();
            this.label15 = new Label();
            this.label16 = new Label();
            this.txt_bardashtkharid = new TextBox();
            this.label17 = new Label();
            this.label18 = new Label();
            this.groupBox3 = new GroupBox();
            this.txt_cash = new TextBox();
            this.label23 = new Label();
            this.groupBox4 = new GroupBox();
            this.txt_cashfeli = new TextBox();
            this.label1 = new Label();
            this.lbl_blue = new Label();
            this.lbl_red = new Label();
            this.button1 = new Button();
            this.stiReport_0 = new StiReport();
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.button2 = new Button();
            this.txt_pass = new TextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.txt_varizkol);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txt_varizrprman);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txt_varizmodir);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txt_varizorder);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.ForeColor = Color.DarkBlue;
            this.groupBox1.Location = new Point(0x167, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x219, 0xc5);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "واریز ها به صندوق";
            this.txt_varizkol.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_varizkol.Location = new Point(0x33, 0x92);
            this.txt_varizkol.Name = "txt_varizkol";
            this.txt_varizkol.ReadOnly = true;
            this.txt_varizkol.Size = new Size(0xc1, 30);
            this.txt_varizkol.TabIndex = 80;
            this.txt_varizkol.TabStop = false;
            this.txt_varizkol.Text = "0";
            this.txt_varizkol.TextAlign = HorizontalAlignment.Center;
            this.txt_varizkol.TextChanged += new EventHandler(this.txt_varizkol_TextChanged);
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(15, 0x95);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x1f, 0x15);
            this.label13.TabIndex = 0x52;
            this.label13.Text = "ریال";
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(250, 150);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x67, 0x15);
            this.label14.TabIndex = 0x51;
            this.label14.Text = "جمع کل مبالغ فوق:";
            this.txt_varizrprman.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_varizrprman.Location = new Point(0x33, 0x63);
            this.txt_varizrprman.Name = "txt_varizrprman";
            this.txt_varizrprman.ReadOnly = true;
            this.txt_varizrprman.Size = new Size(0xc1, 30);
            this.txt_varizrprman.TabIndex = 0x4d;
            this.txt_varizrprman.TabStop = false;
            this.txt_varizrprman.Text = "0";
            this.txt_varizrprman.TextAlign = HorizontalAlignment.Center;
            this.txt_varizrprman.TextChanged += new EventHandler(this.txt_varizrprman_TextChanged);
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(15, 0x66);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x1f, 0x15);
            this.label11.TabIndex = 0x4f;
            this.label11.Text = "ریال";
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0xfb, 0x67);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x10f, 0x15);
            this.label12.TabIndex = 0x4e;
            this.label12.Text = "جمع وجوه واریز شده به صندوق (از صندوق تعمیرکاران):";
            this.txt_varizmodir.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_varizmodir.Location = new Point(0x33, 0x3f);
            this.txt_varizmodir.Name = "txt_varizmodir";
            this.txt_varizmodir.ReadOnly = true;
            this.txt_varizmodir.Size = new Size(0xc1, 30);
            this.txt_varizmodir.TabIndex = 0x4a;
            this.txt_varizmodir.TabStop = false;
            this.txt_varizmodir.Text = "0";
            this.txt_varizmodir.TextAlign = HorizontalAlignment.Center;
            this.txt_varizmodir.TextChanged += new EventHandler(this.txt_varizmodir_TextChanged);
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(15, 0x42);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x1f, 0x15);
            this.label9.TabIndex = 0x4c;
            this.label9.Text = "ریال";
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0xfc, 0x43);
            this.label10.Name = "label10";
            this.label10.Size = new Size(260, 0x15);
            this.label10.TabIndex = 0x4b;
            this.label10.Text = "جمع وجوه واریز شده به صندوق توسط مدیر فروشگاه:";
            this.txt_varizorder.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_varizorder.Location = new Point(0x33, 0x1b);
            this.txt_varizorder.Name = "txt_varizorder";
            this.txt_varizorder.ReadOnly = true;
            this.txt_varizorder.Size = new Size(0xc1, 30);
            this.txt_varizorder.TabIndex = 0x47;
            this.txt_varizorder.TabStop = false;
            this.txt_varizorder.Text = "0";
            this.txt_varizorder.TextAlign = HorizontalAlignment.Center;
            this.txt_varizorder.TextChanged += new EventHandler(this.txt_varizorder_TextChanged);
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(15, 0x1f);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x1f, 0x15);
            this.label7.TabIndex = 0x49;
            this.label7.Text = "ریال";
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(250, 30);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x10f, 0x15);
            this.label8.TabIndex = 0x48;
            this.label8.Text = "جمع وجوه واریز شده بابت سفارشات و فروش کالا و ... :";
            this.groupBox2.Controls.Add(this.txt_posbar);
            this.groupBox2.Controls.Add(this.label29);
            this.groupBox2.Controls.Add(this.label30);
            this.groupBox2.Controls.Add(this.txt_bardashtkol);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_bardashtrprman);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txt_bardashtmodir);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.txt_bardashtkharid);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label18);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.ForeColor = Color.Firebrick;
            this.groupBox2.Location = new Point(0x167, 0xd9);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x219, 0xc5);
            this.groupBox2.TabIndex = 0x53;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "برداشت ها از صندوق";
            this.txt_posbar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_posbar.Location = new Point(0x33, 0x7f);
            this.txt_posbar.Name = "txt_posbar";
            this.txt_posbar.ReadOnly = true;
            this.txt_posbar.Size = new Size(0xc1, 30);
            this.txt_posbar.TabIndex = 0x53;
            this.txt_posbar.TabStop = false;
            this.txt_posbar.Text = "0";
            this.txt_posbar.TextAlign = HorizontalAlignment.Center;
            this.txt_posbar.TextChanged += new EventHandler(this.txt_posbar_TextChanged);
            this.label29.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label29.Location = new Point(15, 130);
            this.label29.Name = "label29";
            this.label29.Size = new Size(0x1f, 0x15);
            this.label29.TabIndex = 0x55;
            this.label29.Text = "ریال";
            this.label30.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label30.Location = new Point(0xfc, 0x83);
            this.label30.Name = "label30";
            this.label30.Size = new Size(0xe2, 0x15);
            this.label30.TabIndex = 0x54;
            this.label30.Text = "جمع وجوه دریافت شده با دستگاه کارت خوان:";
            this.txt_bardashtkol.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bardashtkol.Location = new Point(0x33, 0xa3);
            this.txt_bardashtkol.Name = "txt_bardashtkol";
            this.txt_bardashtkol.ReadOnly = true;
            this.txt_bardashtkol.Size = new Size(0xc1, 30);
            this.txt_bardashtkol.TabIndex = 80;
            this.txt_bardashtkol.TabStop = false;
            this.txt_bardashtkol.Text = "0";
            this.txt_bardashtkol.TextAlign = HorizontalAlignment.Center;
            this.txt_bardashtkol.TextChanged += new EventHandler(this.txt_bardashtkol_TextChanged);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(15, 0xa6);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x1f, 0x15);
            this.label2.TabIndex = 0x52;
            this.label2.Text = "ریال";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(250, 0xa7);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x67, 0x15);
            this.label3.TabIndex = 0x51;
            this.label3.Text = "جمع کل مبالغ فوق:";
            this.txt_bardashtrprman.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bardashtrprman.Location = new Point(0x33, 0x5d);
            this.txt_bardashtrprman.Name = "txt_bardashtrprman";
            this.txt_bardashtrprman.ReadOnly = true;
            this.txt_bardashtrprman.Size = new Size(0xc1, 30);
            this.txt_bardashtrprman.TabIndex = 0x4d;
            this.txt_bardashtrprman.TabStop = false;
            this.txt_bardashtrprman.Text = "0";
            this.txt_bardashtrprman.TextAlign = HorizontalAlignment.Center;
            this.txt_bardashtrprman.TextChanged += new EventHandler(this.txt_bardashtrprman_TextChanged);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(15, 0x60);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x1f, 0x15);
            this.label4.TabIndex = 0x4f;
            this.label4.Text = "ریال";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0xfb, 0x61);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0xf1, 0x15);
            this.label5.TabIndex = 0x4e;
            this.label5.Text = "جمع وجوه انتقال داده شده به صندوق تعمیرکاران:";
            this.txt_bardashtmodir.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bardashtmodir.Location = new Point(0x33, 60);
            this.txt_bardashtmodir.Name = "txt_bardashtmodir";
            this.txt_bardashtmodir.ReadOnly = true;
            this.txt_bardashtmodir.Size = new Size(0xc1, 30);
            this.txt_bardashtmodir.TabIndex = 0x4a;
            this.txt_bardashtmodir.TabStop = false;
            this.txt_bardashtmodir.Text = "0";
            this.txt_bardashtmodir.TextAlign = HorizontalAlignment.Center;
            this.txt_bardashtmodir.TextChanged += new EventHandler(this.txt_bardashtmodir_TextChanged);
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(15, 0x3f);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0x1f, 0x15);
            this.label15.TabIndex = 0x4c;
            this.label15.Text = "ریال";
            this.label16.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(0xf8, 0x40);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x117, 0x15);
            this.label16.TabIndex = 0x4b;
            this.label16.Text = "جمع وجوه برداشت شده از صندوق توسط مدیر فروشگاه:";
            this.txt_bardashtkharid.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bardashtkharid.Location = new Point(0x33, 0x1b);
            this.txt_bardashtkharid.Name = "txt_bardashtkharid";
            this.txt_bardashtkharid.ReadOnly = true;
            this.txt_bardashtkharid.Size = new Size(0xc1, 30);
            this.txt_bardashtkharid.TabIndex = 0x47;
            this.txt_bardashtkharid.TabStop = false;
            this.txt_bardashtkharid.Text = "0";
            this.txt_bardashtkharid.TextAlign = HorizontalAlignment.Center;
            this.txt_bardashtkharid.TextChanged += new EventHandler(this.txt_bardashtkharid_TextChanged);
            this.label17.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(15, 0x1f);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x1f, 0x15);
            this.label17.TabIndex = 0x49;
            this.label17.Text = "ریال";
            this.label18.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(0xf9, 30);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x103, 0x15);
            this.label18.TabIndex = 0x48;
            this.label18.Text = "جمع وجوه برداشت شده بابت خرید ها ،هزینه ها و... :";
            this.groupBox3.Controls.Add(this.txt_cash);
            this.groupBox3.Controls.Add(this.label23);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.ForeColor = Color.Green;
            this.groupBox3.Location = new Point(12, 12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x155, 0x5d);
            this.groupBox3.TabIndex = 0x53;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "موجودی صندوق بر اساس واریزها و برداشت ها:";
            this.txt_cash.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_cash.Location = new Point(0x2d, 40);
            this.txt_cash.Name = "txt_cash";
            this.txt_cash.ReadOnly = true;
            this.txt_cash.Size = new Size(0x114, 30);
            this.txt_cash.TabIndex = 0x47;
            this.txt_cash.TabStop = false;
            this.txt_cash.Text = "0";
            this.txt_cash.TextAlign = HorizontalAlignment.Center;
            this.txt_cash.TextChanged += new EventHandler(this.txt_cash_TextChanged);
            this.label23.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label23.Location = new Point(9, 0x2c);
            this.label23.Name = "label23";
            this.label23.Size = new Size(0x1f, 0x15);
            this.label23.TabIndex = 0x49;
            this.label23.Text = "ریال";
            this.groupBox4.Controls.Add(this.txt_cashfeli);
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.ForeColor = Color.Green;
            this.groupBox4.Location = new Point(12, 0x77);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x155, 90);
            this.groupBox4.TabIndex = 0x54;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "موجودی فعلی صندوق:";
            this.txt_cashfeli.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_cashfeli.Location = new Point(0x2d, 40);
            this.txt_cashfeli.Name = "txt_cashfeli";
            this.txt_cashfeli.ReadOnly = true;
            this.txt_cashfeli.Size = new Size(0x114, 30);
            this.txt_cashfeli.TabIndex = 0x47;
            this.txt_cashfeli.TabStop = false;
            this.txt_cashfeli.Text = "0";
            this.txt_cashfeli.TextAlign = HorizontalAlignment.Center;
            this.txt_cashfeli.TextChanged += new EventHandler(this.txt_cashfeli_TextChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(9, 0x2c);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x1f, 0x15);
            this.label1.TabIndex = 0x49;
            this.label1.Text = "ریال";
            this.lbl_blue.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_blue.ForeColor = Color.Blue;
            this.lbl_blue.Location = new Point(0x51, 0xd9);
            this.lbl_blue.Name = "lbl_blue";
            this.lbl_blue.Size = new Size(0xc3, 0x15);
            this.lbl_blue.TabIndex = 0x4a;
            this.lbl_blue.Text = "***موجودی صندوق صحیح است***";
            this.lbl_blue.Visible = false;
            this.lbl_red.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_red.ForeColor = Color.Red;
            this.lbl_red.Location = new Point(0x53, 240);
            this.lbl_red.Name = "lbl_red";
            this.lbl_red.Size = new Size(0xc3, 0x15);
            this.lbl_red.TabIndex = 0x55;
            this.lbl_red.Text = "***موجودی صندوق صحیح نیست***";
            this.lbl_red.Visible = false;
            this.button1.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button1.Location = new Point(12, 0x120);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x155, 0x1f);
            this.button1.TabIndex = 0x56;
            this.button1.Text = "مشاهده ریز تراکنش ها";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "79b3cdf2c67c43b4a9a3d7d7637d6805";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.button2.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button2.Location = new Point(12, 0x160);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x155, 0x1f);
            this.button2.TabIndex = 0x57;
            this.button2.Text = "اصلاح و تراز موجودی صندوق با تراکنش ها";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.txt_pass.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_pass.Location = new Point(0x51, 0x184);
            this.txt_pass.Name = "txt_pass";
            this.txt_pass.PasswordChar = '*';
            this.txt_pass.Size = new Size(0xc1, 30);
            this.txt_pass.TabIndex = 0x53;
            this.txt_pass.TabStop = false;
            this.txt_pass.TextAlign = HorizontalAlignment.Center;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x38a, 0x1a8);
            base.Controls.Add(this.txt_pass);
            base.Controls.Add(this.button2);
            base.Controls.Add(this.button1);
            base.Controls.Add(this.lbl_red);
            base.Controls.Add(this.lbl_blue);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.groupBox3);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_CashTotalbill";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "صورت حساب کل صندوق";
            base.Load += new EventHandler(this.Frm_CashTotalbill_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_CashTotalbill_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_bardashtkharid_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bardashtkharid.Text != string.Empty)
                {
                    this.txt_bardashtkharid.Text = string.Format("{0:N0}", double.Parse(this.txt_bardashtkharid.Text.Replace(",", "")));
                    this.txt_bardashtkharid.Select(this.txt_bardashtkharid.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_bardashtkol_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bardashtkol.Text != string.Empty)
                {
                    this.txt_bardashtkol.Text = string.Format("{0:N0}", double.Parse(this.txt_bardashtkol.Text.Replace(",", "")));
                    this.txt_bardashtkol.Select(this.txt_bardashtkol.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_bardashtmodir_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bardashtmodir.Text != string.Empty)
                {
                    this.txt_bardashtmodir.Text = string.Format("{0:N0}", double.Parse(this.txt_bardashtmodir.Text.Replace(",", "")));
                    this.txt_bardashtmodir.Select(this.txt_bardashtmodir.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_bardashtrprman_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bardashtrprman.Text != string.Empty)
                {
                    this.txt_bardashtrprman.Text = string.Format("{0:N0}", double.Parse(this.txt_bardashtrprman.Text.Replace(",", "")));
                    this.txt_bardashtrprman.Select(this.txt_bardashtrprman.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_cash_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_cash.Text != string.Empty)
                {
                    this.txt_cash.Text = string.Format("{0:N0}", double.Parse(this.txt_cash.Text.Replace(",", "")));
                    this.txt_cash.Select(this.txt_cash.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_cashfeli_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_cashfeli.Text != string.Empty)
                {
                    this.txt_cashfeli.Text = string.Format("{0:N0}", double.Parse(this.txt_cashfeli.Text.Replace(",", "")));
                    this.txt_cashfeli.Select(this.txt_cashfeli.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_posbar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_posbar.Text != string.Empty)
                {
                    this.txt_posbar.Text = string.Format("{0:N0}", double.Parse(this.txt_posbar.Text.Replace(",", "")));
                    this.txt_posbar.Select(this.txt_posbar.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_varizkol_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_varizkol.Text != string.Empty)
                {
                    this.txt_varizkol.Text = string.Format("{0:N0}", double.Parse(this.txt_varizkol.Text.Replace(",", "")));
                    this.txt_varizkol.Select(this.txt_varizkol.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_varizmodir_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_varizmodir.Text != string.Empty)
                {
                    this.txt_varizmodir.Text = string.Format("{0:N0}", double.Parse(this.txt_varizmodir.Text.Replace(",", "")));
                    this.txt_varizmodir.Select(this.txt_varizmodir.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_varizorder_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_varizorder.Text != string.Empty)
                {
                    this.txt_varizorder.Text = string.Format("{0:N0}", double.Parse(this.txt_varizorder.Text.Replace(",", "")));
                    this.txt_varizorder.Select(this.txt_varizorder.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_varizrprman_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_varizrprman.Text != string.Empty)
                {
                    this.txt_varizrprman.Text = string.Format("{0:N0}", double.Parse(this.txt_varizrprman.Text.Replace(",", "")));
                    this.txt_varizrprman.Select(this.txt_varizrprman.TextLength, 0);
                }
            }
            catch
            {
            }
        }
    }
}

