namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Personel : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private int int_0;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txt_Address;
        private TextBox txt_Family;
        private TextBox txt_Phone;
        private TextBox txt_Semat;

        public Frm_Personel()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_Family.Text == "") | (this.txt_Phone.Text == ""))
                {
                    MessageBox.Show("لطفا فیلدهای ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else if (this.int_0 > 0)
                {
                    Class1.string_7 = "";
                    new Class13.Class14().method_0(string.Concat(new object[] { "update IDFaktorfar set Ctm_Name= N'", this.txt_Family.Text, "',Ctm_Phone= N'", this.txt_Phone.Text, "',Sales_Date= N'", this.txt_Semat.Text, "',Payment_Date='", this.txt_Address.Text, "' WHERE ID=", this.int_0 }));
                    if (Class1.string_7 == "1")
                    {
                        MessageBox.Show("خطا ثبت انجام نشد");
                        return;
                    }
                    MessageBox.Show("عمليات ویرایش با موفقيت انجام گرديد");
                    base.Close();
                }
                else
                {
                    this.class2_0.method_1("insert into IDFaktorfar (Ctm_Name, Ctm_Phone, Sales_Date, Payment_Date) VALUES (N'" + this.txt_Family.Text + "', N'" + this.txt_Phone.Text + "', '" + this.txt_Semat.Text + "', N'" + this.txt_Address.Text + "')");
                    MessageBox.Show("ثبت پرسنل جدید با موفقيت انجام گرديد");
                }
                this.txt_Family.Text = "";
                this.txt_Phone.Text = "";
                this.txt_Address.Text = "";
                this.txt_Semat.Text = "";
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_Personel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Personel_Load(object sender, EventArgs e)
        {
            this.txt_Family.Focus();
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Personel));
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_Semat = new TextBox();
            this.label5 = new Label();
            this.txt_Address = new TextBox();
            this.txt_Phone = new TextBox();
            this.txt_Family = new TextBox();
            this.btn_Sabt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.groupBox1.SuspendLayout();
            this.btn_Sabt.BeginInit();
            this.btn_Enseraf.BeginInit();
            base.SuspendLayout();
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x1f6, 0x16);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x6d, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "*نام و نام خانوادگی:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x1f5, 0x38);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x2c, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "*تلفن:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x10d, 0x16);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x29, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "آدرس:";
            this.groupBox1.Controls.Add(this.txt_Semat);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Address);
            this.groupBox1.Controls.Add(this.txt_Phone);
            this.groupBox1.Controls.Add(this.txt_Family);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(3, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x26d, 130);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.txt_Semat.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Semat.Location = new Point(320, 0x58);
            this.txt_Semat.Name = "txt_Semat";
            this.txt_Semat.Size = new Size(0xb5, 0x1d);
            this.txt_Semat.TabIndex = 3;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x1f5, 0x5c);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x2a, 0x15);
            this.label5.TabIndex = 8;
            this.label5.Text = "سمت:";
            this.txt_Address.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Address.Location = new Point(6, 0x12);
            this.txt_Address.Multiline = true;
            this.txt_Address.Name = "txt_Address";
            this.txt_Address.Size = new Size(0x106, 0x63);
            this.txt_Address.TabIndex = 4;
            this.txt_Address.Enter += new EventHandler(this.txt_Family_Enter);
            this.txt_Phone.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Phone.Location = new Point(320, 0x35);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.RightToLeft = RightToLeft.No;
            this.txt_Phone.Size = new Size(0xb5, 0x1d);
            this.txt_Phone.TabIndex = 2;
            this.txt_Phone.TextAlign = HorizontalAlignment.Right;
            this.txt_Phone.Enter += new EventHandler(this.txt_Family_Enter);
            this.txt_Phone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_Family.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Family.Location = new Point(320, 0x12);
            this.txt_Family.Name = "txt_Family";
            this.txt_Family.Size = new Size(0xb5, 0x1d);
            this.txt_Family.TabIndex = 1;
            this.txt_Family.Enter += new EventHandler(this.txt_Family_Enter);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x13d, 0x93);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 5;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xe4, 0x93);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 6;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x274, 0xba);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            this.DoubleBuffered = true;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Personel";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت پرسنل تعمیرگاه";
            base.Load += new EventHandler(this.Frm_Personel_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Personel_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Sabt.EndInit();
            this.btn_Enseraf.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_Family_Enter(object sender, EventArgs e)
        {
            this.txt_Family.SelectAll();
            this.txt_Phone.SelectAll();
            this.txt_Address.SelectAll();
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        public string Datapersonaladdress
        {
            get
            {
                return this.txt_Address.Text;
            }
            set
            {
                this.txt_Address.Text = value;
            }
        }

        public int Datapersonalid
        {
            get
            {
                return this.int_0;
            }
            set
            {
                this.int_0 = value;
            }
        }

        public string Datapersonalname
        {
            get
            {
                return this.txt_Family.Text;
            }
            set
            {
                this.txt_Family.Text = value;
            }
        }

        public string Datapersonalphone
        {
            get
            {
                return this.txt_Phone.Text;
            }
            set
            {
                this.txt_Phone.Text = value;
            }
        }

        public string Datapersonalsemat
        {
            get
            {
                return this.txt_Semat.Text;
            }
            set
            {
                this.txt_Semat.Text = value;
            }
        }
    }
}

