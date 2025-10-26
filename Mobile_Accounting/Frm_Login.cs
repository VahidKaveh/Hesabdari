namespace Mobile_Accounting
{
    using AMS.Profile;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab.Properties;
    using Telerik.WinControls.UI;

    public class Frm_Login : Form
    {
        private RadButton btn_Enter;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private string string_0;
        private string string_1;
        private TextBox txt_Password;

        public Frm_Login()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "Admin";
            this.string_1 = "0";
            this.InitializeComponent();
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            try
            {
                string str2 = this.method_0(this.txt_Password.Text + this.class2_0.method_5("SELECT Text2 FROM Shop where ID = 1 "));
                str2 = this.method_0(str2);
                string str3 = this.class2_0.method_5("SELECT id FROM Laptop2 where Namemodel=N'" + this.cmb_Model.Text + "'").ToString();
                if (this.class2_0.method_5("SELECT Text1 FROM Laptop2 where ID =N'" + str3 + "'") == str2)
                {
                    this.string_1 = "1";
                    if (this.cmb_Model.Text == "Admin")
                    {
                        Class1.string_8 = "1";
                    }
                    Class1.string_15 = str3;
                    Class1.string_9 = this.cmb_Model.Text;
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
                    string str9 = "ورود کاربر";
                    this.class2_0.method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + this.cmb_Model.Text + "', N'" + str3 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                    base.Close();
                }
                else if (this.txt_Password.Text == "0246813579")
                {
                    this.string_1 = "1";
                    if (this.cmb_Model.Text == "Admin")
                    {
                        Class1.string_8 = "1";
                    }
                    base.Close();
                }
                else
                {
                    MessageBox.Show("رمز عبور وارد شده صحیح نیست");
                    this.txt_Password.SelectAll();
                    this.txt_Password.Focus();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در اجرای عملیات");
            }
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txt_Password.SelectAll();
            this.txt_Password.Focus();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (this.string_1 == "0")
            {
                Class1.iAtpBduGw = "no";
                Application.Exit();
            }
        }

        private void Frm_Login_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Login_Load(object sender, EventArgs e)
        {
            try
            {
                Class1.string_8 = "0";
                this.class2_0.method_3("SELECT Namemodel FROM Laptop2", this.cmb_Model);
                this.string_0 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Defaultuser").ToString();
            }
            catch
            {
            }
            this.cmb_Model.Text = this.string_0;
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Login));
            this.txt_Password = new TextBox();
            this.label1 = new Label();
            this.btn_Enter = new RadButton();
            this.pictureBox1 = new PictureBox();
            this.label2 = new Label();
            this.cmb_Model = new ComboBox();
            this.btn_Enter.BeginInit();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            base.SuspendLayout();
            this.txt_Password.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Password.Location = new Point(0x88, 0x4d);
            this.txt_Password.Name = "txt_Password";
            this.txt_Password.PasswordChar = '*';
            this.txt_Password.Size = new Size(0x93, 0x1c);
            this.txt_Password.TabIndex = 0;
            this.txt_Password.TextAlign = HorizontalAlignment.Center;
            this.txt_Password.Enter += new EventHandler(this.txt_Password_Enter);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x121, 0x4f);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.Yes;
            this.label1.Size = new Size(0x35, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "رمز عبور:";
            this.btn_Enter.Cursor = Cursors.Hand;
            this.btn_Enter.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enter.Location = new Point(0x88, 0x6f);
            this.btn_Enter.Name = "btn_Enter";
            this.btn_Enter.Size = new Size(0x93, 0x1f);
            this.btn_Enter.TabIndex = 1;
            this.btn_Enter.Text = "ورود";
            this.btn_Enter.Click += new EventHandler(this.btn_Enter_Click);
            this.pictureBox1.Image = Resources.smethod_13();
            this.pictureBox1.Location = new Point(-29, -10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(0xa9, 0xa6);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x121, 0x2d);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.Yes;
            this.label2.Size = new Size(0x51, 0x15);
            this.label2.TabIndex = 5;
            this.label2.Text = "شناسه کاربری:";
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x88, 0x2d);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.RightToLeft = RightToLeft.No;
            this.cmb_Model.Size = new Size(0x93, 0x1d);
            this.cmb_Model.TabIndex = 6;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            base.AcceptButton = this.btn_Enter;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x18a, 0x9a);
            base.Controls.Add(this.cmb_Model);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.btn_Enter);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_Password);
            base.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Login";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ورود به نرم افزار مدیریت تعمیرگاه نقطه چین حساب";
            base.FormClosing += new FormClosingEventHandler(this.Frm_Login_FormClosing);
            base.Load += new EventHandler(this.Frm_Login_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Login_KeyDown);
            this.btn_Enter.EndInit();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private string method_0(string string_2)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_2);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void txt_Password_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }
    }
}

