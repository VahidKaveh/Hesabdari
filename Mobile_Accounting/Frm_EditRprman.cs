namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_EditRprman : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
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
        private TextBox txt_Address;
        private TextBox txt_cashid;
        private TextBox txt_CtmID;
        private TextBox txt_Darsad;
        private TextBox txt_Darsadsood;
        private TextBox txt_Family;
        private TextBox txt_MPhone;
        private TextBox txt_Name;
        private TextBox txt_Phone;
        private TextBox txt_servicedarsad;

        public Frm_EditRprman()
        {
            Class16.AhRyqQNzr6TmT();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            if (((((this.txt_Name.Text == "") | (this.txt_Family.Text == "")) | (this.txt_Darsad.Text == "")) | (this.txt_Darsadsood.Text == "")) | (this.txt_servicedarsad.Text == ""))
            {
                MessageBox.Show("لطفا تمامی فیلدهای ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    new Class13.Class14().method_0(string.Concat(new object[] { 
                        "update Repairman set FName= N'", this.txt_Name.Text, "',LName= N'", this.txt_Family.Text, "',TPhone='", this.txt_Phone.Text, "',Address= N'", this.txt_Address.Text, "',MPhone='", this.txt_MPhone.Text, "',Darsad='", this.txt_Darsad.Text, "',Text1='", this.txt_Darsadsood.Text, "',Text2='", this.txt_servicedarsad.Text,
                        "' WHERE ID=", int.Parse(this.txt_CtmID.Text)
                    }));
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
                    string str5 = "ویرایش اطلاعات تعمیرکار با کد " + this.txt_CtmID.Text;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
                    MessageBox.Show("عمليات ویرایش با موفقيت انجام گرديد");
                    base.Close();
                }
                catch
                {
                    MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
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

        private void Frm_EditRprman_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_EditRprman_Load(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.label11 = new Label();
            this.label9 = new Label();
            this.txt_Darsadsood = new TextBox();
            this.label8 = new Label();
            this.label12 = new Label();
            this.txt_Darsad = new TextBox();
            this.label10 = new Label();
            this.txt_cashid = new TextBox();
            this.label7 = new Label();
            this.txt_MPhone = new TextBox();
            this.label6 = new Label();
            this.txt_CtmID = new TextBox();
            this.label5 = new Label();
            this.txt_Address = new TextBox();
            this.txt_Phone = new TextBox();
            this.txt_Family = new TextBox();
            this.txt_Name = new TextBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.label13 = new Label();
            this.txt_servicedarsad = new TextBox();
            this.label14 = new Label();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x250, 0x57);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x23, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "*نام:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x177, 0x59);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x53, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "*نام خانوادگی:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xb6, 0x5b);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x23, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "تلفن:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(590, 0x79);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x2a, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "آدرس:";
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txt_servicedarsad);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txt_Darsadsood);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txt_Darsad);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txt_cashid);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt_MPhone);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Address);
            this.groupBox1.Controls.Add(this.txt_Phone);
            this.groupBox1.Controls.Add(this.txt_Family);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(2, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2a3, 0x10d);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "اطلاعات مشتری";
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(260, 0xed);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x24, 0x15);
            this.label11.TabIndex = 0x30;
            this.label11.Text = "درصد";
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(380, 0x9f);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x24, 0x15);
            this.label9.TabIndex = 0x2c;
            this.label9.Text = "درصد";
            this.txt_Darsadsood.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Darsadsood.Location = new Point(0x12d, 0xe9);
            this.txt_Darsadsood.Name = "txt_Darsadsood";
            this.txt_Darsadsood.Size = new Size(0x35, 0x1d);
            this.txt_Darsadsood.TabIndex = 0x2f;
            this.txt_Darsadsood.TextAlign = HorizontalAlignment.Center;
            this.txt_Darsadsood.TextChanged += new EventHandler(this.txt_Darsadsood_TextChanged);
            this.txt_Darsadsood.KeyPress += new KeyPressEventHandler(this.txt_Darsadsood_KeyPress);
            this.label8.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(10, 0x1c);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0xdb, 0x30);
            this.label8.TabIndex = 30;
            this.label8.Text = "جهت تغییر شماره صندوق تعمیرکار باید این تعمیرکار را حذف و مجددا از طریق ثبت تعمیرکار جدید اقدام نمایید.";
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x163, 0xed);
            this.label12.Name = "label12";
            this.label12.Size = new Size(280, 0x15);
            this.label12.TabIndex = 0x31;
            this.label12.Text = "* سهم تعمیرکار از سود قطعات استفاده شده در تعمیرات:";
            this.txt_Darsad.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Darsad.Location = new Point(0x1a3, 0x9b);
            this.txt_Darsad.Name = "txt_Darsad";
            this.txt_Darsad.Size = new Size(0x35, 0x1d);
            this.txt_Darsad.TabIndex = 7;
            this.txt_Darsad.TextAlign = HorizontalAlignment.Center;
            this.txt_Darsad.TextChanged += new EventHandler(this.txt_Darsad_TextChanged);
            this.txt_Darsad.KeyPress += new KeyPressEventHandler(this.txt_Darsad_KeyPress);
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x1d9, 0x9e);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0xa2, 0x15);
            this.label10.TabIndex = 0x2e;
            this.label10.Text = "* سهم تعمیرکار از اجرت تعمیر:";
            this.txt_cashid.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_cashid.Location = new Point(0xeb, 0x21);
            this.txt_cashid.Name = "txt_cashid";
            this.txt_cashid.ReadOnly = true;
            this.txt_cashid.Size = new Size(0x7a, 0x1c);
            this.txt_cashid.TabIndex = 7;
            this.txt_cashid.TabStop = false;
            this.txt_cashid.TextAlign = HorizontalAlignment.Center;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x16b, 0x22);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x4f, 0x15);
            this.label7.TabIndex = 8;
            this.label7.Text = "شماره صندوق:";
            this.txt_MPhone.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MPhone.Location = new Point(10, 0x7a);
            this.txt_MPhone.Name = "txt_MPhone";
            this.txt_MPhone.RightToLeft = RightToLeft.No;
            this.txt_MPhone.Size = new Size(170, 30);
            this.txt_MPhone.TabIndex = 6;
            this.txt_MPhone.TextAlign = HorizontalAlignment.Center;
            this.txt_MPhone.Enter += new EventHandler(this.txt_MPhone_Enter);
            this.txt_MPhone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xb5, 0x7f);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x2c, 0x15);
            this.label6.TabIndex = 6;
            this.label6.Text = "موبایل:";
            this.txt_CtmID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(0x1d4, 0x23);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.ReadOnly = true;
            this.txt_CtmID.Size = new Size(0x7a, 0x1c);
            this.txt_CtmID.TabIndex = 1;
            this.txt_CtmID.TabStop = false;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x24c, 0x25);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x48, 0x15);
            this.label5.TabIndex = 5;
            this.label5.Text = "کد تعمیرکار:";
            this.txt_Address.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Address.Location = new Point(0xeb, 120);
            this.txt_Address.Name = "txt_Address";
            this.txt_Address.Size = new Size(0x163, 0x1c);
            this.txt_Address.TabIndex = 5;
            this.txt_Address.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Phone.Location = new Point(10, 0x56);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.RightToLeft = RightToLeft.No;
            this.txt_Phone.Size = new Size(0xab, 30);
            this.txt_Phone.TabIndex = 4;
            this.txt_Phone.TextAlign = HorizontalAlignment.Center;
            this.txt_Phone.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_Family.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Family.Location = new Point(0xeb, 0x56);
            this.txt_Family.Name = "txt_Family";
            this.txt_Family.Size = new Size(0x8e, 0x1c);
            this.txt_Family.TabIndex = 3;
            this.txt_Family.TextAlign = HorizontalAlignment.Center;
            this.txt_Family.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0x1d4, 0x56);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0x7a, 0x1c);
            this.txt_Name.TabIndex = 2;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(12, 0x119);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x67, 0x119);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 8;
            this.btn_Sbt.Text = "ذخیره";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x125, 0xc5);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x24, 0x15);
            this.label13.TabIndex = 0x39;
            this.label13.Text = "درصد";
            this.txt_servicedarsad.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_servicedarsad.Location = new Point(0x14e, 0xc1);
            this.txt_servicedarsad.Name = "txt_servicedarsad";
            this.txt_servicedarsad.Size = new Size(0x35, 0x1d);
            this.txt_servicedarsad.TabIndex = 0x38;
            this.txt_servicedarsad.TextAlign = HorizontalAlignment.Center;
            this.txt_servicedarsad.TextChanged += new EventHandler(this.txt_servicedarsad_TextChanged);
            this.txt_servicedarsad.KeyPress += new KeyPressEventHandler(this.txt_servicedarsad_KeyPress);
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x184, 0xc5);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0xf7, 0x15);
            this.label14.TabIndex = 0x3a;
            this.label14.Text = "*سهم تعمیرکار از خدمات ثبت شده در سفارشات:";
            base.AcceptButton = this.btn_Sbt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(680, 0x13c);
            base.ControlBox = false;
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_EditRprman";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش تعمیرکار";
            base.Load += new EventHandler(this.Frm_EditRprman_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_EditRprman_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            base.ResumeLayout(false);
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

        private void txt_MPhone_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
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

        public string DataAddress
        {
            get
            {
                return this.txt_Address.Text;
            }
            set
            {
                this.txt_Address.Text = value;
            }
        }

        public string Datacashid
        {
            get
            {
                return this.txt_cashid.Text;
            }
            set
            {
                this.txt_cashid.Text = value;
            }
        }

        public string DataDarsad
        {
            get
            {
                return this.txt_Darsad.Text;
            }
            set
            {
                this.txt_Darsad.Text = value;
            }
        }

        public string DataDarsadservice
        {
            get
            {
                return this.txt_servicedarsad.Text;
            }
            set
            {
                this.txt_servicedarsad.Text = value;
            }
        }

        public string DataDarsadsood
        {
            get
            {
                return this.txt_Darsadsood.Text;
            }
            set
            {
                this.txt_Darsadsood.Text = value;
            }
        }

        public string String_0
        {
            get
            {
                return this.txt_CtmID.Text;
            }
            set
            {
                this.txt_CtmID.Text = value;
            }
        }

        public string String_1
        {
            get
            {
                return this.txt_Name.Text;
            }
            set
            {
                this.txt_Name.Text = value;
            }
        }

        public string String_2
        {
            get
            {
                return this.txt_Family.Text;
            }
            set
            {
                this.txt_Family.Text = value;
            }
        }

        public string String_3
        {
            get
            {
                return this.txt_Phone.Text;
            }
            set
            {
                this.txt_Phone.Text = value;
            }
        }

        public string String_4
        {
            get
            {
                return this.txt_MPhone.Text;
            }
            set
            {
                this.txt_MPhone.Text = value;
            }
        }
    }
}

