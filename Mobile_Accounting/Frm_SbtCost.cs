namespace Mobile_Accounting
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_SbtCost : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox chk_cashforbid;
        private CheckBox ckb_Personalfor;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private ComboBox cmb_Personel;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox grp_Personel;
        private GroupBox grp_public;
        private IContainer icontainer_0;
        private Label label1;
        private Label label4;
        private Label lbl_Costpub;
        private Label lbl_countpublic;
        private Label lbl_namepublic;
        private Label lbl_Personel;
        private Label lbl_PSAmount;
        private RadioButton rdb_barhesab;
        private RadioButton rdb_barsand;
        private RadioButton rdb_kasrNO;
        private RadioButton rdb_kkasrok;
        private RadioButton rdb_Personel;
        private RadioButton rdb_Public;
        private TextBox txt_Count;
        private TextBox txt_Date;
        private TextBox txt_Kala;
        private TextBox txt_Price;
        private TextBox txt_PSAmount;
        private TextBox txt_total;

        public Frm_SbtCost()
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
                if (!this.rdb_kasrNO.Checked && !this.rdb_kkasrok.Checked)
                {
                    MessageBox.Show("لطفا نحوه اعمال عملیات روی صندوق را انتخاب نمایید");
                }
                else
                {
                    string str = "0";
                    string text = "";
                    if (this.rdb_Public.Checked)
                    {
                        if ((((this.txt_Kala.Text == "") | (this.txt_Count.Text == "")) | (this.txt_Count.Text == "0")) | (this.txt_Price.Text == ""))
                        {
                            MessageBox.Show("لطفا تمامی قسمت ها را کامل نمایید", "خطا", MessageBoxButtons.OK);
                            return;
                        }
                        string str3 = this.txt_Price.Text.Replace(",", string.Empty).Trim();
                        double num = Convert.ToDouble(this.txt_Count.Text) * Convert.ToDouble(str3);
                        Class1.string_3 = "0";
                        if (Class1.string_3 == "0")
                        {
                            List<SqlParameter> list = new List<SqlParameter>();
                            SqlParameter parameter = new SqlParameter {
                                ParameterName = "@Goods_Name1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Kala.Text
                            };
                            SqlParameter parameter2 = new SqlParameter {
                                ParameterName = "@Goods_Count1",
                                SqlDbType = SqlDbType.Int,
                                Value = this.txt_Count.Text
                            };
                            SqlParameter parameter3 = new SqlParameter {
                                ParameterName = "@Goods_Price1",
                                SqlDbType = SqlDbType.Float,
                                Value = str3
                            };
                            SqlParameter parameter4 = new SqlParameter {
                                ParameterName = "@Price_Sum1",
                                SqlDbType = SqlDbType.Float,
                                Value = num
                            };
                            SqlParameter parameter5 = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.Text
                            };
                            SqlParameter parameter6 = new SqlParameter {
                                ParameterName = "@tick11",
                                SqlDbType = SqlDbType.Bit,
                                Value = 0
                            };
                            list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5, parameter6 });
                            this.class2_0.method_0("insert into Costs  \r\n                                            (Goods_Name, Goods_Count, Goods_Price, Price_Sum, Date_1, Tick1) \r\n                                            VALUES (@Goods_Name1, @Goods_Count1, @Goods_Price1, @Price_Sum1, @Date_11, @tick11)", list);
                            str = Convert.ToString(num);
                            text = this.txt_Kala.Text;
                            this.txt_Kala.Text = "";
                            this.txt_Count.Text = "1";
                            this.txt_Price.Text = "0";
                            this.txt_Kala.Focus();
                            Class1.string_3 = "1";
                        }
                    }
                    if (this.rdb_Personel.Checked)
                    {
                        if ((this.cmb_Personel.Text == "") | (this.txt_PSAmount.Text == ""))
                        {
                            MessageBox.Show("لطفا تمامی قسمت ها را کامل نمایید", "خطا", MessageBoxButtons.OK);
                            return;
                        }
                        int num2 = int.Parse(this.class2_0.method_5("SELECT id FROM IDFaktorfar where Ctm_Name + '-' + Ctm_Phone= N'" + this.cmb_Personel.Text + "'"));
                        string str4 = this.txt_PSAmount.Text.Replace(",", string.Empty).Trim();
                        string str5 = "بابت  پرداخت حقوق -دستمزد به " + this.cmb_Personel.Text;
                        Class1.string_3 = "0";
                        if (Class1.string_3 == "0")
                        {
                            List<SqlParameter> list2 = new List<SqlParameter>();
                            SqlParameter parameter13 = new SqlParameter {
                                ParameterName = "@Goods_Name1",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = str5
                            };
                            SqlParameter parameter14 = new SqlParameter {
                                ParameterName = "@Goods_Count1",
                                SqlDbType = SqlDbType.Int,
                                Value = this.txt_Count.Text
                            };
                            SqlParameter parameter15 = new SqlParameter {
                                ParameterName = "@Goods_Price1",
                                SqlDbType = SqlDbType.Float,
                                Value = str4
                            };
                            SqlParameter parameter16 = new SqlParameter {
                                ParameterName = "@Price_Sum1",
                                SqlDbType = SqlDbType.Float,
                                Value = str4
                            };
                            SqlParameter parameter17 = new SqlParameter {
                                ParameterName = "@Date_11",
                                SqlDbType = SqlDbType.NVarChar,
                                Value = this.txt_Date.Text
                            };
                            SqlParameter parameter18 = new SqlParameter {
                                ParameterName = "@tick11",
                                SqlDbType = SqlDbType.Bit,
                                Value = 1
                            };
                            SqlParameter parameter19 = new SqlParameter {
                                ParameterName = "@number11",
                                SqlDbType = SqlDbType.Int,
                                Value = num2
                            };
                            list2.AddRange(new SqlParameter[] { parameter13, parameter14, parameter15, parameter16, parameter17, parameter18, parameter19 });
                            this.class2_0.method_0("insert into Costs  \r\n                                            (Goods_Name, Goods_Count, Goods_Price, Price_Sum, Date_1, Tick1, Number1) \r\n                                            VALUES (@Goods_Name1, @Goods_Count1, @Goods_Price1, @Price_Sum1, @Date_11, @tick11, @number11 )", list2);
                            str = Convert.ToString(str4);
                            text = "پرداخت حقوق-دستمزد - " + this.cmb_Personel.Text;
                            this.txt_PSAmount.Text = "0";
                            this.cmb_Personel.Text = null;
                            Class1.string_3 = "1";
                        }
                    }
                    if (this.rdb_kkasrok.Checked && (str != "0"))
                    {
                        string str6 = "هزینه";
                        Frm_SbtPCash cash2 = new Frm_SbtPCash {
                            String_0 = "-55",
                            String_2 = str6,
                            DataCost = str,
                            DataFor = text,
                            Dataenserafcom = "2",
                            Datahazineh = "1"
                        };
                        cash2.ShowDialog();
                        PersianCalendar calendar = new PersianCalendar();
                        string str7 = "";
                        string str8 = "";
                        int month = calendar.GetMonth(DateTime.Now);
                        int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                        if (month < 10)
                        {
                            str7 = "0";
                        }
                        if (dayOfMonth < 10)
                        {
                            str8 = "0";
                        }
                        string str9 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str7, calendar.GetMonth(DateTime.Now), "/", str8, calendar.GetDayOfMonth(DateTime.Now) });
                        string str10 = DateTime.Now.ToString("T");
                        string str11 = "ثبت هزینه: " + text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
                        MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                        base.Close();
                    }
                    else
                    {
                        PersianCalendar calendar2 = new PersianCalendar();
                        string str12 = "";
                        string str13 = "";
                        int num5 = calendar2.GetMonth(DateTime.Now);
                        int num6 = calendar2.GetDayOfMonth(DateTime.Now);
                        if (num5 < 10)
                        {
                            str12 = "0";
                        }
                        if (num6 < 10)
                        {
                            str13 = "0";
                        }
                        string str14 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str12, calendar2.GetMonth(DateTime.Now), "/", str13, calendar2.GetDayOfMonth(DateTime.Now) });
                        string str15 = DateTime.Now.ToString("T");
                        string str16 = "ثبت هزینه: " + text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str14 + "', N'" + str15 + "', N'" + str16 + "' )");
                        MessageBox.Show("اطلاعات با موفقیت ثبت شد");
                        base.Close();
                    }
                }
            }
            catch
            {
                MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
            }
        }

        private void cmb_Personel_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_SbtCost_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtCost_Load(object sender, EventArgs e)
        {
            this.txt_Price.MaxLength = 0x13;
            this.txt_PSAmount.MaxLength = 0x13;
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
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
            try
            {
                string str4 = this.class2_0.method_5("SELECT MAX(id) FROM Costs ");
                if (!((str4 == "") | (str4 == null)))
                {
                    int num3 = 0;
                    try
                    {
                        num3 = Convert.ToInt32(str4);
                    }
                    catch
                    {
                        num3 = 0;
                    }
                    bool flag = false;
                    bool flag2 = true;
                    if (num3 > 0)
                    {
                        try
                        {
                            if (flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM Costs where ID= N'" + str4 + "'")))
                            {
                                flag2 = false;
                            }
                            if (!flag)
                            {
                                flag2 = false;
                            }
                        }
                        catch
                        {
                            flag2 = true;
                        }
                        if (flag2)
                        {
                            try
                            {
                                using (SqlConnection connection = new SqlConnection(Class2.string_1))
                                {
                                    SqlCommand command = new SqlCommand("UPDATE Costs SET Tick1 = 0 ; ", connection);
                                    connection.Open();
                                    command.ExecuteNonQuery();
                                }
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message + "خطا در آپدیت هزینه ها");
                                base.Close();
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.grp_public = new GroupBox();
            this.txt_total = new TextBox();
            this.label1 = new Label();
            this.chk_cashforbid = new CheckBox();
            this.txt_Price = new TextBox();
            this.txt_Count = new TextBox();
            this.txt_Kala = new TextBox();
            this.lbl_Costpub = new Label();
            this.lbl_countpublic = new Label();
            this.lbl_namepublic = new Label();
            this.txt_Date = new TextBox();
            this.label4 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.groupBox2 = new GroupBox();
            this.rdb_Public = new RadioButton();
            this.rdb_Personel = new RadioButton();
            this.grp_Personel = new GroupBox();
            this.cmb_Personel = new ComboBox();
            this.lbl_Personel = new Label();
            this.ckb_Personalfor = new CheckBox();
            this.txt_PSAmount = new TextBox();
            this.lbl_PSAmount = new Label();
            this.groupBox4 = new GroupBox();
            this.rdb_kkasrok = new RadioButton();
            this.rdb_kasrNO = new RadioButton();
            this.groupBox3 = new GroupBox();
            this.rdb_barsand = new RadioButton();
            this.rdb_barhesab = new RadioButton();
            this.cmb_hesab = new ComboBox();
            this.grp_public.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            this.groupBox2.SuspendLayout();
            this.grp_Personel.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            base.SuspendLayout();
            this.grp_public.Controls.Add(this.txt_total);
            this.grp_public.Controls.Add(this.label1);
            this.grp_public.Controls.Add(this.chk_cashforbid);
            this.grp_public.Controls.Add(this.txt_Price);
            this.grp_public.Controls.Add(this.txt_Count);
            this.grp_public.Controls.Add(this.txt_Kala);
            this.grp_public.Controls.Add(this.lbl_Costpub);
            this.grp_public.Controls.Add(this.lbl_countpublic);
            this.grp_public.Controls.Add(this.lbl_namepublic);
            this.grp_public.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_public.ForeColor = Color.FromArgb(0, 0, 0xc0);
            this.grp_public.Location = new Point(12, 0x38);
            this.grp_public.Name = "grp_public";
            this.grp_public.Size = new Size(0x216, 0x8a);
            this.grp_public.TabIndex = 0;
            this.grp_public.TabStop = false;
            this.grp_public.Text = "ثبت هزینه های عمومی";
            this.txt_total.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_total.Location = new Point(0x12, 0x90);
            this.txt_total.Name = "txt_total";
            this.txt_total.ReadOnly = true;
            this.txt_total.RightToLeft = RightToLeft.No;
            this.txt_total.Size = new Size(0x9b, 30);
            this.txt_total.TabIndex = 6;
            this.txt_total.Text = "0";
            this.txt_total.TextAlign = HorizontalAlignment.Center;
            this.txt_total.Visible = false;
            this.txt_total.TextChanged += new EventHandler(this.txt_total_TextChanged);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.ForeColor = Color.Black;
            this.label1.Location = new Point(170, 0x95);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x33, 0x15);
            this.label1.TabIndex = 5;
            this.label1.Text = "جمع کل:";
            this.label1.Visible = false;
            this.chk_cashforbid.AutoSize = true;
            this.chk_cashforbid.Checked = true;
            this.chk_cashforbid.CheckState = CheckState.Checked;
            this.chk_cashforbid.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_cashforbid.ForeColor = Color.Black;
            this.chk_cashforbid.Location = new Point(0xf9, 0x94);
            this.chk_cashforbid.Name = "chk_cashforbid";
            this.chk_cashforbid.Size = new Size(0xad, 0x18);
            this.chk_cashforbid.TabIndex = 4;
            this.chk_cashforbid.Text = "ثبت بدون کسر مبلغ از صندوق";
            this.chk_cashforbid.UseVisualStyleBackColor = true;
            this.chk_cashforbid.Visible = false;
            this.txt_Price.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Price.Location = new Point(0x12, 0x62);
            this.txt_Price.Name = "txt_Price";
            this.txt_Price.RightToLeft = RightToLeft.No;
            this.txt_Price.Size = new Size(0x195, 30);
            this.txt_Price.TabIndex = 3;
            this.txt_Price.Text = "0";
            this.txt_Price.TextAlign = HorizontalAlignment.Center;
            this.txt_Price.TextChanged += new EventHandler(this.txt_Price_TextChanged);
            this.txt_Price.Enter += new EventHandler(this.txt_Kala_Enter);
            this.txt_Price.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.txt_Count.Enabled = false;
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(0x209, 0x44);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.RightToLeft = RightToLeft.No;
            this.txt_Count.Size = new Size(0x195, 30);
            this.txt_Count.TabIndex = 2;
            this.txt_Count.Text = "1";
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.Visible = false;
            this.txt_Count.TextChanged += new EventHandler(this.txt_Count_TextChanged);
            this.txt_Count.Enter += new EventHandler(this.txt_Kala_Enter);
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.txt_Kala.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Kala.Location = new Point(0x12, 0x20);
            this.txt_Kala.Multiline = true;
            this.txt_Kala.Name = "txt_Kala";
            this.txt_Kala.Size = new Size(0x195, 60);
            this.txt_Kala.TabIndex = 1;
            this.txt_Kala.Enter += new EventHandler(this.txt_Kala_Enter);
            this.lbl_Costpub.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Costpub.ForeColor = Color.Black;
            this.lbl_Costpub.Location = new Point(0x1ad, 0x67);
            this.lbl_Costpub.Name = "lbl_Costpub";
            this.lbl_Costpub.Size = new Size(0x48, 0x15);
            this.lbl_Costpub.TabIndex = 2;
            this.lbl_Costpub.Text = "مبلغ هزینه:";
            this.lbl_countpublic.Enabled = false;
            this.lbl_countpublic.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_countpublic.ForeColor = Color.Black;
            this.lbl_countpublic.Location = new Point(930, 0x49);
            this.lbl_countpublic.Name = "lbl_countpublic";
            this.lbl_countpublic.Size = new Size(0x53, 0x15);
            this.lbl_countpublic.TabIndex = 1;
            this.lbl_countpublic.Text = "تعداد یا مقدار:";
            this.lbl_countpublic.Visible = false;
            this.lbl_namepublic.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_namepublic.ForeColor = Color.Black;
            this.lbl_namepublic.Location = new Point(430, 0x24);
            this.lbl_namepublic.Name = "lbl_namepublic";
            this.lbl_namepublic.Size = new Size(0x4b, 0x15);
            this.lbl_namepublic.TabIndex = 0;
            this.lbl_namepublic.Text = "شرح هزینه:";
            this.txt_Date.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(12, 0x13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x99, 0x1d);
            this.txt_Date.TabIndex = 6;
            this.txt_Date.TabStop = false;
            this.txt_Date.MouseClick += new MouseEventHandler(this.txt_Date_MouseClick);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0xa8, 0x16);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x27, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "تاریخ:";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(190, 0x17f);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 6;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x117, 0x17f);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 5;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.groupBox2.Controls.Add(this.rdb_Public);
            this.groupBox2.Controls.Add(this.rdb_Personel);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(0x128, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xf6, 0x31);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            this.rdb_Public.AutoSize = true;
            this.rdb_Public.Checked = true;
            this.rdb_Public.Location = new Point(0xae, 0x12);
            this.rdb_Public.Name = "rdb_Public";
            this.rdb_Public.Size = new Size(60, 0x19);
            this.rdb_Public.TabIndex = 8;
            this.rdb_Public.TabStop = true;
            this.rdb_Public.Text = "عمومی";
            this.rdb_Public.UseVisualStyleBackColor = true;
            this.rdb_Personel.AutoSize = true;
            this.rdb_Personel.Location = new Point(6, 0x12);
            this.rdb_Personel.Name = "rdb_Personel";
            this.rdb_Personel.Size = new Size(0x87, 0x19);
            this.rdb_Personel.TabIndex = 7;
            this.rdb_Personel.Text = "حقوق و دستمزد پرسنل";
            this.rdb_Personel.UseVisualStyleBackColor = true;
            this.rdb_Personel.CheckedChanged += new EventHandler(this.rdb_Personel_CheckedChanged);
            this.grp_Personel.Controls.Add(this.cmb_Personel);
            this.grp_Personel.Controls.Add(this.lbl_Personel);
            this.grp_Personel.Controls.Add(this.ckb_Personalfor);
            this.grp_Personel.Controls.Add(this.txt_PSAmount);
            this.grp_Personel.Controls.Add(this.lbl_PSAmount);
            this.grp_Personel.Enabled = false;
            this.grp_Personel.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Personel.ForeColor = Color.Red;
            this.grp_Personel.Location = new Point(12, 0xc3);
            this.grp_Personel.Name = "grp_Personel";
            this.grp_Personel.Size = new Size(0x216, 0x7a);
            this.grp_Personel.TabIndex = 7;
            this.grp_Personel.TabStop = false;
            this.grp_Personel.Text = "ثبت حقوق و دستمزد پرسنل";
            this.cmb_Personel.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Personel.Enabled = false;
            this.cmb_Personel.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Personel.FormattingEnabled = true;
            this.cmb_Personel.Location = new Point(0x4e, 40);
            this.cmb_Personel.Name = "cmb_Personel";
            this.cmb_Personel.Size = new Size(0xfb, 0x1d);
            this.cmb_Personel.TabIndex = 0x10;
            this.cmb_Personel.SelectedIndexChanged += new EventHandler(this.cmb_Personel_SelectedIndexChanged);
            this.lbl_Personel.Enabled = false;
            this.lbl_Personel.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Personel.ForeColor = Color.Black;
            this.lbl_Personel.Location = new Point(0x14d, 0x2b);
            this.lbl_Personel.Name = "lbl_Personel";
            this.lbl_Personel.Size = new Size(90, 0x15);
            this.lbl_Personel.TabIndex = 0x11;
            this.lbl_Personel.Text = "انتخاب پرسنل:";
            this.ckb_Personalfor.AutoSize = true;
            this.ckb_Personalfor.Checked = true;
            this.ckb_Personalfor.CheckState = CheckState.Checked;
            this.ckb_Personalfor.Enabled = false;
            this.ckb_Personalfor.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.ckb_Personalfor.ForeColor = Color.Black;
            this.ckb_Personalfor.Location = new Point(0x9c, 0x7c);
            this.ckb_Personalfor.Name = "ckb_Personalfor";
            this.ckb_Personalfor.Size = new Size(0xad, 0x18);
            this.ckb_Personalfor.TabIndex = 4;
            this.ckb_Personalfor.Text = "ثبت بدون کسر مبلغ از صندوق";
            this.ckb_Personalfor.UseVisualStyleBackColor = true;
            this.ckb_Personalfor.Visible = false;
            this.txt_PSAmount.Enabled = false;
            this.txt_PSAmount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_PSAmount.Location = new Point(0x4e, 0x51);
            this.txt_PSAmount.Name = "txt_PSAmount";
            this.txt_PSAmount.RightToLeft = RightToLeft.No;
            this.txt_PSAmount.Size = new Size(0xfb, 30);
            this.txt_PSAmount.TabIndex = 3;
            this.txt_PSAmount.Text = "0";
            this.txt_PSAmount.TextAlign = HorizontalAlignment.Center;
            this.txt_PSAmount.TextChanged += new EventHandler(this.txt_PSAmount_TextChanged);
            this.lbl_PSAmount.Enabled = false;
            this.lbl_PSAmount.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_PSAmount.ForeColor = Color.Black;
            this.lbl_PSAmount.Location = new Point(0x14f, 0x55);
            this.lbl_PSAmount.Name = "lbl_PSAmount";
            this.lbl_PSAmount.Size = new Size(0xb7, 0x15);
            this.lbl_PSAmount.TabIndex = 0;
            this.lbl_PSAmount.Text = "مبلغ پرداختی بابت حقوق یا دستمزد:";
            this.groupBox4.Controls.Add(this.rdb_kkasrok);
            this.groupBox4.Controls.Add(this.rdb_kasrNO);
            this.groupBox4.Location = new Point(12, 320);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x216, 0x33);
            this.groupBox4.TabIndex = 60;
            this.groupBox4.TabStop = false;
            this.rdb_kkasrok.AutoSize = true;
            this.rdb_kkasrok.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_kkasrok.ForeColor = Color.Red;
            this.rdb_kkasrok.Location = new Point(0x43, 0x12);
            this.rdb_kkasrok.Name = "rdb_kkasrok";
            this.rdb_kkasrok.Size = new Size(0x99, 0x19);
            this.rdb_kkasrok.TabIndex = 14;
            this.rdb_kkasrok.Text = "ثبت با کسر مبلغ از صندوق";
            this.rdb_kkasrok.UseVisualStyleBackColor = true;
            this.rdb_kasrNO.AutoSize = true;
            this.rdb_kasrNO.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_kasrNO.ForeColor = Color.Blue;
            this.rdb_kasrNO.Location = new Point(0x126, 0x12);
            this.rdb_kasrNO.Name = "rdb_kasrNO";
            this.rdb_kasrNO.Size = new Size(170, 0x19);
            this.rdb_kasrNO.TabIndex = 15;
            this.rdb_kasrNO.TabStop = true;
            this.rdb_kasrNO.Text = "ثبت بدون کسر مبلغ از صندوق";
            this.rdb_kasrNO.UseVisualStyleBackColor = true;
            this.groupBox3.Controls.Add(this.rdb_barsand);
            this.groupBox3.Controls.Add(this.rdb_barhesab);
            this.groupBox3.Controls.Add(this.cmb_hesab);
            this.groupBox3.Location = new Point(12, 0x19f);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x216, 0x4f);
            this.groupBox3.TabIndex = 0x3d;
            this.groupBox3.TabStop = false;
            this.groupBox3.Visible = false;
            this.rdb_barsand.AutoSize = true;
            this.rdb_barsand.Checked = true;
            this.rdb_barsand.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_barsand.Location = new Point(0x182, 0x11);
            this.rdb_barsand.Name = "rdb_barsand";
            this.rdb_barsand.Size = new Size(0x76, 0x18);
            this.rdb_barsand.TabIndex = 0x4b;
            this.rdb_barsand.TabStop = true;
            this.rdb_barsand.Text = "برداشت از صندوق";
            this.rdb_barsand.UseVisualStyleBackColor = true;
            this.rdb_barsand.Visible = false;
            this.rdb_barhesab.AutoSize = true;
            this.rdb_barhesab.Font = new Font("B Yekan", 9.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_barhesab.Location = new Point(0x187, 0x2f);
            this.rdb_barhesab.Name = "rdb_barhesab";
            this.rdb_barhesab.Size = new Size(0x71, 0x18);
            this.rdb_barhesab.TabIndex = 0x4c;
            this.rdb_barhesab.Text = "برداشت از حساب";
            this.rdb_barhesab.UseVisualStyleBackColor = true;
            this.rdb_barhesab.Visible = false;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(9, 0x2e);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x169, 0x1a);
            this.cmb_hesab.TabIndex = 0x36;
            this.cmb_hesab.Visible = false;
            base.AcceptButton = this.btn_Sabt;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x228, 0x1ad);
            base.Controls.Add(this.groupBox3);
            base.Controls.Add(this.txt_Date);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.grp_public);
            base.Controls.Add(this.label4);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.grp_Personel);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_SbtCost";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت هزینه ها";
            base.Load += new EventHandler(this.Frm_SbtCost_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtCost_KeyDown);
            this.grp_public.ResumeLayout(false);
            this.grp_public.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grp_Personel.ResumeLayout(false);
            this.grp_Personel.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void rdb_Personel_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Personel.Checked)
            {
                try
                {
                    this.class2_0.method_3("SELECT Ctm_Name + '-' + Ctm_Phone AS Fullname FROM IDFaktorfar", this.cmb_Personel);
                }
                catch
                {
                }
                this.lbl_Personel.Enabled = true;
                this.lbl_PSAmount.Enabled = true;
                this.grp_Personel.Enabled = true;
                this.cmb_Personel.Enabled = true;
                this.txt_PSAmount.Enabled = true;
                this.ckb_Personalfor.Enabled = true;
                this.lbl_Costpub.Enabled = false;
                this.lbl_countpublic.Enabled = false;
                this.lbl_namepublic.Enabled = false;
                this.txt_Count.Enabled = false;
                this.txt_Kala.Enabled = false;
                this.txt_Price.Enabled = false;
                this.chk_cashforbid.Enabled = false;
                this.grp_public.Enabled = false;
            }
            else
            {
                this.cmb_Personel.Text = null;
                this.lbl_Personel.Enabled = false;
                this.lbl_PSAmount.Enabled = false;
                this.grp_Personel.Enabled = false;
                this.cmb_Personel.Enabled = false;
                this.txt_PSAmount.Enabled = false;
                this.ckb_Personalfor.Enabled = false;
                this.lbl_Costpub.Enabled = true;
                this.lbl_countpublic.Enabled = true;
                this.lbl_namepublic.Enabled = true;
                this.txt_Count.Enabled = true;
                this.txt_Kala.Enabled = true;
                this.txt_Price.Enabled = true;
                this.chk_cashforbid.Enabled = true;
                this.grp_public.Enabled = true;
            }
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Count_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Count.Text == "")
                {
                    this.txt_Count.Text = "1";
                }
                if (this.txt_Price.Text == "")
                {
                    this.txt_Count.Text = "0";
                }
                string str = this.txt_Price.Text.Replace(",", string.Empty).Trim();
                this.txt_total.Text = (Convert.ToDouble(this.txt_Count.Text) * Convert.ToDouble(str)).ToString();
            }
            catch
            {
            }
        }

        private void txt_Date_MouseClick(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void txt_Kala_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Price_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Count.Text == "")
                {
                    this.txt_Count.Text = "1";
                }
                if (this.txt_Price.Text == "")
                {
                    this.txt_Count.Text = "0";
                }
                string str = this.txt_Price.Text.Replace(",", string.Empty).Trim();
                this.txt_total.Text = (Convert.ToDouble(this.txt_Count.Text) * Convert.ToDouble(str)).ToString();
            }
            catch
            {
            }
            if (!this.txt_Price.Text.Contains("-") && (this.txt_Price.Text != string.Empty))
            {
                this.txt_Price.Text = string.Format("{0:N0}", double.Parse(this.txt_Price.Text.Replace(",", "")));
                this.txt_Price.Select(this.txt_Price.TextLength, 0);
            }
        }

        private void txt_PSAmount_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_PSAmount.Text.Contains("-") && (this.txt_PSAmount.Text != string.Empty))
            {
                this.txt_PSAmount.Text = string.Format("{0:N0}", double.Parse(this.txt_PSAmount.Text.Replace(",", "")));
                this.txt_PSAmount.Select(this.txt_PSAmount.TextLength, 0);
            }
        }

        private void txt_total_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_total.Text.Contains("-") && (this.txt_total.Text != string.Empty))
            {
                this.txt_total.Text = string.Format("{0:N0}", double.Parse(this.txt_total.Text.Replace(",", "")));
                this.txt_total.Select(this.txt_total.TextLength, 0);
            }
        }
    }
}

