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

    public class Frm_Sarmaye : Form
    {
        private RadButton btn_Deposit;
        private RadButton btn_exit;
        private Class2 class2_0;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private string string_0;
        private string string_1;
        private TextBox txt_Amount;
        private TextBox txt_Cash;
        private TextBox txt_description;
        private TextBox txt_ghabelbar;

        public Frm_Sarmaye()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
        }

        private void btn_Deposit_Click(object sender, EventArgs e)
        {
            if ((this.txt_Amount.Text == "") | (this.txt_Amount.Text == "0"))
            {
                MessageBox.Show("لطفا میزان مبلغ واریزی را وارد نمایید");
            }
            else
            {
                string str = "";
                str = "واریز به صندوق-" + this.txt_description.Text;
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
                        double num3 = 0.0;
                        reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num3 = Convert.ToDouble(reader["TMoney"].ToString());
                        }
                        reader.Close();
                        this.txt_Cash.Text = num3.ToString();
                        if (num3 < 0.0)
                        {
                            this.txt_ghabelbar.Text = "0";
                        }
                        else
                        {
                            this.txt_ghabelbar.Text = this.txt_Cash.Text;
                        }
                        string str2 = this.txt_Cash.Text.Replace(",", string.Empty).Trim();
                        string str3 = this.txt_Amount.Text.Replace(",", string.Empty).Trim();
                        double num4 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                        command.CommandText = "update Cash1 set TMoney='" + Convert.ToString(num4) + "'  WHERE ID= 1 ";
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        double num5 = 0.0;
                        int num6 = 0;
                        reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            num6 = Convert.ToInt32(reader[0]);
                        }
                        reader.Close();
                        if (num6 > 0)
                        {
                            string str4 = "";
                            double num7 = 0.0;
                            try
                            {
                                reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    str4 = reader[0].ToString();
                                }
                                reader.Close();
                                reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str4 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num7 = Convert.ToDouble(reader["Mandeh_Final"]);
                                }
                                reader.Close();
                            }
                            catch
                            {
                                num7 = 0.0;
                            }
                            num5 = (Convert.ToDouble(str3) - Convert.ToDouble(0)) + Convert.ToDouble(num7);
                        }
                        command.CommandText = string.Concat(new object[] { "insert into CashAccount (Date_1, Ctm_ID, ForB, Amount,Ctm_FullName, Bestankar,Mandeh_Final, Type, Tick1) VALUES (N'", this.string_0, "', N'-3', '", str, "', '", str3, "', 'تراکنش صندوق', '0', '", num5, "', '", 10, "', '", 0, "' )" });
                        command.Transaction = transaction;
                        command.ExecuteNonQuery();
                        transaction.Commit();
                        num2 = 1;
                        connection.Close();
                        PersianCalendar calendar = new PersianCalendar();
                        string str5 = "";
                        string str6 = "";
                        int month = calendar.GetMonth(DateTime.Now);
                        int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                        if (month < 10)
                        {
                            str5 = "0";
                        }
                        if (dayOfMonth < 10)
                        {
                            str6 = "0";
                        }
                        string str7 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str5, calendar.GetMonth(DateTime.Now), "/", str6, calendar.GetDayOfMonth(DateTime.Now) });
                        string str8 = DateTime.Now.ToString("T");
                        string str9 = "واریز وجه به صندوق فروشگاه";
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str7 + "', N'" + str8 + "', N'" + str9 + "' )");
                        MessageBox.Show("وجه مورد نظر به صندوق اضافه گردید");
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

        private void btn_exit_Click(object sender, EventArgs e)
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

        private void Frm_Sarmaye_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Sarmaye_Load(object sender, EventArgs e)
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
            this.string_0 = str3;
            this.string_1 = DateTime.Now.ToString("T");
            try
            {
                double num3 = Convert.ToDouble(this.class2_0.method_5("SELECT TMoney FROM Cash1 where ID = 1 "));
                this.txt_Cash.Text = num3.ToString();
                if (num3 < 0.0)
                {
                    this.txt_ghabelbar.Text = "0";
                }
                else
                {
                    this.txt_ghabelbar.Text = this.txt_Cash.Text;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید4648714", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.groupBox1 = new GroupBox();
            this.label4 = new Label();
            this.txt_ghabelbar = new TextBox();
            this.txt_description = new TextBox();
            this.label3 = new Label();
            this.txt_Amount = new TextBox();
            this.label2 = new Label();
            this.txt_Cash = new TextBox();
            this.label1 = new Label();
            this.btn_exit = new RadButton();
            this.btn_Deposit = new RadButton();
            this.groupBox1.SuspendLayout();
            this.btn_exit.BeginInit();
            this.btn_Deposit.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_ghabelbar);
            this.groupBox1.Controls.Add(this.txt_description);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_Amount);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_Cash);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(9, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x15a, 0xab);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new EventHandler(this.groupBox1_Enter);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xd0, 0x83);
            this.label4.Name = "label4";
            this.label4.Size = new Size(60, 0x15);
            this.label4.TabIndex = 60;
            this.label4.Text = "توضیحات:";
            this.txt_ghabelbar.BackColor = SystemColors.Control;
            this.txt_ghabelbar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ghabelbar.Location = new Point(6, 0x34);
            this.txt_ghabelbar.Name = "txt_ghabelbar";
            this.txt_ghabelbar.ReadOnly = true;
            this.txt_ghabelbar.RightToLeft = RightToLeft.No;
            this.txt_ghabelbar.Size = new Size(0xc4, 30);
            this.txt_ghabelbar.TabIndex = 5;
            this.txt_ghabelbar.TabStop = false;
            this.txt_ghabelbar.Text = "0";
            this.txt_ghabelbar.TextAlign = HorizontalAlignment.Center;
            this.txt_ghabelbar.TextChanged += new EventHandler(this.txt_ghabelbar_TextChanged);
            this.txt_description.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_description.Location = new Point(6, 0x7f);
            this.txt_description.Name = "txt_description";
            this.txt_description.Size = new Size(0xc4, 0x1d);
            this.txt_description.TabIndex = 2;
            this.txt_description.Enter += new EventHandler(this.txt_description_Enter);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xcc, 0x37);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x77, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "موجودی قابل برداشت:";
            this.txt_Amount.BackColor = Color.White;
            this.txt_Amount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Amount.Location = new Point(6, 0x5b);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.Size = new Size(0xc4, 30);
            this.txt_Amount.TabIndex = 1;
            this.txt_Amount.Text = "0";
            this.txt_Amount.TextAlign = HorizontalAlignment.Center;
            this.txt_Amount.TextChanged += new EventHandler(this.txt_Amount_TextChanged);
            this.txt_Amount.KeyPress += new KeyPressEventHandler(this.txt_Amount_KeyPress);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xce, 0x5e);
            this.label2.Name = "label2";
            this.label2.Size = new Size(70, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "مبلغ واریزی:";
            this.txt_Cash.BackColor = SystemColors.Control;
            this.txt_Cash.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Cash.Location = new Point(6, 15);
            this.txt_Cash.Name = "txt_Cash";
            this.txt_Cash.ReadOnly = true;
            this.txt_Cash.RightToLeft = RightToLeft.No;
            this.txt_Cash.Size = new Size(0xc4, 30);
            this.txt_Cash.TabIndex = 2;
            this.txt_Cash.TabStop = false;
            this.txt_Cash.Text = "0";
            this.txt_Cash.TextAlign = HorizontalAlignment.Center;
            this.txt_Cash.TextChanged += new EventHandler(this.txt_Cash_TextChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xcd, 0x12);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x6b, 0x15);
            this.label1.TabIndex = 1;
            this.label1.Text = "موجودی کل صندوق:";
            this.btn_exit.Cursor = Cursors.Hand;
            this.btn_exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_exit.Location = new Point(0x40, 0xb7);
            this.btn_exit.Name = "btn_exit";
            this.btn_exit.Size = new Size(0x53, 0x1f);
            this.btn_exit.TabIndex = 4;
            this.btn_exit.Text = "خروج";
            this.btn_exit.Click += new EventHandler(this.btn_exit_Click);
            this.btn_Deposit.Cursor = Cursors.Hand;
            this.btn_Deposit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Deposit.Location = new Point(0x9b, 0xb7);
            this.btn_Deposit.Name = "btn_Deposit";
            this.btn_Deposit.Size = new Size(0x53, 0x1f);
            this.btn_Deposit.TabIndex = 3;
            this.btn_Deposit.Text = "ثبت";
            this.btn_Deposit.Click += new EventHandler(this.btn_Deposit_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x16f, 0xde);
            base.ControlBox = false;
            base.Controls.Add(this.btn_exit);
            base.Controls.Add(this.btn_Deposit);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Sarmaye";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "واریز وجه به صندوق";
            base.Load += new EventHandler(this.Frm_Sarmaye_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Sarmaye_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_exit.EndInit();
            this.btn_Deposit.EndInit();
            base.ResumeLayout(false);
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

        private void txt_description_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_ghabelbar_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_ghabelbar.Text.Contains("-") && (this.txt_ghabelbar.Text != string.Empty))
            {
                this.txt_ghabelbar.Text = string.Format("{0:N0}", double.Parse(this.txt_ghabelbar.Text.Replace(",", "")));
                this.txt_ghabelbar.Select(this.txt_ghabelbar.TextLength, 0);
            }
        }
    }
}

