namespace TakHesab
{
    using AMS.Profile;
    using Mobile_Accounting;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_FastFinish : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Enseraf;
        private RadButton btn_Resid;
        private RadButton btn_sbtfinish;
        private Class2 class2_0;
        private ComboBox cmb_Rprman;
        private DataGridViewTextBoxColumn ctmid;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private DataGridView dgv_TotalOrder;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label7;
        private LaptopTableAdapter laptopTableAdapter_0;
        private Label lbl_OrderID;
        private DataGridViewTextBoxColumn longtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private RadioButton rdb_All;
        private RadioButton rdb_not;
        private RadioButton rdb_Ok;
        private StiReport stiReport_0;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Text3;
        private DataGridViewCheckBoxColumn Tick1;
        private TextBox txt_OrderID;

        public Frm_FastFinish()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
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
                    this.class2_0.method_1("DELETE FROM Laptop where ID=" + this.dgv_TotalOrder.CurrentRow.Cells[0].Value + " ");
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
            if (this.dgv_TotalOrder.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                try
                {
                    object obj2 = this.dgv_TotalOrder.CurrentRow.Cells[0].Value;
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
                        CommandText = "select * from Laptop where ID Like '" + obj2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Laptop.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Laptop);
                    string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                    if (str == "")
                    {
                        MessageBox.Show("فیش پرینتر پیش فرض در برنامه مشخص نشده است.با مراجعه به قسمت تنظیمات پرینتر، فیش پرینتر پیش فرض برنامه را مشخص نمایید ");
                    }
                    else
                    {
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str
                        };
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\Fastservice.mrt");
                        this.stiReport_0.RegData(this.databaseDataSet_0.Laptop);
                        this.stiReport_0.Print(false, printerSettings);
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
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا");
                }
            }
        }

        private void btn_sbtfinish_Click(object sender, EventArgs e)
        {
            if (this.cmb_Rprman.Text == "")
            {
                MessageBox.Show("لطفا تعمیرکار موردنظر را انتخاب نمایید");
                this.cmb_Rprman.BackColor = Color.SpringGreen;
                this.cmb_Rprman.Focus();
                this.cmb_Rprman.DroppedDown = true;
            }
            else if (this.dgv_TotalOrder.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سفارش مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                try
                {
                    int num = int.Parse(this.class2_0.method_5("SELECT id FROM Repairman where FName + ' ' + LName= N'" + this.cmb_Rprman.Text + "'"));
                    string str = this.class2_0.method_5("SELECT Cash1 FROM Repairman where ID = " + num + "   ");
                    string text = this.cmb_Rprman.Text;
                    object obj2 = this.dgv_TotalOrder.CurrentRow.Cells[0].Value;
                    bool flag = false;
                    try
                    {
                        flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM Laptop where ID = " + obj2 + "   "));
                    }
                    catch
                    {
                        flag = false;
                    }
                    if (flag)
                    {
                        MessageBox.Show(" اتمام انجام این سفارش قبلا ثبت شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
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
                    else
                    {
                        object obj3 = this.dgv_TotalOrder.CurrentRow.Cells[2].Value;
                        object obj4 = this.dgv_TotalOrder.CurrentRow.Cells[1].Value;
                        object obj5 = this.dgv_TotalOrder.CurrentRow.Cells[3].Value;
                        object obj6 = this.dgv_TotalOrder.CurrentRow.Cells[4].Value;
                        string str3 = "بابت انجام خدمات " + System.Convert.ToString(obj5) + " و با هزینه  " + System.Convert.ToString(obj6);
                        Frm_fastDCash cash2 = new Frm_fastDCash {
                            String_0 = obj4.ToString(),
                            String_1 = obj3.ToString(),
                            DataCost = obj6.ToString(),
                            DataFor = str3.ToString(),
                            DataorderID = obj2.ToString(),
                            Datacashcode = str,
                            Datarprname = text,
                            Datarprid1 = num.ToString(),
                            Datasbttahvil = "OK"
                        };
                        cash2.ShowDialog();
                        if (Class1.string_3 == "0")
                        {
                            new Class13.Class14().method_0(string.Concat(new object[] { "update Laptop set Tick1='", 1, "',Text3='", num, "' WHERE ID=", obj2 }));
                            MessageBox.Show("اتمام انجام کار این سفارش با موفقیت ثبت شد");
                            Class1.string_3 = "1";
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
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "ثبت تحویل انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_FastFinish_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_FastFinish_Load(object sender, EventArgs e)
        {
            try
            {
                this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                this.class2_0.method_3("SELECT FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_Rprman);
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' And Tick1 = 0 ", new object[0]);
                this.dgv_TotalOrder.Sort(this.dgv_TotalOrder.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_FastFinish));
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.laptopTableAdapter_0 = new LaptopTableAdapter();
            this.dgv_TotalOrder = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmid = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.longtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Tick1 = new DataGridViewCheckBoxColumn();
            this.Text3 = new DataGridViewTextBoxColumn();
            this.lbl_OrderID = new Label();
            this.txt_OrderID = new TextBox();
            this.grp_Orders = new GroupBox();
            this.rdb_not = new RadioButton();
            this.rdb_All = new RadioButton();
            this.rdb_Ok = new RadioButton();
            this.btn_Resid = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.btn_sbtfinish = new RadButton();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.cmb_Rprman = new ComboBox();
            this.label7 = new Label();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            ((ISupportInitialize) this.dgv_TotalOrder).BeginInit();
            this.grp_Orders.SuspendLayout();
            this.btn_Resid.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_sbtfinish.BeginInit();
            base.SuspendLayout();
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_0.DataMember = "Laptop";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.laptopTableAdapter_0.ClearBeforeFill = true;
            this.dgv_TotalOrder.AllowUserToAddRows = false;
            this.dgv_TotalOrder.AllowUserToDeleteRows = false;
            this.dgv_TotalOrder.AllowUserToResizeColumns = false;
            this.dgv_TotalOrder.AllowUserToResizeRows = false;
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
            this.dgv_TotalOrder.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmid, this.namemodelDataGridViewTextBoxColumn, this.longtext1DataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.Tick1, this.Text3 });
            this.dgv_TotalOrder.Cursor = Cursors.Default;
            this.dgv_TotalOrder.DataSource = this.bindingSource_0;
            this.dgv_TotalOrder.EnableHeadersVisualStyles = false;
            this.dgv_TotalOrder.Location = new Point(13, 0x60);
            this.dgv_TotalOrder.MultiSelect = false;
            this.dgv_TotalOrder.Name = "dgv_TotalOrder";
            this.dgv_TotalOrder.ReadOnly = true;
            this.dgv_TotalOrder.RowHeadersVisible = false;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_TotalOrder.RowsDefaultCellStyle = style2;
            this.dgv_TotalOrder.RowTemplate.Height = 0x20;
            this.dgv_TotalOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TotalOrder.Size = new Size(0x3b1, 0x119);
            this.dgv_TotalOrder.TabIndex = 14;
            this.dgv_TotalOrder.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_TotalOrder_CellFormatting);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
            this.ctmid.DataPropertyName = "ctmid";
            this.ctmid.HeaderText = "کد مشتری";
            this.ctmid.Name = "ctmid";
            this.ctmid.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.longtext1DataGridViewTextBoxColumn.DataPropertyName = "Longtext1";
            this.longtext1DataGridViewTextBoxColumn.HeaderText = "خدمات درخواستی";
            this.longtext1DataGridViewTextBoxColumn.Name = "longtext1DataGridViewTextBoxColumn";
            this.longtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.longtext1DataGridViewTextBoxColumn.Width = 220;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "هزینه خدمات";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Width = 130;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "ساعت ثبت";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.Tick1.DataPropertyName = "Tick1";
            this.Tick1.HeaderText = "اتمام سفارش";
            this.Tick1.Name = "Tick1";
            this.Tick1.ReadOnly = true;
            this.Text3.DataPropertyName = "Text3";
            this.Text3.HeaderText = "کد تعمیرکار";
            this.Text3.Name = "Text3";
            this.Text3.ReadOnly = true;
            this.lbl_OrderID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_OrderID.Location = new Point(0x34a, 0x25);
            this.lbl_OrderID.Name = "lbl_OrderID";
            this.lbl_OrderID.Size = new Size(0x42, 0x15);
            this.lbl_OrderID.TabIndex = 15;
            this.lbl_OrderID.Text = "کد سفارش:";
            this.txt_OrderID.Location = new Point(0x255, 0x22);
            this.txt_OrderID.Name = "txt_OrderID";
            this.txt_OrderID.RightToLeft = RightToLeft.No;
            this.txt_OrderID.Size = new Size(0xf1, 0x1c);
            this.txt_OrderID.TabIndex = 0x11;
            this.txt_OrderID.TextAlign = HorizontalAlignment.Center;
            this.txt_OrderID.TextChanged += new EventHandler(this.txt_OrderID_TextChanged);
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
            this.rdb_not.AutoSize = true;
            this.rdb_not.Checked = true;
            this.rdb_not.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_not.ForeColor = Color.Black;
            this.rdb_not.Location = new Point(0x1bd, 0x23);
            this.rdb_not.Name = "rdb_not";
            this.rdb_not.Size = new Size(0x53, 0x19);
            this.rdb_not.TabIndex = 0x1c;
            this.rdb_not.TabStop = true;
            this.rdb_not.Text = "انجام نشده";
            this.rdb_not.UseVisualStyleBackColor = true;
            this.rdb_not.CheckedChanged += new EventHandler(this.rdb_not_CheckedChanged);
            this.rdb_All.AutoSize = true;
            this.rdb_All.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_All.ForeColor = Color.Black;
            this.rdb_All.Location = new Point(0xf8, 0x23);
            this.rdb_All.Name = "rdb_All";
            this.rdb_All.Size = new Size(0x2e, 0x19);
            this.rdb_All.TabIndex = 0x1a;
            this.rdb_All.Text = "همه";
            this.rdb_All.UseVisualStyleBackColor = true;
            this.rdb_All.CheckedChanged += new EventHandler(this.rdb_All_CheckedChanged);
            this.rdb_Ok.AutoSize = true;
            this.rdb_Ok.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Ok.ForeColor = Color.Black;
            this.rdb_Ok.Location = new Point(330, 0x23);
            this.rdb_Ok.Name = "rdb_Ok";
            this.rdb_Ok.Size = new Size(0x4f, 0x19);
            this.rdb_Ok.TabIndex = 0x1b;
            this.rdb_Ok.Text = "انجام شده";
            this.rdb_Ok.UseVisualStyleBackColor = true;
            this.rdb_Ok.CheckedChanged += new EventHandler(this.rdb_Ok_CheckedChanged);
            this.btn_Resid.Cursor = Cursors.Hand;
            this.btn_Resid.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Resid.Location = new Point(0x113, 0x181);
            this.btn_Resid.Name = "btn_Resid";
            this.btn_Resid.Size = new Size(0x8a, 0x1f);
            this.btn_Resid.TabIndex = 0x15;
            this.btn_Resid.Text = "چاپ مجدد فیش";
            this.btn_Resid.Click += new EventHandler(this.btn_Resid_Click);
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0xc2, 0x181);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 0x18;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x71, 0x181);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 0x19;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_sbtfinish.Cursor = Cursors.Hand;
            this.btn_sbtfinish.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_sbtfinish.Location = new Point(0x1a3, 0x181);
            this.btn_sbtfinish.Name = "btn_sbtfinish";
            this.btn_sbtfinish.Size = new Size(0x7a, 0x1f);
            this.btn_sbtfinish.TabIndex = 20;
            this.btn_sbtfinish.Text = "ثبت اتمام کار سفارش";
            this.btn_sbtfinish.Click += new EventHandler(this.btn_sbtfinish_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "7ff6f9b805254b6289fa47113141891e";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(0x24b, 0x182);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0xcc, 0x1d);
            this.cmb_Rprman.TabIndex = 0x1a;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x31b, 0x185);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x91, 0x15);
            this.label7.TabIndex = 0x1b;
            this.label7.Text = "انتخاب تکنسین یا تعمیرکار";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(970, 0x1a6);
            base.Controls.Add(this.cmb_Rprman);
            base.Controls.Add(this.label7);
            base.Controls.Add(this.btn_Resid);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_sbtfinish);
            base.Controls.Add(this.grp_Orders);
            base.Controls.Add(this.dgv_TotalOrder);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_FastFinish";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت اتمام انجام خدمات فوری";
            base.Load += new EventHandler(this.Frm_FastFinish_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_FastFinish_KeyDown);
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            ((ISupportInitialize) this.dgv_TotalOrder).EndInit();
            this.grp_Orders.ResumeLayout(false);
            this.grp_Orders.PerformLayout();
            this.btn_Resid.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_sbtfinish.EndInit();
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
                    this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%" + this.txt_OrderID.Text + "' ", new object[0]);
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

