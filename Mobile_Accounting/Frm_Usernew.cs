namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Usernew : Form
    {
        private RadButton btn_canceluser;
        private RadButton btn_sbtuser;
        private Class2 class2_0;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private string string_0;
        private string string_1;
        private TextBox txt_adminpass;
        private TextBox txt_passrepeat;
        private TextBox txt_username;
        private TextBox txt_userpass;

        public Frm_Usernew()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.InitializeComponent();
        }

        private void btn_canceluser_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_sbtuser_Click(object sender, EventArgs e)
        {
            try
            {
                if (Class1.string_9 != "Admin")
                {
                    if (((this.txt_username.Text == "") | (this.txt_userpass.Text == "")) | (this.txt_passrepeat.Text == ""))
                    {
                        MessageBox.Show("لطفا تمامی قسمت ها را کامل نمایید", "خطا", MessageBoxButtons.OK);
                    }
                    else if (this.txt_userpass.Text != this.txt_passrepeat.Text)
                    {
                        MessageBox.Show("تکرار رمز عبور جدید صحیح نیست", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        string s = this.class2_0.method_5("SELECT id FROM Laptop2 where Namemodel=N'" + this.txt_username.Text + "'").ToString();
                        string str2 = this.class2_0.method_5("SELECT Text1 FROM Laptop2 where ID =N'" + s + "'");
                        string str3 = this.class2_0.method_5("SELECT Text2 FROM Shop where ID = 1 ");
                        string str4 = "";
                        str4 = this.method_0(this.txt_adminpass.Text + str3);
                        if (this.method_0(str4) != str2)
                        {
                            MessageBox.Show("رمز عبور فعلی نادرست است", "خطا", MessageBoxButtons.OK);
                        }
                        else
                        {
                            str4 = this.method_0(this.txt_userpass.Text + str3);
                            str4 = this.method_0(str4);
                            new Class13.Class14().method_0(string.Concat(new object[] { "update Laptop2 set Text1= N'", str4, "' WHERE ID=", int.Parse(s) }));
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
                            string str9 = "تغییر رمز عبور کاربر-" + this.txt_username.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                            MessageBox.Show("عمليات تغییر رمز عبور با موفقيت انجام گرديد");
                            base.Close();
                        }
                    }
                }
                else if ((((this.txt_username.Text == "") | (this.txt_userpass.Text == "")) | (this.txt_adminpass.Text == "")) | (this.txt_passrepeat.Text == ""))
                {
                    MessageBox.Show("لطفا تمامی قسمت ها را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else if (this.txt_userpass.Text != this.txt_passrepeat.Text)
                {
                    MessageBox.Show("تکرار رمز عبور جدید صحیح نیست", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    string str10 = this.class2_0.method_5("SELECT Text2 FROM Shop where ID = 1 ");
                    string str11 = "";
                    str11 = this.method_0(this.txt_adminpass.Text + str10);
                    if (this.method_0(str11) != this.string_1)
                    {
                        MessageBox.Show("رمز عبور مدیر سیستم نادرست است", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        str11 = this.method_0(this.txt_userpass.Text + str10);
                        str11 = this.method_0(str11);
                        if (this.string_0 != "")
                        {
                            new Class13.Class14().method_0(string.Concat(new object[] { "update Laptop2 set Namemodel= N'", this.txt_username.Text, "',Text1= N'", str11, "' WHERE ID=", int.Parse(this.string_0) }));
                            PersianCalendar calendar2 = new PersianCalendar();
                            string str12 = "";
                            string str13 = "";
                            int num3 = calendar2.GetMonth(DateTime.Now);
                            int num4 = calendar2.GetDayOfMonth(DateTime.Now);
                            if (num3 < 10)
                            {
                                str12 = "0";
                            }
                            if (num4 < 10)
                            {
                                str13 = "0";
                            }
                            string str14 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str12, calendar2.GetMonth(DateTime.Now), "/", str13, calendar2.GetDayOfMonth(DateTime.Now) });
                            string str15 = DateTime.Now.ToString("T");
                            string str16 = "ویرایش اطلاعات کاربر-" + this.txt_username.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str14 + "', N'" + str15 + "', N'" + str16 + "' )");
                            MessageBox.Show("عمليات ویرایش با موفقيت انجام گرديد");
                            base.Close();
                        }
                        else if (this.txt_username.Text == "Admin")
                        {
                            MessageBox.Show("شناسه کاربری وارد شده قابل استفاده نیست-شناسه کاربری دیگری وارد نمایید", "خطا", MessageBoxButtons.OK);
                        }
                        else
                        {
                            this.class2_0.method_1("insert into Laptop2 (Namemodel, Text1) VALUES (N'" + this.txt_username.Text + "', N'" + str11 + "')");
                            PersianCalendar calendar3 = new PersianCalendar();
                            string str17 = "";
                            string str18 = "";
                            int num5 = calendar3.GetMonth(DateTime.Now);
                            int num6 = calendar3.GetDayOfMonth(DateTime.Now);
                            if (num5 < 10)
                            {
                                str17 = "0";
                            }
                            if (num6 < 10)
                            {
                                str18 = "0";
                            }
                            string str19 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str17, calendar3.GetMonth(DateTime.Now), "/", str18, calendar3.GetDayOfMonth(DateTime.Now) });
                            string str20 = DateTime.Now.ToString("T");
                            string str21 = "ایجاد کاربر جدید-" + this.txt_username.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str19 + "', N'" + str20 + "', N'" + str21 + "' )");
                            MessageBox.Show("کاربر جدید با موفقیت ایجاد شد");
                            base.Close();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در اجرای عملیات");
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

        private void Frm_Usernew_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_Usernew_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_Usernew_Load(object sender, EventArgs e)
        {
            try
            {
                this.string_1 = this.class2_0.method_5("SELECT Text1 FROM Laptop2 where ID = 1 ");
                if (this.txt_username.Text == "Admin")
                {
                    this.txt_username.Enabled = false;
                }
                if (Class1.string_9 != "Admin")
                {
                    this.txt_username.Text = Class1.string_9;
                    this.txt_username.Enabled = false;
                    this.label4.Text = "رمز عبور فعلی:";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "4500146545 unknow error");
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Usernew));
            this.btn_canceluser = new RadButton();
            this.btn_sbtuser = new RadButton();
            this.label4 = new Label();
            this.txt_adminpass = new TextBox();
            this.label3 = new Label();
            this.txt_passrepeat = new TextBox();
            this.label2 = new Label();
            this.txt_userpass = new TextBox();
            this.label1 = new Label();
            this.txt_username = new TextBox();
            this.btn_canceluser.BeginInit();
            this.btn_sbtuser.BeginInit();
            base.SuspendLayout();
            this.btn_canceluser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_canceluser.Location = new Point(7, 0x9a);
            this.btn_canceluser.Name = "btn_canceluser";
            this.btn_canceluser.Size = new Size(0x69, 0x1f);
            this.btn_canceluser.TabIndex = 0x27;
            this.btn_canceluser.Text = "انصراف";
            this.btn_canceluser.Click += new EventHandler(this.btn_canceluser_Click);
            this.btn_sbtuser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_sbtuser.Location = new Point(0x76, 0x9a);
            this.btn_sbtuser.Name = "btn_sbtuser";
            this.btn_sbtuser.Size = new Size(0x69, 0x1f);
            this.btn_sbtuser.TabIndex = 0x26;
            this.btn_sbtuser.Text = "ذخیره اطلاعات";
            this.btn_sbtuser.Click += new EventHandler(this.btn_sbtuser_Click);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(230, 0x75);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x74, 0x15);
            this.label4.TabIndex = 0x2d;
            this.label4.Text = "رمز عبور مدیر سیستم:";
            this.txt_adminpass.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_adminpass.Location = new Point(7, 0x71);
            this.txt_adminpass.Name = "txt_adminpass";
            this.txt_adminpass.PasswordChar = '*';
            this.txt_adminpass.RightToLeft = RightToLeft.No;
            this.txt_adminpass.Size = new Size(0xd8, 0x1d);
            this.txt_adminpass.TabIndex = 4;
            this.txt_adminpass.TextAlign = HorizontalAlignment.Center;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xe3, 0x52);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x70, 0x15);
            this.label3.TabIndex = 0x2b;
            this.label3.Text = "تکرار رمز عبور جدید:";
            this.txt_passrepeat.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_passrepeat.Location = new Point(7, 0x4e);
            this.txt_passrepeat.Name = "txt_passrepeat";
            this.txt_passrepeat.PasswordChar = '*';
            this.txt_passrepeat.RightToLeft = RightToLeft.No;
            this.txt_passrepeat.Size = new Size(0xd8, 0x1d);
            this.txt_passrepeat.TabIndex = 3;
            this.txt_passrepeat.TextAlign = HorizontalAlignment.Center;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xe3, 0x2f);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x54, 0x15);
            this.label2.TabIndex = 0x29;
            this.label2.Text = "رمز عبور جدید:";
            this.txt_userpass.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_userpass.Location = new Point(7, 0x2b);
            this.txt_userpass.Name = "txt_userpass";
            this.txt_userpass.PasswordChar = '*';
            this.txt_userpass.RightToLeft = RightToLeft.No;
            this.txt_userpass.Size = new Size(0xd8, 0x1d);
            this.txt_userpass.TabIndex = 2;
            this.txt_userpass.TextAlign = HorizontalAlignment.Center;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xe3, 11);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x4a, 0x15);
            this.label1.TabIndex = 0x25;
            this.label1.Text = "شناسه کاربر:";
            this.txt_username.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_username.Location = new Point(7, 8);
            this.txt_username.Name = "txt_username";
            this.txt_username.RightToLeft = RightToLeft.No;
            this.txt_username.Size = new Size(0xd8, 0x1d);
            this.txt_username.TabIndex = 1;
            this.txt_username.TextAlign = HorizontalAlignment.Center;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x161, 0xbf);
            base.ControlBox = false;
            base.Controls.Add(this.btn_canceluser);
            base.Controls.Add(this.btn_sbtuser);
            base.Controls.Add(this.label4);
            base.Controls.Add(this.txt_adminpass);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.txt_passrepeat);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.txt_userpass);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_username);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Usernew";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            base.FormClosing += new FormClosingEventHandler(this.Frm_Usernew_FormClosing);
            base.Load += new EventHandler(this.Frm_Usernew_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Usernew_KeyDown);
            this.btn_canceluser.EndInit();
            this.btn_sbtuser.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private string method_0(string string_2)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_2);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        public string DataIdcheck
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

        public string Datausername
        {
            get
            {
                return this.txt_username.Text;
            }
            set
            {
                this.txt_username.Text = value;
            }
        }
    }
}

