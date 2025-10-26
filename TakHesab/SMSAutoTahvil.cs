namespace TakHesab
{
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.SMSService;
    using Telerik.WinControls.UI;

    public class SMSAutoTahvil : Form
    {
        private RadButton btn_etebar;
        private SwitchButton btnsw_tah;
        private Class2 class2_0;
        private FolderBrowserDialog folderBrowserDialog_0;
        private GroupBox groupBox2;
        private GroupBox grpbox_Accessories;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label8;
        private Label label9;
        private OpenFileDialog openFileDialog_0;
        private Label txt_etebar;
        private TextBox txt_password;
        private TextBox txt_sign;
        private TextBox txt_username;

        public SMSAutoTahvil()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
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
            this.groupBox2 = new GroupBox();
            this.label2 = new Label();
            this.txt_sign = new TextBox();
            this.label4 = new Label();
            this.btn_etebar = new RadButton();
            this.label5 = new Label();
            this.txt_etebar = new Label();
            this.grpbox_Accessories = new GroupBox();
            this.label1 = new Label();
            this.txt_username = new TextBox();
            this.label10 = new Label();
            this.btnsw_tah = new SwitchButton();
            this.txt_password = new TextBox();
            this.label9 = new Label();
            this.label8 = new Label();
            this.groupBox2.SuspendLayout();
            this.btn_etebar.BeginInit();
            this.grpbox_Accessories.SuspendLayout();
            base.SuspendLayout();
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txt_sign);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.btn_etebar);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txt_etebar);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.ForeColor = Color.Black;
            this.groupBox2.Location = new Point(8, 0xeb);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x232, 0x7e);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.label2.AutoSize = true;
            this.label2.Enabled = false;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x287, 0xb0);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x4c, 0x15);
            this.label2.TabIndex = 0x16;
            this.label2.Text = "امضا دیجیتال:";
            this.label2.Visible = false;
            this.txt_sign.Enabled = false;
            this.txt_sign.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_sign.Location = new Point(0x13c, 0xae);
            this.txt_sign.Name = "txt_sign";
            this.txt_sign.RightToLeft = RightToLeft.No;
            this.txt_sign.Size = new Size(0x145, 0x18);
            this.txt_sign.TabIndex = 8;
            this.txt_sign.Visible = false;
            this.txt_sign.Enter += new EventHandler(this.txt_sign_Enter);
            this.label4.AutoSize = true;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x14f, 0xc5);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x61, 0x15);
            this.label4.TabIndex = 0x1f;
            this.label4.Text = "مبلغ اعتبار حساب:";
            this.label4.Visible = false;
            this.btn_etebar.Cursor = Cursors.Hand;
            this.btn_etebar.Enabled = false;
            this.btn_etebar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_etebar.Location = new Point(12, 0xb3);
            this.btn_etebar.Name = "btn_etebar";
            this.btn_etebar.Size = new Size(0x10c, 30);
            this.btn_etebar.TabIndex = 11;
            this.btn_etebar.Text = "چک کردن اعتبار";
            this.btn_etebar.Click += new EventHandler(this.btn_etebar_Click);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x74, 0xc3);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x22, 0x15);
            this.label5.TabIndex = 0x21;
            this.label5.Text = "ریال";
            this.label5.Visible = false;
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
            this.grpbox_Accessories.Controls.Add(this.label1);
            this.grpbox_Accessories.Controls.Add(this.txt_username);
            this.grpbox_Accessories.Controls.Add(this.label10);
            this.grpbox_Accessories.Controls.Add(this.btnsw_tah);
            this.grpbox_Accessories.Controls.Add(this.txt_password);
            this.grpbox_Accessories.Controls.Add(this.label9);
            this.grpbox_Accessories.Controls.Add(this.label8);
            this.grpbox_Accessories.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Accessories.ForeColor = Color.Black;
            this.grpbox_Accessories.Location = new Point(8, 9);
            this.grpbox_Accessories.Name = "grpbox_Accessories";
            this.grpbox_Accessories.Size = new Size(0x232, 0xdf);
            this.grpbox_Accessories.TabIndex = 14;
            this.grpbox_Accessories.TabStop = false;
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x129, 0x18);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x23, 0x15);
            this.label1.TabIndex = 0x30;
            this.label1.Text = "دقیقه";
            this.txt_username.Enabled = false;
            this.txt_username.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_username.Location = new Point(0x14f, 0x17);
            this.txt_username.Name = "txt_username";
            this.txt_username.RightToLeft = RightToLeft.No;
            this.txt_username.Size = new Size(0x6f, 0x18);
            this.txt_username.TabIndex = 0x2c;
            this.label10.AutoSize = true;
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x1c1, 0x17);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x63, 0x15);
            this.label10.TabIndex = 0x2f;
            this.label10.Text = "تنظیم زمان ارسال:";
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
            this.txt_password.Enabled = false;
            this.txt_password.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_password.Location = new Point(80, 120);
            this.txt_password.Name = "txt_password";
            this.txt_password.PasswordChar = '*';
            this.txt_password.RightToLeft = RightToLeft.No;
            this.txt_password.Size = new Size(0xad, 0x18);
            this.txt_password.TabIndex = 0x2d;
            this.label9.AutoSize = true;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(280, 0x7b);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x35, 0x15);
            this.label9.TabIndex = 0x2e;
            this.label9.Text = "رمز عبور:";
            this.label8.AutoSize = true;
            this.label8.Font = new Font("B Mitra", 9.8f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(80, 0x101);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0xb0, 0x15);
            this.label8.TabIndex = 0x27;
            this.label8.Text = "ارسال پیامک بعد از تحویل دستگاه:";
            this.label8.Visible = false;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x241, 0x193);
            base.ControlBox = false;
            base.Controls.Add(this.grpbox_Accessories);
            base.Controls.Add(this.groupBox2);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "SMSAutoTahvil";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیم ارسال پیامک خودکار به سفارشات آماده تحویل";
            base.Load += new EventHandler(this.SMSAutoTahvil_Load);
            base.KeyDown += new KeyEventHandler(this.SMSAutoTahvil_KeyDown);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_etebar.EndInit();
            this.grpbox_Accessories.ResumeLayout(false);
            this.grpbox_Accessories.PerformLayout();
            base.ResumeLayout(false);
        }

        private void SMSAutoTahvil_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void SMSAutoTahvil_Load(object sender, EventArgs e)
        {
            try
            {
                int num = 0;
                try
                {
                    num = Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM ZTabel1 "));
                }
                catch
                {
                    num = 0;
                }
                if (num <= 0)
                {
                    try
                    {
                        this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel1 (Tick1, Tick2, Tick3, Tick4,Tick5) VALUES (N'", 0, "', N'", 0, "', '", 0, "', N'", 0, "', '", 0, "')" }));
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message);
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطای غیرمنتظره019832454");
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

        private void txt_sign_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }
    }
}

