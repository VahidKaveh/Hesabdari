namespace TakHesab
{
    using AMS.Profile;
    using System;
    using System.ComponentModel;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TINYLib;

    public class BackupClose : Form
    {
        private Button button1;
        private Button button2;
        private Button button3;
        private FolderBrowserDialog folderBrowserDialog_0;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private int int_0;
        private Label label1;
        private Label label2;
        private OpenFileDialog openFileDialog_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private TextBox txt_Backupname;
        private TextBox txt_Backuppath;

        public BackupClose()
        {
            Class16.AhRyqQNzr6TmT();
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void BackupClose_Load(object sender, EventArgs e)
        {
            try
            {
                if (this.int_0 == 1)
                {
                    this.button3.Enabled = false;
                    this.button1.Text = "ایجاد پشتیبان + بروزرسانی نرم افزار";
                }
                string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Backup", "Backuppath").ToString();
                this.string_0 = str;
                this.txt_Backuppath.Text = this.string_0;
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
                this.string_2 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "-", str2, calendar.GetMonth(DateTime.Now), "-", str3, calendar.GetDayOfMonth(DateTime.Now) });
                string str4 = "Database" + this.string_2 + "_" + DateTime.Now.ToString("HHmmss") + ".bak";
                this.string_1 = this.string_0 + @"\" + str4;
                this.txt_Backupname.Text = str4;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                this.tinyPlusCtrl_0.FindFirstTPlus("82B3DCC8F31A1C226788B332EEA46775", "F45CA2416C044E34D3FEA8C2586B164252701F3AABA35904236A6218C7E28F17BD5807D648E8979850C40E2DC80D433BCAE9", "5EDAAC91F6CA08E89FC62ECE701BD66D13BB465B2D3D2FF4D52929CB96C16B890B42CDB6CEF8193EB3630D786B804EA0C9F6");
                if (this.tinyPlusCtrl_0.GetTPlusErrorCode().ToString() == "1")
                {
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
                        MessageBox.Show("قفل سخت افزاری متصل نیست", "اخطار11", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else if ((this.txt_Backuppath.Text == "") | (this.txt_Backupname.Text == ""))
                    {
                        MessageBox.Show("مسیر ذخیره سازی و یا نام فایل پشتیبان صحیح نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        this.button1.Text = "لطفا منتظر بمانید...";
                        this.button1.ForeColor = Color.Red;
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            this.Refresh();
                            SqlCommand command = new SqlCommand {
                                Connection = new SqlConnection(Class2.string_1)
                            };
                            command.Connection.Open();
                            string database = command.Connection.Database;
                            command.Connection.Close();
                            SqlConnection.ClearAllPools();
                            string str2 = "BACKUP DATABASE n_hesabdata TO DISK='" + this.string_1 + "'";
                            command.Connection = new SqlConnection(Class2.string_1);
                            command.Connection.Open();
                            command.CommandText = str2;
                            command.ExecuteNonQuery();
                            command.Connection.Close();
                            this.Refresh();
                            this.Cursor = Cursors.Arrow;
                            this.button1.Text = "ایجاد پشتیبان";
                            this.button1.ForeColor = Color.Black;
                            MessageBox.Show("فایل پشتیبان با موفقیت ایجاد شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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
                            string str7 = "ایجاد پشتیبان و خروج کاربر از نرم افزار";
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                            base.Close();
                        }
                        catch (Exception exception)
                        {
                            this.button1.Text = "ایجاد پشتیبان";
                            this.button1.ForeColor = Color.Black;
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception.Message + "خطا در پشتیبان گیری", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("قفل سخت افزاری متصل نیست", "اخطار12", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("قفل سخت افزاری متصل نیست", "اخطار13", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Class1.string_13 = "1";
            base.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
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
            string str5 = "خروج کاربر از نرم افزار";
            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
            base.Close();
            Class1.string_13 = "0";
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
            this.txt_Backuppath = new TextBox();
            this.button1 = new Button();
            this.folderBrowserDialog_0 = new FolderBrowserDialog();
            this.openFileDialog_0 = new OpenFileDialog();
            this.label1 = new Label();
            this.txt_Backupname = new TextBox();
            this.groupBox1 = new GroupBox();
            this.button3 = new Button();
            this.label2 = new Label();
            this.button2 = new Button();
            this.groupBox1.SuspendLayout();
            base.SuspendLayout();
            this.txt_Backuppath.Font = new Font("Tahoma", 8.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Backuppath.Location = new Point(6, 0x1b);
            this.txt_Backuppath.Name = "txt_Backuppath";
            this.txt_Backuppath.ReadOnly = true;
            this.txt_Backuppath.RightToLeft = RightToLeft.No;
            this.txt_Backuppath.Size = new Size(0x1a8, 0x16);
            this.txt_Backuppath.TabIndex = 0x12;
            this.txt_Backuppath.TabStop = false;
            this.button1.BackColor = Color.FromArgb(0xb6, 0xff, 220);
            this.button1.Cursor = Cursors.Hand;
            this.button1.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button1.Location = new Point(0xde, 0x5c);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0xd0, 0x20);
            this.button1.TabIndex = 1;
            this.button1.Text = "ایجاد پشتیبان";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x1b1, 0x40);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x5e, 20);
            this.label1.TabIndex = 0x15;
            this.label1.Text = "نام فایل پشتیبان:";
            this.label1.Click += new EventHandler(this.label1_Click);
            this.txt_Backupname.Font = new Font("Tahoma", 8.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_Backupname.Location = new Point(6, 0x40);
            this.txt_Backupname.Name = "txt_Backupname";
            this.txt_Backupname.ReadOnly = true;
            this.txt_Backupname.RightToLeft = RightToLeft.No;
            this.txt_Backupname.Size = new Size(0x1a8, 0x16);
            this.txt_Backupname.TabIndex = 0x16;
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.txt_Backuppath);
            this.groupBox1.Controls.Add(this.txt_Backupname);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(12, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(570, 0x84);
            this.groupBox1.TabIndex = 0x17;
            this.groupBox1.TabStop = false;
            this.button3.BackColor = Color.FromArgb(0xff, 0xde, 0xde);
            this.button3.Cursor = Cursors.Hand;
            this.button3.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button3.Location = new Point(0x72, 0x5c);
            this.button3.Name = "button3";
            this.button3.Size = new Size(0x67, 0x20);
            this.button3.TabIndex = 0x19;
            this.button3.Text = "خروج";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new EventHandler(this.button3_Click);
            this.label2.AutoSize = true;
            this.label2.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x1b1, 0x1a);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x85, 20);
            this.label2.TabIndex = 0x18;
            this.label2.Text = "محل ذخیره فایل پشتیبان:";
            this.button2.BackColor = Color.FromArgb(0xc3, 0xde, 0xf5);
            this.button2.Cursor = Cursors.Hand;
            this.button2.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.button2.Location = new Point(6, 0x5c);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x67, 0x20);
            this.button2.TabIndex = 0x17;
            this.button2.Text = "انصراف";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new EventHandler(this.button2_Click);
            base.AcceptButton = this.button1;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x254, 0x95);
            base.ControlBox = false;
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.Name = "BackupClose";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ایجاد پشتیبان + خروج";
            base.Load += new EventHandler(this.BackupClose_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            base.ResumeLayout(false);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog_0.ShowDialog() == DialogResult.OK)
            {
                this.string_0 = this.folderBrowserDialog_0.SelectedPath;
                this.txt_Backuppath.Text = this.string_0;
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
                this.string_2 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "-", str, calendar.GetMonth(DateTime.Now), "-", str2, calendar.GetDayOfMonth(DateTime.Now) });
                string str3 = "Database" + this.string_2 + "_" + DateTime.Now.ToString("HHmmss") + ".bak";
                this.string_1 = this.string_0 + @"\" + str3;
                this.txt_Backupname.Text = str3;
            }
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        public int updatecheck1
        {
            get
            {
                return this.int_0;
            }
            set
            {
                this.int_0 = value;
            }
        }
    }
}

