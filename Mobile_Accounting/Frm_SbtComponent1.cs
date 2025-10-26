namespace Mobile_Accounting
{
    using Atf.UI;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;
    using Telerik.WinControls.UI.Data;

    public class Frm_SbtComponent1 : Form
    {
        private Button add_comnew;
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_add;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBox checkBox1;
        private CheckBox chk_moshabeh;
        private CheckBox chk_notaraf;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceSumDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceSumDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridView dgv_Kala;
        private RadDropDownList dropdown_comname;
        private DataGridViewTextBoxColumn FjuYxrIsFx;
        private Font font_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridViewTextBoxColumn HmmYgTgZiR;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn idcode;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn IdjYquSsnw;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_oldgroup;
        private Label lbl_total1;
        private DataGridView lobYeojpZx;
        private DataGridView lRkYiaqIwP;
        private DataGridViewTextBoxColumn radif;
        private RadioButton rdb_kasrNO;
        private RadioButton rdb_kkasrok;
        private SqlConnection sqlConnection_0;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox txt_Barcode;
        private System.Windows.Forms.TextBox txt_bedAmount;
        private System.Windows.Forms.TextBox txt_Count;
        private Label txt_ctmname;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_faktornumber;
        private System.Windows.Forms.TextBox txt_manba;
        private System.Windows.Forms.TextBox txt_Name;
        private System.Windows.Forms.TextBox txt_PPrice;
        private System.Windows.Forms.TextBox txt_SPrice;
        private System.Windows.Forms.TextBox txt_total1;

        public Frm_SbtComponent1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.font_0 = new Font("Tahoma", 9f);
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SbtComponent1_MouseWheel);
        }

        private void add_comnew_Click(object sender, EventArgs e)
        {
            try
            {
                new Z_Comgroup().ShowDialog();
                this.Refresh();
                this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
                this.Refresh();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + " ----خطای غیر منتظره");
            }
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if ((this.txt_PPrice.Text == "") | (this.txt_SPrice.Text == ""))
            {
                MessageBox.Show("قیمت خرید و قیمت فروش نباید خالی باشد");
            }
            else
            {
                if (!this.chk_notaraf.Checked)
                {
                    if (((this.txt_ctmname.Text == "انتخاب طرف حساب(کلیک کنید)") | (this.txt_ctmname.Text == "")) | (this.txt_ctmname.Text == null))
                    {
                        MessageBox.Show("لطفا منبع خرید را مشخص نمایید");
                        return;
                    }
                    if ((this.txt_faktornumber.Text == "") | (this.txt_faktornumber.Text == "0"))
                    {
                        MessageBox.Show("لطفا شماره فاکتور را وارد نمایید");
                        return;
                    }
                }
                else
                {
                    Class1.string_12 = "0";
                    this.txt_ctmname.Text = this.txt_manba.Text;
                }
                if ((((this.dropdown_comname.Text == "") | (this.txt_Count.Text == "")) | (this.txt_Count.Text == "0")) | (this.cmb_Model.Text == ""))
                {
                    MessageBox.Show("اطلاعات به درستی وارد نشده است.تمامی قسمت ها باید دارای اطلاعات باشد.");
                }
                else
                {
                    if (this.txt_Barcode.Text == "")
                    {
                        this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + "Saeedfazelivarzaneh" + "'", new object[0]);
                    }
                    string str2 = "";
                    string str3 = "";
                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_Kala.Rows)
                    {
                        str2 = row.Cells[8].Value.ToString();
                        if ((str2 == this.txt_Barcode.Text) && (str2 != ""))
                        {
                            str3 = "tek";
                        }
                    }
                    if ((this.lRkYiaqIwP.Rows.Count > 0) | (str3 == "tek"))
                    {
                        MessageBox.Show("بارکد وارد شده تکراری است.لطفا اصلاح نمایید");
                    }
                    else
                    {
                        int num = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.cmb_Model.Text + "'"));
                        try
                        {
                            string str4 = this.txt_PPrice.Text.Replace(",", string.Empty).Trim();
                            string str5 = this.txt_SPrice.Text.Replace(",", string.Empty).Trim();
                            if (Convert.ToDouble(str4) > Convert.ToDouble(str5))
                            {
                                MessageBox.Show("قیمت خرید نباید بیشتر از قیمت فروش باشد.لطفا اصلاح نمایید");
                            }
                            else
                            {
                                string str6 = "0";
                                try
                                {
                                    this.bindingSource_1.Filter = string.Format("Com_Name LIKE ''", new object[0]);
                                    this.bindingSource_1.Filter = string.Format(string.Concat(new object[] { "Com_Name LIKE '", this.dropdown_comname.Text, "' And Convert(Number1, 'System.String')  LIKE '", num, "'" }), new object[0]);
                                    if ((this.lobYeojpZx.Rows.Count != 0) && (this.dropdown_comname.SelectedValue.ToString() != null))
                                    {
                                        str6 = this.dropdown_comname.SelectedValue.ToString();
                                    }
                                }
                                catch
                                {
                                    str6 = "0";
                                }
                                double num2 = Convert.ToDouble(this.txt_Count.Text) * Convert.ToDouble(str4);
                                double num3 = Convert.ToDouble(this.txt_Count.Text) * Convert.ToDouble(str5);
                                this.dgv_Kala.Rows.Add();
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[1].Value = this.dropdown_comname.Text;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[2].Value = this.txt_Count.Text;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[3].Value = this.txt_ctmname.Text;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[4].Value = str4;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[5].Value = str5;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[6].Value = Convert.ToString(num2);
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[7].Value = Convert.ToString(num3);
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[8].Value = this.txt_Barcode.Text;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[9].Value = num;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[10].Value = Class1.string_12;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[11].Value = this.txt_faktornumber.Text;
                                this.dgv_Kala.Rows[this.dgv_Kala.Rows.Count - 1].Cells[12].Value = str6;
                                this.dropdown_comname.Text = "";
                                this.txt_Barcode.Text = "";
                                this.txt_Count.Text = "1";
                                this.txt_PPrice.Text = "0";
                                this.txt_SPrice.Text = "0";
                                this.txt_Barcode.Focus();
                                this.txt_faktornumber.Enabled = false;
                                this.txt_ctmname.Enabled = false;
                                double num4 = 0.0;
                                foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_Kala.Rows)
                                {
                                    num4 += Convert.ToDouble(row2.Cells[6].Value);
                                }
                                this.txt_total1.Text = num4.ToString();
                                this.textBox1.Text = num4.ToString();
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            if (this.dgv_Kala.Rows.Count > 0)
            {
                if (MessageBox.Show("آیا مطمئن هستید که می خواهید بدون ذخیره کالاهایی که به لیست اضافه نموده اید خارج شوید؟در صورت خروج اطلاعات وارد شده ذخیره نمی شوند", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    base.Close();
                }
            }
            else
            {
                base.Close();
            }
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if (this.dgv_Kala.Rows.Count <= 0)
            {
                MessageBox.Show("هیچ قطعه یا کالایی به لیست اضافه نشده است", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                if (this.checkBox1.Checked)
                {
                    if (this.txt_ctmname.Text == "انتخاب طرف حساب(کلیک کنید)")
                    {
                        MessageBox.Show("لطفا طرف حساب موردنظر را انتخاب نمایید");
                        return;
                    }
                    if (Class1.string_12 == "")
                    {
                        MessageBox.Show("لطفا طرف حساب موردنظر را انتخاب نمایید");
                        return;
                    }
                }
                try
                {
                    if (!this.rdb_kasrNO.Checked && !this.rdb_kkasrok.Checked)
                    {
                        MessageBox.Show("لطفا یکی از گزینه های موجود مربوط به صندوق رااز سمت راست انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                    }
                    else
                    {
                        if (this.txt_bedAmount.Text == "")
                        {
                            this.txt_bedAmount.Text = "0";
                        }
                        double num = Convert.ToDouble(this.txt_total1.Text.Replace(",", string.Empty).Trim());
                        double num2 = Convert.ToDouble(this.txt_bedAmount.Text.Replace(",", string.Empty).Trim());
                        double num3 = 0.0;
                        foreach (DataGridViewRow row in (IEnumerable) this.dgv_Kala.Rows)
                        {
                            num3 += Convert.ToDouble(row.Cells[6].Value);
                        }
                        string str = "";
                        string str2 = "";
                        foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_Kala.Rows)
                        {
                            object obj2 = str;
                            str = string.Concat(new object[] { obj2, row2.Cells[1].Value, " به تعداد ", (string) row2.Cells[2].Value, " عدد و به قیمت خرید هر عدد ", (string) row2.Cells[4].Value, "\r\n" });
                        }
                        str = "بابت خرید قطعه: \r\n" + str;
                        str2 = "پرداختی از صندوق بابت خرید قطعه/کالا";
                        if (this.rdb_kasrNO.Checked)
                        {
                            str2 = "پرداختی بابت خرید قطعه/کالا";
                        }
                        SqlTransaction transaction = null;
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command = new SqlCommand {
                            Connection = connection
                        };
                        connection.Open();
                        transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                        try
                        {
                            SqlCommand command2 = new SqlCommand("SELECT Count(*) FROM Component WITH (TABLOCK, UPDLOCK, HOLDLOCK) ", connection) {
                                Transaction = transaction
                            };
                            command2.ExecuteReader().Close();
                            command.CommandText = string.Concat(new object[] { "insert into shfaktor (sh_faktor, ctm_name, ctmid, Com_PDate, Com_JPrice) VALUES (N'", this.txt_faktornumber.Text, "', '", this.txt_ctmname.Text, "', N'", Convert.ToInt32(Class1.string_12), "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", num, "')" });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            for (int i = 0; i < this.dgv_Kala.Rows.Count; i++)
                            {
                                if (this.dgv_Kala.RowCount > 0)
                                {
                                    string str3 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[1].Value);
                                    string str4 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[2].Value);
                                    string str5 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[3].Value);
                                    string str6 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[4].Value);
                                    string str7 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[5].Value);
                                    string str8 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[6].Value);
                                    string str9 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[7].Value);
                                    string str10 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[8].Value);
                                    string str11 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[9].Value);
                                    string str12 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[10].Value);
                                    string str13 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[11].Value);
                                    string str14 = Convert.ToString(this.dgv_Kala.Rows[i].Cells[12].Value);
                                    this.bindingSource_1.Filter = string.Format("Com_Name LIKE ''", new object[0]);
                                    this.bindingSource_1.Filter = string.Format("Convert(ID, 'System.String') LIKE '" + str14 + "' And Convert(Number1, 'System.String')  LIKE '" + str11 + "'", new object[0]);
                                    if (this.chk_moshabeh.Checked)
                                    {
                                        if (this.lobYeojpZx.Rows.Count != 0)
                                        {
                                            string s = this.lobYeojpZx.Rows[0].Cells[0].Value.ToString();
                                            string str16 = this.lobYeojpZx.Rows[0].Cells[2].Value.ToString();
                                            int num5 = Convert.ToInt32(str4) + Convert.ToInt32(str16);
                                            command.CommandText = string.Concat(new object[] { 
                                                "update Component set Com_Name= N'", str3, "',Com_Count='", num5, "',Com_Shop= N'", str5, "',Com_PPrice='", str6, "',Com_SPrice='", str7, "',Number1='", str11, "',Text1='", str12, "',Richtext1='", str13,
                                                "' WHERE ID=", int.Parse(s)
                                            });
                                            command.Transaction = transaction;
                                            command.ExecuteNonQuery();
                                        }
                                        else
                                        {
                                            command.CommandText = string.Concat(new object[] { 
                                                "insert into Component (Com_Name, Com_Count, Com_Shop, Com_PPrice, Com_SPrice, Com_PDate, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Text1, Richtext1) VALUES (N'", str3, "', '", Convert.ToInt32(str4), "', N'", str5, "', '", Convert.ToDouble(str6), "', '", Convert.ToDouble(str7), "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str8, "', '", str9,
                                                "', N'", str10, "', N'", str11, "', N'", str12, "', N'", str13, "')"
                                            });
                                            command.Transaction = transaction;
                                            command.ExecuteNonQuery();
                                        }
                                    }
                                    else
                                    {
                                        command.CommandText = string.Concat(new object[] { 
                                            "insert into Component (Com_Name, Com_Count, Com_Shop, Com_PPrice, Com_SPrice, Com_PDate, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Text1, Richtext1) VALUES (N'", str3, "', '", Convert.ToInt32(str4), "', N'", str5, "', '", Convert.ToDouble(str6), "', '", Convert.ToDouble(str7), "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str8, "', '", str9,
                                            "', N'", str10, "', N'", str11, "', N'", str12, "', N'", str13, "')"
                                        });
                                        command.Transaction = transaction;
                                        command.ExecuteNonQuery();
                                    }
                                    command.CommandText = string.Concat(new object[] { 
                                        "insert into faktorkharid (Com_Name, Com_Count, Com_Shop, Com_PPrice, Com_SPrice, Com_PDate, ComPPrice_Sum, ComSPrice_Sum, Barcode, Number1, Text1, Richtext1) VALUES (N'", str3, "', '", Convert.ToInt32(str4), "', N'", str5, "', '", Convert.ToDouble(str6), "', '", Convert.ToDouble(str7), "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str8, "', '", str9,
                                        "', N'", str10, "', N'", str11, "', N'", str12, "', N'", str13, "')"
                                    });
                                    command.Transaction = transaction;
                                    command.ExecuteNonQuery();
                                }
                            }
                            try
                            {
                                int num6 = 0;
                                while (num6 < this.dgv_Kala.Rows.Count)
                                {
                                    if (this.dgv_Kala.RowCount > 0)
                                    {
                                        this.dgv_Kala.Rows.Remove(this.dgv_Kala.Rows[0]);
                                    }
                                }
                            }
                            catch
                            {
                            }
                            if (this.checkBox1.Checked & this.rdb_kasrNO.Checked)
                            {
                                try
                                {
                                    string str17 = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                                    this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", Class1.string_12, "', N'0', '", num, "', N'", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str17, "', '", str, "')" }));
                                    if (num2 > 0.0)
                                    {
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", Class1.string_12, "', N'", num2, "', '0', N'", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str17, "', '", str2, "')" }));
                                    }
                                    PersianCalendar calendar = new PersianCalendar();
                                    string str18 = "";
                                    string str19 = "";
                                    int num7 = calendar.GetMonth(DateTime.Now);
                                    int num8 = calendar.GetDayOfMonth(DateTime.Now);
                                    if (num7 < 10)
                                    {
                                        str18 = "0";
                                    }
                                    if (num8 < 10)
                                    {
                                        str19 = "0";
                                    }
                                    string str20 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str18, calendar.GetMonth(DateTime.Now), "/", str19, calendar.GetDayOfMonth(DateTime.Now) });
                                    string str21 = DateTime.Now.ToString("T");
                                    string str22 = "ایجاد حساب دفتری متفرقه بابت ثبت قطعه/کالا در انبار برای مشتری با کد:" + Class1.string_12;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str20 + "', N'" + str21 + "', N'" + str22 + "' )");
                                }
                                catch (Exception exception)
                                {
                                    MessageBox.Show(exception.Message + "ثبت مبلغ در حساب دفتری طرف حساب موردنظر ثبت نشد/لطفا به صورت دستی مبلغ موردنظر را در حساب شخص موردنظر در قسمت حساب های دفتری متفرقه وارد نمایید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                }
                            }
                            if (this.checkBox1.Checked & this.rdb_kkasrok.Checked)
                            {
                                try
                                {
                                    string str23 = this.txt_ctmname.Text.Remove(this.txt_ctmname.Text.IndexOf('-'));
                                    this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1, Tick1) VALUES (N'", Class1.string_12, "', N'0', '", num, "', N'", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str23, "', '", str, "', '", 1, "')" }));
                                    if (num2 > 0.0)
                                    {
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1, Tick1) VALUES (N'", Class1.string_12, "', N'", num2, "', '0', N'", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str23, "', '", str2, "', '", 1, "')" }));
                                    }
                                    PersianCalendar calendar2 = new PersianCalendar();
                                    string str24 = "";
                                    string str25 = "";
                                    int num9 = calendar2.GetMonth(DateTime.Now);
                                    int num10 = calendar2.GetDayOfMonth(DateTime.Now);
                                    if (num9 < 10)
                                    {
                                        str24 = "0";
                                    }
                                    if (num10 < 10)
                                    {
                                        str25 = "0";
                                    }
                                    string str26 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str24, calendar2.GetMonth(DateTime.Now), "/", str25, calendar2.GetDayOfMonth(DateTime.Now) });
                                    string str27 = DateTime.Now.ToString("T");
                                    string str28 = "ایجاد حساب دفتری متفرقه بابت ثبت قطعه/کالا در انبار برای مشتری با کد:" + Class1.string_12;
                                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str26 + "', N'" + str27 + "', N'" + str28 + "' )");
                                }
                                catch (Exception exception2)
                                {
                                    MessageBox.Show(exception2.Message + "ثبت مبلغ در حساب دفتری طرف حساب موردنظر ثبت نشد/لطفا به صورت دستی مبلغ موردنظر را در حساب شخص موردنظر در قسمت حساب های دفتری متفرقه وارد نمایید.", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                }
                            }
                            transaction.Commit();
                            connection.Close();
                        }
                        catch (Exception exception3)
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
                            MessageBox.Show(exception3.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                            return;
                        }
                        string str29 = "-1";
                        string str30 = "خرید قطعه/کالا";
                        string str31 = Convert.ToString(num3);
                        PersianCalendar calendar3 = new PersianCalendar();
                        string str32 = "";
                        string str33 = "";
                        int month = calendar3.GetMonth(DateTime.Now);
                        int dayOfMonth = calendar3.GetDayOfMonth(DateTime.Now);
                        if (month < 10)
                        {
                            str32 = "0";
                        }
                        if (dayOfMonth < 10)
                        {
                            str33 = "0";
                        }
                        string str34 = string.Concat(new object[] { calendar3.GetYear(DateTime.Now), "/", str32, calendar3.GetMonth(DateTime.Now), "/", str33, calendar3.GetDayOfMonth(DateTime.Now) });
                        string str35 = DateTime.Now.ToString("T");
                        string str36 = "ثبت قطعه/کالا در انبار\r\n" + str;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str34 + "', N'" + str35 + "', N'" + str36 + "' )");
                        if (this.rdb_kkasrok.Checked)
                        {
                            if (this.checkBox1.Checked)
                            {
                                str31 = num2.ToString();
                            }
                            Frm_SbtPCash cash2 = new Frm_SbtPCash {
                                String_0 = str29,
                                String_2 = str30,
                                DataCost = str31,
                                DataFor = str,
                                Dataenserafcom = "2"
                            };
                            cash2.ShowDialog();
                        }
                        this.chk_notaraf.Checked = false;
                        this.chk_notaraf.Enabled = true;
                        this.txt_manba.Text = "";
                        this.dropdown_comname.Text = "";
                        this.txt_Barcode.Text = "";
                        this.txt_faktornumber.Text = "0";
                        this.txt_Count.Text = "";
                        this.txt_PPrice.Text = "0";
                        this.txt_SPrice.Text = "0";
                        this.txt_total1.Text = "0";
                        this.txt_ctmname.Text = "انتخاب طرف حساب(کلیک کنید)";
                        this.checkBox1.Checked = false;
                        this.txt_bedAmount.Text = "0";
                        Class1.string_12 = "";
                        this.txt_Barcode.Focus();
                        try
                        {
                            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                            SqlCommand command3 = new SqlCommand("SELECT * FROM Component ", this.sqlConnection_0) {
                                Connection = this.sqlConnection_0
                            };
                            this.sqlConnection_0.Open();
                            DataTable table = new DataTable();
                            table.Load(command3.ExecuteReader());
                            this.sqlConnection_0.Close();
                            this.dropdown_comname.DataSource = null;
                            this.dropdown_comname.DataSource = table;
                            this.dropdown_comname.DisplayMember = "Com_Name";
                            this.dropdown_comname.ValueMember = "ID";
                            this.dropdown_comname.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                            this.dropdown_comname.Text = null;
                            this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
                        }
                        catch (Exception exception4)
                        {
                            MessageBox.Show(exception4.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
                catch (Exception exception5)
                {
                    MessageBox.Show(exception5.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.checkBox1.Checked)
            {
                this.label9.Visible = true;
                this.label11.Visible = true;
                this.label13.Visible = true;
                this.label14.Visible = true;
                this.txt_bedAmount.Visible = true;
                this.textBox1.Visible = true;
            }
            else
            {
                this.label9.Visible = false;
                this.txt_bedAmount.Visible = false;
                this.label11.Visible = false;
                this.label13.Visible = false;
                this.label14.Visible = false;
                this.textBox1.Visible = false;
            }
        }

        private void chk_notaraf_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void chk_notaraf_Click(object sender, EventArgs e)
        {
            if (this.dgv_Kala.Rows.Count > 0)
            {
                this.btn_add.Focus();
                MessageBox.Show("قادر به تعویض این گزینه نیستید.در صورت نیاز به ویرایش باید تمامی قطعات اضافه شده به لیست را حذف نمایید ");
            }
            else if (this.chk_notaraf.Checked)
            {
                this.chk_notaraf.Checked = false;
                this.txt_manba.Text = "";
                this.txt_manba.Enabled = false;
                this.checkBox1.Enabled = true;
            }
            else
            {
                this.chk_notaraf.Checked = true;
                this.checkBox1.Checked = false;
                this.checkBox1.Enabled = false;
                this.txt_manba.Enabled = true;
                this.txt_manba.Focus();
            }
        }

        private void dgv_Kala_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.dgv_Kala.CurrentCell.ColumnIndex == 4)
            {
                this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[4].Value = 0;
            }
            if (this.dgv_Kala.CurrentCell.ColumnIndex == 5)
            {
                this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[5].Value = 0;
            }
        }

        private void dgv_Kala_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_Kala_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                double num = Convert.ToDouble(this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[2].Value);
                double num2 = Convert.ToDouble(this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[4].Value);
                double num3 = Convert.ToDouble(this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[5].Value);
                double num4 = num2 * num;
                double num5 = num3 * num;
                this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[6].Value = num4;
                this.dgv_Kala.Rows[this.dgv_Kala.CurrentRow.Index].Cells[7].Value = num5;
                double num6 = 0.0;
                foreach (DataGridViewRow row in (IEnumerable) this.dgv_Kala.Rows)
                {
                    num6 += Convert.ToDouble(row.Cells[6].Value);
                }
                this.txt_total1.Text = num6.ToString();
                this.textBox1.Text = num6.ToString();
            }
            catch (Exception)
            {
                MessageBox.Show("شما مقدار قابل قبولی برای این قطعه وارد ننموده اید لطفا اصلاح نمایید.در صورتی که اصلاح ننمایید با خطاهای جبران ناپذیری روبرو خواهید شد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Kala_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_Kala_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                this.dgv_Kala.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            try
            {
                if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_Kala.NewRowIndex))
                {
                    e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
                }
                if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_Kala.NewRowIndex))
                {
                    e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
                }
                if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_Kala.NewRowIndex))
                {
                    e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
                }
                if ((e.ColumnIndex == 7) && (e.RowIndex != this.dgv_Kala.NewRowIndex))
                {
                    e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
                }
            }
            catch
            {
            }
        }

        private void dgv_Kala_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
        }

        private void dgv_Kala_Click(object sender, EventArgs e)
        {
        }

        private void dgv_Kala_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(this.method_2);
            if (((this.dgv_Kala.CurrentCell.ColumnIndex == 2) | (this.dgv_Kala.CurrentCell.ColumnIndex == 4)) | (this.dgv_Kala.CurrentCell.ColumnIndex == 5))
            {
                System.Windows.Forms.TextBox control = e.Control as System.Windows.Forms.TextBox;
                if (control != null)
                {
                    control.KeyPress += new KeyPressEventHandler(this.method_2);
                }
            }
        }

        private void dgv_Kala_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Kala_MouseUp(object sender, MouseEventArgs e)
        {
        }

        private void dgv_Kala_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                if (this.dgv_Kala.RowCount > 0)
                {
                    this.dgv_Kala.FirstDisplayedScrollingRowIndex = this.dgv_Kala.RowCount - 1;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Kala_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            double num = 0.0;
            foreach (DataGridViewRow row in (IEnumerable) this.dgv_Kala.Rows)
            {
                num += Convert.ToDouble(row.Cells[6].Value);
            }
            this.txt_total1.Text = num.ToString();
            this.textBox1.Text = num.ToString();
            if (this.dgv_Kala.Rows.Count <= 0)
            {
                this.txt_faktornumber.Enabled = true;
                this.txt_ctmname.Enabled = true;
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

        private void dropdown_comname_Enter(object sender, EventArgs e)
        {
            this.dropdown_comname.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.dropdown_comname_VisualListItemFormatting);
        }

        private void dropdown_comname_Leave(object sender, EventArgs e)
        {
            try
            {
                if (this.dropdown_comname.Text != "")
                {
                    string str = "0";
                    try
                    {
                        this.bindingSource_1.Filter = string.Format("Com_Name LIKE ''", new object[0]);
                        this.bindingSource_1.Filter = string.Format("Com_Name LIKE '" + this.dropdown_comname.Text + "'", new object[0]);
                        if ((this.lobYeojpZx.Rows.Count != 0) && (this.dropdown_comname.SelectedValue.ToString() != null))
                        {
                            str = this.dropdown_comname.SelectedValue.ToString();
                        }
                    }
                    catch
                    {
                        str = "0";
                    }
                    if (str != "0")
                    {
                        string str2 = this.class2_0.method_5("SELECT Number1 FROM Component where id= N'" + this.dropdown_comname.SelectedValue + "' ");
                        string str3 = this.class2_0.method_5("SELECT Com_PPrice FROM Component where id= N'" + this.dropdown_comname.SelectedValue + "' ");
                        string str4 = this.class2_0.method_5("SELECT Com_SPrice FROM Component where id= N'" + this.dropdown_comname.SelectedValue + "' ");
                        string str5 = this.class2_0.method_5("SELECT Groupname FROM Comgroup where id= N'" + str2 + "' ");
                        this.lbl_oldgroup.Text = "گروه:( " + str5 + ")  خرید:" + str3 + "  فروش:" + str4;
                    }
                    else
                    {
                        this.lbl_oldgroup.Text = "(قطعه/کالا جدید)";
                    }
                    this.lbl_oldgroup.Visible = true;
                    this.Refresh();
                }
                else
                {
                    this.lbl_oldgroup.Text = "";
                    this.lbl_oldgroup.Visible = true;
                    this.Refresh();
                }
            }
            catch
            {
                if (this.dropdown_comname.Text != "")
                {
                    this.lbl_oldgroup.Text = "(قطعه/کالا جدید)";
                    this.lbl_oldgroup.Visible = true;
                    this.Refresh();
                }
            }
        }

        private void dropdown_comname_SelectedIndexChanged(object sender, PositionChangedEventArgs e)
        {
            try
            {
                if (this.dropdown_comname.Text != "")
                {
                    string str = this.class2_0.method_5("SELECT Number1 FROM Component where id= N'" + this.dropdown_comname.SelectedValue + "' ");
                    string str2 = this.class2_0.method_5("SELECT Com_PPrice FROM Component where id= N'" + this.dropdown_comname.SelectedValue + "' ");
                    string str3 = this.class2_0.method_5("SELECT Com_SPrice FROM Component where id= N'" + this.dropdown_comname.SelectedValue + "' ");
                    string str4 = this.class2_0.method_5("SELECT Groupname FROM Comgroup where id= N'" + str + "' ");
                    this.lbl_oldgroup.Text = "گروه:( " + str4 + ")  خرید:" + str2 + "  فروش:" + str3;
                    this.lbl_oldgroup.Visible = true;
                    this.Refresh();
                }
                else
                {
                    this.lbl_oldgroup.Text = "";
                    this.lbl_oldgroup.Visible = true;
                    this.Refresh();
                }
            }
            catch
            {
                if (this.dropdown_comname.Text != "")
                {
                    this.lbl_oldgroup.Text = "(قطعه/کالا جدید)";
                    this.lbl_oldgroup.Visible = true;
                    this.Refresh();
                }
            }
        }

        private void dropdown_comname_TextChanged(object sender, EventArgs e)
        {
        }

        private void dropdown_comname_VisualListItemFormatting(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void Frm_SbtComponent1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (((e.CloseReason != CloseReason.WindowsShutDown) && ((base.DialogResult == DialogResult.Cancel) && (this.dgv_Kala.Rows.Count > 0))) && (MessageBox.Show("آیا مطمئن هستید که می خواهید بدون ذخیره کالاهایی که به لیست اضافه نموده اید خارج شوید؟در صورت خروج اطلاعات وارد شده ذخیره نمی شوند", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.No))
            {
                e.Cancel = true;
            }
        }

        private void Frm_SbtComponent1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (this.dgv_Kala.Rows.Count > 0)
                {
                    if (MessageBox.Show("آیا مطمئن هستید که می خواهید بدون ذخیره کالاهایی که به لیست اضافه نموده اید خارج شوید؟در صورت خروج اطلاعات وارد شده ذخیره نمی شوند", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                    {
                        base.Close();
                    }
                }
                else
                {
                    base.Close();
                }
            }
        }

        private void Frm_SbtComponent1_Load(object sender, EventArgs e)
        {
            this.txt_Count.MaxLength = 6;
            this.txt_PPrice.MaxLength = 0x13;
            this.txt_SPrice.MaxLength = 0x13;
            try
            {
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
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
                SqlCommand command = new SqlCommand("SELECT * FROM Component ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.dropdown_comname.DataSource = null;
                this.dropdown_comname.DataSource = table;
                this.dropdown_comname.DisplayMember = "Com_Name";
                this.dropdown_comname.ValueMember = "ID";
                this.dropdown_comname.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.dropdown_comname.Text = null;
                this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void Frm_SbtComponent1_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Kala.Focus();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtComponent1));
            this.groupBox1 = new GroupBox();
            this.lbl_oldgroup = new Label();
            this.chk_notaraf = new CheckBox();
            this.txt_manba = new System.Windows.Forms.TextBox();
            this.label10 = new Label();
            this.txt_faktornumber = new System.Windows.Forms.TextBox();
            this.add_comnew = new Button();
            this.label8 = new Label();
            this.txt_ctmname = new Label();
            this.cmb_Model = new ComboBox();
            this.dropdown_comname = new RadDropDownList();
            this.txt_Date = new DateTimeSelector();
            this.label12 = new Label();
            this.txt_Barcode = new System.Windows.Forms.TextBox();
            this.btn_add = new RadButton();
            this.label1 = new Label();
            this.label2 = new Label();
            this.txt_SPrice = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.txt_PPrice = new System.Windows.Forms.TextBox();
            this.label4 = new Label();
            this.txt_Count = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.label6 = new Label();
            this.txt_Name = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.txt_total1 = new System.Windows.Forms.TextBox();
            this.lbl_total1 = new Label();
            this.dgv_Kala = new DataGridView();
            this.groupBox2 = new GroupBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.lRkYiaqIwP = new DataGridView();
            this.rdb_kkasrok = new RadioButton();
            this.rdb_kasrNO = new RadioButton();
            this.lobYeojpZx = new DataGridView();
            this.chk_moshabeh = new CheckBox();
            this.checkBox1 = new CheckBox();
            this.txt_bedAmount = new System.Windows.Forms.TextBox();
            this.label9 = new Label();
            this.label11 = new Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label13 = new Label();
            this.label14 = new Label();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.HmmYgTgZiR = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.IdjYquSsnw = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceSumDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceSumDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.FjuYxrIsFx = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.radif = new DataGridViewTextBoxColumn();
            this.Column1 = new DataGridViewTextBoxColumn();
            this.Column2 = new DataGridViewTextBoxColumn();
            this.Column3 = new DataGridViewTextBoxColumn();
            this.Column4 = new DataGridViewTextBoxColumn();
            this.Column5 = new DataGridViewTextBoxColumn();
            this.Column6 = new DataGridViewTextBoxColumn();
            this.Column7 = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.Column8 = new DataGridViewTextBoxColumn();
            this.Column9 = new DataGridViewTextBoxColumn();
            this.Column10 = new DataGridViewTextBoxColumn();
            this.idcode = new DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            this.dropdown_comname.BeginInit();
            this.btn_add.BeginInit();
            ((ISupportInitialize) this.dgv_Kala).BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            ((ISupportInitialize) this.lRkYiaqIwP).BeginInit();
            ((ISupportInitialize) this.lobYeojpZx).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.lbl_oldgroup);
            this.groupBox1.Controls.Add(this.chk_notaraf);
            this.groupBox1.Controls.Add(this.txt_manba);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txt_faktornumber);
            this.groupBox1.Controls.Add(this.add_comnew);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_ctmname);
            this.groupBox1.Controls.Add(this.cmb_Model);
            this.groupBox1.Controls.Add(this.dropdown_comname);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txt_Barcode);
            this.groupBox1.Controls.Add(this.btn_add);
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
            this.groupBox1.Location = new Point(4, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x335, 0x9f);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.lbl_oldgroup.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_oldgroup.ForeColor = Color.Red;
            this.lbl_oldgroup.Location = new Point(0xb2, 0x18);
            this.lbl_oldgroup.Name = "lbl_oldgroup";
            this.lbl_oldgroup.Size = new Size(0x155, 0x15);
            this.lbl_oldgroup.TabIndex = 60;
            this.lbl_oldgroup.Text = ":";
            this.lbl_oldgroup.TextAlign = ContentAlignment.TopCenter;
            this.lbl_oldgroup.Visible = false;
            this.chk_notaraf.AutoCheck = false;
            this.chk_notaraf.AutoSize = true;
            this.chk_notaraf.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_notaraf.Location = new Point(0x25, 90);
            this.chk_notaraf.Name = "chk_notaraf";
            this.chk_notaraf.Size = new Size(0xa9, 0x18);
            this.chk_notaraf.TabIndex = 8;
            this.chk_notaraf.Text = "ثبت بدون انتخاب طرف حساب";
            this.chk_notaraf.UseVisualStyleBackColor = true;
            this.chk_notaraf.CheckedChanged += new EventHandler(this.chk_notaraf_CheckedChanged);
            this.chk_notaraf.CheckStateChanged += new EventHandler(this.yrlJbHouGy);
            this.chk_notaraf.Click += new EventHandler(this.chk_notaraf_Click);
            this.txt_manba.BackColor = SystemColors.Window;
            this.txt_manba.Enabled = false;
            this.txt_manba.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_manba.Location = new Point(0xd4, 0x7b);
            this.txt_manba.Name = "txt_manba";
            this.txt_manba.RightToLeft = RightToLeft.No;
            this.txt_manba.Size = new Size(0xc2, 0x1c);
            this.txt_manba.TabIndex = 9;
            this.txt_manba.TextAlign = HorizontalAlignment.Center;
            this.txt_manba.TextChanged += new EventHandler(this.txt_manba_TextChanged);
            this.txt_manba.Enter += new EventHandler(this.txt_manba_Enter);
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x87, 0x7f);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x4a, 0x15);
            this.label10.TabIndex = 0x3b;
            this.label10.Text = "شماره فاکتور:";
            this.txt_faktornumber.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_faktornumber.Location = new Point(8, 0x7a);
            this.txt_faktornumber.Name = "txt_faktornumber";
            this.txt_faktornumber.RightToLeft = RightToLeft.No;
            this.txt_faktornumber.Size = new Size(0x7c, 30);
            this.txt_faktornumber.TabIndex = 10;
            this.txt_faktornumber.Text = "0";
            this.txt_faktornumber.TextAlign = HorizontalAlignment.Center;
            this.txt_faktornumber.Enter += new EventHandler(this.txt_faktornumber_Enter);
            this.add_comnew.Cursor = Cursors.Hand;
            this.add_comnew.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.add_comnew.Location = new Point(0x20c, 0x55);
            this.add_comnew.Name = "add_comnew";
            this.add_comnew.Size = new Size(20, 0x1c);
            this.add_comnew.TabIndex = 0x38;
            this.add_comnew.Text = "+";
            this.add_comnew.UseVisualStyleBackColor = true;
            this.add_comnew.Click += new EventHandler(this.add_comnew_Click);
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x2e0, 0x58);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x23, 0x15);
            this.label8.TabIndex = 0x30;
            this.label8.Text = "گروه:";
            this.txt_ctmname.BackColor = Color.MintCream;
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(0xd4, 0x58);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(0xc2, 0x1a);
            this.txt_ctmname.TabIndex = 7;
            this.txt_ctmname.Text = "انتخاب طرف حساب(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x223, 0x55);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xb8, 0x1d);
            this.cmb_Model.TabIndex = 6;
            this.dropdown_comname.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.dropdown_comname.AutoSize = false;
            this.dropdown_comname.BackColor = SystemColors.Control;
            this.dropdown_comname.Font = new Font("B Yekan", 9f);
            this.dropdown_comname.ForeColor = Color.Black;
            this.dropdown_comname.Location = new Point(0x20d, 0x33);
            this.dropdown_comname.Name = "dropdown_comname";
            this.dropdown_comname.RightToLeft = RightToLeft.Yes;
            this.dropdown_comname.RootElement.Alignment = ContentAlignment.TopLeft;
            this.dropdown_comname.RootElement.AutoSize = false;
            this.dropdown_comname.RootElement.CanFocus = true;
            this.dropdown_comname.Size = new Size(0xce, 0x1d);
            this.dropdown_comname.TabIndex = 2;
            this.dropdown_comname.SelectedIndexChanged += new PositionChangedEventHandler(this.dropdown_comname_SelectedIndexChanged);
            this.dropdown_comname.VisualListItemFormatting += new VisualListItemFormattingEventHandler(this.dropdown_comname_VisualListItemFormatting);
            this.dropdown_comname.TextChanged += new EventHandler(this.dropdown_comname_TextChanged);
            this.dropdown_comname.Enter += new EventHandler(this.dropdown_comname_Enter);
            this.dropdown_comname.Leave += new EventHandler(this.dropdown_comname_Leave);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(7, 0x13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x7b, 0x1d);
            this.txt_Date.TabIndex = 0x2f;
            this.txt_Date.UsePersianFormat = true;
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x2e1, 0x17);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x25, 0x15);
            this.label12.TabIndex = 9;
            this.label12.Text = "بارکد:";
            this.txt_Barcode.BackColor = Color.MistyRose;
            this.txt_Barcode.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Barcode.Location = new Point(0x20d, 0x16);
            this.txt_Barcode.Name = "txt_Barcode";
            this.txt_Barcode.RightToLeft = RightToLeft.No;
            this.txt_Barcode.Size = new Size(0xce, 0x1a);
            this.txt_Barcode.TabIndex = 1;
            this.txt_Barcode.TextAlign = HorizontalAlignment.Center;
            this.txt_Barcode.TextChanged += new EventHandler(this.txt_Barcode_TextChanged);
            this.btn_add.Cursor = Cursors.Hand;
            this.btn_add.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_add.Location = new Point(0x20d, 0x7a);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new Size(0xce, 0x1f);
            this.btn_add.TabIndex = 11;
            this.btn_add.Text = "افزودن به لیست";
            this.btn_add.Click += new EventHandler(this.btn_add_Click);
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x2e0, 0x38);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x4d, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام قطعه/کالا:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x19b, 90);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x3d, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "منبع خرید:";
            this.label2.Click += new EventHandler(this.label2_Click);
            this.txt_SPrice.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SPrice.Location = new Point(7, 0x35);
            this.txt_SPrice.Name = "txt_SPrice";
            this.txt_SPrice.RightToLeft = RightToLeft.No;
            this.txt_SPrice.Size = new Size(0x7b, 30);
            this.txt_SPrice.TabIndex = 5;
            this.txt_SPrice.Text = "0";
            this.txt_SPrice.TextAlign = HorizontalAlignment.Center;
            this.txt_SPrice.TextChanged += new EventHandler(this.txt_SPrice_TextChanged);
            this.txt_SPrice.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x1d2, 0x38);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x26, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "تعداد:";
            this.txt_PPrice.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_PPrice.Location = new Point(0xd4, 0x35);
            this.txt_PPrice.Name = "txt_PPrice";
            this.txt_PPrice.RightToLeft = RightToLeft.No;
            this.txt_PPrice.Size = new Size(0x80, 30);
            this.txt_PPrice.TabIndex = 4;
            this.txt_PPrice.Text = "0";
            this.txt_PPrice.TextAlign = HorizontalAlignment.Center;
            this.txt_PPrice.TextChanged += new EventHandler(this.txt_PPrice_TextChanged);
            this.txt_PPrice.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x157, 0x38);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x43, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "قیمت خرید:";
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(0x1a0, 0x35);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.RightToLeft = RightToLeft.No;
            this.txt_Count.Size = new Size(0x30, 30);
            this.txt_Count.TabIndex = 3;
            this.txt_Count.Text = "1";
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x84, 0x38);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x4a, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "قیمت فروش:";
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x85, 0x15);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x27, 0x15);
            this.label6.TabIndex = 6;
            this.label6.Text = "تاریخ:";
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0x20d, 0x35);
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0xce, 0x1c);
            this.txt_Name.TabIndex = 2;
            this.txt_Name.TabStop = false;
            this.txt_Name.TextAlign = HorizontalAlignment.Center;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(4, 0x202);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x26, 0x15);
            this.label7.TabIndex = 12;
            this.label7.Text = "ریال";
            this.txt_total1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_total1.Location = new Point(0x2f, 0x1fd);
            this.txt_total1.Name = "txt_total1";
            this.txt_total1.ReadOnly = true;
            this.txt_total1.Size = new Size(0x7c, 30);
            this.txt_total1.TabIndex = 11;
            this.txt_total1.Text = "0";
            this.txt_total1.TextAlign = HorizontalAlignment.Center;
            this.txt_total1.TextChanged += new EventHandler(this.txt_total1_TextChanged);
            this.lbl_total1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_total1.Location = new Point(0xad, 0x202);
            this.lbl_total1.Name = "lbl_total1";
            this.lbl_total1.Size = new Size(0x33, 0x15);
            this.lbl_total1.TabIndex = 10;
            this.lbl_total1.Text = "جمع کل:";
            this.dgv_Kala.AllowUserToAddRows = false;
            this.dgv_Kala.AllowUserToResizeColumns = false;
            this.dgv_Kala.AllowUserToResizeRows = false;
            this.dgv_Kala.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Kala.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Kala.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Kala.Columns.AddRange(new DataGridViewColumn[] { this.radif, this.Column1, this.Column2, this.Column3, this.Column4, this.Column5, this.Column6, this.Column7, this.Barcode, this.Column8, this.Column9, this.Column10, this.idcode });
            this.dgv_Kala.Cursor = Cursors.Default;
            this.dgv_Kala.EnableHeadersVisualStyles = false;
            this.dgv_Kala.Location = new Point(7, 13);
            this.dgv_Kala.MultiSelect = false;
            this.dgv_Kala.Name = "dgv_Kala";
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Kala.RowsDefaultCellStyle = style2;
            this.dgv_Kala.RowTemplate.Height = 0x20;
            this.dgv_Kala.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Kala.Size = new Size(0x328, 0x137);
            this.dgv_Kala.TabIndex = 12;
            this.dgv_Kala.CellBeginEdit += new DataGridViewCellCancelEventHandler(this.dgv_Kala_CellBeginEdit);
            this.dgv_Kala.CellClick += new DataGridViewCellEventHandler(this.dgv_Kala_CellClick);
            this.dgv_Kala.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_Kala_CellEndEdit);
            this.dgv_Kala.CellEnter += new DataGridViewCellEventHandler(this.dgv_Kala_CellEnter);
            this.dgv_Kala.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Kala_CellFormatting);
            this.dgv_Kala.CellMouseDoubleClick += new DataGridViewCellMouseEventHandler(this.dgv_Kala_CellMouseDoubleClick);
            this.dgv_Kala.EditingControlShowing += new DataGridViewEditingControlShowingEventHandler(this.dgv_Kala_EditingControlShowing);
            this.dgv_Kala.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgv_Kala_RowsAdded);
            this.dgv_Kala.RowsRemoved += new DataGridViewRowsRemovedEventHandler(this.dgv_Kala_RowsRemoved);
            this.dgv_Kala.Click += new EventHandler(this.dgv_Kala_Click);
            this.dgv_Kala.MouseEnter += new EventHandler(this.dgv_Kala_MouseEnter);
            this.dgv_Kala.MouseUp += new MouseEventHandler(this.dgv_Kala_MouseUp);
            this.groupBox2.BackColor = Color.Transparent;
            this.groupBox2.Controls.Add(this.dgv_Kala);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(4, 0xad);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x335, 0x148);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Enter += new EventHandler(this.groupBox2_Enter);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(5, 0x23e);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x13;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x5e, 0x23e);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x88, 0x1f);
            this.btn_Sabt.TabIndex = 0x12;
            this.btn_Sabt.Text = "ذخیره اطلاعات وارد شده";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.lRkYiaqIwP.AllowUserToAddRows = false;
            this.lRkYiaqIwP.AllowUserToDeleteRows = false;
            this.lRkYiaqIwP.AutoGenerateColumns = false;
            this.lRkYiaqIwP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lRkYiaqIwP.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn, this.IdjYquSsnw, this.comSPriceDataGridViewTextBoxColumn, this.comPPriceSumDataGridViewTextBoxColumn, this.comSPriceSumDataGridViewTextBoxColumn, this.FjuYxrIsFx });
            this.lRkYiaqIwP.DataSource = this.bindingSource_0;
            this.lRkYiaqIwP.Location = new Point(0x34e, 0x63);
            this.lRkYiaqIwP.Name = "dataGridView1";
            this.lRkYiaqIwP.ReadOnly = true;
            this.lRkYiaqIwP.Size = new Size(240, 0x83);
            this.lRkYiaqIwP.TabIndex = 10;
            this.lRkYiaqIwP.TabStop = false;
            this.lRkYiaqIwP.Visible = false;
            this.rdb_kkasrok.AutoSize = true;
            this.rdb_kkasrok.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_kkasrok.ForeColor = Color.Red;
            this.rdb_kkasrok.Location = new Point(0x1e8, 0x1fb);
            this.rdb_kkasrok.Name = "rdb_kkasrok";
            this.rdb_kkasrok.Size = new Size(0x99, 0x19);
            this.rdb_kkasrok.TabIndex = 14;
            this.rdb_kkasrok.Text = "ثبت با کسر مبلغ از صندوق";
            this.rdb_kkasrok.UseVisualStyleBackColor = true;
            this.rdb_kkasrok.CheckedChanged += new EventHandler(this.rdb_kkasrok_CheckedChanged);
            this.rdb_kasrNO.AutoSize = true;
            this.rdb_kasrNO.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_kasrNO.ForeColor = Color.Blue;
            this.rdb_kasrNO.Location = new Point(0x28b, 0x1fb);
            this.rdb_kasrNO.Name = "rdb_kasrNO";
            this.rdb_kasrNO.Size = new Size(170, 0x19);
            this.rdb_kasrNO.TabIndex = 13;
            this.rdb_kasrNO.TabStop = true;
            this.rdb_kasrNO.Text = "ثبت بدون کسر مبلغ از صندوق";
            this.rdb_kasrNO.UseVisualStyleBackColor = true;
            this.lobYeojpZx.AllowUserToAddRows = false;
            this.lobYeojpZx.AllowUserToDeleteRows = false;
            this.lobYeojpZx.AutoGenerateColumns = false;
            this.lobYeojpZx.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.lobYeojpZx.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn3, this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn5, this.HmmYgTgZiR, this.dataGridViewTextBoxColumn7, this.dataGridViewTextBoxColumn8, this.dataGridViewTextBoxColumn9, this.dataGridViewTextBoxColumn10 });
            this.lobYeojpZx.DataSource = this.bindingSource_1;
            this.lobYeojpZx.Location = new Point(0x34e, 0xfd);
            this.lobYeojpZx.Name = "dataGridView2";
            this.lobYeojpZx.ReadOnly = true;
            this.lobYeojpZx.Size = new Size(0x16b, 0x4c);
            this.lobYeojpZx.TabIndex = 14;
            this.lobYeojpZx.TabStop = false;
            this.lobYeojpZx.Visible = false;
            this.chk_moshabeh.AutoSize = true;
            this.chk_moshabeh.Checked = true;
            this.chk_moshabeh.CheckState = CheckState.Checked;
            this.chk_moshabeh.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_moshabeh.Location = new Point(9, 0x21f);
            this.chk_moshabeh.Name = "chk_moshabeh";
            this.chk_moshabeh.Size = new Size(0xd8, 0x18);
            this.chk_moshabeh.TabIndex = 0x11;
            this.chk_moshabeh.Text = "تعداد و قیمت قطعات مشابه آپدیت شود";
            this.chk_moshabeh.UseVisualStyleBackColor = true;
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.checkBox1.Location = new Point(0x29f, 0x221);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new Size(150, 0x18);
            this.checkBox1.TabIndex = 15;
            this.checkBox1.Text = "ثبت در حساب های دفتری";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new EventHandler(this.checkBox1_CheckedChanged);
            this.txt_bedAmount.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bedAmount.Location = new Point(0x1bb, 0x23f);
            this.txt_bedAmount.Name = "txt_bedAmount";
            this.txt_bedAmount.RightToLeft = RightToLeft.No;
            this.txt_bedAmount.Size = new Size(0x8a, 30);
            this.txt_bedAmount.TabIndex = 0x10;
            this.txt_bedAmount.Text = "0";
            this.txt_bedAmount.TextAlign = HorizontalAlignment.Center;
            this.txt_bedAmount.Visible = false;
            this.txt_bedAmount.TextChanged += new EventHandler(this.txt_bedAmount_TextChanged);
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x247, 580);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0xf5, 0x15);
            this.label9.TabIndex = 0x3e;
            this.label9.Text = "وجه پرداخت شده بابت این فاکتور به طرف حساب:";
            this.label9.Visible = false;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x192, 0x221);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x26, 0x15);
            this.label11.TabIndex = 0x41;
            this.label11.Text = "ریال";
            this.label11.Visible = false;
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(0x1bb, 0x21e);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(0x8a, 30);
            this.textBox1.TabIndex = 0x40;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.Visible = false;
            this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x247, 0x222);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x33, 0x15);
            this.label13.TabIndex = 0x3f;
            this.label13.Text = "جمع کل:";
            this.label13.Visible = false;
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x191, 580);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x26, 0x15);
            this.label14.TabIndex = 0x42;
            this.label14.Text = "ریال";
            this.label14.Visible = false;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "Com_Name";
            this.dataGridViewTextBoxColumn2.HeaderText = "Com_Name";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Com_Count";
            this.dataGridViewTextBoxColumn3.HeaderText = "Com_Count";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.DataPropertyName = "Com_Shop";
            this.dataGridViewTextBoxColumn4.HeaderText = "Com_Shop";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Com_PDate";
            this.dataGridViewTextBoxColumn5.HeaderText = "Com_PDate";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.HmmYgTgZiR.DataPropertyName = "Com_PPrice";
            this.HmmYgTgZiR.HeaderText = "Com_PPrice";
            this.HmmYgTgZiR.Name = "dataGridViewTextBoxColumn6";
            this.HmmYgTgZiR.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.DataPropertyName = "Com_SPrice";
            this.dataGridViewTextBoxColumn7.HeaderText = "Com_SPrice";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.DataPropertyName = "ComPPrice_Sum";
            this.dataGridViewTextBoxColumn8.HeaderText = "ComPPrice_Sum";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.DataPropertyName = "ComSPrice_Sum";
            this.dataGridViewTextBoxColumn9.HeaderText = "ComSPrice_Sum";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.DataPropertyName = "Barcode";
            this.dataGridViewTextBoxColumn10.HeaderText = "Barcode";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.bindingSource_1.DataMember = "Component";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            this.comNameDataGridViewTextBoxColumn.HeaderText = "Com_Name";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            this.comCountDataGridViewTextBoxColumn.HeaderText = "Com_Count";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            this.comShopDataGridViewTextBoxColumn.HeaderText = "Com_Shop";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.IdjYquSsnw.DataPropertyName = "Com_PPrice";
            this.IdjYquSsnw.HeaderText = "Com_PPrice";
            this.IdjYquSsnw.Name = "comPPriceDataGridViewTextBoxColumn";
            this.IdjYquSsnw.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "Com_SPrice";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceSumDataGridViewTextBoxColumn.DataPropertyName = "ComPPrice_Sum";
            this.comPPriceSumDataGridViewTextBoxColumn.HeaderText = "ComPPrice_Sum";
            this.comPPriceSumDataGridViewTextBoxColumn.Name = "comPPriceSumDataGridViewTextBoxColumn";
            this.comPPriceSumDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceSumDataGridViewTextBoxColumn.DataPropertyName = "ComSPrice_Sum";
            this.comSPriceSumDataGridViewTextBoxColumn.HeaderText = "ComSPrice_Sum";
            this.comSPriceSumDataGridViewTextBoxColumn.Name = "comSPriceSumDataGridViewTextBoxColumn";
            this.comSPriceSumDataGridViewTextBoxColumn.ReadOnly = true;
            this.FjuYxrIsFx.DataPropertyName = "Barcode";
            this.FjuYxrIsFx.HeaderText = "Barcode";
            this.FjuYxrIsFx.Name = "barcodeDataGridViewTextBoxColumn";
            this.FjuYxrIsFx.ReadOnly = true;
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.radif.HeaderText = "ردیف";
            this.radif.Name = "radif";
            this.radif.ReadOnly = true;
            this.radif.Width = 40;
            this.Column1.HeaderText = "نام قطعه/کالا";
            this.Column1.Name = "Column1";
            this.Column1.Width = 140;
            this.Column2.HeaderText = "تعداد";
            this.Column2.Name = "Column2";
            this.Column2.Width = 60;
            this.Column3.HeaderText = "منبع خرید";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 90;
            this.Column4.HeaderText = "قیمت خرید";
            this.Column4.Name = "Column4";
            this.Column4.Width = 90;
            this.Column5.HeaderText = "قیمت فروش";
            this.Column5.Name = "Column5";
            this.Column6.HeaderText = "جمع قیمت خرید";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            this.Column6.Width = 0x73;
            this.Column7.HeaderText = "جمع قیمت فروش";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 0x7d;
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Column8.HeaderText = "کد سرفصل";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column9.HeaderText = "کد طرف حساب";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Width = 120;
            this.Column10.HeaderText = "شماره فاکتور";
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            this.Column10.Width = 120;
            this.idcode.HeaderText = "کد قطعه موجود";
            this.idcode.Name = "idcode";
            this.idcode.ReadOnly = true;
            this.idcode.Visible = false;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(830, 0x264);
            base.Controls.Add(this.label14);
            base.Controls.Add(this.label11);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.label13);
            base.Controls.Add(this.txt_bedAmount);
            base.Controls.Add(this.label9);
            base.Controls.Add(this.checkBox1);
            base.Controls.Add(this.chk_moshabeh);
            base.Controls.Add(this.lobYeojpZx);
            base.Controls.Add(this.rdb_kkasrok);
            base.Controls.Add(this.label7);
            base.Controls.Add(this.rdb_kasrNO);
            base.Controls.Add(this.txt_total1);
            base.Controls.Add(this.lbl_total1);
            base.Controls.Add(this.lRkYiaqIwP);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_SbtComponent1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "خرید قطعه/کالا";
            base.FormClosing += new FormClosingEventHandler(this.Frm_SbtComponent1_FormClosing);
            base.Load += new EventHandler(this.Frm_SbtComponent1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtComponent1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.dropdown_comname.EndInit();
            this.btn_add.EndInit();
            ((ISupportInitialize) this.dgv_Kala).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            ((ISupportInitialize) this.lRkYiaqIwP).EndInit();
            ((ISupportInitialize) this.lobYeojpZx).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
        }

        private void method_1(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void method_2(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void method_3(object sender, EventArgs e)
        {
        }

        private void rdb_kkasrok_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!this.textBox1.Text.Contains("-") && (this.textBox1.Text != string.Empty))
            {
                this.textBox1.Text = string.Format("{0:N0}", double.Parse(this.textBox1.Text.Replace(",", "")));
                this.textBox1.Select(this.textBox1.TextLength, 0);
            }
        }

        private void txt_Barcode_TextChanged(object sender, EventArgs e)
        {
            this.bindingSource_0.Filter = string.Format("Barcode LIKE '" + this.txt_Barcode.Text + "'", new object[0]);
        }

        private void txt_bedAmount_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_bedAmount.Text.Contains("-") && (this.txt_bedAmount.Text != string.Empty))
            {
                this.txt_bedAmount.Text = string.Format("{0:N0}", double.Parse(this.txt_bedAmount.Text.Replace(",", "")));
                this.txt_bedAmount.Select(this.txt_bedAmount.TextLength, 0);
            }
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            string text = this.txt_ctmname.Text;
            Class1.string_2 = "";
            Class1.string_1 = "NO";
            new Frm_Selectctm().ShowDialog();
            if (Class1.string_2 != "")
            {
                this.txt_ctmname.Text = Class1.string_2;
                this.chk_notaraf.Enabled = false;
            }
            else
            {
                Class1.string_2 = text;
            }
        }

        private void txt_faktornumber_Enter(object sender, EventArgs e)
        {
            if (this.dgv_Kala.Rows.Count > 0)
            {
                this.btn_add.Focus();
                MessageBox.Show("قادر به تعویض شماره فاکتور نیستید.در صورت نیاز به تعویض شماره فاکتور باید تمامی قطعات اضافه شده به لیست را حذف نمایید ");
            }
        }

        private void txt_manba_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_manba_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_Name_Enter(object sender, EventArgs e)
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

        private void txt_SPrice_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_SPrice.Text.Contains("-") && (this.txt_SPrice.Text != string.Empty))
            {
                this.txt_SPrice.Text = string.Format("{0:N0}", double.Parse(this.txt_SPrice.Text.Replace(",", "")));
                this.txt_SPrice.Select(this.txt_SPrice.TextLength, 0);
            }
        }

        private void txt_total1_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_total1.Text.Contains("-") && (this.txt_total1.Text != string.Empty))
            {
                this.txt_total1.Text = string.Format("{0:N0}", double.Parse(this.txt_total1.Text.Replace(",", "")));
                this.txt_total1.Select(this.txt_total1.TextLength, 0);
            }
        }

        private void yrlJbHouGy(object sender, EventArgs e)
        {
        }
    }
}

