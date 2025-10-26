namespace TakHesab
{
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
    using PARSGREEN.API_MsgService;
    using PARSGREEN.API_SendSMS;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using TakHesab.Properties;
    using TakHesab.SMSService;
    using TINYLib;

    public class SMSAnswer : Form
    {
        private BackgroundWorker backgroundWorker_0;
        private Class3 class3_0;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private PictureBox pictureBox1;
        private string string_0;
        private string string_1;
        private string string_2;
        private SwitchButton switchButton1;
        private System.Windows.Forms.Timer timer_0;
        private System.Windows.Forms.Timer timer_1;
        private TinyPlusCtrl tinyPlusCtrl_0;

        public SMSAnswer()
        {
            Class16.AhRyqQNzr6TmT();
            this.class3_0 = new Class3();
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
        {
            if (!this.switchButton1.Value)
            {
                return;
            }
            if (this.string_2 == "parsgreensms")
            {
                try
                {
                    Dns.GetHostEntry("www.parsgreen.com");
                    goto Label_0040;
                }
                catch
                {
                    return;
                }
            }
            try
            {
                Dns.GetHostEntry("www.parsasms.com");
            }
            catch
            {
                return;
            }
        Label_0040:
            base.BeginInvoke(new MethodInvoker(this.method_2));
        }

        private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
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

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.label1 = new Label();
            this.timer_1 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.switchButton1 = new SwitchButton();
            this.label2 = new Label();
            this.groupBox1 = new GroupBox();
            this.pictureBox1 = new PictureBox();
            this.backgroundWorker_0 = new BackgroundWorker();
            this.dataGridView1 = new DataGridView();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            base.SuspendLayout();
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x26, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x15c, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "سیستم پاسخ گوی خودکار نرم افزار مدیریت تعمیرگاه نقطه چین حساب";
            this.timer_1.Tick += new EventHandler(this.timer_1_Tick);
            this.switchButton1.BackgroundStyle.CornerType = eCornerType.Square;
            this.switchButton1.Location = new Point(0x79, 0x13);
            this.switchButton1.Name = "switchButton1";
            this.switchButton1.Size = new Size(0x42, 0x16);
            this.switchButton1.Style = eDotNetBarStyle.StyleManagerControlled;
            this.switchButton1.TabIndex = 1;
            this.switchButton1.Value = true;
            this.switchButton1.ValueObject = "Y";
            this.label2.AutoSize = true;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xc1, 0x13);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x57, 0x15);
            this.label2.TabIndex = 2;
            this.label2.Text = "وضعیت سیستم:";
            this.groupBox1.Controls.Add(this.switchButton1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new Point(12, 0x21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(400, 0x35);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.pictureBox1.Image = Resources.smethod_14();
            this.pictureBox1.Location = new Point(0x193, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(20, 20);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
            this.backgroundWorker_0.DoWork += new DoWorkEventHandler(this.backgroundWorker_0_DoWork);
            this.backgroundWorker_0.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker_0_RunWorkerCompleted);
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new Point(12, 0xac);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new Size(400, 150);
            this.dataGridView1.TabIndex = 15;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1a8, 0x57);
            base.ControlBox = false;
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.pictureBox1);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.label1);
            base.MaximizeBox = false;
            base.Name = "SMSAnswer";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            base.WindowState = FormWindowState.Minimized;
            base.FormClosing += new FormClosingEventHandler(this.SMSAnswer_FormClosing);
            base.Load += new EventHandler(this.SMSAnswer_Load);
            base.Resize += new EventHandler(this.SMSAnswer_Resize);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0()
        {
            try
            {
                this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
                this.timer_0.Interval = 0x9c40;
                this.timer_0.Start();
            }
            catch
            {
            }
        }

        private void method_1(object sender, MouseEventArgs e)
        {
        }

        [CompilerGenerated]
        private void method_2()
        {
            if (this.string_2 == "parsgreensms")
            {
                try
                {
                    if (this.string_2 == "parsgreensms")
                    {
                        MsgService service = new MsgService();
                        int success = 0;
                        string[] retStr = null;
                        DataTable table = service.GetMessage(this.string_1, 1, 0).Tables[0];
                        string msgIdEncrypt = "";
                        this.Cursor = Cursors.Arrow;
                        this.dataGridView1.DataSource = table;
                        if (this.dataGridView1.Rows.Count > 0)
                        {
                            double num2 = 0.0;
                            int count = 0;
                            count = this.dataGridView1.Rows.Count;
                            int num4 = 0;
                            for (num4 = 0; num4 <= (count - 1); num4++)
                            {
                                try
                                {
                                    msgIdEncrypt = this.dataGridView1.Rows[num4].Cells[0].Value.ToString();
                                    string str2 = this.dataGridView1.Rows[num4].Cells[4].Value.ToString();
                                    string str3 = this.dataGridView1.Rows[num4].Cells[1].Value.ToString();
                                    try
                                    {
                                        num2 = Convert.ToDouble(str3);
                                    }
                                    catch
                                    {
                                        service.MsgChangeIsRead(this.string_1, msgIdEncrypt, true);
                                    }
                                    if (num2 > 0.0)
                                    {
                                        bool flag = Convert.ToBoolean(this.class3_0.method_3("SELECT Repaired FROM Orders where id= N'" + str3 + "'"));
                                        string str4 = this.class3_0.method_3("SELECT TotalCost FROM Orders where id= N'" + str3 + "'");
                                        if (!Convert.ToBoolean(this.class3_0.method_3("SELECT Delivered FROM Orders where id= N'" + str3 + "'")))
                                        {
                                            string[] to = new string[] { str2 };
                                            string text = "";
                                            if (flag)
                                            {
                                                if (str4 == "0")
                                                {
                                                    text = "دستگاه شما با کد سفارش " + str3 + " قابل تعمیر نیست";
                                                }
                                                else
                                                {
                                                    text = "دستگاه شما با کد سفارش " + str3 + " تعمیر شده است\r\nهزینه تعمیر: " + str4 + " ریال";
                                                }
                                            }
                                            if (!flag)
                                            {
                                                text = "دستگاه شما با کد سفارش " + str3 + " در نوبت تعمیر است";
                                            }
                                            new SendSMS().SendGroupSMS(this.string_1, this.string_0, to, text, false, string.Empty, ref success, ref retStr);
                                            service.MsgChangeIsRead(this.string_1, msgIdEncrypt, true);
                                        }
                                    }
                                    this.Cursor = Cursors.Arrow;
                                }
                                catch
                                {
                                    service.MsgChangeIsRead(this.string_1, msgIdEncrypt, true);
                                }
                            }
                        }
                    }
                }
                catch
                {
                }
            }
            else
            {
                try
                {
                    bool flag2;
                    v2 v = new v2();
                    Messages[] messagesArray = v.GetReceiveMessages(this.string_1, this.string_2, this.string_0, 0);
                    if (messagesArray == null)
                    {
                        return;
                    }
                    double num5 = 0.0;
                    int length = 0;
                    length = messagesArray.Length;
                    if (length <= 0)
                    {
                        return;
                    }
                    int index = 0;
                    index = 0;
                Label_0316:
                    if (index > (length - 1))
                    {
                        return;
                    }
                    string senderNumber = messagesArray[index].SenderNumber;
                    string body = messagesArray[index].Body;
                    try
                    {
                        num5 = Convert.ToDouble(body);
                    }
                    catch
                    {
                    }
                    goto Label_04AC;
                Label_034D:
                    flag2 = Convert.ToBoolean(this.class3_0.method_3("SELECT Repaired FROM Orders where id= N'" + body + "'"));
                    string str8 = this.class3_0.method_3("SELECT TotalCost FROM Orders where id= N'" + body + "'");
                    if (Convert.ToBoolean(this.class3_0.method_3("SELECT Delivered FROM Orders where id= N'" + body + "'")))
                    {
                        return;
                    }
                    string[] senderNumbers = new string[] { this.string_0 };
                    string[] recipientNumbers = new string[] { senderNumber };
                    string[] messageBodies = new string[0];
                    if (flag2)
                    {
                        if (str8 == "0")
                        {
                            messageBodies = new string[] { "دستگاه شما با کد سفارش " + body + " قابل تعمیر نیست" };
                        }
                        else
                        {
                            messageBodies = new string[] { "دستگاه شما با کد سفارش " + body + " تعمیر شده است\r\nهزینه تعمیر: " + str8 + " ریال" };
                        }
                    }
                    if (!flag2)
                    {
                        messageBodies = new string[] { "دستگاه شما با کد سفارش " + body + " در نوبت تعمیر است" };
                    }
                    v.SendSMS(this.string_1, this.string_2, senderNumbers, recipientNumbers, messageBodies, null, null, null);
                Label_04A1:
                    index++;
                    goto Label_0316;
                Label_04AC:
                    if (num5 <= 0.0)
                    {
                        goto Label_04A1;
                    }
                    goto Label_034D;
                }
                catch
                {
                }
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            base.WindowState = FormWindowState.Minimized;
        }

        private void SMSAnswer_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void SMSAnswer_Load(object sender, EventArgs e)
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
                        try
                        {
                            this.string_0 = this.class3_0.method_3("SELECT Text1 FROM ZTabel1 where ID = 1");
                            this.string_1 = this.class3_0.method_3("SELECT Text2 FROM ZTabel1 where ID = 1");
                            this.string_2 = this.class3_0.method_3("SELECT Text3 FROM ZTabel1 where ID = 1");
                            this.method_0();
                            base.Hide();
                        }
                        catch
                        {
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

        private void SMSAnswer_Resize(object sender, EventArgs e)
        {
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            try
            {
                this.backgroundWorker_0.RunWorkerAsync();
            }
            catch
            {
            }
        }

        private void timer_1_Tick(object sender, EventArgs e)
        {
        }
    }
}

