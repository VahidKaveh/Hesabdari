namespace TakHesab
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TINYLib;

    public class BackupRestore : Form
    {
        private Button Backup_Path;
        private Button button1;
        private Button button2;
        private FolderBrowserDialog folderBrowserDialog_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private Label label1;
        private LabelX labelX1;
        private OpenFileDialog openFileDialog_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private TextBox txt_Backupname;
        private TextBox txt_Backuppath;

        public BackupRestore()
        {
            Class16.AhRyqQNzr6TmT();
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void Backup_Path_Click(object sender, EventArgs e)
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

        private void BackupRestore_Load(object sender, EventArgs e)
        {
            try
            {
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
                        Application.Exit();
                    }
                    else if (this.txt_Backupname.Text == "")
                    {
                        MessageBox.Show("لطفا مسیر ذخیره سازی فایل پشتیبان را مشخص نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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
                            this.button1.Text = "ایجاد پشتیبان";
                            this.button1.ForeColor = Color.Black;
                            this.Cursor = Cursors.Arrow;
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
                            string str7 = "ایجاد پشتیبان";
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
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
                    Application.Exit();
                }
            }
            catch (Exception)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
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
                        Application.Exit();
                    }
                    else
                    {
                        this.openFileDialog_0.Filter = "BackupFile(*.bak)|*.bak";
                        if (this.openFileDialog_0.ShowDialog() == DialogResult.OK)
                        {
                            if (MessageBox.Show("آیا برای بازیابی اطلاعات توسط فایل انتخاب شده مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                            {
                                this.button2.Text = "لطفا منتظر بمانید...";
                                this.button2.ForeColor = Color.Red;
                                this.button2.BackColor = Color.MistyRose;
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
                                    string str2 = "ALTER DATABASE n_hesabdata SET OFFLINE WITH ROLLBACK IMMEDIATE use master  RESTORE DATABASE n_hesabdata FROM DISK='" + this.openFileDialog_0.FileName + "'WITH REPLACE ALTER DATABASE n_hesabdata SET ONLINE";
                                    command.Connection = new SqlConnection(Class2.string_1);
                                    command.Connection.Open();
                                    command.CommandText = str2;
                                    command.ExecuteNonQuery();
                                    command.Connection.Close();
                                    this.Refresh();
                                    this.button2.Text = "بازیابی پشتیبان";
                                    this.button2.ForeColor = Color.Black;
                                    this.Cursor = Cursors.Arrow;
                                    MessageBox.Show("پایگاه داده با موفقیت بازیابی شد.نرم افزار به صورت خودکار بسته و مجددا اجرا خواهد شد.", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    Class1.string_6 = "1";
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
                                    string str7 = "بازیابی پشتیبان";
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                                    Application.Restart();
                                }
                                catch (Exception exception)
                                {
                                    MessageBox.Show(exception.Message + "خطا در بازیابی", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    this.button2.Text = "بازیابی پشتیبان";
                                    this.button2.ForeColor = Color.Black;
                                    this.Cursor = Cursors.Arrow;
                                }
                            }
                            else
                            {
                                this.button2.Text = "بازیابی پشتیبان";
                                this.button2.ForeColor = Color.Black;
                                this.Cursor = Cursors.Arrow;
                                MessageBox.Show("بازیابی اطلاعات توسط شما کنسل شد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                        }
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
            catch (Exception)
            {
                Application.Exit();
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(BackupRestore));
            this.Backup_Path = new Button();
            this.txt_Backuppath = new TextBox();
            this.button1 = new Button();
            this.folderBrowserDialog_0 = new FolderBrowserDialog();
            this.button2 = new Button();
            this.openFileDialog_0 = new OpenFileDialog();
            this.label1 = new Label();
            this.txt_Backupname = new TextBox();
            this.groupBox1 = new GroupBox();
            this.groupBox2 = new GroupBox();
            this.labelX1 = new LabelX();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            base.SuspendLayout();
            this.Backup_Path.Cursor = Cursors.Hand;
            this.Backup_Path.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.Backup_Path.Location = new Point(0x253, 0x1b);
            this.Backup_Path.Name = "Backup_Path";
            this.Backup_Path.Size = new Size(0x5e, 30);
            this.Backup_Path.TabIndex = 0x11;
            this.Backup_Path.Text = "* انتخاب مسیر";
            this.Backup_Path.UseVisualStyleBackColor = true;
            this.Backup_Path.Click += new EventHandler(this.Backup_Path_Click);
            this.txt_Backuppath.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Backuppath.Location = new Point(6, 0x1b);
            this.txt_Backuppath.Name = "txt_Backuppath";
            this.txt_Backuppath.ReadOnly = true;
            this.txt_Backuppath.RightToLeft = RightToLeft.No;
            this.txt_Backuppath.Size = new Size(0x24a, 30);
            this.txt_Backuppath.TabIndex = 0x12;
            this.txt_Backuppath.TabStop = false;
            this.button1.BackColor = Color.FromArgb(0xc0, 0xff, 0xff);
            this.button1.Cursor = Cursors.Hand;
            this.button1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.button1.Location = new Point(0xe0, 0x63);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0xfd, 0x2d);
            this.button1.TabIndex = 0x13;
            this.button1.Text = "ایجاد پشتیبان";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.button2.BackColor = Color.FromArgb(0xff, 0xc0, 0xc0);
            this.button2.Cursor = Cursors.Hand;
            this.button2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.button2.Location = new Point(0xe0, 100);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0xfd, 0x2b);
            this.button2.TabIndex = 20;
            this.button2.Text = "بازیابی پشتیبان";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new EventHandler(this.button2_Click);
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x254, 0x44);
            this.label1.Name = "label1";
            this.label1.Size = new Size(80, 0x15);
            this.label1.TabIndex = 0x15;
            this.label1.Text = "نام فایل بکاپ:";
            this.txt_Backupname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Backupname.Location = new Point(6, 0x40);
            this.txt_Backupname.Name = "txt_Backupname";
            this.txt_Backupname.ReadOnly = true;
            this.txt_Backupname.RightToLeft = RightToLeft.No;
            this.txt_Backupname.Size = new Size(0x24a, 0x1c);
            this.txt_Backupname.TabIndex = 0x16;
            this.groupBox1.Controls.Add(this.txt_Backuppath);
            this.groupBox1.Controls.Add(this.txt_Backupname);
            this.groupBox1.Controls.Add(this.Backup_Path);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(12, 0x15);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2bd, 0x97);
            this.groupBox1.TabIndex = 0x17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "عملیات پشتیبان گیری:";
            this.groupBox2.Controls.Add(this.labelX1);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(13, 200);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x2bd, 0x97);
            this.groupBox2.TabIndex = 0x18;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "عملیات بازیابی فایل پشتیبان:";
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
            this.labelX1.Location = new Point(0x12, 0x1b);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x299, 0x43);
            this.labelX1.TabIndex = 0x19;
            this.labelX1.Text = manager.GetString("labelX1.Text");
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2d6, 0x167);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.Name = "BackupRestore";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "عملیات پشتیبان گیری و بازیابی پایگاه داده";
            base.Load += new EventHandler(this.BackupRestore_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            base.ResumeLayout(false);
        }
    }
}

