namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_sbtsmsnumber : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Enter;
        private Class2 class2_0;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txt_number1;
        private TextBox txt_number2;
        private TextBox txt_number3;
        private TextBox txt_number4;
        private TextBox txt_number5;

        public Frm_sbtsmsnumber()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
            Class1.string_5 = "1";
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            try
            {
                new Class13.Class14().method_0("update ZTabel1 set Text5= N'" + this.txt_number1.Text + "',Text6= N'" + this.txt_number2.Text + "',Text7= N'" + this.txt_number3.Text + "',Text8='" + this.txt_number4.Text + "',Text9= N'" + this.txt_number5.Text + "' WHERE ID= 1");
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
                string str5 = "ویرایش شماره های وب سرویس";
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str3 + "', N'" + str4 + "', N'" + str5 + "' )");
                MessageBox.Show("تغییرات با موفقیت ذخیره شد");
                base.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در ذخیره سازی اطلاعات");
                base.Close();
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

        private void Frm_sbtsmsnumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_sbtsmsnumber_Load(object sender, EventArgs e)
        {
            try
            {
                this.txt_number1.Text = this.class2_0.method_5("SELECT Text5 FROM ZTabel1 where ID = 1");
                this.txt_number2.Text = this.class2_0.method_5("SELECT Text6 FROM ZTabel1 where ID = 1");
                this.txt_number3.Text = this.class2_0.method_5("SELECT Text7 FROM ZTabel1 where ID = 1");
                this.txt_number4.Text = this.class2_0.method_5("SELECT Text8 FROM ZTabel1 where ID = 1");
                this.txt_number5.Text = this.class2_0.method_5("SELECT Text9 FROM ZTabel1 where ID = 1");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در آماده سازی اطلاعات");
            }
        }

        private void InitializeComponent()
        {
            this.txt_number1 = new TextBox();
            this.label1 = new Label();
            this.btn_Enter = new RadButton();
            this.label2 = new Label();
            this.txt_number2 = new TextBox();
            this.label3 = new Label();
            this.txt_number3 = new TextBox();
            this.label4 = new Label();
            this.txt_number4 = new TextBox();
            this.label5 = new Label();
            this.label6 = new Label();
            this.txt_number5 = new TextBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Enter.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.txt_number1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_number1.Location = new Point(12, 0x4c);
            this.txt_number1.Name = "txt_number1";
            this.txt_number1.Size = new Size(0xe3, 0x1c);
            this.txt_number1.TabIndex = 0;
            this.txt_number1.TextAlign = HorizontalAlignment.Center;
            this.txt_number1.Enter += new EventHandler(this.txt_number5_Enter);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xf5, 0x4e);
            this.label1.Name = "label1";
            this.label1.RightToLeft = RightToLeft.Yes;
            this.label1.Size = new Size(0x3b, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "شماره 1:";
            this.btn_Enter.Cursor = Cursors.Hand;
            this.btn_Enter.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enter.Location = new Point(0xa4, 250);
            this.btn_Enter.Name = "btn_Enter";
            this.btn_Enter.Size = new Size(0x53, 0x1f);
            this.btn_Enter.TabIndex = 1;
            this.btn_Enter.Text = "ذخیره";
            this.btn_Enter.Click += new EventHandler(this.btn_Enter_Click);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xf5, 0x71);
            this.label2.Name = "label2";
            this.label2.RightToLeft = RightToLeft.Yes;
            this.label2.Size = new Size(0x3b, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "شماره 2:";
            this.txt_number2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_number2.Location = new Point(12, 0x6f);
            this.txt_number2.Name = "txt_number2";
            this.txt_number2.Size = new Size(0xe3, 0x1c);
            this.txt_number2.TabIndex = 2;
            this.txt_number2.TextAlign = HorizontalAlignment.Center;
            this.txt_number2.Enter += new EventHandler(this.txt_number5_Enter);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xf5, 0x94);
            this.label3.Name = "label3";
            this.label3.RightToLeft = RightToLeft.Yes;
            this.label3.Size = new Size(0x3b, 0x15);
            this.label3.TabIndex = 5;
            this.label3.Text = "شماره 3:";
            this.txt_number3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_number3.Location = new Point(12, 0x91);
            this.txt_number3.Name = "txt_number3";
            this.txt_number3.Size = new Size(0xe3, 0x1c);
            this.txt_number3.TabIndex = 4;
            this.txt_number3.TextAlign = HorizontalAlignment.Center;
            this.txt_number3.Enter += new EventHandler(this.txt_number5_Enter);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xf5, 0xb6);
            this.label4.Name = "label4";
            this.label4.RightToLeft = RightToLeft.Yes;
            this.label4.Size = new Size(0x3b, 0x15);
            this.label4.TabIndex = 7;
            this.label4.Text = "شماره 4:";
            this.txt_number4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_number4.Location = new Point(12, 0xb3);
            this.txt_number4.Name = "txt_number4";
            this.txt_number4.Size = new Size(0xe3, 0x1c);
            this.txt_number4.TabIndex = 6;
            this.txt_number4.TextAlign = HorizontalAlignment.Center;
            this.txt_number4.Enter += new EventHandler(this.txt_number5_Enter);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(12, 13);
            this.label5.Name = "label5";
            this.label5.RightToLeft = RightToLeft.Yes;
            this.label5.Size = new Size(0x124, 0x33);
            this.label5.TabIndex = 8;
            this.label5.Text = "شماره های پنل وب سرویس خود را در کادرهای زیر وارد نمایید.حداکثر 5 شماره می توانید ثبت کنید.";
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xf5, 0xd8);
            this.label6.Name = "label6";
            this.label6.RightToLeft = RightToLeft.Yes;
            this.label6.Size = new Size(0x3b, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "شماره 5:";
            this.txt_number5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_number5.Location = new Point(12, 0xd5);
            this.txt_number5.Name = "txt_number5";
            this.txt_number5.Size = new Size(0xe3, 0x1c);
            this.txt_number5.TabIndex = 9;
            this.txt_number5.TextAlign = HorizontalAlignment.Center;
            this.txt_number5.Enter += new EventHandler(this.txt_number5_Enter);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x4b, 250);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x1a;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            base.AcceptButton = this.btn_Enter;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x13c, 0x121);
            base.ControlBox = false;
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.txt_number5);
            base.Controls.Add(this.label5);
            base.Controls.Add(this.label4);
            base.Controls.Add(this.txt_number4);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.txt_number3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.txt_number2);
            base.Controls.Add(this.btn_Enter);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txt_number1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_sbtsmsnumber";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت شماره پنل وب سرویس";
            base.Load += new EventHandler(this.Frm_sbtsmsnumber_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_sbtsmsnumber_KeyDown);
            this.btn_Enter.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_number5_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }
    }
}

