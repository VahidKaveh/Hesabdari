namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
    using Stimulsoft.Report.Design;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using TakHesab.Properties;
    using Telerik.WinControls.UI;

    public class Frm_sbtsnewserv1 : Form
    {
        private Button add_comnew;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_service;
        private Class2 class2_0;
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
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private DataGridView dgv_Com;
        private DataGridView dgv_UsedCom;
        private double double_0;
        private GroupBox groupBox4;
        private GroupBox grpbox_Component;
        private GroupBox grpbox_Count;
        private GroupBox grpbox_UsedCom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn idkhadamatDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idorderDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn khadamatnameDataGridViewTextBoxColumn;
        private khadamatTableAdapter khadamatTableAdapter_0;
        private Label label1;
        private Label label13;
        private Label label15;
        private Label label5;
        private LabelX labelX1;
        private n_hesabdataDataSet n_hesabdataDataSet_0;
        private DataGridViewTextBoxColumn otherservicesDataGridViewTextBoxColumn;
        private PictureBox pic_Insert;
        private DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn quantity1DataGridViewTextBoxColumn;
        private Label savelabel1;
        private StiReportDataSource savelabel1_1;
        private Label savelabel2;
        private StiReportDataSource savelabel2_1;
        private StiReportDataSource savelabel2_2;
        private Label savelabel3;
        private StiReportDataSource savelabel3_1;
        private ServiceinfoTableAdapter serviceinfoTableAdapter_0;
        private DataGridViewTextBoxColumn settypeDataGridViewTextBoxColumn;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private DataGridViewTextBoxColumn sumpriceDataGridViewTextBoxColumn;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox textBox1;
        private TextBox txt_Component;
        private TextBox txt_hazineh;
        private TextBox txt_services;

        public Frm_sbtsnewserv1()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.string_3 = "0";
            this.InitializeComponent();
        }

        private void add_comnew_Click(object sender, EventArgs e)
        {
            Class10.probleminfo_0.ShowDialog();
            this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
            try
            {
                this.string_3 = this.class2_0.method_5("SELECT id FROM Settype where Setname=N'" + this.string_0 + "'").ToString();
                this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                this.bindingSource_1.Filter = string.Format("Convert(id_order, 'System.String') LIKE '" + this.string_1 + "' ", new object[0]);
                this.bindingSource_0.Filter = string.Format("Settype LIKE '" + this.string_3 + "' ", new object[0]);
                this.double_0 = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                this.dgv_Com.ClearSelection();
                this.dgv_UsedCom.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای پردازش اطلاعات19654014");
            }
        }

        private void btn_service_Click(object sender, EventArgs e)
        {
            if (this.txt_services.Text == "")
            {
                MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
            }
            else if ((this.textBox1.Text == "") | (this.textBox1.Text == null))
            {
                MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
            }
            else
            {
                this.savelabel3.Text = "";
                string str = "0";
                string text = this.txt_services.Text;
                string str3 = this.textBox1.Text.Replace(",", string.Empty).Trim();
                this.class2_0.method_1("insert into khadamat ( id_khadamat, id_order, quantity1, price, sumprice, Khadamatname) VALUES (" + str + ", '" + this.string_1 + "', '1', '" + str3 + "', '" + str3 + "', N'" + text + "' )");
                this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                this.double_0 = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        string str4 = this.dgv_UsedCom.Rows[i].Cells[2].Value.ToString();
                        this.savelabel3.Text = this.savelabel3.Text + "-" + str4;
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                string str5 = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str6 = "1";
                int num2 = 0;
                do
                {
                    try
                    {
                        num2++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", str5, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str6 = "2";
                    }
                    catch
                    {
                        if (num2 > 10)
                        {
                            str6 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str6 == "1");
                this.txt_services.Text = "";
                this.textBox1.Text = "0";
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
                string str11 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
            }
        }

        private void dgv_Com_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا خدمات مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.savelabel3.Text = "";
                string str = this.dgv_Com.CurrentRow.Cells[0].Value.ToString();
                string str2 = this.dgv_Com.CurrentRow.Cells[1].Value.ToString();
                string str3 = this.dgv_Com.CurrentRow.Cells[2].Value.ToString();
                this.class2_0.method_1("insert into khadamat ( id_khadamat, id_order, quantity1, price, sumprice, Khadamatname) VALUES (" + str + ", '" + this.string_1 + "', '1', '" + str3 + "', '" + str3 + "', N'" + str2 + "' )");
                this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                this.double_0 = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        string str4 = this.dgv_UsedCom.Rows[i].Cells[2].Value.ToString();
                        this.savelabel3.Text = this.savelabel3.Text + "-" + str4;
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                string text = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str6 = "1";
                int num2 = 0;
                do
                {
                    try
                    {
                        num2++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", text, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str6 = "2";
                    }
                    catch
                    {
                        if (num2 > 10)
                        {
                            str6 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str6 == "1");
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
                string str11 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
            }
        }

        private void dgv_Com_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 2) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_UsedCom_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
        }

        private void dgv_UsedCom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            double num = Convert.ToDouble(this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[5].Value);
            this.dgv_UsedCom.Rows[this.dgv_UsedCom.CurrentRow.Index].Cells[6].Value = num;
            this.dgv_UsedCom.ClearSelection();
            this.dgv_Com.Focus();
            try
            {
                this.khadamatTableAdapter_0.Update(this.n_hesabdataDataSet_0.khadamat);
                this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                this.double_0 = 0.0;
                this.savelabel3.Text = "";
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        string str = this.dgv_UsedCom.Rows[i].Cells[2].Value.ToString();
                        this.savelabel3.Text = this.savelabel3.Text + "-" + str;
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                string text = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str3 = "1";
                int num3 = 0;
                do
                {
                    try
                    {
                        num3++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", text, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str3 = "2";
                    }
                    catch
                    {
                        if (num3 > 10)
                        {
                            str3 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str3 == "1");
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
                string str8 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void dgv_UsedCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_UsedCom.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_UsedCom_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            try
            {
                this.khadamatTableAdapter_0.Update(this.n_hesabdataDataSet_0.khadamat);
                this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                this.double_0 = 0.0;
                this.savelabel3.Text = "";
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        string str = this.dgv_UsedCom.Rows[i].Cells[2].Value.ToString();
                        this.savelabel3.Text = this.savelabel3.Text + "-" + str;
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                string text = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str3 = "1";
                int num2 = 0;
                do
                {
                    try
                    {
                        num2++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", text, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str3 = "2";
                    }
                    catch
                    {
                        if (num2 > 10)
                        {
                            str3 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str3 == "1");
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
                string str8 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_sbtsnewserv1_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_sbtsnewserv1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_sbtsnewserv1_Load(object sender, EventArgs e)
        {
            this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
            try
            {
                this.string_3 = this.class2_0.method_5("SELECT id FROM Settype where Setname=N'" + this.string_0 + "'").ToString();
                this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                this.bindingSource_1.Filter = string.Format("Convert(id_order, 'System.String') LIKE '" + this.string_1 + "' ", new object[0]);
                this.bindingSource_0.Filter = string.Format("Settype LIKE '" + this.string_3 + "' ", new object[0]);
                this.double_0 = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                this.dgv_Com.ClearSelection();
                this.dgv_UsedCom.ClearSelection();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای پردازش اطلاعات19654014");
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_sbtsnewserv1));
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.savelabel1 = new Label();
            this.savelabel2 = new Label();
            this.savelabel3 = new Label();
            this.savelabel1_1 = new StiReportDataSource("savelabel1", this.savelabel1);
            this.savelabel2_1 = new StiReportDataSource("savelabel2", this.savelabel2);
            this.savelabel3_1 = new StiReportDataSource("savelabel3", this.savelabel3);
            this.savelabel2_2 = new StiReportDataSource("savelabel2", this.savelabel2);
            this.groupBox4 = new GroupBox();
            this.txt_hazineh = new TextBox();
            this.label13 = new Label();
            this.n_hesabdataDataSet_0 = new n_hesabdataDataSet();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.khadamatTableAdapter_0 = new khadamatTableAdapter();
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.grpbox_Component = new GroupBox();
            this.add_comnew = new Button();
            this.txt_Component = new TextBox();
            this.label5 = new Label();
            this.dgv_Com = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.otherservicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.settypeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.grpbox_Count = new GroupBox();
            this.pic_Insert = new PictureBox();
            this.grpbox_UsedCom = new GroupBox();
            this.labelX1 = new LabelX();
            this.btn_service = new RadButton();
            this.label15 = new Label();
            this.textBox1 = new TextBox();
            this.label1 = new Label();
            this.txt_services = new TextBox();
            this.dgv_UsedCom = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.idkhadamatDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.khadamatnameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idorderDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.quantity1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.sumpriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.serviceinfoTableAdapter_0 = new ServiceinfoTableAdapter();
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.databaseDataSet_0.BeginInit();
            this.groupBox4.SuspendLayout();
            this.n_hesabdataDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.grpbox_Component.SuspendLayout();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.grpbox_Count.SuspendLayout();
            ((ISupportInitialize) this.pic_Insert).BeginInit();
            this.grpbox_UsedCom.SuspendLayout();
            this.btn_service.BeginInit();
            ((ISupportInitialize) this.dgv_UsedCom).BeginInit();
            base.SuspendLayout();
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.savelabel1.AutoSize = true;
            this.savelabel1.Location = new Point(0xb6, 0x2e5);
            this.savelabel1.Name = "savelabel1";
            this.savelabel1.Size = new Size(0, 13);
            this.savelabel1.TabIndex = 3;
            this.savelabel2.AutoSize = true;
            this.savelabel2.Location = new Point(0x165, 0x2e5);
            this.savelabel2.Name = "savelabel2";
            this.savelabel2.Size = new Size(0, 13);
            this.savelabel2.TabIndex = 4;
            this.savelabel3.AutoSize = true;
            this.savelabel3.Location = new Point(0x214, 0x2e5);
            this.savelabel3.Name = "savelabel3";
            this.savelabel3.Size = new Size(0, 13);
            this.savelabel3.TabIndex = 5;
            this.savelabel1_1.Item = this.savelabel1;
            this.savelabel1_1.Name = "savelabel1";
            this.savelabel2_1.Item = this.savelabel2;
            this.savelabel2_1.Name = "savelabel2";
            this.savelabel3_1.Item = this.savelabel3;
            this.savelabel3_1.Name = "savelabel3";
            this.savelabel2_2.Item = this.savelabel2;
            this.savelabel2_2.Name = "savelabel2";
            this.groupBox4.Controls.Add(this.txt_hazineh);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.ForeColor = Color.Purple;
            this.groupBox4.Location = new Point(7, 0x223);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x19d, 0x3e);
            this.groupBox4.TabIndex = 0x16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "جمع کل هزینه خدمات:";
            this.txt_hazineh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(0x33, 0x16);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.ReadOnly = true;
            this.txt_hazineh.Size = new Size(0x102, 30);
            this.txt_hazineh.TabIndex = 0x17;
            this.txt_hazineh.TabStop = false;
            this.txt_hazineh.Text = "0";
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.label13.AutoSize = true;
            this.label13.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(11, 0x18);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x22, 0x18);
            this.label13.TabIndex = 20;
            this.label13.Text = "ریال";
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_1.DataMember = "khadamat";
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.khadamatTableAdapter_0.ClearBeforeFill = true;
            this.tableLayoutPanel1.Anchor = AnchorStyles.Right | AnchorStyles.Left;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46.03175f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.01984f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.04762f));
            this.tableLayoutPanel1.Controls.Add(this.grpbox_Component, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpbox_Count, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpbox_UsedCom, 2, 0);
            this.tableLayoutPanel1.Location = new Point(4, 9);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 532f));
            this.tableLayoutPanel1.Size = new Size(0x3e7, 0x214);
            this.tableLayoutPanel1.TabIndex = 60;
            this.grpbox_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left;
            this.grpbox_Component.Controls.Add(this.add_comnew);
            this.grpbox_Component.Controls.Add(this.txt_Component);
            this.grpbox_Component.Controls.Add(this.label5);
            this.grpbox_Component.Controls.Add(this.dgv_Com);
            this.grpbox_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Component.Location = new Point(0x21f, 5);
            this.grpbox_Component.Name = "grpbox_Component";
            this.grpbox_Component.Size = new Size(0x1c5, 0x20a);
            this.grpbox_Component.TabIndex = 3;
            this.grpbox_Component.TabStop = false;
            this.grpbox_Component.Text = "خدمات";
            this.add_comnew.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.add_comnew.Cursor = Cursors.Hand;
            this.add_comnew.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.add_comnew.Location = new Point(8, 0x20);
            this.add_comnew.Name = "add_comnew";
            this.add_comnew.Size = new Size(20, 0x1c);
            this.add_comnew.TabIndex = 0x37;
            this.add_comnew.Text = "+";
            this.add_comnew.UseVisualStyleBackColor = true;
            this.add_comnew.Click += new EventHandler(this.add_comnew_Click);
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_Component.Location = new Point(0x20, 0x21);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(0x16a, 0x1c);
            this.txt_Component.TabIndex = 4;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x18c, 0x24);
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
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.otherservicesDataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.settypeDataGridViewTextBoxColumn });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(7, 0x43);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            this.dgv_Com.RowHeadersVisible = false;
            this.dgv_Com.RowHeadersWidth = 30;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.ForeColor = Color.DimGray;
            style2.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style2.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style2;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x1b9, 0x1be);
            this.dgv_Com.TabIndex = 5;
            this.dgv_Com.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_Com_CellDoubleClick);
            this.dgv_Com.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Com_CellFormatting);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 60;
            this.otherservicesDataGridViewTextBoxColumn.DataPropertyName = "Otherservices";
            this.otherservicesDataGridViewTextBoxColumn.HeaderText = "شرح خدمات";
            this.otherservicesDataGridViewTextBoxColumn.Name = "otherservicesDataGridViewTextBoxColumn";
            this.otherservicesDataGridViewTextBoxColumn.ReadOnly = true;
            this.otherservicesDataGridViewTextBoxColumn.Width = 260;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "هزینه خدمات";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.settypeDataGridViewTextBoxColumn.DataPropertyName = "Settype";
            this.settypeDataGridViewTextBoxColumn.HeaderText = "Settype";
            this.settypeDataGridViewTextBoxColumn.Name = "settypeDataGridViewTextBoxColumn";
            this.settypeDataGridViewTextBoxColumn.ReadOnly = true;
            this.settypeDataGridViewTextBoxColumn.Visible = false;
            this.bindingSource_0.DataMember = "Serviceinfo";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.grpbox_Count.Anchor = AnchorStyles.None;
            this.grpbox_Count.Controls.Add(this.pic_Insert);
            this.grpbox_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Count.Location = new Point(0x1bc, 0xbc);
            this.grpbox_Count.Name = "grpbox_Count";
            this.grpbox_Count.Size = new Size(0x5d, 0x9c);
            this.grpbox_Count.TabIndex = 6;
            this.grpbox_Count.TabStop = false;
            this.pic_Insert.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.pic_Insert.Cursor = Cursors.Hand;
            this.pic_Insert.Image = Resources.smethod_12();
            this.pic_Insert.Location = new Point(14, 0x35);
            this.pic_Insert.Name = "pic_Insert";
            this.pic_Insert.Size = new Size(0x40, 0x40);
            this.pic_Insert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Insert.TabIndex = 4;
            this.pic_Insert.TabStop = false;
            this.pic_Insert.Click += new EventHandler(this.pic_Insert_Click);
            this.grpbox_UsedCom.Anchor = AnchorStyles.Right | AnchorStyles.Left;
            this.grpbox_UsedCom.Controls.Add(this.labelX1);
            this.grpbox_UsedCom.Controls.Add(this.btn_service);
            this.grpbox_UsedCom.Controls.Add(this.label15);
            this.grpbox_UsedCom.Controls.Add(this.textBox1);
            this.grpbox_UsedCom.Controls.Add(this.label1);
            this.grpbox_UsedCom.Controls.Add(this.txt_services);
            this.grpbox_UsedCom.Controls.Add(this.dgv_UsedCom);
            this.grpbox_UsedCom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_UsedCom.Location = new Point(3, 3);
            this.grpbox_UsedCom.Name = "grpbox_UsedCom";
            this.grpbox_UsedCom.Size = new Size(0x1b3, 0x20e);
            this.grpbox_UsedCom.TabIndex = 8;
            this.grpbox_UsedCom.TabStop = false;
            this.grpbox_UsedCom.Text = "خدمات افزوده شده به این سفارش";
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
            this.labelX1.Location = new Point(8, 0x1b2);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x1a2, 0x51);
            this.labelX1.TabIndex = 0x3e;
            this.labelX1.Text = "برای ویرایش موارد اضافه شده به لیست بالا کافی است روی قسمت مورد نظر دوبار کلیک کنید.برای حذف نیز خط مورد نظر را از لیست بالا انتخاب و دکمه Delete صفحه کلید را فشار دهید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.btn_service.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_service.Cursor = Cursors.Hand;
            this.btn_service.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_service.Location = new Point(11, 60);
            this.btn_service.Name = "btn_service";
            this.btn_service.Size = new Size(0x9c, 0x1c);
            this.btn_service.TabIndex = 0x1a;
            this.btn_service.Text = "افزودن به لیست";
            this.btn_service.Click += new EventHandler(this.btn_service_Click);
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x160, 0x3e);
            this.label15.Name = "label15";
            this.label15.Size = new Size(40, 0x15);
            this.label15.TabIndex = 0x1c;
            this.label15.Text = "قیمت:";
            this.textBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.textBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.textBox1.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.textBox1.BackColor = Color.LightYellow;
            this.textBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.textBox1.Location = new Point(0xad, 60);
            this.textBox1.Name = "textBox1";
            this.textBox1.RightToLeft = RightToLeft.Yes;
            this.textBox1.Size = new Size(0xae, 0x1c);
            this.textBox1.TabIndex = 0x19;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x160, 0x1d);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x4a, 0x15);
            this.label1.TabIndex = 0x1b;
            this.label1.Text = "شرح خدمات:";
            this.txt_services.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_services.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_services.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_services.BackColor = Color.LightYellow;
            this.txt_services.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_services.Location = new Point(11, 0x1b);
            this.txt_services.Name = "txt_services";
            this.txt_services.RightToLeft = RightToLeft.Yes;
            this.txt_services.Size = new Size(0x150, 0x1c);
            this.txt_services.TabIndex = 0x18;
            this.dgv_UsedCom.AllowUserToAddRows = false;
            this.dgv_UsedCom.AllowUserToResizeColumns = false;
            this.dgv_UsedCom.AllowUserToResizeRows = false;
            this.dgv_UsedCom.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.dgv_UsedCom.AutoGenerateColumns = false;
            this.dgv_UsedCom.BackgroundColor = Color.Lavender;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = Color.PapayaWhip;
            style3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style3.ForeColor = SystemColors.WindowText;
            style3.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style3.SelectionBackColor = SystemColors.Highlight;
            style3.SelectionForeColor = SystemColors.HighlightText;
            style3.WrapMode = DataGridViewTriState.True;
            this.dgv_UsedCom.ColumnHeadersDefaultCellStyle = style3;
            this.dgv_UsedCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_UsedCom.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.idkhadamatDataGridViewTextBoxColumn, this.khadamatnameDataGridViewTextBoxColumn, this.idorderDataGridViewTextBoxColumn, this.quantity1DataGridViewTextBoxColumn, this.priceDataGridViewTextBoxColumn, this.sumpriceDataGridViewTextBoxColumn });
            this.dgv_UsedCom.Cursor = Cursors.Default;
            this.dgv_UsedCom.DataSource = this.bindingSource_1;
            this.dgv_UsedCom.EnableHeadersVisualStyles = false;
            this.dgv_UsedCom.Location = new Point(8, 0x61);
            this.dgv_UsedCom.MultiSelect = false;
            this.dgv_UsedCom.Name = "dgv_UsedCom";
            this.dgv_UsedCom.RowHeadersVisible = false;
            this.dgv_UsedCom.RowHeadersWidth = 20;
            style4.BackColor = Color.Lavender;
            style4.Font = new Font("Tahoma", 9.25f);
            style4.SelectionBackColor = Color.FromArgb(0xe5, 0xcc, 0xff);
            style4.SelectionForeColor = Color.Black;
            this.dgv_UsedCom.RowsDefaultCellStyle = style4;
            this.dgv_UsedCom.RowTemplate.Height = 0x20;
            this.dgv_UsedCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_UsedCom.Size = new Size(0x1a5, 0x145);
            this.dgv_UsedCom.TabIndex = 9;
            this.dgv_UsedCom.CellBeginEdit += new DataGridViewCellCancelEventHandler(this.dgv_UsedCom_CellBeginEdit);
            this.dgv_UsedCom.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_UsedCom_CellEndEdit);
            this.dgv_UsedCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_UsedCom_CellFormatting);
            this.dgv_UsedCom.UserDeletedRow += new DataGridViewRowEventHandler(this.dgv_UsedCom_UserDeletedRow);
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Visible = false;
            this.idkhadamatDataGridViewTextBoxColumn.DataPropertyName = "id_khadamat";
            this.idkhadamatDataGridViewTextBoxColumn.HeaderText = "id_khadamat";
            this.idkhadamatDataGridViewTextBoxColumn.Name = "idkhadamatDataGridViewTextBoxColumn";
            this.idkhadamatDataGridViewTextBoxColumn.Visible = false;
            this.khadamatnameDataGridViewTextBoxColumn.DataPropertyName = "khadamatname";
            this.khadamatnameDataGridViewTextBoxColumn.HeaderText = "شرح خدمات";
            this.khadamatnameDataGridViewTextBoxColumn.Name = "khadamatnameDataGridViewTextBoxColumn";
            this.khadamatnameDataGridViewTextBoxColumn.Width = 290;
            this.idorderDataGridViewTextBoxColumn.DataPropertyName = "id_order";
            this.idorderDataGridViewTextBoxColumn.HeaderText = "id_order";
            this.idorderDataGridViewTextBoxColumn.Name = "idorderDataGridViewTextBoxColumn";
            this.idorderDataGridViewTextBoxColumn.Visible = false;
            this.quantity1DataGridViewTextBoxColumn.DataPropertyName = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.HeaderText = "quantity1";
            this.quantity1DataGridViewTextBoxColumn.Name = "quantity1DataGridViewTextBoxColumn";
            this.quantity1DataGridViewTextBoxColumn.Visible = false;
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "price";
            this.priceDataGridViewTextBoxColumn.HeaderText = "هزینه خدمات";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            this.priceDataGridViewTextBoxColumn.Width = 110;
            this.sumpriceDataGridViewTextBoxColumn.DataPropertyName = "sumprice";
            this.sumpriceDataGridViewTextBoxColumn.HeaderText = "جمع";
            this.sumpriceDataGridViewTextBoxColumn.Name = "sumpriceDataGridViewTextBoxColumn";
            this.sumpriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.sumpriceDataGridViewTextBoxColumn.Visible = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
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
            this.serviceinfoTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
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
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x40a, 0x267);
            base.Controls.Add(this.tableLayoutPanel1);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.savelabel3);
            base.Controls.Add(this.savelabel2);
            base.Controls.Add(this.savelabel1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_sbtsnewserv1";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت خدمات جدید";
            base.FormClosing += new FormClosingEventHandler(this.Frm_sbtsnewserv1_FormClosing);
            base.Load += new EventHandler(this.Frm_sbtsnewserv1_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_sbtsnewserv1_KeyDown);
            this.databaseDataSet_0.EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.n_hesabdataDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.grpbox_Component.ResumeLayout(false);
            this.grpbox_Component.PerformLayout();
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.grpbox_Count.ResumeLayout(false);
            ((ISupportInitialize) this.pic_Insert).EndInit();
            this.grpbox_UsedCom.ResumeLayout(false);
            this.grpbox_UsedCom.PerformLayout();
            this.btn_service.EndInit();
            ((ISupportInitialize) this.dgv_UsedCom).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void method_0(object sender, EventArgs e)
        {
            try
            {
                this.khadamatTableAdapter_0.Update(this.n_hesabdataDataSet_0.khadamat);
                this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                this.double_0 = 0.0;
                this.savelabel3.Text = "";
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        string str = this.dgv_UsedCom.Rows[i].Cells[2].Value.ToString();
                        this.savelabel3.Text = this.savelabel3.Text + "-" + str;
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                string text = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str3 = "1";
                int num2 = 0;
                do
                {
                    try
                    {
                        num2++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", text, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str3 = "2";
                    }
                    catch
                    {
                        if (num2 > 10)
                        {
                            str3 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str3 == "1");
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
                string str8 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void pic_Insert_Click(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا خدمات مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.savelabel3.Text = "";
                string str = this.dgv_Com.CurrentRow.Cells[0].Value.ToString();
                string str2 = this.dgv_Com.CurrentRow.Cells[1].Value.ToString();
                string str3 = this.dgv_Com.CurrentRow.Cells[2].Value.ToString();
                this.class2_0.method_1("insert into khadamat ( id_khadamat, id_order, quantity1, price, sumprice, Khadamatname) VALUES (" + str + ", '" + this.string_1 + "', '1', '" + str3 + "', '" + str3 + "', N'" + str2 + "' )");
                this.khadamatTableAdapter_0.Fill(this.n_hesabdataDataSet_0.khadamat);
                this.double_0 = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.RowCount > 0)
                    {
                        string str4 = this.dgv_UsedCom.Rows[i].Cells[2].Value.ToString();
                        this.savelabel3.Text = this.savelabel3.Text + "-" + str4;
                        this.double_0 += Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
                string text = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str6 = "1";
                int num2 = 0;
                do
                {
                    try
                    {
                        num2++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", text, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str6 = "2";
                    }
                    catch
                    {
                        if (num2 > 10)
                        {
                            str6 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str6 == "1");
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
                string str11 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str9 + "', N'" + str10 + "', N'" + str11 + "' )");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if ((this.textBox1.Text != string.Empty) && !this.textBox1.Text.Contains("-"))
            {
                this.textBox1.Text = string.Format("{0:N0}", double.Parse(this.textBox1.Text.Replace(",", "")));
                this.textBox1.Select(this.textBox1.TextLength, 0);
            }
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            this.bindingSource_0.Filter = string.Format("Settype LIKE '" + this.string_3 + "' And Otherservices LIKE '%{0}%' ", this.txt_Component.Text);
            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
        }

        private void txt_hazineh_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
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

        public string Dataidorder
        {
            get
            {
                return this.string_1;
            }
            set
            {
                this.string_1 = value;
            }
        }

        public string Dataoldservice
        {
            get
            {
                return this.string_2;
            }
            set
            {
                this.string_2 = value;
            }
        }

        public string Datasettype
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

