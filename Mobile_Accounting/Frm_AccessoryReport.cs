namespace Mobile_Accounting
{
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_AccessoryReport : Form
    {
        private DataGridViewTextBoxColumn Accessories;
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn2;
        private AccessoryinfoTableAdapter accessoryinfoTableAdapter_0;
        private DataGridViewTextBoxColumn Barcode;
        private DataGridViewTextBoxColumn barcodeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Bestankaramount;
        private DataGridViewTextBoxColumn bestankaramountDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn1;
        private RadButton btn_mohasebe;
        private DataGridViewCheckBoxColumn chk11DataGridViewCheckBoxColumn;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private DataGridViewTextBoxColumn codebestankarDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn comCostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn componentDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn componentDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn comTSPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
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
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewCheckBoxColumn Delivered;
        private DataGridViewCheckBoxColumn deliveredDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn deliveredDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn deliveredDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn1;
        private DataGridView dgv_accessory;
        private DataGridView dgv_Kala;
        private DataGridView dgv_TotalOrder;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn2;
        private Label label9;
        private DataGridViewTextBoxColumn mandehDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn maxsoodcomDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Mob_Type;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn1;
        private DataGridViewCheckBoxColumn Nashod;
        private DataGridViewCheckBoxColumn nashodDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn num11DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn num12DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn orderbackDataGridViewCheckBoxColumn;
        private OrdersTableAdapter ordersTableAdapter_0;
        private DataGridViewTextBoxColumn Place_1;
        private DataGridViewTextBoxColumn place1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn RCcost;
        private DataGridViewTextBoxColumn rCcostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn repairCostDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn repairedDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn repairedDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairedDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn repairmanIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairmanIDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn Richtext1;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Servicecost;
        private DataGridViewTextBoxColumn servicecostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn Settype;
        private DataGridViewTextBoxColumn settypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn settypeDataGridViewTextBoxColumn1;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private DataGridViewTextBoxColumn takhfifDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn;
        private Timer timer_0;
        private DataGridViewTextBoxColumn TotalCost;
        private DataGridViewTextBoxColumn totalCostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txt123DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txt124DataGridViewTextBoxColumn;

        public Frm_AccessoryReport()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_AccessoryReport_MouseWheel);
        }

        private void btn_mohasebe_Click(object sender, EventArgs e)
        {
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_1.Filter = string.Format("settype LIKE '" + int.Parse(this.class2_0.method_5("SELECT id FROM settype where Setname= N'" + this.cmb_Model.Text + "'")) + "'  ", new object[0]);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "---برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                return;
            }
            if (this.dgv_Kala.RowCount > 0)
            {
                this.dgv_Kala.Rows.Clear();
            }
            try
            {
                this.bindingSource_2.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And Delivered = 0 ", new object[0]);
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + " --جستجو انجام نشد");
                return;
            }
            string text = "";
            for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
            {
                if (this.dataGridView1.RowCount > 0)
                {
                    string str2 = this.dataGridView1.Rows[i].Cells[3].Value.ToString();
                    if ((str2 != "") | (str2 != null))
                    {
                        text = text + str2;
                    }
                }
            }
            try
            {
                for (int j = 0; j < this.dgv_accessory.Rows.Count; j++)
                {
                    if (this.dgv_accessory.RowCount > 0)
                    {
                        string pattern = "-" + this.dgv_accessory.Rows[j].Cells[1].Value.ToString() + "-";
                        int num4 = counting.CountStringOccurrences(text, pattern);
                        pattern = pattern.Replace("-", string.Empty).Trim();
                        this.dgv_Kala.Rows.Add();
                        this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[0].Value = pattern;
                        this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[1].Value = num4.ToString();
                    }
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message);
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

        private void Frm_AccessoryReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_AccessoryReport_Load(object sender, EventArgs e)
        {
            this.accessoryinfoTableAdapter_0.Fill(this.databaseDataSet_0.Accessoryinfo);
            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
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

        private void Frm_AccessoryReport_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_TotalOrder.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_AccessoryReport));
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            DataGridViewCellStyle style10 = new DataGridViewCellStyle();
            this.dgv_TotalOrder = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairmanIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.componentDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.TotalCost = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairedDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.deliveredDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Delivered = new DataGridViewCheckBoxColumn();
            this.Place_1 = new DataGridViewTextBoxColumn();
            this.Bestankaramount = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.Servicecost = new DataGridViewTextBoxColumn();
            this.RCcost = new DataGridViewTextBoxColumn();
            this.Richtext1 = new DataGridViewTextBoxColumn();
            this.Nashod = new DataGridViewCheckBoxColumn();
            this.Settype = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.timer_0 = new Timer(this.icontainer_0);
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_1 = new StiReport();
            this.btn_mohasebe = new RadButton();
            this.dgv_accessory = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.settypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.dataGridView1 = new DataGridView();
            this.ID = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.Mob_Type = new DataGridViewTextBoxColumn();
            this.Accessories = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.repairedDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.repairedDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.deliveredDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.deliveredDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.repairmanIDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.repairCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.totalCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comTSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.componentDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.place1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bestankaramountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.settypeDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.barcodeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicecostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.rCcostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.nashodDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.mandehDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.takhfifDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.maxsoodcomDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.orderbackDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.codebestankarDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt123DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt124DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.num11DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.num12DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.chk11DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.dgv_Kala = new DataGridView();
            this.Column1 = new DataGridViewTextBoxColumn();
            this.Column2 = new DataGridViewTextBoxColumn();
            this.cmb_Model = new ComboBox();
            this.label9 = new Label();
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
            this.accessoryinfoTableAdapter_0 = new AccessoryinfoTableAdapter();
            ((ISupportInitialize) this.dgv_TotalOrder).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_mohasebe.BeginInit();
            ((ISupportInitialize) this.dgv_accessory).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.dgv_Kala).BeginInit();
            base.SuspendLayout();
            this.dgv_TotalOrder.AllowUserToAddRows = false;
            this.dgv_TotalOrder.AllowUserToDeleteRows = false;
            this.dgv_TotalOrder.AllowUserToResizeColumns = false;
            this.dgv_TotalOrder.AllowUserToResizeRows = false;
            this.dgv_TotalOrder.AutoGenerateColumns = false;
            this.dgv_TotalOrder.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.LightYellow;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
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
            this.dgv_TotalOrder.Location = new Point(0x2cd, 0x2b8);
            this.dgv_TotalOrder.Margin = new Padding(4, 5, 4, 5);
            this.dgv_TotalOrder.MultiSelect = false;
            this.dgv_TotalOrder.Name = "dgv_TotalOrder";
            this.dgv_TotalOrder.ReadOnly = true;
            style2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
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
            this.dgv_TotalOrder.Size = new Size(0x183, 0xf8);
            this.dgv_TotalOrder.TabIndex = 13;
            this.dgv_TotalOrder.Visible = false;
            this.dgv_TotalOrder.CellContentClick += new DataGridViewCellEventHandler(this.dgv_TotalOrder_CellContentClick);
            this.dgv_TotalOrder.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_TotalOrder_CellDoubleClick);
            this.dgv_TotalOrder.CellEnter += new DataGridViewCellEventHandler(this.dgv_TotalOrder_CellEnter);
            this.dgv_TotalOrder.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_TotalOrder_CellFormatting);
            this.dgv_TotalOrder.ColumnSortModeChanged += new DataGridViewColumnEventHandler(this.dgv_TotalOrder_ColumnSortModeChanged);
            this.dgv_TotalOrder.Sorted += new EventHandler(this.dgv_TotalOrder_Sorted);
            this.dgv_TotalOrder.KeyPress += new KeyPressEventHandler(this.dgv_TotalOrder_KeyPress);
            this.dgv_TotalOrder.MouseEnter += new EventHandler(this.dgv_TotalOrder_MouseEnter);
            this.dgv_TotalOrder.MouseUp += new MouseEventHandler(this.dgv_TotalOrder_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.HeaderText = "کد مشتری";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.Ctm_ID.Width = 90;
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
            this.TotalCost.DataPropertyName = "TotalCost";
            this.TotalCost.HeaderText = "هزینه تعمیر";
            this.TotalCost.Name = "TotalCost";
            this.TotalCost.ReadOnly = true;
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
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_0.ReportGuid = "6949f3f355da4ecd86b523d93822e83c";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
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
            this.btn_mohasebe.Cursor = Cursors.Hand;
            this.btn_mohasebe.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_mohasebe.Location = new Point(0x2ae, 0x1e1);
            this.btn_mohasebe.Margin = new Padding(4, 5, 4, 5);
            this.btn_mohasebe.Name = "btn_mohasebe";
            this.btn_mohasebe.Size = new Size(0x7a, 0x30);
            this.btn_mohasebe.TabIndex = 0x12;
            this.btn_mohasebe.Text = "انجام محاسبه";
            this.btn_mohasebe.Visible = false;
            this.btn_mohasebe.Click += new EventHandler(this.btn_mohasebe_Click);
            this.dgv_accessory.AllowUserToAddRows = false;
            this.dgv_accessory.AllowUserToDeleteRows = false;
            this.dgv_accessory.AllowUserToResizeColumns = false;
            this.dgv_accessory.AllowUserToResizeRows = false;
            this.dgv_accessory.AutoGenerateColumns = false;
            this.dgv_accessory.BackgroundColor = Color.Lavender;
            style5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style5.BackColor = Color.PapayaWhip;
            style5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style5.ForeColor = SystemColors.WindowText;
            style5.Padding = new Padding(0, 2, 0, 2);
            style5.SelectionBackColor = SystemColors.Highlight;
            style5.SelectionForeColor = SystemColors.HighlightText;
            style5.WrapMode = DataGridViewTriState.True;
            this.dgv_accessory.ColumnHeadersDefaultCellStyle = style5;
            this.dgv_accessory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_accessory.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.accessoriesDataGridViewTextBoxColumn1, this.settypeDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.tick1DataGridViewCheckBoxColumn, this.text1DataGridViewTextBoxColumn });
            this.dgv_accessory.Cursor = Cursors.Default;
            this.dgv_accessory.DataSource = this.bindingSource_1;
            this.dgv_accessory.EnableHeadersVisualStyles = false;
            this.dgv_accessory.Location = new Point(0x1fa, 0x1e9);
            this.dgv_accessory.Margin = new Padding(4, 5, 4, 5);
            this.dgv_accessory.MultiSelect = false;
            this.dgv_accessory.Name = "dgv_accessory";
            this.dgv_accessory.ReadOnly = true;
            this.dgv_accessory.RowHeadersVisible = false;
            style6.BackColor = Color.Lavender;
            style6.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style6.SelectionBackColor = Color.Thistle;
            style6.SelectionForeColor = Color.Black;
            this.dgv_accessory.RowsDefaultCellStyle = style6;
            this.dgv_accessory.RowTemplate.Height = 0x20;
            this.dgv_accessory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_accessory.Size = new Size(0x1fb, 0x7c);
            this.dgv_accessory.TabIndex = 20;
            this.dgv_accessory.TabStop = false;
            this.dgv_accessory.Visible = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn1.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn1.HeaderText = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn1.Name = "accessoriesDataGridViewTextBoxColumn1";
            this.accessoriesDataGridViewTextBoxColumn1.ReadOnly = true;
            this.settypeDataGridViewTextBoxColumn.DataPropertyName = "Settype";
            this.settypeDataGridViewTextBoxColumn.HeaderText = "Settype";
            this.settypeDataGridViewTextBoxColumn.Name = "settypeDataGridViewTextBoxColumn";
            this.settypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.Name = "tick1DataGridViewCheckBoxColumn";
            this.tick1DataGridViewCheckBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Accessoryinfo";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = Color.Lavender;
            style7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style7.BackColor = Color.PapayaWhip;
            style7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style7.ForeColor = SystemColors.WindowText;
            style7.Padding = new Padding(0, 2, 0, 2);
            style7.SelectionBackColor = SystemColors.Highlight;
            style7.SelectionForeColor = SystemColors.HighlightText;
            style7.WrapMode = DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = style7;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { 
                this.ID, this.dataGridViewTextBoxColumn1, this.Mob_Type, this.Accessories, this.dataGridViewTextBoxColumn2, this.iDDataGridViewTextBoxColumn2, this.ctmIDDataGridViewTextBoxColumn, this.regTimeDataGridViewTextBoxColumn1, this.regDateDataGridViewTextBoxColumn1, this.mobTypeDataGridViewTextBoxColumn1, this.brdSerialDataGridViewTextBoxColumn1, this.accessoriesDataGridViewTextBoxColumn2, this.problemsDataGridViewTextBoxColumn1, this.servicesDataGridViewTextBoxColumn1, this.repairedDataGridViewCheckBoxColumn, this.repairedDateDataGridViewTextBoxColumn1,
                this.deliveredDataGridViewCheckBoxColumn, this.deliveredDateDataGridViewTextBoxColumn1, this.repairmanIDDataGridViewTextBoxColumn1, this.descriptionDataGridViewTextBoxColumn1, this.ctmFullNameDataGridViewTextBoxColumn1, this.repairCostDataGridViewTextBoxColumn, this.comCostDataGridViewTextBoxColumn, this.totalCostDataGridViewTextBoxColumn, this.comTSPriceDataGridViewTextBoxColumn, this.componentDataGridViewTextBoxColumn1, this.place1DataGridViewTextBoxColumn, this.bestankaramountDataGridViewTextBoxColumn, this.settypeDataGridViewTextBoxColumn1, this.barcodeDataGridViewTextBoxColumn, this.servicecostDataGridViewTextBoxColumn, this.rCcostDataGridViewTextBoxColumn,
                this.nashodDataGridViewCheckBoxColumn, this.mandehDataGridViewTextBoxColumn, this.takhfifDataGridViewTextBoxColumn, this.maxsoodcomDataGridViewTextBoxColumn, this.orderbackDataGridViewCheckBoxColumn, this.richtext1DataGridViewTextBoxColumn, this.codebestankarDataGridViewTextBoxColumn, this.txt123DataGridViewTextBoxColumn, this.txt124DataGridViewTextBoxColumn, this.num11DataGridViewTextBoxColumn, this.num12DataGridViewTextBoxColumn, this.chk11DataGridViewCheckBoxColumn
            });
            this.dataGridView1.Cursor = Cursors.Default;
            this.dataGridView1.DataSource = this.bindingSource_2;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new Point(0x44, 0x21f);
            this.dataGridView1.Margin = new Padding(4, 5, 4, 5);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            style8.BackColor = Color.Lavender;
            style8.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style8.SelectionBackColor = Color.Thistle;
            style8.SelectionForeColor = Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = style8;
            this.dataGridView1.RowTemplate.Height = 0x20;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new Size(0x1fb, 0x7c);
            this.dataGridView1.TabIndex = 0x15;
            this.dataGridView1.TabStop = false;
            this.dataGridView1.Visible = false;
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Settype";
            this.dataGridViewTextBoxColumn1.HeaderText = "Settype";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.Mob_Type.DataPropertyName = "Mob_Type";
            this.Mob_Type.HeaderText = "Mob_Type";
            this.Mob_Type.Name = "Mob_Type";
            this.Mob_Type.ReadOnly = true;
            this.Accessories.DataPropertyName = "Accessories";
            this.Accessories.HeaderText = "Accessories";
            this.Accessories.Name = "Accessories";
            this.Accessories.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Ctm_ID";
            this.dataGridViewTextBoxColumn2.HeaderText = "Ctm_ID";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn2.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn2.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn2.Name = "iDDataGridViewTextBoxColumn2";
            this.iDDataGridViewTextBoxColumn2.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.regTimeDataGridViewTextBoxColumn1.DataPropertyName = "Reg_Time";
            this.regTimeDataGridViewTextBoxColumn1.HeaderText = "Reg_Time";
            this.regTimeDataGridViewTextBoxColumn1.Name = "regTimeDataGridViewTextBoxColumn1";
            this.regTimeDataGridViewTextBoxColumn1.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn1.DataPropertyName = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn1.HeaderText = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn1.Name = "regDateDataGridViewTextBoxColumn1";
            this.regDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.mobTypeDataGridViewTextBoxColumn1.DataPropertyName = "Mob_Type";
            this.mobTypeDataGridViewTextBoxColumn1.HeaderText = "Mob_Type";
            this.mobTypeDataGridViewTextBoxColumn1.Name = "mobTypeDataGridViewTextBoxColumn1";
            this.mobTypeDataGridViewTextBoxColumn1.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn1.DataPropertyName = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn1.HeaderText = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn1.Name = "brdSerialDataGridViewTextBoxColumn1";
            this.brdSerialDataGridViewTextBoxColumn1.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn2.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn2.HeaderText = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn2.Name = "accessoriesDataGridViewTextBoxColumn2";
            this.accessoriesDataGridViewTextBoxColumn2.ReadOnly = true;
            this.problemsDataGridViewTextBoxColumn1.DataPropertyName = "Problems";
            this.problemsDataGridViewTextBoxColumn1.HeaderText = "Problems";
            this.problemsDataGridViewTextBoxColumn1.Name = "problemsDataGridViewTextBoxColumn1";
            this.problemsDataGridViewTextBoxColumn1.ReadOnly = true;
            this.servicesDataGridViewTextBoxColumn1.DataPropertyName = "Services";
            this.servicesDataGridViewTextBoxColumn1.HeaderText = "Services";
            this.servicesDataGridViewTextBoxColumn1.Name = "servicesDataGridViewTextBoxColumn1";
            this.servicesDataGridViewTextBoxColumn1.ReadOnly = true;
            this.repairedDataGridViewCheckBoxColumn.DataPropertyName = "Repaired";
            this.repairedDataGridViewCheckBoxColumn.HeaderText = "Repaired";
            this.repairedDataGridViewCheckBoxColumn.Name = "repairedDataGridViewCheckBoxColumn";
            this.repairedDataGridViewCheckBoxColumn.ReadOnly = true;
            this.repairedDateDataGridViewTextBoxColumn1.DataPropertyName = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn1.HeaderText = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn1.Name = "repairedDateDataGridViewTextBoxColumn1";
            this.repairedDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.deliveredDataGridViewCheckBoxColumn.DataPropertyName = "Delivered";
            this.deliveredDataGridViewCheckBoxColumn.HeaderText = "Delivered";
            this.deliveredDataGridViewCheckBoxColumn.Name = "deliveredDataGridViewCheckBoxColumn";
            this.deliveredDataGridViewCheckBoxColumn.ReadOnly = true;
            this.deliveredDateDataGridViewTextBoxColumn1.DataPropertyName = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn1.HeaderText = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn1.Name = "deliveredDateDataGridViewTextBoxColumn1";
            this.deliveredDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.repairmanIDDataGridViewTextBoxColumn1.DataPropertyName = "Repairman_ID";
            this.repairmanIDDataGridViewTextBoxColumn1.HeaderText = "Repairman_ID";
            this.repairmanIDDataGridViewTextBoxColumn1.Name = "repairmanIDDataGridViewTextBoxColumn1";
            this.repairmanIDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.descriptionDataGridViewTextBoxColumn1.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn1.HeaderText = "Description";
            this.descriptionDataGridViewTextBoxColumn1.Name = "descriptionDataGridViewTextBoxColumn1";
            this.descriptionDataGridViewTextBoxColumn1.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn1.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn1.HeaderText = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn1.Name = "ctmFullNameDataGridViewTextBoxColumn1";
            this.ctmFullNameDataGridViewTextBoxColumn1.ReadOnly = true;
            this.repairCostDataGridViewTextBoxColumn.DataPropertyName = "Repair_Cost";
            this.repairCostDataGridViewTextBoxColumn.HeaderText = "Repair_Cost";
            this.repairCostDataGridViewTextBoxColumn.Name = "repairCostDataGridViewTextBoxColumn";
            this.repairCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCostDataGridViewTextBoxColumn.DataPropertyName = "Com_Cost";
            this.comCostDataGridViewTextBoxColumn.HeaderText = "Com_Cost";
            this.comCostDataGridViewTextBoxColumn.Name = "comCostDataGridViewTextBoxColumn";
            this.comCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.totalCostDataGridViewTextBoxColumn.DataPropertyName = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.HeaderText = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.Name = "totalCostDataGridViewTextBoxColumn";
            this.totalCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.comTSPriceDataGridViewTextBoxColumn.DataPropertyName = "ComTSPrice";
            this.comTSPriceDataGridViewTextBoxColumn.HeaderText = "ComTSPrice";
            this.comTSPriceDataGridViewTextBoxColumn.Name = "comTSPriceDataGridViewTextBoxColumn";
            this.comTSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.componentDataGridViewTextBoxColumn1.DataPropertyName = "Component";
            this.componentDataGridViewTextBoxColumn1.HeaderText = "Component";
            this.componentDataGridViewTextBoxColumn1.Name = "componentDataGridViewTextBoxColumn1";
            this.componentDataGridViewTextBoxColumn1.ReadOnly = true;
            this.place1DataGridViewTextBoxColumn.DataPropertyName = "Place_1";
            this.place1DataGridViewTextBoxColumn.HeaderText = "Place_1";
            this.place1DataGridViewTextBoxColumn.Name = "place1DataGridViewTextBoxColumn";
            this.place1DataGridViewTextBoxColumn.ReadOnly = true;
            this.bestankaramountDataGridViewTextBoxColumn.DataPropertyName = "Bestankaramount";
            this.bestankaramountDataGridViewTextBoxColumn.HeaderText = "Bestankaramount";
            this.bestankaramountDataGridViewTextBoxColumn.Name = "bestankaramountDataGridViewTextBoxColumn";
            this.bestankaramountDataGridViewTextBoxColumn.ReadOnly = true;
            this.settypeDataGridViewTextBoxColumn1.DataPropertyName = "Settype";
            this.settypeDataGridViewTextBoxColumn1.HeaderText = "Settype";
            this.settypeDataGridViewTextBoxColumn1.Name = "settypeDataGridViewTextBoxColumn1";
            this.settypeDataGridViewTextBoxColumn1.ReadOnly = true;
            this.barcodeDataGridViewTextBoxColumn.DataPropertyName = "Barcode";
            this.barcodeDataGridViewTextBoxColumn.HeaderText = "Barcode";
            this.barcodeDataGridViewTextBoxColumn.Name = "barcodeDataGridViewTextBoxColumn";
            this.barcodeDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicecostDataGridViewTextBoxColumn.DataPropertyName = "Servicecost";
            this.servicecostDataGridViewTextBoxColumn.HeaderText = "Servicecost";
            this.servicecostDataGridViewTextBoxColumn.Name = "servicecostDataGridViewTextBoxColumn";
            this.servicecostDataGridViewTextBoxColumn.ReadOnly = true;
            this.rCcostDataGridViewTextBoxColumn.DataPropertyName = "RCcost";
            this.rCcostDataGridViewTextBoxColumn.HeaderText = "RCcost";
            this.rCcostDataGridViewTextBoxColumn.Name = "rCcostDataGridViewTextBoxColumn";
            this.rCcostDataGridViewTextBoxColumn.ReadOnly = true;
            this.nashodDataGridViewCheckBoxColumn.DataPropertyName = "Nashod";
            this.nashodDataGridViewCheckBoxColumn.HeaderText = "Nashod";
            this.nashodDataGridViewCheckBoxColumn.Name = "nashodDataGridViewCheckBoxColumn";
            this.nashodDataGridViewCheckBoxColumn.ReadOnly = true;
            this.mandehDataGridViewTextBoxColumn.DataPropertyName = "Mandeh";
            this.mandehDataGridViewTextBoxColumn.HeaderText = "Mandeh";
            this.mandehDataGridViewTextBoxColumn.Name = "mandehDataGridViewTextBoxColumn";
            this.mandehDataGridViewTextBoxColumn.ReadOnly = true;
            this.takhfifDataGridViewTextBoxColumn.DataPropertyName = "Takhfif";
            this.takhfifDataGridViewTextBoxColumn.HeaderText = "Takhfif";
            this.takhfifDataGridViewTextBoxColumn.Name = "takhfifDataGridViewTextBoxColumn";
            this.takhfifDataGridViewTextBoxColumn.ReadOnly = true;
            this.maxsoodcomDataGridViewTextBoxColumn.DataPropertyName = "Maxsoodcom";
            this.maxsoodcomDataGridViewTextBoxColumn.HeaderText = "Maxsoodcom";
            this.maxsoodcomDataGridViewTextBoxColumn.Name = "maxsoodcomDataGridViewTextBoxColumn";
            this.maxsoodcomDataGridViewTextBoxColumn.ReadOnly = true;
            this.orderbackDataGridViewCheckBoxColumn.DataPropertyName = "Orderback";
            this.orderbackDataGridViewCheckBoxColumn.HeaderText = "Orderback";
            this.orderbackDataGridViewCheckBoxColumn.Name = "orderbackDataGridViewCheckBoxColumn";
            this.orderbackDataGridViewCheckBoxColumn.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.codebestankarDataGridViewTextBoxColumn.DataPropertyName = "codebestankar";
            this.codebestankarDataGridViewTextBoxColumn.HeaderText = "codebestankar";
            this.codebestankarDataGridViewTextBoxColumn.Name = "codebestankarDataGridViewTextBoxColumn";
            this.codebestankarDataGridViewTextBoxColumn.ReadOnly = true;
            this.txt123DataGridViewTextBoxColumn.DataPropertyName = "txt_123";
            this.txt123DataGridViewTextBoxColumn.HeaderText = "txt_123";
            this.txt123DataGridViewTextBoxColumn.Name = "txt123DataGridViewTextBoxColumn";
            this.txt123DataGridViewTextBoxColumn.ReadOnly = true;
            this.txt124DataGridViewTextBoxColumn.DataPropertyName = "txt_124";
            this.txt124DataGridViewTextBoxColumn.HeaderText = "txt_124";
            this.txt124DataGridViewTextBoxColumn.Name = "txt124DataGridViewTextBoxColumn";
            this.txt124DataGridViewTextBoxColumn.ReadOnly = true;
            this.num11DataGridViewTextBoxColumn.DataPropertyName = "num_11";
            this.num11DataGridViewTextBoxColumn.HeaderText = "num_11";
            this.num11DataGridViewTextBoxColumn.Name = "num11DataGridViewTextBoxColumn";
            this.num11DataGridViewTextBoxColumn.ReadOnly = true;
            this.num12DataGridViewTextBoxColumn.DataPropertyName = "num_12";
            this.num12DataGridViewTextBoxColumn.HeaderText = "num_12";
            this.num12DataGridViewTextBoxColumn.Name = "num12DataGridViewTextBoxColumn";
            this.num12DataGridViewTextBoxColumn.ReadOnly = true;
            this.chk11DataGridViewCheckBoxColumn.DataPropertyName = "chk_11";
            this.chk11DataGridViewCheckBoxColumn.HeaderText = "chk_11";
            this.chk11DataGridViewCheckBoxColumn.Name = "chk11DataGridViewCheckBoxColumn";
            this.chk11DataGridViewCheckBoxColumn.ReadOnly = true;
            this.bindingSource_2.DataMember = "Orders";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.dgv_Kala.AllowUserToAddRows = false;
            this.dgv_Kala.AllowUserToResizeColumns = false;
            this.dgv_Kala.AllowUserToResizeRows = false;
            this.dgv_Kala.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Kala.BackgroundColor = Color.Lavender;
            style9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style9.BackColor = Color.PapayaWhip;
            style9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style9.ForeColor = SystemColors.WindowText;
            style9.Padding = new Padding(0, 4, 0, 4);
            style9.SelectionBackColor = SystemColors.Highlight;
            style9.SelectionForeColor = SystemColors.HighlightText;
            style9.WrapMode = DataGridViewTriState.True;
            this.dgv_Kala.ColumnHeadersDefaultCellStyle = style9;
            this.dgv_Kala.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Kala.Columns.AddRange(new DataGridViewColumn[] { this.Column1, this.Column2 });
            this.dgv_Kala.Cursor = Cursors.Default;
            this.dgv_Kala.EnableHeadersVisualStyles = false;
            this.dgv_Kala.Location = new Point(4, 0x3e);
            this.dgv_Kala.Margin = new Padding(4, 5, 4, 5);
            this.dgv_Kala.MultiSelect = false;
            this.dgv_Kala.Name = "dgv_Kala";
            this.dgv_Kala.RowHeadersVisible = false;
            style10.BackColor = Color.Lavender;
            style10.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style10.SelectionBackColor = Color.Thistle;
            style10.SelectionForeColor = Color.Black;
            this.dgv_Kala.RowsDefaultCellStyle = style10;
            this.dgv_Kala.RowTemplate.Height = 0x20;
            this.dgv_Kala.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Kala.Size = new Size(0x2a5, 0x18f);
            this.dgv_Kala.TabIndex = 30;
            this.Column1.HeaderText = "متعلقات";
            this.Column1.Name = "Column1";
            this.Column1.Width = 400;
            this.Column2.HeaderText = "تعداد موجود در تعمیرگاه";
            this.Column2.Name = "Column2";
            this.Column2.Width = 250;
            this.cmb_Model.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0xf9, 0x18);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0x112, 0x1d);
            this.cmb_Model.TabIndex = 0x1f;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x20f, 0x1b);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x97, 0x19);
            this.label9.TabIndex = 0x20;
            this.label9.Text = "فیلتر بر اساس گروه دستگاه:";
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
            this.accessoryinfoTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(9f, 20f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2ae, 0x1d5);
            base.Controls.Add(this.cmb_Model);
            base.Controls.Add(this.label9);
            base.Controls.Add(this.dgv_Kala);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.dgv_accessory);
            base.Controls.Add(this.btn_mohasebe);
            base.Controls.Add(this.dgv_TotalOrder);
            this.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Margin = new Padding(4, 5, 4, 5);
            base.Name = "Frm_AccessoryReport";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش لوازم همراه موجود در تعمیرگاه";
            base.Load += new EventHandler(this.Frm_AccessoryReport_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_AccessoryReport_KeyDown);
            ((ISupportInitialize) this.dgv_TotalOrder).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_mohasebe.EndInit();
            ((ISupportInitialize) this.dgv_accessory).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.dgv_Kala).EndInit();
            base.ResumeLayout(false);
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                new PersianCalendar();
                this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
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
            try
            {
                this.bindingSource_2.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And Delivered = 0 ", new object[0]);
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + " --جستجو انجام نشد");
                return;
            }
            string text = "";
            for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
            {
                if (this.dataGridView1.RowCount > 0)
                {
                    string str2 = this.dataGridView1.Rows[i].Cells[3].Value.ToString();
                    if ((str2 != "") | (str2 != null))
                    {
                        text = text + str2;
                    }
                }
            }
            try
            {
                for (int j = 0; j < this.dgv_accessory.Rows.Count; j++)
                {
                    if (this.dgv_accessory.RowCount > 0)
                    {
                        string pattern = "-" + this.dgv_accessory.Rows[j].Cells[1].Value.ToString() + "-";
                        int num3 = counting.CountStringOccurrences(text, pattern);
                        pattern = pattern.Replace("-", string.Empty).Trim();
                        this.dgv_Kala.Rows.Add();
                        this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[0].Value = pattern;
                        this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[1].Value = num3.ToString();
                    }
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message);
            }
        }

        public static class counting
        {
            public static int CountStringOccurrences(string text, string pattern)
            {
                int num = 0;
                int startIndex = 0;
                while ((startIndex = text.IndexOf(pattern, startIndex)) != -1)
                {
                    startIndex += pattern.Length;
                    num++;
                }
                return num;
            }
        }
    }
}

