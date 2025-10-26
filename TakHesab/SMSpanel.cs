namespace TakHesab
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
    using Mobile_Accounting;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab.SMSService;
    using Telerik.WinControls.UI;
    using TINYLib;

    public class SMSpanel : Form
    {
        private bool bool_0;
        private bool bool_1;
        private bool bool_2;
        private bool bool_3;
        private bool bool_4;
        private RadButton btn_etebar;
        private RadButton btn_Sbt;
        private Button btn_smstest;
        private SwitchButton btnsw_active;
        private SwitchButton btnsw_auto;
        private SwitchButton btnsw_rpr;
        private SwitchButton btnsw_sbt;
        private SwitchButton btnsw_tah;
        private Class2 class2_0;
        private ComboBox cmb_rprtext;
        private ComboBox cmb_sbttext;
        private FolderBrowserDialog folderBrowserDialog_0;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox grpbox_Accessories;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label12;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label8;
        private Label label9;
        private OpenFileDialog openFileDialog_0;
        private RadioButton rdb_ghasedak;
        private RadioButton rdb_pars;
        private Button sbt_number;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private TextBox txt_emza;
        private Label txt_etebar;
        private ComboBox txt_number;
        private TextBox txt_password;
        private TextBox txt_rprtext;
        private TextBox txt_sbttext;
        private TextBox txt_sign;
        private TextBox txt_username;
        private TextBox txt_webadd;

        public SMSpanel()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void btn_etebar_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            this.txt_etebar.RightToLeft = RightToLeft.Yes;
            this.txt_etebar.Text = "در حال دریافت اطلاعات...";
            this.txt_etebar.Font = new Font("B Yekan", 9f, FontStyle.Italic);
            this.Refresh();
            try
            {
                if (this.rdb_pars.Checked)
                {
                    this.txt_username.Text = this.txt_emza.Text;
                }
                string text = this.txt_username.Text;
                string password = this.txt_password.Text;
                double credit = 0.0;
                credit = new v2().GetCredit(text, password);
                this.txt_etebar.RightToLeft = RightToLeft.No;
                this.txt_etebar.Font = new Font("Tahoma", 10f, FontStyle.Bold);
                this.txt_etebar.Text = credit.ToString();
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception exception)
            {
                this.txt_etebar.RightToLeft = RightToLeft.Yes;
                this.txt_etebar.Text = "خطا در دریافت اطلاعات!";
                this.txt_etebar.Font = new Font("B Yekan", 9f, FontStyle.Italic);
                this.Cursor = Cursors.Arrow;
                if (exception.Message == "Invalid URI: The format of the URI could not be determined.")
                {
                    MessageBox.Show(exception.Message + "\r\nآدرس وب سرویس به درستی وارد نشده است.فرمت آدرس باید به صورت زیر باشد\r\nhttp://آدرس وب سرویس مورد نظر");
                }
                else
                {
                    MessageBox.Show(exception.Message + "\r\nخطا در برقراری ارتباط با مرکز-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                }
            }
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            string str = "save";
            if (this.string_0 != this.txt_number.Text)
            {
                str = str + "1";
            }
            if (this.string_2 != this.txt_username.Text)
            {
                str = str + "1";
            }
            if (this.string_2 != this.txt_emza.Text)
            {
                str = str + "1";
            }
            if (this.string_3 != this.txt_password.Text)
            {
                str = str + "1";
            }
            if (this.string_4 != this.txt_sign.Text)
            {
                str = str + "1";
            }
            if (this.string_1 != this.txt_webadd.Text)
            {
                str = str + "1";
            }
            if (this.bool_0 != this.btnsw_active.Value)
            {
                str = str + "1";
            }
            if (this.bool_1 != this.btnsw_sbt.Value)
            {
                str = str + "1";
            }
            if (this.bool_2 != this.btnsw_rpr.Value)
            {
                str = str + "1";
            }
            if (this.bool_3 != this.btnsw_tah.Value)
            {
                str = str + "1";
            }
            if (this.bool_4 != this.btnsw_auto.Value)
            {
                str = str + "1";
            }
            if (this.string_10 != this.txt_sbttext.Text)
            {
                str = str + "1";
            }
            if (this.string_11 != this.txt_rprtext.Text)
            {
                str = str + "1";
            }
            if (this.string_12 != this.cmb_sbttext.Text)
            {
                str = str + "1";
            }
            if (this.string_13 != this.cmb_rprtext.Text)
            {
                str = str + "1";
            }
            if (str.Contains("1"))
            {
                if (MessageBox.Show("آیا تغییرات ذخیره شود؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign) != DialogResult.Yes)
                {
                    base.Close();
                }
                else if (this.btnsw_active.Value && ((this.txt_number.Text == "") | (this.txt_webadd.Text == "")))
                {
                    MessageBox.Show("لطفا قسمت های آدرس وب سرویس،شماره فرستنده ، نام کاربری و رمز عبور را کامل نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    try
                    {
                        int num = 0;
                        int num2 = 0;
                        int num3 = 0;
                        int num4 = 0;
                        int num5 = 0;
                        if (this.btnsw_active.Value)
                        {
                            num = 1;
                        }
                        if (this.btnsw_auto.Value)
                        {
                            num5 = 1;
                        }
                        if (this.btnsw_sbt.Value)
                        {
                            num2 = 1;
                        }
                        if (this.btnsw_rpr.Value)
                        {
                            num3 = 1;
                        }
                        if (this.btnsw_tah.Value)
                        {
                            num4 = 1;
                        }
                        if (this.rdb_pars.Checked)
                        {
                            this.txt_username.Text = this.txt_emza.Text;
                            this.txt_password.Text = "parsgreensms";
                        }
                        new Class13.Class14().method_0(string.Concat(new object[] { 
                            "update ZTabel1 set Text1= N'", this.txt_number.Text, "',Text2= N'", this.txt_username.Text, "',Text3= N'", this.txt_password.Text, "',Text4= N'", this.txt_sign.Text, "',Text10= N'", this.txt_webadd.Text, "',Tick1= N'", num, "',Tick2= N'", num2, "',Tick3= N'", num3,
                            "',Tick4= N'", num4, "',Tick5= N'", num5, "',Text11= N'", this.cmb_sbttext.Text, "',Text12= N'", this.cmb_rprtext.Text, "',Longtext1= N'", this.txt_sbttext.Text, "',Longtext2= N'", this.txt_rprtext.Text, "' WHERE ID= 1"
                        }));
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
                        string str6 = "ویرایش تنظیمات پنل وب سرویس";
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                        MessageBox.Show("تغییرات با موفقیت ذخیره شد\r\nبرای اعمال تغییرات نرم افزار به صورت خودکار بسته و مجددا اجرا خواهد شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        Class1.string_6 = "1";
                        Application.Restart();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا");
                    }
                }
            }
            else
            {
                base.Close();
            }
        }

        private void btn_smstest_Click(object sender, EventArgs e)
        {
            try
            {
                Dns.GetHostEntry("www.parsasms.com");
                try
                {
                    if (this.rdb_pars.Checked)
                    {
                        this.txt_username.Text = this.txt_emza.Text;
                    }
                    string text = this.txt_username.Text;
                    string password = this.txt_password.Text;
                    v2 v = new v2();
                    string str3 = v.GetCredit(text, password).ToString();
                    try
                    {
                        if (!str3.Contains("-") && (str3 != string.Empty))
                        {
                            str3 = string.Format("{0:N0}", double.Parse(str3.Replace(",", "")));
                        }
                    }
                    catch
                    {
                    }
                    MessageBox.Show("اتصال به وب سرویس برقرار است\r\nاعتبار حساب کاربری شما " + str3 + " ریال می باشد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                catch
                {
                    MessageBox.Show("اتصال به وب سرویس برقرار است\r\nولی اعتبار حساب کاربری شما دریافت نشد.برای دریافت اعتبار حساب کاربری خود مجددا تلاش کنید", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show("خطا در اتصال به وب سرویس\r\nلطفا اتصال اینترنت خود را چک کنید و مجددا تلاش نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btnsw_active_ValueChanged(object sender, EventArgs e)
        {
            string str = "";
            if (this.btnsw_active.Value)
            {
                string str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Smsactivetion").ToString();
                string str3 = "";
                try
                {
                    this.tinyPlusCtrl_0.FindFirstTPlus("82B3DCC8F31A1C226788B332EEA46775", "F45CA2416C044E34D3FEA8C2586B164252701F3AABA35904236A6218C7E28F17BD5807D648E8979850C40E2DC80D433BCAE9", "5EDAAC91F6CA08E89FC62ECE701BD66D13BB465B2D3D2FF4D52929CB96C16B890B42CDB6CEF8193EB3630D786B804EA0C9F6");
                    if (this.tinyPlusCtrl_0.GetTPlusErrorCode().ToString() != "1")
                    {
                        Application.Exit();
                        return;
                    }
                    string[] strArray = new string[] { 
                        "124634C7E2F030BA5904", "7E762CCBF63121E18CAB", "59CB1732D188AC466500", "2557D3FE9DC252F09FBA", "245838E7E83343D5F083", "C74FF590BF55C7032ECD", "D828969944024A32D1FC", "244CD2F19C274FD5F09F", "DA5288B7527E762CCBF6", "1C54CAE994092BC7E281", "7EE62C3FCE143CC2E18C", "8F17BD5807082CC6E580", "BAF26A7D1866CE1433DE", "E64696B550C64EF493BE", "4CD47A19C4EC6CB65564", "B49C62012C786C36D5F0",
                        "C61ED88796244CD2F19C", "ADA75B06253A32E897B2", "401C0A29381A02E483AE", "48AC0625C0371FE580AF"
                    };
                    string[] strArray2 = new string[] { 
                        "7246A0D502A2EA7C21CE", "0707C5B49FBEB67E7158", "A11B776449E7D3B19C7F", "D70D99B65F36CE7899BE", "DF03EBB6CBDA1288B36A", "8606A8536E077DC9E68F", "174FE1F0C39D6D7DE8DB", "8373DDC83BE60688B34E", "79F95B66110707C5B49F", "C6068CB15E513B2714F9", "0777C5E0B79383EDD84B", "2ECE701BD66753311CFF", "6CAC2C3DEA5ECE80A9D6", "01A9E1CCAFBE4EE00936", "F6863CE18E0B93C1ACA3", "F3234DB8AB7793412C0F",
                        "7DBD8B564D8373DDC83B", "6A6C08DB02D9D9BB4671", "F2CECCF10A7A8AF01946", "A7D3715C3FD6B6B8637E"
                    };
                    int index = new Random().Next(20);
                    if (this.tinyPlusCtrl_0.GetTPlusQuery(strArray[index]) == strArray2[index])
                    {
                        Application.Exit();
                        return;
                    }
                    str3 = this.tinyPlusCtrl_0.GetTPlusData(EnumTPlusData.TPLUS_SERIALNUMBER).ToString().Replace("-", string.Empty).Trim();
                }
                catch (Exception)
                {
                    Application.Exit();
                    return;
                }
                try
                {
                    string str4 = "dg(*--0./)@#fgs|!,<>?Zdt%%^gsd _sadfg" + str3.Replace("-", string.Empty).Trim();
                    string str5 = this.method_1(str4);
                    str = string.Join<char>("", str5.ToCharArray().Where<char>(new Func<char, bool>(char.IsDigit)));
                    if (str.Length > 12)
                    {
                        str = str.Substring(0, 12);
                    }
                }
                catch
                {
                    MessageBox.Show("خطا در تولید کد");
                }
                if (str2 != str)
                {
                    this.btnsw_sbt.Enabled = true;
                    this.btnsw_rpr.Enabled = true;
                    this.btnsw_tah.Enabled = true;
                    this.btnsw_auto.Enabled = true;
                    this.txt_number.Enabled = true;
                    this.txt_username.Enabled = true;
                    this.txt_password.Enabled = true;
                    this.txt_webadd.Enabled = true;
                    this.txt_etebar.Enabled = true;
                    this.btn_etebar.Enabled = true;
                    this.sbt_number.Enabled = true;
                    this.txt_emza.Enabled = true;
                    this.rdb_ghasedak.Enabled = true;
                    this.rdb_pars.Enabled = true;
                }
                else
                {
                    this.btnsw_active.Value = false;
                    if (new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Smsactivetion").ToString() != str)
                    {
                        this.btnsw_active.Value = true;
                        this.btnsw_sbt.Enabled = true;
                        this.btnsw_rpr.Enabled = true;
                        this.btnsw_tah.Enabled = true;
                        this.btnsw_auto.Enabled = true;
                        this.txt_number.Enabled = true;
                        this.txt_username.Enabled = true;
                        this.txt_password.Enabled = true;
                        this.txt_webadd.Enabled = true;
                        this.txt_etebar.Enabled = true;
                        this.btn_etebar.Enabled = true;
                        this.sbt_number.Enabled = true;
                        this.txt_emza.Enabled = true;
                        this.rdb_ghasedak.Enabled = true;
                        this.rdb_pars.Enabled = true;
                    }
                    else
                    {
                        this.btnsw_active.Value = false;
                    }
                }
            }
            else
            {
                this.btnsw_sbt.Enabled = false;
                this.btnsw_rpr.Enabled = false;
                this.btnsw_tah.Enabled = false;
                this.btnsw_auto.Enabled = false;
                this.btnsw_sbt.Value = false;
                this.btnsw_rpr.Value = false;
                this.btnsw_tah.Value = false;
                this.btnsw_auto.Value = false;
                this.txt_number.Enabled = false;
                this.txt_username.Enabled = false;
                this.txt_password.Enabled = false;
                this.txt_webadd.Enabled = false;
                this.txt_etebar.Enabled = false;
                this.btn_etebar.Enabled = false;
                this.sbt_number.Enabled = false;
                this.txt_emza.Enabled = false;
                this.rdb_ghasedak.Enabled = false;
                this.rdb_pars.Enabled = false;
            }
        }

        private void btnsw_rpr_ValueChanged(object sender, EventArgs e)
        {
            if (this.btnsw_rpr.Value)
            {
                this.cmb_rprtext.SelectedIndex = 0;
                this.cmb_rprtext.Enabled = true;
            }
            else
            {
                this.cmb_rprtext.Text = "";
                this.cmb_rprtext.Enabled = false;
            }
        }

        private void btnsw_sbt_ValueChanged(object sender, EventArgs e)
        {
            if (this.btnsw_sbt.Value)
            {
                this.cmb_sbttext.SelectedIndex = 0;
                this.cmb_sbttext.Enabled = true;
            }
            else
            {
                this.cmb_sbttext.Text = "";
                this.cmb_sbttext.Enabled = false;
            }
        }

        private void cmb_rprtext_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_rprtext.SelectedIndex == 0)
            {
                this.txt_rprtext.Text = "دستگاه شما با کد سفارش {کد سفارش} تعمیر شد.\r\nهزینه تعمیر: {هزینه تعمیر}\r\nتعمیرگاه تخصصی {نام تعمیرگاه}";
                this.txt_rprtext.Enabled = false;
            }
            else
            {
                if (this.string_11 != "دستگاه شما با کد سفارش {کد سفارش} تعمیر شد.\r\nهزینه تعمیر: {هزینه تعمیر}\r\nتعمیرگاه تخصصی {نام تعمیرگاه}")
                {
                    if (this.string_11 == "")
                    {
                        this.txt_rprtext.Text = "دستگاه شما با کد سفارش {کد سفارش} تعمیر شد.\r\nهزینه تعمیر: {هزینه تعمیر}\r\nتعمیرگاه تخصصی {نام تعمیرگاه}";
                    }
                    else
                    {
                        this.txt_rprtext.Text = this.string_11;
                    }
                }
                else
                {
                    this.txt_rprtext.Text = "دستگاه شما با کد سفارش {کد سفارش} تعمیر شد.\r\nهزینه تعمیر: {هزینه تعمیر}\r\nتعمیرگاه تخصصی {نام تعمیرگاه}";
                }
                this.txt_rprtext.Enabled = true;
            }
        }

        private void cmb_sbttext_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_sbttext.SelectedIndex == 0)
            {
                this.txt_sbttext.Text = "به {نام تعمیرگاه} خوش آمدید.\r\nکد سفارش تعمیر دستگاه شما: {کد سفارش}";
                this.txt_sbttext.Enabled = false;
            }
            else
            {
                if (this.string_10 != "به {نام تعمیرگاه} خوش آمدید.\r\nکد سفارش تعمیر دستگاه شما: {کد سفارش}")
                {
                    if (this.string_10 == "")
                    {
                        this.txt_sbttext.Text = "به {نام تعمیرگاه} خوش آمدید.\r\nکد سفارش تعمیر دستگاه شما: {کد سفارش}";
                    }
                    else
                    {
                        this.txt_sbttext.Text = this.string_10;
                    }
                }
                else
                {
                    this.txt_sbttext.Text = "به {نام تعمیرگاه} خوش آمدید.\r\nکد سفارش تعمیر دستگاه شما: {کد سفارش}";
                }
                this.txt_sbttext.Enabled = true;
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

        private void InitializeComponent()
        {
            this.folderBrowserDialog_0 = new FolderBrowserDialog();
            this.openFileDialog_0 = new OpenFileDialog();
            this.label1 = new Label();
            this.groupBox2 = new GroupBox();
            this.txt_emza = new TextBox();
            this.label3 = new Label();
            this.groupBox3 = new GroupBox();
            this.rdb_pars = new RadioButton();
            this.rdb_ghasedak = new RadioButton();
            this.btn_smstest = new Button();
            this.sbt_number = new Button();
            this.txt_webadd = new TextBox();
            this.label12 = new Label();
            this.label2 = new Label();
            this.txt_number = new ComboBox();
            this.txt_sign = new TextBox();
            this.label4 = new Label();
            this.txt_username = new TextBox();
            this.btn_etebar = new RadButton();
            this.label10 = new Label();
            this.label5 = new Label();
            this.txt_password = new TextBox();
            this.txt_etebar = new Label();
            this.label9 = new Label();
            this.grpbox_Accessories = new GroupBox();
            this.cmb_rprtext = new ComboBox();
            this.cmb_sbttext = new ComboBox();
            this.txt_rprtext = new TextBox();
            this.txt_sbttext = new TextBox();
            this.btnsw_active = new SwitchButton();
            this.btnsw_sbt = new SwitchButton();
            this.btnsw_rpr = new SwitchButton();
            this.btnsw_tah = new SwitchButton();
            this.btnsw_auto = new SwitchButton();
            this.label8 = new Label();
            this.btn_Sbt = new RadButton();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.btn_etebar.BeginInit();
            this.grpbox_Accessories.SuspendLayout();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x1bd, 0x65);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.Yes;
            this.label1.Size = new Size(0x55, 0x15);
            this.label1.TabIndex = 0x15;
            this.label1.Text = "شماره فرستنده:";
            this.groupBox2.Controls.Add(this.txt_emza);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.groupBox3);
            this.groupBox2.Controls.Add(this.btn_smstest);
            this.groupBox2.Controls.Add(this.sbt_number);
            this.groupBox2.Controls.Add(this.txt_webadd);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txt_number);
            this.groupBox2.Controls.Add(this.txt_sign);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_username);
            this.groupBox2.Controls.Add(this.btn_etebar);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txt_password);
            this.groupBox2.Controls.Add(this.txt_etebar);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.ForeColor = Color.Black;
            this.groupBox2.Location = new Point(8, 0xee);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x232, 0xad);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.txt_emza.Enabled = false;
            this.txt_emza.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_emza.Location = new Point(12, 0x43);
            this.txt_emza.Name = "txt_emza";
            this.txt_emza.RightToLeft = RightToLeft.No;
            this.txt_emza.Size = new Size(0x1ac, 0x18);
            this.txt_emza.TabIndex = 0x3a;
            this.label3.AutoSize = true;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x1be, 30);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x6d, 0x15);
            this.label3.TabIndex = 0x39;
            this.label3.Text = "انتخاب وب سرویس:";
            this.groupBox3.BackColor = SystemColors.Control;
            this.groupBox3.Controls.Add(this.rdb_pars);
            this.groupBox3.Controls.Add(this.rdb_ghasedak);
            this.groupBox3.Location = new Point(12, 13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x1ac, 0x2d);
            this.groupBox3.TabIndex = 0x38;
            this.groupBox3.TabStop = false;
            this.rdb_pars.AutoSize = true;
            this.rdb_pars.Checked = true;
            this.rdb_pars.Enabled = false;
            this.rdb_pars.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_pars.ForeColor = Color.Black;
            this.rdb_pars.Location = new Point(0x14b, 15);
            this.rdb_pars.Name = "rdb_pars";
            this.rdb_pars.Size = new Size(0x55, 0x19);
            this.rdb_pars.TabIndex = 10;
            this.rdb_pars.TabStop = true;
            this.rdb_pars.Text = "پارس گرین";
            this.rdb_pars.UseVisualStyleBackColor = true;
            this.rdb_pars.CheckedChanged += new EventHandler(this.rdb_pars_CheckedChanged);
            this.rdb_ghasedak.AutoSize = true;
            this.rdb_ghasedak.Enabled = false;
            this.rdb_ghasedak.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_ghasedak.ForeColor = Color.Black;
            this.rdb_ghasedak.Location = new Point(230, 15);
            this.rdb_ghasedak.Name = "rdb_ghasedak";
            this.rdb_ghasedak.Size = new Size(0x40, 0x19);
            this.rdb_ghasedak.TabIndex = 11;
            this.rdb_ghasedak.TabStop = true;
            this.rdb_ghasedak.Text = "قاصدک";
            this.rdb_ghasedak.UseVisualStyleBackColor = true;
            this.rdb_ghasedak.CheckedChanged += new EventHandler(this.rdb_ghasedak_CheckedChanged);
            this.btn_smstest.Enabled = false;
            this.btn_smstest.Location = new Point(12, 0xae);
            this.btn_smstest.Name = "btn_smstest";
            this.btn_smstest.Size = new Size(0x215, 30);
            this.btn_smstest.TabIndex = 0x2e;
            this.btn_smstest.Text = "تست برقراری اتصال با وب سرویس";
            this.btn_smstest.UseVisualStyleBackColor = true;
            this.btn_smstest.Click += new EventHandler(this.btn_smstest_Click);
            this.sbt_number.Enabled = false;
            this.sbt_number.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.sbt_number.Location = new Point(12, 0x63);
            this.sbt_number.Name = "sbt_number";
            this.sbt_number.Size = new Size(0x55, 0x1c);
            this.sbt_number.TabIndex = 0x2f;
            this.sbt_number.Text = "ثبت شماره";
            this.sbt_number.UseVisualStyleBackColor = true;
            this.sbt_number.Click += new EventHandler(this.sbt_number_Click);
            this.txt_webadd.Enabled = false;
            this.txt_webadd.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_webadd.Location = new Point(12, 0x88);
            this.txt_webadd.Name = "txt_webadd";
            this.txt_webadd.RightToLeft = RightToLeft.No;
            this.txt_webadd.Size = new Size(0x1ac, 0x18);
            this.txt_webadd.TabIndex = 5;
            this.txt_webadd.Text = "http://parsasms.com/webservice/v2.asmx";
            this.txt_webadd.Enter += new EventHandler(this.txt_password_Enter);
            this.label12.AutoSize = true;
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x1be, 0x88);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x67, 0x15);
            this.label12.TabIndex = 0x2d;
            this.label12.Text = "آدرس وب سرویس:";
            this.label2.AutoSize = true;
            this.label2.Enabled = false;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x287, 0xb0);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x4c, 0x15);
            this.label2.TabIndex = 0x16;
            this.label2.Text = "امضا دیجیتال:";
            this.label2.Visible = false;
            this.txt_number.DropDownStyle = ComboBoxStyle.DropDownList;
            this.txt_number.Enabled = false;
            this.txt_number.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_number.FormattingEnabled = true;
            this.txt_number.ItemHeight = 0x10;
            this.txt_number.Location = new Point(0x67, 0x65);
            this.txt_number.Name = "txt_number";
            this.txt_number.RightToLeft = RightToLeft.No;
            this.txt_number.Size = new Size(0x151, 0x18);
            this.txt_number.TabIndex = 9;
            this.txt_sign.Enabled = false;
            this.txt_sign.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_sign.Location = new Point(0x13c, 0xae);
            this.txt_sign.Name = "txt_sign";
            this.txt_sign.RightToLeft = RightToLeft.No;
            this.txt_sign.Size = new Size(0x145, 0x18);
            this.txt_sign.TabIndex = 8;
            this.txt_sign.Visible = false;
            this.txt_sign.Enter += new EventHandler(this.txt_password_Enter);
            this.label4.AutoSize = true;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x14f, 0xc5);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x61, 0x15);
            this.label4.TabIndex = 0x1f;
            this.label4.Text = "مبلغ اعتبار حساب:";
            this.label4.Visible = false;
            this.txt_username.Enabled = false;
            this.txt_username.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_username.Location = new Point(0xf8, 0x43);
            this.txt_username.Name = "txt_username";
            this.txt_username.RightToLeft = RightToLeft.No;
            this.txt_username.Size = new Size(0xc0, 0x18);
            this.txt_username.TabIndex = 6;
            this.txt_username.Enter += new EventHandler(this.txt_password_Enter);
            this.btn_etebar.Cursor = Cursors.Hand;
            this.btn_etebar.Enabled = false;
            this.btn_etebar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_etebar.Location = new Point(12, 0xb3);
            this.btn_etebar.Name = "btn_etebar";
            this.btn_etebar.Size = new Size(0x10c, 30);
            this.btn_etebar.TabIndex = 11;
            this.btn_etebar.Text = "چک کردن اعتبار";
            this.btn_etebar.Click += new EventHandler(this.btn_etebar_Click);
            this.label10.AutoSize = true;
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x1be, 0x44);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x40, 0x15);
            this.label10.TabIndex = 0x2b;
            this.label10.Text = "نام کاربری:";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x74, 0xc3);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x22, 0x15);
            this.label5.TabIndex = 0x21;
            this.label5.Text = "ریال";
            this.label5.Visible = false;
            this.txt_password.Enabled = false;
            this.txt_password.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_password.Location = new Point(12, 0x43);
            this.txt_password.Name = "txt_password";
            this.txt_password.PasswordChar = '*';
            this.txt_password.RightToLeft = RightToLeft.No;
            this.txt_password.Size = new Size(0xad, 0x18);
            this.txt_password.TabIndex = 7;
            this.txt_password.Enter += new EventHandler(this.txt_password_Enter);
            this.txt_etebar.BorderStyle = BorderStyle.Fixed3D;
            this.txt_etebar.Enabled = false;
            this.txt_etebar.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_etebar.ForeColor = Color.Red;
            this.txt_etebar.Location = new Point(0x9a, 0xc3);
            this.txt_etebar.Name = "txt_etebar";
            this.txt_etebar.RightToLeft = RightToLeft.No;
            this.txt_etebar.Size = new Size(0xaf, 0x1a);
            this.txt_etebar.TabIndex = 40;
            this.txt_etebar.Visible = false;
            this.txt_etebar.TextChanged += new EventHandler(this.txt_etebar_TextChanged);
            this.label9.AutoSize = true;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0xbd, 0x43);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x35, 0x15);
            this.label9.TabIndex = 0x29;
            this.label9.Text = "رمز عبور:";
            this.grpbox_Accessories.Controls.Add(this.cmb_rprtext);
            this.grpbox_Accessories.Controls.Add(this.cmb_sbttext);
            this.grpbox_Accessories.Controls.Add(this.txt_rprtext);
            this.grpbox_Accessories.Controls.Add(this.txt_sbttext);
            this.grpbox_Accessories.Controls.Add(this.btnsw_active);
            this.grpbox_Accessories.Controls.Add(this.btnsw_sbt);
            this.grpbox_Accessories.Controls.Add(this.btnsw_rpr);
            this.grpbox_Accessories.Controls.Add(this.btnsw_tah);
            this.grpbox_Accessories.Controls.Add(this.btnsw_auto);
            this.grpbox_Accessories.Controls.Add(this.label8);
            this.grpbox_Accessories.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Accessories.ForeColor = Color.Black;
            this.grpbox_Accessories.Location = new Point(8, 9);
            this.grpbox_Accessories.Name = "grpbox_Accessories";
            this.grpbox_Accessories.Size = new Size(0x232, 0xdf);
            this.grpbox_Accessories.TabIndex = 14;
            this.grpbox_Accessories.TabStop = false;
            this.cmb_rprtext.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_rprtext.Enabled = false;
            this.cmb_rprtext.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.cmb_rprtext.FormattingEnabled = true;
            this.cmb_rprtext.ItemHeight = 20;
            this.cmb_rprtext.Items.AddRange(new object[] { "متن پیش فرض", "متن دلخواه" });
            this.cmb_rprtext.Location = new Point(6, 0x63);
            this.cmb_rprtext.Name = "cmb_rprtext";
            this.cmb_rprtext.RightToLeft = RightToLeft.Yes;
            this.cmb_rprtext.Size = new Size(0x108, 0x1c);
            this.cmb_rprtext.TabIndex = 0x37;
            this.cmb_rprtext.SelectedIndexChanged += new EventHandler(this.cmb_rprtext_SelectedIndexChanged);
            this.cmb_sbttext.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_sbttext.Enabled = false;
            this.cmb_sbttext.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.cmb_sbttext.FormattingEnabled = true;
            this.cmb_sbttext.ItemHeight = 20;
            this.cmb_sbttext.Items.AddRange(new object[] { "متن پیش فرض", "متن دلخواه" });
            this.cmb_sbttext.Location = new Point(0x11c, 0x63);
            this.cmb_sbttext.Name = "cmb_sbttext";
            this.cmb_sbttext.RightToLeft = RightToLeft.Yes;
            this.cmb_sbttext.Size = new Size(0x105, 0x1c);
            this.cmb_sbttext.TabIndex = 0x36;
            this.cmb_sbttext.SelectedIndexChanged += new EventHandler(this.cmb_sbttext_SelectedIndexChanged);
            this.txt_rprtext.Enabled = false;
            this.txt_rprtext.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_rprtext.Location = new Point(6, 0x85);
            this.txt_rprtext.Multiline = true;
            this.txt_rprtext.Name = "txt_rprtext";
            this.txt_rprtext.RightToLeft = RightToLeft.Yes;
            this.txt_rprtext.Size = new Size(0x108, 0x4f);
            this.txt_rprtext.TabIndex = 0x35;
            this.txt_rprtext.Text = "دستگاه شما با کد سفارش {کد سفارش} تعمیر شد.\r\nهزینه تعمیر: {هزینه تعمیر}\r\nتعمیرگاه تخصصی {نام تعمیرگاه}";
            this.txt_sbttext.Enabled = false;
            this.txt_sbttext.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_sbttext.Location = new Point(0x11c, 0x84);
            this.txt_sbttext.Multiline = true;
            this.txt_sbttext.Name = "txt_sbttext";
            this.txt_sbttext.RightToLeft = RightToLeft.Yes;
            this.txt_sbttext.Size = new Size(0x105, 80);
            this.txt_sbttext.TabIndex = 0x2f;
            this.txt_sbttext.Text = "به {نام تعمیرگاه} خوش آمدید.\r\nکد سفارش تعمیر دستگاه شما: {کد سفارش}";
            this.btnsw_active.BackgroundStyle.CornerType = eCornerType.Square;
            this.btnsw_active.Cursor = Cursors.Hand;
            this.btnsw_active.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btnsw_active.Location = new Point(0x11c, 0x1b);
            this.btnsw_active.Name = "btnsw_active";
            this.btnsw_active.OffText = "وب سرویس غیرفعال است";
            this.btnsw_active.OffTextColor = Color.Red;
            this.btnsw_active.OnBackColor = Color.FromArgb(0x99, 0xff, 0xcc);
            this.btnsw_active.OnText = "وب سرویس فعال است";
            this.btnsw_active.OnTextColor = Color.Navy;
            this.btnsw_active.Size = new Size(0x105, 30);
            this.btnsw_active.Style = eDotNetBarStyle.StyleManagerControlled;
            this.btnsw_active.SwitchFont = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btnsw_active.TabIndex = 1;
            this.btnsw_active.Tag = "";
            this.btnsw_active.ValueChanged += new EventHandler(this.btnsw_active_ValueChanged);
            this.btnsw_sbt.BackgroundStyle.CornerType = eCornerType.Square;
            this.btnsw_sbt.Cursor = Cursors.Hand;
            this.btnsw_sbt.Enabled = false;
            this.btnsw_sbt.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btnsw_sbt.Location = new Point(0x11c, 0x3f);
            this.btnsw_sbt.Name = "btnsw_sbt";
            this.btnsw_sbt.OffText = "ارسال پیامک ثبت سفارش غیرفعال است";
            this.btnsw_sbt.OffTextColor = Color.Red;
            this.btnsw_sbt.OnBackColor = Color.FromArgb(0x99, 0xff, 0xcc);
            this.btnsw_sbt.OnText = "ارسال پیامک ثبت سفارش فعال است";
            this.btnsw_sbt.OnTextColor = Color.Navy;
            this.btnsw_sbt.Size = new Size(0x105, 30);
            this.btnsw_sbt.Style = eDotNetBarStyle.StyleManagerControlled;
            this.btnsw_sbt.SwitchFont = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btnsw_sbt.TabIndex = 2;
            this.btnsw_sbt.ValueChanged += new EventHandler(this.btnsw_sbt_ValueChanged);
            this.btnsw_rpr.BackgroundStyle.CornerType = eCornerType.Square;
            this.btnsw_rpr.Cursor = Cursors.Hand;
            this.btnsw_rpr.Enabled = false;
            this.btnsw_rpr.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btnsw_rpr.Location = new Point(6, 0x3f);
            this.btnsw_rpr.Name = "btnsw_rpr";
            this.btnsw_rpr.OffText = "ارسال پیامک ثبت تعمیر دستگاه غیرفعال است";
            this.btnsw_rpr.OffTextColor = Color.Red;
            this.btnsw_rpr.OnBackColor = Color.FromArgb(0x99, 0xff, 0xcc);
            this.btnsw_rpr.OnText = "ارسال پیامک ثبت تعمیر دستگاه فعال است";
            this.btnsw_rpr.OnTextColor = Color.Navy;
            this.btnsw_rpr.Size = new Size(0x107, 30);
            this.btnsw_rpr.Style = eDotNetBarStyle.StyleManagerControlled;
            this.btnsw_rpr.SwitchFont = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btnsw_rpr.TabIndex = 3;
            this.btnsw_rpr.ValueChanged += new EventHandler(this.btnsw_rpr_ValueChanged);
            this.btnsw_tah.BackgroundStyle.CornerType = eCornerType.Square;
            this.btnsw_tah.Enabled = false;
            this.btnsw_tah.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btnsw_tah.Location = new Point(12, 0x101);
            this.btnsw_tah.Name = "btnsw_tah";
            this.btnsw_tah.Size = new Size(0x42, 0x16);
            this.btnsw_tah.Style = eDotNetBarStyle.StyleManagerControlled;
            this.btnsw_tah.TabIndex = 0x24;
            this.btnsw_tah.TabStop = false;
            this.btnsw_tah.Visible = false;
            this.btnsw_auto.BackgroundStyle.CornerType = eCornerType.Square;
            this.btnsw_auto.Cursor = Cursors.Hand;
            this.btnsw_auto.Enabled = false;
            this.btnsw_auto.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btnsw_auto.Location = new Point(6, 0x1b);
            this.btnsw_auto.Name = "btnsw_auto";
            this.btnsw_auto.OffText = "پاسخگوی خودکار غیرفعال است";
            this.btnsw_auto.OffTextColor = Color.Red;
            this.btnsw_auto.OnBackColor = Color.FromArgb(0x99, 0xff, 0xcc);
            this.btnsw_auto.OnText = "پاسخگوی خودکار فعال است";
            this.btnsw_auto.OnTextColor = Color.Navy;
            this.btnsw_auto.Size = new Size(0x107, 30);
            this.btnsw_auto.Style = eDotNetBarStyle.StyleManagerControlled;
            this.btnsw_auto.SwitchFont = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btnsw_auto.TabIndex = 4;
            this.label8.AutoSize = true;
            this.label8.Font = new Font("B Mitra", 9.8f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(80, 0x101);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0xb0, 0x15);
            this.label8.TabIndex = 0x27;
            this.label8.Text = "ارسال پیامک بعد از تحویل دستگاه:";
            this.label8.Visible = false;
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0xec, 0x1a1);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x68, 30);
            this.btn_Sbt.TabIndex = 12;
            this.btn_Sbt.Text = "خروج";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x23d, 0x1c4);
            base.ControlBox = false;
            base.Controls.Add(this.grpbox_Accessories);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Sbt);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "SMSpanel";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیمات وب سرویس";
            base.Load += new EventHandler(this.SMSpanel_Load);
            base.KeyDown += new KeyEventHandler(this.SMSpanel_KeyDown);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_etebar.EndInit();
            this.grpbox_Accessories.ResumeLayout(false);
            this.grpbox_Accessories.PerformLayout();
            this.btn_Sbt.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            base.Close();
        }

        private string method_1(string string_14)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_14);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void rdb_ghasedak_CheckedChanged(object sender, EventArgs e)
        {
            this.label10.Text = "نام کاربری:";
            this.txt_emza.Visible = false;
            this.label9.Visible = true;
            this.txt_password.Visible = true;
            this.txt_username.Visible = true;
            this.txt_webadd.Visible = true;
            this.label12.Visible = true;
        }

        private void rdb_pars_CheckedChanged(object sender, EventArgs e)
        {
            this.label10.Text = "امضا دیجیتال:";
            this.txt_emza.Visible = true;
            this.label9.Visible = false;
            this.txt_password.Visible = false;
            this.txt_username.Visible = false;
            this.txt_webadd.Visible = false;
            this.label12.Visible = false;
        }

        private void sbt_number_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_5 = "0";
                new Frm_sbtsmsnumber().ShowDialog();
                if (Class1.string_5 != "1")
                {
                    this.string_5 = this.class2_0.method_5("SELECT Text5 FROM ZTabel1 where ID = 1");
                    this.string_6 = this.class2_0.method_5("SELECT Text6 FROM ZTabel1 where ID = 1");
                    this.string_7 = this.class2_0.method_5("SELECT Text7 FROM ZTabel1 where ID = 1");
                    this.string_8 = this.class2_0.method_5("SELECT Text8 FROM ZTabel1 where ID = 1");
                    this.string_9 = this.class2_0.method_5("SELECT Text9 FROM ZTabel1 where ID = 1");
                    this.txt_number.Items.Clear();
                    this.txt_number.Items.AddRange(new string[] { this.string_5, this.string_6, this.string_7, this.string_8, this.string_9 });
                    Class1.string_5 = "0";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیرمنتظره0303652578");
            }
        }

        private void SMSpanel_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                string str = "save";
                if (this.string_0 != this.txt_number.Text)
                {
                    str = str + "1";
                }
                if (this.string_2 != this.txt_username.Text)
                {
                    str = str + "1";
                }
                if (this.string_2 != this.txt_emza.Text)
                {
                    str = str + "1";
                }
                if (this.string_3 != this.txt_password.Text)
                {
                    str = str + "1";
                }
                if (this.string_4 != this.txt_sign.Text)
                {
                    str = str + "1";
                }
                if (this.string_1 != this.txt_webadd.Text)
                {
                    str = str + "1";
                }
                if (this.bool_0 != this.btnsw_active.Value)
                {
                    str = str + "1";
                }
                if (this.bool_1 != this.btnsw_sbt.Value)
                {
                    str = str + "1";
                }
                if (this.bool_2 != this.btnsw_rpr.Value)
                {
                    str = str + "1";
                }
                if (this.bool_3 != this.btnsw_tah.Value)
                {
                    str = str + "1";
                }
                if (this.bool_4 != this.btnsw_auto.Value)
                {
                    str = str + "1";
                }
                if (this.string_10 != this.txt_sbttext.Text)
                {
                    str = str + "1";
                }
                if (this.string_11 != this.txt_rprtext.Text)
                {
                    str = str + "1";
                }
                if (this.string_12 != this.cmb_sbttext.Text)
                {
                    str = str + "1";
                }
                if (this.string_13 != this.cmb_rprtext.Text)
                {
                    str = str + "1";
                }
                if (str.Contains("1"))
                {
                    if (MessageBox.Show("آیا تغییرات ذخیره شود؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign) != DialogResult.Yes)
                    {
                        base.Close();
                    }
                    else if (this.btnsw_active.Value && (((this.txt_number.Text == "") | (this.txt_password.Text == "")) | (this.txt_webadd.Text == "")))
                    {
                        MessageBox.Show("لطفا قسمت های آدرس وب سرویس،شماره فرستنده ، نام کاربری و رمز عبور را کامل نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        try
                        {
                            int num = 0;
                            int num2 = 0;
                            int num3 = 0;
                            int num4 = 0;
                            int num5 = 0;
                            if (this.btnsw_active.Value)
                            {
                                num = 1;
                            }
                            if (this.btnsw_auto.Value)
                            {
                                num5 = 1;
                            }
                            if (this.btnsw_sbt.Value)
                            {
                                num2 = 1;
                            }
                            if (this.btnsw_rpr.Value)
                            {
                                num3 = 1;
                            }
                            if (this.btnsw_tah.Value)
                            {
                                num4 = 1;
                            }
                            if (this.rdb_pars.Checked)
                            {
                                this.txt_username.Text = this.txt_emza.Text;
                            }
                            new Class13.Class14().method_0(string.Concat(new object[] { 
                                "update ZTabel1 set Text1= N'", this.txt_number.Text, "',Text2= N'", this.txt_username.Text, "',Text3= N'", this.txt_password.Text, "',Text4= N'", this.txt_sign.Text, "',Text10= N'", this.txt_webadd.Text, "',Tick1= N'", num, "',Tick2= N'", num2, "',Tick3= N'", num3,
                                "',Tick4= N'", num4, "',Tick5= N'", num5, "',Text11= N'", this.cmb_sbttext.Text, "',Text12= N'", this.cmb_rprtext.Text, "',Longtext1= N'", this.txt_sbttext.Text, "',Longtext2= N'", this.txt_rprtext.Text, "' WHERE ID= 1"
                            }));
                            MessageBox.Show("تغییرات با موفقیت ذخیره شد\r\nبرای اعمال تغییرات نرم افزار به صورت خودکار بسته و مجددا اجرا خواهد شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            Class1.string_6 = "1";
                            Application.Restart();
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطا");
                        }
                    }
                }
                else
                {
                    base.Close();
                }
            }
        }

        private void SMSpanel_Load(object sender, EventArgs e)
        {
            try
            {
                this.string_0 = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                this.string_2 = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                this.string_3 = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                this.string_4 = this.class2_0.method_5("SELECT Text4 FROM ZTabel1 where ID = 1");
                this.string_1 = this.class2_0.method_5("SELECT Text10 FROM ZTabel1 where ID = 1");
                this.string_5 = this.class2_0.method_5("SELECT Text5 FROM ZTabel1 where ID = 1");
                this.string_6 = this.class2_0.method_5("SELECT Text6 FROM ZTabel1 where ID = 1");
                this.string_7 = this.class2_0.method_5("SELECT Text7 FROM ZTabel1 where ID = 1");
                this.string_8 = this.class2_0.method_5("SELECT Text8 FROM ZTabel1 where ID = 1");
                this.string_9 = this.class2_0.method_5("SELECT Text9 FROM ZTabel1 where ID = 1");
                this.txt_number.Items.AddRange(new string[] { this.string_5, this.string_6, this.string_7, this.string_8, this.string_9 });
                this.bool_0 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                this.bool_1 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick2 FROM ZTabel1 where ID = 1"));
                this.bool_2 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick3 FROM ZTabel1 where ID = 1"));
                this.bool_3 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick4 FROM ZTabel1 where ID = 1"));
                this.bool_4 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick5 FROM ZTabel1 where ID = 1"));
                this.string_10 = this.class2_0.method_5("SELECT Longtext1 FROM ZTabel1 where ID = 1");
                this.string_11 = this.class2_0.method_5("SELECT Longtext2 FROM ZTabel1 where ID = 1");
                this.string_12 = this.class2_0.method_5("SELECT Text11 FROM ZTabel1 where ID = 1");
                this.string_13 = this.class2_0.method_5("SELECT Text12 FROM ZTabel1 where ID = 1");
                if (this.bool_0)
                {
                    this.btnsw_active.Value = true;
                    this.btnsw_auto.Value = true;
                    this.btnsw_sbt.Enabled = true;
                    this.btnsw_rpr.Enabled = true;
                    this.btnsw_tah.Enabled = true;
                    if (this.rdb_ghasedak.Checked)
                    {
                        this.label10.Text = "نام کاربری:";
                        this.txt_emza.Visible = false;
                        this.label9.Visible = true;
                        this.txt_password.Visible = true;
                        this.txt_username.Visible = true;
                        this.txt_webadd.Visible = true;
                        this.label12.Visible = true;
                    }
                    else
                    {
                        this.label10.Text = "امضا دیجیتال:";
                        this.txt_emza.Visible = true;
                        this.label9.Visible = false;
                        this.txt_password.Visible = false;
                        this.txt_username.Visible = false;
                        this.txt_webadd.Visible = false;
                        this.label12.Visible = false;
                    }
                    if (this.bool_1)
                    {
                        this.btnsw_sbt.Value = true;
                    }
                    else
                    {
                        this.btnsw_sbt.Value = false;
                    }
                    if (this.bool_2)
                    {
                        this.btnsw_rpr.Value = true;
                    }
                    else
                    {
                        this.btnsw_rpr.Value = false;
                    }
                    if (this.bool_3)
                    {
                        this.btnsw_tah.Value = true;
                    }
                    else
                    {
                        this.btnsw_tah.Value = false;
                    }
                    if (this.bool_4)
                    {
                        this.btnsw_auto.Value = true;
                    }
                    else
                    {
                        this.btnsw_auto.Value = false;
                    }
                }
                else
                {
                    this.btnsw_active.Value = false;
                    this.btnsw_sbt.Enabled = false;
                    this.btnsw_rpr.Enabled = false;
                    this.btnsw_tah.Enabled = false;
                }
                this.txt_number.Text = this.string_0;
                this.txt_username.Text = this.string_2;
                this.txt_emza.Text = this.string_2;
                this.txt_password.Text = this.string_3;
                this.txt_sign.Text = this.string_4;
                this.txt_sbttext.Text = this.string_10;
                this.txt_rprtext.Text = this.string_11;
                this.cmb_sbttext.Text = this.string_12;
                this.cmb_rprtext.Text = this.string_13;
                if (this.string_1 != "")
                {
                    this.txt_webadd.Text = this.string_1;
                }
                if (this.string_3.Length > 2)
                {
                    if (this.string_3 == "parsgreensms")
                    {
                        this.rdb_pars.Checked = true;
                        this.label10.Text = "امضا دیجیتال:";
                        this.txt_emza.Visible = true;
                        this.label9.Visible = false;
                        this.txt_password.Visible = false;
                        this.txt_username.Visible = false;
                        this.txt_webadd.Visible = false;
                        this.label12.Visible = false;
                    }
                    else
                    {
                        this.rdb_ghasedak.Checked = true;
                        this.label10.Text = "نام کاربری:";
                        this.txt_emza.Visible = false;
                        this.label9.Visible = true;
                        this.txt_password.Visible = true;
                        this.txt_username.Visible = true;
                        this.txt_webadd.Visible = true;
                        this.label12.Visible = true;
                    }
                }
                else
                {
                    this.rdb_pars.Checked = true;
                    this.label10.Text = "امضا دیجیتال:";
                    this.txt_emza.Visible = true;
                    this.label9.Visible = false;
                    this.txt_password.Visible = false;
                    this.txt_username.Visible = false;
                    this.txt_webadd.Visible = false;
                    this.label12.Visible = false;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیرمنتظره019832454");
            }
        }

        private void txt_etebar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_etebar.Text.Contains("-") && (this.txt_etebar.Text != string.Empty))
                {
                    this.txt_etebar.Text = string.Format("{0:N0}", double.Parse(this.txt_etebar.Text.Replace(",", "")));
                }
            }
            catch
            {
            }
        }

        private void txt_password_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }
    }
}

