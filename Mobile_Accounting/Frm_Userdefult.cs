namespace Mobile_Accounting
{
    using AMS.Profile;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Userdefult : Form
    {
        private RadButton btn_canceluser;
        private RadButton btn_sbtuser;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private IContainer icontainer_0;
        private Label label4;
        private string string_0;
        private string string_1;

        public Frm_Userdefult()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_1 = "Admin";
            this.InitializeComponent();
        }

        private void btn_canceluser_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_sbtuser_Click(object sender, EventArgs e)
        {
            try
            {
                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Activation", "Defaultuser", this.cmb_Model.Text);
                base.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در انتخاب کاربر پیش فرض");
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

        private void Frm_Userdefult_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_Userdefult_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_Userdefult_Load(object sender, EventArgs e)
        {
            try
            {
                this.class2_0.method_3("SELECT Namemodel FROM Laptop2", this.cmb_Model);
                this.string_1 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Defaultuser").ToString();
            }
            catch
            {
            }
            this.cmb_Model.Text = this.string_1;
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Userdefult));
            this.btn_canceluser = new RadButton();
            this.btn_sbtuser = new RadButton();
            this.label4 = new Label();
            this.cmb_Model = new ComboBox();
            this.btn_canceluser.BeginInit();
            this.btn_sbtuser.BeginInit();
            base.SuspendLayout();
            this.btn_canceluser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_canceluser.Location = new Point(0x3e, 0x61);
            this.btn_canceluser.Name = "btn_canceluser";
            this.btn_canceluser.Size = new Size(0x69, 0x1f);
            this.btn_canceluser.TabIndex = 0x27;
            this.btn_canceluser.Text = "انصراف";
            this.btn_canceluser.Click += new EventHandler(this.btn_canceluser_Click);
            this.btn_sbtuser.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_sbtuser.Location = new Point(0xba, 0x61);
            this.btn_sbtuser.Name = "btn_sbtuser";
            this.btn_sbtuser.Size = new Size(0x69, 0x1f);
            this.btn_sbtuser.TabIndex = 0x26;
            this.btn_sbtuser.Text = "ذخیره";
            this.btn_sbtuser.Click += new EventHandler(this.btn_sbtuser_Click);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x36, 9);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0xf4, 0x15);
            this.label4.TabIndex = 0x2d;
            this.label4.Text = "انتخاب کاربر پیش فرض در صفحه ورود به برنامه";
            this.label4.TextAlign = ContentAlignment.TopCenter;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x3e, 0x33);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xe5, 0x1d);
            this.cmb_Model.TabIndex = 0x2e;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x161, 0x97);
            base.ControlBox = false;
            base.Controls.Add(this.cmb_Model);
            base.Controls.Add(this.btn_canceluser);
            base.Controls.Add(this.btn_sbtuser);
            base.Controls.Add(this.label4);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Userdefult";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            base.FormClosing += new FormClosingEventHandler(this.Frm_Userdefult_FormClosing);
            base.Load += new EventHandler(this.Frm_Userdefult_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Userdefult_KeyDown);
            this.btn_canceluser.EndInit();
            this.btn_sbtuser.EndInit();
            base.ResumeLayout(false);
        }

        public string DataIdcheck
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
    }
}

