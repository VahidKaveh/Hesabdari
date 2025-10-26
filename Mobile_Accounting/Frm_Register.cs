namespace Mobile_Accounting
{
    using AMS.Profile;
    using System;
    using System.ComponentModel;
    using System.Diagnostics;
    using System.Drawing;
    using System.IO;
    using System.Security.AccessControl;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Register : Form
    {
        private RadButton btn_enseraf;
        private RadButton btn_Sabt;
        private IContainer icontainer_0;
        private Label label2;
        private Label label3;
        private LinkLabel linkLabel1;
        private string string_0;
        private string string_1;
        private TextBox txt_compcode;
        private TextBox txt_registercode;

        public Frm_Register()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void btn_enseraf_Click(object sender, EventArgs e)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo("iexplore.exe", "http://noghtehchinhesab.ir/");
            Process.Start(startInfo);
            Class1.string_0 = "22";
            Application.Exit();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_registercode.Text == "")
                {
                    MessageBox.Show("کد فعال سازی را وارد کنید");
                }
                else if (this.string_0 == this.txt_registercode.Text)
                {
                    try
                    {
                        new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Activation", "ActivationCode", this.txt_registercode.Text);
                        MessageBox.Show("فعال سازی نرم افزار با موفقیت انجام شد");
                        Class1.string_0 = "1";
                        base.Close();
                    }
                    catch
                    {
                        MessageBox.Show("خطا در فعال سازی نرم افزار--برای فعال سازی صحیح باید موارد زیر را انجام داده باشید:\r\n1- نصب sqlexpress\r\n2- نصب Microsoft .net framework 4 \r\n 3- اگر نرم افزار را در درایو ویندوز نصب نموده اید آن را حذف و مجددا در یکی از درایو های دیگر سیستم خود نصب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                else
                {
                    MessageBox.Show("کد فعال سازی اشتباه است");
                }
            }
            catch
            {
                MessageBox.Show("خطا در فعال سازی نرم افزار");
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

        private void Frm_Register_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_Register_Load(object sender, EventArgs e)
        {
            try
            {
                string identity = "Everyone";
                FileSystemAccessRule rule = new FileSystemAccessRule(identity, FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.None, AccessControlType.Allow);
                DirectoryInfo info = new DirectoryInfo(Application.StartupPath);
                DirectorySecurity accessControl = info.GetAccessControl();
                accessControl.AddAccessRule(rule);
                info.SetAccessControl(accessControl);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "Can not create permision for folder");
            }
            this.txt_compcode.Text = this.string_1;
            Class1.string_0 = "22";
        }

        private void InitializeComponent()
        {
            this.txt_compcode = new TextBox();
            this.txt_registercode = new TextBox();
            this.label2 = new Label();
            this.label3 = new Label();
            this.linkLabel1 = new LinkLabel();
            this.btn_enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.btn_enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            base.SuspendLayout();
            this.txt_compcode.BackColor = SystemColors.Control;
            this.txt_compcode.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_compcode.Location = new Point(0x1a, 0x10);
            this.txt_compcode.Name = "txt_compcode";
            this.txt_compcode.ReadOnly = true;
            this.txt_compcode.RightToLeft = RightToLeft.No;
            this.txt_compcode.Size = new Size(0x138, 0x18);
            this.txt_compcode.TabIndex = 1;
            this.txt_compcode.TabStop = false;
            this.txt_compcode.TextAlign = HorizontalAlignment.Center;
            this.txt_registercode.BackColor = SystemColors.Control;
            this.txt_registercode.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_registercode.Location = new Point(0x1a, 0x33);
            this.txt_registercode.Name = "txt_registercode";
            this.txt_registercode.RightToLeft = RightToLeft.No;
            this.txt_registercode.Size = new Size(0x138, 0x18);
            this.txt_registercode.TabIndex = 2;
            this.txt_registercode.TextAlign = HorizontalAlignment.Center;
            this.label2.BackColor = Color.Transparent;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.ForeColor = Color.Black;
            this.label2.Location = new Point(0x155, 0x33);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.Yes;
            this.label2.Size = new Size(0x52, 0x15);
            this.label2.TabIndex = 5;
            this.label2.Text = "کد فعال سازی:";
            this.label3.BackColor = Color.Transparent;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.ForeColor = Color.Red;
            this.label3.Location = new Point(0x155, 0x10);
            this.label3.Name = "label3";
            this.label3.RightToLeft = RightToLeft.Yes;
            this.label3.Size = new Size(70, 0x15);
            this.label3.TabIndex = 6;
            this.label3.Text = "کد نرم افزار:";
            this.linkLabel1.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.linkLabel1.Location = new Point(-2, 0x8e);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new Size(0xb8, 15);
            this.linkLabel1.TabIndex = 9;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "www.noghtehchinhesab.ir";
            this.linkLabel1.TextAlign = ContentAlignment.TopCenter;
            this.linkLabel1.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            this.btn_enseraf.Cursor = Cursors.Hand;
            this.btn_enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_enseraf.Location = new Point(0x1a, 0x55);
            this.btn_enseraf.Name = "btn_enseraf";
            this.btn_enseraf.Size = new Size(0x99, 0x1f);
            this.btn_enseraf.TabIndex = 4;
            this.btn_enseraf.Text = "خروج";
            this.btn_enseraf.Click += new EventHandler(this.btn_enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0xb9, 0x55);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x99, 0x1f);
            this.btn_Sabt.TabIndex = 3;
            this.btn_Sabt.Text = "فعال سازی نرم افزار";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Lavender;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            base.ClientSize = new Size(0x1b7, 160);
            base.ControlBox = false;
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.btn_enseraf);
            base.Controls.Add(this.linkLabel1);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.txt_registercode);
            base.Controls.Add(this.txt_compcode);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Register";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "فعال سازی نرم افزار";
            base.Load += new EventHandler(this.Frm_Register_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Register_KeyDown);
            this.btn_enseraf.EndInit();
            this.btn_Sabt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo("iexplore.exe", "http://noghtehchinhesab.ir/");
            Process.Start(startInfo);
        }

        public string Datacode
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

        public string Datausercode
        {
            get
            {
                return this.string_1;
            }
            set
            {
                this.string_1 = value;
            }
        }
    }
}

