namespace Mobile_Accounting
{
    using Atf.UI;
    using Stimulsoft.Report;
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

    public class Frm_SearchBedehkar1 : Form
    {
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private Bedehkar_BestankarTableAdapter bedehkar_BestankarTableAdapter_0;
        private StiReportDataSource bedehkar_BestankarTableAdapter_1;
        private StiReportDataSource bedehkarBestankarBindingSource;
        private StiReportDataSource bedehkarBestankarBindingSource_1;
        private DataGridViewCheckBoxColumn bedehkarDataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn bestankarDataGridViewCheckBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Enseraf;
        private RadButton btn_Gozaresh;
        private RadButton btn_vosool;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn date2DataGridViewTextBoxColumn;
        private DataGridView dgv_Ctm;
        private StiReportDataSource fDeRxCupVa;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID_Essential;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label lbl_Count;
        private Label lbl_Number;
        private DataGridViewTextBoxColumn orderIDDataGridViewTextBoxColumn;
        private RadButton radButton1;
        private RadButton radButton2;
        private RadioButton rdb_All;
        private RadioButton rdb_Bedehk;
        private RadioButton rdb_Bestank;
        private RadioButton rdb_NV;
        private RadioButton rdb_V;
        private RadioButton rdb_VAll;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private string string_0;
        private System.Windows.Forms.TextBox txt_CtmID;
        private System.Windows.Forms.TextBox txt_CtmName;
        private DateTimeSelector txt_Date;
        private DataGridViewCheckBoxColumn vosoolDataGridViewCheckBoxColumn;
        private System.Windows.Forms.TextBox vyeRfyCpQl;

