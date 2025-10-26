namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using PARSGREEN.API_SendSMS;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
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
    using TakHesab.SMSService;
    using Telerik.WinControls.Enumerations;
    using Telerik.WinControls.UI;
    using Telerik.WinControls.UI.Data;

    public class Frm_SbtSefaresh : Form
    {
        private RadListView accessory_listview;
        private AccessoryinfoTableAdapter accessoryinfoTableAdapter_0;
        private Button Add_Setting;
        private BackgroundWorker backgroundWorker_0;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private BindingSource bindingSource_4;
        private BindingSource bindingSource_5;
        private bool bool_0;
        private bool bool_1;
        private Button btn_Enseraf;
        private RadButton btn_newctm;
        private Button btn_Sbt;
        private CheckBox chkbox_direct;
        private CheckBox chkbox_elamhazineh;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private ComboBox cmb_Model;
        private ComboBox cmb_Rprman;
        private CustomersTableAdapter customersTableAdapter_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_12;
        private StiReportDataSource DatabaseDataSet_13;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private DateTimeSelector datatime_guarantee;
        private static DateTime dateTime_0;
        private DateTimeSelector dateTimeSelector1;
        private DataGridView dgv_setmodel;
        private double double_0;
        private StiReportDataSource ejrsNoIxMw;
        private Font font_0;
        private GroupBox groupBox_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private GroupBox groupBox9;
        private DataGridViewTextBoxColumn groupidDataGridViewTextBoxColumn;
        private GroupBox grpbox_Accessories;
        private GroupBox grpbox_Problems;
        private GroupBox grpbox_Services;
        private GroupBox grpbox_Specification;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private int int_1;
        private int int_2;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_ctmid;
        private Label lbl_Maxorderid;
        private DataGridViewTextBoxColumn modelnameDataGridViewTextBoxColumn;
        private Label moJibhsLxe;
        private OrdersTableAdapter ordersTableAdapter_0;
        private RadListView problem_listview;
        private ProbleminfoTableAdapter probleminfoTableAdapter_0;
        private RadDropDownList radDropDownList1;
        private RadDropDownList radDropDownList2;
        private RadioButton rdb_A5;
        private RadioButton rdb_A5Double;
        private RadioButton rdb_A6;
        private RadioButton rdb_naghd;
        private RadioButton rdb_PosBank;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private Label rvysFbbqpr;
        private Label savelabel1;
        private StiReportDataSource savelabel1_1;
        private Label savelabel2;
        private StiReportDataSource savelabel2_1;
        private StiReportDataSource savelabel2_2;
        private Label savelabel3;
        private StiReportDataSource savelabel3_1;
        private SendSMS sendSMS_0;
        private RadListView service_listview;
        private ServiceinfoTableAdapter serviceinfoTableAdapter_0;
        private SetmodelTableAdapter setmodelTableAdapter_0;
        private SqlConnection sqlConnection_0;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn;
        private System.Windows.Forms.Timer timer_0;
        private System.Windows.Forms.TextBox txt_Barcode;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_hazineh;
        private System.Windows.Forms.TextBox txt_MobSrl;
        private System.Windows.Forms.TextBox txt_OtherAccess;
        private System.Windows.Forms.TextBox txt_OtherProblem;
        private System.Windows.Forms.TextBox txt_OtherServices;
        private System.Windows.Forms.TextBox txt_Pish;
        private System.Windows.Forms.TextBox txt_printcount;
        private System.Windows.Forms.TextBox txt_ramz;
        private Label txt_Time;
        private System.Windows.Forms.TextBox txt_total;
        private DataGridViewTextBoxColumn XtcAqxmjy0;
        private RadDropDownList znoAhxipml;

        static Frm_SbtSefaresh()
        {
            Class16.AhRyqQNzr6TmT();
            dateTime_0 = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
        }

        public Frm_SbtSefaresh()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.string_0 = "";
            this.string_2 = "";
            this.string_3 = "";
            this.string_4 = "";
            this.string_6 = "";
            this.int_1 = 20;
            this.sendSMS_0 = new SendSMS();
            this.string_7 = "";
            this.string_8 = "";
            this.string_9 = "";
            this.string_10 = "";
            this.string_11 = "";
            this.font_0 = new Font("B Yekan", 10f);
            this.string_13 = "";
            this.InitializeComponent();
        }

        private void accessory_listview_Leave(object sender, EventArgs e)
        {
            try
            {
                this.problem_listview.SelectedItems.Clear();
                this.accessory_listview.SelectedItems.Clear();
                this.service_listview.SelectedItems.Clear();
            }
            catch
            {
            }
        }

        private void accessory_listview_SelectedItemChanged(object sender, EventArgs e)
        {
        }

        private void Add_Setting_Click(object sender, EventArgs e)
        {
            int selectedIndex = this.cmb_Model.SelectedIndex;
            Class10.probleminfo_0.ShowDialog();
            this.Cursor = Cursors.WaitCursor;
            try
            {
                this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                this.accessoryinfoTableAdapter_0.Fill(this.databaseDataSet_0.Accessoryinfo);
                this.probleminfoTableAdapter_0.Fill(this.databaseDataSet_0.Probleminfo);
                this.setmodelTableAdapter_0.Fill(this.databaseDataSet_0.Setmodel);
                this.bindingSource_1.Filter = string.Format("Settype LIKE '9876554332' ", new object[0]);
                this.bindingSource_2.Filter = string.Format("Settype LIKE '9876554332' ", new object[0]);
                this.bindingSource_0.Filter = string.Format("Settype LIKE '9876554332' ", new object[0]);
                string str = "";
                string str2 = "";
                try
                {
                    try
                    {
                        str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                        str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Setmodel").ToString();
                    }
                    catch
                    {
                    }
                    this.savelabel1.Text = "";
                    this.savelabel2.Text = "";
                    this.savelabel3.Text = "";
                    this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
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
                    this.txt_Date.Text = str5;
                    this.txt_Time.Text = DateTime.Now.ToString("T");
                    switch (str)
                    {
                        case "A5 تک نسخه‌ای":
                            this.rdb_A5.Checked = true;
                            break;

                        case "A6":
                            this.rdb_A6.Checked = true;
                            break;

                        case "A5 دو نسخه‌ای":
                            this.rdb_A5Double.Checked = true;
                            break;
                    }
                    this.string_1 = this.class2_0.method_5("SELECT MAX(id) FROM Orders");
                    this.lbl_Maxorderid.Text = this.string_1;
                    string str6 = "";
                    try
                    {
                        str6 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "directprint1").ToString();
                    }
                    catch
                    {
                    }
                    if (str6 == "1")
                    {
                        this.chkbox_direct.Checked = true;
                    }
                    else
                    {
                        this.chkbox_direct.Checked = false;
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                SqlCommand command = new SqlCommand("SELECT * FROM Television ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.znoAhxipml.DataSource = null;
                this.znoAhxipml.DataSource = table;
                this.znoAhxipml.DisplayMember = "Namemodel";
                this.znoAhxipml.ValueMember = "ID";
                this.znoAhxipml.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.znoAhxipml.Text = null;
                this.radDropDownList1.Text = null;
                this.cmb_Model.Text = str2;
                if (this.cmb_Model.SelectedIndex == -1)
                {
                    if (selectedIndex != -1)
                    {
                        this.cmb_Model.SelectedIndex = selectedIndex;
                    }
                    else
                    {
                        try
                        {
                            this.cmb_Model.SelectedIndex = 0;
                        }
                        catch
                        {
                        }
                    }
                }
                this.Cursor = Cursors.Arrow;
                this.Refresh();
            }
            catch (Exception exception2)
            {
                this.Refresh();
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception2.Message + "خطا در آماده سازی فرم ثبت سفارش 1415 ");
            }
            this.Cursor = Cursors.Arrow;
        }

        private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
        {
            base.BeginInvoke(new MethodInvoker(this.method_3));
        }

        private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Refresh();
            if (e.Error == null)
            {
                if (this.string_9 == "parsgreensms")
                {
                    if (this.int_1.ToString() == "-1")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -امضا معتبر نیست");
                    }
                    if (this.int_1.ToString() == "0")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -ارسال نشد");
                    }
                    if (this.int_1.ToString() == "2")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -پیامک معتبر نیست");
                    }
                    if (this.int_1.ToString() == "3")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -شماره موبایلی موجود نیست");
                    }
                    if (this.int_1.ToString() == "4")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -فیلتر میباشد");
                    }
                    if (this.int_1.ToString() == "5")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -اپراتور قطع است");
                    }
                    if (this.int_1.ToString() == "6")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -ارسال مجاز نیست");
                    }
                    if (this.int_1.ToString() == "7")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -حساب کاربری شما فعال نیست");
                    }
                    if (this.int_1.ToString() == "8")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -اعتبار کافی موجود نیست");
                    }
                    if (this.int_1.ToString() == "9")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -محدودیت در تعداد درخواست");
                    }
                    if (this.int_1.ToString() == "10")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -محدودیت ارسال روزانه");
                    }
                    if (this.int_1.ToString() == "11")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -شماره پیامک معتبر نیست");
                    }
                    if (this.int_1.ToString() == "12")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -خطا");
                    }
                    if (this.int_1.ToString() == "13")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -حساب کاربری منقضی شده است");
                    }
                    if (this.int_1.ToString() == "14")
                    {
                        MessageBox.Show("خطا در ارسال پیامک -باید به پنل لاگین کرد");
                    }
                    if (this.int_1.ToString() == "98")
                    {
                        MessageBox.Show("پیامک ارسال نشد - خطای غیرمنتظره-کد:98");
                    }
                    if (this.int_1.ToString() == "99")
                    {
                        MessageBox.Show("ارتباط اینترنتی برای ارسال پیامک برقرار نیست-کد:99");
                    }
                }
                else
                {
                    if (this.string_6 == "1")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست");
                    }
                    if (this.string_6 == "6")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-نام کاربری یا رمز سامانه صحیح نیست و یا نام کاربری غیر فعال است");
                    }
                    if (this.string_6 == "5")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-امکان گرفتن پیام جدید وجود ندارد");
                    }
                    if (this.string_6 == "2")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-آرایه ها خالی است");
                    }
                    if (this.string_6 == "3")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-طول آرایه بیشتر از 100 می باشد");
                    }
                    if (this.string_6 == "4")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-طول آرایه ها با یکدیگر تطابق ندارد");
                    }
                    if (this.string_6 == "7")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-امکان دسترسی به خط مورد نظر وجود ندارد");
                    }
                    if (this.string_6 == "8")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-شماره مشتری نامعتبر است");
                    }
                    if (this.string_6 == "9")
                    {
                        MessageBox.Show("خطا در ارسال پیامک-لطفا حساب خود را شارژ نمایید");
                    }
                    if (this.string_6 == "10")
                    {
                        MessageBox.Show("خطای نامشخص در ارسال پیامک");
                    }
                    if (this.string_6 == "20")
                    {
                        MessageBox.Show("خطا--پیام ارسال نشد--شماره مشتری فیلتر است");
                    }
                    if (this.string_6 == "98")
                    {
                        MessageBox.Show("پیامک ارسال نشد - خطای غیرمنتظره-کد:98");
                    }
                    if (this.string_6 == "99")
                    {
                        MessageBox.Show("ارتباط اینترنتی برای ارسال پیامک برقرار نیست-کد:99");
                    }
                }
            }
            else
            {
                MessageBox.Show("خطا در فراخوانی ارسال پیام");
            }
            this.int_1 = 20;
            this.string_6 = "0";
        }

        private void bindingSource_0_CurrentChanged(object sender, EventArgs e)
        {
        }

        private void bindingSource_1_CurrentChanged(object sender, EventArgs e)
        {
        }

        private void bindingSource_2_CurrentChanged(object sender, EventArgs e)
        {
        }

        private void bindingSource_3_CurrentChanged(object sender, EventArgs e)
        {
        }

        private void bindingSource_4_CurrentChanged(object sender, EventArgs e)
        {
        }

        private void btn_newctm_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                Frm_SbtMoshtari moshtari = new Frm_SbtMoshtari {
                    Datacheck = 1
                };
                moshtari.ShowDialog();
                this.int_2 = 0;
                if (Class1.string_2 != "")
                {
                    SqlCommand command = new SqlCommand("SELECT * FROM Customers ", this.sqlConnection_0) {
                        Connection = this.sqlConnection_0
                    };
                    this.sqlConnection_0.Open();
                    DataTable table = new DataTable();
                    DataTable table2 = new DataTable();
                    table2.Columns.Add("ID", typeof(string));
                    table2.Columns.Add("FName", typeof(string));
                    table2.Columns.Add("LName", typeof(string));
                    table2.Columns.Add("TPhone", typeof(string));
                    table2.Columns.Add("FullName", typeof(string));
                    table.Load(command.ExecuteReader());
                    foreach (DataRow row in table.Rows)
                    {
                        DataRow row2 = table2.NewRow();
                        row2["ID"] = row["ID"].ToString();
                        row2["FName"] = row["FName"].ToString();
                        row2["LName"] = row["LName"].ToString();
                        row2["TPhone"] = row["TPhone"].ToString();
                        row2["FullName"] = row["FName"].ToString() + " " + row["LName"].ToString() + "-" + row["TPhone"].ToString();
                        table2.Rows.Add(row2);
                    }
                    this.sqlConnection_0.Close();
                    this.radDropDownList2.DataSource = null;
                    this.radDropDownList2.DataSource = table2;
                    this.radDropDownList2.DisplayMember = "FullName";
                    this.radDropDownList2.ValueMember = "ID";
                    this.radDropDownList2.Text = Class1.string_2;
                }
                if (this.radDropDownList2.Text == "")
                {
                    this.radDropDownList2.Text = "";
                    this.rvysFbbqpr.Text = "انتخاب مشتری(کلیک کنید)";
                }
                this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.int_2 = 1;
            try
            {
                this.lbl_ctmid.Text = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'")).ToString();
            }
            catch
            {
                this.lbl_ctmid.Text = "-";
            }
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            if (this.rdb_PosBank.Checked & (this.cmb_hesab.Text == ""))
            {
                MessageBox.Show("لطفا حساب بانکی موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
            }
            else if (!this.radDropDownList2.Text.Contains("-"))
            {
                MessageBox.Show("لطفا مشتری موردنظر خود را مجددا از لیست انتخاب نمایید");
            }
            else if ((this.string_13 == "1") && (MessageBox.Show("سریال وارد شده تکراری است. آیا مایل به ثبت این سفارش هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.No))
            {
                MessageBox.Show("ثبت انجام نشد");
            }
            else
            {
                try
                {
                    string str = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                    if ((str == "") | (str == null))
                    {
                        Printersetting printersetting2 = new Printersetting {
                            Dataprinterpish = "1"
                        };
                        printersetting2.ShowDialog();
                    }
                    this.string_1 = this.class2_0.method_5("SELECT MAX(id) FROM Orders ");
                    this.lbl_Maxorderid.Text = this.string_1;
                    if (this.txt_Barcode.Text == "")
                    {
                        this.bindingSource_4.Filter = string.Format("Barcode LIKE '" + "Saeedfazelivarzaneh" + "'", new object[0]);
                    }
                    if (this.txt_Pish.Text == "")
                    {
                        MessageBox.Show("حداقل میزان پیش پرداخت 0 ریال می باشد", "خطا", MessageBoxButtons.OK);
                    }
                    else if (((((this.radDropDownList2.Text == "") | (this.radDropDownList2.Text == "")) | (this.cmb_Model.Text == "")) | (this.radDropDownList1.Text == "")) | (this.txt_MobSrl.Text == ""))
                    {
                        MessageBox.Show("لطفا قسمت های ستاره دار را کامل کنید", "خطا", MessageBoxButtons.OK);
                    }
                    else
                    {
                        this.savelabel1.Text = "";
                        this.savelabel2.Text = "";
                        this.savelabel3.Text = "";
                        for (int i = 0; i < this.problem_listview.Items.Count; i++)
                        {
                            if (this.problem_listview.Items[i].CheckState == ToggleState.On)
                            {
                                this.savelabel1.Text = this.savelabel1.Text + "-" + this.problem_listview.Items[i].Text;
                            }
                        }
                        for (int j = 0; j < this.accessory_listview.Items.Count; j++)
                        {
                            if (this.accessory_listview.Items[j].CheckState == ToggleState.On)
                            {
                                this.savelabel2.Text = this.savelabel2.Text + "-" + this.accessory_listview.Items[j].Text;
                            }
                        }
                        for (int k = 0; k < this.service_listview.Items.Count; k++)
                        {
                            if (this.service_listview.Items[k].CheckState == ToggleState.On)
                            {
                                this.savelabel3.Text = this.savelabel3.Text + "-" + this.service_listview.Items[k].Text;
                            }
                        }
                        string str3 = this.savelabel1.Text + "-" + this.txt_OtherProblem.Text;
                        string str4 = this.savelabel2.Text + "-" + this.txt_OtherAccess.Text;
                        string str5 = this.savelabel3.Text + "-" + this.txt_OtherServices.Text;
                        if ((str3 == "-") & (str5 == "-"))
                        {
                            MessageBox.Show("حداقل یکی از قسمت های *ایراد دستگاه* یا *خدمات* باید دارای اطلاعات باشد ", "خطا", MessageBoxButtons.OK);
                            this.savelabel1.Text = "";
                            this.savelabel2.Text = "";
                            this.savelabel3.Text = "";
                        }
                        else
                        {
                            int num4 = 0;
                            try
                            {
                                num4 = System.Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Barcode= N'" + this.txt_Barcode.Text + "'"));
                                if (num4 > 0)
                                {
                                    MessageBox.Show("بارکد وارد شده تکراری است.لطفا اصلاح نمایید !!");
                                    return;
                                }
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message + "خطا در چک کردن بارکد تکراری");
                                return;
                            }
                            try
                            {
                                string text = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                                int num5 = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'"));
                                this.string_0 = this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + num5 + "'");
                                bool flag = false;
                                try
                                {
                                    flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM Customers where id= N'" + num5 + "'"));
                                }
                                catch
                                {
                                    flag = false;
                                }
                                if (flag && (MessageBox.Show("این مشتری در لیست سیاه قرار دارد.آیا مایل به ثبت این سفارش هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.No))
                                {
                                    MessageBox.Show("عملیات کنسل شد");
                                    base.Close();
                                    return;
                                }
                                if ((this.znoAhxipml.Text == "") | (this.znoAhxipml.Text == null))
                                {
                                    this.znoAhxipml.Text = "---------";
                                }
                                this.radDropDownList2.Text = this.radDropDownList2.Text.Remove(this.radDropDownList2.Text.IndexOf('-'));
                                string str7 = this.txt_Pish.Text.Replace(",", string.Empty).Trim();
                                string str8 = this.txt_total.Text.Replace(",", string.Empty).Trim();
                                string str9 = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                                int num6 = 0;
                                if (this.cmb_Rprman.Text != "")
                                {
                                    num6 = System.Convert.ToInt32(this.cmb_Rprman.Text.Remove(this.cmb_Rprman.Text.IndexOf('-')));
                                }
                                List<SqlParameter> list = new List<SqlParameter>();
                                SqlParameter parameter = new SqlParameter {
                                    ParameterName = "@ctmid",
                                    SqlDbType = SqlDbType.Int,
                                    Value = num5
                                };
                                SqlParameter parameter2 = new SqlParameter {
                                    ParameterName = "@ctmname",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.radDropDownList2.Text
                                };
                                SqlParameter parameter3 = new SqlParameter {
                                    ParameterName = "@regtime",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.txt_Time.Text
                                };
                                SqlParameter parameter4 = new SqlParameter {
                                    ParameterName = "@regdate",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.txt_Date.GetText("yyyy/MM/dd")
                                };
                                SqlParameter parameter5 = new SqlParameter {
                                    ParameterName = "@mobtype",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.radDropDownList1.Text
                                };
                                SqlParameter parameter6 = new SqlParameter {
                                    ParameterName = "@brdserial",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.txt_MobSrl.Text
                                };
                                SqlParameter parameter7 = new SqlParameter {
                                    ParameterName = "@accesory",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = str4
                                };
                                SqlParameter parameter8 = new SqlParameter {
                                    ParameterName = "@problems",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = str3
                                };
                                SqlParameter parameter9 = new SqlParameter {
                                    ParameterName = "@service",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = str5
                                };
                                SqlParameter parameter10 = new SqlParameter {
                                    ParameterName = "@bestankaramount",
                                    SqlDbType = SqlDbType.Float,
                                    Value = str7
                                };
                                SqlParameter parameter11 = new SqlParameter {
                                    ParameterName = "@settype",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.cmb_Model.Text
                                };
                                SqlParameter parameter12 = new SqlParameter {
                                    ParameterName = "@barcode",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.txt_Barcode.Text
                                };
                                SqlParameter parameter13 = new SqlParameter {
                                    ParameterName = "@servicecost",
                                    SqlDbType = SqlDbType.Float,
                                    Value = str9
                                };
                                SqlParameter parameter14 = new SqlParameter {
                                    ParameterName = "@totalcost",
                                    SqlDbType = SqlDbType.Float,
                                    Value = str8
                                };
                                SqlParameter parameter15 = new SqlParameter {
                                    ParameterName = "@richtect1",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = text
                                };
                                SqlParameter parameter16 = new SqlParameter {
                                    ParameterName = "@repaired",
                                    SqlDbType = SqlDbType.Bit,
                                    Value = false
                                };
                                SqlParameter parameter17 = new SqlParameter {
                                    ParameterName = "@deliverd",
                                    SqlDbType = SqlDbType.Bit,
                                    Value = false
                                };
                                SqlParameter parameter18 = new SqlParameter {
                                    ParameterName = "@nashod",
                                    SqlDbType = SqlDbType.Bit,
                                    Value = false
                                };
                                SqlParameter parameter19 = new SqlParameter {
                                    ParameterName = "@orderback",
                                    SqlDbType = SqlDbType.Bit,
                                    Value = false
                                };
                                SqlParameter parameter20 = new SqlParameter {
                                    ParameterName = "@txt123",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.datatime_guarantee.GetText("yyyy/MM/dd")
                                };
                                SqlParameter parameter21 = new SqlParameter {
                                    ParameterName = "@txtramz",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.txt_ramz.Text
                                };
                                SqlParameter parameter22 = new SqlParameter {
                                    ParameterName = "@gaurantee",
                                    SqlDbType = SqlDbType.NVarChar,
                                    Value = this.znoAhxipml.Text
                                };
                                SqlParameter parameter23 = new SqlParameter {
                                    ParameterName = "@chk_11",
                                    SqlDbType = SqlDbType.Bit,
                                    Value = this.chkbox_elamhazineh.Checked
                                };
                                SqlParameter parameter24 = new SqlParameter {
                                    ParameterName = "@rprid",
                                    SqlDbType = SqlDbType.Int,
                                    Value = num6
                                };
                                list.AddRange(new SqlParameter[] { 
                                    parameter, parameter2, parameter3, parameter4, parameter5, parameter6, parameter7, parameter8, parameter9, parameter10, parameter11, parameter12, parameter13, parameter14, parameter15, parameter16,
                                    parameter17, parameter18, parameter19, parameter20, parameter21, parameter22, parameter23, parameter24
                                });
                                Class13.Class14 class2 = new Class13.Class14();
                                int num7 = this.class2_0.method_0("insert into Orders  \r\n                                            (Ctm_ID,Ctm_FullName,Reg_Time,Reg_Date,Mob_Type,Brd_Serial,Accessories,Problems,Services,bestankaramount,\r\n                                             settype,Barcode,Servicecost,TotalCost,Richtext1,Repaired,Delivered,Nashod,Orderback,txt_123,txt_ramz,guarantycom,chk_11 ,Repairman_ID) \r\n                                            VALUES (@ctmid, @ctmname, @regtime, @regdate, @mobtype, @brdserial, @accesory, @problems, @service, @bestankaramount,\r\n                                                    @settype, @barcode, @servicecost, @totalcost, @richtect1, @repaired, @deliverd, @nashod, @orderback, @txt123, @txtramz, @gaurantee, @chk_11, @rprid)", list);
                                if (this.txt_Barcode.Text == "")
                                {
                                    try
                                    {
                                        this.int_0 = num7 + 0x1e078;
                                    }
                                    catch
                                    {
                                    }
                                    if (this.int_0 == 0)
                                    {
                                        this.int_0 = 0x1e078;
                                    }
                                    this.txt_Barcode.Text = this.int_0.ToString();
                                    if (num4 > 0)
                                    {
                                        this.txt_Barcode.Text = this.int_0.ToString() + "101010";
                                    }
                                }
                                try
                                {
                                    class2.method_0(string.Concat(new object[] { "update Orders set Barcode= '", this.txt_Barcode.Text, "'  WHERE ID=", num7 }));
                                }
                                catch
                                {
                                }
                                int num8 = int.Parse(this.class2_0.method_5("SELECT id FROM Settype where Setname= N'" + this.cmb_Model.Text + "'"));
                                this.string_1 = num7.ToString();
                                PersianCalendar calendar = new PersianCalendar();
                                string str10 = "";
                                string str11 = "";
                                int num9 = calendar.GetMonth(DateTime.Now);
                                int num10 = calendar.GetDayOfMonth(DateTime.Now);
                                if (num9 < 10)
                                {
                                    str10 = "0";
                                }
                                if (num10 < 10)
                                {
                                    str11 = "0";
                                }
                                string str12 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str10, calendar.GetMonth(DateTime.Now), "/", str11, calendar.GetDayOfMonth(DateTime.Now) });
                                string str13 = DateTime.Now.ToString("T");
                                string str14 = "ثبت سفارش شماره " + this.string_1;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str12 + "', N'" + str13 + "', N'" + str14 + "' )");
                                for (int m = 0; m < this.service_listview.Items.Count; m++)
                                {
                                    if (this.service_listview.Items[m].CheckState == ToggleState.On)
                                    {
                                        string str15 = this.service_listview.Items[m].Text + num8;
                                        int num12 = int.Parse(this.class2_0.method_5("SELECT id FROM Serviceinfo where Otherservices + Settype = N'" + str15 + "'"));
                                        double num13 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Serviceinfo where id= N'" + num12 + "'"));
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into khadamat ( id_khadamat, id_order, quantity1, price, sumprice, Khadamatname) VALUES (", num12, ", '", this.string_1, "', '1', '", num13, "', '", num13, "', N'", this.service_listview.Items[m].Text, "' )" }));
                                    }
                                }
                                string str16 = "پیش پرداخت سفارش شماره " + this.string_1;
                                if (this.txt_Pish.Text != "0")
                                {
                                    try
                                    {
                                        string str17 = "1";
                                        double num14 = 0.0;
                                        double num15 = 0.0;
                                        int num16 = 0;
                                        int num17 = 0;
                                        do
                                        {
                                            num16++;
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
                                                SqlCommand command2 = new SqlCommand(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where Bestankar = ", 1, " and Vosool = ", 0, " " }), connection) {
                                                    Transaction = transaction
                                                };
                                                command2.ExecuteScalar().ToString();
                                                if (this.rdb_naghd.Checked)
                                                {
                                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + 1 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                    while (reader.Read())
                                                    {
                                                        num14 = System.Convert.ToDouble(reader["TMoney"]);
                                                    }
                                                    reader.Close();
                                                    num15 = num14 + System.Convert.ToDouble(str7);
                                                    command.CommandText = string.Concat(new object[] { 
                                                        "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID,Vosool,Bedehkar) VALUES (", num5, ", N'", this.radDropDownList2.Text, "', '", str7, "', '", 1, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', N'", str16, "', '", this.string_1, "', '", 0,
                                                        "', '", 0, "')"
                                                    });
                                                    command.Transaction = transaction;
                                                    command.ExecuteNonQuery();
                                                    double num18 = 0.0;
                                                    int num19 = 0;
                                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                                    while (reader.Read())
                                                    {
                                                        num19 = System.Convert.ToInt32(reader[0]);
                                                    }
                                                    reader.Close();
                                                    if (num19 > 0)
                                                    {
                                                        string str18 = "";
                                                        double num20 = 0.0;
                                                        try
                                                        {
                                                            reader = new SqlCommand("SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Tick1= " + 0 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                            while (reader.Read())
                                                            {
                                                                str18 = reader[0].ToString();
                                                            }
                                                            reader.Close();
                                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str18 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                            while (reader.Read())
                                                            {
                                                                num20 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                                            }
                                                            reader.Close();
                                                        }
                                                        catch
                                                        {
                                                            num20 = 0.0;
                                                        }
                                                        num18 = (System.Convert.ToDouble(str7) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num20);
                                                    }
                                                    command.CommandText = string.Concat(new object[] { 
                                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", num5, ", N'", this.radDropDownList2.Text, "', '", str7, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str17, "', N'", str16, "', N'", 0, "', N'', N'", 0,
                                                        "', N'", num18, "' )"
                                                    });
                                                    command.Transaction = transaction;
                                                    command.ExecuteNonQuery();
                                                    command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num15) + "'  WHERE ID= 1 ";
                                                    command.Transaction = transaction;
                                                    command.ExecuteNonQuery();
                                                    transaction.Commit();
                                                    num17 = 1;
                                                    connection.Close();
                                                }
                                                else
                                                {
                                                    reader = new SqlCommand("SELECT TMoney FROM Cash1 WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + this.string_12 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                    while (reader.Read())
                                                    {
                                                        num14 = System.Convert.ToDouble(reader["TMoney"]);
                                                    }
                                                    reader.Close();
                                                    num15 = num14 + System.Convert.ToDouble(str7);
                                                    command.CommandText = string.Concat(new object[] { 
                                                        "insert into Bedehkar_Bestankar (Ctm_ID,Ctm_Name,Amount,Bestankar,Date_1,ForB,Order_ID,Vosool,Bedehkar) VALUES (", num5, ", N'", this.radDropDownList2.Text, "', '", str7, "', '", 1, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', N'", str16, "', '", this.string_1, "', '", 0,
                                                        "', '", 0, "')"
                                                    });
                                                    command.Transaction = transaction;
                                                    command.ExecuteNonQuery();
                                                    double num21 = 0.0;
                                                    int num22 = 0;
                                                    reader = new SqlCommand("SELECT COUNT(*) FROM CashAccount ", connection) { Transaction = transaction }.ExecuteReader();
                                                    while (reader.Read())
                                                    {
                                                        num22 = System.Convert.ToInt32(reader[0]);
                                                    }
                                                    reader.Close();
                                                    if (num22 > 0)
                                                    {
                                                        string str19 = "";
                                                        double num23 = 0.0;
                                                        try
                                                        {
                                                            reader = new SqlCommand(string.Concat(new object[] { "SELECT MAX(ID) FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where Text1 LIKE N'", this.cmb_hesab.Text, "' And Tick1= ", 1, " " }), connection) { Transaction = transaction }.ExecuteReader();
                                                            while (reader.Read())
                                                            {
                                                                str19 = reader[0].ToString();
                                                            }
                                                            reader.Close();
                                                            reader = new SqlCommand("SELECT Mandeh_Final FROM CashAccount WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + str19 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                                            while (reader.Read())
                                                            {
                                                                num23 = System.Convert.ToDouble(reader["Mandeh_Final"]);
                                                            }
                                                            reader.Close();
                                                        }
                                                        catch
                                                        {
                                                            num23 = 0.0;
                                                        }
                                                        num21 = (System.Convert.ToDouble(str7) - System.Convert.ToDouble(0)) + System.Convert.ToDouble(num23);
                                                    }
                                                    command.CommandText = string.Concat(new object[] { 
                                                        "insert into CashAccount (Ctm_ID, Ctm_FullName, Amount, Date_1, Type, ForB, Tick1, Text1, Bestankar,Mandeh_Final) VALUES (", num5, ", N'", this.radDropDownList2.Text, "', '", str7, "', '", this.txt_Date.GetText("yyyy/MM/dd"), "', '", str17, "', N'", str16, "', N'", 1, "', N'", this.cmb_hesab.Text,
                                                        "', N'", 0, "', N'", num21, "' )"
                                                    });
                                                    command.Transaction = transaction;
                                                    command.ExecuteNonQuery();
                                                    command.CommandText = "update Cash1 set TMoney='" + System.Convert.ToString(num15) + "'  WHERE ID= " + this.string_12 + " ";
                                                    command.Transaction = transaction;
                                                    command.ExecuteNonQuery();
                                                    transaction.Commit();
                                                    num17 = 1;
                                                    connection.Close();
                                                }
                                            }
                                            catch (Exception exception2)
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
                                                if (num16 > 10)
                                                {
                                                    num17 = 1;
                                                    MessageBox.Show(exception2.Message + "به دلیل پردازش های فراوان وجه مورد نظر به صندوق افزوده نگردید.لطفا به صورت دستی وجه مورد نظر را به صندوق اضافه نمایید");
                                                }
                                            }
                                        }
                                        while (num17 == 0);
                                    }
                                    catch (Exception exception3)
                                    {
                                        MessageBox.Show(exception3.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                    }
                                }
                                try
                                {
                                    int num24 = int.Parse(this.class2_0.method_5("SELECT id FROM Settype where Setname=N'" + this.cmb_Model.Text + "'"));
                                    this.bindingSource_5.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '" + num24 + "' And Modelname LIKE '{0}'", this.radDropDownList1.Text);
                                    if (this.dgv_setmodel.RowCount <= 0)
                                    {
                                        this.class2_0.method_1(string.Concat(new object[] { "insert into Setmodel (Modelname,Groupid) VALUES ( N'", this.radDropDownList1.Text, "', '", num24, "')" }));
                                        this.setmodelTableAdapter_0.Fill(this.databaseDataSet_0.Setmodel);
                                        this.bindingSource_5.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '%" + num24.ToString() + "%' ", new object[0]);
                                        SqlCommand command11 = new SqlCommand("SELECT * FROM Setmodel where Groupid Like '" + num24 + "' ", this.sqlConnection_0) {
                                            Connection = this.sqlConnection_0
                                        };
                                        this.sqlConnection_0.Open();
                                        DataTable table = new DataTable();
                                        table.Load(command11.ExecuteReader());
                                        this.sqlConnection_0.Close();
                                        this.radDropDownList1.DataSource = null;
                                        this.radDropDownList1.DataSource = table;
                                        this.radDropDownList1.DisplayMember = "Modelname";
                                        this.radDropDownList1.ValueMember = "ID";
                                        this.radDropDownList1.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                                        this.bindingSource_1.Filter = string.Format("Settype LIKE '" + num24 + "' ", new object[0]);
                                        this.bindingSource_2.Filter = string.Format("Settype LIKE '" + num24 + "' ", new object[0]);
                                        this.bindingSource_0.Filter = string.Format("Settype LIKE '" + num24 + "' ", new object[0]);
                                        this.txt_hazineh.Text = "0";
                                        this.radDropDownList1.Text = null;
                                    }
                                }
                                catch (Exception exception4)
                                {
                                    MessageBox.Show(exception4.Message);
                                }
                                this.string_4 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                                SqlConnection connection2 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand selectCommand = new SqlCommand {
                                    CommandText = "select * from Shop where ID = 1",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                DataTable dataTable = new DataTable();
                                connection2.Open();
                                adapter.Fill(dataTable);
                                connection2.Close();
                                SqlCommand command13 = new SqlCommand {
                                    CommandText = "select * from Customers where ID Like '" + num5 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter2 = new SqlDataAdapter(command13);
                                DataTable table3 = new DataTable();
                                connection2.Open();
                                adapter2.Fill(table3);
                                connection2.Close();
                                SqlCommand command14 = new SqlCommand {
                                    CommandText = "select * from Orders where ID Like '" + this.string_1 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter3 = new SqlDataAdapter(command14);
                                DataTable table4 = new DataTable();
                                connection2.Open();
                                adapter3.Fill(table4);
                                connection2.Close();
                                SqlCommand command15 = new SqlCommand {
                                    CommandText = "select * from ResidText where ID = 1 ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter4 = new SqlDataAdapter(command15);
                                DataTable table5 = new DataTable();
                                connection2.Open();
                                adapter4.Fill(table5);
                                connection2.Close();
                                SqlCommand command16 = new SqlCommand {
                                    CommandText = "select * from Sowtitasviri where ID = '" + this.string_4 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter5 = new SqlDataAdapter(command16);
                                DataTable table6 = new DataTable();
                                connection2.Open();
                                adapter5.Fill(table6);
                                connection2.Close();
                                this.databaseDataSet_0.Shop.Clear();
                                this.databaseDataSet_0.Orders.Clear();
                                this.databaseDataSet_0.Customers.Clear();
                                this.databaseDataSet_0.ResidText.Clear();
                                this.databaseDataSet_0.Sowtitasviri.Clear();
                                adapter.Fill(this.databaseDataSet_0.Shop);
                                adapter2.Fill(this.databaseDataSet_0.Customers);
                                adapter3.Fill(this.databaseDataSet_0.Orders);
                                adapter4.Fill(this.databaseDataSet_0.ResidText);
                                adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                                string str20 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                                PrinterSettings printerSettings = new PrinterSettings {
                                    PrinterName = str20,
                                    Copies = System.Convert.ToInt16(this.txt_printcount.Text)
                                };
                                if (this.rdb_A6.Checked)
                                {
                                    this.stiReport_0.Dispose();
                                    this.stiReport_0.Load(Application.StartupPath + @"\ReportResidm.mrt");
                                    (this.stiReport_0.GetComponentByName("Text34") as StiText).Text = this.txt_ramz.Text;
                                    this.stiReport_0.RegData(this.databaseDataSet_0.Orders);
                                    if (this.chkbox_direct.Checked)
                                    {
                                        this.stiReport_0.Print(false, printerSettings);
                                    }
                                    else
                                    {
                                        this.stiReport_0.Show();
                                    }
                                }
                                if (this.rdb_A5.Checked)
                                {
                                    this.stiReport_1.Dispose();
                                    this.stiReport_1.Load(Application.StartupPath + @"\ReportResidbm.mrt");
                                    (this.stiReport_1.GetComponentByName("Text34") as StiText).Text = this.txt_ramz.Text;
                                    this.stiReport_1.RegData(this.databaseDataSet_0.Orders);
                                    if (this.chkbox_direct.Checked)
                                    {
                                        this.stiReport_1.Print(false, printerSettings);
                                    }
                                    else
                                    {
                                        this.stiReport_1.Show();
                                    }
                                }
                                if (this.rdb_A5Double.Checked)
                                {
                                    string str21 = this.cmb_Rprman.Text.Substring(this.cmb_Rprman.Text.IndexOf('-') + 1);
                                    this.stiReport_1.Dispose();
                                    this.stiReport_1.Load(Application.StartupPath + @"\ReportResidbm2.mrt");
                                    (this.stiReport_1.GetComponentByName("rpr_txtramz") as StiText).Text = this.txt_ramz.Text;
                                    (this.stiReport_1.GetComponentByName("Text34") as StiText).Text = this.txt_ramz.Text;
                                    (this.stiReport_1.GetComponentByName("txttec") as StiText).Text = str21;
                                    (this.stiReport_1.GetComponentByName("txttec1") as StiText).Text = str21;
                                    this.stiReport_1.RegData(this.databaseDataSet_0.Orders);
                                    if (this.chkbox_direct.Checked)
                                    {
                                        this.stiReport_1.Print(false, printerSettings);
                                    }
                                    else
                                    {
                                        this.stiReport_1.Show();
                                    }
                                }
                            }
                            catch (Exception exception5)
                            {
                                MessageBox.Show(exception5.Message + "خطای غیر منتظره-ثبت انجام نشد-مشتری باید از لیست انتخاب شود-اطلاعات مشتری جدید ابتدا باید از طریق ثبت مشتری جدید ذخیره گردد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                return;
                            }
                            this.string_2 = this.radDropDownList1.Text;
                            this.string_3 = this.cmb_Model.Text;
                            this.savelabel1.Text = "";
                            this.savelabel2.Text = "";
                            this.savelabel3.Text = "";
                            this.txt_total.Text = "0";
                            str3 = "";
                            str4 = "";
                            str5 = "";
                            this.radDropDownList2.Text = "";
                            this.txt_MobSrl.Text = "0";
                            this.radDropDownList1.Text = "";
                            this.txt_Barcode.Text = "";
                            this.problem_listview.CheckedItems.Clear();
                            this.accessory_listview.CheckedItems.Clear();
                            this.service_listview.CheckedItems.Clear();
                            this.dateTimeSelector1.Text = "";
                            this.txt_ramz.Text = "";
                            this.znoAhxipml.Text = "";
                            this.txt_OtherAccess.Text = "";
                            this.txt_OtherProblem.Text = "";
                            this.txt_OtherServices.Text = "";
                            this.txt_Pish.Text = "0";
                            PersianCalendar calendar2 = new PersianCalendar();
                            string str22 = "";
                            string str23 = "";
                            int month = calendar2.GetMonth(DateTime.Now);
                            int dayOfMonth = calendar2.GetDayOfMonth(DateTime.Now);
                            if (month < 10)
                            {
                                str22 = "0";
                            }
                            if (dayOfMonth < 10)
                            {
                                str23 = "0";
                            }
                            string str24 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str22, calendar2.GetMonth(DateTime.Now), "/", str23, calendar2.GetDayOfMonth(DateTime.Now) });
                            this.txt_Date.Text = str24;
                            this.txt_Time.Text = DateTime.Now.ToString("T");
                            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                            this.lbl_Maxorderid.Text = System.Convert.ToInt32(this.class2_0.method_5("SELECT MAX(id) FROM Orders")).ToString();
                            this.radDropDownList2.Text = "";
                            this.txt_printcount.Text = "1";
                            Class1.string_2 = "";
                            this.btn_newctm.Focus();
                            if (this.chkbox_direct.Checked)
                            {
                                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Directprint1", "1");
                            }
                            else
                            {
                                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Directprint1", "0");
                            }
                            if ((this.string_0.Length > 5) & (this.string_0.StartsWith("09") | this.string_0.StartsWith("9")))
                            {
                                this.backgroundWorker_0.RunWorkerAsync();
                            }
                        }
                    }
                }
                catch (Exception exception6)
                {
                    MessageBox.Show(exception6.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void chkbox_direct_CheckedChanged(object sender, EventArgs e)
        {
            if (this.chkbox_direct.Checked)
            {
                this.txt_printcount.Enabled = true;
            }
            else
            {
                this.txt_printcount.Text = "1";
                this.txt_printcount.Enabled = false;
            }
        }

        private void chkbox_elamhazineh_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void cmb_hesab_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.cmb_hesab.Text != "")
            {
                this.string_12 = this.class2_0.method_5("SELECT id FROM Cash1 where Text1=N'" + this.cmb_hesab.Text + "'").ToString();
            }
            this.cmb_hesab.Visible = false;
            this.btn_Sbt.Enabled = true;
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string str = this.class2_0.method_5("SELECT id FROM Settype where Setname=N'" + this.cmb_Model.Text + "'").ToString();
                SqlCommand command = new SqlCommand("SELECT * FROM Setmodel where Groupid Like '" + str + "' ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.radDropDownList1.DataSource = null;
                this.radDropDownList1.DataSource = table;
                this.radDropDownList1.DisplayMember = "Modelname";
                this.radDropDownList1.ValueMember = "ID";
                this.radDropDownList1.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.bindingSource_1.Filter = string.Format("Settype LIKE '" + str + "' ", new object[0]);
                this.bindingSource_2.Filter = string.Format("Settype LIKE '" + str + "' ", new object[0]);
                this.bindingSource_0.Filter = string.Format("Settype LIKE '" + str + "' ", new object[0]);
                this.txt_hazineh.Text = "0";
                this.radDropDownList1.Text = null;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره3218485");
            }
        }

        public static double ConvertDatetimeToUnixTimeStamp(DateTime date, [Optional, DefaultParameterValue(0)] int Time_Zone)
        {
            TimeSpan span = (TimeSpan) (date - dateTime_0);
            return (Math.Floor(span.TotalSeconds) - (Time_Zone * 0xe10));
        }

        private void datatime_guarantee_Click(object sender, EventArgs e)
        {
        }

        private void dateTimeSelector1_Click(object sender, EventArgs e)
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

        private void Frm_SbtSefaresh_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_SbtSefaresh_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SbtSefaresh_Load(object sender, EventArgs e)
        {
            this.setmodelTableAdapter_0.Fill(this.databaseDataSet_0.Setmodel);
            this.txt_Pish.MaxLength = 0x13;
            this.txt_total.MaxLength = 0x13;
            this.timer_0.Enabled = true;
            this.timer_0.Start();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox7_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox8_Enter(object sender, EventArgs e)
        {
        }

        private void groupBox9_Enter(object sender, EventArgs e)
        {
        }

        private void grpbox_Accessories_Enter(object sender, EventArgs e)
        {
        }

        private void grpbox_Problems_Enter(object sender, EventArgs e)
        {
        }

        private void grpbox_Services_Enter(object sender, EventArgs e)
        {
        }

        private void grpbox_Specification_Enter(object sender, EventArgs e)
        {
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SbtSefaresh));
            this.grpbox_Specification = new GroupBox();
            this.Add_Setting = new Button();
            this.radDropDownList1 = new RadDropDownList();
            this.label12 = new Label();
            this.txt_Barcode = new System.Windows.Forms.TextBox();
            this.cmb_Model = new ComboBox();
            this.label9 = new Label();
            this.label5 = new Label();
            this.label4 = new Label();
            this.txt_MobSrl = new System.Windows.Forms.TextBox();
            this.groupBox2 = new GroupBox();
            this.cmb_hesab = new ComboBox();
            this.rdb_PosBank = new RadioButton();
            this.rdb_naghd = new RadioButton();
            this.txt_Pish = new System.Windows.Forms.TextBox();
            this.label10 = new Label();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label2 = new Label();
            this.moJibhsLxe = new Label();
            this.txt_Time = new Label();
            this.grpbox_Services = new GroupBox();
            this.service_listview = new RadListView();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_OtherServices = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.grpbox_Problems = new GroupBox();
            this.problem_listview = new RadListView();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.txt_OtherProblem = new System.Windows.Forms.TextBox();
            this.label8 = new Label();
            this.grpbox_Accessories = new GroupBox();
            this.accessory_listview = new RadListView();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.txt_OtherAccess = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.savelabel1 = new Label();
            this.savelabel2 = new Label();
            this.savelabel3 = new Label();
            this.savelabel1_1 = new StiReportDataSource("savelabel1", this.savelabel1);
            this.savelabel2_1 = new StiReportDataSource("savelabel2", this.savelabel2);
            this.savelabel3_1 = new StiReportDataSource("savelabel3", this.savelabel3);
            this.savelabel2_2 = new StiReportDataSource("savelabel2", this.savelabel2);
            this.label11 = new Label();
            this.rdb_A6 = new RadioButton();
            this.rdb_A5 = new RadioButton();
            this.groupBox3 = new GroupBox();
            this.rdb_A5Double = new RadioButton();
            this.txt_printcount = new System.Windows.Forms.TextBox();
            this.label16 = new Label();
            this.chkbox_direct = new CheckBox();
            this.groupBox4 = new GroupBox();
            this.txt_hazineh = new System.Windows.Forms.TextBox();
            this.label13 = new Label();
            this.groupBox5 = new GroupBox();
            this.txt_total = new System.Windows.Forms.TextBox();
            this.label14 = new Label();
            this.lbl_Maxorderid = new Label();
            this.label15 = new Label();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox7 = new GroupBox();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.btn_newctm = new RadButton();
            this.stiReport_1 = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.rvysFbbqpr = new Label();
            this.backgroundWorker_0 = new BackgroundWorker();
            this.groupBox6 = new GroupBox();
            this.znoAhxipml = new RadDropDownList();
            this.label17 = new Label();
            this.datatime_guarantee = new DateTimeSelector();
            this.groupBox8 = new GroupBox();
            this.txt_ramz = new System.Windows.Forms.TextBox();
            this.radDropDownList2 = new RadDropDownList();
            this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.lbl_ctmid = new Label();
            this.label1 = new Label();
            this.groupBox9 = new GroupBox();
            this.chkbox_elamhazineh = new CheckBox();
            this.btn_Enseraf = new Button();
            this.btn_Sbt = new Button();
            this.dgv_setmodel = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.modelnameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.groupidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.XtcAqxmjy0 = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.bindingSource_5 = new BindingSource(this.icontainer_0);
            this.cmb_Rprman = new ComboBox();
            this.label18 = new Label();
            this.groupBox_0 = new GroupBox();
            this.bindingSource_4 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.ejrsNoIxMw = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.probleminfoTableAdapter_0 = new ProbleminfoTableAdapter();
            this.accessoryinfoTableAdapter_0 = new AccessoryinfoTableAdapter();
            this.serviceinfoTableAdapter_0 = new ServiceinfoTableAdapter();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.setmodelTableAdapter_0 = new SetmodelTableAdapter();
            this.grpbox_Specification.SuspendLayout();
            this.radDropDownList1.BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpbox_Services.SuspendLayout();
            this.service_listview.BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.grpbox_Problems.SuspendLayout();
            this.problem_listview.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.grpbox_Accessories.SuspendLayout();
            this.accessory_listview.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.btn_newctm.BeginInit();
            this.groupBox6.SuspendLayout();
            this.znoAhxipml.BeginInit();
            this.groupBox8.SuspendLayout();
            this.radDropDownList2.BeginInit();
            this.groupBox9.SuspendLayout();
            ((ISupportInitialize) this.dgv_setmodel).BeginInit();
            ((ISupportInitialize) this.bindingSource_5).BeginInit();
            this.groupBox_0.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_4).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            base.SuspendLayout();
            this.grpbox_Specification.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.grpbox_Specification.Controls.Add(this.Add_Setting);
            this.grpbox_Specification.Controls.Add(this.radDropDownList1);
            this.grpbox_Specification.Controls.Add(this.label12);
            this.grpbox_Specification.Controls.Add(this.txt_Barcode);
            this.grpbox_Specification.Controls.Add(this.cmb_Model);
            this.grpbox_Specification.Controls.Add(this.label9);
            this.grpbox_Specification.Controls.Add(this.label5);
            this.grpbox_Specification.Controls.Add(this.label4);
            this.grpbox_Specification.Controls.Add(this.txt_MobSrl);
            this.grpbox_Specification.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Specification.Location = new Point(5, 0x2d);
            this.grpbox_Specification.Name = "grpbox_Specification";
            this.grpbox_Specification.Size = new Size(0x372, 90);
            this.grpbox_Specification.TabIndex = 3;
            this.grpbox_Specification.TabStop = false;
            this.grpbox_Specification.Enter += new EventHandler(this.grpbox_Specification_Enter);
            this.Add_Setting.Cursor = Cursors.Hand;
            this.Add_Setting.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.Add_Setting.Location = new Point(7, 0x15);
            this.Add_Setting.Name = "Add_Setting";
            this.Add_Setting.Size = new Size(0x1b, 0x3e);
            this.Add_Setting.TabIndex = 0x37;
            this.Add_Setting.Text = "+";
            this.Add_Setting.UseVisualStyleBackColor = true;
            this.Add_Setting.Click += new EventHandler(this.Add_Setting_Click);
            this.radDropDownList1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.radDropDownList1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.radDropDownList1.AutoSize = false;
            this.radDropDownList1.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.radDropDownList1.Location = new Point(0x29, 0x15);
            this.radDropDownList1.Name = "radDropDownList1";
            this.radDropDownList1.RightToLeft = RightToLeft.No;
            this.radDropDownList1.Size = new Size(0x128, 0x1d);
            this.radDropDownList1.TabIndex = 5;
            this.radDropDownList1.SelectedIndexChanged += new PositionChangedEventHandler(this.radDropDownList1_SelectedIndexChanged);
            this.radDropDownList1.Enter += new EventHandler(this.radDropDownList1_Enter);
            this.radDropDownList1.Leave += new EventHandler(this.radDropDownList1_Leave);
            this.label12.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x2f3, 60);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x25, 0x15);
            this.label12.TabIndex = 7;
            this.label12.Text = "بارکد:";
            this.label12.Click += new EventHandler(this.label12_Click);
            this.txt_Barcode.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Barcode.BackColor = Color.LightYellow;
            this.txt_Barcode.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Barcode.Location = new Point(0x1cd, 0x3b);
            this.txt_Barcode.Name = "txt_Barcode";
            this.txt_Barcode.RightToLeft = RightToLeft.No;
            this.txt_Barcode.Size = new Size(0x123, 0x1a);
            this.txt_Barcode.TabIndex = 6;
            this.txt_Barcode.TextAlign = HorizontalAlignment.Center;
            this.txt_Barcode.TextChanged += new EventHandler(this.txt_Barcode_TextChanged);
            this.txt_Barcode.Enter += new EventHandler(this.txt_Barcode_Enter);
            this.txt_Barcode.MouseEnter += new EventHandler(this.txt_Barcode_MouseEnter);
            this.cmb_Model.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x1cd, 0x15);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0x123, 0x1d);
            this.cmb_Model.TabIndex = 4;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x2f3, 0x19);
            this.label9.Name = "label9";
            this.label9.Size = new Size(110, 0x15);
            this.label9.TabIndex = 6;
            this.label9.Text = "*انتخاب نوع دستگاه:";
            this.label9.Click += new EventHandler(this.label9_Click);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(340, 0x3a);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x58, 0x15);
            this.label5.TabIndex = 5;
            this.label5.Text = "*سریال دستگاه:";
            this.label5.Click += new EventHandler(this.label5_Click);
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(340, 0x18);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x67, 0x15);
            this.label4.TabIndex = 4;
            this.label4.Text = "*نام و مدل دستگاه:";
            this.label4.Click += new EventHandler(this.label4_Click);
            this.txt_MobSrl.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.txt_MobSrl.BackColor = Color.LightYellow;
            this.txt_MobSrl.Font = new Font("Arial", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_MobSrl.Location = new Point(0x29, 0x39);
            this.txt_MobSrl.Name = "txt_MobSrl";
            this.txt_MobSrl.RightToLeft = RightToLeft.No;
            this.txt_MobSrl.Size = new Size(0x128, 0x1a);
            this.txt_MobSrl.TabIndex = 7;
            this.txt_MobSrl.Text = "0";
            this.txt_MobSrl.TextAlign = HorizontalAlignment.Center;
            this.txt_MobSrl.MouseClick += new MouseEventHandler(this.txt_MobSrl_MouseClick);
            this.txt_MobSrl.TextChanged += new EventHandler(this.txt_MobSrl_TextChanged);
            this.txt_MobSrl.Enter += new EventHandler(this.txt_MobSrl_Enter);
            this.txt_MobSrl.Leave += new EventHandler(this.txt_MobSrl_Leave);
            this.groupBox2.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.cmb_hesab);
            this.groupBox2.Controls.Add(this.rdb_PosBank);
            this.groupBox2.Controls.Add(this.rdb_naghd);
            this.groupBox2.Controls.Add(this.txt_Pish);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.ForeColor = Color.Purple;
            this.groupBox2.Location = new Point(5, 0x21d);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x143, 0x3e);
            this.groupBox2.TabIndex = 0x1a;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "پیش پرداخت مشتری:";
            this.groupBox2.Enter += new EventHandler(this.groupBox2_Enter);
            this.cmb_hesab.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(4, 0x1f);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0x9b, 0x1a);
            this.cmb_hesab.TabIndex = 0x34;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.cmb_hesab_SelectedIndexChanged);
            this.rdb_PosBank.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.rdb_PosBank.AutoSize = true;
            this.rdb_PosBank.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_PosBank.Location = new Point(3, 0x27);
            this.rdb_PosBank.Name = "rdb_PosBank";
            this.rdb_PosBank.Size = new Size(0x6d, 0x12);
            this.rdb_PosBank.TabIndex = 0x24;
            this.rdb_PosBank.Text = "بانک(کارت خوان)";
            this.rdb_PosBank.UseVisualStyleBackColor = true;
            this.rdb_PosBank.CheckedChanged += new EventHandler(this.rdb_PosBank_CheckedChanged);
            this.rdb_naghd.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.rdb_naghd.AutoSize = true;
            this.rdb_naghd.Checked = true;
            this.rdb_naghd.Font = new Font("Tahoma", 8.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_naghd.Location = new Point(0x3d, 15);
            this.rdb_naghd.Name = "rdb_naghd";
            this.rdb_naghd.Size = new Size(0x33, 0x12);
            this.rdb_naghd.TabIndex = 0x23;
            this.rdb_naghd.TabStop = true;
            this.rdb_naghd.Text = "نقدی";
            this.rdb_naghd.UseVisualStyleBackColor = true;
            this.rdb_naghd.CheckedChanged += new EventHandler(this.rdb_naghd_CheckedChanged);
            this.txt_Pish.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_Pish.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Pish.Location = new Point(0xa5, 0x19);
            this.txt_Pish.Name = "txt_Pish";
            this.txt_Pish.RightToLeft = RightToLeft.No;
            this.txt_Pish.Size = new Size(0x91, 30);
            this.txt_Pish.TabIndex = 0x1b;
            this.txt_Pish.Text = "0";
            this.txt_Pish.TextAlign = HorizontalAlignment.Center;
            this.txt_Pish.TextChanged += new EventHandler(this.txt_Pish_TextChanged);
            this.txt_Pish.Enter += new EventHandler(this.txt_Pish_Enter);
            this.txt_Pish.KeyPress += new KeyPressEventHandler(this.txt_Pish_KeyPress);
            this.label10.AutoSize = true;
            this.label10.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x81, 0x1b);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x22, 0x18);
            this.label10.TabIndex = 20;
            this.label10.Text = "ریال";
            this.label10.Click += new EventHandler(this.label10_Click);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.moJibhsLxe);
            this.groupBox1.Controls.Add(this.txt_Time);
            this.groupBox1.Location = new Point(5, -2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(390, 0x35);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new EventHandler(this.groupBox1_Enter);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0xbd, 15);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 0x37;
            this.txt_Date.TabStop = false;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Date.Click += new EventHandler(this.txt_Date_Click);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x13f, 0x13);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x3e, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "تاریخ ثبت:";
            this.label2.Click += new EventHandler(this.label2_Click);
            this.moJibhsLxe.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.moJibhsLxe.Location = new Point(0x74, 0x13);
            this.moJibhsLxe.Name = "label3";
            this.moJibhsLxe.Size = new Size(0x43, 0x15);
            this.moJibhsLxe.TabIndex = 4;
            this.moJibhsLxe.Text = "ساعت ثبت:";
            this.moJibhsLxe.Click += new EventHandler(this.moJibhsLxe_Click);
            this.txt_Time.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.Location = new Point(4, 0x13);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.Size = new Size(110, 0x15);
            this.txt_Time.TabIndex = 0x12;
            this.txt_Time.Text = "0";
            this.txt_Time.TextAlign = ContentAlignment.MiddleLeft;
            this.txt_Time.Click += new EventHandler(this.txt_Time_Click);
            this.grpbox_Services.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.grpbox_Services.Controls.Add(this.service_listview);
            this.grpbox_Services.Controls.Add(this.txt_OtherServices);
            this.grpbox_Services.Controls.Add(this.label6);
            this.grpbox_Services.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Services.ForeColor = Color.Blue;
            this.grpbox_Services.Location = new Point(0x14d, 0x176);
            this.grpbox_Services.Name = "grpbox_Services";
            this.grpbox_Services.Size = new Size(0x22a, 0xb0);
            this.grpbox_Services.TabIndex = 14;
            this.grpbox_Services.TabStop = false;
            this.grpbox_Services.Text = "خدمات";
            this.grpbox_Services.Enter += new EventHandler(this.grpbox_Services_Enter);
            this.service_listview.AllowColumnReorder = false;
            this.service_listview.AllowColumnResize = false;
            this.service_listview.AllowEdit = false;
            this.service_listview.AllowRemove = false;
            this.service_listview.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.service_listview.DataSource = this.bindingSource_2;
            this.service_listview.DisplayMember = "Otherservices";
            this.service_listview.Font = new Font("B Koodak", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.service_listview.ForeColor = Color.Black;
            this.service_listview.FullRowSelect = false;
            this.service_listview.ItemSize = new Size(250, 0x19);
            this.service_listview.ItemSpacing = 1;
            this.service_listview.Location = new Point(12, 0x15);
            this.service_listview.Name = "service_listview";
            this.service_listview.SelectLastAddedItem = false;
            this.service_listview.ShowCheckBoxes = true;
            this.service_listview.ShowColumnHeaders = false;
            this.service_listview.Size = new Size(530, 0x95);
            this.service_listview.TabIndex = 15;
            this.service_listview.ThemeName = "ControlDefault";
            this.service_listview.ValueMember = "Otherservices";
            this.service_listview.ViewType = ListViewType.IconsView;
            this.service_listview.SelectedItemChanged += new EventHandler(this.service_listview_SelectedItemChanged);
            this.service_listview.ItemMouseClick += new ListViewItemEventHandler(this.service_listview_ItemMouseClick);
            this.service_listview.ItemCheckedChanged += new ListViewItemEventHandler(this.service_listview_ItemCheckedChanged);
            this.service_listview.Leave += new EventHandler(this.accessory_listview_Leave);
            this.bindingSource_2.DataMember = "Serviceinfo";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.bindingSource_2.CurrentChanged += new EventHandler(this.bindingSource_2_CurrentChanged);
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_OtherServices.BackColor = SystemColors.Control;
            this.txt_OtherServices.Enabled = false;
            this.txt_OtherServices.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_OtherServices.Location = new Point(11, 140);
            this.txt_OtherServices.Name = "txt_OtherServices";
            this.txt_OtherServices.Size = new Size(0x1c1, 0x1c);
            this.txt_OtherServices.TabIndex = 0x10;
            this.txt_OtherServices.Visible = false;
            this.txt_OtherServices.TextChanged += new EventHandler(this.txt_OtherServices_TextChanged);
            this.txt_OtherServices.Enter += new EventHandler(this.txt_OtherAccess_Enter);
            this.label6.Enabled = false;
            this.label6.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label6.ForeColor = SystemColors.ControlText;
            this.label6.Location = new Point(0x1d0, 0x8f);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x47, 20);
            this.label6.TabIndex = 12;
            this.label6.Text = "سایر خدمات:";
            this.label6.Visible = false;
            this.label6.Click += new EventHandler(this.label6_Click);
            this.grpbox_Problems.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Problems.Controls.Add(this.problem_listview);
            this.grpbox_Problems.Controls.Add(this.txt_OtherProblem);
            this.grpbox_Problems.Controls.Add(this.label8);
            this.grpbox_Problems.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Problems.ForeColor = Color.Red;
            this.grpbox_Problems.Location = new Point(0x14d, 0x86);
            this.grpbox_Problems.Name = "grpbox_Problems";
            this.grpbox_Problems.Size = new Size(0x22a, 240);
            this.grpbox_Problems.TabIndex = 8;
            this.grpbox_Problems.TabStop = false;
            this.grpbox_Problems.Text = "ایراد دستگاه";
            this.grpbox_Problems.Enter += new EventHandler(this.grpbox_Problems_Enter);
            this.problem_listview.AllowColumnReorder = false;
            this.problem_listview.AllowColumnResize = false;
            this.problem_listview.AllowEdit = false;
            this.problem_listview.AllowRemove = false;
            this.problem_listview.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.problem_listview.BackColor = SystemColors.Control;
            this.problem_listview.DataSource = this.bindingSource_0;
            this.problem_listview.DisplayMember = "Problems";
            this.problem_listview.EnableSorting = true;
            this.problem_listview.Font = new Font("B Koodak", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.problem_listview.ForeColor = Color.Black;
            this.problem_listview.FullRowSelect = false;
            this.problem_listview.ItemSize = new Size(250, 0x19);
            this.problem_listview.ItemSpacing = 1;
            this.problem_listview.Location = new Point(11, 0x16);
            this.problem_listview.Name = "problem_listview";
            this.problem_listview.SelectLastAddedItem = false;
            this.problem_listview.ShowCheckBoxes = true;
            this.problem_listview.ShowColumnHeaders = false;
            this.problem_listview.Size = new Size(0x213, 0xb6);
            this.problem_listview.TabIndex = 9;
            this.problem_listview.ThemeName = "ControlDefault";
            this.problem_listview.ValueMember = "Problems";
            this.problem_listview.ViewType = ListViewType.IconsView;
            this.problem_listview.SelectedItemChanged += new EventHandler(this.problem_listview_SelectedItemChanged);
            this.problem_listview.ItemMouseClick += new ListViewItemEventHandler(this.problem_listview_ItemMouseClick);
            this.problem_listview.ItemMouseDoubleClick += new ListViewItemEventHandler(this.problem_listview_ItemMouseDoubleClick);
            this.problem_listview.Leave += new EventHandler(this.accessory_listview_Leave);
            this.bindingSource_0.DataMember = "Probleminfo";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.bindingSource_0.CurrentChanged += new EventHandler(this.bindingSource_0_CurrentChanged);
            this.txt_OtherProblem.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_OtherProblem.BackColor = SystemColors.Control;
            this.txt_OtherProblem.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_OtherProblem.Location = new Point(11, 0xd0);
            this.txt_OtherProblem.Name = "txt_OtherProblem";
            this.txt_OtherProblem.Size = new Size(440, 0x1c);
            this.txt_OtherProblem.TabIndex = 10;
            this.txt_OtherProblem.TextChanged += new EventHandler(this.txt_OtherProblem_TextChanged);
            this.txt_OtherProblem.Enter += new EventHandler(this.txt_OtherAccess_Enter);
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label8.ForeColor = SystemColors.ControlText;
            this.label8.Location = new Point(0x1c8, 0xd3);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x4e, 20);
            this.label8.TabIndex = 9;
            this.label8.Text = "سایر ایرادات:";
            this.label8.Click += new EventHandler(this.label8_Click);
            this.grpbox_Accessories.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Accessories.Controls.Add(this.accessory_listview);
            this.grpbox_Accessories.Controls.Add(this.txt_OtherAccess);
            this.grpbox_Accessories.Controls.Add(this.label7);
            this.grpbox_Accessories.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Accessories.ForeColor = Color.DarkGreen;
            this.grpbox_Accessories.Location = new Point(3, 0x86);
            this.grpbox_Accessories.Name = "grpbox_Accessories";
            this.grpbox_Accessories.Size = new Size(0x144, 240);
            this.grpbox_Accessories.TabIndex = 11;
            this.grpbox_Accessories.TabStop = false;
            this.grpbox_Accessories.Text = "متعلقات";
            this.grpbox_Accessories.Enter += new EventHandler(this.grpbox_Accessories_Enter);
            this.accessory_listview.AllowColumnReorder = false;
            this.accessory_listview.AllowColumnResize = false;
            this.accessory_listview.AllowEdit = false;
            this.accessory_listview.AllowRemove = false;
            this.accessory_listview.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.accessory_listview.DataSource = this.bindingSource_1;
            this.accessory_listview.DisplayMember = "Accessories";
            this.accessory_listview.Font = new Font("B Koodak", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.accessory_listview.ForeColor = Color.Black;
            this.accessory_listview.FullRowSelect = false;
            this.accessory_listview.ItemSize = new Size(0x90, 0x19);
            this.accessory_listview.ItemSpacing = 1;
            this.accessory_listview.Location = new Point(6, 0x16);
            this.accessory_listview.Name = "accessory_listview";
            this.accessory_listview.SelectLastAddedItem = false;
            this.accessory_listview.ShowCheckBoxes = true;
            this.accessory_listview.ShowColumnHeaders = false;
            this.accessory_listview.Size = new Size(0x134, 0xb6);
            this.accessory_listview.TabIndex = 12;
            this.accessory_listview.ThemeName = "ControlDefault";
            this.accessory_listview.ValueMember = "Accessories";
            this.accessory_listview.ViewType = ListViewType.IconsView;
            this.accessory_listview.SelectedItemChanged += new EventHandler(this.accessory_listview_SelectedItemChanged);
            this.accessory_listview.ItemMouseClick += new ListViewItemEventHandler(this.xAhiNeqJrN);
            this.accessory_listview.Leave += new EventHandler(this.accessory_listview_Leave);
            this.bindingSource_1.DataMember = "Accessoryinfo";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.bindingSource_1.CurrentChanged += new EventHandler(this.bindingSource_1_CurrentChanged);
            this.txt_OtherAccess.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_OtherAccess.BackColor = SystemColors.Control;
            this.txt_OtherAccess.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_OtherAccess.Location = new Point(6, 0xd0);
            this.txt_OtherAccess.Name = "txt_OtherAccess";
            this.txt_OtherAccess.Size = new Size(0xe0, 0x1c);
            this.txt_OtherAccess.TabIndex = 13;
            this.txt_OtherAccess.TextChanged += new EventHandler(this.txt_OtherAccess_TextChanged);
            this.txt_OtherAccess.Enter += new EventHandler(this.txt_OtherAccess_Enter);
            this.label7.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label7.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label7.ForeColor = SystemColors.ControlText;
            this.label7.Location = new Point(0xe9, 0xd4);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x4e, 20);
            this.label7.TabIndex = 10;
            this.label7.Text = "سایر متعلقات:";
            this.label7.Click += new EventHandler(this.label7_Click);
            this.savelabel1.AutoSize = true;
            this.savelabel1.Location = new Point(0xb6, 0x2e5);
            this.savelabel1.Name = "savelabel1";
            this.savelabel1.Size = new Size(0, 13);
            this.savelabel1.TabIndex = 3;
            this.savelabel1.Visible = false;
            this.savelabel1.Click += new EventHandler(this.savelabel1_Click);
            this.savelabel2.AutoSize = true;
            this.savelabel2.Location = new Point(0x165, 0x2e5);
            this.savelabel2.Name = "savelabel2";
            this.savelabel2.Size = new Size(0, 13);
            this.savelabel2.TabIndex = 4;
            this.savelabel2.Visible = false;
            this.savelabel2.Click += new EventHandler(this.savelabel2_Click);
            this.savelabel3.AutoSize = true;
            this.savelabel3.Location = new Point(0x214, 0x2e5);
            this.savelabel3.Name = "savelabel3";
            this.savelabel3.Size = new Size(0, 13);
            this.savelabel3.TabIndex = 5;
            this.savelabel3.Visible = false;
            this.savelabel3.Click += new EventHandler(this.savelabel3_Click);
            this.savelabel1_1.Item = this.savelabel1;
            this.savelabel1_1.Name = "savelabel1";
            this.savelabel2_1.Item = this.savelabel2;
            this.savelabel2_1.Name = "savelabel2";
            this.savelabel3_1.Item = this.savelabel3;
            this.savelabel3_1.Name = "savelabel3";
            this.savelabel2_2.Item = this.savelabel2;
            this.savelabel2_2.Name = "savelabel2";
            this.label11.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label11.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x10a, 0x10);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x54, 0x15);
            this.label11.TabIndex = 20;
            this.label11.Text = "سایز برگه رسید:";
            this.label11.Click += new EventHandler(this.label11_Click);
            this.rdb_A6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A6.AutoSize = true;
            this.rdb_A6.Checked = true;
            this.rdb_A6.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A6.Location = new Point(0xde, 15);
            this.rdb_A6.Name = "rdb_A6";
            this.rdb_A6.Size = new Size(0x26, 0x11);
            this.rdb_A6.TabIndex = 0x20;
            this.rdb_A6.TabStop = true;
            this.rdb_A6.Text = "A6";
            this.rdb_A6.UseVisualStyleBackColor = true;
            this.rdb_A6.CheckedChanged += new EventHandler(this.rdb_A6_CheckedChanged);
            this.rdb_A5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x70, 15);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(0x63, 0x11);
            this.rdb_A5.TabIndex = 0x21;
            this.rdb_A5.Text = "A5 تک نسخه‌ای";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.rdb_A5.CheckedChanged += new EventHandler(this.rdb_A5_CheckedChanged);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox3.Controls.Add(this.rdb_A5Double);
            this.groupBox3.Controls.Add(this.txt_printcount);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.chkbox_direct);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.rdb_A5);
            this.groupBox3.Controls.Add(this.rdb_A6);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(0x20d, 0x25c);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x16a, 0x3f);
            this.groupBox3.TabIndex = 30;
            this.groupBox3.TabStop = false;
            this.groupBox3.Enter += new EventHandler(this.groupBox3_Enter);
            this.rdb_A5Double.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A5Double.AutoSize = true;
            this.rdb_A5Double.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5Double.Location = new Point(6, 15);
            this.rdb_A5Double.Name = "rdb_A5Double";
            this.rdb_A5Double.Size = new Size(0x5f, 0x11);
            this.rdb_A5Double.TabIndex = 0x23;
            this.rdb_A5Double.Text = "A5 دو نسخه‌ای";
            this.rdb_A5Double.UseVisualStyleBackColor = true;
            this.rdb_A5Double.CheckedChanged += new EventHandler(this.rdb_A5Double_CheckedChanged);
            this.txt_printcount.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_printcount.Enabled = false;
            this.txt_printcount.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_printcount.Location = new Point(0x5f, 0x26);
            this.txt_printcount.Name = "txt_printcount";
            this.txt_printcount.RightToLeft = RightToLeft.No;
            this.txt_printcount.Size = new Size(0x27, 0x15);
            this.txt_printcount.TabIndex = 0x22;
            this.txt_printcount.Text = "1";
            this.txt_printcount.TextAlign = HorizontalAlignment.Center;
            this.txt_printcount.TextChanged += new EventHandler(this.txt_printcount_TextChanged);
            this.txt_printcount.KeyPress += new KeyPressEventHandler(this.txt_printcount_KeyPress);
            this.label16.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label16.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(0x7b, 0x29);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x2d, 0x12);
            this.label16.TabIndex = 0x1f;
            this.label16.Text = "تعداد:";
            this.label16.Click += new EventHandler(this.label16_Click);
            this.chkbox_direct.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.chkbox_direct.AutoSize = true;
            this.chkbox_direct.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_direct.Location = new Point(0xb1, 40);
            this.chkbox_direct.Name = "chkbox_direct";
            this.chkbox_direct.Size = new Size(0xae, 0x11);
            this.chkbox_direct.TabIndex = 0x1f;
            this.chkbox_direct.Text = "چاپ مستقیم(بدون پیش نمایش)";
            this.chkbox_direct.UseVisualStyleBackColor = true;
            this.chkbox_direct.CheckedChanged += new EventHandler(this.chkbox_direct_CheckedChanged);
            this.groupBox4.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.txt_hazineh);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.ForeColor = Color.Purple;
            this.groupBox4.Location = new Point(5, 480);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x142, 0x3e);
            this.groupBox4.TabIndex = 0x16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "جمع هزینه خدمات:";
            this.groupBox4.Enter += new EventHandler(this.groupBox4_Enter);
            this.txt_hazineh.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_hazineh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(0x76, 0x19);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.ReadOnly = true;
            this.txt_hazineh.Size = new Size(0xc2, 30);
            this.txt_hazineh.TabIndex = 0x17;
            this.txt_hazineh.TabStop = false;
            this.txt_hazineh.Text = "0";
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.label13.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label13.AutoSize = true;
            this.label13.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(80, 0x1b);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x22, 0x18);
            this.label13.TabIndex = 20;
            this.label13.Text = "ریال";
            this.label13.Click += new EventHandler(this.label13_Click);
            this.groupBox5.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox5.Controls.Add(this.txt_total);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.ForeColor = Color.Purple;
            this.groupBox5.Location = new Point(6, 0x25c);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x142, 0x3e);
            this.groupBox5.TabIndex = 0x1c;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "تعیین هزینه کل تعمیر:(هزینه تقریبی)";
            this.groupBox5.Enter += new EventHandler(this.groupBox5_Enter);
            this.txt_total.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_total.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_total.Location = new Point(0x72, 0x18);
            this.txt_total.Name = "txt_total";
            this.txt_total.RightToLeft = RightToLeft.No;
            this.txt_total.Size = new Size(0xc2, 30);
            this.txt_total.TabIndex = 0x1d;
            this.txt_total.Text = "0";
            this.txt_total.TextAlign = HorizontalAlignment.Center;
            this.txt_total.TextChanged += new EventHandler(this.txt_total_TextChanged);
            this.txt_total.KeyPress += new KeyPressEventHandler(this.txt_total_KeyPress);
            this.label14.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label14.AutoSize = true;
            this.label14.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x4a, 0x1a);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x22, 0x18);
            this.label14.TabIndex = 20;
            this.label14.Text = "ریال";
            this.label14.Click += new EventHandler(this.label14_Click);
            this.lbl_Maxorderid.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_Maxorderid.BackColor = SystemColors.Menu;
            this.lbl_Maxorderid.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Maxorderid.ForeColor = Color.DimGray;
            this.lbl_Maxorderid.Location = new Point(0x27f, 0x2a1);
            this.lbl_Maxorderid.Name = "lbl_Maxorderid";
            this.lbl_Maxorderid.Size = new Size(0x73, 0x15);
            this.lbl_Maxorderid.TabIndex = 0x1a;
            this.lbl_Maxorderid.Click += new EventHandler(this.lbl_Maxorderid_Click);
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label15.BackColor = SystemColors.Menu;
            this.label15.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label15.ForeColor = SystemColors.ControlDarkDark;
            this.label15.Location = new Point(0x2f5, 0x2a2);
            this.label15.Name = "label15";
            this.label15.Size = new Size(130, 0x15);
            this.label15.TabIndex = 0x19;
            this.label15.Text = "آخرین سفارش ثبت شده:";
            this.label15.Click += new EventHandler(this.label15_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "a10bb024846e4543a58d0d76b1d1e5db";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.groupBox7.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox7.Controls.Add(this.dateTimeSelector1);
            this.groupBox7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox7.ForeColor = Color.Purple;
            this.groupBox7.Location = new Point(5, 0x1b2);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0x143, 0x2f);
            this.groupBox7.TabIndex = 20;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "موعد تحویل:";
            this.groupBox7.Enter += new EventHandler(this.groupBox7_Enter);
            this.dateTimeSelector1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(4, 12);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            this.dateTimeSelector1.Size = new Size(0x84, 0x1d);
            this.dateTimeSelector1.TabIndex = 0x15;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.dateTimeSelector1.Click += new EventHandler(this.dateTimeSelector1_Click);
            this.btn_newctm.Cursor = Cursors.Hand;
            this.btn_newctm.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_newctm.Location = new Point(0x191, 12);
            this.btn_newctm.Name = "btn_newctm";
            this.btn_newctm.Size = new Size(0x6b, 0x1c);
            this.btn_newctm.TabIndex = 2;
            this.btn_newctm.Text = "ثبت مشتری جدید";
            this.btn_newctm.Click += new EventHandler(this.btn_newctm_Click);
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "aea7ea13fe9a41c68f38453bd54a9a93";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.rvysFbbqpr.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.rvysFbbqpr.BorderStyle = BorderStyle.FixedSingle;
            this.rvysFbbqpr.Cursor = Cursors.Hand;
            this.rvysFbbqpr.Enabled = false;
            this.rvysFbbqpr.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rvysFbbqpr.ForeColor = Color.Black;
            this.rvysFbbqpr.Location = new Point(0x20b, 10);
            this.rvysFbbqpr.Name = "txt_ctmname";
            this.rvysFbbqpr.Size = new Size(0x116, 0x20);
            this.rvysFbbqpr.TabIndex = 0x35;
            this.rvysFbbqpr.Text = "انتخاب مشتری(کلیک کنید)";
            this.rvysFbbqpr.TextAlign = ContentAlignment.MiddleCenter;
            this.rvysFbbqpr.Visible = false;
            this.rvysFbbqpr.Click += new EventHandler(this.rvysFbbqpr_Click);
            this.backgroundWorker_0.DoWork += new DoWorkEventHandler(this.backgroundWorker_0_DoWork);
            this.backgroundWorker_0.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker_0_RunWorkerCompleted);
            this.groupBox6.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox6.Controls.Add(this.znoAhxipml);
            this.groupBox6.Controls.Add(this.label17);
            this.groupBox6.Controls.Add(this.datatime_guarantee);
            this.groupBox6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox6.ForeColor = Color.Purple;
            this.groupBox6.Location = new Point(5, 0x176);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x143, 0x3a);
            this.groupBox6.TabIndex = 0x11;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "وضعیت گارانتی:";
            this.groupBox6.Enter += new EventHandler(this.groupBox6_Enter);
            this.znoAhxipml.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.znoAhxipml.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.znoAhxipml.AutoSize = false;
            this.znoAhxipml.BackColor = SystemColors.Control;
            this.znoAhxipml.Font = new Font("B Yekan", 9f);
            this.znoAhxipml.ForeColor = Color.Black;
            this.znoAhxipml.Location = new Point(0xa6, 0x19);
            this.znoAhxipml.Name = "dropdown_guaranty";
            this.znoAhxipml.RightToLeft = RightToLeft.Yes;
            this.znoAhxipml.RootElement.Alignment = ContentAlignment.TopLeft;
            this.znoAhxipml.RootElement.AutoSize = false;
            this.znoAhxipml.RootElement.CanFocus = true;
            this.znoAhxipml.Size = new Size(0x97, 0x1d);
            this.znoAhxipml.TabIndex = 0x12;
            this.znoAhxipml.SelectedIndexChanged += new PositionChangedEventHandler(this.znoAhxipml_SelectedIndexChanged);
            this.znoAhxipml.VisualListItemFormatting += new VisualListItemFormattingEventHandler(this.znoAhxipml_VisualListItemFormatting);
            this.znoAhxipml.TextChanged += new EventHandler(this.znoAhxipml_TextChanged);
            this.znoAhxipml.Enter += new EventHandler(this.znoAhxipml_Enter);
            this.label17.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label17.Font = new Font("B Mitra", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0x6f, 30);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x36, 0x15);
            this.label17.TabIndex = 0x20;
            this.label17.Text = "تاریخ اتمام:";
            this.label17.Click += new EventHandler(this.label17_Click);
            this.datatime_guarantee.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.datatime_guarantee.Enabled = false;
            this.datatime_guarantee.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.datatime_guarantee.Location = new Point(4, 0x19);
            this.datatime_guarantee.Name = "datatime_guarantee";
            this.datatime_guarantee.RightToLeft = RightToLeft.No;
            this.datatime_guarantee.Size = new Size(0x6a, 0x1d);
            this.datatime_guarantee.TabIndex = 0x13;
            this.datatime_guarantee.UsePersianFormat = true;
            this.datatime_guarantee.Click += new EventHandler(this.datatime_guarantee_Click);
            this.groupBox8.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox8.Controls.Add(this.txt_ramz);
            this.groupBox8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox8.Location = new Point(0x14d, 0x225);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new Size(0x22a, 0x3b);
            this.groupBox8.TabIndex = 0x18;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "توضیحات متفرقه(رمز دستگاه و ...)";
            this.groupBox8.Enter += new EventHandler(this.groupBox8_Enter);
            this.txt_ramz.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_ramz.BackColor = SystemColors.Window;
            this.txt_ramz.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_ramz.Location = new Point(6, 0x17);
            this.txt_ramz.Name = "txt_ramz";
            this.txt_ramz.Size = new Size(0x219, 0x1c);
            this.txt_ramz.TabIndex = 0x19;
            this.txt_ramz.TextChanged += new EventHandler(this.txt_ramz_TextChanged);
            this.txt_ramz.Enter += new EventHandler(this.txt_ramz_Enter);
            this.radDropDownList2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.radDropDownList2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.radDropDownList2.AutoSize = false;
            this.radDropDownList2.BackColor = SystemColors.Control;
            this.radDropDownList2.Font = new Font("B Mitra", 11f, FontStyle.Bold);
            this.radDropDownList2.ForeColor = Color.Black;
            this.radDropDownList2.Location = new Point(0x202, 10);
            this.radDropDownList2.Name = "radDropDownList2";
            this.radDropDownList2.RightToLeft = RightToLeft.Yes;
            this.radDropDownList2.RootElement.Alignment = ContentAlignment.TopLeft;
            this.radDropDownList2.RootElement.AutoSize = false;
            this.radDropDownList2.RootElement.CanFocus = true;
            this.radDropDownList2.Size = new Size(0x123, 0x20);
            this.radDropDownList2.TabIndex = 1;
            this.radDropDownList2.SelectedIndexChanged += new PositionChangedEventHandler(this.radDropDownList2_SelectedIndexChanged);
            this.radDropDownList2.VisualListItemFormatting += new VisualListItemFormattingEventHandler(this.radDropDownList2_VisualListItemFormatting);
            this.radDropDownList2.Enter += new EventHandler(this.radDropDownList2_Enter);
            this.timer_0.Interval = 10;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.lbl_ctmid.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_ctmid.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_ctmid.Location = new Point(0x326, 0x1f);
            this.lbl_ctmid.Name = "lbl_ctmid";
            this.lbl_ctmid.Size = new Size(0x44, 0x15);
            this.lbl_ctmid.TabIndex = 0x38;
            this.lbl_ctmid.Text = "0";
            this.lbl_ctmid.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_ctmid.Click += new EventHandler(this.lbl_ctmid_Click);
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.ForeColor = Color.MediumBlue;
            this.label1.Location = new Point(0x327, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x3d, 0x18);
            this.label1.TabIndex = 0x39;
            this.label1.Text = "*مشتری:";
            this.label1.Click += new EventHandler(this.label1_Click);
            this.groupBox9.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox9.Controls.Add(this.chkbox_elamhazineh);
            this.groupBox9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox9.Location = new Point(0x14d, 0x25c);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new Size(0xba, 0x3f);
            this.groupBox9.TabIndex = 0x24;
            this.groupBox9.TabStop = false;
            this.groupBox9.Enter += new EventHandler(this.groupBox9_Enter);
            this.chkbox_elamhazineh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.chkbox_elamhazineh.AutoSize = true;
            this.chkbox_elamhazineh.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_elamhazineh.Location = new Point(0x26, 0x11);
            this.chkbox_elamhazineh.Name = "chkbox_elamhazineh";
            this.chkbox_elamhazineh.Size = new Size(0x8a, 0x11);
            this.chkbox_elamhazineh.TabIndex = 0x1f;
            this.chkbox_elamhazineh.Text = "اعلام هزینه قبل از تعمیر";
            this.chkbox_elamhazineh.UseVisualStyleBackColor = true;
            this.chkbox_elamhazineh.CheckedChanged += new EventHandler(this.chkbox_elamhazineh_CheckedChanged);
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.BackColor = Color.FromArgb(0xff, 190, 190);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_Enseraf.Location = new Point(0x158, 0x29d);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x63, 0x20);
            this.btn_Enseraf.TabIndex = 0x3b;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.UseVisualStyleBackColor = false;
            this.btn_Enseraf.Click += new EventHandler(this.YyonnJcyxm);
            this.btn_Sbt.Anchor = AnchorStyles.Bottom;
            this.btn_Sbt.BackColor = Color.FromArgb(120, 0xff, 200);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btn_Sbt.Location = new Point(0x1c1, 0x29d);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(100, 0x20);
            this.btn_Sbt.TabIndex = 0x3a;
            this.btn_Sbt.Text = "ثبت";
            this.btn_Sbt.UseVisualStyleBackColor = false;
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.dgv_setmodel.AllowUserToAddRows = false;
            this.dgv_setmodel.AllowUserToDeleteRows = false;
            this.dgv_setmodel.AutoGenerateColumns = false;
            this.dgv_setmodel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_setmodel.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.modelnameDataGridViewTextBoxColumn, this.groupidDataGridViewTextBoxColumn, this.XtcAqxmjy0, this.text2DataGridViewTextBoxColumn, this.richtext1DataGridViewTextBoxColumn, this.tick1DataGridViewCheckBoxColumn });
            this.dgv_setmodel.DataSource = this.bindingSource_5;
            this.dgv_setmodel.Location = new Point(5, 0x2ce);
            this.dgv_setmodel.Name = "dgv_setmodel";
            this.dgv_setmodel.ReadOnly = true;
            this.dgv_setmodel.Size = new Size(0x143, 0x1a);
            this.dgv_setmodel.TabIndex = 60;
            this.dgv_setmodel.Visible = false;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.modelnameDataGridViewTextBoxColumn.DataPropertyName = "Modelname";
            this.modelnameDataGridViewTextBoxColumn.HeaderText = "Modelname";
            this.modelnameDataGridViewTextBoxColumn.Name = "modelnameDataGridViewTextBoxColumn";
            this.modelnameDataGridViewTextBoxColumn.ReadOnly = true;
            this.groupidDataGridViewTextBoxColumn.DataPropertyName = "Groupid";
            this.groupidDataGridViewTextBoxColumn.HeaderText = "Groupid";
            this.groupidDataGridViewTextBoxColumn.Name = "groupidDataGridViewTextBoxColumn";
            this.groupidDataGridViewTextBoxColumn.ReadOnly = true;
            this.XtcAqxmjy0.DataPropertyName = "Text1";
            this.XtcAqxmjy0.HeaderText = "Text1";
            this.XtcAqxmjy0.Name = "text1DataGridViewTextBoxColumn";
            this.XtcAqxmjy0.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.Name = "tick1DataGridViewCheckBoxColumn";
            this.tick1DataGridViewCheckBoxColumn.ReadOnly = true;
            this.bindingSource_5.DataMember = "Setmodel";
            this.bindingSource_5.DataSource = this.databaseDataSet_0;
            this.cmb_Rprman.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(3, 12);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0x95, 0x1d);
            this.cmb_Rprman.TabIndex = 0x3d;
            this.label18.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label18.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(150, 0x10);
            this.label18.Name = "label18";
            this.label18.Size = new Size(60, 0x15);
            this.label18.TabIndex = 0x3e;
            this.label18.Text = " تعمیرکار:";
            this.groupBox_0.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox_0.Controls.Add(this.cmb_Rprman);
            this.groupBox_0.Controls.Add(this.label18);
            this.groupBox_0.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox_0.Location = new Point(6, 0x291);
            this.groupBox_0.Name = "groupBox10";
            this.groupBox_0.Size = new Size(0x142, 0x2c);
            this.groupBox_0.TabIndex = 0x3f;
            this.groupBox_0.TabStop = false;
            this.bindingSource_4.DataMember = "Orders";
            this.bindingSource_4.DataSource = this.databaseDataSet_0;
            this.bindingSource_4.CurrentChanged += new EventHandler(this.bindingSource_4_CurrentChanged);
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.ejrsNoIxMw.Item = this.databaseDataSet_0;
            this.ejrsNoIxMw.Name = "DatabaseDataSet";
            this.DatabaseDataSet_6.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_6.Name = "DatabaseDataSet";
            this.probleminfoTableAdapter_0.ClearBeforeFill = true;
            this.accessoryinfoTableAdapter_0.ClearBeforeFill = true;
            this.serviceinfoTableAdapter_0.ClearBeforeFill = true;
            this.bindingSource_3.DataMember = "Customers";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.bindingSource_3.CurrentChanged += new EventHandler(this.bindingSource_3_CurrentChanged);
            this.customersTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
            this.DatabaseDataSet_8.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_8.Name = "DatabaseDataSet";
            this.DatabaseDataSet_9.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_9.Name = "DatabaseDataSet";
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.DatabaseDataSet_12.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_12.Name = "DatabaseDataSet";
            this.DatabaseDataSet_13.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_13.Name = "DatabaseDataSet";
            this.setmodelTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x37d, 0x2bf);
            base.Controls.Add(this.dgv_setmodel);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.lbl_ctmid);
            base.Controls.Add(this.radDropDownList2);
            base.Controls.Add(this.groupBox8);
            base.Controls.Add(this.groupBox6);
            base.Controls.Add(this.rvysFbbqpr);
            base.Controls.Add(this.btn_newctm);
            base.Controls.Add(this.groupBox7);
            base.Controls.Add(this.lbl_Maxorderid);
            base.Controls.Add(this.label15);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.groupBox3);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.savelabel3);
            base.Controls.Add(this.grpbox_Services);
            base.Controls.Add(this.grpbox_Specification);
            base.Controls.Add(this.grpbox_Problems);
            base.Controls.Add(this.savelabel2);
            base.Controls.Add(this.savelabel1);
            base.Controls.Add(this.grpbox_Accessories);
            base.Controls.Add(this.groupBox9);
            base.Controls.Add(this.groupBox_0);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SbtSefaresh";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت سفارش جدید";
            base.FormClosing += new FormClosingEventHandler(this.Frm_SbtSefaresh_FormClosing);
            base.Load += new EventHandler(this.Frm_SbtSefaresh_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SbtSefaresh_KeyDown);
            this.grpbox_Specification.ResumeLayout(false);
            this.grpbox_Specification.PerformLayout();
            this.radDropDownList1.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpbox_Services.ResumeLayout(false);
            this.grpbox_Services.PerformLayout();
            this.service_listview.EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            this.databaseDataSet_0.EndInit();
            this.grpbox_Problems.ResumeLayout(false);
            this.grpbox_Problems.PerformLayout();
            this.problem_listview.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.grpbox_Accessories.ResumeLayout(false);
            this.grpbox_Accessories.PerformLayout();
            this.accessory_listview.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.btn_newctm.EndInit();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.znoAhxipml.EndInit();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.radDropDownList2.EndInit();
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            ((ISupportInitialize) this.dgv_setmodel).EndInit();
            ((ISupportInitialize) this.bindingSource_5).EndInit();
            this.groupBox_0.ResumeLayout(false);
            ((ISupportInitialize) this.bindingSource_4).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label10_Click(object sender, EventArgs e)
        {
        }

        private void label11_Click(object sender, EventArgs e)
        {
        }

        private void label12_Click(object sender, EventArgs e)
        {
        }

        private void label13_Click(object sender, EventArgs e)
        {
        }

        private void label14_Click(object sender, EventArgs e)
        {
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }

        private void label16_Click(object sender, EventArgs e)
        {
        }

        private void label17_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void label8_Click(object sender, EventArgs e)
        {
        }

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void lbl_ctmid_Click(object sender, EventArgs e)
        {
        }

        private void lbl_Maxorderid_Click(object sender, EventArgs e)
        {
        }

        private string method_0(string string_14)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_14);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        [CompilerGenerated]
        private void method_3()
        {
            try
            {
                if (this.bool_0)
                {
                    if (this.string_9 == "parsgreensms")
                    {
                        try
                        {
                            Dns.GetHostEntry("www.parsgreen.com");
                        }
                        catch
                        {
                            this.int_1 = 0x63;
                            this.string_6 = "99";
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
                            this.string_6 = "99";
                            this.int_1 = 0x63;
                            this.Refresh();
                        }
                    }
                    if (this.bool_1 & (this.int_1 != 0x63))
                    {
                        try
                        {
                            string text = this.string_10;
                            string[] senderNumbers = new string[] { this.string_7 };
                            string[] to = new string[] { this.string_0 };
                            text = text.Replace("{کد سفارش}", this.string_1).Replace("{نام تعمیرگاه}", this.string_11).Replace("{نام دستگاه}", this.string_2).Replace("{گروه دستگاه}", this.string_3);
                            string[] messageBodies = new string[] { text };
                            DateTime now = DateTime.Now;
                            string[] sendDate = new string[] { System.Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                            long[] numArray = new long[0];
                            if (this.string_9 == "parsgreensms")
                            {
                                int success = 0;
                                string[] retStr = null;
                                try
                                {
                                    this.int_1 = this.sendSMS_0.SendGroupSMS(this.string_8, this.string_7, to, text, false, string.Empty, ref success, ref retStr);
                                    this.Refresh();
                                }
                                catch
                                {
                                    this.int_1 = 0x62;
                                    this.Refresh();
                                }
                            }
                            else
                            {
                                try
                                {
                                    numArray = new v2().SendSMS(this.string_8, this.string_9, senderNumbers, to, messageBodies, sendDate, null, null);
                                    this.string_6 = numArray[0];
                                    this.Refresh();
                                }
                                catch
                                {
                                    this.string_6 = "98";
                                    this.Refresh();
                                }
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "\r\nخطا در ارسال پیامک-خطا در برقراری ارتباط با مرکز وب سرویس-اتصال اینترنت خود را چک کنید-برای ارسال مجدد پیامک به قسمت جستجوی سفارشات مراجعه کنید");
                        }
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطای غیرمنتظره00145474");
            }
        }

        private void moJibhsLxe_Click(object sender, EventArgs e)
        {
        }

        private void problem_listview_ItemMouseClick(object sender, ListViewItemEventArgs e)
        {
            this.problem_listview.Items[this.problem_listview.SelectedIndex].CheckState = (this.problem_listview.Items[this.problem_listview.SelectedIndex].CheckState == ToggleState.On) ? ToggleState.Off : ToggleState.On;
        }

        private void problem_listview_ItemMouseDoubleClick(object sender, ListViewItemEventArgs e)
        {
        }

        private void problem_listview_SelectedItemChanged(object sender, EventArgs e)
        {
        }

        private void radDropDownList1_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void radDropDownList1_Leave(object sender, EventArgs e)
        {
            this.radDropDownList1.Text = this.radDropDownList1.Text.Replace("'", string.Empty);
        }

        private void radDropDownList1_SelectedIndexChanged(object sender, PositionChangedEventArgs e)
        {
        }

        private void radDropDownList2_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.radDropDownList2_VisualListItemFormatting);
        }

        private void radDropDownList2_SelectedIndexChanged(object sender, PositionChangedEventArgs e)
        {
            if (this.int_2 == 1)
            {
                try
                {
                    this.lbl_ctmid.Text = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'")).ToString();
                }
                catch
                {
                    this.lbl_ctmid.Text = "-";
                }
            }
        }

        private void radDropDownList2_VisualListItemFormatting(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void rdb_A5_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdb_A5Double_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdb_A6_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdb_naghd_CheckedChanged(object sender, EventArgs e)
        {
        }

        private void rdb_PosBank_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_PosBank.Checked)
            {
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'99999'", this.cmb_hesab);
                this.cmb_hesab.Visible = true;
                this.btn_Sbt.Enabled = false;
            }
            else
            {
                this.cmb_hesab.Text = null;
                this.cmb_hesab.Visible = false;
                this.btn_Sbt.Enabled = true;
            }
        }

        private void rvysFbbqpr_Click(object sender, EventArgs e)
        {
            Class1.string_1 = "NO";
            new Frm_Selectctm().ShowDialog();
            if (Class1.string_2 != "")
            {
                this.rvysFbbqpr.Text = Class1.string_2;
            }
        }

        private void savelabel1_Click(object sender, EventArgs e)
        {
        }

        private void savelabel2_Click(object sender, EventArgs e)
        {
        }

        private void savelabel3_Click(object sender, EventArgs e)
        {
        }

        private void service_listview_ItemCheckedChanged(object sender, ListViewItemEventArgs e)
        {
            try
            {
                this.double_0 = 0.0;
                int num = int.Parse(this.class2_0.method_5("SELECT id FROM Settype where Setname= N'" + this.cmb_Model.Text + "'"));
                for (int i = 0; i < this.service_listview.Items.Count; i++)
                {
                    if (this.service_listview.Items[i].CheckState == ToggleState.On)
                    {
                        this.string_5 = this.service_listview.Items[i].Text;
                        string str = this.class2_0.method_5(string.Concat(new object[] { "SELECT Amount FROM Serviceinfo where Otherservices= N'", this.string_5, "'And Settype= N'", num, "' " }));
                        this.double_0 += System.Convert.ToDouble(str);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در برقراری ارتباط با بانک0234574");
            }
        }

        private void service_listview_ItemMouseClick(object sender, ListViewItemEventArgs e)
        {
            this.service_listview.Items[this.service_listview.SelectedIndex].CheckState = (this.service_listview.Items[this.service_listview.SelectedIndex].CheckState == ToggleState.On) ? ToggleState.Off : ToggleState.On;
        }

        private void service_listview_SelectedItemChanged(object sender, EventArgs e)
        {
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.Refresh();
            this.timer_0.Stop();
            this.timer_0.Enabled = false;
            try
            {
                this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                this.accessoryinfoTableAdapter_0.Fill(this.databaseDataSet_0.Accessoryinfo);
                this.probleminfoTableAdapter_0.Fill(this.databaseDataSet_0.Probleminfo);
                this.bindingSource_1.Filter = string.Format("Settype LIKE '9876554332' ", new object[0]);
                this.bindingSource_2.Filter = string.Format("Settype LIKE '9876554332' ", new object[0]);
                this.bindingSource_0.Filter = string.Format("Settype LIKE '9876554332' ", new object[0]);
                try
                {
                    this.class2_0.method_4("SELECT ID , FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_Rprman);
                    this.cmb_Rprman.Text = "";
                }
                catch
                {
                }
                string str2 = "";
                string str3 = "";
                try
                {
                    try
                    {
                        str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                        str3 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Setmodel").ToString();
                    }
                    catch
                    {
                    }
                    this.savelabel1.Text = "";
                    this.savelabel2.Text = "";
                    this.savelabel3.Text = "";
                    this.class2_0.method_3("SELECT Setname FROM settype", this.cmb_Model);
                    PersianCalendar calendar = new PersianCalendar();
                    string str4 = "";
                    string str5 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str4 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str5 = "0";
                    }
                    string str6 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str4, calendar.GetMonth(DateTime.Now), "/", str5, calendar.GetDayOfMonth(DateTime.Now) });
                    this.txt_Date.Text = str6;
                    this.txt_Time.Text = DateTime.Now.ToString("T");
                    switch (str2)
                    {
                        case "A5 تک نسخه‌ای":
                            this.rdb_A5.Checked = true;
                            break;

                        case "A6":
                            this.rdb_A6.Checked = true;
                            break;

                        case "A5 دو نسخه‌ای":
                            this.rdb_A5Double.Checked = true;
                            break;
                    }
                    this.string_1 = this.class2_0.method_5("SELECT MAX(id) FROM Orders");
                    this.lbl_Maxorderid.Text = this.string_1;
                    string str7 = "";
                    try
                    {
                        str7 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "directprint1").ToString();
                    }
                    catch
                    {
                    }
                    if (str7 == "1")
                    {
                        this.chkbox_direct.Checked = true;
                    }
                    else
                    {
                        this.chkbox_direct.Checked = false;
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                SqlCommand command = new SqlCommand("SELECT * FROM Television ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                table.Load(command.ExecuteReader());
                this.sqlConnection_0.Close();
                this.znoAhxipml.DataSource = null;
                this.znoAhxipml.DataSource = table;
                this.znoAhxipml.DisplayMember = "Namemodel";
                this.znoAhxipml.ValueMember = "ID";
                this.znoAhxipml.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.znoAhxipml.Text = null;
                this.radDropDownList1.Text = null;
                SqlCommand command2 = new SqlCommand("SELECT * FROM Customers ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table2 = new DataTable();
                DataTable table3 = new DataTable();
                table3.Columns.Add("ID", typeof(string));
                table3.Columns.Add("FName", typeof(string));
                table3.Columns.Add("LName", typeof(string));
                table3.Columns.Add("TPhone", typeof(string));
                table3.Columns.Add("FullName", typeof(string));
                table2.Load(command2.ExecuteReader());
                foreach (DataRow row in table2.Rows)
                {
                    DataRow row2 = table3.NewRow();
                    row2["ID"] = row["ID"].ToString();
                    row2["FName"] = row["FName"].ToString();
                    row2["LName"] = row["LName"].ToString();
                    row2["TPhone"] = row["TPhone"].ToString();
                    row2["FullName"] = row["FName"].ToString() + " " + row["LName"].ToString() + "-" + row["TPhone"].ToString();
                    table3.Rows.Add(row2);
                }
                this.sqlConnection_0.Close();
                this.radDropDownList2.DataSource = null;
                this.radDropDownList2.DataSource = table3;
                this.radDropDownList2.DisplayMember = "FullName";
                this.radDropDownList2.ValueMember = "ID";
                this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.cmb_Model.Text = str3;
                if (this.cmb_Model.SelectedIndex == -1)
                {
                    try
                    {
                        this.cmb_Model.SelectedIndex = 0;
                    }
                    catch
                    {
                    }
                }
                this.radDropDownList2.Focus();
                this.radDropDownList2.SelectAllText();
                this.Refresh();
            }
            catch (Exception exception2)
            {
                this.Refresh();
                this.timer_0.Stop();
                this.timer_0.Enabled = false;
                MessageBox.Show(exception2.Message + "خطا در آماده سازی فرم ثبت سفارش 1412 ");
            }
            this.int_2 = 1;
            try
            {
                try
                {
                    this.bool_0 = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                }
                catch
                {
                    this.bool_0 = false;
                }
                if (this.bool_0)
                {
                    this.string_11 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                    this.string_7 = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                    this.string_8 = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                    this.string_9 = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                    this.bool_1 = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick2 FROM ZTabel1 where ID = 1"));
                    this.string_10 = this.class2_0.method_5("SELECT Longtext1 FROM ZTabel1 where ID = 1");
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطا در ارتباط با ماژول ارسال پیامک");
            }
        }

        private void txt_Barcode_Enter(object sender, EventArgs e)
        {
            this.txt_Barcode.SelectAll();
        }

        private void txt_Barcode_MouseEnter(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.txt_Barcode, "در صورت وارد نکردن بارکد توسط شما، نرم افزار به صورت خودکار برای این سفارش بارکد اختصاصی تولید خواهد کرد");
        }

        private void txt_Barcode_TextChanged(object sender, EventArgs e)
        {
            this.bindingSource_4.Filter = string.Format("Barcode LIKE '" + this.txt_Barcode.Text + "'", new object[0]);
        }

        private void txt_Date_Click(object sender, EventArgs e)
        {
        }

        private void txt_hazineh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_hazineh_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_hazineh.Text.Contains("-") && (this.txt_hazineh.Text != string.Empty))
            {
                this.txt_hazineh.Text = string.Format("{0:N0}", double.Parse(this.txt_hazineh.Text.Replace(",", "")));
                this.txt_hazineh.Select(this.txt_hazineh.TextLength, 0);
            }
        }

        private void txt_MobSrl_Enter(object sender, EventArgs e)
        {
            this.txt_MobSrl.SelectAll();
        }

        private void txt_MobSrl_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!((((((this.txt_MobSrl.Text == "0") | (this.txt_MobSrl.Text == "00")) | (this.txt_MobSrl.Text == "000")) | (this.txt_MobSrl.Text == "0000")) | (this.txt_MobSrl.Text == "00000")) | (this.txt_MobSrl.Text == "000000")))
                {
                    if (this.txt_MobSrl.Text != "")
                    {
                        if (this.txt_MobSrl.Text != "0")
                        {
                            if (System.Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Brd_Serial= N'" + this.txt_MobSrl.Text + "'")) > 0)
                            {
                                this.txt_MobSrl.BackColor = Color.LightCoral;
                                this.string_13 = "1";
                            }
                            else
                            {
                                this.txt_MobSrl.BackColor = Color.LightYellow;
                                this.string_13 = "";
                            }
                        }
                        else
                        {
                            this.txt_MobSrl.BackColor = Color.LightYellow;
                            this.string_13 = "";
                        }
                    }
                    else
                    {
                        this.txt_MobSrl.BackColor = Color.LightYellow;
                        this.string_13 = "";
                    }
                }
            }
            catch
            {
            }
        }

        private void txt_MobSrl_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void txt_MobSrl_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_OtherAccess_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_OtherAccess_TextChanged(object sender, EventArgs e)
        {
            this.txt_OtherAccess.BackColor = Color.MintCream;
        }

        private void txt_OtherProblem_TextChanged(object sender, EventArgs e)
        {
            this.txt_OtherProblem.BackColor = Color.MintCream;
        }

        private void txt_OtherServices_TextChanged(object sender, EventArgs e)
        {
            this.txt_OtherServices.BackColor = Color.MintCream;
        }

        private void txt_Pish_Enter(object sender, EventArgs e)
        {
            this.txt_Pish.SelectAll();
        }

        private void txt_Pish_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Pish_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_Pish.Text.Contains("-") && (this.txt_Pish.Text != string.Empty))
            {
                this.txt_Pish.Text = string.Format("{0:N0}", double.Parse(this.txt_Pish.Text.Replace(",", "")));
                this.txt_Pish.Select(this.txt_Pish.TextLength, 0);
            }
        }

        private void txt_printcount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_printcount_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_ramz_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_ramz_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_Time_Click(object sender, EventArgs e)
        {
        }

        private void txt_total_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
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

        private void xAhiNeqJrN(object sender, ListViewItemEventArgs e)
        {
            this.accessory_listview.Items[this.accessory_listview.SelectedIndex].CheckState = (this.accessory_listview.Items[this.accessory_listview.SelectedIndex].CheckState == ToggleState.On) ? ToggleState.Off : ToggleState.On;
        }

        private void YyonnJcyxm(object sender, EventArgs e)
        {
            base.Close();
        }

        private void znoAhxipml_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.znoAhxipml.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.znoAhxipml_VisualListItemFormatting);
        }

        private void znoAhxipml_SelectedIndexChanged(object sender, PositionChangedEventArgs e)
        {
        }

        private void znoAhxipml_TextChanged(object sender, EventArgs e)
        {
            if (this.znoAhxipml.Text != "")
            {
                this.datatime_guarantee.Enabled = true;
            }
            else
            {
                this.datatime_guarantee.Value = null;
                this.datatime_guarantee.Enabled = false;
            }
        }

        private void znoAhxipml_VisualListItemFormatting(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        public string DataNewctm
        {
            get
            {
                return this.radDropDownList2.Text;
            }
            set
            {
                this.radDropDownList2.Text = value;
            }
        }
    }
}

