namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_ResidNote : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private Class2 class2_0;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;

        public Frm_ResidNote()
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
                if (this.textBox6.Text == "متن شماره 6 و 7 فقط در رسید با سایز A5 قابل مشاهده است")
                {
                    this.textBox6.Text = "";
                }
                if (this.textBox7.Text == "متن شماره 6 و 7 فقط در رسید با سایز A5 قابل مشاهده است")
                {
                    this.textBox7.Text = "";
                }
                class2.method_0("update ResidText set Text1= N'" + this.textBox1.Text + "',Text2= N'" + this.textBox2.Text + "',Text3= N'" + this.textBox3.Text + "',Text4= N'" + this.textBox4.Text + "',Text5= N'" + this.textBox5.Text + "',Text6= N'" + this.textBox6.Text + "',Text7= N'" + this.textBox7.Text + "' WHERE ID= 1 ");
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
                string str5 = "ویرایش تذکرات رسید تعمیر";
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

        private void Frm_ResidNote_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_ResidNote_Load(object sender, EventArgs e)
        {
            try
            {
                this.textBox1.Text = this.class2_0.method_5("SELECT Text1 FROM ResidText where ID = 1");
                this.textBox2.Text = this.class2_0.method_5("SELECT Text2 FROM ResidText where ID = 1");
                this.textBox3.Text = this.class2_0.method_5("SELECT Text3 FROM ResidText where ID = 1");
                this.textBox4.Text = this.class2_0.method_5("SELECT Text4 FROM ResidText where ID = 1");
                this.textBox5.Text = this.class2_0.method_5("SELECT Text5 FROM ResidText where ID = 1");
                this.textBox6.Text = this.class2_0.method_5("SELECT Text6 FROM ResidText where ID = 1");
                this.textBox7.Text = this.class2_0.method_5("SELECT Text7 FROM ResidText where ID = 1");
                if (this.textBox6.Text == "")
                {
                    this.textBox6.Text = "متن شماره 6 و 7 فقط در رسید با سایز A5 قابل مشاهده است";
                }
                if (this.textBox7.Text == "")
                {
                    this.textBox7.Text = "متن شماره 6 و 7 فقط در رسید با سایز A5 قابل مشاهده است";
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new GroupBox();
            this.label6 = new Label();
            this.label7 = new Label();
            this.textBox7 = new TextBox();
            this.textBox6 = new TextBox();
            this.label5 = new Label();
            this.label4 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.textBox5 = new TextBox();
            this.textBox4 = new TextBox();
            this.textBox3 = new TextBox();
            this.textBox2 = new TextBox();
            this.textBox1 = new TextBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.textBox7);
            this.groupBox1.Controls.Add(this.textBox6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox5);
            this.groupBox1.Controls.Add(this.textBox4);
            this.groupBox1.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Location = new Point(6, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x32b, 0x130);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x2d7, 0x105);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x47, 0x15);
            this.label6.TabIndex = 13;
            this.label6.Text = "متن شماره 7";
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x2d7, 0xe0);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x47, 0x15);
            this.label7.TabIndex = 12;
            this.label7.Text = "متن شماره 6";
            this.textBox7.BackColor = Color.MintCream;
            this.textBox7.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox7.Location = new Point(7, 0x102);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new Size(0x2cc, 0x1c);
            this.textBox7.TabIndex = 11;
            this.textBox7.Text = "متن شماره 6 و 7 فقط در رسید با سایز A5 قابل مشاهده است";
            this.textBox6.BackColor = Color.MintCream;
            this.textBox6.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox6.Location = new Point(7, 0xdd);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new Size(0x2cc, 0x1c);
            this.textBox6.TabIndex = 10;
            this.textBox6.Text = "متن شماره 6 و 7 فقط در رسید با سایز A5 قابل مشاهده است";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x2d7, 180);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x47, 0x15);
            this.label5.TabIndex = 9;
            this.label5.Text = "متن شماره 5";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x2d7, 140);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x47, 0x15);
            this.label4.TabIndex = 8;
            this.label4.Text = "متن شماره 4";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x2d7, 100);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x47, 0x15);
            this.label3.TabIndex = 7;
            this.label3.Text = "متن شماره 3";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x2d7, 60);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x47, 0x15);
            this.label2.TabIndex = 6;
            this.label2.Text = "متن شماره 2";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x2d7, 20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x47, 0x15);
            this.label1.TabIndex = 5;
            this.label1.Text = "متن شماره 1";
            this.textBox5.BackColor = Color.MintCream;
            this.textBox5.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox5.Location = new Point(7, 0xb1);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new Size(0x2cc, 0x1c);
            this.textBox5.TabIndex = 5;
            this.textBox5.Enter += new EventHandler(this.textBox1_Enter);
            this.textBox4.BackColor = Color.MintCream;
            this.textBox4.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox4.Location = new Point(7, 0x89);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new Size(0x2cc, 0x1c);
            this.textBox4.TabIndex = 4;
            this.textBox4.Enter += new EventHandler(this.textBox1_Enter);
            this.textBox3.BackColor = Color.MintCream;
            this.textBox3.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox3.Location = new Point(7, 0x61);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new Size(0x2cc, 0x1c);
            this.textBox3.TabIndex = 3;
            this.textBox3.Enter += new EventHandler(this.textBox1_Enter);
            this.textBox2.BackColor = Color.MintCream;
            this.textBox2.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox2.Location = new Point(7, 0x39);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new Size(0x2cc, 0x1c);
            this.textBox2.TabIndex = 2;
            this.textBox2.Enter += new EventHandler(this.textBox1_Enter);
            this.textBox1.BackColor = Color.MintCream;
            this.textBox1.Font = new Font("B Yekan", 9.8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(7, 0x11);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new Size(0x2cc, 0x1c);
            this.textBox1.TabIndex = 1;
            this.textBox1.Enter += new EventHandler(this.textBox1_Enter);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x146, 0x138);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 7;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x1a1, 0x138);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 6;
            this.btn_Sbt.Text = "ذخیره";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            base.AcceptButton = this.btn_Sbt;
            base.AutoScaleDimensions = new SizeF(7f, 14f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x33b, 0x15c);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_ResidNote";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش متن رسید تعمیرات";
            base.Load += new EventHandler(this.Frm_ResidNote_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_ResidNote_KeyDown);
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

