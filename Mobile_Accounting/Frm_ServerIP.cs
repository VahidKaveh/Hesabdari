namespace Mobile_Accounting
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Linq;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;
    using TINYLib;

    public class Frm_ServerIP : Form
    {
        private RadButton btn_Sabt;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private LabelX labelX1;
        private LabelX labelX2;
        private RadButton radButton1;
        private string string_0;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private TextBox txt_activation;
        private TextBox txt_ipserver;
        private TextBox txt_sqlserver;

        public Frm_ServerIP()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            string str = "0";
            string str2 = "";
            string str3 = "";
            try
            {
                this.tinyPlusCtrl_0.FindFirstTPlus("8364ADCE31289A32F279BE942A9A693D", "F45CA2416C044E34D3FEA8C2586B164252701F3AABA35904236A6218C7E28F17BD5807D648E8979850C40E2DC80D433BCAE9", "5EDAAC91F6CA08E89FC62ECE701BD66D13BB465B2D3D2FF4D52929CB96C16B890B42CDB6CEF8193EB3630D786B804EA0C9F6");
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
                    if (this.tinyPlusCtrl_0.GetTPlusQuery(strArray[index]) != strArray2[index])
                    {
                        string str5 = this.tinyPlusCtrl_0.GetTPlusData(EnumTPlusData.TPLUS_SERIALNUMBER).ToString();
                        str = this.tinyPlusCtrl_0.GetTPlusData(EnumTPlusData.TPLUS_NETWORKUSER).ToString();
                        str3 = str5.Replace("-", string.Empty).Trim();
                    }
                    try
                    {
                        string str6 = "87Nhgfs%$fgsOP9345BV46}{00110895" + str3.Replace("-", string.Empty).Trim();
                        string str7 = this.method_0(str6);
                        str2 = string.Join<char>("", str7.ToCharArray().Where<char>(new Func<char, bool>(char.IsDigit)));
                        if (str2.Length > 12)
                        {
                            str2 = str2.Substring(0, 12);
                        }
                    }
                    catch
                    {
                    }
                    if (this.txt_activation.Text == str2)
                    {
                        try
                        {
                            if (str == "0")
                            {
                                this.tinyPlusCtrl_0.SetTPlusData(EnumTPlusData.TPLUS_NETWORKUSER, Convert.ToInt16("20"));
                                MessageBox.Show("عملیات فعال سازی با موفقیت انجام شد");
                            }
                            new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Webservice", "Active", this.txt_activation.Text);
                            new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("IPSet", "IPserver", this.txt_ipserver.Text);
                            new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("IPSet", "Sqlipserver", this.txt_sqlserver.Text);
                            MessageBox.Show("تغییرات ذخیره شد");
                            base.Close();
                            return;
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception + "   خطا در ثبت اطلاعات ");
                            return;
                        }
                    }
                    MessageBox.Show("کد فعال سازی صحیح نیست");
                }
                else
                {
                    MessageBox.Show("Error SMS HLock Activation");
                    Application.Exit();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error SMS2 HLock Activation");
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

        private void Frm_ServerIP_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_ServerIP_Load(object sender, EventArgs e)
        {
            string str = "";
            string str2 = "";
            try
            {
                this.string_0 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Webservice", "Active").ToString();
                str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("IPSet", "IPserver").ToString();
                str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("IPSet", "Sqlipserver").ToString();
            }
            catch
            {
            }
            this.txt_ipserver.Text = str;
            this.txt_sqlserver.Text = str2;
            this.txt_activation.Text = this.string_0;
        }

        private void InitializeComponent()
        {
            this.label3 = new Label();
            this.btn_Sabt = new RadButton();
            this.txt_ipserver = new TextBox();
            this.label1 = new Label();
            this.txt_sqlserver = new TextBox();
            this.labelX1 = new LabelX();
            this.labelX2 = new LabelX();
            this.txt_activation = new TextBox();
            this.label2 = new Label();
            this.radButton1 = new RadButton();
            this.btn_Sabt.BeginInit();
            this.radButton1.BeginInit();
            base.SuspendLayout();
            this.label3.BackColor = Color.Transparent;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.ForeColor = Color.Red;
            this.label3.Location = new Point(40, 11);
            this.label3.Name = "label3";
            this.label3.RightToLeft = RightToLeft.No;
            this.label3.Size = new Size(0x51, 0x15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Server IP:";
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x11a, 0x8a);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(130, 0x1f);
            this.btn_Sabt.TabIndex = 3;
            this.btn_Sabt.Text = "ذخیره";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.txt_ipserver.BackColor = SystemColors.Control;
            this.txt_ipserver.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ipserver.Location = new Point(0x88, 10);
            this.txt_ipserver.Name = "txt_ipserver";
            this.txt_ipserver.RightToLeft = RightToLeft.No;
            this.txt_ipserver.Size = new Size(0x11e, 0x18);
            this.txt_ipserver.TabIndex = 1;
            this.txt_ipserver.TextAlign = HorizontalAlignment.Center;
            this.label1.BackColor = Color.Transparent;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.ForeColor = Color.Red;
            this.label1.Location = new Point(6, 0x33);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.No;
            this.label1.Size = new Size(0x75, 0x15);
            this.label1.TabIndex = 8;
            this.label1.Text = "SQL Server IP:";
            this.txt_sqlserver.BackColor = SystemColors.Control;
            this.txt_sqlserver.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_sqlserver.Location = new Point(0x88, 50);
            this.txt_sqlserver.Name = "txt_sqlserver";
            this.txt_sqlserver.RightToLeft = RightToLeft.No;
            this.txt_sqlserver.Size = new Size(0x11e, 0x18);
            this.txt_sqlserver.TabIndex = 2;
            this.txt_sqlserver.TextAlign = HorizontalAlignment.Center;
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
            this.labelX1.Font = new Font("Tahoma", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(0x1ac, 11);
            this.labelX1.Name = "labelX1";
            this.labelX1.RightToLeft = RightToLeft.No;
            this.labelX1.Size = new Size(0x90, 0x17);
            this.labelX1.TabIndex = 9;
            this.labelX1.Text = "192.168.1.1  مثال";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.labelX2.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderBottomColor = Color.Red;
            this.labelX2.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX2.BackgroundStyle.BorderColor = Color.Red;
            this.labelX2.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderLeftColor = Color.Red;
            this.labelX2.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX2.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderRightColor = Color.Red;
            this.labelX2.BackgroundStyle.BorderRightWidth = 1;
            this.labelX2.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderTopColor = Color.Red;
            this.labelX2.BackgroundStyle.BorderTopWidth = 1;
            this.labelX2.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX2.Font = new Font("Tahoma", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX2.Location = new Point(0x1ac, 0x33);
            this.labelX2.Name = "labelX2";
            this.labelX2.RightToLeft = RightToLeft.No;
            this.labelX2.Size = new Size(0x90, 0x17);
            this.labelX2.TabIndex = 10;
            this.labelX2.Text = "192.168.1.1,5421 مثال";
            this.labelX2.TextAlignment = StringAlignment.Center;
            this.labelX2.WordWrap = true;
            this.txt_activation.BackColor = SystemColors.Control;
            this.txt_activation.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_activation.Location = new Point(0x88, 0x59);
            this.txt_activation.Name = "txt_activation";
            this.txt_activation.RightToLeft = RightToLeft.No;
            this.txt_activation.Size = new Size(0x11e, 0x18);
            this.txt_activation.TabIndex = 11;
            this.txt_activation.TextAlign = HorizontalAlignment.Center;
            this.label2.BackColor = Color.Transparent;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.ForeColor = Color.Red;
            this.label2.Location = new Point(6, 90);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.No;
            this.label2.Size = new Size(0x81, 0x15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Activation Code:";
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x92, 0x8a);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(130, 0x1f);
            this.radButton1.TabIndex = 4;
            this.radButton1.Text = "خروج";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Lavender;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            base.ClientSize = new Size(0x243, 0xae);
            base.ControlBox = false;
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.txt_activation);
            base.Controls.Add(this.labelX2);
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_sqlserver);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.txt_ipserver);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_ServerIP";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیمات شبکه";
            base.Load += new EventHandler(this.Frm_ServerIP_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_ServerIP_KeyDown);
            this.btn_Sabt.EndInit();
            this.radButton1.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private string method_0(string string_1)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_1);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            base.Close();
        }
    }
}

