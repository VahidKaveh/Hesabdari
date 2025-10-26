namespace Mobile_Accounting
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_SbtTamirkar : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private ComboBox cmb_Cash;
        private GroupBox grpbox_RprmanInfo;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label13;
        private Label label14;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox QxgrBrCqaXu;
        private TextBox txt_Address;
        private TextBox txt_Darsad;
        private TextBox txt_Darsadsood;
        private TextBox txt_Family;
        private TextBox txt_Name;
        private TextBox txt_Phone;
        private TextBox txt_servicedarsad;

        public Frm_SbtTamirkar()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if (((((this.txt_Name.Text == "") | (this.txt_Family.Text == "")) | (this.txt_Darsad.Text == "")) | (this.txt_Darsadsood.Text == "")) | (this.txt_servicedarsad.Text == ""))
                {
                    MessageBox.Show("لطفا فیلدهای ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    List<SqlParameter> list = new List<SqlParameter>();
                    SqlParameter parameter = new SqlParameter {
                        ParameterName = "@TMoney",
                        SqlDbType = SqlDbType.Int,
                        Value = "0"
                    };
                    SqlParameter parameter2 = new SqlParameter {
                        ParameterName = "@Number1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = 0
                    };
                    SqlParameter parameter3 = new SqlParameter {
                        ParameterName = "@Tick1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = false
                    };
                    list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3 });
                    int num = this.class2_0.method_0("insert into Cash1  \r\n                                            (TMoney, Number1, Tick1) \r\n                                            VALUES (@TMoney, @Number1, @Tick1)", list);
                    this.class2_0.method_1(string.Concat(new object[] { 
                        "insert into Repairman (FName, LName, TPhone, MPhone, Address, Cash1, Darsad, Delete1, Text1, Text2) VALUES ( N'", this.txt_Name.Text, "', N'", this.txt_Family.Text, "', '", this.txt_Phone.Text, "', '", this.QxgrBrCqaXu.Text, "', N'", this.txt_Address.Text, "', '", num, "' , '", this.txt_Darsad.Text, "' , '", 0,
                        "', '", this.txt_Darsadsood.Text, "', '", this.txt_servicedarsad.Text, "')"
                    }));
                    new Class13.Class14().method_0(string.Concat(new object[] { "update Cash1 set Rprmanid='", num, "' WHERE ID=", num }));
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
                    string str4 = DateTime.Now.ToString("T");
                    string str5 = "ثبت تعمیرکار جدید";
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
                    MessageBox.Show("عمليات ثبت تعمیرکار جدید با موفقيت انجام گرديد");
                    this.txt_Name.Text = "";
                    this.txt_Family.Text = "";
                    this.txt_Phone.Text = "";
                    this.txt_Address.Text = "";
                    this.QxgrBrCqaXu.Text = "";
                    this.txt_Darsad.Text = "";
                    this.txt_servicedarsad.Text = "";
                    this.txt_Darsadsood.Text = "";
                    this.cmb_Cash.Text = null;
                    this.txt_Name.Focus();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void cmb_Cash_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_SbtTamirkar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtTamirkar_Load(object sender, EventArgs e)
        {
            this.txt_Name.Focus();
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtTamirkar));
            this.grpbox_RprmanInfo = new GroupBox();
            this.QxgrBrCqaXu = new TextBox();
            this.label5 = new Label();
            this.txt_Address = new TextBox();
            this.txt_Phone = new TextBox();
            this.txt_Family = new TextBox();
            this.txt_Name = new TextBox();
            this.label4 = new Label();
            this.label1 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.label6 = new Label();
            this.cmb_Cash = new ComboBox();
            this.txt_Darsad = new TextBox();
            this.label7 = new Label();
            this.label8 = new Label();
            this.label9 = new Label();
            this.txt_Darsadsood = new TextBox();
            this.label10 = new Label();
            this.label13 = new Label();
            this.txt_servicedarsad = new TextBox();
            this.label14 = new Label();
            this.grpbox_RprmanInfo.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.grpbox_RprmanInfo.Controls.Add(this.QxgrBrCqaXu);
            this.grpbox_RprmanInfo.Controls.Add(this.label5);
            this.grpbox_RprmanInfo.Controls.Add(this.txt_Address);
            this.grpbox_RprmanInfo.Controls.Add(this.txt_Phone);
            this.grpbox_RprmanInfo.Controls.Add(this.txt_Family);
            this.grpbox_RprmanInfo.Controls.Add(this.txt_Name);
            this.grpbox_RprmanInfo.Controls.Add(this.label4);
            this.grpbox_RprmanInfo.Controls.Add(this.label1);
            this.grpbox_RprmanInfo.Controls.Add(this.label3);
            this.grpbox_RprmanInfo.Controls.Add(this.label2);
            this.grpbox_RprmanInfo.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_RprmanInfo.Location = new Point(3, 12);
            this.grpbox_RprmanInfo.Name = "grpbox_RprmanInfo";
            this.grpbox_RprmanInfo.Size = new Size(0x26f, 0x60);
            this.grpbox_RprmanInfo.TabIndex = 0;
            this.grpbox_RprmanInfo.TabStop = false;
            this.grpbox_RprmanInfo.Text = "اطلاعات تعمیرکار";
            this.QxgrBrCqaXu.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.QxgrBrCqaXu.Location = new Point(11, 60);
            this.QxgrBrCqaXu.Name = "txt_Mobile";
            this.QxgrBrCqaXu.Size = new Size(0x7e, 0x1d);
            this.QxgrBrCqaXu.TabIndex = 4;
            this.QxgrBrCqaXu.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x8d, 0x3f);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x2b, 0x15);
            this.label5.TabIndex = 8;
            this.label5.Text = "موبایل:";
            this.txt_Address.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Address.Location = new Point(190, 60);
            this.txt_Address.Name = "txt_Address";
            this.txt_Address.Size = new Size(0x171, 0x1d);
            this.txt_Address.TabIndex = 3;
            this.txt_Address.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Phone.Location = new Point(11, 0x1a);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.Size = new Size(0x7e, 0x1d);
            this.txt_Phone.TabIndex = 2;
            this.txt_Phone.TextChanged += new EventHandler(this.txt_Phone_TextChanged);
            this.txt_Phone.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_Family.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Family.Location = new Point(190, 0x1a);
            this.txt_Family.Name = "txt_Family";
            this.txt_Family.Size = new Size(0x8e, 0x1d);
            this.txt_Family.TabIndex = 1;
            this.txt_Family.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Name.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0x1b5, 0x1a);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0x7a, 0x1d);
            this.txt_Name.TabIndex = 0;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x233, 0x3f);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x29, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "آدرس:";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x233, 30);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x26, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "* نام:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x8d, 30);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x23, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "تلفن:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x150, 0x1d);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x54, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "* نام خانوادگی:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x67, 0xe0);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 8;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(14, 0xe0);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.label6.Enabled = false;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x1c5, 0x102);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0xa9, 0x15);
            this.label6.TabIndex = 9;
            this.label6.Text = "* انتخاب شماره صندوق تعمیرکار:";
            this.label6.Visible = false;
            this.cmb_Cash.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Cash.Enabled = false;
            this.cmb_Cash.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Cash.FormattingEnabled = true;
            this.cmb_Cash.Items.AddRange(new object[] { "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            this.cmb_Cash.Location = new Point(0x18e, 0xfe);
            this.cmb_Cash.Name = "cmb_Cash";
            this.cmb_Cash.Size = new Size(0x35, 0x1d);
            this.cmb_Cash.TabIndex = 6;
            this.cmb_Cash.Visible = false;
            this.cmb_Cash.SelectedIndexChanged += new EventHandler(this.cmb_Cash_SelectedIndexChanged);
            this.txt_Darsad.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Darsad.Location = new Point(0x18e, 0x72);
            this.txt_Darsad.Name = "txt_Darsad";
            this.txt_Darsad.Size = new Size(0x35, 0x1d);
            this.txt_Darsad.TabIndex = 5;
            this.txt_Darsad.TextAlign = HorizontalAlignment.Center;
            this.txt_Darsad.TextChanged += new EventHandler(this.txt_Darsad_TextChanged);
            this.txt_Darsad.KeyPress += new KeyPressEventHandler(this.txt_Darsad_KeyPress);
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x1c7, 0x76);
            this.label7.Name = "label7";
            this.label7.Size = new Size(160, 0x15);
            this.label7.TabIndex = 0x2b;
            this.label7.Text = "* سهم تعمیرکار از اجرت تعمیر:";
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x166, 0x76);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x24, 0x15);
            this.label8.TabIndex = 9;
            this.label8.Text = "درصد";
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(240, 0xc7);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x24, 0x15);
            this.label9.TabIndex = 0x2d;
            this.label9.Text = "درصد";
            this.txt_Darsadsood.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Darsadsood.Location = new Point(0x119, 0xc3);
            this.txt_Darsadsood.Name = "txt_Darsadsood";
            this.txt_Darsadsood.Size = new Size(0x35, 0x1d);
            this.txt_Darsadsood.TabIndex = 7;
            this.txt_Darsadsood.TextAlign = HorizontalAlignment.Center;
            this.txt_Darsadsood.TextChanged += new EventHandler(this.txt_Darsadsood_TextChanged);
            this.txt_Darsadsood.KeyPress += new KeyPressEventHandler(this.txt_Darsadsood_KeyPress);
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x14f, 0xc7);
            this.label10.Name = "label10";
            this.label10.Size = new Size(280, 0x15);
            this.label10.TabIndex = 0x2e;
            this.label10.Text = "* سهم تعمیرکار از سود قطعات استفاده شده در تعمیرات:";
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x110, 0x9c);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x24, 0x15);
            this.label13.TabIndex = 0x36;
            this.label13.Text = "درصد";
            this.txt_servicedarsad.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_servicedarsad.Location = new Point(0x139, 0x98);
            this.txt_servicedarsad.Name = "txt_servicedarsad";
            this.txt_servicedarsad.Size = new Size(0x35, 0x1d);
            this.txt_servicedarsad.TabIndex = 6;
            this.txt_servicedarsad.TextAlign = HorizontalAlignment.Center;
            this.txt_servicedarsad.TextChanged += new EventHandler(this.txt_servicedarsad_TextChanged);
            this.txt_servicedarsad.KeyPress += new KeyPressEventHandler(this.txt_servicedarsad_KeyPress);
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x16f, 0x9c);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0xf7, 0x15);
            this.label14.TabIndex = 0x37;
            this.label14.Text = "*سهم تعمیرکار از خدمات ثبت شده در سفارشات:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x275, 0x102);
            base.Controls.Add(this.label13);
            base.Controls.Add(this.txt_servicedarsad);
            base.Controls.Add(this.label14);
            base.Controls.Add(this.label9);
            base.Controls.Add(this.txt_Darsadsood);
            base.Controls.Add(this.label10);
            base.Controls.Add(this.label8);
            base.Controls.Add(this.txt_Darsad);
            base.Controls.Add(this.label7);
            base.Controls.Add(this.cmb_Cash);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.grpbox_RprmanInfo);
            base.Controls.Add(this.btn_Enseraf);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtTamirkar";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت تعمیرکار جدید";
            base.Load += new EventHandler(this.Frm_SbtTamirkar_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtTamirkar_KeyDown);
            this.grpbox_RprmanInfo.ResumeLayout(false);
            this.grpbox_RprmanInfo.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_Darsad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Darsad_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_Darsad.Text != "") && (Convert.ToInt32(this.txt_Darsad.Text) > 100))
            {
                MessageBox.Show("محدوده سهم تعمیرکار بین 0 تا 100 درصد می باشد.لطفا اصلاح نمایید");
                this.txt_Darsad.Text = "0";
                this.txt_Darsad.Focus();
                this.txt_Darsad.SelectAll();
            }
        }

        private void txt_Darsadsood_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Darsadsood_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_Darsadsood.Text != "") && (Convert.ToInt32(this.txt_Darsadsood.Text) > 100))
            {
                MessageBox.Show("محدوده سهم تعمیرکار بین 0 تا 100 درصد می باشد.لطفا اصلاح نمایید");
                this.txt_Darsadsood.Text = "0";
                this.txt_Darsadsood.Focus();
                this.txt_Darsadsood.SelectAll();
            }
        }

        private void txt_Name_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Phone_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_servicedarsad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_servicedarsad_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_servicedarsad.Text != "") && (Convert.ToInt32(this.txt_servicedarsad.Text) > 100))
            {
                MessageBox.Show("محدوده سهم تعمیرکار بین 0 تا 100 درصد می باشد.لطفا اصلاح نمایید");
                this.txt_servicedarsad.Text = "0";
                this.txt_servicedarsad.Focus();
                this.txt_servicedarsad.SelectAll();
            }
        }
    }
}

