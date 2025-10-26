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
    using Telerik.WinControls.UI;

    public class Frm_Selectctm : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_sabtctm;
        private RadButton btn_Select;
        private Class2 class2_0;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Ctm;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label4;
        private LabelX labelX1;
        private Label lbl_Count;
        private Label lbl_Number;
        private DataGridViewTextBoxColumn lNameDataGridViewTextBoxColumn;
        private string string_0;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private TextBox txt_CtmID;
        private TextBox txt_CtmName;

        public Frm_Selectctm()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "1";
            this.VsZrhvSkypl();
            base.MouseWheel += new MouseEventHandler(this.Frm_Selectctm_MouseWheel);
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_sabtctm_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_2 = "";
                Frm_SbtMoshtari moshtari = new Frm_SbtMoshtari {
                    Datacheck = 1
                };
                moshtari.ShowDialog();
                if (Class1.string_1 == "Yes")
                {
                    base.Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Select_Click(object sender, EventArgs e)
        {
            if (this.string_0 == "1")
            {
                Class1.string_12 = this.dgv_Ctm.CurrentRow.Cells[0].Value.ToString();
                object obj2 = this.dgv_Ctm.CurrentRow.Cells[1].Value;
                object obj3 = this.dgv_Ctm.CurrentRow.Cells[2].Value;
                object obj4 = this.dgv_Ctm.CurrentRow.Cells[3].Value;
                Class1.string_2 = obj2.ToString() + " " + obj3.ToString() + "-" + obj4.ToString();
                base.Close();
            }
            else
            {
                Class1.NbifTeyId = this.dgv_Ctm.CurrentRow.Cells[3].Value.ToString();
                base.Close();
            }
        }

        private void dgv_Ctm_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (this.string_0 == "1")
            {
                Class1.string_12 = this.dgv_Ctm.CurrentRow.Cells[0].Value.ToString();
                object obj2 = this.dgv_Ctm.CurrentRow.Cells[1].Value;
                object obj3 = this.dgv_Ctm.CurrentRow.Cells[2].Value;
                object obj4 = this.dgv_Ctm.CurrentRow.Cells[3].Value;
                Class1.string_2 = obj2.ToString() + " " + obj3.ToString() + "-" + obj4.ToString();
                base.Close();
            }
            else
            {
                Class1.NbifTeyId = this.dgv_Ctm.CurrentRow.Cells[3].Value.ToString();
                base.Close();
            }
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

        private void dyCrhAsWyUJ(object sender, MouseEventArgs e)
        {
        }

        private void Frm_Selectctm_Load(object sender, EventArgs e)
        {
            try
            {
                this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Ctm.RowCount);
                this.txt_CtmName.Focus();
                if (this.string_0 == "2")
                {
                    this.btn_sabtctm.Enabled = false;
                }
            }
            catch
            {
            }
        }

        private void Frm_Selectctm_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Ctm.Focus();
        }

        private void oljrhnRylCc(object sender, EventArgs e)
        {
        }

        private void txt_CtmID_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_CtmID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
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
                this.bindingSource_0.Filter = string.Format("(FName  LIKE '%{0}%' OR LName  LIKE '%{0}%' OR TPhone LIKE '%{0}%') ", this.txt_CtmName.Text);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void VsZrhvSkypl()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Selectctm));
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_CtmID = new TextBox();
            this.label1 = new Label();
            this.txt_CtmName = new TextBox();
            this.btn_sabtctm = new RadButton();
            this.dgv_Ctm = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.lNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.groupBox2 = new GroupBox();
            this.labelX1 = new LabelX();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.btn_Enseraf = new RadButton();
            this.btn_Select = new RadButton();
            this.groupBox1.SuspendLayout();
            this.btn_sabtctm.BeginInit();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Select.BeginInit();
            base.SuspendLayout();
            this.label4.Location = new Point(0x5b, 0x16);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x3f, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "کد مشتری:";
            this.label4.Visible = false;
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x3d, 0x44);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Visible = false;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x18, 0x3e);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x4c, 0x11);
            this.lbl_Number.TabIndex = 9;
            this.lbl_Number.Text = "0";
            this.lbl_Number.Visible = false;
            this.lbl_Count.Location = new Point(0x66, 0x3f);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 8;
            this.lbl_Count.Text = "تعداد:";
            this.lbl_Count.Visible = false;
            this.txt_CtmID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(-40, 0x13);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.RightToLeft = RightToLeft.No;
            this.txt_CtmID.Size = new Size(0x7d, 0x1d);
            this.txt_CtmID.TabIndex = 1;
            this.txt_CtmID.TabStop = false;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmID.Visible = false;
            this.txt_CtmID.TextChanged += new EventHandler(this.oljrhnRylCc);
            this.txt_CtmID.Enter += new EventHandler(this.txt_CtmID_Enter);
            this.txt_CtmID.KeyPress += new KeyPressEventHandler(this.txt_CtmID_KeyPress);
            this.label1.Font = new Font("Tahoma", 8.25f);
            this.label1.Location = new Point(0x3b, 0x12);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x11d, 0x20);
            this.label1.TabIndex = 12;
            this.label1.Text = "برای جستجو قسمتی از نام ، نام خانوادگی و یا شماره تلفن مشتری را وارد نمایید.";
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(350, 20);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0x113, 0x1d);
            this.txt_CtmName.TabIndex = 1;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.btn_sabtctm.Cursor = Cursors.Hand;
            this.btn_sabtctm.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_sabtctm.Location = new Point(14, 0x44);
            this.btn_sabtctm.Name = "btn_sabtctm";
            this.btn_sabtctm.Size = new Size(0x79, 0x24);
            this.btn_sabtctm.TabIndex = 2;
            this.btn_sabtctm.Text = "ثبت مشتری جدید";
            this.btn_sabtctm.Click += new EventHandler(this.btn_sabtctm_Click);
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.fNameDataGridViewTextBoxColumn, this.lNameDataGridViewTextBoxColumn, this.tPhoneDataGridViewTextBoxColumn });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_0;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(6, 0x73);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            this.dgv_Ctm.RowHeadersVisible = false;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style2;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x26b, 0xc9);
            this.dgv_Ctm.TabIndex = 6;
            this.dgv_Ctm.CellMouseDoubleClick += new DataGridViewCellMouseEventHandler(this.dgv_Ctm_CellMouseDoubleClick);
            this.dgv_Ctm.MouseEnter += new EventHandler(this.dgv_Ctm_MouseEnter);
            this.dgv_Ctm.MouseUp += new MouseEventHandler(this.dgv_Ctm_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 110;
            this.fNameDataGridViewTextBoxColumn.DataPropertyName = "FName";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.fNameDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.fNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.fNameDataGridViewTextBoxColumn.Name = "fNameDataGridViewTextBoxColumn";
            this.fNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.fNameDataGridViewTextBoxColumn.Width = 150;
            this.lNameDataGridViewTextBoxColumn.DataPropertyName = "LName";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lNameDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.lNameDataGridViewTextBoxColumn.HeaderText = "نام خانوادگی";
            this.lNameDataGridViewTextBoxColumn.Name = "lNameDataGridViewTextBoxColumn";
            this.lNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.lNameDataGridViewTextBoxColumn.Width = 150;
            this.tPhoneDataGridViewTextBoxColumn.DataPropertyName = "TPhone";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.tPhoneDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.tPhoneDataGridViewTextBoxColumn.HeaderText = "تلفن";
            this.tPhoneDataGridViewTextBoxColumn.Name = "tPhoneDataGridViewTextBoxColumn";
            this.tPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.tPhoneDataGridViewTextBoxColumn.Width = 160;
            this.bindingSource_0.DataMember = "Customers";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox2.Controls.Add(this.labelX1);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btn_sabtctm);
            this.groupBox2.Controls.Add(this.txt_CtmName);
            this.groupBox2.Controls.Add(this.dgv_Ctm);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(7, 6);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x277, 0x146);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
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
            this.labelX1.Font = new Font("B Yekan", 9.4f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(150, 0x40);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x1db, 0x2d);
            this.labelX1.TabIndex = 11;
            this.labelX1.Text = "برای انتخاب مشتری و بازگشت به صفحه ثبت سفارش بر روی مشتری مورد نظر دوبار کلیک کنید.در صورت نیاز به ثبت مشتری جدید می توانید از دکمه ثبت مشتری جدید استفاده نمایید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.customersTableAdapter_0.ClearBeforeFill = true;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xf5, 0x152);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 4;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Select.Cursor = Cursors.Hand;
            this.btn_Select.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Select.Location = new Point(0x146, 0x152);
            this.btn_Select.Name = "btn_Select";
            this.btn_Select.Size = new Size(0x4b, 0x1f);
            this.btn_Select.TabIndex = 3;
            this.btn_Select.Text = "انتخاب";
            this.btn_Select.Click += new EventHandler(this.btn_Select_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x287, 0x175);
            base.ControlBox = false;
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Select);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Selectctm";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتخاب مشتری";
            base.Load += new EventHandler(this.Frm_Selectctm_Load);
            base.MouseClick += new MouseEventHandler(this.dyCrhAsWyUJ);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_sabtctm.EndInit();
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Select.EndInit();
            base.ResumeLayout(false);
        }

        public string Datactmphone
        {
            get
            {
                return this.string_0;
            }
            set
            {
                this.string_0 = value;
            }
        }
    }
}

