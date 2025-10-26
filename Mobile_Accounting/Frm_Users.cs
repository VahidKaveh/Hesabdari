namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Users : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Deleteuser;
        private RadButton btn_Edituser;
        private RadButton btn_newuser;
        private Class2 class2_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Check;
        private GClass7 gclass7_0;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private LabelX labelX1;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private RadButton radButton1;

        public Frm_Users()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_Users_MouseWheel);
        }

        private void btn_Deleteuser_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(this.dgv_Check.CurrentRow.Cells[1].Value) == "Admin")
                {
                    MessageBox.Show("کاربر ادمین قابل حذف نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (this.dgv_Check.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا ;کاربر مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این کاربر مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    try
                    {
                        this.class2_0.method_1("DELETE FROM Laptop2 where ID=" + Convert.ToString(this.dgv_Check.CurrentRow.Cells[0].Value) + " ");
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
                        string str7 = "حذف کاربر-" + this.dgv_Check.CurrentRow.Cells[1].Value;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                        this.gclass7_0.Fill(this.databaseDataSet_0.Laptop2);
                        this.dgv_Check.Sort(this.dgv_Check.Columns[0], ListSortDirection.Ascending);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Edituser_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Check.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا کاربر مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    int index = this.dgv_Check.SelectedRows[0].Index;
                    object obj2 = this.dgv_Check.CurrentRow.Cells[0].Value;
                    object obj3 = this.dgv_Check.CurrentRow.Cells[1].Value;
                    Frm_Usernew usernew2 = new Frm_Usernew {
                        DataIdcheck = obj2.ToString(),
                        Datausername = obj3.ToString()
                    };
                    usernew2.ShowDialog();
                    this.gclass7_0.Fill(this.databaseDataSet_0.Laptop2);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_newuser_Click(object sender, EventArgs e)
        {
            new Frm_Usernew().ShowDialog();
            this.gclass7_0.Fill(this.databaseDataSet_0.Laptop2);
        }

        private void dgv_Check_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Check_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Check.Focus();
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

        private void Frm_Users_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Users_Load(object sender, EventArgs e)
        {
            try
            {
                this.gclass7_0.Fill(this.databaseDataSet_0.Laptop2);
            }
            catch
            {
            }
        }

        private void Frm_Users_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Check.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Users));
            this.grp_Orders = new GroupBox();
            this.labelX1 = new LabelX();
            this.radButton1 = new RadButton();
            this.btn_Edituser = new RadButton();
            this.btn_newuser = new RadButton();
            this.dgv_Check = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.btn_Deleteuser = new RadButton();
            this.gclass7_0 = new GClass7();
            this.grp_Orders.SuspendLayout();
            this.radButton1.BeginInit();
            this.btn_Edituser.BeginInit();
            this.btn_newuser.BeginInit();
            ((ISupportInitialize) this.dgv_Check).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_Deleteuser.BeginInit();
            base.SuspendLayout();
            this.grp_Orders.Controls.Add(this.labelX1);
            this.grp_Orders.Controls.Add(this.radButton1);
            this.grp_Orders.Controls.Add(this.btn_Edituser);
            this.grp_Orders.Controls.Add(this.btn_newuser);
            this.grp_Orders.Controls.Add(this.dgv_Check);
            this.grp_Orders.Controls.Add(this.btn_Deleteuser);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(5, 3);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x1ca, 0x19b);
            this.grp_Orders.TabIndex = 0;
            this.grp_Orders.TabStop = false;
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
            this.labelX1.Location = new Point(7, 0x163);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x1bb, 50);
            this.labelX1.TabIndex = 0x19;
            this.labelX1.Text = "تمامی کاربران به غیر از کاربر Admin به قسمت های (تنظیمات ، وب سرویس ، صندوق و گزارشات) دسترسی محدود دارند.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(7, 0x13);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x86, 0x1f);
            this.radButton1.TabIndex = 0x16;
            this.radButton1.Text = "تنظیم کاربر پیش فرض";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.btn_Edituser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edituser.Location = new Point(250, 0x13);
            this.btn_Edituser.Name = "btn_Edituser";
            this.btn_Edituser.Size = new Size(0x61, 0x1f);
            this.btn_Edituser.TabIndex = 0x18;
            this.btn_Edituser.Text = "ویرایش کاربر";
            this.btn_Edituser.Click += new EventHandler(this.btn_Edituser_Click);
            this.btn_newuser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_newuser.Location = new Point(0x161, 0x13);
            this.btn_newuser.Name = "btn_newuser";
            this.btn_newuser.Size = new Size(0x61, 0x1f);
            this.btn_newuser.TabIndex = 0x17;
            this.btn_newuser.Text = "ثبت کاربر جدید";
            this.btn_newuser.Click += new EventHandler(this.btn_newuser_Click);
            this.dgv_Check.AllowUserToAddRows = false;
            this.dgv_Check.AllowUserToDeleteRows = false;
            this.dgv_Check.AllowUserToResizeColumns = false;
            this.dgv_Check.AllowUserToResizeRows = false;
            this.dgv_Check.AutoGenerateColumns = false;
            this.dgv_Check.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Check.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Check.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Check.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.namemodelDataGridViewTextBoxColumn });
            this.dgv_Check.Cursor = Cursors.Default;
            this.dgv_Check.DataSource = this.bindingSource_0;
            this.dgv_Check.EnableHeadersVisualStyles = false;
            this.dgv_Check.Location = new Point(7, 0x3e);
            this.dgv_Check.MultiSelect = false;
            this.dgv_Check.Name = "dgv_Check";
            this.dgv_Check.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Check.RowsDefaultCellStyle = style2;
            this.dgv_Check.RowTemplate.Height = 0x20;
            this.dgv_Check.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Check.Size = new Size(0x1bc, 0x11f);
            this.dgv_Check.TabIndex = 14;
            this.dgv_Check.MouseEnter += new EventHandler(this.dgv_Check_MouseEnter);
            this.dgv_Check.MouseUp += new MouseEventHandler(this.dgv_Check_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد کاربر";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "شناسه کاربر";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.Width = 300;
            this.bindingSource_0.DataMember = "Laptop2";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.btn_Deleteuser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Deleteuser.Location = new Point(0x93, 0x13);
            this.btn_Deleteuser.Name = "btn_Deleteuser";
            this.btn_Deleteuser.Size = new Size(0x61, 0x1f);
            this.btn_Deleteuser.TabIndex = 0x15;
            this.btn_Deleteuser.Text = "حذف کاربر";
            this.btn_Deleteuser.Click += new EventHandler(this.btn_Deleteuser_Click);
            this.gclass7_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1d3, 0x1aa);
            base.Controls.Add(this.grp_Orders);
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Users";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "مدیریت کاربران";
            base.Load += new EventHandler(this.Frm_Users_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Users_KeyDown);
            this.grp_Orders.ResumeLayout(false);
            this.radButton1.EndInit();
            this.btn_Edituser.EndInit();
            this.btn_newuser.EndInit();
            ((ISupportInitialize) this.dgv_Check).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_Deleteuser.EndInit();
            base.ResumeLayout(false);
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            new Frm_Userdefult().ShowDialog();
        }
    }
}

