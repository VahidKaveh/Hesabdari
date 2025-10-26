namespace Mobile_Accounting
{
    using Atf.UI;
    using FarsiLibrary.Win.Controls;
    using FarsiLibrary.Win.Enums;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.Drawing;
    using System.Globalization;
    using System.Threading;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.Properties;

    public class Frm_About : Form
    {
        private BackgroundWorker backgroundWorker_0;
        private BackgroundWorker backgroundWorker_1;
        private DataGridViewTextBoxColumn bestankaramountDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private bool bool_0;
        private Button button1;
        private Button button10;
        private Button button11;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private DateTimeSelector dateTimeSelector1;
        private DateTimeSelector dateTimeSelector2;
        private DataGridViewCheckBoxColumn deliveredDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn deliveredDateDataGridViewTextBoxColumn;
        private FADatePicker faDatePicker1;
        private FADatePicker faDatePicker2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private Label JxNrYiGcyRx;
        private Label label1;
        private Label label2;
        private Label label3;
        private LinkLabel linkLabel1;
        private DataGridViewTextBoxColumn mandehDataGridViewTextBoxColumn;
        private OrdersTableAdapter ordersTableAdapter_0;
        private PictureBox pictureBox1;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private SqlConnection sqlConnection_0;
        private DataGridViewTextBoxColumn takhfifDataGridViewTextBoxColumn;
        private System.Windows.Forms.Timer timer_0;
        private System.Windows.Forms.Timer timer_1;
        private DataGridViewTextBoxColumn totalCostDataGridViewTextBoxColumn;

        public Frm_About()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.bool_0 = true;
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.InitializeComponent();
        }

        private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
        {
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            SqlTransaction transaction = null;
            SqlConnection connection = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand command = new SqlCommand {
                Connection = connection
            };
            connection.Open();
            transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
            double num = 0.0;
            SqlDataReader reader = null;
            try
            {
                string str = "0";
                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                while (reader.Read())
                {
                    str = reader["TMoney"].ToString();
                }
                reader.Close();
                num = Convert.ToDouble(str);
                num = 5000.0 + num;
                command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", num, "'  where ID= ", 1, " " });
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                Thread.Sleep(0xea60);
                num = 1000.0 + num;
                command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", num, "'  where ID= ", 1, " " });
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                transaction.Commit();
                connection.Close();
            }
            catch (Exception exception)
            {
                transaction.Rollback();
                reader.Close();
                connection.Close();
                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید");
            }
        }

        private void backgroundWorker_1_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Richtext1 LIKE '%1395%' ", new object[0]);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            try
            {
                string s = "";
                string str2 = "";
                string str3 = "";
                string str4 = "";
                string str5 = "";
                string str6 = "";
                for (int i = 0; i < this.dataGridView2.Rows.Count; i++)
                {
                    str2 = this.dataGridView2.Rows[i].Cells[1].Value.ToString();
                    s = this.dataGridView2.Rows[i].Cells[0].Value.ToString();
                    str6 = str2.Substring(0, 2);
                    str5 = str2.Substring(3, 2);
                    str4 = str2.Substring(6, 4);
                    str3 = str4 + "/" + str5 + "/" + str6;
                    new Class13.Class14().method_0(string.Concat(new object[] { "update Orders set Richtext1= N'", str3, "' WHERE ID=", int.Parse(s) }));
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlTransaction transaction = null;
                SqlConnection connection = new SqlConnection {
                    ConnectionString = "Data Source=.;Initial Catalog=n_hesabdata;Integrated Security=True"
                };
                SqlCommand command = new SqlCommand {
                    Connection = connection
                };
                connection.Open();
                transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                double num = 0.0;
                string str = "0";
                SqlDataReader reader = null;
                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                while (reader.Read())
                {
                    str = reader["TMoney"].ToString();
                }
                reader.Close();
                num = Convert.ToDouble(str);
                num = 10000.0 + num;
                command.CommandText = string.Concat(new object[] { "update Cash1 set TMoney='", num, "'  where ID= ", 1, " " });
                command.Transaction = transaction;
                command.ExecuteNonQuery();
                transaction.Commit();
                connection.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "11111111111");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
            {
                try
                {
                    string str = this.dataGridView1.Rows[i].Cells[0].Value.ToString();
                    string str2 = this.dataGridView1.Rows[i].Cells[5].Value.ToString();
                    string str3 = this.dataGridView1.Rows[i].Cells[4].Value.ToString();
                    string str4 = this.dataGridView1.Rows[i].Cells[2].Value.ToString();
                    string str5 = this.dataGridView1.Rows[i].Cells[1].Value.ToString();
                    double num2 = Convert.ToDouble(this.dataGridView1.Rows[i].Cells[7].Value);
                    double num3 = Convert.ToDouble(this.dataGridView1.Rows[i].Cells[6].Value);
                    double num4 = Convert.ToDouble(this.dataGridView1.Rows[i].Cells[8].Value);
                    double num5 = Convert.ToDouble(this.dataGridView1.Rows[i].Cells[9].Value);
                    if (Convert.ToBoolean(this.dataGridView1.Rows[i].Cells[3].Value))
                    {
                        if (num2 > 0.0)
                        {
                            string str6 = "پیش پرداخت سفارش شماره " + str;
                            this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", str5, "', N'0', '", num2, "', N'", str4, "', '", str2, "', '", str6, "')" }));
                        }
                        if (num3 > 0.0)
                        {
                            string str7 = "هزینه تعمیر سفارش شماره " + str;
                            this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", str5, "', N'", num3, "', '0', N'", str3, "', '", str2, "', '", str7, "')" }));
                        }
                        double num6 = ((num3 - num2) - num4) - num5;
                        if (num6 > 0.0)
                        {
                            string str8 = "پرداختی بابت تعمیر سفارش شماره " + str;
                            this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", str5, "', N'0', '", num6, "', N'", str3, "', '", str2, "', '", str8, "')" }));
                        }
                        if (num5 > 0.0)
                        {
                            string str9 = "تخفیف سفارش شماره " + str;
                            this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", str5, "', N'0', '", num5, "', N'", str3, "', '", str2, "', '", str9, "')" }));
                        }
                    }
                    else if (num2 > 0.0)
                    {
                        string str10 = "پیش پرداخت سفارش شماره " + str;
                        this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", str5, "', N'0', '", num2, "', N'", str4, "', '", str2, "', '", str10, "')" }));
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "----" + i.ToString());
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
            {
                this.dateTimeSelector2.RightToLeft = RightToLeft.No;
            }
            else
            {
                this.dateTimeSelector2.RightToLeft = RightToLeft.Yes;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
            {
                MessageBox.Show("Yes - Right to left - Yes");
            }
            else
            {
                MessageBox.Show("No - Right to left - No");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (CultureInfo.CurrentCulture.TextInfo.IsRightToLeft)
            {
                this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            }
            else
            {
                this.dateTimeSelector1.RightToLeft = RightToLeft.Yes;
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (this.bool_0)
            {
                this.dateTimeSelector2.RightToLeft = RightToLeft.No;
                this.bool_0 = false;
            }
            else
            {
                this.dateTimeSelector2.RightToLeft = RightToLeft.Yes;
                this.bool_0 = true;
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            try
            {
                this.ordersTableAdapter_0.Update(this.databaseDataSet_0.Orders);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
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

        private void Frm_About_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_About_Load(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_About));
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.JxNrYiGcyRx = new Label();
            this.linkLabel1 = new LinkLabel();
            this.pictureBox1 = new PictureBox();
            this.backgroundWorker_0 = new BackgroundWorker();
            this.backgroundWorker_1 = new BackgroundWorker();
            this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.timer_1 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.button1 = new Button();
            this.button2 = new Button();
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.deliveredDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.deliveredDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.totalCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bestankaramountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mandehDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.takhfifDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.button3 = new Button();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.dateTimeSelector2 = new DateTimeSelector();
            this.button4 = new Button();
            this.button5 = new Button();
            this.button6 = new Button();
            this.button7 = new Button();
            this.faDatePicker1 = new FADatePicker();
            this.faDatePicker2 = new FADatePicker();
            this.button8 = new Button();
            this.dataGridView2 = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.button9 = new Button();
            this.button10 = new Button();
            this.button11 = new Button();
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.dataGridView2).BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 14f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.ForeColor = Color.DarkBlue;
            this.label1.Location = new Point(50, 0x11);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.Yes;
            this.label1.Size = new Size(0x18e, 0x1d);
            this.label1.TabIndex = 0;
            this.label1.Text = "نرم افزار مدیریت  تعمیرگاه  ";
            this.label1.TextAlign = ContentAlignment.TopCenter;
            this.label2.Font = new Font("Tahoma", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x9b, 0x39);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0xbd, 0x13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Gold Edition(10.0.9)";
            this.label2.TextAlign = ContentAlignment.TopCenter;
            this.label3.Font = new Font("B Mitra", 14f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x7f, 0x58);
            this.label3.Name = "label3";
            this.label3.RightToLeft = RightToLeft.Yes;
            this.label3.Size = new Size(0xf5, 0x29);
            this.label3.TabIndex = 2;
            this.label3.Text = "گروه برنامه نویسی نقطه چین حساب";
            this.label3.TextAlign = ContentAlignment.TopCenter;
            this.JxNrYiGcyRx.Font = new Font("Tahoma", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.JxNrYiGcyRx.Location = new Point(0x86, 0xfe);
            this.JxNrYiGcyRx.Name = "label5";
            this.JxNrYiGcyRx.Size = new Size(230, 0x12);
            this.JxNrYiGcyRx.TabIndex = 4;
            this.JxNrYiGcyRx.Text = "info@noghtehchinhesab.ir";
            this.JxNrYiGcyRx.TextAlign = ContentAlignment.TopCenter;
            this.linkLabel1.Font = new Font("Tahoma", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.linkLabel1.Location = new Point(0x73, 0x11a);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new Size(0x10d, 0x12);
            this.linkLabel1.TabIndex = 7;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "www.noghtehchinhesab.ir";
            this.linkLabel1.TextAlign = ContentAlignment.TopCenter;
            this.linkLabel1.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            this.pictureBox1.Image = Resources.smethod_15();
            this.pictureBox1.Location = new Point(0xb9, 0x7c);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(0x81, 0x6f);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 8;
            this.pictureBox1.TabStop = false;
            this.backgroundWorker_0.DoWork += new DoWorkEventHandler(this.backgroundWorker_0_DoWork);
            this.backgroundWorker_1.DoWork += new DoWorkEventHandler(this.backgroundWorker_1_DoWork);
            this.timer_0.Interval = 0x3e8;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.timer_1.Interval = 150;
            this.timer_1.Tick += new EventHandler(this.timer_1_Tick);
            this.button1.Enabled = false;
            this.button1.Location = new Point(0x274, 0x17b);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x4b, 0x17);
            this.button1.TabIndex = 9;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.button2.Location = new Point(0x17e, 0x146);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x4b, 0x17);
            this.button2.TabIndex = 10;
            this.button2.Text = "button2";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn, this.deliveredDataGridViewCheckBoxColumn, this.deliveredDateDataGridViewTextBoxColumn, this.ctmFullNameDataGridViewTextBoxColumn, this.totalCostDataGridViewTextBoxColumn, this.bestankaramountDataGridViewTextBoxColumn, this.mandehDataGridViewTextBoxColumn, this.takhfifDataGridViewTextBoxColumn });
            this.dataGridView1.DataSource = this.bindingSource_0;
            this.dataGridView1.Location = new Point(710, 0x2d);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RightToLeft = RightToLeft.Yes;
            this.dataGridView1.Size = new Size(0x324, 150);
            this.dataGridView1.TabIndex = 11;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 50;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 60;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.HeaderText = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.Width = 60;
            this.deliveredDataGridViewCheckBoxColumn.DataPropertyName = "Delivered";
            this.deliveredDataGridViewCheckBoxColumn.HeaderText = "Delivered";
            this.deliveredDataGridViewCheckBoxColumn.Name = "deliveredDataGridViewCheckBoxColumn";
            this.deliveredDataGridViewCheckBoxColumn.ReadOnly = true;
            this.deliveredDataGridViewCheckBoxColumn.Width = 60;
            this.deliveredDateDataGridViewTextBoxColumn.DataPropertyName = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn.HeaderText = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn.Name = "deliveredDateDataGridViewTextBoxColumn";
            this.deliveredDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.totalCostDataGridViewTextBoxColumn.DataPropertyName = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.HeaderText = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.Name = "totalCostDataGridViewTextBoxColumn";
            this.totalCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.totalCostDataGridViewTextBoxColumn.Width = 60;
            this.bestankaramountDataGridViewTextBoxColumn.DataPropertyName = "Bestankaramount";
            this.bestankaramountDataGridViewTextBoxColumn.HeaderText = "Bestankaramount";
            this.bestankaramountDataGridViewTextBoxColumn.Name = "bestankaramountDataGridViewTextBoxColumn";
            this.bestankaramountDataGridViewTextBoxColumn.ReadOnly = true;
            this.mandehDataGridViewTextBoxColumn.DataPropertyName = "Mandeh";
            this.mandehDataGridViewTextBoxColumn.HeaderText = "Mandeh";
            this.mandehDataGridViewTextBoxColumn.Name = "mandehDataGridViewTextBoxColumn";
            this.mandehDataGridViewTextBoxColumn.ReadOnly = true;
            this.mandehDataGridViewTextBoxColumn.Width = 60;
            this.takhfifDataGridViewTextBoxColumn.DataPropertyName = "Takhfif";
            this.takhfifDataGridViewTextBoxColumn.HeaderText = "Takhfif";
            this.takhfifDataGridViewTextBoxColumn.Name = "takhfifDataGridViewTextBoxColumn";
            this.takhfifDataGridViewTextBoxColumn.ReadOnly = true;
            this.takhfifDataGridViewTextBoxColumn.Width = 60;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.button3.Enabled = false;
            this.button3.Location = new Point(0x421, 0xd4);
            this.button3.Name = "button3";
            this.button3.Size = new Size(0x4b, 0x17);
            this.button3.TabIndex = 12;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new EventHandler(this.button3_Click);
            this.dateTimeSelector1.Enabled = false;
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(0x21f, 0x58);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.Yes;
            this.dateTimeSelector1.Size = new Size(0x86, 0x1d);
            this.dateTimeSelector1.TabIndex = 15;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.dateTimeSelector1.Visible = false;
            this.dateTimeSelector2.Enabled = false;
            this.dateTimeSelector2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector2.Location = new Point(0x21f, 0x2f);
            this.dateTimeSelector2.Name = "dateTimeSelector2";
            this.dateTimeSelector2.Size = new Size(0x86, 0x1d);
            this.dateTimeSelector2.TabIndex = 0x12;
            this.dateTimeSelector2.UsePersianFormat = true;
            this.dateTimeSelector2.Visible = false;
            this.button4.Enabled = false;
            this.button4.Location = new Point(0x327, 0x106);
            this.button4.Name = "button4";
            this.button4.Size = new Size(0x4b, 0x17);
            this.button4.TabIndex = 0x13;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Visible = false;
            this.button4.Click += new EventHandler(this.button4_Click);
            this.button5.Enabled = false;
            this.button5.Location = new Point(0x327, 0x15d);
            this.button5.Name = "button5";
            this.button5.Size = new Size(0x4b, 0x17);
            this.button5.TabIndex = 20;
            this.button5.Text = "button5";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Visible = false;
            this.button5.Click += new EventHandler(this.button5_Click);
            this.button6.Enabled = false;
            this.button6.Location = new Point(0x327, 0x123);
            this.button6.Name = "button6";
            this.button6.Size = new Size(0x4b, 0x17);
            this.button6.TabIndex = 0x15;
            this.button6.Text = "button6";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Visible = false;
            this.button6.Click += new EventHandler(this.button6_Click);
            this.button7.Enabled = false;
            this.button7.Location = new Point(0x327, 320);
            this.button7.Name = "button7";
            this.button7.Size = new Size(0x4b, 0x17);
            this.button7.TabIndex = 0x16;
            this.button7.Text = "button7";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Visible = false;
            this.button7.Click += new EventHandler(this.button7_Click);
            this.faDatePicker1.Enabled = false;
            this.faDatePicker1.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.faDatePicker1.IsNull = false;
            this.faDatePicker1.Location = new Point(410, 0x13f);
            this.faDatePicker1.Name = "faDatePicker1";
            this.faDatePicker1.Size = new Size(120, 0x1d);
            this.faDatePicker1.TabIndex = 0x17;
            this.faDatePicker1.Theme = ThemeTypes.WindowsXP;
            this.faDatePicker1.Visible = false;
            this.faDatePicker2.Enabled = false;
            this.faDatePicker2.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.faDatePicker2.IsNull = false;
            this.faDatePicker2.Location = new Point(410, 0x165);
            this.faDatePicker2.Name = "faDatePicker2";
            this.faDatePicker2.RightToLeft = RightToLeft.No;
            this.faDatePicker2.Size = new Size(120, 0x1d);
            this.faDatePicker2.TabIndex = 0x18;
            this.faDatePicker2.Theme = ThemeTypes.WindowsXP;
            this.faDatePicker2.Visible = false;
            this.button8.Enabled = false;
            this.button8.Location = new Point(0x274, 0x81);
            this.button8.Name = "button8";
            this.button8.Size = new Size(0x4b, 0x17);
            this.button8.TabIndex = 0x19;
            this.button8.Text = "button8";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Visible = false;
            this.button8.Click += new EventHandler(this.NntrYrYcTlL);
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToOrderColumns = true;
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.richtext1DataGridViewTextBoxColumn });
            this.dataGridView2.DataSource = this.bindingSource_0;
            this.dataGridView2.Enabled = false;
            this.dataGridView2.Location = new Point(0x231, 0xd6);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RightToLeft = RightToLeft.Yes;
            this.dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new Size(240, 150);
            this.dataGridView2.TabIndex = 0x1a;
            this.dataGridView2.Visible = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            style.NullValue = null;
            this.richtext1DataGridViewTextBoxColumn.DefaultCellStyle = style;
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.Resizable = DataGridViewTriState.True;
            this.button9.Enabled = false;
            this.button9.Location = new Point(0x274, 0x9e);
            this.button9.Name = "button9";
            this.button9.Size = new Size(0x4b, 0x17);
            this.button9.TabIndex = 0x1b;
            this.button9.Text = "button9";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Visible = false;
            this.button9.Click += new EventHandler(this.button9_Click);
            this.button10.Enabled = false;
            this.button10.Location = new Point(0x274, 0xb9);
            this.button10.Name = "button10";
            this.button10.Size = new Size(0x4b, 0x17);
            this.button10.TabIndex = 0x1c;
            this.button10.Text = "button10";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Visible = false;
            this.button10.Click += new EventHandler(this.button10_Click);
            this.button11.Enabled = false;
            this.button11.Location = new Point(0x223, 0x81);
            this.button11.Name = "button11";
            this.button11.Size = new Size(0x4b, 0x17);
            this.button11.TabIndex = 0x1d;
            this.button11.Text = "button11";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Visible = false;
            this.button11.Click += new EventHandler(this.button11_Click);
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Lavender;
            base.ClientSize = new Size(0x1ec, 0x12e);
            base.Controls.Add(this.button11);
            base.Controls.Add(this.button10);
            base.Controls.Add(this.button9);
            base.Controls.Add(this.dataGridView2);
            base.Controls.Add(this.button8);
            base.Controls.Add(this.faDatePicker2);
            base.Controls.Add(this.faDatePicker1);
            base.Controls.Add(this.button7);
            base.Controls.Add(this.button6);
            base.Controls.Add(this.button5);
            base.Controls.Add(this.button4);
            base.Controls.Add(this.dateTimeSelector2);
            base.Controls.Add(this.dateTimeSelector1);
            base.Controls.Add(this.button3);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.button2);
            base.Controls.Add(this.button1);
            base.Controls.Add(this.pictureBox1);
            base.Controls.Add(this.linkLabel1);
            base.Controls.Add(this.JxNrYiGcyRx);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.label1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_About";
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "درباره نرم افزار";
            base.Load += new EventHandler(this.Frm_About_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_About_KeyDown);
            ((ISupportInitialize) this.pictureBox1).EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.dataGridView2).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo("iexplore.exe", "http://noghtehchinhesab.ir/");
            Process.Start(startInfo);
        }

        private void method_0(object sender, EventArgs e)
        {
        }

        private void NntrYrYcTlL(object sender, EventArgs e)
        {
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.backgroundWorker_0.RunWorkerAsync();
        }

        private void timer_1_Tick(object sender, EventArgs e)
        {
        }
    }
}

