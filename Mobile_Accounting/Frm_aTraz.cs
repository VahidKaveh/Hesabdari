namespace Mobile_Accounting
{
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_aTraz : Form
    {
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_mohasebe;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_12;
        private StiReportDataSource DatabaseDataSet_13;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn forDataGridViewTextBoxColumn;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label6;
        private LiabilityCreditTableAdapter liabilityCreditTableAdapter_0;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn receiptDataGridViewCheckBoxColumn;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn;

        public Frm_aTraz()
        {
            Class16.AhRyqQNzr6TmT();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_aTraz_MouseWheel);
        }

        private void btn_mohasebe_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand();
                new SqlCommand();
                selectCommand.CommandText = "select * from CashAccount where Tick1 = 0 ";
                selectCommand.CommandType = CommandType.Text;
                selectCommand.Connection = connection;
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.databaseDataSet_0.CashAccount.Clear();
                this.databaseDataSet_0.LiabilityCredit.Clear();
                adapter.Fill(this.databaseDataSet_0.CashAccount);
                this.stiReport_0.Dispose();
                this.stiReport_0.Load(Application.StartupPath + @"\1testtest.mrt");
                (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = "گزارش کل تراکنش های صندوق";
                this.stiReport_0.RegData(this.databaseDataSet_0.CashAccount);
                this.stiReport_0.Show();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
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

        private void Frm_aTraz_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_aTraz_Load(object sender, EventArgs e)
        {
            this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
            try
            {
                SqlConnection connection = new SqlConnection(Class2.string_1);
                try
                {
                    using (connection = new SqlConnection(Class2.string_1))
                    {
                        SqlCommand command = new SqlCommand("UPDATE CashAccount SET Tick1 = N'" + 0 + "',Text1= N''  WHERE Tick1 is null   ; ", connection);
                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                catch
                {
                    connection.Close();
                }
            }
            catch
            {
            }
        }

        private void Frm_aTraz_MouseWheel(object sender, MouseEventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_aTraz));
            this.groupBox4 = new GroupBox();
            this.btn_mohasebe = new RadButton();
            this.label6 = new Label();
            this.stiReport_0 = new StiReport();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.receiptDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.typeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.liabilityCreditTableAdapter_0 = new LiabilityCreditTableAdapter();
            this.stiReport_1 = new StiReport();
            this.groupBox4.SuspendLayout();
            this.btn_mohasebe.BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            base.SuspendLayout();
            this.groupBox4.Controls.Add(this.btn_mohasebe);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(5, 13);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x319, 0xdb);
            this.groupBox4.TabIndex = 0x12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "گزارش کل تراکنش های صندوق";
            this.btn_mohasebe.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_mohasebe.Cursor = Cursors.Hand;
            this.btn_mohasebe.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_mohasebe.Location = new Point(0x123, 180);
            this.btn_mohasebe.Name = "btn_mohasebe";
            this.btn_mohasebe.Size = new Size(0xcc, 0x1f);
            this.btn_mohasebe.TabIndex = 0x31;
            this.btn_mohasebe.Text = "مشاهده و چاپ گزارش(A4)";
            this.btn_mohasebe.Click += new EventHandler(this.btn_mohasebe_Click);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x107, 220);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x4e, 0x15);
            this.label6.TabIndex = 0x35;
            this.label6.Text = "شماره حساب:";
            this.label6.Visible = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "2b25a06c22ba4ecda0d2ca7a9e822b7d";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.paymentDateDataGridViewTextBoxColumn, this.receiptDataGridViewCheckBoxColumn, this.ctmFullNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.typeDataGridViewTextBoxColumn, this.forDataGridViewTextBoxColumn });
            this.dataGridView1.DataSource = this.bindingSource_1;
            this.dataGridView1.Location = new Point(0x1c8, 0x164);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new Size(0x138, 0x53);
            this.dataGridView1.TabIndex = 0x13;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.receiptDataGridViewCheckBoxColumn.DataPropertyName = "Receipt";
            this.receiptDataGridViewCheckBoxColumn.HeaderText = "Receipt";
            this.receiptDataGridViewCheckBoxColumn.Name = "receiptDataGridViewCheckBoxColumn";
            this.receiptDataGridViewCheckBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "Amount";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.typeDataGridViewTextBoxColumn.DataPropertyName = "Type";
            this.typeDataGridViewTextBoxColumn.HeaderText = "Type";
            this.typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            this.typeDataGridViewTextBoxColumn.ReadOnly = true;
            this.forDataGridViewTextBoxColumn.DataPropertyName = "For";
            this.forDataGridViewTextBoxColumn.HeaderText = "For";
            this.forDataGridViewTextBoxColumn.Name = "forDataGridViewTextBoxColumn";
            this.forDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "LiabilityCredit";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.bindingSource_0.DataMember = "CashAccount";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.DatabaseDataSet_5.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_5.Name = "DatabaseDataSet";
            this.DatabaseDataSet_6.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_6.Name = "DatabaseDataSet";
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
            this.DatabaseDataSet_8.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_8.Name = "DatabaseDataSet";
            this.DatabaseDataSet_9.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_9.Name = "DatabaseDataSet";
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.DatabaseDataSet_12.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_12.Name = "DatabaseDataSet";
            this.DatabaseDataSet_13.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_13.Name = "DatabaseDataSet";
            this.liabilityCreditTableAdapter_0.ClearBeforeFill = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportGuid = "7418307441fd4a938d559f2e4dbb45bc";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x323, 0xef);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.groupBox4);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_aTraz";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی وجوه دریافتی/پرداختی";
            base.Load += new EventHandler(this.Frm_aTraz_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_aTraz_KeyDown);
            this.groupBox4.ResumeLayout(false);
            this.btn_mohasebe.EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            base.ResumeLayout(false);
        }
    }
}

