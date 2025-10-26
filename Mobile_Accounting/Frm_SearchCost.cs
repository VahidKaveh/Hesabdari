namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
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

    public class Frm_SearchCost : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Enseraf;
        private Class2 class2_0;
        private ComboBox cmb_Personel;
        private CostsTableAdapter costsTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridView dgv_Com;
        private DataGridViewTextBoxColumn goodsNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private Label label5;
        private LabelX labelX1;
        private Label lbl_Count;
        private Label lbl_Number;
        private Label lbl_Personel;
        private DataGridViewTextBoxColumn Number1;
        private DataGridViewTextBoxColumn priceSumDataGridViewTextBoxColumn;
        private RadioButton rdb_Personel;
        private RadioButton rdb_Public;
        private TextBox txt_Component;

        public Frm_SearchCost()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchCost_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از موارد را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    try
                    {
                        this.class2_0.method_1("DELETE FROM Costs where ID=" + Convert.ToString(this.dgv_Com.CurrentRow.Cells[0].Value) + " ");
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
                        string str6 = string.Concat(new object[] { "حذف هزینه-", this.dgv_Com.CurrentRow.Cells[1].Value, "--", this.dgv_Com.CurrentRow.Cells[2].Value, "ریال" });
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                        try
                        {
                            this.costsTableAdapter_0.Fill(this.databaseDataSet_0.Costs);
                            if (this.rdb_Personel.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Number1, 'System.String') LIKE '", this.int_0, "' And Goods_Name LIKE '%", this.txt_Component.Text, "%'  " }), new object[0]);
                                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                                    this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            else
                            {
                                try
                                {
                                    this.txt_Component.Text = "";
                                    this.bindingSource_0.Filter = string.Format("Tick1 = 0 And Goods_Name LIKE '%" + this.txt_Component.Text + "%'  ", new object[0]);
                                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                                    this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("به دلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void cmb_Personel_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.int_0 = int.Parse(this.class2_0.method_5("SELECT id FROM IDFaktorfar where Ctm_Name + '-' + Ctm_Phone= N'" + this.cmb_Personel.Text + "'"));
            }
            catch
            {
                this.int_0 = 0;
            }
            try
            {
                this.txt_Component.Text = "";
                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Number1, 'System.String') LIKE '", this.int_0, "' And Goods_Name LIKE '%", this.txt_Component.Text, "%'  " }), new object[0]);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
            }
            catch
            {
            }
        }

        private void dgv_Com_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 2) && (e.RowIndex != this.dgv_Com.NewRowIndex))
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

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_SearchCost_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchCost_Load(object sender, EventArgs e)
        {
            try
            {
                string str = this.class2_0.method_5("SELECT MAX(id) FROM Costs ");
                if (!((str == "") | (str == null)))
                {
                    int num = 0;
                    try
                    {
                        num = Convert.ToInt32(str);
                    }
                    catch
                    {
                        num = 0;
                    }
                    bool flag = false;
                    bool flag2 = true;
                    if (num > 0)
                    {
                        try
                        {
                            if (flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM Costs where ID= N'" + str + "'")))
                            {
                                flag2 = false;
                            }
                            if (!flag)
                            {
                                flag2 = false;
                            }
                        }
                        catch
                        {
                            flag2 = true;
                        }
                        if (flag2)
                        {
                            try
                            {
                                using (SqlConnection connection = new SqlConnection(Class2.string_1))
                                {
                                    SqlCommand command = new SqlCommand("UPDATE Costs SET Tick1 = 0 ; ", connection);
                                    connection.Open();
                                    command.ExecuteNonQuery();
                                }
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message + "خطا در آپدیت هزینه ها");
                                base.Close();
                                return;
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            this.costsTableAdapter_0.Fill(this.databaseDataSet_0.Costs);
            try
            {
                this.txt_Component.Text = "";
                this.bindingSource_0.Filter = string.Format("Tick1 = 0 And Goods_Name LIKE '%" + this.txt_Component.Text + "%'  ", new object[0]);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void Frm_SearchCost_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchCost));
            this.dgv_Com = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.goodsNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.priceSumDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Number1 = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.txt_Component = new TextBox();
            this.label5 = new Label();
            this.groupBox1 = new GroupBox();
            this.groupBox2 = new GroupBox();
            this.cmb_Personel = new ComboBox();
            this.lbl_Personel = new Label();
            this.rdb_Public = new RadioButton();
            this.rdb_Personel = new RadioButton();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.costsTableAdapter_0 = new CostsTableAdapter();
            this.labelX1 = new LabelX();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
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
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.goodsNameDataGridViewTextBoxColumn, this.priceSumDataGridViewTextBoxColumn, this.date1DataGridViewTextBoxColumn, this.Number1 });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(7, 0x72);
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
            this.dgv_Com.Size = new Size(0x2ec, 0x15f);
            this.dgv_Com.TabIndex = 3;
            this.dgv_Com.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Com_CellFormatting);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.goodsNameDataGridViewTextBoxColumn.DataPropertyName = "Goods_Name";
            this.goodsNameDataGridViewTextBoxColumn.HeaderText = "شرح هزینه";
            this.goodsNameDataGridViewTextBoxColumn.Name = "goodsNameDataGridViewTextBoxColumn";
            this.goodsNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.goodsNameDataGridViewTextBoxColumn.Width = 350;
            this.priceSumDataGridViewTextBoxColumn.DataPropertyName = "Price_Sum";
            this.priceSumDataGridViewTextBoxColumn.HeaderText = "مبلغ هزینه";
            this.priceSumDataGridViewTextBoxColumn.Name = "priceSumDataGridViewTextBoxColumn";
            this.priceSumDataGridViewTextBoxColumn.ReadOnly = true;
            this.priceSumDataGridViewTextBoxColumn.Width = 170;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.Number1.DataPropertyName = "Number1";
            this.Number1.HeaderText = "کد پرسنل";
            this.Number1.Name = "Number1";
            this.Number1.ReadOnly = true;
            this.bindingSource_0.DataMember = "Costs";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Component.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x184, 80);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(280, 0x1d);
            this.txt_Component.TabIndex = 1;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Location = new Point(0x29f, 0x53);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x42, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "شرح هزینه:";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.dgv_Com);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2f9, 0x1d7);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.cmb_Personel);
            this.groupBox2.Controls.Add(this.lbl_Personel);
            this.groupBox2.Controls.Add(this.rdb_Public);
            this.groupBox2.Controls.Add(this.rdb_Personel);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(7, 20);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x2d6, 0x31);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.cmb_Personel.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Personel.Enabled = false;
            this.cmb_Personel.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Personel.FormattingEnabled = true;
            this.cmb_Personel.Location = new Point(0x7a, 15);
            this.cmb_Personel.Name = "cmb_Personel";
            this.cmb_Personel.Size = new Size(0xfb, 0x1d);
            this.cmb_Personel.TabIndex = 0x12;
            this.cmb_Personel.SelectedIndexChanged += new EventHandler(this.cmb_Personel_SelectedIndexChanged);
            this.lbl_Personel.Enabled = false;
            this.lbl_Personel.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Personel.Location = new Point(0x179, 20);
            this.lbl_Personel.Name = "lbl_Personel";
            this.lbl_Personel.Size = new Size(0x53, 0x15);
            this.lbl_Personel.TabIndex = 0x13;
            this.lbl_Personel.Text = "انتخاب پرسنل:";
            this.rdb_Public.AutoSize = true;
            this.rdb_Public.Checked = true;
            this.rdb_Public.Location = new Point(0x292, 0x11);
            this.rdb_Public.Name = "rdb_Public";
            this.rdb_Public.Size = new Size(60, 0x19);
            this.rdb_Public.TabIndex = 8;
            this.rdb_Public.TabStop = true;
            this.rdb_Public.Text = "عمومی";
            this.rdb_Public.UseVisualStyleBackColor = true;
            this.rdb_Public.CheckedChanged += new EventHandler(this.rdb_Public_CheckedChanged);
            this.rdb_Personel.AutoSize = true;
            this.rdb_Personel.Location = new Point(490, 0x11);
            this.rdb_Personel.Name = "rdb_Personel";
            this.rdb_Personel.Size = new Size(0x87, 0x19);
            this.rdb_Personel.TabIndex = 7;
            this.rdb_Personel.Text = "حقوق و دستمزد پرسنل";
            this.rdb_Personel.UseVisualStyleBackColor = true;
            this.rdb_Personel.CheckedChanged += new EventHandler(this.rdb_Personel_CheckedChanged);
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0xe2, 0x54);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x4c, 0x11);
            this.lbl_Number.TabIndex = 11;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0x130, 0x55);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 10;
            this.lbl_Count.Text = "تعداد:";
            this.btn_Delete.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0xb5, 0x1dd);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 4;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(100, 0x1dd);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 5;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.costsTableAdapter_0.ClearBeforeFill = true;
            this.labelX1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.labelX1.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderBottomColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX1.BackgroundStyle.BorderColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderLeftColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX1.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderRightColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderRightWidth = 1;
            this.labelX1.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderTopColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderTopWidth = 1;
            this.labelX1.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX1.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(0x106, 0x1da);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x1f7, 0x25);
            this.labelX1.TabIndex = 0x4b;
            this.labelX1.Text = "بعد از حذف ،در صورت نیاز به اصلاح موجودی صندوق یا حساب ها باید به صورت دستی اقدام نمایید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(770, 0x202);
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchCost";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی هزینه ها";
            base.Load += new EventHandler(this.Frm_SearchCost_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchCost_KeyDown);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void rdb_Personel_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Personel.Checked)
            {
                this.cmb_Personel.Text = null;
                this.cmb_Personel.Enabled = true;
                this.lbl_Personel.Enabled = true;
                try
                {
                    this.class2_0.method_3("SELECT Ctm_Name + '-' + Ctm_Phone AS Fullname FROM IDFaktorfar", this.cmb_Personel);
                }
                catch
                {
                    this.cmb_Personel = null;
                }
                try
                {
                    this.txt_Component.Text = "";
                    this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '1258963541' And Goods_Name LIKE '%" + this.txt_Component.Text + "%'  ", new object[0]);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
                }
                catch
                {
                }
                this.cmb_Personel.BackColor = Color.FromArgb(0xff, 210, 170);
                this.cmb_Personel.Focus();
                this.cmb_Personel.DroppedDown = true;
            }
        }

        private void rdb_Public_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Public.Checked)
            {
                this.cmb_Personel.Text = null;
                this.cmb_Personel.Enabled = false;
                this.lbl_Personel.Enabled = false;
                try
                {
                    this.txt_Component.Text = "";
                    this.bindingSource_0.Filter = string.Format("Tick1 = 0 And Goods_Name LIKE '%" + this.txt_Component.Text + "%'  ", new object[0]);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            if (this.rdb_Personel.Checked)
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Number1, 'System.String') LIKE '", this.int_0, "' And Goods_Name LIKE '%", this.txt_Component.Text, "%'  " }), new object[0]);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
            else
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Tick1 = 0 And Goods_Name LIKE '%" + this.txt_Component.Text + "%'  ", new object[0]);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Com.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }
    }
}

