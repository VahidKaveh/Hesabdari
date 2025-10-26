namespace TakHesab
{
    using DevComponents.DotNetBar.Controls;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Rprpardakht : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_rprbardasht;
        private Class2 class2_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewX dgv_list;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private StiReportDataSource othersetBindingSource;
        private StiReportDataSource othersetBindingSource_1;
        private StiReportDataSource othersetBindingSource_2;
        private RadButton radButton1;
        private DataGridViewTextBoxColumn rpridDataGridViewTextBoxColumn;
        private StiReport stiReport_0;
        private string string_0;
        private TextBox textBox1;
        private StiReportDataSource textBox1_1;
        private StiReportDataSource textBox1_2;
        private OthersetTableAdapter tfurJrKgUua;

        public Frm_Rprpardakht()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_rprbardasht_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from Otherset where Rprid Like '" + this.string_0 + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.databaseDataSet_0.Otherset.Clear();
                adapter.Fill(this.databaseDataSet_0.Otherset);
                this.stiReport_0.Dispose();
                this.stiReport_0.Load(Application.StartupPath + @"\ReportRpr.mrt");
                this.stiReport_0.RegData(this.databaseDataSet_0.Otherset);
                this.stiReport_0.Show();
            }
            catch
            {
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

        private void Frm_Rprpardakht_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Rprpardakht_Load(object sender, EventArgs e)
        {
            try
            {
                this.tfurJrKgUua.Fill(this.databaseDataSet_0.Otherset);
                this.bindingSource_0.Filter = string.Format("Convert(Rprid, 'System.String') LIKE '" + this.string_0 + "' ", new object[0]);
                string str = this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID= " + this.string_0 + " ");
                this.textBox1.Text = str;
                this.dgv_list.Sort(this.dgv_list.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Rprpardakht));
            this.dgv_list = new DataGridViewX();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.rpridDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.btn_rprbardasht = new RadButton();
            this.stiReport_0 = new StiReport();
            this.othersetBindingSource = new StiReportDataSource("othersetBindingSource", this.bindingSource_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.textBox1 = new TextBox();
            this.textBox1_1 = new StiReportDataSource("textBox1", this.textBox1);
            this.othersetBindingSource_1 = new StiReportDataSource("othersetBindingSource", this.bindingSource_0);
            this.tfurJrKgUua = new OthersetTableAdapter();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.othersetBindingSource_2 = new StiReportDataSource("othersetBindingSource", this.bindingSource_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.textBox1_2 = new StiReportDataSource("textBox1", this.textBox1);
            this.radButton1 = new RadButton();
            ((ISupportInitialize) this.dgv_list).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_rprbardasht.BeginInit();
            this.radButton1.BeginInit();
            base.SuspendLayout();
            this.dgv_list.AllowUserToAddRows = false;
            this.dgv_list.AllowUserToDeleteRows = false;
            this.dgv_list.AllowUserToResizeColumns = false;
            this.dgv_list.AllowUserToResizeRows = false;
            this.dgv_list.AutoGenerateColumns = false;
            this.dgv_list.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_list.BackgroundColor = Color.Lavender;
            this.dgv_list.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_list.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.rpridDataGridViewTextBoxColumn, this.namemodelDataGridViewTextBoxColumn, this.date1DataGridViewTextBoxColumn });
            this.dgv_list.DataSource = this.bindingSource_0;
            style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            style.BackColor = SystemColors.Window;
            style.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.ControlText;
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.ControlText;
            style.WrapMode = DataGridViewTriState.False;
            this.dgv_list.DefaultCellStyle = style;
            this.dgv_list.GridColor = Color.FromArgb(0xd0, 0xd7, 0xe5);
            this.dgv_list.Location = new Point(6, 0x11);
            this.dgv_list.Margin = new Padding(4, 5, 4, 5);
            this.dgv_list.MultiSelect = false;
            this.dgv_list.Name = "dgv_list";
            this.dgv_list.ReadOnly = true;
            this.dgv_list.RightToLeft = RightToLeft.Yes;
            this.dgv_list.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_list.Size = new Size(0x1f5, 0x131);
            this.dgv_list.TabIndex = 0;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.rpridDataGridViewTextBoxColumn.DataPropertyName = "Rprid";
            this.rpridDataGridViewTextBoxColumn.HeaderText = "کد تعمیرکار";
            this.rpridDataGridViewTextBoxColumn.Name = "rpridDataGridViewTextBoxColumn";
            this.rpridDataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date1";
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Otherset";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.btn_rprbardasht.Cursor = Cursors.Hand;
            this.btn_rprbardasht.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_rprbardasht.Location = new Point(0x16c, 330);
            this.btn_rprbardasht.Name = "btn_rprbardasht";
            this.btn_rprbardasht.Size = new Size(0x8f, 0x1a);
            this.btn_rprbardasht.TabIndex = 5;
            this.btn_rprbardasht.Text = "مشاهده و چاپ گزارش";
            this.btn_rprbardasht.Click += new EventHandler(this.btn_rprbardasht_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.othersetBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportDataSources.Add(this.textBox1_1);
            this.stiReport_0.ReportGuid = "fd3a920708e9426882af4b3c448d910f";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.othersetBindingSource.Item = this.bindingSource_0;
            this.othersetBindingSource.Name = "othersetBindingSource";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.textBox1.Location = new Point(0x2aa, 370);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(0x7f, 0x1d);
            this.textBox1.TabIndex = 6;
            this.textBox1_1.Item = this.textBox1;
            this.textBox1_1.Name = "textBox1";
            this.othersetBindingSource_1.Item = this.bindingSource_0;
            this.othersetBindingSource_1.Name = "othersetBindingSource";
            this.tfurJrKgUua.ClearBeforeFill = true;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.othersetBindingSource_2.Item = this.bindingSource_0;
            this.othersetBindingSource_2.Name = "othersetBindingSource";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.textBox1_2.Item = this.textBox1;
            this.textBox1_2.Name = "textBox1";
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(6, 330);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0xa5, 0x1a);
            this.radButton1.TabIndex = 6;
            this.radButton1.Text = "حذف و برگشت وجه به صندوق";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            base.AutoScaleDimensions = new SizeF(9f, 21f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x203, 0x16a);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.btn_rprbardasht);
            base.Controls.Add(this.dgv_list);
            this.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.KeyPreview = true;
            base.Margin = new Padding(4, 5, 4, 5);
            base.MaximizeBox = false;
            base.Name = "Frm_Rprpardakht";
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "لیست اجرت های پرداخت شده به تعمیرکار توسط مدیر تعمیرگاه";
            base.Load += new EventHandler(this.Frm_Rprpardakht_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Rprpardakht_KeyDown);
            ((ISupportInitialize) this.dgv_list).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_rprbardasht.EndInit();
            this.radButton1.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 2) && (e.RowIndex != this.dgv_list.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            if (this.dgv_list.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سطرها را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                object obj2 = this.dgv_list.CurrentRow.Cells[0].Value;
                object obj3 = this.dgv_list.CurrentRow.Cells[1].Value;
                double num = System.Convert.ToDouble(this.dgv_list.CurrentRow.Cells[2].Value);
                string str = "";
                str = "واریز به صندوق بابت برگشت پرداختی به تعمیرکار- کد تعمیرکار: " + obj3;
                int num2 = 0;
                int num3 = 0;
                do
                {
                    num2++;
                    SqlTransaction transaction = null;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand command = new SqlCommand {
                        Connection = connection
                    };
                    connection.Open();
                    transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                    SqlDataReader reader = null;
                    try
                    {
                        double num4 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num4 = System.Convert.ToDouble(reader["TMoney"].ToString());
                        }
                        reader.Close();
                        double num5 = System.Convert.ToDouble(num4) + num;
                        command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num5) + "'  WHERE ID= 1 ";
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        double num6 = 0.0;
                        int num7 = 0;
                        reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num7 = System.Convert.ToInt32(reader[0]);
                        }
                        reader.Close();
                        if (num7 > 0)
                        {
                            string str2 = "";
                            double num8 = 0.0;
                            try
                            {
                                reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    str2 = reader[0].ToString();
                                }
                                reader.Close();
                                reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num8 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                }
                                reader.Close();
                            }
                            catch
                            {
                                num8 = 0.0;
                            }
                            num6 = (System.Convert.ToDouble(num) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num8);
                        }
                        PersianCalendar calendar = new PersianCalendar();
                        string str3 = "";
                        string str4 = "";
                        int month = calendar.GetMonth(DateTime.Now);
                        int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                        if (month < 10)
                        {
                            str3 = "0";
                        }
                        if (dayOfMonth < 10)
                        {
                            str4 = "0";
                        }
                        string str5 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str3, calendar.GetMonth(DateTime.Now), "/", str4, calendar.GetDayOfMonth(DateTime.Now) });
                        string str6 = DateTime.Now.ToString("T");
                        string str7 = "واریز وجه به صندوق فروشگاه";
                        command.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", str5, "', N'-3', '", str, "', '", num, "', 'تراکنش صندوق', '0', '", num6, "', '", 10, "', '", 0, "' )" });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        transaction.Commit();
                        num3 = 1;
                        connection.Close();
                        this.class2_0.method_1("DELETE FROM otherset where id=" + obj2 + " ");
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                        try
                        {
                            this.tfurJrKgUua.Fill(this.databaseDataSet_0.Otherset);
                            this.bindingSource_0.Filter = string.Format("Convert(Rprid, 'System.String') LIKE '" + this.string_0 + "' ", new object[0]);
                            string str8 = this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID= " + this.string_0 + " ");
                            this.textBox1.Text = str8;
                            this.dgv_list.Sort(this.dgv_list.Columns[0], ListSortDirection.Ascending);
                        }
                        catch
                        {
                        }
                        MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
                    }
                    catch (Exception exception)
                    {
                        try
                        {
                            if (transaction != null)
                            {
                                transaction.Rollback();
                            }
                        }
                        catch
                        {
                        }
                        connection.Close();
                        if (num2 > 5)
                        {
                            num3 = 1;
                            MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                        }
                    }
                }
                while (num3 == 0);
            }
        }

        public string Datarprid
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

