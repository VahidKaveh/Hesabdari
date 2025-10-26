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
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SearchCtm : Form
    {
        private RadButton _btn_gozaresh;
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private Class2 class2_0;
        private StiReportDataSource customersBindingSource;
        private StiReportDataSource customersBindingSource_1;
        private StiReportDataSource customersTableAdapter;
        private CustomersTableAdapter customersTableAdapter_0;
        private StiReportDataSource customersTableAdapter_1;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private DataGridView dgv_Ctm;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lbl_Count;
        private Label lbl_Number;
        private DataGridViewTextBoxColumn lNameDataGridViewTextBoxColumn;
        private StiReport stiReport_0;
        private DataGridViewTextBoxColumn Text1;
        private DataGridViewCheckBoxColumn Tick1;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox txt_CtmID;
        private System.Windows.Forms.TextBox txt_CtmName;
        private System.Windows.Forms.TextBox txt_CtmPhone;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_LName;

        public Frm_SearchCtm()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchCtm_MouseWheel);
        }

        private void _btn_gozaresh_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_0.Dispose();
                this.stiReport_0.Load(Application.StartupPath + @"\CtmReport.mrt");
                (this.stiReport_0.GetComponentByName("Text5") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                this.stiReport_0.RegData(this.databaseDataSet_0.Customers);
                this.stiReport_0.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_Ctm.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا مشتری مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (this.dgv_Ctm.CurrentRow.Cells[0].Value.ToString() == "1")
            {
                MessageBox.Show("مشتری پیش فرض برنامه قابل حذف نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (MessageBox.Show("آیا برای حذف این مشتری مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                try
                {
                    this.class2_0.method_1("DELETE FROM Customers where ID=" + System.Convert.ToString(this.dgv_Ctm.CurrentRow.Cells[0].Value) + " ");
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
                    string str6 = string.Concat(new object[] { "حذف مشتری-", this.dgv_Ctm.CurrentRow.Cells[2].Value, " ", this.dgv_Ctm.CurrentRow.Cells[3].Value, "-", this.dgv_Ctm.CurrentRow.Cells[4].Value });
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                    this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
                    try
                    {
                        this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_CtmName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And TPhone LIKE '%" + this.txt_CtmPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' ", new object[0]);
                        this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    }
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Ctm.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا مشتری مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else
            {
                index = this.dgv_Ctm.SelectedRows[0].Index;
                try
                {
                    if (this.dgv_Ctm.CurrentRow.Cells[0].Value.ToString() == "1")
                    {
                        MessageBox.Show("این مشتری قابل ویرایش نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        object obj2 = this.dgv_Ctm.CurrentRow.Cells[0].Value;
                        object obj3 = this.dgv_Ctm.CurrentRow.Cells[1].Value;
                        object obj4 = this.dgv_Ctm.CurrentRow.Cells[2].Value;
                        object obj5 = this.dgv_Ctm.CurrentRow.Cells[3].Value;
                        object obj6 = this.dgv_Ctm.CurrentRow.Cells[4].Value;
                        object obj7 = this.dgv_Ctm.CurrentRow.Cells[5].Value;
                        object obj8 = this.dgv_Ctm.CurrentRow.Cells[6].Value;
                        Frm_EditCtm ctm2 = new Frm_EditCtm {
                            String_0 = obj2.ToString(),
                            String_1 = obj4.ToString(),
                            String_2 = obj5.ToString(),
                            String_3 = obj6.ToString(),
                            DataAddress = obj7.ToString(),
                            DataCtmsex = obj3.ToString(),
                            Datablacklist1 = obj8.ToString()
                        };
                        ctm2.ShowDialog();
                        this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_CtmName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And TPhone LIKE '%" + this.txt_CtmPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' ", new object[0]);
                            this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                        try
                        {
                            this.dgv_Ctm.Rows[index].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void dgv_Ctm_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Ctm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Ctm.Focus();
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

        private void Frm_SearchCtm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchCtm_Load(object sender, EventArgs e)
        {
            this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
            this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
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
        }

        private void Frm_SearchCtm_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void Frm_SearchCtm_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Ctm.Focus();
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchCtm));
            this.label1 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label5 = new Label();
            this.txt_LName = new System.Windows.Forms.TextBox();
            this.label2 = new Label();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_CtmPhone = new System.Windows.Forms.TextBox();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.dgv_Ctm = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Text1 = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.lNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Tick1 = new DataGridViewCheckBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.groupBox2 = new GroupBox();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this._btn_gozaresh = new RadButton();
            this.stiReport_0 = new StiReport();
            this.customersBindingSource = new StiReportDataSource("customersBindingSource", this.bindingSource_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.customersTableAdapter = new StiReportDataSource("customersTableAdapter", this.customersTableAdapter_0);
            this.customersBindingSource_1 = new StiReportDataSource("customersBindingSource", this.bindingSource_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.customersTableAdapter_1 = new StiReportDataSource("customersTableAdapter", this.customersTableAdapter_0);
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this._btn_gozaresh.BeginInit();
            base.SuspendLayout();
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Location = new Point(0x22b, 60);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x1c, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام:";
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label3.Location = new Point(0x148, 0x18);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x23, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "تلفن:";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Location = new Point(0x22b, 0x18);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x3f, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "کد مشتری:";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_LName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.txt_CtmPhone);
            this.groupBox1.Controls.Add(this.txt_CtmName);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x277, 0x62);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "جستجو";
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x17, 0x18);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(120, 0x1d);
            this.txt_Date.TabIndex = 0x38;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Date.Visible = false;
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x95, 0x19);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x27, 0x15);
            this.label5.TabIndex = 0x37;
            this.label5.Text = "تاریخ:";
            this.label5.Visible = false;
            this.txt_LName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_LName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_LName.Location = new Point(0xc3, 0x3b);
            this.txt_LName.Name = "txt_LName";
            this.txt_LName.Size = new Size(0x7f, 0x1d);
            this.txt_LName.TabIndex = 4;
            this.txt_LName.TextChanged += new EventHandler(this.txt_LName_TextChanged);
            this.txt_LName.Enter += new EventHandler(this.txt_LName_Enter);
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Location = new Point(0x148, 0x3e);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x4a, 0x15);
            this.label2.TabIndex = 10;
            this.label2.Text = "نام خانوادگی:";
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(60, 0x3f);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x4c, 0x11);
            this.lbl_Number.TabIndex = 9;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0x8a, 0x40);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 8;
            this.lbl_Count.Text = "تعداد:";
            this.txt_CtmPhone.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmPhone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmPhone.Location = new Point(0xc2, 0x15);
            this.txt_CtmPhone.Name = "txt_CtmPhone";
            this.txt_CtmPhone.RightToLeft = RightToLeft.No;
            this.txt_CtmPhone.Size = new Size(0x80, 0x1d);
            this.txt_CtmPhone.TabIndex = 2;
            this.txt_CtmPhone.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmPhone.TextChanged += new EventHandler(this.txt_CtmPhone_TextChanged);
            this.txt_CtmPhone.Enter += new EventHandler(this.txt_CtmPhone_Enter);
            this.txt_CtmPhone.KeyPress += new KeyPressEventHandler(this.txt_CtmID_KeyPress);
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x1a8, 0x39);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0x7d, 0x1d);
            this.txt_CtmName.TabIndex = 3;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.txt_CtmID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(0x1a8, 0x15);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.RightToLeft = RightToLeft.No;
            this.txt_CtmID.Size = new Size(0x7d, 0x1d);
            this.txt_CtmID.TabIndex = 1;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmID.TextChanged += new EventHandler(this.txt_CtmID_TextChanged);
            this.txt_CtmID.Enter += new EventHandler(this.txt_CtmID_Enter);
            this.txt_CtmID.KeyPress += new KeyPressEventHandler(this.txt_CtmID_KeyPress);
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.Text1, this.fNameDataGridViewTextBoxColumn, this.lNameDataGridViewTextBoxColumn, this.tPhoneDataGridViewTextBoxColumn, this.addressDataGridViewTextBoxColumn, this.Tick1 });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_0;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(6, 0x11);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style2;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x26b, 0x12f);
            this.dgv_Ctm.TabIndex = 6;
            this.dgv_Ctm.MouseEnter += new EventHandler(this.dgv_Ctm_MouseEnter);
            this.dgv_Ctm.MouseUp += new MouseEventHandler(this.dgv_Ctm_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.Text1.DataPropertyName = "Text1";
            this.Text1.HeaderText = "آقا/خانم";
            this.Text1.Name = "Text1";
            this.Text1.ReadOnly = true;
            this.fNameDataGridViewTextBoxColumn.DataPropertyName = "FName";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.fNameDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.fNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.fNameDataGridViewTextBoxColumn.Name = "fNameDataGridViewTextBoxColumn";
            this.fNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.fNameDataGridViewTextBoxColumn.Width = 120;
            this.lNameDataGridViewTextBoxColumn.DataPropertyName = "LName";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lNameDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.lNameDataGridViewTextBoxColumn.HeaderText = "نام خانوادگی";
            this.lNameDataGridViewTextBoxColumn.Name = "lNameDataGridViewTextBoxColumn";
            this.lNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.lNameDataGridViewTextBoxColumn.Width = 120;
            this.tPhoneDataGridViewTextBoxColumn.DataPropertyName = "TPhone";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.tPhoneDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.tPhoneDataGridViewTextBoxColumn.HeaderText = "تلفن";
            this.tPhoneDataGridViewTextBoxColumn.Name = "tPhoneDataGridViewTextBoxColumn";
            this.tPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.tPhoneDataGridViewTextBoxColumn.Width = 120;
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.addressDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.addressDataGridViewTextBoxColumn.HeaderText = "آدرس";
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            this.addressDataGridViewTextBoxColumn.ReadOnly = true;
            this.addressDataGridViewTextBoxColumn.Width = 0x88;
            this.Tick1.DataPropertyName = "Tick1";
            this.Tick1.HeaderText = "لیست سیاه";
            this.Tick1.Name = "Tick1";
            this.Tick1.ReadOnly = true;
            this.bindingSource_0.DataMember = "Customers";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.dgv_Ctm);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(4, 0x69);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x277, 0x146);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.btn_Edit.Anchor = AnchorStyles.Bottom;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x197, 0x1b5);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1f);
            this.btn_Edit.TabIndex = 7;
            this.btn_Edit.Text = "ویرایش";
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.btn_Delete.Anchor = AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x146, 0x1b5);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 8;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xa4, 0x1b5);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this._btn_gozaresh.Anchor = AnchorStyles.Bottom;
            this._btn_gozaresh.Cursor = Cursors.Hand;
            this._btn_gozaresh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this._btn_gozaresh.Location = new Point(0xf5, 0x1b5);
            this._btn_gozaresh.Name = "_btn_gozaresh";
            this._btn_gozaresh.Size = new Size(0x4b, 0x1f);
            this._btn_gozaresh.TabIndex = 8;
            this._btn_gozaresh.Text = "گزارش";
            this._btn_gozaresh.Click += new EventHandler(this._btn_gozaresh_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.customersBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportDataSources.Add(this.customersTableAdapter);
            this.stiReport_0.ReportGuid = "1d5b25ca602840aab0946952a214722b";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.customersBindingSource.Item = this.bindingSource_0;
            this.customersBindingSource.Name = "customersBindingSource";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.customersTableAdapter_0.ClearBeforeFill = true;
            this.customersTableAdapter.Item = this.customersTableAdapter_0;
            this.customersTableAdapter.Name = "customersTableAdapter";
            this.customersBindingSource_1.Item = this.bindingSource_0;
            this.customersBindingSource_1.Name = "customersBindingSource";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.customersTableAdapter_1.Item = this.customersTableAdapter_0;
            this.customersTableAdapter_1.Name = "customersTableAdapter";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x287, 0x1d7);
            base.Controls.Add(this._btn_gozaresh);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchCtm";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی مشتری";
            base.Load += new EventHandler(this.Frm_SearchCtm_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchCtm_KeyDown);
            base.MouseClick += new MouseEventHandler(this.Frm_SearchCtm_MouseClick);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this._btn_gozaresh.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_CtmID_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_CtmID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_CtmID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_CtmName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And TPhone LIKE '%" + this.txt_CtmPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_CtmName_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_CtmName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_CtmName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And TPhone LIKE '%" + this.txt_CtmPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_CtmPhone_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_CtmPhone_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_CtmName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And TPhone LIKE '%" + this.txt_CtmPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_LName_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_LName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_CtmName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And TPhone LIKE '%" + this.txt_CtmPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

