namespace Mobile_Accounting
{
    using AMS.Profile;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_SMSRegister : Form
    {
        private RadButton btn_enseraf;
        private RadButton btn_Sabt;
        private IContainer icontainer_0;
        private Label label2;
        private Label label3;
        private string string_0;
        private string string_1;
        private TextBox txt_compcode;
        private TextBox txt_registercode;

        public Frm_SMSRegister()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void btn_enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_registercode.Text == this.string_0)
                {
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Activation", "Smsactivetion", this.txt_registercode.Text);
                    MessageBox.Show("فعال سازی وب سرویس با موفقیت انجام شد");
                    base.Close();
                }
                else
                {
                    MessageBox.Show("کد فعال سازی صحیح نیست");
                }
            }
            catch
            {
                MessageBox.Show("خطا در فعال سازی ");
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

        private void Frm_SMSRegister_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_SMSRegister_Load(object sender, EventArgs e)
        {
            this.txt_compcode.Text = this.string_1;
        }

        private void InitializeComponent()
        {
            this.txt_compcode = new TextBox();
            this.txt_registercode = new TextBox();
            this.label2 = new Label();
            this.label3 = new Label();
            this.btn_enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.btn_enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            base.SuspendLayout();
            this.txt_compcode.BackColor = SystemColors.Control;
            this.txt_compcode.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_compcode.Location = new Point(0x1a, 7);
            this.txt_compcode.Name = "txt_compcode";
            this.txt_compcode.ReadOnly = true;
            this.txt_compcode.RightToLeft = RightToLeft.No;
            this.txt_compcode.Size = new Size(300, 0x18);
            this.txt_compcode.TabIndex = 1;
            this.txt_compcode.TabStop = false;
            this.txt_compcode.TextAlign = HorizontalAlignment.Center;
            this.txt_registercode.BackColor = SystemColors.Control;
            this.txt_registercode.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_registercode.Location = new Point(0x1a, 0x2a);
            this.txt_registercode.Name = "txt_registercode";
            this.txt_registercode.RightToLeft = RightToLeft.No;
            this.txt_registercode.Size = new Size(300, 0x18);
            this.txt_registercode.TabIndex = 2;
            this.txt_registercode.TextAlign = HorizontalAlignment.Center;
            this.label2.BackColor = Color.Transparent;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.ForeColor = Color.Black;
            this.label2.Location = new Point(0x14c, 0x2a);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.Yes;
            this.label2.Size = new Size(0x56, 0x15);
            this.label2.TabIndex = 5;
            this.label2.Text = "کد فعال سازی :";
            this.label3.BackColor = Color.Transparent;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.ForeColor = Color.Red;
            this.label3.Location = new Point(0x14c, 7);
            this.label3.Name = "label3";
            this.label3.RightToLeft = RightToLeft.Yes;
            this.label3.Size = new Size(0x5b, 0x15);
            this.label3.TabIndex = 6;
            this.label3.Text = "شناسه نرم افزار:";
            this.btn_enseraf.Cursor = Cursors.Hand;
            this.btn_enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_enseraf.Location = new Point(0x1a, 0x48);
            this.btn_enseraf.Name = "btn_enseraf";
            this.btn_enseraf.Size = new Size(0x7b, 0x1f);
            this.btn_enseraf.TabIndex = 4;
            this.btn_enseraf.Text = "خروج";
            this.btn_enseraf.Click += new EventHandler(this.btn_enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x9b, 0x48);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x7b, 0x1f);
            this.btn_Sabt.TabIndex = 3;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Lavender;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            base.ClientSize = new Size(0x1b7, 110);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.btn_enseraf);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.txt_registercode);
            base.Controls.Add(this.txt_compcode);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_SMSRegister";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "فعال سازی ماژول ارسال پیامک";
            base.Load += new EventHandler(this.Frm_SMSRegister_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SMSRegister_KeyDown);
            this.btn_enseraf.EndInit();
            this.btn_Sabt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        public string Datasmscode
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

