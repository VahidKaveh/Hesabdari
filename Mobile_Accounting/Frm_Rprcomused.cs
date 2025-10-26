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
    using System.Drawing;
    using System.Globalization;
    using System.Threading;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Rprcomused : Form
    {
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private Class2 class2_0;
        private ComboBox cmb_Rprman;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComCountf;
        private DataGridViewTextBoxColumn ComIDf;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComNamef;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private StiReportDataSource componentBindingSource;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private DataGridView dgv_Com;
        private DataGridView dgv_SalesCom;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox grpbox_UsedCom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn idcomDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn idorderDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idrprmanDataGridViewTextBoxColumn;
        private int int_0;
        private int int_1;
        private Label label5;
        private Label label7;
        private Label lbl_Count;
        private Label lbl_makhfi1;
        private Label lbl_Number;
        private Label lbl_Wait;
        private MonitorTableAdapter monitorTableAdapter_0;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn quantity1DataGridViewTextBoxColumn;
        private RadButton radButton2;
        private DataGridViewTextBoxColumn radiff;
        private StiReport stiReport_0;
        private string string_0;
        private DataGridViewTextBoxColumn sumpriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox txt_Component;
        private DateTimeSelector txt_Date;

        public Frm_Rprcomused()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_Rprcomused_MouseWheel);
        }

        private void cmb_Rprman_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.lbl_makhfi1.Visible = true;
            this.lbl_Wait.Visible = true;
            this.Refresh();
            this.Cursor = Cursors.WaitCursor;
            Thread.Sleep(0x3e8);
            try
            {
                this.int_0 = System.Convert.ToInt32(this.cmb_Rprman.Text.Remove(this.cmb_Rprman.Text.IndexOf('-')));
                if (this.dgv_SalesCom.RowCount > 0)
                {
                    this.dgv_SalesCom.Rows.Clear();
                    this.dgv_SalesCom.Refresh();
                }
                if (this.dgv_Com.RowCount > 0)
                {
                    for (int i = 0; i < this.dgv_Com.Rows.Count; i++)
                    {
                        this.int_1 = System.Convert.ToInt32(this.dgv_Com.Rows[i].Cells[1].Value);
                        this.string_0 = this.dgv_Com.Rows[i].Cells[2].Value.ToString();
                        this.bindingSource_1.Filter = string.Format(string.Concat(new object[] { "Convert(id_rprman, 'System.String') LIKE '", this.int_0, "' And Convert(id_com, 'System.String') LIKE '", this.int_1, "' " }), new object[0]);
                        if (this.dataGridView1.RowCount > 0)
                        {
                            int num2 = 0;
                            for (int j = 0; j < this.dataGridView1.Rows.Count; j++)
                            {
                                num2 += System.Convert.ToInt32(this.dataGridView1.Rows[j].Cells[4].Value);
                            }
                            this.dgv_SalesCom.Rows.Add();
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = this.int_1;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = this.string_0;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = num2;
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-پردازش انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.lbl_Wait.Visible = false;
            this.lbl_makhfi1.Visible = false;
            this.Cursor = Cursors.Arrow;
            this.Refresh();
        }

        private void dgv_Com_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_Com_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا قطعه/کالای مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    index = this.dgv_Com.SelectedRows[0].Index;
                    try
                    {
                        string str = this.dgv_Com.CurrentRow.Cells[5].Value.ToString().Replace(",", string.Empty).Trim();
                        string str2 = this.dgv_Com.CurrentRow.Cells[6].Value.ToString().Replace(",", string.Empty).Trim();
                        object obj2 = this.dgv_Com.CurrentRow.Cells[1].Value;
                        object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        object obj4 = this.dgv_Com.CurrentRow.Cells[3].Value;
                        object obj5 = this.dgv_Com.CurrentRow.Cells[4].Value;
                        object obj6 = this.dgv_Com.CurrentRow.Cells[7].Value;
                        int num2 = 0;
                        try
                        {
                            num2 = int.Parse(this.class2_0.method_5("SELECT Number1 FROM Component where id= N'" + obj2 + "'"));
                        }
                        catch
                        {
                            num2 = 0;
                        }
                        Frm_EditComponent component2 = new Frm_EditComponent {
                            DataComID = obj2.ToString(),
                            DataComName = obj3.ToString(),
                            DataComCount = obj4.ToString(),
                            DataShop = obj5.ToString(),
                            String_0 = str.ToString(),
                            String_1 = str2.ToString(),
                            DataDate = obj6.ToString(),
                            DataMakhfiC = obj4.ToString(),
                            DataMakhfiP = str.ToString(),
                            Datasarfasl = num2
                        };
                        component2.ShowDialog();
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Com.RowCount);
                        }
                        catch
                        {
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
            try
            {
                this.dgv_Com.Rows[index].Cells[1].Selected = true;
            }
            catch
            {
            }
        }

        private void dgv_Com_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_Com_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Com_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Com.Focus();
            }
        }

        private void dgv_SalesCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                this.dgv_SalesCom.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void dgv_SalesCom_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                if (this.dgv_SalesCom.RowCount > 0)
                {
                    this.dgv_SalesCom.FirstDisplayedScrollingRowIndex = this.dgv_SalesCom.RowCount - 1;
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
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

        private void Frm_Rprcomused_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Rprcomused_Load(object sender, EventArgs e)
        {
            this.monitorTableAdapter_0.Fill(this.databaseDataSet_0.Monitor);
            this.monitorTableAdapter_0.Fill(this.databaseDataSet_0.Monitor);
            try
            {
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Com.RowCount);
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
                this.txt_Date.Text = str3;
                this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_Rprman);
            }
            catch
            {
            }
        }

        private void Frm_Rprcomused_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Com.Focus();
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
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Rprcomused));
            DataGridViewCellStyle style10 = new DataGridViewCellStyle();
            DataGridViewCellStyle style11 = new DataGridViewCellStyle();
            DataGridViewCellStyle style12 = new DataGridViewCellStyle();
            DataGridViewCellStyle style13 = new DataGridViewCellStyle();
            DataGridViewCellStyle style14 = new DataGridViewCellStyle();
            DataGridViewCellStyle style15 = new DataGridViewCellStyle();
            DataGridViewCellStyle style16 = new DataGridViewCellStyle();
            DataGridViewCellStyle style17 = new DataGridViewCellStyle();
            this.dgv_Com = new DataGridView();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.groupBox1 = new GroupBox();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_Date = new DateTimeSelector();
            this.stiReport_0 = new StiReport();
            this.componentBindingSource = new StiReportDataSource("componentBindingSource", this.bindingSource_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.radButton2 = new RadButton();
            this.groupBox2 = new GroupBox();
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idcomDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idorderDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.quantity1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.sumpriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idrprmanDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.cmb_Rprman = new ComboBox();
            this.label7 = new Label();
            this.dgv_SalesCom = new DataGridView();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.monitorTableAdapter_0 = new MonitorTableAdapter();
            this.grpbox_UsedCom = new GroupBox();
            this.lbl_makhfi1 = new Label();
            this.lbl_Wait = new Label();
            this.radiff = new DataGridViewTextBoxColumn();
            this.ComIDf = new DataGridViewTextBoxColumn();
            this.ComNamef = new DataGridViewTextBoxColumn();
            this.ComCountf = new DataGridViewTextBoxColumn();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox1.SuspendLayout();
            this.radButton2.BeginInit();
            this.groupBox2.SuspendLayout();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.dgv_SalesCom).BeginInit();
            this.grpbox_UsedCom.SuspendLayout();
            base.SuspendLayout();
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
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.Barcode, this.iDDataGridViewTextBoxColumn, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(7, 0x38);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style2;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(560, 0x42);
            this.dgv_Com.TabIndex = 3;
            this.dgv_Com.Visible = false;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.dgv_Com_CellClick);
            this.dgv_Com.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_Com_CellDoubleClick);
            this.dgv_Com.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Com_CellFormatting);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.Barcode.Width = 140;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد قطعه/کالا";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comNameDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 200;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comCountDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.Width = 60;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comShopDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.Width = 110;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPPriceDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.comPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceDataGridViewTextBoxColumn.Width = 110;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comSPriceDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.Width = 110;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPDateDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "تاریخ خرید";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn.Width = 110;
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Component.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x120, 0x16);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.ReadOnly = true;
            this.txt_Component.Size = new Size(0x115, 0x1d);
            this.txt_Component.TabIndex = 1;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.Visible = false;
            this.txt_Component.TextChanged += new EventHandler(this.pylglfagDq);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x1f, 0x16);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0xfb, 0x1c);
            this.label5.TabIndex = 4;
            this.label5.Text = "در این قسمت می توانید قطعه یا کالای مورد نظر خود را بر اساس نام، کد و یا بارکد کالا جستجو نمایید.";
            this.label5.Visible = false;
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.dgv_Com);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 0x202);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x23d, 0x80);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Visible = false;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(7, 0x1a);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x4c, 0x11);
            this.lbl_Number.TabIndex = 11;
            this.lbl_Number.Text = "0";
            this.lbl_Number.Visible = false;
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Location = new Point(0x55, 0x1b);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 10;
            this.lbl_Count.Text = "تعداد:";
            this.lbl_Count.Visible = false;
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(-134, 0x15);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(120, 0x1d);
            this.txt_Date.TabIndex = 0x39;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Date.Visible = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.componentBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "4e7f4ec505ed4e798ec63159ed940bf7";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.componentBindingSource.Item = this.bindingSource_0;
            this.componentBindingSource.Name = "componentBindingSource";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Enabled = false;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x1b4, 0x3d9);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x95, 0x1f);
            this.radButton2.TabIndex = 12;
            this.radButton2.Text = "ثبت خرید جدید این قطعه";
            this.radButton2.Visible = false;
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(5, 0x284);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x23d, 70);
            this.groupBox2.TabIndex = 0x3a;
            this.groupBox2.TabStop = false;
            this.groupBox2.Visible = false;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToResizeColumns = false;
            this.dataGridView1.AllowUserToResizeRows = false;
            this.dataGridView1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = Color.Lavender;
            style10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style10.BackColor = Color.PapayaWhip;
            style10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style10.ForeColor = SystemColors.WindowText;
            style10.Padding = new Padding(0, 4, 0, 4);
            style10.SelectionBackColor = SystemColors.Highlight;
            style10.SelectionForeColor = SystemColors.HighlightText;
            style10.WrapMode = DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = style10;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.namemodelDataGridViewTextBoxColumn, this.idcomDataGridViewTextBoxColumn, this.idorderDataGridViewTextBoxColumn, this.quantity1DataGridViewTextBoxColumn, this.priceDataGridViewTextBoxColumn, this.sumpriceDataGridViewTextBoxColumn, this.idrprmanDataGridViewTextBoxColumn });
            this.dataGridView1.Cursor = Cursors.Default;
            this.dataGridView1.DataSource = this.bindingSource_1;
            this.dataGridView1.EnableHeadersVisualStyles = false;
            this.dataGridView1.Location = new Point(7, 0x10);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            style11.BackColor = Color.Lavender;
            style11.Font = new Font("Tahoma", 9.25f);
            style11.SelectionBackColor = Color.Thistle;
            style11.SelectionForeColor = Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = style11;
            this.dataGridView1.RowTemplate.Height = 0x20;
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new Size(560, 0x30);
            this.dataGridView1.TabIndex = 3;
            this.dataGridView1.Visible = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.idcomDataGridViewTextBoxColumn.DataPropertyName = "id_com";
            this.idcomDataGridViewTextBoxColumn.HeaderText = "id_com";
            this.idcomDataGridViewTextBoxColumn.Name = "idcomDataGridViewTextBoxColumn";
            this.idcomDataGridViewTextBoxColumn.ReadOnly = true;
            this.idorderDataGridViewTextBoxColumn.DataPropertyName = "id_order";
            this.idorderDataGridViewTextBoxColumn.HeaderText = "id_order";
            this.idorderDataGridViewTextBoxColumn.Name = "idorderDataGridViewTextBoxColumn";
            this.idorderDataGridViewTextBoxColumn.ReadOnly = true;
            this.quantity1DataGridViewTextBoxColumn.DataPropertyName = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.HeaderText = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.Name = "quantity1DataGridViewTextBoxColumn";
            this.quantity1DataGridViewTextBoxColumn.ReadOnly = true;
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "price";
            this.priceDataGridViewTextBoxColumn.HeaderText = "price";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            this.priceDataGridViewTextBoxColumn.ReadOnly = true;
            this.sumpriceDataGridViewTextBoxColumn.DataPropertyName = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.HeaderText = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.Name = "sumpriceDataGridViewTextBoxColumn";
            this.sumpriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.idrprmanDataGridViewTextBoxColumn.DataPropertyName = "id_rprman";
            this.idrprmanDataGridViewTextBoxColumn.HeaderText = "id_rprman";
            this.idrprmanDataGridViewTextBoxColumn.Name = "idrprmanDataGridViewTextBoxColumn";
            this.idrprmanDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Monitor";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(0xf8, 0x12);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0xe7, 0x1d);
            this.cmb_Rprman.TabIndex = 0x37;
            this.cmb_Rprman.SelectedIndexChanged += new EventHandler(this.cmb_Rprman_SelectedIndexChanged);
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x1e3, 0x15);
            this.label7.Name = "label7";
            this.label7.Size = new Size(90, 0x15);
            this.label7.TabIndex = 0x38;
            this.label7.Text = "انتخاب تعمیرکار:";
            this.dgv_SalesCom.AllowUserToAddRows = false;
            this.dgv_SalesCom.AllowUserToDeleteRows = false;
            this.dgv_SalesCom.AllowUserToResizeColumns = false;
            this.dgv_SalesCom.AllowUserToResizeRows = false;
            this.dgv_SalesCom.BackgroundColor = Color.Lavender;
            style12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style12.BackColor = Color.PapayaWhip;
            style12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style12.ForeColor = SystemColors.WindowText;
            style12.Padding = new Padding(0, 4, 0, 4);
            style12.SelectionBackColor = SystemColors.Highlight;
            style12.SelectionForeColor = SystemColors.HighlightText;
            style12.WrapMode = DataGridViewTriState.True;
            this.dgv_SalesCom.ColumnHeadersDefaultCellStyle = style12;
            this.dgv_SalesCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_SalesCom.Columns.AddRange(new DataGridViewColumn[] { this.radiff, this.ComIDf, this.ComNamef, this.ComCountf });
            this.dgv_SalesCom.Cursor = Cursors.Default;
            this.dgv_SalesCom.EnableHeadersVisualStyles = false;
            this.dgv_SalesCom.Location = new Point(6, 0x10);
            this.dgv_SalesCom.Name = "dgv_SalesCom";
            this.dgv_SalesCom.ReadOnly = true;
            this.dgv_SalesCom.RowHeadersVisible = false;
            this.dgv_SalesCom.RowHeadersWidth = 20;
            style13.BackColor = Color.Lavender;
            style13.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style13.SelectionBackColor = Color.Thistle;
            style13.SelectionForeColor = Color.Black;
            this.dgv_SalesCom.RowsDefaultCellStyle = style13;
            this.dgv_SalesCom.RowTemplate.Height = 0x20;
            this.dgv_SalesCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_SalesCom.Size = new Size(0x22b, 0x1b3);
            this.dgv_SalesCom.TabIndex = 0x4d;
            this.dgv_SalesCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_SalesCom_CellFormatting);
            this.dgv_SalesCom.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgv_SalesCom_RowsAdded);
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.monitorTableAdapter_0.ClearBeforeFill = true;
            this.grpbox_UsedCom.Controls.Add(this.dgv_SalesCom);
            this.grpbox_UsedCom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_UsedCom.Location = new Point(8, 0x33);
            this.grpbox_UsedCom.Name = "grpbox_UsedCom";
            this.grpbox_UsedCom.Size = new Size(0x237, 0x1c9);
            this.grpbox_UsedCom.TabIndex = 0x4e;
            this.grpbox_UsedCom.TabStop = false;
            this.lbl_makhfi1.BackColor = Color.GhostWhite;
            this.lbl_makhfi1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_makhfi1.ForeColor = Color.Red;
            this.lbl_makhfi1.Location = new Point(0xec, 0xd6);
            this.lbl_makhfi1.Name = "lbl_makhfi1";
            this.lbl_makhfi1.Size = new Size(0x6f, 0x1a);
            this.lbl_makhfi1.TabIndex = 80;
            this.lbl_makhfi1.Text = "لطفا منتظر بمانید";
            this.lbl_makhfi1.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_makhfi1.Visible = false;
            this.lbl_Wait.BackColor = Color.GhostWhite;
            this.lbl_Wait.Font = new Font("B Mitra", 15f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Wait.ForeColor = Color.MediumBlue;
            this.lbl_Wait.Location = new Point(0x79, 0xcf);
            this.lbl_Wait.Name = "lbl_Wait";
            this.lbl_Wait.Size = new Size(340, 0x69);
            this.lbl_Wait.TabIndex = 0x4f;
            this.lbl_Wait.Text = "انجام محاسبه...";
            this.lbl_Wait.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_Wait.Visible = false;
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.radiff.DefaultCellStyle = style14;
            this.radiff.HeaderText = "ردیف";
            this.radiff.Name = "radiff";
            this.radiff.ReadOnly = true;
            this.radiff.Width = 40;
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComIDf.DefaultCellStyle = style15;
            this.ComIDf.HeaderText = "کد قطعه";
            this.ComIDf.Name = "ComIDf";
            this.ComIDf.ReadOnly = true;
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComNamef.DefaultCellStyle = style16;
            this.ComNamef.HeaderText = "نام قطعه";
            this.ComNamef.Name = "ComNamef";
            this.ComNamef.ReadOnly = true;
            this.ComNamef.Width = 280;
            style17.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCountf.DefaultCellStyle = style17;
            this.ComCountf.HeaderText = "تعداد مصرفی";
            this.ComCountf.Name = "ComCountf";
            this.ComCountf.ReadOnly = true;
            this.ComCountf.Width = 110;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x246, 0x207);
            base.Controls.Add(this.lbl_makhfi1);
            base.Controls.Add(this.lbl_Wait);
            base.Controls.Add(this.grpbox_UsedCom);
            base.Controls.Add(this.cmb_Rprman);
            base.Controls.Add(this.label7);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.radButton2);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Rprcomused";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش قطعات مصرفی توسط تعمیرکار";
            base.Load += new EventHandler(this.Frm_Rprcomused_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Rprcomused_KeyDown);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.radButton2.EndInit();
            this.groupBox2.ResumeLayout(false);
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.dgv_SalesCom).EndInit();
            this.grpbox_UsedCom.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
        }

        private void method_1(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از قطعات/کالاها را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    try
                    {
                        this.class2_0.method_1("DELETE FROM Component where ID=" + System.Convert.ToString(this.dgv_Com.CurrentRow.Cells[1].Value) + " ");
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
                        string str6 = "حذف قطعه/کالا از انبار-" + this.dgv_Com.CurrentRow.Cells[2].Value;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Com.RowCount);
                        }
                        catch
                        {
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void method_2(object sender, EventArgs e)
        {
            base.Close();
        }

        private void method_3(object sender, EventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا قطعه/کالای مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    index = this.dgv_Com.SelectedRows[0].Index;
                    try
                    {
                        object obj2 = this.dgv_Com.CurrentRow.Cells[1].Value;
                        object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        object obj4 = this.dgv_Com.CurrentRow.Cells[0].Value;
                        object obj5 = this.dgv_Com.CurrentRow.Cells[3].Value;
                        int num2 = 0;
                        try
                        {
                            num2 = int.Parse(this.class2_0.method_5("SELECT Number1 FROM Component where id= N'" + obj2 + "'"));
                        }
                        catch
                        {
                            num2 = 0;
                        }
                        Frm_NewComponent component2 = new Frm_NewComponent {
                            DataComID = obj2.ToString(),
                            DataComName = obj3.ToString(),
                            DataBarcodecom = obj4.ToString(),
                            DataComCount = (int) obj5,
                            Datasarfasl = num2
                        };
                        component2.ShowDialog();
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Com.RowCount);
                        }
                        catch
                        {
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    }
                }
                try
                {
                    this.dgv_Com.Rows[index].Cells[1].Selected = true;
                }
                catch
                {
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void method_4(object sender, EventArgs e)
        {
        }

        private void method_5(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_0.Dispose();
                string str = "گزارش قطعات موجود در تاریخ " + this.txt_Date.Text;
                this.stiReport_0.Load(Application.StartupPath + @"\ComReport.mrt");
                (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = str;
                this.stiReport_0.RegData(this.databaseDataSet_0.Component);
                this.stiReport_0.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void pylglfagDq(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Com.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }
    }
}

