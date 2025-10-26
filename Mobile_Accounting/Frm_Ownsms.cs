namespace Mobile_Accounting
{
    using PARSGREEN.API_SendSMS;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab.SMSService;
    using Telerik.WinControls.UI;

    public class Frm_Ownsms : Form
    {
        private RadButton btn_Exit;
        private RadButton btn_sendsms;
        private Class2 class2_0;
        private static DateTime dateTime_0;
        private IContainer icontainer_0;
        private int int_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label lbl_count;
        private Label lbl_ctmname;
        private Label lbl_number;
        private Label lbl_smscount;
        private TextBox txt_Body;

        static Frm_Ownsms()
        {
            Class16.AhRyqQNzr6TmT();
            dateTime_0 = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
        }

        public Frm_Ownsms()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_sendsms_Click(object sender, EventArgs e)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;
                bool flag = false;
                string from = "";
                string signature = "";
                string password = "";
                try
                {
                    flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                }
                catch
                {
                    flag = false;
                }
                if (flag)
                {
                    from = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                    signature = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                    password = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                    try
                    {
                        string[] senderNumbers = new string[] { from };
                        string[] to = new string[] { this.lbl_number.Text };
                        string[] messageBodies = new string[] { this.txt_Body.Text };
                        DateTime now = DateTime.Now;
                        string[] sendDate = new string[] { Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                        long[] numArray = new long[0];
                        if (password == "parsgreensms")
                        {
                            SendSMS dsms = new SendSMS();
                            int success = 0;
                            string[] retStr = null;
                            int num2 = 20;
                            try
                            {
                                num2 = dsms.SendGroupSMS(signature, from, to, this.txt_Body.Text, false, string.Empty, ref success, ref retStr);
                                this.Cursor = Cursors.Arrow;
                            }
                            catch (Exception exception)
                            {
                                this.Cursor = Cursors.Arrow;
                                MessageBox.Show(exception.Message + "خطا در برقراری ارتباط با وب سرویس");
                            }
                            if (num2.ToString() == "-1")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -امضا معتبر نیست");
                            }
                            if (num2.ToString() == "0")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -ارسال نشد");
                            }
                            if (num2.ToString() == "2")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -پیامک معتبر نیست");
                            }
                            if (num2.ToString() == "3")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -شماره موبایلی موجود نیست");
                            }
                            if (num2.ToString() == "4")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -فیلتر میباشد");
                            }
                            if (num2.ToString() == "5")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -اپراتور قطع است");
                            }
                            if (num2.ToString() == "6")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -ارسال مجاز نیست");
                            }
                            if (num2.ToString() == "7")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -حساب کاربری شما فعال نیست");
                            }
                            if (num2.ToString() == "8")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -اعتبار کافی موجود نیست");
                            }
                            if (num2.ToString() == "9")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -محدودیت در تعداد درخواست");
                            }
                            if (num2.ToString() == "10")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -محدودیت ارسال روزانه");
                            }
                            if (num2.ToString() == "11")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -شماره پیامک معتبر نیست");
                            }
                            if (num2.ToString() == "12")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -خطا");
                            }
                            if (num2.ToString() == "13")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -حساب کاربری منقضی شده است");
                            }
                            if (num2.ToString() == "14")
                            {
                                MessageBox.Show("خطا در ارسال پیامک -باید به پنل لاگین کرد");
                            }
                            if (num2.ToString() == "1")
                            {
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
                                string str8 = "ارسال پیامک- متن پیامک:" + this.txt_Body.Text;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                                MessageBox.Show("پیامک با موفقیت ارسال شد");
                            }
                        }
                        else
                        {
                            v2 v = new v2();
                            string str9 = v.SendSMS(signature, password, senderNumbers, to, messageBodies, sendDate, null, null)[0];
                            double num5 = 0.0;
                            try
                            {
                                num5 = Convert.ToDouble(str9);
                            }
                            catch
                            {
                            }
                            if (num5 > 100.0)
                            {
                                this.Cursor = Cursors.Arrow;
                                PersianCalendar calendar2 = new PersianCalendar();
                                string str10 = "";
                                string str11 = "";
                                int num6 = calendar2.GetMonth(DateTime.Now);
                                int num7 = calendar2.GetDayOfMonth(DateTime.Now);
                                if (num6 < 10)
                                {
                                    str10 = "0";
                                }
                                if (num7 < 10)
                                {
                                    str11 = "0";
                                }
                                string str12 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str10, calendar2.GetMonth(DateTime.Now), "/", str11, calendar2.GetDayOfMonth(DateTime.Now) });
                                string str13 = DateTime.Now.ToString("T");
                                string str14 = "ارسال پیامک- متن پیامک:" + this.txt_Body.Text;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                                MessageBox.Show("پیامک با موفقیت ارسال شد");
                                base.Close();
                            }
                            this.Cursor = Cursors.Arrow;
                            switch (str9)
                            {
                                case "1":
                                    MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست");
                                    break;

                                case "6":
                                    MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست و یا نام کاربری غیر فعال است");
                                    break;

                                case "5":
                                    MessageBox.Show("خطا در ارسال پیامک-امکان گرفتن پیام جدید وجود ندارد");
                                    break;

                                case "2":
                                    MessageBox.Show("خطا در ارسال پیامک-آرایه ها خالی است");
                                    break;

                                case "3":
                                    MessageBox.Show("خطا در ارسال پیامک-طول آرایه بیشتر از 100 می باشد");
                                    break;

                                case "4":
                                    MessageBox.Show("خطا در ارسال پیامک-طول آرایه ها با یکدیگر تطابق ندارد");
                                    break;

                                case "7":
                                    MessageBox.Show("خطا در ارسال پیامک-امکان دسترسی به خط مورد نظر وجود ندارد");
                                    break;

                                case "8":
                                    MessageBox.Show("خطا در ارسال پیامک-شماره مشتری نامعتبر است");
                                    break;

                                case "9":
                                    MessageBox.Show("خطا در ارسال پیامک-لطفا حساب خود را شارژ نمایید");
                                    break;

                                case "10":
                                    MessageBox.Show("خطای نامشخص در ارسال پیامک");
                                    break;

                                case "20":
                                    MessageBox.Show("خطا در ارسال پیامک-شماره مشتری فیلتر است");
                                    break;
                            }
                        }
                        return;
                    }
                    catch (Exception exception2)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show(exception2.Message + "\r\nخطا در برقراری ارتباط با وب سرویس ارسال پیامک-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                        return;
                    }
                }
                MessageBox.Show("وب سرویس فعال نیست-برای فعال سازی وب سرویس به قسمت تنظیمات وب سرویس مراجعه کنید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطای پردازش اطلاعات 32654", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        public static double ConvertDatetimeToUnixTimeStamp(DateTime date, [Optional, DefaultParameterValue(0)] int Time_Zone)
        {
            TimeSpan span = (TimeSpan) (date - dateTime_0);
            return (Math.Floor(span.TotalSeconds) - (Time_Zone * 0xe10));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Ownsms_KeyDown(object sender, KeyEventArgs e)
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

        private void Frm_Ownsms_Load(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.txt_Body = new TextBox();
            this.label1 = new Label();
            this.btn_Exit = new RadButton();
            this.btn_sendsms = new RadButton();
            this.label2 = new Label();
            this.label3 = new Label();
            this.lbl_number = new Label();
            this.lbl_ctmname = new Label();
            this.label4 = new Label();
            this.lbl_count = new Label();
            this.lbl_smscount = new Label();
            this.label6 = new Label();
            this.btn_Exit.BeginInit();
            this.btn_sendsms.BeginInit();
            base.SuspendLayout();
            this.txt_Body.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Body.Location = new Point(12, 0x26);
            this.txt_Body.Multiline = true;
            this.txt_Body.Name = "txt_Body";
            this.txt_Body.RightToLeft = RightToLeft.Yes;
            this.txt_Body.ScrollBars = ScrollBars.Vertical;
            this.txt_Body.Size = new Size(0x184, 180);
            this.txt_Body.TabIndex = 0;
            this.txt_Body.TextChanged += new EventHandler(this.txt_Body_TextChanged);
            this.txt_Body.Enter += new EventHandler(this.txt_Body_Enter);
            this.txt_Body.KeyDown += new KeyEventHandler(this.txt_Body_KeyDown);
            this.txt_Body.KeyPress += new KeyPressEventHandler(this.txt_Body_KeyPress);
            this.txt_Body.KeyUp += new KeyEventHandler(this.txt_Body_KeyUp);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x159, 9);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.Yes;
            this.label1.Size = new Size(0x3b, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "متن پیام:";
            this.btn_Exit.Cursor = Cursors.Hand;
            this.btn_Exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Exit.Location = new Point(0x79, 0x150);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new Size(0x53, 0x1f);
            this.btn_Exit.TabIndex = 2;
            this.btn_Exit.Text = "انصراف";
            this.btn_Exit.Click += new EventHandler(this.btn_Exit_Click);
            this.btn_sendsms.Cursor = Cursors.Hand;
            this.btn_sendsms.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_sendsms.Location = new Point(0xd1, 0x150);
            this.btn_sendsms.Name = "btn_sendsms";
            this.btn_sendsms.Size = new Size(0x53, 0x1f);
            this.btn_sendsms.TabIndex = 1;
            this.btn_sendsms.Text = "ارسال";
            this.btn_sendsms.Click += new EventHandler(this.btn_sendsms_Click);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x137, 0x106);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.Yes;
            this.label2.Size = new Size(0x55, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "شماره مشتری:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x137, 0x12b);
            this.label3.Name = "label3";
            this.label3.RightToLeft = RightToLeft.Yes;
            this.label3.Size = new Size(0x55, 0x15);
            this.label3.TabIndex = 5;
            this.label3.Text = "نام مشتری:";
            this.lbl_number.BorderStyle = BorderStyle.Fixed3D;
            this.lbl_number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_number.Location = new Point(12, 260);
            this.lbl_number.Name = "lbl_number";
            this.lbl_number.RightToLeft = RightToLeft.Yes;
            this.lbl_number.Size = new Size(0x125, 0x1d);
            this.lbl_number.TabIndex = 6;
            this.lbl_number.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_ctmname.BorderStyle = BorderStyle.Fixed3D;
            this.lbl_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_ctmname.Location = new Point(12, 0x126);
            this.lbl_ctmname.Name = "lbl_ctmname";
            this.lbl_ctmname.RightToLeft = RightToLeft.Yes;
            this.lbl_ctmname.Size = new Size(0x125, 0x1d);
            this.lbl_ctmname.TabIndex = 7;
            this.lbl_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x110, 0xe3);
            this.label4.Name = "label4";
            this.label4.RightToLeft = RightToLeft.Yes;
            this.label4.Size = new Size(0x7c, 0x15);
            this.label4.TabIndex = 8;
            this.label4.Text = "تعداد کاراکتر باقی مانده:";
            this.lbl_count.BorderStyle = BorderStyle.Fixed3D;
            this.lbl_count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_count.Location = new Point(0xc9, 0xe1);
            this.lbl_count.Name = "lbl_count";
            this.lbl_count.RightToLeft = RightToLeft.Yes;
            this.lbl_count.Size = new Size(70, 0x1d);
            this.lbl_count.TabIndex = 9;
            this.lbl_count.Text = "70";
            this.lbl_count.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_smscount.BorderStyle = BorderStyle.Fixed3D;
            this.lbl_smscount.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_smscount.Location = new Point(0x42, 0xe1);
            this.lbl_smscount.Name = "lbl_smscount";
            this.lbl_smscount.RightToLeft = RightToLeft.Yes;
            this.lbl_smscount.Size = new Size(0x3f, 0x1d);
            this.lbl_smscount.TabIndex = 11;
            this.lbl_smscount.Text = "0";
            this.lbl_smscount.TextAlign = ContentAlignment.MiddleCenter;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x86, 0xe3);
            this.label6.Name = "label6";
            this.label6.RightToLeft = RightToLeft.Yes;
            this.label6.Size = new Size(0x3d, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "تعداد پیام:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x19c, 0x176);
            base.Controls.Add(this.lbl_smscount);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.lbl_count);
            base.Controls.Add(this.label4);
            base.Controls.Add(this.lbl_ctmname);
            base.Controls.Add(this.lbl_number);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.btn_Exit);
            base.Controls.Add(this.btn_sendsms);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_Body);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Ownsms";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ارسال پیامک";
            base.Load += new EventHandler(this.Frm_Ownsms_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Ownsms_KeyDown);
            this.btn_Exit.EndInit();
            this.btn_sendsms.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_Body_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Body_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                this.int_0 = 1;
            }
        }

        private void txt_Body_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((this.int_0 == 0) && (this.txt_Body.Text.Count<char>() == 0x14f))
            {
                e.Handled = true;
                this.int_0 = 0;
            }
            if (this.int_0 == 1)
            {
                this.int_0 = 0;
            }
        }

        private void txt_Body_KeyUp(object sender, KeyEventArgs e)
        {
        }

        private void txt_Body_TextChanged(object sender, EventArgs e)
        {
            int num = this.txt_Body.Text.Count<char>();
            if (num > 0x14f)
            {
                this.txt_Body.Text = this.txt_Body.Text.Substring(0, 0x14f);
            }
            int num2 = 0;
            if ((num > 0) && (num <= 70))
            {
                this.lbl_smscount.Text = "1";
                num2 = 70 - num;
            }
            if ((num > 70) && (num <= 0x86))
            {
                this.lbl_smscount.Text = "2";
                num2 = 0x86 - num;
            }
            if ((num > 0x86) && (num <= 0xc9))
            {
                this.lbl_smscount.Text = "3";
                num2 = 0xc9 - num;
            }
            if ((num > 0xc9) && (num <= 0x10c))
            {
                this.lbl_smscount.Text = "4";
                num2 = 0x10c - num;
            }
            if ((num > 0x10c) && (num <= 0x14f))
            {
                this.lbl_smscount.Text = "5";
                num2 = 0x14f - num;
            }
            this.lbl_count.Text = num2.ToString();
        }

        public string Datactmname
        {
            get
            {
                return this.lbl_ctmname.Text;
            }
            set
            {
                this.lbl_ctmname.Text = value;
            }
        }

        public string Datactmphone
        {
            get
            {
                return this.lbl_number.Text;
            }
            set
            {
                this.lbl_number.Text = value;
            }
        }
    }
}

