namespace TakHesab
{
    using AMS.Profile;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SearchFastserv : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Enseraf;
        private RadButton btn_Resid;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmid;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private DataGridView dgv_TotalOrder;
        private GroupBox groupBox3;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label11;
        private LaptopTableAdapter laptopTableAdapter_0;
        private Label lbl_OrderID;
        private DataGridViewTextBoxColumn longtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private RadioButton rdb_All;
        private RadioButton rdb_fishprinter;
        private RadioButton rdb_normalprinter;
        private RadioButton rdb_not;
        private RadioButton rdb_Ok;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private string string_0;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private TextBox txt_OrderID;

        public Frm_SearchFastserv()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.InitializeComponent();
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_TotalOrder.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (MessageBox.Show("آیا برای حذف سفارش مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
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
                    transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                    SqlDataReader reader = null;
                    object obj2 = this.dgv_TotalOrder.CurrentRow.Cells[0].Value;
                    object obj3 = this.dgv_TotalOrder.CurrentRow.Cells[1].Value;
                    object obj4 = this.dgv_TotalOrder.CurrentRow.Cells[2].Value;
                    double num = System.Convert.ToDouble(this.dgv_TotalOrder.CurrentRow.Cells[4].Value);
                    string str = "بابت اصلاح موجودی صندوق به دلیل حذف سفارش فوری شماره " + obj2;
                    double num2 = System.Convert.ToDouble(num) * -1.0;
                    this.class2_0.method_1("DELETE FROM Laptop where ID=" + obj2 + " ");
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
                    string str4 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                    string str5 = DateTime.Now.ToString("T");
                    string str6 = string.Concat(new object[] { "حذف سفارش خدمات فوری-", this.dgv_TotalOrder.CurrentRow.Cells[3].Value, "-", this.dgv_TotalOrder.CurrentRow.Cells[4].Value, "ریال" });
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                    try
                    {
                        double num5 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num5 = System.Convert.ToDouble(reader["TMoney"]);
                        }
                        reader.Close();
                        double num6 = num5 - num;
                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num6) + "'  WHERE ID= 1 ";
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
                        MessageBox.Show(string.Concat(new object[] { exception, "لطفا با مراجعه به قسمت اصلاح صندوق مبلغ ", num, " ریال را به صورت دستی از صندوق کسر نمایید" }), "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    double num7 = 0.0;
                    int num8 = 0;
                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num8 = System.Convert.ToInt32(reader[0]);
                    }
                    reader.Close();
                    if (num8 > 0)
                    {
                        string str7 = "";
                        double num9 = 0.0;
                        try
                        {
                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str7 = reader[0].ToString();
                            }
                            reader.Close();
                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str7 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num9 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                            }
                            reader.Close();
                        }
                        catch
                        {
                            num9 = 0.0;
                        }
                        num7 = (System.Convert.ToDouble(num2) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num9);
                    }
                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Text1, Tick1, Bestankar,Mandeh_Final) VALUES (", obj3, ", N'", obj4, "', '", num2, "', '", this.string_0, "', '99', N'", str, "', '', N'", 0, "', '0', N'", num7, "' )" });
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                    connection.Close();
                    this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                    if (this.rdb_not.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 0 ", new object[0]);
                            this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Ok.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 1 ", new object[0]);
                            this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' ", new object[0]);
                            this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Resid_Click(object sender, EventArgs e)
        {
            string str = "";
            string str2 = "";
            try
            {
                if (this.rdb_fishprinter.Checked)
                {
                    str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                    if (str == "")
                    {
                        MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید ");
                        return;
                    }
                }
                if (this.rdb_normalprinter.Checked)
                {
                    str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                    if (str2 == "")
                    {
                        MessageBox.Show("پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، پرینتر پیش فرض برنامه را مشخص نمایید ");
                        return;
                    }
                }
            }
            catch
            {
            }
            if (this.dgv_TotalOrder.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                int index = this.dgv_TotalOrder.SelectedRows[0].Index;
                try
                {
                    object obj2 = this.dgv_TotalOrder.CurrentRow.Cells[0].Value;
                    object obj3 = this.dgv_TotalOrder.CurrentRow.Cells[1].Value;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from Shop where ID = 1",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    SqlCommand command2 = new SqlCommand {
                        CommandText = "select * from Customers where ID Like '" + obj3 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    SqlCommand command3 = new SqlCommand {
                        CommandText = "select * from Laptop where ID Like '" + obj2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                    DataTable table3 = new DataTable();
                    connection.Open();
                    adapter3.Fill(table3);
                    connection.Close();
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Customers.Clear();
                    this.databaseDataSet_0.Laptop.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Customers);
                    adapter3.Fill(this.databaseDataSet_0.Laptop);
                    PrinterSettings printerSettings = new PrinterSettings();
                    if (this.rdb_fishprinter.Checked)
                    {
                        printerSettings.PrinterName = str;
                    }
                    else
                    {
                        printerSettings.PrinterName = str2;
                    }
                    string str3 = "";
                    if (this.rdb_fishprinter.Checked)
                    {
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\Fastservice.mrt");
                        this.stiReport_0.RegData(this.databaseDataSet_0.Laptop);
                        this.stiReport_0.Print(false, printerSettings);
                    }
                    else
                    {
                        try
                        {
                            str3 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                        }
                        catch
                        {
                        }
                        if (str3.Contains("A5"))
                        {
                            this.stiReport_1.Dispose();
                            this.stiReport_1.Load(Application.StartupPath + @"\FastserviceA5.mrt");
                            this.stiReport_1.RegData(this.databaseDataSet_0.Laptop);
                            this.stiReport_1.Print(false, printerSettings);
                        }
                        if (((str3 == "A6") | (str3 == "")) | (str3 == "Error"))
                        {
                            this.stiReport_2.Dispose();
                            this.stiReport_2.Load(Application.StartupPath + @"\FastserviceA6.mrt");
                            this.stiReport_2.RegData(this.databaseDataSet_0.Laptop);
                            this.stiReport_2.Print(false, printerSettings);
                        }
                    }
                    this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                    if (this.rdb_not.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 0 ", new object[0]);
                            this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Ok.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 1 ", new object[0]);
                            this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' ", new object[0]);
                            this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    try
                    {
                        this.dgv_TotalOrder.Rows[index].Cells[0].Selected = true;
                    }
                    catch
                    {
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا");
                }
            }
        }

        private void dgv_TotalOrder_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_TotalOrder.NewRowIndex))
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

        private void Frm_SearchFastserv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchFastserv_Load(object sender, EventArgs e)
        {
            try
            {
                this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' ", new object[0]);
                this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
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
                this.string_0 = str3;
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void Frm_SearchFastserv_Resize(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchFastserv));
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.laptopTableAdapter_0 = new LaptopTableAdapter();
            this.dgv_TotalOrder = new DataGridView();
            this.ctmid = new DataGridViewTextBoxColumn();
            this.lbl_OrderID = new Label();
            this.txt_OrderID = new TextBox();
            this.grp_Orders = new GroupBox();
            this.rdb_not = new RadioButton();
            this.rdb_All = new RadioButton();
            this.rdb_Ok = new RadioButton();
            this.btn_Resid = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.stiReport_0 = new StiReport();
            this.stiReport_1 = new StiReport();
            this.stiReport_2 = new StiReport();
            this.groupBox3 = new GroupBox();
            this.rdb_normalprinter = new RadioButton();
            this.rdb_fishprinter = new RadioButton();
            this.label11 = new Label();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.longtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.dgv_TotalOrder).BeginInit();
            this.grp_Orders.SuspendLayout();
            this.btn_Resid.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.groupBox3.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            base.SuspendLayout();
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.laptopTableAdapter_0.ClearBeforeFill = true;
            this.dgv_TotalOrder.AllowUserToAddRows = false;
            this.dgv_TotalOrder.AllowUserToDeleteRows = false;
            this.dgv_TotalOrder.AllowUserToResizeColumns = false;
            this.dgv_TotalOrder.AllowUserToResizeRows = false;
            this.dgv_TotalOrder.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_TotalOrder.AutoGenerateColumns = false;
            this.dgv_TotalOrder.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.ColumnHeadersDefaultCellStyle = style;
            this.dgv_TotalOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_TotalOrder.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmid, this.namemodelDataGridViewTextBoxColumn, this.longtext1DataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn });
            this.dgv_TotalOrder.Cursor = Cursors.Default;
            this.dgv_TotalOrder.DataSource = this.bindingSource_0;
            this.dgv_TotalOrder.EnableHeadersVisualStyles = false;
            this.dgv_TotalOrder.Location = new Point(13, 0x60);
            this.dgv_TotalOrder.MultiSelect = false;
            this.dgv_TotalOrder.Name = "dgv_TotalOrder";
            this.dgv_TotalOrder.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_TotalOrder.RowsDefaultCellStyle = style2;
            this.dgv_TotalOrder.RowTemplate.Height = 0x20;
            this.dgv_TotalOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TotalOrder.Size = new Size(0x3b1, 0x119);
            this.dgv_TotalOrder.TabIndex = 14;
            this.dgv_TotalOrder.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_TotalOrder_CellFormatting);
            this.ctmid.DataPropertyName = "ctmid";
            this.ctmid.HeaderText = "کد مشتری";
            this.ctmid.Name = "ctmid";
            this.ctmid.ReadOnly = true;
            this.lbl_OrderID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_OrderID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_OrderID.Location = new Point(0x319, 0x25);
            this.lbl_OrderID.Name = "lbl_OrderID";
            this.lbl_OrderID.Size = new Size(0x7e, 0x15);
            this.lbl_OrderID.TabIndex = 15;
            this.lbl_OrderID.Text = "کد سفارش/نام مشتری:";
            this.txt_OrderID.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_OrderID.Location = new Point(0x209, 0x22);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.RightToLeft = RightToLeft.No;
            this.txt_OrderID.Size = new Size(0x10a, 0x1c);
            this.txt_OrderID.TabIndex = 0x11;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.TextChanged += new EventHandler(this.txt_OrderID_TextChanged);
            this.grp_Orders.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.grp_Orders.Controls.Add(this.rdb_not);
            this.grp_Orders.Controls.Add(this.rdb_All);
            this.grp_Orders.Controls.Add(this.lbl_OrderID);
            this.grp_Orders.Controls.Add(this.rdb_Ok);
            this.grp_Orders.Controls.Add(this.txt_OrderID);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(13, 7);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x3b1, 0x4f);
            this.grp_Orders.TabIndex = 0x13;
            this.grp_Orders.TabStop = false;
            this.grp_Orders.Text = "جستجو";
            this.rdb_not.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_not.AutoSize = true;
            this.rdb_not.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_not.ForeColor = Color.Black;
            this.rdb_not.Location = new Point(0x161, 0x23);
            this.rdb_not.Name = "rdb_not";
            this.rdb_not.Size = new Size(0x53, 0x19);
            this.rdb_not.TabIndex = 0x1c;
            this.rdb_not.Text = "انجام نشده";
            this.rdb_not.UseVisualStyleBackColor = true;
            this.rdb_not.Visible = false;
            this.rdb_not.CheckedChanged += new EventHandler(this.rdb_not_CheckedChanged);
            this.rdb_All.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_All.AutoSize = true;
            this.rdb_All.Checked = true;
            this.rdb_All.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_All.ForeColor = Color.Black;
            this.rdb_All.Location = new Point(0x1c9, 0x23);
            this.rdb_All.Name = "rdb_All";
            this.rdb_All.Size = new Size(0x2e, 0x19);
            this.rdb_All.TabIndex = 0x1a;
            this.rdb_All.TabStop = true;
            this.rdb_All.Text = "همه";
            this.rdb_All.UseVisualStyleBackColor = true;
            this.rdb_All.Visible = false;
            this.rdb_All.CheckedChanged += new EventHandler(this.rdb_All_CheckedChanged);
            this.rdb_Ok.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Ok.AutoSize = true;
            this.rdb_Ok.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Ok.ForeColor = Color.Black;
            this.rdb_Ok.Location = new Point(0xfd, 0x23);
            this.rdb_Ok.Name = "rdb_Ok";
            this.rdb_Ok.Size = new Size(0x4f, 0x19);
            this.rdb_Ok.TabIndex = 0x1b;
            this.rdb_Ok.Text = "انجام شده";
            this.rdb_Ok.UseVisualStyleBackColor = true;
            this.rdb_Ok.Visible = false;
            this.rdb_Ok.CheckedChanged += new EventHandler(this.rdb_Ok_CheckedChanged);
            this.btn_Resid.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Resid.Cursor = Cursors.Hand;
            this.btn_Resid.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Resid.Location = new Point(0x211, 390);
            this.btn_Resid.Name = "btn_Resid";
            this.btn_Resid.Size = new Size(0x4b, 0x1f);
            this.btn_Resid.TabIndex = 0x15;
            this.btn_Resid.Text = "چاپ فاکتور";
            this.btn_Resid.Click += new EventHandler(this.btn_Resid_Click);
            this.btn_Delete.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x1c0, 390);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 0x18;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x16f, 390);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 0x19;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_0.ReportGuid = "1a4ed17585374182b18a84c149343b49";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_3);
            this.stiReport_1.ReportGuid = "76565ec0d33c4b59b79b5277fc05c703";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_4);
            this.stiReport_2.ReportGuid = "e2cf5573b50c41a9b81c06fcaec98da5";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox3.Controls.Add(this.rdb_normalprinter);
            this.groupBox3.Controls.Add(this.rdb_fishprinter);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Font = new Font("B Mitra", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(0x29c, 0x179);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(290, 0x31);
            this.groupBox3.TabIndex = 0x21;
            this.groupBox3.TabStop = false;
            this.rdb_normalprinter.AutoSize = true;
            this.rdb_normalprinter.Checked = true;
            this.rdb_normalprinter.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_normalprinter.Location = new Point(0x67, 0x10);
            this.rdb_normalprinter.Name = "rdb_normalprinter";
            this.rdb_normalprinter.Size = new Size(0x5e, 0x19);
            this.rdb_normalprinter.TabIndex = 0x20;
            this.rdb_normalprinter.TabStop = true;
            this.rdb_normalprinter.Text = "چاپگر معمولی";
            this.rdb_normalprinter.UseVisualStyleBackColor = true;
            this.rdb_fishprinter.AutoSize = true;
            this.rdb_fishprinter.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_fishprinter.Location = new Point(6, 0x10);
            this.rdb_fishprinter.Name = "rdb_fishprinter";
            this.rdb_fishprinter.Size = new Size(0x54, 0x19);
            this.rdb_fishprinter.TabIndex = 0x16;
            this.rdb_fishprinter.Text = "فیش پرینتر";
            this.rdb_fishprinter.UseVisualStyleBackColor = true;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0xc2, 0x12);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x58, 0x15);
            this.label11.TabIndex = 20;
            this.label11.Text = "انتخاب چاپگر:";
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.Width = 160;
            this.longtext1DataGridViewTextBoxColumn.DataPropertyName = "Longtext1";
            this.longtext1DataGridViewTextBoxColumn.HeaderText = "خدمات درخواستی";
            this.longtext1DataGridViewTextBoxColumn.Name = "longtext1DataGridViewTextBoxColumn";
            this.longtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.longtext1DataGridViewTextBoxColumn.Width = 400;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "هزینه خدمات";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Width = 130;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.Width = 120;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "ساعت ثبت";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Width = 120;
            this.bindingSource_0.DataMember = "Laptop";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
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
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(970, 430);
            base.Controls.Add(this.groupBox3);
            base.Controls.Add(this.btn_Resid);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.grp_Orders);
            base.Controls.Add(this.dgv_TotalOrder);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.Name = "Frm_SearchFastserv";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی سفارشات خدمات فوری";
            base.Load += new EventHandler(this.Frm_SearchFastserv_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchFastserv_KeyDown);
            base.Resize += new EventHandler(this.Frm_SearchFastserv_Resize);
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.dgv_TotalOrder).EndInit();
            this.grp_Orders.ResumeLayout(false);
            this.grp_Orders.PerformLayout();
            this.btn_Resid.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            base.ResumeLayout(false);
        }

        private void rdb_All_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_All.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' ", new object[0]);
                    this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }

        private void rdb_not_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_not.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 0 ", new object[0]);
                    this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }

        private void rdb_Ok_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Ok.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 1 ", new object[0]);
                    this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }

        private void txt_OrderID_TextChanged(object sender, EventArgs e)
        {
            if (this.rdb_not.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 0 ", new object[0]);
                    this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
            if (this.rdb_Ok.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 1 ", new object[0]);
                    this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
            if (this.rdb_All.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}' OR Namemodel LIKE '%{0}%' ", this.txt_OrderID.Text);
                    this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }
    }
}

