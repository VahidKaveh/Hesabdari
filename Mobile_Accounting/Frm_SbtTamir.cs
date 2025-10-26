namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
    using PARSGREEN.API_SendSMS;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using TakHesab.Properties;
    using TakHesab.SMSService;
    using Telerik.WinControls.UI;

    public class Frm_SbtTamir : Form
    {
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private Button add_comnew;
        private BackgroundWorker backgroundWorker_0;
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private bool bool_0;
        private bool bool_1;
        private bool bool_2;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private Button btn_Enseraf;
        private Button btn_Sbt;
        private Button button1;
        private CheckBoxX checkBoxX_0;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private ComboBox cmb_Rprman;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn ComCost;
        private DataGridViewTextBoxColumn ComCount;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComName;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private static DateTime dateTime_0;
        private DataGridView dgv_Com;
        private DataGridView dgv_Tamir;
        private DataGridView dgv_tovzih;
        private DataGridView dgv_UsedCom;
        private double double_0;
        private double double_1;
        private Font font_0;
        private GroupBox grpbox_Component;
        private GroupBox grpbox_Count;
        private GroupBox grpbox_NotRepaired;
        private GroupBox grpbox_Sbtrepaire;
        private GroupBox grpbox_UsedCom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private int int_0;
        private int int_1;
        private int int_2;
        private int int_3;
        private DataGridViewTextBoxColumn jpprice;
        private DataGridViewTextBoxColumn jspricef;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_Count;
        private Label lbl_Discription;
        private LabelX lbl_worked;
        private System.Windows.Forms.TextBox lblmakhfiCom;
        private ListBox listBox1;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private n_hesabdataDataSet n_hesabdataDataSet_0;
        private DataGridViewCheckBoxColumn Orderback;
        private OrdersTableAdapter ordersTableAdapter_0;
        private PictureBox pic_close;
        private PictureBox pic_Insert;
        private PictureBox pic_Unsert;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Radif;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Repairman_ID;
        private DataGridViewTextBoxColumn Richtext1;
        private DataGridViewTextBoxColumn Servicecost;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Settype;
        private string smiQeqgnIn;
        private SqlConnection sqlConnection_0;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_14;
        private string string_15;
        private string string_16;
        private string string_17;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Timer timer_0;
        private DataGridViewTextBoxColumn TotalCost;
        private tovzihpishTableAdapter tovzihpishTableAdapter_0;
        private System.Windows.Forms.TextBox txt_ComCost;
        private System.Windows.Forms.TextBox txt_Component;
        private System.Windows.Forms.TextBox txt_Count;
        private System.Windows.Forms.TextBox txt_CtmName;
        private DateTimeSelector txt_Date;
        private RadDropDownList txt_Description;
        private System.Windows.Forms.TextBox txt_Ojrat;
        private System.Windows.Forms.TextBox txt_Place;
        private System.Windows.Forms.TextBox txt_servicecost;
        private System.Windows.Forms.TextBox txt_Takhfif;
        private System.Windows.Forms.TextBox txt_TotalCost;
        private DataGridViewTextBoxColumn uwhUjryfrN;

        static Frm_SbtTamir()
        {
            Class16.AhRyqQNzr6TmT();
            dateTime_0 = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
        }

        public Frm_SbtTamir()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_10 = "";
            this.int_3 = 20;
            this.string_11 = "";
            this.string_12 = "";
            this.string_13 = "";
            this.string_14 = "";
            this.string_15 = "";
            this.string_16 = "";
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.string_17 = "0";
            this.font_0 = new Font("Tahoma", 9f);
            this.InitializeComponent();
            this.dgv_Tamir.Columns[0].DisplayIndex = Class6.int_0;
            this.dgv_Tamir.Columns[1].DisplayIndex = Class6.int_1;
            this.dgv_Tamir.Columns[2].DisplayIndex = Class6.int_2;
            this.dgv_Tamir.Columns[3].DisplayIndex = Class6.int_3;
            this.dgv_Tamir.Columns[4].DisplayIndex = Class6.int_4;
            this.dgv_Tamir.Columns[5].DisplayIndex = Class6.int_5;
            this.dgv_Tamir.Columns[6].DisplayIndex = Class6.pfhTnkOliy;
            this.dgv_Tamir.Columns[7].DisplayIndex = Class6.int_6;
            this.dgv_Tamir.Columns[8].DisplayIndex = Class6.int_7;
            this.dgv_Tamir.Columns[9].DisplayIndex = Class6.int_8;
            this.dgv_Tamir.Columns[10].DisplayIndex = Class6.int_9;
            this.dgv_Tamir.Columns[11].DisplayIndex = Class6.int_10;
            this.dgv_Tamir.Columns[12].DisplayIndex = Class6.int_11;
            this.dgv_Tamir.Columns[13].DisplayIndex = Class6.int_12;
            this.dgv_Tamir.Columns[14].DisplayIndex = Class6.int_13;
            this.dgv_Tamir.Columns[0].DisplayIndex = Class6.int_0;
            this.dgv_Tamir.Columns[1].DisplayIndex = Class6.int_1;
            this.dgv_Tamir.Columns[2].DisplayIndex = Class6.int_2;
            this.dgv_Tamir.Columns[3].DisplayIndex = Class6.int_3;
            this.dgv_Tamir.Columns[4].DisplayIndex = Class6.int_4;
            this.dgv_Tamir.Columns[5].DisplayIndex = Class6.int_5;
            this.dgv_Tamir.Columns[6].DisplayIndex = Class6.pfhTnkOliy;
            this.dgv_Tamir.Columns[7].DisplayIndex = Class6.int_6;
            this.dgv_Tamir.Columns[8].DisplayIndex = Class6.int_7;
            this.dgv_Tamir.Columns[9].DisplayIndex = Class6.int_8;
            this.dgv_Tamir.Columns[10].DisplayIndex = Class6.int_9;
            this.dgv_Tamir.Columns[11].DisplayIndex = Class6.int_10;
            this.dgv_Tamir.Columns[12].DisplayIndex = Class6.int_11;
            this.dgv_Tamir.Columns[13].DisplayIndex = Class6.int_12;
            this.dgv_Tamir.Columns[14].DisplayIndex = Class6.int_13;
        }

        private void add_comnew_Click(object sender, EventArgs e)
        {
            new Frm_SbtComponent1().ShowDialog();
            this.Refresh();
            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
            try
            {
                if (this.comboBox1.Text == "")
                {
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_1.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    if (this.int_1 == 0)
                    {
                        this.int_2 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                        this.int_1 = 1;
                    }
                    this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_2 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch
            {
            }
        }

        private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
        {
            base.BeginInvoke(new MethodInvoker(this.method_7));
        }

        private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Refresh();
            if (e.Error == null)
            {
                if (this.string_13 == "parsgreensms")
                {
                    if (this.int_3.ToString() == "-1")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -امضا معتبر نیست");
                    }
                    if (this.int_3.ToString() == "0")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -ارسال نشد");
                    }
                    if (this.int_3.ToString() == "2")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -پیامک معتبر نیست");
                    }
                    if (this.int_3.ToString() == "3")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -شماره موبایلی موجود نیست");
                    }
                    if (this.int_3.ToString() == "4")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -فیلتر میباشد");
                    }
                    if (this.int_3.ToString() == "5")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -اپراتور قطع است");
                    }
                    if (this.int_3.ToString() == "6")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -ارسال مجاز نیست");
                    }
                    if (this.int_3.ToString() == "7")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -حساب کاربری شما فعال نیست");
                    }
                    if (this.int_3.ToString() == "8")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -اعتبار کافی موجود نیست");
                    }
                    if (this.int_3.ToString() == "9")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -محدودیت در تعداد درخواست");
                    }
                    if (this.int_3.ToString() == "10")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -محدودیت ارسال روزانه");
                    }
                    if (this.int_3.ToString() == "11")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -شماره پیامک معتبر نیست");
                    }
                    if (this.int_3.ToString() == "12")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -خطا");
                    }
                    if (this.int_3.ToString() == "13")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -حساب کاربری منقضی شده است");
                    }
                    if (this.int_3.ToString() == "14")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -باید به پنل لاگین کرد");
                    }
                    if (this.int_3.ToString() == "98")
                    {
                        MessageBox.Show("پیامک ارسال نشد - خطای غیرمنتظره-کد:98");
                    }
                    if (this.int_3.ToString() == "99")
                    {
                        MessageBox.Show("ارتباط اینترنتی برای ارسال پیامک برقرار نیست-کد:99");
                    }
                }
                else
                {
                    if (this.string_10 == "1")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست");
                    }
                    if (this.string_10 == "6")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست و یا نام کاربری غیر فعال است");
                    }
                    if (this.string_10 == "5")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-امکان گرفتن پیام جدید وجود ندارد");
                    }
                    if (this.string_10 == "2")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-آرایه ها خالی است");
                    }
                    if (this.string_10 == "3")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-طول آرایه بیشتر از 100 می باشد");
                    }
                    if (this.string_10 == "4")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-طول آرایه ها با یکدیگر تطابق ندارد");
                    }
                    if (this.string_10 == "7")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-امکان دسترسی به خط مورد نظر وجود ندارد");
                    }
                    if (this.string_10 == "8")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-شماره مشتری نامعتبر است");
                    }
                    if (this.string_10 == "9")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-لطفا حساب خود را شارژ نمایید");
                    }
                    if (this.string_10 == "10")
                    {
                        MessageBox.Show("خطای نامشخص در ارسال پیامک");
                    }
                    if (this.string_10 == "20")
                    {
                        MessageBox.Show("خطا--پیام ارسال نشد--شماره مشتری فیلتر است");
                    }
                    if (this.string_10 == "98")
                    {
                        MessageBox.Show("پیامک ارسال نشد - خطای غیرمنتظره-کد:98");
                    }
                    if (this.string_10 == "99")
                    {
                        MessageBox.Show("ارتباط اینترنتی برای ارسال پیامک برقرار نیست-کد:99");
                    }
                }
            }
            else
            {
                MessageBox.Show("خطا در فراخوانی ارسال پیام");
            }
            this.int_3 = 20;
            this.string_10 = "0";
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            try
            {
                int num8;
                this.bool_2 = false;
                SqlTransaction transaction = null;
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand command = new SqlCommand {
                    Connection = connection
                };
                connection.Close();
                connection.Open();
                transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                int num = 0;
            Label_0042:
                if (num >= this.dgv_UsedCom.Rows.Count)
                {
                    goto Label_023C;
                }
                if (this.dgv_UsedCom.RowCount <= 0)
                {
                    goto Label_022A;
                }
                int num2 = Convert.ToInt32(this.dgv_UsedCom.Rows[num].Cells[0].Value);
                int num3 = Convert.ToInt32(this.dgv_UsedCom.Rows[num].Cells[1].Value);
                if (num3 <= 0)
                {
                    goto Label_022A;
                }
                string str = this.dgv_UsedCom.Rows[num].Cells[1].Value.ToString();
                this.txt_Component.Text = "";
                this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}'", str);
                this.Refresh();
                this.dgv_Com.CurrentCell = this.dgv_Com[0, 0];
                this.dgv_Com.Rows[0].Selected = true;
                int num4 = Convert.ToInt32(this.dgv_UsedCom.Rows[num].Cells[3].Value);
                int num5 = 0;
                int num6 = 0;
                int num7 = 0;
            Label_0176:
                num6++;
                SqlDataReader reader = null;
                try
                {
                    reader = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + num3 + " ", connection) { Transaction = transaction }.ExecuteReader();
                    while (reader.Read())
                    {
                        num5 = Convert.ToInt32(reader["Com_Count"]);
                    }
                    reader.Close();
                    num7 = 1;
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
                    if (num6 > 10)
                    {
                        num7 = 1;
                        MessageBox.Show(exception.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                        return;
                    }
                }
                goto Label_0233;
            Label_021E:
                num8 = num5 - num4;
                if (num8 < 0)
                {
                    goto Label_026B;
                }
            Label_022A:
                num++;
                goto Label_0042;
            Label_0233:
                if (num7 == 0)
                {
                    goto Label_0176;
                }
                goto Label_021E;
            Label_023C:
                transaction.Commit();
                connection.Close();
                string str2 = "";
                this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str2);
                try
                {
                    if (this.checkBoxX_0.Checked)
                    {
                        string str4 = "هیچ قطعه ای در تعمیر این دستگاه استفاده نشده است ";
                        this.lblmakhfiCom.Text = str4;
                        this.dgv_Com.Focus();
                        if (this.txt_Ojrat.Text == "")
                        {
                            MessageBox.Show("فیلد اجرت تعمیر خالی است.لطفا اصلاح نمایید.حداقل اجرت تعمیر 0 ریال می باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.txt_Ojrat.Focus();
                            return;
                        }
                        if (this.dgv_Tamir.SelectedRows.Count <= 0)
                        {
                            MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.dgv_Tamir.Focus();
                            return;
                        }
                        this.string_7 = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[14].Value.ToString();
                        this.string_6 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + this.string_7 + "'");
                        if (Convert.ToBoolean(this.class2_0.method_5("SELECT Repaired FROM Orders where ID = " + this.string_0 + " ")))
                        {
                            MessageBox.Show("این سفارش توسط کاربر دیگری ثبت تعمیر شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                            this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                            this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
                            return;
                        }
                        if (this.cmb_Rprman.Text == "")
                        {
                            MessageBox.Show("لطفا تعمیرکار را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.cmb_Rprman.BackColor = Color.SpringGreen;
                            this.cmb_Rprman.Focus();
                            this.cmb_Rprman.DroppedDown = true;
                            return;
                        }
                        this.string_5 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                        string str5 = "1";
                        int num9 = 0;
                        double num10 = 0.0;
                        do
                        {
                            try
                            {
                                num9++;
                                num10 = Convert.ToDouble(this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID= " + this.string_0 + " "));
                                str5 = "2";
                            }
                            catch
                            {
                                if (num9 > 10)
                                {
                                    str5 = "2";
                                    num10 = 0.0;
                                }
                            }
                        }
                        while (str5 == "1");
                        this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                        this.string_5 = "0";
                        double num11 = (Convert.ToDouble(this.string_2) - Convert.ToDouble(this.string_5)) - num10;
                        int num12 = Convert.ToInt32(this.cmb_Rprman.Text.Remove(this.cmb_Rprman.Text.IndexOf('-')));
                        try
                        {
                            Class13.Class14 class2 = new Class13.Class14();
                            string str6 = "1";
                            int num13 = 0;
                            do
                            {
                                try
                                {
                                    num13++;
                                    class2.method_0(string.Concat(new object[] { 
                                        "update Orders set Repaired_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Repaired='", 1, "',Repairman_ID='", num12, "',Repair_Cost='", 0, "',Com_Cost='", 0, "',ComTSPrice='", 0, "',TotalCost='", this.string_2, "',Description= N'", this.txt_Description.Text,
                                        "',Place_1= N'", this.txt_Place.Text, "',Component= N'", this.lblmakhfiCom.Text, "',Takhfif='", this.string_5, "',Mandeh='", num11, "',RCcost='", 0, "',Nashod='", 1, "',Servicecost='", this.string_2, "' WHERE ID=", this.string_0
                                    }));
                                    str6 = "2";
                                }
                                catch
                                {
                                    if (num13 > 10)
                                    {
                                        str6 = "2";
                                        MessageBox.Show("خطا در پردازش اطلاعات-ثبت تعمیر انجام نشد");
                                        return;
                                    }
                                }
                            }
                            while (str6 == "1");
                            this.string_8 = this.txt_TotalCost.Text;
                            this.string_7 = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[14].Value.ToString();
                            this.string_6 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + this.string_7 + "'");
                            this.bool_2 = this.checkBoxX_0.Checked;
                            if ((this.string_6.Length > 5) & (this.string_6.StartsWith("09") | this.string_6.StartsWith("9")))
                            {
                                this.backgroundWorker_0.RunWorkerAsync();
                            }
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
                            string str11 = "ثبت تعمیر دستگاه سفارش شماره " + this.string_0;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
                            MessageBox.Show("ثبت تعمیر این دستگاه با موفقیت انجام شد");
                            this.lblmakhfiCom.Text = "";
                            this.txt_ComCost.Text = "0";
                            this.txt_Component.Text = "";
                            this.txt_Count.Text = "1";
                            this.txt_Description.Text = "";
                            this.txt_Ojrat.Text = "0";
                            this.txt_Place.Text = "";
                            this.txt_TotalCost.Text = "0";
                            this.txt_Ojrat.Enabled = true;
                            this.txt_ComCost.Enabled = true;
                            this.txt_servicecost.Enabled = true;
                            this.txt_TotalCost.Enabled = true;
                            this.dgv_Com.Enabled = true;
                            this.smiQeqgnIn = "0";
                            this.string_1 = "0";
                            this.string_2 = "0";
                            this.string_3 = "0";
                            this.string_4 = "0";
                            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                            this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                            this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                            this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
                            if (this.dgv_Tamir.Rows.Count == 0)
                            {
                                this.txt_servicecost.Text = "0";
                            }
                            str4 = "";
                            this.string_9 = "";
                            this.checkBoxX_0.Checked = false;
                            if (this.dgv_UsedCom.Rows.Count > 0)
                            {
                                int num16 = 0;
                                while (num16 < this.dgv_UsedCom.Rows.Count)
                                {
                                    if (this.dgv_UsedCom.RowCount > 0)
                                    {
                                        this.dgv_UsedCom.Rows.Remove(this.dgv_UsedCom.Rows[0]);
                                    }
                                }
                            }
                            this.comboBox1.Text = null;
                            return;
                        }
                        catch
                        {
                            MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            return;
                        }
                    }
                    string str12 = "";
                    if (this.dgv_UsedCom.RowCount <= 0)
                    {
                        str12 = "هیچ قطعه ای در تعمیر این دستگاه استفاده نشده است ";
                        this.lblmakhfiCom.Text = str12;
                    }
                    else
                    {
                        this.lblmakhfiCom.Text = "";
                        for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                        {
                            if (this.dgv_UsedCom.RowCount > 0)
                            {
                                str12 = " نام قطعه: " + Convert.ToString(this.dgv_UsedCom.Rows[i].Cells[2].Value) + "  تعداد: " + Convert.ToString(this.dgv_UsedCom.Rows[i].Cells[3].Value) + " قیمت واحد: " + Convert.ToString(this.dgv_UsedCom.Rows[i].Cells[4].Value) + "  ریال \r\n" + this.lblmakhfiCom.Text;
                                this.lblmakhfiCom.Text = str12;
                            }
                        }
                    }
                    this.dgv_Com.Focus();
                    if (this.txt_Ojrat.Text == "")
                    {
                        MessageBox.Show("فیلد اجرت تعمیر خالی است.لطفا اصلاح نمایید.حداقل اجرت تعمیر 0 ریال می باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.txt_Ojrat.Focus();
                    }
                    else if (this.dgv_Tamir.SelectedRows.Count <= 0)
                    {
                        MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.dgv_Tamir.Focus();
                    }
                    else
                    {
                        bool flag = false;
                        string str13 = "1";
                        int num18 = 0;
                        do
                        {
                            try
                            {
                                num18++;
                                flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Repaired FROM Orders WITH (ROWLOCK, UPDLOCK) where ID = " + this.string_0 + " "));
                                str13 = "2";
                            }
                            catch
                            {
                                if (num18 > 10)
                                {
                                    str13 = "2";
                                    flag = true;
                                }
                            }
                        }
                        while (str13 == "1");
                        if (flag)
                        {
                            MessageBox.Show("این سفارش توسط کاربر دیگری ثبت تعمیر شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                            this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                            this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                            this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
                        }
                        else if (this.cmb_Rprman.Text == "")
                        {
                            MessageBox.Show("لطفا تعمیرکار را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.cmb_Rprman.BackColor = Color.SpringGreen;
                            this.cmb_Rprman.Focus();
                            this.cmb_Rprman.DroppedDown = true;
                        }
                        else
                        {
                            try
                            {
                                SqlTransaction transaction2 = null;
                                SqlConnection connection2 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command3 = new SqlCommand {
                                    Connection = connection2
                                };
                                connection2.Open();
                                transaction2 = connection2.BeginTransaction(IsolationLevel.RepeatableRead);
                                SqlDataReader reader2 = null;
                                int num19 = 0;
                            Label_0FDD:
                                if (num19 >= this.dgv_UsedCom.Rows.Count)
                                {
                                    goto Label_118A;
                                }
                                if (this.dgv_UsedCom.RowCount <= 0)
                                {
                                    goto Label_1176;
                                }
                                int num20 = Convert.ToInt32(this.dgv_UsedCom.Rows[num19].Cells[1].Value);
                                int num21 = Convert.ToInt32(this.dgv_UsedCom.Rows[num19].Cells[3].Value);
                                int num22 = 0;
                                int num23 = 0;
                                int num24 = 0;
                            Label_1060:
                                num23++;
                                try
                                {
                                    reader2 = new SqlCommand("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + num20 + " ", connection2) { Transaction = transaction2 }.ExecuteReader();
                                    while (reader2.Read())
                                    {
                                        num22 = Convert.ToInt32(reader2["Com_Count"]);
                                    }
                                    reader2.Close();
                                    int num25 = num22 - num21;
                                    command3.CommandText = string.Concat(new object[] { "update Component set Com_Count='", num25, "'  WHERE ID=", num20 });
                                    command3.Transaction = transaction2;
                                    command3.ExecuteNonQuery();
                                    num24 = 1;
                                    goto Label_1181;
                                }
                                catch (Exception exception3)
                                {
                                    if (num23 <= 5)
                                    {
                                        goto Label_1181;
                                    }
                                    try
                                    {
                                        if (transaction2 != null)
                                        {
                                            transaction2.Rollback();
                                        }
                                    }
                                    catch
                                    {
                                    }
                                    connection2.Close();
                                    num24 = 1;
                                    this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                                    MessageBox.Show(exception3.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                    return;
                                }
                            Label_1176:
                                num19++;
                                goto Label_0FDD;
                            Label_1181:
                                if (num24 == 0)
                                {
                                    goto Label_1060;
                                }
                                goto Label_1176;
                            Label_118A:
                                transaction2.Commit();
                                connection2.Close();
                            }
                            catch (Exception exception4)
                            {
                                MessageBox.Show(exception4.Message + "ثبت تعداد قطعات به درستی انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                return;
                            }
                            if (this.txt_Takhfif.Text == "")
                            {
                                this.txt_Takhfif.Text = "0";
                            }
                            double num26 = 0.0;
                            for (int j = 0; j < this.dgv_UsedCom.Rows.Count; j++)
                            {
                                if (this.dgv_UsedCom.Rows[j].Cells[7].Value.ToString() != "")
                                {
                                    num26 += Convert.ToDouble(this.dgv_UsedCom.Rows[j].Cells[7].Value.ToString());
                                }
                            }
                            this.string_3 = num26.ToString();
                            double num28 = 0.0;
                            for (int k = 0; k < this.dgv_UsedCom.Rows.Count; k++)
                            {
                                if (this.dgv_UsedCom.Rows[k].Cells[6].Value.ToString() != "")
                                {
                                    num28 += Convert.ToDouble(this.dgv_UsedCom.Rows[k].Cells[6].Value.ToString());
                                }
                            }
                            string str14 = (num28 - num26).ToString();
                            this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                            this.string_5 = this.txt_Takhfif.Text.Replace(",", string.Empty).Trim();
                            double num31 = Convert.ToDouble(this.smiQeqgnIn);
                            double num32 = Convert.ToDouble(this.string_4);
                            double num33 = Convert.ToDouble(this.string_1);
                            double num34 = num31 + num33;
                            double num35 = num31 + num32;
                            string str15 = "1";
                            double num36 = 0.0;
                            do
                            {
                                try
                                {
                                    num36 = Convert.ToDouble(this.class2_0.method_5("SELECT Bestankaramount FROM Orders where ID= " + this.string_0 + " "));
                                    str15 = "2";
                                }
                                catch
                                {
                                    num36 = 0.0;
                                    str15 = "2";
                                }
                            }
                            while (str15 == "1");
                            double num37 = (Convert.ToDouble(this.string_2) - Convert.ToDouble(this.string_5)) - num36;
                            int num38 = Convert.ToInt32(this.cmb_Rprman.Text.Remove(this.cmb_Rprman.Text.IndexOf('-')));
                            try
                            {
                                List<SqlParameter> list = new List<SqlParameter>();
                                SqlParameter parameter2 = new SqlParameter {
                                    ParameterName = "@Date_11",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.txt_Date.GetText("yyyy/MM/dd")
                                };
                                SqlParameter parameter4 = new SqlParameter {
                                    ParameterName = "@Sood11",
                                    SqlDbType = SqlDbType.Float,
                                    Value = str14
                                };
                                SqlParameter parameter6 = new SqlParameter {
                                    ParameterName = "@Type1",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = ""
                                };
                                SqlParameter parameter8 = new SqlParameter {
                                    ParameterName = "@Orderid1",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.string_0
                                };
                                SqlParameter parameter10 = new SqlParameter {
                                    ParameterName = "@rprid",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = num38
                                };
                                list.AddRange(new SqlParameter[] { parameter2, parameter4, parameter6, parameter8, parameter10 });
                                int num39 = this.class2_0.method_0("insert into Soodcom (Number1, Date_1, Sood1, Type, Orderid) \r\n                                            VALUES (@rprid, @Date_11, @Sood11, @Type1, @Orderid1)", list);
                                for (int m = 0; m < this.dgv_UsedCom.Rows.Count; m++)
                                {
                                    if (this.dgv_UsedCom.RowCount > 0)
                                    {
                                        int num41 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[1].Value);
                                        string str16 = Convert.ToString(this.dgv_UsedCom.Rows[m].Cells[2].Value);
                                        int num42 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[3].Value);
                                        double num43 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[4].Value);
                                        double num44 = Convert.ToInt32(this.dgv_UsedCom.Rows[m].Cells[6].Value);
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into Monitor ( id_com, id_order, quantity1, price, sumprice, Namemodel, id_rprman) VALUES (", num41, ", '", this.string_0, "', '", num42, "', '", num43, "', '", num44, "', N'", str16, "', N'", num38, "' )" }));
                                    }
                                }
                                string str17 = num39.ToString();
                                Class13.Class14 class4 = new Class13.Class14();
                                string str18 = "1";
                                do
                                {
                                    try
                                    {
                                        class4.method_0(string.Concat(new object[] { 
                                            "update Orders set Repaired_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "',Repaired='", 1, "',Repairman_ID='", num38, "',Repair_Cost='", num35, "',Com_Cost='", Convert.ToDouble(this.string_1), "',Servicecost='", num32, "',ComTSPrice='", this.string_3, "',TotalCost='", Convert.ToDouble(this.string_2),
                                            "',Description= N'", this.txt_Description.Text, "',Place_1= N'", this.txt_Place.Text, "',Component= N'", this.lblmakhfiCom.Text, "',Takhfif='", this.string_5, "',Mandeh='", num37, "',Nashod='", 0, "',RCcost='", num34, "',Maxsoodcom='", str17,
                                            "' WHERE ID=", this.string_0
                                        }));
                                        str18 = "2";
                                    }
                                    catch
                                    {
                                    }
                                }
                                while (str18 == "1");
                                this.bool_2 = false;
                                this.string_8 = this.txt_TotalCost.Text;
                                this.string_7 = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[14].Value.ToString();
                                this.string_6 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + this.string_7 + "'");
                                if ((this.string_6.Length > 5) & (this.string_6.StartsWith("09") | this.string_6.StartsWith("9")))
                                {
                                    this.backgroundWorker_0.RunWorkerAsync();
                                }
                                PersianCalendar calendar2 = new PersianCalendar();
                                string str19 = "";
                                string str20 = "";
                                int num45 = calendar2.GetMonth(DateTime.Now);
                                int num46 = calendar2.GetDayOfMonth(DateTime.Now);
                                if (num45 < 10)
                                {
                                    str19 = "0";
                                }
                                if (num46 < 10)
                                {
                                    str20 = "0";
                                }
                                string str21 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str19, calendar2.GetMonth(DateTime.Now), "/", str20, calendar2.GetDayOfMonth(DateTime.Now) });
                                string str22 = DateTime.Now.ToString("T");
                                string str23 = "ثبت تعمیر دستگاه سفارش شماره " + this.string_0;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str21 + "', N'" + str22 + "', N'" + str23 + "' )");
                                MessageBox.Show("ثبت تعمیر این دستگاه با موفقیت انجام شد");
                                this.lblmakhfiCom.Text = "";
                                this.txt_ComCost.Text = "0";
                                this.txt_Component.Text = "";
                                this.txt_Count.Text = "1";
                                try
                                {
                                    int num47 = 1;
                                    this.bindingSource_2.Filter = string.Format("Convert(ess_id, 'System.String') LIKE '" + 1 + "' And sharh LIKE '{0}'", this.txt_Description.Text);
                                    if (this.dgv_tovzih.RowCount <= 0)
                                    {
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into tovzihpish (sharh,ess_id) VALUES ( N'", this.txt_Description.Text, "', '", num47, "')" }));
                                        this.tovzihpishTableAdapter_0.Fill(this.n_hesabdataDataSet_0.tovzihpish);
                                        this.bindingSource_2.Filter = string.Format("Convert(ess_id, 'System.String') LIKE '%" + num47.ToString() + "%' ", new object[0]);
                                        SqlCommand command5 = new SqlCommand("SELECT * FROM tovzihpish where ess_id Like '" + num47 + "' ", this.sqlConnection_0) {
                                            Connection = this.sqlConnection_0
                                        };
                                        this.sqlConnection_0.Open();
                                        DataTable table = new DataTable();
                                        table.Load(command5.ExecuteReader());
                                        this.sqlConnection_0.Close();
                                        this.txt_Description.DataSource = null;
                                        this.txt_Description.DataSource = table;
                                        this.txt_Description.DisplayMember = "sharh";
                                        this.txt_Description.ValueMember = "ID";
                                        this.txt_Description.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                                        this.txt_Description.Text = null;
                                    }
                                }
                                catch (Exception exception5)
                                {
                                    MessageBox.Show(exception5.Message);
                                }
                                this.txt_Description.Text = "";
                                this.txt_Ojrat.Text = "0";
                                this.txt_Place.Text = "";
                                this.txt_TotalCost.Text = "0";
                                this.txt_Takhfif.Text = "0";
                                this.string_9 = "";
                                str12 = "";
                                this.smiQeqgnIn = "0";
                                this.string_1 = "0";
                                this.string_2 = "0";
                                this.string_3 = "0";
                                this.string_4 = "0";
                                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
                                if (this.dgv_Tamir.Rows.Count == 0)
                                {
                                    this.txt_servicecost.Text = "0";
                                }
                                if (this.dgv_UsedCom.Rows.Count > 0)
                                {
                                    int num48 = 0;
                                    while (num48 < this.dgv_UsedCom.Rows.Count)
                                    {
                                        if (this.dgv_UsedCom.RowCount > 0)
                                        {
                                            this.dgv_UsedCom.Rows.Remove(this.dgv_UsedCom.Rows[0]);
                                        }
                                    }
                                }
                                this.comboBox1.Text = null;
                            }
                            catch (Exception exception6)
                            {
                                MessageBox.Show(exception6.Message + "ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            }
                        }
                    }
                }
                catch (Exception exception7)
                {
                    MessageBox.Show(exception7.Message + "ثبت انجام نشد", "خطای غیر منتظره", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                return;
            Label_026B:
                this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                MessageBox.Show(string.Concat(new object[] { "موجودی کالای ردیف ", num2, "با کد", num3, "،کمتر از تعداد اضافه شده برای فروش می باشد لطفا کالای مورد نظر را از لیست *قطعات استفاده شده در تعمیر* حذف نمایید(پیشنهاد می شود فرم ثبت تعمیر را بسته و سپس مجددا برای ثبت تعمیر دستگاه اقدام نمایید).ممکن است کاربر دیگری در شبکه کالای مورد نظر را به فروش رسانده باشد" }));
                connection.Close();
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا در بررسی تعداد قطعات موجود", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                string str3 = "";
                this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str3);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            int index = 0;
            if (this.dgv_Tamir.Rows.Count > 0)
            {
                try
                {
                    index = this.dgv_Tamir.SelectedRows[0].Index;
                    string str = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[6].Value.ToString();
                    string str2 = this.class2_0.method_5("SELECT Settype FROM Orders where ID= " + this.string_0 + " ");
                    Frm_sbtsnewserv1 _sbtsnewserv = new Frm_sbtsnewserv1 {
                        Datasettype = str2,
                        Dataidorder = this.string_0.ToString(),
                        Dataoldservice = str
                    };
                    this.Cursor = Cursors.Arrow;
                    _sbtsnewserv.ShowDialog();
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "\r\nخطا در دریافت اطلاعات");
                }
            }
            try
            {
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                if (this.dgv_Tamir.Rows.Count == 0)
                {
                    this.txt_servicecost.Text = "0";
                }
                this.dgv_Tamir.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
                this.Cursor = Cursors.Arrow;
            }
        }

        private void checkBoxX_0_CheckedChanged(object sender, EventArgs e)
        {
            if (this.checkBoxX_0.Checked)
            {
                this.txt_Description.Text = this.string_9 + "- غیر قابل تعمیر";
                this.txt_Ojrat.Text = "0";
                this.txt_Takhfif.Text = "0";
                this.txt_Takhfif.Enabled = false;
                this.txt_Ojrat.Enabled = false;
                this.txt_ComCost.Enabled = false;
                this.dgv_Com.ClearSelection();
                this.dgv_Com.Enabled = false;
                this.txt_servicecost.Text = "0";
                try
                {
                    this.smiQeqgnIn = this.txt_Ojrat.Text.Replace(",", string.Empty).Trim();
                    if (this.txt_Ojrat.Text != "")
                    {
                        this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                        this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                        double num = Convert.ToDouble(this.smiQeqgnIn);
                        double num2 = Convert.ToDouble(this.string_4);
                        double num3 = Convert.ToDouble(this.string_1);
                        double num4 = (num + num3) + num2;
                        this.txt_TotalCost.Text = Convert.ToString(num4);
                        this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            if (!this.checkBoxX_0.Checked)
            {
                this.txt_Description.Text = this.string_9;
                this.txt_Ojrat.Enabled = true;
                this.txt_ComCost.Enabled = true;
                this.txt_servicecost.Enabled = true;
                this.txt_TotalCost.Enabled = true;
                this.dgv_Com.Enabled = true;
                this.txt_Takhfif.Enabled = true;
            }
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_1.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    this.int_1 = 0;
                    this.int_2 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                    this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_2 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch
            {
            }
        }

        public static double ConvertDatetimeToUnixTimeStamp(DateTime date, [Optional, DefaultParameterValue(0)] int Time_Zone)
        {
            TimeSpan span = (TimeSpan) (date - dateTime_0);
            return (Math.Floor(span.TotalSeconds) - (Time_Zone * 0xe10));
        }

        private void dgv_Com_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.dgv_UsedCom.ClearSelection();
                this.double_0 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                this.double_1 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.dgv_UsedCom.ClearSelection();
                    this.double_0 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                    this.double_1 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه/کالا مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Count.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.txt_Count.Focus();
            }
            else if (int.Parse(this.txt_Count.Text) <= 0)
            {
                MessageBox.Show("تعداد قطعه/کالا مورد نیاز باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                int num = 0;
                try
                {
                    int num2 = Convert.ToInt32(this.dgv_Com.CurrentRow.Cells[1].Value);
                    int num3 = int.Parse(Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value)) - int.Parse(this.txt_Count.Text);
                    string str = "1";
                    int num4 = 0;
                    do
                    {
                        try
                        {
                            num4++;
                            num = Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK) where ID =" + num2));
                            str = "2";
                        }
                        catch
                        {
                            if (num4 > 10)
                            {
                                MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                str = "2";
                                return;
                            }
                        }
                    }
                    while (str == "1");
                    if (num3 < 0)
                    {
                        MessageBox.Show("تعداد موجود این قطعه/کالا 0 عدد می باشد.موجودی این کالا برای فروش کافی نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        if (num <= 0)
                        {
                            MessageBox.Show("این کالا توسط کاربر دیگری در شبکه فروخته شده است و تعداد موجود فعلی آن در بانک اطلاعاتی 0 عدد میباشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                        }
                        else
                        {
                            this.dgv_Com.Focus();
                            double num5 = this.double_0 * Convert.ToDouble(this.txt_Count.Text);
                            double num6 = this.double_1 * Convert.ToDouble(this.txt_Count.Text);
                            this.dgv_UsedCom.Rows.Add();
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[2].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[6].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[6].Value = Convert.ToString(num5);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[7].Value = Convert.ToString(num6);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = num3;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                            double num7 = 0.0;
                            for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                            {
                                if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                                {
                                    num7 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                                }
                            }
                            this.txt_ComCost.Text = num7.ToString();
                        }
                        if (this.txt_Ojrat.Text != "")
                        {
                            this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                            this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                            double num9 = Convert.ToDouble(this.smiQeqgnIn);
                            double num10 = Convert.ToDouble(this.string_4);
                            double num11 = Convert.ToDouble(this.string_1);
                            double num12 = (num9 + num11) + num10;
                            this.txt_TotalCost.Text = Convert.ToString(num12);
                            this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                        }
                        else
                        {
                            this.txt_Ojrat.Text = "0";
                            this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                            this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                            double num13 = Convert.ToDouble(this.smiQeqgnIn);
                            double num14 = Convert.ToDouble(this.string_4);
                            double num15 = Convert.ToDouble(this.string_1);
                            double num16 = (num13 + num15) + num14;
                            this.txt_TotalCost.Text = Convert.ToString(num16);
                            this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                        }
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void dgv_Com_Enter(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.double_0 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                    this.double_1 = Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Com_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Com_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Com.Focus();
            }
        }

        private void dgv_Tamir_CellClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_Tamir_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string str = this.class2_0.method_5("SELECT txt_124 FROM Orders where ID= " + this.string_0 + " ");
                if ((str == "") | (str == null))
                {
                    this.listBox1.Items.Clear();
                    this.listBox1.Items.Add("عملیاتی برای تعمیر دستگاه صورت نگرفته و یا توسط تعمیرکار ثبت نشده است");
                }
                else
                {
                    this.listBox1.Items.Clear();
                    if ((str != "") | (str != null))
                    {
                        foreach (string str2 in str.Split(new string[] { "\r\n" }, StringSplitOptions.None))
                        {
                            if ((str2 != "") | (str2 != null))
                            {
                                this.listBox1.Items.Add(str2);
                            }
                        }
                    }
                }
                this.pic_close.Visible = true;
                this.listBox1.Visible = true;
                this.lbl_worked.Visible = true;
            }
            catch
            {
            }
        }

        private void dgv_Tamir_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (this.pic_close.Visible)
                {
                    this.pic_close.Visible = false;
                    this.lbl_worked.Visible = false;
                    this.listBox1.Visible = false;
                }
                if (this.dgv_Tamir.Rows.Count > 0)
                {
                    this.string_0 = this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[0].Value.ToString();
                    try
                    {
                        this.int_0 = Convert.ToInt32(this.dgv_Tamir.Rows[this.dgv_Tamir.CurrentRow.Index].Cells[15].Value);
                        string str = "";
                        if (this.int_0 != 0)
                        {
                            try
                            {
                                str = this.int_0 + "-" + this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID= N'" + this.int_0 + "'");
                            }
                            catch
                            {
                            }
                        }
                        else
                        {
                            this.cmb_Rprman.Text = this.string_16;
                        }
                        this.cmb_Rprman.Text = str;
                    }
                    catch
                    {
                        this.int_0 = 0;
                        this.cmb_Rprman.Text = this.string_16;
                    }
                    this.txt_servicecost.Text = this.class2_0.method_5("SELECT Servicecost FROM Orders where ID = " + this.string_0);
                }
                if (this.txt_Ojrat.Text != "")
                {
                    this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.smiQeqgnIn);
                    double num2 = Convert.ToDouble(this.string_4);
                    double num3 = Convert.ToDouble(this.string_1);
                    double num4 = (num + num3) + num2;
                    this.txt_TotalCost.Text = Convert.ToString(num4);
                    this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                }
                else
                {
                    this.txt_Ojrat.Text = "0";
                    this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                    double num5 = Convert.ToDouble(this.smiQeqgnIn);
                    double num6 = Convert.ToDouble(this.string_4);
                    double num7 = Convert.ToDouble(this.string_1);
                    double num8 = (num5 + num7) + num6;
                    this.txt_TotalCost.Text = Convert.ToString(num8);
                    this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Tamir_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Tamir_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Tamir.Focus();
            }
        }

        private void dgv_UsedCom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            double num = Convert.ToDouble(this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[3].Value);
            double num3 = Convert.ToDouble(this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[4].Value) * num;
            this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[6].Value = num3;
            double num4 = 0.0;
            for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
            {
                if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                {
                    num4 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                }
            }
            this.txt_ComCost.Text = num4.ToString();
            if (this.txt_Ojrat.Text != "")
            {
                this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                double num6 = Convert.ToDouble(this.smiQeqgnIn);
                double num7 = Convert.ToDouble(this.string_4);
                double num8 = Convert.ToDouble(this.string_1);
                double num9 = (num6 + num8) + num7;
                this.txt_TotalCost.Text = Convert.ToString(num9);
                this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
            }
            else
            {
                this.txt_Ojrat.Text = "0";
                this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                double num10 = Convert.ToDouble(this.smiQeqgnIn);
                double num11 = Convert.ToDouble(this.string_4);
                double num12 = Convert.ToDouble(this.string_1);
                double num13 = (num10 + num12) + num11;
                this.txt_TotalCost.Text = Convert.ToString(num13);
                this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
            }
        }

        private void dgv_UsedCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                this.dgv_UsedCom.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_UsedCom_DoubleClick(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_UsedCom.Focus();
            }
        }

        private void dgv_UsedCom_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                if (this.dgv_UsedCom.RowCount > 0)
                {
                    this.dgv_UsedCom.FirstDisplayedScrollingRowIndex = this.dgv_UsedCom.RowCount - 1;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_SbtTamir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtTamir_Load(object sender, EventArgs e)
        {
            this.txt_Ojrat.MaxLength = 0x13;
            this.txt_servicecost.MaxLength = 0x13;
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void grpbox_Sbtrepaire_Enter(object sender, EventArgs e)
        {
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            DataGridViewCellStyle style10 = new DataGridViewCellStyle();
            DataGridViewCellStyle style11 = new DataGridViewCellStyle();
            DataGridViewCellStyle style12 = new DataGridViewCellStyle();
            DataGridViewCellStyle style13 = new DataGridViewCellStyle();
            DataGridViewCellStyle style14 = new DataGridViewCellStyle();
            DataGridViewCellStyle style15 = new DataGridViewCellStyle();
            DataGridViewCellStyle style16 = new DataGridViewCellStyle();
            DataGridViewCellStyle style17 = new DataGridViewCellStyle();
            DataGridViewCellStyle style18 = new DataGridViewCellStyle();
            DataGridViewCellStyle style19 = new DataGridViewCellStyle();
            DataGridViewCellStyle style20 = new DataGridViewCellStyle();
            DataGridViewCellStyle style21 = new DataGridViewCellStyle();
            DataGridViewCellStyle style22 = new DataGridViewCellStyle();
            DataGridViewCellStyle style23 = new DataGridViewCellStyle();
            DataGridViewCellStyle style24 = new DataGridViewCellStyle();
            DataGridViewCellStyle style25 = new DataGridViewCellStyle();
            DataGridViewCellStyle style26 = new DataGridViewCellStyle();
            DataGridViewCellStyle style27 = new DataGridViewCellStyle();
            DataGridViewCellStyle style28 = new DataGridViewCellStyle();
            DataGridViewCellStyle style29 = new DataGridViewCellStyle();
            DataGridViewCellStyle style30 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtTamir));
            this.grpbox_NotRepaired = new GroupBox();
            this.listBox1 = new ListBox();
            this.pic_close = new PictureBox();
            this.lbl_worked = new LabelX();
            this.cmb_Model = new ComboBox();
            this.label17 = new Label();
            this.label11 = new Label();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.label10 = new Label();
            this.dgv_Tamir = new DataGridView();
            this.ID = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.Servicecost = new DataGridViewTextBoxColumn();
            this.Orderback = new DataGridViewCheckBoxColumn();
            this.Settype = new DataGridViewTextBoxColumn();
            this.Richtext1 = new DataGridViewTextBoxColumn();
            this.TotalCost = new DataGridViewTextBoxColumn();
            this.Repairman_ID = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.label8 = new Label();
            this.grpbox_Sbtrepaire = new GroupBox();
            this.txt_Description = new RadDropDownList();
            this.btn_Enseraf = new Button();
            this.btn_Sbt = new Button();
            this.button1 = new Button();
            this.txt_Date = new DateTimeSelector();
            this.label16 = new Label();
            this.txt_Takhfif = new System.Windows.Forms.TextBox();
            this.label15 = new Label();
            this.label14 = new Label();
            this.checkBoxX_0 = new CheckBoxX();
            this.label1 = new Label();
            this.txt_Place = new System.Windows.Forms.TextBox();
            this.label13 = new Label();
            this.txt_servicecost = new System.Windows.Forms.TextBox();
            this.label12 = new Label();
            this.lbl_Discription = new Label();
            this.label9 = new Label();
            this.cmb_Rprman = new ComboBox();
            this.label7 = new Label();
            this.txt_TotalCost = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.txt_ComCost = new System.Windows.Forms.TextBox();
            this.txt_Ojrat = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.label2 = new Label();
            this.grpbox_Count = new GroupBox();
            this.pic_Unsert = new PictureBox();
            this.pic_Insert = new PictureBox();
            this.txt_Count = new System.Windows.Forms.TextBox();
            this.lbl_Count = new Label();
            this.grpbox_UsedCom = new GroupBox();
            this.dgv_UsedCom = new DataGridView();
            this.Radif = new DataGridViewTextBoxColumn();
            this.uwhUjryfrN = new DataGridViewTextBoxColumn();
            this.ComName = new DataGridViewTextBoxColumn();
            this.ComCount = new DataGridViewTextBoxColumn();
            this.ComCost = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
            this.jpprice = new DataGridViewTextBoxColumn();
            this.jspricef = new DataGridViewTextBoxColumn();
            this.grpbox_Component = new GroupBox();
            this.comboBox1 = new ComboBox();
            this.add_comnew = new Button();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.dgv_Com = new DataGridView();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.lblmakhfiCom = new System.Windows.Forms.TextBox();
            this.backgroundWorker_0 = new BackgroundWorker();
            this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.dgv_tovzih = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.n_hesabdataDataSet_0 = new n_hesabdataDataSet();
            this.tovzihpishTableAdapter_0 = new tovzihpishTableAdapter();
            this.grpbox_NotRepaired.SuspendLayout();
            ((ISupportInitialize) this.pic_close).BeginInit();
            ((ISupportInitialize) this.dgv_Tamir).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.grpbox_Sbtrepaire.SuspendLayout();
            this.txt_Description.BeginInit();
            this.grpbox_Count.SuspendLayout();
            ((ISupportInitialize) this.pic_Unsert).BeginInit();
            ((ISupportInitialize) this.pic_Insert).BeginInit();
            this.grpbox_UsedCom.SuspendLayout();
            ((ISupportInitialize) this.dgv_UsedCom).BeginInit();
            this.grpbox_Component.SuspendLayout();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            ((ISupportInitialize) this.dgv_tovzih).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            base.SuspendLayout();
            this.grpbox_NotRepaired.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_NotRepaired.Controls.Add(this.listBox1);
            this.grpbox_NotRepaired.Controls.Add(this.pic_close);
            this.grpbox_NotRepaired.Controls.Add(this.lbl_worked);
            this.grpbox_NotRepaired.Controls.Add(this.cmb_Model);
            this.grpbox_NotRepaired.Controls.Add(this.label17);
            this.grpbox_NotRepaired.Controls.Add(this.label11);
            this.grpbox_NotRepaired.Controls.Add(this.txt_CtmName);
            this.grpbox_NotRepaired.Controls.Add(this.label10);
            this.grpbox_NotRepaired.Controls.Add(this.dgv_Tamir);
            this.grpbox_NotRepaired.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_NotRepaired.Location = new Point(9, 7);
            this.grpbox_NotRepaired.Name = "grpbox_NotRepaired";
            this.grpbox_NotRepaired.RightToLeft = RightToLeft.Yes;
            this.grpbox_NotRepaired.Size = new Size(0x3dd, 0xe9);
            this.grpbox_NotRepaired.TabIndex = 0;
            this.grpbox_NotRepaired.TabStop = false;
            this.grpbox_NotRepaired.Text = "سفارشات تعمیر نشده";
            this.listBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.listBox1.BackColor = SystemColors.Control;
            this.listBox1.Font = new Font("B Yekan", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.listBox1.FormattingEnabled = true;
            this.listBox1.HorizontalScrollbar = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new Point(0x1d, 0x68);
            this.listBox1.Name = "listBox1";
            this.listBox1.ScrollAlwaysVisible = true;
            this.listBox1.Size = new Size(0x210, 0x68);
            this.listBox1.TabIndex = 0x1f;
            this.listBox1.Visible = false;
            this.pic_close.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.pic_close.Image = Resources.smethod_25();
            this.pic_close.Location = new Point(0x233, 0x5f);
            this.pic_close.Name = "pic_close";
            this.pic_close.Size = new Size(20, 0x12);
            this.pic_close.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_close.TabIndex = 0x1a;
            this.pic_close.TabStop = false;
            this.pic_close.Visible = false;
            this.pic_close.Click += new EventHandler(this.pic_close_Click);
            this.lbl_worked.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.lbl_worked.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderBottomColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderBottomWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderLeftColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderLeftWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderRightColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderRightWidth = 1;
            this.lbl_worked.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.lbl_worked.BackgroundStyle.BorderTopColor = Color.Red;
            this.lbl_worked.BackgroundStyle.BorderTopWidth = 1;
            this.lbl_worked.BackgroundStyle.CornerType = eCornerType.Square;
            this.lbl_worked.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lbl_worked.Location = new Point(0x19, 0x65);
            this.lbl_worked.Name = "lbl_worked";
            this.lbl_worked.Size = new Size(0x22b, 0x6d);
            this.lbl_worked.TabIndex = 11;
            this.lbl_worked.Visible = false;
            this.lbl_worked.WordWrap = true;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(8, 20);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xc3, 0x1d);
            this.cmb_Model.TabIndex = 0x18;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label17.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0xcf, 0x17);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x6a, 0x19);
            this.label17.TabIndex = 0x19;
            this.label17.Text = "فیلتر بر اساس گروه:";
            this.label11.Font = new Font("Tahoma", 8.25f);
            this.label11.Location = new Point(0x13f, 0x1a);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x184, 0x21);
            this.label11.TabIndex = 8;
            this.label11.Text = "شما می توانید سفارش مورد نظر خود را با وارد نمودن بارکد سفارش،کدسفارش،نام مشتری،مدل دستگاه و یا سریال دستگاه جستجو نمایید.";
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x2ca, 0x1c);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0xc9, 0x1d);
            this.txt_CtmName.TabIndex = 1;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.label10.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x396, 0x1f);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x31, 0x15);
            this.label10.TabIndex = 4;
            this.label10.Text = "جستجو:";
            this.dgv_Tamir.AllowUserToAddRows = false;
            this.dgv_Tamir.AllowUserToDeleteRows = false;
            this.dgv_Tamir.AllowUserToResizeColumns = false;
            this.dgv_Tamir.AllowUserToResizeRows = false;
            this.dgv_Tamir.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Tamir.AutoGenerateColumns = false;
            this.dgv_Tamir.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Tamir.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Tamir.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Tamir.Columns.AddRange(new DataGridViewColumn[] { this.ID, this.ctmFullNameDataGridViewTextBoxColumn, this.mobTypeDataGridViewTextBoxColumn, this.problemsDataGridViewTextBoxColumn, this.brdSerialDataGridViewTextBoxColumn, this.accessoriesDataGridViewTextBoxColumn, this.servicesDataGridViewTextBoxColumn, this.regTimeDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn, this.Barcode, this.Servicecost, this.Orderback, this.Settype, this.Richtext1, this.TotalCost, this.Repairman_ID });
            this.dgv_Tamir.Cursor = Cursors.Default;
            this.dgv_Tamir.DataSource = this.bindingSource_0;
            this.dgv_Tamir.EnableHeadersVisualStyles = false;
            this.dgv_Tamir.Location = new Point(8, 0x42);
            this.dgv_Tamir.MultiSelect = false;
            this.dgv_Tamir.Name = "dgv_Tamir";
            this.dgv_Tamir.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.ForeColor = Color.DimGray;
            style2.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style2.SelectionForeColor = Color.Black;
            this.dgv_Tamir.RowsDefaultCellStyle = style2;
            this.dgv_Tamir.RowTemplate.Height = 0x20;
            this.dgv_Tamir.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Tamir.Size = new Size(0x3cf, 0xa2);
            this.dgv_Tamir.TabIndex = 2;
            this.dgv_Tamir.CellClick += new DataGridViewCellEventHandler(this.dgv_Tamir_CellClick);
            this.dgv_Tamir.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_Tamir_CellDoubleClick);
            this.dgv_Tamir.CellEnter += new DataGridViewCellEventHandler(this.dgv_Tamir_CellEnter);
            this.dgv_Tamir.MouseEnter += new EventHandler(this.dgv_Tamir_MouseEnter);
            this.dgv_Tamir.MouseUp += new MouseEventHandler(this.dgv_Tamir_MouseUp);
            this.ID.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ID.DefaultCellStyle = style3;
            this.ID.HeaderText = "کد سفارش";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            this.ID.Width = 90;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmFullNameDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.Width = 150;
            this.mobTypeDataGridViewTextBoxColumn.DataPropertyName = "Mob_Type";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.mobTypeDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.mobTypeDataGridViewTextBoxColumn.HeaderText = "مدل دستگاه";
            this.mobTypeDataGridViewTextBoxColumn.Name = "mobTypeDataGridViewTextBoxColumn";
            this.mobTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.mobTypeDataGridViewTextBoxColumn.Width = 200;
            this.problemsDataGridViewTextBoxColumn.DataPropertyName = "Problems";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.problemsDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.problemsDataGridViewTextBoxColumn.HeaderText = "ایراد";
            this.problemsDataGridViewTextBoxColumn.Name = "problemsDataGridViewTextBoxColumn";
            this.problemsDataGridViewTextBoxColumn.ReadOnly = true;
            this.problemsDataGridViewTextBoxColumn.Width = 200;
            this.brdSerialDataGridViewTextBoxColumn.DataPropertyName = "Brd_Serial";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.brdSerialDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.brdSerialDataGridViewTextBoxColumn.HeaderText = "سریال دستگاه";
            this.brdSerialDataGridViewTextBoxColumn.Name = "brdSerialDataGridViewTextBoxColumn";
            this.brdSerialDataGridViewTextBoxColumn.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.Width = 120;
            this.accessoriesDataGridViewTextBoxColumn.DataPropertyName = "Accessories";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.accessoriesDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.accessoriesDataGridViewTextBoxColumn.HeaderText = "متعلقات";
            this.accessoriesDataGridViewTextBoxColumn.Name = "accessoriesDataGridViewTextBoxColumn";
            this.accessoriesDataGridViewTextBoxColumn.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn.Width = 0x55;
            this.servicesDataGridViewTextBoxColumn.DataPropertyName = "Services";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.servicesDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.servicesDataGridViewTextBoxColumn.HeaderText = "سایر خدمات";
            this.servicesDataGridViewTextBoxColumn.Name = "servicesDataGridViewTextBoxColumn";
            this.servicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicesDataGridViewTextBoxColumn.Width = 110;
            this.regTimeDataGridViewTextBoxColumn.DataPropertyName = "Reg_Time";
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.regTimeDataGridViewTextBoxColumn.DefaultCellStyle = style10;
            this.regTimeDataGridViewTextBoxColumn.HeaderText = "ساعت ثبت";
            this.regTimeDataGridViewTextBoxColumn.Name = "regTimeDataGridViewTextBoxColumn";
            this.regTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.regTimeDataGridViewTextBoxColumn.Width = 0x5f;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.regDateDataGridViewTextBoxColumn.DefaultCellStyle = style11;
            this.regDateDataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.Width = 90;
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.Servicecost.DataPropertyName = "Servicecost";
            this.Servicecost.HeaderText = "هزینه خدمات";
            this.Servicecost.Name = "Servicecost";
            this.Servicecost.ReadOnly = true;
            this.Orderback.DataPropertyName = "Orderback";
            this.Orderback.HeaderText = "سفارش برگشت خورده";
            this.Orderback.Name = "Orderback";
            this.Orderback.ReadOnly = true;
            this.Orderback.Width = 150;
            this.Settype.DataPropertyName = "Settype";
            this.Settype.HeaderText = "نوع دستگاه";
            this.Settype.Name = "Settype";
            this.Settype.ReadOnly = true;
            this.Settype.Width = 110;
            this.Richtext1.DataPropertyName = "Richtext1";
            this.Richtext1.HeaderText = "موعد تحویل";
            this.Richtext1.Name = "Richtext1";
            this.Richtext1.ReadOnly = true;
            this.Richtext1.Width = 110;
            this.TotalCost.DataPropertyName = "Ctm_ID";
            this.TotalCost.HeaderText = "کد مشتری";
            this.TotalCost.Name = "TotalCost";
            this.TotalCost.ReadOnly = true;
            this.TotalCost.Width = 120;
            this.Repairman_ID.DataPropertyName = "Repairman_ID";
            this.Repairman_ID.HeaderText = "Repairman_ID";
            this.Repairman_ID.Name = "Repairman_ID";
            this.Repairman_ID.ReadOnly = true;
            this.Repairman_ID.Visible = false;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.label8.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x99, 0x37);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x44, 0x15);
            this.label8.TabIndex = 0x11;
            this.label8.Text = "تاریخ تعمیر:";
            this.grpbox_Sbtrepaire.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Description);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_Enseraf);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_Sbt);
            this.grpbox_Sbtrepaire.Controls.Add(this.button1);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Date);
            this.grpbox_Sbtrepaire.Controls.Add(this.label16);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Takhfif);
            this.grpbox_Sbtrepaire.Controls.Add(this.label15);
            this.grpbox_Sbtrepaire.Controls.Add(this.label14);
            this.grpbox_Sbtrepaire.Controls.Add(this.checkBoxX_0);
            this.grpbox_Sbtrepaire.Controls.Add(this.label1);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Place);
            this.grpbox_Sbtrepaire.Controls.Add(this.label13);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_servicecost);
            this.grpbox_Sbtrepaire.Controls.Add(this.label12);
            this.grpbox_Sbtrepaire.Controls.Add(this.lbl_Discription);
            this.grpbox_Sbtrepaire.Controls.Add(this.label9);
            this.grpbox_Sbtrepaire.Controls.Add(this.cmb_Rprman);
            this.grpbox_Sbtrepaire.Controls.Add(this.label8);
            this.grpbox_Sbtrepaire.Controls.Add(this.label7);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_TotalCost);
            this.grpbox_Sbtrepaire.Controls.Add(this.label6);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_ComCost);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Ojrat);
            this.grpbox_Sbtrepaire.Controls.Add(this.label3);
            this.grpbox_Sbtrepaire.Controls.Add(this.label2);
            this.grpbox_Sbtrepaire.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Sbtrepaire.Location = new Point(6, 0x1dd);
            this.grpbox_Sbtrepaire.Name = "grpbox_Sbtrepaire";
            this.grpbox_Sbtrepaire.RightToLeft = RightToLeft.Yes;
            this.grpbox_Sbtrepaire.Size = new Size(0x3e0, 0x85);
            this.grpbox_Sbtrepaire.TabIndex = 10;
            this.grpbox_Sbtrepaire.TabStop = false;
            this.grpbox_Sbtrepaire.Enter += new EventHandler(this.grpbox_Sbtrepaire_Enter);
            this.txt_Description.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Description.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Description.AutoSize = false;
            this.txt_Description.BackColor = SystemColors.Control;
            this.txt_Description.Font = new Font("B Yekan", 10f);
            this.txt_Description.ForeColor = Color.Black;
            this.txt_Description.Location = new Point(0x107, 0x34);
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.RightToLeft = RightToLeft.Yes;
            this.txt_Description.RootElement.Alignment = ContentAlignment.TopLeft;
            this.txt_Description.RootElement.AutoSize = false;
            this.txt_Description.RootElement.CanFocus = true;
            this.txt_Description.Size = new Size(0x16c, 0x1d);
            this.txt_Description.TabIndex = 0x40;
            this.txt_Description.KeyUp += new KeyEventHandler(this.txt_Description_KeyUp);
            this.txt_Description.Enter += new EventHandler(this.txt_Description_Enter);
            this.btn_Enseraf.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.btn_Enseraf.BackColor = Color.FromArgb(0xff, 190, 190);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_Enseraf.Location = new Point(4, 0x5d);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x63, 0x20);
            this.btn_Enseraf.TabIndex = 0x3f;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.UseVisualStyleBackColor = false;
            this.btn_Enseraf.Click += new EventHandler(this.XcnQvfebrC);
            this.btn_Sbt.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.btn_Sbt.BackColor = Color.FromArgb(120, 0xff, 200);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_Sbt.Location = new Point(0x6d, 0x5d);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(100, 0x20);
            this.btn_Sbt.TabIndex = 0x3e;
            this.btn_Sbt.Text = "ثبت";
            this.btn_Sbt.UseVisualStyleBackColor = false;
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.button1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.button1.Cursor = Cursors.Hand;
            this.button1.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.button1.Location = new Point(0x1e3, 15);
            this.button1.Name = "button1";
            this.button1.Size = new Size(0x12, 0x1c);
            this.button1.TabIndex = 0x36;
            this.button1.Text = "+";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new EventHandler(this.button1_Click);
            this.txt_Date.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(9, 0x34);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x8b, 0x1d);
            this.txt_Date.TabIndex = 0x35;
            this.txt_Date.UsePersianFormat = true;
            this.label16.Font = new Font("B Mitra", 9.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(0xfe, 0x39);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x23, 0x15);
            this.label16.TabIndex = 30;
            this.label16.Text = "ریال";
            this.label16.Visible = false;
            this.txt_Takhfif.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Takhfif.Location = new Point(290, 0x35);
            this.txt_Takhfif.Name = "txt_Takhfif";
            this.txt_Takhfif.RightToLeft = RightToLeft.No;
            this.txt_Takhfif.Size = new Size(0x68, 30);
            this.txt_Takhfif.TabIndex = 0x1c;
            this.txt_Takhfif.TabStop = false;
            this.txt_Takhfif.Text = "0";
            this.txt_Takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_Takhfif.Visible = false;
            this.txt_Takhfif.TextChanged += new EventHandler(this.txt_Takhfif_TextChanged);
            this.txt_Takhfif.KeyPress += new KeyPressEventHandler(this.txt_Takhfif_KeyPress);
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x18d, 0x39);
            this.label15.Name = "label15";
            this.label15.Size = new Size(0x2f, 0x15);
            this.label15.TabIndex = 0x1d;
            this.label15.Text = "تخفیف:";
            this.label15.Visible = false;
            this.label14.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label14.Font = new Font("Tahoma", 8.25f);
            this.label14.Location = new Point(0xfe, 0x57);
            this.label14.Name = "label14";
            this.label14.Size = new Size(250, 0x1f);
            this.label14.TabIndex = 0x1b;
            this.label14.Text = "در صورتی که از این گزینه استفاده کنید کل هزینه های تعمیر،خدمات و قطعات 0 ریال در نظر گرفته می شود.";
            this.checkBoxX_0.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.checkBoxX_0.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.checkBoxX_0.BackgroundStyle.BorderBottomWidth = 1;
            this.checkBoxX_0.BackgroundStyle.BorderColor = Color.Red;
            this.checkBoxX_0.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.checkBoxX_0.BackgroundStyle.BorderLeftWidth = 1;
            this.checkBoxX_0.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.checkBoxX_0.BackgroundStyle.BorderRightWidth = 1;
            this.checkBoxX_0.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.checkBoxX_0.BackgroundStyle.BorderTopWidth = 1;
            this.checkBoxX_0.BackgroundStyle.CornerType = eCornerType.Square;
            this.checkBoxX_0.Font = new Font("B Mitra", 10.2f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.checkBoxX_0.Location = new Point(0x1fc, 0x58);
            this.checkBoxX_0.Name = "checkBoxX1";
            this.checkBoxX_0.Size = new Size(0x87, 0x1c);
            this.checkBoxX_0.Style = eDotNetBarStyle.StyleManagerControlled;
            this.checkBoxX_0.TabIndex = 15;
            this.checkBoxX_0.Text = "دستگاه قابل تعمیر نیست";
            this.checkBoxX_0.CheckedChanged += new EventHandler(this.checkBoxX_0_CheckedChanged);
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x364, 0x59);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x74, 0x15);
            this.label1.TabIndex = 0x19;
            this.label1.Text = "شماره قفسه نگهداری:";
            this.txt_Place.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Place.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Place.Location = new Point(0x2e3, 0x55);
            this.txt_Place.Name = "txt_Place";
            this.txt_Place.RightToLeft = RightToLeft.No;
            this.txt_Place.Size = new Size(0x7b, 30);
            this.txt_Place.TabIndex = 14;
            this.txt_Place.TextAlign = HorizontalAlignment.Center;
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label13.AutoSize = true;
            this.label13.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x2cd, 0x13);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x12, 0x13);
            this.label13.TabIndex = 0x15;
            this.label13.Text = "+";
            this.txt_servicecost.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_servicecost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_servicecost.Location = new Point(0x1f7, 14);
            this.txt_servicecost.Name = "txt_servicecost";
            this.txt_servicecost.ReadOnly = true;
            this.txt_servicecost.RightToLeft = RightToLeft.No;
            this.txt_servicecost.Size = new Size(0x7c, 30);
            this.txt_servicecost.TabIndex = 0x13;
            this.txt_servicecost.TabStop = false;
            this.txt_servicecost.Text = "0";
            this.txt_servicecost.TextAlign = HorizontalAlignment.Center;
            this.txt_servicecost.TextChanged += new EventHandler(this.txt_servicecost_TextChanged);
            this.txt_servicecost.KeyPress += new KeyPressEventHandler(this.txt_servicecost_KeyPress);
            this.txt_servicecost.KeyUp += new KeyEventHandler(this.txt_servicecost_KeyUp);
            this.label12.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(630, 0x13);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x4c, 0x15);
            this.label12.TabIndex = 20;
            this.label12.Text = "هزینه خدمات:";
            this.lbl_Discription.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_Discription.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Discription.Location = new Point(630, 0x38);
            this.lbl_Discription.Name = "lbl_Discription";
            this.lbl_Discription.Size = new Size(60, 0x15);
            this.lbl_Discription.TabIndex = 0x12;
            this.lbl_Discription.Text = "توضیحات:";
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label9.AutoSize = true;
            this.label9.Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0xf2, 0x15);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x10, 0x10);
            this.label9.TabIndex = 0x11;
            this.label9.Text = "=";
            this.cmb_Rprman.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(0x2e3, 0x33);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0x95, 0x1d);
            this.cmb_Rprman.TabIndex = 12;
            this.label7.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x37c, 0x36);
            this.label7.Name = "label7";
            this.label7.Size = new Size(90, 0x15);
            this.label7.TabIndex = 15;
            this.label7.Text = "انتخاب تعمیرکار:";
            this.txt_TotalCost.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_TotalCost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_TotalCost.Location = new Point(9, 14);
            this.txt_TotalCost.Name = "txt_TotalCost";
            this.txt_TotalCost.Size = new Size(0x8b, 30);
            this.txt_TotalCost.TabIndex = 4;
            this.txt_TotalCost.TabStop = false;
            this.txt_TotalCost.Text = "0";
            this.txt_TotalCost.TextAlign = HorizontalAlignment.Center;
            this.txt_TotalCost.TextChanged += new EventHandler(this.txt_TotalCost_TextChanged);
            this.txt_TotalCost.KeyUp += new KeyEventHandler(this.txt_TotalCost_KeyUp);
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x98, 0x12);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x54, 0x15);
            this.label6.TabIndex = 13;
            this.label6.Text = "کل هزینه تعمیر:";
            this.txt_ComCost.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_ComCost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComCost.Location = new Point(0x107, 14);
            this.txt_ComCost.Name = "txt_ComCost";
            this.txt_ComCost.ReadOnly = true;
            this.txt_ComCost.Size = new Size(0x83, 30);
            this.txt_ComCost.TabIndex = 3;
            this.txt_ComCost.TabStop = false;
            this.txt_ComCost.Text = "0";
            this.txt_ComCost.TextAlign = HorizontalAlignment.Center;
            this.txt_ComCost.TextChanged += new EventHandler(this.txt_ComCost_TextChanged);
            this.txt_Ojrat.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Ojrat.BackColor = SystemColors.Window;
            this.txt_Ojrat.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Ojrat.ForeColor = SystemColors.WindowText;
            this.txt_Ojrat.Location = new Point(0x2e3, 14);
            this.txt_Ojrat.Name = "txt_Ojrat";
            this.txt_Ojrat.RightToLeft = RightToLeft.No;
            this.txt_Ojrat.Size = new Size(0x95, 30);
            this.txt_Ojrat.TabIndex = 11;
            this.txt_Ojrat.Text = "0";
            this.txt_Ojrat.TextAlign = HorizontalAlignment.Center;
            this.txt_Ojrat.Click += new EventHandler(this.txt_Ojrat_Click);
            this.txt_Ojrat.TextChanged += new EventHandler(this.txt_Ojrat_TextChanged);
            this.txt_Ojrat.Enter += new EventHandler(this.txt_Ojrat_Enter);
            this.txt_Ojrat.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.txt_Ojrat.KeyUp += new KeyEventHandler(this.txt_Ojrat_KeyUp);
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x37d, 0x13);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x45, 0x15);
            this.label3.TabIndex = 7;
            this.label3.Text = "اجرت تعمیر:";
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x18d, 0x12);
            this.label2.Name = "label2";
            this.label2.Size = new Size(80, 0x15);
            this.label2.TabIndex = 5;
            this.label2.Text = " قیمت قطعات:";
            this.grpbox_Count.Anchor = AnchorStyles.Bottom;
            this.grpbox_Count.Controls.Add(this.pic_Unsert);
            this.grpbox_Count.Controls.Add(this.pic_Insert);
            this.grpbox_Count.Controls.Add(this.txt_Count);
            this.grpbox_Count.Controls.Add(this.lbl_Count);
            this.grpbox_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Count.Location = new Point(0x1bc, 0x55);
            this.grpbox_Count.Name = "grpbox_Count";
            this.grpbox_Count.Size = new Size(0x5d, 0x9c);
            this.grpbox_Count.TabIndex = 6;
            this.grpbox_Count.TabStop = false;
            this.pic_Unsert.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.pic_Unsert.Cursor = Cursors.Hand;
            this.pic_Unsert.Image = Resources.smethod_25();
            this.pic_Unsert.Location = new Point(0x23, 0x6a);
            this.pic_Unsert.Name = "pic_Unsert";
            this.pic_Unsert.Size = new Size(0x23, 0x1c);
            this.pic_Unsert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Unsert.TabIndex = 5;
            this.pic_Unsert.TabStop = false;
            this.pic_Unsert.Click += new EventHandler(this.pic_Unsert_Click);
            this.pic_Insert.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.pic_Insert.Cursor = Cursors.Hand;
            this.pic_Insert.Image = Resources.smethod_12();
            this.pic_Insert.Location = new Point(0x23, 0x43);
            this.pic_Insert.Name = "pic_Insert";
            this.pic_Insert.Size = new Size(0x23, 0x1c);
            this.pic_Insert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Insert.TabIndex = 4;
            this.pic_Insert.TabStop = false;
            this.pic_Insert.Click += new EventHandler(this.pic_Insert_Click);
            this.txt_Count.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(0x12, 0x16);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.Size = new Size(0x22, 0x1c);
            this.txt_Count.TabIndex = 7;
            this.txt_Count.Text = "1";
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.lbl_Count.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Count.Location = new Point(0x36, 0x19);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x23, 0x15);
            this.lbl_Count.TabIndex = 0;
            this.lbl_Count.Text = "تعداد";
            this.grpbox_UsedCom.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.grpbox_UsedCom.Controls.Add(this.dgv_UsedCom);
            this.grpbox_UsedCom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_UsedCom.Location = new Point(3, 6);
            this.grpbox_UsedCom.Name = "grpbox_UsedCom";
            this.grpbox_UsedCom.Size = new Size(0x1b3, 0xeb);
            this.grpbox_UsedCom.TabIndex = 8;
            this.grpbox_UsedCom.TabStop = false;
            this.grpbox_UsedCom.Text = "قطعات استفاده شده در تعمیر";
            this.dgv_UsedCom.AllowUserToAddRows = false;
            this.dgv_UsedCom.AllowUserToDeleteRows = false;
            this.dgv_UsedCom.AllowUserToResizeColumns = false;
            this.dgv_UsedCom.AllowUserToResizeRows = false;
            this.dgv_UsedCom.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.dgv_UsedCom.BackgroundColor = Color.Lavender;
            style12.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style12.BackColor = Color.PapayaWhip;
            style12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style12.ForeColor = SystemColors.WindowText;
            style12.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style12.SelectionBackColor = SystemColors.Highlight;
            style12.SelectionForeColor = SystemColors.HighlightText;
            style12.WrapMode = DataGridViewTriState.True;
            this.dgv_UsedCom.ColumnHeadersDefaultCellStyle = style12;
            this.dgv_UsedCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_UsedCom.Columns.AddRange(new DataGridViewColumn[] { this.Radif, this.uwhUjryfrN, this.ComName, this.ComCount, this.ComCost, this.dataGridViewTextBoxColumn_0, this.jpprice, this.jspricef });
            this.dgv_UsedCom.Cursor = Cursors.Default;
            this.dgv_UsedCom.EnableHeadersVisualStyles = false;
            this.dgv_UsedCom.Location = new Point(8, 50);
            this.dgv_UsedCom.MultiSelect = false;
            this.dgv_UsedCom.Name = "dgv_UsedCom";
            this.dgv_UsedCom.RowHeadersVisible = false;
            this.dgv_UsedCom.RowHeadersWidth = 20;
            style13.BackColor = Color.Lavender;
            style13.Font = new Font("Tahoma", 9.25f);
            style13.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style13.SelectionForeColor = Color.Black;
            this.dgv_UsedCom.RowsDefaultCellStyle = style13;
            this.dgv_UsedCom.RowTemplate.Height = 0x20;
            this.dgv_UsedCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_UsedCom.Size = new Size(0x1a5, 0xb5);
            this.dgv_UsedCom.TabIndex = 9;
            this.dgv_UsedCom.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_UsedCom_CellEndEdit);
            this.dgv_UsedCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_UsedCom_CellFormatting);
            this.dgv_UsedCom.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgv_UsedCom_RowsAdded);
            this.dgv_UsedCom.DoubleClick += new EventHandler(this.dgv_UsedCom_DoubleClick);
            this.dgv_UsedCom.MouseEnter += new EventHandler(this.dgv_UsedCom_MouseEnter);
            this.dgv_UsedCom.MouseUp += new MouseEventHandler(this.dgv_UsedCom_MouseUp);
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.Radif.DefaultCellStyle = style14;
            this.Radif.HeaderText = "ردیف";
            this.Radif.Name = "Radif";
            this.Radif.ReadOnly = true;
            this.Radif.Width = 40;
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.uwhUjryfrN.DefaultCellStyle = style15;
            this.uwhUjryfrN.HeaderText = "کد";
            this.uwhUjryfrN.Name = "ComID";
            this.uwhUjryfrN.ReadOnly = true;
            this.uwhUjryfrN.Width = 50;
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComName.DefaultCellStyle = style16;
            this.ComName.HeaderText = "نام قطعه";
            this.ComName.Name = "ComName";
            this.ComName.ReadOnly = true;
            this.ComName.Width = 170;
            style17.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCount.DefaultCellStyle = style17;
            this.ComCount.HeaderText = "تعداد";
            this.ComCount.Name = "ComCount";
            this.ComCount.ReadOnly = true;
            this.ComCount.Width = 50;
            style18.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCost.DefaultCellStyle = style18;
            this.ComCost.HeaderText = "قیمت فروش";
            this.ComCost.Name = "ComCost";
            style19.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_0.DefaultCellStyle = style19;
            this.dataGridViewTextBoxColumn_0.HeaderText = "قیمت خرید";
            this.dataGridViewTextBoxColumn_0.Name = "ComTSPrice";
            this.dataGridViewTextBoxColumn_0.ReadOnly = true;
            style20.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.jpprice.DefaultCellStyle = style20;
            this.jpprice.HeaderText = "جمع کل";
            this.jpprice.Name = "jpprice";
            this.jpprice.ReadOnly = true;
            style21.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.jspricef.DefaultCellStyle = style21;
            this.jspricef.HeaderText = "جمع قیمت خرید";
            this.jspricef.Name = "jspricef";
            this.jspricef.ReadOnly = true;
            this.jspricef.Width = 120;
            this.grpbox_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.grpbox_Component.Controls.Add(this.comboBox1);
            this.grpbox_Component.Controls.Add(this.add_comnew);
            this.grpbox_Component.Controls.Add(this.txt_Component);
            this.grpbox_Component.Controls.Add(this.label5);
            this.grpbox_Component.Controls.Add(this.dgv_Com);
            this.grpbox_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Component.Location = new Point(0x21f, 6);
            this.grpbox_Component.Name = "grpbox_Component";
            this.grpbox_Component.Size = new Size(0x1c5, 0xeb);
            this.grpbox_Component.TabIndex = 3;
            this.grpbox_Component.TabStop = false;
            this.grpbox_Component.Text = "قطعات";
            this.comboBox1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(8, 0x12);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0xa5, 0x1d);
            this.comboBox1.TabIndex = 0x38;
            this.comboBox1.SelectedIndexChanged += new EventHandler(this.comboBox1_SelectedIndexChanged);
            this.add_comnew.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.add_comnew.Cursor = Cursors.Hand;
            this.add_comnew.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.add_comnew.Location = new Point(0xb5, 0x12);
            this.add_comnew.Name = "add_comnew";
            this.add_comnew.Size = new Size(20, 0x1c);
            this.add_comnew.TabIndex = 0x37;
            this.add_comnew.Text = "+";
            this.add_comnew.UseVisualStyleBackColor = true;
            this.add_comnew.Click += new EventHandler(this.add_comnew_Click);
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_Component.Location = new Point(0xca, 0x12);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(0xc0, 0x1c);
            this.txt_Component.TabIndex = 4;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x18c, 0x15);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x31, 0x15);
            this.label5.TabIndex = 1;
            this.label5.Text = "جستجو:";
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style22.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style22.BackColor = Color.PapayaWhip;
            style22.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style22.ForeColor = SystemColors.WindowText;
            style22.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style22.SelectionBackColor = SystemColors.Highlight;
            style22.SelectionForeColor = SystemColors.HighlightText;
            style22.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style22;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.iDDataGridViewTextBoxColumn1, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_1;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(6, 50);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            this.dgv_Com.RowHeadersVisible = false;
            this.dgv_Com.RowHeadersWidth = 30;
            style23.BackColor = Color.Lavender;
            style23.Font = new Font("Tahoma", 9.25f);
            style23.ForeColor = Color.DimGray;
            style23.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style23.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style23;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x1b9, 0xb5);
            this.dgv_Com.TabIndex = 5;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.dgv_Com_CellClick);
            this.dgv_Com.Click += new EventHandler(this.dgv_Com_Click);
            this.dgv_Com.DoubleClick += new EventHandler(this.dgv_Com_DoubleClick);
            this.dgv_Com.Enter += new EventHandler(this.dgv_Com_Enter);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.dataGridViewTextBoxColumn1.DataPropertyName = "Barcode";
            this.dataGridViewTextBoxColumn1.HeaderText = "بارکد";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style24.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn1.DefaultCellStyle = style24;
            this.iDDataGridViewTextBoxColumn1.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Width = 70;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            style25.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comNameDataGridViewTextBoxColumn.DefaultCellStyle = style25;
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام قطعه";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 200;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            style26.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comCountDataGridViewTextBoxColumn.DefaultCellStyle = style26;
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد موجود";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            style27.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comShopDataGridViewTextBoxColumn.DefaultCellStyle = style27;
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            style28.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPPriceDataGridViewTextBoxColumn.DefaultCellStyle = style28;
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.comPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            style29.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comSPriceDataGridViewTextBoxColumn.DefaultCellStyle = style29;
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.Width = 110;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            style30.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPDateDataGridViewTextBoxColumn.DefaultCellStyle = style30;
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "تاریخ خرید";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Component";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.lblmakhfiCom.Location = new Point(0x428, 0x27a);
            this.lblmakhfiCom.Multiline = true;
            this.lblmakhfiCom.Name = "lblmakhfiCom";
            this.lblmakhfiCom.Size = new Size(0x192, 0x5e);
            this.lblmakhfiCom.TabIndex = 6;
            this.lblmakhfiCom.Visible = false;
            this.backgroundWorker_0.DoWork += new DoWorkEventHandler(this.backgroundWorker_0_DoWork);
            this.backgroundWorker_0.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker_0_RunWorkerCompleted);
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.tableLayoutPanel1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46.03175f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.01984f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.04762f));
            this.tableLayoutPanel1.Controls.Add(this.grpbox_Component, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpbox_UsedCom, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpbox_Count, 1, 0);
            this.tableLayoutPanel1.Location = new Point(6, 0xf1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            this.tableLayoutPanel1.Size = new Size(0x3e7, 0xf4);
            this.tableLayoutPanel1.TabIndex = 11;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.dgv_tovzih.AllowUserToAddRows = false;
            this.dgv_tovzih.AllowUserToDeleteRows = false;
            this.dgv_tovzih.AutoGenerateColumns = false;
            this.dgv_tovzih.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tovzih.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn });
            this.dgv_tovzih.DataSource = this.bindingSource_2;
            this.dgv_tovzih.Location = new Point(0x2af, 620);
            this.dgv_tovzih.Name = "dgv_tovzih";
            this.dgv_tovzih.ReadOnly = true;
            this.dgv_tovzih.Size = new Size(50, 0x8d);
            this.dgv_tovzih.TabIndex = 0x41;
            this.dgv_tovzih.Visible = false;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_2.DataMember = "tovzihpish";
            this.bindingSource_2.DataSource = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.tovzihpishTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3ef, 0x266);
            base.Controls.Add(this.dgv_tovzih);
            base.Controls.Add(this.tableLayoutPanel1);
            base.Controls.Add(this.lblmakhfiCom);
            base.Controls.Add(this.grpbox_Sbtrepaire);
            base.Controls.Add(this.grpbox_NotRepaired);
            this.Cursor = Cursors.Default;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SbtTamir";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت تعمیر";
            base.Load += new EventHandler(this.Frm_SbtTamir_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtTamir_KeyDown);
            this.grpbox_NotRepaired.ResumeLayout(false);
            this.grpbox_NotRepaired.PerformLayout();
            ((ISupportInitialize) this.pic_close).EndInit();
            ((ISupportInitialize) this.dgv_Tamir).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.grpbox_Sbtrepaire.ResumeLayout(false);
            this.grpbox_Sbtrepaire.PerformLayout();
            this.txt_Description.EndInit();
            this.grpbox_Count.ResumeLayout(false);
            this.grpbox_Count.PerformLayout();
            ((ISupportInitialize) this.pic_Unsert).EndInit();
            ((ISupportInitialize) this.pic_Insert).EndInit();
            this.grpbox_UsedCom.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_UsedCom).EndInit();
            this.grpbox_Component.ResumeLayout(false);
            this.grpbox_Component.PerformLayout();
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_tovzih).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, EventArgs e)
        {
        }

        private void method_1(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        private void method_3(object sender, KeyEventArgs e)
        {
            this.string_9 = this.txt_Description.Text;
        }

        private string method_4(string string_18)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_18);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void method_5(object sender, EventArgs e)
        {
        }

        private void method_6(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        [CompilerGenerated]
        private void method_7()
        {
            try
            {
                if (this.bool_0)
                {
                    if (this.string_13 == "parsgreensms")
                    {
                        try
                        {
                            Dns.GetHostEntry("www.parsgreen.com");
                        }
                        catch
                        {
                            this.int_3 = 0x63;
                            this.string_10 = "99";
                            this.Refresh();
                        }
                    }
                    else
                    {
                        try
                        {
                            Dns.GetHostEntry("www.parsasms.com");
                        }
                        catch
                        {
                            this.int_3 = 0x63;
                            this.string_10 = "99";
                            this.Refresh();
                        }
                    }
                    if (this.bool_1 & (this.int_3 != 0x63))
                    {
                        try
                        {
                            SendSMS dsms = new SendSMS();
                            string newValue = Convert.ToString(this.dgv_Tamir.CurrentRow.Cells[2].Value);
                            string str2 = this.class2_0.method_5("SELECT Settype FROM Orders where id= N'" + this.string_0 + "'");
                            string text = this.string_15;
                            string[] senderNumbers = new string[] { this.string_11 };
                            string[] to = new string[] { this.string_6 };
                            text = text.Replace("{کد سفارش}", this.string_0).Replace("{نام تعمیرگاه}", this.string_14).Replace("{هزینه تعمیر}", this.string_8 + " ریال").Replace("{نام دستگاه}", newValue).Replace("{گروه دستگاه}", str2);
                            string[] messageBodies = new string[] { text };
                            DateTime now = DateTime.Now;
                            string[] sendDate = new string[] { Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                            long[] numArray = new long[0];
                            if (this.bool_2)
                            {
                                text = "دستگاه شما با کد سفارش" + this.string_0 + "قابل تعمیر نیست\r\n" + this.string_14;
                                messageBodies = new string[] { text };
                            }
                            if (this.string_13 == "parsgreensms")
                            {
                                int success = 0;
                                string[] retStr = null;
                                this.int_3 = 20;
                                try
                                {
                                    this.int_3 = dsms.SendGroupSMS(this.string_12, this.string_11, to, text, false, string.Empty, ref success, ref retStr);
                                    this.Refresh();
                                }
                                catch
                                {
                                    this.int_3 = 0x62;
                                    this.Refresh();
                                }
                            }
                            else
                            {
                                try
                                {
                                    numArray = new v2().SendSMS(this.string_12, this.string_13, senderNumbers, to, messageBodies, sendDate, null, null);
                                    this.string_10 = numArray[0];
                                    this.Refresh();
                                }
                                catch (Exception)
                                {
                                    this.string_10 = "98";
                                    this.Refresh();
                                }
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "\r\nخطا در ارسال پیامک-خطا در برقراری ارتباط با مرکز وب سرویس-اتصال اینترنت خود را چک کنید-برای ارسال مجدد پیامک به قسمت جستجوی سفارشات مراجعه کنید");
                            this.Refresh();
                        }
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا در برقراری ارتباط با پایگاه داده43002310");
                this.Refresh();
            }
        }

        private void pic_close_Click(object sender, EventArgs e)
        {
            this.lbl_worked.Visible = false;
            this.pic_close.Visible = false;
            this.listBox1.Visible = false;
        }

        private void pic_Insert_Click(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه/کالا مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Count.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.txt_Count.Focus();
            }
            else if (int.Parse(this.txt_Count.Text) <= 0)
            {
                MessageBox.Show("تعداد قطعه/کالا مورد نیاز باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    int num = Convert.ToInt32(this.dgv_Com.CurrentRow.Cells[1].Value);
                    int num2 = int.Parse(Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value)) - int.Parse(this.txt_Count.Text);
                    int num3 = Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component where ID =" + num));
                    if (num2 < 0)
                    {
                        MessageBox.Show("تعداد موجود این قطعه/کالا 0 عدد می باشد.موجودی این کالا برای فروش کافی نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        if (num3 <= 0)
                        {
                            MessageBox.Show("این کالا توسط کاربر دیگری در شبکه فروخته شده است و تعداد موجود فعلی آن در بانک اطلاعاتی 0 عدد میباشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                        }
                        else
                        {
                            this.dgv_Com.Focus();
                            double num4 = this.double_0 * Convert.ToDouble(this.txt_Count.Text);
                            double num5 = this.double_1 * Convert.ToDouble(this.txt_Count.Text);
                            this.dgv_UsedCom.Rows.Add();
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[2].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[6].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[6].Value = Convert.ToString(num4);
                            this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[7].Value = Convert.ToString(num5);
                            this.dgv_Com.SelectedRows[0].Cells[3].Value = num2;
                            this.dgv_Com.ClearSelection();
                            this.dgv_Com.Refresh();
                            double num6 = 0.0;
                            for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                            {
                                if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                                {
                                    num6 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                                }
                            }
                            this.txt_ComCost.Text = num6.ToString();
                        }
                        if (this.txt_Ojrat.Text != "")
                        {
                            this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                            this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                            double num8 = Convert.ToDouble(this.smiQeqgnIn);
                            double num9 = Convert.ToDouble(this.string_4);
                            double num10 = Convert.ToDouble(this.string_1);
                            double num11 = (num8 + num10) + num9;
                            this.txt_TotalCost.Text = Convert.ToString(num11);
                            this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                        }
                        else
                        {
                            this.txt_Ojrat.Text = "0";
                            this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                            this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                            double num12 = Convert.ToDouble(this.smiQeqgnIn);
                            double num13 = Convert.ToDouble(this.string_4);
                            double num14 = Convert.ToDouble(this.string_1);
                            double num15 = (num12 + num14) + num13;
                            this.txt_TotalCost.Text = Convert.ToString(num15);
                            this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                        }
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void pic_Unsert_Click(object sender, EventArgs e)
        {
            if (this.dgv_UsedCom.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه مورد نظر برای برگرداندن را از لیست قطعات انتخابی برای فروش مشخص نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    string str = this.dgv_UsedCom.SelectedRows[0].Cells[1].Value.ToString();
                    this.dgv_Com.Focus();
                    this.txt_Component.Text = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}'", str);
                    this.Refresh();
                    this.dgv_Com.CurrentCell = this.dgv_Com[0, 0];
                    this.dgv_Com.Rows[0].Selected = true;
                    int num = int.Parse(Convert.ToString(this.dgv_UsedCom.SelectedRows[0].Cells[3].Value)) + int.Parse(Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value));
                    int num2 = Convert.ToInt32(this.dgv_UsedCom.CurrentRow.Cells[1].Value);
                    string str2 = "1";
                    int num3 = 0;
                    int num4 = 0;
                    do
                    {
                        try
                        {
                            num3++;
                            num4 = Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component WITH (ROWLOCK, UPDLOCK) where ID =" + num2));
                            str2 = "2";
                        }
                        catch
                        {
                            if (num3 > 10)
                            {
                                MessageBox.Show("به دلیل درخواست های زیاد پردازش انجام نشد-مجددا سعی نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                                str2 = "2";
                                return;
                            }
                        }
                    }
                    while (str2 == "1");
                    this.dgv_Com.SelectedRows[0].Cells[3].Value = num;
                    if (num4 <= 0)
                    {
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                    }
                    this.dgv_UsedCom.Rows.Remove(this.dgv_UsedCom.CurrentRow);
                    this.dgv_UsedCom.ClearSelection();
                    this.dgv_Com.ClearSelection();
                    this.dgv_Com.Refresh();
                    double num5 = 0.0;
                    for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                    {
                        if (this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString() != "")
                        {
                            num5 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[6].Value.ToString());
                        }
                    }
                    this.txt_ComCost.Text = num5.ToString();
                    if (this.txt_Ojrat.Text != "")
                    {
                        this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                        this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                        double num7 = Convert.ToDouble(this.smiQeqgnIn);
                        double num8 = Convert.ToDouble(this.string_4);
                        double num9 = Convert.ToDouble(this.string_1);
                        double num10 = (num7 + num9) + num8;
                        this.txt_TotalCost.Text = Convert.ToString(num10);
                        this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                    }
                    else
                    {
                        this.txt_Ojrat.Text = "0";
                        this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                        this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                        double num11 = Convert.ToDouble(this.smiQeqgnIn);
                        double num12 = Convert.ToDouble(this.string_4);
                        double num13 = Convert.ToDouble(this.string_1);
                        double num14 = (num11 + num13) + num12;
                        this.txt_TotalCost.Text = Convert.ToString(num14);
                        this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                    }
                    str = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str);
                }
                catch (Exception exception)
                {
                    string str3 = "";
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str3);
                    MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                int num = 1;
                this.tovzihpishTableAdapter_0.Fill(this.n_hesabdataDataSet_0.tovzihpish);
                this.bindingSource_2.Filter = string.Format("Convert(ess_id, 'System.String') LIKE '%" + num.ToString() + "%' ", new object[0]);
                SqlCommand command = new SqlCommand("SELECT * FROM tovzihpish where ess_id Like '" + num + "' ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.txt_Description.DataSource = null;
                this.txt_Description.DataSource = table;
                this.txt_Description.DisplayMember = "sharh";
                this.txt_Description.ValueMember = "ID";
                this.txt_Description.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.txt_Description.Text = null;
            }
            catch
            {
            }
            try
            {
                this.Refresh();
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                this.ordersTableAdapter_0.FillBynr(this.databaseDataSet_0.Orders);
                this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_Rprman);
                string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Webservice", "Rpractive").ToString();
                if (str != null)
                {
                    try
                    {
                        this.string_16 = str + "-" + this.class2_0.method_5("SELECT FName + ' ' + LName FROM Repairman where ID= N'" + str + "'");
                    }
                    catch
                    {
                    }
                }
                this.cmb_Rprman.Text = this.string_16;
                PersianCalendar calendar = new PersianCalendar();
                string str2 = "";
                string str3 = "";
                int month = calendar.GetMonth(DateTime.Now);
                int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                if (month < 10)
                {
                    str2 = "0";
                }
                if (dayOfMonth < 10)
                {
                    str3 = "0";
                }
                string str4 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                this.txt_Date.Text = str4;
                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
                this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.comboBox1);
                this.comboBox1.Items.AddRange(new string[] { "تمامی قطعات" });
                this.Refresh();
            }
            catch (Exception exception)
            {
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                this.Refresh();
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            try
            {
                try
                {
                    this.bool_0 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                }
                catch
                {
                    this.bool_0 = false;
                }
                if (this.bool_0)
                {
                    this.string_14 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                    this.string_11 = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                    this.string_12 = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                    this.string_13 = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                    this.bool_1 = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick3 FROM ZTabel1 where ID = 1"));
                    this.string_15 = this.class2_0.method_5("SELECT Longtext2 FROM ZTabel1 where ID = 1");
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا در ارتباط با ماژول ارسال پیامک");
            }
        }

        private void txt_ComCost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_ComCost.Text != string.Empty)
            {
                this.txt_ComCost.Text = string.Format("{0:N0}", double.Parse(this.txt_ComCost.Text.Replace(",", "")));
                this.txt_ComCost.Select(this.txt_ComCost.TextLength, 0);
            }
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.Text == "")
                {
                    this.bindingSource_1.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_1.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    if (this.int_1 == 0)
                    {
                        this.int_2 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                        this.int_1 = 1;
                    }
                    this.bindingSource_1.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_2 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_CtmName_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_CtmName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '%" + this.cmb_Model.Text + "%' And (Convert(ID, 'System.String') LIKE '{0}' OR Ctm_FullName  LIKE '%{0}%' OR Brd_Serial  LIKE '%{0}%' OR Mob_Type LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_CtmName.Text);
                this.dgv_Tamir.Sort(this.dgv_Tamir.Columns[0], ListSortDirection.Ascending);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Description_Enter(object sender, EventArgs e)
        {
            this.txt_Description.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.method_6);
        }

        private void txt_Description_KeyUp(object sender, KeyEventArgs e)
        {
            this.string_9 = this.txt_Description.Text;
        }

        private void txt_Ojrat_Click(object sender, EventArgs e)
        {
            this.txt_Ojrat.SelectAll();
        }

        private void txt_Ojrat_Enter(object sender, EventArgs e)
        {
            this.txt_Ojrat.SelectAll();
        }

        private void txt_Ojrat_KeyUp(object sender, KeyEventArgs e)
        {
            if (this.txt_servicecost.Text == "")
            {
                this.txt_servicecost.Text = "0";
            }
            try
            {
                this.smiQeqgnIn = this.txt_Ojrat.Text.Replace(",", string.Empty).Trim();
                if (this.txt_Ojrat.Text != "")
                {
                    this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.smiQeqgnIn);
                    double num2 = Convert.ToDouble(this.string_4);
                    double num3 = Convert.ToDouble(this.string_1);
                    double num4 = (num + num3) + num2;
                    this.txt_TotalCost.Text = Convert.ToString(num4);
                    this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Ojrat_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_Ojrat.Text != string.Empty) && !this.txt_Ojrat.Text.Contains("-"))
            {
                this.txt_Ojrat.Text = string.Format("{0:N0}", double.Parse(this.txt_Ojrat.Text.Replace(",", "")));
                this.txt_Ojrat.Select(this.txt_Ojrat.TextLength, 0);
            }
        }

        private void txt_servicecost_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_servicecost_KeyUp(object sender, KeyEventArgs e)
        {
            if (this.txt_Ojrat.Text == "")
            {
                this.txt_Ojrat.Text = "0";
            }
            try
            {
                this.smiQeqgnIn = this.txt_Ojrat.Text.Replace(",", string.Empty).Trim();
                if (this.txt_servicecost.Text != "")
                {
                    this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.smiQeqgnIn);
                    double num2 = Convert.ToDouble(this.string_4);
                    double num3 = Convert.ToDouble(this.string_1);
                    double num4 = (num + num3) + num2;
                    this.txt_TotalCost.Text = Convert.ToString(num4);
                    this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_servicecost_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_servicecost.Text != string.Empty)
            {
                this.txt_servicecost.Text = string.Format("{0:N0}", double.Parse(this.txt_servicecost.Text.Replace(",", "")));
                this.txt_servicecost.Select(this.txt_servicecost.TextLength, 0);
            }
        }

        private void txt_Takhfif_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Takhfif_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_Takhfif.Text != string.Empty)
            {
                this.txt_Takhfif.Text = string.Format("{0:N0}", double.Parse(this.txt_Takhfif.Text.Replace(",", "")));
                this.txt_Takhfif.Select(this.txt_Takhfif.TextLength, 0);
            }
        }

        private void txt_TotalCost_KeyUp(object sender, KeyEventArgs e)
        {
            if (this.txt_servicecost.Text == "")
            {
                this.txt_servicecost.Text = "0";
            }
            try
            {
                if (this.txt_Ojrat.Text != "")
                {
                    this.txt_Ojrat.Text = "0";
                }
                this.string_17 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                if (this.txt_TotalCost.Text != "")
                {
                    this.string_1 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    this.string_4 = this.txt_servicecost.Text.Replace(",", string.Empty).Trim();
                    double num = Convert.ToDouble(this.string_4);
                    double num2 = Convert.ToDouble(this.string_1);
                    double num3 = (Convert.ToDouble(this.string_17) - num) - num2;
                    this.txt_Ojrat.Text = Convert.ToString(num3);
                    this.smiQeqgnIn = this.txt_Ojrat.Text.Replace(",", string.Empty).Trim();
                    this.string_2 = this.txt_TotalCost.Text.Replace(",", string.Empty).Trim();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_TotalCost_TextChanged(object sender, EventArgs e)
        {
            if ((this.txt_TotalCost.Text != string.Empty) && !this.txt_TotalCost.Text.Contains("-"))
            {
                this.txt_TotalCost.Text = string.Format("{0:N0}", double.Parse(this.txt_TotalCost.Text.Replace(",", "")));
                this.txt_TotalCost.Select(this.txt_TotalCost.TextLength, 0);
            }
        }

        private void XcnQvfebrC(object sender, EventArgs e)
        {
            base.Close();
        }
    }
}

