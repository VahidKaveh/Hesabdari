namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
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

    public class Frm_SbtTwork : Form
    {
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private Button btn_addsave;
        private Button button1;
        private Button button2;
        private Button button3;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn Ctm_ID;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Tamir;
        private Font font_0;
        private GroupBox grpbox_NotRepaired;
        private GroupBox grpbox_Sbtrepaire;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID;
        private int int_0;
        private Label label10;
        private Label label11;
        private Label label17;
        private LabelX lbl_worked;
        private TextBox lblmakhfiCom;
        private ListBox listBox1;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private OrdersTableAdapter ordersTableAdapter_0;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private SqlConnection sqlConnection_0;
        private string string_0;
        private DataGridViewTextBoxColumn txt_124;
        private TextBox txt_CtmName;
        private RadDropDownList txt_new;

        public Frm_SbtTwork()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.font_0 = new Font("Tahoma", 9f);
            this.int_0 = -1;
            this.InitializeComponent();
        }

        private void btn_addsave_Click(object sender, EventArgs e)
        {
            if (this.dgv_Tamir.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                int index = this.dgv_Tamir.SelectedRows[0].Index;
                try
                {
                    if (this.txt_new.Text == "")
                    {
                        MessageBox.Show("هیچ موردی وارد نشده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        return;
                    }
                    this.listBox1.Items.Add(this.txt_new.Text);
                    this.txt_new.Text = null;
                    string str = "";
                    int count = this.listBox1.Items.Count;
                    for (int i = 0; i < count; i++)
                    {
                        if ((this.listBox1.Items[i].ToString() != "") && (this.listBox1.Items[i].ToString() != null))
                        {
                            if ((str == "") | (str == null))
                            {
                                str = this.listBox1.Items[i].ToString();
                            }
                            else
                            {
                                str = str + "\r\n" + this.listBox1.Items[i].ToString();
                            }
                        }
                    }
                    new Class13.Class14().method_0("update Orders set txt_124='" + str + "' WHERE ID=" + this.string_0);
                    this.Refresh();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در ثبت اطلاعات");
                }
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                try
                {
                    this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
                this.int_0 = -1;
                this.txt_new.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_new.Text == "") | (this.txt_new.Text == null))
                {
                    this.listBox1.Items.RemoveAt(this.int_0);
                }
                else
                {
                    this.listBox1.Items[this.int_0] = this.txt_new.Text;
                }
            }
            catch
            {
            }
            if (this.dgv_Tamir.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                int index = this.dgv_Tamir.SelectedRows[0].Index;
                try
                {
                    this.txt_new.Text = null;
                    string str = "";
                    int count = this.listBox1.Items.Count;
                    for (int i = 0; i < count; i++)
                    {
                        if ((this.listBox1.Items[i].ToString() != "") | (this.listBox1.Items[i].ToString() != null))
                        {
                            if ((str == "") | (str == null))
                            {
                                str = this.listBox1.Items[i].ToString();
                            }
                            else
                            {
                                str = str + "\r\n" + this.listBox1.Items[i].ToString();
                            }
                        }
                    }
                    new Class13.Class14().method_0("update Orders set txt_124='" + str + "' WHERE ID=" + this.string_0);
                    PersianCalendar calendar = new PersianCalendar();
                    string str2 = "";
                    string str3 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str2 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str3 = "0";
                    }
                    string str4 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                    string str5 = DateTime.Now.ToString("T");
                    string str6 = "ثبت فعالیت های انجام شده بر روی دستگاه برای سفارش شماره " + this.string_0;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                    this.Refresh();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در ثبت اطلاعات");
                }
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                try
                {
                    this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
                this.int_0 = -1;
                this.button1.Visible = false;
                this.button3.Visible = false;
                this.button2.Visible = false;
                this.btn_addsave.Enabled = true;
                this.btn_addsave.BackColor = Color.FromArgb(120, 0xff, 200);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.button1.Visible = false;
            this.button2.Visible = false;
            this.button3.Visible = false;
            this.btn_addsave.Enabled = true;
            this.txt_new.Text = null;
            this.btn_addsave.BackColor = Color.FromArgb(120, 0xff, 200);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                this.listBox1.Items.RemoveAt(this.int_0);
            }
            catch
            {
            }
            if (this.dgv_Tamir.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                int index = this.dgv_Tamir.SelectedRows[0].Index;
                try
                {
                    this.txt_new.Text = null;
                    string str = "";
                    int count = this.listBox1.Items.Count;
                    for (int i = 0; i < count; i++)
                    {
                        if ((this.listBox1.Items[i].ToString() != "") | (this.listBox1.Items[i].ToString() != null))
                        {
                            if ((str == "") | (str == null))
                            {
                                str = this.listBox1.Items[i].ToString();
                            }
                            else
                            {
                                str = str + "\r\n" + this.listBox1.Items[i].ToString();
                            }
                        }
                    }
                    new Class13.Class14().method_0("update Orders set txt_124='" + str + "' WHERE ID=" + this.string_0);
                    PersianCalendar calendar = new PersianCalendar();
                    string str2 = "";
                    string str3 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str2 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str3 = "0";
                    }
                    string str4 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                    string str5 = DateTime.Now.ToString("T");
                    string str6 = "حذف فعالیت های انجام شده بر روی دستگاه برای سفارش شماره  " + this.string_0;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                    this.Refresh();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در ثبت اطلاعات");
                }
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                try
                {
                    this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
                this.int_0 = -1;
                this.button1.Visible = false;
                this.button3.Visible = false;
                this.button2.Visible = false;
                this.btn_addsave.Enabled = true;
                this.btn_addsave.BackColor = Color.FromArgb(120, 0xff, 200);
            }
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tamir_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgv_Tamir.Rows.Count > 0)
                {
                    this.listBox1.Items.Clear();
                    this.string_0 = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[0].Value.ToString();
                    string str = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[5].Value.ToString();
                    if ((str != "") && (str != null))
                    {
                        foreach (string str2 in str.Split(new string[] { "\r\n" }, StringSplitOptions.None))
                        {
                            if ((str2 != "") | (str2 != null))
                            {
                                this.listBox1.Items.Add(str2);
                            }
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tamir_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_Tamir_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.dgv_Tamir.Rows.Count > 0)
                {
                    this.listBox1.Items.Clear();
                    this.string_0 = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[0].Value.ToString();
                    string str = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[5].Value.ToString();
                    if ((str != "") && (str != null))
                    {
                        foreach (string str2 in str.Split(new string[] { "\r\n" }, StringSplitOptions.None))
                        {
                            if ((str2 != "") | (str2 != null))
                            {
                                this.listBox1.Items.Add(str2);
                            }
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tamir_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Tamir_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Tamir.Focus();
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

        private void Frm_SbtTwork_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtTwork_Load(object sender, EventArgs e)
        {
            try
            {
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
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
                string text1 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str, calendar.GetMonth(DateTime.Now), "/", str2, calendar.GetDayOfMonth(DateTime.Now) });
                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
                this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
                this.dgv_Tamir.ClearSelection();
                this.listBox1.Items.Clear();
                SqlCommand command = new SqlCommand("SELECT * FROM Computer ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.txt_new.DataSource = null;
                this.txt_new.DataSource = table;
                this.txt_new.DisplayMember = "Namemodel";
                this.txt_new.ValueMember = "ID";
                this.txt_new.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.txt_new.Text = null;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void grpbox_Sbtrepaire_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            DataGridViewCellStyle style10 = new DataGridViewCellStyle();
            DataGridViewCellStyle style11 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtTwork));
            this.grpbox_NotRepaired = new GroupBox();
            this.cmb_Model = new ComboBox();
            this.label17 = new Label();
            this.label11 = new Label();
            this.txt_CtmName = new TextBox();
            this.label10 = new Label();
            this.dgv_Tamir = new DataGridView();
            this.grpbox_Sbtrepaire = new GroupBox();
            this.txt_new = new RadDropDownList();
            this.button3 = new Button();
            this.button2 = new Button();
            this.button1 = new Button();
            this.lbl_worked = new LabelX();
            this.listBox1 = new ListBox();
            this.btn_addsave = new Button();
            this.lblmakhfiCom = new TextBox();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.ID = new DataGridViewTextBoxColumn();
            this.Ctm_ID = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt_124 = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.grpbox_NotRepaired.SuspendLayout();
            ((ISupportInitialize) this.dgv_Tamir).BeginInit();
            this.grpbox_Sbtrepaire.SuspendLayout();
            this.txt_new.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.grpbox_NotRepaired.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.grpbox_NotRepaired.Controls.Add(this.cmb_Model);
            this.grpbox_NotRepaired.Controls.Add(this.label17);
            this.grpbox_NotRepaired.Controls.Add(this.label11);
            this.grpbox_NotRepaired.Controls.Add(this.txt_CtmName);
            this.grpbox_NotRepaired.Controls.Add(this.label10);
            this.grpbox_NotRepaired.Controls.Add(this.dgv_Tamir);
            this.grpbox_NotRepaired.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_NotRepaired.Location = new Point(9, 7);
            this.grpbox_NotRepaired.Name = "grpbox_NotRepaired";
            this.grpbox_NotRepaired.RightToLeft = RightToLeft.Yes;
            this.grpbox_NotRepaired.Size = new Size(0x3db, 0x13d);
            this.grpbox_NotRepaired.TabIndex = 0;
            this.grpbox_NotRepaired.TabStop = false;
            this.grpbox_NotRepaired.Text = "سفارشات تعمیر نشده";
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(8, 20);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xc3, 0x1d);
            this.cmb_Model.TabIndex = 0x18;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label17.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0xcf, 0x17);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x6a, 0x19);
            this.label17.TabIndex = 0x19;
            this.label17.Text = "فیلتر بر اساس گروه:";
            this.label11.Font = new Font("Tahoma", 8.25f);
            this.label11.Location = new Point(0x13f, 0x1a);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x184, 0x21);
            this.label11.TabIndex = 8;
            this.label11.Text = "شما می توانید سفارش مورد نظر خود را با وارد نمودن بارکد سفارش،کدسفارش،نام مشتری،مدل دستگاه و یا سریال دستگاه جستجو نمایید.";
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x2ca, 0x1c);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0xc7, 0x1d);
            this.txt_CtmName.TabIndex = 1;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.label10.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x394, 0x1f);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x31, 0x15);
            this.label10.TabIndex = 4;
            this.label10.Text = "جستجو:";
            this.dgv_Tamir.AllowUserToAddRows = false;
            this.dgv_Tamir.AllowUserToDeleteRows = false;
            this.dgv_Tamir.AllowUserToResizeColumns = false;
            this.dgv_Tamir.AllowUserToResizeRows = false;
            this.dgv_Tamir.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.dgv_Tamir.AutoGenerateColumns = false;
            this.dgv_Tamir.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Tamir.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Tamir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Tamir.Columns.AddRange(new DataGridViewColumn[] { this.ID, this.Ctm_ID, this.ctmFullNameDataGridViewTextBoxColumn, this.mobTypeDataGridViewTextBoxColumn, this.problemsDataGridViewTextBoxColumn, this.txt_124, this.brdSerialDataGridViewTextBoxColumn, this.accessoriesDataGridViewTextBoxColumn, this.servicesDataGridViewTextBoxColumn, this.regTimeDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn, this.Barcode });
            this.dgv_Tamir.Cursor = Cursors.Default;
            this.dgv_Tamir.DataSource = this.bindingSource_0;
            this.dgv_Tamir.EnableHeadersVisualStyles = false;
            this.dgv_Tamir.Location = new Point(6, 0x42);
            this.dgv_Tamir.MultiSelect = false;
            this.dgv_Tamir.Name = "dgv_Tamir";
            this.dgv_Tamir.ReadOnly = true;
            this.dgv_Tamir.RowHeadersVisible = false;
            this.dgv_Tamir.RowHeadersWidth = 20;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.ForeColor = Color.DimGray;
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Tamir.RowsDefaultCellStyle = style2;
            this.dgv_Tamir.RowTemplate.Height = 0x20;
            this.dgv_Tamir.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Tamir.Size = new Size(0x3cf, 0xf4);
            this.dgv_Tamir.TabIndex = 2;
            this.dgv_Tamir.CellClick += new DataGridViewCellEventHandler(this.dgv_Tamir_CellClick);
            this.dgv_Tamir.CellContentClick += new DataGridViewCellEventHandler(this.dgv_Tamir_CellContentClick);
            this.dgv_Tamir.CellEnter += new DataGridViewCellEventHandler(this.dgv_Tamir_CellEnter);
            this.dgv_Tamir.MouseEnter += new EventHandler(this.dgv_Tamir_MouseEnter);
            this.dgv_Tamir.MouseUp += new MouseEventHandler(this.dgv_Tamir_MouseUp);
            this.grpbox_Sbtrepaire.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_new);
            this.grpbox_Sbtrepaire.Controls.Add(this.button3);
            this.grpbox_Sbtrepaire.Controls.Add(this.button2);
            this.grpbox_Sbtrepaire.Controls.Add(this.button1);
            this.grpbox_Sbtrepaire.Controls.Add(this.lbl_worked);
            this.grpbox_Sbtrepaire.Controls.Add(this.listBox1);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_addsave);
            this.grpbox_Sbtrepaire.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Sbtrepaire.Location = new Point(6, 330);
            this.grpbox_Sbtrepaire.Name = "grpbox_Sbtrepaire";
            this.grpbox_Sbtrepaire.RightToLeft = RightToLeft.Yes;
            this.grpbox_Sbtrepaire.Size = new Size(990, 280);
            this.grpbox_Sbtrepaire.TabIndex = 10;
            this.grpbox_Sbtrepaire.TabStop = false;
            this.grpbox_Sbtrepaire.Enter += new EventHandler(this.grpbox_Sbtrepaire_Enter);
            this.txt_new.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_new.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_new.AutoSize = false;
            this.txt_new.BackColor = SystemColors.Control;
            this.txt_new.Font = new Font("B Yekan", 9f);
            this.txt_new.ForeColor = Color.Black;
            this.txt_new.Location = new Point(0x9e, 0x12);
            this.txt_new.Name = "txt_new";
            this.txt_new.RightToLeft = RightToLeft.Yes;
            this.txt_new.RootElement.Alignment = ContentAlignment.TopLeft;
            this.txt_new.RootElement.AutoSize = false;
            this.txt_new.RootElement.CanFocus = true;
            this.txt_new.Size = new Size(0x33a, 0x1d);
            this.txt_new.TabIndex = 11;
            this.txt_new.KeyPress += new KeyPressEventHandler(this.txt_new_KeyPress);
            this.txt_new.KeyDown += new KeyEventHandler(this.txt_new_KeyDown);
            this.txt_new.Enter += new EventHandler(this.txt_new_Enter);
            this.button3.BackColor = Color.FromArgb(0xff, 0xc0, 0xc0);
            this.button3.Cursor = Cursors.Hand;
            this.button3.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button3.Location = new Point(6, 0x79);
            this.button3.Name = "button3";
            this.button3.Size = new Size(0x92, 0x1c);
            this.button3.TabIndex = 0x47;
            this.button3.Text = "حذف";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Visible = false;
            this.button3.Click += new EventHandler(this.button3_Click);
            this.button2.BackColor = Color.FromArgb(0xff, 0xc0, 0xc0);
            this.button2.Cursor = Cursors.Hand;
            this.button2.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button2.Location = new Point(6, 0x57);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x92, 0x1c);
            this.button2.TabIndex = 70;
            this.button2.Text = "انصراف";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Visible = false;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.button1.BackColor = Color.FromArgb(120, 0xff, 200);
            this.button1.Cursor = Cursors.Hand;
            this.button1.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button1.Location = new Point(6, 0x37);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x92, 0x1c);
            this.button1.TabIndex = 0x45;
            this.button1.Text = "ذخیره";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Visible = false;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.lbl_worked.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_worked.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderBottomColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderBottomWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderLeftColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderLeftWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderRightColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderRightWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderTopColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderTopWidth = 1;
            this.lbl_worked.BackgroundStyle.CornerType = eCornerType.Square;
            this.lbl_worked.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_worked.Location = new Point(0x2ea, 0xf4);
            this.lbl_worked.Name = "lbl_worked";
            this.lbl_worked.Size = new Size(0xee, 30);
            this.lbl_worked.TabIndex = 0x44;
            this.lbl_worked.Text = "جهت ویرایش بر روی سطر موردنظر دابل کلیک کنید.";
            this.lbl_worked.TextAlignment = StringAlignment.Center;
            this.lbl_worked.WordWrap = true;
            this.lbl_worked.Click += new EventHandler(this.lbl_worked_Click);
            this.listBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.listBox1.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new Point(0x9e, 0x36);
            this.listBox1.Name = "listBox1";
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new Size(0x33a, 0xb8);
            this.listBox1.TabIndex = 0x43;
            this.listBox1.SelectedIndexChanged += new EventHandler(this.listBox1_SelectedIndexChanged);
            this.listBox1.MouseDoubleClick += new MouseEventHandler(this.listBox1_MouseDoubleClick);
            this.btn_addsave.BackColor = Color.FromArgb(120, 0xff, 200);
            this.btn_addsave.Cursor = Cursors.Hand;
            this.btn_addsave.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_addsave.Location = new Point(6, 0x13);
            this.btn_addsave.Name = "btn_addsave";
            this.btn_addsave.Size = new Size(0x92, 0x1c);
            this.btn_addsave.TabIndex = 0x42;
            this.btn_addsave.Text = "+";
            this.btn_addsave.UseVisualStyleBackColor = false;
            this.btn_addsave.Click += new EventHandler(this.btn_addsave_Click);
            this.lblmakhfiCom.Location = new Point(0x428, 0x27a);
            this.lblmakhfiCom.Multiline = true;
            this.lblmakhfiCom.Name = "lblmakhfiCom";
            this.lblmakhfiCom.Size = new Size(0x192, 0x5e);
            this.lblmakhfiCom.TabIndex = 6;
            this.lblmakhfiCom.Visible = false;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_1.DataMember = "Component";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.ID.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ID.DefaultCellStyle = style3;
            this.ID.HeaderText = "کد سفارش";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Width = 90;
            this.Ctm_ID.DataPropertyName = "Ctm_ID";
            this.Ctm_ID.HeaderText = "کد مشتری";
            this.Ctm_ID.Name = "Ctm_ID";
            this.Ctm_ID.ReadOnly = true;
            this.Ctm_ID.Width = 90;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmFullNameDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.Width = 150;
            this.mobTypeDataGridViewTextBoxColumn.DataPropertyName = "Mob_Type";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.mobTypeDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.mobTypeDataGridViewTextBoxColumn.HeaderText = "مدل دستگاه";
            this.mobTypeDataGridViewTextBoxColumn.Name = "mobTypeDataGridViewTextBoxColumn";
            this.mobTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.mobTypeDataGridViewTextBoxColumn.Width = 200;
            this.problemsDataGridViewTextBoxColumn.DataPropertyName = "Problems";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.problemsDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.problemsDataGridViewTextBoxColumn.HeaderText = "ایراد";
            this.problemsDataGridViewTextBoxColumn.Name = "problemsDataGridViewTextBoxColumn";
            this.problemsDataGridViewTextBoxColumn.ReadOnly = true;
            this.problemsDataGridViewTextBoxColumn.Width = 150;
            this.txt_124.DataPropertyName = "txt_124";
            this.txt_124.HeaderText = "موارد انجام شده جهت تعمیر دستگاه";
            this.txt_124.Name = "txt_124";
            this.txt_124.ReadOnly = true;
            this.txt_124.Width = 600;
            this.brdSerialDataGridViewTextBoxColumn.DataPropertyName = "Brd_Serial";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.brdSerialDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.brdSerialDataGridViewTextBoxColumn.HeaderText = "سریال دستگاه";
            this.brdSerialDataGridViewTextBoxColumn.Name = "brdSerialDataGridViewTextBoxColumn";
            this.brdSerialDataGridViewTextBoxColumn.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.Width = 120;
            this.accessoriesDataGridViewTextBoxColumn.DataPropertyName = "Accessories";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.accessoriesDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.accessoriesDataGridViewTextBoxColumn.HeaderText = "متعلقات";
            this.accessoriesDataGridViewTextBoxColumn.Name = "accessoriesDataGridViewTextBoxColumn";
            this.accessoriesDataGridViewTextBoxColumn.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn.Width = 0x55;
            this.servicesDataGridViewTextBoxColumn.DataPropertyName = "Services";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.servicesDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.servicesDataGridViewTextBoxColumn.HeaderText = "سایر خدمات";
            this.servicesDataGridViewTextBoxColumn.Name = "servicesDataGridViewTextBoxColumn";
            this.servicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicesDataGridViewTextBoxColumn.Width = 110;
            this.regTimeDataGridViewTextBoxColumn.DataPropertyName = "Reg_Time";
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.regTimeDataGridViewTextBoxColumn.DefaultCellStyle = style10;
            this.regTimeDataGridViewTextBoxColumn.HeaderText = "ساعت ثبت";
            this.regTimeDataGridViewTextBoxColumn.Name = "regTimeDataGridViewTextBoxColumn";
            this.regTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.regTimeDataGridViewTextBoxColumn.Width = 0x5f;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.regDateDataGridViewTextBoxColumn.DefaultCellStyle = style11;
            this.regDateDataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.Width = 90;
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3ed, 0x268);
            base.Controls.Add(this.lblmakhfiCom);
            base.Controls.Add(this.grpbox_Sbtrepaire);
            base.Controls.Add(this.grpbox_NotRepaired);
            this.Cursor = Cursors.Default;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SbtTwork";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت کارهای انجام شده بر روی دستگاه";
            base.Load += new EventHandler(this.Frm_SbtTwork_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtTwork_KeyDown);
            this.grpbox_NotRepaired.ResumeLayout(false);
            this.grpbox_NotRepaired.PerformLayout();
            ((ISupportInitialize) this.dgv_Tamir).EndInit();
            this.grpbox_Sbtrepaire.ResumeLayout(false);
            this.txt_new.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void lbl_worked_Click(object sender, EventArgs e)
        {
        }

        private void listBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (((this.listBox1.Items.Count > 0) && (this.listBox1.SelectedItem.ToString() != "")) && (this.listBox1.SelectedItem.ToString() != null))
                {
                    this.int_0 = -1;
                    this.int_0 = this.listBox1.SelectedIndex;
                    this.txt_new.Text = this.listBox1.SelectedItem.ToString();
                    this.button1.Visible = true;
                    this.button3.Visible = true;
                    this.button2.Visible = true;
                    this.btn_addsave.Enabled = false;
                    this.btn_addsave.BackColor = Color.FromKnownColor(KnownColor.Control);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "----خطا----");
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
            if (this.dgv_Tamir.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                int index = this.dgv_Tamir.SelectedRows[0].Index;
                try
                {
                    string str = "";
                    for (int i = 0; i < this.listBox1.Items.Count; i++)
                    {
                        object obj2 = str;
                        str = string.Concat(new object[] { obj2, str, "\r\n", this.listBox1.Items[i] });
                    }
                    new Class13.Class14().method_0("update Orders set txt_124='" + str + "' WHERE ID=" + this.string_0);
                    MessageBox.Show("تغییرات انجام شده برای سفارش مورد نظر با موفقیت ذخیره شد ");
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در ثبت اطلاعات");
                }
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                try
                {
                    this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
        }

        private void method_3(object sender, KeyEventArgs e)
        {
            if (this.dgv_Tamir.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا ابتدا سفارش مورد نطر را از لیست بالا انتخاب نمایید");
                this.txt_new.Text = "";
            }
            else if (e.KeyCode == Keys.Enter)
            {
                if (this.btn_addsave.Enabled)
                {
                    if (this.dgv_Tamir.SelectedRows.Count <= 0)
                    {
                        MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        int index = this.dgv_Tamir.SelectedRows[0].Index;
                        try
                        {
                            if (this.txt_new.Text == "")
                            {
                                MessageBox.Show("هیچ موردی وارد نشده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                return;
                            }
                            this.listBox1.Items.Add(this.txt_new.Text);
                            this.txt_new.Text = null;
                            string str = "";
                            int count = this.listBox1.Items.Count;
                            for (int i = 0; i < count; i++)
                            {
                                if ((this.listBox1.Items[i].ToString() != "") && (this.listBox1.Items[i].ToString() != null))
                                {
                                    if ((str == "") | (str == null))
                                    {
                                        str = this.listBox1.Items[i].ToString();
                                    }
                                    else
                                    {
                                        str = str + "\r\n" + this.listBox1.Items[i].ToString();
                                    }
                                }
                            }
                            new Class13.Class14().method_0("update Orders set txt_124='" + str + "' WHERE ID=" + this.string_0);
                            this.Refresh();
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطا در ثبت اطلاعات");
                        }
                        this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                        try
                        {
                            this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                        this.int_0 = -1;
                        this.txt_new.Focus();
                    }
                }
                else
                {
                    try
                    {
                        if ((this.txt_new.Text == "") | (this.txt_new.Text == null))
                        {
                            this.listBox1.Items.RemoveAt(this.int_0);
                        }
                        else
                        {
                            this.listBox1.Items[this.int_0] = this.txt_new.Text;
                        }
                    }
                    catch
                    {
                    }
                    if (this.dgv_Tamir.SelectedRows.Count > 0)
                    {
                        int num4 = this.dgv_Tamir.SelectedRows[0].Index;
                        try
                        {
                            this.txt_new.Text = null;
                            string str2 = "";
                            int num5 = this.listBox1.Items.Count;
                            for (int j = 0; j < num5; j++)
                            {
                                if ((this.listBox1.Items[j].ToString() != "") | (this.listBox1.Items[j].ToString() != null))
                                {
                                    if ((str2 == "") | (str2 == null))
                                    {
                                        str2 = this.listBox1.Items[j].ToString();
                                    }
                                    else
                                    {
                                        str2 = str2 + "\r\n" + this.listBox1.Items[j].ToString();
                                    }
                                }
                            }
                            new Class13.Class14().method_0("update Orders set txt_124='" + str2 + "' WHERE ID=" + this.string_0);
                            this.Refresh();
                        }
                        catch (Exception exception2)
                        {
                            MessageBox.Show(exception2.Message + "خطا در ثبت اطلاعات");
                        }
                        this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                        try
                        {
                            this.dgv_Tamir.Rows[num4].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                        this.int_0 = -1;
                        this.button1.Visible = false;
                        this.button3.Visible = false;
                        this.button2.Visible = false;
                        this.btn_addsave.Enabled = true;
                        this.btn_addsave.BackColor = Color.FromArgb(120, 0xff, 200);
                    }
                    else
                    {
                        MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
        }

        private void method_4(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void txt_CtmName_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_CtmName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_new_Enter(object sender, EventArgs e)
        {
            this.txt_new.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.method_4);
        }

        private void txt_new_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (this.btn_addsave.Enabled)
                {
                    if (this.dgv_Tamir.SelectedRows.Count <= 0)
                    {
                        MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        return;
                    }
                    int index = this.dgv_Tamir.SelectedRows[0].Index;
                    try
                    {
                        if (this.txt_new.Text == "")
                        {
                            MessageBox.Show("هیچ موردی وارد نشده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            return;
                        }
                        this.listBox1.Items.Add(this.txt_new.Text);
                        this.txt_new.Text = null;
                        string str = "";
                        int count = this.listBox1.Items.Count;
                        for (int i = 0; i < count; i++)
                        {
                            if ((this.listBox1.Items[i].ToString() != "") && (this.listBox1.Items[i].ToString() != null))
                            {
                                if ((str == "") | (str == null))
                                {
                                    str = this.listBox1.Items[i].ToString();
                                }
                                else
                                {
                                    str = str + "\r\n" + this.listBox1.Items[i].ToString();
                                }
                            }
                        }
                        new Class13.Class14().method_0("update Orders set txt_124='" + str + "' WHERE ID=" + this.string_0);
                        this.Refresh();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در ثبت اطلاعات");
                    }
                    this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                    try
                    {
                        this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
                    }
                    catch
                    {
                    }
                    this.int_0 = -1;
                    this.txt_new.Focus();
                }
                if (this.button1.Visible)
                {
                    try
                    {
                        if ((this.txt_new.Text == "") | (this.txt_new.Text == null))
                        {
                            this.listBox1.Items.RemoveAt(this.int_0);
                        }
                        else
                        {
                            this.listBox1.Items[this.int_0] = this.txt_new.Text;
                        }
                    }
                    catch
                    {
                    }
                    if (this.dgv_Tamir.SelectedRows.Count > 0)
                    {
                        int num4 = this.dgv_Tamir.SelectedRows[0].Index;
                        try
                        {
                            this.txt_new.Text = null;
                            string str2 = "";
                            int num5 = this.listBox1.Items.Count;
                            for (int j = 0; j < num5; j++)
                            {
                                if ((this.listBox1.Items[j].ToString() != "") | (this.listBox1.Items[j].ToString() != null))
                                {
                                    if ((str2 == "") | (str2 == null))
                                    {
                                        str2 = this.listBox1.Items[j].ToString();
                                    }
                                    else
                                    {
                                        str2 = str2 + "\r\n" + this.listBox1.Items[j].ToString();
                                    }
                                }
                            }
                            new Class13.Class14().method_0("update Orders set txt_124='" + str2 + "' WHERE ID=" + this.string_0);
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
                            string str7 = "ثبت فعالیت های انجام شده بر روی دستگاه برای سفارش شماره " + this.string_0;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                            this.Refresh();
                        }
                        catch (Exception exception2)
                        {
                            MessageBox.Show(exception2.Message + "خطا در ثبت اطلاعات");
                        }
                        this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                        try
                        {
                            this.dgv_Tamir.Rows[num4].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                        this.int_0 = -1;
                        this.button1.Visible = false;
                        this.button3.Visible = false;
                        this.button2.Visible = false;
                        this.btn_addsave.Enabled = true;
                        this.btn_addsave.BackColor = Color.FromArgb(120, 0xff, 200);
                    }
                    else
                    {
                        MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
        }

        private void txt_new_KeyPress(object sender, KeyPressEventArgs e)
        {
        }
    }
}

