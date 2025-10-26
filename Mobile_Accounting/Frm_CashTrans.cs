namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;

    public class Frm_CashTrans : Form
    {
        private DataGridViewTextBoxColumn Amount;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Bestankar;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn Ctm_FullName;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn Date_1;
        private DataGridView dgv_Ctm;
        private DataGridView dgv_TotalOrder;
        private DataGridViewTextBoxColumn ForB;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private LabelX labelX1;
        private LiabilityCreditTableAdapter liabilityCreditTableAdapter_0;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn receiptDateDataGridViewTextBoxColumn;
        private Timer timer_0;
        private TextBox txt_bardashti;
        private TextBox txt_enteghali;
        private TextBox txt_varizi;
        private DataGridViewTextBoxColumn Type;

        public Frm_CashTrans()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_CashTrans_MouseWheel);
        }

        private void dgv_TotalOrder_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_TotalOrder.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_TotalOrder_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_TotalOrder.Focus();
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

        private void Frm_CashTrans_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_CashTrans_Load(object sender, EventArgs e)
        {
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void Frm_CashTrans_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_TotalOrder.Focus();
        }

        private void grp_Orders_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_CashTrans));
            this.dgv_TotalOrder = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.receiptDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Ctm_FullName = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.grp_Orders = new GroupBox();
            this.txt_enteghali = new TextBox();
            this.label1 = new Label();
            this.label2 = new Label();
            this.txt_varizi = new TextBox();
            this.label5 = new Label();
            this.txt_bardashti = new TextBox();
            this.label4 = new Label();
            this.label6 = new Label();
            this.label3 = new Label();
            this.labelX1 = new LabelX();
            this.timer_0 = new Timer(this.icontainer_0);
            this.liabilityCreditTableAdapter_0 = new LiabilityCreditTableAdapter();
            this.dgv_Ctm = new DataGridView();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.ID = new DataGridViewTextBoxColumn();
            this.ForB = new DataGridViewTextBoxColumn();
            this.Amount = new DataGridViewTextBoxColumn();
            this.Bestankar = new DataGridViewTextBoxColumn();
            this.Date_1 = new DataGridViewTextBoxColumn();
            this.Type = new DataGridViewTextBoxColumn();
            ((ISupportInitialize) this.dgv_TotalOrder).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.grp_Orders.SuspendLayout();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.dgv_TotalOrder.AllowUserToAddRows = false;
            this.dgv_TotalOrder.AllowUserToDeleteRows = false;
            this.dgv_TotalOrder.AllowUserToResizeRows = false;
            this.dgv_TotalOrder.AutoGenerateColumns = false;
            this.dgv_TotalOrder.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.LightYellow;
            style.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.MenuHighlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.ColumnHeadersDefaultCellStyle = style;
            this.dgv_TotalOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_TotalOrder.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.paymentDateDataGridViewTextBoxColumn, this.receiptDateDataGridViewTextBoxColumn, this.Ctm_FullName, this.amountDataGridViewTextBoxColumn, this.Ctm_ID });
            this.dgv_TotalOrder.Cursor = Cursors.Default;
            this.dgv_TotalOrder.DataSource = this.bindingSource_0;
            this.dgv_TotalOrder.EnableHeadersVisualStyles = false;
            this.dgv_TotalOrder.Location = new Point(0x2fa, 0x1f8);
            this.dgv_TotalOrder.MultiSelect = false;
            this.dgv_TotalOrder.Name = "dgv_TotalOrder";
            this.dgv_TotalOrder.ReadOnly = true;
            style2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style2.BackColor = SystemColors.Control;
            style2.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.ForeColor = SystemColors.WindowText;
            style2.SelectionBackColor = Color.FromArgb(0xcc, 0x99, 0xff);
            style2.SelectionForeColor = SystemColors.HighlightText;
            style2.WrapMode = DataGridViewTriState.True;
            this.dgv_TotalOrder.RowHeadersDefaultCellStyle = style2;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = Color.Lavender;
            style3.Font = new Font("Tahoma", 9.25f);
            style3.ForeColor = Color.FromArgb(30, 30, 30);
            style3.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style3.SelectionForeColor = Color.Black;
            this.dgv_TotalOrder.RowsDefaultCellStyle = style3;
            this.dgv_TotalOrder.RowTemplate.Height = 0x20;
            this.dgv_TotalOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_TotalOrder.Size = new Size(0xd7, 0x2b);
            this.dgv_TotalOrder.TabIndex = 13;
            this.dgv_TotalOrder.Visible = false;
            this.dgv_TotalOrder.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_TotalOrder_CellFormatting);
            this.dgv_TotalOrder.MouseUp += new MouseEventHandler(this.dgv_TotalOrder_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.Frozen = true;
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn.Frozen = true;
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.Width = 120;
            this.receiptDateDataGridViewTextBoxColumn.DataPropertyName = "Receipt_Date";
            this.receiptDateDataGridViewTextBoxColumn.Frozen = true;
            this.receiptDateDataGridViewTextBoxColumn.HeaderText = "ساعت";
            this.receiptDateDataGridViewTextBoxColumn.Name = "receiptDateDataGridViewTextBoxColumn";
            this.receiptDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.receiptDateDataGridViewTextBoxColumn.Width = 120;
            this.Ctm_FullName.DataPropertyName = "Ctm_FullName";
            this.Ctm_FullName.Frozen = true;
            this.Ctm_FullName.HeaderText = "شرح تراکنش";
            this.Ctm_FullName.Name = "Ctm_FullName";
            this.Ctm_FullName.ReadOnly = true;
            this.Ctm_FullName.Width = 360;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn.Frozen = true;
            this.amountDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 120;
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.Frozen = true;
            this.Ctm_ID.HeaderText = "Ctm_ID";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.Ctm_ID.Visible = false;
            this.bindingSource_0.DataMember = "LiabilityCredit";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.grp_Orders.Controls.Add(this.dgv_Ctm);
            this.grp_Orders.Controls.Add(this.txt_enteghali);
            this.grp_Orders.Controls.Add(this.label1);
            this.grp_Orders.Controls.Add(this.label2);
            this.grp_Orders.Controls.Add(this.txt_varizi);
            this.grp_Orders.Controls.Add(this.label5);
            this.grp_Orders.Controls.Add(this.txt_bardashti);
            this.grp_Orders.Controls.Add(this.label4);
            this.grp_Orders.Controls.Add(this.label6);
            this.grp_Orders.Controls.Add(this.label3);
            this.grp_Orders.Controls.Add(this.labelX1);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(2, 12);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x3fb, 0x1cf);
            this.grp_Orders.TabIndex = 0;
            this.grp_Orders.TabStop = false;
            this.grp_Orders.Enter += new EventHandler(this.grp_Orders_Enter);
            this.txt_enteghali.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_enteghali.Location = new Point(0x253, 0x1f8);
            this.txt_enteghali.Name = "txt_enteghali";
            this.txt_enteghali.ReadOnly = true;
            this.txt_enteghali.Size = new Size(0xaf, 30);
            this.txt_enteghali.TabIndex = 0x4f;
            this.txt_enteghali.TabStop = false;
            this.txt_enteghali.Text = "0";
            this.txt_enteghali.TextAlign = HorizontalAlignment.Center;
            this.txt_enteghali.TextChanged += new EventHandler(this.txt_enteghali_TextChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x22f, 0x1fb);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x1f, 0x15);
            this.label1.TabIndex = 0x51;
            this.label1.Text = "ریال";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(760, 0x1fc);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0xfc, 0x15);
            this.label2.TabIndex = 80;
            this.label2.Text = "جمع وجوه انتقال داده شده به صندوق تعمیرکاران:";
            this.txt_varizi.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_varizi.Location = new Point(0x30, 0x1d2);
            this.txt_varizi.Name = "txt_varizi";
            this.txt_varizi.ReadOnly = true;
            this.txt_varizi.Size = new Size(0xaf, 30);
            this.txt_varizi.TabIndex = 0x4d;
            this.txt_varizi.TabStop = false;
            this.txt_varizi.Text = "0";
            this.txt_varizi.TextAlign = HorizontalAlignment.Center;
            this.txt_varizi.TextChanged += new EventHandler(this.txt_varizi_TextChanged);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(12, 0x1d5);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x1f, 0x15);
            this.label5.TabIndex = 0x4e;
            this.label5.Text = "ریال";
            this.txt_bardashti.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bardashti.Location = new Point(0x253, 0x1d2);
            this.txt_bardashti.Name = "txt_bardashti";
            this.txt_bardashti.ReadOnly = true;
            this.txt_bardashti.Size = new Size(0xaf, 30);
            this.txt_bardashti.TabIndex = 0x44;
            this.txt_bardashti.TabStop = false;
            this.txt_bardashti.Text = "0";
            this.txt_bardashti.TextAlign = HorizontalAlignment.Center;
            this.txt_bardashti.TextChanged += new EventHandler(this.txt_bardashti_TextChanged);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x22f, 0x1d5);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x1f, 0x15);
            this.label4.TabIndex = 70;
            this.label4.Text = "ریال";
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xe7, 470);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x105, 0x15);
            this.label6.TabIndex = 0x48;
            this.label6.Text = "جمع وجوه واریز شده به صندوق توسط مدیر فروشگاه:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x305, 470);
            this.label3.Name = "label3";
            this.label3.Size = new Size(230, 0x15);
            this.label3.TabIndex = 0x45;
            this.label3.Text = "جمع وجوه برداشت شده از صندوق توسط مدیر:";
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
            this.labelX1.Location = new Point(11, 0x11);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x3e3, 0x21);
            this.labelX1.TabIndex = 6;
            this.labelX1.Text = "لیست وجوه برداشت یا واریز شده به صندوق اصلی  فروشگاه توسط مدیر";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.liabilityCreditTableAdapter_0.ClearBeforeFill = true;
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style4.BackColor = Color.PapayaWhip;
            style4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style4.ForeColor = SystemColors.WindowText;
            style4.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style4.SelectionBackColor = SystemColors.Highlight;
            style4.SelectionForeColor = SystemColors.HighlightText;
            style4.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style4;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.ID, this.ForB, this.Amount, this.Bestankar, this.Date_1, this.Type });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_1;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(11, 0x38);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style5.BackColor = Color.Lavender;
            style5.Font = new Font("Tahoma", 9.25f);
            style5.SelectionBackColor = Color.Thistle;
            style5.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style5;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x3e5, 0x191);
            this.dgv_Ctm.TabIndex = 14;
            this.bindingSource_1.DataMember = "CashAccount";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ردیف";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ForB.DataPropertyName = "ForB";
            this.ForB.HeaderText = "شرح";
            this.ForB.Name = "ForB";
            this.ForB.ReadOnly = true;
            this.ForB.Width = 480;
            this.Amount.DataPropertyName = "Amount";
            this.Amount.HeaderText = "بدهکار";
            this.Amount.Name = "Amount";
            this.Amount.ReadOnly = true;
            this.Amount.Width = 130;
            this.Bestankar.DataPropertyName = "Bestankar";
            this.Bestankar.HeaderText = "بستانکار";
            this.Bestankar.Name = "Bestankar";
            this.Bestankar.ReadOnly = true;
            this.Bestankar.Width = 130;
            this.Date_1.DataPropertyName = "Date_1";
            this.Date_1.HeaderText = "تاریخ";
            this.Date_1.Name = "Date_1";
            this.Date_1.ReadOnly = true;
            this.Type.DataPropertyName = "Type";
            this.Type.HeaderText = "نوع";
            this.Type.Name = "Type";
            this.Type.ReadOnly = true;
            this.Type.Visible = false;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x401, 0x1de);
            base.Controls.Add(this.grp_Orders);
            base.Controls.Add(this.dgv_TotalOrder);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_CashTrans";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "لیست وجوه برداشت یا واریز شده به صندوق توسط مدیر";
            base.Load += new EventHandler(this.Frm_CashTrans_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_CashTrans_KeyDown);
            ((ISupportInitialize) this.dgv_TotalOrder).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.grp_Orders.ResumeLayout(false);
            this.grp_Orders.PerformLayout();
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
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
            try
            {
                this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                try
                {
                    this.bindingSource_1.Filter = string.Format(string.Concat(new object[] { " Type = '", 10, "' or Type = '", 20, "' " }), new object[0]);
                }
                catch
                {
                    MessageBox.Show("خطای فیلتر تراکنش های صندوق");
                    base.Close();
                    return;
                }
                this.txt_varizi.Text = this.class2_0.method_5("SELECT Sum(Amount) FROM CashAccount where Type = '" + 10 + "' ");
                this.txt_bardashti.Text = this.class2_0.method_5("SELECT Sum(Amount) FROM CashAccount where Type = '" + 20 + "' ");
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                base.Focus();
            }
            catch (Exception exception)
            {
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Refresh();
        }

        private void txt_bardashti_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bardashti.Text != string.Empty)
                {
                    this.txt_bardashti.Text = string.Format("{0:N0}", double.Parse(this.txt_bardashti.Text.Replace(",", "")));
                    this.txt_bardashti.Select(this.txt_bardashti.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_enteghali_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_enteghali.Text != string.Empty)
                {
                    this.txt_enteghali.Text = string.Format("{0:N0}", double.Parse(this.txt_enteghali.Text.Replace(",", "")));
                    this.txt_enteghali.Select(this.txt_enteghali.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_varizi_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_varizi.Text != string.Empty)
                {
                    this.txt_varizi.Text = string.Format("{0:N0}", double.Parse(this.txt_varizi.Text.Replace(",", "")));
                    this.txt_varizi.Select(this.txt_varizi.TextLength, 0);
                }
            }
            catch
            {
            }
        }
    }
}

