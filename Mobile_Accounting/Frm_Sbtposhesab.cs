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

    public class Frm_Sbtposhesab : Form
    {
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private Label label1;
        private Label label3;
        private DataGridViewTextBoxColumn lNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private TextBox txt_hesab;
        private TextBox txt_Name;

        public Frm_Sbtposhesab()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_Name.Text == "") | (this.txt_hesab.Text == ""))
                {
                    MessageBox.Show("لطفا تمامی فیلدها را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    string str = this.txt_Name.Text + "-" + this.txt_hesab.Text;
                    this.class2_0.method_1(string.Concat(new object[] { "insert into Cash1 (TMoney, Rprmanid, Number1, Tick1, Text1) VALUES (N'0', N'99999', N'99999', N'", 0, "', N'", str, "')" }));
                    MessageBox.Show("ثبت با موفقيت انجام گرديد");
                    base.Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_Sbtposhesab_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Sbtposhesab_Load(object sender, EventArgs e)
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
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Sbtposhesab));
            this.label1 = new Label();
            this.label3 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_hesab = new TextBox();
            this.txt_Name = new TextBox();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.lNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.groupBox1.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x224, 0x1f);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x38, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام بانک:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x13d, 0x1f);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x51, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "شماره حساب:";
            this.groupBox1.Controls.Add(this.txt_hesab);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(3, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x264, 70);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.txt_hesab.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hesab.Location = new Point(30, 0x1b);
            this.txt_hesab.Name = "txt_hesab";
            this.txt_hesab.RightToLeft = RightToLeft.No;
            this.txt_hesab.Size = new Size(0x116, 0x1d);
            this.txt_hesab.TabIndex = 3;
            this.txt_hesab.TextAlign = HorizontalAlignment.Right;
            this.txt_hesab.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_hesab.KeyPress += new KeyPressEventHandler(this.txt_hesab_KeyPress);
            this.txt_Name.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0x197, 0x1b);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0x87, 0x1d);
            this.txt_Name.TabIndex = 1;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x138, 0x53);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 5;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xdf, 0x53);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 6;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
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
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x26b, 0x79);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Sbtposhesab";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت شماره حساب های متصل به دستگاه کارت خوان";
            base.Load += new EventHandler(this.Frm_Sbtposhesab_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Sbtposhesab_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_hesab_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Name_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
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

