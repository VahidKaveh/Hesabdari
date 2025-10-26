namespace Mobile_Accounting
{
    using Stimulsoft.Report;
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
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Faktorkharid : Form
    {
        private DataGridViewTextBoxColumn AqQwyMeloc;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private string BoSwwShEdR;
        private RadButton btn_Delete;
        private RadButton btn_Edit;
        private Class2 class2_0;
        private ComboBox cmb_Model;
        private DataGridViewTextBoxColumn comJPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ctmidDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private DataGridView dgv_Faktor;
        private double double_0;
        private StiReportDataSource faktorkharidBindingSource;
        private faktorkharidTableAdapter faktorkharidTableAdapter_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private CheckBox HwHwcnhsQy;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn idfaktorDataGridViewTextBoxColumn;
        private Label label1;
        private Label label5;
        private Label label8;
        private Label lbl_Count;
        private Label lbl_Number;
        private DataGridViewTextBoxColumn mySwudNsrh;
        private StiReportDataSource n_hesabdataDataSet;
        private TakHesab.n_hesabdataDataSet n_hesabdataDataSet_0;
        private StiReportDataSource n_hesabdataDataSet_1;
        private StiReportDataSource n_hesabdataDataSet_2;
        private StiReportDataSource n_hesabdataDataSet_3;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number3DataGridViewTextBoxColumn;
        private RadioButton PaawLeXyAV;
        private RadioButton rdb_A5;
        private DataGridViewTextBoxColumn richtext1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn richtext2DataGridViewTextBoxColumn;
        private StiReportDataSource shfaktorBindingSource;
        private StiReportDataSource shfaktorBindingSource_1;
        private DataGridViewTextBoxColumn shfaktorDataGridViewTextBoxColumn;
        private shfaktorTableAdapter shfaktorTableAdapter_0;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private string string_0;
        private string string_1;
        private DataGridViewTextBoxColumn text2DataGridViewTextBoxColumn;
        private DataGridViewCheckBoxColumn tick1DataGridViewCheckBoxColumn;
        private DataGridViewCheckBoxColumn tick2DataGridViewCheckBoxColumn;
        private TextBox txt_CtmName;
        private TextBox txt_FaktorID;

        public Frm_Faktorkharid()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.BoSwwShEdR = "";
            this.string_0 = "";
            this.string_1 = "";
            this.InitializeComponent();
            base.MouseWheel += new MouseEventHandler(this.Frm_Faktorkharid_MouseWheel);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_Faktor.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.dgv_Faktor.Focus();
            }
            else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
            {
                try
                {
                    string str = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[0].Value);
                    this.class2_0.method_1("DELETE FROM FaktorTabel where IDFaktor=" + str + " ");
                    this.class2_0.method_1("DELETE FROM IDFaktor where ID=" + str + " ");
                    this.dgv_Faktor.Rows.Remove(this.dgv_Faktor.CurrentRow);
                    MessageBox.Show("حذف فاکتور با موفقیت انجام شد");
                    try
                    {
                        if (this.txt_CtmName.Text != "")
                        {
                            this.bindingSource_0.Filter = string.Format("Ctm_Name LIKE '%{0}%'", this.txt_CtmName.Text);
                        }
                        else
                        {
                            this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '%{0}%'", this.txt_FaktorID.Text);
                        }
                    }
                    catch
                    {
                        MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                    }
                    this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                }
                catch
                {
                    MessageBox.Show("بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            string str = "";
            if (this.cmb_Model.SelectedIndex == 0)
            {
                str = "Com_Name";
            }
            if (this.cmb_Model.SelectedIndex == 1)
            {
                str = "Richtext1";
            }
            if (this.cmb_Model.SelectedIndex == 2)
            {
                str = "Com_PDate";
            }
            if (this.cmb_Model.SelectedIndex == -1)
            {
                str = "ID";
            }
            if (this.HwHwcnhsQy.Checked)
            {
                int index = 0;
                if (this.dgv_Faktor.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    this.dgv_Faktor.Focus();
                }
                else
                {
                    index = this.dgv_Faktor.SelectedRows[0].Index;
                    try
                    {
                        this.string_1 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                        string str2 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[4].Value);
                        string str3 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
                        string str4 = this.double_0.ToString();
                        string text1 = this.c15d(str4.ToString()) + " ریال";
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
                            CommandText = "select * from Customers where ID Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection.Open();
                        adapter2.Fill(table2);
                        connection.Close();
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from faktorkharid where Text1 Like '" + str2 + "' ORDER BY '" + str + "' ASC  ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table3 = new DataTable();
                        connection.Open();
                        adapter3.Fill(table3);
                        connection.Close();
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from shfaktor where sh_faktor Like '" + str3 + "' And ctmid Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table4 = new DataTable();
                        connection.Open();
                        adapter4.Fill(table4);
                        connection.Close();
                        SqlCommand command5 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_1 + "' ",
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
                        this.n_hesabdataDataSet_0.shfaktor.Clear();
                        this.n_hesabdataDataSet_0.faktorkharid.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.n_hesabdataDataSet_0.faktorkharid);
                        adapter4.Fill(this.n_hesabdataDataSet_0.shfaktor);
                        adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                        if (this.PaawLeXyAV.Checked)
                        {
                            this.stiReport_0.Dispose();
                            this.stiReport_0.Load(Application.StartupPath + @"\comkharidkol.mrt");
                            this.stiReport_0.RegData(this.n_hesabdataDataSet_0.shfaktor);
                            this.stiReport_0.Show();
                        }
                        this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                        try
                        {
                            this.dgv_Faktor.Rows[index].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            else
            {
                int num2 = 0;
                if (this.dgv_Faktor.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    this.dgv_Faktor.Focus();
                }
                else
                {
                    num2 = this.dgv_Faktor.SelectedRows[0].Index;
                    try
                    {
                        this.string_1 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                        string str5 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[4].Value);
                        string str6 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
                        string str7 = this.double_0.ToString();
                        string text2 = this.c15d(str7.ToString()) + " ریال";
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command6 = new SqlCommand {
                            CommandText = "select * from Shop where ID = 1",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter6 = new SqlDataAdapter(command6);
                        DataTable table6 = new DataTable();
                        connection2.Open();
                        adapter6.Fill(table6);
                        connection2.Close();
                        SqlCommand command7 = new SqlCommand {
                            CommandText = "select * from Customers where ID Like '" + str5 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter7 = new SqlDataAdapter(command7);
                        DataTable table7 = new DataTable();
                        connection2.Open();
                        adapter7.Fill(table7);
                        connection2.Close();
                        SqlCommand command8 = new SqlCommand {
                            CommandText = "select * from faktorkharid where Richtext1 Like '" + str6 + "' And Text1 Like '" + str5 + "' ORDER BY '" + str + "' ASC  ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter8 = new SqlDataAdapter(command8);
                        DataTable table8 = new DataTable();
                        connection2.Open();
                        adapter8.Fill(table8);
                        connection2.Close();
                        SqlCommand command9 = new SqlCommand {
                            CommandText = "select * from shfaktor where sh_faktor Like '" + str6 + "' And ctmid Like '" + str5 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter9 = new SqlDataAdapter(command9);
                        DataTable table9 = new DataTable();
                        connection2.Open();
                        adapter9.Fill(table9);
                        connection2.Close();
                        SqlCommand command10 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_1 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter10 = new SqlDataAdapter(command10);
                        DataTable table10 = new DataTable();
                        connection2.Open();
                        adapter10.Fill(table10);
                        connection2.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.n_hesabdataDataSet_0.shfaktor.Clear();
                        this.n_hesabdataDataSet_0.faktorkharid.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter6.Fill(this.databaseDataSet_0.Shop);
                        adapter7.Fill(this.databaseDataSet_0.Customers);
                        adapter8.Fill(this.n_hesabdataDataSet_0.faktorkharid);
                        adapter9.Fill(this.n_hesabdataDataSet_0.shfaktor);
                        adapter10.Fill(this.databaseDataSet_0.Sowtitasviri);
                        if (this.PaawLeXyAV.Checked)
                        {
                            this.stiReport_0.Dispose();
                            this.stiReport_0.Load(Application.StartupPath + @"\comkharid.mrt");
                            this.stiReport_0.RegData(this.n_hesabdataDataSet_0.shfaktor);
                            this.stiReport_0.Show();
                        }
                        this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                        try
                        {
                            this.dgv_Faktor.Rows[num2].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
            this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
            if ((this.txt_FaktorID.Text != "") & (this.txt_CtmName.Text != ""))
            {
                this.txt_CtmName.Text = "";
                this.txt_FaktorID.Text = "";
            }
            if ((this.txt_FaktorID.Text != "") & (this.txt_CtmName.Text == ""))
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(sh_faktor, 'System.String') LIKE '%{0}%'", this.txt_FaktorID.Text);
                    this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
            if ((this.txt_FaktorID.Text == "") & (this.txt_CtmName.Text != ""))
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("ctm_name LIKE '%{0}%'", this.txt_CtmName.Text);
                    this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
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

        private void dgv_Faktor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            this.string_0 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
            this.double_0 = System.Convert.ToDouble(this.dgv_Faktor.CurrentRow.Cells[6].Value);
        }

        private void dgv_Faktor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            this.string_0 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
            this.double_0 = System.Convert.ToDouble(this.dgv_Faktor.CurrentRow.Cells[6].Value);
        }

        private void dgv_Faktor_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            string str = "";
            if (this.cmb_Model.SelectedIndex == 0)
            {
                str = "Com_Name";
            }
            if (this.cmb_Model.SelectedIndex == 1)
            {
                str = "Richtext1";
            }
            if (this.cmb_Model.SelectedIndex == 2)
            {
                str = "Com_PDate";
            }
            if (this.cmb_Model.SelectedIndex == -1)
            {
                str = "ID";
            }
            if (this.HwHwcnhsQy.Checked)
            {
                int index = 0;
                if (this.dgv_Faktor.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    this.dgv_Faktor.Focus();
                }
                else
                {
                    index = this.dgv_Faktor.SelectedRows[0].Index;
                    try
                    {
                        this.string_1 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                        string str2 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[4].Value);
                        string str3 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
                        string str4 = this.double_0.ToString();
                        string text1 = this.c15d(str4.ToString()) + " ریال";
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
                            CommandText = "select * from Customers where ID Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                        DataTable table2 = new DataTable();
                        connection.Open();
                        adapter2.Fill(table2);
                        connection.Close();
                        SqlCommand command3 = new SqlCommand {
                            CommandText = "select * from faktorkharid where Text1 Like '" + str2 + "' ORDER BY '" + str + "' ASC  ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command3);
                        DataTable table3 = new DataTable();
                        connection.Open();
                        adapter3.Fill(table3);
                        connection.Close();
                        SqlCommand command4 = new SqlCommand {
                            CommandText = "select * from shfaktor where sh_faktor Like '" + str3 + "' And ctmid Like '" + str2 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command4);
                        DataTable table4 = new DataTable();
                        connection.Open();
                        adapter4.Fill(table4);
                        connection.Close();
                        SqlCommand command5 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_1 + "' ",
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
                        this.n_hesabdataDataSet_0.shfaktor.Clear();
                        this.n_hesabdataDataSet_0.faktorkharid.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.n_hesabdataDataSet_0.faktorkharid);
                        adapter4.Fill(this.n_hesabdataDataSet_0.shfaktor);
                        adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                        if (this.PaawLeXyAV.Checked)
                        {
                            this.stiReport_0.Dispose();
                            this.stiReport_0.Load(Application.StartupPath + @"\comkharidkol.mrt");
                            this.stiReport_0.RegData(this.n_hesabdataDataSet_0.shfaktor);
                            this.stiReport_0.Show();
                        }
                        this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                        try
                        {
                            this.dgv_Faktor.Rows[index].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            else
            {
                int num2 = 0;
                if (this.dgv_Faktor.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا فاکتور مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    this.dgv_Faktor.Focus();
                }
                else
                {
                    num2 = this.dgv_Faktor.SelectedRows[0].Index;
                    try
                    {
                        this.string_1 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                        string str5 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[4].Value);
                        string str6 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
                        string str7 = this.double_0.ToString();
                        string text2 = this.c15d(str7.ToString()) + " ریال";
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand command6 = new SqlCommand {
                            CommandText = "select * from Shop where ID = 1",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter6 = new SqlDataAdapter(command6);
                        DataTable table6 = new DataTable();
                        connection2.Open();
                        adapter6.Fill(table6);
                        connection2.Close();
                        SqlCommand command7 = new SqlCommand {
                            CommandText = "select * from Customers where ID Like '" + str5 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter7 = new SqlDataAdapter(command7);
                        DataTable table7 = new DataTable();
                        connection2.Open();
                        adapter7.Fill(table7);
                        connection2.Close();
                        SqlCommand command8 = new SqlCommand {
                            CommandText = "select * from faktorkharid where Richtext1 Like '" + str6 + "' And Text1 Like '" + str5 + "' ORDER BY '" + str + "' ASC  ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter8 = new SqlDataAdapter(command8);
                        DataTable table8 = new DataTable();
                        connection2.Open();
                        adapter8.Fill(table8);
                        connection2.Close();
                        SqlCommand command9 = new SqlCommand {
                            CommandText = "select * from shfaktor where sh_faktor Like '" + str6 + "' And ctmid Like '" + str5 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter9 = new SqlDataAdapter(command9);
                        DataTable table9 = new DataTable();
                        connection2.Open();
                        adapter9.Fill(table9);
                        connection2.Close();
                        SqlCommand command10 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_1 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter10 = new SqlDataAdapter(command10);
                        DataTable table10 = new DataTable();
                        connection2.Open();
                        adapter10.Fill(table10);
                        connection2.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.n_hesabdataDataSet_0.shfaktor.Clear();
                        this.n_hesabdataDataSet_0.faktorkharid.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter6.Fill(this.databaseDataSet_0.Shop);
                        adapter7.Fill(this.databaseDataSet_0.Customers);
                        adapter8.Fill(this.n_hesabdataDataSet_0.faktorkharid);
                        adapter9.Fill(this.n_hesabdataDataSet_0.shfaktor);
                        adapter10.Fill(this.databaseDataSet_0.Sowtitasviri);
                        if (this.PaawLeXyAV.Checked)
                        {
                            this.stiReport_0.Dispose();
                            this.stiReport_0.Load(Application.StartupPath + @"\comkharid.mrt");
                            this.stiReport_0.RegData(this.n_hesabdataDataSet_0.shfaktor);
                            this.stiReport_0.Show();
                        }
                        this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                        this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                        try
                        {
                            this.dgv_Faktor.Rows[num2].Cells[0].Selected = true;
                        }
                        catch
                        {
                        }
                    }
                    catch (Exception exception2)
                    {
                        MessageBox.Show(exception2.Message + "بدلیل بروز مشکل برنامه قادر به انجام درخواست شما نیست", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                }
            }
            this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
            this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
            this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
            if ((this.txt_FaktorID.Text != "") & (this.txt_CtmName.Text != ""))
            {
                this.txt_CtmName.Text = "";
                this.txt_FaktorID.Text = "";
            }
            if ((this.txt_FaktorID.Text != "") & (this.txt_CtmName.Text == ""))
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("Convert(sh_faktor, 'System.String') LIKE '%{0}%'", this.txt_FaktorID.Text);
                    this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
            if ((this.txt_FaktorID.Text == "") & (this.txt_CtmName.Text != ""))
            {
                try
                {
                    this.bindingSource_0.Filter = string.Format("ctm_name LIKE '%{0}%'", this.txt_CtmName.Text);
                    this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                    this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
                }
            }
        }

        private void dgv_Faktor_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            this.string_0 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
            this.double_0 = System.Convert.ToDouble(this.dgv_Faktor.CurrentRow.Cells[6].Value);
        }

        private void dgv_Faktor_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 6) && (e.RowIndex != this.dgv_Faktor.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_Faktor_Enter(object sender, EventArgs e)
        {
            this.string_0 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
            this.double_0 = System.Convert.ToDouble(this.dgv_Faktor.CurrentRow.Cells[6].Value);
        }

        private void dgv_Faktor_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_Faktor_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_Faktor.Focus();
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

        private void Frm_Faktorkharid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Faktorkharid_Load(object sender, EventArgs e)
        {
            try
            {
                this.shfaktorTableAdapter_0.Fill(this.n_hesabdataDataSet_0.shfaktor);
                this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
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
                this.BoSwwShEdR = str3;
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
        }

        private void Frm_Faktorkharid_MouseWheel(object sender, MouseEventArgs e)
        {
            this.dgv_Faktor.Focus();
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            DataGridViewCellStyle style2 = new DataGridViewCellStyle();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Faktorkharid));
            this.groupBox1 = new GroupBox();
            this.label1 = new Label();
            this.txt_CtmName = new TextBox();
            this.lbl_Number = new Label();
            this.lbl_Count = new Label();
            this.dgv_Faktor = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.idfaktorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.shfaktorDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.mySwudNsrh = new DataGridViewTextBoxColumn();
            this.ctmidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comJPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.tick1DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.tick2DataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
            this.AqQwyMeloc = new DataGridViewTextBoxColumn();
            this.richtext1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number3DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.richtext2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.n_hesabdataDataSet_0 = new TakHesab.n_hesabdataDataSet();
            this.label5 = new Label();
            this.txt_FaktorID = new TextBox();
            this.groupBox2 = new GroupBox();
            this.rdb_A5 = new RadioButton();
            this.PaawLeXyAV = new RadioButton();
            this.btn_Edit = new RadButton();
            this.btn_Delete = new RadButton();
            this.shfaktorTableAdapter_0 = new shfaktorTableAdapter();
            this.stiReport_0 = new StiReport();
            this.shfaktorBindingSource = new StiReportDataSource("shfaktorBindingSource", this.bindingSource_0);
            this.n_hesabdataDataSet = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.faktorkharidBindingSource = new StiReportDataSource("faktorkharidBindingSource", this.bindingSource_1);
            this.n_hesabdataDataSet_1 = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.n_hesabdataDataSet_2 = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.shfaktorBindingSource_1 = new StiReportDataSource("shfaktorBindingSource", this.bindingSource_0);
            this.n_hesabdataDataSet_3 = new StiReportDataSource("n_hesabdataDataSet", this.n_hesabdataDataSet_0);
            this.faktorkharidTableAdapter_0 = new faktorkharidTableAdapter();
            this.HwHwcnhsQy = new CheckBox();
            this.stiReport_1 = new StiReport();
            this.label8 = new Label();
            this.cmb_Model = new ComboBox();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.dgv_Faktor).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.n_hesabdataDataSet_0.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Edit.BeginInit();
            this.btn_Delete.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_CtmName);
            this.groupBox1.Controls.Add(this.lbl_Number);
            this.groupBox1.Controls.Add(this.lbl_Count);
            this.groupBox1.Controls.Add(this.dgv_Faktor);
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
            this.label1.Location = new Point(0x16b, 0x1d);
            this.label1.Name = "label1";
            this.label1.Size = new Size(90, 0x15);
            this.label1.TabIndex = 13;
            this.label1.Text = "نام طرف حساب:";
            this.txt_CtmName.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_CtmName.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0xd6, 0x19);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0x90, 0x1d);
            this.txt_CtmName.TabIndex = 2;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.TextChanged += new EventHandler(this.txt_CtmName_TextChanged);
            this.txt_CtmName.Enter += new EventHandler(this.txt_CtmName_Enter);
            this.lbl_Number.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Number.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Number.ForeColor = Color.Crimson;
            this.lbl_Number.Location = new Point(0x42, 0x1b);
            this.lbl_Number.Name = "lbl_Number";
            this.lbl_Number.Size = new Size(0x60, 0x11);
            this.lbl_Number.TabIndex = 11;
            this.lbl_Number.Text = "0";
            this.lbl_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.lbl_Count.Location = new Point(0xa8, 0x1c);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x26, 0x15);
            this.lbl_Count.TabIndex = 10;
            this.lbl_Count.Text = "تعداد:";
            this.dgv_Faktor.AllowUserToAddRows = false;
            this.dgv_Faktor.AllowUserToDeleteRows = false;
            this.dgv_Faktor.AllowUserToResizeColumns = false;
            this.dgv_Faktor.AllowUserToResizeRows = false;
            this.dgv_Faktor.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Faktor.AutoGenerateColumns = false;
            this.dgv_Faktor.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_Faktor.ColumnHeadersDefaultCellStyle = style;
            this.dgv_Faktor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Faktor.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.idfaktorDataGridViewTextBoxColumn, this.shfaktorDataGridViewTextBoxColumn, this.mySwudNsrh, this.ctmidDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn, this.comJPriceDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.tick1DataGridViewCheckBoxColumn, this.tick2DataGridViewCheckBoxColumn, this.AqQwyMeloc, this.richtext1DataGridViewTextBoxColumn, this.text2DataGridViewTextBoxColumn, this.number3DataGridViewTextBoxColumn, this.richtext2DataGridViewTextBoxColumn });
            this.dgv_Faktor.Cursor = Cursors.Default;
            this.dgv_Faktor.DataSource = this.bindingSource_0;
            this.dgv_Faktor.EnableHeadersVisualStyles = false;
            this.dgv_Faktor.Location = new Point(7, 0x3a);
            this.dgv_Faktor.MultiSelect = false;
            this.dgv_Faktor.Name = "dgv_Faktor";
            this.dgv_Faktor.ReadOnly = true;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_Faktor.RowsDefaultCellStyle = style2;
            this.dgv_Faktor.RowTemplate.Height = 0x20;
            this.dgv_Faktor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Faktor.Size = new Size(0x2d2, 0x195);
            this.dgv_Faktor.TabIndex = 3;
            this.dgv_Faktor.CellClick += new DataGridViewCellEventHandler(this.dgv_Faktor_CellClick);
            this.dgv_Faktor.CellContentClick += new DataGridViewCellEventHandler(this.dgv_Faktor_CellContentClick);
            this.dgv_Faktor.CellDoubleClick += new DataGridViewCellEventHandler(this.dgv_Faktor_CellDoubleClick);
            this.dgv_Faktor.CellEnter += new DataGridViewCellEventHandler(this.dgv_Faktor_CellEnter);
            this.dgv_Faktor.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_Faktor_CellFormatting);
            this.dgv_Faktor.Enter += new EventHandler(this.dgv_Faktor_Enter);
            this.dgv_Faktor.MouseEnter += new EventHandler(this.dgv_Faktor_MouseEnter);
            this.dgv_Faktor.MouseUp += new MouseEventHandler(this.dgv_Faktor_MouseUp);
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "ردیف";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.idfaktorDataGridViewTextBoxColumn.DataPropertyName = "id_faktor";
            this.idfaktorDataGridViewTextBoxColumn.HeaderText = "id_faktor";
            this.idfaktorDataGridViewTextBoxColumn.Name = "idfaktorDataGridViewTextBoxColumn";
            this.idfaktorDataGridViewTextBoxColumn.ReadOnly = true;
            this.idfaktorDataGridViewTextBoxColumn.Visible = false;
            this.shfaktorDataGridViewTextBoxColumn.DataPropertyName = "sh_faktor";
            this.shfaktorDataGridViewTextBoxColumn.HeaderText = "شماره فاکتور";
            this.shfaktorDataGridViewTextBoxColumn.Name = "shfaktorDataGridViewTextBoxColumn";
            this.shfaktorDataGridViewTextBoxColumn.ReadOnly = true;
            this.mySwudNsrh.DataPropertyName = "ctm_name";
            this.mySwudNsrh.HeaderText = "طرف حساب";
            this.mySwudNsrh.Name = "ctmnameDataGridViewTextBoxColumn";
            this.mySwudNsrh.ReadOnly = true;
            this.mySwudNsrh.Width = 160;
            this.ctmidDataGridViewTextBoxColumn.DataPropertyName = "ctmid";
            this.ctmidDataGridViewTextBoxColumn.HeaderText = "کد طرف حساب";
            this.ctmidDataGridViewTextBoxColumn.Name = "ctmidDataGridViewTextBoxColumn";
            this.ctmidDataGridViewTextBoxColumn.ReadOnly = true;
            this.ctmidDataGridViewTextBoxColumn.Width = 110;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "تاریخ خرید";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.comJPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_JPrice";
            this.comJPriceDataGridViewTextBoxColumn.HeaderText = "جمع فاکتور";
            this.comJPriceDataGridViewTextBoxColumn.Name = "comJPriceDataGridViewTextBoxColumn";
            this.comJPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comJPriceDataGridViewTextBoxColumn.Width = 120;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "Number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "Number1";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.Visible = false;
            this.tick1DataGridViewCheckBoxColumn.DataPropertyName = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.HeaderText = "Tick1";
            this.tick1DataGridViewCheckBoxColumn.Name = "tick1DataGridViewCheckBoxColumn";
            this.tick1DataGridViewCheckBoxColumn.ReadOnly = true;
            this.tick1DataGridViewCheckBoxColumn.Visible = false;
            this.tick2DataGridViewCheckBoxColumn.DataPropertyName = "Tick2";
            this.tick2DataGridViewCheckBoxColumn.HeaderText = "Tick2";
            this.tick2DataGridViewCheckBoxColumn.Name = "tick2DataGridViewCheckBoxColumn";
            this.tick2DataGridViewCheckBoxColumn.ReadOnly = true;
            this.tick2DataGridViewCheckBoxColumn.Visible = false;
            this.AqQwyMeloc.DataPropertyName = "Text1";
            this.AqQwyMeloc.HeaderText = "Text1";
            this.AqQwyMeloc.Name = "text1DataGridViewTextBoxColumn";
            this.AqQwyMeloc.ReadOnly = true;
            this.AqQwyMeloc.Visible = false;
            this.richtext1DataGridViewTextBoxColumn.DataPropertyName = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.HeaderText = "Richtext1";
            this.richtext1DataGridViewTextBoxColumn.Name = "richtext1DataGridViewTextBoxColumn";
            this.richtext1DataGridViewTextBoxColumn.ReadOnly = true;
            this.richtext1DataGridViewTextBoxColumn.Visible = false;
            this.text2DataGridViewTextBoxColumn.DataPropertyName = "Text2";
            this.text2DataGridViewTextBoxColumn.HeaderText = "Text2";
            this.text2DataGridViewTextBoxColumn.Name = "text2DataGridViewTextBoxColumn";
            this.text2DataGridViewTextBoxColumn.ReadOnly = true;
            this.text2DataGridViewTextBoxColumn.Visible = false;
            this.number3DataGridViewTextBoxColumn.DataPropertyName = "Number3";
            this.number3DataGridViewTextBoxColumn.HeaderText = "Number3";
            this.number3DataGridViewTextBoxColumn.Name = "number3DataGridViewTextBoxColumn";
            this.number3DataGridViewTextBoxColumn.ReadOnly = true;
            this.number3DataGridViewTextBoxColumn.Visible = false;
            this.richtext2DataGridViewTextBoxColumn.DataPropertyName = "Richtext2";
            this.richtext2DataGridViewTextBoxColumn.HeaderText = "Richtext2";
            this.richtext2DataGridViewTextBoxColumn.Name = "richtext2DataGridViewTextBoxColumn";
            this.richtext2DataGridViewTextBoxColumn.ReadOnly = true;
            this.richtext2DataGridViewTextBoxColumn.Visible = false;
            this.bindingSource_0.DataMember = "shfaktor";
            this.bindingSource_0.DataSource = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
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
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.rdb_A5);
            this.groupBox2.Controls.Add(this.PaawLeXyAV);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(0x21f, 0x1e2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0xc2, 0x38);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "تنظیمات چاپ";
            this.rdb_A5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Location = new Point(0x6a, 0x17);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(0x4d, 0x19);
            this.rdb_A5.TabIndex = 5;
            this.rdb_A5.Text = "صفحه A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.rdb_A5.Visible = false;
            this.PaawLeXyAV.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.PaawLeXyAV.AutoSize = true;
            this.PaawLeXyAV.Checked = true;
            this.PaawLeXyAV.Location = new Point(12, 0x17);
            this.PaawLeXyAV.Name = "rdb_A4";
            this.PaawLeXyAV.Size = new Size(0x4d, 0x19);
            this.PaawLeXyAV.TabIndex = 6;
            this.PaawLeXyAV.TabStop = true;
            this.PaawLeXyAV.Text = "صفحه A4";
            this.PaawLeXyAV.UseVisualStyleBackColor = true;
            this.btn_Edit.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.btn_Edit.Cursor = Cursors.Hand;
            this.btn_Edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Edit.Location = new Point(13, 0x1fc);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new Size(0x4b, 0x1d);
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
            this.shfaktorTableAdapter_0.ClearBeforeFill = true;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.shfaktorBindingSource);
            this.stiReport_0.ReportDataSources.Add(this.n_hesabdataDataSet);
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportDataSources.Add(this.faktorkharidBindingSource);
            this.stiReport_0.ReportGuid = "66e5a2eecd8b46bf800534d76efab459";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.shfaktorBindingSource.Item = this.bindingSource_0;
            this.shfaktorBindingSource.Name = "shfaktorBindingSource";
            this.n_hesabdataDataSet.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet.Name = "n_hesabdataDataSet";
            this.bindingSource_1.DataMember = "faktorkharid";
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.faktorkharidBindingSource.Item = this.bindingSource_1;
            this.faktorkharidBindingSource.Name = "faktorkharidBindingSource";
            this.n_hesabdataDataSet_1.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_1.Name = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_2.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_2.Name = "n_hesabdataDataSet";
            this.shfaktorBindingSource_1.Item = this.bindingSource_0;
            this.shfaktorBindingSource_1.Name = "shfaktorBindingSource";
            this.n_hesabdataDataSet_3.Item = this.n_hesabdataDataSet_0;
            this.n_hesabdataDataSet_3.Name = "n_hesabdataDataSet";
            this.faktorkharidTableAdapter_0.ClearBeforeFill = true;
            this.HwHwcnhsQy.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.HwHwcnhsQy.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.HwHwcnhsQy.Location = new Point(6, 0x1de);
            this.HwHwcnhsQy.Name = "chkb_all";
            this.HwHwcnhsQy.Size = new Size(0x185, 0x1b);
            this.HwHwcnhsQy.TabIndex = 15;
            this.HwHwcnhsQy.Text = "مشاهده کل قطعات خریداری شده از مشتری از ابتدا تا به حال(کل فاکتورها)";
            this.HwHwcnhsQy.UseVisualStyleBackColor = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.shfaktorBindingSource);
            this.stiReport_1.ReportDataSources.Add(this.n_hesabdataDataSet);
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportDataSources.Add(this.faktorkharidBindingSource);
            this.stiReport_1.ReportGuid = "fb915ff0f0d245a2b8ff74f91ef94a62";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.label8.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x119, 0x1ff);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x76, 0x15);
            this.label8.TabIndex = 50;
            this.label8.Text = "مرتب سازی بر اساس:";
            this.cmb_Model.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Items.AddRange(new object[] { "نام کالا", "شماره فاکتور", "تاریخ خرید" });
            this.cmb_Model.Location = new Point(0x5d, 0x1fc);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xb8, 0x1d);
            this.cmb_Model.TabIndex = 0x31;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2f1, 0x21e);
            base.Controls.Add(this.label8);
            base.Controls.Add(this.cmb_Model);
            base.Controls.Add(this.HwHwcnhsQy);
            base.Controls.Add(this.btn_Edit);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Delete);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_Faktorkharid";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "فاکتورهای خرید قطعات/کالا";
            base.Load += new EventHandler(this.Frm_Faktorkharid_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Faktorkharid_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.dgv_Faktor).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.n_hesabdataDataSet_0.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Edit.EndInit();
            this.btn_Delete.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            base.Close();
        }

        private void method_1(object sender, EventArgs e)
        {
            int index = 0;
            if (this.dgv_Faktor.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا یکی از سفارشات را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                index = this.dgv_Faktor.SelectedRows[0].Index;
                try
                {
                    this.string_0 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[0].Value);
                    this.double_0 = System.Convert.ToDouble(this.dgv_Faktor.CurrentRow.Cells[4].Value);
                    string str = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[1].Value);
                    string str2 = System.Convert.ToString(this.dgv_Faktor.CurrentRow.Cells[2].Value);
                    Frm_Backfaktor backfaktor2 = new Frm_Backfaktor {
                        datactmid = str.ToString(),
                        datactmname = str2,
                        dataidfak = this.string_0,
                        dataidfaktor = this.string_0.ToString(),
                        datatotalfak = this.double_0
                    };
                    backfaktor2.ShowDialog();
                    this.Cursor = Cursors.WaitCursor;
                    this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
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
                this.dgv_Faktor.Rows[index].Cells[0].Selected = true;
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
                this.bindingSource_0.Filter = string.Format("ctm_name LIKE '%{0}%'", this.txt_CtmName.Text);
                this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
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
                this.bindingSource_0.Filter = string.Format("Convert(sh_faktor, 'System.String') LIKE '%{0}%'", this.txt_FaktorID.Text);
                this.dgv_Faktor.Sort(this.dgv_Faktor.Columns[0], ListSortDirection.Ascending);
                this.lbl_Number.Text = System.Convert.ToString(this.dgv_Faktor.RowCount);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }
    }
}

