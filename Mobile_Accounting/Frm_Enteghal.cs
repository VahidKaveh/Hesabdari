namespace Mobile_Accounting
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_Enteghal : Form
    {
        private RadButton btn_Deposit;
        private RadButton btn_exit;
        private Class2 class2_0;
        private ComboBox cmb_cash1;
        private double double_0;
        private double double_1;
        private GroupBox groupBox1;
        private GroupBox groupBox7;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label lbl_rprname;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private TextBox txt_Amount;
        private TextBox txt_Barpass;
        private TextBox txt_Cash;

        public Frm_Enteghal()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_1 = "";
            this.string_2 = "";
            this.InitializeComponent();
        }

        private void btn_Deposit_Click(object sender, EventArgs e)
        {
            try
            {
                string str2 = this.method_0(this.txt_Barpass.Text + this.class2_0.method_5("SELECT Text2 FROM Shop where ID = 1 "));
                str2 = this.method_0(str2);
                if (this.class2_0.method_5("SELECT BarPass FROM Shop where ID = 1 ") != str2)
                {
                    MessageBox.Show("رمز برداشت وجه صحیح نمی باشد");
                    this.txt_Barpass.Focus();
                    this.txt_Barpass.SelectAll();
                }
                else if ((this.txt_Amount.Text == "") | (this.txt_Amount.Text == "0"))
                {
                    MessageBox.Show("لطفا مبلغ انتقال را وارد نمایید");
                }
                else if (this.cmb_cash1.Text == "")
                {
                    MessageBox.Show("لطفا تعمیرکار مورد نظر را انتخاب نمایید");
                }
                else
                {
                    int num = 0;
                    int num2 = 0;
                    do
                    {
                        num++;
                        SqlTransaction transaction = null;
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command = new SqlCommand {
                            Connection = connection
                        };
                        connection.Open();
                        transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                        SqlDataReader reader = null;
                        try
                        {
                            reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                this.string_0 = reader["TMoney"].ToString();
                            }
                            reader.Close();
                            this.double_0 = Convert.ToDouble(this.string_0);
                            this.txt_Cash.Text = this.string_0;
                            string str4 = this.txt_Cash.Text.Replace(",", string.Empty).Trim();
                            string str5 = this.txt_Amount.Text.Replace(",", string.Empty).Trim();
                            double num3 = Convert.ToDouble(str4) - Convert.ToDouble(str5);
                            if (num3 < 0.0)
                            {
                                num2 = 1;
                                try
                                {
                                    transaction.Rollback();
                                }
                                catch
                                {
                                }
                                connection.Close();
                                MessageBox.Show("مبلغ وارد شده بیشتر از موجودی قابل برداشت صندوق است");
                                return;
                            }
                            if (this.cmb_cash1.Text != null)
                            {
                                this.string_3 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where FName + ' ' + LName= N'" + this.cmb_cash1.Text + "'");
                                string str6 = "";
                                reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_3 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    str6 = reader["TMoney"].ToString();
                                }
                                reader.Close();
                                this.double_1 = Convert.ToDouble(str6);
                                if (this.double_1 >= 0.0)
                                {
                                    double num4 = this.double_0 - Convert.ToDouble(str5);
                                    double num5 = this.double_1 + Convert.ToDouble(str5);
                                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num4) + "'  WHERE ID= 1 ";
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num5) + "'  WHERE ID= " + this.string_3;
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                    transaction.Commit();
                                    num2 = 1;
                                    connection.Close();
                                    string str7 = "برداشت از صندوق( انتقال به " + this.lbl_rprname.Text + ")";
                                    this.class2_0.method_1("insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'" + this.string_1 + "', N'" + this.string_2 + "', '" + str7 + "', '" + str5 + "', '3' )");
                                    MessageBox.Show("وجه مورد نظر با موفقیت به صندوق تعمیرکار مورد نظر انتقال یافت");
                                    base.Close();
                                }
                                else
                                {
                                    transaction.Commit();
                                    num2 = 1;
                                    connection.Close();
                                    MessageBox.Show("موجودی این صندوق منفی است و شما قادر به انتقال وجه به آن نیستید");
                                }
                            }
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
                            if (num > 5)
                            {
                                num2 = 1;
                                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num2 == 0);
                }
            }
            catch
            {
                MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }

        private void btn_exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void cmb_cash1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.cmb_cash1.Text != null)
                {
                    this.string_3 = this.class2_0.method_5("SELECT Cash1 FROM Repairman where FName + ' ' + LName= N'" + this.cmb_cash1.Text + "'");
                    this.lbl_rprname.Text = "صندوق شماره " + this.string_3;
                }
            }
            catch
            {
                MessageBox.Show("انتخاب تعمیرکار انجام نشد.لطفا برنامه را ببندید و دوباره عملیات را انجام دهید");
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

        private void Frm_Enteghal_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Enteghal_Load(object sender, EventArgs e)
        {
            this.txt_Amount.MaxLength = 0x13;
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
            this.string_1 = str3;
            this.string_2 = DateTime.Now.ToString("T");
            string str4 = "0";
            string str5 = "0";
            double num3 = 0.0;
            double num5 = 0.0;
            try
            {
                if (Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM LiabilityCredit ")) == 0)
                {
                    str4 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 2, "' Or Type = '", 13, "' Or Type = '", 4, "' Or Type = '", 20, "' " }));
                    str5 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 1, "' Or Type = '", 3, "' Or Type = '", 9, "' Or Type = '", 0x63, "' Or Type = '", 10, "'  " }));
                    if ((str4 == "") | (str4 == null))
                    {
                        str4 = "0";
                    }
                    if ((str5 == "") | (str5 == null))
                    {
                        str5 = "0";
                    }
                    num3 = Convert.ToDouble(str4);
                    num5 = Convert.ToDouble(str5) - num3;
                    string str6 = "99999";
                    double num7 = 0.0;
                    double num8 = Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                    try
                    {
                        num7 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(TMoney) FROM Cash1 where Number1=N'" + str6 + "'"));
                    }
                    catch (Exception)
                    {
                        num7 = 0.0;
                    }
                    double num9 = (num5 - num8) - num7;
                    if (num9 > 0.0)
                    {
                        this.class2_0.method_1(string.Concat(new object[] { "insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'", this.string_1, "', N'", this.string_2, "', 'جمع کل برداشت ها قبل از آپدیت به نسخه 8.0.0 ', '", num9, "', '2' )" }));
                    }
                    if (num9 < 0.0)
                    {
                        num9 *= -1.0;
                        this.class2_0.method_1(string.Concat(new object[] { "insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'", this.string_1, "', N'", this.string_2, "', 'جمع کل واریزها قبل از آپدیت به نسخه 8.0.0 ', '", num9, "', '1' )" }));
                    }
                    if (num9 == 0.0)
                    {
                        this.class2_0.method_1(string.Concat(new object[] { "insert into LiabilityCredit (Payment_Date, Receipt_Date, Ctm_fullname, Amount,Ctm_ID) VALUES (N'", this.string_1, "', N'", this.string_2, "', 'جمع کل واریزها قبل از آپدیت به نسخه 8.0.0 ', '", num9, "', '1' )" }));
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "     خطا در محاسبه واریزی های قبلی");
                base.Close();
                return;
            }
            try
            {
                this.class2_0.method_3("SELECT FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_cash1);
                double num10 = Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                this.string_0 = num10.ToString();
                this.double_0 = Convert.ToDouble(this.string_0);
                if (num10 < 0.0)
                {
                    this.txt_Cash.Text = "0";
                }
                else
                {
                    this.txt_Cash.Text = this.string_0;
                }
            }
            catch
            {
                MessageBox.Show("خطای غیر منتظره.لطفا برنامه را ببندید و دوباره عملیات را انجام دهید");
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Enteghal));
            this.groupBox1 = new GroupBox();
            this.cmb_cash1 = new ComboBox();
            this.label4 = new Label();
            this.txt_Amount = new TextBox();
            this.label2 = new Label();
            this.txt_Cash = new TextBox();
            this.label1 = new Label();
            this.groupBox7 = new GroupBox();
            this.lbl_rprname = new Label();
            this.txt_Barpass = new TextBox();
            this.label3 = new Label();
            this.btn_exit = new RadButton();
            this.btn_Deposit = new RadButton();
            this.groupBox1.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.btn_exit.BeginInit();
            this.btn_Deposit.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.cmb_cash1);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_Amount);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_Cash);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.groupBox7);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x152, 0xae);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new EventHandler(this.groupBox1_Enter);
            this.cmb_cash1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_cash1.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.cmb_cash1.FormattingEnabled = true;
            this.cmb_cash1.Items.AddRange(new object[] { "2", "3", "4", "5", "6", "7", "8", "9", "10" });
            this.cmb_cash1.Location = new Point(12, 0x57);
            this.cmb_cash1.Name = "cmb_cash1";
            this.cmb_cash1.Size = new Size(0x99, 0x1c);
            this.cmb_cash1.TabIndex = 6;
            this.cmb_cash1.SelectedIndexChanged += new EventHandler(this.cmb_cash1_SelectedIndexChanged);
            this.label4.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.label4.Location = new Point(170, 90);
            this.label4.Name = "label4";
            this.label4.Size = new Size(90, 0x15);
            this.label4.TabIndex = 5;
            this.label4.Text = "انتخاب تعمیرکار:";
            this.txt_Amount.BackColor = Color.White;
            this.txt_Amount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Amount.Location = new Point(12, 0x33);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.Size = new Size(0x99, 30);
            this.txt_Amount.TabIndex = 1;
            this.txt_Amount.Text = "0";
            this.txt_Amount.TextAlign = HorizontalAlignment.Center;
            this.txt_Amount.TextChanged += new EventHandler(this.txt_Amount_TextChanged);
            this.txt_Amount.KeyPress += new KeyPressEventHandler(this.txt_Amount_KeyPress);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xab, 0x37);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x41, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "مبلغ انتقال:";
            this.txt_Cash.BackColor = SystemColors.Control;
            this.txt_Cash.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cash.Location = new Point(12, 0x10);
            this.txt_Cash.Name = "txt_Cash";
            this.txt_Cash.ReadOnly = true;
            this.txt_Cash.RightToLeft = RightToLeft.No;
            this.txt_Cash.Size = new Size(0x98, 30);
            this.txt_Cash.TabIndex = 2;
            this.txt_Cash.TabStop = false;
            this.txt_Cash.TextAlign = HorizontalAlignment.Center;
            this.txt_Cash.TextChanged += new EventHandler(this.txt_Cash_TextChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(170, 0x13);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x9c, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "موجودی قابل برداشت صندوق:";
            this.groupBox7.Controls.Add(this.lbl_rprname);
            this.groupBox7.Location = new Point(0x15, 0x75);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0x85, 0x29);
            this.groupBox7.TabIndex = 0x1a;
            this.groupBox7.TabStop = false;
            this.lbl_rprname.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.lbl_rprname.ForeColor = Color.Red;
            this.lbl_rprname.Location = new Point(11, 15);
            this.lbl_rprname.Name = "lbl_rprname";
            this.lbl_rprname.Size = new Size(120, 0x12);
            this.lbl_rprname.TabIndex = 3;
            this.lbl_rprname.TextAlign = ContentAlignment.TopCenter;
            this.txt_Barpass.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Barpass.Location = new Point(0x3b, 0xc0);
            this.txt_Barpass.Name = "txt_Barpass";
            this.txt_Barpass.PasswordChar = '*';
            this.txt_Barpass.Size = new Size(0x89, 0x1c);
            this.txt_Barpass.TabIndex = 2;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xc7, 0xc3);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x5c, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "رمز برداشت وجه:";
            this.btn_exit.Cursor = Cursors.Hand;
            this.btn_exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_exit.Location = new Point(0x3b, 0xe8);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new Size(0x6f, 0x1f);
            this.btn_exit.TabIndex = 4;
            this.btn_exit.Text = "خروج";
            this.btn_exit.Click += new EventHandler(this.btn_exit_Click);
            this.btn_Deposit.Cursor = Cursors.Hand;
            this.btn_Deposit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Deposit.Location = new Point(0xb2, 0xe8);
            this.btn_Deposit.Name = "btn_Deposit";
            this.btn_Deposit.Size = new Size(0x6f, 0x1f);
            this.btn_Deposit.TabIndex = 3;
            this.btn_Deposit.Text = "ثبت";
            this.btn_Deposit.Click += new EventHandler(this.btn_Deposit_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x15c, 0x111);
            base.Controls.Add(this.btn_exit);
            base.Controls.Add(this.btn_Deposit);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.txt_Barpass);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Enteghal";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "انتقال وجه به صندوق تعمیرکاران";
            base.Load += new EventHandler(this.Frm_Enteghal_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Enteghal_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.btn_exit.EndInit();
            this.btn_Deposit.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private string method_0(string string_4)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_4);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void txt_Amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Amount_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Amount.Text.Contains("-") && (this.txt_Amount.Text != string.Empty))
            {
                this.txt_Amount.Text = string.Format("{0:N0}", double.Parse(this.txt_Amount.Text.Replace(",", "")));
                this.txt_Amount.Select(this.txt_Amount.TextLength, 0);
            }
        }

        private void txt_Cash_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Cash.Text.Contains("-") && (this.txt_Cash.Text != string.Empty))
            {
                this.txt_Cash.Text = string.Format("{0:N0}", double.Parse(this.txt_Cash.Text.Replace(",", "")));
                this.txt_Cash.Select(this.txt_Cash.TextLength, 0);
            }
        }
    }
}

