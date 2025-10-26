namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using DevComponents.DotNetBar;
    using PARSGREEN.API_ProfileService;
    using PARSGREEN.API_SendSMS;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Linq;
    using System.Net;
    using System.Runtime.InteropServices;
    using System.Security.Cryptography;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.SMSService;
    using Telerik.WinControls.UI;
    using TINYLib;

    public class Frm_HesabCtmAll : Form
    {
        private DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private Bedehkar_BestankarTableAdapter bedehkar_BestankarTableAdapter_0;
        private StiReportDataSource bedehkarBestankarBindingSource;
        private StiReportDataSource bedehkarBestankarBindingSource_1;
        private DataGridViewCheckBoxColumn bedehkarDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn bestankarDataGridViewCheckBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private RadButton btn_Gozaresh;
        private RadButton btn_search;
        private CheckBox chk_entekhab;
        private CheckBox chkbox_date;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmaddress01;
        private DataGridViewTextBoxColumn ctmid01;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private CustomersTableAdapter customersTableAdapter_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DateTimeSelector date_end;
        private DateTimeSelector date_start;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn date2DataGridViewTextBoxColumn;
        private static DateTime dateTime_0;
        private DataGridView dgv_Ctm;
        private StiReportDataSource dgv_Ctm_1;
        private DataGridView dgv_ctm1;
        private DataGridView dgv_hesabdaftari;
        private StiReportDataSource dgv_hesabdaftari_1;
        private StiReportDataSource dgv_hesabdaftari_2;
        private DataGridView dgv_SalesCom;
        private StiReportDataSource dgv_SalesCom_1;
        private StiReportDataSource dgv_SalesCom_2;
        private StiReportDataSource dgv_SalesCom_3;
        private StiReportDataSource dgv_SalesCom_4;
        private StiReportDataSource dgv_SalesCom_5;
        private StiReportDataSource dgv_SalesCom_6;
        private StiReportDataSource dgv_SalesCom_7;
        private StiReportDataSource dgv_SalesCom_8;
        private StiReportDataSource dgv_SalesCom_9;
        private DataGridView dgv_sms;
        private double double_0;
        private double double_1;
        private double double_2;
        private DataGridViewCheckBoxColumn entekhab;
        private DataGridViewTextBoxColumn fNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private GClass9 gclass9_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID_Essential;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewCheckBoxColumn IelxiodUxO;
        private DataGridViewTextBoxColumn jijxapurZc;
        private Label label13;
        private Label label15;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private LabelX labelX1;
        private Label lbl_makhfi1;
        private Label lbl_natijeh;
        private Label lbl_Wait;
        private DataGridViewTextBoxColumn Longtext1;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn number3DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number4DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn orderIDDataGridViewTextBoxColumn;
        private RadButton radButton1;
        private RadButton radButton2;
        private RadButton radButton3;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn1;
        private System.Windows.Forms.TextBox textBox1;
        private DataGridViewCheckBoxColumn tick2DataGridViewCheckBoxColumn;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private DataGridViewTextBoxColumn tPhoneDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox txt_bedehkar;
        private System.Windows.Forms.TextBox txt_bestankar;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_kolnatijeh;
        private System.Windows.Forms.TextBox txt_Natijeh;
        private Label txt_Time;
        private System.Windows.Forms.TextBox txt_Totalbedehkari;
        private System.Windows.Forms.TextBox txt_Totalbestan;
        private DataGridViewCheckBoxColumn vosoolDataGridViewCheckBoxColumn;

        static Frm_HesabCtmAll()
        {
            Class16.AhRyqQNzr6TmT();
            dateTime_0 = new DateTime(0x7b2, 1, 1, 0, 0, 0, 0);
        }

        public Frm_HesabCtmAll()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void btn_Gozaresh_Click(object sender, EventArgs e)
        {
            this.lbl_makhfi1.Visible = true;
            this.lbl_Wait.Visible = true;
            this.Refresh();
            try
            {
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (this.dgv_SalesCom.RowCount > 0)
                    {
                        int num = 0;
                        while (num < this.dgv_SalesCom.Rows.Count)
                        {
                            this.dgv_SalesCom.Rows.Remove(this.dgv_SalesCom.Rows[0]);
                        }
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                    base.Close();
                    return;
                }
                this.double_0 = 0.0;
                this.double_1 = 0.0;
                this.double_2 = 0.0;
                this.textBox1.Text = "0";
                this.txt_Totalbedehkari.Text = "0";
                this.txt_Totalbestan.Text = "0";
                this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                this.chkbox_date.Checked = false;
                if (this.dgv_ctm1.RowCount > 0)
                {
                    for (int i = 0; i < this.dgv_ctm1.Rows.Count; i++)
                    {
                        int num3 = System.Convert.ToInt32(this.dgv_ctm1.Rows[i].Cells[0].Value);
                        string str = string.Concat(new object[] { this.dgv_ctm1.Rows[i].Cells[5].Value, " ", this.dgv_ctm1.Rows[i].Cells[1].Value, " ", this.dgv_ctm1.Rows[i].Cells[2].Value });
                        string str2 = this.dgv_ctm1.Rows[i].Cells[3].Value.ToString();
                        string str3 = this.dgv_ctm1.Rows[i].Cells[4].Value.ToString();
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + num3 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection.Open();
                        adapter.Fill(dataTable);
                        connection.Close();
                        this.dgv_hesabdaftari.DataSource = dataTable;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter.Fill(this.databaseDataSet_0.ZTabel2);
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                        double num4 = 0.0;
                        this.bindingSource_1.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + num3 + "' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        if (this.dgv_Ctm.RowCount > 0)
                        {
                            foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                            {
                                num4 += System.Convert.ToDouble(row.Cells[4].Value);
                            }
                            this.double_2 = num4;
                        }
                        double num5 = 0.0;
                        if (this.dgv_hesabdaftari.RowCount > 0)
                        {
                            double num6 = 0.0;
                            foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num6 += System.Convert.ToDouble(row2.Cells[5].Value);
                            }
                            double num7 = 0.0;
                            foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num7 += System.Convert.ToDouble(row3.Cells[4].Value);
                            }
                            double num8 = (num6 - num7) + num4;
                            num5 = num8;
                            if (num8 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num8.ToString();
                            }
                            if (num8 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num8 * -1.0).ToString();
                            }
                            this.double_0 = num6 + num4;
                            this.double_1 = num7;
                            this.txt_Totalbedehkari.Text = this.double_0.ToString();
                            this.txt_Totalbestan.Text = this.double_1.ToString();
                            this.textBox1.Text = this.double_2.ToString();
                        }
                        else
                        {
                            this.txt_Totalbedehkari.Text = num4.ToString();
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = num4.ToString();
                            this.double_0 = num4;
                            this.double_1 = 0.0;
                            this.textBox1.Text = num4.ToString();
                            num5 = num4;
                        }
                        if (num5 > 0.0)
                        {
                            this.dgv_SalesCom.Rows.Add();
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = num3;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = str;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = str2;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = str3;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = num5;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = 0;
                        }
                        if (num5 < 0.0)
                        {
                            this.dgv_SalesCom.Rows.Add();
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = num3;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = str;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = str2;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = str3;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = 0;
                            this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = num5 * -1.0;
                        }
                    }
                }
                this.Cursor = Cursors.Arrow;
                if (this.dgv_SalesCom.RowCount > 0)
                {
                    this.radButton2.Enabled = true;
                    this.radButton3.Enabled = true;
                }
                this.lbl_makhfi1.Visible = false;
                this.lbl_Wait.Visible = false;
                this.Refresh();
            }
            catch (Exception exception2)
            {
                this.radButton2.Enabled = false;
                MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات");
                this.Cursor = Cursors.Arrow;
                base.Close();
            }
        }

        private void btn_search_Click(object sender, EventArgs e)
        {
            string text = this.date_start.Text;
            string str2 = this.date_end.Text;
            try
            {
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str2 + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                this.dgv_hesabdaftari.DataSource = dataTable;
                this.databaseDataSet_0.ZTabel2.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                {
                    double num = 0.0;
                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num += System.Convert.ToDouble(row.Cells[5].Value);
                    }
                    this.txt_Totalbedehkari.Text = num.ToString();
                    double num2 = 0.0;
                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                    {
                        num2 += System.Convert.ToDouble(row2.Cells[4].Value);
                    }
                    this.txt_Totalbestan.Text = num2.ToString();
                    double num3 = num - num2;
                    if (num3 >= 0.0)
                    {
                        this.txt_Natijeh.Text = num3.ToString();
                        this.lbl_natijeh.Text = "ریال بدهکار است";
                    }
                    if (num3 < 0.0)
                    {
                        this.txt_Natijeh.Text = (num3 * -1.0).ToString();
                        this.lbl_natijeh.Text = "ریال بستانکار است";
                    }
                }
                else
                {
                    this.txt_Totalbedehkari.Text = "0";
                    this.txt_Totalbestan.Text = "0";
                    this.txt_Natijeh.Text = "0";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void chk_entekhab_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
            {
                if (this.dgv_SalesCom.RowCount > 0)
                {
                    this.dgv_SalesCom.Rows[i].Cells[0].Value = this.chk_entekhab.Checked;
                }
            }
        }

        private void chkbox_date_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.chkbox_date.Checked)
                {
                    try
                    {
                        SqlConnection connection = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + 0x3b9ac9ff + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection.Open();
                        adapter.Fill(dataTable);
                        connection.Close();
                        this.dgv_hesabdaftari.DataSource = dataTable;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter.Fill(this.databaseDataSet_0.ZTabel2);
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                        {
                            double num = 0.0;
                            foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num += System.Convert.ToDouble(row.Cells[5].Value);
                            }
                            this.txt_Totalbedehkari.Text = num.ToString();
                            double num2 = 0.0;
                            foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num2 += System.Convert.ToDouble(row2.Cells[4].Value);
                            }
                            this.txt_Totalbestan.Text = num2.ToString();
                            double num3 = num - num2;
                            if (num3 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num3.ToString();
                                this.lbl_natijeh.Text = "ریال بدهکار است";
                            }
                            if (num3 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num3 * -1.0).ToString();
                                this.lbl_natijeh.Text = "ریال بستانکار است";
                            }
                        }
                        else
                        {
                            this.txt_Totalbedehkari.Text = "0";
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = "0";
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                    }
                    this.date_start.Enabled = true;
                    this.date_end.Enabled = true;
                    this.label15.Enabled = true;
                    this.label13.Enabled = true;
                    this.btn_search.Enabled = true;
                }
                else
                {
                    this.date_start.Text = null;
                    this.date_end.Text = null;
                    this.date_start.Enabled = false;
                    this.date_end.Enabled = false;
                    this.label15.Enabled = false;
                    this.label13.Enabled = false;
                    this.btn_search.Enabled = false;
                    try
                    {
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command2 = new SqlCommand {
                            CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection2.Open();
                        adapter2.Fill(table2);
                        connection2.Close();
                        this.dgv_hesabdaftari.DataSource = table2;
                        this.databaseDataSet_0.ZTabel2.Clear();
                        adapter2.Fill(this.databaseDataSet_0.ZTabel2);
                        this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                        if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                        {
                            double num4 = 0.0;
                            foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num4 += System.Convert.ToDouble(row3.Cells[5].Value);
                            }
                            this.txt_Totalbedehkari.Text = num4.ToString();
                            double num5 = 0.0;
                            foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                            {
                                num5 += System.Convert.ToDouble(row4.Cells[4].Value);
                            }
                            this.txt_Totalbestan.Text = num5.ToString();
                            double num6 = num4 - num5;
                            if (num6 >= 0.0)
                            {
                                this.txt_Natijeh.Text = num6.ToString();
                                this.lbl_natijeh.Text = "ریال بدهکار است";
                            }
                            if (num6 < 0.0)
                            {
                                this.txt_Natijeh.Text = (num6 * -1.0).ToString();
                                this.lbl_natijeh.Text = "ریال بستانکار است";
                            }
                        }
                        else
                        {
                            this.txt_Totalbedehkari.Text = "0";
                            this.txt_Totalbestan.Text = "0";
                            this.txt_Natijeh.Text = "0";
                        }
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات-");
                base.Close();
            }
        }

        public static double ConvertDatetimeToUnixTimeStamp(DateTime date, [Optional, DefaultParameterValue(0)] int Time_Zone)
        {
            TimeSpan span = (TimeSpan) (date - dateTime_0);
            return (Math.Floor(span.TotalSeconds) - (Time_Zone * 0xe10));
        }

        private void dgv_ctm1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_hesabdaftari_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_hesabdaftari.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_hesabdaftari.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_SalesCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_SalesCom.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_SalesCom.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_SalesCom_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1)
                {
                    int num = System.Convert.ToInt32(this.dgv_SalesCom.CurrentRow.Cells[1].Value);
                    Frm_Hesabdaftari1 hesabdaftari2 = new Frm_Hesabdaftari1 {
                        Datactmid = num
                    };
                    hesabdaftari2.ShowDialog();
                    this.lbl_makhfi1.Visible = true;
                    this.lbl_Wait.Visible = true;
                    this.Refresh();
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        try
                        {
                            if (this.dgv_SalesCom.RowCount > 0)
                            {
                                int num2 = 0;
                                while (num2 < this.dgv_SalesCom.Rows.Count)
                                {
                                    this.dgv_SalesCom.Rows.Remove(this.dgv_SalesCom.Rows[0]);
                                }
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                            base.Close();
                            return;
                        }
                        this.double_0 = 0.0;
                        this.double_1 = 0.0;
                        this.double_2 = 0.0;
                        this.textBox1.Text = "0";
                        this.txt_Totalbedehkari.Text = "0";
                        this.txt_Totalbestan.Text = "0";
                        this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                        this.chkbox_date.Checked = false;
                        if (this.dgv_ctm1.RowCount > 0)
                        {
                            for (int i = 0; i < this.dgv_ctm1.Rows.Count; i++)
                            {
                                int num4 = System.Convert.ToInt32(this.dgv_ctm1.Rows[i].Cells[0].Value);
                                string str = string.Concat(new object[] { this.dgv_ctm1.Rows[i].Cells[5].Value, " ", this.dgv_ctm1.Rows[i].Cells[1].Value, " ", this.dgv_ctm1.Rows[i].Cells[2].Value });
                                string str2 = this.dgv_ctm1.Rows[i].Cells[3].Value.ToString();
                                string str3 = this.dgv_ctm1.Rows[i].Cells[4].Value.ToString();
                                SqlConnection connection = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand selectCommand = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + num4 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection
                                };
                                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                DataTable dataTable = new DataTable();
                                connection.Open();
                                adapter.Fill(dataTable);
                                connection.Close();
                                this.dgv_hesabdaftari.DataSource = dataTable;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                                double num5 = 0.0;
                                this.bindingSource_1.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + num4 + "' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                                if (this.dgv_Ctm.RowCount > 0)
                                {
                                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_Ctm.Rows)
                                    {
                                        num5 += System.Convert.ToDouble(row.Cells[4].Value);
                                    }
                                    this.double_2 = num5;
                                }
                                double num6 = 0.0;
                                if (this.dgv_hesabdaftari.RowCount > 0)
                                {
                                    double num7 = 0.0;
                                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num7 += System.Convert.ToDouble(row2.Cells[5].Value);
                                    }
                                    double num8 = 0.0;
                                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num8 += System.Convert.ToDouble(row3.Cells[4].Value);
                                    }
                                    double num9 = (num7 - num8) + num5;
                                    num6 = num9;
                                    if (num9 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num9.ToString();
                                    }
                                    if (num9 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num9 * -1.0).ToString();
                                    }
                                    this.double_0 = num7 + num5;
                                    this.double_1 = num8;
                                    this.txt_Totalbedehkari.Text = this.double_0.ToString();
                                    this.txt_Totalbestan.Text = this.double_1.ToString();
                                    this.textBox1.Text = this.double_2.ToString();
                                }
                                else
                                {
                                    this.txt_Totalbedehkari.Text = num5.ToString();
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = num5.ToString();
                                    this.double_0 = num5;
                                    this.double_1 = 0.0;
                                    this.textBox1.Text = num5.ToString();
                                    num6 = num5;
                                }
                                if (num6 > 0.0)
                                {
                                    this.dgv_SalesCom.Rows.Add();
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = num4;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = str;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = str2;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = str3;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = num6;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = 0;
                                }
                                if (num6 < 0.0)
                                {
                                    this.dgv_SalesCom.Rows.Add();
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = num4;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = str;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = str2;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = str3;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = 0;
                                    this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = num6 * -1.0;
                                }
                            }
                        }
                        this.Cursor = Cursors.Arrow;
                        if (this.dgv_SalesCom.RowCount > 0)
                        {
                            this.radButton2.Enabled = true;
                            this.radButton3.Enabled = true;
                        }
                        this.lbl_makhfi1.Visible = false;
                        this.lbl_Wait.Visible = false;
                        this.Refresh();
                    }
                    catch (Exception exception2)
                    {
                        this.radButton2.Enabled = false;
                        MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات");
                        this.Cursor = Cursors.Arrow;
                        base.Close();
                    }
                }
            }
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "خطا در دریافت کد مشتری");
            }
        }

        private void dgv_sms_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_sms.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_sms.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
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

        private void Frm_HesabCtmAll_FormClosing(object sender, FormClosingEventArgs e)
        {
            Class1.string_12 = "";
            Class1.string_2 = "";
        }

        private void Frm_HesabCtmAll_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.F4)
                {
                    bool alt = e.Alt;
                }
                if (e.KeyCode == Keys.Escape)
                {
                    base.Close();
                }
            }
            catch
            {
            }
        }

        private void Frm_HesabCtmAll_Load(object sender, EventArgs e)
        {
            this.customersTableAdapter_0.Fill(this.databaseDataSet_0.Customers);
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
            this.txt_Time.Text = DateTime.Now.ToString("T");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_HesabCtmAll));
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
            this.groupBox1 = new GroupBox();
            this.chk_entekhab = new CheckBox();
            this.dgv_sms = new DataGridView();
            this.radButton3 = new RadButton();
            this.radButton2 = new RadButton();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txt_Date = new DateTimeSelector();
            this.txt_Time = new Label();
            this.radButton1 = new RadButton();
            this.dgv_SalesCom = new DataGridView();
            this.entekhab = new DataGridViewCheckBoxColumn();
            this.ctmid01 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
            this.ctmaddress01 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_3 = new DataGridViewTextBoxColumn();
            this.labelX1 = new LabelX();
            this.btn_Gozaresh = new RadButton();
            this.groupBox3 = new GroupBox();
            this.btn_search = new RadButton();
            this.chkbox_date = new CheckBox();
            this.date_end = new DateTimeSelector();
            this.label13 = new Label();
            this.date_start = new DateTimeSelector();
            this.label15 = new Label();
            this.dgv_ctm1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.fNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.jijxapurZc = new DataGridViewTextBoxColumn();
            this.tPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.IelxiodUxO = new DataGridViewCheckBoxColumn();
            this.tick2DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.dgv_hesabdaftari = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Longtext1 = new DataGridViewTextBoxColumn();
            this.number4DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.txt_Totalbedehkari = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.txt_Totalbestan = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.txt_Natijeh = new System.Windows.Forms.TextBox();
            this.label8 = new Label();
            this.lbl_natijeh = new Label();
            this.groupBox2 = new GroupBox();
            this.groupBox4 = new GroupBox();
            this.stiReport_0 = new StiReport();
            this.dgv_SalesCom_1 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_SalesCom_2 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_hesabdaftari_1 = new StiReportDataSource("dgv_hesabdaftari", this.dgv_hesabdaftari);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bedehkarBestankarBindingSource = new StiReportDataSource("bedehkarBestankarBindingSource", this.bindingSource_1);
            this.dgv_hesabdaftari_2 = new StiReportDataSource("dgv_hesabdaftari", this.dgv_hesabdaftari);
            this.stiReport_1 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bedehkarBestankarBindingSource_1 = new StiReportDataSource("bedehkarBestankarBindingSource", this.bindingSource_1);
            this.groupBox5 = new GroupBox();
            this.dgv_Ctm = new DataGridView();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.orderIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bedehkarDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.bestankarDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forBDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.vosoolDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.date2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ID_Essential = new DataGridViewTextBoxColumn();
            this.dgv_SalesCom_3 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_SalesCom_4 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_SalesCom_5 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_Ctm_1 = new StiReportDataSource("dgv_Ctm", this.dgv_Ctm);
            this.dgv_SalesCom_6 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_SalesCom_7 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_SalesCom_8 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.dgv_SalesCom_9 = new StiReportDataSource("dgv_SalesCom", this.dgv_SalesCom);
            this.txt_bedehkar = new System.Windows.Forms.TextBox();
            this.txt_bestankar = new System.Windows.Forms.TextBox();
            this.txt_kolnatijeh = new System.Windows.Forms.TextBox();
            this.lbl_makhfi1 = new Label();
            this.lbl_Wait = new Label();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.gclass9_0 = new GClass9();
            this.bedehkar_BestankarTableAdapter_0 = new Bedehkar_BestankarTableAdapter();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dgv_sms).BeginInit();
            this.radButton3.BeginInit();
            this.radButton2.BeginInit();
            this.radButton1.BeginInit();
            ((ISupportInitialize) this.dgv_SalesCom).BeginInit();
            this.btn_Gozaresh.BeginInit();
            this.groupBox3.SuspendLayout();
            this.btn_search.BeginInit();
            ((ISupportInitialize) this.dgv_ctm1).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.dgv_hesabdaftari).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.groupBox5.SuspendLayout();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.chk_entekhab);
            this.groupBox1.Controls.Add(this.dgv_sms);
            this.groupBox1.Controls.Add(this.radButton3);
            this.groupBox1.Controls.Add(this.radButton2);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.txt_Time);
            this.groupBox1.Controls.Add(this.radButton1);
            this.groupBox1.Controls.Add(this.dgv_SalesCom);
            this.groupBox1.Controls.Add(this.labelX1);
            this.groupBox1.Controls.Add(this.btn_Gozaresh);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(7, 11);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x37d, 380);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new EventHandler(this.groupBox1_Enter);
            this.chk_entekhab.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chk_entekhab.AutoSize = true;
            this.chk_entekhab.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_entekhab.Location = new Point(0x357, 0x54);
            this.chk_entekhab.Name = "chk_entekhab";
            this.chk_entekhab.Size = new Size(15, 14);
            this.chk_entekhab.TabIndex = 0x62;
            this.chk_entekhab.TabStop = false;
            this.chk_entekhab.UseVisualStyleBackColor = true;
            this.chk_entekhab.CheckedChanged += new EventHandler(this.chk_entekhab_CheckedChanged);
            this.dgv_sms.AllowUserToAddRows = false;
            this.dgv_sms.AllowUserToDeleteRows = false;
            this.dgv_sms.AllowUserToResizeColumns = false;
            this.dgv_sms.AllowUserToResizeRows = false;
            this.dgv_sms.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.dgv_sms.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_sms.ColumnHeadersDefaultCellStyle = style;
            this.dgv_sms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_sms.Cursor = Cursors.Default;
            this.dgv_sms.EnableHeadersVisualStyles = false;
            this.dgv_sms.Location = new Point(10, 0x1ad);
            this.dgv_sms.Name = "dgv_sms";
            this.dgv_sms.ReadOnly = true;
            this.dgv_sms.RowHeadersVisible = false;
            this.dgv_sms.RowHeadersWidth = 20;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_sms.RowsDefaultCellStyle = style2;
            this.dgv_sms.RowTemplate.Height = 0x20;
            this.dgv_sms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_sms.Size = new Size(0x36e, 0x8f);
            this.dgv_sms.TabIndex = 0x4d;
            this.dgv_sms.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_sms_CellFormatting);
            this.radButton3.Cursor = Cursors.Hand;
            this.radButton3.Enabled = false;
            this.radButton3.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton3.Location = new Point(460, 0x1f);
            this.radButton3.Name = "radButton3";
            this.radButton3.Size = new Size(0xa2, 0x23);
            this.radButton3.TabIndex = 3;
            this.radButton3.Text = "ارسال پیام به مشتریان بدهکار";
            this.radButton3.Click += new EventHandler(this.radButton3_Click);
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Enabled = false;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x274, 0x1f);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x7d, 0x23);
            this.radButton2.TabIndex = 2;
            this.radButton2.Text = "مشاهده و چاپ گزارش";
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(0x238, 0x1cf);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(0xaf, 30);
            this.textBox1.TabIndex = 0x4a;
            this.textBox1.TabStop = false;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(8, 0x184);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 0x4a;
            this.txt_Date.TabStop = false;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Time.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_Time.BorderStyle = BorderStyle.FixedSingle;
            this.txt_Time.Cursor = Cursors.Hand;
            this.txt_Time.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Time.ForeColor = Color.Black;
            this.txt_Time.Location = new Point(0xe8, 0x1cb);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.Size = new Size(0xf6, 0x20);
            this.txt_Time.TabIndex = 0x4b;
            this.txt_Time.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_Time.TextAlign = ContentAlignment.MiddleCenter;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x20, 0x1cb);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0xae, 0x1f);
            this.radButton1.TabIndex = 12;
            this.radButton1.Text = "ایجاد گزارش از نتایج جستجو";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.dgv_SalesCom.AllowUserToAddRows = false;
            this.dgv_SalesCom.AllowUserToDeleteRows = false;
            this.dgv_SalesCom.AllowUserToResizeColumns = false;
            this.dgv_SalesCom.AllowUserToResizeRows = false;
            this.dgv_SalesCom.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.dgv_SalesCom.BackgroundColor = Color.Lavender;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = Color.PapayaWhip;
            style3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style3.ForeColor = SystemColors.WindowText;
            style3.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style3.SelectionBackColor = SystemColors.Highlight;
            style3.SelectionForeColor = SystemColors.HighlightText;
            style3.WrapMode = DataGridViewTriState.True;
            this.dgv_SalesCom.ColumnHeadersDefaultCellStyle = style3;
            this.dgv_SalesCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_SalesCom.Columns.AddRange(new DataGridViewColumn[] { this.entekhab, this.ctmid01, this.dataGridViewTextBoxColumn_0, this.dataGridViewTextBoxColumn_1, this.ctmaddress01, this.dataGridViewTextBoxColumn_2, this.dataGridViewTextBoxColumn_3 });
            this.dgv_SalesCom.Cursor = Cursors.Default;
            this.dgv_SalesCom.EnableHeadersVisualStyles = false;
            this.dgv_SalesCom.Location = new Point(7, 0x48);
            this.dgv_SalesCom.Name = "dgv_SalesCom";
            this.dgv_SalesCom.RowHeadersVisible = false;
            this.dgv_SalesCom.RowHeadersWidth = 20;
            style4.BackColor = Color.Lavender;
            style4.Font = new Font("Tahoma", 9.25f);
            style4.SelectionBackColor = Color.Thistle;
            style4.SelectionForeColor = Color.Black;
            this.dgv_SalesCom.RowsDefaultCellStyle = style4;
            this.dgv_SalesCom.RowTemplate.Height = 0x20;
            this.dgv_SalesCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_SalesCom.Size = new Size(0x36e, 0x12d);
            this.dgv_SalesCom.TabIndex = 0x4c;
            this.dgv_SalesCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_SalesCom_CellFormatting);
            this.dgv_SalesCom.CellMouseDoubleClick += new DataGridViewCellMouseEventHandler(this.dgv_SalesCom_CellMouseDoubleClick);
            this.entekhab.HeaderText = "";
            this.entekhab.Name = "entekhab";
            this.entekhab.Resizable = DataGridViewTriState.True;
            this.entekhab.SortMode = DataGridViewColumnSortMode.Automatic;
            this.entekhab.Width = 40;
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmid01.DefaultCellStyle = style5;
            this.ctmid01.HeaderText = "کد مشتری";
            this.ctmid01.Name = "ctmid01";
            this.ctmid01.ReadOnly = true;
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_0.DefaultCellStyle = style6;
            this.dataGridViewTextBoxColumn_0.HeaderText = "نام مشتری";
            this.dataGridViewTextBoxColumn_0.Name = "ctmname01";
            this.dataGridViewTextBoxColumn_0.ReadOnly = true;
            this.dataGridViewTextBoxColumn_0.Width = 130;
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_1.DefaultCellStyle = style7;
            this.dataGridViewTextBoxColumn_1.HeaderText = "تلفن";
            this.dataGridViewTextBoxColumn_1.Name = "ctmphone01";
            this.dataGridViewTextBoxColumn_1.ReadOnly = true;
            this.dataGridViewTextBoxColumn_1.Width = 120;
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmaddress01.DefaultCellStyle = style8;
            this.ctmaddress01.HeaderText = "آدرس";
            this.ctmaddress01.Name = "ctmaddress01";
            this.ctmaddress01.ReadOnly = true;
            this.ctmaddress01.Width = 200;
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_2.DefaultCellStyle = style9;
            this.dataGridViewTextBoxColumn_2.HeaderText = "بدهکار";
            this.dataGridViewTextBoxColumn_2.Name = "bedehkar01";
            this.dataGridViewTextBoxColumn_2.ReadOnly = true;
            this.dataGridViewTextBoxColumn_2.Width = 110;
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_3.DefaultCellStyle = style10;
            this.dataGridViewTextBoxColumn_3.HeaderText = "بستانکار";
            this.dataGridViewTextBoxColumn_3.Name = "bestankar01";
            this.dataGridViewTextBoxColumn_3.ReadOnly = true;
            this.dataGridViewTextBoxColumn_3.Resizable = DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn_3.Width = 110;
            this.labelX1.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderBottomColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX1.BackgroundStyle.BorderColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderLeftColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX1.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderRightColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderRightWidth = 1;
            this.labelX1.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX1.BackgroundStyle.BorderTopColor = Color.Red;
            this.labelX1.BackgroundStyle.BorderTopWidth = 1;
            this.labelX1.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX1.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(8, 0x1f);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x198, 0x23);
            this.labelX1.TabIndex = 0x49;
            this.labelX1.Text = "در این قسمت می توانید گزارش کلی بدهکاران و بستانکاران را دریافت نمایید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.labelX1.Click += new EventHandler(this.labelX1_Click);
            this.btn_Gozaresh.Cursor = Cursors.Hand;
            this.btn_Gozaresh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Gozaresh.Location = new Point(0x2f7, 0x1f);
            this.btn_Gozaresh.Name = "btn_Gozaresh";
            this.btn_Gozaresh.Size = new Size(0x7d, 0x23);
            this.btn_Gozaresh.TabIndex = 1;
            this.btn_Gozaresh.Text = "شروع محاسبه";
            this.btn_Gozaresh.Click += new EventHandler(this.btn_Gozaresh_Click);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.btn_search);
            this.groupBox3.Controls.Add(this.chkbox_date);
            this.groupBox3.Controls.Add(this.date_end);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.date_start);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(0xa6, 0x192);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x2ce, 0x34);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.btn_search.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_search.Cursor = Cursors.Hand;
            this.btn_search.Enabled = false;
            this.btn_search.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_search.Location = new Point(8, 0x6d);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new Size(0x5f, 0x1b);
            this.btn_search.TabIndex = 6;
            this.btn_search.Text = "جستجو";
            this.btn_search.Click += new EventHandler(this.btn_search_Click);
            this.chkbox_date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.chkbox_date.AutoSize = true;
            this.chkbox_date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chkbox_date.Location = new Point(0x222, 0x6d);
            this.chkbox_date.Name = "chkbox_date";
            this.chkbox_date.Size = new Size(0x9d, 0x19);
            this.chkbox_date.TabIndex = 3;
            this.chkbox_date.Text = "جستجو در بازه زمانی خاص";
            this.chkbox_date.UseVisualStyleBackColor = true;
            this.chkbox_date.CheckedChanged += new EventHandler(this.chkbox_date_CheckedChanged);
            this.date_end.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_end.Enabled = false;
            this.date_end.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_end.Location = new Point(0x80, 0x11);
            this.date_end.Name = "date_end";
            this.date_end.RightToLeft = RightToLeft.No;
            this.date_end.Size = new Size(0x86, 0x1d);
            this.date_end.TabIndex = 5;
            this.date_end.UsePersianFormat = true;
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label13.Enabled = false;
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x10a, 0x6f);
            this.label13.Name = "label13";
            this.label13.Size = new Size(50, 0x15);
            this.label13.TabIndex = 0x2e;
            this.label13.Text = "تا تاریخ:";
            this.date_start.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.date_start.Enabled = false;
            this.date_start.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date_start.Location = new Point(0x152, 0x11);
            this.date_start.Name = "date_start";
            this.date_start.RightToLeft = RightToLeft.No;
            this.date_start.Size = new Size(0x86, 0x1d);
            this.date_start.TabIndex = 4;
            this.date_start.UsePersianFormat = true;
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label15.Enabled = false;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x1dc, 0x6f);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.dgv_ctm1.AllowUserToAddRows = false;
            this.dgv_ctm1.AllowUserToDeleteRows = false;
            this.dgv_ctm1.AutoGenerateColumns = false;
            this.dgv_ctm1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_ctm1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.fNameDataGridViewTextBoxColumn, this.jijxapurZc, this.tPhoneDataGridViewTextBoxColumn, this.addressDataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn1, this.text2DataGridViewTextBoxColumn1, this.richtext1DataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn1, this.IelxiodUxO, this.tick2DataGridViewCheckBoxColumn });
            this.dgv_ctm1.DataSource = this.bindingSource_2;
            this.dgv_ctm1.Location = new Point(0x3a4, 0x121);
            this.dgv_ctm1.Name = "dgv_ctm1";
            this.dgv_ctm1.ReadOnly = true;
            this.dgv_ctm1.Size = new Size(0xb0, 0x66);
            this.dgv_ctm1.TabIndex = 0x4c;
            this.dgv_ctm1.CellContentClick += new DataGridViewCellEventHandler(this.dgv_ctm1_CellContentClick);
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.fNameDataGridViewTextBoxColumn.DataPropertyName = "FName";
            this.fNameDataGridViewTextBoxColumn.HeaderText = "FName";
            this.fNameDataGridViewTextBoxColumn.Name = "fNameDataGridViewTextBoxColumn";
            this.fNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.jijxapurZc.DataPropertyName = "LName";
            this.jijxapurZc.HeaderText = "LName";
            this.jijxapurZc.Name = "lNameDataGridViewTextBoxColumn";
            this.jijxapurZc.ReadOnly = true;
            this.tPhoneDataGridViewTextBoxColumn.DataPropertyName = "TPhone";
            this.tPhoneDataGridViewTextBoxColumn.HeaderText = "TPhone";
            this.tPhoneDataGridViewTextBoxColumn.Name = "tPhoneDataGridViewTextBoxColumn";
            this.tPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "Address";
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            this.addressDataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn1.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn1.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn1.Name = "text1DataGridViewTextBoxColumn1";
            this.text1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn1.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn1.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn1.Name = "text2DataGridViewTextBoxColumn1";
            this.text2DataGridViewTextBoxColumn1.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn1.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn1.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn1.Name = "number1DataGridViewTextBoxColumn1";
            this.number1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.IelxiodUxO.DataPropertyName = "Tick1";
            this.IelxiodUxO.HeaderText = "Tick1";
            this.IelxiodUxO.Name = "tick1DataGridViewCheckBoxColumn";
            this.IelxiodUxO.ReadOnly = true;
            this.tick2DataGridViewCheckBoxColumn.DataPropertyName = "Tick2";
            this.tick2DataGridViewCheckBoxColumn.HeaderText = "Tick2";
            this.tick2DataGridViewCheckBoxColumn.Name = "tick2DataGridViewCheckBoxColumn";
            this.tick2DataGridViewCheckBoxColumn.ReadOnly = true;
            this.bindingSource_2.DataMember = "Customers";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.dgv_hesabdaftari.AllowUserToAddRows = false;
            this.dgv_hesabdaftari.AllowUserToDeleteRows = false;
            this.dgv_hesabdaftari.AllowUserToResizeColumns = false;
            this.dgv_hesabdaftari.AllowUserToResizeRows = false;
            this.dgv_hesabdaftari.AutoGenerateColumns = false;
            this.dgv_hesabdaftari.BackgroundColor = Color.Lavender;
            style11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style11.BackColor = Color.PapayaWhip;
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            style11.ForeColor = SystemColors.WindowText;
            style11.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style11.SelectionBackColor = SystemColors.Highlight;
            style11.SelectionForeColor = SystemColors.HighlightText;
            style11.WrapMode = DataGridViewTriState.True;
            this.dgv_hesabdaftari.ColumnHeadersDefaultCellStyle = style11;
            this.dgv_hesabdaftari.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_hesabdaftari.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.Longtext1, this.number4DataGridViewTextBoxColumn, this.number3DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn });
            this.dgv_hesabdaftari.Cursor = Cursors.Default;
            this.dgv_hesabdaftari.DataSource = this.bindingSource_0;
            this.dgv_hesabdaftari.EnableHeadersVisualStyles = false;
            this.dgv_hesabdaftari.Location = new Point(0x3a4, 0xa8);
            this.dgv_hesabdaftari.MultiSelect = false;
            this.dgv_hesabdaftari.Name = "dgv_hesabdaftari";
            this.dgv_hesabdaftari.ReadOnly = true;
            this.dgv_hesabdaftari.RowHeadersVisible = false;
            this.dgv_hesabdaftari.RowHeadersWidth = 30;
            style12.BackColor = Color.Lavender;
            style12.Font = new Font("Tahoma", 9.25f);
            style12.SelectionBackColor = Color.Thistle;
            style12.SelectionForeColor = Color.Black;
            this.dgv_hesabdaftari.RowsDefaultCellStyle = style12;
            this.dgv_hesabdaftari.RowTemplate.Height = 0x20;
            this.dgv_hesabdaftari.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_hesabdaftari.Size = new Size(0x134, 0x69);
            this.dgv_hesabdaftari.TabIndex = 7;
            this.dgv_hesabdaftari.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_hesabdaftari_CellFormatting);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Width = 90;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Width = 120;
            this.Longtext1.DataPropertyName = "Longtext1";
            this.Longtext1.HeaderText = "توضیحات";
            this.Longtext1.Name = "Longtext1";
            this.Longtext1.ReadOnly = true;
            this.Longtext1.Width = 320;
            this.number4DataGridViewTextBoxColumn.DataPropertyName = "Number4";
            this.number4DataGridViewTextBoxColumn.HeaderText = "بستانکار";
            this.number4DataGridViewTextBoxColumn.Name = "number4DataGridViewTextBoxColumn";
            this.number4DataGridViewTextBoxColumn.ReadOnly = true;
            this.number4DataGridViewTextBoxColumn.Width = 120;
            this.number3DataGridViewTextBoxColumn.DataPropertyName = "Number3";
            this.number3DataGridViewTextBoxColumn.HeaderText = "بدهکار";
            this.number3DataGridViewTextBoxColumn.Name = "number3DataGridViewTextBoxColumn";
            this.number3DataGridViewTextBoxColumn.ReadOnly = true;
            this.number3DataGridViewTextBoxColumn.Width = 120;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.Width = 130;
            this.bindingSource_0.DataMember = "ZTabel2";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.txt_Totalbedehkari.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Totalbedehkari.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Totalbedehkari.Location = new Point(0x2c5, 20);
            this.txt_Totalbedehkari.Name = "txt_Totalbedehkari";
            this.txt_Totalbedehkari.ReadOnly = true;
            this.txt_Totalbedehkari.Size = new Size(0xaf, 30);
            this.txt_Totalbedehkari.TabIndex = 10;
            this.txt_Totalbedehkari.TabStop = false;
            this.txt_Totalbedehkari.Text = "0";
            this.txt_Totalbedehkari.TextAlign = HorizontalAlignment.Center;
            this.txt_Totalbedehkari.TextChanged += new EventHandler(this.txt_Totalbedehkari_TextChanged);
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x373, 0x18);
            this.label3.Name = "label3";
            this.label3.Size = new Size(90, 0x15);
            this.label3.TabIndex = 11;
            this.label3.Text = "جمع بدهکاری:";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x2a2, 0x18);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x1f, 0x15);
            this.label4.TabIndex = 0x40;
            this.label4.Text = "ریال";
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x2a2, 60);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x1f, 0x15);
            this.label5.TabIndex = 0x43;
            this.label5.Text = "ریال";
            this.txt_Totalbestan.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Totalbestan.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Totalbestan.Location = new Point(0x2c5, 0x38);
            this.txt_Totalbestan.Name = "txt_Totalbestan";
            this.txt_Totalbestan.ReadOnly = true;
            this.txt_Totalbestan.Size = new Size(0xaf, 30);
            this.txt_Totalbestan.TabIndex = 0x41;
            this.txt_Totalbestan.TabStop = false;
            this.txt_Totalbestan.Text = "0";
            this.txt_Totalbestan.TextAlign = HorizontalAlignment.Center;
            this.txt_Totalbestan.TextChanged += new EventHandler(this.txt_Totalbestan_TextChanged);
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x373, 60);
            this.label6.Name = "label6";
            this.label6.Size = new Size(90, 0x15);
            this.label6.TabIndex = 0x42;
            this.label6.Text = "جمع بستانکاری:";
            this.txt_Natijeh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Natijeh.BackColor = Color.MintCream;
            this.txt_Natijeh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Natijeh.Location = new Point(0xe2, 0x10);
            this.txt_Natijeh.Name = "txt_Natijeh";
            this.txt_Natijeh.ReadOnly = true;
            this.txt_Natijeh.Size = new Size(0x97, 30);
            this.txt_Natijeh.TabIndex = 0x44;
            this.txt_Natijeh.TabStop = false;
            this.txt_Natijeh.Text = "0";
            this.txt_Natijeh.TextAlign = HorizontalAlignment.Center;
            this.txt_Natijeh.TextChanged += new EventHandler(this.txt_Natijeh_TextChanged);
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x176, 20);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0xc6, 0x15);
            this.label8.TabIndex = 0x45;
            this.label8.Text = "نتیجه:طرف حساب مبلغ";
            this.lbl_natijeh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.lbl_natijeh.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_natijeh.Location = new Point(8, 20);
            this.lbl_natijeh.Name = "lbl_natijeh";
            this.lbl_natijeh.Size = new Size(0xd5, 0x15);
            this.lbl_natijeh.TabIndex = 0x47;
            this.lbl_natijeh.Text = "ریال بدهکار است.";
            this.lbl_natijeh.Click += new EventHandler(this.lbl_natijeh_Click);
            this.groupBox2.Controls.Add(this.groupBox4);
            this.groupBox2.Controls.Add(this.txt_Totalbedehkari);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txt_Totalbestan);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new Point(9, 0x1a7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x3db, 0x60);
            this.groupBox2.TabIndex = 0x48;
            this.groupBox2.TabStop = false;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox4.Controls.Add(this.txt_Natijeh);
            this.groupBox4.Controls.Add(this.lbl_natijeh);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Location = new Point(6, 0x17);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x242, 0x34);
            this.groupBox4.TabIndex = 0x49;
            this.groupBox4.TabStop = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "53458209704b48c4893c2e3fa785a86d";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.dgv_SalesCom_1.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_1.Name = "dgv_SalesCom";
            this.dgv_SalesCom_2.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_2.Name = "dgv_SalesCom";
            this.dgv_hesabdaftari_1.Item = this.dgv_hesabdaftari;
            this.dgv_hesabdaftari_1.Name = "dgv_hesabdaftari";
            this.bindingSource_1.DataMember = "Bedehkar_Bestankar";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.bedehkarBestankarBindingSource.Item = this.bindingSource_1;
            this.bedehkarBestankarBindingSource.Name = "bedehkarBestankarBindingSource";
            this.dgv_hesabdaftari_2.Item = this.dgv_hesabdaftari;
            this.dgv_hesabdaftari_2.Name = "dgv_hesabdaftari";
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportDataSources.Add(this.bedehkarBestankarBindingSource_1);
            this.stiReport_1.ReportGuid = "0e2187f99c904ada9762c7b65855ea51";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.bedehkarBestankarBindingSource_1.Item = this.bindingSource_1;
            this.bedehkarBestankarBindingSource_1.Name = "bedehkarBestankarBindingSource";
            this.groupBox5.Controls.Add(this.dgv_Ctm);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(9, 0x20e);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x3d5, 0x9e);
            this.groupBox5.TabIndex = 0x49;
            this.groupBox5.TabStop = false;
            this.dgv_Ctm.AllowUserToAddRows = false;
            this.dgv_Ctm.AllowUserToDeleteRows = false;
            this.dgv_Ctm.AllowUserToResizeColumns = false;
            this.dgv_Ctm.AllowUserToResizeRows = false;
            this.dgv_Ctm.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Ctm.AutoGenerateColumns = false;
            this.dgv_Ctm.BackgroundColor = Color.Lavender;
            style13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style13.BackColor = Color.PapayaWhip;
            style13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style13.ForeColor = SystemColors.WindowText;
            style13.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style13.SelectionBackColor = SystemColors.Highlight;
            style13.SelectionForeColor = SystemColors.HighlightText;
            style13.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style13;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.orderIDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.bedehkarDataGridViewCheckBoxColumn, this.bestankarDataGridViewCheckBoxColumn, this.date1DataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.vosoolDataGridViewCheckBoxColumn, this.date2DataGridViewTextBoxColumn, this.ID_Essential });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_1;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(4, 14);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style14.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style14.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.RowHeadersDefaultCellStyle = style14;
            style15.BackColor = Color.Lavender;
            style15.Font = new Font("Tahoma", 9.25f);
            style15.SelectionBackColor = Color.Thistle;
            style15.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style15;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x3cb, 0x8a);
            this.dgv_Ctm.TabIndex = 7;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn1.DefaultCellStyle = style16;
            this.dataGridViewTextBoxColumn1.HeaderText = "ردیف";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 0x2d;
            this.orderIDDataGridViewTextBoxColumn.DataPropertyName = "Order_ID";
            style17.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.orderIDDataGridViewTextBoxColumn.DefaultCellStyle = style17;
            this.orderIDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.orderIDDataGridViewTextBoxColumn.Name = "orderIDDataGridViewTextBoxColumn";
            this.orderIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.orderIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            style18.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmIDDataGridViewTextBoxColumn.DefaultCellStyle = style18;
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            style19.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmNameDataGridViewTextBoxColumn.DefaultCellStyle = style19;
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            style20.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.amountDataGridViewTextBoxColumn.DefaultCellStyle = style20;
            this.amountDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 80;
            this.bedehkarDataGridViewCheckBoxColumn.DataPropertyName = "Bedehkar";
            style21.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style21.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style21.NullValue = false;
            this.bedehkarDataGridViewCheckBoxColumn.DefaultCellStyle = style21;
            this.bedehkarDataGridViewCheckBoxColumn.HeaderText = "بدهکار";
            this.bedehkarDataGridViewCheckBoxColumn.Name = "bedehkarDataGridViewCheckBoxColumn";
            this.bedehkarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bedehkarDataGridViewCheckBoxColumn.Width = 0x37;
            this.bestankarDataGridViewCheckBoxColumn.DataPropertyName = "Bestankar";
            style22.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style22.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style22.NullValue = false;
            this.bestankarDataGridViewCheckBoxColumn.DefaultCellStyle = style22;
            this.bestankarDataGridViewCheckBoxColumn.HeaderText = "بستانکار";
            this.bestankarDataGridViewCheckBoxColumn.Name = "bestankarDataGridViewCheckBoxColumn";
            this.bestankarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bestankarDataGridViewCheckBoxColumn.Width = 0x41;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            style23.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date1DataGridViewTextBoxColumn.DefaultCellStyle = style23;
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            style24.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.forBDataGridViewTextBoxColumn.DefaultCellStyle = style24;
            this.forBDataGridViewTextBoxColumn.HeaderText = "بابت";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.Width = 300;
            this.vosoolDataGridViewCheckBoxColumn.DataPropertyName = "Vosool";
            style25.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style25.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style25.NullValue = false;
            this.vosoolDataGridViewCheckBoxColumn.DefaultCellStyle = style25;
            this.vosoolDataGridViewCheckBoxColumn.HeaderText = "وصول";
            this.vosoolDataGridViewCheckBoxColumn.Name = "vosoolDataGridViewCheckBoxColumn";
            this.vosoolDataGridViewCheckBoxColumn.ReadOnly = true;
            this.date2DataGridViewTextBoxColumn.DataPropertyName = "Date_2";
            style26.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date2DataGridViewTextBoxColumn.DefaultCellStyle = style26;
            this.date2DataGridViewTextBoxColumn.HeaderText = "تاریخ وصول";
            this.date2DataGridViewTextBoxColumn.Name = "date2DataGridViewTextBoxColumn";
            this.date2DataGridViewTextBoxColumn.ReadOnly = true;
            this.ID_Essential.DataPropertyName = "ID_Essential";
            this.ID_Essential.HeaderText = "کد اختصاصی";
            this.ID_Essential.Name = "ID_Essential";
            this.ID_Essential.ReadOnly = true;
            this.dgv_SalesCom_3.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_3.Name = "dgv_SalesCom";
            this.dgv_SalesCom_4.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_4.Name = "dgv_SalesCom";
            this.dgv_SalesCom_5.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_5.Name = "dgv_SalesCom";
            this.dgv_Ctm_1.Item = this.dgv_Ctm;
            this.dgv_Ctm_1.Name = "dgv_Ctm";
            this.dgv_SalesCom_6.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_6.Name = "dgv_SalesCom";
            this.dgv_SalesCom_7.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_7.Name = "dgv_SalesCom";
            this.dgv_SalesCom_8.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_8.Name = "dgv_SalesCom";
            this.dgv_SalesCom_9.Item = this.dgv_SalesCom;
            this.dgv_SalesCom_9.Name = "dgv_SalesCom";
            this.txt_bedehkar.BackColor = Color.MintCream;
            this.txt_bedehkar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bedehkar.Location = new Point(0x3a8, 0x2b);
            this.txt_bedehkar.Name = "txt_bedehkar";
            this.txt_bedehkar.ReadOnly = true;
            this.txt_bedehkar.Size = new Size(0x97, 30);
            this.txt_bedehkar.TabIndex = 0x48;
            this.txt_bedehkar.TabStop = false;
            this.txt_bedehkar.Text = "0";
            this.txt_bedehkar.TextAlign = HorizontalAlignment.Center;
            this.txt_bedehkar.TextChanged += new EventHandler(this.txt_bedehkar_TextChanged);
            this.txt_bestankar.BackColor = Color.MintCream;
            this.txt_bestankar.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_bestankar.Location = new Point(0x3a8, 0x56);
            this.txt_bestankar.Name = "txt_bestankar";
            this.txt_bestankar.ReadOnly = true;
            this.txt_bestankar.Size = new Size(0x97, 30);
            this.txt_bestankar.TabIndex = 0x4d;
            this.txt_bestankar.TabStop = false;
            this.txt_bestankar.Text = "0";
            this.txt_bestankar.TextAlign = HorizontalAlignment.Center;
            this.txt_bestankar.TextChanged += new EventHandler(this.txt_bestankar_TextChanged);
            this.txt_kolnatijeh.BackColor = Color.MintCream;
            this.txt_kolnatijeh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_kolnatijeh.Location = new Point(0x3a8, 130);
            this.txt_kolnatijeh.Name = "txt_kolnatijeh";
            this.txt_kolnatijeh.ReadOnly = true;
            this.txt_kolnatijeh.Size = new Size(0x97, 30);
            this.txt_kolnatijeh.TabIndex = 0x4e;
            this.txt_kolnatijeh.TabStop = false;
            this.txt_kolnatijeh.Text = "0";
            this.txt_kolnatijeh.TextAlign = HorizontalAlignment.Center;
            this.txt_kolnatijeh.TextChanged += new EventHandler(this.txt_kolnatijeh_TextChanged);
            this.lbl_makhfi1.BackColor = Color.Lavender;
            this.lbl_makhfi1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_makhfi1.ForeColor = Color.Red;
            this.lbl_makhfi1.Location = new Point(0x18c, 0x98);
            this.lbl_makhfi1.Name = "lbl_makhfi1";
            this.lbl_makhfi1.Size = new Size(0x6f, 0x1a);
            this.lbl_makhfi1.TabIndex = 80;
            this.lbl_makhfi1.Text = "لطفا منتظر بمانید";
            this.lbl_makhfi1.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_makhfi1.Visible = false;
            this.lbl_Wait.BackColor = Color.Lavender;
            this.lbl_Wait.Font = new Font("B Mitra", 15f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Wait.ForeColor = Color.MediumBlue;
            this.lbl_Wait.Location = new Point(0x119, 0x91);
            this.lbl_Wait.Name = "lbl_Wait";
            this.lbl_Wait.Size = new Size(340, 0x69);
            this.lbl_Wait.TabIndex = 0x4f;
            this.lbl_Wait.Text = "انجام محاسبات...";
            this.lbl_Wait.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_Wait.Visible = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.gclass9_0.ClearBeforeFill = true;
            this.bedehkar_BestankarTableAdapter_0.ClearBeforeFill = true;
            this.customersTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x387, 0x1ac);
            base.Controls.Add(this.lbl_makhfi1);
            base.Controls.Add(this.lbl_Wait);
            base.Controls.Add(this.dgv_ctm1);
            base.Controls.Add(this.dgv_hesabdaftari);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.txt_kolnatijeh);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.txt_bestankar);
            base.Controls.Add(this.txt_bedehkar);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_HesabCtmAll";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش کلی بدهکاران و بستانکاران";
            base.FormClosing += new FormClosingEventHandler(this.Frm_HesabCtmAll_FormClosing);
            base.Load += new EventHandler(this.Frm_HesabCtmAll_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_HesabCtmAll_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.dgv_sms).EndInit();
            this.radButton3.EndInit();
            this.radButton2.EndInit();
            this.radButton1.EndInit();
            ((ISupportInitialize) this.dgv_SalesCom).EndInit();
            this.btn_Gozaresh.EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_search.EndInit();
            ((ISupportInitialize) this.dgv_ctm1).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.dgv_hesabdaftari).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.groupBox5.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void labelX1_Click(object sender, EventArgs e)
        {
        }

        private void lbl_natijeh_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_1.Dispose();
                this.stiReport_1.Load(Application.StartupPath + @"\Reportgozaresh1.mrt");
                this.stiReport_1.RegData(this.databaseDataSet_0.Bedehkar_Bestankar);
                this.stiReport_1.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void method_0(object sender, EventArgs e)
        {
            try
            {
                int index = 0;
                if (this.dgv_hesabdaftari.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از موارد را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    index = this.dgv_hesabdaftari.SelectedRows[0].Index;
                    string str = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[0].Value);
                    string str2 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[1].Value);
                    string str3 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[2].Value);
                    string str4 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[5].Value);
                    string str5 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[4].Value);
                    string str6 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[6].Value);
                    string str7 = System.Convert.ToString(this.dgv_hesabdaftari.CurrentRow.Cells[3].Value);
                    Frm_Hesabdaftarinew hesabdaftarinew2 = new Frm_Hesabdaftarinew {
                        Datactmid1 = str2,
                        Dataradifid = str,
                        Dataamountbedeh = str4,
                        Databestankar = str5,
                        Datadiscrip = str7,
                        String_0 = str6,
                        Dataclearclass1 = 1,
                        Datactmname1 = str3,
                        Dataupdate1 = 1
                    };
                    hesabdaftarinew2.ShowDialog();
                    try
                    {
                        if (this.chkbox_date.Checked)
                        {
                            string text = this.date_start.Text;
                            string str9 = this.date_end.Text;
                            try
                            {
                                SqlConnection connection = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand selectCommand = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' And Text1 BETWEEN '" + text + "' And '" + str9 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection
                                };
                                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                                DataTable dataTable = new DataTable();
                                connection.Open();
                                adapter.Fill(dataTable);
                                connection.Close();
                                this.dgv_hesabdaftari.DataSource = dataTable;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter.Fill(this.databaseDataSet_0.ZTabel2);
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                {
                                    double num2 = 0.0;
                                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num2 += System.Convert.ToDouble(row.Cells[5].Value);
                                    }
                                    this.txt_Totalbedehkari.Text = num2.ToString();
                                    double num3 = 0.0;
                                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num3 += System.Convert.ToDouble(row2.Cells[4].Value);
                                    }
                                    this.txt_Totalbestan.Text = num3.ToString();
                                    double num4 = num2 - num3;
                                    if (num4 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num4.ToString();
                                        this.lbl_natijeh.Text = "ریال بدهکار است";
                                    }
                                    if (num4 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num4 * -1.0).ToString();
                                        this.lbl_natijeh.Text = "ریال بستانکار است";
                                    }
                                }
                                else
                                {
                                    this.txt_Totalbedehkari.Text = "0";
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = "0";
                                }
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message + "برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        else
                        {
                            try
                            {
                                SqlConnection connection2 = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                SqlCommand command2 = new SqlCommand {
                                    CommandText = "select * from ZTabel2 where Number1= '" + Class1.string_12 + "' ",
                                    CommandType = CommandType.Text,
                                    Connection = connection2
                                };
                                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                                DataTable table2 = new DataTable();
                                connection2.Open();
                                adapter2.Fill(table2);
                                connection2.Close();
                                this.dgv_hesabdaftari.DataSource = table2;
                                this.databaseDataSet_0.ZTabel2.Clear();
                                adapter2.Fill(this.databaseDataSet_0.ZTabel2);
                                this.dgv_hesabdaftari.Sort(this.dgv_hesabdaftari.Columns[0], ListSortDirection.Ascending);
                                if (this.dgv_hesabdaftari.SelectedRows.Count > 0)
                                {
                                    double num5 = 0.0;
                                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num5 += System.Convert.ToDouble(row3.Cells[5].Value);
                                    }
                                    this.txt_Totalbedehkari.Text = num5.ToString();
                                    double num6 = 0.0;
                                    foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_hesabdaftari.Rows)
                                    {
                                        num6 += System.Convert.ToDouble(row4.Cells[4].Value);
                                    }
                                    this.txt_Totalbestan.Text = num6.ToString();
                                    double num7 = num5 - num6;
                                    if (num7 >= 0.0)
                                    {
                                        this.txt_Natijeh.Text = num7.ToString();
                                        this.lbl_natijeh.Text = "ریال بدهکار است";
                                    }
                                    if (num7 < 0.0)
                                    {
                                        this.txt_Natijeh.Text = (num7 * -1.0).ToString();
                                        this.lbl_natijeh.Text = "ریال بستانکار است";
                                    }
                                }
                                else
                                {
                                    this.txt_Totalbedehkari.Text = "0";
                                    this.txt_Totalbestan.Text = "0";
                                    this.txt_Natijeh.Text = "0";
                                }
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات-");
                        base.Close();
                    }
                }
                try
                {
                    this.dgv_hesabdaftari.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private string method_1(string string_0)
        {
            byte[] bytes = new UTF8Encoding().GetBytes(string_0);
            MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
            return Regex.Replace(BitConverter.ToString(provider.ComputeHash(bytes)), "-", "").ToLower();
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                string str = System.Convert.ToString(this.dgv_hesabdaftari.Rows[0].Cells[1].Value);
                this.class2_0.method_5("SELECT FName + ' ' + LName AS Fullname FROM Customers where id= N'" + str + "'");
                this.class2_0.method_5("SELECT TPhone FROM Customers where id= N'" + str + "'");
                string str2 = this.label8.Text + " " + this.txt_Natijeh.Text + " " + this.lbl_natijeh.Text;
                new Class13.Class14().method_0("update ZTabel1 set Longtext4= N'" + str2 + "' WHERE ID= 1 ");
                SqlConnection connection = new SqlConnection {
                    ConnectionString = Class2.string_1
                };
                SqlCommand selectCommand = new SqlCommand {
                    CommandText = "select * from ZTabel1 where ID = 1 ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                connection.Close();
                SqlCommand command2 = new SqlCommand {
                    CommandText = "select * from Bedehkar_Bestankar where Ctm_ID Like '" + str + "' ",
                    CommandType = CommandType.Text,
                    Connection = connection
                };
                SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                DataTable table2 = new DataTable();
                connection.Open();
                adapter2.Fill(table2);
                connection.Close();
                this.databaseDataSet_0.ZTabel1.Clear();
                adapter.Fill(this.databaseDataSet_0.ZTabel1);
                this.databaseDataSet_0.Bedehkar_Bestankar.Clear();
                adapter2.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                try
                {
                    this.stiReport_1.Dispose();
                    this.stiReport_1.Load(Application.StartupPath + @"\Reportgozaresh1.mrt");
                    this.stiReport_1.RegData(this.databaseDataSet_0.Bedehkar_Bestankar);
                    this.stiReport_1.Show();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            catch
            {
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            this.lbl_makhfi1.Visible = true;
            this.lbl_Wait.Visible = true;
            if (this.dgv_SalesCom.RowCount > 0)
            {
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    double num = 0.0;
                    double num2 = 0.0;
                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_SalesCom.Rows)
                    {
                        num2 += System.Convert.ToDouble(row.Cells[5].Value);
                        num += System.Convert.ToDouble(row.Cells[6].Value);
                    }
                    this.txt_bedehkar.Text = num2.ToString();
                    this.txt_bestankar.Text = num.ToString();
                    double num3 = num2 - num;
                    if (num3 < 0.0)
                    {
                        num3 *= -1.0;
                    }
                    this.txt_kolnatijeh.Text = num3.ToString();
                    DataTable table = new DataTable();
                    table.Columns.Add("ctmid01");
                    table.Columns.Add("ctmname01");
                    table.Columns.Add("ctmphone01");
                    table.Columns.Add("ctmaddress01");
                    table.Columns.Add("bedehkar01");
                    table.Columns.Add("bestankar01");
                    DataRow row2 = null;
                    foreach (DataGridViewRow row3 in (IEnumerable) this.dgv_SalesCom.Rows)
                    {
                        row2 = table.NewRow();
                        row2["ctmid01"] = row3.Cells["ctmid01"].Value;
                        row2["ctmname01"] = row3.Cells["ctmname01"].Value;
                        row2["ctmphone01"] = row3.Cells["ctmphone01"].Value;
                        row2["ctmaddress01"] = row3.Cells["ctmaddress01"].Value;
                        row2["bedehkar01"] = row3.Cells["bedehkar01"].Value;
                        row2["bestankar01"] = row3.Cells["bestankar01"].Value;
                        table.Rows.Add(row2);
                    }
                    DataSet set = new DataSet();
                    if ((table != null) && (table.Rows.Count > 0))
                    {
                        set.Tables.Add(table);
                    }
                    this.stiReport_0.Dispose();
                    this.stiReport_0.Load(Application.StartupPath + @"\HesabCtmAll.mrt");
                    (this.stiReport_0.GetComponentByName("txt_bedehkar") as StiText).Text = this.txt_bedehkar.Text;
                    (this.stiReport_0.GetComponentByName("txt_bestankar") as StiText).Text = this.txt_bestankar.Text;
                    (this.stiReport_0.GetComponentByName("txt_natijeh") as StiText).Text = this.txt_kolnatijeh.Text;
                    (this.stiReport_0.GetComponentByName("txt_date01") as StiText).Text = this.txt_Date.Text;
                    this.stiReport_0.RegData(table);
                    this.stiReport_0.Show();
                    this.Cursor = Cursors.Arrow;
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    base.Close();
                }
                this.lbl_makhfi1.Visible = false;
                this.lbl_Wait.Visible = false;
            }
            else
            {
                this.lbl_makhfi1.Visible = false;
                this.lbl_Wait.Visible = false;
                MessageBox.Show("موردی برای ساخت و مشاهده گزارش وجود ندارد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void radButton3_Click(object sender, EventArgs e)
        {
            int num = 0;
            for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
            {
                if ((this.dgv_SalesCom.RowCount > 0) && System.Convert.ToBoolean(this.dgv_SalesCom.Rows[i].Cells[0].Value))
                {
                    num++;
                }
            }
            if (num <= 0)
            {
                MessageBox.Show("هیچ موردی برای ارسال پیامک انتخاب نشده است", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.lbl_makhfi1.Text = "در حال ارسال پیام...";
                this.lbl_makhfi1.Visible = true;
                this.lbl_Wait.Visible = true;
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    DataTable table = new DataTable();
                    table.Columns.Add("ctmid01");
                    table.Columns.Add("ctmname01");
                    table.Columns.Add("ctmphone01");
                    table.Columns.Add("ctmaddress01");
                    table.Columns.Add("bedehkar01");
                    table.Columns.Add("bestankar01");
                    DataRow row = null;
                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_SalesCom.Rows)
                    {
                        if (System.Convert.ToBoolean(row2.Cells["entekhab"].Value))
                        {
                            row = table.NewRow();
                            row["ctmid01"] = row2.Cells["ctmid01"].Value;
                            row["ctmname01"] = row2.Cells["ctmname01"].Value;
                            row["ctmphone01"] = row2.Cells["ctmphone01"].Value;
                            row["ctmaddress01"] = row2.Cells["ctmaddress01"].Value;
                            row["bedehkar01"] = row2.Cells["bedehkar01"].Value;
                            row["bestankar01"] = row2.Cells["bestankar01"].Value;
                            table.Rows.Add(row);
                        }
                    }
                    DataSet set = new DataSet();
                    if ((table != null) && (table.Rows.Count > 0))
                    {
                        set.Tables.Add(table);
                    }
                    string str = "0";
                    this.dgv_sms.DataSource = set.Tables[0];
                    (this.dgv_sms.DataSource as DataTable).DefaultView.RowFilter = string.Format("bedehkar01 > '{0}'", str);
                    this.Refresh();
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    return;
                }
                try
                {
                    this.Cursor = Cursors.WaitCursor;
                    bool flag = false;
                    try
                    {
                        flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
                    }
                    catch
                    {
                        flag = false;
                    }
                    if (!flag)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show("وب سرویس فعال نیست-برای فعال سازی وب سرویس به قسمت تنظیمات وب سرویس مراجعه کنید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.lbl_makhfi1.Text = "انجام محاسبات...";
                        this.lbl_makhfi1.Visible = false;
                        this.lbl_Wait.Visible = false;
                        return;
                    }
                    if (this.dgv_sms.Rows.Count <= 0)
                    {
                        MessageBox.Show("سفارشی برای ارسال پیامک وجود ندارد");
                        this.lbl_makhfi1.Text = "انجام محاسبات...";
                        this.lbl_makhfi1.Visible = false;
                        this.lbl_Wait.Visible = false;
                        return;
                    }
                    double num4 = (this.dgv_sms.Rows.Count * 2) * 150;
                    string from = "";
                    string signature = "";
                    string password = "";
                    string str5 = "";
                    from = this.class2_0.method_5("SELECT Text1 FROM ZTabel1 where ID = 1");
                    signature = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                    password = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                    string newValue = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                    string str7 = this.class2_0.method_5("SELECT Shop_Phone FROM Shop where ID = 1");
                    string str8 = "سلام\r\nمشتری گرامی {نام مشتری} لطفا جهت پرداخت مانده حساب خود به {نام تعمیرگاه} مراجعه نمایید.\r\nمانده حساب شما: {مانده حساب} ریال\r\nتلفن: {تلفن تعمیرگاه}";
                    if (password == "parsgreensms")
                    {
                        try
                        {
                            Dns.GetHostEntry("www.parsgreen.com");
                            goto Label_0504;
                        }
                        catch
                        {
                            MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                            this.lbl_makhfi1.Text = "انجام محاسبات...";
                            this.lbl_makhfi1.Visible = false;
                            this.lbl_Wait.Visible = false;
                            return;
                        }
                    }
                    try
                    {
                        Dns.GetHostEntry("www.parsasms.com");
                    }
                    catch
                    {
                        MessageBox.Show("ارتباط با اینترنت برقرار نیست-پیامک ارسال نشد");
                        this.lbl_makhfi1.Text = "انجام محاسبات...";
                        this.lbl_makhfi1.Visible = false;
                        this.lbl_Wait.Visible = false;
                        return;
                    }
                Label_0504:
                    try
                    {
                        this.Cursor = Cursors.WaitCursor;
                        string username = signature;
                        string str10 = password;
                        double credit = 0.0;
                        if (password == "parsgreensms")
                        {
                            this.Cursor = Cursors.WaitCursor;
                            credit = new ProfileService().GetCredit(signature);
                        }
                        else
                        {
                            credit = new v2().GetCredit(username, str10);
                        }
                        if (credit < num4)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("اعتبار شما برای ارسال پیامک کافی نیست");
                            this.lbl_makhfi1.Text = "انجام محاسبات...";
                            this.lbl_makhfi1.Visible = false;
                            this.lbl_Wait.Visible = false;
                            return;
                        }
                    }
                    catch (Exception exception2)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show(exception2.Message + "\r\nخطا در برقراری ارتباط با مرکز-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                        this.lbl_makhfi1.Text = "انجام محاسبات...";
                        this.lbl_makhfi1.Visible = false;
                        this.lbl_Wait.Visible = false;
                        return;
                    }
                    try
                    {
                        string str11 = "";
                        string str12 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Activation", "Smsactivetion").ToString();
                        string str13 = "";
                        try
                        {
                            this.tinyPlusCtrl_0.FindFirstTPlus("82B3DCC8F31A1C226788B332EEA46775", "F45CA2416C044E34D3FEA8C2586B164252701F3AABA35904236A6218C7E28F17BD5807D648E8979850C40E2DC80D433BCAE9", "5EDAAC91F6CA08E89FC62ECE701BD66D13BB465B2D3D2FF4D52929CB96C16B890B42CDB6CEF8193EB3630D786B804EA0C9F6");
                            if (this.tinyPlusCtrl_0.GetTPlusErrorCode().ToString() == "0")
                            {
                                string[] strArray2 = new string[] { 
                                    "124634C7E2F030BA5904", "7E762CCBF63121E18CAB", "59CB1732D188AC466500", "2557D3FE9DC252F09FBA", "245838E7E83343D5F083", "C74FF590BF55C7032ECD", "D828969944024A32D1FC", "244CD2F19C274FD5F09F", "DA5288B7527E762CCBF6", "1C54CAE994092BC7E281", "7EE62C3FCE143CC2E18C", "8F17BD5807082CC6E580", "BAF26A7D1866CE1433DE", "E64696B550C64EF493BE", "4CD47A19C4EC6CB65564", "B49C62012C786C36D5F0",
                                    "C61ED88796244CD2F19C", "ADA75B06253A32E897B2", "401C0A29381A02E483AE", "48AC0625C0371FE580AF"
                                };
                                string[] strArray4 = new string[] { 
                                    "7246A0D502A2EA7C21CE", "0707C5B49FBEB67E7158", "A11B776449E7D3B19C7F", "D70D99B65F36CE7899BE", "DF03EBB6CBDA1288B36A", "8606A8536E077DC9E68F", "174FE1F0C39D6D7DE8DB", "8373DDC83BE60688B34E", "79F95B66110707C5B49F", "C6068CB15E513B2714F9", "0777C5E0B79383EDD84B", "2ECE701BD66753311CFF", "6CAC2C3DEA5ECE80A9D6", "01A9E1CCAFBE4EE00936", "F6863CE18E0B93C1ACA3", "F3234DB8AB7793412C0F",
                                    "7DBD8B564D8373DDC83B", "6A6C08DB02D9D9BB4671", "F2CECCF10A7A8AF01946", "A7D3715C3FD6B6B8637E"
                                };
                                int index = new Random().Next(20);
                                if (this.tinyPlusCtrl_0.GetTPlusQuery(strArray2[index]) == strArray4[index])
                                {
                                    str13 = this.tinyPlusCtrl_0.GetTPlusData(EnumTPlusData.TPLUS_SERIALNUMBER).ToString().Replace("-", string.Empty).Trim();
                                }
                                goto Label_089E;
                            }
                            MessageBox.Show("Error SMS HLock Activation");
                            Application.Exit();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Error SMS2 HLock Activation");
                            Application.Exit();
                        }
                        return;
                    Label_089E:
                        try
                        {
                            string str16 = "dg(*--0./)@#fgs|!,<>?Zdt%%^gsd _sadfg" + str13.Replace("-", string.Empty).Trim();
                            string str17 = this.method_1(str16);
                            str11 = string.Join<char>("", str17.ToCharArray().Where<char>(new Func<char, bool>(char.IsDigit)));
                            if (str11.Length > 12)
                            {
                                str11 = str11.Substring(0, 12);
                            }
                        }
                        catch
                        {
                        }
                        if (str12 != str11)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("شما مجاز به ارسال پیامک نیستید.فعال سازی ماژول ارسال پیامک معتبر نیست.با پشتیبانی نرم افزار تماس بگیرید");
                            this.lbl_makhfi1.Text = "انجام محاسبات...";
                            this.lbl_makhfi1.Visible = false;
                            this.lbl_Wait.Visible = false;
                            return;
                        }
                    }
                    catch (Exception)
                    {
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show("شما مجاز به ارسال پیامک نیستید.فعال سازی ماژول ارسال پیامک معتبر نیست.با پشتیبانی نرم افزار تماس بگیرید.خطای2");
                        this.lbl_makhfi1.Text = "انجام محاسبات...";
                        this.lbl_makhfi1.Visible = false;
                        this.lbl_Wait.Visible = false;
                        return;
                    }
                    string text = "";
                    int num8 = 0;
                    while (true)
                    {
                        if (num8 >= this.dgv_sms.Rows.Count)
                        {
                            break;
                        }
                        string str19 = "";
                        string str20 = "";
                        str19 = System.Convert.ToString(this.dgv_sms.Rows[num8].Cells[1].Value);
                        str5 = System.Convert.ToString(this.dgv_sms.Rows[num8].Cells[2].Value);
                        str20 = System.Convert.ToString(this.dgv_sms.Rows[num8].Cells[4].Value);
                        text = str8;
                        try
                        {
                            string[] senderNumbers = new string[] { from };
                            string[] to = new string[] { str5 };
                            text = text.Replace("{نام مشتری}", str19).Replace("{نام تعمیرگاه}", newValue).Replace("{مانده حساب}", str20).Replace("{تلفن تعمیرگاه}", str7);
                            string[] messageBodies = new string[] { text };
                            DateTime now = DateTime.Now;
                            string[] sendDate = new string[] { System.Convert.ToString(ConvertDatetimeToUnixTimeStamp(now, 0)) };
                            if (password == "parsgreensms")
                            {
                                SendSMS dsms = new SendSMS();
                                int success = 0;
                                string[] retStr = null;
                                dsms.SendGroupSMS(signature, from, to, text, false, string.Empty, ref success, ref retStr);
                            }
                            else
                            {
                                new v2().SendSMS(signature, password, senderNumbers, to, messageBodies, sendDate, null, null);
                                messageBodies = new string[] { "" };
                            }
                            if (num8 == (this.dgv_sms.Rows.Count - 1))
                            {
                                this.Cursor = Cursors.Arrow;
                                this.lbl_makhfi1.Text = "انجام محاسبات...";
                                this.lbl_makhfi1.Visible = false;
                                this.lbl_Wait.Visible = false;
                                MessageBox.Show("پیام ها با موفقیت ارسال شد");
                            }
                        }
                        catch (Exception exception3)
                        {
                            this.lbl_makhfi1.Text = "انجام محاسبات...";
                            this.lbl_makhfi1.Visible = false;
                            this.lbl_Wait.Visible = false;
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception3.Message + "\r\nخطا در برقراری ارتباط با وب سرویس ارسال پیامک-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                        }
                        num8++;
                    }
                    this.lbl_makhfi1.Text = "انجام محاسبات...";
                    this.lbl_makhfi1.Visible = false;
                    this.lbl_Wait.Visible = false;
                }
                catch (Exception exception4)
                {
                    MessageBox.Show(exception4.Message + "خطای غیرمنتظره999286537");
                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.textBox1.Text != string.Empty)
                {
                    this.textBox1.Text = string.Format("{0:N0}", double.Parse(this.textBox1.Text.Replace(",", "")));
                    this.textBox1.Select(this.textBox1.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_bedehkar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bedehkar.Text != string.Empty)
                {
                    this.txt_bedehkar.Text = string.Format("{0:N0}", double.Parse(this.txt_bedehkar.Text.Replace(",", "")));
                    this.txt_bedehkar.Select(this.txt_bedehkar.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_bestankar_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_bestankar.Text != string.Empty)
                {
                    this.txt_bestankar.Text = string.Format("{0:N0}", double.Parse(this.txt_bestankar.Text.Replace(",", "")));
                    this.txt_bestankar.Select(this.txt_bestankar.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_kolnatijeh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_kolnatijeh.Text != string.Empty)
                {
                    this.txt_kolnatijeh.Text = string.Format("{0:N0}", double.Parse(this.txt_kolnatijeh.Text.Replace(",", "")));
                    this.txt_kolnatijeh.Select(this.txt_kolnatijeh.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Natijeh_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Natijeh.Text != string.Empty)
                {
                    this.txt_Natijeh.Text = string.Format("{0:N0}", double.Parse(this.txt_Natijeh.Text.Replace(",", "")));
                    this.txt_Natijeh.Select(this.txt_Natijeh.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Totalbedehkari_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Totalbedehkari.Text != string.Empty)
                {
                    this.txt_Totalbedehkari.Text = string.Format("{0:N0}", double.Parse(this.txt_Totalbedehkari.Text.Replace(",", "")));
                    this.txt_Totalbedehkari.Select(this.txt_Totalbedehkari.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Totalbestan_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Totalbestan.Text != string.Empty)
                {
                    this.txt_Totalbestan.Text = string.Format("{0:N0}", double.Parse(this.txt_Totalbestan.Text.Replace(",", "")));
                    this.txt_Totalbestan.Select(this.txt_Totalbestan.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

