namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Engine;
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

    public class Frm_Sbtposhesab5 : Form
    {
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_Sabt;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private Class2 class2_0;
        private ComboBox cmb_from;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DatabaseDataSet databaseDataSet_1;
        private DataGridView dataGridView1;
        private DateTimeSelector dateTimeSelector1;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private Label label1;
        private Label label15;
        private Label label3;
        private StiReport stiReport_0;
        private string string_0;
        private string string_1;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private DateTimeSelector txt_Date;
        private DataGridViewTextBoxColumn UaNefLhGlc;

        public Frm_Sbtposhesab5()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if ((((this.txt_Date.Text == "") | (this.txt_Date == null)) | (this.dateTimeSelector1.Text == "")) | (this.dateTimeSelector1 == null))
            {
                MessageBox.Show("لطفا محدوده زمانی محاسبه گزارش را انتخاب نمایید");
            }
            else
            {
                string text = this.txt_Date.GetText("yyyy/MM/dd");
                string str2 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                if ((this.cmb_from.Text == "") | (this.cmb_from.Text == null))
                {
                    MessageBox.Show("لطفا حساب موردنظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    try
                    {
                        string str3 = this.cmb_from.Text;
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from CashAccount where Text1 LIKE N'" + str3 + "' And Tick1 = 1 And Date_1 BETWEEN '" + text + "' And '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection.Open();
                        adapter.Fill(dataTable);
                        connection.Close();
                        this.databaseDataSet_0.CashAccount.Clear();
                        adapter.Fill(this.databaseDataSet_0.CashAccount);
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\DPPos2ReportA4.mrt");
                        (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = "گزارش حساب:  " + str3 + "   از" + text + "  تا" + str2;
                        this.stiReport_0.RegData(this.databaseDataSet_0.CashAccount);
                        this.stiReport_0.Show();
                    }
                    catch (Exception exception)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
        }

        private void cmb_from_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_from.Text != "")
            {
                this.string_1 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_from.Text + "'").ToString();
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

        private void Frm_Sbtposhesab5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Sbtposhesab5_Load(object sender, EventArgs e)
        {
            try
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'99999'", this.cmb_from);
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
                this.string_0 = str3;
            }
            catch
            {
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Sbtposhesab5));
            this.groupBox1 = new GroupBox();
            this.groupBox2 = new GroupBox();
            this.groupBox3 = new GroupBox();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.label1 = new Label();
            this.groupBox4 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label15 = new Label();
            this.cmb_from = new ComboBox();
            this.label3 = new Label();
            this.btn_Sabt = new RadButton();
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.UaNefLhGlc = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.stiReport_0 = new StiReport();
            this.databaseDataSet_1 = new DatabaseDataSet();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.btn_Sabt.BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.databaseDataSet_1.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.cmb_from);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(3, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x13f, 0xc0);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(8, 0x36);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xe2, 0x84);
            this.groupBox2.TabIndex = 0x36;
            this.groupBox2.TabStop = false;
            this.groupBox3.Controls.Add(this.dateTimeSelector1);
            this.groupBox3.Controls.Add(this.label1);
            this.groupBox3.Location = new Point(6, 0x43);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0xd3, 0x34);
            this.groupBox3.TabIndex = 0x22;
            this.groupBox3.TabStop = false;
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(6, 0x11);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            this.dateTimeSelector1.Size = new Size(0x90, 0x1d);
            this.dateTimeSelector1.TabIndex = 0x2c;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x9c, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(50, 0x15);
            this.label1.TabIndex = 0x20;
            this.label1.Text = "تا تاریخ:";
            this.groupBox4.Controls.Add(this.txt_Date);
            this.groupBox4.Controls.Add(this.label15);
            this.groupBox4.Location = new Point(6, 13);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0xd3, 0x34);
            this.groupBox4.TabIndex = 0x21;
            this.groupBox4.TabStop = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(6, 0x11);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x90, 0x1d);
            this.txt_Date.TabIndex = 0x2c;
            this.txt_Date.UsePersianFormat = true;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x9c, 20);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.cmb_from.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_from.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_from.FormattingEnabled = true;
            this.cmb_from.Location = new Point(8, 0x1b);
            this.cmb_from.Name = "cmb_from";
            this.cmb_from.Size = new Size(0xe2, 0x1a);
            this.cmb_from.TabIndex = 0x35;
            this.cmb_from.SelectedIndexChanged += new EventHandler(this.cmb_from_SelectedIndexChanged);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xef, 0x1d);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x4e, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "شماره حساب:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x70, 0xd0);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(100, 0x1f);
            this.btn_Sabt.TabIndex = 5;
            this.btn_Sabt.Text = "مشاهده گزارش";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.fNameDataGridViewTextBoxColumn, this.UaNefLhGlc, this.tPhoneDataGridViewTextBoxColumn, this.addressDataGridViewTextBoxColumn });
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
            this.UaNefLhGlc.DataPropertyName = "LName";
            this.UaNefLhGlc.HeaderText = "LName";
            this.UaNefLhGlc.Name = "lNameDataGridViewTextBoxColumn";
            this.UaNefLhGlc.ReadOnly = true;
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
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "d64c6102afb64546a4984a9cd01a6b55";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.databaseDataSet_1.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_1.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_1.DataMember = "CashAccount";
            this.bindingSource_1.DataSource = this.databaseDataSet_1;
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x145, 0xf3);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Sbtposhesab5";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش حساب";
            base.Load += new EventHandler(this.Frm_Sbtposhesab5_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Sbtposhesab5_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.btn_Sabt.EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.databaseDataSet_1.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            base.Close();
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

