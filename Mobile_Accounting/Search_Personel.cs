namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Search_Personel : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmPhoneDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Rprman;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private IDFaktorfarTableAdapter idfaktorfarTableAdapter_0;
        private Label label1;
        private Label label4;
        private Label label5;
        private Label lbl_Count;
        private Label lbl_Number;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn salesDateDataGridViewTextBoxColumn;
        private TextBox txt_RprmanID;
        private TextBox txt_RprmanName;
        private TextBox txt_RprmanPhone;

        public Search_Personel()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Search_Personel_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_Rprman.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا تعمیرکار مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (MessageBox.Show("آیا برای حذف این پرسنل مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                try
                {
                    this.class2_0.method_1("DELETE FROM IDFaktorfar where ID=" + this.dgv_Rprman.CurrentRow.Cells[0].Value + " ");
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
                    string str4 = DateTime.Now.ToString("T");
                    string str5 = "حذف پرسنل-" + this.dgv_Rprman.CurrentRow.Cells[1].Value;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
                    this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
                    try
                    {
                        this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%" + this.txt_RprmanName.Text + "%' And Ctm_Phone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (this.dgv_Rprman.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا پرسنل مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    int num = Convert.ToInt32(this.dgv_Rprman.CurrentRow.Cells[0].Value);
                    object obj2 = this.dgv_Rprman.CurrentRow.Cells[1].Value;
                    object obj3 = this.dgv_Rprman.CurrentRow.Cells[2].Value;
                    object obj4 = this.dgv_Rprman.CurrentRow.Cells[3].Value;
                    object obj5 = this.dgv_Rprman.CurrentRow.Cells[4].Value;
                    Frm_Personel personel2 = new Frm_Personel {
                        Datapersonalid = num,
                        Datapersonalname = obj2.ToString(),
                        Datapersonalphone = obj3.ToString(),
                        Datapersonalsemat = obj4.ToString(),
                        Datapersonaladdress = obj5.ToString()
                    };
                    personel2.ShowDialog();
                    this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
                    try
                    {
                        this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%" + this.txt_RprmanName.Text + "%' And Ctm_Phone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void dgv_Rprman_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Rprman.Focus();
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

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Search_Personel));
            this.label1 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_RprmanPhone = new TextBox();
            this.label5 = new Label();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_RprmanName = new TextBox();
            this.txt_RprmanID = new TextBox();
            this.dgv_Rprman = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.salesDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.groupBox2 = new GroupBox();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.idfaktorfarTableAdapter_0 = new IDFaktorfarTableAdapter();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dgv_Rprman).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Location = new Point(0x295, 0x47);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x1c, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام:";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Location = new Point(0x295, 0x23);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x44, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "کد پرسنل:";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.txt_RprmanPhone);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.txt_RprmanName);
            this.groupBox1.Controls.Add(this.txt_RprmanID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(8, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x303, 0x68);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "جستجو";
            this.txt_RprmanPhone.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprmanPhone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanPhone.Location = new Point(0xfd, 0x20);
            this.txt_RprmanPhone.Name = "txt_RprmanPhone";
            this.txt_RprmanPhone.Size = new Size(0x97, 0x1d);
            this.txt_RprmanPhone.TabIndex = 2;
            this.txt_RprmanPhone.TextChanged += new EventHandler(this.txt_RprmanPhone_TextChanged);
            this.txt_RprmanPhone.Enter += new EventHandler(this.txt_RprmanPhone_Enter);
            this.txt_RprmanPhone.KeyPress += new KeyPressEventHandler(this.txt_RprmanID_KeyPress);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Location = new Point(0x198, 0x23);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x2c, 0x15);
            this.label5.TabIndex = 10;
            this.label5.Text = "تلفن:";
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x24, 0x41);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x59, 0x11);
            this.lbl_Number.TabIndex = 9;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0x7f, 0x42);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 8;
            this.lbl_Count.Text = "تعداد:";
            this.txt_RprmanName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprmanName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanName.Location = new Point(0x200, 0x44);
            this.txt_RprmanName.Name = "txt_RprmanName";
            this.txt_RprmanName.Size = new Size(0x91, 0x1d);
            this.txt_RprmanName.TabIndex = 3;
            this.txt_RprmanName.TextChanged += new EventHandler(this.txt_RprmanName_TextChanged);
            this.txt_RprmanName.Enter += new EventHandler(this.txt_RprmanName_Enter);
            this.txt_RprmanID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprmanID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanID.Location = new Point(0x200, 0x20);
            this.txt_RprmanID.Name = "txt_RprmanID";
            this.txt_RprmanID.Size = new Size(0x91, 0x1d);
            this.txt_RprmanID.TabIndex = 1;
            this.txt_RprmanID.TextChanged += new EventHandler(this.txt_RprmanID_TextChanged);
            this.txt_RprmanID.Enter += new EventHandler(this.txt_RprmanID_Enter);
            this.txt_RprmanID.KeyPress += new KeyPressEventHandler(this.txt_RprmanID_KeyPress);
            this.dgv_Rprman.AllowUserToAddRows = false;
            this.dgv_Rprman.AllowUserToDeleteRows = false;
            this.dgv_Rprman.AllowUserToResizeColumns = false;
            this.dgv_Rprman.AllowUserToResizeRows = false;
            this.dgv_Rprman.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Rprman.AutoGenerateColumns = false;
            this.dgv_Rprman.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Rprman.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Rprman.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Rprman.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmNameDataGridViewTextBoxColumn, this.ctmPhoneDataGridViewTextBoxColumn, this.salesDateDataGridViewTextBoxColumn, this.paymentDateDataGridViewTextBoxColumn });
            this.dgv_Rprman.Cursor = Cursors.Default;
            this.dgv_Rprman.DataSource = this.bindingSource_0;
            this.dgv_Rprman.EnableHeadersVisualStyles = false;
            this.dgv_Rprman.Location = new Point(7, 14);
            this.dgv_Rprman.MultiSelect = false;
            this.dgv_Rprman.Name = "dgv_Rprman";
            this.dgv_Rprman.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Rprman.RowsDefaultCellStyle = style2;
            this.dgv_Rprman.RowTemplate.Height = 0x20;
            this.dgv_Rprman.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Rprman.Size = new Size(0x2f6, 0x127);
            this.dgv_Rprman.TabIndex = 6;
            this.dgv_Rprman.MouseUp += new MouseEventHandler(this.dgv_Rprman_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "نام";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmNameDataGridViewTextBoxColumn.Width = 250;
            this.ctmPhoneDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Phone";
            this.ctmPhoneDataGridViewTextBoxColumn.HeaderText = "تلفن";
            this.ctmPhoneDataGridViewTextBoxColumn.Name = "ctmPhoneDataGridViewTextBoxColumn";
            this.ctmPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmPhoneDataGridViewTextBoxColumn.Width = 150;
            this.salesDateDataGridViewTextBoxColumn.DataPropertyName = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn.HeaderText = "سمت";
            this.salesDateDataGridViewTextBoxColumn.Name = "salesDateDataGridViewTextBoxColumn";
            this.salesDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.salesDateDataGridViewTextBoxColumn.Width = 150;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "آدرس";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.Width = 300;
            this.bindingSource_0.DataMember = "IDFaktorfar";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.dgv_Rprman);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(8, 0x6d);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x303, 0x13b);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.btn_Edit.Anchor = AnchorStyles.Bottom;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x1b6, 430);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1f);
            this.btn_Edit.TabIndex = 7;
            this.btn_Edit.Text = "ویرایش";
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.btn_Delete.Anchor = AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x165, 430);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 8;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x114, 430);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.idfaktorfarTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x314, 0x1d1);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Search_Personel";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی پرسنل";
            base.Load += new EventHandler(this.Search_Personel_Load);
            base.KeyDown += new KeyEventHandler(this.Search_Personel_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.dgv_Rprman).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%" + this.txt_RprmanName.Text + "%' And Ctm_Phone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void method_1(object sender, EventArgs e)
        {
            this.txt_RprmanPhone.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void Search_Personel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Search_Personel_Load(object sender, EventArgs e)
        {
            this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
            this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
            this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
        }

        private void Search_Personel_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Rprman.Focus();
        }

        private void txt_RprmanID_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanPhone.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_RprmanID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_RprmanID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%" + this.txt_RprmanName.Text + "%' And Ctm_Phone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_RprmanName_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanPhone.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_RprmanName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%" + this.txt_RprmanName.Text + "%' And Ctm_Phone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_RprmanPhone_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanID.Text = "";
            this.txt_RprmanName.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_RprmanPhone_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%" + this.txt_RprmanName.Text + "%' And Ctm_Phone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

