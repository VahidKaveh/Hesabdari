namespace Mobile_Accounting
{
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

    public class Frm_Sbtposhesab1 : Form
    {
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private ComboBox cmb_from;
        private ComboBox cmb_to;
        private CustomersTableAdapter customersTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private string dFodoUaGkB;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private DataGridViewTextBoxColumn lNameDataGridViewTextBoxColumn;
        private string string_0;
        private string string_1;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private TextBox txt_description;
        private TextBox txt_Pish;

        public Frm_Sbtposhesab1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.dFodoUaGkB = "";
            this.TfGdOyhrFy();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            SqlTransaction transaction = null;
            SqlConnection connection = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand command = new SqlCommand {
                Connection = connection
            };
            connection.Open();
            transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
            try
            {
                if (this.string_1 == this.dFodoUaGkB)
                {
                    MessageBox.Show("حساب ها باید متفاوت باشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    string str = "";
                    str = "انتقال بین حساب ها-" + this.txt_description.Text;
                    SqlDataReader reader = null;
                    double num = 0.0;
                    double num2 = 0.0;
                    string str2 = this.txt_Pish.Text.Replace(",", string.Empty).Trim();
                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num = Convert.ToDouble(reader["TMoney"]);
                    }
                    reader.Close();
                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.dFodoUaGkB + " ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num2 = Convert.ToDouble(reader["TMoney"]);
                    }
                    reader.Close();
                    double num3 = num - Convert.ToDouble(str2);
                    double num4 = num2 + Convert.ToDouble(str2);
                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num3) + "'  WHERE ID= " + this.string_1 + " ";
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num4) + "'  WHERE ID= " + this.dFodoUaGkB + " ";
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    double num5 = 0.0;
                    double num6 = 0.0;
                    int num7 = 0;
                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num7 = Convert.ToInt32(reader[0]);
                    }
                    reader.Close();
                    if (num7 > 0)
                    {
                        string str3 = "";
                        double num8 = 0.0;
                        string str4 = "";
                        double num9 = 0.0;
                        try
                        {
                            reader = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_from.Text, "' And Tick1= ", 1, " " }), connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str3 = reader[0].ToString();
                            }
                            reader.Close();
                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str3 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num8 = Convert.ToDouble(reader["Mandeh_Final"]);
                            }
                            reader.Close();
                        }
                        catch
                        {
                            num8 = 0.0;
                        }
                        try
                        {
                            reader = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_to.Text, "' And Tick1= ", 1, " " }), connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                str4 = reader[0].ToString();
                            }
                            reader.Close();
                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str4 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num9 = Convert.ToDouble(reader["Mandeh_Final"]);
                            }
                            reader.Close();
                        }
                        catch
                        {
                            num9 = 0.0;
                        }
                        num5 = (Convert.ToDouble(0) - Convert.ToDouble(str2)) + Convert.ToDouble(num8);
                        num6 = (Convert.ToDouble(str2) - Convert.ToDouble(0)) + Convert.ToDouble(num9);
                    }
                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (-33, N'انتقال', '", 0, "', '", this.string_0, "', '1', N'", str, "', N'", 0x16, "', N'", this.cmb_from.Text, "', N'", str2, "', N'", num5, "' )" });
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    command.CommandText = string.Concat(new object[] { "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (-33, N'انتقال', '", str2, "', '", this.string_0, "', '1', N'", str, "', N'", 11, "', N'", this.cmb_to.Text, "', N'", 0, "', N'", num6, "' )" });
                    command.Transaction = transaction;
                    command.ExecuteNonQuery();
                    transaction.Commit();
                    connection.Close();
                    PersianCalendar calendar = new PersianCalendar();
                    string str5 = "";
                    string str6 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str5 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str6 = "0";
                    }
                    string str7 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str5, calendar.GetMonth(DateTime.Now), "/", str6, calendar.GetDayOfMonth(DateTime.Now) });
                    string str8 = DateTime.Now.ToString("T");
                    string str9 = "انتقال وجه بین حسابهای دستگاه کارت خوان ";
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                    MessageBox.Show("انتقال وجه با موفقیت انجام شد");
                    base.Close();
                }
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
                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                base.Close();
            }
        }

        private void cmb_from_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_from.Text != "")
            {
                this.string_1 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_from.Text + "'").ToString();
            }
        }

        private void cmb_to_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_to.Text != "")
            {
                this.dFodoUaGkB = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_to.Text + "'").ToString();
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

        private void Frm_Sbtposhesab1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Sbtposhesab1_Load(object sender, EventArgs e)
        {
            try
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'99999'", this.cmb_from);
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'99999'", this.cmb_to);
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
                MessageBox.Show("خطا در دریافت اطلاعات");
                base.Close();
            }
        }

        private void method_0(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void method_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void TfGdOyhrFy()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Sbtposhesab1));
            this.groupBox1 = new GroupBox();
            this.label4 = new Label();
            this.txt_description = new TextBox();
            this.label2 = new Label();
            this.txt_Pish = new TextBox();
            this.cmb_to = new ComboBox();
            this.label1 = new Label();
            this.cmb_from = new ComboBox();
            this.label3 = new Label();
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
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_description);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_Pish);
            this.groupBox1.Controls.Add(this.cmb_to);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.cmb_from);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(3, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x147, 0xad);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xe7, 0x8a);
            this.label4.Name = "label4";
            this.label4.Size = new Size(60, 0x15);
            this.label4.TabIndex = 0x3a;
            this.label4.Text = "توضیحات:";
            this.txt_description.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_description.Location = new Point(9, 0x86);
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new Size(0xd8, 0x1d);
            this.txt_description.TabIndex = 4;
            this.txt_description.Enter += new EventHandler(this.txt_description_Enter);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(230, 100);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x22, 0x15);
            this.label2.TabIndex = 0x39;
            this.label2.Text = "مبلغ:";
            this.txt_Pish.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Pish.Location = new Point(9, 0x60);
            this.txt_Pish.Name = "txt_Pish";
            this.txt_Pish.RightToLeft = RightToLeft.No;
            this.txt_Pish.Size = new Size(0xd8, 30);
            this.txt_Pish.TabIndex = 3;
            this.txt_Pish.Text = "0";
            this.txt_Pish.TextAlign = HorizontalAlignment.Center;
            this.txt_Pish.TextChanged += new EventHandler(this.txt_Pish_TextChanged);
            this.txt_Pish.KeyPress += new KeyPressEventHandler(this.txt_Pish_KeyPress);
            this.cmb_to.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_to.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_to.FormattingEnabled = true;
            this.cmb_to.Location = new Point(9, 0x3d);
            this.cmb_to.Name = "cmb_to";
            this.cmb_to.Size = new Size(0xd8, 0x1a);
            this.cmb_to.TabIndex = 2;
            this.cmb_to.SelectedIndexChanged += new EventHandler(this.cmb_to_SelectedIndexChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xe5, 0x3f);
            this.label1.Name = "label1";
            this.label1.Size = new Size(90, 0x15);
            this.label1.TabIndex = 0x36;
            this.label1.Text = "به شماره حساب:";
            this.cmb_from.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_from.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_from.FormattingEnabled = true;
            this.cmb_from.Location = new Point(9, 0x1b);
            this.cmb_from.Name = "cmb_from";
            this.cmb_from.Size = new Size(0xd8, 0x1a);
            this.cmb_from.TabIndex = 1;
            this.cmb_from.SelectedIndexChanged += new EventHandler(this.cmb_from_SelectedIndexChanged);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(230, 0x1d);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x58, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "از شماره حساب:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0xa6, 0xc1);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 5;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x4d, 0xc1);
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
            base.ClientSize = new Size(0x14d, 230);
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
            base.Name = "Frm_Sbtposhesab1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتقال بین حسابها";
            base.Load += new EventHandler(this.Frm_Sbtposhesab1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Sbtposhesab1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_description_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Pish_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Pish_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Pish.Text.Contains("-") && (this.txt_Pish.Text != string.Empty))
            {
                this.txt_Pish.Text = string.Format("{0:N0}", double.Parse(this.txt_Pish.Text.Replace(",", "")));
                this.txt_Pish.Select(this.txt_Pish.TextLength, 0);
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

