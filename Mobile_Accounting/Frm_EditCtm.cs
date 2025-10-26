namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_EditCtm : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private CheckBox chk_Blacklist;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private RadioButton rdb_company;
        private RadioButton rdb_female;
        private RadioButton rdb_male;
        private string string_0;
        private string string_1;
        private TextBox txt_Address;
        private TextBox txt_CtmID;
        private TextBox txt_Family;
        private TextBox txt_Name;
        private TextBox txt_Phone;

        public Frm_EditCtm()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "";
            this.string_1 = "False";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            if ((this.txt_Family.Text == "") | (this.txt_Phone.Text == ""))
            {
                MessageBox.Show("لطفا فیلدهای ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    bool flag = this.chk_Blacklist.Checked;
                    string str = "";
                    if (this.rdb_male.Checked)
                    {
                        str = "آقای";
                    }
                    if (this.rdb_female.Checked)
                    {
                        str = "خانم";
                    }
                    if (this.rdb_company.Checked)
                    {
                        str = "شرکت";
                        this.txt_Family.Text = "";
                    }
                    new Class13.Class14().method_0(string.Concat(new object[] { "update Customers set FName= N'", this.txt_Name.Text, "',LName= N'", this.txt_Family.Text, "',Text1= N'", str, "',TPhone='", this.txt_Phone.Text, "',Address= N'", this.txt_Address.Text, "',Tick1= N'", flag, "' WHERE ID=", int.Parse(this.txt_CtmID.Text) }));
                    try
                    {
                        string str2 = this.txt_Name.Text + " " + this.txt_Family.Text;
                        using (SqlConnection connection = new SqlConnection(Class2.string_1))
                        {
                            SqlCommand command = new SqlCommand(string.Concat(new object[] { "UPDATE Orders SET Ctm_FullName = N'", str2, "' WHERE Ctm_ID=N'", int.Parse(this.txt_CtmID.Text), "'  ; " }), connection);
                            connection.Open();
                            command.ExecuteNonQuery();
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در آپدیت نام مشتری در سفارشات");
                    }
                    PersianCalendar calendar = new PersianCalendar();
                    string str3 = "";
                    string str4 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str3 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str4 = "0";
                    }
                    string str5 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str3, calendar.GetMonth(DateTime.Now), "/", str4, calendar.GetDayOfMonth(DateTime.Now) });
                    string str6 = DateTime.Now.ToString("T");
                    string str7 = "ویرایش اطلاعات مشتری با کد " + this.txt_CtmID.Text;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                    MessageBox.Show("عمليات ویرایش با موفقيت انجام گرديد");
                    base.Close();
                }
                catch
                {
                    MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void chk_Blacklist_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chk_Blacklist.Checked)
            {
                this.chk_Blacklist.ForeColor = Color.Red;
            }
            else
            {
                this.chk_Blacklist.ForeColor = Color.DimGray;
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

        private void Frm_EditCtm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_EditCtm_Load(object sender, EventArgs e)
        {
            if (this.string_0 == "آقای")
            {
                this.rdb_male.Checked = true;
            }
            if (this.string_0 == "خانم")
            {
                this.rdb_female.Checked = true;
            }
            if (this.string_0 == "شرکت")
            {
                this.rdb_company.Checked = true;
            }
            if (this.string_1 == "True")
            {
                this.chk_Blacklist.Checked = true;
                this.chk_Blacklist.ForeColor = Color.Red;
            }
            else
            {
                this.chk_Blacklist.Checked = false;
                this.chk_Blacklist.ForeColor = Color.DimGray;
            }
        }

        private void InitializeComponent()
        {
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.groupBox1 = new GroupBox();
            this.rdb_company = new RadioButton();
            this.rdb_female = new RadioButton();
            this.rdb_male = new RadioButton();
            this.txt_CtmID = new TextBox();
            this.label5 = new Label();
            this.txt_Address = new TextBox();
            this.txt_Phone = new TextBox();
            this.txt_Family = new TextBox();
            this.txt_Name = new TextBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.chk_Blacklist = new CheckBox();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x222, 0x48);
            this.label1.Name = "label1";
            this.label1.Size = new Size(30, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x14b, 0x49);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x54, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "*نام خانوادگی:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x89, 0x4a);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x2c, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "*تلفن:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x220, 0x69);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x2d, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "آدرس:";
            this.groupBox1.Controls.Add(this.rdb_company);
            this.groupBox1.Controls.Add(this.rdb_female);
            this.groupBox1.Controls.Add(this.rdb_male);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Address);
            this.groupBox1.Controls.Add(this.txt_Phone);
            this.groupBox1.Controls.Add(this.txt_Family);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(2, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x270, 0x89);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "اطلاعات مشتری";
            this.rdb_company.AutoSize = true;
            this.rdb_company.Location = new Point(0xd7, 0x24);
            this.rdb_company.Name = "rdb_company";
            this.rdb_company.Size = new Size(60, 0x19);
            this.rdb_company.TabIndex = 8;
            this.rdb_company.TabStop = true;
            this.rdb_company.Text = "شرکت";
            this.rdb_company.UseVisualStyleBackColor = true;
            this.rdb_company.CheckedChanged += new EventHandler(this.rdb_company_CheckedChanged);
            this.rdb_female.AutoSize = true;
            this.rdb_female.Location = new Point(0x120, 0x24);
            this.rdb_female.Name = "rdb_female";
            this.rdb_female.Size = new Size(50, 0x19);
            this.rdb_female.TabIndex = 3;
            this.rdb_female.TabStop = true;
            this.rdb_female.Text = "خانم";
            this.rdb_female.UseVisualStyleBackColor = true;
            this.rdb_male.AutoSize = true;
            this.rdb_male.Location = new Point(0x161, 0x24);
            this.rdb_male.Name = "rdb_male";
            this.rdb_male.Size = new Size(50, 0x19);
            this.rdb_male.TabIndex = 2;
            this.rdb_male.TabStop = true;
            this.rdb_male.Text = "آقای";
            this.rdb_male.UseVisualStyleBackColor = true;
            this.txt_CtmID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(0x1a8, 0x24);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.ReadOnly = true;
            this.txt_CtmID.Size = new Size(0x7a, 0x1c);
            this.txt_CtmID.TabIndex = 1;
            this.txt_CtmID.TabStop = false;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x224, 0x25);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x3f, 0x15);
            this.label5.TabIndex = 5;
            this.label5.Text = "کد مشتری:";
            this.txt_Address.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Address.Location = new Point(11, 0x68);
            this.txt_Address.Name = "txt_Address";
            this.txt_Address.Size = new Size(0x217, 0x1c);
            this.txt_Address.TabIndex = 7;
            this.txt_Address.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Phone.Location = new Point(11, 70);
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.RightToLeft = RightToLeft.No;
            this.txt_Phone.Size = new Size(0x7e, 30);
            this.txt_Phone.TabIndex = 6;
            this.txt_Phone.TextAlign = HorizontalAlignment.Center;
            this.txt_Phone.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_Family.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Family.Location = new Point(0xbb, 70);
            this.txt_Family.Name = "txt_Family";
            this.txt_Family.Size = new Size(0x8e, 0x1c);
            this.txt_Family.TabIndex = 5;
            this.txt_Family.TextAlign = HorizontalAlignment.Center;
            this.txt_Family.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0x1a8, 70);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0x7a, 0x1c);
            this.txt_Name.TabIndex = 4;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(13, 0x92);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x68, 0x92);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 8;
            this.btn_Sbt.Text = "ذخیره";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.chk_Blacklist.AutoSize = true;
            this.chk_Blacklist.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chk_Blacklist.Location = new Point(0x21b, 0x95);
            this.chk_Blacklist.Name = "chk_Blacklist";
            this.chk_Blacklist.Size = new Size(0x53, 0x19);
            this.chk_Blacklist.TabIndex = 10;
            this.chk_Blacklist.Text = "لیست سیاه";
            this.chk_Blacklist.UseVisualStyleBackColor = true;
            this.chk_Blacklist.CheckedChanged += new EventHandler(this.chk_Blacklist_CheckedChanged);
            base.AcceptButton = this.btn_Sbt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x275, 0xb7);
            base.ControlBox = false;
            base.Controls.Add(this.chk_Blacklist);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_EditCtm";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش مشتری";
            base.Load += new EventHandler(this.Frm_EditCtm_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_EditCtm_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void rdb_company_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_company.Checked)
            {
                this.txt_Family.Text = "-";
                this.txt_Family.Enabled = false;
                this.txt_Name.Focus();
            }
        }

        private void txt_Name_Enter(object sender, EventArgs e)
        {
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

        public string DataAddress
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

        public string Datablacklist1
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

        public string DataCtmsex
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

        public string String_0
        {
            get
            {
                return this.txt_CtmID.Text;
            }
            set
            {
                this.txt_CtmID.Text = value;
            }
        }

        public string String_1
        {
            get
            {
                return this.txt_Name.Text;
            }
            set
            {
                this.txt_Name.Text = value;
            }
        }

        public string String_2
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

        public string String_3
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
    }
}

