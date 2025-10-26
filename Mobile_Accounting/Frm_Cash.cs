namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Cash : Form
    {
        private RadButton btn_Bardasht;
        private RadButton btn_Deposit;
        private RadButton btn_enteghalpos;
        private RadButton btn_exit;
        private RadButton Btn_Listtrans;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox haJrQwaGfhw;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Class2 PyKrAjwstdv;
        private RadButton radButton1;
        private RadButton radButton2;
        private TextBox txt_bardashtkol;
        private TextBox txt_Cash;
        private TextBox txt_CheckD;
        private TextBox txt_CheckP;
        private TextBox txt_SCheckD;
        private TextBox txt_SCheckP;
        private TextBox txt_varizkol;

        public Frm_Cash()
        {
            Class16.AhRyqQNzr6TmT();
            this.PyKrAjwstdv = new Class2();
            this.InitializeComponent();
        }

        private void btn_Bardasht_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_Bardasht().ShowDialog();
                try
                {
                    double num = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                    this.txt_Cash.Text = num.ToString();
                    if (num < 0.0)
                    {
                        this.haJrQwaGfhw.Text = "0";
                    }
                    else
                    {
                        this.haJrQwaGfhw.Text = this.txt_Cash.Text;
                    }
                }
                catch
                {
                    base.Close();
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_Deposit_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_Sarmaye().ShowDialog();
                try
                {
                    double num = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                    this.txt_Cash.Text = num.ToString();
                    if (num < 0.0)
                    {
                        this.haJrQwaGfhw.Text = "0";
                    }
                    else
                    {
                        this.haJrQwaGfhw.Text = this.txt_Cash.Text;
                    }
                }
                catch
                {
                    base.Close();
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_enteghalpos_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_Sbtposhesab3().ShowDialog();
                try
                {
                    double num = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                    this.txt_Cash.Text = num.ToString();
                    if (num < 0.0)
                    {
                        this.haJrQwaGfhw.Text = "0";
                    }
                    else
                    {
                        this.haJrQwaGfhw.Text = this.txt_Cash.Text;
                    }
                }
                catch
                {
                    base.Close();
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void Btn_Listtrans_Click(object sender, EventArgs e)
        {
            new Frm_CashTrans().ShowDialog();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Cash_Load(object sender, EventArgs e)
        {
            string str = "0";
            string str2 = "0";
            string str3 = "0";
            string str4 = "0";
            string str5 = "0";
            string str6 = "0";
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            double num5 = 0.0;
            double num6 = 0.0;
            double num7 = 0.0;
            double num8 = 0.0;
            double num9 = 0.0;
            string str7 = "0";
            PersianCalendar calendar = new PersianCalendar();
            string str8 = "";
            string str9 = "";
            int month = calendar.GetMonth(DateTime.Now);
            int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
            if (month < 10)
            {
                str8 = "0";
            }
            if (dayOfMonth < 10)
            {
                str9 = "0";
            }
            string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str8, calendar.GetMonth(DateTime.Now), "/", str9, calendar.GetDayOfMonth(DateTime.Now) });
            str4 = this.PyKrAjwstdv.method_5(string.Concat(new object[] { "SELECT Sum(Bestankar) FROM CashAccount where Type = '", 2, "' Or Type = '", 13, "' Or Type = '", 4, "'    " }));
            str7 = this.PyKrAjwstdv.method_5(string.Concat(new object[] { "SELECT Sum(Bestankar) FROM CashAccount where Tick1 = 1 And (Type = '", 2, "' Or Type = '", 13, "' Or Type = '", 4, "') " }));
            str = this.PyKrAjwstdv.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 1, "' Or Type = '", 3, "' Or Type = '", 9, "' Or Type = '", 0x63, "' Or Type = '", 11, "'  " }));
            string str10 = this.PyKrAjwstdv.method_5("SELECT Sum(Bestankar) FROM CashAccount where Tick1 = 1 ");
            if ((str10 == "") | (str10 == null))
            {
                str10 = "0";
            }
            if ((str4 == "") | (str4 == null))
            {
                str4 = "0";
            }
            if ((str7 == "") | (str7 == null))
            {
                str7 = "0";
            }
            if ((str == "") | (str == null))
            {
                str = "0";
            }
            num4 = Convert.ToDouble(str4) - Convert.ToDouble(str7);
            num = Convert.ToDouble(str) - Convert.ToDouble(str10);
            str3 = this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM CashAccount where Ctm_ID = '" + -2 + "' ");
            str2 = this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM CashAccount where Ctm_ID = '" + -3 + "' ");
            str5 = this.PyKrAjwstdv.method_5("SELECT Sum(Bestankar) FROM CashAccount where Ctm_ID = '" + -4 + "' ");
            str6 = this.PyKrAjwstdv.method_5("SELECT Sum(Bestankar) FROM CashAccount where Ctm_ID = '" + -5 + "' ");
            if ((str3 == "") | (str3 == null))
            {
                str3 = "0";
            }
            if ((str2 == "") | (str2 == null))
            {
                str2 = "0";
            }
            if ((str5 == "") | (str5 == null))
            {
                str5 = "0";
            }
            if ((str6 == "") | (str6 == null))
            {
                str6 = "0";
            }
            num3 = Convert.ToDouble(str3);
            num2 = Convert.ToDouble(str2);
            num5 = Convert.ToDouble(str5);
            num6 = Convert.ToDouble(str6);
            double num12 = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
            double num13 = 0.0;
            try
            {
                num13 = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM CashAccount where Tick1= 1"));
            }
            catch (Exception)
            {
                num13 = 0.0;
            }
            double num14 = 0.0;
            try
            {
                num14 = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT Sum(Bestankar) FROM CashAccount where Tick1= 1"));
            }
            catch (Exception)
            {
                num14 = 0.0;
            }
            double num15 = num13 - num14;
            num7 = (num2 + num) + num3;
            num8 = ((num4 + num5) + num6) + num15;
            this.txt_varizkol.Text = num7.ToString();
            this.txt_bardashtkol.Text = num8.ToString();
            num9 = num7 - num8;
            string str11 = "";
            string str12 = "";
            double num16 = num9 - num12;
            int textLength = this.txt_varizkol.TextLength;
            int num18 = this.txt_bardashtkol.TextLength;
            if ((textLength >= 0x11) | (num18 >= 0x11))
            {
                if (num16 < 0.0)
                {
                    num16 *= -1.0;
                }
                if ((num16 > 0.0) && (num16 < 100000.0))
                {
                    str11 = num12.ToString();
                    str12 = num12.ToString();
                }
                else
                {
                    str11 = num9.ToString();
                    str12 = num12.ToString();
                }
            }
            else
            {
                str11 = num9.ToString();
                str12 = num12.ToString();
            }
            if (str11 != str12)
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
                    command.CommandText = "update Cash1 set TMoney='" + num9 + "'  WHERE ID= 1 ";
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
            }
            string str13 = "";
            try
            {
                try
                {
                    bool flag = false;
                    try
                    {
                        flag = Convert.ToBoolean(this.PyKrAjwstdv.method_5("SELECT Tick_manfi FROM Cash1 where ID = 1 "));
                    }
                    catch
                    {
                        flag = false;
                    }
                    double num19 = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                    this.txt_Cash.Text = num19.ToString();
                    this.txt_CheckD.Text = this.PyKrAjwstdv.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Type = '" + 1 + "' ");
                    this.txt_CheckP.Text = this.PyKrAjwstdv.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Type = '" + 2 + "' ");
                    if (this.txt_CheckD.Text != "0")
                    {
                        this.txt_SCheckD.Text = this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM Check1 where Receipt = 0 And Type = '" + 1 + "' ");
                    }
                    if (this.txt_CheckP.Text != "0")
                    {
                        this.txt_SCheckP.Text = this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM Check1 where Receipt = 0 And Type = '" + 2 + "' ");
                    }
                    if (num19 < 0.0)
                    {
                        this.haJrQwaGfhw.Text = "0";
                    }
                    else
                    {
                        this.haJrQwaGfhw.Text = this.txt_Cash.Text;
                    }
                    if (!flag)
                    {
                        string str14 = "";
                        int num20 = 0;
                        int num21 = 0;
                        do
                        {
                            num20++;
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
                            try
                            {
                                SqlCommand command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                    Transaction = transaction2
                                };
                                reader = command3.ExecuteReader();
                                while (reader.Read())
                                {
                                    str14 = reader["TMoney"].ToString();
                                }
                                reader.Close();
                                double num22 = Convert.ToDouble(str14);
                                this.txt_Cash.Text = str14;
                                double num23 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 2 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num23 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num24 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 3 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num24 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num25 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 4 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num25 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num26 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 5 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num26 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num27 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 6 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num27 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num28 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 7 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num28 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num29 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 8 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num29 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num30 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 9 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num30 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                double num31 = 0.0;
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 10 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num31 = Convert.ToDouble(reader["TMoney"]);
                                }
                                reader.Close();
                                if (num23 < 0.0)
                                {
                                    double num32 = num22 + Convert.ToDouble(num23);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num32) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 2;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num24 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num33 = Convert.ToDouble(str14) + Convert.ToDouble(num24);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num33) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 3;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num25 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num34 = Convert.ToDouble(str14) + Convert.ToDouble(num25);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num34) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 4;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num26 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num35 = Convert.ToDouble(str14) + Convert.ToDouble(num26);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num35) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 5;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num27 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num36 = Convert.ToDouble(str14) + Convert.ToDouble(num27);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num36) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 6;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num28 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num37 = Convert.ToDouble(str14) + Convert.ToDouble(num28);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num37) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 7;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num29 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num38 = Convert.ToDouble(str14) + Convert.ToDouble(num29);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num38) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 8;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num30 < 0.0)
                                {
                                    command3 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) {
                                        Transaction = transaction2
                                    };
                                    reader = command3.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num39 = Convert.ToDouble(str14) + Convert.ToDouble(num30);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num39) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 9;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                if (num31 < 0.0)
                                {
                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader.Read())
                                    {
                                        str14 = reader["TMoney"].ToString();
                                    }
                                    reader.Close();
                                    double num40 = Convert.ToDouble(str14) + Convert.ToDouble(num31);
                                    command2.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num40) + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    command2.CommandText = "update Cash1 set TMoney='0'  WHERE ID= " + 10;
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                    str13 = str13 + "1";
                                }
                                try
                                {
                                    command2.CommandText = "update Cash1 set Tick_manfi='" + 1 + "'  WHERE ID= 1 ";
                                    command2.Transaction = transaction2;
                                    command2.ExecuteNonQuery();
                                }
                                catch
                                {
                                    try
                                    {
                                        using (DbConnection connection3 = new SqlConnection(Class2.string_1))
                                        {
                                            connection3.Open();
                                            using (DbCommand command13 = new SqlCommand("IF NOT EXISTS(select column_name from INFORMATION_SCHEMA.columns where table_name = 'Cash1' and column_name = 'Tick_manfi') alter table [Cash1] add [Tick_manfi] bit"))
                                            {
                                                command13.Connection = connection3;
                                                command13.ExecuteNonQuery();
                                            }
                                            connection3.Close();
                                        }
                                        command2.CommandText = "update Cash1 set Tick_manfi='" + 1 + "'  WHERE ID= 1 ";
                                        command2.Transaction = transaction2;
                                        command2.ExecuteNonQuery();
                                    }
                                    catch
                                    {
                                    }
                                }
                                transaction2.Commit();
                                connection2.Close();
                                num21 = 1;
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
                                if (num20 > 5)
                                {
                                    num21 = 1;
                                    MessageBox.Show(exception2.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                }
                            }
                        }
                        while (num21 == 0);
                    }
                }
                catch
                {
                    MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    base.Close();
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
                base.Close();
            }
            if (str13.Contains("1"))
            {
                try
                {
                    MessageBox.Show("موجودی منفی صندوق تعمیرکاران اصلاح شد");
                    this.txt_Cash.Text = this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 ");
                    this.txt_CheckD.Text = this.PyKrAjwstdv.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Type = '" + 1 + "' ");
                    this.txt_CheckP.Text = this.PyKrAjwstdv.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Type = '" + 2 + "' ");
                    if (this.txt_CheckD.Text != "0")
                    {
                        this.txt_SCheckD.Text = this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM Check1 where Receipt = 0 And Type = '" + 1 + "' ");
                    }
                    if (this.txt_CheckP.Text != "0")
                    {
                        this.txt_SCheckP.Text = this.PyKrAjwstdv.method_5("SELECT Sum(Amount) FROM Check1 where Receipt = 0 And Type = '" + 2 + "' ");
                    }
                    this.haJrQwaGfhw.Text = this.txt_Cash.Text;
                }
                catch
                {
                    base.Close();
                }
            }
        }

        private void haJrQwaGfhw_TextChanged(object sender, EventArgs e)
        {
            if (!this.haJrQwaGfhw.Text.Contains("-") && (this.haJrQwaGfhw.Text != string.Empty))
            {
                this.haJrQwaGfhw.Text = string.Format("{0:N0}", double.Parse(this.haJrQwaGfhw.Text.Replace(",", "")));
                this.haJrQwaGfhw.Select(this.haJrQwaGfhw.TextLength, 0);
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Cash));
            this.groupBox1 = new GroupBox();
            this.radButton2 = new RadButton();
            this.btn_enteghalpos = new RadButton();
            this.Btn_Listtrans = new RadButton();
            this.radButton1 = new RadButton();
            this.haJrQwaGfhw = new TextBox();
            this.label6 = new Label();
            this.btn_Bardasht = new RadButton();
            this.btn_Deposit = new RadButton();
            this.txt_Cash = new TextBox();
            this.label1 = new Label();
            this.groupBox2 = new GroupBox();
            this.txt_SCheckP = new TextBox();
            this.label5 = new Label();
            this.txt_CheckP = new TextBox();
            this.label4 = new Label();
            this.txt_SCheckD = new TextBox();
            this.label3 = new Label();
            this.txt_CheckD = new TextBox();
            this.label2 = new Label();
            this.btn_exit = new RadButton();
            this.txt_varizkol = new TextBox();
            this.txt_bardashtkol = new TextBox();
            this.groupBox1.SuspendLayout();
            this.radButton2.BeginInit();
            this.btn_enteghalpos.BeginInit();
            this.Btn_Listtrans.BeginInit();
            this.radButton1.BeginInit();
            this.btn_Bardasht.BeginInit();
            this.btn_Deposit.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_exit.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.radButton2);
            this.groupBox1.Controls.Add(this.btn_enteghalpos);
            this.groupBox1.Controls.Add(this.Btn_Listtrans);
            this.groupBox1.Controls.Add(this.radButton1);
            this.groupBox1.Controls.Add(this.haJrQwaGfhw);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.btn_Bardasht);
            this.groupBox1.Controls.Add(this.btn_Deposit);
            this.groupBox1.Controls.Add(this.txt_Cash);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(8, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x17b, 0xac);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x10, 0x84);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x15a, 0x1f);
            this.radButton2.TabIndex = 8;
            this.radButton2.Text = "مشاهده گزارش تراکنش های صندوق";
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.btn_enteghalpos.Cursor = Cursors.Hand;
            this.btn_enteghalpos.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_enteghalpos.Location = new Point(0x10, 0x5f);
            this.btn_enteghalpos.Name = "btn_enteghalpos";
            this.btn_enteghalpos.Size = new Size(0x6f, 0x1f);
            this.btn_enteghalpos.TabIndex = 5;
            this.btn_enteghalpos.Text = "انتقال به حساب";
            this.btn_enteghalpos.Click += new EventHandler(this.btn_enteghalpos_Click);
            this.Btn_Listtrans.Cursor = Cursors.Hand;
            this.Btn_Listtrans.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.Btn_Listtrans.Location = new Point(14, 0xac);
            this.Btn_Listtrans.Name = "Btn_Listtrans";
            this.Btn_Listtrans.Size = new Size(350, 0x1f);
            this.Btn_Listtrans.TabIndex = 7;
            this.Btn_Listtrans.Text = "مشاهده لیست تراکنش های انجام شده توسط مدیر";
            this.Btn_Listtrans.Visible = false;
            this.Btn_Listtrans.Click += new EventHandler(this.Btn_Listtrans_Click);
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Enabled = false;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(-22, 0x89);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x16, 0x1f);
            this.radButton1.TabIndex = 4;
            this.radButton1.Text = "انتقال وجه به صندوق تعمیرکاران";
            this.radButton1.Visible = false;
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.haJrQwaGfhw.BackColor = Color.White;
            this.haJrQwaGfhw.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.haJrQwaGfhw.Location = new Point(6, 0x38);
            this.haJrQwaGfhw.Name = "txt_ghabelbar";
            this.haJrQwaGfhw.ReadOnly = true;
            this.haJrQwaGfhw.Size = new Size(0xd3, 30);
            this.haJrQwaGfhw.TabIndex = 6;
            this.haJrQwaGfhw.TabStop = false;
            this.haJrQwaGfhw.TextAlign = HorizontalAlignment.Center;
            this.haJrQwaGfhw.TextChanged += new EventHandler(this.haJrQwaGfhw_TextChanged);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xde, 60);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x74, 0x15);
            this.label6.TabIndex = 5;
            this.label6.Text = "موجودی قابل برداشت:";
            this.btn_Bardasht.Cursor = Cursors.Hand;
            this.btn_Bardasht.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Bardasht.Location = new Point(0x85, 0x5f);
            this.btn_Bardasht.Name = "btn_Bardasht";
            this.btn_Bardasht.Size = new Size(0x6f, 0x1f);
            this.btn_Bardasht.TabIndex = 4;
            this.btn_Bardasht.Text = "برداشت وجه";
            this.btn_Bardasht.Click += new EventHandler(this.btn_Bardasht_Click);
            this.btn_Deposit.Cursor = Cursors.Hand;
            this.btn_Deposit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Deposit.Location = new Point(0xfb, 0x5f);
            this.btn_Deposit.Name = "btn_Deposit";
            this.btn_Deposit.Size = new Size(0x6f, 0x1f);
            this.btn_Deposit.TabIndex = 3;
            this.btn_Deposit.Text = "واریز وجه";
            this.btn_Deposit.Click += new EventHandler(this.btn_Deposit_Click);
            this.txt_Cash.BackColor = Color.White;
            this.txt_Cash.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cash.Location = new Point(6, 20);
            this.txt_Cash.Name = "txt_Cash";
            this.txt_Cash.ReadOnly = true;
            this.txt_Cash.RightToLeft = RightToLeft.No;
            this.txt_Cash.Size = new Size(0xd3, 30);
            this.txt_Cash.TabIndex = 2;
            this.txt_Cash.TabStop = false;
            this.txt_Cash.TextAlign = HorizontalAlignment.Center;
            this.txt_Cash.TextChanged += new EventHandler(this.txt_Cash_TextChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xde, 0x18);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x95, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "کل موجودی صندوق فروشگاه:";
            this.groupBox2.Controls.Add(this.txt_SCheckP);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txt_CheckP);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_SCheckD);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_CheckD);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(8, 0xba);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x17b, 0xa6);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.txt_SCheckP.BackColor = Color.White;
            this.txt_SCheckP.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SCheckP.Location = new Point(0x11, 0x7a);
            this.txt_SCheckP.Name = "txt_SCheckP";
            this.txt_SCheckP.ReadOnly = true;
            this.txt_SCheckP.Size = new Size(0xa2, 30);
            this.txt_SCheckP.TabIndex = 8;
            this.txt_SCheckP.TabStop = false;
            this.txt_SCheckP.TextAlign = HorizontalAlignment.Center;
            this.txt_SCheckP.TextChanged += new EventHandler(this.txt_SCheckP_TextChanged);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0xb7, 0x7e);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0xb5, 0x15);
            this.label5.TabIndex = 8;
            this.label5.Text = "مبلغ چک های پرداختی تسویه نشده:";
            this.txt_CheckP.BackColor = Color.White;
            this.txt_CheckP.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CheckP.Location = new Point(0x11, 0x58);
            this.txt_CheckP.Name = "txt_CheckP";
            this.txt_CheckP.ReadOnly = true;
            this.txt_CheckP.Size = new Size(0xa2, 30);
            this.txt_CheckP.TabIndex = 7;
            this.txt_CheckP.TabStop = false;
            this.txt_CheckP.TextAlign = HorizontalAlignment.Center;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xb7, 0x5c);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0xba, 0x15);
            this.label4.TabIndex = 6;
            this.label4.Text = "تعداد چک های پرداختی تسویه نشده:";
            this.txt_SCheckD.BackColor = Color.White;
            this.txt_SCheckD.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SCheckD.Location = new Point(0x11, 0x36);
            this.txt_SCheckD.Name = "txt_SCheckD";
            this.txt_SCheckD.ReadOnly = true;
            this.txt_SCheckD.Size = new Size(0xa2, 30);
            this.txt_SCheckD.TabIndex = 6;
            this.txt_SCheckD.TabStop = false;
            this.txt_SCheckD.TextAlign = HorizontalAlignment.Center;
            this.txt_SCheckD.TextChanged += new EventHandler(this.txt_SCheckD_TextChanged);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xb7, 0x3a);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0xb1, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "مبلغ چک های دریافتی وصول نشده:";
            this.txt_CheckD.BackColor = Color.White;
            this.txt_CheckD.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CheckD.Location = new Point(0x11, 0x13);
            this.txt_CheckD.Name = "txt_CheckD";
            this.txt_CheckD.ReadOnly = true;
            this.txt_CheckD.Size = new Size(0xa2, 30);
            this.txt_CheckD.TabIndex = 5;
            this.txt_CheckD.TabStop = false;
            this.txt_CheckD.TextAlign = HorizontalAlignment.Center;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xb7, 0x18);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0xb6, 0x15);
            this.label2.TabIndex = 0;
            this.label2.Text = "تعداد چک های دریافتی وصول نشده:";
            this.btn_exit.Cursor = Cursors.Hand;
            this.btn_exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_exit.Location = new Point(0x9a, 360);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new Size(0x56, 0x1f);
            this.btn_exit.TabIndex = 9;
            this.btn_exit.Text = "خروج";
            this.btn_exit.Click += new EventHandler(this.btn_exit_Click);
            this.txt_varizkol.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_varizkol.Location = new Point(0x65, 0x1be);
            this.txt_varizkol.Name = "txt_varizkol";
            this.txt_varizkol.ReadOnly = true;
            this.txt_varizkol.Size = new Size(0xc1, 30);
            this.txt_varizkol.TabIndex = 0x51;
            this.txt_varizkol.TabStop = false;
            this.txt_varizkol.Text = "0";
            this.txt_varizkol.TextAlign = HorizontalAlignment.Center;
            this.txt_bardashtkol.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bardashtkol.Location = new Point(0x65, 0x1cf);
            this.txt_bardashtkol.Name = "txt_bardashtkol";
            this.txt_bardashtkol.ReadOnly = true;
            this.txt_bardashtkol.Size = new Size(0xc1, 30);
            this.txt_bardashtkol.TabIndex = 0x52;
            this.txt_bardashtkol.TabStop = false;
            this.txt_bardashtkol.Text = "0";
            this.txt_bardashtkol.TextAlign = HorizontalAlignment.Center;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x18a, 0x191);
            base.Controls.Add(this.txt_varizkol);
            base.Controls.Add(this.txt_bardashtkol);
            base.Controls.Add(this.btn_exit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Cash";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "صندوق فروشگاه";
            base.Load += new EventHandler(this.Frm_Cash_Load);
            base.KeyDown += new KeyEventHandler(this.rTxrAfeTorW);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.radButton2.EndInit();
            this.btn_enteghalpos.EndInit();
            this.Btn_Listtrans.EndInit();
            this.radButton1.EndInit();
            this.btn_Bardasht.EndInit();
            this.btn_Deposit.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_exit.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_Enteghal().ShowDialog();
                try
                {
                    double num = Convert.ToDouble(this.PyKrAjwstdv.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                    this.txt_Cash.Text = num.ToString();
                    if (num < 0.0)
                    {
                        this.haJrQwaGfhw.Text = "0";
                    }
                    else
                    {
                        this.haJrQwaGfhw.Text = this.txt_Cash.Text;
                    }
                }
                catch
                {
                    base.Close();
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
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

        private void rTxrAfeTorW(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void txt_Cash_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Cash.Text.Contains("-") && (this.txt_Cash.Text != string.Empty))
            {
                this.txt_Cash.Text = string.Format("{0:N0}", double.Parse(this.txt_Cash.Text.Replace(",", "")));
                this.txt_Cash.Select(this.txt_Cash.TextLength, 0);
            }
        }

        private void txt_SCheckD_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_SCheckD.Text.Contains("-") && (this.txt_SCheckD.Text != string.Empty))
            {
                this.txt_SCheckD.Text = string.Format("{0:N0}", double.Parse(this.txt_SCheckD.Text.Replace(",", "")));
                this.txt_SCheckD.Select(this.txt_SCheckD.TextLength, 0);
            }
        }

        private void txt_SCheckP_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_SCheckP.Text.Contains("-") && (this.txt_SCheckP.Text != string.Empty))
            {
                this.txt_SCheckP.Text = string.Format("{0:N0}", double.Parse(this.txt_SCheckP.Text.Replace(",", "")));
                this.txt_SCheckP.Select(this.txt_SCheckP.TextLength, 0);
            }
        }
    }
}

