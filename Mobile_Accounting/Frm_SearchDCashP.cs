namespace Mobile_Accounting
{
    using Atf.UI;
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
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

    public class Frm_SearchDCashP : Form
    {
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Bestankar;
        private BindingSource bindingSource_0;
        private RadButton btn_mohasebe;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private CheckBox chkbox_justnaghdi;
        private CheckBoxX chkbox_pos;
        private Class2 class2_0;
        private ComboBox cmb_hesab;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_12;
        private StiReportDataSource DatabaseDataSet_13;
        private StiReportDataSource DatabaseDataSet_14;
        private StiReportDataSource DatabaseDataSet_15;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private DateTimeSelector date1_T;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DateTimeSelector date2_T;
        private DateTimeSelector datepos1;
        private DateTimeSelector datepos2;
        private DataGridView dgv_Ctm;
        private StiReport EbxoeabOdH;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private Label HjpoxjoalS;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private StiReport iqLoPhiteT;
        private StiReport kdXodMobNm;
        private Label label1;
        private Label label15;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lbl_Count;
        private GroupBox LpcoaUcoGY;
        private RadioButton qigomEqfHc;
        private RadButton radButton1;
        private RadioButton rdb_A4T;
        private RadioButton rdb_All;
        private RadioButton rdb_Dcash;
        private RadioButton rdb_DPcash;
        private RadioButton rdb_Payment;
        private RadioButton rdb_Receive;
        private RadioButton rdb_total;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private string string_0;
        private DataGridViewCheckBoxColumn Tick1;
        private System.Windows.Forms.TextBox txt_CtmID;
        private System.Windows.Forms.TextBox txt_CtmName;
        private System.Windows.Forms.TextBox txt_Date;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn ubwSiMowFU;
        private Label vmIonRdKoH;
        private RadioButton yPdobbvMyp;

        public Frm_SearchDCashP()
        {
            Class16.AhRyqQNzr6TmT();
            this.string_0 = "99999";
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchDCashP_MouseWheel);
        }

        private void btn_mohasebe_Click(object sender, EventArgs e)
        {
            if ((this.datepos1.Text == "") | (this.datepos2.Text == ""))
            {
                MessageBox.Show("لطفا تاریخ را وارد نمایید", "خطا", MessageBoxButtons.OK);
            }
            else if (this.qigomEqfHc.Checked & (this.cmb_hesab.Text == ""))
            {
                MessageBox.Show("لطفا حساب موردنظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand();
                    if (this.rdb_All.Checked)
                    {
                        selectCommand.CommandText = string.Concat(new object[] { 
                            "select * from CashAccount where Date_1 BETWEEN '", this.datepos1.GetText("yyyy/MM/dd"), "' And '", this.datepos2.GetText("yyyy/MM/dd"), "' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                        });
                    }
                    if (this.rdb_DPcash.Checked)
                    {
                        selectCommand.CommandText = string.Concat(new object[] { 
                            "select * from CashAccount where Date_1 BETWEEN '", this.datepos1.GetText("yyyy/MM/dd"), "' And '", this.datepos2.Text, "' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) And  Tick1 = 0   "
                        });
                    }
                    if (this.rdb_Dcash.Checked)
                    {
                        selectCommand.CommandText = string.Concat(new object[] { "select * from CashAccount where Date_1 BETWEEN '", this.datepos1.GetText("yyyy/MM/dd"), "' And '", this.datepos2.Text, "'  And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "'  ) And Tick1 = 0   " });
                    }
                    if (this.yPdobbvMyp.Checked)
                    {
                        selectCommand.CommandText = string.Concat(new object[] { "select * from CashAccount where Date_1 BETWEEN '", this.datepos1.GetText("yyyy/MM/dd"), "' And '", this.datepos2.Text, "'  And ( Type = '", 2, "' or Type = '", 4, "' Or Type = '", 13, "' or Type = '", 20, "') And Tick1 = 0   " });
                    }
                    if (this.qigomEqfHc.Checked)
                    {
                        selectCommand.CommandText = string.Concat(new object[] { 
                            "select * from CashAccount where Date_1 BETWEEN '", this.datepos1.GetText("yyyy/MM/dd"), "' And '", this.datepos2.GetText("yyyy/MM/dd"), "' And Text1 LIKE N'", this.cmb_hesab.Text, "' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3,
                            "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) And Tick1 = 1   "
                        });
                    }
                    selectCommand.CommandType = CommandType.Text;
                    selectCommand.Connection = connection;
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.databaseDataSet_0.CashAccount.Clear();
                    adapter.Fill(this.databaseDataSet_0.CashAccount);
                    this.kdXodMobNm.Dispose();
                    if (this.rdb_All.Checked)
                    {
                        this.kdXodMobNm.Load(Application.StartupPath + @"\DPAllReportA4.mrt");
                        (this.kdXodMobNm.GetComponentByName("Text13") as StiText).Text = "گزارش کل وجوه دریافتی/پرداختی در بازه زمانی  " + this.datepos1.GetText("yyyy/MM/dd") + "  تا  " + this.datepos2.GetText("yyyy/MM/dd");
                    }
                    if (this.rdb_DPcash.Checked)
                    {
                        this.kdXodMobNm.Load(Application.StartupPath + @"\DPAllReportA4.mrt");
                        (this.kdXodMobNm.GetComponentByName("Text13") as StiText).Text = "گزارش وجوه دریافتی/پرداختی صندوق در بازه زمانی  " + this.datepos1.GetText("yyyy/MM/dd") + "  تا  " + this.datepos2.GetText("yyyy/MM/dd");
                    }
                    if (this.rdb_Dcash.Checked)
                    {
                        this.kdXodMobNm.Load(Application.StartupPath + @"\DPAllReportA4.mrt");
                        (this.kdXodMobNm.GetComponentByName("Text13") as StiText).Text = "گزارش وجوه دریافتی در بازه زمانی  " + this.datepos1.GetText("yyyy/MM/dd") + "  تا  " + this.datepos2.GetText("yyyy/MM/dd");
                    }
                    if (this.yPdobbvMyp.Checked)
                    {
                        this.kdXodMobNm.Load(Application.StartupPath + @"\DPAllReportA4.mrt");
                        (this.kdXodMobNm.GetComponentByName("Text13") as StiText).Text = "گزارش وجوه پرداختی در بازه زمانی  " + this.datepos1.GetText("yyyy/MM/dd") + "  تا  " + this.datepos2.GetText("yyyy/MM/dd");
                    }
                    if (this.qigomEqfHc.Checked)
                    {
                        this.kdXodMobNm.Load(Application.StartupPath + @"\DPAllReportA4.mrt");
                        (this.kdXodMobNm.GetComponentByName("Text13") as StiText).Text = "گزارش کل وجوه دریافتی توسط دستگاه کارت خوان در بازه زمانی  " + this.datepos1.GetText("yyyy/MM/dd") + "  تا  " + this.datepos2.GetText("yyyy/MM/dd") + "  مربوط به حساب: " + this.cmb_hesab.Text;
                    }
                    this.kdXodMobNm.RegData(this.databaseDataSet_0.CashAccount);
                    this.kdXodMobNm.Show();
                    this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                    try
                    {
                        if (this.chkbox_pos.Checked)
                        {
                            if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            else
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                            this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                        }
                        else
                        {
                            if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            else
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                            this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("خطا در جستجو");
                    }
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void chkbox_pos_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_pos.Checked)
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                else
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
            }
            catch
            {
                MessageBox.Show("خطا در جستجو");
            }
        }

        private void cmb_hesab_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dgv_Ctm_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_Ctm_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 3) && (e.RowIndex != this.dgv_Ctm.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_Ctm_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Ctm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Ctm.Focus();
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

        private void Frm_SearchDCashP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchDCashP_Load(object sender, EventArgs e)
        {
            try
            {
                this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                this.class2_0.method_3("SELECT Text1 FROM Cash1 where Number1=N'" + this.string_0 + "'", this.cmb_hesab);
            }
            catch
            {
            }
            this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                            }), new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Payment.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Receive.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                            }), new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Payment.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) " }), new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Receive.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void Frm_SearchDCashP_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Ctm.Focus();
        }

        [DllImport("user32.dll")]
        private static extern bool HideCaret(IntPtr intptr_0);
        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchDCashP));
            this.dgv_Ctm = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Bestankar = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forBDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Tick1 = new DataGridViewCheckBoxColumn();
            this.Type = new DataGridViewTextBoxColumn();
            this.ubwSiMowFU = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.LpcoaUcoGY = new GroupBox();
            this.groupBox3 = new GroupBox();
            this.rdb_Receive = new RadioButton();
            this.chkbox_pos = new CheckBoxX();
            this.rdb_Payment = new RadioButton();
            this.rdb_All = new RadioButton();
            this.label2 = new Label();
            this.txt_Date = new System.Windows.Forms.TextBox();
            this.vmIonRdKoH = new Label();
            this.lbl_Count = new Label();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.label4 = new Label();
            this.label1 = new Label();
            this.groupBox2 = new GroupBox();
            this.chkbox_justnaghdi = new CheckBox();
            this.rdb_A4T = new RadioButton();
            this.radButton1 = new RadButton();
            this.date2_T = new DateTimeSelector();
            this.label7 = new Label();
            this.label5 = new Label();
            this.date1_T = new DateTimeSelector();
            this.groupBox4 = new GroupBox();
            this.yPdobbvMyp = new RadioButton();
            this.rdb_Dcash = new RadioButton();
            this.qigomEqfHc = new RadioButton();
            this.btn_mohasebe = new RadButton();
            this.rdb_DPcash = new RadioButton();
            this.rdb_total = new RadioButton();
            this.label6 = new Label();
            this.cmb_hesab = new ComboBox();
            this.datepos2 = new DateTimeSelector();
            this.HjpoxjoalS = new Label();
            this.datepos1 = new DateTimeSelector();
            this.label15 = new Label();
            this.stiReport_0 = new StiReport();
            this.EbxoeabOdH = new StiReport();
            this.kdXodMobNm = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_1 = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.iqLoPhiteT = new StiReport();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_14 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_15 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_2 = new StiReport();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.LpcoaUcoGY.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.radButton1.BeginInit();
            this.groupBox4.SuspendLayout();
            this.btn_mohasebe.BeginInit();
            base.SuspendLayout();
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmFullNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.Bestankar, this.date1DataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.Tick1, this.Type, this.ubwSiMowFU });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_0;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(7, 20);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style2;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(780, 0x110);
            this.dgv_Ctm.TabIndex = 7;
            this.dgv_Ctm.CellContentClick += new DataGridViewCellEventHandler(this.dgv_Ctm_CellContentClick);
            this.dgv_Ctm.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Ctm_CellFormatting);
            this.dgv_Ctm.MouseEnter += new EventHandler(this.dgv_Ctm_MouseEnter);
            this.dgv_Ctm.MouseUp += new MouseEventHandler(this.dgv_Ctm_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 60;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            style3.Format = "N0";
            style3.NullValue = null;
            this.amountDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.amountDataGridViewTextBoxColumn.HeaderText = "واریز(دریافتی)";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 110;
            this.Bestankar.DataPropertyName = "Bestankar";
            this.Bestankar.HeaderText = "برداشت(پرداختی)";
            this.Bestankar.Name = "Bestankar";
            this.Bestankar.ReadOnly = true;
            this.Bestankar.Width = 110;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn.Width = 0x55;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            this.forBDataGridViewTextBoxColumn.HeaderText = "بابت";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.Width = 500;
            this.Tick1.DataPropertyName = "Tick1";
            this.Tick1.HeaderText = "دستگاه کارت خوان";
            this.Tick1.Name = "Tick1";
            this.Tick1.ReadOnly = true;
            this.Tick1.Width = 150;
            this.Type.DataPropertyName = "Type";
            this.Type.HeaderText = "نوع";
            this.Type.Name = "Type";
            this.Type.ReadOnly = true;
            this.ubwSiMowFU.DataPropertyName = "Mandeh_Final";
            this.ubwSiMowFU.HeaderText = "مانده";
            this.ubwSiMowFU.Name = "Mandeh_Final";
            this.ubwSiMowFU.ReadOnly = true;
            this.ubwSiMowFU.Visible = false;
            this.bindingSource_0.DataMember = "CashAccount";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.LpcoaUcoGY.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.LpcoaUcoGY.Controls.Add(this.groupBox3);
            this.LpcoaUcoGY.Controls.Add(this.label2);
            this.LpcoaUcoGY.Controls.Add(this.txt_Date);
            this.LpcoaUcoGY.Controls.Add(this.vmIonRdKoH);
            this.LpcoaUcoGY.Controls.Add(this.lbl_Count);
            this.LpcoaUcoGY.Controls.Add(this.txt_CtmName);
            this.LpcoaUcoGY.Controls.Add(this.txt_CtmID);
            this.LpcoaUcoGY.Controls.Add(this.label4);
            this.LpcoaUcoGY.Controls.Add(this.label1);
            this.LpcoaUcoGY.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.LpcoaUcoGY.Location = new Point(5, 5);
            this.LpcoaUcoGY.Name = "groupBox1";
            this.LpcoaUcoGY.Size = new Size(0x319, 130);
            this.LpcoaUcoGY.TabIndex = 0;
            this.LpcoaUcoGY.TabStop = false;
            this.LpcoaUcoGY.Text = "جستجو";
            this.LpcoaUcoGY.Enter += new EventHandler(this.LpcoaUcoGY_Enter);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.rdb_Receive);
            this.groupBox3.Controls.Add(this.chkbox_pos);
            this.groupBox3.Controls.Add(this.rdb_Payment);
            this.groupBox3.Controls.Add(this.rdb_All);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(180, 14);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x13d, 0x71);
            this.groupBox3.TabIndex = 0x11;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "محدوده جستجو";
            this.rdb_Receive.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Receive.AutoSize = true;
            this.rdb_Receive.Location = new Point(0xdd, 0x22);
            this.rdb_Receive.Name = "rdb_Receive";
            this.rdb_Receive.Size = new Size(90, 0x19);
            this.rdb_Receive.TabIndex = 3;
            this.rdb_Receive.Text = "وجوه دریافتی";
            this.rdb_Receive.UseVisualStyleBackColor = true;
            this.rdb_Receive.CheckedChanged += new EventHandler(this.rdb_Receive_CheckedChanged);
            this.chkbox_pos.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chkbox_pos.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.chkbox_pos.BackgroundStyle.BorderBottomWidth = 1;
            this.chkbox_pos.BackgroundStyle.BorderColor = Color.Red;
            this.chkbox_pos.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.chkbox_pos.BackgroundStyle.BorderLeftWidth = 1;
            this.chkbox_pos.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.chkbox_pos.BackgroundStyle.BorderRightWidth = 1;
            this.chkbox_pos.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.chkbox_pos.BackgroundStyle.BorderTopWidth = 1;
            this.chkbox_pos.BackgroundStyle.CornerType = eCornerType.Square;
            this.chkbox_pos.Font = new Font("B Mitra", 9.8f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chkbox_pos.Location = new Point(30, 0x4f);
            this.chkbox_pos.Name = "chkbox_pos";
            this.chkbox_pos.Size = new Size(0x119, 0x1c);
            this.chkbox_pos.Style = eDotNetBarStyle.StyleManagerControlled;
            this.chkbox_pos.TabIndex = 0x10;
            this.chkbox_pos.Text = "فقط وجوه دریافتی با دستگاه کارت خوان نمایش داده شود";
            this.chkbox_pos.CheckedChanged += new EventHandler(this.chkbox_pos_CheckedChanged);
            this.rdb_Payment.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Payment.AutoSize = true;
            this.rdb_Payment.Location = new Point(0x6b, 0x22);
            this.rdb_Payment.Name = "rdb_Payment";
            this.rdb_Payment.Size = new Size(0x5c, 0x19);
            this.rdb_Payment.TabIndex = 4;
            this.rdb_Payment.TabStop = true;
            this.rdb_Payment.Text = "وجوه پرداختی";
            this.rdb_Payment.UseVisualStyleBackColor = true;
            this.rdb_Payment.CheckedChanged += new EventHandler(this.rdb_Payment_CheckedChanged);
            this.rdb_All.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_All.AutoSize = true;
            this.rdb_All.Checked = true;
            this.rdb_All.Location = new Point(30, 0x22);
            this.rdb_All.Name = "rdb_All";
            this.rdb_All.Size = new Size(0x2e, 0x19);
            this.rdb_All.TabIndex = 5;
            this.rdb_All.TabStop = true;
            this.rdb_All.Text = "همه";
            this.rdb_All.UseVisualStyleBackColor = true;
            this.rdb_All.CheckedChanged += new EventHandler(this.rdb_All_CheckedChanged);
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Location = new Point(0x72, 0x17);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x27, 0x15);
            this.label2.TabIndex = 0x10;
            this.label2.Text = "تاریخ:";
            this.label2.Visible = false;
            this.label2.Click += new EventHandler(this.label2_Click);
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Location = new Point(7, 20);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.ReadOnly = true;
            this.txt_Date.Size = new Size(0x65, 0x1c);
            this.txt_Date.TabIndex = 15;
            this.txt_Date.TabStop = false;
            this.txt_Date.TextAlign = HorizontalAlignment.Center;
            this.txt_Date.Visible = false;
            this.txt_Date.MouseClick += new MouseEventHandler(this.txt_Date_MouseClick);
            this.vmIonRdKoH.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.vmIonRdKoH.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.vmIonRdKoH.ForeColor = Color.Crimson;
            this.vmIonRdKoH.Location = new Point(0x17, 0x3f);
            this.vmIonRdKoH.Name = "lbl_Number";
            this.vmIonRdKoH.Size = new Size(0x59, 0x11);
            this.vmIonRdKoH.TabIndex = 9;
            this.vmIonRdKoH.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0x72, 0x40);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 8;
            this.lbl_Count.Text = "تعداد:";
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x203, 0x48);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0xb6, 0x1d);
            this.txt_CtmName.TabIndex = 2;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.txt_CtmID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(0x203, 0x24);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.Size = new Size(0xb6, 0x1d);
            this.txt_CtmID.TabIndex = 1;
            this.txt_CtmID.TextChanged += new EventHandler(this.txt_CtmID_TextChanged);
            this.txt_CtmID.KeyPress += new KeyPressEventHandler(this.txt_CtmID_KeyPress);
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Location = new Point(0x2bf, 0x27);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x3f, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "کد مشتری:";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Location = new Point(0x2bf, 0x4b);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x42, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام مشتری:";
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.chkbox_justnaghdi);
            this.groupBox2.Controls.Add(this.rdb_A4T);
            this.groupBox2.Controls.Add(this.dgv_Ctm);
            this.groupBox2.Controls.Add(this.radButton1);
            this.groupBox2.Controls.Add(this.date2_T);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.date1_T);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(5, 0x86);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x319, 0x12b);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.chkbox_justnaghdi.AutoSize = true;
            this.chkbox_justnaghdi.Enabled = false;
            this.chkbox_justnaghdi.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_justnaghdi.Location = new Point(0x1f3, 0x17b);
            this.chkbox_justnaghdi.Name = "chkbox_justnaghdi";
            this.chkbox_justnaghdi.Size = new Size(0xc3, 0x11);
            this.chkbox_justnaghdi.TabIndex = 60;
            this.chkbox_justnaghdi.Text = "فقط وجوه نقدی واریز شده به صندوق";
            this.chkbox_justnaghdi.UseVisualStyleBackColor = true;
            this.chkbox_justnaghdi.Visible = false;
            this.rdb_A4T.AutoSize = true;
            this.rdb_A4T.Checked = true;
            this.rdb_A4T.Enabled = false;
            this.rdb_A4T.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_A4T.ForeColor = Color.Black;
            this.rdb_A4T.Location = new Point(220, 0x158);
            this.rdb_A4T.Name = "rdb_A4T";
            this.rdb_A4T.Size = new Size(0x2d, 0x19);
            this.rdb_A4T.TabIndex = 0x36;
            this.rdb_A4T.TabStop = true;
            this.rdb_A4T.Text = "A4";
            this.rdb_A4T.UseVisualStyleBackColor = true;
            this.rdb_A4T.Visible = false;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Enabled = false;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(7, 0x155);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0xc5, 0x1f);
            this.radButton1.TabIndex = 0x3b;
            this.radButton1.Text = "مشاهده و چاپ گزارش";
            this.radButton1.Visible = false;
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.date2_T.Enabled = false;
            this.date2_T.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date2_T.Location = new Point(0x15d, 0x155);
            this.date2_T.Name = "date2_T";
            this.date2_T.RightToLeft = RightToLeft.No;
            this.date2_T.Size = new Size(0x90, 0x1d);
            this.date2_T.TabIndex = 0x3a;
            this.date2_T.UsePersianFormat = true;
            this.date2_T.Visible = false;
            this.label7.Enabled = false;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x2bf, 0x158);
            this.label7.Name = "label7";
            this.label7.Size = new Size(50, 0x15);
            this.label7.TabIndex = 0x37;
            this.label7.Text = "از تاریخ:";
            this.label5.Enabled = false;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x1ee, 0x158);
            this.label5.Name = "label5";
            this.label5.Size = new Size(50, 0x15);
            this.label5.TabIndex = 0x39;
            this.label5.Text = "تا تاریخ:";
            this.label5.Visible = false;
            this.date1_T.Enabled = false;
            this.date1_T.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date1_T.Location = new Point(550, 0x155);
            this.date1_T.Name = "date1_T";
            this.date1_T.RightToLeft = RightToLeft.No;
            this.date1_T.Size = new Size(0x90, 0x1d);
            this.date1_T.TabIndex = 0x38;
            this.date1_T.UsePersianFormat = true;
            this.date1_T.Visible = false;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.yPdobbvMyp);
            this.groupBox4.Controls.Add(this.rdb_Dcash);
            this.groupBox4.Controls.Add(this.qigomEqfHc);
            this.groupBox4.Controls.Add(this.btn_mohasebe);
            this.groupBox4.Controls.Add(this.rdb_DPcash);
            this.groupBox4.Controls.Add(this.rdb_total);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.cmb_hesab);
            this.groupBox4.Controls.Add(this.datepos2);
            this.groupBox4.Controls.Add(this.HjpoxjoalS);
            this.groupBox4.Controls.Add(this.datepos1);
            this.groupBox4.Controls.Add(this.label15);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(5, 0x1c3);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x319, 0xcb);
            this.groupBox4.TabIndex = 0x12;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "گزارش وجوه دریافتی/پرداختی در بازه زمانی دلخواه";
            this.yPdobbvMyp.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.yPdobbvMyp.AutoSize = true;
            this.yPdobbvMyp.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.yPdobbvMyp.ForeColor = Color.Black;
            this.yPdobbvMyp.Location = new Point(0x7e, 0x4e);
            this.yPdobbvMyp.Name = "rdb_Pcash";
            this.yPdobbvMyp.Size = new Size(0xb2, 0x19);
            this.yPdobbvMyp.TabIndex = 0x3a;
            this.yPdobbvMyp.Text = "وجوه پرداختی(صندوق فروشگاه)";
            this.yPdobbvMyp.UseVisualStyleBackColor = true;
            this.rdb_Dcash.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_Dcash.AutoSize = true;
            this.rdb_Dcash.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Dcash.ForeColor = Color.Black;
            this.rdb_Dcash.Location = new Point(0x15b, 0x4e);
            this.rdb_Dcash.Name = "rdb_Dcash";
            this.rdb_Dcash.Size = new Size(0xb0, 0x19);
            this.rdb_Dcash.TabIndex = 0x39;
            this.rdb_Dcash.Text = "وجوه دریافتی(صندوق فروشگاه)";
            this.rdb_Dcash.UseVisualStyleBackColor = true;
            this.qigomEqfHc.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.qigomEqfHc.AutoSize = true;
            this.qigomEqfHc.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.qigomEqfHc.ForeColor = Color.Black;
            this.qigomEqfHc.Location = new Point(0x171, 0x72);
            this.qigomEqfHc.Name = "rdb_pos";
            this.qigomEqfHc.Size = new Size(0x9a, 0x19);
            this.qigomEqfHc.TabIndex = 0x38;
            this.qigomEqfHc.Text = "وجوه دریافتی (کارت خوان)";
            this.qigomEqfHc.UseVisualStyleBackColor = true;
            this.qigomEqfHc.CheckedChanged += new EventHandler(this.qigomEqfHc_CheckedChanged);
            this.btn_mohasebe.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_mohasebe.Cursor = Cursors.Hand;
            this.btn_mohasebe.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_mohasebe.Location = new Point(0x123, 0xa4);
            this.btn_mohasebe.Name = "btn_mohasebe";
            this.btn_mohasebe.Size = new Size(0xcc, 0x1f);
            this.btn_mohasebe.TabIndex = 0x31;
            this.btn_mohasebe.Text = "مشاهده و چاپ گزارش(A4)";
            this.btn_mohasebe.Click += new EventHandler(this.btn_mohasebe_Click);
            this.rdb_DPcash.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_DPcash.AutoSize = true;
            this.rdb_DPcash.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_DPcash.ForeColor = Color.Black;
            this.rdb_DPcash.Location = new Point(0x235, 0x72);
            this.rdb_DPcash.Name = "rdb_DPcash";
            this.rdb_DPcash.Size = new Size(0xdd, 0x19);
            this.rdb_DPcash.TabIndex = 0x37;
            this.rdb_DPcash.Text = "وجوه دریافتی/پرداختی (صندوق فروشگاه)";
            this.rdb_DPcash.UseVisualStyleBackColor = true;
            this.rdb_total.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_total.AutoSize = true;
            this.rdb_total.Checked = true;
            this.rdb_total.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_total.ForeColor = Color.Black;
            this.rdb_total.Location = new Point(0x228, 0x4e);
            this.rdb_total.Name = "rdb_total";
            this.rdb_total.Size = new Size(0xea, 0x19);
            this.rdb_total.TabIndex = 0x36;
            this.rdb_total.TabStop = true;
            this.rdb_total.Text = "وجوه دریافتی/پرداختی(صندوق+کارت خوان)";
            this.rdb_total.UseVisualStyleBackColor = true;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x107, 220);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x4e, 0x15);
            this.label6.TabIndex = 0x35;
            this.label6.Text = "شماره حساب:";
            this.label6.Visible = false;
            this.cmb_hesab.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.cmb_hesab.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_hesab.Font = new Font("B Yekan", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_hesab.FormattingEnabled = true;
            this.cmb_hesab.Location = new Point(0x7e, 0x73);
            this.cmb_hesab.Name = "cmb_hesab";
            this.cmb_hesab.Size = new Size(0xcc, 0x1a);
            this.cmb_hesab.TabIndex = 0x34;
            this.cmb_hesab.Visible = false;
            this.cmb_hesab.SelectedIndexChanged += new EventHandler(this.cmb_hesab_SelectedIndexChanged);
            this.datepos2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.datepos2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.datepos2.Location = new Point(0x171, 0x21);
            this.datepos2.Name = "datepos2";
            this.datepos2.RightToLeft = RightToLeft.No;
            this.datepos2.Size = new Size(0x90, 0x1d);
            this.datepos2.TabIndex = 0x30;
            this.datepos2.UsePersianFormat = true;
            this.HjpoxjoalS.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.HjpoxjoalS.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.HjpoxjoalS.Location = new Point(0x203, 0x24);
            this.HjpoxjoalS.Name = "label3";
            this.HjpoxjoalS.Size = new Size(50, 0x15);
            this.HjpoxjoalS.TabIndex = 0x2f;
            this.HjpoxjoalS.Text = "تا تاریخ:";
            this.datepos1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.datepos1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.datepos1.Location = new Point(570, 0x21);
            this.datepos1.Name = "datepos1";
            this.datepos1.RightToLeft = RightToLeft.No;
            this.datepos1.Size = new Size(0x90, 0x1d);
            this.datepos1.TabIndex = 0x2e;
            this.datepos1.UsePersianFormat = true;
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x2cd, 0x24);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x2d;
            this.label15.Text = "از تاریخ:";
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "67f52b067cf84bcfbf3bd2f1b91a719c";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.EbxoeabOdH.EngineVersion = StiEngineVersion.EngineV2;
            this.EbxoeabOdH.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.EbxoeabOdH.ReportAlias = "Report";
            this.EbxoeabOdH.ReportGuid = "d8be679b8ae74825b620782a78fc24e8";
            this.EbxoeabOdH.ReportName = "Report";
            this.EbxoeabOdH.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.EbxoeabOdH.ReportUnit = StiReportUnitType.Centimeters;
            this.EbxoeabOdH.ScriptLanguage = StiReportLanguageType.CSharp;
            this.EbxoeabOdH.UseProgressInThread = false;
            this.kdXodMobNm.EngineVersion = StiEngineVersion.EngineV2;
            this.kdXodMobNm.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.kdXodMobNm.ReportAlias = "Report";
            this.kdXodMobNm.ReportDataSources.Add(this.DatabaseDataSet);
            this.kdXodMobNm.ReportGuid = "995f6ec7d79341a8b32ed1cfd486e5cf";
            this.kdXodMobNm.ReportName = "Report";
            this.kdXodMobNm.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.kdXodMobNm.ReportUnit = StiReportUnitType.Centimeters;
            this.kdXodMobNm.ScriptLanguage = StiReportLanguageType.CSharp;
            this.kdXodMobNm.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "0a9383ef545948538afc186c35136003";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.iqLoPhiteT.EngineVersion = StiEngineVersion.EngineV2;
            this.iqLoPhiteT.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.iqLoPhiteT.ReportAlias = "Report";
            this.iqLoPhiteT.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.iqLoPhiteT.ReportGuid = "d1a8d0a432d04fb6867d5e5ea0a11f82";
            this.iqLoPhiteT.ReportName = "Report";
            this.iqLoPhiteT.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.iqLoPhiteT.ReportUnit = StiReportUnitType.Centimeters;
            this.iqLoPhiteT.ScriptLanguage = StiReportLanguageType.CSharp;
            this.iqLoPhiteT.UseProgressInThread = false;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.DatabaseDataSet_5.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_5.Name = "DatabaseDataSet";
            this.DatabaseDataSet_6.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_6.Name = "DatabaseDataSet";
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_8.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_8.Name = "DatabaseDataSet";
            this.DatabaseDataSet_9.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_9.Name = "DatabaseDataSet";
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.DatabaseDataSet_12.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_12.Name = "DatabaseDataSet";
            this.DatabaseDataSet_13.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_13.Name = "DatabaseDataSet";
            this.DatabaseDataSet_14.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_14.Name = "DatabaseDataSet";
            this.DatabaseDataSet_15.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_15.Name = "DatabaseDataSet";
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_2.ReportGuid = "dc5145facd184ec09b159cea6e0d4c0f";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("backup4.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x323, 0x291);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.LpcoaUcoGY);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchDCashP";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی وجوه دریافتی/پرداختی";
            base.Load += new EventHandler(this.Frm_SearchDCashP_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchDCashP_KeyDown);
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.LpcoaUcoGY.ResumeLayout(false);
            this.LpcoaUcoGY.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.radButton1.EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.btn_mohasebe.EndInit();
            base.ResumeLayout(false);
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void LpcoaUcoGY_Enter(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            base.Close();
        }

        private void method_1(object sender, EventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        private void qigomEqfHc_CheckedChanged(object sender, EventArgs e)
        {
            if (this.qigomEqfHc.Checked)
            {
                this.label6.Visible = true;
                this.cmb_hesab.Visible = true;
            }
            else
            {
                this.label6.Visible = false;
                this.cmb_hesab.Visible = false;
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            if ((this.date1_T.Text == "") | (this.date2_T.Text == ""))
            {
                MessageBox.Show("لطفا تمامی اطلاعات خواسته شده در این قسمت را وارد نمایید", "خطا", MessageBoxButtons.OK);
            }
            else
            {
                try
                {
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand();
                    if (this.chkbox_justnaghdi.Checked)
                    {
                        selectCommand.CommandText = "select * from CashAccount where Date_1 BETWEEN '" + this.date1_T.Text + "' And '" + this.date2_T.Text + "' And Text1 LIKE N''  ";
                    }
                    else
                    {
                        selectCommand.CommandText = "select * from CashAccount where Date_1 BETWEEN '" + this.date1_T.Text + "' And '" + this.date2_T.Text + "'  ";
                    }
                    selectCommand.CommandType = CommandType.Text;
                    selectCommand.Connection = connection;
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.databaseDataSet_0.CashAccount.Clear();
                    adapter.Fill(this.databaseDataSet_0.CashAccount);
                    this.stiReport_0.Dispose();
                    this.stiReport_0.Load(Application.StartupPath + @"\DPReportA4.mrt");
                    (this.stiReport_0.GetComponentByName("posdate1") as StiText).Text = this.date1_T.Text;
                    (this.stiReport_0.GetComponentByName("posdate2") as StiText).Text = this.date2_T.Text;
                    this.stiReport_0.RegData(this.databaseDataSet_0.CashAccount);
                    this.stiReport_0.Show();
                    this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                    try
                    {
                        if (this.chkbox_pos.Checked)
                        {
                            if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            else
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                            this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                        }
                        else
                        {
                            if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            else
                            {
                                if (this.rdb_All.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                            "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                            "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                        }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Payment.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                                if (this.rdb_Receive.Checked)
                                {
                                    try
                                    {
                                        this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                                    }
                                    catch
                                    {
                                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                    }
                                }
                            }
                            this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                            this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("خطا در جستجو");
                    }
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void rdb_All_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_pos.Checked)
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                else
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
            }
            catch
            {
                MessageBox.Show("خطا در جستجو");
            }
        }

        private void rdb_Payment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_pos.Checked)
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                else
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
            }
            catch
            {
                MessageBox.Show("خطا در جستجو");
            }
        }

        private void rdb_Receive_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_pos.Checked)
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                else
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
            }
            catch
            {
                MessageBox.Show("خطا در جستجو");
            }
        }

        private void txt_CtmID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_CtmID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_pos.Checked)
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                else
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
            }
            catch
            {
                MessageBox.Show("خطا در جستجو");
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
                if (this.chkbox_pos.Checked)
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  )  "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And Tick1 = 1 And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) And Tick1 = 1 " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                else
                {
                    if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "'  ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '%", this.txt_CtmID.Text, "%' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    else
                    {
                        if (this.rdb_All.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { 
                                    "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63,
                                    "' or Type = '", 9, "' or Type = '", 10, "' or Type = '", 20, "' ) "
                                }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Payment.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 2, "' or Type = '", 4, "' or Type = '", 13, "' or Type = '", 20, "'  ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Receive.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format(string.Concat(new object[] { "Convert(Ctm_ID, 'System.String') LIKE '", this.txt_CtmID.Text, "' And Ctm_FullName LIKE '%", this.txt_CtmName.Text, "%' And ( Type = '", 1, "' or Type = '", 3, "' or Type = '", 0x63, "' or Type = '", 9, "' or Type = '", 10, "' ) " }), new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.vmIonRdKoH.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
            }
            catch
            {
                MessageBox.Show("خطا در جستجو");
            }
        }

        private void txt_Date_MouseClick(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }
    }
}

