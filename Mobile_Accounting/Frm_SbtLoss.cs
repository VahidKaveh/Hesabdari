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

    public class Frm_SbtLoss : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox checkBox1;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Com;
        private DataGridViewTextBoxColumn egArlkrbooR;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
        private Label SbirlmFoSdu;
        private string string_0;
        private TextBox txt_ComCost;
        private TextBox txt_ComCount;
        private TextBox txt_Component;
        private TextBox txt_Date;
        private TextBox txt_Kala;
        private TextBox txt_KalaCost;

        public Frm_SbtLoss()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SbtLoss_MouseWheel);
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            string str = "";
            string str2 = "";
            str = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
            str2 = this.txt_KalaCost.Text.Replace(",", string.Empty).Trim();
            if ((this.txt_Kala.Text != "") && (this.txt_KalaCost.Text != ""))
            {
                try
                {
                    this.class2_0.method_1(string.Concat(new object[] { "insert into LoosT (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB) VALUES (", -2, ", N'ضرر و زیان', '", str2, "', '", this.txt_Date.Text, "', '4', N'", this.txt_Kala.Text, "' )" }));
                    this.txt_Kala.Text = "";
                    this.txt_KalaCost.Text = "0";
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
                    string str7 = "ثبت ضرر و زیان-" + this.txt_Kala.Text;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                    MessageBox.Show("ثبت ضرر انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                }
                catch (Exception exception)
                {
                    if (MessageBox.Show(exception.Message + "ثبت قطعه انجام نشد برای حل مشکل برنامه را ببندید و دوباره تلاش کنید\r\nآیا برنامه بسته شود?", "خطا", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                    {
                        Application.Exit();
                    }
                }
            }
            else if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا از قسمت ثبت قطعه/کالا معیوب قطعه مورد نظر را انتخاب نمایید و یا قسمت سایر ضررهای مالی را کامل نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (this.txt_ComCount.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                this.txt_ComCount.Focus();
            }
            else
            {
                if (int.Parse(this.txt_ComCount.Text) <= 0)
                {
                    MessageBox.Show("تعداد قطعه/کالا باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                int num3 = 0;
                int num4 = 0;
                int num5 = 0;
                do
                {
                    num4++;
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
                        reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num3 = Convert.ToInt32(reader["Com_Count"]);
                        }
                        reader.Close();
                        num3 -= int.Parse(this.txt_ComCount.Text);
                        if (num3 < 0)
                        {
                            MessageBox.Show("تعداد قطعه/کالا وارد شده بیشتر از تعداد موجود می باشد.لطفا اصلاح نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            transaction.Commit();
                            num5 = 1;
                            connection.Close();
                            break;
                        }
                        this.dgv_Com.SelectedRows[0].Cells[2].Value = num3;
                        command.CommandText = string.Concat(new object[] { "update Component set Com_Count='", num3, "' WHERE ID=", this.string_0 });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        string str8 = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[1].Value.ToString();
                        string str9 = "بابت معیوب بودن قطعه/کالا " + str8 + " به تعداد " + this.txt_ComCount.Text + " عدد و قیمت خرید هر عدد " + this.txt_ComCost.Text;
                        double num6 = Convert.ToDouble(this.txt_ComCount.Text) * Convert.ToDouble(str);
                        this.class2_0.method_1(string.Concat(new object[] { "insert into LoosT (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB) VALUES (", -2, ", N'ضرر و زیان', '", Convert.ToString(num6), "', '", this.txt_Date.Text, "', '4', N'", str9, "' )" }));
                        transaction.Commit();
                        num5 = 1;
                        connection.Close();
                        this.dgv_Com.ClearSelection();
                        this.txt_ComCount.Text = "1";
                        this.txt_ComCost.Text = "0";
                        PersianCalendar calendar2 = new PersianCalendar();
                        string str10 = "";
                        string str11 = "";
                        int num7 = calendar2.GetMonth(DateTime.Now);
                        int num8 = calendar2.GetDayOfMonth(DateTime.Now);
                        if (num7 < 10)
                        {
                            str10 = "0";
                        }
                        if (num8 < 10)
                        {
                            str11 = "0";
                        }
                        string str12 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str10, calendar2.GetMonth(DateTime.Now), "/", str11, calendar2.GetDayOfMonth(DateTime.Now) });
                        string str13 = DateTime.Now.ToString("T");
                        string str14 = "ثبت ضرر و زیان-" + str9;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                        MessageBox.Show("ثبت ضرر انجام شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                        this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                        base.Close();
                    }
                    catch (Exception exception2)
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
                        if (num4 > 5)
                        {
                            num5 = 1;
                            MessageBox.Show(exception2.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            base.Close();
                        }
                    }
                }
                while (num5 == 0);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.checkBox1.Checked)
            {
                this.txt_Component.Text = "";
                this.bindingSource_0.Filter = string.Format("Com_Name LIKE '{0}'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                this.txt_Kala.Enabled = true;
                this.txt_KalaCost.Enabled = true;
                this.txt_ComCost.Text = "0";
                this.dgv_Com.Enabled = false;
                this.txt_Component.Enabled = false;
                this.txt_ComCost.Enabled = false;
                this.txt_ComCount.Enabled = false;
            }
            else
            {
                this.txt_Kala.Enabled = false;
                this.txt_KalaCost.Enabled = false;
                this.dgv_Com.Enabled = true;
                this.txt_Component.Text = "";
                this.txt_Component.Enabled = true;
                this.txt_ComCost.Enabled = true;
                this.txt_ComCount.Enabled = true;
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                this.dgv_Com.ClearSelection();
                this.txt_ComCost.Text = "0";
            }
        }

        private void dgv_Com_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.txt_Kala.Text = "";
                this.txt_KalaCost.Text = "0";
                this.txt_ComCost.Text = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[4].Value.ToString();
                this.string_0 = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[0].Value.ToString();
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void dgv_Com_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.txt_Kala.Text = "";
                    this.txt_KalaCost.Text = "0";
                    this.txt_ComCost.Text = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[4].Value.ToString();
                    this.string_0 = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[0].Value.ToString();
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void dgv_Com_Enter(object sender, EventArgs e)
        {
            if (this.dgv_Com.Rows.Count > 0)
            {
                this.txt_Kala.Text = "";
                this.txt_KalaCost.Text = "0";
                this.txt_ComCost.Text = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[4].Value.ToString();
                this.string_0 = this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[0].Value.ToString();
            }
        }

        private void dgv_Com_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Com_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Com.Focus();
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

        private void Frm_SbtLoss_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtLoss_Load(object sender, EventArgs e)
        {
            this.txt_KalaCost.MaxLength = 0x13;
            try
            {
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                this.dgv_Com.ClearSelection();
                this.txt_ComCost.Text = "0";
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
                this.txt_Date.Text = str3;
            }
            catch
            {
                MessageBox.Show("خطا در پردازش اطلاعات");
            }
        }

        private void Frm_SbtLoss_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            this.dgv_Com = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.egArlkrbooR = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.groupBox1 = new GroupBox();
            this.label6 = new Label();
            this.label3 = new Label();
            this.txt_Date = new TextBox();
            this.label7 = new Label();
            this.txt_Component = new TextBox();
            this.txt_ComCost = new TextBox();
            this.txt_ComCount = new TextBox();
            this.label2 = new Label();
            this.label1 = new Label();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.groupBox2 = new GroupBox();
            this.checkBox1 = new CheckBox();
            this.SbirlmFoSdu = new Label();
            this.txt_KalaCost = new TextBox();
            this.txt_Kala = new TextBox();
            this.label4 = new Label();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.egArlkrbooR });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(0xa3, 0x42);
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            this.dgv_Com.RowHeadersVisible = false;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style2;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x263, 0xa6);
            this.dgv_Com.TabIndex = 3;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.dgv_Com_CellClick);
            this.dgv_Com.CellEnter += new DataGridViewCellEventHandler(this.dgv_Com_CellEnter);
            this.dgv_Com.Enter += new EventHandler(this.dgv_Com_Enter);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد قطعه/کالا";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 180;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.comPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.egArlkrbooR.DataPropertyName = "Com_PDate";
            this.egArlkrbooR.HeaderText = "تاریخ خرید";
            this.egArlkrbooR.Name = "comPDateDataGridViewTextBoxColumn";
            this.egArlkrbooR.ReadOnly = true;
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Controls.Add(this.txt_ComCost);
            this.groupBox1.Controls.Add(this.txt_ComCount);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.dgv_Com);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(9, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(780, 0xee);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ثبت قطعه/کالا معیوب";
            this.label6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x108, 0x20);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0xfb, 0x1c);
            this.label6.TabIndex = 12;
            this.label6.Text = "در این قسمت می توانید قطعه یا کالای مورد نظر خود را بر اساس نام، کد و یا بارکد کالا جستجو نمایید.";
            this.label3.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(9, 0x94);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x8b, 0x3b);
            this.label3.TabIndex = 11;
            this.label3.Text = "قطعه مورد نظر را از لیست روبرو انتخاب و برای ثبت ضرر بر روی دکمه ثبت کلیک کنید.";
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(9, 0x11);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x59, 0x1c);
            this.txt_Date.TabIndex = 9;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.label7.AutoSize = true;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x68, 0x13);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x24, 0x15);
            this.label7.TabIndex = 8;
            this.label7.Text = "تاریخ";
            this.txt_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x209, 0x20);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(0xfd, 0x1c);
            this.txt_Component.TabIndex = 1;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.txt_ComCost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComCost.Location = new Point(9, 0x66);
            this.txt_ComCost.Name = "txt_ComCost";
            this.txt_ComCost.ReadOnly = true;
            this.txt_ComCost.Size = new Size(0x59, 30);
            this.txt_ComCost.TabIndex = 4;
            this.txt_ComCost.TabStop = false;
            this.txt_ComCost.Text = "0";
            this.txt_ComCost.TextAlign = HorizontalAlignment.Center;
            this.txt_ComCost.TextChanged += new EventHandler(this.txt_ComCost_TextChanged);
            this.txt_ComCount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComCount.Location = new Point(9, 0x44);
            this.txt_ComCount.Name = "txt_ComCount";
            this.txt_ComCount.Size = new Size(0x59, 30);
            this.txt_ComCount.TabIndex = 4;
            this.txt_ComCount.Text = "1";
            this.txt_ComCount.TextAlign = HorizontalAlignment.Center;
            this.txt_ComCount.KeyPress += new KeyPressEventHandler(this.txt_KalaCost_KeyPress);
            this.label2.AutoSize = true;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x68, 0x69);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x25, 0x15);
            this.label2.TabIndex = 2;
            this.label2.Text = "قیمت";
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x68, 0x47);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x23, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "تعداد";
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.groupBox2.Controls.Add(this.checkBox1);
            this.groupBox2.Controls.Add(this.SbirlmFoSdu);
            this.groupBox2.Controls.Add(this.txt_KalaCost);
            this.groupBox2.Controls.Add(this.txt_Kala);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(9, 0xf9);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(780, 0x5c);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = " در صورتی که ضرر و زیان مورد نظر مربوط به قطعه یا کالای معیوب نمی باشد میتوانید از این قسمت برای ثبت سایر موارد استفاده کنید.";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new Point(660, 0x1d);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new Size(0x6c, 0x19);
            this.checkBox1.TabIndex = 10;
            this.checkBox1.Text = "ثبت سایر ضررها";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new EventHandler(this.checkBox1_CheckedChanged);
            this.SbirlmFoSdu.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.SbirlmFoSdu.Location = new Point(0x97, 0x3b);
            this.SbirlmFoSdu.Name = "label5";
            this.SbirlmFoSdu.Size = new Size(0x57, 0x15);
            this.SbirlmFoSdu.TabIndex = 3;
            this.SbirlmFoSdu.Text = "میزان ضرر مالی:";
            this.txt_KalaCost.Enabled = false;
            this.txt_KalaCost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_KalaCost.Location = new Point(9, 0x37);
            this.txt_KalaCost.Name = "txt_KalaCost";
            this.txt_KalaCost.RightToLeft = RightToLeft.No;
            this.txt_KalaCost.Size = new Size(0x8b, 30);
            this.txt_KalaCost.TabIndex = 7;
            this.txt_KalaCost.Text = "0";
            this.txt_KalaCost.TextAlign = HorizontalAlignment.Center;
            this.txt_KalaCost.TextChanged += new EventHandler(this.txt_KalaCost_TextChanged);
            this.txt_KalaCost.KeyPress += new KeyPressEventHandler(this.txt_KalaCost_KeyPress);
            this.txt_Kala.Enabled = false;
            this.txt_Kala.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Kala.Location = new Point(0xfe, 0x37);
            this.txt_Kala.Name = "txt_Kala";
            this.txt_Kala.Size = new Size(0x184, 0x1d);
            this.txt_Kala.TabIndex = 6;
            this.txt_Kala.TextChanged += new EventHandler(this.txt_Kala_TextChanged);
            this.txt_Kala.Enter += new EventHandler(this.txt_Kala_Enter);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x288, 0x3a);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x3d, 0x15);
            this.label4.TabIndex = 0;
            this.label4.Text = "توضیحات:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x191, 0x15b);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 8;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x138, 0x15b);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x31d, 0x180);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtLoss";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت ضرر و زیان";
            base.Load += new EventHandler(this.Frm_SbtLoss_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtLoss_KeyDown);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_ComCost_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_ComCost.Text.Contains("-") && (this.txt_ComCost.Text != string.Empty))
            {
                this.txt_ComCost.Text = string.Format("{0:N0}", double.Parse(this.txt_ComCost.Text.Replace(",", "")));
                this.txt_ComCost.Select(this.txt_ComCost.TextLength, 0);
            }
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                this.dgv_Com.ClearSelection();
                this.txt_ComCost.Text = "0";
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات589796");
            }
        }

        private void txt_Kala_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Kala_TextChanged(object sender, EventArgs e)
        {
            this.dgv_Com.ClearSelection();
            this.txt_ComCost.Text = "0";
        }

        private void txt_KalaCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_KalaCost_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_KalaCost.Text.Contains("-") && (this.txt_KalaCost.Text != string.Empty))
            {
                this.txt_KalaCost.Text = string.Format("{0:N0}", double.Parse(this.txt_KalaCost.Text.Replace(",", "")));
                this.txt_KalaCost.Select(this.txt_KalaCost.TextLength, 0);
            }
        }
    }
}

