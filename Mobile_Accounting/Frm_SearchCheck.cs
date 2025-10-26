namespace Mobile_Accounting
{
    using Atf.UI;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SearchCheck : Form
    {
        private DataGridViewTextBoxColumn accountNumberDataGridViewTextBoxColumn;
        private Label acrrxRvqEbB;
        private DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private RadioButton AqSrxsvVnYq;
        private DataGridViewTextBoxColumn bankDataGridViewTextBoxColumn;
        private BindingSource bindingSource_0;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private RadButton btn_vosool;
        private DataGridViewTextBoxColumn checkNumberDataGridViewTextBoxColumn;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmFullNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn date1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn date2DataGridViewTextBoxColumn;
        private DataGridView dgv_Check;
        private DataGridViewTextBoxColumn forBDataGridViewTextBoxColumn;
        private GClass5 gclass5_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox grp_Orders;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn ID_Essential;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label lbl_Count;
        private Label lbl_CtmName;
        private Label lbl_MobSerial;
        private Label lbl_Number;
        private Label lbl_OrderID;
        private RadioButton rdb_Alldp;
        private RadioButton rdb_D;
        private RadioButton rdb_NV;
        private RadioButton rdb_P;
        private RadioButton rdb_V;
        private DataGridViewCheckBoxColumn receiptDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn receiptDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn recipientDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn time1DataGridViewTextBoxColumn;
        private System.Windows.Forms.TextBox txt_Amount;
        private System.Windows.Forms.TextBox txt_CheckN;
        private System.Windows.Forms.TextBox txt_CtmName;
        private DateTimeSelector txt_Date;
        private DataGridViewTextBoxColumn typeDataGridViewTextBoxColumn;

        public Frm_SearchCheck()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchCheck_MouseWheel);
        }

        private void AqSrxsvVnYq_CheckedChanged(object sender, EventArgs e)
        {
            if (this.AqSrxsvVnYq.Checked && this.rdb_Alldp.Checked)
            {
                this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
            }
            else if (this.AqSrxsvVnYq.Checked && this.rdb_D.Checked)
            {
                this.gclass5_0.FillBydc(this.databaseDataSet_0.Check1);
            }
            else if (this.AqSrxsvVnYq.Checked && this.rdb_P.Checked)
            {
                this.gclass5_0.FillBypc(this.databaseDataSet_0.Check1);
            }
            try
            {
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Check.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا چک مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else if (MessageBox.Show("آیا برای حذف این چک مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    try
                    {
                        this.class2_0.method_1("DELETE FROM Check1 where ID=" + Convert.ToString(this.dgv_Check.CurrentRow.Cells[0].Value) + " ");
                        this.AqSrxsvVnYq.Checked = true;
                        this.rdb_Alldp.Checked = true;
                        this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
                        this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            catch (Exception exception2)
            {
                MessageBox.Show(exception2.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Check.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا چک مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    index = this.dgv_Check.SelectedRows[0].Index;
                    try
                    {
                        if (Convert.ToBoolean(this.dgv_Check.CurrentRow.Cells[12].Value))
                        {
                            MessageBox.Show("این چک قبلا وصول شده و قابل ویرایش نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                            return;
                        }
                        object obj2 = this.dgv_Check.CurrentRow.Cells[14].Value;
                        if (Convert.ToString(obj2) == "1")
                        {
                            string str = this.dgv_Check.CurrentRow.Cells[4].Value.ToString();
                            object obj3 = this.dgv_Check.CurrentRow.Cells[0].Value;
                            object obj4 = this.dgv_Check.CurrentRow.Cells[2].Value;
                            object obj5 = this.dgv_Check.CurrentRow.Cells[3].Value;
                            object obj6 = this.dgv_Check.CurrentRow.Cells[5].Value;
                            object obj7 = this.dgv_Check.CurrentRow.Cells[6].Value;
                            object obj8 = this.dgv_Check.CurrentRow.Cells[7].Value;
                            object obj9 = this.dgv_Check.CurrentRow.Cells[8].Value;
                            Frm_SbtDCheck check = new Frm_SbtDCheck {
                                DataIdcheck = obj3.ToString(),
                                DataCtmName = obj4.ToString(),
                                Datachecknum = obj5.ToString(),
                                Datadatech = str.ToString(),
                                Datacheckamount = obj6.ToString(),
                                Dataforb = obj7.ToString(),
                                Dataaccountnum = obj8.ToString(),
                                Databankc = obj9.ToString(),
                                DataIdtype = obj2.ToString()
                            };
                            check.ShowDialog();
                        }
                        if (Convert.ToString(obj2) == "2")
                        {
                            string str2 = this.dgv_Check.CurrentRow.Cells[4].Value.ToString();
                            object obj10 = this.dgv_Check.CurrentRow.Cells[0].Value;
                            object obj11 = this.dgv_Check.CurrentRow.Cells[2].Value;
                            object obj12 = this.dgv_Check.CurrentRow.Cells[3].Value;
                            object obj13 = this.dgv_Check.CurrentRow.Cells[5].Value;
                            object obj14 = this.dgv_Check.CurrentRow.Cells[6].Value;
                            object obj15 = this.dgv_Check.CurrentRow.Cells[7].Value;
                            object obj16 = this.dgv_Check.CurrentRow.Cells[8].Value;
                            object obj17 = this.dgv_Check.CurrentRow.Cells[9].Value;
                            Frm_SbtPCheck check3 = new Frm_SbtPCheck {
                                DataIdcheck = obj10.ToString(),
                                DataCtmName = obj11.ToString(),
                                Datachecknum = obj12.ToString(),
                                Datadatech = str2.ToString(),
                                Datacheckamount = obj13.ToString(),
                                Dataforb = obj14.ToString(),
                                Dataaccountnum = obj15.ToString(),
                                Databankc = obj16.ToString(),
                                DataIdtype = obj2.ToString(),
                                Datadarvaj = obj17.ToString()
                            };
                            check3.ShowDialog();
                        }
                        this.AqSrxsvVnYq.Checked = true;
                        this.rdb_Alldp.Checked = true;
                        this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
                        this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
                        this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
                try
                {
                    this.dgv_Check.Rows[index].Cells[0].Selected = true;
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

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_vosool_Click(object sender, EventArgs e)
        {
            int index = 0;
            try
            {
                if (this.dgv_Check.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا چک مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    if (Convert.ToBoolean(this.dgv_Check.CurrentRow.Cells[12].Value))
                    {
                        MessageBox.Show("این چک قبلا وصول شده است");
                        return;
                    }
                    index = this.dgv_Check.SelectedRows[0].Index;
                    string str = Convert.ToString(this.dgv_Check.CurrentRow.Cells[0].Value);
                    bool flag = false;
                    try
                    {
                        flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Receipt FROM Check1 where ID = " + str + "   "));
                    }
                    catch
                    {
                        flag = true;
                    }
                    if (flag)
                    {
                        MessageBox.Show("این چک توسط کاربر دیگری وصول شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                        return;
                    }
                    string str2 = Convert.ToString(this.dgv_Check.CurrentRow.Cells[0].Value);
                    string str3 = Convert.ToString(this.dgv_Check.CurrentRow.Cells[14].Value);
                    if (Convert.ToBoolean(this.dgv_Check.CurrentRow.Cells[12].Value))
                    {
                        MessageBox.Show("این چک قبلا وصول شده است");
                    }
                    else if (MessageBox.Show("آیا برای وصول این چک مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                    {
                        try
                        {
                            Class13.Class14 class2 = new Class13.Class14();
                            object obj2 = this.dgv_Check.CurrentRow.Cells[1].Value;
                            object obj3 = this.dgv_Check.CurrentRow.Cells[2].Value;
                            object obj4 = this.dgv_Check.CurrentRow.Cells[5].Value;
                            object obj5 = this.dgv_Check.CurrentRow.Cells[6].Value;
                            string str4 = this.class2_0.method_5("SELECT OrderId FROM Check1 where ID = " + this.dgv_Check.CurrentRow.Cells[0].Value + " ");
                            if (str4 == "")
                            {
                                str4 = "0";
                            }
                            double num3 = 0.0;
                            int num4 = Convert.ToInt32(this.dgv_Check.CurrentRow.Cells[15].Value);
                            if (num4 > 0)
                            {
                                string str5 = "3";
                                Frm_SbtDCash cash = new Frm_SbtDCash {
                                    String_0 = obj2.ToString(),
                                    String_1 = obj3.ToString(),
                                    DataCost = obj4.ToString(),
                                    DataFor = obj5.ToString(),
                                    DataBestankar = num3,
                                    DataorderID = "0",
                                    Datatyped = str5,
                                    enserafdisable = "dis",
                                    datachkmotafaid = str2
                                };
                                cash.ShowDialog();
                                try
                                {
                                    class2.method_0(string.Concat(new object[] { "update IDFaktor set Payment='", 1, "',Payment_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "' WHERE ID=", num4 }));
                                    class2.method_0(string.Concat(new object[] { "update FaktorTabel set PaymentDate='", this.txt_Date.GetText("yyyy/MM/dd"), "' WHERE IDFaktor=", num4 }));
                                }
                                catch
                                {
                                }
                                PersianCalendar calendar = new PersianCalendar();
                                string str6 = "";
                                string str7 = "";
                                int month = calendar.GetMonth(DateTime.Now);
                                int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                                if (month < 10)
                                {
                                    str6 = "0";
                                }
                                if (dayOfMonth < 10)
                                {
                                    str7 = "0";
                                }
                                string str8 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str6, calendar.GetMonth(DateTime.Now), "/", str7, calendar.GetDayOfMonth(DateTime.Now) });
                                string str9 = DateTime.Now.ToString("T");
                                string str10 = "وصول چک شماره:" + this.dgv_Check.CurrentRow.Cells[3].Value;
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str8 + "', N'" + str9 + "', N'" + str10 + "' )");
                                MessageBox.Show("عمليات وصول چک با موفقيت انجام گرديد");
                            }
                            else if (num4 < 0)
                            {
                                if (str3 == "1")
                                {
                                    Class1.string_11 = "";
                                    Frm_SbtDCash cash3 = new Frm_SbtDCash {
                                        String_0 = obj2.ToString(),
                                        String_1 = obj3.ToString(),
                                        DataCost = obj4.ToString(),
                                        DataFor = obj5.ToString(),
                                        DataBestankar = num3,
                                        DataorderID = "0",
                                        Datatyped = "9",
                                        enserafdisable = "dis",
                                        datachkmotafaid = str2
                                    };
                                    cash3.ShowDialog();
                                }
                            }
                            else
                            {
                                switch (str3)
                                {
                                    case "1":
                                    {
                                        Class1.string_11 = "";
                                        Frm_SbtDCash cash5 = new Frm_SbtDCash {
                                            String_0 = obj2.ToString(),
                                            String_1 = obj3.ToString(),
                                            DataCost = obj4.ToString(),
                                            DataFor = obj5.ToString(),
                                            DataBestankar = num3,
                                            DataorderID = str4,
                                            DataorderIDcash = str4,
                                            Datatyped = "1",
                                            enserafdisable = "dis",
                                            Datasbttahvil = "OK",
                                            datachkbedeh = "YES",
                                            datachkmotafaid = str2
                                        };
                                        cash5.ShowDialog();
                                        break;
                                    }
                                    case "2":
                                    {
                                        Class1.string_11 = "";
                                        Frm_SbtPCash cash7 = new Frm_SbtPCash {
                                            String_0 = obj2.ToString(),
                                            String_2 = obj3.ToString(),
                                            DataCost = obj4.ToString(),
                                            DataFor = obj5.ToString(),
                                            Datavosoll = "1"
                                        };
                                        cash7.ShowDialog();
                                        if (Class1.string_11 == "1")
                                        {
                                            class2.method_0(string.Concat(new object[] { "update Check1 set Receipt= '", 1, "',Receipt_Date='", this.txt_Date.GetText("yyyy/MM/dd"), "' WHERE ID=", str2 }));
                                            PersianCalendar calendar2 = new PersianCalendar();
                                            string str11 = "";
                                            string str12 = "";
                                            int num7 = calendar2.GetMonth(DateTime.Now);
                                            int num8 = calendar2.GetDayOfMonth(DateTime.Now);
                                            if (num7 < 10)
                                            {
                                                str11 = "0";
                                            }
                                            if (num8 < 10)
                                            {
                                                str12 = "0";
                                            }
                                            string str13 = string.Concat(new object[] { calendar2.GetYear(DateTime.Now), "/", str11, calendar2.GetMonth(DateTime.Now), "/", str12, calendar2.GetDayOfMonth(DateTime.Now) });
                                            string str14 = DateTime.Now.ToString("T");
                                            string str15 = "وصول چک شماره:" + this.dgv_Check.CurrentRow.Cells[3].Value;
                                            new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str13 + "', N'" + str14 + "', N'" + str15 + "' )");
                                            MessageBox.Show("عمليات وصول چک با موفقيت انجام گرديد");
                                        }
                                        else
                                        {
                                            MessageBox.Show("عملیات مورد نظر توسط شما کنسل شد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                                        }
                                        break;
                                    }
                                }
                            }
                            this.rdb_NV.Checked = true;
                            this.rdb_Alldp.Checked = true;
                            this.gclass5_0.FillByvnc(this.databaseDataSet_0.Check1);
                            try
                            {
                                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
                            }
                            catch
                            {
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                    }
                }
                try
                {
                    this.dgv_Check.Rows[index].Cells[0].Selected = true;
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

        private void dgv_Check_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 5) && (e.RowIndex != this.dgv_Check.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_Check_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\t')
            {
                this.btn_vosool.Focus();
            }
        }

        private void dgv_Check_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Check_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Check.Focus();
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

        private void Frm_SearchCheck_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchCheck_Load(object sender, EventArgs e)
        {
            try
            {
                this.gclass5_0.FillByvnc(this.databaseDataSet_0.Check1);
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
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void Frm_SearchCheck_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Check.Focus();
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchCheck));
            this.grp_Orders = new GroupBox();
            this.dgv_Check = new DataGridView();
            this.ID_Essential = new DataGridViewTextBoxColumn();
            this.groupBox1 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.acrrxRvqEbB = new Label();
            this.groupBox3 = new GroupBox();
            this.AqSrxsvVnYq = new RadioButton();
            this.rdb_NV = new RadioButton();
            this.rdb_V = new RadioButton();
            this.groupBox2 = new GroupBox();
            this.rdb_Alldp = new RadioButton();
            this.rdb_P = new RadioButton();
            this.rdb_D = new RadioButton();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.txt_Amount = new System.Windows.Forms.TextBox();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.txt_CheckN = new System.Windows.Forms.TextBox();
            this.lbl_MobSerial = new Label();
            this.lbl_CtmName = new Label();
            this.lbl_OrderID = new Label();
            this.btn_Delete = new RadButton();
            this.btn_vosool = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.btn_Edit = new RadButton();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmFullNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.checkNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.date2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.forBDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.accountNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bankDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.recipientDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.date1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.time1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.receiptDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.receiptDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.typeDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.gclass5_0 = new GClass5();
            this.grp_Orders.SuspendLayout();
            ((ISupportInitialize) this.dgv_Check).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_Delete.BeginInit();
            this.btn_vosool.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_Edit.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.grp_Orders.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grp_Orders.Controls.Add(this.dgv_Check);
            this.grp_Orders.Controls.Add(this.groupBox1);
            this.grp_Orders.Controls.Add(this.txt_Amount);
            this.grp_Orders.Controls.Add(this.txt_CtmName);
            this.grp_Orders.Controls.Add(this.txt_CheckN);
            this.grp_Orders.Controls.Add(this.lbl_MobSerial);
            this.grp_Orders.Controls.Add(this.lbl_CtmName);
            this.grp_Orders.Controls.Add(this.lbl_OrderID);
            this.grp_Orders.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Orders.Location = new Point(5, 3);
            this.grp_Orders.Name = "grp_Orders";
            this.grp_Orders.Size = new Size(0x30b, 0x1ec);
            this.grp_Orders.TabIndex = 0;
            this.grp_Orders.TabStop = false;
            this.dgv_Check.AllowUserToAddRows = false;
            this.dgv_Check.AllowUserToDeleteRows = false;
            this.dgv_Check.AllowUserToResizeColumns = false;
            this.dgv_Check.AllowUserToResizeRows = false;
            this.dgv_Check.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Check.AutoGenerateColumns = false;
            this.dgv_Check.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Check.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Check.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Check.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmFullNameDataGridViewTextBoxColumn, this.checkNumberDataGridViewTextBoxColumn, this.date2DataGridViewTextBoxColumn, this.amountDataGridViewTextBoxColumn, this.forBDataGridViewTextBoxColumn, this.accountNumberDataGridViewTextBoxColumn, this.bankDataGridViewTextBoxColumn, this.recipientDataGridViewTextBoxColumn, this.date1DataGridViewTextBoxColumn, this.time1DataGridViewTextBoxColumn, this.receiptDataGridViewCheckBoxColumn, this.receiptDateDataGridViewTextBoxColumn, this.typeDataGridViewTextBoxColumn, this.ID_Essential });
            this.dgv_Check.Cursor = Cursors.Default;
            this.dgv_Check.DataSource = this.bindingSource_0;
            this.dgv_Check.EnableHeadersVisualStyles = false;
            this.dgv_Check.Location = new Point(7, 0x99);
            this.dgv_Check.MultiSelect = false;
            this.dgv_Check.Name = "dgv_Check";
            this.dgv_Check.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Check.RowsDefaultCellStyle = style2;
            this.dgv_Check.RowTemplate.Height = 0x20;
            this.dgv_Check.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Check.Size = new Size(0x2fe, 0x14d);
            this.dgv_Check.TabIndex = 14;
            this.dgv_Check.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Check_CellFormatting);
            this.dgv_Check.KeyPress += new KeyPressEventHandler(this.dgv_Check_KeyPress);
            this.dgv_Check.MouseEnter += new EventHandler(this.dgv_Check_MouseEnter);
            this.dgv_Check.MouseUp += new MouseEventHandler(this.dgv_Check_MouseUp);
            this.ID_Essential.DataPropertyName = "ID_Essential";
            this.ID_Essential.HeaderText = "کد اختصاصی";
            this.ID_Essential.Name = "ID_Essential";
            this.ID_Essential.ReadOnly = true;
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.acrrxRvqEbB);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(7, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x231, 0x79);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "محدود کردن جستجو";
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(6, 0x10);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(120, 0x1d);
            this.txt_Date.TabIndex = 0x35;
            this.txt_Date.UsePersianFormat = true;
            this.acrrxRvqEbB.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.acrrxRvqEbB.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.acrrxRvqEbB.Location = new Point(0x7c, 20);
            this.acrrxRvqEbB.Name = "label2";
            this.acrrxRvqEbB.Size = new Size(0x27, 0x15);
            this.acrrxRvqEbB.TabIndex = 0x11;
            this.acrrxRvqEbB.Text = "تاریخ:";
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox3.Controls.Add(this.AqSrxsvVnYq);
            this.groupBox3.Controls.Add(this.rdb_NV);
            this.groupBox3.Controls.Add(this.rdb_V);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(170, 0x42);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x13c, 0x2e);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.AqSrxsvVnYq.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.AqSrxsvVnYq.AutoSize = true;
            this.AqSrxsvVnYq.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.AqSrxsvVnYq.ForeColor = Color.Black;
            this.AqSrxsvVnYq.Location = new Point(0x2d, 14);
            this.AqSrxsvVnYq.Name = "rdb_Allv";
            this.AqSrxsvVnYq.Size = new Size(0x2e, 0x19);
            this.AqSrxsvVnYq.TabIndex = 13;
            this.AqSrxsvVnYq.Text = "همه";
            this.AqSrxsvVnYq.UseVisualStyleBackColor = true;
            this.AqSrxsvVnYq.CheckedChanged += new EventHandler(this.AqSrxsvVnYq_CheckedChanged);
            this.rdb_NV.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_NV.AutoSize = true;
            this.rdb_NV.Checked = true;
            this.rdb_NV.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_NV.ForeColor = Color.Black;
            this.rdb_NV.Location = new Point(0x74, 14);
            this.rdb_NV.Name = "rdb_NV";
            this.rdb_NV.Size = new Size(0x54, 0x19);
            this.rdb_NV.TabIndex = 12;
            this.rdb_NV.TabStop = true;
            this.rdb_NV.Text = "وصول نشده";
            this.rdb_NV.UseVisualStyleBackColor = true;
            this.rdb_NV.CheckedChanged += new EventHandler(this.rdb_NV_CheckedChanged);
            this.rdb_V.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_V.AutoSize = true;
            this.rdb_V.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_V.ForeColor = Color.Black;
            this.rdb_V.Location = new Point(0xe1, 14);
            this.rdb_V.Name = "rdb_V";
            this.rdb_V.Size = new Size(0x53, 0x19);
            this.rdb_V.TabIndex = 11;
            this.rdb_V.Text = " وصول شده";
            this.rdb_V.UseVisualStyleBackColor = true;
            this.rdb_V.CheckedChanged += new EventHandler(this.rdb_V_CheckedChanged);
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.groupBox2.BackColor = Color.Transparent;
            this.groupBox2.Controls.Add(this.rdb_Alldp);
            this.groupBox2.Controls.Add(this.rdb_P);
            this.groupBox2.Controls.Add(this.rdb_D);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(0xab, 20);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x13b, 0x2e);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.rdb_Alldp.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_Alldp.AutoSize = true;
            this.rdb_Alldp.Checked = true;
            this.rdb_Alldp.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_Alldp.ForeColor = Color.Black;
            this.rdb_Alldp.Location = new Point(0x2c, 14);
            this.rdb_Alldp.Name = "rdb_Alldp";
            this.rdb_Alldp.Size = new Size(0x2e, 0x19);
            this.rdb_Alldp.TabIndex = 9;
            this.rdb_Alldp.TabStop = true;
            this.rdb_Alldp.Text = "همه";
            this.rdb_Alldp.UseVisualStyleBackColor = true;
            this.rdb_Alldp.CheckedChanged += new EventHandler(this.rdb_Alldp_CheckedChanged);
            this.rdb_P.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_P.AutoSize = true;
            this.rdb_P.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_P.ForeColor = Color.Black;
            this.rdb_P.Location = new Point(0x85, 14);
            this.rdb_P.Name = "rdb_P";
            this.rdb_P.Size = new Size(0x42, 0x19);
            this.rdb_P.TabIndex = 8;
            this.rdb_P.TabStop = true;
            this.rdb_P.Text = "پرداختی";
            this.rdb_P.UseVisualStyleBackColor = true;
            this.rdb_P.CheckedChanged += new EventHandler(this.rdb_P_CheckedChanged);
            this.rdb_D.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.rdb_D.AutoSize = true;
            this.rdb_D.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_D.ForeColor = Color.Black;
            this.rdb_D.Location = new Point(0xf4, 14);
            this.rdb_D.Name = "rdb_D";
            this.rdb_D.Size = new Size(0x40, 0x19);
            this.rdb_D.TabIndex = 7;
            this.rdb_D.TabStop = true;
            this.rdb_D.Text = "دریافتی";
            this.rdb_D.UseVisualStyleBackColor = true;
            this.rdb_D.CheckedChanged += new EventHandler(this.rdb_D_CheckedChanged);
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(20, 0x3b);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x52, 0x18);
            this.lbl_Number.TabIndex = 12;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Count.Location = new Point(110, 60);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 11;
            this.lbl_Count.Text = "تعداد:";
            this.txt_Amount.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Amount.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Amount.Location = new Point(0x24b, 0x66);
            this.txt_Amount.Name = "txt_Amount";
            this.txt_Amount.Size = new Size(0x70, 0x1d);
            this.txt_Amount.TabIndex = 3;
            this.txt_Amount.TextChanged += new EventHandler(this.txt_Amount_TextChanged);
            this.txt_Amount.Enter += new EventHandler(this.txt_Amount_Enter);
            this.txt_Amount.KeyPress += new KeyPressEventHandler(this.txt_Amount_KeyPress);
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x24b, 0x42);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0x71, 0x1d);
            this.txt_CtmName.TabIndex = 2;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.txt_CheckN.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CheckN.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CheckN.Location = new Point(0x24b, 30);
            this.txt_CheckN.Name = "txt_CheckN";
            this.txt_CheckN.Size = new Size(0x71, 0x1d);
            this.txt_CheckN.TabIndex = 1;
            this.txt_CheckN.TextChanged += new EventHandler(this.txt_CheckN_TextChanged);
            this.txt_CheckN.Enter += new EventHandler(this.txt_CheckN_Enter);
            this.lbl_MobSerial.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_MobSerial.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_MobSerial.Location = new Point(0x2bf, 0x69);
            this.lbl_MobSerial.Name = "lbl_MobSerial";
            this.lbl_MobSerial.Size = new Size(0x21, 0x15);
            this.lbl_MobSerial.TabIndex = 2;
            this.lbl_MobSerial.Text = "مبلغ:";
            this.lbl_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_CtmName.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_CtmName.Location = new Point(0x2c0, 0x45);
            this.lbl_CtmName.Name = "lbl_CtmName";
            this.lbl_CtmName.Size = new Size(0x42, 0x15);
            this.lbl_CtmName.TabIndex = 1;
            this.lbl_CtmName.Text = "نام مشتری:";
            this.lbl_OrderID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_OrderID.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_OrderID.Location = new Point(0x2c0, 0x22);
            this.lbl_OrderID.Name = "lbl_OrderID";
            this.lbl_OrderID.Size = new Size(0x41, 0x15);
            this.lbl_OrderID.TabIndex = 0;
            this.lbl_OrderID.Text = "شماره چک:";
            this.btn_Delete.Enabled = false;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x13c, 580);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 0x11;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_vosool.Anchor = AnchorStyles.Bottom;
            this.btn_vosool.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_vosool.Location = new Point(0x1b6, 0x1fb);
            this.btn_vosool.Name = "btn_vosool";
            this.btn_vosool.Size = new Size(0x4b, 0x1f);
            this.btn_vosool.TabIndex = 15;
            this.btn_vosool.Text = "وصول";
            this.btn_vosool.Click += new EventHandler(this.btn_vosool_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Bottom;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x114, 0x1fb);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 0x12;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Edit.Anchor = AnchorStyles.Bottom;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x165, 0x1fb);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1f);
            this.btn_Edit.TabIndex = 0x10;
            this.btn_Edit.Text = "ویرایش";
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 40;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmIDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_FullName";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmFullNameDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.ctmFullNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmFullNameDataGridViewTextBoxColumn.Name = "ctmFullNameDataGridViewTextBoxColumn";
            this.ctmFullNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmFullNameDataGridViewTextBoxColumn.Width = 170;
            this.checkNumberDataGridViewTextBoxColumn.DataPropertyName = "Check_Number";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.checkNumberDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.checkNumberDataGridViewTextBoxColumn.HeaderText = "شماره چک";
            this.checkNumberDataGridViewTextBoxColumn.Name = "checkNumberDataGridViewTextBoxColumn";
            this.checkNumberDataGridViewTextBoxColumn.ReadOnly = true;
            this.date2DataGridViewTextBoxColumn.DataPropertyName = "Date_2";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date2DataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.date2DataGridViewTextBoxColumn.HeaderText = "تاریخ چک";
            this.date2DataGridViewTextBoxColumn.Name = "date2DataGridViewTextBoxColumn";
            this.date2DataGridViewTextBoxColumn.ReadOnly = true;
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.amountDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.amountDataGridViewTextBoxColumn.HeaderText = "مبلغ";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            this.amountDataGridViewTextBoxColumn.ReadOnly = true;
            this.forBDataGridViewTextBoxColumn.DataPropertyName = "ForB";
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.forBDataGridViewTextBoxColumn.DefaultCellStyle = style9;
            this.forBDataGridViewTextBoxColumn.HeaderText = "بابت";
            this.forBDataGridViewTextBoxColumn.Name = "forBDataGridViewTextBoxColumn";
            this.forBDataGridViewTextBoxColumn.ReadOnly = true;
            this.accountNumberDataGridViewTextBoxColumn.DataPropertyName = "Account_Number";
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.accountNumberDataGridViewTextBoxColumn.DefaultCellStyle = style10;
            this.accountNumberDataGridViewTextBoxColumn.HeaderText = "شماره حساب";
            this.accountNumberDataGridViewTextBoxColumn.Name = "accountNumberDataGridViewTextBoxColumn";
            this.accountNumberDataGridViewTextBoxColumn.ReadOnly = true;
            this.accountNumberDataGridViewTextBoxColumn.Width = 110;
            this.bankDataGridViewTextBoxColumn.DataPropertyName = "Bank";
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.bankDataGridViewTextBoxColumn.DefaultCellStyle = style11;
            this.bankDataGridViewTextBoxColumn.HeaderText = "بانک";
            this.bankDataGridViewTextBoxColumn.Name = "bankDataGridViewTextBoxColumn";
            this.bankDataGridViewTextBoxColumn.ReadOnly = true;
            this.recipientDataGridViewTextBoxColumn.DataPropertyName = "Recipient";
            style12.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.recipientDataGridViewTextBoxColumn.DefaultCellStyle = style12;
            this.recipientDataGridViewTextBoxColumn.HeaderText = "در وجه";
            this.recipientDataGridViewTextBoxColumn.Name = "recipientDataGridViewTextBoxColumn";
            this.recipientDataGridViewTextBoxColumn.ReadOnly = true;
            this.date1DataGridViewTextBoxColumn.DataPropertyName = "Date_1";
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.date1DataGridViewTextBoxColumn.DefaultCellStyle = style13;
            this.date1DataGridViewTextBoxColumn.HeaderText = "تاریخ ثبت";
            this.date1DataGridViewTextBoxColumn.Name = "date1DataGridViewTextBoxColumn";
            this.date1DataGridViewTextBoxColumn.ReadOnly = true;
            this.time1DataGridViewTextBoxColumn.DataPropertyName = "Time_1";
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.time1DataGridViewTextBoxColumn.DefaultCellStyle = style14;
            this.time1DataGridViewTextBoxColumn.HeaderText = "ساعت";
            this.time1DataGridViewTextBoxColumn.Name = "time1DataGridViewTextBoxColumn";
            this.time1DataGridViewTextBoxColumn.ReadOnly = true;
            this.receiptDataGridViewCheckBoxColumn.DataPropertyName = "Receipt";
            style15.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style15.NullValue = false;
            this.receiptDataGridViewCheckBoxColumn.DefaultCellStyle = style15;
            this.receiptDataGridViewCheckBoxColumn.HeaderText = "وصول";
            this.receiptDataGridViewCheckBoxColumn.Name = "receiptDataGridViewCheckBoxColumn";
            this.receiptDataGridViewCheckBoxColumn.ReadOnly = true;
            this.receiptDateDataGridViewTextBoxColumn.DataPropertyName = "Receipt_Date";
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.receiptDateDataGridViewTextBoxColumn.DefaultCellStyle = style16;
            this.receiptDateDataGridViewTextBoxColumn.HeaderText = "تاریخ وصول";
            this.receiptDateDataGridViewTextBoxColumn.Name = "receiptDateDataGridViewTextBoxColumn";
            this.receiptDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.typeDataGridViewTextBoxColumn.DataPropertyName = "Type";
            style17.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.typeDataGridViewTextBoxColumn.DefaultCellStyle = style17;
            this.typeDataGridViewTextBoxColumn.HeaderText = "نوع چک";
            this.typeDataGridViewTextBoxColumn.Name = "typeDataGridViewTextBoxColumn";
            this.typeDataGridViewTextBoxColumn.ReadOnly = true;
            this.bindingSource_0.DataMember = "Check1";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.gclass5_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x314, 0x220);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.btn_vosool);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.grp_Orders);
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchCheck";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی چک";
            base.Load += new EventHandler(this.Frm_SearchCheck_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchCheck_KeyDown);
            this.grp_Orders.ResumeLayout(false);
            this.grp_Orders.PerformLayout();
            ((ISupportInitialize) this.dgv_Check).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Delete.EndInit();
            this.btn_vosool.EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_Edit.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void rdb_Alldp_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_Alldp.Checked && this.AqSrxsvVnYq.Checked)
            {
                this.gclass5_0.Fill(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_Alldp.Checked && this.rdb_V.Checked)
            {
                this.gclass5_0.FillByvt(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_Alldp.Checked && this.rdb_NV.Checked)
            {
                this.gclass5_0.FillByvnc(this.databaseDataSet_0.Check1);
            }
            try
            {
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void rdb_D_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_D.Checked && this.AqSrxsvVnYq.Checked)
            {
                this.gclass5_0.FillBydc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_D.Checked && this.rdb_V.Checked)
            {
                this.gclass5_0.FillBydvc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_D.Checked && this.rdb_NV.Checked)
            {
                this.gclass5_0.FillBydvnc(this.databaseDataSet_0.Check1);
            }
            try
            {
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void rdb_NV_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_NV.Checked && this.rdb_Alldp.Checked)
            {
                this.gclass5_0.FillByvnc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_NV.Checked && this.rdb_D.Checked)
            {
                this.gclass5_0.FillBydvnc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_NV.Checked && this.rdb_P.Checked)
            {
                this.gclass5_0.FillBypnvc(this.databaseDataSet_0.Check1);
            }
            try
            {
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void rdb_P_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_P.Checked && this.AqSrxsvVnYq.Checked)
            {
                this.gclass5_0.FillBypc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_P.Checked && this.rdb_V.Checked)
            {
                this.gclass5_0.FillBypvc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_P.Checked && this.rdb_NV.Checked)
            {
                this.gclass5_0.FillBypnvc(this.databaseDataSet_0.Check1);
            }
            try
            {
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void rdb_V_CheckedChanged(object sender, EventArgs e)
        {
            if (this.rdb_V.Checked & this.rdb_Alldp.Checked)
            {
                this.gclass5_0.FillByvt(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_V.Checked & this.rdb_D.Checked)
            {
                this.gclass5_0.FillBydvc(this.databaseDataSet_0.Check1);
            }
            else if (this.rdb_V.Checked & this.rdb_P.Checked)
            {
                this.gclass5_0.FillBypvc(this.databaseDataSet_0.Check1);
            }
            try
            {
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
            }
        }

        private void txt_Amount_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_CtmName.Text = "";
            this.txt_CheckN.Text = "";
        }

        private void txt_Amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Amount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Convert(Amount, 'System.String') LIKE '%{0}%'", this.txt_Amount.Text);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_CheckN_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_CtmName.Text = "";
            this.txt_Amount.Text = "";
        }

        private void txt_CheckN_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Convert(Check_Number, 'System.String') LIKE '%{0}%'", this.txt_CheckN.Text);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_CtmName_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_CheckN.Text = "";
            this.txt_Amount.Text = "";
        }

        private void txt_CtmName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format(" Ctm_FullName LIKE '%{0}%'", this.txt_CtmName.Text);
                this.lbl_Number.Text = Convert.ToString(this.dgv_Check.RowCount);
                this.dgv_Check.Sort(this.dgv_Check.Columns[4], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

