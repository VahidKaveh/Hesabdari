namespace Mobile_Accounting
{
    using AMS.Profile;
    using Atf.UI;
    using Stimulsoft.Report;
    using Stimulsoft.Report.Components;
    using Stimulsoft.Report.Design;
    using Stimulsoft.Report.Engine;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.n_hesabdataDataSetTableAdapters;
    using TakHesab.Properties;
    using Telerik.WinControls.UI;

    public class Frm_SalesCom : Form
    {
        private Button add_comnew;
        private DataGridViewTextBoxColumn Barcode;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private bool bool_0;
        private RadButton btn_Delete;
        private RadButton btn_Enseraf;
        private RadButton btn_Nasb;
        private RadButton btn_NewCtm;
        private RadButton btn_Sabt;
        private CheckBox chkbox_direct;
        private CheckBox chkbox_Payment;
        private Class2 class2_0;
        private ComboBox comboBox1;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComCountf;
        private DataGridViewTextBoxColumn ComIDf;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComNamef;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn_2;
        private CheckBox del_teladd;
        private CheckBox delete_arm;
        private CheckBox delete_name;
        private CheckBox delete_shoar;
        private DataGridView dgv_Com;
        private DataGridView dgv_SalesCom;
        private DataGridView dgv_tovzih;
        private double double_0;
        private DataGridViewTextBoxColumn essidDataGridViewTextBoxColumn;
        private Font font_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox grpbox_Component;
        private GroupBox grpbox_Count;
        private GroupBox grpbox_UsedCom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private int int_0;
        private int int_1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lbl_Count;
        private n_hesabdataDataSet n_hesabdataDataSet_0;
        private DataGridViewTextBoxColumn nfloat1DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn nfloat2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn number1DataGridViewTextBoxColumn;
        private PictureBox pic_Insert;
        private PictureBox pic_Unsert;
        private RadDropDownList radDropDownList2;
        private DataGridViewTextBoxColumn radiff;
        private RadioButton rdb_A4;
        private RadioButton rdb_A5;
        private DataGridViewTextBoxColumn richtext2DataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn sharhDataGridViewTextBoxColumn;
        private SqlConnection sqlConnection_0;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private StiReport stiReport_4;
        private string string_0;
        private string string_1;
        private TableLayoutPanel tableLayoutPanel1;
        private DataGridViewTextBoxColumn text1DataGridViewTextBoxColumn;
        private tovzihpishTableAdapter tovzihpishTableAdapter_0;
        private System.Windows.Forms.TextBox txt_ComCost;
        private System.Windows.Forms.TextBox txt_Component;
        private System.Windows.Forms.TextBox txt_Count;
        private Label txt_ctmname;
        private DateTimeSelector txt_Date;
        private RadDropDownList txt_Description;
        private System.Windows.Forms.TextBox txt_finalcost;
        private System.Windows.Forms.TextBox txt_Nasb;
        private System.Windows.Forms.TextBox txt_takhfif;

        public Frm_SalesCom()
        {
            Class16.AhRyqQNzr6TmT();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.class2_0 = new Class2();
            this.string_1 = "";
            this.font_0 = new Font("B Yekan", 10f);
            this.InitializeComponent();
        }

        private void add_comnew_Click(object sender, EventArgs e)
        {
            new Frm_SbtComponent1().ShowDialog();
            this.Refresh();
            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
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
            catch
            {
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (this.dgv_SalesCom.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا سطر مربوط به اجرت نصب را از لیست زیر انتخاب نمایید و سپس بر روی حذف اجرت نصب کلیک نمایید");
            }
            else if (this.dgv_SalesCom.CurrentRow.Cells[1].Value.ToString() == "0")
            {
                this.dgv_SalesCom.Rows.Remove(this.dgv_SalesCom.CurrentRow);
                this.btn_Delete.Enabled = false;
                this.btn_Nasb.Enabled = true;
                this.txt_Nasb.Enabled = true;
                double num = 0.0;
                for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
                {
                    if (this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString() != "")
                    {
                        num += System.Convert.ToDouble(this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString());
                    }
                }
                this.txt_ComCost.Text = num.ToString();
                this.btn_Nasb.Focus();
            }
            else
            {
                MessageBox.Show("لطفا سطر مربوط به اجرت نصب را از لیست زیر انتخاب نمایید و سپس بر روی حذف اجرت نصب کلیک نمایید");
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Nasb_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.txt_Nasb.Text.Replace(",", string.Empty).Trim();
                this.dgv_SalesCom.Rows.Add();
                this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = "0";
                this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = "اجرت نصب";
                this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = "1";
                this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = str;
                this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = "0";
                this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = str;
                double num = 0.0;
                for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
                {
                    if (this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString() != "")
                    {
                        num += System.Convert.ToDouble(this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString());
                    }
                }
                this.txt_ComCost.Text = num.ToString();
                this.btn_Delete.Enabled = true;
                this.btn_Nasb.Enabled = false;
                this.txt_Nasb.Text = "0";
                this.txt_Nasb.Enabled = false;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_NewCtm_Click(object sender, EventArgs e)
        {
            try
            {
                Class1.string_2 = "";
                Class1.string_1 = "NO";
                Frm_SbtMoshtari moshtari = new Frm_SbtMoshtari {
                    Datacheck = 1
                };
                moshtari.ShowDialog();
                if (Class1.string_2 != "")
                {
                    SqlCommand command = new SqlCommand("SELECT * FROM Customers ", this.sqlConnection_0) {
                        Connection = this.sqlConnection_0
                    };
                    this.sqlConnection_0.Open();
                    DataTable table = new DataTable();
                    DataTable table2 = new DataTable();
                    table2.Columns.Add("ID", typeof(string));
                    table2.Columns.Add("FName", typeof(string));
                    table2.Columns.Add("LName", typeof(string));
                    table2.Columns.Add("TPhone", typeof(string));
                    table2.Columns.Add("FullName", typeof(string));
                    table.Load(command.ExecuteReader());
                    foreach (DataRow row in table.Rows)
                    {
                        DataRow row2 = table2.NewRow();
                        row2["ID"] = row["ID"].ToString();
                        row2["FName"] = row["FName"].ToString();
                        row2["LName"] = row["LName"].ToString();
                        row2["TPhone"] = row["TPhone"].ToString();
                        row2["FullName"] = row["FName"].ToString() + " " + row["LName"].ToString() + "-" + row["TPhone"].ToString();
                        table2.Rows.Add(row2);
                    }
                    this.sqlConnection_0.Close();
                    this.radDropDownList2.DataSource = null;
                    this.radDropDownList2.DataSource = table2;
                    this.radDropDownList2.DisplayMember = "FullName";
                    this.radDropDownList2.ValueMember = "ID";
                    this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                    this.radDropDownList2.Text = Class1.string_2;
                }
                if (this.radDropDownList2.Text == "")
                {
                    this.radDropDownList2.Text = "";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            if (this.dgv_SalesCom.RowCount <= 0)
            {
                MessageBox.Show("هیچ قطعه یا کالایی برای فروش اضافه نشده است", "خطا", MessageBoxButtons.OK);
                return;
            }
            if (this.radDropDownList2.Text == "")
            {
                MessageBox.Show("لطفا مشتری مورد نظر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                return;
            }
            if (!this.radDropDownList2.Text.Contains("-"))
            {
                MessageBox.Show("لطفا مشتری موردنظر خود را مجددا از لیست انتخاب نمایید");
                return;
            }
            int num = 0;
            string str = "";
            string text = "";
            SqlTransaction transaction = null;
            SqlConnection connection = new SqlConnection {
                ConnectionString = Class2.string_1
            };
            SqlCommand command = new SqlCommand();
            try
            {
                num = int.Parse(this.class2_0.method_5("SELECT id FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'"));
                bool flag = false;
                try
                {
                    flag = System.Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM Customers where id= N'" + num + "'"));
                }
                catch
                {
                    flag = false;
                }
                if (flag && (MessageBox.Show("این مشتری در لیست سیاه قرار دارد.آیا مایل به ثبت این سفارش هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.No))
                {
                    MessageBox.Show("عملیات کنسل شد");
                    base.Close();
                    return;
                }
                str = this.class2_0.method_5("SELECT TPhone FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'");
                text = this.radDropDownList2.Text;
                string str3 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                if ((str3 == "") | (str3 == null))
                {
                    Printersetting printersetting2 = new Printersetting {
                        Dataprinterpish = "1"
                    };
                    printersetting2.ShowDialog();
                }
                command.Connection = connection;
                connection.Open();
                transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
                SqlDataReader reader = null;
                int num2 = System.Convert.ToInt32(this.dgv_SalesCom.Rows[0].Cells[1].Value);
                reader = new SqlCommand("SELECT Com_Count FROM Component WITH (TABLOCK, UPDLOCK, HOLDLOCK) where ID= " + num2 + " ", connection) { Transaction = transaction }.ExecuteReader();
                while (reader.Read())
                {
                    num2 = System.Convert.ToInt32(reader["Com_Count"]);
                }
                reader.Close();
                try
                {
                    int num4;
                    int num5;
                    for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
                    {
                        if (this.dgv_SalesCom.RowCount > 0)
                        {
                            num4 = System.Convert.ToInt32(this.dgv_SalesCom.Rows[i].Cells[1].Value);
                            num5 = System.Convert.ToInt32(this.dgv_SalesCom.Rows[i].Cells[0].Value);
                            if (num4 > 0)
                            {
                                string str4 = this.dgv_SalesCom.Rows[i].Cells[1].Value.ToString();
                                this.txt_Component.Text = "";
                                this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}'", str4);
                                this.Refresh();
                                this.dgv_Com.CurrentCell = this.dgv_Com[0, 0];
                                this.dgv_Com.Rows[0].Selected = true;
                                int num6 = System.Convert.ToInt32(this.dgv_SalesCom.Rows[i].Cells[3].Value);
                                int num7 = 0;
                                reader = new SqlCommand("SELECT Com_Count FROM Component where ID= " + num4 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num7 = System.Convert.ToInt32(reader["Com_Count"]);
                                }
                                reader.Close();
                                int num8 = num7 - num6;
                                if (num8 < 0)
                                {
                                    goto Label_17C2;
                                }
                            }
                        }
                    }
                    string str5 = "";
                    this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str5);
                    this.string_1 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    this.dgv_Com.Focus();
                    this.btn_Sabt.Enabled = false;
                    this.btn_Enseraf.Enabled = false;
                    if (this.chkbox_Payment.Checked)
                    {
                        this.bool_0 = true;
                        this.string_0 = this.txt_Date.GetText("yyyy/MM/dd");
                    }
                    else
                    {
                        this.bool_0 = false;
                        this.string_0 = "";
                    }
                    this.radDropDownList2.Text = this.radDropDownList2.Text.Remove(this.radDropDownList2.Text.IndexOf('-'));
                    string str6 = this.radDropDownList2.Text;
                    string str7 = this.txt_ComCost.Text.Replace(",", string.Empty).Trim();
                    string str8 = this.txt_takhfif.Text.Replace(",", string.Empty).Trim();
                    string str9 = this.txt_finalcost.Text.Replace(",", string.Empty).Trim();
                    List<SqlParameter> list = new List<SqlParameter>();
                    SqlParameter parameter = new SqlParameter {
                        ParameterName = "@Ctm_ID1",
                        SqlDbType = SqlDbType.Int,
                        Value = num
                    };
                    SqlParameter parameter2 = new SqlParameter {
                        ParameterName = "@Ctm_Name1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = this.radDropDownList2.Text
                    };
                    SqlParameter parameter3 = new SqlParameter {
                        ParameterName = "@Ctm_Phone1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = str
                    };
                    SqlParameter parameter4 = new SqlParameter {
                        ParameterName = "@FPrice1",
                        SqlDbType = SqlDbType.Float,
                        Value = str7
                    };
                    SqlParameter parameter5 = new SqlParameter {
                        ParameterName = "@Payment1",
                        SqlDbType = SqlDbType.Bit,
                        Value = this.bool_0
                    };
                    SqlParameter parameter6 = new SqlParameter {
                        ParameterName = "@Sales_Date1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = this.txt_Date.GetText("yyyy/MM/dd")
                    };
                    SqlParameter parameter7 = new SqlParameter {
                        ParameterName = "@Payment_Date1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = this.string_0
                    };
                    SqlParameter parameter8 = new SqlParameter {
                        ParameterName = "@Text11",
                        SqlDbType = SqlDbType.Int,
                        Value = str8
                    };
                    SqlParameter parameter9 = new SqlParameter {
                        ParameterName = "@Richtext1",
                        SqlDbType = SqlDbType.NVarChar,
                        Value = this.txt_Description.Text
                    };
                    list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5, parameter6, parameter7, parameter8, parameter9 });
                    string str10 = this.class2_0.method_0("insert into IDFaktor  \r\n                                            (Ctm_ID,Ctm_Name,Ctm_Phone,FPrice,Payment,Sales_Date,Payment_Date,Text1, Richtext1) \r\n                                            VALUES (@Ctm_ID1, @Ctm_Name1, @Ctm_Phone1, @FPrice1, @Payment1, @Sales_Date1, @Payment_Date1,@Text11, @Richtext1)", list).ToString();
                    for (int j = 0; j < this.dgv_SalesCom.Rows.Count; j++)
                    {
                        List<SqlParameter> list2 = new List<SqlParameter>();
                        SqlParameter parameter10 = new SqlParameter {
                            ParameterName = "@idfak",
                            SqlDbType = SqlDbType.Int,
                            Value = str10
                        };
                        SqlParameter parameter11 = new SqlParameter {
                            ParameterName = "@radif1",
                            SqlDbType = SqlDbType.Int,
                            Value = this.dgv_SalesCom.Rows[j].Cells[0].Value
                        };
                        SqlParameter parameter12 = new SqlParameter {
                            ParameterName = "@idcom",
                            SqlDbType = SqlDbType.Int,
                            Value = this.dgv_SalesCom.Rows[j].Cells[1].Value
                        };
                        SqlParameter parameter13 = new SqlParameter {
                            ParameterName = "@comnam",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.dgv_SalesCom.Rows[j].Cells[2].Value
                        };
                        SqlParameter parameter14 = new SqlParameter {
                            ParameterName = "@comcount",
                            SqlDbType = SqlDbType.Int,
                            Value = this.dgv_SalesCom.Rows[j].Cells[3].Value
                        };
                        SqlParameter parameter15 = new SqlParameter {
                            ParameterName = "@compprice",
                            SqlDbType = SqlDbType.Float,
                            Value = this.dgv_SalesCom.Rows[j].Cells[4].Value
                        };
                        SqlParameter parameter16 = new SqlParameter {
                            ParameterName = "@comtpprice",
                            SqlDbType = SqlDbType.Float,
                            Value = this.dgv_SalesCom.Rows[j].Cells[6].Value
                        };
                        SqlParameter parameter17 = new SqlParameter {
                            ParameterName = "@comsprice",
                            SqlDbType = SqlDbType.Float,
                            Value = this.dgv_SalesCom.Rows[j].Cells[5].Value
                        };
                        SqlParameter parameter18 = new SqlParameter {
                            ParameterName = "@comtsprice",
                            SqlDbType = SqlDbType.Float,
                            Value = System.Convert.ToDouble(this.dgv_SalesCom.Rows[j].Cells[3].Value) * System.Convert.ToDouble(this.dgv_SalesCom.Rows[j].Cells[5].Value)
                        };
                        SqlParameter parameter19 = new SqlParameter {
                            ParameterName = "@paymentd",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.string_0
                        };
                        list2.AddRange(new SqlParameter[] { parameter10, parameter11, parameter12, parameter13, parameter14, parameter15, parameter16, parameter17, parameter18, parameter19 });
                        this.class2_0.method_0("insert into FaktorTabel  \r\n                                            (IDFaktor, Radif, Com_ID, ComName, Com_Count, Com_PPrice, Com_TPPrice, Com_SPrice, Com_TSPrice, PaymentDate) \r\n                                            VALUES (@idfak,@radif1,@idcom,@comnam,@comcount,@compprice,@comtpprice,@comsprice,@comtsprice,@paymentd)", list2);
                    }
                    new Class13.Class14().method_0("update FaktorTabel set SalesDate='" + this.txt_Date.GetText("yyyy/MM/dd") + "',IDFakalone='" + str10 + "' WHERE IDFaktor=" + str10);
                    for (int k = 0; k < this.dgv_SalesCom.Rows.Count; k++)
                    {
                        if (this.dgv_SalesCom.RowCount > 0)
                        {
                            int num12 = System.Convert.ToInt32(this.dgv_SalesCom.Rows[k].Cells[1].Value);
                            if (num12 > 0)
                            {
                                int num13 = System.Convert.ToInt32(this.dgv_SalesCom.Rows[k].Cells[3].Value);
                                int num14 = 0;
                                reader = new SqlCommand("SELECT Com_Count FROM Component where ID= " + num12 + " ", connection) { Transaction = transaction }.ExecuteReader();
                                while (reader.Read())
                                {
                                    num14 = System.Convert.ToInt32(reader["Com_Count"]);
                                }
                                reader.Close();
                                int num15 = num14 - num13;
                                command.CommandText = string.Concat(new object[] { "update Component set Com_Count='", num15, "'  WHERE ID=", num12 });
                                command.Transaction = transaction;
                                command.ExecuteNonQuery();
                            }
                        }
                    }
                    transaction.Commit();
                    connection.Close();
                    PersianCalendar calendar = new PersianCalendar();
                    string str11 = "";
                    string str12 = "";
                    int month = calendar.GetMonth(DateTime.Now);
                    int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                    if (month < 10)
                    {
                        str11 = "0";
                    }
                    if (dayOfMonth < 10)
                    {
                        str12 = "0";
                    }
                    string str13 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str11, calendar.GetMonth(DateTime.Now), "/", str12, calendar.GetDayOfMonth(DateTime.Now) });
                    string str14 = DateTime.Now.ToString("T");
                    string str15 = "ثبت فاکتور فروش شماره:" + str10;
                    new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str13 + "', N'" + str14 + "', N'" + str15 + "' )");
                    try
                    {
                        int num18 = 1;
                        this.bindingSource_1.Filter = string.Format("Convert(ess_id, 'System.String') LIKE '" + 1 + "' And sharh LIKE '{0}'", this.txt_Description.Text);
                        if (this.dgv_tovzih.RowCount <= 0)
                        {
                            this.class2_0.method_1(string.Concat(new object[] { "insert into tovzihpish (sharh,ess_id) VALUES ( N'", this.txt_Description.Text, "', '", num18, "')" }));
                            this.tovzihpishTableAdapter_0.Fill(this.n_hesabdataDataSet_0.tovzihpish);
                            this.bindingSource_1.Filter = string.Format("Convert(ess_id, 'System.String') LIKE '%" + num18.ToString() + "%' ", new object[0]);
                            SqlCommand command5 = new SqlCommand("SELECT * FROM tovzihpish where ess_id Like '" + num18 + "' ", this.sqlConnection_0) {
                                Connection = this.sqlConnection_0
                            };
                            this.sqlConnection_0.Open();
                            DataTable table = new DataTable();
                            table.Load(command5.ExecuteReader());
                            this.sqlConnection_0.Close();
                            this.txt_Description.DataSource = null;
                            this.txt_Description.DataSource = table;
                            this.txt_Description.DisplayMember = "sharh";
                            this.txt_Description.ValueMember = "ID";
                            this.txt_Description.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                            this.txt_Description.Text = null;
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message);
                    }
                    this.txt_Description.Text = "";
                    Thread.Sleep(0x3e8);
                    string str16 = this.c15d(str9.ToString()) + " ریال";
                    string str17 = "";
                    string str18 = "";
                    string str19 = "";
                    string str20 = "";
                    try
                    {
                        str17 = this.class2_0.method_5("select Shop_Name from Shop where ID = 1");
                        str18 = this.class2_0.method_5("select Shop_Phone from Shop where ID = 1");
                        str19 = this.class2_0.method_5("select Shop_Address from Shop where ID = 1");
                        str20 = this.class2_0.method_5("select Shoar from Shop where ID = 1");
                        if (this.del_teladd.Checked)
                        {
                            str18 = "";
                            str19 = "";
                        }
                        if (this.delete_name.Checked)
                        {
                            str17 = "";
                        }
                        if (this.delete_shoar.Checked)
                        {
                            str20 = "";
                        }
                        if (this.delete_arm.Checked)
                        {
                            this.string_1 = "0";
                        }
                        SqlConnection connection2 = new SqlConnection {
                            ConnectionString = Class2.string_1
                        };
                        SqlCommand selectCommand = new SqlCommand {
                            CommandText = "select * from Shop where ID = 1",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter = new SqlDataAdapter(selectCommand);
                        DataTable dataTable = new DataTable();
                        connection2.Open();
                        adapter.Fill(dataTable);
                        connection2.Close();
                        SqlCommand command7 = new SqlCommand {
                            CommandText = "select * from Customers where ID Like '" + num + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter2 = new SqlDataAdapter(command7);
                        DataTable table3 = new DataTable();
                        connection2.Open();
                        adapter2.Fill(table3);
                        connection2.Close();
                        SqlCommand command8 = new SqlCommand {
                            CommandText = "select * from FaktorTabel where IDFaktor Like '" + str10 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter3 = new SqlDataAdapter(command8);
                        DataTable table4 = new DataTable();
                        connection2.Open();
                        adapter3.Fill(table4);
                        connection2.Close();
                        SqlCommand command9 = new SqlCommand {
                            CommandText = "select * from IDFaktor where ID Like '" + str10 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter4 = new SqlDataAdapter(command9);
                        DataTable table5 = new DataTable();
                        connection2.Open();
                        adapter4.Fill(table5);
                        connection2.Close();
                        SqlCommand command10 = new SqlCommand {
                            CommandText = "select * from Sowtitasviri where ID = '" + this.string_1 + "' ",
                            CommandType = CommandType.Text,
                            Connection = connection2
                        };
                        SqlDataAdapter adapter5 = new SqlDataAdapter(command10);
                        DataTable table6 = new DataTable();
                        connection2.Open();
                        adapter5.Fill(table6);
                        connection2.Close();
                        this.databaseDataSet_0.Shop.Clear();
                        this.databaseDataSet_0.IDFaktor.Clear();
                        this.databaseDataSet_0.Customers.Clear();
                        this.databaseDataSet_0.FaktorTabel.Clear();
                        this.databaseDataSet_0.Sowtitasviri.Clear();
                        adapter.Fill(this.databaseDataSet_0.Shop);
                        adapter2.Fill(this.databaseDataSet_0.Customers);
                        adapter3.Fill(this.databaseDataSet_0.FaktorTabel);
                        adapter4.Fill(this.databaseDataSet_0.IDFaktor);
                        adapter5.Fill(this.databaseDataSet_0.Sowtitasviri);
                        string str21 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                        PrinterSettings printerSettings = new PrinterSettings {
                            PrinterName = str21
                        };
                        if (this.rdb_A4.Checked)
                        {
                            this.stiReport_2.Dispose();
                            this.stiReport_2.Load(Application.StartupPath + @"\ReportA4a.mrt");
                            (this.stiReport_2.GetComponentByName("Text35") as StiText).Text = str16;
                            (this.stiReport_2.GetComponentByName("Text8") as StiText).Text = str20;
                            (this.stiReport_2.GetComponentByName("Text28") as StiText).Text = str17;
                            (this.stiReport_2.GetComponentByName("Text3") as StiText).Text = str17;
                            (this.stiReport_2.GetComponentByName("Text5") as StiText).Text = str18;
                            (this.stiReport_2.GetComponentByName("Text7") as StiText).Text = str19;
                            this.stiReport_2.RegData(this.databaseDataSet_0.Shop);
                            if (this.chkbox_direct.Checked)
                            {
                                this.stiReport_2.Print(false, printerSettings);
                            }
                            else
                            {
                                this.stiReport_2.Show();
                            }
                        }
                        if (this.rdb_A5.Checked)
                        {
                            this.stiReport_4.Dispose();
                            this.stiReport_4.Load(Application.StartupPath + @"\ReportA5a.mrt");
                            (this.stiReport_4.GetComponentByName("Text35") as StiText).Text = str16;
                            (this.stiReport_4.GetComponentByName("Text8") as StiText).Text = str20;
                            (this.stiReport_4.GetComponentByName("Text28") as StiText).Text = str17;
                            (this.stiReport_4.GetComponentByName("Text3") as StiText).Text = str17;
                            (this.stiReport_4.GetComponentByName("Text5") as StiText).Text = str18;
                            (this.stiReport_4.GetComponentByName("Text7") as StiText).Text = str19;
                            this.stiReport_4.RegData(this.databaseDataSet_0.Shop);
                            if (this.chkbox_direct.Checked)
                            {
                                this.stiReport_4.Print(false, printerSettings);
                            }
                            else
                            {
                                this.stiReport_4.Show();
                            }
                        }
                        try
                        {
                            if (this.chkbox_Payment.Checked)
                            {
                                string str22 = "3";
                                string str23 = "بابت فاکتور شماره " + str10 + " شامل فروش قطعه/کالا به  " + System.Convert.ToString(str6) + " در تاریخ " + System.Convert.ToString(this.txt_Date.GetText("yyyy/MM/dd"));
                                string str24 = "1";
                                Frm_SbtDCash cash = new Frm_SbtDCash {
                                    String_0 = num.ToString(),
                                    String_1 = str6,
                                    DataCost = str9,
                                    DataFor = str23,
                                    Datatyped = str22,
                                    Datanaghdi = "1",
                                    Datafishprintfak = "1",
                                    datamaxfakid1 = str10,
                                    Datachecknes = str24,
                                    DataorderID = str10,
                                    Datafrmcomsale = "1",
                                    Datactmcheck = text
                                };
                                if (this.chkbox_direct.Checked)
                                {
                                    cash.ShowDialog();
                                    base.Close();
                                }
                                else
                                {
                                    cash.Show();
                                }
                            }
                            if (!this.chkbox_Payment.Checked)
                            {
                                string str25 = "3";
                                string str26 = "بابت فاکتور شماره " + str10 + " شامل فروش قطعه/کالا به  " + str6 + " در تاریخ " + this.txt_Date.GetText("yyyy/MM/dd");
                                string str27 = "1";
                                Frm_SbtDCash cash3 = new Frm_SbtDCash {
                                    String_0 = num.ToString(),
                                    String_1 = str6,
                                    DataCost = str9,
                                    DataFor = str26,
                                    Datatyped = str25,
                                    Datachecknes = str27,
                                    DataorderID = str10,
                                    Datafrmcomsale = "1",
                                    Datactmcheck = text,
                                    Datafishprintfak = "1",
                                    datamaxfakid1 = str10
                                };
                                if (this.chkbox_direct.Checked)
                                {
                                    cash3.ShowDialog();
                                    base.Close();
                                }
                                else
                                {
                                    cash3.Show();
                                }
                            }
                        }
                        catch (Exception exception2)
                        {
                            MessageBox.Show(exception2.Message + "خطا- وجه دریافتی بابت این فاکتور را به صورت دستی به صندوق اضافه نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                    catch (Exception exception3)
                    {
                        this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str5);
                        MessageBox.Show(exception3.Message + "خطا- برای چاپ فاکتور به قسمت جستجوی فاکتورها مراجعه کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    goto Label_1944;
                Label_17C2:
                    this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                    MessageBox.Show(string.Concat(new object[] { "موجودی کالای ردیف ", num5, "با کد", num4, "،کمتر از تعداد اضافه شده برای فروش می باشد لطفا کالای مورد نظر را از لیست فاکتور فروش حذف نمایید(پیشنهاد می شود از ثبت این فاکتور صرفه نظر کرده و خارج شوید و سپس مجددا برای ثبت فاکتور اقدام نمایید).ممکن است کاربر دیگری در شبکه کالای مورد نظر را به فروش رسانده باشد" }));
                    connection.Close();
                    return;
                }
                catch (Exception exception4)
                {
                    string str28 = "";
                    this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str28);
                    try
                    {
                        if (transaction != null)
                        {
                            transaction.Rollback();
                        }
                    }
                    catch
                    {
                    }
                    connection.Close();
                    MessageBox.Show(exception4.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                    this.btn_Sabt.Enabled = true;
                    this.btn_Enseraf.Enabled = true;
                    this.radDropDownList2.Text = "";
                    return;
                }
            }
            catch (Exception exception5)
            {
                string str29 = "";
                this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str29);
                try
                {
                    if (transaction != null)
                    {
                        transaction.Rollback();
                    }
                }
                catch
                {
                }
                connection.Close();
                MessageBox.Show(exception5.Message + "خطا-پردازش انجام نشد-مجددا تلاش نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1);
                this.btn_Sabt.Enabled = true;
                this.btn_Enseraf.Enabled = true;
                this.radDropDownList2.Text = "";
                return;
            }
        Label_1944:
            this.bool_0 = false;
            this.string_0 = "";
            this.txt_takhfif.Text = "0";
            this.btn_Sabt.Enabled = true;
            this.btn_Enseraf.Enabled = true;
            this.radDropDownList2.Text = "";
            this.dgv_SalesCom.Rows.Clear();
            this.txt_ComCost.Text = "0";
            this.txt_Component.Text = "";
            this.txt_Count.Text = "1";
            this.chkbox_Payment.Checked = true;
            this.btn_Delete.Enabled = false;
            this.btn_Nasb.Enabled = true;
            this.txt_Nasb.Enabled = true;
            if (this.chkbox_direct.Checked)
            {
                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Directprint2", "1");
            }
            else
            {
                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Directprint2", "0");
            }
            this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
            this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
            this.dgv_Com.ClearSelection();
            this.dgv_Com.Refresh();
            try
            {
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
            this.comboBox1.Text = null;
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
            try
            {
                this.dgv_SalesCom.ClearSelection();
                this.double_0 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void dgv_Com_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.dgv_SalesCom.ClearSelection();
                    this.double_0 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void dgv_Com_DoubleClick(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه/کالا مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Count.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.txt_Count.Focus();
            }
            else if (int.Parse(this.txt_Count.Text) <= 0)
            {
                MessageBox.Show("تعداد قطعه/کالا مورد نیاز باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    int num = System.Convert.ToInt32(this.dgv_Com.CurrentRow.Cells[1].Value);
                    int num2 = int.Parse(System.Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value)) - int.Parse(this.txt_Count.Text);
                    int num3 = System.Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component where ID =" + num));
                    if (num2 < 0)
                    {
                        MessageBox.Show("تعداد موجود این قطعه/کالا 0 عدد می باشد.موجودی این کالا برای فروش کافی نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else if (num3 <= 0)
                    {
                        MessageBox.Show("این کالا توسط کاربر دیگری در شبکه فروخته شده است و تعداد موجود فعلی آن در بانک اطلاعاتی 0 عدد میباشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                        this.dgv_Com.ClearSelection();
                        this.dgv_Com.Refresh();
                    }
                    else
                    {
                        this.dgv_Com.Focus();
                        double num4 = this.double_0 * System.Convert.ToDouble(this.txt_Count.Text);
                        this.dgv_SalesCom.Rows.Add();
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[2].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[6].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = System.Convert.ToString(num4);
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = num2;
                        this.dgv_Com.ClearSelection();
                        this.dgv_Com.Refresh();
                        double num5 = 0.0;
                        for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
                        {
                            if (this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString() != "")
                            {
                                num5 += System.Convert.ToDouble(this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString());
                            }
                        }
                        this.txt_ComCost.Text = num5.ToString();
                    }
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است لطفا برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void dgv_Com_Enter(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.double_0 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[6].Value.ToString());
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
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

        private void dgv_SalesCom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            double num = System.Convert.ToDouble(this.dgv_SalesCom.Rows[this.dgv_SalesCom.CurrentRow.Index].Cells[3].Value);
            double num3 = System.Convert.ToDouble(this.dgv_SalesCom.Rows[this.dgv_SalesCom.CurrentRow.Index].Cells[4].Value) * num;
            this.dgv_SalesCom.Rows[this.dgv_SalesCom.CurrentRow.Index].Cells[6].Value = num3;
            double num4 = 0.0;
            for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
            {
                if (this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString() != "")
                {
                    num4 += System.Convert.ToDouble(this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString());
                }
            }
            this.txt_ComCost.Text = num4.ToString();
        }

        private void dgv_SalesCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                this.dgv_SalesCom.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void dgv_SalesCom_DoubleClick(object sender, EventArgs e)
        {
        }

        private void dgv_SalesCom_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_SalesCom_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_SalesCom.Focus();
            }
        }

        private void dgv_SalesCom_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                if (this.dgv_SalesCom.RowCount > 0)
                {
                    this.dgv_SalesCom.FirstDisplayedScrollingRowIndex = this.dgv_SalesCom.RowCount - 1;
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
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

        private void Frm_SalesCom_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
            try
            {
                if ((e.KeyCode == Keys.F4) && e.Alt)
                {
                    if (this.dgv_SalesCom.RowCount > 0)
                    {
                        e.SuppressKeyPress = true;
                        MessageBox.Show("برای خارج شدن دکمه انصراف را بزنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                    else
                    {
                        base.Close();
                    }
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void Frm_SalesCom_Load(object sender, EventArgs e)
        {
            this.txt_Nasb.MaxLength = 0x13;
            this.txt_takhfif.MaxLength = 0x13;
            try
            {
                SqlCommand command = new SqlCommand("SELECT * FROM Customers ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table = new DataTable();
                DataTable table2 = new DataTable();
                table2.Columns.Add("ID", typeof(string));
                table2.Columns.Add("FName", typeof(string));
                table2.Columns.Add("LName", typeof(string));
                table2.Columns.Add("TPhone", typeof(string));
                table2.Columns.Add("FullName", typeof(string));
                table.Load(command.ExecuteReader());
                foreach (DataRow row in table.Rows)
                {
                    DataRow row2 = table2.NewRow();
                    row2["ID"] = row["ID"].ToString();
                    row2["FName"] = row["FName"].ToString();
                    row2["LName"] = row["LName"].ToString();
                    row2["TPhone"] = row["TPhone"].ToString();
                    row2["FullName"] = row["FName"].ToString() + " " + row["LName"].ToString() + "-" + row["TPhone"].ToString();
                    table2.Rows.Add(row2);
                }
                this.sqlConnection_0.Close();
                this.radDropDownList2.DataSource = null;
                this.radDropDownList2.DataSource = table2;
                this.radDropDownList2.DisplayMember = "FullName";
                this.radDropDownList2.ValueMember = "ID";
                this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
                this.dgv_Com.Sort(this.dgv_Com.Columns[1], ListSortDirection.Ascending);
                this.dgv_Com.ClearSelection();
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
                string str4 = "";
                try
                {
                    str4 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "directprint2").ToString();
                }
                catch
                {
                }
                if (str4 == "1")
                {
                    this.chkbox_direct.Checked = true;
                }
                else
                {
                    this.chkbox_direct.Checked = false;
                }
            }
            catch
            {
                MessageBox.Show("برنامه با مشکل مواجه شده است");
            }
            try
            {
                int num3 = 1;
                this.tovzihpishTableAdapter_0.Fill(this.n_hesabdataDataSet_0.tovzihpish);
                this.bindingSource_1.Filter = string.Format("Convert(ess_id, 'System.String') LIKE '%" + num3.ToString() + "%' ", new object[0]);
                SqlCommand command2 = new SqlCommand("SELECT * FROM tovzihpish where ess_id Like '" + num3 + "' ", this.sqlConnection_0) {
                    Connection = this.sqlConnection_0
                };
                this.sqlConnection_0.Open();
                DataTable table3 = new DataTable();
                table3.Load(command2.ExecuteReader());
                this.sqlConnection_0.Close();
                this.txt_Description.DataSource = null;
                this.txt_Description.DataSource = table3;
                this.txt_Description.DisplayMember = "sharh";
                this.txt_Description.ValueMember = "ID";
                this.txt_Description.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                this.txt_Description.Text = null;
            }
            catch
            {
            }
            this.radDropDownList2.Text = null;
            this.class2_0.method_3("SELECT Groupname FROM Comgroup", this.comboBox1);
            this.comboBox1.Items.AddRange(new string[] { "تمامی قطعات" });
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_SalesCom));
            DataGridViewCellStyle style12 = new DataGridViewCellStyle();
            DataGridViewCellStyle style13 = new DataGridViewCellStyle();
            this.grpbox_Count = new GroupBox();
            this.pic_Unsert = new PictureBox();
            this.pic_Insert = new PictureBox();
            this.txt_Count = new System.Windows.Forms.TextBox();
            this.lbl_Count = new Label();
            this.grpbox_UsedCom = new GroupBox();
            this.btn_Delete = new RadButton();
            this.btn_Nasb = new RadButton();
            this.dgv_SalesCom = new DataGridView();
            this.radiff = new DataGridViewTextBoxColumn();
            this.ComIDf = new DataGridViewTextBoxColumn();
            this.ComNamef = new DataGridViewTextBoxColumn();
            this.ComCountf = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_0 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_1 = new DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn_2 = new DataGridViewTextBoxColumn();
            this.label4 = new Label();
            this.txt_Nasb = new System.Windows.Forms.TextBox();
            this.grpbox_Component = new GroupBox();
            this.label6 = new Label();
            this.add_comnew = new Button();
            this.comboBox1 = new ComboBox();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.dgv_Com = new DataGridView();
            this.Barcode = new DataGridViewTextBoxColumn();
            this.groupBox1 = new GroupBox();
            this.label8 = new Label();
            this.txt_Description = new RadDropDownList();
            this.txt_finalcost = new System.Windows.Forms.TextBox();
            this.radDropDownList2 = new RadDropDownList();
            this.label7 = new Label();
            this.txt_ctmname = new Label();
            this.txt_takhfif = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.txt_Date = new DateTimeSelector();
            this.btn_NewCtm = new RadButton();
            this.chkbox_Payment = new CheckBox();
            this.txt_ComCost = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.stiReport_0 = new StiReport();
            this.groupBox2 = new GroupBox();
            this.del_teladd = new CheckBox();
            this.chkbox_direct = new CheckBox();
            this.rdb_A5 = new RadioButton();
            this.rdb_A4 = new RadioButton();
            this.stiReport_1 = new StiReport();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.stiReport_2 = new StiReport();
            this.stiReport_3 = new StiReport();
            this.stiReport_4 = new StiReport();
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.n_hesabdataDataSet_0 = new n_hesabdataDataSet();
            this.tovzihpishTableAdapter_0 = new tovzihpishTableAdapter();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.dgv_tovzih = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.sharhDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.essidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.number1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.text1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.nfloat1DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.nfloat2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.richtext2DataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.delete_name = new CheckBox();
            this.delete_shoar = new CheckBox();
            this.delete_arm = new CheckBox();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.grpbox_Count.SuspendLayout();
            ((ISupportInitialize) this.pic_Unsert).BeginInit();
            ((ISupportInitialize) this.pic_Insert).BeginInit();
            this.grpbox_UsedCom.SuspendLayout();
            this.btn_Delete.BeginInit();
            this.btn_Nasb.BeginInit();
            ((ISupportInitialize) this.dgv_SalesCom).BeginInit();
            this.grpbox_Component.SuspendLayout();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            this.groupBox1.SuspendLayout();
            this.txt_Description.BeginInit();
            this.radDropDownList2.BeginInit();
            this.btn_NewCtm.BeginInit();
            this.groupBox2.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            this.tableLayoutPanel1.SuspendLayout();
            this.n_hesabdataDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.dgv_tovzih).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.grpbox_Count.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Count.Controls.Add(this.pic_Unsert);
            this.grpbox_Count.Controls.Add(this.pic_Insert);
            this.grpbox_Count.Controls.Add(this.txt_Count);
            this.grpbox_Count.Controls.Add(this.lbl_Count);
            this.grpbox_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Count.Location = new Point(410, 3);
            this.grpbox_Count.Name = "grpbox_Count";
            this.grpbox_Count.Size = new Size(0x53, 0x125);
            this.grpbox_Count.TabIndex = 3;
            this.grpbox_Count.TabStop = false;
            this.pic_Unsert.Anchor = AnchorStyles.Top;
            this.pic_Unsert.Cursor = Cursors.Hand;
            this.pic_Unsert.Image = Resources.smethod_25();
            this.pic_Unsert.Location = new Point(0x16, 0xb6);
            this.pic_Unsert.Name = "pic_Unsert";
            this.pic_Unsert.Size = new Size(0x23, 0x1c);
            this.pic_Unsert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Unsert.TabIndex = 5;
            this.pic_Unsert.TabStop = false;
            this.pic_Unsert.Click += new EventHandler(this.pic_Unsert_Click);
            this.pic_Insert.Anchor = AnchorStyles.Top;
            this.pic_Insert.Cursor = Cursors.Hand;
            this.pic_Insert.Image = Resources.smethod_12();
            this.pic_Insert.Location = new Point(0x16, 0x91);
            this.pic_Insert.Name = "pic_Insert";
            this.pic_Insert.Size = new Size(0x23, 0x1c);
            this.pic_Insert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Insert.TabIndex = 4;
            this.pic_Insert.TabStop = false;
            this.pic_Insert.Click += new EventHandler(this.pic_Insert_Click);
            this.txt_Count.Anchor = AnchorStyles.Top;
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(5, 0x6a);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.Size = new Size(0x22, 30);
            this.txt_Count.TabIndex = 4;
            this.txt_Count.Text = "1";
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Nasb_KeyPress);
            this.lbl_Count.Anchor = AnchorStyles.Top;
            this.lbl_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Count.Location = new Point(0x29, 110);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x23, 0x15);
            this.lbl_Count.TabIndex = 0;
            this.lbl_Count.Text = "تعداد";
            this.grpbox_UsedCom.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_UsedCom.Controls.Add(this.btn_Delete);
            this.grpbox_UsedCom.Controls.Add(this.btn_Nasb);
            this.grpbox_UsedCom.Controls.Add(this.dgv_SalesCom);
            this.grpbox_UsedCom.Controls.Add(this.label4);
            this.grpbox_UsedCom.Controls.Add(this.txt_Nasb);
            this.grpbox_UsedCom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_UsedCom.Location = new Point(3, 3);
            this.grpbox_UsedCom.Name = "grpbox_UsedCom";
            this.grpbox_UsedCom.Size = new Size(0x191, 0x125);
            this.grpbox_UsedCom.TabIndex = 5;
            this.grpbox_UsedCom.TabStop = false;
            this.grpbox_UsedCom.Text = "قطعه/کالای انتخابی برای فروش";
            this.btn_Delete.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_Delete.Cursor = Cursors.Hand;
            this.btn_Delete.Enabled = false;
            this.btn_Delete.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.btn_Delete.Location = new Point(7, 0x1b);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new Size(0x5b, 0x1b);
            this.btn_Delete.TabIndex = 0x20;
            this.btn_Delete.Text = "حذف اجرت نصب ";
            this.btn_Delete.Click += new EventHandler(this.btn_Delete_Click);
            this.btn_Nasb.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_Nasb.Cursor = Cursors.Hand;
            this.btn_Nasb.Font = new Font("B Mitra", 10f, FontStyle.Bold);
            this.btn_Nasb.Location = new Point(0x66, 0x1b);
            this.btn_Nasb.Name = "btn_Nasb";
            this.btn_Nasb.Size = new Size(0x58, 0x1b);
            this.btn_Nasb.TabIndex = 0x1f;
            this.btn_Nasb.Text = "افزودن به فاکتور";
            this.btn_Nasb.Click += new EventHandler(this.btn_Nasb_Click);
            this.dgv_SalesCom.AllowUserToAddRows = false;
            this.dgv_SalesCom.AllowUserToDeleteRows = false;
            this.dgv_SalesCom.AllowUserToResizeColumns = false;
            this.dgv_SalesCom.AllowUserToResizeRows = false;
            this.dgv_SalesCom.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_SalesCom.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_SalesCom.ColumnHeadersDefaultCellStyle = style;
            this.dgv_SalesCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_SalesCom.Columns.AddRange(new DataGridViewColumn[] { this.radiff, this.ComIDf, this.ComNamef, this.ComCountf, this.dataGridViewTextBoxColumn_0, this.dataGridViewTextBoxColumn_1, this.dataGridViewTextBoxColumn_2 });
            this.dgv_SalesCom.Cursor = Cursors.Default;
            this.dgv_SalesCom.EnableHeadersVisualStyles = false;
            this.dgv_SalesCom.Location = new Point(5, 0x3e);
            this.dgv_SalesCom.Name = "dgv_SalesCom";
            this.dgv_SalesCom.RowHeadersVisible = false;
            this.dgv_SalesCom.RowHeadersWidth = 20;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_SalesCom.RowsDefaultCellStyle = style2;
            this.dgv_SalesCom.RowTemplate.Height = 0x20;
            this.dgv_SalesCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_SalesCom.Size = new Size(390, 0xe1);
            this.dgv_SalesCom.TabIndex = 8;
            this.dgv_SalesCom.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_SalesCom_CellEndEdit);
            this.dgv_SalesCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_SalesCom_CellFormatting);
            this.dgv_SalesCom.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgv_SalesCom_RowsAdded);
            this.dgv_SalesCom.DoubleClick += new EventHandler(this.dgv_SalesCom_DoubleClick);
            this.dgv_SalesCom.MouseEnter += new EventHandler(this.dgv_SalesCom_MouseEnter);
            this.dgv_SalesCom.MouseUp += new MouseEventHandler(this.dgv_SalesCom_MouseUp);
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.radiff.DefaultCellStyle = style3;
            this.radiff.HeaderText = "ردیف";
            this.radiff.Name = "radiff";
            this.radiff.ReadOnly = true;
            this.radiff.Width = 40;
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComIDf.DefaultCellStyle = style4;
            this.ComIDf.HeaderText = "کد";
            this.ComIDf.Name = "ComIDf";
            this.ComIDf.ReadOnly = true;
            this.ComIDf.Width = 70;
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComNamef.DefaultCellStyle = style5;
            this.ComNamef.HeaderText = "نام کالا";
            this.ComNamef.Name = "ComNamef";
            this.ComNamef.ReadOnly = true;
            this.ComNamef.Width = 190;
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCountf.DefaultCellStyle = style6;
            this.ComCountf.HeaderText = "تعداد";
            this.ComCountf.Name = "ComCountf";
            this.ComCountf.ReadOnly = true;
            this.ComCountf.Width = 50;
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_0.DefaultCellStyle = style7;
            this.dataGridViewTextBoxColumn_0.HeaderText = "قیمت فروش";
            this.dataGridViewTextBoxColumn_0.Name = "ComPPricef";
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_1.DefaultCellStyle = style8;
            this.dataGridViewTextBoxColumn_1.HeaderText = "قیمت خرید";
            this.dataGridViewTextBoxColumn_1.Name = "ComSPricef";
            this.dataGridViewTextBoxColumn_1.ReadOnly = true;
            style9.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dataGridViewTextBoxColumn_2.DefaultCellStyle = style9;
            this.dataGridViewTextBoxColumn_2.HeaderText = "جمع کل";
            this.dataGridViewTextBoxColumn_2.Name = "ComTPPricef";
            this.dataGridViewTextBoxColumn_2.ReadOnly = true;
            this.dataGridViewTextBoxColumn_2.Width = 120;
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x144, 0x1d);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x44, 0x15);
            this.label4.TabIndex = 0x17;
            this.label4.Text = "اجرت نصب:";
            this.txt_Nasb.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Nasb.BackColor = SystemColors.Window;
            this.txt_Nasb.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Nasb.ForeColor = SystemColors.WindowText;
            this.txt_Nasb.Location = new Point(0xc3, 0x1a);
            this.txt_Nasb.Name = "txt_Nasb";
            this.txt_Nasb.RightToLeft = RightToLeft.No;
            this.txt_Nasb.Size = new Size(0x7d, 30);
            this.txt_Nasb.TabIndex = 6;
            this.txt_Nasb.Text = "0";
            this.txt_Nasb.TextAlign = HorizontalAlignment.Center;
            this.txt_Nasb.TextChanged += new EventHandler(this.txt_Nasb_TextChanged);
            this.txt_Nasb.KeyPress += new KeyPressEventHandler(this.txt_Nasb_KeyPress);
            this.grpbox_Component.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.grpbox_Component.Controls.Add(this.label6);
            this.grpbox_Component.Controls.Add(this.add_comnew);
            this.grpbox_Component.Controls.Add(this.comboBox1);
            this.grpbox_Component.Controls.Add(this.txt_Component);
            this.grpbox_Component.Controls.Add(this.dgv_Com);
            this.grpbox_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Component.Location = new Point(0x1f3, 3);
            this.grpbox_Component.Name = "grpbox_Component";
            this.grpbox_Component.Size = new Size(0x1e8, 0x125);
            this.grpbox_Component.TabIndex = 0;
            this.grpbox_Component.TabStop = false;
            this.grpbox_Component.Text = "انتخاب قطعه/کالا";
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x1b1, 0x1f);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x31, 0x15);
            this.label6.TabIndex = 0x3b;
            this.label6.Text = "جستجو:";
            this.add_comnew.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.add_comnew.Cursor = Cursors.Hand;
            this.add_comnew.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.add_comnew.Location = new Point(0xc3, 0x1d);
            this.add_comnew.Name = "add_comnew";
            this.add_comnew.Size = new Size(20, 0x1c);
            this.add_comnew.TabIndex = 0x3a;
            this.add_comnew.Text = "+";
            this.add_comnew.UseVisualStyleBackColor = true;
            this.add_comnew.Click += new EventHandler(this.add_comnew_Click);
            this.comboBox1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(2, 0x1d);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0xbb, 0x1d);
            this.comboBox1.TabIndex = 0x39;
            this.comboBox1.SelectedIndexChanged += new EventHandler(this.comboBox1_SelectedIndexChanged);
            this.txt_Component.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(220, 0x1d);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(210, 0x1c);
            this.txt_Component.TabIndex = 1;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.txt_Component_TextChanged);
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style10.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style10.BackColor = Color.PapayaWhip;
            style10.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style10.ForeColor = SystemColors.WindowText;
            style10.Padding = new Padding(0, 4, 0, 4);
            style10.SelectionBackColor = SystemColors.Highlight;
            style10.SelectionForeColor = SystemColors.HighlightText;
            style10.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style10;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.Barcode, this.iDDataGridViewTextBoxColumn, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(2, 0x42);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            this.dgv_Com.RowHeadersVisible = false;
            this.dgv_Com.RowHeadersWidth = 30;
            style11.BackColor = Color.Lavender;
            style11.Font = new Font("Tahoma", 9.25f);
            style11.SelectionBackColor = Color.Thistle;
            style11.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style11;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(480, 0xdd);
            this.dgv_Com.TabIndex = 2;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.dgv_Com_CellClick);
            this.dgv_Com.Click += new EventHandler(this.dgv_Com_Click);
            this.dgv_Com.DoubleClick += new EventHandler(this.dgv_Com_DoubleClick);
            this.dgv_Com.Enter += new EventHandler(this.dgv_Com_Enter);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.Barcode.DataPropertyName = "Barcode";
            this.Barcode.HeaderText = "بارکد";
            this.Barcode.Name = "Barcode";
            this.Barcode.ReadOnly = true;
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txt_Description);
            this.groupBox1.Controls.Add(this.txt_finalcost);
            this.groupBox1.Controls.Add(this.radDropDownList2);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txt_ctmname);
            this.groupBox1.Controls.Add(this.txt_takhfif);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.btn_NewCtm);
            this.groupBox1.Controls.Add(this.chkbox_Payment);
            this.groupBox1.Controls.Add(this.txt_ComCost);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(9, 0x133);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x3db, 0x91);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x36b, 0x71);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x3e, 0x15);
            this.label8.TabIndex = 0x42;
            this.label8.Text = "توضیحات:";
            this.txt_Description.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Description.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Description.AutoSize = false;
            this.txt_Description.BackColor = SystemColors.Control;
            this.txt_Description.Font = new Font("B Yekan", 10f);
            this.txt_Description.ForeColor = Color.Black;
            this.txt_Description.Location = new Point(9, 110);
            this.txt_Description.Name = "txt_Description";
            this.txt_Description.RightToLeft = RightToLeft.Yes;
            this.txt_Description.RootElement.Alignment = ContentAlignment.TopLeft;
            this.txt_Description.RootElement.AutoSize = false;
            this.txt_Description.RootElement.CanFocus = true;
            this.txt_Description.Size = new Size(0x35f, 0x1d);
            this.txt_Description.TabIndex = 0x41;
            this.txt_Description.Enter += new EventHandler(this.txt_Description_Enter);
            this.txt_finalcost.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_finalcost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_finalcost.Location = new Point(9, 0x3d);
            this.txt_finalcost.Name = "txt_finalcost";
            this.txt_finalcost.ReadOnly = true;
            this.txt_finalcost.Size = new Size(0x84, 30);
            this.txt_finalcost.TabIndex = 0x3f;
            this.txt_finalcost.TabStop = false;
            this.txt_finalcost.Text = "0";
            this.txt_finalcost.TextAlign = HorizontalAlignment.Center;
            this.txt_finalcost.TextChanged += new EventHandler(this.txt_finalcost_TextChanged);
            this.radDropDownList2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radDropDownList2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.radDropDownList2.AutoSize = false;
            this.radDropDownList2.BackColor = SystemColors.Control;
            this.radDropDownList2.Font = new Font("B Mitra", 11f, FontStyle.Bold);
            this.radDropDownList2.ForeColor = Color.Black;
            this.radDropDownList2.Location = new Point(0x260, 0x1b);
            this.radDropDownList2.Name = "radDropDownList2";
            this.radDropDownList2.RightToLeft = RightToLeft.Yes;
            this.radDropDownList2.RootElement.Alignment = ContentAlignment.TopLeft;
            this.radDropDownList2.RootElement.AutoSize = false;
            this.radDropDownList2.RootElement.CanFocus = true;
            this.radDropDownList2.Size = new Size(0x108, 0x20);
            this.radDropDownList2.TabIndex = 0x38;
            this.radDropDownList2.VisualListItemFormatting += new VisualListItemFormattingEventHandler(this.radDropDownList2_VisualListItemFormatting);
            this.radDropDownList2.Enter += new EventHandler(this.radDropDownList2_Enter);
            this.label7.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x90, 0x40);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x66, 0x15);
            this.label7.TabIndex = 0x40;
            this.label7.Text = "مبلغ قابل پرداخت:";
            this.txt_ctmname.BackColor = Color.FromArgb(0xff, 230, 0xff);
            this.txt_ctmname.BorderStyle = BorderStyle.FixedSingle;
            this.txt_ctmname.Cursor = Cursors.Hand;
            this.txt_ctmname.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ctmname.ForeColor = Color.Black;
            this.txt_ctmname.Location = new Point(0x26a, 0x1b);
            this.txt_ctmname.Name = "txt_ctmname";
            this.txt_ctmname.Size = new Size(0xf2, 0x20);
            this.txt_ctmname.TabIndex = 0x35;
            this.txt_ctmname.Text = "انتخاب مشتری(کلیک کنید)";
            this.txt_ctmname.TextAlign = ContentAlignment.MiddleCenter;
            this.txt_ctmname.Visible = false;
            this.txt_ctmname.Click += new EventHandler(this.txt_ctmname_Click);
            this.txt_takhfif.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_takhfif.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_takhfif.Location = new Point(0xee, 0x17);
            this.txt_takhfif.Name = "txt_takhfif";
            this.txt_takhfif.Size = new Size(0x84, 30);
            this.txt_takhfif.TabIndex = 0x3d;
            this.txt_takhfif.TabStop = false;
            this.txt_takhfif.Text = "0";
            this.txt_takhfif.TextAlign = HorizontalAlignment.Center;
            this.txt_takhfif.TextChanged += new EventHandler(this.txt_takhfif_TextChanged);
            this.label5.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x175, 0x1a);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x33, 0x15);
            this.label5.TabIndex = 0x3e;
            this.label5.Text = "تخفیف:";
            this.txt_Date.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x1f1, 0x41);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x84, 0x1d);
            this.txt_Date.TabIndex = 0x2e;
            this.txt_Date.UsePersianFormat = true;
            this.btn_NewCtm.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_NewCtm.Cursor = Cursors.Hand;
            this.btn_NewCtm.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_NewCtm.Location = new Point(0x1f2, 0x1c);
            this.btn_NewCtm.Name = "btn_NewCtm";
            this.btn_NewCtm.Size = new Size(0x68, 0x1f);
            this.btn_NewCtm.TabIndex = 11;
            this.btn_NewCtm.Text = "ثبت مشتری جدید";
            this.btn_NewCtm.Click += new EventHandler(this.btn_NewCtm_Click);
            this.chkbox_Payment.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.chkbox_Payment.AutoSize = true;
            this.chkbox_Payment.Checked = true;
            this.chkbox_Payment.CheckState = CheckState.Checked;
            this.chkbox_Payment.Location = new Point(0x114, 0x42);
            this.chkbox_Payment.Name = "chkbox_Payment";
            this.chkbox_Payment.Size = new Size(0x5e, 0x19);
            this.chkbox_Payment.TabIndex = 12;
            this.chkbox_Payment.Text = "پرداخت نقدی";
            this.chkbox_Payment.UseVisualStyleBackColor = true;
            this.chkbox_Payment.Visible = false;
            this.txt_ComCost.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.txt_ComCost.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ComCost.Location = new Point(9, 0x17);
            this.txt_ComCost.Name = "txt_ComCost";
            this.txt_ComCost.ReadOnly = true;
            this.txt_ComCost.Size = new Size(0x84, 30);
            this.txt_ComCost.TabIndex = 10;
            this.txt_ComCost.TabStop = false;
            this.txt_ComCost.Text = "0";
            this.txt_ComCost.TextAlign = HorizontalAlignment.Center;
            this.txt_ComCost.TextChanged += new EventHandler(this.txt_ComCost_TextChanged);
            this.label3.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x90, 0x1a);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x33, 0x15);
            this.label3.TabIndex = 11;
            this.label3.Text = "جمع کل:";
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x278, 0x45);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x27, 0x15);
            this.label2.TabIndex = 7;
            this.label2.Text = "تاریخ:";
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x36e, 0x20);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x55, 0x15);
            this.label1.TabIndex = 6;
            this.label1.Text = "انتخاب مشتری:";
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "10de5fc886324687a0cb188cbee7bc78";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.stiReport_0.Printed += new EventHandler(this.stiReport_0_Printed);
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom;
            this.groupBox2.Controls.Add(this.delete_arm);
            this.groupBox2.Controls.Add(this.delete_shoar);
            this.groupBox2.Controls.Add(this.delete_name);
            this.groupBox2.Controls.Add(this.del_teladd);
            this.groupBox2.Controls.Add(this.chkbox_direct);
            this.groupBox2.Controls.Add(this.rdb_A5);
            this.groupBox2.Controls.Add(this.rdb_A4);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(0xf7, 0x1ca);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x2ec, 0x31);
            this.groupBox2.TabIndex = 13;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "تنظیمات چاپ";
            this.del_teladd.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.del_teladd.AutoSize = true;
            this.del_teladd.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.del_teladd.Location = new Point(630, 0x15);
            this.del_teladd.Name = "del_teladd";
            this.del_teladd.Size = new Size(0x70, 0x16);
            this.del_teladd.TabIndex = 0x20;
            this.del_teladd.Text = "حذف آدرس و تلفن";
            this.del_teladd.UseVisualStyleBackColor = true;
            this.chkbox_direct.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.chkbox_direct.AutoSize = true;
            this.chkbox_direct.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chkbox_direct.Location = new Point(0x9c, 0x15);
            this.chkbox_direct.Name = "chkbox_direct";
            this.chkbox_direct.Size = new Size(0xa8, 0x16);
            this.chkbox_direct.TabIndex = 0x1f;
            this.chkbox_direct.Text = "چاپ مستقیم(بدون پیش نمایش)";
            this.chkbox_direct.UseVisualStyleBackColor = true;
            this.rdb_A5.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Checked = true;
            this.rdb_A5.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x51, 0x15);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(0x45, 0x16);
            this.rdb_A5.TabIndex = 14;
            this.rdb_A5.TabStop = true;
            this.rdb_A5.Text = "صفحه A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.rdb_A4.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.rdb_A4.AutoSize = true;
            this.rdb_A4.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.rdb_A4.Location = new Point(7, 0x15);
            this.rdb_A4.Name = "rdb_A4";
            this.rdb_A4.Size = new Size(0x45, 0x16);
            this.rdb_A4.TabIndex = 15;
            this.rdb_A4.Text = "صفحه A4";
            this.rdb_A4.UseVisualStyleBackColor = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_1.ReportGuid = "0ec107f23d6e4dda8efe81b3baaee6be";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.btn_Enseraf.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(9, 0x1d8);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x11;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x62, 0x1d8);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 0x10;
            this.btn_Sabt.Text = "ثبت فاکتور";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_2.ReportGuid = "e17104ad7e9146cb8264ada5316acf68";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportDataSources.Add(this.DatabaseDataSet_1);
            this.stiReport_3.ReportGuid = "6e299f9d747c4b1fb48cf3e1472e0630";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.stiReport_4.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_4.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_4.ReportAlias = "Report";
            this.stiReport_4.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_4.ReportGuid = "fb22832e52844d8f848ee4bd0ad3a770";
            this.stiReport_4.ReportName = "Report";
            this.stiReport_4.ReportSource = manager.GetString("stiReport5.ReportSource");
            this.stiReport_4.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_4.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_4.UseProgressInThread = false;
            this.tableLayoutPanel1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49.95025f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 9.054727f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 41.09453f));
            this.tableLayoutPanel1.Controls.Add(this.grpbox_Component, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpbox_UsedCom, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.grpbox_Count, 1, 0);
            this.tableLayoutPanel1.Location = new Point(7, 6);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            this.tableLayoutPanel1.Size = new Size(990, 0x12b);
            this.tableLayoutPanel1.TabIndex = 0x12;
            this.n_hesabdataDataSet_0.DataSetName = "n_hesabdataDataSet";
            this.n_hesabdataDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.tovzihpishTableAdapter_0.ClearBeforeFill = true;
            this.bindingSource_1.DataMember = "tovzihpish";
            this.bindingSource_1.DataSource = this.n_hesabdataDataSet_0;
            this.dgv_tovzih.AllowUserToAddRows = false;
            this.dgv_tovzih.AllowUserToDeleteRows = false;
            this.dgv_tovzih.AutoGenerateColumns = false;
            this.dgv_tovzih.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_tovzih.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.sharhDataGridViewTextBoxColumn, this.essidDataGridViewTextBoxColumn, this.number1DataGridViewTextBoxColumn, this.text1DataGridViewTextBoxColumn, this.nfloat1DataGridViewTextBoxColumn, this.nfloat2DataGridViewTextBoxColumn, this.richtext2DataGridViewTextBoxColumn });
            this.dgv_tovzih.DataSource = this.bindingSource_1;
            this.dgv_tovzih.Location = new Point(0x1dd, 0x20e);
            this.dgv_tovzih.Name = "dgv_tovzih";
            this.dgv_tovzih.ReadOnly = true;
            this.dgv_tovzih.Size = new Size(0x3d, 0x8d);
            this.dgv_tovzih.TabIndex = 0x42;
            this.dgv_tovzih.Visible = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.sharhDataGridViewTextBoxColumn.DataPropertyName = "sharh";
            this.sharhDataGridViewTextBoxColumn.HeaderText = "sharh";
            this.sharhDataGridViewTextBoxColumn.Name = "sharhDataGridViewTextBoxColumn";
            this.sharhDataGridViewTextBoxColumn.ReadOnly = true;
            this.essidDataGridViewTextBoxColumn.DataPropertyName = "ess_id";
            this.essidDataGridViewTextBoxColumn.HeaderText = "ess_id";
            this.essidDataGridViewTextBoxColumn.Name = "essidDataGridViewTextBoxColumn";
            this.essidDataGridViewTextBoxColumn.ReadOnly = true;
            this.number1DataGridViewTextBoxColumn.DataPropertyName = "number1";
            this.number1DataGridViewTextBoxColumn.HeaderText = "number1";
            this.number1DataGridViewTextBoxColumn.Name = "number1DataGridViewTextBoxColumn";
            this.number1DataGridViewTextBoxColumn.ReadOnly = true;
            this.text1DataGridViewTextBoxColumn.DataPropertyName = "text1";
            this.text1DataGridViewTextBoxColumn.HeaderText = "text1";
            this.text1DataGridViewTextBoxColumn.Name = "text1DataGridViewTextBoxColumn";
            this.text1DataGridViewTextBoxColumn.ReadOnly = true;
            this.nfloat1DataGridViewTextBoxColumn.DataPropertyName = "nfloat1";
            this.nfloat1DataGridViewTextBoxColumn.HeaderText = "nfloat1";
            this.nfloat1DataGridViewTextBoxColumn.Name = "nfloat1DataGridViewTextBoxColumn";
            this.nfloat1DataGridViewTextBoxColumn.ReadOnly = true;
            this.nfloat2DataGridViewTextBoxColumn.DataPropertyName = "nfloat2";
            this.nfloat2DataGridViewTextBoxColumn.HeaderText = "nfloat2";
            this.nfloat2DataGridViewTextBoxColumn.Name = "nfloat2DataGridViewTextBoxColumn";
            this.nfloat2DataGridViewTextBoxColumn.ReadOnly = true;
            this.richtext2DataGridViewTextBoxColumn.DataPropertyName = "Richtext2";
            this.richtext2DataGridViewTextBoxColumn.HeaderText = "Richtext2";
            this.richtext2DataGridViewTextBoxColumn.Name = "richtext2DataGridViewTextBoxColumn";
            this.richtext2DataGridViewTextBoxColumn.ReadOnly = true;
            this.delete_name.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.delete_name.AutoSize = true;
            this.delete_name.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.delete_name.Location = new Point(0x205, 0x15);
            this.delete_name.Name = "delete_name";
            this.delete_name.Size = new Size(0x6a, 0x16);
            this.delete_name.TabIndex = 0x21;
            this.delete_name.Text = "حذف نام فروشگاه";
            this.delete_name.UseVisualStyleBackColor = true;
            this.delete_shoar.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.delete_shoar.AutoSize = true;
            this.delete_shoar.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.delete_shoar.Location = new Point(0x1b4, 0x15);
            this.delete_shoar.Name = "delete_shoar";
            this.delete_shoar.Size = new Size(0x4a, 0x16);
            this.delete_shoar.TabIndex = 0x22;
            this.delete_shoar.Text = "حذف شعار";
            this.delete_shoar.UseVisualStyleBackColor = true;
            this.delete_arm.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.delete_arm.AutoSize = true;
            this.delete_arm.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.delete_arm.Location = new Point(0x169, 0x15);
            this.delete_arm.Name = "delete_arm";
            this.delete_arm.Size = new Size(0x44, 0x16);
            this.delete_arm.TabIndex = 0x23;
            this.delete_arm.Text = "حذف آرم";
            this.delete_arm.UseVisualStyleBackColor = true;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            style12.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn.DefaultCellStyle = style12;
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 50;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comNameDataGridViewTextBoxColumn.DefaultCellStyle = style13;
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام کالا";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 250;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.Width = 40;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.Width = 0x55;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.comPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceDataGridViewTextBoxColumn.Width = 90;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            this.comPDateDataGridViewTextBoxColumn.HeaderText = "تاریخ خرید";
            this.comPDateDataGridViewTextBoxColumn.Name = "comPDateDataGridViewTextBoxColumn";
            this.comPDateDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPDateDataGridViewTextBoxColumn.Width = 90;
            this.bindingSource_0.DataMember = "Component";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_2.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_2.Name = "DatabaseDataSet";
            this.DatabaseDataSet_3.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_3.Name = "DatabaseDataSet";
            this.DatabaseDataSet_4.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_4.Name = "DatabaseDataSet";
            this.DatabaseDataSet_5.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_5.Name = "DatabaseDataSet";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x3ec, 0x200);
            base.Controls.Add(this.dgv_tovzih);
            base.Controls.Add(this.tableLayoutPanel1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.groupBox1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Frm_SalesCom";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "فروش قطعه/کالا";
            base.Load += new EventHandler(this.Frm_SalesCom_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_SalesCom_KeyDown);
            this.grpbox_Count.ResumeLayout(false);
            this.grpbox_Count.PerformLayout();
            ((ISupportInitialize) this.pic_Unsert).EndInit();
            ((ISupportInitialize) this.pic_Insert).EndInit();
            this.grpbox_UsedCom.ResumeLayout(false);
            this.grpbox_UsedCom.PerformLayout();
            this.btn_Delete.EndInit();
            this.btn_Nasb.EndInit();
            ((ISupportInitialize) this.dgv_SalesCom).EndInit();
            this.grpbox_Component.ResumeLayout(false);
            this.grpbox_Component.PerformLayout();
            ((ISupportInitialize) this.dgv_Com).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.txt_Description.EndInit();
            this.radDropDownList2.EndInit();
            this.btn_NewCtm.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.n_hesabdataDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.dgv_tovzih).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void method_1(object sender, MouseEventArgs e)
        {
        }

        private void method_2(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void pic_Insert_Click(object sender, EventArgs e)
        {
            if (this.dgv_Com.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه/کالا مورد نظر را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Count.Text == "")
            {
                MessageBox.Show("لطفا تعداد قطعه/کالا را وارد نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.txt_Count.Focus();
            }
            else if (int.Parse(this.txt_Count.Text) <= 0)
            {
                MessageBox.Show("تعداد قطعه/کالا مورد نیاز باید بیشتر از 0 باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    int num = System.Convert.ToInt32(this.dgv_Com.CurrentRow.Cells[1].Value);
                    int num2 = int.Parse(System.Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value)) - int.Parse(this.txt_Count.Text);
                    int num3 = System.Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component where ID =" + num));
                    if (num2 < 0)
                    {
                        MessageBox.Show("تعداد موجود این قطعه/کالا 0 عدد می باشد.موجودی این کالا برای فروش کافی نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else if (num3 <= 0)
                    {
                        MessageBox.Show("این کالا توسط کاربر دیگری در شبکه فروخته شده است و تعداد موجود فعلی آن در بانک اطلاعاتی 0 عدد میباشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                        this.dgv_Com.ClearSelection();
                        this.dgv_Com.Refresh();
                    }
                    else
                    {
                        this.dgv_Com.Focus();
                        double num4 = this.double_0 * System.Convert.ToDouble(this.txt_Count.Text);
                        this.dgv_SalesCom.Rows.Add();
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[2].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[6].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[5].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                        this.dgv_SalesCom.Rows[this.dgv_SalesCom.Rows.Count - 1].Cells[6].Value = System.Convert.ToString(num4);
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = num2;
                        this.dgv_Com.ClearSelection();
                        this.dgv_Com.Refresh();
                        double num5 = 0.0;
                        for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
                        {
                            if (this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString() != "")
                            {
                                num5 += System.Convert.ToDouble(this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString());
                            }
                        }
                        this.txt_ComCost.Text = num5.ToString();
                    }
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است لطفا برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void pic_Unsert_Click(object sender, EventArgs e)
        {
            if (this.dgv_SalesCom.SelectedRows.Count <= 0)
            {
                MessageBox.Show("لطفا قطعه مورد نظر برای برگرداندن را از لیست قطعات انتخابی برای فروش مشخص نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.dgv_SalesCom.CurrentRow.Cells[1].Value.ToString() == "0")
            {
                MessageBox.Show("شما ردیف اجرت تعمیر را انتخاب نموده اید.لطفا یکی از ردیف های قطعه یا کالا را انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                try
                {
                    string str = this.dgv_SalesCom.SelectedRows[0].Cells[1].Value.ToString();
                    this.dgv_Com.Focus();
                    this.txt_Component.Text = "";
                    this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '{0}'", str);
                    this.Refresh();
                    this.dgv_Com.CurrentCell = this.dgv_Com[0, 0];
                    this.dgv_Com.Rows[0].Selected = true;
                    int num = int.Parse(System.Convert.ToString(this.dgv_SalesCom.SelectedRows[0].Cells[3].Value)) + int.Parse(System.Convert.ToString(this.dgv_Com.SelectedRows[0].Cells[3].Value));
                    int num2 = System.Convert.ToInt32(this.dgv_SalesCom.CurrentRow.Cells[1].Value);
                    int num3 = System.Convert.ToInt32(this.class2_0.method_5("SELECT Com_Count FROM Component where ID =" + num2));
                    this.dgv_Com.SelectedRows[0].Cells[3].Value = num;
                    if (num3 <= 0)
                    {
                        this.dgv_Com.SelectedRows[0].Cells[3].Value = 0;
                    }
                    this.dgv_SalesCom.Rows.Remove(this.dgv_SalesCom.CurrentRow);
                    this.dgv_SalesCom.ClearSelection();
                    this.dgv_Com.ClearSelection();
                    this.dgv_Com.Refresh();
                    double num4 = 0.0;
                    for (int i = 0; i < this.dgv_SalesCom.Rows.Count; i++)
                    {
                        if (this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString() != "")
                        {
                            num4 += System.Convert.ToDouble(this.dgv_SalesCom.Rows[i].Cells[6].Value.ToString());
                        }
                    }
                    this.txt_ComCost.Text = num4.ToString();
                    str = "";
                    this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str);
                }
                catch
                {
                    string str2 = "";
                    this.bindingSource_0.Filter = string.Format(" Convert(ID, 'System.String') LIKE '%{0}%'", str2);
                    MessageBox.Show("برنامه با مشکل مواجه شده است لطفا یکبار برنامه را شروع مجدد کنید");
                }
            }
        }

        private void radDropDownList2_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.radDropDownList2_VisualListItemFormatting);
        }

        private void radDropDownList2_VisualListItemFormatting(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void stiReport_0_Printed(object sender, EventArgs e)
        {
            base.Close();
        }

        private void txt_ComCost_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_ComCost.Text != string.Empty)
                {
                    this.txt_ComCost.Text = string.Format("{0:N0}", double.Parse(this.txt_ComCost.Text.Replace(",", "")));
                    this.txt_ComCost.Select(this.txt_ComCost.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
            if (this.txt_takhfif.Text == "")
            {
                this.txt_takhfif.Text = "0";
            }
            double num = System.Convert.ToDouble(this.txt_takhfif.Text.Replace(",", string.Empty).Trim());
            this.txt_finalcost.Text = (System.Convert.ToDouble(this.txt_ComCost.Text.Replace(",", string.Empty).Trim()) - num).ToString();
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

        private void txt_ctmname_Click(object sender, EventArgs e)
        {
            Class1.string_1 = "NO";
            new Frm_Selectctm().ShowDialog();
            if (Class1.string_2 != "")
            {
                this.txt_ctmname.Text = Class1.string_2;
            }
        }

        private void txt_Description_Enter(object sender, EventArgs e)
        {
            this.txt_Description.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.method_2);
        }

        private void txt_finalcost_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_finalcost.Text != string.Empty)
                {
                    this.txt_finalcost.Text = string.Format("{0:N0}", double.Parse(this.txt_finalcost.Text.Replace(",", "")));
                    this.txt_finalcost.Select(this.txt_finalcost.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_Nasb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Nasb_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_Nasb.Text != string.Empty)
                {
                    this.txt_Nasb.Text = string.Format("{0:N0}", double.Parse(this.txt_Nasb.Text.Replace(",", "")));
                    this.txt_Nasb.Select(this.txt_Nasb.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void txt_takhfif_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_takhfif.Text != string.Empty)
                {
                    this.txt_takhfif.Text = string.Format("{0:N0}", double.Parse(this.txt_takhfif.Text.Replace(",", "")));
                    this.txt_takhfif.Select(this.txt_takhfif.TextLength, 0);
                }
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
            if (this.txt_takhfif.Text == "")
            {
                this.txt_takhfif.Text = "0";
            }
            double num = System.Convert.ToDouble(this.txt_takhfif.Text.Replace(",", string.Empty).Trim());
            this.txt_finalcost.Text = (System.Convert.ToDouble(this.txt_ComCost.Text.Replace(",", string.Empty).Trim()) - num).ToString();
        }
    }
}

