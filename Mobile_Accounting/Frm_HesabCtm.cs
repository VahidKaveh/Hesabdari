namespace Mobile_Accounting
{
    using Atf.UI;
    using DevComponents.DotNetBar;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_HesabCtm : Form
    {
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private Bedehkar_BestankarTableAdapter bedehkar_BestankarTableAdapter_0;
        private StiReportDataSource bedehkarBestankarBindingSource;
        private StiReportDataSource bedehkarBestankarBindingSource_1;
        private DataGridViewCheckBoxColumn bedehkarDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn bestankarDataGridViewCheckBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_Gozaresh;
        private RadButton btn_search;
        private CheckBox chkbox_date;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DateTimeSelector date_end;
        private DateTimeSelector date_start;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn date2DataGridViewTextBoxColumn;
        private DataGridView dgv_Ctm;
        private DataGridView dgv_hesabdaftari;
        private StiReportDataSource dgv_hesabdaftari_1;
        private StiReportDataSource dgv_hesabdaftari_2;
        private double double_0;
        private double double_1;
        private double double_2;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private GClass9 gclass9_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID_Essential;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn jyeelCmwQm;
        private Label label1;
        private Label label13;
        private Label label15;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private LabelX labelX1;
        private Label lbl_natijeh;
        private DataGridViewTextBoxColumn Longtext1;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number3DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number4DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orderIDDataGridViewTextBoxColumn;
        private RadButton radButton1;
        private StiReport stiReport_0;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox textBox1;
        private StiReport txaeaywgNZ;
        private Label txt_ctmname;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_Natijeh;
        private Label txt_Time;
        private System.Windows.Forms.TextBox txt_Totalbestan;
        private System.Windows.Forms.TextBox zfxIuuhNbc;

        public Frm_HesabCtm()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Gozaresh_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_ctmname.Text == "انتخاب مشتری(کلیک کنید)")
                {
                    MessageBox.Show("ابتدا مشتری موردنظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    string str = this.label8.Text + " " + this.txt_Natijeh.Text + " " + this.lbl_natijeh.Text;
                    new Class13.Class14().method_0("update ZTabel1 set Longtext4= N'" + str + "' WHERE ID= 1 ");
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from ZTabel1 where ID = 1 ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.databaseDataSet_0.ZTabel1.Clear();
                    adapter.Fill(this.databaseDataSet_0.ZTabel1);
                    try
                    {
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\HesabCtm.mrt");
                        (this.stiReport_0.GetComponentByName("txt_name") as StiText).Text = this.txt_ctmname.Text;
                        (this.stiReport_0.GetComponentByName("Text22") as StiText).Text = this.textBox1.Text;
                        (this.stiReport_0.GetComponentByName("Text20") as StiText).Text = this.txt_Date.Text + "  -  " + this.txt_Time.Text;
                        (this.stiReport_0.GetComponentByName("Text24") as StiText).Text = this.txt_Date.Text;
                        (this.stiReport_0.GetComponentByName("Text10") as StiText).Text = this.zfxIuuhNbc.Text;
                        (this.stiReport_0.GetComponentByName("Text14") as StiText).Text = this.txt_Totalbestan.Text;
                        this.stiReport_0.RegData(this.databaseDataSet_0.ZTabel2);
                        this.stiReport_0.Show();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch
            {
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            string text = this.date_start.Text;
            string str2 = this.date_end.Text;
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str2 + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.dgv_hesabdaftari.DataSource = dataTable;
                this.databaseDataSet_0.ZTabel2.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                {
                    double num = 0.0;
                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num += System.Convert.ToDouble(row.Cells[5].Value);
                    }
                    this.zfxIuuhNbc.Text = num.ToString();
                    double num2 = 0.0;
                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num2 += System.Convert.ToDouble(row2.Cells[4].Value);
                    }
                    this.txt_Totalbestan.Text = num2.ToString();
                    double num3 = num - num2;
                    if (num3 >= 0.0)
                    {
                        this.txt_Natijeh.Text = num3.ToString();
                        this.lbl_natijeh.Text = "ریال بدهکار است";
                    }
                    if (num3 < 0.0)
                    {
                        this.txt_Natijeh.Text = (num3 * -1.0).ToString();
                        this.lbl_natijeh.Text = "ریال بستانکار است";
                    }
                }
                else
                {
                    this.zfxIuuhNbc.Text = "0";
                    this.txt_Totalbestan.Text = "0";
                    this.txt_Natijeh.Text = "0";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void chkbox_date_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_date.Checked)
                {
                    try
                    {
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + 0x3b9ac9ff + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection.Open();
                        adapter.Fill(dataTable);
                        connection.Close();
                        this.dgv_hesabdaftari.DataSource = dataTable;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter.Fill(this.databaseDataSet_0.ZTabel2);
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                        {
                            double num = 0.0;
                            foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num += System.Convert.ToDouble(row.Cells[5].Value);
                            }
                            this.zfxIuuhNbc.Text = num.ToString();
                            double num2 = 0.0;
                            foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num2 += System.Convert.ToDouble(row2.Cells[4].Value);
                            }
                            this.txt_Totalbestan.Text = num2.ToString();
                            double num3 = num - num2;
                            if (num3 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num3.ToString();
                                this.lbl_natijeh.Text = "ریال بدهکار است";
                            }
                            if (num3 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num3 * -1.0).ToString();
                                this.lbl_natijeh.Text = "ریال بستانکار است";
                            }
                        }
                        else
                        {
                            this.zfxIuuhNbc.Text = "0";
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = "0";
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                    }
                    this.date_start.Enabled = true;
                    this.date_end.Enabled = true;
                    this.label15.Enabled = true;
                    this.label13.Enabled = true;
                    this.btn_search.Enabled = true;
                }
                else
                {
                    this.date_start.Text = null;
                    this.date_end.Text = null;
                    this.date_start.Enabled = false;
                    this.date_end.Enabled = false;
                    this.label15.Enabled = false;
                    this.label13.Enabled = false;
                    this.btn_search.Enabled = false;
                    try
                    {
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command2 = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection2.Open();
                        adapter2.Fill(table2);
                        connection2.Close();
                        this.dgv_hesabdaftari.DataSource = table2;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter2.Fill(this.databaseDataSet_0.ZTabel2);
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                        {
                            double num4 = 0.0;
                            foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                            }
                            this.zfxIuuhNbc.Text = num4.ToString();
                            double num5 = 0.0;
                            foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                            }
                            this.txt_Totalbestan.Text = num5.ToString();
                            double num6 = num4 - num5;
                            if (num6 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num6.ToString();
                                this.lbl_natijeh.Text = "ریال بدهکار است";
                            }
                            if (num6 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                                this.lbl_natijeh.Text = "ریال بستانکار است";
                            }
                        }
                        else
                        {
                            this.zfxIuuhNbc.Text = "0";
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = "0";
                        }
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات-");
                base.Close();
            }
        }

        private void dgv_hesabdaftari_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_hesabdaftari.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_hesabdaftari.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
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

        private void Frm_HesabCtm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Class1.string_12 = "";
            Class1.string_2 = "";
        }

        private void Frm_HesabCtm_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F4)
                {
                    bool alt = e.Alt;
                }
                if (e.KeyCode == Keys.Escape)
                {
                    base.Close();
                }
            }
            catch
            {
            }
        }

        private void Frm_HesabCtm_Load(object sender, EventArgs e)
        {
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
            this.txt_Time.Text = DateTime.Now.ToString("T");
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_HesabCtm));
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            DataGridViewCellStyle style10 = new DataGridViewCellStyle();
            DataGridViewCellStyle style11 = new DataGridViewCellStyle();
            DataGridViewCellStyle style12 = new DataGridViewCellStyle();
            DataGridViewCellStyle style13 = new DataGridViewCellStyle();
            DataGridViewCellStyle style14 = new DataGridViewCellStyle();
            DataGridViewCellStyle style15 = new DataGridViewCellStyle();
            DataGridViewCellStyle style16 = new DataGridViewCellStyle();
            this.groupBox1 = new GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.radButton1 = new RadButton();
            this.labelX1 = new LabelX();
            this.btn_Gozaresh = new RadButton();
            this.groupBox3 = new GroupBox();
            this.btn_search = new RadButton();
            this.chkbox_date = new CheckBox();
            this.date_end = new DateTimeSelector();
            this.label13 = new Label();
            this.date_start = new DateTimeSelector();
            this.label15 = new Label();
            this.dgv_hesabdaftari = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Longtext1 = new DataGridViewTextBoxColumn();
            this.number4DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_ctmname = new Label();
            this.label1 = new Label();
            this.zfxIuuhNbc = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_Totalbestan = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.txt_Natijeh = new System.Windows.Forms.TextBox();
            this.label8 = new Label();
            this.lbl_natijeh = new Label();
            this.groupBox2 = new GroupBox();
            this.groupBox4 = new GroupBox();
            this.stiReport_0 = new StiReport();
            this.dgv_hesabdaftari_1 = new StiReportDataSource("dgv_hesabdaftari", this.dgv_hesabdaftari);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bedehkarBestankarBindingSource = new StiReportDataSource("bedehkarBestankarBindingSource", this.bindingSource_1);
            this.dgv_hesabdaftari_2 = new StiReportDataSource("dgv_hesabdaftari", this.dgv_hesabdaftari);
            this.txaeaywgNZ = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bedehkarBestankarBindingSource_1 = new StiReportDataSource("bedehkarBestankarBindingSource", this.bindingSource_1);
            this.groupBox5 = new GroupBox();
            this.dgv_Ctm = new DataGridView();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.orderIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bedehkarDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.bestankarDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forBDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.jyeelCmwQm = new DataGridViewCheckBoxColumn();
            this.date2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ID_Essential = new DataGridViewTextBoxColumn();
            this.txt_Date = new DateTimeSelector();
            this.txt_Time = new Label();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.gclass9_0 = new GClass9();
            this.bedehkar_BestankarTableAdapter_0 = new Bedehkar_BestankarTableAdapter();
            this.groupBox1.SuspendLayout();
            this.radButton1.BeginInit();
            this.btn_Gozaresh.BeginInit();
            this.groupBox3.SuspendLayout();
            this.btn_search.BeginInit();
            ((ISupportInitialize) this.dgv_hesabdaftari).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.groupBox5.SuspendLayout();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.radButton1);
            this.groupBox1.Controls.Add(this.labelX1);
            this.groupBox1.Controls.Add(this.btn_Gozaresh);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.dgv_hesabdaftari);
            this.groupBox1.Controls.Add(this.txt_ctmname);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(7, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x37d, 0x75);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(0x238, 0x174);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(0xaf, 30);
            this.textBox1.TabIndex = 0x4a;
            this.textBox1.TabStop = false;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x20, 0x170);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0xae, 0x1f);
            this.radButton1.TabIndex = 12;
            this.radButton1.Text = "ایجاد گزارش از نتایج جستجو";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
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
            this.labelX1.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(6, 0x1f);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x227, 0x47);
            this.labelX1.TabIndex = 0x49;
            this.labelX1.Text = "در این قسمت با انتخاب مشتری موردنظر میتوانید کل حساب های ثبت شده در بخش حساب های دفتری به انضمام مانده بدهکاری های مربوط به سفارشات تعمیری و... را مشاهده و کل بدهکاری مشتری را محاسبه نمایید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.labelX1.Click += new EventHandler(this.labelX1_Click);
            this.btn_Gozaresh.Cursor = Cursors.Hand;
            this.btn_Gozaresh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Gozaresh.Location = new Point(0x235, 0x47);
            this.btn_Gozaresh.Name = "btn_Gozaresh";
            this.btn_Gozaresh.Size = new Size(0xf6, 0x1f);
            this.btn_Gozaresh.TabIndex = 11;
            this.btn_Gozaresh.Text = "ساخت و مشاهده گزارش";
            this.btn_Gozaresh.Click += new EventHandler(this.btn_Gozaresh_Click);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.btn_search);
            this.groupBox3.Controls.Add(this.chkbox_date);
            this.groupBox3.Controls.Add(this.date_end);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.date_start);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(0xa8, 0x9d);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x2ce, 0x34);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.btn_search.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_search.Cursor = Cursors.Hand;
            this.btn_search.Enabled = false;
            this.btn_search.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_search.Location = new Point(8, 0x12);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new Size(0x5f, 0x1b);
            this.btn_search.TabIndex = 6;
            this.btn_search.Text = "جستجو";
            this.btn_search.Click += new EventHandler(this.btn_search_Click);
            this.chkbox_date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chkbox_date.AutoSize = true;
            this.chkbox_date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chkbox_date.Location = new Point(0x222, 0x12);
            this.chkbox_date.Name = "chkbox_date";
            this.chkbox_date.Size = new Size(0x9d, 0x19);
            this.chkbox_date.TabIndex = 3;
            this.chkbox_date.Text = "جستجو در بازه زمانی خاص";
            this.chkbox_date.UseVisualStyleBackColor = true;
            this.chkbox_date.CheckedChanged += new EventHandler(this.chkbox_date_CheckedChanged);
            this.date_end.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_end.Enabled = false;
            this.date_end.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_end.Location = new Point(0x80, 0x11);
            this.date_end.Name = "date_end";
            this.date_end.RightToLeft = RightToLeft.No;
            this.date_end.Size = new Size(0x86, 0x1d);
            this.date_end.TabIndex = 5;
            this.date_end.UsePersianFormat = true;
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label13.Enabled = false;
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x10a, 20);
            this.label13.Name = "label13";
            this.label13.Size = new Size(50, 0x15);
            this.label13.TabIndex = 0x2e;
            this.label13.Text = "تا تاریخ:";
            this.date_start.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_start.Enabled = false;
            this.date_start.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_start.Location = new Point(0x152, 0x11);
            this.date_start.Name = "date_start";
            this.date_start.RightToLeft = RightToLeft.No;
            this.date_start.Size = new Size(0x86, 0x1d);
            this.date_start.TabIndex = 4;
            this.date_start.UsePersianFormat = true;
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label15.Enabled = false;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x1dc, 20);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.dgv_hesabdaftari.AllowUserToAddRows = false;
            this.dgv_hesabdaftari.AllowUserToDeleteRows = false;
            this.dgv_hesabdaftari.AllowUserToResizeColumns = false;
            this.dgv_hesabdaftari.AllowUserToResizeRows = false;
            this.dgv_hesabdaftari.AutoGenerateColumns = false;
            this.dgv_hesabdaftari.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_hesabdaftari.ColumnHeadersDefaultCellStyle = style;
            this.dgv_hesabdaftari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_hesabdaftari.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.Longtext1, this.number4DataGridViewTextBoxColumn, this.number3DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn });
            this.dgv_hesabdaftari.Cursor = Cursors.Default;
            this.dgv_hesabdaftari.DataSource = this.bindingSource_0;
            this.dgv_hesabdaftari.EnableHeadersVisualStyles = false;
            this.dgv_hesabdaftari.Location = new Point(6, 0xd6);
            this.dgv_hesabdaftari.MultiSelect = false;
            this.dgv_hesabdaftari.Name = "dgv_hesabdaftari";
            this.dgv_hesabdaftari.ReadOnly = true;
            this.dgv_hesabdaftari.RowHeadersVisible = false;
            this.dgv_hesabdaftari.RowHeadersWidth = 30;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_hesabdaftari.RowsDefaultCellStyle = style2;
            this.dgv_hesabdaftari.RowTemplate.Height = 0x20;
            this.dgv_hesabdaftari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_hesabdaftari.Size = new Size(0x3cf, 0x69);
            this.dgv_hesabdaftari.TabIndex = 7;
            this.dgv_hesabdaftari.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_hesabdaftari_CellFormatting);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Width = 90;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Width = 120;
            this.Longtext1.DataPropertyName = "Longtext1";
            this.Longtext1.HeaderText = "توضیحات";
            this.Longtext1.Name = "Longtext1";
            this.Longtext1.ReadOnly = true;
            this.Longtext1.Width = 320;
            this.number4DataGridViewTextBoxColumn.DataPropertyName = "Number4";
            this.number4DataGridViewTextBoxColumn.HeaderText = "بستانکار";
            this.number4DataGridViewTextBoxColumn.Name = "number4DataGridViewTextBoxColumn";
            this.number4DataGridViewTextBoxColumn.ReadOnly = true;
            this.number4DataGridViewTextBoxColumn.Width = 120;
            this.number3DataGridViewTextBoxColumn.DataPropertyName = "Number3";
            this.number3DataGridViewTextBoxColumn.HeaderText = "بدهکار";
            this.number3DataGridViewTextBoxColumn.Name = "number3DataGridViewTextBoxColumn";
            this.number3DataGridViewTextBoxColumn.ReadOnly = true;
            this.number3DataGridViewTextBoxColumn.Width = 120;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.Width = 130;
            this.bindingSource_0.DataMember = "ZTabel2";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_ctmname.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(0x235, 0x1f);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(0xf6, 0x20);
            this.txt_ctmname.TabIndex = 1;
            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x32f, 0x23);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x49, 0x15);
            this.label1.TabIndex = 6;
            this.label1.Text = "طرف حساب:";
            this.zfxIuuhNbc.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.zfxIuuhNbc.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.zfxIuuhNbc.Location = new Point(0x2c5, 20);
            this.zfxIuuhNbc.Name = "txt_Totalbedehkari";
            this.zfxIuuhNbc.ReadOnly = true;
            this.zfxIuuhNbc.Size = new Size(0xaf, 30);
            this.zfxIuuhNbc.TabIndex = 10;
            this.zfxIuuhNbc.TabStop = false;
            this.zfxIuuhNbc.Text = "0";
            this.zfxIuuhNbc.TextAlign = HorizontalAlignment.Center;
            this.zfxIuuhNbc.TextChanged += new EventHandler(this.zfxIuuhNbc_TextChanged);
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x373, 0x18);
            this.label3.Name = "label3";
            this.label3.Size = new Size(90, 0x15);
            this.label3.TabIndex = 11;
            this.label3.Text = "جمع بدهکاری:";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x2a2, 0x18);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x1f, 0x15);
            this.label4.TabIndex = 0x40;
            this.label4.Text = "ریال";
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x2a2, 60);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x1f, 0x15);
            this.label5.TabIndex = 0x43;
            this.label5.Text = "ریال";
            this.txt_Totalbestan.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Totalbestan.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Totalbestan.Location = new Point(0x2c5, 0x38);
            this.txt_Totalbestan.Name = "txt_Totalbestan";
            this.txt_Totalbestan.ReadOnly = true;
            this.txt_Totalbestan.Size = new Size(0xaf, 30);
            this.txt_Totalbestan.TabIndex = 0x41;
            this.txt_Totalbestan.TabStop = false;
            this.txt_Totalbestan.Text = "0";
            this.txt_Totalbestan.TextAlign = HorizontalAlignment.Center;
            this.txt_Totalbestan.TextChanged += new EventHandler(this.txt_Totalbestan_TextChanged);
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x373, 60);
            this.label6.Name = "label6";
            this.label6.Size = new Size(90, 0x15);
            this.label6.TabIndex = 0x42;
            this.label6.Text = "جمع بستانکاری:";
            this.txt_Natijeh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Natijeh.BackColor = Color.MintCream;
            this.txt_Natijeh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Natijeh.Location = new Point(0xe2, 0x10);
            this.txt_Natijeh.Name = "txt_Natijeh";
            this.txt_Natijeh.ReadOnly = true;
            this.txt_Natijeh.Size = new Size(0x97, 30);
            this.txt_Natijeh.TabIndex = 0x44;
            this.txt_Natijeh.TabStop = false;
            this.txt_Natijeh.Text = "0";
            this.txt_Natijeh.TextAlign = HorizontalAlignment.Center;
            this.txt_Natijeh.TextChanged += new EventHandler(this.txt_Natijeh_TextChanged);
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x176, 20);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0xc6, 0x15);
            this.label8.TabIndex = 0x45;
            this.label8.Text = "نتیجه:طرف حساب مبلغ";
            this.lbl_natijeh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_natijeh.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_natijeh.Location = new Point(8, 20);
            this.lbl_natijeh.Name = "lbl_natijeh";
            this.lbl_natijeh.Size = new Size(0xd5, 0x15);
            this.lbl_natijeh.TabIndex = 0x47;
            this.lbl_natijeh.Text = "ریال بدهکار است.";
            this.lbl_natijeh.Click += new EventHandler(this.lbl_natijeh_Click);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.zfxIuuhNbc);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_Totalbestan);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new Point(9, 0x1a7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x3db, 0x60);
            this.groupBox2.TabIndex = 0x48;
            this.groupBox2.TabStop = false;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.txt_Natijeh);
            this.groupBox4.Controls.Add(this.lbl_natijeh);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Location = new Point(6, 0x17);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x242, 0x34);
            this.groupBox4.TabIndex = 0x49;
            this.groupBox4.TabStop = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.dgv_hesabdaftari_1);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportDataSources.Add(this.bedehkarBestankarBindingSource);
            this.stiReport_0.ReportGuid = "834d293dba514db3ba455ca7be40248d";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.dgv_hesabdaftari_1.Item = this.dgv_hesabdaftari;
            this.dgv_hesabdaftari_1.Name = "dgv_hesabdaftari";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.bindingSource_1.DataMember = "Bedehkar_Bestankar";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.bedehkarBestankarBindingSource.Item = this.bindingSource_1;
            this.bedehkarBestankarBindingSource.Name = "bedehkarBestankarBindingSource";
            this.dgv_hesabdaftari_2.Item = this.dgv_hesabdaftari;
            this.dgv_hesabdaftari_2.Name = "dgv_hesabdaftari";
            this.txaeaywgNZ.EngineVersion = StiEngineVersion.EngineV2;
            this.txaeaywgNZ.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.txaeaywgNZ.ReportAlias = "Report";
            this.txaeaywgNZ.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.txaeaywgNZ.ReportDataSources.Add(this.bedehkarBestankarBindingSource_1);
            this.txaeaywgNZ.ReportGuid = "0e2187f99c904ada9762c7b65855ea51";
            this.txaeaywgNZ.ReportName = "Report";
            this.txaeaywgNZ.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.txaeaywgNZ.ReportUnit = StiReportUnitType.Centimeters;
            this.txaeaywgNZ.ScriptLanguage = StiReportLanguageType.CSharp;
            this.txaeaywgNZ.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.bedehkarBestankarBindingSource_1.Item = this.bindingSource_1;
            this.bedehkarBestankarBindingSource_1.Name = "bedehkarBestankarBindingSource";
            this.groupBox5.Controls.Add(this.dgv_Ctm);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(9, 0x20e);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x3d5, 0x9e);
            this.groupBox5.TabIndex = 0x49;
            this.groupBox5.TabStop = false;
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = Color.PapayaWhip;
            style3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style3.ForeColor = SystemColors.WindowText;
            style3.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style3.SelectionBackColor = SystemColors.Highlight;
            style3.SelectionForeColor = SystemColors.HighlightText;
            style3.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style3;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.orderIDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.bedehkarDataGridViewCheckBoxColumn, this.bestankarDataGridViewCheckBoxColumn, this.date1DataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.jyeelCmwQm, this.date2DataGridViewTextBoxColumn, this.ID_Essential });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_1;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(4, 14);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style4.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.RowHeadersDefaultCellStyle = style4;
            style5.BackColor = Color.Lavender;
            style5.Font = new Font("Tahoma", 9.25f);
            style5.SelectionBackColor = Color.Thistle;
            style5.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style5;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x3cb, 0x8a);
            this.dgv_Ctm.TabIndex = 7;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = style6;
            this.dataGridViewTextBoxColumn1.HeaderText = "ردیف";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 0x2d;
            this.orderIDDataGridViewTextBoxColumn.DataPropertyName = "Order_ID";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.orderIDDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.orderIDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.orderIDDataGridViewTextBoxColumn.Name = "orderIDDataGridViewTextBoxColumn";
            this.orderIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.orderIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmIDDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmNameDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.amountDataGridViewTextBoxColumn.DefaultCellStyle = style10;
            this.amountDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 80;
            this.bedehkarDataGridViewCheckBoxColumn.DataPropertyName = "Bedehkar";
            style11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style11.NullValue = false;
            this.bedehkarDataGridViewCheckBoxColumn.DefaultCellStyle = style11;
            this.bedehkarDataGridViewCheckBoxColumn.HeaderText = "بدهکار";
            this.bedehkarDataGridViewCheckBoxColumn.Name = "bedehkarDataGridViewCheckBoxColumn";
            this.bedehkarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bedehkarDataGridViewCheckBoxColumn.Width = 0x37;
            this.bestankarDataGridViewCheckBoxColumn.DataPropertyName = "Bestankar";
            style12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style12.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style12.NullValue = false;
            this.bestankarDataGridViewCheckBoxColumn.DefaultCellStyle = style12;
            this.bestankarDataGridViewCheckBoxColumn.HeaderText = "بستانکار";
            this.bestankarDataGridViewCheckBoxColumn.Name = "bestankarDataGridViewCheckBoxColumn";
            this.bestankarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bestankarDataGridViewCheckBoxColumn.Width = 0x41;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date1DataGridViewTextBoxColumn.DefaultCellStyle = style13;
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.forBDataGridViewTextBoxColumn.DefaultCellStyle = style14;
            this.forBDataGridViewTextBoxColumn.HeaderText = "بابت";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.Width = 300;
            this.jyeelCmwQm.DataPropertyName = "Vosool";
            style15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style15.NullValue = false;
            this.jyeelCmwQm.DefaultCellStyle = style15;
            this.jyeelCmwQm.HeaderText = "وصول";
            this.jyeelCmwQm.Name = "vosoolDataGridViewCheckBoxColumn";
            this.jyeelCmwQm.ReadOnly = true;
            this.date2DataGridViewTextBoxColumn.DataPropertyName = "Date_2";
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date2DataGridViewTextBoxColumn.DefaultCellStyle = style16;
            this.date2DataGridViewTextBoxColumn.HeaderText = "تاریخ وصول";
            this.date2DataGridViewTextBoxColumn.Name = "date2DataGridViewTextBoxColumn";
            this.date2DataGridViewTextBoxColumn.ReadOnly = true;
            this.ID_Essential.DataPropertyName = "ID_Essential";
            this.ID_Essential.HeaderText = "کد اختصاصی";
            this.ID_Essential.Name = "ID_Essential";
            this.ID_Essential.ReadOnly = true;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x25, 220);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 0x4a;
            this.txt_Date.TabStop = false;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Time.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_Time.BorderStyle = BorderStyle.FixedSingle;
            this.txt_Time.Cursor = Cursors.Hand;
            this.txt_Time.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.ForeColor = Color.Black;
            this.txt_Time.Location = new Point(0xbf, 0xd8);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.Size = new Size(0xf6, 0x20);
            this.txt_Time.TabIndex = 0x4b;
            this.txt_Time.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_Time.TextAlign = ContentAlignment.MiddleCenter;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.gclass9_0.ClearBeforeFill = true;
            this.bedehkar_BestankarTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x38a, 0x84);
            base.Controls.Add(this.txt_Time);
            base.Controls.Add(this.txt_Date);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_HesabCtm";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "حساب کامل مشتریان(حساب دفتری+بدهکاری های سفارشات تعمیری و فاکتورها)";
            base.FormClosing += new FormClosingEventHandler(this.Frm_HesabCtm_FormClosing);
            base.Load += new EventHandler(this.Frm_HesabCtm_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_HesabCtm_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.radButton1.EndInit();
            this.btn_Gozaresh.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_search.EndInit();
            ((ISupportInitialize) this.dgv_hesabdaftari).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.groupBox5.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void labelX1_Click(object sender, EventArgs e)
        {
        }

        private void lbl_natijeh_Click(object sender, EventArgs e)
        {
            try
            {
                this.txaeaywgNZ.Dispose();
                this.txaeaywgNZ.Load(Application.StartupPath + @"\Reportgozaresh1.mrt");
                this.txaeaywgNZ.RegData(this.databaseDataSet_0.Bedehkar_Bestankar);
                this.txaeaywgNZ.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void method_0(object sender, EventArgs e)
        {
            if ((this.txt_ctmname.Text == "انتخاب مشتری(کلیک کنید)") | (this.txt_ctmname.Text == ""))
            {
                MessageBox.Show("لطفا ابتدا مشتری موردنظر را انتخاب نمایید");
            }
            else
            {
                try
                {
                    Frm_Hesabdaftarinew hesabdaftarinew2 = new Frm_Hesabdaftarinew {
                        Dataclearclass1 = 1
                    };
                    hesabdaftarinew2.ShowDialog();
                    if (Class1.string_2 != "")
                    {
                        this.txt_ctmname.Text = Class1.string_2;
                    }
                    this.chkbox_date.Checked = false;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.dgv_hesabdaftari.DataSource = dataTable;
                    this.databaseDataSet_0.ZTabel2.Clear();
                    adapter.Fill(this.databaseDataSet_0.ZTabel2);
                    this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                    if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                    {
                        double num = 0.0;
                        foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num += System.Convert.ToDouble(row.Cells[5].Value);
                        }
                        this.zfxIuuhNbc.Text = num.ToString();
                        double num2 = 0.0;
                        foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                        {
                            num2 += System.Convert.ToDouble(row2.Cells[4].Value);
                        }
                        this.txt_Totalbestan.Text = num2.ToString();
                        double num3 = num - num2;
                        if (num3 >= 0.0)
                        {
                            this.txt_Natijeh.Text = num3.ToString();
                            this.lbl_natijeh.Text = "ریال بدهکار است";
                        }
                        if (num3 < 0.0)
                        {
                            this.txt_Natijeh.Text = (num3 * -1.0).ToString();
                            this.lbl_natijeh.Text = "ریال بستانکار است";
                        }
                    }
                    else
                    {
                        this.zfxIuuhNbc.Text = "0";
                        this.txt_Totalbestan.Text = "0";
                        this.txt_Natijeh.Text = "0";
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                }
            }
        }

        private void method_1(object sender, EventArgs e)
        {
            try
            {
                int index = 0;
                if (this.dgv_hesabdaftari.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از موارد را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    index = this.dgv_hesabdaftari.SelectedRows[0].Index;
                    string str = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[0].Value);
                    string str2 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[1].Value);
                    string str3 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[2].Value);
                    string str4 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[5].Value);
                    string str5 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[4].Value);
                    string str6 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[6].Value);
                    string str7 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[3].Value);
                    Frm_Hesabdaftarinew hesabdaftarinew2 = new Frm_Hesabdaftarinew {
                        Datactmid1 = str2,
                        Dataradifid = str,
                        Dataamountbedeh = str4,
                        Databestankar = str5,
                        Datadiscrip = str7,
                        String_0 = str6,
                        Dataclearclass1 = 1,
                        Datactmname1 = str3,
                        Dataupdate1 = 1
                    };
                    hesabdaftarinew2.ShowDialog();
                    try
                    {
                        if (this.chkbox_date.Checked)
                        {
                            string text = this.date_start.Text;
                            string str9 = this.date_end.Text;
                            try
                            {
                                SqlConnection connection = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand selectCommand = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str9 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection
                                };
                                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                DataTable dataTable = new DataTable();
                                connection.Open();
                                adapter.Fill(dataTable);
                                connection.Close();
                                this.dgv_hesabdaftari.DataSource = dataTable;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                {
                                    double num2 = 0.0;
                                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num2 += System.Convert.ToDouble(row.Cells[5].Value);
                                    }
                                    this.zfxIuuhNbc.Text = num2.ToString();
                                    double num3 = 0.0;
                                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num3 += System.Convert.ToDouble(row2.Cells[4].Value);
                                    }
                                    this.txt_Totalbestan.Text = num3.ToString();
                                    double num4 = num2 - num3;
                                    if (num4 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num4.ToString();
                                        this.lbl_natijeh.Text = "ریال بدهکار است";
                                    }
                                    if (num4 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num4 * -1.0).ToString();
                                        this.lbl_natijeh.Text = "ریال بستانکار است";
                                    }
                                }
                                else
                                {
                                    this.zfxIuuhNbc.Text = "0";
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = "0";
                                }
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        else
                        {
                            try
                            {
                                SqlConnection connection2 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command2 = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                                DataTable table2 = new DataTable();
                                connection2.Open();
                                adapter2.Fill(table2);
                                connection2.Close();
                                this.dgv_hesabdaftari.DataSource = table2;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter2.Fill(this.databaseDataSet_0.ZTabel2);
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                {
                                    double num5 = 0.0;
                                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num5 += System.Convert.ToDouble(row3.Cells[5].Value);
                                    }
                                    this.zfxIuuhNbc.Text = num5.ToString();
                                    double num6 = 0.0;
                                    foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num6 += System.Convert.ToDouble(row4.Cells[4].Value);
                                    }
                                    this.txt_Totalbestan.Text = num6.ToString();
                                    double num7 = num5 - num6;
                                    if (num7 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num7.ToString();
                                        this.lbl_natijeh.Text = "ریال بدهکار است";
                                    }
                                    if (num7 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num7 * -1.0).ToString();
                                        this.lbl_natijeh.Text = "ریال بستانکار است";
                                    }
                                }
                                else
                                {
                                    this.zfxIuuhNbc.Text = "0";
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = "0";
                                }
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات-");
                        base.Close();
                    }
                }
                try
                {
                    this.dgv_hesabdaftari.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                string str = System.Convert.ToString(this.dgv_hesabdaftari.Rows[0].Cells[1].Value);
                this.class2_0.method_5("SELECT FName + ' ' + LName AS Fullname FROM Customers where id= N'" + str + "'");
                this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + str + "'");
                string str2 = this.label8.Text + " " + this.txt_Natijeh.Text + " " + this.lbl_natijeh.Text;
                new Class13.Class14().method_0("update ZTabel1 set Longtext4= N'" + str2 + "' WHERE ID= 1 ");
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel1 where ID = 1 ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                SqlCommand command2 = new SqlCommand {
                    CommandText = "select * from Bedehkar_Bestankar where Ctm_ID Like '" + str + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                DataTable table2 = new DataTable();
                connection.Open();
                adapter2.Fill(table2);
                connection.Close();
                this.databaseDataSet_0.ZTabel1.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel1);
                this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                try
                {
                    this.txaeaywgNZ.Dispose();
                    this.txaeaywgNZ.Load(Application.StartupPath + @"\Reportgozaresh1.mrt");
                    this.txaeaywgNZ.RegData(this.databaseDataSet_0.Bedehkar_Bestankar);
                    this.txaeaywgNZ.Show();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch
            {
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.textBox1.Text != string.Empty)
                {
                    this.textBox1.Text = string.Format("{0:N0}", double.Parse(this.textBox1.Text.Replace(",", "")));
                    this.textBox1.Select(this.textBox1.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            try
            {
                this.double_0 = 0.0;
                this.double_1 = 0.0;
                this.double_2 = 0.0;
                this.textBox1.Text = "0";
                this.zfxIuuhNbc.Text = "0";
                this.txt_Totalbestan.Text = "0";
                this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                this.chkbox_date.Checked = false;
                string str = Class1.string_2;
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                new Frm_Selectctm().ShowDialog();
                if (Class1.string_2 != "")
                {
                    this.txt_ctmname.Text = Class1.string_2;
                }
                else
                {
                    Class1.string_2 = str;
                }
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.dgv_hesabdaftari.DataSource = dataTable;
                this.databaseDataSet_0.ZTabel2.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                string str2 = Class1.string_12;
                double num = 0.0;
                try
                {
                    this.bindingSource_1.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + str2 + "' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                    if (this.dgv_Ctm.RowCount > 0)
                    {
                        foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                        {
                            num += System.Convert.ToDouble(row.Cells[4].Value);
                        }
                        this.double_2 = num;
                    }
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
                if (this.dgv_hesabdaftari.RowCount > 0)
                {
                    double num2 = 0.0;
                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num2 += System.Convert.ToDouble(row2.Cells[5].Value);
                    }
                    double num3 = 0.0;
                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num3 += System.Convert.ToDouble(row3.Cells[4].Value);
                    }
                    double num4 = (num2 - num3) + num;
                    if (num4 >= 0.0)
                    {
                        this.txt_Natijeh.Text = num4.ToString();
                        this.lbl_natijeh.Text = "ریال بدهکار است";
                    }
                    if (num4 < 0.0)
                    {
                        this.txt_Natijeh.Text = (num4 * -1.0).ToString();
                        this.lbl_natijeh.Text = "ریال بستانکار است";
                    }
                    this.double_0 = num2 + num;
                    this.double_1 = num3;
                    this.zfxIuuhNbc.Text = this.double_0.ToString();
                    this.txt_Totalbestan.Text = this.double_1.ToString();
                    this.textBox1.Text = this.double_2.ToString();
                }
                else
                {
                    this.zfxIuuhNbc.Text = num.ToString();
                    this.txt_Totalbestan.Text = "0";
                    this.txt_Natijeh.Text = num.ToString();
                    this.lbl_natijeh.Text = "ریال بدهکار است";
                    this.double_0 = num;
                    this.double_1 = 0.0;
                    this.textBox1.Text = num.ToString();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
            }
        }

        private void txt_Natijeh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Natijeh.Text != string.Empty)
                {
                    this.txt_Natijeh.Text = string.Format("{0:N0}", double.Parse(this.txt_Natijeh.Text.Replace(",", "")));
                    this.txt_Natijeh.Select(this.txt_Natijeh.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Totalbestan_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Totalbestan.Text != string.Empty)
                {
                    this.txt_Totalbestan.Text = string.Format("{0:N0}", double.Parse(this.txt_Totalbestan.Text.Replace(",", "")));
                    this.txt_Totalbestan.Select(this.txt_Totalbestan.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void zfxIuuhNbc_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.zfxIuuhNbc.Text != string.Empty)
                {
                    this.zfxIuuhNbc.Text = string.Format("{0:N0}", double.Parse(this.zfxIuuhNbc.Text.Replace(",", "")));
                    this.zfxIuuhNbc.Select(this.zfxIuuhNbc.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

