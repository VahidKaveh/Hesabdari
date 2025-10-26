namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_MonthReport1 : Form
    {
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn barcodeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn bestankaramountDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private DataGridViewTextBoxColumn brdSerialDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn brivObprtJ;
        private RadButton btn_Exit;
        private RadButton btn_gozaresh;
        private RadButton btn_nemoodar;
        private DataGridViewCheckBoxColumn chk11DataGridViewCheckBoxColumn;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn codebestankarDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comCostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn componentDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comTPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comTSPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comTSPriceDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmidDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmPhoneDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridView dataGridView1;
        private DateTimeSelector dateTimeSelector1;
        private DataGridViewCheckBoxColumn deliveredDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn deliveredDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private DataGridView dgv_faktable;
        private DataGridView dgv_fast;
        private DataGridView dgv_gozaresh;
        private DataGridView dgv_order;
        private DataGridViewTextBoxColumn dtmvImgpno;
        private DataGridViewCheckBoxColumn EjhqzHjcqB;
        private FaktorTabelTableAdapter faktorTabelTableAdapter_0;
        private DataGridViewTextBoxColumn FbyqLnJoJd;
        private DataGridViewTextBoxColumn fPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn fPriceDataGridViewTextBoxColumn1;
        private GClass6 gclass6_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private DataGridViewTextBoxColumn guarantycomDataGridViewTextBoxColumn;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn iDFakaloneDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDFaktorDataGridViewTextBoxColumn;
        private int int_0;
        private RadButton jjYljgNkxf;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label15;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label2;
        private Label label20;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private LaptopTableAdapter laptopTableAdapter_0;
        private Label lbl_makhfi1;
        private Label lbl_Wait;
        private DataGridViewTextBoxColumn longtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mandehDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn mobTypeDataGridViewTextBoxColumn;
        private Label mYclVavYbL;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn nashodDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn num12DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn num1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn num2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn num3DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn odYvsbOwbA;
        private DataGridViewTextBoxColumn oHyvdwPlwj;
        private DataGridViewCheckBoxColumn orderbackDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn place1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private ProgressBar progressBar1;
        private DataGridViewTextBoxColumn Radifa1;
        private DataGridViewTextBoxColumn radifDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn rCcostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn regTimeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn repairCostDataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn repairedDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn repairedDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn salesDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn salesDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn servicecostDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn servicesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn settypeDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sharha1;
        private DataGridViewTextBoxColumn soodgha1;
        private DataGridViewTextBoxColumn soodkha1;
        private DataGridViewTextBoxColumn soodta1;
        private StiReport stiReport_0;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_14;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn text3DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn text3DataGridViewTextBoxColumn2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn1;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn2;
        private DataGridViewCheckBoxColumn tick2DataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn tick2DataGridViewCheckBoxColumn1;
        private DataGridViewCheckBoxColumn TkBqSyfEuJ;
        private DataGridViewTextBoxColumn totalCostDataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox txt_Costs;
        private System.Windows.Forms.TextBox txt_counfastserv;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_Delorder;
        private System.Windows.Forms.TextBox txt_distamir;
        private System.Windows.Forms.TextBox txt_fastservam;
        private System.Windows.Forms.TextBox txt_hoghoogh;
        private System.Windows.Forms.TextBox txt_loos;
        private System.Windows.Forms.TextBox txt_NDelorder;
        private System.Windows.Forms.TextBox txt_NROrder;
        private System.Windows.Forms.TextBox txt_Profit;
        private System.Windows.Forms.TextBox txt_ROrder;
        private System.Windows.Forms.TextBox txt_SoodRpair;
        private System.Windows.Forms.TextBox txt_SoodSales;
        private System.Windows.Forms.TextBox txt_TOrder;
        private System.Windows.Forms.TextBox txt_TotalProfit;
        private System.Windows.Forms.TextBox txt_Year;
        private DataGridViewTextBoxColumn txt11DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txt123DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txt124DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txt12DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txt13DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn txtramzDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn typea1;
        private DataGridViewTextBoxColumn yjtqcJeLkp;
        private OrdersTableAdapter zcqvJaAgeV;
        private DataGridViewTextBoxColumn zJaqhAnBv0;

        public Frm_MonthReport1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_gozaresh_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_gozaresh.RowCount > 0)
                {
                    int num = 0;
                    while (num < this.dgv_gozaresh.Rows.Count)
                    {
                        this.dgv_gozaresh.Rows.Remove(this.dgv_gozaresh.Rows[0]);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات");
                this.int_0 = 0;
                return;
            }
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            double num5 = 0.0;
            string str = "";
            if (this.dgv_order.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in (IEnumerable) this.dgv_order.Rows)
                {
                    str = "دستگاه:" + row.Cells[13].Value.ToString() + "-کد سفارش:" + row.Cells[0].Value.ToString();
                    num2 = System.Convert.ToDouble(row.Cells[3].Value);
                    num3 = System.Convert.ToDouble(row.Cells[4].Value);
                    num4 = System.Convert.ToDouble(row.Cells[5].Value);
                    num5 = System.Convert.ToDouble(row.Cells[7].Value);
                    double num6 = num2 - num3;
                    double num7 = num4 - num5;
                    if ((num6 > 0.0) | (num7 > 0.0))
                    {
                        this.int_0++;
                        this.dgv_gozaresh.Rows.Add();
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "سفارش تعمیری";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = str;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = num6;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = "0";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = num7;
                    }
                }
            }
            if (this.dgv_fast.Rows.Count > 0)
            {
                foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_fast.Rows)
                {
                    str = row2.Cells[6].Value.ToString() + "-کد سفارش:" + row2.Cells[0].Value.ToString();
                    num2 = System.Convert.ToDouble(row2.Cells[1].Value);
                    if (num2 > 0.0)
                    {
                        this.int_0++;
                        this.dgv_gozaresh.Rows.Add();
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "خدمات فوری";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = str;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = "0";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = num2;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = "0";
                    }
                }
            }
            if (this.dataGridView1.Rows.Count > 0)
            {
                foreach (DataGridViewRow row3 in (IEnumerable) this.dataGridView1.Rows)
                {
                    str = "فاکتور شماره:" + row3.Cells[0].Value.ToString();
                    string str2 = row3.Cells[0].Value.ToString();
                    double num8 = System.Convert.ToDouble(row3.Cells[8].Value);
                    string str3 = this.class2_0.method_5("SELECT Sum(Com_TPPrice) FROM FaktorTabel where IDFaktor = '" + str2 + "'  ");
                    if ((str3 == "") | (str3 == null))
                    {
                        str3 = "0";
                    }
                    string str4 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where IDFaktor = '" + str2 + "'  ");
                    if ((str4 == "") | (str4 == null))
                    {
                        str4 = "0";
                    }
                    double num9 = (System.Convert.ToDouble(str3) - System.Convert.ToDouble(str4)) - num8;
                    if (num9 > 0.0)
                    {
                        this.int_0++;
                        this.dgv_gozaresh.Rows.Add();
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "فروش قطعه/کالا";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = str;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = "0";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = "0";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = num9;
                    }
                }
            }
            if (this.dgv_gozaresh.Rows.Count > 0)
            {
                double num10 = 0.0;
                double num11 = 0.0;
                double num12 = 0.0;
                foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_gozaresh.Rows)
                {
                    num10 += System.Convert.ToDouble(row4.Cells[3].Value);
                    num11 += System.Convert.ToDouble(row4.Cells[4].Value);
                    num12 += System.Convert.ToDouble(row4.Cells[5].Value);
                }
                if (((num10 > 0.0) | (num11 > 0.0)) | (num12 > 0.0))
                {
                    this.int_0++;
                    this.dgv_gozaresh.Rows.Add();
                    this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                    this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "***جمع کل***";
                    this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = "***جمع کل***";
                    this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = num10;
                    this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = num11;
                    this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = num12;
                }
                try
                {
                    if (this.dgv_gozaresh.RowCount > 0)
                    {
                        try
                        {
                            this.Cursor = Cursors.WaitCursor;
                            DataTable table = new DataTable();
                            table.Columns.Add("Radifa1");
                            table.Columns.Add("typea1");
                            table.Columns.Add("sharha1");
                            table.Columns.Add("soodta1");
                            table.Columns.Add("soodkha1");
                            table.Columns.Add("soodgha1");
                            DataRow row5 = null;
                            foreach (DataGridViewRow row6 in (IEnumerable) this.dgv_gozaresh.Rows)
                            {
                                row5 = table.NewRow();
                                row5["Radifa1"] = row6.Cells["Radifa1"].Value;
                                row5["typea1"] = row6.Cells["typea1"].Value;
                                row5["sharha1"] = row6.Cells["sharha1"].Value;
                                row5["soodta1"] = row6.Cells["soodta1"].Value;
                                row5["soodkha1"] = row6.Cells["soodkha1"].Value;
                                row5["soodgha1"] = row6.Cells["soodgha1"].Value;
                                table.Rows.Add(row5);
                            }
                            DataSet set = new DataSet();
                            if ((table != null) && (table.Rows.Count > 0))
                            {
                                set.Tables.Add(table);
                            }
                            string text = this.txt_Date.GetText("yyyy/MM/dd");
                            string str6 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                            this.stiReport_0.Dispose();
                            this.stiReport_0.Load(Application.StartupPath + @"\Soodriz.mrt");
                            (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = "صورتحساب سود تعمیرگاه از تاریخ " + text + "  تا تاریخ " + str6;
                            this.stiReport_0.RegData(table);
                            this.stiReport_0.Show();
                            this.Cursor = Cursors.Arrow;
                        }
                        catch (Exception exception2)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception2.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            base.Close();
                        }
                    }
                    goto Label_0D86;
                }
                catch (Exception exception3)
                {
                    MessageBox.Show(exception3.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    goto Label_0D86;
                }
            }
            MessageBox.Show("موردی برای ساخت گزارش وجود ندارد");
        Label_0D86:
            this.int_0 = 0;
        }

        private void btn_nemoodar_Click(object sender, EventArgs e)
        {
            try
            {
                this.lbl_makhfi1.Visible = true;
                this.lbl_Wait.Visible = true;
                this.jjYljgNkxf.Enabled = false;
                this.btn_nemoodar.Enabled = false;
                this.btn_Exit.Enabled = false;
                this.Refresh();
                this.Cursor = Cursors.WaitCursor;
                string str8 = this.txt_Year.Text + "/01/01";
                string str9 = this.txt_Year.Text + "/01/31";
                string str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                string str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num2 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                string str = System.Convert.ToString(num2);
                string str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                string str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                string str7 = System.Convert.ToString(str10);
                double num3 = 0.0;
                double num4 = 0.0;
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                double num5 = num3 - num4;
                string str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                string str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                double num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                string str5 = System.Convert.ToString(num6);
                string str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                string str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                double num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                string str6 = System.Convert.ToString(num7);
                double num8 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/02/01";
                str9 = this.txt_Year.Text + "/02/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num9 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num9);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num10 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/03/01";
                str9 = this.txt_Year.Text + "/03/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num11 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num11);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num12 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/04/01";
                str9 = this.txt_Year.Text + "/04/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num13 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num13);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num14 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/05/01";
                str9 = this.txt_Year.Text + "/05/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num15 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num15);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num16 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/06/01";
                str9 = this.txt_Year.Text + "/06/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num17 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num17);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num18 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/07/01";
                str9 = this.txt_Year.Text + "/07/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num19 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num19);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num20 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/08/01";
                str9 = this.txt_Year.Text + "/08/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num21 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num21);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num22 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/09/01";
                str9 = this.txt_Year.Text + "/09/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num23 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num23);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num24 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/10/01";
                str9 = this.txt_Year.Text + "/10/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num25 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num25);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num26 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/11/01";
                str9 = this.txt_Year.Text + "/11/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num27 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num27);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num28 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/12/01";
                str9 = this.txt_Year.Text + "/12/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num29 = System.Convert.ToDouble(str2) + System.Convert.ToDouble(str3);
                str = System.Convert.ToString(num29);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = System.Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (System.Convert.ToDouble(str4) + System.Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (System.Convert.ToDouble(str11) - System.Convert.ToDouble(str12)) + System.Convert.ToDouble(num5);
                str5 = System.Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = System.Convert.ToDouble(str13) - System.Convert.ToDouble(str14);
                str6 = System.Convert.ToString(num7);
                double num30 = (((System.Convert.ToDouble(str5) + System.Convert.ToDouble(str6)) + System.Convert.ToDouble(str7)) - System.Convert.ToDouble(str)) - System.Convert.ToDouble(str4);
                Frm_Chart chart2 = new Frm_Chart {
                    DataYear = this.txt_Year.Text,
                    finalsood1 = num8.ToString(),
                    finalsoodord2 = num10.ToString(),
                    finalsoodkhor3 = num12.ToString(),
                    finalsoodtir4 = num14.ToString(),
                    finalsoodmor5 = num16.ToString(),
                    finalsoodshah6 = num18.ToString(),
                    finalsoodmehr7 = num20.ToString(),
                    finalsoodaban8 = num22.ToString(),
                    finalsoodazar9 = num24.ToString(),
                    finalsooddey10 = num26.ToString(),
                    finalsoodbah11 = num28.ToString(),
                    finalsoodesf12 = num30.ToString()
                };
                chart2.ShowDialog();
                this.lbl_Wait.Visible = false;
                this.lbl_makhfi1.Visible = false;
                this.Cursor = Cursors.Arrow;
                this.jjYljgNkxf.Enabled = true;
                this.btn_nemoodar.Enabled = true;
                this.btn_Exit.Enabled = true;
                this.Refresh();
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void dgv_gozaresh_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 3) && (e.RowIndex != this.dgv_gozaresh.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_gozaresh.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_gozaresh.NewRowIndex))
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

        private void Frm_MonthReport1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_MonthReport1_Load(object sender, EventArgs e)
        {
            try
            {
                PersianCalendar calendar = new PersianCalendar();
                string str = "";
                str = calendar.GetYear(DateTime.Now).ToString();
                this.txt_Year.Text = str;
            }
            catch
            {
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_MonthReport1));
            this.groupBox1 = new GroupBox();
            this.progressBar1 = new ProgressBar();
            this.jjYljgNkxf = new RadButton();
            this.groupBox2 = new GroupBox();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.label13 = new Label();
            this.groupBox3 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label15 = new Label();
            this.groupBox8 = new GroupBox();
            this.btn_nemoodar = new RadButton();
            this.label19 = new Label();
            this.txt_Year = new System.Windows.Forms.TextBox();
            this.groupBox7 = new GroupBox();
            this.label12 = new Label();
            this.txt_hoghoogh = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.label6 = new Label();
            this.txt_Costs = new System.Windows.Forms.TextBox();
            this.txt_loos = new System.Windows.Forms.TextBox();
            this.groupBox6 = new GroupBox();
            this.txt_fastservam = new System.Windows.Forms.TextBox();
            this.label11 = new Label();
            this.txt_TotalProfit = new System.Windows.Forms.TextBox();
            this.txt_Profit = new System.Windows.Forms.TextBox();
            this.label20 = new Label();
            this.txt_SoodRpair = new System.Windows.Forms.TextBox();
            this.txt_SoodSales = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.label8 = new Label();
            this.label4 = new Label();
            this.groupBox5 = new GroupBox();
            this.label10 = new Label();
            this.txt_counfastserv = new System.Windows.Forms.TextBox();
            this.mYclVavYbL = new Label();
            this.txt_TOrder = new System.Windows.Forms.TextBox();
            this.txt_distamir = new System.Windows.Forms.TextBox();
            this.label18 = new Label();
            this.txt_Delorder = new System.Windows.Forms.TextBox();
            this.txt_NDelorder = new System.Windows.Forms.TextBox();
            this.txt_ROrder = new System.Windows.Forms.TextBox();
            this.label17 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.txt_NROrder = new System.Windows.Forms.TextBox();
            this.label1 = new Label();
            this.btn_Exit = new RadButton();
            this.lbl_Wait = new Label();
            this.lbl_makhfi1 = new Label();
            this.dgv_order = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.deliveredDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.deliveredDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.odYvsbOwbA = new DataGridViewTextBoxColumn();
            this.comCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.totalCostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comTSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.rCcostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicecostDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regTimeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mobTypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.brdSerialDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.servicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.repairedDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.repairedDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.dtmvImgpno = new DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.componentDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.place1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bestankaramountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.settypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.barcodeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.nashodDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.mandehDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.oHyvdwPlwj = new DataGridViewTextBoxColumn();
            this.orderbackDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.codebestankarDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt123DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt124DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.brivObprtJ = new DataGridViewTextBoxColumn();
            this.num12DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.chk11DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.txtramzDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.guarantycomDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.dgv_fast = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.longtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.zJaqhAnBv0 = new DataGridViewTextBoxColumn();
            this.tick2DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.ctmidDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.txt11DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt12DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.txt13DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.num1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.num2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.num3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.dgv_faktable = new DataGridView();
            this.iDDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.iDFaktorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comTPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comTSPriceDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.radifDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.FbyqLnJoJd = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.salesDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.iDFakaloneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
            this.tick2DataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
            this.richtext1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.text3DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.dgv_gozaresh = new DataGridView();
            this.Radifa1 = new DataGridViewTextBoxColumn();
            this.typea1 = new DataGridViewTextBoxColumn();
            this.sharha1 = new DataGridViewTextBoxColumn();
            this.soodta1 = new DataGridViewTextBoxColumn();
            this.soodkha1 = new DataGridViewTextBoxColumn();
            this.soodgha1 = new DataGridViewTextBoxColumn();
            this.btn_gozaresh = new RadButton();
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.ctmNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fPriceDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.TkBqSyfEuJ = new DataGridViewCheckBoxColumn();
            this.salesDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.text3DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.yjtqcJeLkp = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
            this.EjhqzHjcqB = new DataGridViewCheckBoxColumn();
            this.richtext1DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.zcqvJaAgeV = new OrdersTableAdapter();
            this.laptopTableAdapter_0 = new LaptopTableAdapter();
            this.faktorTabelTableAdapter_0 = new FaktorTabelTableAdapter();
            this.gclass6_0 = new GClass6();
            this.stiReport_0 = new StiReport();
            this.groupBox1.SuspendLayout();
            this.jjYljgNkxf.BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.btn_nemoodar.BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.btn_Exit.BeginInit();
            ((ISupportInitialize) this.dgv_order).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.dgv_fast).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.dgv_faktable).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.dgv_gozaresh).BeginInit();
            this.btn_gozaresh.BeginInit();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.progressBar1);
            this.groupBox1.Controls.Add(this.jjYljgNkxf);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(660, 0x84);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "انتخاب تاریخ";
            this.progressBar1.Location = new Point(8, 0x4e);
            this.progressBar1.MarqueeAnimationSpeed = 200;
            this.progressBar1.Maximum = 0x20;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new Size(0x112, 0x2d);
            this.progressBar1.Style = ProgressBarStyle.Continuous;
            this.progressBar1.TabIndex = 0x23;
            this.jjYljgNkxf.Cursor = Cursors.Hand;
            this.jjYljgNkxf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.jjYljgNkxf.Location = new Point(8, 0x1d);
            this.jjYljgNkxf.Name = "btn_mohasebe";
            this.jjYljgNkxf.Size = new Size(0x112, 0x2b);
            this.jjYljgNkxf.TabIndex = 7;
            this.jjYljgNkxf.Text = "انجام محاسبه";
            this.jjYljgNkxf.Click += new EventHandler(this.jjYljgNkxf_Click);
            this.groupBox2.Controls.Add(this.dateTimeSelector1);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Location = new Point(0x129, 70);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x163, 0x35);
            this.groupBox2.TabIndex = 0x22;
            this.groupBox2.TabStop = false;
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(0x5c, 0x12);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            this.dateTimeSelector1.Size = new Size(0x90, 0x1d);
            this.dateTimeSelector1.TabIndex = 0x2d;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0xf1, 0x15);
            this.label13.Name = "label13";
            this.label13.Size = new Size(50, 0x15);
            this.label13.TabIndex = 0x20;
            this.label13.Text = "تا تاریخ:";
            this.groupBox3.Controls.Add(this.txt_Date);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(0x129, 0x12);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x163, 0x34);
            this.groupBox3.TabIndex = 0x21;
            this.groupBox3.TabStop = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x5c, 0x13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x90, 0x1d);
            this.txt_Date.TabIndex = 0x2c;
            this.txt_Date.UsePersianFormat = true;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(240, 0x16);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.groupBox8.Controls.Add(this.btn_nemoodar);
            this.groupBox8.Controls.Add(this.label19);
            this.groupBox8.Controls.Add(this.txt_Year);
            this.groupBox8.Enabled = false;
            this.groupBox8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox8.Location = new Point(4, 6);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new Size(0xa9, 0x84);
            this.groupBox8.TabIndex = 8;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "نمودار سود خالص سالانه";
            this.groupBox8.Visible = false;
            this.btn_nemoodar.Cursor = Cursors.Hand;
            this.btn_nemoodar.Enabled = false;
            this.btn_nemoodar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_nemoodar.Location = new Point(40, 0x5c);
            this.btn_nemoodar.Name = "btn_nemoodar";
            this.btn_nemoodar.Size = new Size(0x59, 0x1f);
            this.btn_nemoodar.TabIndex = 9;
            this.btn_nemoodar.Text = "نمایش نمودار";
            this.btn_nemoodar.Visible = false;
            this.btn_nemoodar.Click += new EventHandler(this.btn_nemoodar_Click);
            this.label19.Enabled = false;
            this.label19.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(14, 0x1d);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x8a, 0x15);
            this.label19.TabIndex = 0x25;
            this.label19.Text = "سال مورد نظر را وارد نمایید";
            this.label19.Visible = false;
            this.txt_Year.Enabled = false;
            this.txt_Year.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Year.Location = new Point(0x2f, 0x38);
            this.txt_Year.Name = "txt_Year";
            this.txt_Year.Size = new Size(0x4b, 30);
            this.txt_Year.TabIndex = 8;
            this.txt_Year.Text = "1393";
            this.txt_Year.TextAlign = HorizontalAlignment.Center;
            this.txt_Year.Visible = false;
            this.txt_Year.KeyPress += new KeyPressEventHandler(this.txt_Year_KeyPress);
            this.groupBox7.Controls.Add(this.label12);
            this.groupBox7.Controls.Add(this.txt_hoghoogh);
            this.groupBox7.Controls.Add(this.label7);
            this.groupBox7.Controls.Add(this.label6);
            this.groupBox7.Controls.Add(this.txt_Costs);
            this.groupBox7.Controls.Add(this.txt_loos);
            this.groupBox7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox7.Location = new Point(8, 140);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0x14d, 0x87);
            this.groupBox7.TabIndex = 0x19;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "هزینه ها";
            this.label12.ForeColor = Color.DarkRed;
            this.label12.Location = new Point(0x97, 0x42);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0xab, 0x15);
            this.label12.TabIndex = 0x11;
            this.label12.Text = "حقوق و دستمزد پرسنل و تعمیرکار:";
            this.txt_hoghoogh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hoghoogh.Location = new Point(10, 0x3f);
            this.txt_hoghoogh.Name = "txt_hoghoogh";
            this.txt_hoghoogh.ReadOnly = true;
            this.txt_hoghoogh.Size = new Size(0x88, 30);
            this.txt_hoghoogh.TabIndex = 0x12;
            this.txt_hoghoogh.TabStop = false;
            this.txt_hoghoogh.TextAlign = HorizontalAlignment.Center;
            this.txt_hoghoogh.TextChanged += new EventHandler(this.txt_hoghoogh_TextChanged);
            this.label7.ForeColor = Color.DarkRed;
            this.label7.Location = new Point(0x95, 0x1f);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x63, 0x15);
            this.label7.TabIndex = 15;
            this.label7.Text = "هزینه های عمومی:";
            this.label6.ForeColor = Color.Red;
            this.label6.Location = new Point(0x97, 0x65);
            this.label6.Name = "label6";
            this.label6.Size = new Size(90, 0x15);
            this.label6.TabIndex = 13;
            this.label6.Text = "ضرر و زیان مالی:";
            this.txt_Costs.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Costs.Location = new Point(10, 0x1b);
            this.txt_Costs.Name = "txt_Costs";
            this.txt_Costs.ReadOnly = true;
            this.txt_Costs.Size = new Size(0x88, 30);
            this.txt_Costs.TabIndex = 0x10;
            this.txt_Costs.TabStop = false;
            this.txt_Costs.TextAlign = HorizontalAlignment.Center;
            this.txt_Costs.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.txt_loos.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_loos.Location = new Point(10, 0x62);
            this.txt_loos.Name = "txt_loos";
            this.txt_loos.ReadOnly = true;
            this.txt_loos.Size = new Size(0x88, 30);
            this.txt_loos.TabIndex = 14;
            this.txt_loos.TabStop = false;
            this.txt_loos.TextAlign = HorizontalAlignment.Center;
            this.txt_loos.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.groupBox6.Controls.Add(this.txt_fastservam);
            this.groupBox6.Controls.Add(this.label11);
            this.groupBox6.Controls.Add(this.txt_TotalProfit);
            this.groupBox6.Controls.Add(this.txt_Profit);
            this.groupBox6.Controls.Add(this.label20);
            this.groupBox6.Controls.Add(this.txt_SoodRpair);
            this.groupBox6.Controls.Add(this.txt_SoodSales);
            this.groupBox6.Controls.Add(this.label5);
            this.groupBox6.Controls.Add(this.label8);
            this.groupBox6.Controls.Add(this.label4);
            this.groupBox6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox6.Location = new Point(8, 0x119);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x14d, 0xc5);
            this.groupBox6.TabIndex = 0x1b;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "سود فروشگاه";
            this.txt_fastservam.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_fastservam.Location = new Point(10, 0x38);
            this.txt_fastservam.Name = "txt_fastservam";
            this.txt_fastservam.ReadOnly = true;
            this.txt_fastservam.Size = new Size(0x88, 30);
            this.txt_fastservam.TabIndex = 0x17;
            this.txt_fastservam.TabStop = false;
            this.txt_fastservam.TextAlign = HorizontalAlignment.Center;
            this.txt_fastservam.TextChanged += new EventHandler(this.txt_fastservam_TextChanged);
            this.label11.ForeColor = Color.DarkBlue;
            this.label11.Location = new Point(0x95, 0x3d);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x91, 0x15);
            this.label11.TabIndex = 0x16;
            this.label11.Text = "سود حاصل از خدمات فوری:";
            this.txt_TotalProfit.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_TotalProfit.Location = new Point(10, 0x7e);
            this.txt_TotalProfit.Name = "txt_TotalProfit";
            this.txt_TotalProfit.ReadOnly = true;
            this.txt_TotalProfit.Size = new Size(0x88, 30);
            this.txt_TotalProfit.TabIndex = 0x15;
            this.txt_TotalProfit.TabStop = false;
            this.txt_TotalProfit.TextAlign = HorizontalAlignment.Center;
            this.txt_TotalProfit.TextChanged += new EventHandler(this.txt_TotalProfit_TextChanged);
            this.txt_Profit.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Profit.Location = new Point(10, 160);
            this.txt_Profit.Name = "txt_Profit";
            this.txt_Profit.ReadOnly = true;
            this.txt_Profit.Size = new Size(0x88, 30);
            this.txt_Profit.TabIndex = 0x13;
            this.txt_Profit.TabStop = false;
            this.txt_Profit.TextAlign = HorizontalAlignment.Center;
            this.txt_Profit.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.label20.ForeColor = Color.Indigo;
            this.label20.Location = new Point(0x92, 0x83);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x69, 0x15);
            this.label20.TabIndex = 20;
            this.label20.Text = "درآمد کل فروشگاه:";
            this.txt_SoodRpair.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SoodRpair.Location = new Point(10, 0x15);
            this.txt_SoodRpair.Name = "txt_SoodRpair";
            this.txt_SoodRpair.ReadOnly = true;
            this.txt_SoodRpair.Size = new Size(0x88, 30);
            this.txt_SoodRpair.TabIndex = 10;
            this.txt_SoodRpair.TabStop = false;
            this.txt_SoodRpair.TextAlign = HorizontalAlignment.Center;
            this.txt_SoodRpair.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.txt_SoodSales.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SoodSales.Location = new Point(10, 0x5b);
            this.txt_SoodSales.Name = "txt_SoodSales";
            this.txt_SoodSales.ReadOnly = true;
            this.txt_SoodSales.Size = new Size(0x88, 30);
            this.txt_SoodSales.TabIndex = 11;
            this.txt_SoodSales.TabStop = false;
            this.txt_SoodSales.TextAlign = HorizontalAlignment.Center;
            this.txt_SoodSales.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.label5.ForeColor = Color.MediumBlue;
            this.label5.Location = new Point(0x97, 0x60);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x83, 0x15);
            this.label5.TabIndex = 6;
            this.label5.Text = "سود حاصل از فروش کالا:";
            this.label8.ForeColor = Color.DarkGreen;
            this.label8.Location = new Point(0x99, 0xa5);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x73, 0x15);
            this.label8.TabIndex = 0x11;
            this.label8.Text = "درآمد خالص فروشگاه:";
            this.label4.ForeColor = Color.DarkBlue;
            this.label4.Location = new Point(0x95, 0x1a);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x7a, 0x15);
            this.label4.TabIndex = 5;
            this.label4.Text = "سود حاصل از تعمیرات:";
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.txt_counfastserv);
            this.groupBox5.Controls.Add(this.mYclVavYbL);
            this.groupBox5.Controls.Add(this.txt_TOrder);
            this.groupBox5.Controls.Add(this.txt_distamir);
            this.groupBox5.Controls.Add(this.label18);
            this.groupBox5.Controls.Add(this.txt_Delorder);
            this.groupBox5.Controls.Add(this.txt_NDelorder);
            this.groupBox5.Controls.Add(this.txt_ROrder);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Controls.Add(this.txt_NROrder);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(0x15b, 140);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x13b, 0x152);
            this.groupBox5.TabIndex = 0x1a;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "سفارشات";
            this.label10.Location = new Point(0x84, 0x108);
            this.label10.Name = "label10";
            this.label10.Size = new Size(170, 0x15);
            this.label10.TabIndex = 0x2e;
            this.label10.Text = "تعداد کل سفارشات خدمات فوری:";
            this.txt_counfastserv.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_counfastserv.Location = new Point(7, 0x105);
            this.txt_counfastserv.Name = "txt_counfastserv";
            this.txt_counfastserv.ReadOnly = true;
            this.txt_counfastserv.Size = new Size(0x77, 0x1c);
            this.txt_counfastserv.TabIndex = 0x2f;
            this.txt_counfastserv.TabStop = false;
            this.txt_counfastserv.TextAlign = HorizontalAlignment.Center;
            this.mYclVavYbL.Location = new Point(0x83, 0x85);
            this.mYclVavYbL.Name = "label9";
            this.mYclVavYbL.Size = new Size(0x9b, 0x15);
            this.mYclVavYbL.TabIndex = 0x2c;
            this.mYclVavYbL.Text = "تعداد سفارشات غیرقبل تعمیر:";
            this.txt_TOrder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_TOrder.Location = new Point(7, 0x1c);
            this.txt_TOrder.Name = "txt_TOrder";
            this.txt_TOrder.ReadOnly = true;
            this.txt_TOrder.Size = new Size(0x77, 0x1c);
            this.txt_TOrder.TabIndex = 7;
            this.txt_TOrder.TabStop = false;
            this.txt_TOrder.TextAlign = HorizontalAlignment.Center;
            this.txt_distamir.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_distamir.Location = new Point(7, 130);
            this.txt_distamir.Name = "txt_distamir";
            this.txt_distamir.ReadOnly = true;
            this.txt_distamir.Size = new Size(0x77, 0x1c);
            this.txt_distamir.TabIndex = 0x2d;
            this.txt_distamir.TabStop = false;
            this.txt_distamir.TextAlign = HorizontalAlignment.Center;
            this.label18.Location = new Point(0x84, 0xc7);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x97, 0x15);
            this.label18.TabIndex = 0x15;
            this.label18.Text = "تعداد سفارشات تحویل نشده:";
            this.txt_Delorder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Delorder.Location = new Point(7, 0xa3);
            this.txt_Delorder.Name = "txt_Delorder";
            this.txt_Delorder.ReadOnly = true;
            this.txt_Delorder.Size = new Size(0x77, 0x1c);
            this.txt_Delorder.TabIndex = 9;
            this.txt_Delorder.TabStop = false;
            this.txt_Delorder.TextAlign = HorizontalAlignment.Center;
            this.txt_NDelorder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_NDelorder.Location = new Point(7, 0xc4);
            this.txt_NDelorder.Name = "txt_NDelorder";
            this.txt_NDelorder.ReadOnly = true;
            this.txt_NDelorder.Size = new Size(0x77, 0x1c);
            this.txt_NDelorder.TabIndex = 0x16;
            this.txt_NDelorder.TabStop = false;
            this.txt_NDelorder.TextAlign = HorizontalAlignment.Center;
            this.txt_ROrder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ROrder.Location = new Point(7, 0x3e);
            this.txt_ROrder.Name = "txt_ROrder";
            this.txt_ROrder.ReadOnly = true;
            this.txt_ROrder.Size = new Size(0x77, 0x1c);
            this.txt_ROrder.TabIndex = 8;
            this.txt_ROrder.TabStop = false;
            this.txt_ROrder.TextAlign = HorizontalAlignment.Center;
            this.label17.Location = new Point(0x85, 0x63);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0xa1, 0x15);
            this.label17.TabIndex = 0x13;
            this.label17.Text = "تعداد سفارشات در دست تعمیر:";
            this.label3.Location = new Point(0x84, 0xa6);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x94, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "تعداد سفارشات تحویل شده:";
            this.label2.Location = new Point(0x86, 0x40);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x8e, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "تعداد سفارشات تعمیر شده:";
            this.txt_NROrder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_NROrder.Location = new Point(7, 0x60);
            this.txt_NROrder.Name = "txt_NROrder";
            this.txt_NROrder.ReadOnly = true;
            this.txt_NROrder.Size = new Size(0x77, 0x1c);
            this.txt_NROrder.TabIndex = 20;
            this.txt_NROrder.TabStop = false;
            this.txt_NROrder.TextAlign = HorizontalAlignment.Center;
            this.label1.Location = new Point(0x86, 0x1f);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x91, 0x15);
            this.label1.TabIndex = 2;
            this.label1.Text = "تعداد کل سفارشات تعمیری:";
            this.btn_Exit.Cursor = Cursors.Hand;
            this.btn_Exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Exit.Location = new Point(0x129, 530);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new Size(0x53, 0x1f);
            this.btn_Exit.TabIndex = 0x29;
            this.btn_Exit.TabStop = false;
            this.btn_Exit.Text = "خروج";
            this.btn_Exit.Click += new EventHandler(this.btn_Exit_Click);
            this.lbl_Wait.BackColor = Color.Lavender;
            this.lbl_Wait.Font = new Font("B Mitra", 15f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Wait.ForeColor = Color.MediumBlue;
            this.lbl_Wait.Location = new Point(0xa8, 0xd0);
            this.lbl_Wait.Name = "lbl_Wait";
            this.lbl_Wait.Size = new Size(340, 0x69);
            this.lbl_Wait.TabIndex = 0x2a;
            this.lbl_Wait.Text = "انجام محاسبه سالانه...";
            this.lbl_Wait.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_Wait.Visible = false;
            this.lbl_makhfi1.BackColor = Color.Lavender;
            this.lbl_makhfi1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_makhfi1.ForeColor = Color.Red;
            this.lbl_makhfi1.Location = new Point(0x11b, 0xd7);
            this.lbl_makhfi1.Name = "lbl_makhfi1";
            this.lbl_makhfi1.Size = new Size(0x6f, 0x1a);
            this.lbl_makhfi1.TabIndex = 0x2b;
            this.lbl_makhfi1.Text = "لطفا منتظر بمانید";
            this.lbl_makhfi1.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_makhfi1.Visible = false;
            this.dgv_order.AllowUserToAddRows = false;
            this.dgv_order.AllowUserToDeleteRows = false;
            this.dgv_order.AutoGenerateColumns = false;
            this.dgv_order.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_order.Columns.AddRange(new DataGridViewColumn[] { 
                this.iDDataGridViewTextBoxColumn, this.deliveredDataGridViewCheckBoxColumn, this.deliveredDateDataGridViewTextBoxColumn, this.repairCostDataGridViewTextBoxColumn, this.odYvsbOwbA, this.comCostDataGridViewTextBoxColumn, this.totalCostDataGridViewTextBoxColumn, this.comTSPriceDataGridViewTextBoxColumn, this.rCcostDataGridViewTextBoxColumn, this.servicecostDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.regTimeDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn, this.mobTypeDataGridViewTextBoxColumn, this.brdSerialDataGridViewTextBoxColumn, this.accessoriesDataGridViewTextBoxColumn,
                this.problemsDataGridViewTextBoxColumn, this.servicesDataGridViewTextBoxColumn, this.repairedDataGridViewCheckBoxColumn, this.repairedDateDataGridViewTextBoxColumn, this.dtmvImgpno, this.descriptionDataGridViewTextBoxColumn, this.ctmFullNameDataGridViewTextBoxColumn, this.componentDataGridViewTextBoxColumn, this.place1DataGridViewTextBoxColumn, this.bestankaramountDataGridViewTextBoxColumn, this.settypeDataGridViewTextBoxColumn, this.barcodeDataGridViewTextBoxColumn, this.nashodDataGridViewCheckBoxColumn, this.mandehDataGridViewTextBoxColumn, this.oHyvdwPlwj, this.orderbackDataGridViewCheckBoxColumn,
                this.richtext1DataGridViewTextBoxColumn, this.codebestankarDataGridViewTextBoxColumn, this.txt123DataGridViewTextBoxColumn, this.txt124DataGridViewTextBoxColumn, this.brivObprtJ, this.num12DataGridViewTextBoxColumn, this.chk11DataGridViewCheckBoxColumn, this.txtramzDataGridViewTextBoxColumn, this.guarantycomDataGridViewTextBoxColumn
            });
            this.dgv_order.DataSource = this.bindingSource_0;
            this.dgv_order.Location = new Point(8, 0x216);
            this.dgv_order.Name = "dgv_order";
            this.dgv_order.ReadOnly = true;
            this.dgv_order.Size = new Size(0x290, 80);
            this.dgv_order.TabIndex = 0x2c;
            this.dgv_order.TabStop = false;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.deliveredDataGridViewCheckBoxColumn.DataPropertyName = "Delivered";
            this.deliveredDataGridViewCheckBoxColumn.HeaderText = "Delivered";
            this.deliveredDataGridViewCheckBoxColumn.Name = "deliveredDataGridViewCheckBoxColumn";
            this.deliveredDataGridViewCheckBoxColumn.ReadOnly = true;
            this.deliveredDateDataGridViewTextBoxColumn.DataPropertyName = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn.HeaderText = "Delivered_Date";
            this.deliveredDateDataGridViewTextBoxColumn.Name = "deliveredDateDataGridViewTextBoxColumn";
            this.deliveredDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairCostDataGridViewTextBoxColumn.DataPropertyName = "Repair_Cost";
            this.repairCostDataGridViewTextBoxColumn.HeaderText = "Repair_Cost";
            this.repairCostDataGridViewTextBoxColumn.Name = "repairCostDataGridViewTextBoxColumn";
            this.repairCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.odYvsbOwbA.DataPropertyName = "Takhfif";
            this.odYvsbOwbA.HeaderText = "Takhfif";
            this.odYvsbOwbA.Name = "takhfifDataGridViewTextBoxColumn";
            this.odYvsbOwbA.ReadOnly = true;
            this.comCostDataGridViewTextBoxColumn.DataPropertyName = "Com_Cost";
            this.comCostDataGridViewTextBoxColumn.HeaderText = "Com_Cost";
            this.comCostDataGridViewTextBoxColumn.Name = "comCostDataGridViewTextBoxColumn";
            this.comCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.totalCostDataGridViewTextBoxColumn.DataPropertyName = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.HeaderText = "TotalCost";
            this.totalCostDataGridViewTextBoxColumn.Name = "totalCostDataGridViewTextBoxColumn";
            this.totalCostDataGridViewTextBoxColumn.ReadOnly = true;
            this.comTSPriceDataGridViewTextBoxColumn.DataPropertyName = "ComTSPrice";
            this.comTSPriceDataGridViewTextBoxColumn.HeaderText = "ComTSPrice";
            this.comTSPriceDataGridViewTextBoxColumn.Name = "comTSPriceDataGridViewTextBoxColumn";
            this.comTSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.rCcostDataGridViewTextBoxColumn.DataPropertyName = "RCcost";
            this.rCcostDataGridViewTextBoxColumn.HeaderText = "RCcost";
            this.rCcostDataGridViewTextBoxColumn.Name = "rCcostDataGridViewTextBoxColumn";
            this.rCcostDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicecostDataGridViewTextBoxColumn.DataPropertyName = "Servicecost";
            this.servicecostDataGridViewTextBoxColumn.HeaderText = "Servicecost";
            this.servicecostDataGridViewTextBoxColumn.Name = "servicecostDataGridViewTextBoxColumn";
            this.servicecostDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.regTimeDataGridViewTextBoxColumn.DataPropertyName = "Reg_Time";
            this.regTimeDataGridViewTextBoxColumn.HeaderText = "Reg_Time";
            this.regTimeDataGridViewTextBoxColumn.Name = "regTimeDataGridViewTextBoxColumn";
            this.regTimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.HeaderText = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.mobTypeDataGridViewTextBoxColumn.DataPropertyName = "Mob_Type";
            this.mobTypeDataGridViewTextBoxColumn.HeaderText = "Mob_Type";
            this.mobTypeDataGridViewTextBoxColumn.Name = "mobTypeDataGridViewTextBoxColumn";
            this.mobTypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.brdSerialDataGridViewTextBoxColumn.DataPropertyName = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn.HeaderText = "Brd_Serial";
            this.brdSerialDataGridViewTextBoxColumn.Name = "brdSerialDataGridViewTextBoxColumn";
            this.brdSerialDataGridViewTextBoxColumn.ReadOnly = true;
            this.accessoriesDataGridViewTextBoxColumn.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn.HeaderText = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn.Name = "accessoriesDataGridViewTextBoxColumn";
            this.accessoriesDataGridViewTextBoxColumn.ReadOnly = true;
            this.problemsDataGridViewTextBoxColumn.DataPropertyName = "Problems";
            this.problemsDataGridViewTextBoxColumn.HeaderText = "Problems";
            this.problemsDataGridViewTextBoxColumn.Name = "problemsDataGridViewTextBoxColumn";
            this.problemsDataGridViewTextBoxColumn.ReadOnly = true;
            this.servicesDataGridViewTextBoxColumn.DataPropertyName = "Services";
            this.servicesDataGridViewTextBoxColumn.HeaderText = "Services";
            this.servicesDataGridViewTextBoxColumn.Name = "servicesDataGridViewTextBoxColumn";
            this.servicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.repairedDataGridViewCheckBoxColumn.DataPropertyName = "Repaired";
            this.repairedDataGridViewCheckBoxColumn.HeaderText = "Repaired";
            this.repairedDataGridViewCheckBoxColumn.Name = "repairedDataGridViewCheckBoxColumn";
            this.repairedDataGridViewCheckBoxColumn.ReadOnly = true;
            this.repairedDateDataGridViewTextBoxColumn.DataPropertyName = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn.HeaderText = "Repaired_Date";
            this.repairedDateDataGridViewTextBoxColumn.Name = "repairedDateDataGridViewTextBoxColumn";
            this.repairedDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.dtmvImgpno.DataPropertyName = "Repairman_ID";
            this.dtmvImgpno.HeaderText = "Repairman_ID";
            this.dtmvImgpno.Name = "repairmanIDDataGridViewTextBoxColumn";
            this.dtmvImgpno.ReadOnly = true;
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "Ctm_FullName";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.componentDataGridViewTextBoxColumn.DataPropertyName = "Component";
            this.componentDataGridViewTextBoxColumn.HeaderText = "Component";
            this.componentDataGridViewTextBoxColumn.Name = "componentDataGridViewTextBoxColumn";
            this.componentDataGridViewTextBoxColumn.ReadOnly = true;
            this.place1DataGridViewTextBoxColumn.DataPropertyName = "Place_1";
            this.place1DataGridViewTextBoxColumn.HeaderText = "Place_1";
            this.place1DataGridViewTextBoxColumn.Name = "place1DataGridViewTextBoxColumn";
            this.place1DataGridViewTextBoxColumn.ReadOnly = true;
            this.bestankaramountDataGridViewTextBoxColumn.DataPropertyName = "Bestankaramount";
            this.bestankaramountDataGridViewTextBoxColumn.HeaderText = "Bestankaramount";
            this.bestankaramountDataGridViewTextBoxColumn.Name = "bestankaramountDataGridViewTextBoxColumn";
            this.bestankaramountDataGridViewTextBoxColumn.ReadOnly = true;
            this.settypeDataGridViewTextBoxColumn.DataPropertyName = "Settype";
            this.settypeDataGridViewTextBoxColumn.HeaderText = "Settype";
            this.settypeDataGridViewTextBoxColumn.Name = "settypeDataGridViewTextBoxColumn";
            this.settypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.barcodeDataGridViewTextBoxColumn.DataPropertyName = "Barcode";
            this.barcodeDataGridViewTextBoxColumn.HeaderText = "Barcode";
            this.barcodeDataGridViewTextBoxColumn.Name = "barcodeDataGridViewTextBoxColumn";
            this.barcodeDataGridViewTextBoxColumn.ReadOnly = true;
            this.nashodDataGridViewCheckBoxColumn.DataPropertyName = "Nashod";
            this.nashodDataGridViewCheckBoxColumn.HeaderText = "Nashod";
            this.nashodDataGridViewCheckBoxColumn.Name = "nashodDataGridViewCheckBoxColumn";
            this.nashodDataGridViewCheckBoxColumn.ReadOnly = true;
            this.mandehDataGridViewTextBoxColumn.DataPropertyName = "Mandeh";
            this.mandehDataGridViewTextBoxColumn.HeaderText = "Mandeh";
            this.mandehDataGridViewTextBoxColumn.Name = "mandehDataGridViewTextBoxColumn";
            this.mandehDataGridViewTextBoxColumn.ReadOnly = true;
            this.oHyvdwPlwj.DataPropertyName = "Maxsoodcom";
            this.oHyvdwPlwj.HeaderText = "Maxsoodcom";
            this.oHyvdwPlwj.Name = "maxsoodcomDataGridViewTextBoxColumn";
            this.oHyvdwPlwj.ReadOnly = true;
            this.orderbackDataGridViewCheckBoxColumn.DataPropertyName = "Orderback";
            this.orderbackDataGridViewCheckBoxColumn.HeaderText = "Orderback";
            this.orderbackDataGridViewCheckBoxColumn.Name = "orderbackDataGridViewCheckBoxColumn";
            this.orderbackDataGridViewCheckBoxColumn.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.codebestankarDataGridViewTextBoxColumn.DataPropertyName = "codebestankar";
            this.codebestankarDataGridViewTextBoxColumn.HeaderText = "codebestankar";
            this.codebestankarDataGridViewTextBoxColumn.Name = "codebestankarDataGridViewTextBoxColumn";
            this.codebestankarDataGridViewTextBoxColumn.ReadOnly = true;
            this.txt123DataGridViewTextBoxColumn.DataPropertyName = "txt_123";
            this.txt123DataGridViewTextBoxColumn.HeaderText = "txt_123";
            this.txt123DataGridViewTextBoxColumn.Name = "txt123DataGridViewTextBoxColumn";
            this.txt123DataGridViewTextBoxColumn.ReadOnly = true;
            this.txt124DataGridViewTextBoxColumn.DataPropertyName = "txt_124";
            this.txt124DataGridViewTextBoxColumn.HeaderText = "txt_124";
            this.txt124DataGridViewTextBoxColumn.Name = "txt124DataGridViewTextBoxColumn";
            this.txt124DataGridViewTextBoxColumn.ReadOnly = true;
            this.brivObprtJ.DataPropertyName = "num_11";
            this.brivObprtJ.HeaderText = "num_11";
            this.brivObprtJ.Name = "num11DataGridViewTextBoxColumn";
            this.brivObprtJ.ReadOnly = true;
            this.num12DataGridViewTextBoxColumn.DataPropertyName = "num_12";
            this.num12DataGridViewTextBoxColumn.HeaderText = "num_12";
            this.num12DataGridViewTextBoxColumn.Name = "num12DataGridViewTextBoxColumn";
            this.num12DataGridViewTextBoxColumn.ReadOnly = true;
            this.chk11DataGridViewCheckBoxColumn.DataPropertyName = "chk_11";
            this.chk11DataGridViewCheckBoxColumn.HeaderText = "chk_11";
            this.chk11DataGridViewCheckBoxColumn.Name = "chk11DataGridViewCheckBoxColumn";
            this.chk11DataGridViewCheckBoxColumn.ReadOnly = true;
            this.txtramzDataGridViewTextBoxColumn.DataPropertyName = "txt_ramz";
            this.txtramzDataGridViewTextBoxColumn.HeaderText = "txt_ramz";
            this.txtramzDataGridViewTextBoxColumn.Name = "txtramzDataGridViewTextBoxColumn";
            this.txtramzDataGridViewTextBoxColumn.ReadOnly = true;
            this.guarantycomDataGridViewTextBoxColumn.DataPropertyName = "guarantycom";
            this.guarantycomDataGridViewTextBoxColumn.HeaderText = "guarantycom";
            this.guarantycomDataGridViewTextBoxColumn.Name = "guarantycomDataGridViewTextBoxColumn";
            this.guarantycomDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Orders";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.Location = new Point(0x20e, 0x231);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(0x88, 30);
            this.textBox1.TabIndex = 0x13;
            this.textBox1.TabStop = false;
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox2.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox2.Location = new Point(0x180, 560);
            this.textBox2.Name = "textBox2";
            this.textBox2.ReadOnly = true;
            this.textBox2.Size = new Size(0x88, 30);
            this.textBox2.TabIndex = 0x2d;
            this.textBox2.TabStop = false;
            this.textBox2.TextAlign = HorizontalAlignment.Center;
            this.textBox3.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox3.Location = new Point(0x9b, 0x231);
            this.textBox3.Name = "textBox3";
            this.textBox3.ReadOnly = true;
            this.textBox3.Size = new Size(0x88, 30);
            this.textBox3.TabIndex = 0x2e;
            this.textBox3.TabStop = false;
            this.textBox3.TextAlign = HorizontalAlignment.Center;
            this.textBox4.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox4.Location = new Point(12, 560);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.Size = new Size(0x88, 30);
            this.textBox4.TabIndex = 0x2f;
            this.textBox4.TabStop = false;
            this.textBox4.TextAlign = HorizontalAlignment.Center;
            this.dgv_fast.AllowUserToAddRows = false;
            this.dgv_fast.AllowUserToDeleteRows = false;
            this.dgv_fast.AutoGenerateColumns = false;
            this.dgv_fast.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_fast.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.number1DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.namemodelDataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.tick1DataGridViewCheckBoxColumn, this.longtext1DataGridViewTextBoxColumn, this.zJaqhAnBv0, this.tick2DataGridViewCheckBoxColumn, this.ctmidDataGridViewTextBoxColumn1, this.txt11DataGridViewTextBoxColumn, this.txt12DataGridViewTextBoxColumn, this.txt13DataGridViewTextBoxColumn, this.num1DataGridViewTextBoxColumn, this.num2DataGridViewTextBoxColumn, this.num3DataGridViewTextBoxColumn });
            this.dgv_fast.DataSource = this.bindingSource_1;
            this.dgv_fast.Location = new Point(8, 0x26b);
            this.dgv_fast.Name = "dgv_fast";
            this.dgv_fast.ReadOnly = true;
            this.dgv_fast.Size = new Size(0x290, 70);
            this.dgv_fast.TabIndex = 0x30;
            this.dgv_fast.TabStop = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.Name = "tick1DataGridViewCheckBoxColumn";
            this.tick1DataGridViewCheckBoxColumn.ReadOnly = true;
            this.longtext1DataGridViewTextBoxColumn.DataPropertyName = "Longtext1";
            this.longtext1DataGridViewTextBoxColumn.HeaderText = "Longtext1";
            this.longtext1DataGridViewTextBoxColumn.Name = "longtext1DataGridViewTextBoxColumn";
            this.longtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.zJaqhAnBv0.DataPropertyName = "Text3";
            this.zJaqhAnBv0.HeaderText = "Text3";
            this.zJaqhAnBv0.Name = "text3DataGridViewTextBoxColumn";
            this.zJaqhAnBv0.ReadOnly = true;
            this.tick2DataGridViewCheckBoxColumn.DataPropertyName = "Tick2";
            this.tick2DataGridViewCheckBoxColumn.HeaderText = "Tick2";
            this.tick2DataGridViewCheckBoxColumn.Name = "tick2DataGridViewCheckBoxColumn";
            this.tick2DataGridViewCheckBoxColumn.ReadOnly = true;
            this.ctmidDataGridViewTextBoxColumn1.DataPropertyName = "ctmid";
            this.ctmidDataGridViewTextBoxColumn1.HeaderText = "ctmid";
            this.ctmidDataGridViewTextBoxColumn1.Name = "ctmidDataGridViewTextBoxColumn1";
            this.ctmidDataGridViewTextBoxColumn1.ReadOnly = true;
            this.txt11DataGridViewTextBoxColumn.DataPropertyName = "txt_11";
            this.txt11DataGridViewTextBoxColumn.HeaderText = "txt_11";
            this.txt11DataGridViewTextBoxColumn.Name = "txt11DataGridViewTextBoxColumn";
            this.txt11DataGridViewTextBoxColumn.ReadOnly = true;
            this.txt12DataGridViewTextBoxColumn.DataPropertyName = "txt_12";
            this.txt12DataGridViewTextBoxColumn.HeaderText = "txt_12";
            this.txt12DataGridViewTextBoxColumn.Name = "txt12DataGridViewTextBoxColumn";
            this.txt12DataGridViewTextBoxColumn.ReadOnly = true;
            this.txt13DataGridViewTextBoxColumn.DataPropertyName = "txt_13";
            this.txt13DataGridViewTextBoxColumn.HeaderText = "txt_13";
            this.txt13DataGridViewTextBoxColumn.Name = "txt13DataGridViewTextBoxColumn";
            this.txt13DataGridViewTextBoxColumn.ReadOnly = true;
            this.num1DataGridViewTextBoxColumn.DataPropertyName = "num_1";
            this.num1DataGridViewTextBoxColumn.HeaderText = "num_1";
            this.num1DataGridViewTextBoxColumn.Name = "num1DataGridViewTextBoxColumn";
            this.num1DataGridViewTextBoxColumn.ReadOnly = true;
            this.num2DataGridViewTextBoxColumn.DataPropertyName = "num_2";
            this.num2DataGridViewTextBoxColumn.HeaderText = "num_2";
            this.num2DataGridViewTextBoxColumn.Name = "num2DataGridViewTextBoxColumn";
            this.num2DataGridViewTextBoxColumn.ReadOnly = true;
            this.num3DataGridViewTextBoxColumn.DataPropertyName = "num_3";
            this.num3DataGridViewTextBoxColumn.HeaderText = "num_3";
            this.num3DataGridViewTextBoxColumn.Name = "num3DataGridViewTextBoxColumn";
            this.num3DataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_1.DataMember = "Laptop";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.dgv_faktable.AllowUserToAddRows = false;
            this.dgv_faktable.AllowUserToDeleteRows = false;
            this.dgv_faktable.AutoGenerateColumns = false;
            this.dgv_faktable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_faktable.Columns.AddRange(new DataGridViewColumn[] { 
                this.iDDataGridViewTextBoxColumn2, this.iDFaktorDataGridViewTextBoxColumn, this.comTPPriceDataGridViewTextBoxColumn, this.comTSPriceDataGridViewTextBoxColumn1, this.radifDataGridViewTextBoxColumn, this.comIDDataGridViewTextBoxColumn, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.FbyqLnJoJd, this.comSPriceDataGridViewTextBoxColumn, this.fPriceDataGridViewTextBoxColumn, this.paymentDateDataGridViewTextBoxColumn, this.salesDateDataGridViewTextBoxColumn, this.iDFakaloneDataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn1, this.text2DataGridViewTextBoxColumn1,
                this.number1DataGridViewTextBoxColumn1, this.tick1DataGridViewCheckBoxColumn1, this.tick2DataGridViewCheckBoxColumn1, this.richtext1DataGridViewTextBoxColumn1, this.text3DataGridViewTextBoxColumn1
            });
            this.dgv_faktable.DataSource = this.bindingSource_2;
            this.dgv_faktable.Location = new Point(8, 0x2b6);
            this.dgv_faktable.Name = "dgv_faktable";
            this.dgv_faktable.ReadOnly = true;
            this.dgv_faktable.Size = new Size(0x290, 0x3f);
            this.dgv_faktable.TabIndex = 0x31;
            this.dgv_faktable.TabStop = false;
            this.iDDataGridViewTextBoxColumn2.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn2.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn2.Name = "iDDataGridViewTextBoxColumn2";
            this.iDDataGridViewTextBoxColumn2.ReadOnly = true;
            this.iDFaktorDataGridViewTextBoxColumn.DataPropertyName = "IDFaktor";
            this.iDFaktorDataGridViewTextBoxColumn.HeaderText = "IDFaktor";
            this.iDFaktorDataGridViewTextBoxColumn.Name = "iDFaktorDataGridViewTextBoxColumn";
            this.iDFaktorDataGridViewTextBoxColumn.ReadOnly = true;
            this.comTPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_TPPrice";
            this.comTPPriceDataGridViewTextBoxColumn.HeaderText = "Com_TPPrice";
            this.comTPPriceDataGridViewTextBoxColumn.Name = "comTPPriceDataGridViewTextBoxColumn";
            this.comTPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comTSPriceDataGridViewTextBoxColumn1.DataPropertyName = "Com_TSPrice";
            this.comTSPriceDataGridViewTextBoxColumn1.HeaderText = "Com_TSPrice";
            this.comTSPriceDataGridViewTextBoxColumn1.Name = "comTSPriceDataGridViewTextBoxColumn1";
            this.comTSPriceDataGridViewTextBoxColumn1.ReadOnly = true;
            this.radifDataGridViewTextBoxColumn.DataPropertyName = "Radif";
            this.radifDataGridViewTextBoxColumn.HeaderText = "Radif";
            this.radifDataGridViewTextBoxColumn.Name = "radifDataGridViewTextBoxColumn";
            this.radifDataGridViewTextBoxColumn.ReadOnly = true;
            this.comIDDataGridViewTextBoxColumn.DataPropertyName = "Com_ID";
            this.comIDDataGridViewTextBoxColumn.HeaderText = "Com_ID";
            this.comIDDataGridViewTextBoxColumn.Name = "comIDDataGridViewTextBoxColumn";
            this.comIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "ComName";
            this.comNameDataGridViewTextBoxColumn.HeaderText = "ComName";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            this.comCountDataGridViewTextBoxColumn.HeaderText = "Com_Count";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.FbyqLnJoJd.DataPropertyName = "Com_PPrice";
            this.FbyqLnJoJd.HeaderText = "Com_PPrice";
            this.FbyqLnJoJd.Name = "comPPriceDataGridViewTextBoxColumn";
            this.FbyqLnJoJd.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "Com_SPrice";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.fPriceDataGridViewTextBoxColumn.DataPropertyName = "FPrice";
            this.fPriceDataGridViewTextBoxColumn.HeaderText = "FPrice";
            this.fPriceDataGridViewTextBoxColumn.Name = "fPriceDataGridViewTextBoxColumn";
            this.fPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "PaymentDate";
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "PaymentDate";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.salesDateDataGridViewTextBoxColumn.DataPropertyName = "SalesDate";
            this.salesDateDataGridViewTextBoxColumn.HeaderText = "SalesDate";
            this.salesDateDataGridViewTextBoxColumn.Name = "salesDateDataGridViewTextBoxColumn";
            this.salesDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDFakaloneDataGridViewTextBoxColumn.DataPropertyName = "IDFakalone";
            this.iDFakaloneDataGridViewTextBoxColumn.HeaderText = "IDFakalone";
            this.iDFakaloneDataGridViewTextBoxColumn.Name = "iDFakaloneDataGridViewTextBoxColumn";
            this.iDFakaloneDataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn1.DataPropertyName = "text1";
            this.text1DataGridViewTextBoxColumn1.HeaderText = "text1";
            this.text1DataGridViewTextBoxColumn1.Name = "text1DataGridViewTextBoxColumn1";
            this.text1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn1.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn1.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn1.Name = "text2DataGridViewTextBoxColumn1";
            this.text2DataGridViewTextBoxColumn1.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn1.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn1.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn1.Name = "number1DataGridViewTextBoxColumn1";
            this.number1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn1.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn1.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn1.Name = "tick1DataGridViewCheckBoxColumn1";
            this.tick1DataGridViewCheckBoxColumn1.ReadOnly = true;
            this.tick2DataGridViewCheckBoxColumn1.DataPropertyName = "Tick2";
            this.tick2DataGridViewCheckBoxColumn1.HeaderText = "Tick2";
            this.tick2DataGridViewCheckBoxColumn1.Name = "tick2DataGridViewCheckBoxColumn1";
            this.tick2DataGridViewCheckBoxColumn1.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn1.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn1.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn1.Name = "richtext1DataGridViewTextBoxColumn1";
            this.richtext1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.text3DataGridViewTextBoxColumn1.DataPropertyName = "Text3";
            this.text3DataGridViewTextBoxColumn1.HeaderText = "Text3";
            this.text3DataGridViewTextBoxColumn1.Name = "text3DataGridViewTextBoxColumn1";
            this.text3DataGridViewTextBoxColumn1.ReadOnly = true;
            this.bindingSource_2.DataMember = "FaktorTabel";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.dgv_gozaresh.AllowUserToAddRows = false;
            this.dgv_gozaresh.AllowUserToDeleteRows = false;
            this.dgv_gozaresh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_gozaresh.Columns.AddRange(new DataGridViewColumn[] { this.Radifa1, this.typea1, this.sharha1, this.soodta1, this.soodkha1, this.soodgha1 });
            this.dgv_gozaresh.Location = new Point(670, 0x16);
            this.dgv_gozaresh.Name = "dgv_gozaresh";
            this.dgv_gozaresh.ReadOnly = true;
            this.dgv_gozaresh.Size = new Size(0x2c4, 0x1c5);
            this.dgv_gozaresh.TabIndex = 50;
            this.dgv_gozaresh.TabStop = false;
            this.dgv_gozaresh.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_gozaresh_CellFormatting);
            this.Radifa1.HeaderText = "ردیف";
            this.Radifa1.Name = "Radifa1";
            this.Radifa1.ReadOnly = true;
            this.typea1.HeaderText = "نوع";
            this.typea1.Name = "typea1";
            this.typea1.ReadOnly = true;
            this.sharha1.HeaderText = "شرح";
            this.sharha1.Name = "sharha1";
            this.sharha1.ReadOnly = true;
            this.soodta1.HeaderText = "سود تعمیرات";
            this.soodta1.Name = "soodta1";
            this.soodta1.ReadOnly = true;
            this.soodkha1.HeaderText = "سود خدمات فوری";
            this.soodkha1.Name = "soodkha1";
            this.soodkha1.ReadOnly = true;
            this.soodkha1.Width = 150;
            this.soodgha1.HeaderText = "سود قطعات";
            this.soodgha1.Name = "soodgha1";
            this.soodgha1.ReadOnly = true;
            this.btn_gozaresh.Cursor = Cursors.Hand;
            this.btn_gozaresh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_gozaresh.Location = new Point(8, 0x1e4);
            this.btn_gozaresh.Name = "btn_gozaresh";
            this.btn_gozaresh.Size = new Size(0x28e, 0x1f);
            this.btn_gozaresh.TabIndex = 10;
            this.btn_gozaresh.Text = "مشاهده ریز تراکنش های محاسبه شده";
            this.btn_gozaresh.Click += new EventHandler(this.btn_gozaresh_Click);
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn3, this.ctmIDDataGridViewTextBoxColumn2, this.ctmNameDataGridViewTextBoxColumn, this.ctmPhoneDataGridViewTextBoxColumn, this.fPriceDataGridViewTextBoxColumn1, this.TkBqSyfEuJ, this.salesDateDataGridViewTextBoxColumn1, this.paymentDateDataGridViewTextBoxColumn1, this.text1DataGridViewTextBoxColumn2, this.text2DataGridViewTextBoxColumn2, this.text3DataGridViewTextBoxColumn2, this.yjtqcJeLkp, this.tick1DataGridViewCheckBoxColumn2, this.EjhqzHjcqB, this.richtext1DataGridViewTextBoxColumn2 });
            this.dataGridView1.DataSource = this.bindingSource_3;
            this.dataGridView1.Location = new Point(0x2c0, 0x284);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new Size(0x290, 0x3f);
            this.dataGridView1.TabIndex = 0x33;
            this.dataGridView1.TabStop = false;
            this.iDDataGridViewTextBoxColumn3.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn3.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn3.Name = "iDDataGridViewTextBoxColumn3";
            this.iDDataGridViewTextBoxColumn3.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn2.DataPropertyName = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn2.HeaderText = "Ctm_ID";
            this.ctmIDDataGridViewTextBoxColumn2.Name = "ctmIDDataGridViewTextBoxColumn2";
            this.ctmIDDataGridViewTextBoxColumn2.ReadOnly = true;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "Ctm_Name";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmPhoneDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Phone";
            this.ctmPhoneDataGridViewTextBoxColumn.HeaderText = "Ctm_Phone";
            this.ctmPhoneDataGridViewTextBoxColumn.Name = "ctmPhoneDataGridViewTextBoxColumn";
            this.ctmPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.fPriceDataGridViewTextBoxColumn1.DataPropertyName = "FPrice";
            this.fPriceDataGridViewTextBoxColumn1.HeaderText = "FPrice";
            this.fPriceDataGridViewTextBoxColumn1.Name = "fPriceDataGridViewTextBoxColumn1";
            this.fPriceDataGridViewTextBoxColumn1.ReadOnly = true;
            this.TkBqSyfEuJ.DataPropertyName = "Payment";
            this.TkBqSyfEuJ.HeaderText = "Payment";
            this.TkBqSyfEuJ.Name = "paymentDataGridViewCheckBoxColumn";
            this.TkBqSyfEuJ.ReadOnly = true;
            this.salesDateDataGridViewTextBoxColumn1.DataPropertyName = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn1.HeaderText = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn1.Name = "salesDateDataGridViewTextBoxColumn1";
            this.salesDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn1.DataPropertyName = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn1.HeaderText = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn1.Name = "paymentDateDataGridViewTextBoxColumn1";
            this.paymentDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn2.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn2.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn2.Name = "text1DataGridViewTextBoxColumn2";
            this.text1DataGridViewTextBoxColumn2.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn2.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn2.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn2.Name = "text2DataGridViewTextBoxColumn2";
            this.text2DataGridViewTextBoxColumn2.ReadOnly = true;
            this.text3DataGridViewTextBoxColumn2.DataPropertyName = "Text3";
            this.text3DataGridViewTextBoxColumn2.HeaderText = "Text3";
            this.text3DataGridViewTextBoxColumn2.Name = "text3DataGridViewTextBoxColumn2";
            this.text3DataGridViewTextBoxColumn2.ReadOnly = true;
            this.yjtqcJeLkp.DataPropertyName = "Number1";
            this.yjtqcJeLkp.HeaderText = "Number1";
            this.yjtqcJeLkp.Name = "number1DataGridViewTextBoxColumn2";
            this.yjtqcJeLkp.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn2.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn2.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn2.Name = "tick1DataGridViewCheckBoxColumn2";
            this.tick1DataGridViewCheckBoxColumn2.ReadOnly = true;
            this.EjhqzHjcqB.DataPropertyName = "Tick2";
            this.EjhqzHjcqB.HeaderText = "Tick2";
            this.EjhqzHjcqB.Name = "tick2DataGridViewCheckBoxColumn2";
            this.EjhqzHjcqB.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn2.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn2.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn2.Name = "richtext1DataGridViewTextBoxColumn2";
            this.richtext1DataGridViewTextBoxColumn2.ReadOnly = true;
            this.bindingSource_3.DataMember = "IDFaktor";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.zcqvJaAgeV.ClearBeforeFill = true;
            this.laptopTableAdapter_0.ClearBeforeFill = true;
            this.faktorTabelTableAdapter_0.ClearBeforeFill = true;
            this.gclass6_0.ClearBeforeFill = true;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "3019e2e1f3484cb1864ea97aeab0fe80";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            base.AcceptButton = this.jjYljgNkxf;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x29c, 520);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.btn_gozaresh);
            base.Controls.Add(this.dgv_gozaresh);
            base.Controls.Add(this.dgv_faktable);
            base.Controls.Add(this.dgv_fast);
            base.Controls.Add(this.textBox4);
            base.Controls.Add(this.textBox3);
            base.Controls.Add(this.textBox2);
            base.Controls.Add(this.textBox1);
            base.Controls.Add(this.dgv_order);
            base.Controls.Add(this.lbl_makhfi1);
            base.Controls.Add(this.lbl_Wait);
            base.Controls.Add(this.btn_Exit);
            base.Controls.Add(this.groupBox7);
            base.Controls.Add(this.groupBox6);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.groupBox8);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_MonthReport1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش سود و زیان";
            base.Load += new EventHandler(this.Frm_MonthReport1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_MonthReport1_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.jjYljgNkxf.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.btn_nemoodar.EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.btn_Exit.EndInit();
            ((ISupportInitialize) this.dgv_order).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.dgv_fast).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.dgv_faktable).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.dgv_gozaresh).EndInit();
            this.btn_gozaresh.EndInit();
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void jjYljgNkxf_Click(object sender, EventArgs e)
        {
            double num = 0.0;
            if ((((this.txt_Date.Text == "") | (this.txt_Date == null)) | (this.dateTimeSelector1.Text == "")) | (this.dateTimeSelector1 == null))
            {
                MessageBox.Show("لطفا محدوده زمانی محاسبه گزارش را انتخاب نمایید");
            }
            else
            {
                string text = this.txt_Date.GetText("yyyy/MM/dd");
                string str2 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                try
                {
                    this.progressBar1.Value = 1;
                    this.string_0 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.string_14 = this.class2_0.method_5("SELECT COUNT(*) FROM Laptop where Text1 BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.progressBar1.Value = 3;
                    this.string_1 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=1 And Nashod=0 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.string_13 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=1 And Nashod=1 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.string_2 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=0 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.progressBar1.Value = 6;
                    this.string_3 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Delivered=1 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.string_4 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Delivered=0 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.progressBar1.Value = 9;
                    double num2 = 0.0;
                    double num3 = 0.0;
                    try
                    {
                        num2 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 "));
                    }
                    catch
                    {
                        num2 = 0.0;
                    }
                    try
                    {
                        num3 = System.Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 "));
                    }
                    catch
                    {
                        num3 = 0.0;
                    }
                    double num4 = num2 - num3;
                    this.string_6 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + text + "' And '" + str2 + "' ");
                    this.string_7 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", text, "' And '", str2, "' " }));
                    if (this.string_6 == "")
                    {
                        this.string_6 = "0";
                    }
                    if (this.string_7 == "")
                    {
                        this.string_7 = "0";
                    }
                    double num5 = System.Convert.ToDouble(this.string_6) + System.Convert.ToDouble(this.string_7);
                    this.string_5 = System.Convert.ToString(num5);
                    this.progressBar1.Value = 12;
                    this.string_8 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + text + "' And '" + str2 + "' And Tick1 = 0 ");
                    this.string_9 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + text + "' And '" + str2 + "' And Tick1 = 1 ");
                    this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + text + "' And '" + str2 + "' ");
                    if (this.string_8 == "")
                    {
                        this.string_8 = "0";
                    }
                    if (this.string_9 == "")
                    {
                        this.string_9 = "0";
                    }
                    if (this.string_10 == "")
                    {
                        this.string_10 = "0";
                    }
                    num = System.Convert.ToDouble(this.string_9) + System.Convert.ToDouble(this.string_10);
                    this.progressBar1.Value = 15;
                    string str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", text, "' And '", str2, "' " }));
                    if (str3 == "")
                    {
                        str3 = "0";
                    }
                    string str4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 ");
                    string str5 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 ");
                    if (str4 == "")
                    {
                        str4 = "0";
                    }
                    if (str5 == "")
                    {
                        str5 = "0";
                    }
                    this.progressBar1.Value = 0x15;
                    double num6 = System.Convert.ToDouble(str4) - System.Convert.ToDouble(str5);
                    this.string_11 = System.Convert.ToString(num6);
                    string str6 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", text, "' And '", str2, "' " }));
                    string str7 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + text + "' And '" + str2 + "' ");
                    if (str6 == "")
                    {
                        str6 = "0";
                    }
                    if (str7 == "")
                    {
                        str7 = "0";
                    }
                    this.progressBar1.Value = 30;
                    double num7 = (System.Convert.ToDouble(str6) - System.Convert.ToDouble(str7)) + num4;
                    this.string_12 = System.Convert.ToString(num7);
                    this.progressBar1.Value = 0x20;
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from Laptop where Text1 BETWEEN '" + text + "' And '" + str2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    this.dgv_fast.DataSource = dataTable;
                    this.databaseDataSet_0.Laptop.Clear();
                    adapter.Fill(this.databaseDataSet_0.Laptop);
                    this.Refresh();
                    SqlCommand command2 = new SqlCommand {
                        CommandText = "select * from Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    this.dgv_order.DataSource = table2;
                    this.databaseDataSet_0.Orders.Clear();
                    adapter2.Fill(this.databaseDataSet_0.Orders);
                    this.Refresh();
                    SqlCommand command3 = new SqlCommand {
                        CommandText = "select * from IDFaktor where Sales_Date BETWEEN '" + text + "' And '" + str2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                    DataTable table3 = new DataTable();
                    connection.Open();
                    adapter3.Fill(table3);
                    connection.Close();
                    this.dataGridView1.DataSource = table3;
                    this.databaseDataSet_0.IDFaktor.Clear();
                    adapter3.Fill(this.databaseDataSet_0.IDFaktor);
                    this.Refresh();
                    double num8 = (System.Convert.ToDouble(this.string_11) + System.Convert.ToDouble(this.string_12)) + System.Convert.ToDouble(str3);
                    double num9 = ((((System.Convert.ToDouble(this.string_11) + System.Convert.ToDouble(this.string_12)) + System.Convert.ToDouble(str3)) - System.Convert.ToDouble(this.string_5)) - System.Convert.ToDouble(this.string_8)) - System.Convert.ToDouble(num);
                    this.txt_fastservam.Text = str3;
                    this.txt_counfastserv.Text = this.string_14;
                    this.txt_TOrder.Text = this.string_0;
                    this.txt_ROrder.Text = this.string_1;
                    this.txt_NROrder.Text = this.string_2;
                    this.txt_Delorder.Text = this.string_3;
                    this.txt_NDelorder.Text = this.string_4;
                    this.txt_distamir.Text = this.string_13;
                    this.txt_Costs.Text = this.string_8;
                    this.txt_hoghoogh.Text = num.ToString();
                    this.txt_loos.Text = this.string_5;
                    this.txt_SoodRpair.Text = this.string_11;
                    this.txt_SoodSales.Text = this.string_12;
                    this.txt_Profit.Text = System.Convert.ToString(num9);
                    this.txt_TotalProfit.Text = System.Convert.ToString(num8);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "----به دلیل بروز مشکل عملیات انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                }
                try
                {
                    if (this.dgv_gozaresh.RowCount > 0)
                    {
                        int num10 = 0;
                        while (num10 < this.dgv_gozaresh.Rows.Count)
                        {
                            this.dgv_gozaresh.Rows.Remove(this.dgv_gozaresh.Rows[0]);
                        }
                    }
                }
                catch (Exception exception2)
                {
                    MessageBox.Show(exception2.Message + "خطا در پردازش اطلاعات");
                    this.int_0 = 0;
                    return;
                }
                double num11 = 0.0;
                double num12 = 0.0;
                double num13 = 0.0;
                double num14 = 0.0;
                string str8 = "";
                if (this.dgv_order.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in (IEnumerable) this.dgv_order.Rows)
                    {
                        str8 = "دستگاه:" + row.Cells[13].Value.ToString() + "-کد سفارش:" + row.Cells[0].Value.ToString();
                        num11 = System.Convert.ToDouble(row.Cells[3].Value);
                        num12 = System.Convert.ToDouble(row.Cells[4].Value);
                        num13 = System.Convert.ToDouble(row.Cells[5].Value);
                        num14 = System.Convert.ToDouble(row.Cells[7].Value);
                        double num15 = num11 - num12;
                        double num16 = num13 - num14;
                        if ((num15 > 0.0) | (num16 > 0.0))
                        {
                            this.int_0++;
                            this.dgv_gozaresh.Rows.Add();
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "سفارش تعمیری";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = str8;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = num15;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = "0";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = num16;
                        }
                    }
                }
                if (this.dgv_fast.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_fast.Rows)
                    {
                        str8 = row2.Cells[6].Value.ToString() + "-کد سفارش:" + row2.Cells[0].Value.ToString();
                        num11 = System.Convert.ToDouble(row2.Cells[1].Value);
                        if (num11 > 0.0)
                        {
                            this.int_0++;
                            this.dgv_gozaresh.Rows.Add();
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "خدمات فوری";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = str8;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = "0";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = num11;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = "0";
                        }
                    }
                }
                if (this.dataGridView1.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row3 in (IEnumerable) this.dataGridView1.Rows)
                    {
                        str8 = "فاکتور شماره:" + row3.Cells[0].Value.ToString();
                        string str9 = row3.Cells[0].Value.ToString();
                        double num17 = System.Convert.ToDouble(row3.Cells[8].Value);
                        string str10 = this.class2_0.method_5("SELECT Sum(Com_TPPrice) FROM FaktorTabel where IDFaktor = '" + str9 + "'  ");
                        if ((str10 == "") | (str10 == null))
                        {
                            str10 = "0";
                        }
                        string str11 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where IDFaktor = '" + str9 + "'  ");
                        if ((str11 == "") | (str11 == null))
                        {
                            str11 = "0";
                        }
                        double num18 = (System.Convert.ToDouble(str10) - System.Convert.ToDouble(str11)) - num17;
                        if (num18 > 0.0)
                        {
                            this.int_0++;
                            this.dgv_gozaresh.Rows.Add();
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "فروش قطعه/کالا";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = str8;
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = "0";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = "0";
                            this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = num18;
                        }
                    }
                }
                if (this.dgv_gozaresh.Rows.Count > 0)
                {
                    double num19 = 0.0;
                    double num20 = 0.0;
                    double num21 = 0.0;
                    foreach (DataGridViewRow row4 in (IEnumerable) this.dgv_gozaresh.Rows)
                    {
                        num19 += System.Convert.ToDouble(row4.Cells[3].Value);
                        num20 += System.Convert.ToDouble(row4.Cells[4].Value);
                        num21 += System.Convert.ToDouble(row4.Cells[5].Value);
                    }
                    if (((num19 > 0.0) | (num20 > 0.0)) | (num21 > 0.0))
                    {
                        this.int_0++;
                        this.dgv_gozaresh.Rows.Add();
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[0].Value = this.int_0;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[1].Value = "***جمع کل***";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[2].Value = "***جمع کل***";
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[3].Value = num19;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[4].Value = num20;
                        this.dgv_gozaresh.Rows[this.dgv_gozaresh.Rows.Count - 1].Cells[5].Value = num21;
                    }
                    double num22 = (System.Convert.ToDouble(num19) + System.Convert.ToDouble(num21)) + System.Convert.ToDouble(num20);
                    double num23 = ((num22 - System.Convert.ToDouble(this.string_5)) - System.Convert.ToDouble(this.string_8)) - System.Convert.ToDouble(num);
                    this.txt_SoodSales.Text = num21.ToString();
                    this.txt_SoodRpair.Text = num19.ToString();
                    this.txt_fastservam.Text = num20.ToString();
                    this.txt_Profit.Text = System.Convert.ToString(num23);
                    this.txt_TotalProfit.Text = System.Convert.ToString(num22);
                    try
                    {
                        if (this.dgv_gozaresh.RowCount > 0)
                        {
                            try
                            {
                                this.Cursor = Cursors.WaitCursor;
                                DataTable table = new DataTable();
                                table.Columns.Add("Radifa1");
                                table.Columns.Add("typea1");
                                table.Columns.Add("sharha1");
                                table.Columns.Add("soodta1");
                                table.Columns.Add("soodkha1");
                                table.Columns.Add("soodgha1");
                                DataRow row5 = null;
                                foreach (DataGridViewRow row6 in (IEnumerable) this.dgv_gozaresh.Rows)
                                {
                                    row5 = table.NewRow();
                                    row5["Radifa1"] = row6.Cells["Radifa1"].Value;
                                    row5["typea1"] = row6.Cells["typea1"].Value;
                                    row5["sharha1"] = row6.Cells["sharha1"].Value;
                                    row5["soodta1"] = row6.Cells["soodta1"].Value;
                                    row5["soodkha1"] = row6.Cells["soodkha1"].Value;
                                    row5["soodgha1"] = row6.Cells["soodgha1"].Value;
                                    table.Rows.Add(row5);
                                }
                                DataSet set = new DataSet();
                                if ((table != null) && (table.Rows.Count > 0))
                                {
                                    set.Tables.Add(table);
                                }
                                this.Cursor = Cursors.Arrow;
                            }
                            catch (Exception exception3)
                            {
                                this.Cursor = Cursors.Arrow;
                                MessageBox.Show(exception3.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                base.Close();
                            }
                        }
                    }
                    catch (Exception exception4)
                    {
                        MessageBox.Show(exception4.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                this.int_0 = 0;
            }
        }

        private void txt_fastservam_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_fastservam.Text.Contains("-") && (this.txt_fastservam.Text != string.Empty))
            {
                this.txt_fastservam.Text = string.Format("{0:N0}", double.Parse(this.txt_fastservam.Text.Replace(",", "")));
                this.txt_fastservam.Select(this.txt_fastservam.TextLength, 0);
            }
        }

        private void txt_hoghoogh_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_hoghoogh.Text != string.Empty)
            {
                this.txt_hoghoogh.Text = string.Format("{0:N0}", double.Parse(this.txt_hoghoogh.Text.Replace(",", "")));
                this.txt_hoghoogh.Select(this.txt_hoghoogh.TextLength, 0);
            }
        }

        private void txt_SoodSales_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_Profit.Text.Contains("-") && (this.txt_Profit.Text != string.Empty))
                {
                    this.txt_Profit.Text = string.Format("{0:N0}", double.Parse(this.txt_Profit.Text.Replace(",", "")));
                    this.txt_Profit.Select(this.txt_Profit.TextLength, 0);
                }
                if (this.txt_SoodSales.Text != string.Empty)
                {
                    this.txt_SoodSales.Text = string.Format("{0:N0}", double.Parse(this.txt_SoodSales.Text.Replace(",", "")));
                    this.txt_SoodSales.Select(this.txt_SoodSales.TextLength, 0);
                }
                if (this.txt_SoodRpair.Text != string.Empty)
                {
                    this.txt_SoodRpair.Text = string.Format("{0:N0}", double.Parse(this.txt_SoodRpair.Text.Replace(",", "")));
                    this.txt_SoodRpair.Select(this.txt_SoodRpair.TextLength, 0);
                }
                if (this.txt_loos.Text != string.Empty)
                {
                    this.txt_loos.Text = string.Format("{0:N0}", double.Parse(this.txt_loos.Text.Replace(",", "")));
                    this.txt_loos.Select(this.txt_loos.TextLength, 0);
                }
                if (this.txt_Costs.Text != string.Empty)
                {
                    this.txt_Costs.Text = string.Format("{0:N0}", double.Parse(this.txt_Costs.Text.Replace(",", "")));
                    this.txt_Costs.Select(this.txt_Costs.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_TotalProfit_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_TotalProfit.Text.Contains("-") && (this.txt_TotalProfit.Text != string.Empty))
            {
                this.txt_TotalProfit.Text = string.Format("{0:N0}", double.Parse(this.txt_TotalProfit.Text.Replace(",", "")));
                this.txt_TotalProfit.Select(this.txt_TotalProfit.TextLength, 0);
            }
        }

        private void txt_Year_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }
    }
}

