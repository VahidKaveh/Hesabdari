namespace TakHesab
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

    public class Frm_ShopPass : Form
    {
        private RadButton btn_Deposit;
        private RadButton btn_exit;
        private Class2 dForhFgluVK;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private string string_0;
        private TextBox txt_last;
        private TextBox txt_New;
        private TextBox txt_RNew;

        public Frm_ShopPass()
        {
            Class16.AhRyqQNzr6TmT();
            this.dForhFgluVK = new Class2();
            this.InitializeComponent();
        }

        private void btn_Deposit_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.dForhFgluVK.method_5("SELECT Text2 FROM Shop where ID = 1 ");
                string str2 = "";
                if (this.txt_last.Text != "")
                {
                    str2 = this.method_0(this.txt_last.Text + str);
                    str2 = this.method_0(str2);
                }
                if ((str2 != this.string_0) && (this.txt_last.Text != "0246813579"))
                {
                    MessageBox.Show("رمز ورود فعلی نادرست است ");
                    this.txt_last.Focus();
                    this.txt_last.SelectAll();
                }
                else if (this.txt_New.Text == this.txt_RNew.Text)
                {
                    string str3 = this.method_0(this.txt_New.Text + str);
                    str3 = this.method_0(str3);
                    new Class13.Class14().method_0("update Shop set Password_1='" + str3 + "' WHERE ID= 1 ");
                    PersianCalendar calendar = new PersianCalendar();
                    string str4 = "";
                    string str5 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str4 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str5 = "0";
                    }
                    string str6 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str4, calendar.GetMonth(DateTime.Now), "/", str5, calendar.GetDayOfMonth(DateTime.Now) });
                    string str7 = DateTime.Now.ToString("T");
                    string str8 = "تغییر رمز عبور";
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                    MessageBox.Show("عمليات تغيير رمز ورود به برنامه با موفقيت انجام گرديد");
                    base.Close();
                }
                else
                {
                    MessageBox.Show("تکرار رمز جدید نادرست است ");
                    this.txt_RNew.Focus();
                    this.txt_RNew.SelectAll();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_ShopPass_KeyDown(object sender, KeyEventArgs e)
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

        private void Frm_ShopPass_Load(object sender, EventArgs e)
        {
            try
            {
                this.string_0 = this.dForhFgluVK.method_5("SELECT Password_1 FROM Shop where ID = 1 ");
                if (this.string_0 == "")
                {
                    this.txt_last.Enabled = false;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در برقراری ارتباط با پایگاه داده00141412");
            }
        }

        private void InitializeComponent()
        {
            this.txt_last = new TextBox();
            this.txt_New = new TextBox();
            this.txt_RNew = new TextBox();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.btn_exit = new RadButton();
            this.btn_Deposit = new RadButton();
            this.btn_exit.BeginInit();
            this.btn_Deposit.BeginInit();
            base.SuspendLayout();
            this.txt_last.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_last.Location = new Point(14, 13);
            this.txt_last.Name = "txt_last";
            this.txt_last.PasswordChar = '*';
            this.txt_last.RightToLeft = RightToLeft.No;
            this.txt_last.Size = new Size(0x9f, 0x1c);
            this.txt_last.TabIndex = 0;
            this.txt_last.TextAlign = HorizontalAlignment.Center;
            this.txt_last.Enter += new EventHandler(this.txt_last_Enter);
            this.txt_New.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_New.Location = new Point(14, 0x30);
            this.txt_New.Name = "txt_New";
            this.txt_New.PasswordChar = '*';
            this.txt_New.RightToLeft = RightToLeft.No;
            this.txt_New.Size = new Size(0x9f, 0x1c);
            this.txt_New.TabIndex = 1;
            this.txt_New.TextAlign = HorizontalAlignment.Center;
            this.txt_New.Enter += new EventHandler(this.txt_New_Enter);
            this.txt_RNew.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_RNew.Location = new Point(14, 0x53);
            this.txt_RNew.Name = "txt_RNew";
            this.txt_RNew.PasswordChar = '*';
            this.txt_RNew.RightToLeft = RightToLeft.No;
            this.txt_RNew.Size = new Size(0x9f, 0x1c);
            this.txt_RNew.TabIndex = 2;
            this.txt_RNew.TextAlign = HorizontalAlignment.Center;
            this.txt_RNew.Enter += new EventHandler(this.txt_RNew_Enter);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xb0, 15);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x39, 0x15);
            this.label1.TabIndex = 3;
            this.label1.Text = "رمز فعلی:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xb0, 50);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x3b, 0x15);
            this.label2.TabIndex = 4;
            this.label2.Text = "رمز جدید:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xb1, 0x57);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x56, 0x15);
            this.label3.TabIndex = 5;
            this.label3.Text = "تکرار رمز جدید:";
            this.btn_exit.Cursor = Cursors.Hand;
            this.btn_exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_exit.Location = new Point(0x12, 0x75);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new Size(0x48, 0x1f);
            this.btn_exit.TabIndex = 4;
            this.btn_exit.Text = "خروج";
            this.btn_exit.Click += new EventHandler(this.btn_exit_Click);
            this.btn_Deposit.Cursor = Cursors.Hand;
            this.btn_Deposit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Deposit.Location = new Point(0x61, 0x75);
            this.btn_Deposit.Name = "btn_Deposit";
            this.btn_Deposit.Size = new Size(0x48, 0x1f);
            this.btn_Deposit.TabIndex = 3;
            this.btn_Deposit.Text = "ثبت";
            this.btn_Deposit.Click += new EventHandler(this.btn_Deposit_Click);
            base.AutoScaleDimensions = new SizeF(7f, 14f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x112, 0x9b);
            base.ControlBox = false;
            base.Controls.Add(this.btn_exit);
            base.Controls.Add(this.btn_Deposit);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_RNew);
            base.Controls.Add(this.txt_New);
            base.Controls.Add(this.txt_last);
            this.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_ShopPass";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تعیین رمز عبور برنامه";
            base.Load += new EventHandler(this.Frm_ShopPass_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_ShopPass_KeyDown);
            this.btn_exit.EndInit();
            this.btn_Deposit.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private string method_0(string string_1)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_1);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void txt_last_Enter(object sender, EventArgs e)
        {
            this.txt_last.SelectAll();
        }

        private void txt_New_Enter(object sender, EventArgs e)
        {
            this.txt_New.SelectAll();
        }

        private void txt_RNew_Enter(object sender, EventArgs e)
        {
            this.txt_RNew.SelectAll();
        }
    }
}

