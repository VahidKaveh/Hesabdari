namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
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

    public class Frm_TamirReport : Form
    {
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Barcode;
        private DataGridViewTextBoxColumn Bestankaramount;
        private BindingSource bindingSource_0;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private RadButton btn_faka6;
        private CheckBox chk_delkhahdate;
        private Class2 class2_0;
        private ComboBox cmb_cash1;
        private ComboBox cmb_month;
        private ComboBox cmb_year;
        private DataGridViewTextBoxColumn componentDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_12;
        private StiReportDataSource DatabaseDataSet_13;
        private StiReportDataSource DatabaseDataSet_14;
        private StiReportDataSource DatabaseDataSet_15;
        private StiReportDataSource DatabaseDataSet_16;
        private StiReportDataSource DatabaseDataSet_17;
        private StiReportDataSource DatabaseDataSet_18;
        private StiReportDataSource DatabaseDataSet_19;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_20;
        private StiReportDataSource DatabaseDataSet_21;
        private StiReportDataSource DatabaseDataSet_22;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private DataGridViewCheckBoxColumn Delivered;
        private DataGridViewTextBoxColumn deliveredDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridView dgv_TotalOrder;
        private double double_0;
        private double double_1;
        private double double_10;
        private double double_11;
        private double double_2;
        private double double_3;
        private double double_4;
        private double double_5;
        private double double_6;
        private double double_7;
        private double double_8;
        private double double_9;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label13;
        private Label label15;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn Nashod;
        private OrdersTableAdapter ordersTableAdapter_0;
        private DataGridViewTextBoxColumn Place_1;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn RCcost;
        private RadioButton rdba5;
        private RadioButton rdba6;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairedDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairmanIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Richtext1;
        private DataGridViewTextBoxColumn Servicecost;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Settype;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private Timer timer_0;
        private DataGridViewTextBoxColumn TotalCost;
        private DateTimeSelector txt_Date;
        private DateTimeSelector txt_date2;

        public Frm_TamirReport()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_TamirReport_MouseWheel);
        }

        private void btn_faka6_Click(object sender, EventArgs e)
        {
            if ((this.cmb_cash1.Text == "") | (this.cmb_cash1.Text == null))
            {
                MessageBox.Show("لطفا تعمیرکار موردنظر را انتخاب نمایید");
            }
            else
            {
                if (this.cmb_cash1.Text != null)
                {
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
                            this.double_0 = System.Convert.ToDouble(this.string_1);
                            this.string_3 = this.class2_0.method_5("SELECT Darsad FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_12 = this.class2_0.method_5("SELECT Text2 FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_11 = this.class2_0.method_5("SELECT Text1 FROM Repairman where ID = " + this.string_0 + " ");
                            this.string_10 = this.class2_0.method_5("SELECT Sum(Sood1) FROM Soodcom where Date_1 BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Number1 = " + this.string_0 + " And Type = 1 ");
                            if (this.string_10 == "")
                            {
                                this.string_10 = "0";
                            }
                            if (this.string_11 == "")
                            {
                                this.string_11 = "0";
                            }
                            if (this.string_12 == "")
                            {
                                this.string_12 = "0";
                            }
                            this.string_4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_5 = this.class2_0.method_5("SELECT Sum(Servicecost) FROM Orders where Delivered_Date BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_9 = this.class2_0.method_5("SELECT Sum(Number1) FROM Laptop where Text1 BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Text3 = " + this.string_0 + " And Tick1 = 1 ");
                            this.string_6 = this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
                            this.string_7 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Rprid = " + this.string_0 + " ");
                            this.string_8 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + this.txt_Date.GetText("yyyy/MM/dd") + "' And '" + this.txt_date2.GetText("yyyy/MM/dd") + "' And Repairman_ID = " + this.string_0 + " And Delivered = 1 ");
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
                            if (this.string_9 == "")
                            {
                                this.string_9 = "0";
                            }
                            if (this.string_7 == "")
                            {
                                this.string_7 = "0";
                            }
                            if (this.string_8 == "")
                            {
                                this.string_8 = "0";
                            }
                            this.double_1 = System.Convert.ToDouble(this.string_4) - System.Convert.ToDouble(this.string_5);
                            this.double_9 = System.Convert.ToDouble(this.double_1) - System.Convert.ToDouble(this.string_8);
                            this.double_8 = System.Convert.ToDouble(this.string_5) + System.Convert.ToDouble(this.string_9);
                            this.double_2 = System.Convert.ToDouble(this.string_7);
                            this.double_3 = (System.Convert.ToDouble(this.double_9) + this.double_8) + System.Convert.ToDouble(this.string_10);
                            this.double_4 = System.Convert.ToDouble(this.string_3);
                            this.double_10 = System.Convert.ToDouble(this.string_11);
                            this.double_11 = System.Convert.ToDouble(this.string_12);
                            this.double_5 = (((this.double_9 * this.double_4) / 100.0) + ((System.Convert.ToDouble(this.string_10) * this.double_10) / 100.0)) + ((System.Convert.ToDouble(this.double_8) * this.double_11) / 100.0);
                            this.double_6 = this.double_5 - this.double_2;
                            if (this.double_0 > this.double_6)
                            {
                                this.double_7 = this.double_0 - this.double_6;
                            }
                            if (this.double_7 > this.double_0)
                            {
                                this.double_7 = this.double_0;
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
                            }
                        }
                    }
                    while (num2 == 0);
                }
                int num3 = 0;
                try
                {
                    num3 = System.Convert.ToInt32(this.cmb_cash1.Text.Remove(this.cmb_cash1.Text.IndexOf('-')));
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "تعمیرکار موردنظر یافت نشد");
                    return;
                }
                try
                {
                    SqlConnection connection2 = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from Repairman where ID Like '" + num3 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection2
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection2.Open();
                    adapter.Fill(dataTable);
                    connection2.Close();
                    SqlCommand command4 = new SqlCommand {
                        CommandText = string.Concat(new object[] { 
                            "select * from Orders where Repairman_ID Like '",
                            num3,
                            "' And Repaired_Date BETWEEN '",
                            this.txt_Date.GetText("yyyy/MM/dd"),
                            "' And '",
                            this.txt_date2.GetText("yyyy/MM/dd"),
                            "'  "
                        }),
                        CommandType = CommandType.Text,
                        Connection = connection2
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command4);
                    DataTable table2 = new DataTable();
                    connection2.Open();
                    adapter2.Fill(table2);
                    connection2.Close();
                    SqlCommand command5 = new SqlCommand {
                        CommandText = string.Concat(new object[] { 
                            "select * from Laptop where Text3 Like '",
                            num3,
                            "' And Text1 BETWEEN '",
                            this.txt_Date.GetText("yyyy/MM/dd"),
                            "' And '",
                            this.txt_date2.GetText("yyyy/MM/dd"),
                            "'  "
                        }),
                        CommandType = CommandType.Text,
                        Connection = connection2
                    };
                    SqlDataAdapter adapter3 = new SqlDataAdapter(command5);
                    DataTable table3 = new DataTable();
                    connection2.Open();
                    adapter3.Fill(table3);
                    connection2.Close();
                    this.databaseDataSet_0.Repairman.Clear();
                    this.databaseDataSet_0.Orders.Clear();
                    this.databaseDataSet_0.Laptop.Clear();
                    adapter.Fill(this.databaseDataSet_0.Repairman);
                    adapter2.Fill(this.databaseDataSet_0.Orders);
                    adapter3.Fill(this.databaseDataSet_0.Laptop);
                    this.textBox1.Text = this.double_3.ToString();
                    this.textBox2.Text = this.double_5.ToString();
                    this.Refresh();
                    this.stiReport_0.Dispose();
                    if (this.rdba5.Checked & this.rdba6.Checked)
                    {
                        this.stiReport_0.Load(Application.StartupPath + @"\TamirReport.mrt");
                        (this.stiReport_0.GetComponentByName("Text35") as StiText).Text = this.textBox1.Text + " ریال";
                        (this.stiReport_0.GetComponentByName("Text40") as StiText).Text = this.textBox2.Text + " ریال";
                    }
                    else
                    {
                        this.stiReport_0.Load(Application.StartupPath + @"\TamirReport.mrt");
                        (this.stiReport_0.GetComponentByName("Text35") as StiText).Text = this.textBox1.Text + " ریال";
                        (this.stiReport_0.GetComponentByName("Text40") as StiText).Text = this.textBox2.Text + " ریال";
                    }
                    this.stiReport_0.RegData(this.databaseDataSet_0.Repairman);
                    this.stiReport_0.Show();
                }
                catch (Exception exception3)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception3.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void chk_delkhahdate_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chk_delkhahdate.Checked)
            {
                this.txt_date2.Enabled = true;
                this.txt_Date.Enabled = true;
                this.cmb_year.Enabled = false;
                this.cmb_month.Enabled = false;
            }
            else
            {
                this.cmb_year.Enabled = true;
                this.cmb_month.Enabled = true;
                this.txt_date2.Enabled = false;
                this.txt_Date.Enabled = false;
            }
        }

        private void cmb_month_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((this.cmb_year.Text != "") | (this.cmb_year.Text != null))
            {
                this.txt_Date.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/01";
                if ((((((this.cmb_month.Text == "01") | (this.cmb_month.Text == "02")) | (this.cmb_month.Text == "03")) | (this.cmb_month.Text == "04")) | (this.cmb_month.Text == "05")) | (this.cmb_month.Text == "06"))
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/31";
                }
                else if ((((((((((this.cmb_year.Text == "1395") | (this.cmb_year.Text == "1399")) | (this.cmb_year.Text == "1403")) | (this.cmb_year.Text == "1408")) | (this.cmb_year.Text == "1412")) | (this.cmb_year.Text == "1416")) | (this.cmb_year.Text == "1420")) | (this.cmb_year.Text == "1424")) | (this.cmb_year.Text == "1428")) | (this.cmb_year.Text == "1432"))
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/30";
                }
                else if (this.cmb_month.Text != "12")
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/30";
                }
                else
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/29";
                }
            }
        }

        private void cmb_year_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((this.cmb_month.Text != "") | (this.cmb_month.Text != null))
            {
                this.txt_Date.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/01";
                if ((((((this.cmb_month.Text == "01") | (this.cmb_month.Text == "02")) | (this.cmb_month.Text == "03")) | (this.cmb_month.Text == "04")) | (this.cmb_month.Text == "05")) | (this.cmb_month.Text == "06"))
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/31";
                }
                else if ((((((((((this.cmb_year.Text == "1395") | (this.cmb_year.Text == "1399")) | (this.cmb_year.Text == "1403")) | (this.cmb_year.Text == "1408")) | (this.cmb_year.Text == "1412")) | (this.cmb_year.Text == "1416")) | (this.cmb_year.Text == "1420")) | (this.cmb_year.Text == "1424")) | (this.cmb_year.Text == "1428")) | (this.cmb_year.Text == "1432"))
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/30";
                }
                else if (this.cmb_month.Text != "12")
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/30";
                }
                else
                {
                    this.txt_date2.Text = this.cmb_year.Text + "/" + this.cmb_month.Text + "/29";
                }
            }
        }

        private void dgv_TotalOrder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_TotalOrder_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_TotalOrder_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_TotalOrder_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 10) && (e.RowIndex != this.dgv_TotalOrder.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_TotalOrder_ColumnSortModeChanged(object sender, DataGridViewColumnEventArgs e)
        {
        }

        private void dgv_TotalOrder_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void dgv_TotalOrder_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_TotalOrder_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_TotalOrder.Focus();
            }
        }

        private void dgv_TotalOrder_Sorted(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_TamirReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_TamirReport_Load(object sender, EventArgs e)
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
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void Frm_TamirReport_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_TotalOrder.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_TamirReport));
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            this.dgv_TotalOrder = new DataGridView();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.TotalCost = new DataGridViewTextBoxColumn();
            this.Delivered = new DataGridViewCheckBoxColumn();
            this.Place_1 = new DataGridViewTextBoxColumn();
            this.Bestankaramount = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.Servicecost = new DataGridViewTextBoxColumn();
            this.RCcost = new DataGridViewTextBoxColumn();
            this.Richtext1 = new DataGridViewTextBoxColumn();
            this.Nashod = new DataGridViewCheckBoxColumn();
            this.Settype = new DataGridViewTextBoxColumn();
            this.grp_Orders = new GroupBox();
            this.cmb_cash1 = new ComboBox();
            this.label1 = new Label();
            this.groupBox3 = new GroupBox();
            this.chk_delkhahdate = new CheckBox();
            this.label4 = new Label();
            this.cmb_year = new ComboBox();
            this.label3 = new Label();
            this.cmb_month = new ComboBox();
            this.txt_date2 = new DateTimeSelector();
            this.label13 = new Label();
            this.txt_Date = new DateTimeSelector();
            this.label15 = new Label();
            this.btn_faka6 = new RadButton();
            this.timer_0 = new Timer(this.icontainer_0);
            this.groupBox4 = new GroupBox();
            this.rdba5 = new RadioButton();
            this.rdba6 = new RadioButton();
            this.label2 = new Label();
            this.groupBox5 = new GroupBox();
            this.stiReport_0 = new StiReport();
            this.stiReport_1 = new StiReport();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairmanIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.componentDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairedDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.deliveredDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_14 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_15 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_16 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.DatabaseDataSet_17 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_18 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_19 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_20 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_21 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_22 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            ((ISupportInitialize) this.dgv_TotalOrder).BeginInit();
            this.grp_Orders.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.btn_faka6.BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.dgv_TotalOrder.AllowUserToAddRows = false;
            this.dgv_TotalOrder.AllowUserToDeleteRows = false;
            this.dgv_TotalOrder.AllowUserToResizeColumns = false;
            this.dgv_TotalOrder.AllowUserToResizeRows = false;
            this.dgv_TotalOrder.AutoGenerateColumns = false;
            this.dgv_TotalOrder.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.LightYellow;
            style.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.MenuHighlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.ColumnHeadersDefaultCellStyle = style;
            this.dgv_TotalOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_TotalOrder.Columns.AddRange(new DataGridViewColumn[] { 
                this.iDDataGridViewTextBoxColumn, this.Ctm_ID, this.ctmFullNameDataGridViewTextBoxColumn, this.mobTypeDataGridViewTextBoxColumn, this.problemsDataGridViewTextBoxColumn, this.brdSerialDataGridViewTextBoxColumn, this.accessoriesDataGridViewTextBoxColumn, this.servicesDataGridViewTextBoxColumn, this.repairmanIDDataGridViewTextBoxColumn, this.componentDataGridViewTextBoxColumn, this.TotalCost, this.regTimeDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn, this.repairedDateDataGridViewTextBoxColumn, this.deliveredDateDataGridViewTextBoxColumn, this.descriptionDataGridViewTextBoxColumn,
                this.Delivered, this.Place_1, this.Bestankaramount, this.Barcode, this.Servicecost, this.RCcost, this.Richtext1, this.Nashod, this.Settype
            });
            this.dgv_TotalOrder.Cursor = Cursors.Default;
            this.dgv_TotalOrder.DataSource = this.bindingSource_0;
            this.dgv_TotalOrder.EnableHeadersVisualStyles = false;
            this.dgv_TotalOrder.Location = new Point(0x22e, 0x1c5);
            this.dgv_TotalOrder.MultiSelect = false;
            this.dgv_TotalOrder.Name = "dgv_TotalOrder";
            this.dgv_TotalOrder.ReadOnly = true;
            style2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.ForeColor = SystemColors.WindowText;
            style2.SelectionBackColor = Color.FromArgb(0xcc, 0x99, 0xff);
            style2.SelectionForeColor = SystemColors.HighlightText;
            style2.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.RowHeadersDefaultCellStyle = style2;
            style3.BackColor = Color.Lavender;
            style3.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style3.ForeColor = Color.FromArgb(0x41, 0x41, 0x41);
            style3.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style3.SelectionForeColor = Color.Black;
            this.dgv_TotalOrder.RowsDefaultCellStyle = style3;
            this.dgv_TotalOrder.RowTemplate.Height = 0x20;
            this.dgv_TotalOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TotalOrder.Size = new Size(0x12d, 0xa1);
            this.dgv_TotalOrder.TabIndex = 13;
            this.dgv_TotalOrder.CellContentClick += new DataGridViewCellEventHandler(this.dgv_TotalOrder_CellContentClick);
            this.dgv_TotalOrder.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_TotalOrder_CellDoubleClick);
            this.dgv_TotalOrder.CellEnter += new DataGridViewCellEventHandler(this.dgv_TotalOrder_CellEnter);
            this.dgv_TotalOrder.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_TotalOrder_CellFormatting);
            this.dgv_TotalOrder.ColumnSortModeChanged += new DataGridViewColumnEventHandler(this.dgv_TotalOrder_ColumnSortModeChanged);
            this.dgv_TotalOrder.Sorted += new EventHandler(this.dgv_TotalOrder_Sorted);
            this.dgv_TotalOrder.KeyPress += new KeyPressEventHandler(this.dgv_TotalOrder_KeyPress);
            this.dgv_TotalOrder.MouseEnter += new EventHandler(this.dgv_TotalOrder_MouseEnter);
            this.dgv_TotalOrder.MouseUp += new MouseEventHandler(this.dgv_TotalOrder_MouseUp);
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.HeaderText = "کد مشتری";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.Ctm_ID.Width = 90;
            this.TotalCost.DataPropertyName = "TotalCost";
            this.TotalCost.HeaderText = "هزینه تعمیر";
            this.TotalCost.Name = "TotalCost";
            this.TotalCost.ReadOnly = true;
            this.Delivered.DataPropertyName = "Delivered";
            this.Delivered.HeaderText = "وضعیت تحویل";
            this.Delivered.Name = "Delivered";
            this.Delivered.ReadOnly = true;
            this.Delivered.Width = 0x73;
            this.Place_1.DataPropertyName = "Place_1";
            this.Place_1.HeaderText = "قفسه نگهداری";
            this.Place_1.Name = "Place_1";
            this.Place_1.ReadOnly = true;
            this.Place_1.Width = 0x73;
            this.Bestankaramount.DataPropertyName = "Bestankaramount";
            this.Bestankaramount.HeaderText = "پیش پرداخت";
            this.Bestankaramount.Name = "Bestankaramount";
            this.Bestankaramount.ReadOnly = true;
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.Servicecost.DataPropertyName = "Servicecost";
            this.Servicecost.HeaderText = "هزینه خدمات";
            this.Servicecost.Name = "Servicecost";
            this.Servicecost.ReadOnly = true;
            this.RCcost.DataPropertyName = "RCcost";
            this.RCcost.HeaderText = "اجرت تعمیر و هزینه قطعات";
            this.RCcost.Name = "RCcost";
            this.RCcost.ReadOnly = true;
            this.RCcost.Width = 200;
            this.Richtext1.DataPropertyName = "Richtext1";
            this.Richtext1.HeaderText = "موعد تحویل";
            this.Richtext1.Name = "Richtext1";
            this.Richtext1.ReadOnly = true;
            this.Nashod.DataPropertyName = "Nashod";
            this.Nashod.HeaderText = "غیرقابل تعمیر";
            this.Nashod.Name = "Nashod";
            this.Nashod.ReadOnly = true;
            this.Nashod.Width = 120;
            this.Settype.DataPropertyName = "Settype";
            this.Settype.HeaderText = "گروه دستگاه";
            this.Settype.Name = "Settype";
            this.Settype.ReadOnly = true;
            this.grp_Orders.Controls.Add(this.cmb_cash1);
            this.grp_Orders.Controls.Add(this.label1);
            this.grp_Orders.Controls.Add(this.groupBox3);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(4, 2);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x1b0, 0xdb);
            this.grp_Orders.TabIndex = 0;
            this.grp_Orders.TabStop = false;
            this.cmb_cash1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_cash1.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.cmb_cash1.FormattingEnabled = true;
            this.cmb_cash1.Location = new Point(130, 0x15);
            this.cmb_cash1.Name = "cmb_cash1";
            this.cmb_cash1.Size = new Size(0xc5, 0x1c);
            this.cmb_cash1.TabIndex = 0x13;
            this.label1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label1.Location = new Point(0x14d, 0x18);
            this.label1.Name = "label1";
            this.label1.Size = new Size(90, 0x15);
            this.label1.TabIndex = 0x12;
            this.label1.Text = "انتخاب تعمیرکار:";
            this.groupBox3.Controls.Add(this.chk_delkhahdate);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.cmb_year);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.cmb_month);
            this.groupBox3.Controls.Add(this.txt_date2);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.txt_Date);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(10, 0x45);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x1a1, 0x90);
            this.groupBox3.TabIndex = 0x21;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "تعیین محدوده گزارش";
            this.chk_delkhahdate.AutoSize = true;
            this.chk_delkhahdate.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_delkhahdate.Location = new Point(0xf2, 0x53);
            this.chk_delkhahdate.Name = "chk_delkhahdate";
            this.chk_delkhahdate.Size = new Size(0x77, 0x12);
            this.chk_delkhahdate.TabIndex = 0x12;
            this.chk_delkhahdate.Text = "انتخاب تاریخ دلخواه";
            this.chk_delkhahdate.UseVisualStyleBackColor = true;
            this.chk_delkhahdate.CheckedChanged += new EventHandler(this.chk_delkhahdate_CheckedChanged);
            this.label4.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label4.Location = new Point(0x9f, 0x27);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x24, 0x15);
            this.label4.TabIndex = 0x2f;
            this.label4.Text = "سال:";
            this.cmb_year.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_year.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.cmb_year.FormattingEnabled = true;
            this.cmb_year.Items.AddRange(new object[] { 
                "1392", "1393", "1394", "1395", "1396", "1397", "1398", "1399", "1400", "1401", "1402", "1403", "1404", "1405", "1406", "1407",
                "1408", "1409", "1410", "1411", "1412", "1413", "1414", "1415", "1416", "1417", "1418", "1419", "1420", "1421", "1422", "1423",
                "1424", "1425"
            });
            this.cmb_year.Location = new Point(9, 0x24);
            this.cmb_year.Name = "cmb_year";
            this.cmb_year.Size = new Size(0x90, 0x1c);
            this.cmb_year.TabIndex = 0x2e;
            this.cmb_year.SelectedIndexChanged += new EventHandler(this.cmb_year_SelectedIndexChanged);
            this.label3.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label3.Location = new Point(0x16e, 0x27);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x1d, 0x15);
            this.label3.TabIndex = 0x22;
            this.label3.Text = "ماه:";
            this.cmb_month.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_month.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.cmb_month.FormattingEnabled = true;
            this.cmb_month.Items.AddRange(new object[] { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" });
            this.cmb_month.Location = new Point(0xdb, 0x23);
            this.cmb_month.Name = "cmb_month";
            this.cmb_month.Size = new Size(0x90, 0x1c);
            this.cmb_month.TabIndex = 0x22;
            this.cmb_month.SelectedIndexChanged += new EventHandler(this.cmb_month_SelectedIndexChanged);
            this.txt_date2.Enabled = false;
            this.txt_date2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_date2.Location = new Point(7, 0x6b);
            this.txt_date2.Name = "txt_date2";
            this.txt_date2.RightToLeft = RightToLeft.No;
            this.txt_date2.Size = new Size(0x90, 0x1d);
            this.txt_date2.TabIndex = 0x2d;
            this.txt_date2.UsePersianFormat = true;
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(150, 0x6f);
            this.label13.Name = "label13";
            this.label13.Size = new Size(50, 0x15);
            this.label13.TabIndex = 0x20;
            this.label13.Text = "تا تاریخ:";
            this.txt_Date.Enabled = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0xd9, 0x6b);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x90, 0x1d);
            this.txt_Date.TabIndex = 0x2c;
            this.txt_Date.UsePersianFormat = true;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(360, 0x6f);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.btn_faka6.Cursor = Cursors.Hand;
            this.btn_faka6.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_faka6.Location = new Point(160, 0x55);
            this.btn_faka6.Name = "btn_faka6";
            this.btn_faka6.Size = new Size(120, 0x1f);
            this.btn_faka6.TabIndex = 0x16;
            this.btn_faka6.Text = "مشاهده و چاپ گزارش";
            this.btn_faka6.Click += new EventHandler(this.btn_faka6_Click);
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.groupBox4.Controls.Add(this.rdba5);
            this.groupBox4.Controls.Add(this.rdba6);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(7, 0x12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x1a1, 0x35);
            this.groupBox4.TabIndex = 0x12;
            this.groupBox4.TabStop = false;
            this.rdba5.AutoSize = true;
            this.rdba5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdba5.ForeColor = Color.Black;
            this.rdba5.Location = new Point(0x5d, 0x12);
            this.rdba5.Name = "rdba5";
            this.rdba5.Size = new Size(0x2d, 0x19);
            this.rdba5.TabIndex = 20;
            this.rdba5.Text = "A5";
            this.rdba5.UseVisualStyleBackColor = true;
            this.rdba5.Visible = false;
            this.rdba6.AutoSize = true;
            this.rdba6.Checked = true;
            this.rdba6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdba6.ForeColor = Color.Black;
            this.rdba6.Location = new Point(0x99, 0x12);
            this.rdba6.Name = "rdba6";
            this.rdba6.Size = new Size(0x2d, 0x19);
            this.rdba6.TabIndex = 0x13;
            this.rdba6.TabStop = true;
            this.rdba6.Text = "A4";
            this.rdba6.UseVisualStyleBackColor = true;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xd5, 20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(110, 0x15);
            this.label2.TabIndex = 15;
            this.label2.Text = "انتخاب سایز صفحه:";
            this.groupBox5.Controls.Add(this.groupBox4);
            this.groupBox5.Controls.Add(this.btn_faka6);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(4, 0xf9);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x1b0, 0x7e);
            this.groupBox5.TabIndex = 0x11;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "مشاهده و چاپ گزارش";
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_0.ReportGuid = "5a76c1bdb6884edbb7719249338c4c82";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "d8be679b8ae74825b620782a78fc24e8";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.textBox1.Location = new Point(0x120, 0x198);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(100, 0x15);
            this.textBox1.TabIndex = 0x17;
            this.textBox1.Visible = false;
            this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
            this.textBox2.Location = new Point(0x3b, 0x195);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Size(100, 0x15);
            this.textBox2.TabIndex = 0x18;
            this.textBox2.Visible = false;
            this.textBox2.TextChanged += new EventHandler(this.textBox2_TextChanged);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.Width = 140;
            this.mobTypeDataGridViewTextBoxColumn.DataPropertyName = "Mob_Type";
            this.mobTypeDataGridViewTextBoxColumn.HeaderText = "مدل دستگاه";
            this.mobTypeDataGridViewTextBoxColumn.Name = "mobTypeDataGridViewTextBoxColumn";
            this.mobTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.mobTypeDataGridViewTextBoxColumn.Width = 150;
            this.problemsDataGridViewTextBoxColumn.DataPropertyName = "Problems";
            this.problemsDataGridViewTextBoxColumn.HeaderText = "ایراد";
            this.problemsDataGridViewTextBoxColumn.Name = "problemsDataGridViewTextBoxColumn";
            this.problemsDataGridViewTextBoxColumn.ReadOnly = true;
            this.problemsDataGridViewTextBoxColumn.Width = 150;
            this.brdSerialDataGridViewTextBoxColumn.DataPropertyName = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn.HeaderText = "سریال دستگاه";
            this.brdSerialDataGridViewTextBoxColumn.Name = "brdSerialDataGridViewTextBoxColumn";
            this.brdSerialDataGridViewTextBoxColumn.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.Width = 110;
            this.accessoriesDataGridViewTextBoxColumn.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn.HeaderText = "متعلقات";
            this.accessoriesDataGridViewTextBoxColumn.Name = "accessoriesDataGridViewTextBoxColumn";
            this.accessoriesDataGridViewTextBoxColumn.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn.Width = 80;
            this.servicesDataGridViewTextBoxColumn.DataPropertyName = "Services";
            this.servicesDataGridViewTextBoxColumn.HeaderText = "سایر خدمات";
            this.servicesDataGridViewTextBoxColumn.Name = "servicesDataGridViewTextBoxColumn";
            this.servicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn.DataPropertyName = "Repairman_ID";
            this.repairmanIDDataGridViewTextBoxColumn.HeaderText = "کد تعمیرکار";
            this.repairmanIDDataGridViewTextBoxColumn.Name = "repairmanIDDataGridViewTextBoxColumn";
            this.repairmanIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn.Width = 90;
            this.componentDataGridViewTextBoxColumn.DataPropertyName = "Component";
            this.componentDataGridViewTextBoxColumn.HeaderText = "قطعات مصرفی";
            this.componentDataGridViewTextBoxColumn.Name = "componentDataGridViewTextBoxColumn";
            this.componentDataGridViewTextBoxColumn.ReadOnly = true;
            this.componentDataGridViewTextBoxColumn.Width = 0x73;
            this.regTimeDataGridViewTextBoxColumn.DataPropertyName = "Reg_Time";
            this.regTimeDataGridViewTextBoxColumn.HeaderText = "ساعت ثبت";
            this.regTimeDataGridViewTextBoxColumn.Name = "regTimeDataGridViewTextBoxColumn";
            this.regTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairedDateDataGridViewTextBoxColumn.DataPropertyName = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn.HeaderText = "تاریخ تعمیر";
            this.repairedDateDataGridViewTextBoxColumn.Name = "repairedDateDataGridViewTextBoxColumn";
            this.repairedDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.deliveredDateDataGridViewTextBoxColumn.DataPropertyName = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn.HeaderText = "تاریخ تحویل";
            this.deliveredDateDataGridViewTextBoxColumn.Name = "deliveredDateDataGridViewTextBoxColumn";
            this.deliveredDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "توضیحات";
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.DatabaseDataSet_5.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_5.Name = "DatabaseDataSet";
            this.DatabaseDataSet_6.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_6.Name = "DatabaseDataSet";
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
            this.DatabaseDataSet_8.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_8.Name = "DatabaseDataSet";
            this.DatabaseDataSet_9.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_9.Name = "DatabaseDataSet";
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.DatabaseDataSet_12.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_12.Name = "DatabaseDataSet";
            this.DatabaseDataSet_13.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_13.Name = "DatabaseDataSet";
            this.DatabaseDataSet_14.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_14.Name = "DatabaseDataSet";
            this.DatabaseDataSet_15.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_15.Name = "DatabaseDataSet";
            this.DatabaseDataSet_16.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_16.Name = "DatabaseDataSet";
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_17.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_17.Name = "DatabaseDataSet";
            this.DatabaseDataSet_18.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_18.Name = "DatabaseDataSet";
            this.DatabaseDataSet_19.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_19.Name = "DatabaseDataSet";
            this.DatabaseDataSet_20.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_20.Name = "DatabaseDataSet";
            this.DatabaseDataSet_21.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_21.Name = "DatabaseDataSet";
            this.DatabaseDataSet_22.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_22.Name = "DatabaseDataSet";
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1b9, 380);
            base.Controls.Add(this.textBox2);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.grp_Orders);
            base.Controls.Add(this.dgv_TotalOrder);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_TamirReport";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش تعمیرات انجام شده توسط تعمیرکاران";
            base.Load += new EventHandler(this.Frm_TamirReport_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_TamirReport_KeyDown);
            ((ISupportInitialize) this.dgv_TotalOrder).EndInit();
            this.grp_Orders.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_faka6.EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, EventArgs e)
        {
            System.Convert.ToDateTime(this.txt_Date.GetText("yyyy/MM/dd"));
            System.Convert.ToDateTime(this.txt_date2.GetText("yyyy/MM/dd"));
            int num = int.Parse(this.class2_0.method_5("SELECT id FROM Repairman where FName + ' ' + LName= N'" + this.cmb_cash1.Text + "'"));
            try
            {
                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Repairman_ID, 'System.String') LIKE '", num, "' And ( Repaired_Date >= '", this.txt_Date.GetText("yyyy/MM/dd"), "' AND Repaired_Date < '", this.txt_date2.GetText("yyyy/MM/dd"), "' ) " }), new object[0]);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!this.textBox1.Text.Contains("-") && (this.textBox1.Text != string.Empty))
            {
                this.textBox1.Text = string.Format("{0:N0}", double.Parse(this.textBox1.Text.Replace(",", "")));
                this.textBox1.Select(this.textBox1.TextLength, 0);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (!this.textBox2.Text.Contains("-") && (this.textBox2.Text != string.Empty))
            {
                this.textBox2.Text = string.Format("{0:N0}", double.Parse(this.textBox2.Text.Replace(",", "")));
                this.textBox2.Select(this.textBox2.TextLength, 0);
            }
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_cash1);
                new PersianCalendar();
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
            }
            catch (Exception exception)
            {
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
    }
}

