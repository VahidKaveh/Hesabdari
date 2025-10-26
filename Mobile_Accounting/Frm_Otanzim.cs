namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;
    using TakHesab.Properties;

    public class Frm_Otanzim : Form
    {
        private Class2 class2_0;
        private IContainer icontainer_0;
        private Label label1;
        private PictureBox pic_close;
        private string string_0;
        private TextBox txt_username;
        private Label vafVkafCq9;

        public Frm_Otanzim()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Otanzim_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_Otanzim_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_Otanzim_Load(object sender, EventArgs e)
        {
            try
            {
                this.string_0 = this.class2_0.method_5("SELECT Odateset FROM Shop where ID = 1 ");
                this.txt_username.Text = (Convert.ToInt32(this.string_0) - 1).ToString();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Otanzim));
            this.vafVkafCq9 = new Label();
            this.label1 = new Label();
            this.txt_username = new TextBox();
            this.pic_close = new PictureBox();
            ((ISupportInitialize) this.pic_close).BeginInit();
            base.SuspendLayout();
            this.vafVkafCq9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.vafVkafCq9.Location = new Point(5, 0x23);
            this.vafVkafCq9.Name = "label2";
            this.vafVkafCq9.Size = new Size(0xd9, 0x15);
            this.vafVkafCq9.TabIndex = 0x29;
            this.vafVkafCq9.Text = "روز به موعد تحویل آن ها باقی مانده است.";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x115, 0x23);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x97, 0x15);
            this.label1.TabIndex = 0x25;
            this.label1.Text = "نمایش سفارشاتی که بین 0 تا";
            this.txt_username.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_username.Location = new Point(0xe2, 0x1f);
            this.txt_username.Name = "txt_username";
            this.txt_username.RightToLeft = RightToLeft.No;
            this.txt_username.Size = new Size(0x30, 0x1d);
            this.txt_username.TabIndex = 1;
            this.txt_username.TextAlign = HorizontalAlignment.Center;
            this.txt_username.KeyDown += new KeyEventHandler(this.txt_username_KeyDown);
            this.pic_close.Image = Resources.smethod_25();
            this.pic_close.Location = new Point(0x1a2, -1);
            this.pic_close.Name = "pic_close";
            this.pic_close.Size = new Size(20, 0x12);
            this.pic_close.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_close.TabIndex = 0x2a;
            this.pic_close.TabStop = false;
            this.pic_close.Click += new EventHandler(this.pic_close_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x1b7, 90);
            base.ControlBox = false;
            base.Controls.Add(this.pic_close);
            base.Controls.Add(this.vafVkafCq9);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_username);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Otanzim";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            base.TopMost = true;
            base.FormClosing += new FormClosingEventHandler(this.Frm_Otanzim_FormClosing);
            base.Load += new EventHandler(this.Frm_Otanzim_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Otanzim_KeyDown);
            ((ISupportInitialize) this.pic_close).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void pic_close_Click(object sender, EventArgs e)
        {
            if (this.txt_username.Text == "0")
            {
                MessageBox.Show("عدد صفر قابل قبول نیست");
            }
            else if (this.txt_username.Text != "")
            {
                try
                {
                    new Class13.Class14().method_0("update Shop set Odateset= N'" + (Convert.ToInt32(this.txt_username.Text) + 1) + "' WHERE ID= 1");
                    base.Close();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در ذخیره اطلاعات");
                    base.Close();
                }
            }
            else
            {
                MessageBox.Show("لطفا تعداد روز موردنظر خود را وارد نمایید.");
            }
        }

        private void txt_username_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (this.txt_username.Text == "0")
                {
                    MessageBox.Show("عدد صفر قابل قبول نیست");
                }
                else if (this.txt_username.Text != "")
                {
                    try
                    {
                        new Class13.Class14().method_0("update Shop set Odateset= N'" + (Convert.ToInt32(this.txt_username.Text) + 1) + "' WHERE ID= 1");
                        base.Close();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در ذخیره اطلاعات");
                        base.Close();
                    }
                }
                else
                {
                    MessageBox.Show("لطفا تعداد روز موردنظر خود را وارد نمایید.");
                }
            }
        }
    }
}