        public Frm_SearchBedehkar1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchBedehkar1_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Ctm.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا سطر مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) != DialogResult.No)
                {
                    try
                    {
                        this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + System.Convert.ToString(this.dgv_Ctm.CurrentRow.Cells[0].Value) + " ");
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    try
                    {
                        this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                        if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_All.Checked & this.rdb_V.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_All.Checked & this.rdb_NV.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                        {
                            try
                            {
                                this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                            }
                            catch
                            {
                                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                            }
                        }
                        this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                    }
                    catch
                    {
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Gozaresh_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_0.Dispose();
                if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                {
                    this.stiReport_0.Load(Application.StartupPath + @"\DHRiz.mrt");
                }
                else
                {
                    this.stiReport_0.Load(Application.StartupPath + @"\Reportgozaresh1.mrt");
                }
                this.stiReport_0.RegData(this.databaseDataSet_0.Bedehkar_Bestankar);
                this.stiReport_0.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_vosool_Click(object sender, EventArgs e)
        {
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
            int index = 0;
            try
            {
                if (this.dgv_Ctm.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    index = this.dgv_Ctm.SelectedRows[0].Index;
                    string str = System.Convert.ToString(this.dgv_Ctm.CurrentRow.Cells[0].Value);
                    bool flag = false;
                    try
                    {
                        reader = new SqlCommand("SELECT Vosool FROM Bedehkar_Bestankar WITH (ROWLOCK, UPDLOCK, HOLDLOCK) where ID= " + str + " ", connection) { Transaction = transaction }.ExecuteReader();
                        while (reader.Read())
                        {
                            flag = System.Convert.ToBoolean(reader["Vosool"]);
                        }
                        reader.Close();
                    }
                    catch
                    {
                        transaction.Commit();
                        connection.Close();
                        flag = true;
                    }
                    if (flag)
                    {
                        MessageBox.Show("این بدهکاری توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                        return;
                    }
                    if (System.Convert.ToBoolean(this.dgv_Ctm.CurrentRow.Cells[9].Value))
                    {
                        MessageBox.Show("این مورد قبلا وصول شده است");
                    }
                    else if (System.Convert.ToBoolean(this.dgv_Ctm.CurrentRow.Cells[6].Value))
                    {
                        MessageBox.Show("این مورد ماهیت بستانکار دارد و باید از طریق تحویل سفارش به مشتری وصول شود");
                    }
                    else if ((MessageBox.Show("آیا برای وصول بدهکاری این مشتری مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes) && System.Convert.ToBoolean(this.dgv_Ctm.CurrentRow.Cells[5].Value))
                    {
                        try
                        {
                            string str2 = System.Convert.ToString(this.dgv_Ctm.CurrentRow.Cells[0].Value);
                            string str3 = System.Convert.ToString(this.dgv_Ctm.CurrentRow.Cells[11].Value);
                            Class13.Class14 class2 = new Class13.Class14();
                            command.CommandText = string.Concat(new object[] { "update Bedehkar_Bestankar set Vosool='", 1, "',Date_2='", this.txt_Date.GetText("yyyy/MM/dd"), "'  WHERE ID = ", str2 });
                            command.Transaction = transaction;
                            command.ExecuteNonQuery();
                            if (str3 != "0")
                            {
                                class2.method_0(string.Concat(new object[] { "update IDFaktor set Payment='", 1, "',Payment_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "' WHERE ID=", str3 }));
                                class2.method_0("update FaktorTabel set PaymentDate='" + this.txt_Date.GetText("yyyy/MM/dd") + "' WHERE IDFaktor=" + str3);
                            }
                            transaction.Commit();
                            connection.Close();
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
                            string str7 = DateTime.Now.ToString("T");
                            string str8 = "وصول بدهکاری مشتری-کد مشتری:" + this.dgv_Ctm.CurrentRow.Cells[2].Value;
                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                            MessageBox.Show("عمليات وصول با موفقيت انجام گرديد");
                            if (str3 != "0")
                            {
                                string str9 = "3";
                                object obj2 = this.dgv_Ctm.CurrentRow.Cells[2].Value;
                                object obj3 = this.dgv_Ctm.CurrentRow.Cells[3].Value;
                                object obj4 = this.dgv_Ctm.CurrentRow.Cells[4].Value;
                                object obj5 = this.dgv_Ctm.CurrentRow.Cells[8].Value;
                                object obj6 = this.dgv_Ctm.CurrentRow.Cells[1].Value;
                                double num5 = 0.0;
                                Frm_SbtDCash cash = new Frm_SbtDCash {
                                    String_0 = obj2.ToString(),
                                    String_1 = obj3.ToString(),
                                    DataCost = obj4.ToString(),
                                    DataFor = obj5.ToString(),
                                    DataBestankar = num5,
                                    DataorderID = obj6.ToString(),
                                    Datatyped = str9,
                                    Dataidessential2 = str3,
                                    enserafdisable = "dis",
                                    Datafishprintfak = "02"
                                };
                                cash.ShowDialog();
                            }
                            else
                            {
                                object obj7 = this.dgv_Ctm.CurrentRow.Cells[2].Value;
                                object obj8 = this.dgv_Ctm.CurrentRow.Cells[3].Value;
                                object obj9 = this.dgv_Ctm.CurrentRow.Cells[4].Value;
                                object obj10 = this.dgv_Ctm.CurrentRow.Cells[8].Value;
                                object obj11 = this.dgv_Ctm.CurrentRow.Cells[1].Value;
                                string str10 = "";
                                double num6 = 0.0;
                                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM Bedehkar_Bestankar where Bestankar = ", 1, " and Ctm_ID = ", obj7, " and Vosool = ", 0, " and Order_ID = ", obj11, "    " }));
                                if (str10 == "")
                                {
                                    str10 = "0";
                                }
                                num6 = System.Convert.ToDouble(str10);
                                Frm_SbtDCash cash3 = new Frm_SbtDCash {
                                    String_0 = obj7.ToString(),
                                    String_1 = obj8.ToString(),
                                    DataCost = obj9.ToString(),
                                    DataFor = obj10.ToString(),
                                    DataBestankar = num6,
                                    DataorderID = obj11.ToString(),
                                    enserafdisable = "dis",
                                    DataorderIDcash = obj11.ToString(),
                                    Datasbttahvil = "OK",
                                    datachkbedeh = "YES",
                                    Datafishprintfak = "02"
                                };
                                cash3.ShowDialog();
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    try
                    {
                        this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                        if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                        {
                            if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_All.Checked & this.rdb_V.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_All.Checked & this.rdb_NV.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                        }
                        else
                        {
                            if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_All.Checked & this.rdb_V.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_All.Checked & this.rdb_NV.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                            if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                            {
                                try
                                {
                                    this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                                }
                                catch
                                {
                                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                                }
                            }
                        }
                        this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                    }
                    catch
                    {
                    }
                }
                try
                {
                    this.dgv_Ctm.Rows[index].Cells[0].Selected = true;
                }
                catch
                {
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_Ctm_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.dgv_Ctm.NewRowIndex))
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

        private void Frm_SearchBedehkar1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchBedehkar1_Load(object sender, EventArgs e)
        {
            try
            {
                this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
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
                try
                {
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                catch
                {
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
            try
            {
                if (this.string_0 == "1")
                {
                    this.txt_CtmID.Text = Class1.string_12;
                    this.txt_CtmID.Enabled = false;
                    this.vyeRfyCpQl.Text = Class1.string_2;
                }
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void Frm_SearchBedehkar1_MouseWheel(object sender, MouseEventArgs e)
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchBedehkar1));
            this.dgv_Ctm = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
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
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.groupBox4 = new GroupBox();
            this.rdb_VAll = new RadioButton();
            this.rdb_V = new RadioButton();
            this.rdb_NV = new RadioButton();
            this.groupBox3 = new GroupBox();
            this.rdb_All = new RadioButton();
            this.rdb_Bedehk = new RadioButton();
            this.rdb_Bestank = new RadioButton();
            this.label2 = new Label();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.txt_CtmID = new System.Windows.Forms.TextBox();
            this.label4 = new Label();
            this.label1 = new Label();
            this.groupBox2 = new GroupBox();
            this.stiReport_0 = new StiReport();
            this.bedehkarBestankarBindingSource = new StiReportDataSource("bedehkarBestankarBindingSource", this.bindingSource_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bedehkarBestankarBindingSource_1 = new StiReportDataSource("bedehkarBestankarBindingSource", this.bindingSource_0);
            this.btn_vosool = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.btn_Gozaresh = new RadButton();
            this.btn_Delete = new RadButton();
            this.stiReport_1 = new StiReport();
            this.radButton1 = new RadButton();
            this.bedehkar_BestankarTableAdapter_0 = new Bedehkar_BestankarTableAdapter();
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.fDeRxCupVa = new StiReportDataSource("bedehkar_BestankarTableAdapter", this.bedehkar_BestankarTableAdapter_0);
            this.bedehkar_BestankarTableAdapter_1 = new StiReportDataSource("bedehkar_BestankarTableAdapter", this.bedehkar_BestankarTableAdapter_0);
            this.radButton2 = new RadButton();
            this.vyeRfyCpQl = new System.Windows.Forms.TextBox();
            ((ISupportInitialize) this.dgv_Ctm).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_vosool.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_Gozaresh.BeginInit();
            this.btn_Delete.BeginInit();
            this.radButton1.BeginInit();
            this.radButton2.BeginInit();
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
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Ctm.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Ctm.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.orderIDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmNameDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.bedehkarDataGridViewCheckBoxColumn, this.bestankarDataGridViewCheckBoxColumn, this.date1DataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.vosoolDataGridViewCheckBoxColumn, this.date2DataGridViewTextBoxColumn, this.ID_Essential });
            this.dgv_Ctm.Cursor = Cursors.Default;
            this.dgv_Ctm.DataSource = this.bindingSource_0;
            this.dgv_Ctm.EnableHeadersVisualStyles = false;
            this.dgv_Ctm.Location = new Point(4, 14);
            this.dgv_Ctm.MultiSelect = false;
            this.dgv_Ctm.Name = "dgv_Ctm";
            this.dgv_Ctm.ReadOnly = true;
            style2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.WrapMode = DataGridViewTriState.True;
            this.dgv_Ctm.RowHeadersDefaultCellStyle = style2;
            style3.BackColor = Color.Lavender;
            style3.Font = new Font("Tahoma", 9.25f);
            style3.SelectionBackColor = Color.Thistle;
            style3.SelectionForeColor = Color.Black;
            this.dgv_Ctm.RowsDefaultCellStyle = style3;
            this.dgv_Ctm.RowTemplate.Height = 0x20;
            this.dgv_Ctm.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Ctm.Size = new Size(0x2d6, 0x13d);
            this.dgv_Ctm.TabIndex = 7;
            this.dgv_Ctm.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Ctm_CellFormatting);
            this.dgv_Ctm.MouseEnter += new EventHandler(this.dgv_Ctm_MouseEnter);
            this.dgv_Ctm.MouseUp += new MouseEventHandler(this.dgv_Ctm_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 0x2d;
            this.orderIDDataGridViewTextBoxColumn.DataPropertyName = "Order_ID";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.orderIDDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.orderIDDataGridViewTextBoxColumn.HeaderText = "کد سفارش";
            this.orderIDDataGridViewTextBoxColumn.Name = "orderIDDataGridViewTextBoxColumn";
            this.orderIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.orderIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmIDDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmNameDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.amountDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.amountDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.Width = 80;
            this.bedehkarDataGridViewCheckBoxColumn.DataPropertyName = "Bedehkar";
            style9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style9.NullValue = false;
            this.bedehkarDataGridViewCheckBoxColumn.DefaultCellStyle = style9;
            this.bedehkarDataGridViewCheckBoxColumn.HeaderText = "بدهکار";
            this.bedehkarDataGridViewCheckBoxColumn.Name = "bedehkarDataGridViewCheckBoxColumn";
            this.bedehkarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bedehkarDataGridViewCheckBoxColumn.Width = 0x37;
            this.bestankarDataGridViewCheckBoxColumn.DataPropertyName = "Bestankar";
            style10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style10.NullValue = false;
            this.bestankarDataGridViewCheckBoxColumn.DefaultCellStyle = style10;
            this.bestankarDataGridViewCheckBoxColumn.HeaderText = "بستانکار";
            this.bestankarDataGridViewCheckBoxColumn.Name = "bestankarDataGridViewCheckBoxColumn";
            this.bestankarDataGridViewCheckBoxColumn.ReadOnly = true;
            this.bestankarDataGridViewCheckBoxColumn.Width = 0x41;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date1DataGridViewTextBoxColumn.DefaultCellStyle = style11;
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            style12.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.forBDataGridViewTextBoxColumn.DefaultCellStyle = style12;
            this.forBDataGridViewTextBoxColumn.HeaderText = "بابت";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.Width = 300;
            this.vosoolDataGridViewCheckBoxColumn.DataPropertyName = "Vosool";
            style13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style13.NullValue = false;
            this.vosoolDataGridViewCheckBoxColumn.DefaultCellStyle = style13;
            this.vosoolDataGridViewCheckBoxColumn.HeaderText = "وصول";
            this.vosoolDataGridViewCheckBoxColumn.Name = "vosoolDataGridViewCheckBoxColumn";
            this.vosoolDataGridViewCheckBoxColumn.ReadOnly = true;
            this.vosoolDataGridViewCheckBoxColumn.Visible = false;
            this.date2DataGridViewTextBoxColumn.DataPropertyName = "Date_2";
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date2DataGridViewTextBoxColumn.DefaultCellStyle = style14;
            this.date2DataGridViewTextBoxColumn.HeaderText = "تاریخ وصول";
            this.date2DataGridViewTextBoxColumn.Name = "date2DataGridViewTextBoxColumn";
            this.date2DataGridViewTextBoxColumn.ReadOnly = true;
            this.date2DataGridViewTextBoxColumn.Visible = false;
            this.ID_Essential.DataPropertyName = "ID_Essential";
            this.ID_Essential.HeaderText = "کد اختصاصی";
            this.ID_Essential.Name = "ID_Essential";
            this.ID_Essential.ReadOnly = true;
            this.ID_Essential.Visible = false;
            this.bindingSource_0.DataMember = "Bedehkar_Bestankar";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.vyeRfyCpQl);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.txt_CtmName);
            this.groupBox1.Controls.Add(this.txt_CtmID);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2e0, 0x76);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات";
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(4, 0x10);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(120, 0x1d);
            this.txt_Date.TabIndex = 0x36;
            this.txt_Date.UsePersianFormat = true;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox4.Controls.Add(this.rdb_VAll);
            this.groupBox4.Controls.Add(this.rdb_V);
            this.groupBox4.Controls.Add(this.rdb_NV);
            this.groupBox4.Location = new Point(0xc1, 0x3d);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x132, 50);
            this.groupBox4.TabIndex = 0x15;
            this.groupBox4.TabStop = false;
            this.groupBox4.Visible = false;
            this.rdb_VAll.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_VAll.AutoSize = true;
            this.rdb_VAll.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_VAll.Location = new Point(15, 0x11);
            this.rdb_VAll.Name = "rdb_VAll";
            this.rdb_VAll.Size = new Size(0x2e, 0x19);
            this.rdb_VAll.TabIndex = 5;
            this.rdb_VAll.Text = "همه";
            this.rdb_VAll.UseVisualStyleBackColor = true;
            this.rdb_VAll.CheckedChanged += new EventHandler(this.rdb_VAll_CheckedChanged);
            this.rdb_V.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_V.AutoSize = true;
            this.rdb_V.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_V.Location = new Point(0xd7, 0x11);
            this.rdb_V.Name = "rdb_V";
            this.rdb_V.Size = new Size(80, 0x19);
            this.rdb_V.TabIndex = 3;
            this.rdb_V.Text = "وصول شده";
            this.rdb_V.UseVisualStyleBackColor = true;
            this.rdb_V.CheckedChanged += new EventHandler(this.rdb_V_CheckedChanged);
            this.rdb_NV.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_NV.AutoSize = true;
            this.rdb_NV.Checked = true;
            this.rdb_NV.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_NV.Location = new Point(0x6c, 0x11);
            this.rdb_NV.Name = "rdb_NV";
            this.rdb_NV.Size = new Size(0x54, 0x19);
            this.rdb_NV.TabIndex = 4;
            this.rdb_NV.TabStop = true;
            this.rdb_NV.Text = "وصول نشده";
            this.rdb_NV.UseVisualStyleBackColor = true;
            this.rdb_NV.CheckedChanged += new EventHandler(this.rdb_NV_CheckedChanged);
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.rdb_All);
            this.groupBox3.Controls.Add(this.rdb_Bedehk);
            this.groupBox3.Controls.Add(this.rdb_Bestank);
            this.groupBox3.Location = new Point(0xc1, 11);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x132, 50);
            this.groupBox3.TabIndex = 20;
            this.groupBox3.TabStop = false;
            this.groupBox3.Visible = false;
            this.rdb_All.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_All.AutoSize = true;
            this.rdb_All.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_All.Location = new Point(15, 0x10);
            this.rdb_All.Name = "rdb_All";
            this.rdb_All.Size = new Size(0x2e, 0x19);
            this.rdb_All.TabIndex = 5;
            this.rdb_All.Text = "همه";
            this.rdb_All.UseVisualStyleBackColor = true;
            this.rdb_All.CheckedChanged += new EventHandler(this.rdb_All_CheckedChanged);
            this.rdb_Bedehk.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Bedehk.AutoSize = true;
            this.rdb_Bedehk.Checked = true;
            this.rdb_Bedehk.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Bedehk.Location = new Point(0xeb, 0x10);
            this.rdb_Bedehk.Name = "rdb_Bedehk";
            this.rdb_Bedehk.Size = new Size(60, 0x19);
            this.rdb_Bedehk.TabIndex = 3;
            this.rdb_Bedehk.TabStop = true;
            this.rdb_Bedehk.Text = "بدهکار";
            this.rdb_Bedehk.UseVisualStyleBackColor = true;
            this.rdb_Bedehk.CheckedChanged += new EventHandler(this.rdb_Bedehk_CheckedChanged);
            this.rdb_Bestank.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Bestank.AutoSize = true;
            this.rdb_Bestank.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Bestank.Location = new Point(0x7c, 0x11);
            this.rdb_Bestank.Name = "rdb_Bestank";
            this.rdb_Bestank.Size = new Size(0x44, 0x19);
            this.rdb_Bestank.TabIndex = 4;
            this.rdb_Bestank.Text = "بستانکار";
            this.rdb_Bestank.UseVisualStyleBackColor = true;
            this.rdb_Bestank.CheckedChanged += new EventHandler(this.rdb_Bestank_CheckedChanged);
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x7f, 20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x27, 0x15);
            this.label2.TabIndex = 0x10;
            this.label2.Text = "تاریخ:";
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x1c, 0x41);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x4c, 0x11);
            this.lbl_Number.TabIndex = 9;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Count.Location = new Point(0x6d, 0x41);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 8;
            this.lbl_Count.Text = "تعداد:";
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmName.Enabled = false;
            this.txt_CtmName.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x1f9, 0x47);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0x89, 0x1c);
            this.txt_CtmName.TabIndex = 2;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.txt_CtmID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmID.Enabled = false;
            this.txt_CtmID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmID.Location = new Point(0x187, 0x23);
            this.txt_CtmID.Name = "txt_CtmID";
            this.txt_CtmID.Size = new Size(0xfb, 0x1c);
            this.txt_CtmID.TabIndex = 1;
            this.txt_CtmID.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmID.TextChanged += new EventHandler(this.txt_CtmID_TextChanged);
            this.txt_CtmID.Enter += new EventHandler(this.txt_CtmID_Enter);
            this.txt_CtmID.KeyPress += new KeyPressEventHandler(this.txt_CtmID_KeyPress);
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x285, 0x26);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x3f, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "کد مشتری:";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x285, 0x4a);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x42, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "نام مشتری:";
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox2.Controls.Add(this.dgv_Ctm);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(4, 0x88);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x2e0, 0x151);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.bedehkarBestankarBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "36211d8af618450592452ebfd7e5d71a";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.bedehkarBestankarBindingSource.Item = this.bindingSource_0;
            this.bedehkarBestankarBindingSource.Name = "bedehkarBestankarBindingSource";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.bedehkarBestankarBindingSource_1.Item = this.bindingSource_0;
            this.bedehkarBestankarBindingSource_1.Name = "bedehkarBestankarBindingSource";
            this.btn_vosool.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_vosool.Cursor = Cursors.Hand;
            this.btn_vosool.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_vosool.Location = new Point(630, 0x1df);
            this.btn_vosool.Name = "btn_vosool";
            this.btn_vosool.Size = new Size(0x62, 0x1f);
            this.btn_vosool.TabIndex = 8;
            this.btn_vosool.Text = "وصول بدهکاری";
            this.btn_vosool.Visible = false;
            this.btn_vosool.Click += new EventHandler(this.btn_vosool_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x14b, 0x1df);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 11;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Gozaresh.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Gozaresh.Cursor = Cursors.Hand;
            this.btn_Gozaresh.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Gozaresh.Location = new Point(0x19c, 0x1df);
            this.btn_Gozaresh.Name = "btn_Gozaresh";
            this.btn_Gozaresh.Size = new Size(0x142, 0x1f);
            this.btn_Gozaresh.TabIndex = 10;
            this.btn_Gozaresh.Text = "ایجاد گزارش از نتایج جستجو (سایز برگه A4)";
            this.btn_Gozaresh.Click += new EventHandler(this.btn_Gozaresh_Click);
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Enabled = false;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x1a9, 0x21f);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 9;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Visible = false;
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.bedehkarBestankarBindingSource);
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportGuid = "d8be679b8ae74825b620782a78fc24e8";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(610, 0x20b);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x62, 0x1f);
            this.radButton1.TabIndex = 9;
            this.radButton1.Text = "وصول (بدهکاری)";
            this.radButton1.Visible = false;
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.bedehkar_BestankarTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.fDeRxCupVa.Item = this.bedehkar_BestankarTableAdapter_0;
            this.fDeRxCupVa.Name = "bedehkar_BestankarTableAdapter";
            this.bedehkar_BestankarTableAdapter_1.Item = this.bedehkar_BestankarTableAdapter_0;
            this.bedehkar_BestankarTableAdapter_1.Name = "bedehkar_BestankarTableAdapter";
            this.radButton2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x1db, 0x1df);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x95, 0x1f);
            this.radButton2.TabIndex = 12;
            this.radButton2.Text = "وصول دسته ای بدهکاری ها";
            this.radButton2.Visible = false;
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.vyeRfyCpQl.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.vyeRfyCpQl.Enabled = false;
            this.vyeRfyCpQl.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.vyeRfyCpQl.Location = new Point(0x187, 0x47);
            this.vyeRfyCpQl.Name = "textBox1";
            this.vyeRfyCpQl.Size = new Size(0xfb, 0x1c);
            this.vyeRfyCpQl.TabIndex = 0x37;
            this.vyeRfyCpQl.TextAlign = HorizontalAlignment.Center;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2e8, 0x207);
            base.Controls.Add(this.radButton2);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_Gozaresh);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_vosool);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchBedehkar1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "لیست مانده بدهکاری های سفارشات تعمیری و فاکتورها";
            base.Load += new EventHandler(this.Frm_SearchBedehkar1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchBedehkar1_KeyDown);
            ((ISupportInitialize) this.dgv_Ctm).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.btn_vosool.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_Gozaresh.EndInit();
            this.btn_Delete.EndInit();
            this.radButton1.EndInit();
            this.radButton2.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < this.dgv_Ctm.Rows.Count; i++)
            {
                if (this.dgv_Ctm.RowCount > 0)
                {
                    int num2 = System.Convert.ToInt32(this.dgv_Ctm.Rows[i].Cells[0].Value);
                    int num3 = System.Convert.ToInt32(this.dgv_Ctm.Rows[i].Cells[2].Value);
                    string str = this.dgv_Ctm.Rows[i].Cells[3].Value.ToString();
                    string str2 = this.dgv_Ctm.Rows[i].Cells[4].Value.ToString();
                    bool flag = System.Convert.ToBoolean(this.dgv_Ctm.Rows[i].Cells[5].Value);
                    bool flag2 = System.Convert.ToBoolean(this.dgv_Ctm.Rows[i].Cells[6].Value);
                    string str3 = this.dgv_Ctm.Rows[i].Cells[7].Value.ToString();
                    string str4 = this.dgv_Ctm.Rows[i].Cells[8].Value.ToString();
                    string str5 = "0";
                    string str6 = "0";
                    if (flag)
                    {
                        str5 = str2;
                    }
                    if (flag2)
                    {
                        str6 = str2;
                    }
                    this.class2_0.method_1(string.Concat(new object[] { "insert into ZTabel2 (Number1, Number3, Number4, Text1, Text2, Longtext1) VALUES (N'", num3, "', N'", str5, "', '", str6, "', N'", str3, "', '", str, "', '", str4, "')" }));
                    this.class2_0.method_1("DELETE FROM Bedehkar_Bestankar where ID=" + num2 + " ");
                }
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            new Frm_SearchBedehkarVD().ShowDialog();
            try
            {
                this.bedehkar_BestankarTableAdapter_0.Fill(this.databaseDataSet_0.Bedehkar_Bestankar);
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void rdb_All_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void rdb_Bedehk_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void rdb_Bestank_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void rdb_NV_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void rdb_V_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void rdb_VAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
            }
            catch
            {
            }
        }

        private void txt_CtmID_Enter(object sender, EventArgs e)
        {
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
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                try
                {
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                catch
                {
                }
            }
            catch
            {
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
                if ((this.txt_CtmID.Text == "") | (this.txt_CtmID.Text == null))
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '%" + this.txt_CtmID.Text + "%' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                else
                {
                    if (this.rdb_All.Checked & this.rdb_VAll.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_All.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bedehk.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_VAll.Checked & this.rdb_Bestank.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bedehk.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bedehkar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_V.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 1 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                    if (this.rdb_Bestank.Checked & this.rdb_NV.Checked)
                    {
                        try
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(Ctm_ID, 'System.String') LIKE '" + this.txt_CtmID.Text + "' And Ctm_Name LIKE '%" + this.txt_CtmName.Text + "%' And Bestankar = 1 And Vosool = 0 ", new object[0]);
                        }
                        catch
                        {
                            MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                        }
                    }
                }
                try
                {
                    this.dgv_Ctm.Sort(this.dgv_Ctm.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Ctm.RowCount);
                }
                catch
                {
                }
            }
            catch
            {
            }
        }

        public string Datarizok
        {
            get
            {
                return this.string_0;
            }
            set
            {
                this.string_0 = value;
            }
        }
    }
}

