namespace Mobile_Accounting
{
    using Stimulsoft.Report;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Pos : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private RadButton btn_bardasht;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private RadButton btn_jadid;
        private RadButton btn_Variz;
        private Cash1TableAdapter cash1TableAdapter_0;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private Class2 class2_0;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Ctm;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private RadButton radButton1;
        private RadButton radButton2;
        private RadButton radButton3;
        private StiReport stiReport_0;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn TMoney;

        public Frm_Pos()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_Pos_MouseWheel);
        }

        private void btn_bardasht_Click(object sender, EventArgs e)
        {
            new Frm_Sbtposhesab4().ShowDialog();
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_Ctm.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یک حساب را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (MessageBox.Show("آیا برای حذف این حساب مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                try
                {
                    this.class2_0.method_1("DELETE FROM Cash1 where ID=" + System.Convert.ToString(this.dgv_Ctm.CurrentRow.Cells[0].Value) + " ");
                    this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
                    try
                    {
                        this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                        this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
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
                MessageBox.Show("لطفا حساب مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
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

        private void btn_jadid_Click(object sender, EventArgs e)
        {
            new Frm_Sbtposhesab().ShowDialog();
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_Variz_Click(object sender, EventArgs e)
        {
            new Frm_Sbtposhesab6().ShowDialog();
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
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

        private void Frm_Pos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Pos_Load(object sender, EventArgs e)
        {
            this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void Frm_Pos_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void Frm_Pos_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Ctm.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Pos));
            this.dgv_Ctm = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.TMoney = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.groupBox2 = new GroupBox();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.btn_jadid = new RadButton();
            this.radButton1 = new RadButton();
            this.radButton2 = new RadButton();
            this.radButton3 = new RadButton();
            this.stiReport_0 = new StiReport();
            this.btn_bardasht = new RadButton();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.cash1TableAdapter_0 = new Cash1TableAdapter();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.btn_Variz = new RadButton();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_jadid.BeginInit();
            this.radButton1.BeginInit();
            this.radButton2.BeginInit();
            this.radButton3.BeginInit();
            this.btn_bardasht.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            this.btn_Variz.BeginInit();
            base.SuspendLayout();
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
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.TMoney });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_1;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(6, 0x11);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style2;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x2d5, 0x12f);
            this.dgv_Ctm.TabIndex = 6;
            this.dgv_Ctm.MouseEnter += new EventHandler(this.dgv_Ctm_MouseEnter);
            this.dgv_Ctm.MouseUp += new MouseEventHandler(this.dgv_Ctm_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 70;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "شماره حساب";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.Width = 250;
            this.TMoney.DataPropertyName = "TMoney";
            this.TMoney.HeaderText = "موجودی حساب";
            this.TMoney.Name = "TMoney";
            this.TMoney.ReadOnly = true;
            this.TMoney.Width = 250;
            this.bindingSource_1.DataMember = "Cash1";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox2.Controls.Add(this.dgv_Ctm);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(6, 9);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x2e2, 0x146);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x270, 450);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1f);
            this.btn_Edit.TabIndex = 7;
            this.btn_Edit.Text = "ویرایش";
            this.btn_Edit.Visible = false;
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(-61, 450);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x53, 0x1f);
            this.btn_Delete.TabIndex = 8;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Visible = false;
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(6, 0x15b);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_jadid.Cursor = Cursors.Hand;
            this.btn_jadid.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_jadid.Location = new Point(0x29b, 0x15b);
            this.btn_jadid.Name = "btn_jadid";
            this.btn_jadid.Size = new Size(0x4b, 0x1f);
            this.btn_jadid.TabIndex = 8;
            this.btn_jadid.Text = "جدید";
            this.btn_jadid.Click += new EventHandler(this.btn_jadid_Click);
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x215, 0x15b);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x81, 0x1f);
            this.radButton1.TabIndex = 9;
            this.radButton1.Text = "انتقال وجه بین حساب ها";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x18f, 0x15b);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x81, 0x1f);
            this.radButton2.TabIndex = 10;
            this.radButton2.Text = "انتقال وجه به صندوق";
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.radButton3.Cursor = Cursors.Hand;
            this.radButton3.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton3.Location = new Point(0x56, 0x15b);
            this.radButton3.Name = "radButton3";
            this.radButton3.Size = new Size(0x6a, 0x1f);
            this.radButton3.TabIndex = 9;
            this.radButton3.Text = "مشاهده تراکنش ها";
            this.radButton3.Click += new EventHandler(this.radButton3_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "c7477017ac4344ff857934410127df46";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.btn_bardasht.Cursor = Cursors.Hand;
            this.btn_bardasht.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_bardasht.Location = new Point(0xc5, 0x15b);
            this.btn_bardasht.Name = "btn_bardasht";
            this.btn_bardasht.Size = new Size(0x6a, 0x1f);
            this.btn_bardasht.TabIndex = 11;
            this.btn_bardasht.Text = "برداشت از حساب";
            this.btn_bardasht.Click += new EventHandler(this.btn_bardasht_Click);
            this.bindingSource_0.DataMember = "Customers";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.customersTableAdapter_0.ClearBeforeFill = true;
            this.cash1TableAdapter_0.ClearBeforeFill = true;
            this.bindingSource_2.DataMember = "CashAccount";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            this.btn_Variz.Cursor = Cursors.Hand;
            this.btn_Variz.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Variz.Location = new Point(0x134, 0x15b);
            this.btn_Variz.Name = "btn_Variz";
            this.btn_Variz.Size = new Size(0x56, 0x1f);
            this.btn_Variz.TabIndex = 12;
            this.btn_Variz.Text = "واریز به حساب";
            this.btn_Variz.Click += new EventHandler(this.btn_Variz_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2ed, 0x180);
            base.Controls.Add(this.btn_Variz);
            base.Controls.Add(this.btn_bardasht);
            base.Controls.Add(this.radButton3);
            base.Controls.Add(this.radButton2);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_jadid);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Pos";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت و مشاهده شماره حسابهای متصل به دستگاه کارت خوان";
            base.Load += new EventHandler(this.Frm_Pos_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Pos_KeyDown);
            base.MouseClick += new MouseEventHandler(this.Frm_Pos_MouseClick);
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_jadid.EndInit();
            this.radButton1.EndInit();
            this.radButton2.EndInit();
            this.radButton3.EndInit();
            this.btn_bardasht.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            this.btn_Variz.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            new Frm_Sbtposhesab1().ShowDialog();
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            new Frm_Sbtposhesab2().ShowDialog();
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void radButton3_Click(object sender, EventArgs e)
        {
            new Frm_Sbtposhesab5().ShowDialog();
            this.cash1TableAdapter_0.Fill(this.databaseDataSet_0.Cash1);
            try
            {
                this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '99999' ", new object[0]);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

