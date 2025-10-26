namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Hesabdaftari1 : Form
    {
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private Bedehkar_BestankarTableAdapter bedehkar_BestankarTableAdapter_0;
        private DataGridViewCheckBoxColumn bedehkarDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn bestankarDataGridViewCheckBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_Delete;
        private RadButton btn_edit;
        private RadButton btn_Gozaresh;
        private RadButton btn_search;
        private CheckBox chkbox_date;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DateTimeSelector date_end;
        private DateTimeSelector date_start;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn date2DataGridViewTextBoxColumn;
        private DataGridView dgv_Ctm;
        private DataGridView dgv_hesabdaftari;
        private StiReportDataSource dgv_hesabdaftari_1;
        private StiReportDataSource dgv_hesabdaftari_2;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private GClass9 gclass9_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID_Essential;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private Label label1;
        private Label label13;
        private Label label15;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label lbl_natijeh;
        private DataGridViewTextBoxColumn Longtext1;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number3DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number4DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orderIDDataGridViewTextBoxColumn;
        private RadButton rdb_sbtnewhesab;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn Tick1;
        private Label txt_ctmname;
        private System.Windows.Forms.TextBox txt_Natijeh;
        private System.Windows.Forms.TextBox txt_Totalbedehkari;
        private System.Windows.Forms.TextBox txt_Totalbestan;
        private DataGridViewCheckBoxColumn vosoolDataGridViewCheckBoxColumn;

        public Frm_Hesabdaftari1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[0].Value) == "0")
                {
                    MessageBox.Show("این سطر قابل حذف نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (this.dgv_hesabdaftari.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از موارد را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    int index = 0;
                    index = this.dgv_hesabdaftari.SelectedRows[0].Index;
                    if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                    {
                        try
                        {
                            string str = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[0].Value);
                            string str2 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[1].Value);
                            string str3 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[2].Value);
                            string str4 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[5].Value);
                            string str5 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[4].Value);
                            System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[6].Value);
                            string str6 = "حذف یک مورد از حساب دفتری مشتری-" + System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[3].Value);
                            bool flag = false;
                            try
                            {
                                flag = System.Convert.ToBoolean(this.dgv_hesabdaftari.CurrentRow.Cells[7].Value);
                            }
                            catch
                            {
                                flag = false;
                            }
                            PersianCalendar calendar = new PersianCalendar();
                            string str7 = "";
                            string str8 = "";
                            int month = calendar.GetMonth(DateTime.Now);
                            int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                            if (month < 10)
                            {
                                str7 = "0";
                            }
                            if (dayOfMonth < 10)
                            {
                                str8 = "0";
                            }
                            string str9 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str7, calendar.GetMonth(DateTime.Now), "/", str8, calendar.GetDayOfMonth(DateTime.Now) });
                            string str10 = DateTime.Now.ToString("T");
                            string str11 = "حذف یک سطر از حساب های دفتری متفرقه مشتری، کد مشتری: " + str2;
                            if (flag)
                            {
                                if (System.Convert.ToDouble(str4) > 0.0)
                                {
                                    try
                                    {
                                        string str12 = "1";
                                        double num4 = 0.0;
                                        double num5 = 0.0;
                                        int num6 = 0;
                                        int num7 = 0;
                                        do
                                        {
                                            num6++;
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
                                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    num4 = System.Convert.ToDouble(reader["TMoney"]);
                                                }
                                                reader.Close();
                                                num5 = num4 + System.Convert.ToDouble(str4);
                                                double num8 = 0.0;
                                                int num9 = 0;
                                                reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                                while (reader.Read())
                                                {
                                                    num9 = System.Convert.ToInt32(reader[0]);
                                                }
                                                reader.Close();
                                                if (num9 > 0)
                                                {
                                                    string str13 = "";
                                                    double num10 = 0.0;
                                                    try
                                                    {
                                                        reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                        while (reader.Read())
                                                        {
                                                            str13 = reader[0].ToString();
                                                        }
                                                        reader.Close();
                                                        reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str13 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                        while (reader.Read())
                                                        {
                                                            num10 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                                        }
                                                        reader.Close();
                                                    }
                                                    catch
                                                    {
                                                        num10 = 0.0;
                                                    }
                                                    num8 = (System.Convert.ToDouble(0) + System.Convert.ToDouble(str4)) + System.Convert.ToDouble(num10);
                                                }
                                                double num11 = 0.0;
                                                num11 = System.Convert.ToDouble(str4);
                                                string str14 = "حساب دفتری-" + str3;
                                                command.CommandText = string.Concat(new object[] { 
                                                    "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", Class1.string_12, ", N'", str14, "', '", num11, "', '", str9, "', '", str12, "', N'", str6, "', N'", 0, "', N'', N'", 0,
                                                    "', N'", num8, "' )"
                                                });
                                                command.Transaction = transaction;
                                                command.ExecuteNonQuery();
                                                command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num5) + "'  WHERE ID= 1 ";
                                                command.Transaction = transaction;
                                                command.ExecuteNonQuery();
                                                transaction.Commit();
                                                num7 = 1;
                                                connection.Close();
                                                this.class2_0.method_1("DELETE FROM ZTabel2 where ID=" + str + " ");
                                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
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
                                                    MessageBox.Show(exception.Message + "خطا");
                                                }
                                            }
                                        }
                                        while (num7 == 0);
                                    }
                                    catch (Exception exception2)
                                    {
                                        MessageBox.Show(exception2.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    }
                                }
                                if (System.Convert.ToDouble(str5) <= 0.0)
                                {
                                    goto Label_0BEB;
                                }
                                try
                                {
                                    string str15 = "2";
                                    double num12 = 0.0;
                                    double num13 = 0.0;
                                    int num14 = 0;
                                    int num15 = 0;
                                    do
                                    {
                                        num14++;
                                        SqlTransaction transaction2 = null;
                                        SqlConnection connection2 = new SqlConnection {
                                            ConnectionString = Class2.string_1
                                        };
                                        SqlCommand command6 = new SqlCommand {
                                            Connection = connection2
                                        };
                                        connection2.Open();
                                        transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                                        SqlDataReader reader2 = null;
                                        try
                                        {
                                            reader2 = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader2.Read())
                                            {
                                                num12 = System.Convert.ToDouble(reader2["TMoney"]);
                                            }
                                            reader2.Close();
                                            num13 = num12 - System.Convert.ToDouble(str5);
                                            double num16 = 0.0;
                                            int num17 = 0;
                                            reader2 = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                            while (reader2.Read())
                                            {
                                                num17 = System.Convert.ToInt32(reader2[0]);
                                            }
                                            reader2.Close();
                                            if (num17 > 0)
                                            {
                                                string str16 = "";
                                                double num18 = 0.0;
                                                try
                                                {
                                                    reader2 = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        str16 = reader2[0].ToString();
                                                    }
                                                    reader2.Close();
                                                    reader2 = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str16 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                                    while (reader2.Read())
                                                    {
                                                        num18 = System.Convert.ToDouble(reader2["Mandeh_Final"]);
                                                    }
                                                    reader2.Close();
                                                }
                                                catch
                                                {
                                                    num18 = 0.0;
                                                }
                                                num16 = (System.Convert.ToDouble(0) - System.Convert.ToDouble(str5)) + System.Convert.ToDouble(num18);
                                            }
                                            double num19 = 0.0;
                                            num19 = System.Convert.ToDouble(str5);
                                            string str17 = "حساب دفتری-" + str3;
                                            command6.CommandText = string.Concat(new object[] { 
                                                "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", Class1.string_12, ", N'", str17, "', '", 0, "', '", str9, "', '", str15, "', N'", str6, "', N'", 0, "', N'', N'", num19,
                                                "', N'", num16, "' )"
                                            });
                                            command6.Transaction = transaction2;
                                            command6.ExecuteNonQuery();
                                            command6.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num13) + "'  WHERE ID= 1 ";
                                            command6.Transaction = transaction2;
                                            command6.ExecuteNonQuery();
                                            transaction2.Commit();
                                            num15 = 1;
                                            connection2.Close();
                                            this.class2_0.method_1("DELETE FROM ZTabel2 where ID=" + str + " ");
                                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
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
                                            if (num14 > 10)
                                            {
                                                num15 = 1;
                                                MessageBox.Show(exception3.Message + "خطا");
                                            }
                                        }
                                    }
                                    while (num15 == 0);
                                    goto Label_0BEB;
                                }
                                catch (Exception exception4)
                                {
                                    MessageBox.Show(exception4.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    goto Label_0BEB;
                                }
                            }
                            this.class2_0.method_1("DELETE FROM ZTabel2 where ID=" + str + " ");
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
                        Label_0BEB:
                            try
                            {
                                if (this.chkbox_date.Checked)
                                {
                                    string text = this.date_start.GetText("yyyy/MM/dd");
                                    string str19 = this.date_end.GetText("yyyy/MM/dd");
                                    try
                                    {
                                        SqlConnection connection3 = new SqlConnection {
                                            ConnectionString = Class2.string_1
                                        };
                                        SqlCommand selectCommand = new SqlCommand {
                                            CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str19 + "' ",
                                            CommandType = CommandType.Text,
                                            Connection = connection3
                                        };
                                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                        DataTable dataTable = new DataTable();
                                        connection3.Open();
                                        adapter.Fill(dataTable);
                                        connection3.Close();
                                        this.dgv_hesabdaftari.DataSource = dataTable;
                                        this.databaseDataSet_0.ZTabel2.Clear();
                                        adapter.Fill(this.databaseDataSet_0.ZTabel2);
                                        SqlConnection connection4 = new SqlConnection {
                                            ConnectionString = Class2.string_1
                                        };
                                        SqlCommand command12 = new SqlCommand {
                                            CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Date_1 BETWEEN '" + text + "' And '" + str19 + "' And Bedehkar = 1 And Vosool = 0 ",
                                            CommandType = CommandType.Text,
                                            Connection = connection4
                                        };
                                        SqlDataAdapter adapter2 = new SqlDataAdapter(command12);
                                        DataTable table2 = new DataTable();
                                        connection4.Open();
                                        adapter2.Fill(table2);
                                        connection4.Close();
                                        this.dgv_Ctm.DataSource = table2;
                                        this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                                        adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                                        double num20 = 0.0;
                                        try
                                        {
                                            if (this.dgv_Ctm.RowCount > 0)
                                            {
                                                foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                                                {
                                                    num20 = System.Convert.ToDouble(row.Cells[4].Value);
                                                    string str20 = row.Cells[1].Value.ToString();
                                                    string str21 = "کد:(" + str20 + ")" + row.Cells[8].Value.ToString();
                                                    string str22 = row.Cells[7].Value.ToString();
                                                    DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                                                    DataRow row2 = dataSource.NewRow();
                                                    row2["ID"] = "0";
                                                    row2["Number1"] = Class1.string_12;
                                                    row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                                    row2["Longtext1"] = str21;
                                                    row2["Number4"] = "0";
                                                    row2["Number3"] = num20;
                                                    row2["Text1"] = str22;
                                                    dataSource.Rows.Add(row2);
                                                    dataSource.AcceptChanges();
                                                    this.dgv_hesabdaftari.DataSource = dataSource;
                                                }
                                            }
                                        }
                                        catch
                                        {
                                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                            base.Close();
                                            return;
                                        }
                                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                        {
                                            double num21 = 0.0;
                                            foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                            {
                                                num21 += System.Convert.ToDouble(row3.Cells[5].Value);
                                            }
                                            this.txt_Totalbedehkari.Text = num21.ToString();
                                            double num22 = 0.0;
                                            foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                            {
                                                num22 += System.Convert.ToDouble(row4.Cells[4].Value);
                                            }
                                            this.txt_Totalbestan.Text = num22.ToString();
                                            double num23 = num21 - num22;
                                            if (num23 >= 0.0)
                                            {
                                                this.txt_Natijeh.Text = num23.ToString();
                                                this.lbl_natijeh.Text = "ریال بدهکار است";
                                            }
                                            if (num23 < 0.0)
                                            {
                                                this.txt_Natijeh.Text = (num23 * -1.0).ToString();
                                                this.lbl_natijeh.Text = "ریال بستانکار است";
                                            }
                                        }
                                        else
                                        {
                                            this.txt_Totalbedehkari.Text = "0";
                                            this.txt_Totalbestan.Text = "0";
                                            this.txt_Natijeh.Text = "0";
                                        }
                                    }
                                    catch (Exception exception5)
                                    {
                                        MessageBox.Show(exception5.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                else
                                {
                                    try
                                    {
                                        this.chkbox_date.Checked = false;
                                        string str23 = Class1.string_2;
                                        Class1.string_2 = "";
                                        Class1.string_1 = "NO";
                                        if (Class1.string_2 != "")
                                        {
                                            this.txt_ctmname.Text = Class1.string_2;
                                        }
                                        else
                                        {
                                            Class1.string_2 = str23;
                                        }
                                        SqlConnection connection5 = new SqlConnection {
                                            ConnectionString = Class2.string_1
                                        };
                                        SqlCommand command13 = new SqlCommand {
                                            CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                                            CommandType = CommandType.Text,
                                            Connection = connection5
                                        };
                                        SqlDataAdapter adapter3 = new SqlDataAdapter(command13);
                                        DataTable table4 = new DataTable();
                                        connection5.Open();
                                        adapter3.Fill(table4);
                                        connection5.Close();
                                        this.dgv_hesabdaftari.DataSource = table4;
                                        this.databaseDataSet_0.ZTabel2.Clear();
                                        adapter3.Fill(this.databaseDataSet_0.ZTabel2);
                                        SqlConnection connection6 = new SqlConnection {
                                            ConnectionString = Class2.string_1
                                        };
                                        SqlCommand command14 = new SqlCommand {
                                            CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                                            CommandType = CommandType.Text,
                                            Connection = connection6
                                        };
                                        SqlDataAdapter adapter4 = new SqlDataAdapter(command14);
                                        DataTable table5 = new DataTable();
                                        connection6.Open();
                                        adapter4.Fill(table5);
                                        connection6.Close();
                                        this.dgv_Ctm.DataSource = table5;
                                        this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                                        adapter4.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                                        double num24 = 0.0;
                                        try
                                        {
                                            if (this.dgv_Ctm.RowCount > 0)
                                            {
                                                foreach (DataGridViewRow row5 in (IEnumerable) this.dgv_Ctm.Rows)
                                                {
                                                    num24 = System.Convert.ToDouble(row5.Cells[4].Value);
                                                    string str24 = row5.Cells[1].Value.ToString();
                                                    string str25 = "کد:(" + str24 + ")" + row5.Cells[8].Value.ToString();
                                                    string str26 = row5.Cells[7].Value.ToString();
                                                    DataTable table6 = (DataTable) this.dgv_hesabdaftari.DataSource;
                                                    DataRow row6 = table6.NewRow();
                                                    row6["ID"] = "0";
                                                    row6["Number1"] = Class1.string_12;
                                                    row6["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                                    row6["Longtext1"] = str25;
                                                    row6["Number4"] = "0";
                                                    row6["Number3"] = num24;
                                                    row6["Text1"] = str26;
                                                    table6.Rows.Add(row6);
                                                    table6.AcceptChanges();
                                                    this.dgv_hesabdaftari.DataSource = table6;
                                                }
                                            }
                                        }
                                        catch
                                        {
                                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                            base.Close();
                                            return;
                                        }
                                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                        {
                                            double num25 = 0.0;
                                            foreach (DataGridViewRow row7 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                            {
                                                num25 += System.Convert.ToDouble(row7.Cells[5].Value);
                                            }
                                            this.txt_Totalbedehkari.Text = num25.ToString();
                                            double num26 = 0.0;
                                            foreach (DataGridViewRow row8 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                            {
                                                num26 += System.Convert.ToDouble(row8.Cells[4].Value);
                                            }
                                            this.txt_Totalbestan.Text = num26.ToString();
                                            double num27 = num25 - num26;
                                            if (num27 >= 0.0)
                                            {
                                                this.txt_Natijeh.Text = num27.ToString();
                                                this.lbl_natijeh.Text = "ریال بدهکار است";
                                            }
                                            if (num27 < 0.0)
                                            {
                                                this.txt_Natijeh.Text = (num27 * -1.0).ToString();
                                                this.lbl_natijeh.Text = "ریال بستانکار است";
                                            }
                                        }
                                        else
                                        {
                                            this.txt_Totalbedehkari.Text = "0";
                                            this.txt_Totalbestan.Text = "0";
                                            this.txt_Natijeh.Text = "0";
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            catch (Exception exception6)
                            {
                                MessageBox.Show(exception6.Message + "خطا در پردازش اطلاعات-");
                                base.Close();
                            }
                            try
                            {
                                this.dgv_hesabdaftari.Rows[index].Cells[0].Selected = true;
                            }
                            catch
                            {
                            }
                        }
                        catch
                        {
                            MessageBox.Show("به دلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            try
            {
                if (System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[0].Value) == "0")
                {
                    MessageBox.Show("این سطر قابل ویرایش نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    int index = 0;
                    if (this.dgv_hesabdaftari.SelectedRows.Count <= 0)
                    {
                        MessageBox.Show("لطفا یکی از موارد را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        index = this.dgv_hesabdaftari.SelectedRows[0].Index;
                        string str = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[0].Value);
                        string str2 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[1].Value);
                        string str3 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[2].Value);
                        string str4 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[5].Value);
                        string str5 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[4].Value);
                        string str6 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[6].Value);
                        string str7 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[3].Value);
                        bool flag = false;
                        try
                        {
                            flag = System.Convert.ToBoolean(this.dgv_hesabdaftari.CurrentRow.Cells[7].Value);
                        }
                        catch
                        {
                            flag = false;
                        }
                        Frm_Hesabdaftarinew hesabdaftarinew2 = new Frm_Hesabdaftarinew {
                            Datactmid1 = str2,
                            Dataradifid = str,
                            Dataamountbedeh = str4,
                            Databestankar = str5,
                            Datadiscrip = str7,
                            String_0 = str6,
                            Dataclearclass1 = 1,
                            Datactmname1 = str3,
                            Datatashkhis = flag,
                            Dataupdate1 = 1
                        };
                        hesabdaftarinew2.ShowDialog();
                        try
                        {
                            if (this.chkbox_date.Checked)
                            {
                                string text = this.date_start.GetText("yyyy/MM/dd");
                                string str9 = this.date_end.GetText("yyyy/MM/dd");
                                try
                                {
                                    SqlConnection connection = new SqlConnection {
                                        ConnectionString = Class2.string_1
                                    };
                                    SqlCommand selectCommand = new SqlCommand {
                                        CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str9 + "' ",
                                        CommandType = CommandType.Text,
                                        Connection = connection
                                    };
                                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                    DataTable dataTable = new DataTable();
                                    connection.Open();
                                    adapter.Fill(dataTable);
                                    connection.Close();
                                    this.dgv_hesabdaftari.DataSource = dataTable;
                                    this.databaseDataSet_0.ZTabel2.Clear();
                                    adapter.Fill(this.databaseDataSet_0.ZTabel2);
                                    SqlConnection connection2 = new SqlConnection {
                                        ConnectionString = Class2.string_1
                                    };
                                    SqlCommand command2 = new SqlCommand {
                                        CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Date_1 BETWEEN '" + text + "' And '" + str9 + "' And Bedehkar = 1 And Vosool = 0 ",
                                        CommandType = CommandType.Text,
                                        Connection = connection2
                                    };
                                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                                    DataTable table2 = new DataTable();
                                    connection2.Open();
                                    adapter2.Fill(table2);
                                    connection2.Close();
                                    this.dgv_Ctm.DataSource = table2;
                                    this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                                    adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                                    double num2 = 0.0;
                                    try
                                    {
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
                                        string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str10, calendar.GetMonth(DateTime.Now), "/", str11, calendar.GetDayOfMonth(DateTime.Now) });
                                        if (this.dgv_Ctm.RowCount > 0)
                                        {
                                            foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                                            {
                                                num2 = System.Convert.ToDouble(row.Cells[4].Value);
                                                string str12 = row.Cells[1].Value.ToString();
                                                string str13 = "کد:(" + str12 + ")" + row.Cells[8].Value.ToString();
                                                string str14 = row.Cells[7].Value.ToString();
                                                DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                                                DataRow row2 = dataSource.NewRow();
                                                row2["ID"] = "0";
                                                row2["Number1"] = Class1.string_12;
                                                row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                                row2["Longtext1"] = str13;
                                                row2["Number4"] = "0";
                                                row2["Number3"] = num2;
                                                row2["Text1"] = str14;
                                                dataSource.Rows.Add(row2);
                                                dataSource.AcceptChanges();
                                                this.dgv_hesabdaftari.DataSource = dataSource;
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                        base.Close();
                                        return;
                                    }
                                    this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                                    if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                    {
                                        double num5 = 0.0;
                                        foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                        {
                                            num5 += System.Convert.ToDouble(row3.Cells[5].Value);
                                        }
                                        this.txt_Totalbedehkari.Text = num5.ToString();
                                        double num6 = 0.0;
                                        foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                        {
                                            num6 += System.Convert.ToDouble(row4.Cells[4].Value);
                                        }
                                        this.txt_Totalbestan.Text = num6.ToString();
                                        double num7 = num5 - num6;
                                        if (num7 >= 0.0)
                                        {
                                            this.txt_Natijeh.Text = num7.ToString();
                                            this.lbl_natijeh.Text = "ریال بدهکار است";
                                        }
                                        if (num7 < 0.0)
                                        {
                                            this.txt_Natijeh.Text = (num7 * -1.0).ToString();
                                            this.lbl_natijeh.Text = "ریال بستانکار است";
                                        }
                                    }
                                    else
                                    {
                                        this.txt_Totalbedehkari.Text = "0";
                                        this.txt_Totalbestan.Text = "0";
                                        this.txt_Natijeh.Text = "0";
                                    }
                                }
                                catch (Exception exception)
                                {
                                    MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            else
                            {
                                try
                                {
                                    this.chkbox_date.Checked = false;
                                    string str15 = Class1.string_2;
                                    Class1.string_2 = "";
                                    Class1.string_1 = "NO";
                                    if (Class1.string_2 != "")
                                    {
                                        this.txt_ctmname.Text = Class1.string_2;
                                    }
                                    else
                                    {
                                        Class1.string_2 = str15;
                                    }
                                    SqlConnection connection3 = new SqlConnection {
                                        ConnectionString = Class2.string_1
                                    };
                                    SqlCommand command3 = new SqlCommand {
                                        CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                                        CommandType = CommandType.Text,
                                        Connection = connection3
                                    };
                                    SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                                    DataTable table4 = new DataTable();
                                    connection3.Open();
                                    adapter3.Fill(table4);
                                    connection3.Close();
                                    this.dgv_hesabdaftari.DataSource = table4;
                                    this.databaseDataSet_0.ZTabel2.Clear();
                                    adapter3.Fill(this.databaseDataSet_0.ZTabel2);
                                    SqlConnection connection4 = new SqlConnection {
                                        ConnectionString = Class2.string_1
                                    };
                                    SqlCommand command4 = new SqlCommand {
                                        CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                                        CommandType = CommandType.Text,
                                        Connection = connection4
                                    };
                                    SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                                    DataTable table5 = new DataTable();
                                    connection4.Open();
                                    adapter4.Fill(table5);
                                    connection4.Close();
                                    this.dgv_Ctm.DataSource = table5;
                                    this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                                    adapter4.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                                    double num8 = 0.0;
                                    try
                                    {
                                        PersianCalendar calendar2 = new PersianCalendar();
                                        string str16 = "";
                                        string str17 = "";
                                        int num9 = calendar2.GetMonth(DateTime.Now);
                                        int num10 = calendar2.GetDayOfMonth(DateTime.Now);
                                        if (num9 < 10)
                                        {
                                            str16 = "0";
                                        }
                                        if (num10 < 10)
                                        {
                                            str17 = "0";
                                        }
                                        string text2 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str16, calendar2.GetMonth(DateTime.Now), "/", str17, calendar2.GetDayOfMonth(DateTime.Now) });
                                        if (this.dgv_Ctm.RowCount > 0)
                                        {
                                            foreach (DataGridViewRow row5 in (IEnumerable) this.dgv_Ctm.Rows)
                                            {
                                                num8 = System.Convert.ToDouble(row5.Cells[4].Value);
                                                string str18 = row5.Cells[1].Value.ToString();
                                                string str19 = "کد:(" + str18 + ")" + row5.Cells[8].Value.ToString();
                                                string str20 = row5.Cells[7].Value.ToString();
                                                DataTable table6 = (DataTable) this.dgv_hesabdaftari.DataSource;
                                                DataRow row6 = table6.NewRow();
                                                row6["ID"] = "0";
                                                row6["Number1"] = Class1.string_12;
                                                row6["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                                row6["Longtext1"] = str19;
                                                row6["Number4"] = "0";
                                                row6["Number3"] = num8;
                                                row6["Text1"] = str20;
                                                table6.Rows.Add(row6);
                                                table6.AcceptChanges();
                                                this.dgv_hesabdaftari.DataSource = table6;
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                        base.Close();
                                        return;
                                    }
                                    this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                                    if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                    {
                                        double num11 = 0.0;
                                        foreach (DataGridViewRow row7 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                        {
                                            num11 += System.Convert.ToDouble(row7.Cells[5].Value);
                                        }
                                        this.txt_Totalbedehkari.Text = num11.ToString();
                                        double num12 = 0.0;
                                        foreach (DataGridViewRow row8 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                        {
                                            num12 += System.Convert.ToDouble(row8.Cells[4].Value);
                                        }
                                        this.txt_Totalbestan.Text = num12.ToString();
                                        double num13 = num11 - num12;
                                        if (num13 >= 0.0)
                                        {
                                            this.txt_Natijeh.Text = num13.ToString();
                                            this.lbl_natijeh.Text = "ریال بدهکار است";
                                        }
                                        if (num13 < 0.0)
                                        {
                                            this.txt_Natijeh.Text = (num13 * -1.0).ToString();
                                            this.lbl_natijeh.Text = "ریال بستانکار است";
                                        }
                                    }
                                    else
                                    {
                                        this.txt_Totalbedehkari.Text = "0";
                                        this.txt_Totalbestan.Text = "0";
                                        this.txt_Natijeh.Text = "0";
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                        }
                        catch (Exception exception2)
                        {
                            MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات-");
                            base.Close();
                        }
                    }
                    try
                    {
                        this.dgv_hesabdaftari.Rows[index].Cells[0].Selected = true;
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_Gozaresh_Click(object sender, EventArgs e)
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
            string str4 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str, calendar.GetMonth(DateTime.Now), "/", str2, calendar.GetDayOfMonth(DateTime.Now) });
            string str5 = DateTime.Now.ToString("T");
            try
            {
                if (this.dgv_hesabdaftari.RowCount > 0)
                {
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        DataTable table = new DataTable();
                        table.Columns.Add("radif");
                        table.Columns.Add("sharh");
                        table.Columns.Add("bedehkar");
                        table.Columns.Add("bestankar");
                        table.Columns.Add("tarikh");
                        int num3 = 0;
                        DataRow row = null;
                        foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num3++;
                            row = table.NewRow();
                            row["radif"] = num3;
                            row["sharh"] = row2.Cells["Longtext1"].Value;
                            row["bedehkar"] = row2.Cells["number3DataGridViewTextBoxColumn"].Value;
                            row["bestankar"] = row2.Cells["number4DataGridViewTextBoxColumn"].Value;
                            row["tarikh"] = row2.Cells["text1DataGridViewTextBoxColumn"].Value;
                            table.Rows.Add(row);
                        }
                        DataSet set = new DataSet();
                        if ((table != null) && (table.Rows.Count > 0))
                        {
                            set.Tables.Add(table);
                        }
                        string str6 = this.label8.Text + " " + this.txt_Natijeh.Text + " " + this.lbl_natijeh.Text;
                        this.stiReport_3.Dispose();
                        this.stiReport_3.Load(Application.StartupPath + @"\NewReport.mrt");
                        (this.stiReport_3.GetComponentByName("txt_name") as StiText).Text = this.txt_ctmname.Text;
                        (this.stiReport_3.GetComponentByName("Text16") as StiText).Text = str6;
                        (this.stiReport_3.GetComponentByName("Text20") as StiText).Text = str4 + "  -  " + str5;
                        (this.stiReport_3.GetComponentByName("Text10") as StiText).Text = this.txt_Totalbedehkari.Text;
                        (this.stiReport_3.GetComponentByName("Text14") as StiText).Text = this.txt_Totalbestan.Text;
                        if (this.chkbox_date.Checked)
                        {
                            try
                            {
                                SqlConnection connection = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand selectCommand = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection
                                };
                                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                DataTable dataTable = new DataTable();
                                connection.Open();
                                adapter.Fill(dataTable);
                                connection.Close();
                                this.dgv_hesabdaftari.DataSource = dataTable;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                                SqlConnection connection2 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command2 = new SqlCommand {
                                    CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                                DataTable table3 = new DataTable();
                                connection2.Open();
                                adapter2.Fill(table3);
                                connection2.Close();
                                this.dgv_Ctm.DataSource = table3;
                                this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                                adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                                double num4 = 0.0;
                                try
                                {
                                    PersianCalendar calendar2 = new PersianCalendar();
                                    string str7 = "";
                                    string str8 = "";
                                    int num5 = calendar2.GetMonth(DateTime.Now);
                                    int num6 = calendar2.GetDayOfMonth(DateTime.Now);
                                    if (num5 < 10)
                                    {
                                        str7 = "0";
                                    }
                                    if (num6 < 10)
                                    {
                                        str8 = "0";
                                    }
                                    string text1 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str7, calendar2.GetMonth(DateTime.Now), "/", str8, calendar2.GetDayOfMonth(DateTime.Now) });
                                    if (this.dgv_Ctm.RowCount > 0)
                                    {
                                        foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_Ctm.Rows)
                                        {
                                            num4 = System.Convert.ToDouble(row3.Cells[4].Value);
                                            string str9 = row3.Cells[1].Value.ToString();
                                            string str10 = "کد:(" + str9 + ")" + row3.Cells[8].Value.ToString();
                                            string str11 = row3.Cells[7].Value.ToString();
                                            DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                                            DataRow row4 = dataSource.NewRow();
                                            row4["ID"] = "0";
                                            row4["Number1"] = Class1.string_12;
                                            row4["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                            row4["Longtext1"] = str10;
                                            row4["Number4"] = "0";
                                            row4["Number3"] = num4;
                                            row4["Text1"] = str11;
                                            dataSource.Rows.Add(row4);
                                            dataSource.AcceptChanges();
                                            this.dgv_hesabdaftari.DataSource = dataSource;
                                        }
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    base.Close();
                                    return;
                                }
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                {
                                    double num7 = 0.0;
                                    foreach (DataGridViewRow row5 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num7 += System.Convert.ToDouble(row5.Cells[5].Value);
                                    }
                                    this.txt_Totalbedehkari.Text = num7.ToString();
                                    double num8 = 0.0;
                                    foreach (DataGridViewRow row6 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num8 += System.Convert.ToDouble(row6.Cells[4].Value);
                                    }
                                    this.txt_Totalbestan.Text = num8.ToString();
                                    double num9 = num7 - num8;
                                    if (num9 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num9.ToString();
                                        this.lbl_natijeh.Text = "ریال بدهکار است";
                                    }
                                    if (num9 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num9 * -1.0).ToString();
                                        this.lbl_natijeh.Text = "ریال بستانکار است";
                                    }
                                }
                                else
                                {
                                    this.txt_Totalbedehkari.Text = "0";
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = "0";
                                }
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                                base.Close();
                                return;
                            }
                        }
                        string str12 = "مشتری از ابتدا تا کنون بدون درنظر گرفتن بازه زمانی مبلغ " + this.txt_Natijeh.Text + " " + this.lbl_natijeh.Text;
                        (this.stiReport_3.GetComponentByName("Text17") as StiText).Text = str12;
                        if (this.chkbox_date.Checked)
                        {
                            string text = this.date_start.GetText("yyyy/MM/dd");
                            string str14 = this.date_end.GetText("yyyy/MM/dd");
                            try
                            {
                                SqlConnection connection3 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command3 = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str14 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection3
                                };
                                SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                                DataTable table5 = new DataTable();
                                connection3.Open();
                                adapter3.Fill(table5);
                                connection3.Close();
                                this.dgv_hesabdaftari.DataSource = table5;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter3.Fill(this.databaseDataSet_0.ZTabel2);
                                SqlConnection connection4 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command4 = new SqlCommand {
                                    CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Date_1 BETWEEN '" + text + "' And '" + str14 + "' And Bedehkar = 1 And Vosool = 0 ",
                                    CommandType = CommandType.Text,
                                    Connection = connection4
                                };
                                SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                                DataTable table6 = new DataTable();
                                connection4.Open();
                                adapter4.Fill(table6);
                                connection4.Close();
                                this.dgv_Ctm.DataSource = table6;
                                this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                                adapter4.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                                double num10 = 0.0;
                                try
                                {
                                    PersianCalendar calendar3 = new PersianCalendar();
                                    string str15 = "";
                                    string str16 = "";
                                    int num11 = calendar3.GetMonth(DateTime.Now);
                                    int num12 = calendar3.GetDayOfMonth(DateTime.Now);
                                    if (num11 < 10)
                                    {
                                        str15 = "0";
                                    }
                                    if (num12 < 10)
                                    {
                                        str16 = "0";
                                    }
                                    string text2 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str15, calendar3.GetMonth(DateTime.Now), "/", str16, calendar3.GetDayOfMonth(DateTime.Now) });
                                    if (this.dgv_Ctm.RowCount > 0)
                                    {
                                        foreach (DataGridViewRow row7 in (IEnumerable) this.dgv_Ctm.Rows)
                                        {
                                            num10 = System.Convert.ToDouble(row7.Cells[4].Value);
                                            string str17 = row7.Cells[1].Value.ToString();
                                            string str18 = "کد:(" + str17 + ")" + row7.Cells[8].Value.ToString();
                                            string str19 = row7.Cells[7].Value.ToString();
                                            DataTable table7 = (DataTable) this.dgv_hesabdaftari.DataSource;
                                            DataRow row8 = table7.NewRow();
                                            row8["ID"] = "0";
                                            row8["Number1"] = Class1.string_12;
                                            row8["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                            row8["Longtext1"] = str18;
                                            row8["Number4"] = "0";
                                            row8["Number3"] = num10;
                                            row8["Text1"] = str19;
                                            table7.Rows.Add(row8);
                                            table7.AcceptChanges();
                                            this.dgv_hesabdaftari.DataSource = table7;
                                        }
                                    }
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    base.Close();
                                    return;
                                }
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                {
                                    double num13 = 0.0;
                                    foreach (DataGridViewRow row9 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num13 += System.Convert.ToDouble(row9.Cells[5].Value);
                                    }
                                    this.txt_Totalbedehkari.Text = num13.ToString();
                                    double num14 = 0.0;
                                    foreach (DataGridViewRow row10 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num14 += System.Convert.ToDouble(row10.Cells[4].Value);
                                    }
                                    this.txt_Totalbestan.Text = num14.ToString();
                                    double num15 = num13 - num14;
                                    if (num15 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num15.ToString();
                                        this.lbl_natijeh.Text = "ریال بدهکار است";
                                    }
                                    if (num15 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num15 * -1.0).ToString();
                                        this.lbl_natijeh.Text = "ریال بستانکار است";
                                    }
                                }
                                else
                                {
                                    this.txt_Totalbedehkari.Text = "0";
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = "0";
                                }
                            }
                            catch (Exception exception2)
                            {
                                MessageBox.Show(exception2.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        this.stiReport_3.RegData(table);
                        this.stiReport_3.Show();
                        this.Cursor = Cursors.Arrow;
                    }
                    catch (Exception exception3)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show(exception3.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        base.Close();
                    }
                }
            }
            catch (Exception exception4)
            {
                MessageBox.Show(exception4.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            string text = this.date_start.GetText("yyyy/MM/dd");
            string str2 = this.date_end.GetText("yyyy/MM/dd");
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str2 + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.dgv_hesabdaftari.DataSource = dataTable;
                this.databaseDataSet_0.ZTabel2.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                SqlConnection connection2 = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand command2 = new SqlCommand {
                    CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Date_1 BETWEEN '" + text + "' And '" + str2 + "' And Bedehkar = 1 And Vosool = 0 ",
                    CommandType = CommandType.Text,
                    Connection = connection2
                };
                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                DataTable table2 = new DataTable();
                connection2.Open();
                adapter2.Fill(table2);
                connection2.Close();
                this.dgv_Ctm.DataSource = table2;
                this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                double num = 0.0;
                try
                {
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
                    string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str3, calendar.GetMonth(DateTime.Now), "/", str4, calendar.GetDayOfMonth(DateTime.Now) });
                    if (this.dgv_Ctm.RowCount > 0)
                    {
                        foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                        {
                            num = System.Convert.ToDouble(row.Cells[4].Value);
                            string str5 = row.Cells[1].Value.ToString();
                            string str6 = "کد:(" + str5 + ")" + row.Cells[8].Value.ToString();
                            string str7 = row.Cells[7].Value.ToString();
                            DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                            DataRow row2 = dataSource.NewRow();
                            row2["ID"] = "0";
                            row2["Number1"] = Class1.string_12;
                            row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                            row2["Longtext1"] = str6;
                            row2["Number4"] = "0";
                            row2["Number3"] = num;
                            row2["Text1"] = str7;
                            dataSource.Rows.Add(row2);
                            dataSource.AcceptChanges();
                            this.dgv_hesabdaftari.DataSource = dataSource;
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    base.Close();
                    return;
                }
                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                {
                    double num4 = 0.0;
                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                    }
                    this.txt_Totalbedehkari.Text = num4.ToString();
                    double num5 = 0.0;
                    foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                    }
                    this.txt_Totalbestan.Text = num5.ToString();
                    double num6 = num4 - num5;
                    if (num6 >= 0.0)
                    {
                        this.txt_Natijeh.Text = num6.ToString();
                        this.lbl_natijeh.Text = "ریال بدهکار است";
                    }
                    if (num6 < 0.0)
                    {
                        this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                        this.lbl_natijeh.Text = "ریال بستانکار است";
                    }
                }
                else
                {
                    this.txt_Totalbedehkari.Text = "0";
                    this.txt_Totalbestan.Text = "0";
                    this.txt_Natijeh.Text = "0";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void chkbox_date_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_date.Checked)
                {
                    try
                    {
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + 0x3b9ac9ff + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection.Open();
                        adapter.Fill(dataTable);
                        connection.Close();
                        this.dgv_hesabdaftari.DataSource = dataTable;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter.Fill(this.databaseDataSet_0.ZTabel2);
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command2 = new SqlCommand {
                            CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection2.Open();
                        adapter2.Fill(table2);
                        connection2.Close();
                        this.dgv_Ctm.DataSource = table2;
                        this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                        adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                        double num = 0.0;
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
                            string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str, calendar.GetMonth(DateTime.Now), "/", str2, calendar.GetDayOfMonth(DateTime.Now) });
                            if (this.dgv_Ctm.RowCount > 0)
                            {
                                foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                                {
                                    num = System.Convert.ToDouble(row.Cells[4].Value);
                                    string str3 = row.Cells[1].Value.ToString();
                                    string str4 = "کد:(" + str3 + ")" + row.Cells[8].Value.ToString();
                                    string str5 = row.Cells[7].Value.ToString();
                                    DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                                    DataRow row2 = dataSource.NewRow();
                                    row2["ID"] = "0";
                                    row2["Number1"] = Class1.string_12;
                                    row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                    row2["Longtext1"] = str4;
                                    row2["Number4"] = "0";
                                    row2["Number3"] = num;
                                    row2["Text1"] = str5;
                                    dataSource.Rows.Add(row2);
                                    dataSource.AcceptChanges();
                                    this.dgv_hesabdaftari.DataSource = dataSource;
                                }
                            }
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            base.Close();
                            return;
                        }
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                        {
                            double num4 = 0.0;
                            foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                            }
                            this.txt_Totalbedehkari.Text = num4.ToString();
                            double num5 = 0.0;
                            foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                            }
                            this.txt_Totalbestan.Text = num5.ToString();
                            double num6 = num4 - num5;
                            if (num6 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num6.ToString();
                                this.lbl_natijeh.Text = "ریال بدهکار است";
                            }
                            if (num6 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                                this.lbl_natijeh.Text = "ریال بستانکار است";
                            }
                        }
                        else
                        {
                            this.txt_Totalbedehkari.Text = "0";
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = "0";
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                    }
                    this.date_start.Enabled = true;
                    this.date_end.Enabled = true;
                    this.label15.Enabled = true;
                    this.label13.Enabled = true;
                    this.btn_search.Enabled = true;
                    if (this.dgv_hesabdaftari.Rows.Count > 0)
                    {
                        int num7 = 0;
                        while (num7 < this.dgv_hesabdaftari.Rows.Count)
                        {
                            if (this.dgv_hesabdaftari.RowCount > 0)
                            {
                                this.dgv_hesabdaftari.Rows.Remove(this.dgv_hesabdaftari.Rows[0]);
                            }
                        }
                    }
                    this.txt_Totalbedehkari.Text = "0";
                    this.txt_Totalbestan.Text = "0";
                    this.txt_Natijeh.Text = "0";
                }
                else
                {
                    this.date_start.Text = null;
                    this.date_end.Text = null;
                    this.date_start.Enabled = false;
                    this.date_end.Enabled = false;
                    this.label15.Enabled = false;
                    this.label13.Enabled = false;
                    this.btn_search.Enabled = false;
                    try
                    {
                        SqlConnection connection3 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection3
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table4 = new DataTable();
                        connection3.Open();
                        adapter3.Fill(table4);
                        connection3.Close();
                        this.dgv_hesabdaftari.DataSource = table4;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter3.Fill(this.databaseDataSet_0.ZTabel2);
                        SqlConnection connection4 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                            CommandType = CommandType.Text,
                            Connection = connection4
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table5 = new DataTable();
                        connection4.Open();
                        adapter4.Fill(table5);
                        connection4.Close();
                        this.dgv_Ctm.DataSource = table5;
                        this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                        adapter4.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                        double num8 = 0.0;
                        try
                        {
                            PersianCalendar calendar2 = new PersianCalendar();
                            string str6 = "";
                            string str7 = "";
                            int num9 = calendar2.GetMonth(DateTime.Now);
                            int num10 = calendar2.GetDayOfMonth(DateTime.Now);
                            if (num9 < 10)
                            {
                                str6 = "0";
                            }
                            if (num10 < 10)
                            {
                                str7 = "0";
                            }
                            string text2 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str6, calendar2.GetMonth(DateTime.Now), "/", str7, calendar2.GetDayOfMonth(DateTime.Now) });
                            if (this.dgv_Ctm.RowCount > 0)
                            {
                                foreach (DataGridViewRow row5 in (IEnumerable) this.dgv_Ctm.Rows)
                                {
                                    num8 = System.Convert.ToDouble(row5.Cells[4].Value);
                                    string str8 = row5.Cells[1].Value.ToString();
                                    string str9 = "کد:(" + str8 + ")" + row5.Cells[8].Value.ToString();
                                    string str10 = row5.Cells[7].Value.ToString();
                                    DataTable table6 = (DataTable) this.dgv_hesabdaftari.DataSource;
                                    DataRow row6 = table6.NewRow();
                                    row6["ID"] = "0";
                                    row6["Number1"] = Class1.string_12;
                                    row6["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                    row6["Longtext1"] = str9;
                                    row6["Number4"] = "0";
                                    row6["Number3"] = num8;
                                    row6["Text1"] = str10;
                                    table6.Rows.Add(row6);
                                    table6.AcceptChanges();
                                    this.dgv_hesabdaftari.DataSource = table6;
                                }
                            }
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            base.Close();
                            return;
                        }
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                        {
                            double num11 = 0.0;
                            foreach (DataGridViewRow row7 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num11 += System.Convert.ToDouble(row7.Cells[5].Value);
                            }
                            this.txt_Totalbedehkari.Text = num11.ToString();
                            double num12 = 0.0;
                            foreach (DataGridViewRow row8 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num12 += System.Convert.ToDouble(row8.Cells[4].Value);
                            }
                            this.txt_Totalbestan.Text = num12.ToString();
                            double num13 = num11 - num12;
                            if (num13 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num13.ToString();
                                this.lbl_natijeh.Text = "ریال بدهکار است";
                            }
                            if (num13 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num13 * -1.0).ToString();
                                this.lbl_natijeh.Text = "ریال بستانکار است";
                            }
                        }
                        else
                        {
                            this.txt_Totalbedehkari.Text = "0";
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = "0";
                        }
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات");
                    }
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطا در پردازش اطلاعات-");
                base.Close();
            }
        }

        private void dgv_hesabdaftari_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_hesabdaftari_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_hesabdaftari.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_hesabdaftari.NewRowIndex))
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

        private void Frm_Hesabdaftari1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Class1.string_12 = "";
            Class1.string_2 = "";
        }

        private void Frm_Hesabdaftari1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F4)
                {
                    bool alt = e.Alt;
                }
                if (e.KeyCode == Keys.Escape)
                {
                    base.Close();
                }
            }
            catch
            {
            }
        }

        private void Frm_Hesabdaftari1_Load(object sender, EventArgs e)
        {
            if (this.int_0 > 0)
            {
                try
                {
                    this.chkbox_date.Checked = false;
                    this.chkbox_date.Enabled = false;
                    Class1.string_12 = this.int_0.ToString();
                    string str = this.class2_0.method_5("SELECT FName + ' ' + LName AS Fullname FROM Customers where id= N'" + this.int_0 + "'");
                    string str2 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + this.int_0 + "'");
                    string str3 = str + "-" + str2;
                    Class1.string_2 = str3;
                    Class1.string_1 = "NO";
                    this.txt_ctmname.Text = str3;
                    this.txt_ctmname.Enabled = false;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from ZTabel2 where Number1= '" + this.int_0 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.dgv_hesabdaftari.DataSource = dataTable;
                    this.databaseDataSet_0.ZTabel2.Clear();
                    adapter.Fill(this.databaseDataSet_0.ZTabel2);
                    SqlConnection connection2 = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand command2 = new SqlCommand {
                        CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + this.int_0 + "' And Bedehkar = 1 And Vosool = 0 ",
                        CommandType = CommandType.Text,
                        Connection = connection2
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection2.Open();
                    adapter2.Fill(table2);
                    connection2.Close();
                    this.dgv_Ctm.DataSource = table2;
                    this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                    adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                    double num = 0.0;
                    try
                    {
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
                        string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str4, calendar.GetMonth(DateTime.Now), "/", str5, calendar.GetDayOfMonth(DateTime.Now) });
                        if (this.dgv_Ctm.RowCount > 0)
                        {
                            foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                            {
                                num = System.Convert.ToDouble(row.Cells[4].Value);
                                string str6 = row.Cells[1].Value.ToString();
                                string str7 = "کد:(" + str6 + ")" + row.Cells[8].Value.ToString();
                                string str8 = row.Cells[7].Value.ToString();
                                DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                                DataRow row2 = dataSource.NewRow();
                                row2["ID"] = "0";
                                row2["Number1"] = this.int_0;
                                row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                row2["Longtext1"] = str7;
                                row2["Number4"] = "0";
                                row2["Number3"] = num;
                                row2["Text1"] = str8;
                                dataSource.Rows.Add(row2);
                                dataSource.AcceptChanges();
                                this.dgv_hesabdaftari.DataSource = dataSource;
                            }
                        }
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        base.Close();
                        return;
                    }
                    this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                    if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                    {
                        double num4 = 0.0;
                        foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                        }
                        this.txt_Totalbedehkari.Text = num4.ToString();
                        double num5 = 0.0;
                        foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                        }
                        this.txt_Totalbestan.Text = num5.ToString();
                        double num6 = num4 - num5;
                        if (num6 >= 0.0)
                        {
                            this.txt_Natijeh.Text = num6.ToString();
                            this.lbl_natijeh.Text = "ریال بدهکار است";
                        }
                        if (num6 < 0.0)
                        {
                            this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                            this.lbl_natijeh.Text = "ریال بستانکار است";
                        }
                    }
                    else
                    {
                        this.txt_Totalbedehkari.Text = "0";
                        this.txt_Totalbestan.Text = "0";
                        this.txt_Natijeh.Text = "0";
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                    base.Close();
                }
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Hesabdaftari1));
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
            this.groupBox1 = new GroupBox();
            this.btn_edit = new RadButton();
            this.groupBox3 = new GroupBox();
            this.btn_search = new RadButton();
            this.chkbox_date = new CheckBox();
            this.date_end = new DateTimeSelector();
            this.label13 = new Label();
            this.date_start = new DateTimeSelector();
            this.label15 = new Label();
            this.rdb_sbtnewhesab = new RadButton();
            this.dgv_hesabdaftari = new DataGridView();
            this.Longtext1 = new DataGridViewTextBoxColumn();
            this.Tick1 = new DataGridViewCheckBoxColumn();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.btn_Delete = new RadButton();
            this.txt_ctmname = new Label();
            this.btn_Gozaresh = new RadButton();
            this.label1 = new Label();
            this.txt_Totalbedehkari = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_Totalbestan = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.txt_Natijeh = new System.Windows.Forms.TextBox();
            this.label8 = new Label();
            this.lbl_natijeh = new Label();
            this.groupBox2 = new GroupBox();
            this.groupBox4 = new GroupBox();
            this.stiReport_0 = new StiReport();
            this.dgv_hesabdaftari_1 = new StiReportDataSource("dgv_hesabdaftari", this.dgv_hesabdaftari);
            this.dgv_Ctm = new DataGridView();
            this.ID_Essential = new DataGridViewTextBoxColumn();
            this.stiReport_1 = new StiReport();
            this.dgv_hesabdaftari_2 = new StiReportDataSource("dgv_hesabdaftari", this.dgv_hesabdaftari);
            this.stiReport_2 = new StiReport();
            this.stiReport_3 = new StiReport();
            this.gclass9_0 = new GClass9();
            this.bedehkar_BestankarTableAdapter_0 = new Bedehkar_BestankarTableAdapter();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.orderIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bedehkarDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.bestankarDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forBDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.vosoolDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.date2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number4DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox1.SuspendLayout();
            this.btn_edit.BeginInit();
            this.groupBox3.SuspendLayout();
            this.btn_search.BeginInit();
            this.rdb_sbtnewhesab.BeginInit();
            ((ISupportInitialize) this.dgv_hesabdaftari).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Gozaresh.BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.btn_edit);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.rdb_sbtnewhesab);
            this.groupBox1.Controls.Add(this.dgv_hesabdaftari);
            this.groupBox1.Controls.Add(this.btn_Delete);
            this.groupBox1.Controls.Add(this.txt_ctmname);
            this.groupBox1.Controls.Add(this.btn_Gozaresh);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(9, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x3db, 0x197);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.btn_edit.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_edit.Cursor = Cursors.Hand;
            this.btn_edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_edit.Location = new Point(0x1c3, 0x16e);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new Size(0x90, 0x1f);
            this.btn_edit.TabIndex = 9;
            this.btn_edit.Text = "ویرایش مورد انتخاب شده";
            this.btn_edit.Click += new EventHandler(this.btn_edit_Click);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.btn_search);
            this.groupBox3.Controls.Add(this.chkbox_date);
            this.groupBox3.Controls.Add(this.date_end);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.date_start);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(0x106, 0x40);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x2ce, 0x34);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.btn_search.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_search.Cursor = Cursors.Hand;
            this.btn_search.Enabled = false;
            this.btn_search.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_search.Location = new Point(8, 0x12);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new Size(0x5f, 0x1b);
            this.btn_search.TabIndex = 6;
            this.btn_search.Text = "جستجو";
            this.btn_search.Click += new EventHandler(this.btn_search_Click);
            this.chkbox_date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chkbox_date.AutoSize = true;
            this.chkbox_date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chkbox_date.Location = new Point(0x222, 0x12);
            this.chkbox_date.Name = "chkbox_date";
            this.chkbox_date.Size = new Size(0x9d, 0x19);
            this.chkbox_date.TabIndex = 3;
            this.chkbox_date.Text = "جستجو در بازه زمانی خاص";
            this.chkbox_date.UseVisualStyleBackColor = true;
            this.chkbox_date.CheckedChanged += new EventHandler(this.chkbox_date_CheckedChanged);
            this.date_end.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_end.Enabled = false;
            this.date_end.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_end.Location = new Point(0x80, 0x11);
            this.date_end.Name = "date_end";
            this.date_end.RightToLeft = RightToLeft.No;
            this.date_end.Size = new Size(0x86, 0x1d);
            this.date_end.TabIndex = 5;
            this.date_end.UsePersianFormat = true;
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label13.Enabled = false;
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x10a, 20);
            this.label13.Name = "label13";
            this.label13.Size = new Size(50, 0x15);
            this.label13.TabIndex = 0x2e;
            this.label13.Text = "تا تاریخ:";
            this.date_start.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_start.Enabled = false;
            this.date_start.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_start.Location = new Point(0x152, 0x11);
            this.date_start.Name = "date_start";
            this.date_start.RightToLeft = RightToLeft.No;
            this.date_start.Size = new Size(0x86, 0x1d);
            this.date_start.TabIndex = 4;
            this.date_start.UsePersianFormat = true;
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label15.Enabled = false;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x1dc, 20);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.rdb_sbtnewhesab.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_sbtnewhesab.Cursor = Cursors.Hand;
            this.rdb_sbtnewhesab.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.rdb_sbtnewhesab.Location = new Point(0x30a, 0x16e);
            this.rdb_sbtnewhesab.Name = "rdb_sbtnewhesab";
            this.rdb_sbtnewhesab.Size = new Size(0xc6, 0x1f);
            this.rdb_sbtnewhesab.TabIndex = 8;
            this.rdb_sbtnewhesab.Text = "ثبت حساب جدید";
            this.rdb_sbtnewhesab.Click += new EventHandler(this.rdb_sbtnewhesab_Click);
            this.dgv_hesabdaftari.AllowUserToAddRows = false;
            this.dgv_hesabdaftari.AllowUserToDeleteRows = false;
            this.dgv_hesabdaftari.AllowUserToResizeColumns = false;
            this.dgv_hesabdaftari.AllowUserToResizeRows = false;
            this.dgv_hesabdaftari.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_hesabdaftari.AutoGenerateColumns = false;
            this.dgv_hesabdaftari.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_hesabdaftari.ColumnHeadersDefaultCellStyle = style;
            this.dgv_hesabdaftari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_hesabdaftari.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.Longtext1, this.number4DataGridViewTextBoxColumn, this.number3DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.Tick1 });
            this.dgv_hesabdaftari.Cursor = Cursors.Default;
            this.dgv_hesabdaftari.DataSource = this.bindingSource_0;
            this.dgv_hesabdaftari.EnableHeadersVisualStyles = false;
            this.dgv_hesabdaftari.Location = new Point(6, 0x79);
            this.dgv_hesabdaftari.MultiSelect = false;
            this.dgv_hesabdaftari.Name = "dgv_hesabdaftari";
            this.dgv_hesabdaftari.ReadOnly = true;
            this.dgv_hesabdaftari.RowHeadersVisible = false;
            this.dgv_hesabdaftari.RowHeadersWidth = 30;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_hesabdaftari.RowsDefaultCellStyle = style2;
            this.dgv_hesabdaftari.RowTemplate.Height = 0x20;
            this.dgv_hesabdaftari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_hesabdaftari.Size = new Size(0x3cf, 0xef);
            this.dgv_hesabdaftari.TabIndex = 7;
            this.dgv_hesabdaftari.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_hesabdaftari_CellDoubleClick);
            this.dgv_hesabdaftari.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_hesabdaftari_CellFormatting);
            this.Longtext1.DataPropertyName = "Longtext1";
            this.Longtext1.HeaderText = "توضیحات";
            this.Longtext1.Name = "Longtext1";
            this.Longtext1.ReadOnly = true;
            this.Longtext1.Width = 320;
            this.Tick1.DataPropertyName = "Tick1";
            this.Tick1.HeaderText = "تشخیص اعمال روی صندوق";
            this.Tick1.Name = "Tick1";
            this.Tick1.ReadOnly = true;
            this.Tick1.Visible = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.btn_Delete.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x12e, 0x16e);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x90, 0x1f);
            this.btn_Delete.TabIndex = 10;
            this.btn_Delete.Text = "حذف مورد انتخاب شده";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.txt_ctmname.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_ctmname.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(0x270, 0x1f);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(290, 0x20);
            this.txt_ctmname.TabIndex = 1;
            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            this.btn_Gozaresh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Gozaresh.Cursor = Cursors.Hand;
            this.btn_Gozaresh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Gozaresh.Location = new Point(600, 0x16e);
            this.btn_Gozaresh.Name = "btn_Gozaresh";
            this.btn_Gozaresh.Size = new Size(0xae, 0x1f);
            this.btn_Gozaresh.TabIndex = 11;
            this.btn_Gozaresh.Text = "ایجاد گزارش از نتایج جستجو";
            this.btn_Gozaresh.Click += new EventHandler(this.btn_Gozaresh_Click);
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x395, 0x23);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x37, 0x15);
            this.label1.TabIndex = 6;
            this.label1.Text = "مشتری:";
            this.txt_Totalbedehkari.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Totalbedehkari.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Totalbedehkari.Location = new Point(0x2c5, 20);
            this.txt_Totalbedehkari.Name = "txt_Totalbedehkari";
            this.txt_Totalbedehkari.ReadOnly = true;
            this.txt_Totalbedehkari.Size = new Size(0xaf, 30);
            this.txt_Totalbedehkari.TabIndex = 10;
            this.txt_Totalbedehkari.TabStop = false;
            this.txt_Totalbedehkari.Text = "0";
            this.txt_Totalbedehkari.TextAlign = HorizontalAlignment.Center;
            this.txt_Totalbedehkari.TextChanged += new EventHandler(this.txt_Totalbedehkari_TextChanged);
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x379, 0x18);
            this.label3.Name = "label3";
            this.label3.Size = new Size(90, 0x15);
            this.label3.TabIndex = 11;
            this.label3.Text = "جمع بدهکاری:";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x2a2, 0x18);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x1f, 0x15);
            this.label4.TabIndex = 0x40;
            this.label4.Text = "ریال";
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x2a2, 60);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x1f, 0x15);
            this.label5.TabIndex = 0x43;
            this.label5.Text = "ریال";
            this.txt_Totalbestan.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Totalbestan.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Totalbestan.Location = new Point(0x2c5, 0x38);
            this.txt_Totalbestan.Name = "txt_Totalbestan";
            this.txt_Totalbestan.ReadOnly = true;
            this.txt_Totalbestan.Size = new Size(0xaf, 30);
            this.txt_Totalbestan.TabIndex = 0x41;
            this.txt_Totalbestan.TabStop = false;
            this.txt_Totalbestan.Text = "0";
            this.txt_Totalbestan.TextAlign = HorizontalAlignment.Center;
            this.txt_Totalbestan.TextChanged += new EventHandler(this.txt_Totalbestan_TextChanged);
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(890, 60);
            this.label6.Name = "label6";
            this.label6.Size = new Size(90, 0x15);
            this.label6.TabIndex = 0x42;
            this.label6.Text = "جمع بستانکاری:";
            this.txt_Natijeh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Natijeh.BackColor = Color.MintCream;
            this.txt_Natijeh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Natijeh.Location = new Point(0xe2, 0x10);
            this.txt_Natijeh.Name = "txt_Natijeh";
            this.txt_Natijeh.ReadOnly = true;
            this.txt_Natijeh.Size = new Size(0x97, 30);
            this.txt_Natijeh.TabIndex = 0x44;
            this.txt_Natijeh.TabStop = false;
            this.txt_Natijeh.Text = "0";
            this.txt_Natijeh.TextAlign = HorizontalAlignment.Center;
            this.txt_Natijeh.TextChanged += new EventHandler(this.txt_Natijeh_TextChanged);
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x176, 20);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0xc6, 0x15);
            this.label8.TabIndex = 0x45;
            this.label8.Text = "مشتری در بازه زمانی جستجو شده مبلغ";
            this.lbl_natijeh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_natijeh.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_natijeh.Location = new Point(8, 20);
            this.lbl_natijeh.Name = "lbl_natijeh";
            this.lbl_natijeh.Size = new Size(0xd5, 0x15);
            this.lbl_natijeh.TabIndex = 0x47;
            this.lbl_natijeh.Text = "ریال بدهکار است.";
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.txt_Totalbedehkari);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_Totalbestan);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new Point(9, 0x1a7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x3db, 0x60);
            this.groupBox2.TabIndex = 0x48;
            this.groupBox2.TabStop = false;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.txt_Natijeh);
            this.groupBox4.Controls.Add(this.lbl_natijeh);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Location = new Point(6, 0x17);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x242, 0x34);
            this.groupBox4.TabIndex = 0x49;
            this.groupBox4.TabStop = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.dgv_hesabdaftari_1);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "6ab4ba39813c4b28b3fa2fa774354906";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.dgv_hesabdaftari_1.Item = this.dgv_hesabdaftari;
            this.dgv_hesabdaftari_1.Name = "dgv_hesabdaftari";
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = Color.PapayaWhip;
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style3.ForeColor = SystemColors.WindowText;
            style3.Padding = new Padding(0, 4, 0, 4);
            style3.SelectionBackColor = SystemColors.Highlight;
            style3.SelectionForeColor = SystemColors.HighlightText;
            style3.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style3;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.orderIDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.bedehkarDataGridViewCheckBoxColumn, this.bestankarDataGridViewCheckBoxColumn, this.date1DataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.vosoolDataGridViewCheckBoxColumn, this.date2DataGridViewTextBoxColumn, this.ID_Essential });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_1;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(0x11, 0x216);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style4.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.RowHeadersDefaultCellStyle = style4;
            style5.BackColor = Color.Lavender;
            style5.Font = new Font("Tahoma", 9.25f);
            style5.SelectionBackColor = Color.Thistle;
            style5.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style5;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x286, 0x8a);
            this.dgv_Ctm.TabIndex = 0x49;
            this.dgv_Ctm.TabStop = false;
            this.dgv_Ctm.Visible = false;
            this.ID_Essential.DataPropertyName = "ID_Essential";
            this.ID_Essential.HeaderText = "کد اختصاصی";
            this.ID_Essential.Name = "ID_Essential";
            this.ID_Essential.ReadOnly = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.dgv_hesabdaftari_2);
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "7f1cfd5576814c0191768e80669fb986";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.dgv_hesabdaftari_2.Item = this.dgv_hesabdaftari;
            this.dgv_hesabdaftari_2.Name = "dgv_hesabdaftari";
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportGuid = "3019e2e1f3484cb1864ea97aeab0fe80";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportGuid = "3b47c0a03e7a424294a5ec96bb9aca65";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.gclass9_0.ClearBeforeFill = true;
            this.bedehkar_BestankarTableAdapter_0.ClearBeforeFill = true;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = style6;
            this.dataGridViewTextBoxColumn1.HeaderText = "ردیف";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 0x2d;
            this.orderIDDataGridViewTextBoxColumn.DataPropertyName = "Order_ID";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.orderIDDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.orderIDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.orderIDDataGridViewTextBoxColumn.Name = "orderIDDataGridViewTextBoxColumn";
            this.orderIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.orderIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmIDDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmNameDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.amountDataGridViewTextBoxColumn.DefaultCellStyle = style10;
            this.amountDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 80;
            this.bedehkarDataGridViewCheckBoxColumn.DataPropertyName = "Bedehkar";
            style11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style11.NullValue = false;
            this.bedehkarDataGridViewCheckBoxColumn.DefaultCellStyle = style11;
            this.bedehkarDataGridViewCheckBoxColumn.HeaderText = "بدهکار";
            this.bedehkarDataGridViewCheckBoxColumn.Name = "bedehkarDataGridViewCheckBoxColumn";
            this.bedehkarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bedehkarDataGridViewCheckBoxColumn.Width = 0x37;
            this.bestankarDataGridViewCheckBoxColumn.DataPropertyName = "Bestankar";
            style12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style12.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style12.NullValue = false;
            this.bestankarDataGridViewCheckBoxColumn.DefaultCellStyle = style12;
            this.bestankarDataGridViewCheckBoxColumn.HeaderText = "بستانکار";
            this.bestankarDataGridViewCheckBoxColumn.Name = "bestankarDataGridViewCheckBoxColumn";
            this.bestankarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bestankarDataGridViewCheckBoxColumn.Width = 0x41;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date1DataGridViewTextBoxColumn.DefaultCellStyle = style13;
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.forBDataGridViewTextBoxColumn.DefaultCellStyle = style14;
            this.forBDataGridViewTextBoxColumn.HeaderText = "بابت";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.Width = 300;
            this.vosoolDataGridViewCheckBoxColumn.DataPropertyName = "Vosool";
            style15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style15.NullValue = false;
            this.vosoolDataGridViewCheckBoxColumn.DefaultCellStyle = style15;
            this.vosoolDataGridViewCheckBoxColumn.HeaderText = "وصول";
            this.vosoolDataGridViewCheckBoxColumn.Name = "vosoolDataGridViewCheckBoxColumn";
            this.vosoolDataGridViewCheckBoxColumn.ReadOnly = true;
            this.date2DataGridViewTextBoxColumn.DataPropertyName = "Date_2";
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date2DataGridViewTextBoxColumn.DefaultCellStyle = style16;
            this.date2DataGridViewTextBoxColumn.HeaderText = "تاریخ وصول";
            this.date2DataGridViewTextBoxColumn.Name = "date2DataGridViewTextBoxColumn";
            this.date2DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Bedehkar_Bestankar";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سطر";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 80;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Width = 0x55;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Width = 120;
            this.number4DataGridViewTextBoxColumn.DataPropertyName = "Number4";
            this.number4DataGridViewTextBoxColumn.HeaderText = "بستانکار";
            this.number4DataGridViewTextBoxColumn.Name = "number4DataGridViewTextBoxColumn";
            this.number4DataGridViewTextBoxColumn.ReadOnly = true;
            this.number4DataGridViewTextBoxColumn.Width = 120;
            this.number3DataGridViewTextBoxColumn.DataPropertyName = "Number3";
            this.number3DataGridViewTextBoxColumn.HeaderText = "بدهکار";
            this.number3DataGridViewTextBoxColumn.Name = "number3DataGridViewTextBoxColumn";
            this.number3DataGridViewTextBoxColumn.ReadOnly = true;
            this.number3DataGridViewTextBoxColumn.Width = 120;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.Width = 110;
            this.bindingSource_0.DataMember = "ZTabel2";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3ec, 0x20d);
            base.Controls.Add(this.dgv_Ctm);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_Hesabdaftari1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "حساب های دفتری متفرقه";
            base.FormClosing += new FormClosingEventHandler(this.Frm_Hesabdaftari1_FormClosing);
            base.Load += new EventHandler(this.Frm_Hesabdaftari1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Hesabdaftari1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.btn_edit.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_search.EndInit();
            this.rdb_sbtnewhesab.EndInit();
            ((ISupportInitialize) this.dgv_hesabdaftari).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Gozaresh.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            base.ResumeLayout(false);
        }

        private void rdb_sbtnewhesab_Click(object sender, EventArgs e)
        {
            if ((this.txt_ctmname.Text == "انتخاب مشتری(کلیک کنید)") | (this.txt_ctmname.Text == ""))
            {
                MessageBox.Show("لطفا ابتدا مشتری موردنظر را انتخاب نمایید");
            }
            else
            {
                try
                {
                    Frm_Hesabdaftarinew hesabdaftarinew2 = new Frm_Hesabdaftarinew {
                        Dataclearclass1 = 1
                    };
                    hesabdaftarinew2.ShowDialog();
                    if (Class1.string_2 != "")
                    {
                        this.txt_ctmname.Text = Class1.string_2;
                    }
                    this.chkbox_date.Checked = false;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.dgv_hesabdaftari.DataSource = dataTable;
                    this.databaseDataSet_0.ZTabel2.Clear();
                    adapter.Fill(this.databaseDataSet_0.ZTabel2);
                    SqlConnection connection2 = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand command2 = new SqlCommand {
                        CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                        CommandType = CommandType.Text,
                        Connection = connection2
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection2.Open();
                    adapter2.Fill(table2);
                    connection2.Close();
                    this.dgv_Ctm.DataSource = table2;
                    this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                    adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                    double num = 0.0;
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
                        string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str, calendar.GetMonth(DateTime.Now), "/", str2, calendar.GetDayOfMonth(DateTime.Now) });
                        if (this.dgv_Ctm.RowCount > 0)
                        {
                            foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                            {
                                num = System.Convert.ToDouble(row.Cells[4].Value);
                                string str3 = row.Cells[1].Value.ToString();
                                string str4 = "کد:(" + str3 + ")" + row.Cells[8].Value.ToString();
                                string str5 = row.Cells[7].Value.ToString();
                                DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                                DataRow row2 = dataSource.NewRow();
                                row2["ID"] = "0";
                                row2["Number1"] = Class1.string_12;
                                row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                                row2["Longtext1"] = str4;
                                row2["Number4"] = "0";
                                row2["Number3"] = num;
                                row2["Text1"] = str5;
                                dataSource.Rows.Add(row2);
                                dataSource.AcceptChanges();
                                this.dgv_hesabdaftari.DataSource = dataSource;
                            }
                        }
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        base.Close();
                        return;
                    }
                    this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                    if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                    {
                        double num4 = 0.0;
                        foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                        }
                        this.txt_Totalbedehkari.Text = num4.ToString();
                        double num5 = 0.0;
                        foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                        }
                        this.txt_Totalbestan.Text = num5.ToString();
                        double num6 = num4 - num5;
                        if (num6 >= 0.0)
                        {
                            this.txt_Natijeh.Text = num6.ToString();
                            this.lbl_natijeh.Text = "ریال بدهکار است";
                        }
                        if (num6 < 0.0)
                        {
                            this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                            this.lbl_natijeh.Text = "ریال بستانکار است";
                        }
                    }
                    else
                    {
                        this.txt_Totalbedehkari.Text = "0";
                        this.txt_Totalbestan.Text = "0";
                        this.txt_Natijeh.Text = "0";
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                }
            }
        }

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            try
            {
                this.chkbox_date.Checked = false;
                string str = Class1.string_2;
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                new Frm_Selectctm().ShowDialog();
                if (Class1.string_2 != "")
                {
                    this.txt_ctmname.Text = Class1.string_2;
                }
                else
                {
                    Class1.string_2 = str;
                }
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.dgv_hesabdaftari.DataSource = dataTable;
                this.databaseDataSet_0.ZTabel2.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                SqlConnection connection2 = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand command2 = new SqlCommand {
                    CommandText = "select * from Bedehkar_Bestankar where Ctm_ID= '" + Class1.string_12 + "' And Bedehkar = 1 And Vosool = 0 ",
                    CommandType = CommandType.Text,
                    Connection = connection2
                };
                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                DataTable table2 = new DataTable();
                connection2.Open();
                adapter2.Fill(table2);
                connection2.Close();
                this.dgv_Ctm.DataSource = table2;
                this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                double num = 0.0;
                try
                {
                    PersianCalendar calendar = new PersianCalendar();
                    string str2 = "";
                    string str3 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str2 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str3 = "0";
                    }
                    string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                    if (this.dgv_Ctm.RowCount > 0)
                    {
                        foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                        {
                            num = System.Convert.ToDouble(row.Cells[4].Value);
                            string str4 = row.Cells[1].Value.ToString();
                            string str5 = "کد:(" + str4 + ")" + row.Cells[8].Value.ToString();
                            string str6 = row.Cells[7].Value.ToString();
                            DataTable dataSource = (DataTable) this.dgv_hesabdaftari.DataSource;
                            DataRow row2 = dataSource.NewRow();
                            row2["ID"] = "0";
                            row2["Number1"] = Class1.string_12;
                            row2["Text2"] = this.dgv_Ctm.Rows[0].Cells[3].Value;
                            row2["Longtext1"] = str5;
                            row2["Number4"] = "0";
                            row2["Number3"] = num;
                            row2["Text1"] = str6;
                            dataSource.Rows.Add(row2);
                            dataSource.AcceptChanges();
                            this.dgv_hesabdaftari.DataSource = dataSource;
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    base.Close();
                    return;
                }
                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[6], ListSortDirection.Ascending);
                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                {
                    double num4 = 0.0;
                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                    }
                    this.txt_Totalbedehkari.Text = num4.ToString();
                    double num5 = 0.0;
                    foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                    }
                    this.txt_Totalbestan.Text = num5.ToString();
                    double num6 = num4 - num5;
                    if (num6 >= 0.0)
                    {
                        this.txt_Natijeh.Text = num6.ToString();
                        this.lbl_natijeh.Text = "ریال بدهکار است";
                    }
                    if (num6 < 0.0)
                    {
                        this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                        this.lbl_natijeh.Text = "ریال بستانکار است";
                    }
                }
                else
                {
                    this.txt_Totalbedehkari.Text = "0";
                    this.txt_Totalbestan.Text = "0";
                    this.txt_Natijeh.Text = "0";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
            }
        }

        private void txt_Natijeh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Natijeh.Text != string.Empty)
                {
                    this.txt_Natijeh.Text = string.Format("{0:N0}", double.Parse(this.txt_Natijeh.Text.Replace(",", "")));
                    this.txt_Natijeh.Select(this.txt_Natijeh.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Totalbedehkari_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Totalbedehkari.Text != string.Empty)
                {
                    this.txt_Totalbedehkari.Text = string.Format("{0:N0}", double.Parse(this.txt_Totalbedehkari.Text.Replace(",", "")));
                    this.txt_Totalbedehkari.Select(this.txt_Totalbedehkari.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Totalbestan_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Totalbestan.Text != string.Empty)
                {
                    this.txt_Totalbestan.Text = string.Format("{0:N0}", double.Parse(this.txt_Totalbestan.Text.Replace(",", "")));
                    this.txt_Totalbestan.Select(this.txt_Totalbestan.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        public int Datactmid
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
    }
}

