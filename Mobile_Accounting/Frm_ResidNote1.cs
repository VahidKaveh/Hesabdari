namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_ResidNote1 : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private Class2 class2_0;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox txt_zemanat;

        public Frm_ResidNote1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            Class13.Class14 class2 = new Class13.Class14();
            try
            {
                class2.method_0("update ResidText set Text1= N'" + this.textBox1.Text + "',Text7= N'" + this.txt_zemanat.Text + "' WHERE ID= 1 ");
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
                string str5 = "ویرایش قوانین رسید تعمیر";
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
                MessageBox.Show("تغييرات با موفقيت ذخیره گرديد");
                base.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_ResidNote1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_ResidNote1_Load(object sender, EventArgs e)
        {
            try
            {
                this.textBox1.Text = this.class2_0.method_5("SELECT Text1 FROM ResidText where ID = 1");
                this.txt_zemanat.Text = this.class2_0.method_5("SELECT Text7 FROM ResidText where ID = 1");
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new GroupBox();
            this.label2 = new Label();
            this.txt_zemanat = new TextBox();
            this.label1 = new Label();
            this.textBox1 = new TextBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_zemanat);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Location = new Point(6, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x32b, 0x235);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x2bf, 0x133);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x68, 0x15);
            this.label2.TabIndex = 7;
            this.label2.Text = "شرایط ضمانت نامه:";
            this.txt_zemanat.BackColor = Color.MintCream;
            this.txt_zemanat.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_zemanat.Location = new Point(4, 0x130);
            this.txt_zemanat.Multiline = true;
            this.txt_zemanat.Name = "txt_zemanat";
            this.txt_zemanat.Size = new Size(0x2b5, 0xf2);
            this.txt_zemanat.TabIndex = 6;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x2bd, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x59, 0x15);
            this.label1.TabIndex = 5;
            this.label1.Text = "قوانین تعمیرگاه:";
            this.textBox1.BackColor = Color.MintCream;
            this.textBox1.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(4, 0x11);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(0x2b5, 0x119);
            this.textBox1.TabIndex = 1;
            this.textBox1.Enter += new EventHandler(this.textBox1_Enter);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x146, 0x23d);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 7;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x1a1, 0x23d);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 6;
            this.btn_Sbt.Text = "ذخیره";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            base.AutoScaleDimensions = new SizeF(7f, 14f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x33b, 0x264);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_ResidNote1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش متن رسید تعمیرات";
            base.Load += new EventHandler(this.Frm_ResidNote1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_ResidNote1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            base.ResumeLayout(false);
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }
    }
}

