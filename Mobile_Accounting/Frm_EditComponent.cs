namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_EditComponent : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private Label FpJreeebgpl;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private int int_0;
        private int int_1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label9;
        private Label lbl_Makhfi;
        private Label lbl_MakhfiP;
        private TextBox txt_ComID;
        private TextBox txt_Count;
        private TextBox txt_Date;
        private TextBox txt_Name;
        private TextBox txt_PPrice;
        private Label txt_Shop;
        private TextBox txt_SPrice;

        public Frm_EditComponent()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if ((((((this.txt_Name.Text == "") | (this.txt_Count.Text == "")) | (this.txt_Shop.Text == "")) | (this.txt_PPrice.Text == "")) | (this.txt_SPrice.Text == "")) | (this.cmb_Model.Text == ""))
            {
                MessageBox.Show("لطفا تمامی فیلدها را کامل نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    string str = this.txt_PPrice.Text.Replace(",", string.Empty).Trim();
                    string str2 = this.txt_SPrice.Text.Replace(",", string.Empty).Trim();
                    int num = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.cmb_Model.Text + "'"));
                    new Class13.Class14();
                    int num2 = 0;
                    int num3 = 0;
                    do
                    {
                        num2++;
                        SqlTransaction transaction = null;
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command = new SqlCommand {
                            Connection = connection
                        };
                        connection.Open();
                        transaction = connection.BeginTransaction(IsolationLevel.Serializable);
                        SqlDataReader reader = null;
                        try
                        {
                            int num4 = 0;
                            reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where id= N'" + int.Parse(this.txt_ComID.Text) + "'", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                num4 = Convert.ToInt32(reader["Com_Count"]);
                            }
                            reader.Close();
                            if (num4 != this.int_1)
                            {
                                int num5 = Convert.ToInt32(this.int_1) - Convert.ToInt32(this.txt_Count.Text);
                                this.txt_Count.Text = (num4 - num5).ToString();
                            }
                            command.CommandText = string.Concat(new object[] { "update Component set Com_Name= N'", this.txt_Name.Text, "',Com_Count= '", this.txt_Count.Text, "',Com_Shop= N'", this.txt_Shop.Text, "',Com_PPrice='", str, "',Com_SPrice='", str2, "',Number1='", num, "' WHERE ID=", int.Parse(this.txt_ComID.Text) });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            transaction.Commit();
                            num3 = 1;
                            connection.Close();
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
                            string str7 = "ویرایش قطعه/کالا با کد " + this.txt_ComID.Text;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str5 + "', N'" + str6 + "', N'" + str7 + "' )");
                            MessageBox.Show("عمليات ویرایش با موفقيت انجام گرديد");
                            base.Close();
                        }
                        catch (Exception exception)
                        {
                            try
                            {
                                if (transaction != null)
                                {
                                    transaction.Rollback();
                                }
                            }
                            catch
                            {
                            }
                            connection.Close();
                            if (num2 > 5)
                            {
                                num3 = 1;
                                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num3 == 0);
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                }
            }
        }

        private void CwcreYnMtex(object sender, EventArgs e)
        {
            base.Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_EditComponent_Load(object sender, EventArgs e)
        {
            this.txt_Count.MaxLength = 6;
            this.txt_PPrice.MaxLength = 0x13;
            this.txt_SPrice.MaxLength = 0x13;
            try
            {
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
                this.txt_Date.Text = str3;
                this.int_1 = Convert.ToInt32(this.txt_Count.Text);
                string str4 = "";
                this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
                try
                {
                    str4 = this.class2_0.method_5("SELECT Groupname FROM Comgroup where id= N'" + this.int_0 + "'");
                }
                catch
                {
                }
                this.cmb_Model.Text = str4;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }

        private void InitializeComponent()
        {
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_Date = new TextBox();
            this.label6 = new Label();
            this.txt_Name = new TextBox();
            this.txt_Count = new TextBox();
            this.txt_PPrice = new TextBox();
            this.txt_SPrice = new TextBox();
            this.groupBox1 = new GroupBox();
            this.txt_Shop = new Label();
            this.label9 = new Label();
            this.FpJreeebgpl = new Label();
            this.cmb_Model = new ComboBox();
            this.txt_ComID = new TextBox();
            this.lbl_Makhfi = new Label();
            this.lbl_MakhfiP = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xb8, 0x83);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x35, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام قطعه";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xb8, 0xc5);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x3a, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "منبع خرید";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xb8, 0xa5);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x23, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "تعداد";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xb8, 0xe5);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x40, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "قیمت خرید";
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0xb8, 0x108);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x47, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "قیمت فروش";
            this.txt_Date.Location = new Point(5, 0x13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x68, 0x1c);
            this.txt_Date.TabIndex = 5;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x71, 0x15);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x24, 0x1a);
            this.label6.TabIndex = 6;
            this.label6.Text = "تاریخ";
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(5, 0x80);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0xad, 0x1c);
            this.txt_Name.TabIndex = 1;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(5, 160);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.RightToLeft = RightToLeft.No;
            this.txt_Count.Size = new Size(0xad, 30);
            this.txt_Count.TabIndex = 2;
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.TextChanged += new EventHandler(this.txt_Count_TextChanged);
            this.txt_Count.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_SPrice_KeyPress);
            this.txt_PPrice.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_PPrice.Location = new Point(5, 0xe2);
            this.txt_PPrice.Name = "txt_PPrice";
            this.txt_PPrice.RightToLeft = RightToLeft.No;
            this.txt_PPrice.Size = new Size(0xad, 30);
            this.txt_PPrice.TabIndex = 4;
            this.txt_PPrice.TextAlign = HorizontalAlignment.Center;
            this.txt_PPrice.TextChanged += new EventHandler(this.TbEreamfFuR);
            this.txt_PPrice.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_PPrice.KeyPress += new KeyPressEventHandler(this.txt_SPrice_KeyPress);
            this.txt_SPrice.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SPrice.Location = new Point(5, 260);
            this.txt_SPrice.Name = "txt_SPrice";
            this.txt_SPrice.RightToLeft = RightToLeft.No;
            this.txt_SPrice.Size = new Size(0xad, 30);
            this.txt_SPrice.TabIndex = 5;
            this.txt_SPrice.TextAlign = HorizontalAlignment.Center;
            this.txt_SPrice.TextChanged += new EventHandler(this.txt_SPrice_TextChanged);
            this.txt_SPrice.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_SPrice.KeyPress += new KeyPressEventHandler(this.txt_SPrice_KeyPress);
            this.groupBox1.Controls.Add(this.txt_Shop);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.FpJreeebgpl);
            this.groupBox1.Controls.Add(this.cmb_Model);
            this.groupBox1.Controls.Add(this.txt_ComID);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_SPrice);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_PPrice);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_Count);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(7, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x111, 310);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.txt_Shop.BackColor = Color.MintCream;
            this.txt_Shop.BorderStyle = BorderStyle.FixedSingle;
            this.txt_Shop.Cursor = Cursors.Hand;
            this.txt_Shop.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Shop.ForeColor = Color.Black;
            this.txt_Shop.Location = new Point(5, 0xc5);
            this.txt_Shop.Name = "txt_Shop";
            this.txt_Shop.Size = new Size(0xad, 0x1a);
            this.txt_Shop.TabIndex = 0x35;
            this.txt_Shop.Text = "انتخاب طرف حساب(کلیک کنید)";
            this.txt_Shop.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_Shop.Click += new EventHandler(this.txt_Shop_Click);
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0xb8, 0x63);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x31, 0x15);
            this.label9.TabIndex = 0x34;
            this.label9.Text = "سرفصل";
            this.FpJreeebgpl.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.FpJreeebgpl.Location = new Point(0xb8, 0x43);
            this.FpJreeebgpl.Name = "label7";
            this.FpJreeebgpl.Size = new Size(0x47, 0x15);
            this.FpJreeebgpl.TabIndex = 8;
            this.FpJreeebgpl.Text = "کد قطعه/کالا";
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(5, 0x5f);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xad, 0x1d);
            this.cmb_Model.TabIndex = 0x33;
            this.txt_ComID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComID.Location = new Point(5, 0x3e);
            this.txt_ComID.Name = "txt_ComID";
            this.txt_ComID.ReadOnly = true;
            this.txt_ComID.Size = new Size(0xad, 0x1c);
            this.txt_ComID.TabIndex = 7;
            this.txt_ComID.TabStop = false;
            this.txt_ComID.TextAlign = HorizontalAlignment.Center;
            this.lbl_Makhfi.AutoSize = true;
            this.lbl_Makhfi.Location = new Point(0x30, 0x178);
            this.lbl_Makhfi.Name = "lbl_Makhfi";
            this.lbl_Makhfi.Size = new Size(13, 13);
            this.lbl_Makhfi.TabIndex = 3;
            this.lbl_Makhfi.Text = "0";
            this.lbl_MakhfiP.AutoSize = true;
            this.lbl_MakhfiP.Location = new Point(0x94, 0x178);
            this.lbl_MakhfiP.Name = "lbl_MakhfiP";
            this.lbl_MakhfiP.Size = new Size(13, 13);
            this.lbl_MakhfiP.TabIndex = 4;
            this.lbl_MakhfiP.Text = "0";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x31, 0x13f);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 7;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.CwcreYnMtex);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(140, 0x13f);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 6;
            this.btn_Sabt.Text = "ذخیره";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x11f, 0x165);
            base.ControlBox = false;
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.lbl_MakhfiP);
            base.Controls.Add(this.lbl_Makhfi);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_EditComponent";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ویرایش قطعه/کالا";
            base.Load += new EventHandler(this.Frm_EditComponent_Load);
            base.KeyDown += new KeyEventHandler(this.OidrenopCoI);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, EventArgs e)
        {
            this.txt_Name.SelectAll();
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void OidrenopCoI(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void TbEreamfFuR(object sender, EventArgs e)
        {
            if (!this.txt_PPrice.Text.Contains("-") && (this.txt_PPrice.Text != string.Empty))
            {
                this.txt_PPrice.Text = string.Format("{0:N0}", double.Parse(this.txt_PPrice.Text.Replace(",", "")));
                this.txt_PPrice.Select(this.txt_PPrice.TextLength, 0);
            }
        }

        private void txt_Count_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_Shop_Click(object sender, EventArgs e)
        {
            string text = this.txt_Shop.Text;
            Class1.string_2 = "";
            Class1.string_1 = "NO";
            new Frm_Selectctm().ShowDialog();
            if (Class1.string_2 != "")
            {
                this.txt_Shop.Text = Class1.string_2;
            }
            else
            {
                Class1.string_2 = text;
            }
        }

        private void txt_SPrice_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_Count.SelectAll();
            this.txt_PPrice.SelectAll();
            this.txt_SPrice.SelectAll();
        }

        private void txt_SPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_SPrice_TextChanged(object sender, EventArgs e)
        {
            this.txt_PPrice.Text.Replace(",", string.Empty).Trim();
            if (!this.txt_SPrice.Text.Contains("-") && (this.txt_SPrice.Text != string.Empty))
            {
                this.txt_SPrice.Text = string.Format("{0:N0}", double.Parse(this.txt_SPrice.Text.Replace(",", "")));
                this.txt_SPrice.Select(this.txt_SPrice.TextLength, 0);
            }
        }

        public string DataComCount
        {
            get
            {
                return this.txt_Count.Text;
            }
            set
            {
                this.txt_Count.Text = value;
            }
        }

        public string DataComID
        {
            get
            {
                return this.txt_ComID.Text;
            }
            set
            {
                this.txt_ComID.Text = value;
            }
        }

        public string DataComName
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

        public string DataDate
        {
            get
            {
                return this.txt_Date.Text;
            }
            set
            {
                this.txt_Date.Text = value;
            }
        }

        public string DataMakhfiC
        {
            get
            {
                return this.lbl_Makhfi.Text;
            }
            set
            {
                this.lbl_Makhfi.Text = value;
            }
        }

        public string DataMakhfiP
        {
            get
            {
                return this.lbl_MakhfiP.Text;
            }
            set
            {
                this.lbl_MakhfiP.Text = value;
            }
        }

        public int Datasarfasl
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

        public string DataShop
        {
            get
            {
                return this.txt_Shop.Text;
            }
            set
            {
                this.txt_Shop.Text = value;
            }
        }

        public string String_0
        {
            get
            {
                return this.txt_PPrice.Text;
            }
            set
            {
                this.txt_PPrice.Text = value;
            }
        }

        public string String_1
        {
            get
            {
                return this.txt_SPrice.Text;
            }
            set
            {
                this.txt_SPrice.Text = value;
            }
        }
    }
}

