namespace Mobile_Accounting
{
    using Atf.UI;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_NewComponent : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox chk_sandooghforbid;
        private CheckBox chkbox_direct;
        private Class2 class2_0;
        private ComboBox cmb_Model;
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
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_Makhfi;
        private Label lbl_MakhfiP;
        private System.Windows.Forms.TextBox txt_Barcode;
        private System.Windows.Forms.TextBox txt_ComID;
        private System.Windows.Forms.TextBox txt_Count;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.TextBox txt_PPrice;
        private System.Windows.Forms.TextBox txt_Shop;
        private System.Windows.Forms.TextBox txt_SPrice;

        public Frm_NewComponent()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.UiirMoLikvo();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if ((((((this.txt_Name.Text == "") | (this.txt_Count.Text == "")) | (this.txt_Shop.Text == "")) | (this.txt_PPrice.Text == "")) | (this.txt_SPrice.Text == "")) | (this.cmb_Model.Text == ""))
                {
                    MessageBox.Show("لطفا تمامی فیلدها را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    string str = this.txt_PPrice.Text.Replace(",", string.Empty).Trim();
                    string str2 = this.txt_SPrice.Text.Replace(",", string.Empty).Trim();
                    string text = this.txt_Count.Text;
                    double num = 0.0;
                    double num2 = 0.0;
                    num = Convert.ToDouble(str) * Convert.ToDouble(text);
                    num2 = Convert.ToDouble(str2) * Convert.ToDouble(text);
                    int num3 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.cmb_Model.Text + "'"));
                    int num4 = 0;
                    int num5 = 0;
                    do
                    {
                        num4++;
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
                            reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + int.Parse(this.txt_ComID.Text) + " ", connection) { Transaction = transaction }.ExecuteReader();
                            while (reader.Read())
                            {
                                this.int_0 = Convert.ToInt32(reader["Com_Count"]);
                            }
                            reader.Close();
                            string str4 = this.txt_Name.Text + " به تعداد " + this.txt_Count.Text + " عدد و به قیمت خرید هر عدد " + this.txt_PPrice.Text + "\r\n";
                            str4 = "بابت خرید قطعه: \r\n" + str4;
                            if (this.int_0 == 0)
                            {
                                command.CommandText = string.Concat(new object[] { "update Component set Com_Name= N'", this.txt_Name.Text, "',Com_Count='", this.txt_Count.Text, "',Com_Shop= N'", this.txt_Shop.Text, "',Com_PPrice='", str, "',Com_SPrice='", str2, "',Number1='", num3, "' WHERE ID=", int.Parse(this.txt_ComID.Text) });
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                            }
                            else if (this.chkbox_direct.Checked)
                            {
                                this.class2_0.method_1(string.Concat(new object[] { 
                                    "insert into Component (Com_Name, Com_Count, Com_Shop, Com_PPrice, Com_SPrice, Com_PDate, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1) VALUES ( N'", this.txt_Name.Text, "', '", Convert.ToInt32(this.txt_Count.Text), "', N'", this.txt_Shop.Text, "', '", Convert.ToInt32(str), "', '", Convert.ToInt32(str2), "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", num, "', '", num2,
                                    "', N'", this.txt_Barcode.Text, "', N'", num3, "')"
                                }));
                            }
                            else
                            {
                                int num6 = this.int_0 + Convert.ToInt32(this.txt_Count.Text);
                                command.CommandText = string.Concat(new object[] { "update Component set Com_Name= N'", this.txt_Name.Text, "',Com_Count='", num6, "',Com_Shop= N'", this.txt_Shop.Text, "',Com_PPrice='", str, "',Com_SPrice='", str2, "',Number1='", num3, "' WHERE ID=", int.Parse(this.txt_ComID.Text) });
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            num5 = 1;
                            connection.Close();
                            string str5 = "-1";
                            string str6 = "خرید قطعه/کالا";
                            string str7 = Convert.ToString(num);
                            if (!this.chk_sandooghforbid.Checked)
                            {
                                Frm_SbtPCash cash2 = new Frm_SbtPCash {
                                    String_0 = str5,
                                    String_2 = str6,
                                    DataCost = str7,
                                    DataFor = str4,
                                    Dataenserafcom = "2"
                                };
                                cash2.ShowDialog();
                            }
                            MessageBox.Show("عمليات ثبت با موفقيت انجام گرديد");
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
                            if ((num4 > 5) & (num5 != 1))
                            {
                                num5 = 1;
                                MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            }
                        }
                    }
                    while (num5 == 0);
                }
            }
            catch
            {
                MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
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

        private void Frm_NewComponent_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_NewComponent_Load(object sender, EventArgs e)
        {
            this.txt_Count.MaxLength = 6;
            this.txt_PPrice.MaxLength = 0x13;
            this.txt_SPrice.MaxLength = 0x13;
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
            string str4 = "";
            this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
            try
            {
                str4 = this.class2_0.method_5("SELECT Groupname FROM Comgroup where id= N'" + this.int_1 + "'");
            }
            catch
            {
            }
            this.cmb_Model.Text = str4;
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void txt_Count_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_PPrice_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_PPrice.Text.Contains("-") && (this.txt_PPrice.Text != string.Empty))
            {
                this.txt_PPrice.Text = string.Format("{0:N0}", double.Parse(this.txt_PPrice.Text.Replace(",", "")));
                this.txt_PPrice.Select(this.txt_PPrice.TextLength, 0);
            }
        }

        private void txt_Shop_Enter(object sender, EventArgs e)
        {
            this.txt_Name.SelectAll();
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Shop_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_SPrice_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_Count.SelectAll();
            this.txt_Shop.SelectAll();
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

        private void UiirMoLikvo()
        {
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.label6 = new Label();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.txt_Shop = new System.Windows.Forms.TextBox();
            this.txt_Count = new System.Windows.Forms.TextBox();
            this.txt_PPrice = new System.Windows.Forms.TextBox();
            this.txt_SPrice = new System.Windows.Forms.TextBox();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label8 = new Label();
            this.txt_Barcode = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.txt_ComID = new System.Windows.Forms.TextBox();
            this.lbl_Makhfi = new Label();
            this.lbl_MakhfiP = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.chkbox_direct = new CheckBox();
            this.chk_sandooghforbid = new CheckBox();
            this.label9 = new Label();
            this.cmb_Model = new ComboBox();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xe9, 0x87);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x35, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام قطعه";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xe9, 0xeb);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x3a, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "منبع خرید";
            this.label2.Click += new EventHandler(this.label2_Click);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0xe9, 0xcb);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x23, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "تعداد";
            this.label3.Click += new EventHandler(this.label3_Click);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xe9, 0x10b);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x40, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "قیمت خرید";
            this.label4.Click += new EventHandler(this.label4_Click);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0xe9, 0x12e);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x47, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "قیمت فروش";
            this.label5.Click += new EventHandler(this.label5_Click);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0xa9, 0x15);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x27, 0x1a);
            this.label6.TabIndex = 6;
            this.label6.Text = "تاریخ:";
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(5, 0x84);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.ReadOnly = true;
            this.txt_Name.Size = new Size(0xd4, 0x1c);
            this.txt_Name.TabIndex = 1;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_Shop.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Shop.Location = new Point(5, 0xe8);
            this.txt_Shop.Name = "txt_Shop";
            this.txt_Shop.Size = new Size(0xd4, 0x1c);
            this.txt_Shop.TabIndex = 3;
            this.txt_Shop.TextAlign = HorizontalAlignment.Center;
            this.txt_Shop.TextChanged += new EventHandler(this.txt_Shop_TextChanged);
            this.txt_Shop.Enter += new EventHandler(this.txt_Shop_Enter);
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(5, 0xc6);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.RightToLeft = RightToLeft.No;
            this.txt_Count.Size = new Size(0xd4, 30);
            this.txt_Count.TabIndex = 2;
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.TextChanged += new EventHandler(this.txt_Count_TextChanged);
            this.txt_Count.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_SPrice_KeyPress);
            this.txt_PPrice.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_PPrice.Location = new Point(5, 0x108);
            this.txt_PPrice.Name = "txt_PPrice";
            this.txt_PPrice.RightToLeft = RightToLeft.No;
            this.txt_PPrice.Size = new Size(0xd4, 30);
            this.txt_PPrice.TabIndex = 4;
            this.txt_PPrice.TextAlign = HorizontalAlignment.Center;
            this.txt_PPrice.TextChanged += new EventHandler(this.txt_PPrice_TextChanged);
            this.txt_PPrice.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_PPrice.KeyPress += new KeyPressEventHandler(this.txt_SPrice_KeyPress);
            this.txt_SPrice.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SPrice.Location = new Point(5, 0x12a);
            this.txt_SPrice.Name = "txt_SPrice";
            this.txt_SPrice.RightToLeft = RightToLeft.No;
            this.txt_SPrice.Size = new Size(0xd4, 30);
            this.txt_SPrice.TabIndex = 5;
            this.txt_SPrice.TextAlign = HorizontalAlignment.Center;
            this.txt_SPrice.TextChanged += new EventHandler(this.txt_SPrice_TextChanged);
            this.txt_SPrice.Enter += new EventHandler(this.txt_SPrice_Enter);
            this.txt_SPrice.KeyPress += new KeyPressEventHandler(this.txt_SPrice_KeyPress);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.cmb_Model);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_Barcode);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt_ComID);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_SPrice);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txt_PPrice);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_Count);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Shop);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txt_Name);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(7, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x145, 0x14e);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(6, 0x12);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x9d, 0x1d);
            this.txt_Date.TabIndex = 0x2d;
            this.txt_Date.UsePersianFormat = true;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0xe9, 0x47);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x53, 0x15);
            this.label8.TabIndex = 10;
            this.label8.Text = "بارکد قطعه/کالا";
            this.txt_Barcode.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Barcode.Location = new Point(5, 0x42);
            this.txt_Barcode.Name = "txt_Barcode";
            this.txt_Barcode.ReadOnly = true;
            this.txt_Barcode.Size = new Size(0xd4, 0x1c);
            this.txt_Barcode.TabIndex = 9;
            this.txt_Barcode.TabStop = false;
            this.txt_Barcode.TextAlign = HorizontalAlignment.Center;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0xe9, 0x68);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x47, 0x15);
            this.label7.TabIndex = 8;
            this.label7.Text = "کد قطعه/کالا";
            this.txt_ComID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComID.Location = new Point(5, 0x63);
            this.txt_ComID.Name = "txt_ComID";
            this.txt_ComID.ReadOnly = true;
            this.txt_ComID.Size = new Size(0xd4, 0x1c);
            this.txt_ComID.TabIndex = 7;
            this.txt_ComID.TabStop = false;
            this.txt_ComID.TextAlign = HorizontalAlignment.Center;
            this.lbl_Makhfi.AutoSize = true;
            this.lbl_Makhfi.Location = new Point(0x30, 0x1e4);
            this.lbl_Makhfi.Name = "lbl_Makhfi";
            this.lbl_Makhfi.Size = new Size(13, 13);
            this.lbl_Makhfi.TabIndex = 3;
            this.lbl_Makhfi.Text = "0";
            this.lbl_MakhfiP.AutoSize = true;
            this.lbl_MakhfiP.Location = new Point(0x94, 0x1e4);
            this.lbl_MakhfiP.Name = "lbl_MakhfiP";
            this.lbl_MakhfiP.Size = new Size(13, 13);
            this.lbl_MakhfiP.TabIndex = 4;
            this.lbl_MakhfiP.Text = "0";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x52, 0x195);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 7;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0xad, 0x195);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 6;
            this.btn_Sabt.Text = "ذخیره";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.chkbox_direct.AutoSize = true;
            this.chkbox_direct.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_direct.Location = new Point(7, 0x157);
            this.chkbox_direct.Name = "chkbox_direct";
            this.chkbox_direct.Size = new Size(0x145, 0x11);
            this.chkbox_direct.TabIndex = 9;
            this.chkbox_direct.Text = "ثبت به عنوان کالای جدید(عدم بروزرسانی قیمت برای کالای قبلی)";
            this.chkbox_direct.UseVisualStyleBackColor = true;
            this.chk_sandooghforbid.AutoSize = true;
            this.chk_sandooghforbid.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_sandooghforbid.Location = new Point(0x9d, 0x171);
            this.chk_sandooghforbid.Name = "chk_sandooghforbid";
            this.chk_sandooghforbid.Size = new Size(0xae, 0x12);
            this.chk_sandooghforbid.TabIndex = 10;
            this.chk_sandooghforbid.Text = "ثبت بدون کسر مبلغ از صندوق";
            this.chk_sandooghforbid.UseVisualStyleBackColor = true;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0xe3, 0xa7);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x37, 0x15);
            this.label9.TabIndex = 50;
            this.label9.Text = "سرفصل";
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(5, 0xa4);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xd4, 0x1d);
            this.cmb_Model.TabIndex = 0x31;
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x153, 0x1b9);
            base.ControlBox = false;
            base.Controls.Add(this.chk_sandooghforbid);
            base.Controls.Add(this.chkbox_direct);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.lbl_MakhfiP);
            base.Controls.Add(this.lbl_Makhfi);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_NewComponent";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت خرید جدید قطعه/کالا";
            base.Load += new EventHandler(this.Frm_NewComponent_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_NewComponent_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        public string DataBarcodecom
        {
            get
            {
                return this.txt_Barcode.Text;
            }
            set
            {
                this.txt_Barcode.Text = value;
            }
        }

        public int DataComCount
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
                return this.int_1;
            }
            set
            {
                this.int_1 = value;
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

