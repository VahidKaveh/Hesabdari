namespace Mobile_Accounting
{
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
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_SearchComFaktor : Form
    {
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private RadButton btn_Enseraf;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ctmIDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmPhoneDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private CheckBox del_teladd;
        private CheckBox delete_arm;
        private CheckBox delete_name;
        private CheckBox delete_shoar;
        private double double_0;
        private DataGridViewTextBoxColumn fPriceDataGridViewTextBoxColumn;
        private GClass6 gclass6_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private Label label1;
        private Label label5;
        private Label lbl_Count;
        private Label lbl_Number;
        private BindingSource LytrXlaqecJ;
        private DataGridViewCheckBoxColumn paymentDataGridViewCheckBoxColumn;
        private DataGridViewTextBoxColumn paymentDateDataGridViewTextBoxColumn;
        private RadButton radButton1;
        private RadioButton rdb_A4;
        private RadioButton rdb_A5;
        private DataGridViewTextBoxColumn salesDateDataGridViewTextBoxColumn;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private string string_0;
        private string string_1;
        private string string_2;
        private TextBox txt_CtmName;
        private TextBox txt_FaktorID;
        private DataGridView yPurXarqAgJ;

        public Frm_SearchComFaktor()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_SearchComFaktor_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.yPurXarqAgJ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.yPurXarqAgJ.Focus();
            }
            else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                try
                {
                    string str = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
                    this.class2_0.method_1("DELETE FROM FaktorTabel where IDFaktor=" + str + " ");
                    this.class2_0.method_1("DELETE FROM IDFaktor where ID=" + str + " ");
                    this.yPurXarqAgJ.Rows.Remove(this.yPurXarqAgJ.CurrentRow);
                    MessageBox.Show("حذف فاکتور با موفقیت انجام شد");
                    try
                    {
                        if (this.txt_CtmName.Text != "")
                        {
                            this.LytrXlaqecJ.Filter = string.Format("Ctm_Name LIKE '%{0}%'", this.txt_CtmName.Text);
                        }
                        else
                        {
                            this.LytrXlaqecJ.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}%'", this.txt_FaktorID.Text);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    }
                    this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.yPurXarqAgJ.RowCount);
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.yPurXarqAgJ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.yPurXarqAgJ.Focus();
            }
            else
            {
                string str = "";
                string str2 = "";
                string str3 = "";
                string str4 = "";
                index = this.yPurXarqAgJ.SelectedRows[0].Index;
                try
                {
                    this.string_2 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    str = this.class2_0.method_5("select Shop_Name from Shop where ID = 1");
                    str2 = this.class2_0.method_5("select Shop_Phone from Shop where ID = 1");
                    str3 = this.class2_0.method_5("select Shop_Address from Shop where ID = 1");
                    str4 = this.class2_0.method_5("select Shoar from Shop where ID = 1");
                    if (this.del_teladd.Checked)
                    {
                        str2 = "";
                        str3 = "";
                    }
                    if (this.delete_name.Checked)
                    {
                        str = "";
                    }
                    if (this.delete_shoar.Checked)
                    {
                        str4 = "";
                    }
                    if (this.delete_arm.Checked)
                    {
                        this.string_2 = "0";
                    }
                    string str5 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[1].Value);
                    string str6 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
                    string str7 = this.class2_0.method_5("SELECT FPrice FROM IDFaktor where id= N'" + str6 + "'");
                    string str8 = this.class2_0.method_5("SELECT Text1 FROM IDFaktor where id= N'" + str6 + "'");
                    if (str8 == "")
                    {
                        str8 = "0";
                    }
                    double num2 = System.Convert.ToDouble(str7) - System.Convert.ToDouble(str8);
                    string str9 = this.c15d(num2.ToString()) + " ریال";
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from Shop where ID = 1",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    SqlCommand command2 = new SqlCommand {
                        CommandText = "select * from Customers where ID Like '" + str5 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    SqlCommand command3 = new SqlCommand {
                        CommandText = "select * from FaktorTabel where IDFaktor Like '" + str6 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                    DataTable table3 = new DataTable();
                    connection.Open();
                    adapter3.Fill(table3);
                    connection.Close();
                    SqlCommand command4 = new SqlCommand {
                        CommandText = "select * from IDFaktor where ID Like '" + str6 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                    DataTable table4 = new DataTable();
                    connection.Open();
                    adapter4.Fill(table4);
                    connection.Close();
                    SqlCommand command5 = new SqlCommand {
                        CommandText = "select * from Sowtitasviri where ID = '" + this.string_2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter5 = new SqlDataAdapter(command5);
                    DataTable table5 = new DataTable();
                    connection.Open();
                    adapter5.Fill(table5);
                    connection.Close();
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Customers.Clear();
                    this.databaseDataSet_0.IDFaktor.Clear();
                    this.databaseDataSet_0.FaktorTabel.Clear();
                    this.databaseDataSet_0.Sowtitasviri.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Customers);
                    adapter3.Fill(this.databaseDataSet_0.FaktorTabel);
                    adapter4.Fill(this.databaseDataSet_0.IDFaktor);
                    adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                    if (this.rdb_A4.Checked)
                    {
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\ReportA4a.mrt");
                        (this.stiReport_0.GetComponentByName("Text35") as StiText).Text = str9;
                        (this.stiReport_0.GetComponentByName("Text8") as StiText).Text = str4;
                        (this.stiReport_0.GetComponentByName("Text28") as StiText).Text = str;
                        (this.stiReport_0.GetComponentByName("Text3") as StiText).Text = str;
                        (this.stiReport_0.GetComponentByName("Text5") as StiText).Text = str2;
                        (this.stiReport_0.GetComponentByName("Text7") as StiText).Text = str3;
                        this.stiReport_0.RegData(this.databaseDataSet_0.IDFaktor);
                        this.stiReport_0.Show();
                    }
                    if (this.rdb_A5.Checked)
                    {
                        this.stiReport_1.Dispose();
                        this.stiReport_1.Load(Application.StartupPath + @"\ReportA5a.mrt");
                        (this.stiReport_1.GetComponentByName("Text35") as StiText).Text = str9;
                        (this.stiReport_1.GetComponentByName("Text8") as StiText).Text = str4;
                        (this.stiReport_1.GetComponentByName("Text28") as StiText).Text = str;
                        (this.stiReport_1.GetComponentByName("Text3") as StiText).Text = str;
                        (this.stiReport_1.GetComponentByName("Text5") as StiText).Text = str2;
                        (this.stiReport_1.GetComponentByName("Text7") as StiText).Text = str3;
                        this.stiReport_1.RegData(this.databaseDataSet_0.IDFaktor);
                        this.stiReport_1.Show();
                    }
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.yPurXarqAgJ.RowCount);
                    try
                    {
                        this.yPurXarqAgJ.Rows[index].Cells[0].Selected = true;
                    }
                    catch
                    {
                    }
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        public string c15d(string s)
        {
            string str = "";
            if (s.Length == 0)
            {
                return "نامشخص";
            }
            if (s.Length == 1)
            {
                s = "00000000000000" + s;
            }
            if (s.Length == 2)
            {
                s = "0000000000000" + s;
            }
            if (s.Length == 3)
            {
                s = "000000000000" + s;
            }
            if (s.Length == 4)
            {
                s = "00000000000" + s;
            }
            if (s.Length == 5)
            {
                s = "0000000000" + s;
            }
            if (s.Length == 6)
            {
                s = "000000000" + s;
            }
            if (s.Length == 7)
            {
                s = "00000000" + s;
            }
            if (s.Length == 8)
            {
                s = "0000000" + s;
            }
            if (s.Length == 9)
            {
                s = "000000" + s;
            }
            if (s.Length == 10)
            {
                s = "00000" + s;
            }
            if (s.Length == 11)
            {
                s = "0000" + s;
            }
            if (s.Length == 12)
            {
                s = "000" + s;
            }
            if (s.Length == 13)
            {
                s = "00" + s;
            }
            if (s.Length == 14)
            {
                s = "0" + s;
            }
            if (s == "000000000000000")
            {
                return "صفر";
            }
            if (s.Substring(0, 3) != "000")
            {
                str = str + this.c3d(s.Substring(0, 3)) + " هزار";
                if ((s.Substring(3, 12) != "000000000000") && (s.Substring(3, 3) != "000"))
                {
                    str = str + " و ";
                }
            }
            if (s.Substring(3, 3) != "000")
            {
                str = str + this.c3d(s.Substring(3, 3)) + " ميليارد";
                if (s.Substring(6, 9) != "000000000")
                {
                    str = str + " و ";
                }
            }
            else if (s.Substring(0, 3) != "000")
            {
                str = str + " ميليارد و";
            }
            if (s.Substring(6, 3) != "000")
            {
                str = str + this.c3d(s.Substring(6, 3)) + " ميليون";
                if (s.Substring(9, 6) != "000000")
                {
                    str = str + " و ";
                }
            }
            if (s.Substring(9, 3) != "000")
            {
                str = str + this.c3d(s.Substring(9, 3)) + " هزار";
                if (s.Substring(12, 3) != "000")
                {
                    str = str + " و ";
                }
            }
            if (s.Substring(12, 3) != "000")
            {
                str = str + this.c3d(s.Substring(12, 3));
            }
            return str;
        }

        public string c3d(string s)
        {
            if (s.Length == 0)
            {
                return "";
            }
            if (s.Length == 1)
            {
                s = "00" + s;
            }
            if (s.Length == 2)
            {
                s = "0" + s;
            }
            if (s == "000")
            {
                return "";
            }
            string str2 = "";
            if ((s.Substring(1, 2) != "00") && (s.Substring(0, 1) != "0"))
            {
                str2 = " و ";
            }
            return (this.f1(s.Substring(0, 1)) + str2 + this.f2(s.Substring(1, 2)));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        public string f1(string s)
        {
            switch (s)
            {
                case "0":
                    return "";

                case "1":
                    return "يكصد";

                case "2":
                    return "دويست";

                case "3":
                    return "سيصد";

                case "4":
                    return "چهارصد";

                case "5":
                    return "پانصد";

                case "6":
                    return "ششصد";

                case "7":
                    return "هفتصد";

                case "8":
                    return "هشتصد";

                case "9":
                    return "نهصد";
            }
            return "";
        }

        public string f2(string s)
        {
            if (s.Length == 0)
            {
                return "";
            }
            if (s.Length == 1)
            {
                s = "0" + s;
            }
            switch (s)
            {
                case "00":
                    return "";

                case "01":
                    return "يك";

                case "02":
                    return "دو";

                case "03":
                    return "سه";

                case "04":
                    return "چهار";

                case "05":
                    return "پنج";

                case "06":
                    return "شش";

                case "07":
                    return "هفت";

                case "08":
                    return "هشت";

                case "09":
                    return "نه";

                case "10":
                    return "ده";

                case "11":
                    return "يازده";

                case "12":
                    return "دوازده";

                case "13":
                    return "سيزده";

                case "14":
                    return "چهارده";

                case "15":
                    return "پانزده";

                case "16":
                    return "شانزده";

                case "17":
                    return "هفده";

                case "18":
                    return "هجده";

                case "19":
                    return "نوزده";

                case "20":
                    return "بيست";

                case "21":
                    return "بيست و يك";

                case "22":
                    return "بيست و دو";

                case "23":
                    return "بيست و سه";

                case "24":
                    return "بيست و چهار";

                case "25":
                    return "بيست و پنج";

                case "26":
                    return "بيست و شش";

                case "27":
                    return "بيست و هفت";

                case "28":
                    return "بيست و هشت";

                case "29":
                    return "بيست و نه";

                case "30":
                    return "سي";

                case "31":
                    return "سي و يك";

                case "32":
                    return "سي و دو";

                case "33":
                    return "سي و سه";

                case "34":
                    return "سي و چهار";

                case "35":
                    return "سي و پنج";

                case "36":
                    return "سي و شش";

                case "37":
                    return "سي و هفت";

                case "38":
                    return "سي و هشت";

                case "39":
                    return "سي و نه";

                case "40":
                    return "چهل";

                case "41":
                    return "چهل و يك";

                case "42":
                    return "چهل و دو";

                case "43":
                    return "چهل و سه";

                case "44":
                    return "چهل و چهار";

                case "45":
                    return "چهل و پنج";

                case "46":
                    return "چهل و شش";

                case "47":
                    return "چهل و هفت";

                case "48":
                    return "چهل و هشت";

                case "49":
                    return "چهل و نه";

                case "50":
                    return "پنجاه";

                case "51":
                    return "پنجاه و يك";

                case "52":
                    return "پنجاه و دو";

                case "53":
                    return "پنجاه و سه";

                case "54":
                    return "پنجاه و چهار";

                case "55":
                    return "پنجاه و پنج";

                case "56":
                    return "پنجاه و شش";

                case "57":
                    return "پنجاه و هفت";

                case "58":
                    return "پنجاه و هشت";

                case "59":
                    return "پنجاه و نه";

                case "60":
                    return "شصت";

                case "61":
                    return "شصت و يك";

                case "62":
                    return "شصت و دو";

                case "63":
                    return "شصت و سه";

                case "64":
                    return "شصت و چهار";

                case "65":
                    return "شصت و پنج";

                case "66":
                    return "شصت و شش";

                case "67":
                    return "شصت و هفت";

                case "68":
                    return "شصت و هشت";

                case "69":
                    return "شصت و نه";

                case "70":
                    return "هفتاد";

                case "71":
                    return "هفتاد و يك";

                case "72":
                    return "هفتاد و دو";

                case "73":
                    return "هفتاد و سه";

                case "74":
                    return "هفتاد و چهار";

                case "75":
                    return "هفتاد و پنج";

                case "76":
                    return "هفتاد و شش";

                case "77":
                    return "هفتاد و هفت";

                case "78":
                    return "هفتاد و هشت";

                case "79":
                    return "هفتاد و نه";

                case "80":
                    return "هشتاد";

                case "81":
                    return "هشتاد و يك";

                case "82":
                    return "هشتاد و دو";

                case "83":
                    return "هشتاد و سه";

                case "84":
                    return "هشتاد و چهار";

                case "85":
                    return "هشتاد و پنج";

                case "86":
                    return "هشتاد و شش";

                case "87":
                    return "هشتاد و هفت";

                case "88":
                    return "هشتاد و هشت";

                case "89":
                    return "هشتاد و نه";

                case "90":
                    return "نود";

                case "91":
                    return "نود و يك";

                case "92":
                    return "نود و دو";

                case "93":
                    return "نود و سه";

                case "94":
                    return "نود و چهار";

                case "95":
                    return "نود و پنج";

                case "96":
                    return "نود و شش";

                case "97":
                    return "نود و هفت";

                case "98":
                    return "نود و هشت";

                case "99":
                    return "نود و نه";
            }
            return "";
        }

        private void Frm_SearchComFaktor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_SearchComFaktor_Load(object sender, EventArgs e)
        {
            try
            {
                this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.yPurXarqAgJ.RowCount);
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
                this.string_0 = str3;
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void Frm_SearchComFaktor_MouseWheel(object sender, MouseEventArgs e)
        {
            this.yPurXarqAgJ.Focus();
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SearchComFaktor));
            this.groupBox1 = new GroupBox();
            this.label1 = new Label();
            this.txt_CtmName = new TextBox();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.yPurXarqAgJ = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmIDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.ctmPhoneDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.fPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.salesDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.paymentDataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.paymentDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.LytrXlaqecJ = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.label5 = new Label();
            this.txt_FaktorID = new TextBox();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox2 = new GroupBox();
            this.rdb_A5 = new RadioButton();
            this.rdb_A4 = new RadioButton();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.stiReport_0 = new StiReport();
            this.stiReport_1 = new StiReport();
            this.gclass6_0 = new GClass6();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.radButton1 = new RadButton();
            this.delete_arm = new CheckBox();
            this.delete_shoar = new CheckBox();
            this.delete_name = new CheckBox();
            this.del_teladd = new CheckBox();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.yPurXarqAgJ).BeginInit();
            ((ISupportInitialize) this.LytrXlaqecJ).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.radButton1.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_CtmName);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.yPurXarqAgJ);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_FaktorID);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(6, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x2df, 470);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مشخصات فاکتور";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Location = new Point(410, 0x1d);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x42, 0x15);
            this.label1.TabIndex = 13;
            this.label1.Text = "نام مشتری:";
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0x115, 0x19);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0x81, 0x1d);
            this.txt_CtmName.TabIndex = 2;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x6f, 0x1b);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x60, 0x11);
            this.lbl_Number.TabIndex = 11;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0xd5, 0x1c);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 10;
            this.lbl_Count.Text = "تعداد:";
            this.yPurXarqAgJ.AllowUserToAddRows = false;
            this.yPurXarqAgJ.AllowUserToDeleteRows = false;
            this.yPurXarqAgJ.AllowUserToResizeColumns = false;
            this.yPurXarqAgJ.AllowUserToResizeRows = false;
            this.yPurXarqAgJ.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.yPurXarqAgJ.AutoGenerateColumns = false;
            this.yPurXarqAgJ.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.yPurXarqAgJ.ColumnHeadersDefaultCellStyle = style;
            this.yPurXarqAgJ.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.yPurXarqAgJ.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.ctmIDDataGridViewTextBoxColumn, this.ctmNameDataGridViewTextBoxColumn, this.ctmPhoneDataGridViewTextBoxColumn, this.fPriceDataGridViewTextBoxColumn, this.salesDateDataGridViewTextBoxColumn, this.paymentDataGridViewCheckBoxColumn, this.paymentDateDataGridViewTextBoxColumn });
            this.yPurXarqAgJ.Cursor = Cursors.Default;
            this.yPurXarqAgJ.DataSource = this.LytrXlaqecJ;
            this.yPurXarqAgJ.EnableHeadersVisualStyles = false;
            this.yPurXarqAgJ.Location = new Point(7, 0x3a);
            this.yPurXarqAgJ.MultiSelect = false;
            this.yPurXarqAgJ.Name = "dgv_Faktor";
            this.yPurXarqAgJ.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.yPurXarqAgJ.RowsDefaultCellStyle = style2;
            this.yPurXarqAgJ.RowTemplate.Height = 0x20;
            this.yPurXarqAgJ.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.yPurXarqAgJ.Size = new Size(0x2d2, 0x195);
            this.yPurXarqAgJ.TabIndex = 3;
            this.yPurXarqAgJ.CellClick += new DataGridViewCellEventHandler(this.yPurXarqAgJ_CellClick);
            this.yPurXarqAgJ.CellContentClick += new DataGridViewCellEventHandler(this.yPurXarqAgJ_CellContentClick);
            this.yPurXarqAgJ.CellDoubleClick += new DataGridViewCellEventHandler(this.yPurXarqAgJ_CellDoubleClick);
            this.yPurXarqAgJ.CellEnter += new DataGridViewCellEventHandler(this.yPurXarqAgJ_CellEnter);
            this.yPurXarqAgJ.CellFormatting += new DataGridViewCellFormattingEventHandler(this.yPurXarqAgJ_CellFormatting);
            this.yPurXarqAgJ.Enter += new EventHandler(this.yPurXarqAgJ_Enter);
            this.yPurXarqAgJ.MouseEnter += new EventHandler(this.yPurXarqAgJ_MouseEnter);
            this.yPurXarqAgJ.MouseUp += new MouseEventHandler(this.yPurXarqAgJ_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style3;
            this.iDDataGridViewTextBoxColumn.HeaderText = "شماره فاکتور";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.DataPropertyName = "Ctm_ID";
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmIDDataGridViewTextBoxColumn.DefaultCellStyle = style4;
            this.ctmIDDataGridViewTextBoxColumn.HeaderText = "کد مشتری";
            this.ctmIDDataGridViewTextBoxColumn.Name = "ctmIDDataGridViewTextBoxColumn";
            this.ctmIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmIDDataGridViewTextBoxColumn.Width = 90;
            this.ctmNameDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Name";
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmNameDataGridViewTextBoxColumn.DefaultCellStyle = style5;
            this.ctmNameDataGridViewTextBoxColumn.HeaderText = "نام مشتری";
            this.ctmNameDataGridViewTextBoxColumn.Name = "ctmNameDataGridViewTextBoxColumn";
            this.ctmNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmNameDataGridViewTextBoxColumn.Width = 150;
            this.ctmPhoneDataGridViewTextBoxColumn.DataPropertyName = "Ctm_Phone";
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ctmPhoneDataGridViewTextBoxColumn.DefaultCellStyle = style6;
            this.ctmPhoneDataGridViewTextBoxColumn.HeaderText = "تلفن";
            this.ctmPhoneDataGridViewTextBoxColumn.Name = "ctmPhoneDataGridViewTextBoxColumn";
            this.ctmPhoneDataGridViewTextBoxColumn.ReadOnly = true;
            this.fPriceDataGridViewTextBoxColumn.DataPropertyName = "FPrice";
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.fPriceDataGridViewTextBoxColumn.DefaultCellStyle = style7;
            this.fPriceDataGridViewTextBoxColumn.HeaderText = "مبلغ فاکتور";
            this.fPriceDataGridViewTextBoxColumn.Name = "fPriceDataGridViewTextBoxColumn";
            this.fPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.salesDateDataGridViewTextBoxColumn.DataPropertyName = "Sales_Date";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.salesDateDataGridViewTextBoxColumn.DefaultCellStyle = style8;
            this.salesDateDataGridViewTextBoxColumn.HeaderText = "تاریخ صدور";
            this.salesDateDataGridViewTextBoxColumn.Name = "salesDateDataGridViewTextBoxColumn";
            this.salesDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDataGridViewCheckBoxColumn.DataPropertyName = "Payment";
            style9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style9.NullValue = false;
            this.paymentDataGridViewCheckBoxColumn.DefaultCellStyle = style9;
            this.paymentDataGridViewCheckBoxColumn.HeaderText = "وضعیت پرداخت";
            this.paymentDataGridViewCheckBoxColumn.Name = "paymentDataGridViewCheckBoxColumn";
            this.paymentDataGridViewCheckBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.DataPropertyName = "Payment_Date";
            style10.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.paymentDateDataGridViewTextBoxColumn.DefaultCellStyle = style10;
            this.paymentDateDataGridViewTextBoxColumn.HeaderText = "تاریخ پرداخت";
            this.paymentDateDataGridViewTextBoxColumn.Name = "paymentDateDataGridViewTextBoxColumn";
            this.paymentDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.paymentDateDataGridViewTextBoxColumn.Width = 0x69;
            this.LytrXlaqecJ.DataMember = "IDFaktor";
            this.LytrXlaqecJ.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Location = new Point(0x250, 0x1d);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x4a, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "شماره فاکتور:";
            this.txt_FaktorID.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_FaktorID.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_FaktorID.Location = new Point(0x1e5, 0x19);
            this.txt_FaktorID.Name = "txt_FaktorID";
            this.txt_FaktorID.Size = new Size(0x67, 0x1d);
            this.txt_FaktorID.TabIndex = 1;
            this.txt_FaktorID.TextAlign = HorizontalAlignment.Center;
            this.txt_FaktorID.TextChanged += new EventHandler(this.txt_FaktorID_TextChanged);
            this.txt_FaktorID.Enter += new EventHandler(this.txt_FaktorID_Enter);
            this.txt_FaktorID.KeyPress += new KeyPressEventHandler(this.txt_FaktorID_KeyPress);
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.delete_arm);
            this.groupBox2.Controls.Add(this.delete_shoar);
            this.groupBox2.Controls.Add(this.rdb_A5);
            this.groupBox2.Controls.Add(this.delete_name);
            this.groupBox2.Controls.Add(this.rdb_A4);
            this.groupBox2.Controls.Add(this.del_teladd);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(0xc0, 0x1e2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x22c, 0x38);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "تنظیمات چاپ";
            this.rdb_A5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Checked = true;
            this.rdb_A5.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x53, 0x17);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(0x45, 0x16);
            this.rdb_A5.TabIndex = 5;
            this.rdb_A5.TabStop = true;
            this.rdb_A5.Text = "صفحه A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.rdb_A4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A4.AutoSize = true;
            this.rdb_A4.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A4.Location = new Point(7, 0x17);
            this.rdb_A4.Name = "rdb_A4";
            this.rdb_A4.Size = new Size(0x45, 0x16);
            this.rdb_A4.TabIndex = 6;
            this.rdb_A4.Text = "صفحه A4";
            this.rdb_A4.UseVisualStyleBackColor = true;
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
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet_4);
            this.stiReport_0.ReportGuid = "f2e70b7628744320a5ccaedacb098d2b";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "1637283709f547b2adbd32f7e6f4a179";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.gclass6_0.ClearBeforeFill = true;
            this.btn_Edit.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(0x83, 0x1f2);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x37, 0x1f);
            this.btn_Edit.TabIndex = 7;
            this.btn_Edit.Text = "مشاهده";
            this.btn_Edit.Click += new EventHandler(this.btn_Edit_Click);
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Enabled = false;
            this.btn_Delete.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(0x5e, 0x237);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x4b, 0x1f);
            this.btn_Delete.TabIndex = 8;
            this.btn_Delete.Text = "حذف";
            this.btn_Delete.Visible = false;
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Enseraf.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(7, 0x1f2);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x38, 0x1f);
            this.btn_Enseraf.TabIndex = 9;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x45, 0x1f2);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x38, 0x1f);
            this.radButton1.TabIndex = 10;
            this.radButton1.Text = "ویرایش";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.delete_arm.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.delete_arm.AutoSize = true;
            this.delete_arm.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.delete_arm.Location = new Point(0xab, 0x18);
            this.delete_arm.Name = "delete_arm";
            this.delete_arm.Size = new Size(0x44, 0x16);
            this.delete_arm.TabIndex = 0x27;
            this.delete_arm.Text = "حذف آرم";
            this.delete_arm.UseVisualStyleBackColor = true;
            this.delete_shoar.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.delete_shoar.AutoSize = true;
            this.delete_shoar.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.delete_shoar.Location = new Point(0xf6, 0x18);
            this.delete_shoar.Name = "delete_shoar";
            this.delete_shoar.Size = new Size(0x4a, 0x16);
            this.delete_shoar.TabIndex = 0x26;
            this.delete_shoar.Text = "حذف شعار";
            this.delete_shoar.UseVisualStyleBackColor = true;
            this.delete_name.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.delete_name.AutoSize = true;
            this.delete_name.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.delete_name.Location = new Point(0x147, 0x18);
            this.delete_name.Name = "delete_name";
            this.delete_name.Size = new Size(0x6a, 0x16);
            this.delete_name.TabIndex = 0x25;
            this.delete_name.Text = "حذف نام فروشگاه";
            this.delete_name.UseVisualStyleBackColor = true;
            this.del_teladd.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.del_teladd.AutoSize = true;
            this.del_teladd.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.del_teladd.Location = new Point(440, 0x18);
            this.del_teladd.Name = "del_teladd";
            this.del_teladd.Size = new Size(0x70, 0x16);
            this.del_teladd.TabIndex = 0x24;
            this.del_teladd.Text = "حذف آدرس و تلفن";
            this.del_teladd.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2f1, 0x21e);
            base.Controls.Add(this.radButton1);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SearchComFaktor";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "جستجوی فاکتور فروش قطعه/کالا";
            base.Load += new EventHandler(this.Frm_SearchComFaktor_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SearchComFaktor_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.yPurXarqAgJ).EndInit();
            ((ISupportInitialize) this.LytrXlaqecJ).EndInit();
            this.databaseDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            this.btn_Enseraf.EndInit();
            this.radButton1.EndInit();
            base.ResumeLayout(false);
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            int index = 0;
            if (this.yPurXarqAgJ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                index = this.yPurXarqAgJ.SelectedRows[0].Index;
                try
                {
                    this.string_1 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
                    this.double_0 = System.Convert.ToDouble(this.yPurXarqAgJ.CurrentRow.Cells[4].Value);
                    string str = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[1].Value);
                    string str2 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[2].Value);
                    Frm_Backfaktor backfaktor2 = new Frm_Backfaktor {
                        datactmid = str.ToString(),
                        datactmname = str2,
                        dataidfak = this.string_1,
                        dataidfaktor = this.string_1.ToString(),
                        datatotalfak = this.double_0
                    };
                    backfaktor2.ShowDialog();
                    this.Cursor = Cursors.WaitCursor;
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                    this.Cursor = Cursors.Arrow;
                }
                catch (Exception exception)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            try
            {
                this.yPurXarqAgJ.Rows[index].Cells[0].Selected = true;
            }
            catch
            {
            }
        }

        private void txt_CtmName_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_FaktorID.Text = "";
        }

        private void txt_CtmName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.LytrXlaqecJ.Filter = string.Format("Ctm_Name LIKE '%{0}%'", this.txt_CtmName.Text);
                this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.yPurXarqAgJ.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_FaktorID_Enter(object sender, EventArgs e)
        {
            this.txt_CtmName.Text = "";
        }

        private void txt_FaktorID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_FaktorID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                this.LytrXlaqecJ.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}%'", this.txt_FaktorID.Text);
                this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.yPurXarqAgJ.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void yPurXarqAgJ_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.string_1 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
            this.double_0 = System.Convert.ToDouble(this.yPurXarqAgJ.CurrentRow.Cells[4].Value);
        }

        private void yPurXarqAgJ_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            this.string_1 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
            this.double_0 = System.Convert.ToDouble(this.yPurXarqAgJ.CurrentRow.Cells[4].Value);
        }

        private void yPurXarqAgJ_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = 0;
            if (this.yPurXarqAgJ.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.yPurXarqAgJ.Focus();
            }
            else
            {
                string str = "";
                string str2 = "";
                string str3 = "";
                string str4 = "";
                index = this.yPurXarqAgJ.SelectedRows[0].Index;
                try
                {
                    this.string_2 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    str = this.class2_0.method_5("select Shop_Name from Shop where ID = 1");
                    str2 = this.class2_0.method_5("select Shop_Phone from Shop where ID = 1");
                    str3 = this.class2_0.method_5("select Shop_Address from Shop where ID = 1");
                    str4 = this.class2_0.method_5("select Shoar from Shop where ID = 1");
                    if (this.del_teladd.Checked)
                    {
                        str2 = "";
                        str3 = "";
                    }
                    if (this.delete_name.Checked)
                    {
                        str = "";
                    }
                    if (this.delete_shoar.Checked)
                    {
                        str4 = "";
                    }
                    if (this.delete_arm.Checked)
                    {
                        this.string_2 = "0";
                    }
                    string str5 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[1].Value);
                    string str6 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
                    string str7 = this.class2_0.method_5("SELECT FPrice FROM IDFaktor where id= N'" + str6 + "'");
                    string str8 = this.class2_0.method_5("SELECT Text1 FROM IDFaktor where id= N'" + str6 + "'");
                    if (str8 == "")
                    {
                        str8 = "0";
                    }
                    double num2 = System.Convert.ToDouble(str7) - System.Convert.ToDouble(str8);
                    string str9 = this.c15d(num2.ToString()) + " ریال";
                    SqlConnection connection = new SqlConnection {
                        ConnectionString = Class2.string_1
                    };
                    SqlCommand selectCommand = new SqlCommand {
                        CommandText = "select * from Shop where ID = 1",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    connection.Close();
                    SqlCommand command2 = new SqlCommand {
                        CommandText = "select * from Customers where ID Like '" + str5 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    SqlCommand command3 = new SqlCommand {
                        CommandText = "select * from FaktorTabel where IDFaktor Like '" + str6 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                    DataTable table3 = new DataTable();
                    connection.Open();
                    adapter3.Fill(table3);
                    connection.Close();
                    SqlCommand command4 = new SqlCommand {
                        CommandText = "select * from IDFaktor where ID Like '" + str6 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                    DataTable table4 = new DataTable();
                    connection.Open();
                    adapter4.Fill(table4);
                    connection.Close();
                    SqlCommand command5 = new SqlCommand {
                        CommandText = "select * from Sowtitasviri where ID = '" + this.string_2 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter5 = new SqlDataAdapter(command5);
                    DataTable table5 = new DataTable();
                    connection.Open();
                    adapter5.Fill(table5);
                    connection.Close();
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Customers.Clear();
                    this.databaseDataSet_0.IDFaktor.Clear();
                    this.databaseDataSet_0.FaktorTabel.Clear();
                    this.databaseDataSet_0.Sowtitasviri.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Customers);
                    adapter3.Fill(this.databaseDataSet_0.FaktorTabel);
                    adapter4.Fill(this.databaseDataSet_0.IDFaktor);
                    adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                    if (this.rdb_A4.Checked)
                    {
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\ReportA4a.mrt");
                        (this.stiReport_0.GetComponentByName("Text35") as StiText).Text = str9;
                        (this.stiReport_0.GetComponentByName("Text8") as StiText).Text = str4;
                        (this.stiReport_0.GetComponentByName("Text28") as StiText).Text = str;
                        (this.stiReport_0.GetComponentByName("Text3") as StiText).Text = str;
                        (this.stiReport_0.GetComponentByName("Text5") as StiText).Text = str2;
                        (this.stiReport_0.GetComponentByName("Text7") as StiText).Text = str3;
                        this.stiReport_0.RegData(this.databaseDataSet_0.IDFaktor);
                        this.stiReport_0.Show();
                    }
                    if (this.rdb_A5.Checked)
                    {
                        this.stiReport_1.Dispose();
                        this.stiReport_1.Load(Application.StartupPath + @"\ReportA5a.mrt");
                        (this.stiReport_1.GetComponentByName("Text35") as StiText).Text = str9;
                        (this.stiReport_1.GetComponentByName("Text8") as StiText).Text = str4;
                        (this.stiReport_1.GetComponentByName("Text28") as StiText).Text = str;
                        (this.stiReport_1.GetComponentByName("Text3") as StiText).Text = str;
                        (this.stiReport_1.GetComponentByName("Text5") as StiText).Text = str2;
                        (this.stiReport_1.GetComponentByName("Text7") as StiText).Text = str3;
                        this.stiReport_1.RegData(this.databaseDataSet_0.IDFaktor);
                        this.stiReport_1.Show();
                    }
                    this.gclass6_0.Fill(this.databaseDataSet_0.IDFaktor);
                    this.yPurXarqAgJ.Sort(this.yPurXarqAgJ.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.yPurXarqAgJ.RowCount);
                    try
                    {
                        this.yPurXarqAgJ.Rows[index].Cells[0].Selected = true;
                    }
                    catch
                    {
                    }
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void yPurXarqAgJ_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.string_1 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
            this.double_0 = System.Convert.ToDouble(this.yPurXarqAgJ.CurrentRow.Cells[4].Value);
        }

        private void yPurXarqAgJ_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 4) && (e.RowIndex != this.yPurXarqAgJ.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void yPurXarqAgJ_Enter(object sender, EventArgs e)
        {
            this.string_1 = System.Convert.ToString(this.yPurXarqAgJ.CurrentRow.Cells[0].Value);
            this.double_0 = System.Convert.ToDouble(this.yPurXarqAgJ.CurrentRow.Cells[4].Value);
        }

        private void yPurXarqAgJ_MouseEnter(object sender, EventArgs e)
        {
        }

        private void yPurXarqAgJ_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.yPurXarqAgJ.Focus();
            }
        }
    }
}

