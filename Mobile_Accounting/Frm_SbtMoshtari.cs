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

    public class Frm_SbtMoshtari : Form
    {
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private CheckBox chkbox_gctm;
        private Class2 class2_0;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private TextBox kcKrvUxyElb;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private RadButton LfLrvuuskkQ;
        private DataGridViewTextBoxColumn lNameDataGridViewTextBoxColumn;
        private RadioButton rdb_company;
        private RadioButton rdb_female;
        private RadioButton rdb_male;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private TextBox txt_Family;
        private TextBox txt_Name;
        private TextBox txt_Phone;
        private IContainer vCmrvCnhaf5;

        public Frm_SbtMoshtari()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void chkbox_gctm_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkbox_gctm.Checked)
            {
                this.txt_Name.Text = "مشتری";
                this.txt_Family.Text = "عمومی";
                this.txt_Phone.Focus();
            }
            else
            {
                this.txt_Name.Text = "";
                this.txt_Family.Text = "";
                this.txt_Name.Focus();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.vCmrvCnhaf5 != null))
            {
                this.vCmrvCnhaf5.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_SbtMoshtari_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtMoshtari_Load(object sender, EventArgs e)
        {
            try
            {
                this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
                this.txt_Name.Focus();
            }
            catch
            {
            }
        }

        private void InitializeComponent()
        {
            this.vCmrvCnhaf5 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtMoshtari));
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.chkbox_gctm = new CheckBox();
            this.LfLrvuuskkQ = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.kcKrvUxyElb = new TextBox();
            this.txt_Phone = new TextBox();
            this.txt_Family = new TextBox();
            this.txt_Name = new TextBox();
            this.groupBox2 = new GroupBox();
            this.rdb_company = new RadioButton();
            this.rdb_female = new RadioButton();
            this.rdb_male = new RadioButton();
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.lNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.vCmrvCnhaf5);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.groupBox1.SuspendLayout();
            this.LfLrvuuskkQ.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.groupBox2.SuspendLayout();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x22b, 0x45);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x1c, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x14e, 0x45);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x53, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "*نام خانوادگی:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x8b, 0x45);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x2d, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "*تلفن:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x227, 0x69);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x2c, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "آدرس:";
            this.groupBox1.Controls.Add(this.chkbox_gctm);
            this.groupBox1.Controls.Add(this.LfLrvuuskkQ);
            this.groupBox1.Controls.Add(this.btn_Enseraf);
            this.groupBox1.Controls.Add(this.kcKrvUxyElb);
            this.groupBox1.Controls.Add(this.txt_Phone);
            this.groupBox1.Controls.Add(this.txt_Family);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(3, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x264, 0xb6);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.chkbox_gctm.AutoSize = true;
            this.chkbox_gctm.Location = new Point(0x11f, 0x1d);
            this.chkbox_gctm.Name = "chkbox_gctm";
            this.chkbox_gctm.Size = new Size(0x63, 0x19);
            this.chkbox_gctm.TabIndex = 8;
            this.chkbox_gctm.Text = "مشتری عمومی";
            this.chkbox_gctm.UseVisualStyleBackColor = true;
            this.chkbox_gctm.CheckedChanged += new EventHandler(this.chkbox_gctm_CheckedChanged);
            this.LfLrvuuskkQ.Cursor = Cursors.Hand;
            this.LfLrvuuskkQ.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.LfLrvuuskkQ.Location = new Point(0x66, 0x91);
            this.LfLrvuuskkQ.Name = "btn_Sabt";
            this.LfLrvuuskkQ.Size = new Size(0x53, 0x1f);
            this.LfLrvuuskkQ.TabIndex = 5;
            this.LfLrvuuskkQ.Text = "ثبت";
            this.LfLrvuuskkQ.Click += new EventHandler(this.LfLrvuuskkQ_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(13, 0x91);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 6;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.kcKrvUxyElb.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.kcKrvUxyElb.Location = new Point(13, 0x65);
            this.kcKrvUxyElb.Name = "txt_Address";
            this.kcKrvUxyElb.Size = new Size(0x218, 0x1d);
            this.kcKrvUxyElb.TabIndex = 4;
            this.kcKrvUxyElb.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Phone.Location = new Point(13, 0x42);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.RightToLeft = RightToLeft.No;
            this.txt_Phone.Size = new Size(0x7e, 0x1d);
            this.txt_Phone.TabIndex = 3;
            this.txt_Phone.TextAlign = HorizontalAlignment.Right;
            this.txt_Phone.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_Family.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Family.Location = new Point(190, 0x42);
            this.txt_Family.Name = "txt_Family";
            this.txt_Family.Size = new Size(0x8e, 0x1d);
            this.txt_Family.TabIndex = 2;
            this.txt_Family.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Name.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(430, 0x42);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0x77, 0x1d);
            this.txt_Name.TabIndex = 1;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.groupBox2.Controls.Add(this.rdb_company);
            this.groupBox2.Controls.Add(this.rdb_female);
            this.groupBox2.Controls.Add(this.rdb_male);
            this.groupBox2.Location = new Point(0x189, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xc4, 0x31);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.rdb_company.AutoSize = true;
            this.rdb_company.Location = new Point(7, 0x10);
            this.rdb_company.Name = "rdb_company";
            this.rdb_company.Size = new Size(60, 0x19);
            this.rdb_company.TabIndex = 40;
            this.rdb_company.TabStop = true;
            this.rdb_company.Text = "شرکت";
            this.rdb_company.UseVisualStyleBackColor = true;
            this.rdb_company.CheckedChanged += new EventHandler(this.rdb_company_CheckedChanged);
            this.rdb_female.AutoSize = true;
            this.rdb_female.Location = new Point(0x4e, 0x10);
            this.rdb_female.Name = "rdb_female";
            this.rdb_female.Size = new Size(50, 0x19);
            this.rdb_female.TabIndex = 8;
            this.rdb_female.Text = "خانم";
            this.rdb_female.UseVisualStyleBackColor = true;
            this.rdb_male.AutoSize = true;
            this.rdb_male.Checked = true;
            this.rdb_male.Location = new Point(0x89, 0x10);
            this.rdb_male.Name = "rdb_male";
            this.rdb_male.Size = new Size(50, 0x19);
            this.rdb_male.TabIndex = 7;
            this.rdb_male.TabStop = true;
            this.rdb_male.Text = "آقای";
            this.rdb_male.UseVisualStyleBackColor = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.fNameDataGridViewTextBoxColumn, this.lNameDataGridViewTextBoxColumn, this.tPhoneDataGridViewTextBoxColumn, this.addressDataGridViewTextBoxColumn });
            this.dataGridView1.DataSource = this.bindingSource_0;
            this.dataGridView1.Location = new Point(0x26, 0x151);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new Size(0x21e, 0x31);
            this.dataGridView1.TabIndex = 0x27;
            this.dataGridView1.TabStop = false;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.fNameDataGridViewTextBoxColumn.DataPropertyName = "FName";
            this.fNameDataGridViewTextBoxColumn.HeaderText = "FName";
            this.fNameDataGridViewTextBoxColumn.Name = "fNameDataGridViewTextBoxColumn";
            this.fNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.lNameDataGridViewTextBoxColumn.DataPropertyName = "LName";
            this.lNameDataGridViewTextBoxColumn.HeaderText = "LName";
            this.lNameDataGridViewTextBoxColumn.Name = "lNameDataGridViewTextBoxColumn";
            this.lNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.tPhoneDataGridViewTextBoxColumn.DataPropertyName = "TPhone";
            this.tPhoneDataGridViewTextBoxColumn.HeaderText = "TPhone";
            this.tPhoneDataGridViewTextBoxColumn.Name = "tPhoneDataGridViewTextBoxColumn";
            this.tPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "Address";
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            this.addressDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Customers";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.customersTableAdapter_0.ClearBeforeFill = true;
            base.AcceptButton = this.LfLrvuuskkQ;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x26b, 0xbf);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtMoshtari";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت مشتری جدید";
            base.Load += new EventHandler(this.Frm_SbtMoshtari_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtMoshtari_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.LfLrvuuskkQ.EndInit();
            this.btn_Enseraf.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void LfLrvuuskkQ_Click(object sender, EventArgs e)
        {
            try
            {
                string str = "";
                if (this.rdb_male.Checked)
                {
                    str = "آقای";
                }
                if (this.rdb_female.Checked)
                {
                    str = "خانم";
                }
                if (this.rdb_company.Checked)
                {
                    str = "شرکت";
                }
                if ((this.txt_Family.Text == "") | (this.txt_Phone.Text == ""))
                {
                    MessageBox.Show("لطفا فیلدهای ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    if (this.rdb_company.Checked)
                    {
                        this.txt_Family.Text = "";
                    }
                    this.bindingSource_0.Filter = string.Format("TPhone LIKE '" + this.txt_Phone.Text + "'", new object[0]);
                    if (this.dataGridView1.Rows.Count == 0)
                    {
                        this.class2_0.method_1("insert into Customers (FName, LName, TPhone, Address, Text1) VALUES (N'" + this.txt_Name.Text + "', N'" + this.txt_Family.Text + "', '" + this.txt_Phone.Text + "', N'" + this.kcKrvUxyElb.Text + "', '" + str + "')");
                        if (Class1.string_1 != "NO")
                        {
                            MessageBox.Show("ثبت مشتری جدید با موفقيت انجام گرديد");
                        }
                        if (this.int_0 == 1)
                        {
                            Class1.string_2 = this.txt_Name.Text + " " + this.txt_Family.Text + "-" + this.txt_Phone.Text;
                            Class1.string_12 = this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + Class1.string_2 + "'");
                            Class1.string_1 = "Yes";
                            base.Close();
                        }
                    }
                    else
                    {
                        this.bindingSource_0.Filter = string.Format("TPhone LIKE ''", new object[0]);
                        this.bindingSource_0.Filter = string.Format("FName LIKE '" + this.txt_Name.Text + "' And LName LIKE '" + this.txt_Family.Text + "' And TPhone LIKE '" + this.txt_Phone.Text + "'", new object[0]);
                        if (this.dataGridView1.Rows.Count != 0)
                        {
                            goto Label_04B2;
                        }
                        if (MessageBox.Show(" شماره تلفنی که برای این مشتری وارد نموده اید قبلا ثبت گریده است.آیا مایل به ثبت این مشتری هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) != DialogResult.Yes)
                        {
                            return;
                        }
                        this.class2_0.method_1("insert into Customers (FName, LName, TPhone, Address, Text1) VALUES (N'" + this.txt_Name.Text + "', N'" + this.txt_Family.Text + "', '" + this.txt_Phone.Text + "', N'" + this.kcKrvUxyElb.Text + "', '" + str + "')");
                        if (Class1.string_1 != "NO")
                        {
                            MessageBox.Show("ثبت مشتری جدید با موفقيت انجام گرديد");
                        }
                        if (this.int_0 == 1)
                        {
                            Class1.string_2 = this.txt_Name.Text + " " + this.txt_Family.Text + "-" + this.txt_Phone.Text;
                            Class1.string_12 = this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + Class1.string_2 + "'");
                            Class1.string_1 = "Yes";
                            base.Close();
                        }
                    }
                    this.chkbox_gctm.Checked = false;
                    this.txt_Name.Text = "";
                    this.txt_Family.Text = "";
                    this.txt_Phone.Text = "";
                    this.kcKrvUxyElb.Text = "";
                    this.txt_Name.Focus();
                    this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
                    this.bindingSource_0.Filter = string.Format("TPhone LIKE '%%'", new object[0]);
                }
                return;
            Label_04B2:
                MessageBox.Show("مشتری با این مشخصات قبلا ثبت گردیده است");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void rdb_company_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_company.Checked)
            {
                this.txt_Family.Text = "-";
                this.txt_Family.Enabled = false;
                this.txt_Name.Focus();
            }
        }

        private void txt_Name_Enter(object sender, EventArgs e)
        {
            this.txt_Name.SelectAll();
            this.txt_Family.SelectAll();
            this.txt_Phone.SelectAll();
            this.kcKrvUxyElb.SelectAll();
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        public int Datacheck
        {
            get
            {
                return this.int_0;
            }
            set
            {
                this.int_0 = value;
            }
        }
    }
}

