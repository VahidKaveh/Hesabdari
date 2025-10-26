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

    public class Frm_SearchRprman : Form
    {
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private DataGridViewTextBoxColumn Cash1;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn Darsad;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Rprman;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label lbl_Count;
        private Label lbl_Number;
        private DataGridViewTextBoxColumn lNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn MPhone;
        private RepairmanTableAdapter repairmanTableAdapter_0;
        private DataGridViewTextBoxColumn Text1;
        private DataGridViewTextBoxColumn Text2;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private TextBox txt_LName;
        private TextBox txt_RprmanID;
        private TextBox txt_RprmanName;
        private TextBox txt_RprmanPhone;

        public Frm_SearchRprman()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchRprman_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("حتما قبل از حذف تعمیرکار در برنامه از بسته بودن تمامی کلاینت های روی شبکه مطمئن شوید.در صورتی که از بسته بودن تمامی کلاینت ها مطمئن هستید این پیغام را تایید کنید.در غیر این صورت از حذف این تعمیرکار منصرف شوید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) != DialogResult.No)
                {
                    if (this.dgv_Rprman.SelectedRows.Count <= 0)
                    {
                        MessageBox.Show("لطفا تعمیرکار مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        string str = Convert.ToString(this.dgv_Rprman.CurrentRow.Cells[0].Value);
                        int num = Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=1 And Delivered=0 And Repairman_ID= " + str + " "));
                        int num2 = 0;
                        int num3 = 0;
                        if (num > 0)
                        {
                            MessageBox.Show("قبل از حذف این تعمیرکار باید سفارشات تعمیر شده توسط این تعمیرکار ثبت تحویل شوند");
                        }
                        else if (num2 > 0)
                        {
                            MessageBox.Show("قبل از حذف این تعمیرکار باید بدهکاری های مشتریان این تعمیرکار را وصول نمایید");
                        }
                        else if (num3 > 0)
                        {
                            MessageBox.Show("قبل از حذف این تعمیرکار باید چک های دریافتی از مشتریان این تعمیرکار را وصول نمایید");
                        }
                        else if (MessageBox.Show("در صورت حذف این تعمیرکار تمام موجودی صندوق مرتبط با این تعمیرکار به صندوق اصلی فروشگاه منتقل خواهد شد.و تمامی سوابق این تعمیرکار حذف خواهد شد.آیا برای حذف این تعمیرکار مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                        {
                            try
                            {
                                Class13.Class14 class2 = new Class13.Class14();
                                string s = Convert.ToString(this.dgv_Rprman.CurrentRow.Cells[6].Value);
                                string str3 = "1";
                                int num4 = 0;
                                double num5 = 0.0;
                                double num6 = 0.0;
                                do
                                {
                                    try
                                    {
                                        num4++;
                                        num5 = Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= " + s + " "));
                                        num6 = Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID= " + 1 + " "));
                                        str3 = "2";
                                    }
                                    catch
                                    {
                                        if (num4 > 10)
                                        {
                                            MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                            str3 = "2";
                                            return;
                                        }
                                    }
                                }
                                while (str3 == "1");
                                string str4 = "";
                                string str5 = "0";
                                double num7 = num5 + num6;
                                class2.method_0(string.Concat(new object[] { "update Cash1 set TMoney='", Convert.ToString(num7), "'  where ID= ", 1, " " }));
                                class2.method_0(string.Concat(new object[] { "update Cash1 set  TMoney='", str5, "',Rprmanid='", str4, "' WHERE ID=", int.Parse(s) }));
                                this.class2_0.method_1("DELETE FROM Repairman where ID=" + str + " ");
                                PersianCalendar calendar = new PersianCalendar();
                                string str6 = "";
                                string str7 = "";
                                int month = calendar.GetMonth(DateTime.Now);
                                int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                                if (month < 10)
                                {
                                    str6 = "0";
                                }
                                if (dayOfMonth < 10)
                                {
                                    str7 = "0";
                                }
                                string str8 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str6, calendar.GetMonth(DateTime.Now), "/", str7, calendar.GetDayOfMonth(DateTime.Now) });
                                string str9 = DateTime.Now.ToString("T");
                                string str10 = string.Concat(new object[] { "حذف تعمیرکار شماره: : ", str, "-", this.dgv_Rprman.CurrentRow.Cells[1].Value, " ", this.dgv_Rprman.CurrentRow.Cells[2].Value });
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str8 + "', N'" + str9 + "', N'" + str10 + "' )");
                                this.repairmanTableAdapter_0.Fill(this.databaseDataSet_0.Repairman);
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                                }
                                catch (Exception exception)
                                {
                                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                }
                                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
                            }
                            catch (Exception exception2)
                            {
                                MessageBox.Show(exception2.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                        }
                    }
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطای غیرمنتظره564814754");
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (this.dgv_Rprman.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا تعمیرکار مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    object obj2 = this.dgv_Rprman.CurrentRow.Cells[0].Value;
                    object obj3 = this.dgv_Rprman.CurrentRow.Cells[1].Value;
                    object obj4 = this.dgv_Rprman.CurrentRow.Cells[2].Value;
                    object obj5 = this.dgv_Rprman.CurrentRow.Cells[3].Value;
                    object obj6 = this.dgv_Rprman.CurrentRow.Cells[5].Value;
                    object obj7 = this.dgv_Rprman.CurrentRow.Cells[4].Value;
                    object obj8 = this.dgv_Rprman.CurrentRow.Cells[6].Value;
                    object obj9 = this.dgv_Rprman.CurrentRow.Cells[7].Value;
                    object obj10 = this.dgv_Rprman.CurrentRow.Cells[8].Value;
                    object obj11 = this.dgv_Rprman.CurrentRow.Cells[9].Value;
                    Frm_EditRprman rprman2 = new Frm_EditRprman {
                        String_0 = obj2.ToString(),
                        String_1 = obj3.ToString(),
                        String_2 = obj4.ToString(),
                        String_3 = obj5.ToString(),
                        DataAddress = obj6.ToString(),
                        String_4 = obj7.ToString(),
                        Datacashid = obj8.ToString(),
                        DataDarsad = obj9.ToString(),
                        DataDarsadsood = obj10.ToString(),
                        DataDarsadservice = obj11.ToString()
                    };
                    rprman2.ShowDialog();
                    this.repairmanTableAdapter_0.Fill(this.databaseDataSet_0.Repairman);
                    try
                    {
                        this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void dgv_Rprman_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
        }

        private void dgv_Rprman_DoubleClick(object sender, EventArgs e)
        {
        }

        private void dgv_Rprman_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Rprman.Focus();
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

        private void Frm_SearchRprman_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchRprman_Load(object sender, EventArgs e)
        {
            try
            {
                this.repairmanTableAdapter_0.Fill(this.databaseDataSet_0.Repairman);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
            }
        }

        private void Frm_SearchRprman_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Rprman.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchRprman));
            this.label1 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_LName = new TextBox();
            this.label2 = new Label();
            this.txt_RprmanPhone = new TextBox();
            this.label5 = new Label();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_RprmanName = new TextBox();
            this.txt_RprmanID = new TextBox();
            this.dgv_Rprman = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.lNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.MPhone = new DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Cash1 = new DataGridViewTextBoxColumn();
            this.Darsad = new DataGridViewTextBoxColumn();
            this.Text1 = new DataGridViewTextBoxColumn();
            this.Text2 = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.groupBox2 = new GroupBox();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.repairmanTableAdapter_0 = new RepairmanTableAdapter();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dgv_Rprman).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Location = new Point(0x295, 0x47);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x1c, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام:";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Location = new Point(0x295, 0x23);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x44, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "کد تعمیرکار:";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.txt_LName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_RprmanPhone);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.txt_RprmanName);
            this.groupBox1.Controls.Add(this.txt_RprmanID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(8, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x303, 0x68);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "جستجو";
            this.txt_LName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_LName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_LName.Location = new Point(0xfd, 0x44);
            this.txt_LName.Name = "txt_LName";
            this.txt_LName.Size = new Size(0x97, 0x1d);
            this.txt_LName.TabIndex = 4;
            this.txt_LName.TextChanged += new EventHandler(this.txt_LName_TextChanged);
            this.txt_LName.Enter += new EventHandler(this.txt_LName_Enter);
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Location = new Point(0x198, 0x47);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x4a, 0x15);
            this.label2.TabIndex = 11;
            this.label2.Text = "نام خانوادگی:";
            this.txt_RprmanPhone.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprmanPhone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanPhone.Location = new Point(0xfd, 0x20);
            this.txt_RprmanPhone.Name = "txt_RprmanPhone";
            this.txt_RprmanPhone.Size = new Size(0x97, 0x1d);
            this.txt_RprmanPhone.TabIndex = 2;
            this.txt_RprmanPhone.TextChanged += new EventHandler(this.txt_RprmanPhone_TextChanged);
            this.txt_RprmanPhone.Enter += new EventHandler(this.txt_RprmanPhone_Enter);
            this.txt_RprmanPhone.KeyPress += new KeyPressEventHandler(this.txt_RprmanID_KeyPress);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Location = new Point(0x198, 0x23);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x45, 0x15);
            this.label5.TabIndex = 10;
            this.label5.Text = "تلفن/موبایل:";
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x24, 0x41);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x59, 0x11);
            this.lbl_Number.TabIndex = 9;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0x7f, 0x42);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 8;
            this.lbl_Count.Text = "تعداد:";
            this.txt_RprmanName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprmanName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanName.Location = new Point(0x200, 0x44);
            this.txt_RprmanName.Name = "txt_RprmanName";
            this.txt_RprmanName.Size = new Size(0x91, 0x1d);
            this.txt_RprmanName.TabIndex = 3;
            this.txt_RprmanName.TextChanged += new EventHandler(this.txt_RprmanName_TextChanged);
            this.txt_RprmanName.Enter += new EventHandler(this.txt_RprmanName_Enter);
            this.txt_RprmanID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_RprmanID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RprmanID.Location = new Point(0x200, 0x20);
            this.txt_RprmanID.Name = "txt_RprmanID";
            this.txt_RprmanID.Size = new Size(0x91, 0x1d);
            this.txt_RprmanID.TabIndex = 1;
            this.txt_RprmanID.TextChanged += new EventHandler(this.txt_RprmanID_TextChanged);
            this.txt_RprmanID.Enter += new EventHandler(this.txt_RprmanID_Enter);
            this.txt_RprmanID.KeyPress += new KeyPressEventHandler(this.txt_RprmanID_KeyPress);
            this.dgv_Rprman.AllowUserToAddRows = false;
            this.dgv_Rprman.AllowUserToDeleteRows = false;
            this.dgv_Rprman.AllowUserToResizeColumns = false;
            this.dgv_Rprman.AllowUserToResizeRows = false;
            this.dgv_Rprman.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Rprman.AutoGenerateColumns = false;
            this.dgv_Rprman.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Rprman.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Rprman.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Rprman.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.fNameDataGridViewTextBoxColumn, this.lNameDataGridViewTextBoxColumn, this.tPhoneDataGridViewTextBoxColumn, this.MPhone, this.addressDataGridViewTextBoxColumn, this.Cash1, this.Darsad, this.Text1, this.Text2 });
            this.dgv_Rprman.Cursor = Cursors.Default;
            this.dgv_Rprman.DataSource = this.bindingSource_0;
            this.dgv_Rprman.EnableHeadersVisualStyles = false;
            this.dgv_Rprman.Location = new Point(7, 14);
            this.dgv_Rprman.MultiSelect = false;
            this.dgv_Rprman.Name = "dgv_Rprman";
            this.dgv_Rprman.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Rprman.RowsDefaultCellStyle = style2;
            this.dgv_Rprman.RowTemplate.Height = 0x20;
            this.dgv_Rprman.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Rprman.Size = new Size(0x2f6, 0x127);
            this.dgv_Rprman.TabIndex = 6;
            this.dgv_Rprman.CellDoubleClick += new DataGridViewCellEventHandler(this.VijrXkUerYk);
            this.dgv_Rprman.CellMouseDoubleClick += new DataGridViewCellMouseEventHandler(this.dgv_Rprman_CellMouseDoubleClick);
            this.dgv_Rprman.DoubleClick += new EventHandler(this.dgv_Rprman_DoubleClick);
            this.dgv_Rprman.MouseUp += new MouseEventHandler(this.dgv_Rprman_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 50;
            this.fNameDataGridViewTextBoxColumn.DataPropertyName = "FName";
            this.fNameDataGridViewTextBoxColumn.HeaderText = "نام";
            this.fNameDataGridViewTextBoxColumn.Name = "fNameDataGridViewTextBoxColumn";
            this.fNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.lNameDataGridViewTextBoxColumn.DataPropertyName = "LName";
            this.lNameDataGridViewTextBoxColumn.HeaderText = "نام خانوادگی";
            this.lNameDataGridViewTextBoxColumn.Name = "lNameDataGridViewTextBoxColumn";
            this.lNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.lNameDataGridViewTextBoxColumn.Width = 110;
            this.tPhoneDataGridViewTextBoxColumn.DataPropertyName = "TPhone";
            this.tPhoneDataGridViewTextBoxColumn.HeaderText = "تلفن";
            this.tPhoneDataGridViewTextBoxColumn.Name = "tPhoneDataGridViewTextBoxColumn";
            this.tPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.MPhone.DataPropertyName = "MPhone";
            this.MPhone.HeaderText = "موبایل";
            this.MPhone.Name = "MPhone";
            this.MPhone.ReadOnly = true;
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "آدرس";
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            this.addressDataGridViewTextBoxColumn.ReadOnly = true;
            this.Cash1.DataPropertyName = "Cash1";
            this.Cash1.HeaderText = "شماره صندوق";
            this.Cash1.Name = "Cash1";
            this.Cash1.ReadOnly = true;
            this.Cash1.Width = 0x69;
            this.Darsad.DataPropertyName = "Darsad";
            this.Darsad.HeaderText = "درصد سهم تعمیرکار";
            this.Darsad.Name = "Darsad";
            this.Darsad.ReadOnly = true;
            this.Darsad.Width = 150;
            this.Text1.DataPropertyName = "Text1";
            this.Text1.HeaderText = "درصد سود قطعات";
            this.Text1.Name = "Text1";
            this.Text1.ReadOnly = true;
            this.Text1.Width = 150;
            this.Text2.DataPropertyName = "Text2";
            this.Text2.HeaderText = "درصد سود خدمات";
            this.Text2.Name = "Text2";
            this.Text2.ReadOnly = true;
            this.Text2.Width = 130;
            this.bindingSource_0.DataMember = "Repairman";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.dgv_Rprman);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(8, 0x6d);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x303, 0x13b);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.btn_Edit.Anchor = AnchorStyles.Bottom;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x1b6, 430);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1f);
            this.btn_Edit.TabIndex = 7;
            this.btn_Edit.Text = "ویرایش";
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.btn_Delete.Anchor = AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x165, 430);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 8;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x114, 430);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.repairmanTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x314, 0x1d1);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchRprman";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی تعمیرکار";
            base.Load += new EventHandler(this.Frm_SearchRprman_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchRprman_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.dgv_Rprman).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_LName_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanPhone.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_LName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_RprmanID_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanPhone.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_RprmanID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_RprmanID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_RprmanName_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanPhone.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_RprmanName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_RprmanPhone_Enter(object sender, EventArgs e)
        {
            this.txt_RprmanID.Text = "";
            this.txt_LName.Text = "";
            this.txt_RprmanName.Text = "";
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_RprmanPhone_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' Or TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void VijrXkUerYk(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                if (this.dgv_Rprman.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا تعمیرکار مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    try
                    {
                        object obj2 = this.dgv_Rprman.CurrentRow.Cells[0].Value;
                        object obj3 = this.dgv_Rprman.CurrentRow.Cells[1].Value;
                        object obj4 = this.dgv_Rprman.CurrentRow.Cells[2].Value;
                        object obj5 = this.dgv_Rprman.CurrentRow.Cells[3].Value;
                        object obj6 = this.dgv_Rprman.CurrentRow.Cells[5].Value;
                        object obj7 = this.dgv_Rprman.CurrentRow.Cells[4].Value;
                        object obj8 = this.dgv_Rprman.CurrentRow.Cells[6].Value;
                        object obj9 = this.dgv_Rprman.CurrentRow.Cells[7].Value;
                        object obj10 = this.dgv_Rprman.CurrentRow.Cells[8].Value;
                        object obj11 = this.dgv_Rprman.CurrentRow.Cells[9].Value;
                        Frm_EditRprman rprman2 = new Frm_EditRprman {
                            String_0 = obj2.ToString(),
                            String_1 = obj3.ToString(),
                            String_2 = obj4.ToString(),
                            String_3 = obj5.ToString(),
                            DataAddress = obj6.ToString(),
                            String_4 = obj7.ToString(),
                            Datacashid = obj8.ToString(),
                            DataDarsad = obj9.ToString(),
                            DataDarsadsood = obj10.ToString(),
                            DataDarsadservice = obj11.ToString()
                        };
                        rprman2.ShowDialog();
                        this.repairmanTableAdapter_0.Fill(this.databaseDataSet_0.Repairman);
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("FName LIKE '%" + this.txt_RprmanName.Text + "%' And LName LIKE '%" + this.txt_LName.Text + "%' And MPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And TPhone LIKE '%" + this.txt_RprmanPhone.Text + "%' And Convert(ID, 'System.String') LIKE '%" + this.txt_RprmanID.Text + "%' ", new object[0]);
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        this.dgv_Rprman.Sort(this.dgv_Rprman.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = Convert.ToString(this.dgv_Rprman.RowCount);
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
        }
    }
}

