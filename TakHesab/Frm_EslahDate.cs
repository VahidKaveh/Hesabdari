namespace TakHesab
{
    using DevComponents.DotNetBar;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;

    public class Frm_EslahDate : Form
    {
        private Bedehkar_BestankarTableAdapter bedehkar_BestankarTableAdapter_0;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_10;
        private BindingSource bindingSource_11;
        private BindingSource bindingSource_12;
        private BindingSource bindingSource_13;
        private BindingSource bindingSource_14;
        private BindingSource bindingSource_15;
        private BindingSource bindingSource_16;
        private BindingSource bindingSource_17;
        private BindingSource bindingSource_18;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private BindingSource bindingSource_4;
        private BindingSource bindingSource_5;
        private BindingSource bindingSource_6;
        private BindingSource bindingSource_7;
        private BindingSource bindingSource_8;
        private BindingSource bindingSource_9;
        private Button btneslah;
        private CashAccountTableAdapter cashAccountTableAdapter_0;
        private Class13.Class14 class14_0;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn2;
        private ComponentTableAdapter componentTableAdapter_0;
        private Computer1TableAdapter computer1TableAdapter_0;
        private CostsTableAdapter costsTableAdapter_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private DataGridView dataGridView1;
        private DataGridView dataGridView10;
        private DataGridView dataGridView11;
        private DataGridView dataGridView12;
        private DataGridView dataGridView13;
        private DataGridView dataGridView14;
        private DataGridView dataGridView15;
        private DataGridView dataGridView16;
        private DataGridView dataGridView17;
        private DataGridView dataGridView18;
        private DataGridView dataGridView19;
        private DataGridView dataGridView2;
        private DataGridView dataGridView20;
        private DataGridView dataGridView21;
        private DataGridView dataGridView22;
        private DataGridView dataGridView23;
        private DataGridView dataGridView25;
        private DataGridView dataGridView26;
        private DataGridView dataGridView27;
        private DataGridView dataGridView28;
        private DataGridView dataGridView29;
        private DataGridView dataGridView3;
        private DataGridView dataGridView4;
        private DataGridView dataGridView5;
        private DataGridView dataGridView6;
        private DataGridView dataGridView7;
        private DataGridView dataGridView8;
        private DataGridView dataGridView9;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn5;
        private faktorkharidTableAdapter faktorkharidTableAdapter_0;
        private FaktorTabelTableAdapter faktorTabelTableAdapter_0;
        private GClass12 gclass12_0;
        private GClass5 gclass5_0;
        private GClass6 gclass6_0;
        private GClass9 gclass9_0;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn13;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn14;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn8;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn9;
        private IDFaktorfarTableAdapter idfaktorfarTableAdapter_0;
        private LabelX labelX1;
        private LaptopTableAdapter laptopTableAdapter_0;
        private LiabilityCreditTableAdapter liabilityCreditTableAdapter_0;
        private LoosTTableAdapter loosTTableAdapter_0;
        private n_hesabdataDataSet n_hesabdataDataSet_0;
        private OrdersTableAdapter ordersTableAdapter_0;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn3;
        private DataGridView QmtaHxiPfQ;
        private DataGridViewTextBoxColumn regDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn salesDateDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn salesDateDataGridViewTextBoxColumn2;
        private shfaktorTableAdapter shfaktorTableAdapter_0;
        private SoodcomTableAdapter soodcomTableAdapter_0;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn text3DataGridViewTextBoxColumn;

        public Frm_EslahDate()
        {
            Class16.AhRyqQNzr6TmT();
            this.class14_0 = new Class13.Class14();
            this.InitializeComponent();
        }

        private void btneslah_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                this.bindingSource_1.Filter = string.Format("Reg_Date LIKE '%1399' or Reg_Date LIKE '%1398' or Reg_Date LIKE '%1397'  or Reg_Date LIKE '%1396' or Reg_Date LIKE '%1395' or Reg_Date LIKE '%1394' or Reg_Date LIKE '%1393' or Reg_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView1.Rows.Count > 0)
                {
                    string s = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "";
                    string str5 = "";
                    string str6 = "";
                    for (int i = 0; i < this.dataGridView1.Rows.Count; i++)
                    {
                        str2 = this.dataGridView1.Rows[i].Cells[1].Value.ToString();
                        s = this.dataGridView1.Rows[i].Cells[0].Value.ToString();
                        str6 = str2.Substring(0, 2);
                        str5 = str2.Substring(3, 2);
                        str4 = str2.Substring(6, 4);
                        str3 = str4 + "/" + str5 + "/" + str6;
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Reg_Date= N'", str3, "' WHERE ID=", int.Parse(s) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Reg_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_1.Filter = string.Format("Repaired_Date LIKE '%1399' or Repaired_Date LIKE '%1398' or Repaired_Date LIKE '%1397'  or Repaired_Date LIKE '%1396' or Repaired_Date LIKE '%1395' or Repaired_Date LIKE '%1394' or Repaired_Date LIKE '%1393' or Repaired_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView19.Rows.Count > 0)
                {
                    string str7 = "";
                    string str8 = "";
                    string str9 = "";
                    string str10 = "";
                    string str11 = "";
                    string str12 = "";
                    for (int j = 0; j < this.dataGridView19.Rows.Count; j++)
                    {
                        str8 = this.dataGridView19.Rows[j].Cells[1].Value.ToString();
                        str7 = this.dataGridView19.Rows[j].Cells[0].Value.ToString();
                        str12 = str8.Substring(0, 2);
                        str11 = str8.Substring(3, 2);
                        str10 = str8.Substring(6, 4);
                        str9 = str10 + "/" + str11 + "/" + str12;
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Repaired_Date= N'", str9, "' WHERE ID=", int.Parse(str7) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Repaired_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_1.Filter = string.Format("Delivered_Date LIKE '%1399' or Delivered_Date LIKE '%1398' or Delivered_Date LIKE '%1397'  or Delivered_Date LIKE '%1396' or Delivered_Date LIKE '%1395' or Delivered_Date LIKE '%1394' or Delivered_Date LIKE '%1393' or Delivered_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView20.Rows.Count > 0)
                {
                    string str13 = "";
                    string str14 = "";
                    string str15 = "";
                    string str16 = "";
                    string str17 = "";
                    string str18 = "";
                    for (int k = 0; k < this.dataGridView20.Rows.Count; k++)
                    {
                        str14 = this.dataGridView20.Rows[k].Cells[1].Value.ToString();
                        str13 = this.dataGridView20.Rows[k].Cells[0].Value.ToString();
                        str18 = str14.Substring(0, 2);
                        str17 = str14.Substring(3, 2);
                        str16 = str14.Substring(6, 4);
                        str15 = str16 + "/" + str17 + "/" + str18;
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Delivered_Date= N'", str15, "' WHERE ID=", int.Parse(str13) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Delivered_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_1.Filter = string.Format("Richtext1 LIKE '%1399' or Richtext1 LIKE '%1398' or Richtext1 LIKE '%1397'  or Richtext1 LIKE '%1396' or Richtext1 LIKE '%1395' or Richtext1 LIKE '%1394' or Richtext1 LIKE '%1393' or Richtext1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView21.Rows.Count > 0)
                {
                    string str19 = "";
                    string str20 = "";
                    string str21 = "";
                    string str22 = "";
                    string str23 = "";
                    string str24 = "";
                    for (int m = 0; m < this.dataGridView21.Rows.Count; m++)
                    {
                        str20 = this.dataGridView21.Rows[m].Cells[1].Value.ToString();
                        str19 = this.dataGridView21.Rows[m].Cells[0].Value.ToString();
                        str24 = str20.Substring(0, 2);
                        str23 = str20.Substring(3, 2);
                        str22 = str20.Substring(6, 4);
                        str21 = str22 + "/" + str23 + "/" + str24;
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Richtext1= N'", str21, "' WHERE ID=", int.Parse(str19) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Richtext1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_3.Filter = string.Format("Date_1 LIKE '%1399' or Date_1 LIKE '%1398' or Date_1 LIKE '%1397'  or Date_1 LIKE '%1396' or Date_1 LIKE '%1395' or Date_1 LIKE '%1394' or Date_1 LIKE '%1393' or Date_1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView3.Rows.Count > 0)
                {
                    string str25 = "";
                    string str26 = "";
                    string str27 = "";
                    string str28 = "";
                    string str29 = "";
                    string str30 = "";
                    for (int n = 0; n < this.dataGridView3.Rows.Count; n++)
                    {
                        str26 = this.dataGridView3.Rows[n].Cells[1].Value.ToString();
                        str25 = this.dataGridView3.Rows[n].Cells[0].Value.ToString();
                        str30 = str26.Substring(0, 2);
                        str29 = str26.Substring(3, 2);
                        str28 = str26.Substring(6, 4);
                        str27 = str28 + "/" + str29 + "/" + str30;
                        this.class14_0.method_0(string.Concat(new object[] { "update CashAccount set Date_1= N'", str27, "' WHERE ID=", int.Parse(str25) }));
                    }
                    this.Refresh();
                    this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                    this.bindingSource_3.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_3.Filter = string.Format("Text1 LIKE '%1399' or Text1 LIKE '%1398' or Text1 LIKE '%1397'  or Text1 LIKE '%1396' or Text1 LIKE '%1395' or Text1 LIKE '%1394' or Text1 LIKE '%1393' or Text1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView22.Rows.Count > 0)
                {
                    string str31 = "";
                    string str32 = "";
                    string str33 = "";
                    string str34 = "";
                    string str35 = "";
                    string str36 = "";
                    for (int num6 = 0; num6 < this.dataGridView22.Rows.Count; num6++)
                    {
                        str32 = this.dataGridView22.Rows[num6].Cells[1].Value.ToString();
                        str31 = this.dataGridView22.Rows[num6].Cells[0].Value.ToString();
                        str36 = str32.Substring(0, 2);
                        str35 = str32.Substring(3, 2);
                        str34 = str32.Substring(6, 4);
                        str33 = str34 + "/" + str35 + "/" + str36;
                        this.class14_0.method_0(string.Concat(new object[] { "update CashAccount set Text1= N'", str33, "' WHERE ID=", int.Parse(str31) }));
                    }
                    this.Refresh();
                    this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                    this.bindingSource_3.Filter = string.Format("Text1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_2.Filter = string.Format("Date_1 LIKE '%1399' or Date_1 LIKE '%1398' or Date_1 LIKE '%1397'  or Date_1 LIKE '%1396' or Date_1 LIKE '%1395' or Date_1 LIKE '%1394' or Date_1 LIKE '%1393' or Date_1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView2.Rows.Count > 0)
                {
                    string str37 = "";
                    string str38 = "";
                    string str39 = "";
                    string str40 = "";
                    string str41 = "";
                    string str42 = "";
                    for (int num7 = 0; num7 < this.dataGridView2.Rows.Count; num7++)
                    {
                        str38 = this.dataGridView2.Rows[num7].Cells[1].Value.ToString();
                        str37 = this.dataGridView2.Rows[num7].Cells[0].Value.ToString();
                        str42 = str38.Substring(0, 2);
                        str41 = str38.Substring(3, 2);
                        str40 = str38.Substring(6, 4);
                        str39 = str40 + "/" + str41 + "/" + str42;
                        this.class14_0.method_0(string.Concat(new object[] { "update Bedehkar_Bestankar set Date_1= N'", str39, "' WHERE ID=", int.Parse(str37) }));
                    }
                    this.Refresh();
                    this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                    this.bindingSource_2.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_2.Filter = string.Format("Date_2 LIKE '%1399' or Date_2 LIKE '%1398' or Date_2 LIKE '%1397'  or Date_2 LIKE '%1396' or Date_2 LIKE '%1395' or Date_2 LIKE '%1394' or Date_2 LIKE '%1393' or Date_2 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView23.Rows.Count > 0)
                {
                    string str43 = "";
                    string str44 = "";
                    string str45 = "";
                    string str46 = "";
                    string str47 = "";
                    string str48 = "";
                    for (int num8 = 0; num8 < this.dataGridView23.Rows.Count; num8++)
                    {
                        str44 = this.dataGridView23.Rows[num8].Cells[1].Value.ToString();
                        str43 = this.dataGridView23.Rows[num8].Cells[0].Value.ToString();
                        str48 = str44.Substring(0, 2);
                        str47 = str44.Substring(3, 2);
                        str46 = str44.Substring(6, 4);
                        str45 = str46 + "/" + str47 + "/" + str48;
                        this.class14_0.method_0(string.Concat(new object[] { "update Bedehkar_Bestankar set Date_2= N'", str45, "' WHERE ID=", int.Parse(str43) }));
                    }
                    this.Refresh();
                    this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                    this.bindingSource_2.Filter = string.Format("Date_2 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_4.Filter = string.Format("Date_1 LIKE '%1399' or Date_1 LIKE '%1398' or Date_1 LIKE '%1397'  or Date_1 LIKE '%1396' or Date_1 LIKE '%1395' or Date_1 LIKE '%1394' or Date_1 LIKE '%1393' or Date_1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView4.Rows.Count > 0)
                {
                    string str49 = "";
                    string str50 = "";
                    string str51 = "";
                    string str52 = "";
                    string str53 = "";
                    string str54 = "";
                    for (int num9 = 0; num9 < this.dataGridView4.Rows.Count; num9++)
                    {
                        str50 = this.dataGridView4.Rows[num9].Cells[1].Value.ToString();
                        str49 = this.dataGridView4.Rows[num9].Cells[0].Value.ToString();
                        str54 = str50.Substring(0, 2);
                        str53 = str50.Substring(3, 2);
                        str52 = str50.Substring(6, 4);
                        str51 = str52 + "/" + str53 + "/" + str54;
                        this.class14_0.method_0(string.Concat(new object[] { "update Check1 set Date_1= N'", str51, "' WHERE ID=", int.Parse(str49) }));
                    }
                    this.Refresh();
                    this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                    this.bindingSource_4.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_4.Filter = string.Format("Receipt_Date LIKE '%1399' or Receipt_Date LIKE '%1398' or Receipt_Date LIKE '%1397'  or Receipt_Date LIKE '%1396' or Receipt_Date LIKE '%1395' or Receipt_Date LIKE '%1394' or Receipt_Date LIKE '%1393' or Receipt_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.QmtaHxiPfQ.Rows.Count > 0)
                {
                    string str55 = "";
                    string str56 = "";
                    string str57 = "";
                    string str58 = "";
                    string str59 = "";
                    string str60 = "";
                    for (int num10 = 0; num10 < this.QmtaHxiPfQ.Rows.Count; num10++)
                    {
                        str56 = this.QmtaHxiPfQ.Rows[num10].Cells[1].Value.ToString();
                        str55 = this.QmtaHxiPfQ.Rows[num10].Cells[0].Value.ToString();
                        str60 = str56.Substring(0, 2);
                        str59 = str56.Substring(3, 2);
                        str58 = str56.Substring(6, 4);
                        str57 = str58 + "/" + str59 + "/" + str60;
                        this.class14_0.method_0(string.Concat(new object[] { "update Check1 set Receipt_Date= N'", str57, "' WHERE ID=", int.Parse(str55) }));
                    }
                    this.Refresh();
                    this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                    this.bindingSource_4.Filter = string.Format("Receipt_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_4.Filter = string.Format("Date_2 LIKE '%1399' or Date_2 LIKE '%1398' or Date_2 LIKE '%1397'  or Date_2 LIKE '%1396' or Date_2 LIKE '%1395' or Date_2 LIKE '%1394' or Date_2 LIKE '%1393' or Date_2 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView25.Rows.Count > 0)
                {
                    string str61 = "";
                    string str62 = "";
                    string str63 = "";
                    string str64 = "";
                    string str65 = "";
                    string str66 = "";
                    for (int num11 = 0; num11 < this.dataGridView25.Rows.Count; num11++)
                    {
                        str62 = this.dataGridView25.Rows[num11].Cells[1].Value.ToString();
                        str61 = this.dataGridView25.Rows[num11].Cells[0].Value.ToString();
                        str66 = str62.Substring(0, 2);
                        str65 = str62.Substring(3, 2);
                        str64 = str62.Substring(6, 4);
                        str63 = str64 + "/" + str65 + "/" + str66;
                        this.class14_0.method_0(string.Concat(new object[] { "update Check1 set Date_2= N'", str63, "' WHERE ID=", int.Parse(str61) }));
                    }
                    this.Refresh();
                    this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                    this.bindingSource_4.Filter = string.Format("Date_2 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_5.Filter = string.Format("Com_PDate LIKE '%1399' or Com_PDate LIKE '%1398' or Com_PDate LIKE '%1397'  or Com_PDate LIKE '%1396' or Com_PDate LIKE '%1395' or Com_PDate LIKE '%1394' or Com_PDate LIKE '%1393' or Com_PDate LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView5.Rows.Count > 0)
                {
                    string str67 = "";
                    string str68 = "";
                    string str69 = "";
                    string str70 = "";
                    string str71 = "";
                    string str72 = "";
                    for (int num12 = 0; num12 < this.dataGridView5.Rows.Count; num12++)
                    {
                        str68 = this.dataGridView5.Rows[num12].Cells[1].Value.ToString();
                        str67 = this.dataGridView5.Rows[num12].Cells[0].Value.ToString();
                        str72 = str68.Substring(0, 2);
                        str71 = str68.Substring(3, 2);
                        str70 = str68.Substring(6, 4);
                        str69 = str70 + "/" + str71 + "/" + str72;
                        this.class14_0.method_0(string.Concat(new object[] { "update Component set Com_PDate= N'", str69, "' WHERE ID=", int.Parse(str67) }));
                    }
                    this.Refresh();
                    this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                    this.bindingSource_5.Filter = string.Format("Com_PDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_6.Filter = string.Format("Text2 LIKE '%1399' or Text2 LIKE '%1398' or Text2 LIKE '%1397'  or Text2 LIKE '%1396' or Text2 LIKE '%1395' or Text2 LIKE '%1394' or Text2 LIKE '%1393' or Text2 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView6.Rows.Count > 0)
                {
                    string str73 = "";
                    string str74 = "";
                    string str75 = "";
                    string str76 = "";
                    string str77 = "";
                    string str78 = "";
                    for (int num13 = 0; num13 < this.dataGridView6.Rows.Count; num13++)
                    {
                        str74 = this.dataGridView6.Rows[num13].Cells[1].Value.ToString();
                        str73 = this.dataGridView6.Rows[num13].Cells[0].Value.ToString();
                        str78 = str74.Substring(0, 2);
                        str77 = str74.Substring(3, 2);
                        str76 = str74.Substring(6, 4);
                        str75 = str76 + "/" + str77 + "/" + str78;
                        this.class14_0.method_0(string.Concat(new object[] { "update Computer1 set Text2= N'", str75, "' WHERE ID=", int.Parse(str73) }));
                    }
                    this.Refresh();
                    this.computer1TableAdapter_0.Fill(this.databaseDataSet_0.Computer1);
                    this.bindingSource_6.Filter = string.Format("Text2 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_7.Filter = string.Format("Date_1 LIKE '%1399' or Date_1 LIKE '%1398' or Date_1 LIKE '%1397'  or Date_1 LIKE '%1396' or Date_1 LIKE '%1395' or Date_1 LIKE '%1394' or Date_1 LIKE '%1393' or Date_1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView7.Rows.Count > 0)
                {
                    string str79 = "";
                    string str80 = "";
                    string str81 = "";
                    string str82 = "";
                    string str83 = "";
                    string str84 = "";
                    for (int num14 = 0; num14 < this.dataGridView7.Rows.Count; num14++)
                    {
                        str80 = this.dataGridView7.Rows[num14].Cells[1].Value.ToString();
                        str79 = this.dataGridView7.Rows[num14].Cells[0].Value.ToString();
                        str84 = str80.Substring(0, 2);
                        str83 = str80.Substring(3, 2);
                        str82 = str80.Substring(6, 4);
                        str81 = str82 + "/" + str83 + "/" + str84;
                        this.class14_0.method_0(string.Concat(new object[] { "update Costs set Date_1= N'", str81, "' WHERE ID=", int.Parse(str79) }));
                    }
                    this.Refresh();
                    this.costsTableAdapter_0.Fill(this.databaseDataSet_0.Costs);
                    this.bindingSource_7.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_8.Filter = string.Format("Com_PDate LIKE '%1399' or Com_PDate LIKE '%1398' or Com_PDate LIKE '%1397'  or Com_PDate LIKE '%1396' or Com_PDate LIKE '%1395' or Com_PDate LIKE '%1394' or Com_PDate LIKE '%1393' or Com_PDate LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView8.Rows.Count > 0)
                {
                    string str85 = "";
                    string str86 = "";
                    string str87 = "";
                    string str88 = "";
                    string str89 = "";
                    string str90 = "";
                    for (int num15 = 0; num15 < this.dataGridView8.Rows.Count; num15++)
                    {
                        str86 = this.dataGridView8.Rows[num15].Cells[1].Value.ToString();
                        str85 = this.dataGridView8.Rows[num15].Cells[0].Value.ToString();
                        str90 = str86.Substring(0, 2);
                        str89 = str86.Substring(3, 2);
                        str88 = str86.Substring(6, 4);
                        str87 = str88 + "/" + str89 + "/" + str90;
                        this.class14_0.method_0(string.Concat(new object[] { "update faktorkharid set Com_PDate= N'", str87, "' WHERE ID=", int.Parse(str85) }));
                    }
                    this.Refresh();
                    this.faktorkharidTableAdapter_0.Fill(this.n_hesabdataDataSet_0.faktorkharid);
                    this.bindingSource_8.Filter = string.Format("Com_PDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_9.Filter = string.Format("PaymentDate LIKE '%1399' or PaymentDate LIKE '%1398' or PaymentDate LIKE '%1397'  or PaymentDate LIKE '%1396' or PaymentDate LIKE '%1395' or PaymentDate LIKE '%1394' or PaymentDate LIKE '%1393' or PaymentDate LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView9.Rows.Count > 0)
                {
                    string str91 = "";
                    string str92 = "";
                    string str93 = "";
                    string str94 = "";
                    string str95 = "";
                    string str96 = "";
                    for (int num16 = 0; num16 < this.dataGridView9.Rows.Count; num16++)
                    {
                        str92 = this.dataGridView9.Rows[num16].Cells[1].Value.ToString();
                        str91 = this.dataGridView9.Rows[num16].Cells[0].Value.ToString();
                        str96 = str92.Substring(0, 2);
                        str95 = str92.Substring(3, 2);
                        str94 = str92.Substring(6, 4);
                        str93 = str94 + "/" + str95 + "/" + str96;
                        this.class14_0.method_0(string.Concat(new object[] { "update FaktorTabel set PaymentDate= N'", str93, "' WHERE ID=", int.Parse(str91) }));
                    }
                    this.Refresh();
                    this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                    this.bindingSource_9.Filter = string.Format("PaymentDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_9.Filter = string.Format("SalesDate LIKE '%1399' or SalesDate LIKE '%1398' or SalesDate LIKE '%1397'  or SalesDate LIKE '%1396' or SalesDate LIKE '%1395' or SalesDate LIKE '%1394' or SalesDate LIKE '%1393' or SalesDate LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView26.Rows.Count > 0)
                {
                    string str97 = "";
                    string str98 = "";
                    string str99 = "";
                    string str100 = "";
                    string str101 = "";
                    string str102 = "";
                    for (int num17 = 0; num17 < this.dataGridView26.Rows.Count; num17++)
                    {
                        str98 = this.dataGridView26.Rows[num17].Cells[1].Value.ToString();
                        str97 = this.dataGridView26.Rows[num17].Cells[0].Value.ToString();
                        str102 = str98.Substring(0, 2);
                        str101 = str98.Substring(3, 2);
                        str100 = str98.Substring(6, 4);
                        str99 = str100 + "/" + str101 + "/" + str102;
                        this.class14_0.method_0(string.Concat(new object[] { "update FaktorTabel set SalesDate= N'", str99, "' WHERE ID=", int.Parse(str97) }));
                    }
                    this.Refresh();
                    this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                    this.bindingSource_9.Filter = string.Format("SalesDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_10.Filter = string.Format("Sales_Date LIKE '%1399' or Sales_Date LIKE '%1398' or Sales_Date LIKE '%1397'  or Sales_Date LIKE '%1396' or Sales_Date LIKE '%1395' or Sales_Date LIKE '%1394' or Sales_Date LIKE '%1393' or Sales_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView10.Rows.Count > 0)
                {
                    string str103 = "";
                    string str104 = "";
                    string str105 = "";
                    string str106 = "";
                    string str107 = "";
                    string str108 = "";
                    for (int num18 = 0; num18 < this.dataGridView10.Rows.Count; num18++)
                    {
                        str104 = this.dataGridView10.Rows[num18].Cells[1].Value.ToString();
                        str103 = this.dataGridView10.Rows[num18].Cells[0].Value.ToString();
                        str108 = str104.Substring(0, 2);
                        str107 = str104.Substring(3, 2);
                        str106 = str104.Substring(6, 4);
                        str105 = str106 + "/" + str107 + "/" + str108;
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktor set Sales_Date= N'", str105, "' WHERE ID=", int.Parse(str103) }));
                    }
                    this.Refresh();
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.bindingSource_10.Filter = string.Format("Sales_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_10.Filter = string.Format("Payment_Date LIKE '%1399' or Payment_Date LIKE '%1398' or Payment_Date LIKE '%1397'  or Payment_Date LIKE '%1396' or Payment_Date LIKE '%1395' or Payment_Date LIKE '%1394' or Payment_Date LIKE '%1393' or Payment_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView27.Rows.Count > 0)
                {
                    string str109 = "";
                    string str110 = "";
                    string str111 = "";
                    string str112 = "";
                    string str113 = "";
                    string str114 = "";
                    for (int num19 = 0; num19 < this.dataGridView27.Rows.Count; num19++)
                    {
                        str110 = this.dataGridView27.Rows[num19].Cells[1].Value.ToString();
                        str109 = this.dataGridView27.Rows[num19].Cells[0].Value.ToString();
                        str114 = str110.Substring(0, 2);
                        str113 = str110.Substring(3, 2);
                        str112 = str110.Substring(6, 4);
                        str111 = str112 + "/" + str113 + "/" + str114;
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktor set Payment_Date= N'", str111, "' WHERE ID=", int.Parse(str109) }));
                    }
                    this.Refresh();
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.bindingSource_10.Filter = string.Format("Payment_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_11.Filter = string.Format("Sales_Date LIKE '%1399' or Sales_Date LIKE '%1398' or Sales_Date LIKE '%1397'  or Sales_Date LIKE '%1396' or Sales_Date LIKE '%1395' or Sales_Date LIKE '%1394' or Sales_Date LIKE '%1393' or Sales_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView11.Rows.Count > 0)
                {
                    string str115 = "";
                    string str116 = "";
                    string str117 = "";
                    string str118 = "";
                    string str119 = "";
                    string str120 = "";
                    for (int num20 = 0; num20 < this.dataGridView11.Rows.Count; num20++)
                    {
                        str116 = this.dataGridView11.Rows[num20].Cells[1].Value.ToString();
                        str115 = this.dataGridView11.Rows[num20].Cells[0].Value.ToString();
                        str120 = str116.Substring(0, 2);
                        str119 = str116.Substring(3, 2);
                        str118 = str116.Substring(6, 4);
                        str117 = str118 + "/" + str119 + "/" + str120;
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktorfar set Sales_Date= N'", str117, "' WHERE ID=", int.Parse(str115) }));
                    }
                    this.Refresh();
                    this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
                    this.bindingSource_11.Filter = string.Format("Sales_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_11.Filter = string.Format("Payment_Date LIKE '%1399' or Payment_Date LIKE '%1398' or Payment_Date LIKE '%1397'  or Payment_Date LIKE '%1396' or Payment_Date LIKE '%1395' or Payment_Date LIKE '%1394' or Payment_Date LIKE '%1393' or Payment_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView28.Rows.Count > 0)
                {
                    string str121 = "";
                    string str122 = "";
                    string str123 = "";
                    string str124 = "";
                    string str125 = "";
                    string str126 = "";
                    for (int num21 = 0; num21 < this.dataGridView28.Rows.Count; num21++)
                    {
                        str122 = this.dataGridView28.Rows[num21].Cells[1].Value.ToString();
                        str121 = this.dataGridView28.Rows[num21].Cells[0].Value.ToString();
                        str126 = str122.Substring(0, 2);
                        str125 = str122.Substring(3, 2);
                        str124 = str122.Substring(6, 4);
                        str123 = str124 + "/" + str125 + "/" + str126;
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktorfar set Payment_Date= N'", str123, "' WHERE ID=", int.Parse(str121) }));
                    }
                    this.Refresh();
                    this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
                    this.bindingSource_11.Filter = string.Format("Payment_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_0.Filter = string.Format("Text1 LIKE '%1399' or Text1 LIKE '%1398' or Text1 LIKE '%1397'  or Text1 LIKE '%1396' or Text1 LIKE '%1395' or Text1 LIKE '%1394' or Text1 LIKE '%1393' or Text1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView17.Rows.Count > 0)
                {
                    string str127 = "";
                    string str128 = "";
                    string str129 = "";
                    string str130 = "";
                    string str131 = "";
                    string str132 = "";
                    for (int num22 = 0; num22 < this.dataGridView17.Rows.Count; num22++)
                    {
                        str128 = this.dataGridView17.Rows[num22].Cells[1].Value.ToString();
                        str127 = this.dataGridView17.Rows[num22].Cells[0].Value.ToString();
                        str132 = str128.Substring(0, 2);
                        str131 = str128.Substring(3, 2);
                        str130 = str128.Substring(6, 4);
                        str129 = str130 + "/" + str131 + "/" + str132;
                        this.class14_0.method_0(string.Concat(new object[] { "update Laptop set Text1= N'", str129, "' WHERE ID=", int.Parse(str127) }));
                    }
                    this.Refresh();
                    this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                    this.bindingSource_0.Filter = string.Format("Text1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_13.Filter = string.Format("Text3 LIKE '%1399' or Text3 LIKE '%1398' or Text3 LIKE '%1397'  or Text3 LIKE '%1396' or Text3 LIKE '%1395' or Text3 LIKE '%1394' or Text3 LIKE '%1393' or Text3 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView16.Rows.Count > 0)
                {
                    string str133 = "";
                    string str134 = "";
                    string str135 = "";
                    string str136 = "";
                    string str137 = "";
                    string str138 = "";
                    for (int num23 = 0; num23 < this.dataGridView16.Rows.Count; num23++)
                    {
                        str134 = this.dataGridView16.Rows[num23].Cells[1].Value.ToString();
                        str133 = this.dataGridView16.Rows[num23].Cells[0].Value.ToString();
                        str138 = str134.Substring(0, 2);
                        str137 = str134.Substring(3, 2);
                        str136 = str134.Substring(6, 4);
                        str135 = str136 + "/" + str137 + "/" + str138;
                        this.class14_0.method_0(string.Concat(new object[] { "update Laptop1 set Text3= N'", str135, "' WHERE ID=", int.Parse(str133) }));
                    }
                    this.Refresh();
                    this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
                    this.bindingSource_13.Filter = string.Format("Text3 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_14.Filter = string.Format("Payment_Date LIKE '%1399' or Payment_Date LIKE '%1398' or Payment_Date LIKE '%1397'  or Payment_Date LIKE '%1396' or Payment_Date LIKE '%1395' or Payment_Date LIKE '%1394' or Payment_Date LIKE '%1393' or Payment_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView15.Rows.Count > 0)
                {
                    string str139 = "";
                    string str140 = "";
                    string str141 = "";
                    string str142 = "";
                    string str143 = "";
                    string str144 = "";
                    for (int num24 = 0; num24 < this.dataGridView15.Rows.Count; num24++)
                    {
                        str140 = this.dataGridView15.Rows[num24].Cells[1].Value.ToString();
                        str139 = this.dataGridView15.Rows[num24].Cells[0].Value.ToString();
                        str144 = str140.Substring(0, 2);
                        str143 = str140.Substring(3, 2);
                        str142 = str140.Substring(6, 4);
                        str141 = str142 + "/" + str143 + "/" + str144;
                        this.class14_0.method_0(string.Concat(new object[] { "update LiabilityCredit set Payment_Date= N'", str141, "' WHERE ID=", int.Parse(str139) }));
                    }
                    this.Refresh();
                    this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
                    this.bindingSource_14.Filter = string.Format("Payment_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_14.Filter = string.Format("Receipt_Date LIKE '%1399' or Receipt_Date LIKE '%1398' or Receipt_Date LIKE '%1397'  or Receipt_Date LIKE '%1396' or Receipt_Date LIKE '%1395' or Receipt_Date LIKE '%1394' or Receipt_Date LIKE '%1393' or Receipt_Date LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView29.Rows.Count > 0)
                {
                    string str145 = "";
                    string str146 = "";
                    string str147 = "";
                    string str148 = "";
                    string str149 = "";
                    string str150 = "";
                    for (int num25 = 0; num25 < this.dataGridView29.Rows.Count; num25++)
                    {
                        str146 = this.dataGridView29.Rows[num25].Cells[1].Value.ToString();
                        str145 = this.dataGridView29.Rows[num25].Cells[0].Value.ToString();
                        str150 = str146.Substring(0, 2);
                        str149 = str146.Substring(3, 2);
                        str148 = str146.Substring(6, 4);
                        str147 = str148 + "/" + str149 + "/" + str150;
                        this.class14_0.method_0(string.Concat(new object[] { "update LiabilityCredit set Receipt_Date= N'", str147, "' WHERE ID=", int.Parse(str145) }));
                    }
                    this.Refresh();
                    this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
                    this.bindingSource_14.Filter = string.Format("Receipt_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_15.Filter = string.Format("Date_1 LIKE '%1399' or Date_1 LIKE '%1398' or Date_1 LIKE '%1397'  or Date_1 LIKE '%1396' or Date_1 LIKE '%1395' or Date_1 LIKE '%1394' or Date_1 LIKE '%1393' or Date_1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView14.Rows.Count > 0)
                {
                    string str151 = "";
                    string str152 = "";
                    string str153 = "";
                    string str154 = "";
                    string str155 = "";
                    string str156 = "";
                    for (int num26 = 0; num26 < this.dataGridView14.Rows.Count; num26++)
                    {
                        str152 = this.dataGridView14.Rows[num26].Cells[1].Value.ToString();
                        str151 = this.dataGridView14.Rows[num26].Cells[0].Value.ToString();
                        str156 = str152.Substring(0, 2);
                        str155 = str152.Substring(3, 2);
                        str154 = str152.Substring(6, 4);
                        str153 = str154 + "/" + str155 + "/" + str156;
                        this.class14_0.method_0(string.Concat(new object[] { "update LoosT set Date_1= N'", str153, "' WHERE ID=", int.Parse(str151) }));
                    }
                    this.Refresh();
                    this.loosTTableAdapter_0.Fill(this.databaseDataSet_0.LoosT);
                    this.bindingSource_15.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_16.Filter = string.Format("Com_PDate LIKE '%1399' or Com_PDate LIKE '%1398' or Com_PDate LIKE '%1397'  or Com_PDate LIKE '%1396' or Com_PDate LIKE '%1395' or Com_PDate LIKE '%1394' or Com_PDate LIKE '%1393' or Com_PDate LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView13.Rows.Count > 0)
                {
                    string str157 = "";
                    string str158 = "";
                    string str159 = "";
                    string str160 = "";
                    string str161 = "";
                    string str162 = "";
                    for (int num27 = 0; num27 < this.dataGridView13.Rows.Count; num27++)
                    {
                        str158 = this.dataGridView13.Rows[num27].Cells[1].Value.ToString();
                        str157 = this.dataGridView13.Rows[num27].Cells[0].Value.ToString();
                        str162 = str158.Substring(0, 2);
                        str161 = str158.Substring(3, 2);
                        str160 = str158.Substring(6, 4);
                        str159 = str160 + "/" + str161 + "/" + str162;
                        this.class14_0.method_0(string.Concat(new object[] { "update shfaktor set Com_PDate= N'", str159, "' WHERE ID=", int.Parse(str157) }));
                    }
                    this.Refresh();
                    this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
                    this.bindingSource_16.Filter = string.Format("Com_PDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_17.Filter = string.Format("Date_1 LIKE '%1399' or Date_1 LIKE '%1398' or Date_1 LIKE '%1397'  or Date_1 LIKE '%1396' or Date_1 LIKE '%1395' or Date_1 LIKE '%1394' or Date_1 LIKE '%1393' or Date_1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView12.Rows.Count > 0)
                {
                    string str163 = "";
                    string str164 = "";
                    string str165 = "";
                    string str166 = "";
                    string str167 = "";
                    string str168 = "";
                    for (int num28 = 0; num28 < this.dataGridView12.Rows.Count; num28++)
                    {
                        str164 = this.dataGridView12.Rows[num28].Cells[1].Value.ToString();
                        str163 = this.dataGridView12.Rows[num28].Cells[0].Value.ToString();
                        str168 = str164.Substring(0, 2);
                        str167 = str164.Substring(3, 2);
                        str166 = str164.Substring(6, 4);
                        str165 = str166 + "/" + str167 + "/" + str168;
                        this.class14_0.method_0(string.Concat(new object[] { "update Soodcom set Date_1= N'", str165, "' WHERE ID=", int.Parse(str163) }));
                    }
                    this.Refresh();
                    this.soodcomTableAdapter_0.Fill(this.databaseDataSet_0.Soodcom);
                    this.bindingSource_17.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_18.Filter = string.Format("Text1 LIKE '%1399' or Text1 LIKE '%1398' or Text1 LIKE '%1397'  or Text1 LIKE '%1396' or Text1 LIKE '%1395' or Text1 LIKE '%1394' or Text1 LIKE '%1393' or Text1 LIKE '%1392'   ", new object[0]);
                this.Refresh();
                if (this.dataGridView18.Rows.Count > 0)
                {
                    string str169 = "";
                    string str170 = "";
                    string str171 = "";
                    string str172 = "";
                    string str173 = "";
                    string str174 = "";
                    for (int num29 = 0; num29 < this.dataGridView18.Rows.Count; num29++)
                    {
                        str170 = this.dataGridView18.Rows[num29].Cells[1].Value.ToString();
                        str169 = this.dataGridView18.Rows[num29].Cells[0].Value.ToString();
                        str174 = str170.Substring(0, 2);
                        str173 = str170.Substring(3, 2);
                        str172 = str170.Substring(6, 4);
                        str171 = str172 + "/" + str173 + "/" + str174;
                        this.class14_0.method_0(string.Concat(new object[] { "update ZTabel2 set Text1= N'", str171, "' WHERE ID=", int.Parse(str169) }));
                    }
                    this.Refresh();
                    this.gclass9_0.Fill(this.databaseDataSet_0.ZTabel2);
                    this.bindingSource_18.Filter = string.Format("Text1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            this.Refresh();
            this.Refresh();
            this.Cursor = Cursors.WaitCursor;
            this.gclass9_0.Fill(this.databaseDataSet_0.ZTabel2);
            this.soodcomTableAdapter_0.Fill(this.databaseDataSet_0.Soodcom);
            this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
            this.loosTTableAdapter_0.Fill(this.databaseDataSet_0.LoosT);
            this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
            this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
            this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
            this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
            this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
            this.faktorkharidTableAdapter_0.Fill(this.n_hesabdataDataSet_0.faktorkharid);
            this.costsTableAdapter_0.Fill(this.databaseDataSet_0.Costs);
            this.computer1TableAdapter_0.Fill(this.databaseDataSet_0.Computer1);
            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
            this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
            this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
            this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
            this.Refresh();
            this.Refresh();
            try
            {
                this.bindingSource_1.Filter = string.Format("Reg_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView1.Rows.Count > 0)
                {
                    string str175 = "";
                    string str176 = "";
                    string str177 = "";
                    for (int num30 = 0; num30 < this.dataGridView1.Rows.Count; num30++)
                    {
                        str176 = this.dataGridView1.Rows[num30].Cells[1].Value.ToString();
                        str175 = this.dataGridView1.Rows[num30].Cells[0].Value.ToString();
                        str177 = str176.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Reg_Date= N'", str177, "' WHERE ID=", int.Parse(str175) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Reg_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_1.Filter = string.Format("Repaired_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView19.Rows.Count > 0)
                {
                    string str178 = "";
                    string str179 = "";
                    string str180 = "";
                    for (int num31 = 0; num31 < this.dataGridView19.Rows.Count; num31++)
                    {
                        str179 = this.dataGridView19.Rows[num31].Cells[1].Value.ToString();
                        str178 = this.dataGridView19.Rows[num31].Cells[0].Value.ToString();
                        str180 = str179.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Repaired_Date= N'", str180, "' WHERE ID=", int.Parse(str178) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Repaired_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_1.Filter = string.Format("Delivered_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView20.Rows.Count > 0)
                {
                    string str181 = "";
                    string str182 = "";
                    string str183 = "";
                    for (int num32 = 0; num32 < this.dataGridView20.Rows.Count; num32++)
                    {
                        str182 = this.dataGridView20.Rows[num32].Cells[1].Value.ToString();
                        str181 = this.dataGridView20.Rows[num32].Cells[0].Value.ToString();
                        str183 = str182.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Delivered_Date= N'", str183, "' WHERE ID=", int.Parse(str181) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Delivered_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_1.Filter = string.Format("Richtext1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView21.Rows.Count > 0)
                {
                    string str184 = "";
                    string str185 = "";
                    string str186 = "";
                    for (int num33 = 0; num33 < this.dataGridView21.Rows.Count; num33++)
                    {
                        str185 = this.dataGridView21.Rows[num33].Cells[1].Value.ToString();
                        str184 = this.dataGridView21.Rows[num33].Cells[0].Value.ToString();
                        str186 = str185.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Orders set Richtext1= N'", str186, "' WHERE ID=", int.Parse(str184) }));
                    }
                    this.Refresh();
                    this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
                    this.bindingSource_1.Filter = string.Format("Richtext1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_3.Filter = string.Format("Date_1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView3.Rows.Count > 0)
                {
                    string str187 = "";
                    string str188 = "";
                    string str189 = "";
                    for (int num34 = 0; num34 < this.dataGridView3.Rows.Count; num34++)
                    {
                        str188 = this.dataGridView3.Rows[num34].Cells[1].Value.ToString();
                        str187 = this.dataGridView3.Rows[num34].Cells[0].Value.ToString();
                        str189 = str188.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update CashAccount set Date_1= N'", str189, "' WHERE ID=", int.Parse(str187) }));
                    }
                    this.Refresh();
                    this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                    this.bindingSource_3.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_3.Filter = string.Format("Text1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView22.Rows.Count > 0)
                {
                    string str190 = "";
                    string str191 = "";
                    string str192 = "";
                    for (int num35 = 0; num35 < this.dataGridView22.Rows.Count; num35++)
                    {
                        str191 = this.dataGridView22.Rows[num35].Cells[1].Value.ToString();
                        str190 = this.dataGridView22.Rows[num35].Cells[0].Value.ToString();
                        str192 = str191.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update CashAccount set Text1= N'", str192, "' WHERE ID=", int.Parse(str190) }));
                    }
                    this.Refresh();
                    this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
                    this.bindingSource_3.Filter = string.Format("Text1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_2.Filter = string.Format("Date_1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView2.Rows.Count > 0)
                {
                    string str193 = "";
                    string str194 = "";
                    string str195 = "";
                    for (int num36 = 0; num36 < this.dataGridView2.Rows.Count; num36++)
                    {
                        str194 = this.dataGridView2.Rows[num36].Cells[1].Value.ToString();
                        str193 = this.dataGridView2.Rows[num36].Cells[0].Value.ToString();
                        str195 = str194.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Bedehkar_Bestankar set Date_1= N'", str195, "' WHERE ID=", int.Parse(str193) }));
                    }
                    this.Refresh();
                    this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                    this.bindingSource_2.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_2.Filter = string.Format("Date_2 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView23.Rows.Count > 0)
                {
                    string str196 = "";
                    string str197 = "";
                    string str198 = "";
                    for (int num37 = 0; num37 < this.dataGridView23.Rows.Count; num37++)
                    {
                        str197 = this.dataGridView23.Rows[num37].Cells[1].Value.ToString();
                        str196 = this.dataGridView23.Rows[num37].Cells[0].Value.ToString();
                        str198 = str197.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Bedehkar_Bestankar set Date_2= N'", str198, "' WHERE ID=", int.Parse(str196) }));
                    }
                    this.Refresh();
                    this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                    this.bindingSource_2.Filter = string.Format("Date_2 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_4.Filter = string.Format("Date_1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView4.Rows.Count > 0)
                {
                    string str199 = "";
                    string str200 = "";
                    string str201 = "";
                    for (int num38 = 0; num38 < this.dataGridView4.Rows.Count; num38++)
                    {
                        str200 = this.dataGridView4.Rows[num38].Cells[1].Value.ToString();
                        str199 = this.dataGridView4.Rows[num38].Cells[0].Value.ToString();
                        str201 = str200.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Check1 set Date_1= N'", str201, "' WHERE ID=", int.Parse(str199) }));
                    }
                    this.Refresh();
                    this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                    this.bindingSource_4.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_4.Filter = string.Format("Receipt_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.QmtaHxiPfQ.Rows.Count > 0)
                {
                    string str202 = "";
                    string str203 = "";
                    string str204 = "";
                    for (int num39 = 0; num39 < this.QmtaHxiPfQ.Rows.Count; num39++)
                    {
                        str203 = this.QmtaHxiPfQ.Rows[num39].Cells[1].Value.ToString();
                        str202 = this.QmtaHxiPfQ.Rows[num39].Cells[0].Value.ToString();
                        str204 = str203.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Check1 set Receipt_Date= N'", str204, "' WHERE ID=", int.Parse(str202) }));
                    }
                    this.Refresh();
                    this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                    this.bindingSource_4.Filter = string.Format("Receipt_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_4.Filter = string.Format("Date_2 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView25.Rows.Count > 0)
                {
                    string str205 = "";
                    string str206 = "";
                    string str207 = "";
                    for (int num40 = 0; num40 < this.dataGridView25.Rows.Count; num40++)
                    {
                        str206 = this.dataGridView25.Rows[num40].Cells[1].Value.ToString();
                        str205 = this.dataGridView25.Rows[num40].Cells[0].Value.ToString();
                        str207 = str206.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Check1 set Date_2= N'", str207, "' WHERE ID=", int.Parse(str205) }));
                    }
                    this.Refresh();
                    this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                    this.bindingSource_4.Filter = string.Format("Date_2 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_5.Filter = string.Format("Com_PDate LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView5.Rows.Count > 0)
                {
                    string str208 = "";
                    string str209 = "";
                    string str210 = "";
                    for (int num41 = 0; num41 < this.dataGridView5.Rows.Count; num41++)
                    {
                        str209 = this.dataGridView5.Rows[num41].Cells[1].Value.ToString();
                        str208 = this.dataGridView5.Rows[num41].Cells[0].Value.ToString();
                        str210 = str209.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Component set Com_PDate= N'", str210, "' WHERE ID=", int.Parse(str208) }));
                    }
                    this.Refresh();
                    this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                    this.bindingSource_5.Filter = string.Format("Com_PDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_6.Filter = string.Format("Text2 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView6.Rows.Count > 0)
                {
                    string str211 = "";
                    string str212 = "";
                    string str213 = "";
                    for (int num42 = 0; num42 < this.dataGridView6.Rows.Count; num42++)
                    {
                        str212 = this.dataGridView6.Rows[num42].Cells[1].Value.ToString();
                        str211 = this.dataGridView6.Rows[num42].Cells[0].Value.ToString();
                        str213 = str212.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Computer1 set Text2= N'", str213, "' WHERE ID=", int.Parse(str211) }));
                    }
                    this.Refresh();
                    this.computer1TableAdapter_0.Fill(this.databaseDataSet_0.Computer1);
                    this.bindingSource_6.Filter = string.Format("Text2 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_7.Filter = string.Format("Date_1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView7.Rows.Count > 0)
                {
                    string str214 = "";
                    string str215 = "";
                    string str216 = "";
                    for (int num43 = 0; num43 < this.dataGridView7.Rows.Count; num43++)
                    {
                        str215 = this.dataGridView7.Rows[num43].Cells[1].Value.ToString();
                        str214 = this.dataGridView7.Rows[num43].Cells[0].Value.ToString();
                        str216 = str215.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Costs set Date_1= N'", str216, "' WHERE ID=", int.Parse(str214) }));
                    }
                    this.Refresh();
                    this.costsTableAdapter_0.Fill(this.databaseDataSet_0.Costs);
                    this.bindingSource_7.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_8.Filter = string.Format("Com_PDate LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView8.Rows.Count > 0)
                {
                    string str217 = "";
                    string str218 = "";
                    string str219 = "";
                    for (int num44 = 0; num44 < this.dataGridView8.Rows.Count; num44++)
                    {
                        str218 = this.dataGridView8.Rows[num44].Cells[1].Value.ToString();
                        str217 = this.dataGridView8.Rows[num44].Cells[0].Value.ToString();
                        str219 = str218.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update faktorkharid set Com_PDate= N'", str219, "' WHERE ID=", int.Parse(str217) }));
                    }
                    this.Refresh();
                    this.faktorkharidTableAdapter_0.Fill(this.n_hesabdataDataSet_0.faktorkharid);
                    this.bindingSource_8.Filter = string.Format("Com_PDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_9.Filter = string.Format("PaymentDate LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView9.Rows.Count > 0)
                {
                    string str220 = "";
                    string str221 = "";
                    string str222 = "";
                    for (int num45 = 0; num45 < this.dataGridView9.Rows.Count; num45++)
                    {
                        str221 = this.dataGridView9.Rows[num45].Cells[1].Value.ToString();
                        str220 = this.dataGridView9.Rows[num45].Cells[0].Value.ToString();
                        str222 = str221.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update FaktorTabel set PaymentDate= N'", str222, "' WHERE ID=", int.Parse(str220) }));
                    }
                    this.Refresh();
                    this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                    this.bindingSource_9.Filter = string.Format("PaymentDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_9.Filter = string.Format("SalesDate LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView26.Rows.Count > 0)
                {
                    string str223 = "";
                    string str224 = "";
                    string str225 = "";
                    for (int num46 = 0; num46 < this.dataGridView26.Rows.Count; num46++)
                    {
                        str224 = this.dataGridView26.Rows[num46].Cells[1].Value.ToString();
                        str223 = this.dataGridView26.Rows[num46].Cells[0].Value.ToString();
                        str225 = str224.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update FaktorTabel set SalesDate= N'", str225, "' WHERE ID=", int.Parse(str223) }));
                    }
                    this.Refresh();
                    this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
                    this.bindingSource_9.Filter = string.Format("SalesDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_10.Filter = string.Format("Sales_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView10.Rows.Count > 0)
                {
                    string str226 = "";
                    string str227 = "";
                    string str228 = "";
                    for (int num47 = 0; num47 < this.dataGridView10.Rows.Count; num47++)
                    {
                        str227 = this.dataGridView10.Rows[num47].Cells[1].Value.ToString();
                        str226 = this.dataGridView10.Rows[num47].Cells[0].Value.ToString();
                        str228 = str227.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktor set Sales_Date= N'", str228, "' WHERE ID=", int.Parse(str226) }));
                    }
                    this.Refresh();
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.bindingSource_10.Filter = string.Format("Sales_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_10.Filter = string.Format("Payment_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView27.Rows.Count > 0)
                {
                    string str229 = "";
                    string str230 = "";
                    string str231 = "";
                    for (int num48 = 0; num48 < this.dataGridView27.Rows.Count; num48++)
                    {
                        str230 = this.dataGridView27.Rows[num48].Cells[1].Value.ToString();
                        str229 = this.dataGridView27.Rows[num48].Cells[0].Value.ToString();
                        str231 = str230.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktor set Payment_Date= N'", str231, "' WHERE ID=", int.Parse(str229) }));
                    }
                    this.Refresh();
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.bindingSource_10.Filter = string.Format("Payment_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_11.Filter = string.Format("Sales_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView11.Rows.Count > 0)
                {
                    string str232 = "";
                    string str233 = "";
                    string str234 = "";
                    for (int num49 = 0; num49 < this.dataGridView11.Rows.Count; num49++)
                    {
                        str233 = this.dataGridView11.Rows[num49].Cells[1].Value.ToString();
                        str232 = this.dataGridView11.Rows[num49].Cells[0].Value.ToString();
                        str234 = str233.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktorfar set Sales_Date= N'", str234, "' WHERE ID=", int.Parse(str232) }));
                    }
                    this.Refresh();
                    this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
                    this.bindingSource_11.Filter = string.Format("Sales_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_11.Filter = string.Format("Payment_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView28.Rows.Count > 0)
                {
                    string str235 = "";
                    string str236 = "";
                    string str237 = "";
                    for (int num50 = 0; num50 < this.dataGridView28.Rows.Count; num50++)
                    {
                        str236 = this.dataGridView28.Rows[num50].Cells[1].Value.ToString();
                        str235 = this.dataGridView28.Rows[num50].Cells[0].Value.ToString();
                        str237 = str236.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update IDFaktorfar set Payment_Date= N'", str237, "' WHERE ID=", int.Parse(str235) }));
                    }
                    this.Refresh();
                    this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
                    this.bindingSource_11.Filter = string.Format("Payment_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_0.Filter = string.Format("Text1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView17.Rows.Count > 0)
                {
                    string str238 = "";
                    string str239 = "";
                    string str240 = "";
                    for (int num51 = 0; num51 < this.dataGridView17.Rows.Count; num51++)
                    {
                        str239 = this.dataGridView17.Rows[num51].Cells[1].Value.ToString();
                        str238 = this.dataGridView17.Rows[num51].Cells[0].Value.ToString();
                        str240 = str239.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Laptop set Text1= N'", str240, "' WHERE ID=", int.Parse(str238) }));
                    }
                    this.Refresh();
                    this.laptopTableAdapter_0.Fill(this.databaseDataSet_0.Laptop);
                    this.bindingSource_0.Filter = string.Format("Text1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_13.Filter = string.Format("Text3 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView16.Rows.Count > 0)
                {
                    string str241 = "";
                    string str242 = "";
                    string str243 = "";
                    for (int num52 = 0; num52 < this.dataGridView16.Rows.Count; num52++)
                    {
                        str242 = this.dataGridView16.Rows[num52].Cells[1].Value.ToString();
                        str241 = this.dataGridView16.Rows[num52].Cells[0].Value.ToString();
                        str243 = str242.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Laptop1 set Text3= N'", str243, "' WHERE ID=", int.Parse(str241) }));
                    }
                    this.Refresh();
                    this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
                    this.bindingSource_13.Filter = string.Format("Text3 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_14.Filter = string.Format("Payment_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView15.Rows.Count > 0)
                {
                    string str244 = "";
                    string str245 = "";
                    string str246 = "";
                    for (int num53 = 0; num53 < this.dataGridView15.Rows.Count; num53++)
                    {
                        str245 = this.dataGridView15.Rows[num53].Cells[1].Value.ToString();
                        str244 = this.dataGridView15.Rows[num53].Cells[0].Value.ToString();
                        str246 = str245.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update LiabilityCredit set Payment_Date= N'", str246, "' WHERE ID=", int.Parse(str244) }));
                    }
                    this.Refresh();
                    this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
                    this.bindingSource_14.Filter = string.Format("Payment_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_14.Filter = string.Format("Receipt_Date LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView29.Rows.Count > 0)
                {
                    string str247 = "";
                    string str248 = "";
                    string str249 = "";
                    for (int num54 = 0; num54 < this.dataGridView29.Rows.Count; num54++)
                    {
                        str248 = this.dataGridView29.Rows[num54].Cells[1].Value.ToString();
                        str247 = this.dataGridView29.Rows[num54].Cells[0].Value.ToString();
                        str249 = str248.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update LiabilityCredit set Receipt_Date= N'", str249, "' WHERE ID=", int.Parse(str247) }));
                    }
                    this.Refresh();
                    this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
                    this.bindingSource_14.Filter = string.Format("Receipt_Date LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_15.Filter = string.Format("Date_1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView14.Rows.Count > 0)
                {
                    string str250 = "";
                    string str251 = "";
                    string str252 = "";
                    for (int num55 = 0; num55 < this.dataGridView14.Rows.Count; num55++)
                    {
                        str251 = this.dataGridView14.Rows[num55].Cells[1].Value.ToString();
                        str250 = this.dataGridView14.Rows[num55].Cells[0].Value.ToString();
                        str252 = str251.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update LoosT set Date_1= N'", str252, "' WHERE ID=", int.Parse(str250) }));
                    }
                    this.Refresh();
                    this.loosTTableAdapter_0.Fill(this.databaseDataSet_0.LoosT);
                    this.bindingSource_15.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_16.Filter = string.Format("Com_PDate LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView13.Rows.Count > 0)
                {
                    string str253 = "";
                    string str254 = "";
                    string str255 = "";
                    for (int num56 = 0; num56 < this.dataGridView13.Rows.Count; num56++)
                    {
                        str254 = this.dataGridView13.Rows[num56].Cells[1].Value.ToString();
                        str253 = this.dataGridView13.Rows[num56].Cells[0].Value.ToString();
                        str255 = str254.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update shfaktor set Com_PDate= N'", str255, "' WHERE ID=", int.Parse(str253) }));
                    }
                    this.Refresh();
                    this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
                    this.bindingSource_16.Filter = string.Format("Com_PDate LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_17.Filter = string.Format("Date_1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView12.Rows.Count > 0)
                {
                    string str256 = "";
                    string str257 = "";
                    string str258 = "";
                    for (int num57 = 0; num57 < this.dataGridView12.Rows.Count; num57++)
                    {
                        str257 = this.dataGridView12.Rows[num57].Cells[1].Value.ToString();
                        str256 = this.dataGridView12.Rows[num57].Cells[0].Value.ToString();
                        str258 = str257.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update Soodcom set Date_1= N'", str258, "' WHERE ID=", int.Parse(str256) }));
                    }
                    this.Refresh();
                    this.soodcomTableAdapter_0.Fill(this.databaseDataSet_0.Soodcom);
                    this.bindingSource_17.Filter = string.Format("Date_1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            try
            {
                this.bindingSource_18.Filter = string.Format("Text1 LIKE '%-%' ", new object[0]);
                this.Refresh();
                if (this.dataGridView18.Rows.Count > 0)
                {
                    string str259 = "";
                    string str260 = "";
                    string str261 = "";
                    for (int num58 = 0; num58 < this.dataGridView18.Rows.Count; num58++)
                    {
                        str260 = this.dataGridView18.Rows[num58].Cells[1].Value.ToString();
                        str259 = this.dataGridView18.Rows[num58].Cells[0].Value.ToString();
                        str261 = str260.Replace("-", "/");
                        this.class14_0.method_0(string.Concat(new object[] { "update ZTabel2 set Text1= N'", str261, "' WHERE ID=", int.Parse(str259) }));
                    }
                    this.Refresh();
                    this.gclass9_0.Fill(this.databaseDataSet_0.ZTabel2);
                    this.bindingSource_18.Filter = string.Format("Text1 LIKE '%/%' ", new object[0]);
                    this.Refresh();
                }
            }
            catch
            {
            }
            this.Cursor = Cursors.Arrow;
            MessageBox.Show("عملیات اصلاح تاریخ با موفقیت انجام شد");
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

        private void Frm_EslahDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_EslahDate_Load(object sender, EventArgs e)
        {
            this.gclass9_0.Fill(this.databaseDataSet_0.ZTabel2);
            this.soodcomTableAdapter_0.Fill(this.databaseDataSet_0.Soodcom);
            this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
            this.loosTTableAdapter_0.Fill(this.databaseDataSet_0.LoosT);
            this.liabilityCreditTableAdapter_0.Fill(this.databaseDataSet_0.LiabilityCredit);
            this.gclass12_0.Fill(this.databaseDataSet_0.Laptop1);
            this.idfaktorfarTableAdapter_0.Fill(this.databaseDataSet_0.GClass2_0);
            this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
            this.faktorTabelTableAdapter_0.Fill(this.databaseDataSet_0.FaktorTabel);
            this.faktorkharidTableAdapter_0.Fill(this.n_hesabdataDataSet_0.faktorkharid);
            this.costsTableAdapter_0.Fill(this.databaseDataSet_0.Costs);
            this.computer1TableAdapter_0.Fill(this.databaseDataSet_0.Computer1);
            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
            this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
            this.cashAccountTableAdapter_0.Fill(this.databaseDataSet_0.CashAccount);
            this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
            this.ordersTableAdapter_0.Fill(this.databaseDataSet_0.Orders);
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_EslahDate));
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.laptopTableAdapter_0 = new LaptopTableAdapter();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.grp_Orders = new GroupBox();
            this.labelX1 = new LabelX();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_1 = new StiReport();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_2 = new StiReport();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.dataGridView1 = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.regDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.dataGridView2 = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.dataGridView3 = new DataGridView();
            this.iDDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.dataGridView4 = new DataGridView();
            this.iDDataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.bindingSource_4 = new BindingSource(this.icontainer_0);
            this.dataGridView5 = new DataGridView();
            this.iDDataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_5 = new BindingSource(this.icontainer_0);
            this.dataGridView6 = new DataGridView();
            this.iDDataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_6 = new BindingSource(this.icontainer_0);
            this.dataGridView7 = new DataGridView();
            this.iDDataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.bindingSource_7 = new BindingSource(this.icontainer_0);
            this.dataGridView8 = new DataGridView();
            this.iDDataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_8 = new BindingSource(this.icontainer_0);
            this.n_hesabdataDataSet_0 = new n_hesabdataDataSet();
            this.dataGridView9 = new DataGridView();
            this.iDDataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_9 = new BindingSource(this.icontainer_0);
            this.dataGridView10 = new DataGridView();
            this.iDDataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            this.salesDateDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_10 = new BindingSource(this.icontainer_0);
            this.dataGridView11 = new DataGridView();
            this.iDDataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            this.salesDateDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.bindingSource_11 = new BindingSource(this.icontainer_0);
            this.dataGridView12 = new DataGridView();
            this.iDDataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.bindingSource_17 = new BindingSource(this.icontainer_0);
            this.dataGridView13 = new DataGridView();
            this.iDDataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.bindingSource_16 = new BindingSource(this.icontainer_0);
            this.dataGridView14 = new DataGridView();
            this.iDDataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.bindingSource_15 = new BindingSource(this.icontainer_0);
            this.dataGridView15 = new DataGridView();
            this.iDDataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.bindingSource_14 = new BindingSource(this.icontainer_0);
            this.dataGridView16 = new DataGridView();
            this.iDDataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            this.text3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_13 = new BindingSource(this.icontainer_0);
            this.dataGridView17 = new DataGridView();
            this.iDDataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_12 = new BindingSource(this.icontainer_0);
            this.dataGridView18 = new DataGridView();
            this.iDDataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.bindingSource_18 = new BindingSource(this.icontainer_0);
            this.ordersTableAdapter_0 = new OrdersTableAdapter();
            this.bedehkar_BestankarTableAdapter_0 = new Bedehkar_BestankarTableAdapter();
            this.cashAccountTableAdapter_0 = new CashAccountTableAdapter();
            this.gclass5_0 = new GClass5();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.computer1TableAdapter_0 = new Computer1TableAdapter();
            this.costsTableAdapter_0 = new CostsTableAdapter();
            this.faktorkharidTableAdapter_0 = new faktorkharidTableAdapter();
            this.faktorTabelTableAdapter_0 = new FaktorTabelTableAdapter();
            this.gclass6_0 = new GClass6();
            this.idfaktorfarTableAdapter_0 = new IDFaktorfarTableAdapter();
            this.gclass12_0 = new GClass12();
            this.liabilityCreditTableAdapter_0 = new LiabilityCreditTableAdapter();
            this.loosTTableAdapter_0 = new LoosTTableAdapter();
            this.shfaktorTableAdapter_0 = new shfaktorTableAdapter();
            this.soodcomTableAdapter_0 = new SoodcomTableAdapter();
            this.gclass9_0 = new GClass9();
            this.dataGridView19 = new DataGridView();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.dataGridView20 = new DataGridView();
            this.dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            this.dataGridView21 = new DataGridView();
            this.dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            this.btneslah = new Button();
            this.dataGridView22 = new DataGridView();
            this.dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.dataGridView23 = new DataGridView();
            this.dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            this.QmtaHxiPfQ = new DataGridView();
            this.dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            this.dataGridView25 = new DataGridView();
            this.dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            this.dataGridView26 = new DataGridView();
            this.dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            this.dataGridView27 = new DataGridView();
            this.dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            this.dataGridView28 = new DataGridView();
            this.dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
            this.dataGridView29 = new DataGridView();
            this.dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.grp_Orders.SuspendLayout();
            ((ISupportInitialize) this.dataGridView1).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.dataGridView2).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.dataGridView3).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            ((ISupportInitialize) this.dataGridView4).BeginInit();
            ((ISupportInitialize) this.bindingSource_4).BeginInit();
            ((ISupportInitialize) this.dataGridView5).BeginInit();
            ((ISupportInitialize) this.bindingSource_5).BeginInit();
            ((ISupportInitialize) this.dataGridView6).BeginInit();
            ((ISupportInitialize) this.bindingSource_6).BeginInit();
            ((ISupportInitialize) this.dataGridView7).BeginInit();
            ((ISupportInitialize) this.bindingSource_7).BeginInit();
            ((ISupportInitialize) this.dataGridView8).BeginInit();
            ((ISupportInitialize) this.bindingSource_8).BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            ((ISupportInitialize) this.dataGridView9).BeginInit();
            ((ISupportInitialize) this.bindingSource_9).BeginInit();
            ((ISupportInitialize) this.dataGridView10).BeginInit();
            ((ISupportInitialize) this.bindingSource_10).BeginInit();
            ((ISupportInitialize) this.dataGridView11).BeginInit();
            ((ISupportInitialize) this.bindingSource_11).BeginInit();
            ((ISupportInitialize) this.dataGridView12).BeginInit();
            ((ISupportInitialize) this.bindingSource_17).BeginInit();
            ((ISupportInitialize) this.dataGridView13).BeginInit();
            ((ISupportInitialize) this.bindingSource_16).BeginInit();
            ((ISupportInitialize) this.dataGridView14).BeginInit();
            ((ISupportInitialize) this.bindingSource_15).BeginInit();
            ((ISupportInitialize) this.dataGridView15).BeginInit();
            ((ISupportInitialize) this.bindingSource_14).BeginInit();
            ((ISupportInitialize) this.dataGridView16).BeginInit();
            ((ISupportInitialize) this.bindingSource_13).BeginInit();
            ((ISupportInitialize) this.dataGridView17).BeginInit();
            ((ISupportInitialize) this.bindingSource_12).BeginInit();
            ((ISupportInitialize) this.dataGridView18).BeginInit();
            ((ISupportInitialize) this.bindingSource_18).BeginInit();
            ((ISupportInitialize) this.dataGridView19).BeginInit();
            ((ISupportInitialize) this.dataGridView20).BeginInit();
            ((ISupportInitialize) this.dataGridView21).BeginInit();
            ((ISupportInitialize) this.dataGridView22).BeginInit();
            ((ISupportInitialize) this.dataGridView23).BeginInit();
            ((ISupportInitialize) this.QmtaHxiPfQ).BeginInit();
            ((ISupportInitialize) this.dataGridView25).BeginInit();
            ((ISupportInitialize) this.dataGridView26).BeginInit();
            ((ISupportInitialize) this.dataGridView27).BeginInit();
            ((ISupportInitialize) this.dataGridView28).BeginInit();
            ((ISupportInitialize) this.dataGridView29).BeginInit();
            base.SuspendLayout();
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.laptopTableAdapter_0.ClearBeforeFill = true;
            this.bindingSource_0.DataMember = "Laptop";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.grp_Orders.Controls.Add(this.labelX1);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(5, 5);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x3bd, 0x5d);
            this.grp_Orders.TabIndex = 0x13;
            this.grp_Orders.TabStop = false;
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
            this.labelX1.Location = new Point(6, 0x13);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x3b2, 0x3f);
            this.labelX1.TabIndex = 20;
            this.labelX1.Text = manager.GetString("labelX1.Text");
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "1a4ed17585374182b18a84c149343b49";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "76565ec0d33c4b59b79b5277fc05c703";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet_2);
            this.stiReport_2.ReportGuid = "e2cf5573b50c41a9b81c06fcaec98da5";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.regDateDataGridViewTextBoxColumn });
            this.dataGridView1.DataSource = this.bindingSource_1;
            this.dataGridView1.Location = new Point(0x4e4, 180);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.Size = new Size(0x95, 0x4a);
            this.dataGridView1.TabIndex = 20;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 50;
            this.regDateDataGridViewTextBoxColumn.DataPropertyName = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.HeaderText = "Reg_Date";
            this.regDateDataGridViewTextBoxColumn.Name = "regDateDataGridViewTextBoxColumn";
            this.regDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.regDateDataGridViewTextBoxColumn.Width = 90;
            this.bindingSource_1.DataMember = "Orders";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.date1DataGridViewTextBoxColumn });
            this.dataGridView2.DataSource = this.bindingSource_2;
            this.dataGridView2.Location = new Point(0x18b, 180);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            this.dataGridView2.RowHeadersVisible = false;
            this.dataGridView2.Size = new Size(0x7b, 0x4a);
            this.dataGridView2.TabIndex = 0x15;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Width = 40;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn.Width = 80;
            this.bindingSource_2.DataMember = "Bedehkar_Bestankar";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.dataGridView3.AllowUserToAddRows = false;
            this.dataGridView3.AllowUserToDeleteRows = false;
            this.dataGridView3.AutoGenerateColumns = false;
            this.dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn2, this.date1DataGridViewTextBoxColumn1 });
            this.dataGridView3.DataSource = this.bindingSource_3;
            this.dataGridView3.Location = new Point(0x290, 180);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.ReadOnly = true;
            this.dataGridView3.RowHeadersVisible = false;
            this.dataGridView3.Size = new Size(0x81, 0x4a);
            this.dataGridView3.TabIndex = 0x16;
            this.iDDataGridViewTextBoxColumn2.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn2.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn2.Name = "iDDataGridViewTextBoxColumn2";
            this.iDDataGridViewTextBoxColumn2.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn2.Width = 40;
            this.date1DataGridViewTextBoxColumn1.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn1.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn1.Name = "date1DataGridViewTextBoxColumn1";
            this.date1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn1.Width = 80;
            this.bindingSource_3.DataMember = "CashAccount";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.dataGridView4.AllowUserToAddRows = false;
            this.dataGridView4.AllowUserToDeleteRows = false;
            this.dataGridView4.AutoGenerateColumns = false;
            this.dataGridView4.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn3, this.date1DataGridViewTextBoxColumn2 });
            this.dataGridView4.DataSource = this.bindingSource_4;
            this.dataGridView4.Location = new Point(0x84, 180);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.ReadOnly = true;
            this.dataGridView4.RowHeadersVisible = false;
            this.dataGridView4.Size = new Size(0x81, 0x4a);
            this.dataGridView4.TabIndex = 0x17;
            this.iDDataGridViewTextBoxColumn3.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn3.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn3.Name = "iDDataGridViewTextBoxColumn3";
            this.iDDataGridViewTextBoxColumn3.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn3.Width = 40;
            this.date1DataGridViewTextBoxColumn2.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn2.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn2.Name = "date1DataGridViewTextBoxColumn2";
            this.date1DataGridViewTextBoxColumn2.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn2.Width = 80;
            this.bindingSource_4.DataMember = "Check1";
            this.bindingSource_4.DataSource = this.databaseDataSet_0;
            this.dataGridView5.AllowUserToAddRows = false;
            this.dataGridView5.AllowUserToDeleteRows = false;
            this.dataGridView5.AutoGenerateColumns = false;
            this.dataGridView5.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView5.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn4, this.comPDateDataGridViewTextBoxColumn });
            this.dataGridView5.DataSource = this.bindingSource_5;
            this.dataGridView5.Location = new Point(0x473, 260);
            this.dataGridView5.Name = "dataGridView5";
            this.dataGridView5.ReadOnly = true;
            this.dataGridView5.RowHeadersVisible = false;
            this.dataGridView5.Size = new Size(0x86, 0x4a);
            this.dataGridView5.TabIndex = 0x18;
            this.iDDataGridViewTextBoxColumn4.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn4.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn4.Name = "iDDataGridViewTextBoxColumn4";
            this.iDDataGridViewTextBoxColumn4.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn4.Width = 50;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn.Width = 80;
            this.bindingSource_5.DataMember = "Component";
            this.bindingSource_5.DataSource = this.databaseDataSet_0;
            this.dataGridView6.AllowUserToAddRows = false;
            this.dataGridView6.AllowUserToDeleteRows = false;
            this.dataGridView6.AutoGenerateColumns = false;
            this.dataGridView6.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView6.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn5, this.text2DataGridViewTextBoxColumn });
            this.dataGridView6.DataSource = this.bindingSource_6;
            this.dataGridView6.Location = new Point(0x3f3, 260);
            this.dataGridView6.Name = "dataGridView6";
            this.dataGridView6.ReadOnly = true;
            this.dataGridView6.RowHeadersVisible = false;
            this.dataGridView6.Size = new Size(0x7e, 0x4a);
            this.dataGridView6.TabIndex = 0x19;
            this.iDDataGridViewTextBoxColumn5.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn5.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn5.Name = "iDDataGridViewTextBoxColumn5";
            this.iDDataGridViewTextBoxColumn5.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn5.Width = 40;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Width = 80;
            this.bindingSource_6.DataMember = "Computer1";
            this.bindingSource_6.DataSource = this.databaseDataSet_0;
            this.dataGridView7.AllowUserToAddRows = false;
            this.dataGridView7.AllowUserToDeleteRows = false;
            this.dataGridView7.AutoGenerateColumns = false;
            this.dataGridView7.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView7.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn6, this.date1DataGridViewTextBoxColumn3 });
            this.dataGridView7.DataSource = this.bindingSource_7;
            this.dataGridView7.Location = new Point(880, 260);
            this.dataGridView7.Name = "dataGridView7";
            this.dataGridView7.ReadOnly = true;
            this.dataGridView7.RowHeadersVisible = false;
            this.dataGridView7.Size = new Size(0x80, 0x4a);
            this.dataGridView7.TabIndex = 0x1a;
            this.iDDataGridViewTextBoxColumn6.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn6.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn6.Name = "iDDataGridViewTextBoxColumn6";
            this.iDDataGridViewTextBoxColumn6.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn6.Width = 40;
            this.date1DataGridViewTextBoxColumn3.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn3.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn3.Name = "date1DataGridViewTextBoxColumn3";
            this.date1DataGridViewTextBoxColumn3.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn3.Width = 80;
            this.bindingSource_7.DataMember = "Costs";
            this.bindingSource_7.DataSource = this.databaseDataSet_0;
            this.dataGridView8.AllowUserToAddRows = false;
            this.dataGridView8.AllowUserToDeleteRows = false;
            this.dataGridView8.AutoGenerateColumns = false;
            this.dataGridView8.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView8.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn7, this.comPDateDataGridViewTextBoxColumn1 });
            this.dataGridView8.DataSource = this.bindingSource_8;
            this.dataGridView8.Location = new Point(750, 260);
            this.dataGridView8.Name = "dataGridView8";
            this.dataGridView8.ReadOnly = true;
            this.dataGridView8.RowHeadersVisible = false;
            this.dataGridView8.Size = new Size(0x80, 0x4a);
            this.dataGridView8.TabIndex = 0x1b;
            this.iDDataGridViewTextBoxColumn7.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn7.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn7.Name = "iDDataGridViewTextBoxColumn7";
            this.iDDataGridViewTextBoxColumn7.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn7.Width = 40;
            this.comPDateDataGridViewTextBoxColumn1.DataPropertyName = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn1.HeaderText = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn1.Name = "comPDateDataGridViewTextBoxColumn1";
            this.comPDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn1.Width = 80;
            this.bindingSource_8.DataMember = "faktorkharid";
            this.bindingSource_8.DataSource = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.dataGridView9.AllowUserToAddRows = false;
            this.dataGridView9.AllowUserToDeleteRows = false;
            this.dataGridView9.AutoGenerateColumns = false;
            this.dataGridView9.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView9.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn8, this.paymentDateDataGridViewTextBoxColumn });
            this.dataGridView9.DataSource = this.bindingSource_9;
            this.dataGridView9.Location = new Point(0x26d, 260);
            this.dataGridView9.Name = "dataGridView9";
            this.dataGridView9.ReadOnly = true;
            this.dataGridView9.RowHeadersVisible = false;
            this.dataGridView9.Size = new Size(0x7e, 0x4a);
            this.dataGridView9.TabIndex = 0x1c;
            this.iDDataGridViewTextBoxColumn8.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn8.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn8.Name = "iDDataGridViewTextBoxColumn8";
            this.iDDataGridViewTextBoxColumn8.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn8.Width = 40;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "PaymentDate";
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "PaymentDate";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.Width = 80;
            this.bindingSource_9.DataMember = "FaktorTabel";
            this.bindingSource_9.DataSource = this.databaseDataSet_0;
            this.dataGridView10.AllowUserToAddRows = false;
            this.dataGridView10.AllowUserToDeleteRows = false;
            this.dataGridView10.AutoGenerateColumns = false;
            this.dataGridView10.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView10.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn9, this.salesDateDataGridViewTextBoxColumn1 });
            this.dataGridView10.DataSource = this.bindingSource_10;
            this.dataGridView10.Location = new Point(0x162, 260);
            this.dataGridView10.Name = "dataGridView10";
            this.dataGridView10.ReadOnly = true;
            this.dataGridView10.RowHeadersVisible = false;
            this.dataGridView10.Size = new Size(0x88, 0x4a);
            this.dataGridView10.TabIndex = 0x1d;
            this.iDDataGridViewTextBoxColumn9.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn9.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn9.Name = "iDDataGridViewTextBoxColumn9";
            this.iDDataGridViewTextBoxColumn9.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn9.Width = 50;
            this.salesDateDataGridViewTextBoxColumn1.DataPropertyName = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn1.HeaderText = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn1.Name = "salesDateDataGridViewTextBoxColumn1";
            this.salesDateDataGridViewTextBoxColumn1.ReadOnly = true;
            this.salesDateDataGridViewTextBoxColumn1.Width = 80;
            this.bindingSource_10.DataMember = "IDFaktor";
            this.bindingSource_10.DataSource = this.databaseDataSet_0;
            this.dataGridView11.AllowUserToAddRows = false;
            this.dataGridView11.AllowUserToDeleteRows = false;
            this.dataGridView11.AutoGenerateColumns = false;
            this.dataGridView11.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView11.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn10, this.salesDateDataGridViewTextBoxColumn2 });
            this.dataGridView11.DataSource = this.bindingSource_11;
            this.dataGridView11.Location = new Point(90, 260);
            this.dataGridView11.Name = "dataGridView11";
            this.dataGridView11.ReadOnly = true;
            this.dataGridView11.RowHeadersVisible = false;
            this.dataGridView11.Size = new Size(0x7e, 0x4a);
            this.dataGridView11.TabIndex = 30;
            this.iDDataGridViewTextBoxColumn10.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn10.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn10.Name = "iDDataGridViewTextBoxColumn10";
            this.iDDataGridViewTextBoxColumn10.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn10.Width = 40;
            this.salesDateDataGridViewTextBoxColumn2.DataPropertyName = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn2.HeaderText = "Sales_Date";
            this.salesDateDataGridViewTextBoxColumn2.Name = "salesDateDataGridViewTextBoxColumn2";
            this.salesDateDataGridViewTextBoxColumn2.ReadOnly = true;
            this.salesDateDataGridViewTextBoxColumn2.Width = 80;
            this.bindingSource_11.DataMember = "IDFaktorfar";
            this.bindingSource_11.DataSource = this.databaseDataSet_0;
            this.dataGridView12.AllowUserToAddRows = false;
            this.dataGridView12.AllowUserToDeleteRows = false;
            this.dataGridView12.AutoGenerateColumns = false;
            this.dataGridView12.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView12.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn16, this.date1DataGridViewTextBoxColumn5 });
            this.dataGridView12.DataSource = this.bindingSource_17;
            this.dataGridView12.Location = new Point(0x1c9, 340);
            this.dataGridView12.Name = "dataGridView12";
            this.dataGridView12.ReadOnly = true;
            this.dataGridView12.RowHeadersVisible = false;
            this.dataGridView12.Size = new Size(0x7f, 0x47);
            this.dataGridView12.TabIndex = 0x24;
            this.iDDataGridViewTextBoxColumn16.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn16.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn16.Name = "iDDataGridViewTextBoxColumn16";
            this.iDDataGridViewTextBoxColumn16.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn16.Width = 40;
            this.date1DataGridViewTextBoxColumn5.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn5.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn5.Name = "date1DataGridViewTextBoxColumn5";
            this.date1DataGridViewTextBoxColumn5.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn5.Width = 80;
            this.bindingSource_17.DataMember = "Soodcom";
            this.bindingSource_17.DataSource = this.databaseDataSet_0;
            this.dataGridView13.AllowUserToAddRows = false;
            this.dataGridView13.AllowUserToDeleteRows = false;
            this.dataGridView13.AutoGenerateColumns = false;
            this.dataGridView13.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView13.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn15, this.comPDateDataGridViewTextBoxColumn2 });
            this.dataGridView13.DataSource = this.bindingSource_16;
            this.dataGridView13.Location = new Point(590, 340);
            this.dataGridView13.Name = "dataGridView13";
            this.dataGridView13.ReadOnly = true;
            this.dataGridView13.RowHeadersVisible = false;
            this.dataGridView13.Size = new Size(0x80, 0x47);
            this.dataGridView13.TabIndex = 0x23;
            this.iDDataGridViewTextBoxColumn15.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn15.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn15.Name = "iDDataGridViewTextBoxColumn15";
            this.iDDataGridViewTextBoxColumn15.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn15.Width = 40;
            this.comPDateDataGridViewTextBoxColumn2.DataPropertyName = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn2.HeaderText = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn2.Name = "comPDateDataGridViewTextBoxColumn2";
            this.comPDateDataGridViewTextBoxColumn2.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn2.Width = 80;
            this.bindingSource_16.DataMember = "shfaktor";
            this.bindingSource_16.DataSource = this.n_hesabdataDataSet_0;
            this.dataGridView14.AllowUserToAddRows = false;
            this.dataGridView14.AllowUserToDeleteRows = false;
            this.dataGridView14.AutoGenerateColumns = false;
            this.dataGridView14.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView14.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn14, this.date1DataGridViewTextBoxColumn4 });
            this.dataGridView14.DataSource = this.bindingSource_15;
            this.dataGridView14.Location = new Point(0x2d4, 340);
            this.dataGridView14.Name = "dataGridView14";
            this.dataGridView14.ReadOnly = true;
            this.dataGridView14.RowHeadersVisible = false;
            this.dataGridView14.Size = new Size(0x80, 0x47);
            this.dataGridView14.TabIndex = 0x22;
            this.iDDataGridViewTextBoxColumn14.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn14.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn14.Name = "iDDataGridViewTextBoxColumn14";
            this.iDDataGridViewTextBoxColumn14.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn14.Width = 40;
            this.date1DataGridViewTextBoxColumn4.DataPropertyName = "Date_1";
            this.date1DataGridViewTextBoxColumn4.HeaderText = "Date_1";
            this.date1DataGridViewTextBoxColumn4.Name = "date1DataGridViewTextBoxColumn4";
            this.date1DataGridViewTextBoxColumn4.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn4.Width = 80;
            this.bindingSource_15.DataMember = "LoosT";
            this.bindingSource_15.DataSource = this.databaseDataSet_0;
            this.dataGridView15.AllowUserToAddRows = false;
            this.dataGridView15.AllowUserToDeleteRows = false;
            this.dataGridView15.AutoGenerateColumns = false;
            this.dataGridView15.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView15.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn13, this.paymentDateDataGridViewTextBoxColumn3 });
            this.dataGridView15.DataSource = this.bindingSource_14;
            this.dataGridView15.Location = new Point(990, 340);
            this.dataGridView15.Name = "dataGridView15";
            this.dataGridView15.ReadOnly = true;
            this.dataGridView15.RowHeadersVisible = false;
            this.dataGridView15.Size = new Size(0x7e, 0x47);
            this.dataGridView15.TabIndex = 0x21;
            this.iDDataGridViewTextBoxColumn13.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn13.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn13.Name = "iDDataGridViewTextBoxColumn13";
            this.iDDataGridViewTextBoxColumn13.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn13.Width = 40;
            this.paymentDateDataGridViewTextBoxColumn3.DataPropertyName = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn3.HeaderText = "Payment_Date";
            this.paymentDateDataGridViewTextBoxColumn3.Name = "paymentDateDataGridViewTextBoxColumn3";
            this.paymentDateDataGridViewTextBoxColumn3.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn3.Width = 80;
            this.bindingSource_14.DataMember = "LiabilityCredit";
            this.bindingSource_14.DataSource = this.databaseDataSet_0;
            this.dataGridView16.AllowUserToAddRows = false;
            this.dataGridView16.AllowUserToDeleteRows = false;
            this.dataGridView16.AutoGenerateColumns = false;
            this.dataGridView16.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView16.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn12, this.text3DataGridViewTextBoxColumn });
            this.dataGridView16.DataSource = this.bindingSource_13;
            this.dataGridView16.Location = new Point(0x462, 340);
            this.dataGridView16.Name = "dataGridView16";
            this.dataGridView16.ReadOnly = true;
            this.dataGridView16.RowHeadersVisible = false;
            this.dataGridView16.Size = new Size(130, 0x47);
            this.dataGridView16.TabIndex = 0x20;
            this.iDDataGridViewTextBoxColumn12.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn12.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn12.Name = "iDDataGridViewTextBoxColumn12";
            this.iDDataGridViewTextBoxColumn12.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn12.Width = 40;
            this.text3DataGridViewTextBoxColumn.DataPropertyName = "Text3";
            this.text3DataGridViewTextBoxColumn.HeaderText = "Text3";
            this.text3DataGridViewTextBoxColumn.Name = "text3DataGridViewTextBoxColumn";
            this.text3DataGridViewTextBoxColumn.ReadOnly = true;
            this.text3DataGridViewTextBoxColumn.Width = 80;
            this.bindingSource_13.DataMember = "Laptop1";
            this.bindingSource_13.DataSource = this.databaseDataSet_0;
            this.dataGridView17.AllowUserToAddRows = false;
            this.dataGridView17.AllowUserToDeleteRows = false;
            this.dataGridView17.AutoGenerateColumns = false;
            this.dataGridView17.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView17.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn11, this.text1DataGridViewTextBoxColumn1 });
            this.dataGridView17.DataSource = this.bindingSource_12;
            this.dataGridView17.Location = new Point(0x4ea, 340);
            this.dataGridView17.Name = "dataGridView17";
            this.dataGridView17.ReadOnly = true;
            this.dataGridView17.RowHeadersVisible = false;
            this.dataGridView17.Size = new Size(0x8f, 0x47);
            this.dataGridView17.TabIndex = 0x1f;
            this.iDDataGridViewTextBoxColumn11.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn11.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn11.Name = "iDDataGridViewTextBoxColumn11";
            this.iDDataGridViewTextBoxColumn11.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn11.Width = 50;
            this.text1DataGridViewTextBoxColumn1.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn1.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn1.Name = "text1DataGridViewTextBoxColumn1";
            this.text1DataGridViewTextBoxColumn1.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn1.Width = 80;
            this.bindingSource_12.DataMember = "Laptop";
            this.bindingSource_12.DataSource = this.databaseDataSet_0;
            this.dataGridView18.AllowUserToAddRows = false;
            this.dataGridView18.AllowUserToDeleteRows = false;
            this.dataGridView18.AutoGenerateColumns = false;
            this.dataGridView18.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView18.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn17, this.text1DataGridViewTextBoxColumn2 });
            this.dataGridView18.DataSource = this.bindingSource_18;
            this.dataGridView18.Location = new Point(310, 340);
            this.dataGridView18.Name = "dataGridView18";
            this.dataGridView18.ReadOnly = true;
            this.dataGridView18.RowHeadersVisible = false;
            this.dataGridView18.Size = new Size(0x8d, 0x47);
            this.dataGridView18.TabIndex = 0x25;
            this.iDDataGridViewTextBoxColumn17.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn17.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn17.Name = "iDDataGridViewTextBoxColumn17";
            this.iDDataGridViewTextBoxColumn17.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn17.Width = 50;
            this.text1DataGridViewTextBoxColumn2.DataPropertyName = "Text1";
            this.text1DataGridViewTextBoxColumn2.HeaderText = "Text1";
            this.text1DataGridViewTextBoxColumn2.Name = "text1DataGridViewTextBoxColumn2";
            this.text1DataGridViewTextBoxColumn2.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn2.Width = 80;
            this.bindingSource_18.DataMember = "ZTabel2";
            this.bindingSource_18.DataSource = this.databaseDataSet_0;
            this.ordersTableAdapter_0.ClearBeforeFill = true;
            this.bedehkar_BestankarTableAdapter_0.ClearBeforeFill = true;
            this.cashAccountTableAdapter_0.ClearBeforeFill = true;
            this.gclass5_0.ClearBeforeFill = true;
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.computer1TableAdapter_0.ClearBeforeFill = true;
            this.costsTableAdapter_0.ClearBeforeFill = true;
            this.faktorkharidTableAdapter_0.ClearBeforeFill = true;
            this.faktorTabelTableAdapter_0.ClearBeforeFill = true;
            this.gclass6_0.ClearBeforeFill = true;
            this.idfaktorfarTableAdapter_0.ClearBeforeFill = true;
            this.gclass12_0.ClearBeforeFill = true;
            this.liabilityCreditTableAdapter_0.ClearBeforeFill = true;
            this.loosTTableAdapter_0.ClearBeforeFill = true;
            this.shfaktorTableAdapter_0.ClearBeforeFill = true;
            this.soodcomTableAdapter_0.ClearBeforeFill = true;
            this.gclass9_0.ClearBeforeFill = true;
            this.dataGridView19.AllowUserToAddRows = false;
            this.dataGridView19.AllowUserToDeleteRows = false;
            this.dataGridView19.AutoGenerateColumns = false;
            this.dataGridView19.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView19.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.dataGridViewTextBoxColumn3 });
            this.dataGridView19.DataSource = this.bindingSource_1;
            this.dataGridView19.Location = new Point(0x445, 180);
            this.dataGridView19.Name = "dataGridView19";
            this.dataGridView19.ReadOnly = true;
            this.dataGridView19.RowHeadersVisible = false;
            this.dataGridView19.Size = new Size(0x9a, 0x4a);
            this.dataGridView19.TabIndex = 0x26;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "ID";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 50;
            this.dataGridViewTextBoxColumn3.DataPropertyName = "Repaired_Date";
            this.dataGridViewTextBoxColumn3.HeaderText = "Repaired_Date";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 90;
            this.dataGridView20.AllowUserToAddRows = false;
            this.dataGridView20.AllowUserToDeleteRows = false;
            this.dataGridView20.AutoGenerateColumns = false;
            this.dataGridView20.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView20.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn6, this.dataGridViewTextBoxColumn9 });
            this.dataGridView20.DataSource = this.bindingSource_1;
            this.dataGridView20.Location = new Point(0x3aa, 180);
            this.dataGridView20.Name = "dataGridView20";
            this.dataGridView20.ReadOnly = true;
            this.dataGridView20.RowHeadersVisible = false;
            this.dataGridView20.Size = new Size(0x95, 0x4a);
            this.dataGridView20.TabIndex = 0x27;
            this.dataGridViewTextBoxColumn6.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn6.HeaderText = "ID";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 50;
            this.dataGridViewTextBoxColumn9.DataPropertyName = "Delivered_Date";
            this.dataGridViewTextBoxColumn9.HeaderText = "Delivered_Date";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            this.dataGridViewTextBoxColumn9.ReadOnly = true;
            this.dataGridViewTextBoxColumn9.Width = 90;
            this.dataGridView21.AllowUserToAddRows = false;
            this.dataGridView21.AllowUserToDeleteRows = false;
            this.dataGridView21.AutoGenerateColumns = false;
            this.dataGridView21.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView21.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn11, this.dataGridViewTextBoxColumn15 });
            this.dataGridView21.DataSource = this.bindingSource_1;
            this.dataGridView21.Location = new Point(0x315, 180);
            this.dataGridView21.Name = "dataGridView21";
            this.dataGridView21.ReadOnly = true;
            this.dataGridView21.RowHeadersVisible = false;
            this.dataGridView21.Size = new Size(0x93, 0x4a);
            this.dataGridView21.TabIndex = 40;
            this.dataGridViewTextBoxColumn11.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn11.HeaderText = "ID";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Width = 50;
            this.dataGridViewTextBoxColumn15.DataPropertyName = "Richtext1";
            this.dataGridViewTextBoxColumn15.HeaderText = "Richtext1";
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            this.dataGridViewTextBoxColumn15.ReadOnly = true;
            this.dataGridViewTextBoxColumn15.Width = 90;
            this.btneslah.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.btneslah.Location = new Point(0x196, 100);
            this.btneslah.Name = "btneslah";
            this.btneslah.Size = new Size(0x99, 0x2f);
            this.btneslah.TabIndex = 0x29;
            this.btneslah.Text = "اصلاح فرمت تاریخ ها";
            this.btneslah.UseVisualStyleBackColor = true;
            this.btneslah.Click += new EventHandler(this.btneslah_Click);
            this.dataGridView22.AllowUserToAddRows = false;
            this.dataGridView22.AllowUserToDeleteRows = false;
            this.dataGridView22.AutoGenerateColumns = false;
            this.dataGridView22.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView22.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn2, this.dataGridViewTextBoxColumn5 });
            this.dataGridView22.DataSource = this.bindingSource_3;
            this.dataGridView22.Location = new Point(0x209, 180);
            this.dataGridView22.Name = "dataGridView22";
            this.dataGridView22.ReadOnly = true;
            this.dataGridView22.RowHeadersVisible = false;
            this.dataGridView22.Size = new Size(0x83, 0x4a);
            this.dataGridView22.TabIndex = 0x2a;
            this.dataGridViewTextBoxColumn2.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn2.HeaderText = "ID";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 40;
            this.dataGridViewTextBoxColumn5.DataPropertyName = "Text1";
            this.dataGridViewTextBoxColumn5.HeaderText = "Text1";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            this.dataGridViewTextBoxColumn5.ReadOnly = true;
            this.dataGridViewTextBoxColumn5.Width = 80;
            this.dataGridView23.AllowUserToAddRows = false;
            this.dataGridView23.AllowUserToDeleteRows = false;
            this.dataGridView23.AutoGenerateColumns = false;
            this.dataGridView23.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView23.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn4, this.dataGridViewTextBoxColumn8 });
            this.dataGridView23.DataSource = this.bindingSource_2;
            this.dataGridView23.Location = new Point(0x108, 180);
            this.dataGridView23.Name = "dataGridView23";
            this.dataGridView23.ReadOnly = true;
            this.dataGridView23.RowHeadersVisible = false;
            this.dataGridView23.Size = new Size(0x80, 0x4a);
            this.dataGridView23.TabIndex = 0x2b;
            this.dataGridViewTextBoxColumn4.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn4.HeaderText = "ID";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 40;
            this.dataGridViewTextBoxColumn8.DataPropertyName = "Date_2";
            this.dataGridViewTextBoxColumn8.HeaderText = "Date_2";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            this.dataGridViewTextBoxColumn8.ReadOnly = true;
            this.dataGridViewTextBoxColumn8.Width = 80;
            this.QmtaHxiPfQ.AllowUserToAddRows = false;
            this.QmtaHxiPfQ.AllowUserToDeleteRows = false;
            this.QmtaHxiPfQ.AutoGenerateColumns = false;
            this.QmtaHxiPfQ.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.QmtaHxiPfQ.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn7, this.dataGridViewTextBoxColumn12 });
            this.QmtaHxiPfQ.DataSource = this.bindingSource_4;
            this.QmtaHxiPfQ.Location = new Point(5, 180);
            this.QmtaHxiPfQ.Name = "dataGridView24";
            this.QmtaHxiPfQ.ReadOnly = true;
            this.QmtaHxiPfQ.RowHeadersVisible = false;
            this.QmtaHxiPfQ.Size = new Size(0x7c, 0x4a);
            this.QmtaHxiPfQ.TabIndex = 0x2c;
            this.dataGridViewTextBoxColumn7.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn7.HeaderText = "ID";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.ReadOnly = true;
            this.dataGridViewTextBoxColumn7.Width = 40;
            this.dataGridViewTextBoxColumn12.DataPropertyName = "Receipt_Date";
            this.dataGridViewTextBoxColumn12.HeaderText = "Receipt_Date";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            this.dataGridViewTextBoxColumn12.ReadOnly = true;
            this.dataGridViewTextBoxColumn12.Width = 80;
            this.dataGridView25.AllowUserToAddRows = false;
            this.dataGridView25.AllowUserToDeleteRows = false;
            this.dataGridView25.AutoGenerateColumns = false;
            this.dataGridView25.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView25.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn14, this.dataGridViewTextBoxColumn18 });
            this.dataGridView25.DataSource = this.bindingSource_4;
            this.dataGridView25.Location = new Point(0x4fc, 260);
            this.dataGridView25.Name = "dataGridView25";
            this.dataGridView25.ReadOnly = true;
            this.dataGridView25.RowHeadersVisible = false;
            this.dataGridView25.Size = new Size(0x7d, 0x4a);
            this.dataGridView25.TabIndex = 0x2d;
            this.dataGridViewTextBoxColumn14.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn14.HeaderText = "ID";
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            this.dataGridViewTextBoxColumn14.ReadOnly = true;
            this.dataGridViewTextBoxColumn14.Width = 40;
            this.dataGridViewTextBoxColumn18.DataPropertyName = "Date_2";
            this.dataGridViewTextBoxColumn18.HeaderText = "Date_2";
            this.dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            this.dataGridViewTextBoxColumn18.ReadOnly = true;
            this.dataGridViewTextBoxColumn18.Width = 80;
            this.dataGridView26.AllowUserToAddRows = false;
            this.dataGridView26.AllowUserToDeleteRows = false;
            this.dataGridView26.AutoGenerateColumns = false;
            this.dataGridView26.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView26.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn10, this.dataGridViewTextBoxColumn16 });
            this.dataGridView26.DataSource = this.bindingSource_9;
            this.dataGridView26.Location = new Point(0x1ec, 260);
            this.dataGridView26.Name = "dataGridView26";
            this.dataGridView26.ReadOnly = true;
            this.dataGridView26.RowHeadersVisible = false;
            this.dataGridView26.Size = new Size(0x7f, 0x4a);
            this.dataGridView26.TabIndex = 0x2e;
            this.dataGridViewTextBoxColumn10.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn10.HeaderText = "ID";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            this.dataGridViewTextBoxColumn10.ReadOnly = true;
            this.dataGridViewTextBoxColumn10.Width = 40;
            this.dataGridViewTextBoxColumn16.DataPropertyName = "SalesDate";
            this.dataGridViewTextBoxColumn16.HeaderText = "SalesDate";
            this.dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            this.dataGridViewTextBoxColumn16.ReadOnly = true;
            this.dataGridViewTextBoxColumn16.Width = 80;
            this.dataGridView27.AllowUserToAddRows = false;
            this.dataGridView27.AllowUserToDeleteRows = false;
            this.dataGridView27.AutoGenerateColumns = false;
            this.dataGridView27.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView27.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn13, this.dataGridViewTextBoxColumn19 });
            this.dataGridView27.DataSource = this.bindingSource_10;
            this.dataGridView27.Location = new Point(0xd9, 260);
            this.dataGridView27.Name = "dataGridView27";
            this.dataGridView27.ReadOnly = true;
            this.dataGridView27.RowHeadersVisible = false;
            this.dataGridView27.Size = new Size(0x88, 0x4a);
            this.dataGridView27.TabIndex = 0x2f;
            this.dataGridViewTextBoxColumn13.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn13.HeaderText = "ID";
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            this.dataGridViewTextBoxColumn13.ReadOnly = true;
            this.dataGridViewTextBoxColumn13.Width = 50;
            this.dataGridViewTextBoxColumn19.DataPropertyName = "Payment_Date";
            this.dataGridViewTextBoxColumn19.HeaderText = "Payment_Date";
            this.dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            this.dataGridViewTextBoxColumn19.ReadOnly = true;
            this.dataGridViewTextBoxColumn19.Width = 80;
            this.dataGridView28.AllowUserToAddRows = false;
            this.dataGridView28.AllowUserToDeleteRows = false;
            this.dataGridView28.AutoGenerateColumns = false;
            this.dataGridView28.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView28.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn17, this.dataGridViewTextBoxColumn21 });
            this.dataGridView28.DataSource = this.bindingSource_11;
            this.dataGridView28.Location = new Point(90, 340);
            this.dataGridView28.Name = "dataGridView28";
            this.dataGridView28.ReadOnly = true;
            this.dataGridView28.RowHeadersVisible = false;
            this.dataGridView28.Size = new Size(0x7e, 0x47);
            this.dataGridView28.TabIndex = 0x30;
            this.dataGridViewTextBoxColumn17.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn17.HeaderText = "ID";
            this.dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            this.dataGridViewTextBoxColumn17.ReadOnly = true;
            this.dataGridViewTextBoxColumn17.Width = 40;
            this.dataGridViewTextBoxColumn21.DataPropertyName = "Payment_Date";
            this.dataGridViewTextBoxColumn21.HeaderText = "Payment_Date";
            this.dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            this.dataGridViewTextBoxColumn21.ReadOnly = true;
            this.dataGridViewTextBoxColumn21.Width = 80;
            this.dataGridView29.AllowUserToAddRows = false;
            this.dataGridView29.AllowUserToDeleteRows = false;
            this.dataGridView29.AutoGenerateColumns = false;
            this.dataGridView29.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView29.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn20, this.dataGridViewTextBoxColumn23 });
            this.dataGridView29.DataSource = this.bindingSource_14;
            this.dataGridView29.Location = new Point(0x35a, 340);
            this.dataGridView29.Name = "dataGridView29";
            this.dataGridView29.ReadOnly = true;
            this.dataGridView29.RowHeadersVisible = false;
            this.dataGridView29.Size = new Size(0x7e, 0x47);
            this.dataGridView29.TabIndex = 0x31;
            this.dataGridViewTextBoxColumn20.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn20.HeaderText = "ID";
            this.dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            this.dataGridViewTextBoxColumn20.ReadOnly = true;
            this.dataGridViewTextBoxColumn20.Width = 40;
            this.dataGridViewTextBoxColumn23.DataPropertyName = "Receipt_Date";
            this.dataGridViewTextBoxColumn23.HeaderText = "Receipt_Date";
            this.dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            this.dataGridViewTextBoxColumn23.ReadOnly = true;
            this.dataGridViewTextBoxColumn23.Width = 80;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3c7, 0x97);
            base.Controls.Add(this.dataGridView29);
            base.Controls.Add(this.dataGridView28);
            base.Controls.Add(this.dataGridView27);
            base.Controls.Add(this.dataGridView26);
            base.Controls.Add(this.dataGridView25);
            base.Controls.Add(this.QmtaHxiPfQ);
            base.Controls.Add(this.dataGridView23);
            base.Controls.Add(this.dataGridView22);
            base.Controls.Add(this.btneslah);
            base.Controls.Add(this.dataGridView21);
            base.Controls.Add(this.dataGridView20);
            base.Controls.Add(this.dataGridView19);
            base.Controls.Add(this.dataGridView18);
            base.Controls.Add(this.dataGridView12);
            base.Controls.Add(this.dataGridView13);
            base.Controls.Add(this.dataGridView14);
            base.Controls.Add(this.dataGridView15);
            base.Controls.Add(this.dataGridView16);
            base.Controls.Add(this.dataGridView17);
            base.Controls.Add(this.dataGridView11);
            base.Controls.Add(this.dataGridView10);
            base.Controls.Add(this.dataGridView9);
            base.Controls.Add(this.dataGridView8);
            base.Controls.Add(this.dataGridView7);
            base.Controls.Add(this.dataGridView6);
            base.Controls.Add(this.dataGridView5);
            base.Controls.Add(this.dataGridView4);
            base.Controls.Add(this.dataGridView3);
            base.Controls.Add(this.dataGridView2);
            base.Controls.Add(this.dataGridView1);
            base.Controls.Add(this.grp_Orders);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_EslahDate";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "اصلاح تاریخ";
            base.Load += new EventHandler(this.Frm_EslahDate_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_EslahDate_KeyDown);
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.grp_Orders.ResumeLayout(false);
            ((ISupportInitialize) this.dataGridView1).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.dataGridView2).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.dataGridView3).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            ((ISupportInitialize) this.dataGridView4).EndInit();
            ((ISupportInitialize) this.bindingSource_4).EndInit();
            ((ISupportInitialize) this.dataGridView5).EndInit();
            ((ISupportInitialize) this.bindingSource_5).EndInit();
            ((ISupportInitialize) this.dataGridView6).EndInit();
            ((ISupportInitialize) this.bindingSource_6).EndInit();
            ((ISupportInitialize) this.dataGridView7).EndInit();
            ((ISupportInitialize) this.bindingSource_7).EndInit();
            ((ISupportInitialize) this.dataGridView8).EndInit();
            ((ISupportInitialize) this.bindingSource_8).EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            ((ISupportInitialize) this.dataGridView9).EndInit();
            ((ISupportInitialize) this.bindingSource_9).EndInit();
            ((ISupportInitialize) this.dataGridView10).EndInit();
            ((ISupportInitialize) this.bindingSource_10).EndInit();
            ((ISupportInitialize) this.dataGridView11).EndInit();
            ((ISupportInitialize) this.bindingSource_11).EndInit();
            ((ISupportInitialize) this.dataGridView12).EndInit();
            ((ISupportInitialize) this.bindingSource_17).EndInit();
            ((ISupportInitialize) this.dataGridView13).EndInit();
            ((ISupportInitialize) this.bindingSource_16).EndInit();
            ((ISupportInitialize) this.dataGridView14).EndInit();
            ((ISupportInitialize) this.bindingSource_15).EndInit();
            ((ISupportInitialize) this.dataGridView15).EndInit();
            ((ISupportInitialize) this.bindingSource_14).EndInit();
            ((ISupportInitialize) this.dataGridView16).EndInit();
            ((ISupportInitialize) this.bindingSource_13).EndInit();
            ((ISupportInitialize) this.dataGridView17).EndInit();
            ((ISupportInitialize) this.bindingSource_12).EndInit();
            ((ISupportInitialize) this.dataGridView18).EndInit();
            ((ISupportInitialize) this.bindingSource_18).EndInit();
            ((ISupportInitialize) this.dataGridView19).EndInit();
            ((ISupportInitialize) this.dataGridView20).EndInit();
            ((ISupportInitialize) this.dataGridView21).EndInit();
            ((ISupportInitialize) this.dataGridView22).EndInit();
            ((ISupportInitialize) this.dataGridView23).EndInit();
            ((ISupportInitialize) this.QmtaHxiPfQ).EndInit();
            ((ISupportInitialize) this.dataGridView25).EndInit();
            ((ISupportInitialize) this.dataGridView26).EndInit();
            ((ISupportInitialize) this.dataGridView27).EndInit();
            ((ISupportInitialize) this.dataGridView28).EndInit();
            ((ISupportInitialize) this.dataGridView29).EndInit();
            base.ResumeLayout(false);
        }
    }
}

