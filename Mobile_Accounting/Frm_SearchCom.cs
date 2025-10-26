namespace Mobile_Accounting
{
    using Atf.UI;
    using DevComponents.DotNetBar;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SearchCom : Form
    {
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private RadButton btn_New;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn Column1;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private StiReportDataSource componentBindingSource;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private DataGridView dgv_Com;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private int int_0;
        private int int_1;
        private Label label1;
        private Label label2;
        private Label label5;
        private LabelX labelX1;
        private Label lbl_Count;
        private Label lbl_Number;
        private RadButton radButton1;
        private RadButton radButton2;
        private DataGridViewTextBoxColumn Richtext1;
        private StiReport stiReport_0;
        private DataGridViewTextBoxColumn Text1;
        private System.Windows.Forms.TextBox txt_Component;
        private DateTimeSelector txt_Date;

        public Frm_SearchCom()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchCom_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا یکی از قطعات/کالاها را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    try
                    {
                        this.class2_0.method_1("DELETE FROM Component where ID=" + System.Convert.ToString(this.dgv_Com.CurrentRow.Cells[1].Value) + " ");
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
                        string str5 = DateTime.Now.ToString("T");
                        string str6 = "حذف قطعه/کالا از انبار-" + this.dgv_Com.CurrentRow.Cells[2].Value;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            if (this.comboBox1.Text == "")
                            {
                                this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else if (this.comboBox1.Text == "تمامی قطعات")
                            {
                                this.bindingSource_0.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else
                            {
                                if (this.int_0 == 0)
                                {
                                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                                    this.int_0 = 1;
                                }
                                this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا قطعه/کالای مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    index = this.dgv_Com.SelectedRows[0].Index;
                    try
                    {
                        string str = this.dgv_Com.CurrentRow.Cells[5].Value.ToString().Replace(",", string.Empty).Trim();
                        string str2 = this.dgv_Com.CurrentRow.Cells[6].Value.ToString().Replace(",", string.Empty).Trim();
                        object obj2 = this.dgv_Com.CurrentRow.Cells[1].Value;
                        object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        object obj4 = this.dgv_Com.CurrentRow.Cells[3].Value;
                        object obj5 = this.dgv_Com.CurrentRow.Cells[4].Value;
                        object obj6 = this.dgv_Com.CurrentRow.Cells[7].Value;
                        object obj7 = this.dgv_Com.CurrentRow.Cells[8].Value;
                        int num2 = 0;
                        try
                        {
                            num2 = int.Parse(obj7.ToString());
                        }
                        catch
                        {
                            num2 = 0;
                        }
                        Frm_EditComponent component2 = new Frm_EditComponent {
                            DataComID = obj2.ToString(),
                            DataComName = obj3.ToString(),
                            DataComCount = obj4.ToString(),
                            DataShop = obj5.ToString(),
                            String_0 = str.ToString(),
                            String_1 = str2.ToString(),
                            DataDate = obj6.ToString(),
                            DataMakhfiC = obj4.ToString(),
                            DataMakhfiP = str.ToString(),
                            Datasarfasl = num2
                        };
                        component2.ShowDialog();
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            if (this.comboBox1.Text == "")
                            {
                                this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else if (this.comboBox1.Text == "تمامی قطعات")
                            {
                                this.bindingSource_0.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else
                            {
                                if (this.int_0 == 0)
                                {
                                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                                    this.int_0 = 1;
                                }
                                this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
            try
            {
                this.dgv_Com.Rows[index].Cells[1].Selected = true;
            }
            catch
            {
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا قطعه/کالای مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    index = this.dgv_Com.SelectedRows[0].Index;
                    try
                    {
                        object obj2 = this.dgv_Com.CurrentRow.Cells[1].Value;
                        object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        object obj4 = this.dgv_Com.CurrentRow.Cells[0].Value;
                        object obj5 = this.dgv_Com.CurrentRow.Cells[3].Value;
                        int num2 = 0;
                        try
                        {
                            num2 = int.Parse(this.class2_0.method_5("SELECT Number1 FROM Component where id= N'" + obj2 + "'"));
                        }
                        catch
                        {
                            num2 = 0;
                        }
                        Frm_NewComponent component2 = new Frm_NewComponent {
                            DataComID = obj2.ToString(),
                            DataComName = obj3.ToString(),
                            DataBarcodecom = obj4.ToString(),
                            DataComCount = (int) obj5,
                            Datasarfasl = num2
                        };
                        component2.ShowDialog();
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            if (this.comboBox1.Text == "")
                            {
                                this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else if (this.comboBox1.Text == "تمامی قطعات")
                            {
                                this.bindingSource_0.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else
                            {
                                if (this.int_0 == 0)
                                {
                                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                                    this.int_0 = 1;
                                }
                                this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    }
                }
                try
                {
                    this.dgv_Com.Rows[index].Cells[1].Selected = true;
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_0.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    this.int_0 = 0;
                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                    this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch
            {
            }
        }

        private void dgv_Com_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            string str = "";
            try
            {
                if (this.comboBox1.Text == "تمامی قطعات")
                {
                    if (this.dgv_Com.SelectedRows.Count > 0)
                    {
                        object obj2 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        str = this.dgv_Com.CurrentRow.Cells[3].Value.ToString();
                        this.label1.Text = System.Convert.ToInt32(this.class2_0.method_5("SELECT Sum(Com_Count) FROM Component where Com_Name = N'" + obj2 + "'  ")).ToString();
                    }
                    else
                    {
                        this.label1.Text = "0";
                    }
                }
                else if (this.dgv_Com.SelectedRows.Count > 0)
                {
                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                    object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                    str = this.dgv_Com.CurrentRow.Cells[3].Value.ToString();
                    this.label1.Text = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Com_Count) FROM Component where Com_Name = N'", obj3, "' and Number1 = N'", this.int_1, "'  " }))).ToString();
                }
                else
                {
                    this.label1.Text = "0";
                }
            }
            catch
            {
                this.label1.Text = str;
            }
        }

        private void dgv_Com_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Com.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا قطعه/کالای مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else
                {
                    index = this.dgv_Com.SelectedRows[0].Index;
                    try
                    {
                        string str = this.dgv_Com.CurrentRow.Cells[5].Value.ToString().Replace(",", string.Empty).Trim();
                        string str2 = this.dgv_Com.CurrentRow.Cells[6].Value.ToString().Replace(",", string.Empty).Trim();
                        object obj2 = this.dgv_Com.CurrentRow.Cells[1].Value;
                        object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        object obj4 = this.dgv_Com.CurrentRow.Cells[3].Value;
                        object obj5 = this.dgv_Com.CurrentRow.Cells[4].Value;
                        object obj6 = this.dgv_Com.CurrentRow.Cells[7].Value;
                        int num2 = 0;
                        try
                        {
                            num2 = int.Parse(this.class2_0.method_5("SELECT Number1 FROM Component where id= N'" + obj2 + "'"));
                        }
                        catch
                        {
                            num2 = 0;
                        }
                        Frm_EditComponent component2 = new Frm_EditComponent {
                            DataComID = obj2.ToString(),
                            DataComName = obj3.ToString(),
                            DataComCount = obj4.ToString(),
                            DataShop = obj5.ToString(),
                            String_0 = str.ToString(),
                            String_1 = str2.ToString(),
                            DataDate = obj6.ToString(),
                            DataMakhfiC = obj4.ToString(),
                            DataMakhfiP = str.ToString(),
                            Datasarfasl = num2
                        };
                        component2.ShowDialog();
                        this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                        try
                        {
                            if (this.comboBox1.Text == "")
                            {
                                this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else if (this.comboBox1.Text == "تمامی قطعات")
                            {
                                this.bindingSource_0.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                            else
                            {
                                if (this.int_0 == 0)
                                {
                                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                                    this.int_0 = 1;
                                }
                                this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
            try
            {
                this.dgv_Com.Rows[index].Cells[1].Selected = true;
            }
            catch
            {
            }
        }

        private void dgv_Com_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            string str = "";
            try
            {
                if (this.comboBox1.Text == "تمامی قطعات")
                {
                    if (this.dgv_Com.SelectedRows.Count > 0)
                    {
                        object obj2 = this.dgv_Com.CurrentRow.Cells[2].Value;
                        str = this.dgv_Com.CurrentRow.Cells[3].Value.ToString();
                        this.label1.Text = System.Convert.ToInt32(this.class2_0.method_5("SELECT Sum(Com_Count) FROM Component where Com_Name = N'" + obj2 + "'  ")).ToString();
                    }
                    else
                    {
                        this.label1.Text = "0";
                    }
                }
                else if (this.dgv_Com.SelectedRows.Count > 0)
                {
                    this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                    object obj3 = this.dgv_Com.CurrentRow.Cells[2].Value;
                    str = this.dgv_Com.CurrentRow.Cells[3].Value.ToString();
                    this.label1.Text = System.Convert.ToInt32(this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Com_Count) FROM Component where Com_Name = N'", obj3, "' and Number1 = N'", this.int_1, "'  " }))).ToString();
                }
                else
                {
                    this.label1.Text = "0";
                }
            }
            catch
            {
                this.label1.Text = str;
            }
        }

        private void dgv_Com_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_Com.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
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

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_SearchCom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchCom_Load(object sender, EventArgs e)
        {
            try
            {
                if (Class1.string_8 != "1")
                {
                    this.btn_Edit.Enabled = false;
                }
                this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.comboBox1);
                this.comboBox1.Items.AddRange(new string[] { "تمامی قطعات" });
                this.comboBox1.Text = "تمامی قطعات";
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Com.RowCount);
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
                this.Refresh();
            }
            catch
            {
            }
        }

        private void Frm_SearchCom_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchCom));
            DataGridViewCellStyle style3 = new DataGridViewCellStyle();
            DataGridViewCellStyle style4 = new DataGridViewCellStyle();
            DataGridViewCellStyle style5 = new DataGridViewCellStyle();
            DataGridViewCellStyle style6 = new DataGridViewCellStyle();
            DataGridViewCellStyle style7 = new DataGridViewCellStyle();
            DataGridViewCellStyle style8 = new DataGridViewCellStyle();
            DataGridViewCellStyle style9 = new DataGridViewCellStyle();
            this.dgv_Com = new DataGridView();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.groupBox1 = new GroupBox();
            this.label2 = new Label();
            this.comboBox1 = new ComboBox();
            this.lbl_Number = new Label();
            this.txt_Date = new DateTimeSelector();
            this.lbl_Count = new Label();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.btn_New = new RadButton();
            this.stiReport_0 = new StiReport();
            this.componentBindingSource = new StiReportDataSource("componentBindingSource", this.bindingSource_0);
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.radButton1 = new RadButton();
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.radButton2 = new RadButton();
            this.labelX1 = new LabelX();
            this.label1 = new Label();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Column1 = new DataGridViewTextBoxColumn();
            this.Text1 = new DataGridViewTextBoxColumn();
            this.Richtext1 = new DataGridViewTextBoxColumn();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox1.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_New.BeginInit();
            this.radButton1.BeginInit();
            this.radButton2.BeginInit();
            base.SuspendLayout();
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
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
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.Barcode, this.iDDataGridViewTextBoxColumn, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn, this.Column1, this.Text1, this.Richtext1 });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(7, 0x38);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style2;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(0x363, 0x198);
            this.dgv_Com.TabIndex = 3;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.dgv_Com_CellClick);
            this.dgv_Com.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_Com_CellDoubleClick);
            this.dgv_Com.CellEnter += new DataGridViewCellEventHandler(this.dgv_Com_CellEnter);
            this.dgv_Com.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Com_CellFormatting);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Component.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x253, 0x16);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(0x115, 0x1d);
            this.txt_Component.TabIndex = 1;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x152, 0x16);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0xfb, 0x1c);
            this.label5.TabIndex = 4;
            this.label5.Text = "در این قسمت می توانید قطعه یا کالای مورد نظر خود را بر اساس نام، کد و یا بارکد کالا جستجو نمایید.";
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.dgv_Com);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Component);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(5, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(880, 470);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0xd1, 0x18);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x25, 0x15);
            this.label2.TabIndex = 0x4d;
            this.label2.Text = "گروه:";
            this.comboBox1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(7, 20);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0xc7, 0x1d);
            this.comboBox1.TabIndex = 0x4d;
            this.comboBox1.SelectedIndexChanged += new EventHandler(this.comboBox1_SelectedIndexChanged);
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(-58, 0x1b);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x4c, 0x11);
            this.lbl_Number.TabIndex = 11;
            this.lbl_Number.Text = "0";
            this.lbl_Number.Visible = false;
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(-119, 0x38);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(120, 0x1d);
            this.txt_Date.TabIndex = 0x39;
            this.txt_Date.UsePersianFormat = true;
            this.txt_Date.Visible = false;
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Location = new Point(-9, 0x1c);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 10;
            this.lbl_Count.Text = "تعداد:";
            this.lbl_Count.Visible = false;
            this.btn_Edit.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x325, 0x1dc);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1f);
            this.btn_Edit.TabIndex = 4;
            this.btn_Edit.Text = "ویرایش";
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.btn_Delete.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x2d5, 0x1dc);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 5;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x235, 0x1dc);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 6;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_New.Cursor = Cursors.Hand;
            this.btn_New.Enabled = false;
            this.btn_New.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_New.Location = new Point(0x138, 0x20e);
            this.btn_New.Name = "btn_New";
            this.btn_New.Size = new Size(0x95, 0x1f);
            this.btn_New.TabIndex = 5;
            this.btn_New.Text = "ثبت خرید جدید این قطعه";
            this.btn_New.Visible = false;
            this.btn_New.Click += new EventHandler(this.btn_New_Click);
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.componentBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "4e7f4ec505ed4e798ec63159ed940bf7";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.componentBindingSource.Item = this.bindingSource_0;
            this.componentBindingSource.Name = "componentBindingSource";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x285, 0x1dc);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x4b, 0x1f);
            this.radButton1.TabIndex = 5;
            this.radButton1.Text = "گزارش";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Enabled = false;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x1b4, 0x3d9);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x95, 0x1f);
            this.radButton2.TabIndex = 12;
            this.radButton2.Text = "ثبت خرید جدید این قطعه";
            this.radButton2.Visible = false;
            this.labelX1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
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
            this.labelX1.Location = new Point(6, 0x1dc);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x148, 0x1d);
            this.labelX1.TabIndex = 0x4c;
            this.labelX1.Text = "  موجودی کل قطعه انتخاب شده(+قطعه های همنام):";
            this.labelX1.WordWrap = true;
            this.label1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.ForeColor = Color.Crimson;
            this.label1.Location = new Point(10, 0x1e1);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x40, 0x11);
            this.label1.TabIndex = 12;
            this.label1.Text = "0";
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.Barcode.Width = 140;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد قطعه/کالا";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comNameDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 200;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comCountDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.Width = 60;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comShopDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.Width = 130;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPPriceDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.comPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceDataGridViewTextBoxColumn.Width = 110;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comSPriceDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.Width = 110;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPDateDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "تاریخ خرید";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn.Width = 110;
            this.Column1.DataPropertyName = "Number1";
            this.Column1.HeaderText = "کد گروه";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Text1.DataPropertyName = "Text1";
            this.Text1.HeaderText = "ctmid";
            this.Text1.Name = "Text1";
            this.Text1.ReadOnly = true;
            this.Text1.Visible = false;
            this.Richtext1.DataPropertyName = "Richtext1";
            this.Richtext1.HeaderText = "faktorid";
            this.Richtext1.Name = "Richtext1";
            this.Richtext1.ReadOnly = true;
            this.Richtext1.Visible = false;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x379, 0x200);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.radButton2);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_New);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchCom";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی قطعه/کالا";
            base.Load += new EventHandler(this.Frm_SearchCom_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchCom_KeyDown);
            ((ISupportInitialize) this.dgv_Com).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_New.EndInit();
            this.radButton1.EndInit();
            this.radButton2.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                this.stiReport_0.Dispose();
                string str = "گزارش قطعات موجود در تاریخ " + this.txt_Date.Text;
                this.stiReport_0.Load(Application.StartupPath + @"\ComReport.mrt");
                (this.stiReport_0.GetComponentByName("Text13") as StiText).Text = str;
                this.stiReport_0.RegData(this.databaseDataSet_0.Component);
                this.stiReport_0.Show();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Component_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.Text == "")
                {
                    this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else if (this.comboBox1.Text == "تمامی قطعات")
                {
                    this.bindingSource_0.Filter = string.Format("(Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
                else
                {
                    if (this.int_0 == 0)
                    {
                        this.int_1 = int.Parse(this.class2_0.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.comboBox1.Text + "'"));
                        this.int_0 = 1;
                    }
                    this.bindingSource_0.Filter = string.Format("Convert(Number1, 'System.String') LIKE '" + this.int_1 + "' And (Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}') ", this.txt_Component.Text);
                    this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره،لطفا یک بار برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
    }
}

