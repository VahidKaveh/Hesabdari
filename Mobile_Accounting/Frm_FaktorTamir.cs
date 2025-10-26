namespace Mobile_Accounting
{
    using Atf.UI;
    using DevComponents.DotNetBar;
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
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using TakHesab.Properties;
    using Telerik.WinControls.UI;

    public class Frm_FaktorTamir : Form
    {
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private RadButton btn_add1;
        private RadButton btn_add2;
        private RadButton btn_addnewcom;
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private RadButton btn_service;
        private Class2 class2_0;
        private DataGridViewTextBoxColumn ComCost;
        private DataGridViewTextBoxColumn ComCount;
        private DataGridViewTextBoxColumn comCountDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn ComID;
        private DataGridViewTextBoxColumn ComName;
        private DataGridViewTextBoxColumn comNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comPDateDataGridViewTextBoxColumn;
        private ComponentTableAdapter componentTableAdapter_0;
        private DataGridViewTextBoxColumn comPPriceDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comShopDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn comSPriceDataGridViewTextBoxColumn;
        private CustomersTableAdapter customersTableAdapter_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private DataGridView dgv_Com;
        private DataGridView dgv_UsedCom;
        private double double_0;
        private Font font_0;
        private GroupBox groupBox1;
        private GroupBox grpbox_Component;
        private GroupBox grpbox_Count;
        private GroupBox grpbox_NotRepaired;
        private GroupBox grpbox_Sbtrepaire;
        private GroupBox grpbox_UsedCom;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private int int_0;
        private string ItWmpjxIqT;
        private DataGridViewTextBoxColumn jpprice;
        private Label label1;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private LabelX labelX1;
        private Label lbl_Count;
        private System.Windows.Forms.TextBox lblmakhfiCom;
        private RadButton pbeOakTvik;
        private PictureBox pic_Insert;
        private PictureBox pic_Unsert;
        private PictureBox pictureBox1;
        private RadDropDownList radDropDownList2;
        private DataGridViewTextBoxColumn Radif;
        private RadioButton rdba6;
        private SqlConnection sqlConnection_0;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private StiReport stiReport_2;
        private StiReport stiReport_3;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox txt_Component;
        private System.Windows.Forms.TextBox txt_Count;
        private System.Windows.Forms.TextBox txt_countnewcom;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_namenewcom;
        private System.Windows.Forms.TextBox txt_Nasb;
        private System.Windows.Forms.TextBox txt_Ojrat;
        private System.Windows.Forms.TextBox txt_purchnewcom;
        private System.Windows.Forms.TextBox txt_service;

        public Frm_FaktorTamir()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.font_0 = new Font("B Yekan", 10f);
            this.InitializeComponent();
        }

        private void bnOmrfIcNP(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.dgv_UsedCom.ClearSelection();
                this.double_0 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_add1_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.txt_Ojrat.Text.Replace(",", string.Empty).Trim();
                this.dgv_UsedCom.Rows.Add();
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = "0";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = "اجرت تعمیر";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = "1";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = str;
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = str;
                double num = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                    {
                        num += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                    }
                }
                this.ItWmpjxIqT = num.ToString();
                this.textBox1.Text = this.ItWmpjxIqT;
                this.dgv_Com.ClearSelection();
                this.dgv_Com.Refresh();
            }
            catch
            {
                MessageBox.Show("خطای نامشخص-لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_add2_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.txt_Nasb.Text.Replace(",", string.Empty).Trim();
                this.dgv_UsedCom.Rows.Add();
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = "0";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = "اجرت نصب";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = "1";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = str;
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = str;
                double num = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                    {
                        num += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                    }
                }
                this.ItWmpjxIqT = num.ToString();
                this.textBox1.Text = this.ItWmpjxIqT;
                this.dgv_Com.ClearSelection();
                this.dgv_Com.Refresh();
            }
            catch
            {
                MessageBox.Show("خطای نامشخص-لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_addnewcom_Click(object sender, EventArgs e)
        {
            try
            {
                if ((((this.txt_countnewcom.Text == "") | (this.txt_countnewcom.Text == "0")) | (this.txt_purchnewcom.Text == "")) | (this.txt_purchnewcom.Text == "0"))
                {
                    MessageBox.Show("لطفا تعداد و قیمت فروش را مشخص نمایید");
                }
                else
                {
                    double num = System.Convert.ToDouble(this.txt_purchnewcom.Text.Replace(",", string.Empty).Trim());
                    double num2 = num * System.Convert.ToDouble(this.txt_countnewcom.Text);
                    this.dgv_UsedCom.Rows.Add();
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = "0";
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = this.txt_namenewcom.Text;
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_countnewcom.Text;
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = num;
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = num2;
                    double num3 = 0.0;
                    for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                    {
                        if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                        {
                            num3 += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                        }
                    }
                    this.ItWmpjxIqT = num3.ToString();
                    this.textBox1.Text = this.ItWmpjxIqT;
                    this.dgv_Com.ClearSelection();
                    this.txt_namenewcom.Text = "";
                    this.txt_countnewcom.Text = "0";
                    this.txt_purchnewcom.Text = "0";
                    this.dgv_Com.Refresh();
                }
            }
            catch
            {
                MessageBox.Show("خطای نامشخص-لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            int num = 0;
            try
            {
                if (this.radDropDownList2.Text == "")
                {
                    MessageBox.Show("لطفا مشتری مورد نظر را انتخاب کنید", "خطا", MessageBoxButtons.OK);
                }
                else if (!this.radDropDownList2.Text.Contains("-"))
                {
                    MessageBox.Show("لطفا مشتری موردنظر خود را مجددا از لیست انتخاب نمایید");
                }
                else
                {
                    if (this.textBox2.Text == "")
                    {
                        this.textBox2.Text = "0";
                    }
                    this.dgv_Com.Focus();
                    if (this.txt_Ojrat.Text == "")
                    {
                        MessageBox.Show("فیلد اجرت تعمیر خالی است.لطفا اصلاح نمایید.حداقل اجرت تعمیر 0 ریال می باشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.txt_Ojrat.Focus();
                    }
                    else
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
                        }
                        else
                        {
                            this.string_5 = this.class2_0.method_5("SELECT TPhone FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'");
                            this.string_6 = this.class2_0.method_5("SELECT Address FROM Customers where FName + ' ' + LName + '-' + TPhone= N'" + this.radDropDownList2.Text + "'");
                            this.radDropDownList2.Text = this.radDropDownList2.Text.Remove(this.radDropDownList2.Text.IndexOf('-'));
                            DataTable table = new DataTable();
                            table.Columns.Add("Radif");
                            table.Columns.Add("ComID");
                            table.Columns.Add("ComName");
                            table.Columns.Add("ComCount");
                            table.Columns.Add("ComCost");
                            table.Columns.Add("jpprice");
                            DataRow row = null;
                            foreach (DataGridViewRow row2 in (IEnumerable) this.dgv_UsedCom.Rows)
                            {
                                row = table.NewRow();
                                row["Radif"] = row2.Cells["Radif"].Value;
                                row["ComID"] = row2.Cells["ComID"].Value;
                                row["ComName"] = row2.Cells["ComName"].Value;
                                row["ComCount"] = row2.Cells["ComCount"].Value;
                                row["ComCost"] = row2.Cells["ComCost"].Value;
                                row["jpprice"] = row2.Cells["jpprice"].Value;
                                table.Rows.Add(row);
                            }
                            double num2 = System.Convert.ToDouble(this.textBox1.Text.Replace(",", string.Empty).Trim());
                            double num3 = System.Convert.ToDouble(this.textBox2.Text.Replace(",", string.Empty).Trim());
                            double num4 = num2 - num3;
                            this.textBox4.Text = num4.ToString();
                            if ((table != null) && (table.Rows.Count > 0))
                            {
                                DataSet set = new DataSet();
                                set.Tables.Add(table);
                                SqlConnection connection = new SqlConnection {
                                    ConnectionString = Class2.string_1
                                };
                                string str = this.c15d(num4.ToString()) + " ریال";
                                this.stiReport_0.Load(Application.StartupPath + @"\Report.mrt");
                                (this.stiReport_0.GetComponentByName("Text8") as StiText).Text = this.string_4;
                                (this.stiReport_0.GetComponentByName("Text24") as StiText).Text = this.txt_Date.GetText("yyyy/MM/dd");
                                (this.stiReport_0.GetComponentByName("Text3") as StiText).Text = this.string_1;
                                (this.stiReport_0.GetComponentByName("Text28") as StiText).Text = this.string_1;
                                (this.stiReport_0.GetComponentByName("Text5") as StiText).Text = this.string_2;
                                (this.stiReport_0.GetComponentByName("Text7") as StiText).Text = this.string_3;
                                (this.stiReport_0.GetComponentByName("Text10") as StiText).Text = this.radDropDownList2.Text;
                                (this.stiReport_0.GetComponentByName("Text12") as StiText).Text = this.string_5;
                                (this.stiReport_0.GetComponentByName("Text14") as StiText).Text = this.string_6;
                                (this.stiReport_0.GetComponentByName("Text22") as StiText).Text = this.string_0;
                                (this.stiReport_0.GetComponentByName("Text53") as StiText).Text = this.textBox3.Text;
                                (this.stiReport_0.GetComponentByName("Image1") as StiImage).Image = this.pictureBox1.Image;
                                (this.stiReport_0.GetComponentByName("Image2") as StiImage).Image = this.pictureBox1.Image;
                                (this.stiReport_0.GetComponentByName("Text35") as StiText).Text = str;
                                (this.stiReport_0.GetComponentByName("Text38") as StiText).Text = this.textBox2.Text;
                                (this.stiReport_0.GetComponentByName("Text42") as StiText).Text = this.textBox4.Text;
                                this.stiReport_0.RegData(table);
                                new Class13.Class14().method_0("update Shop set Faktorshomar='" + this.int_0 + "' WHERE ID= 1 ");
                                this.dgv_UsedCom.Rows.Clear();
                                this.txt_Ojrat.Text = "0";
                                this.txt_Nasb.Text = "0";
                                this.txt_service.Text = "0";
                                this.textBox1.Text = "0";
                                this.textBox2.Text = "0";
                                this.textBox3.Text = "";
                                this.textBox4.Text = "0";
                                this.radDropDownList2.Text = null;
                                this.string_0 = this.class2_0.method_5("SELECT Faktorshomar FROM Shop where ID = 1");
                                this.int_0 = int.Parse(this.string_0) + 1;
                                this.stiReport_0.Show();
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
                                string str6 = "ثبت فاکتور از قسمت طراحی فاکتور با شماره " + ((int.Parse(this.string_0) + 1)).ToString();
                                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str4 + "', N'" + str5 + "', N'" + str6 + "' )");
                            }
                            if (table == null)
                            {
                                MessageBox.Show("Empety");
                            }
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("خطای نامشخص-لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void btn_Sbt_MouseEnter(object sender, EventArgs e)
        {
            this.dgv_Com.Focus();
        }

        private void btn_service_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.txt_service.Text.Replace(",", string.Empty).Trim();
                this.dgv_UsedCom.Rows.Add();
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = "0";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = "هزینه خدمات";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = "1";
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = str;
                this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = str;
                double num = 0.0;
                for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                {
                    if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                    {
                        num += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                    }
                }
                this.ItWmpjxIqT = num.ToString();
                this.textBox1.Text = this.ItWmpjxIqT;
                this.dgv_Com.ClearSelection();
                this.dgv_Com.Refresh();
            }
            catch
            {
                MessageBox.Show("خطای نامشخص-لطفا یک بار برنامه را شروع مجدد کنید");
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
                    str = str + " و";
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

        private void dgv_Com_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_Com.Rows.Count > 0)
                {
                    this.dgv_UsedCom.ClearSelection();
                    this.double_0 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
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
                    this.dgv_Com.Focus();
                    double num = this.double_0 * System.Convert.ToDouble(this.txt_Count.Text);
                    this.dgv_UsedCom.Rows.Add();
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[0].Value);
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = System.Convert.ToString(num);
                    this.dgv_Com.ClearSelection();
                    this.dgv_Com.Refresh();
                    double num2 = 0.0;
                    for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                    {
                        if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                        {
                            num2 += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                        }
                    }
                    this.ItWmpjxIqT = num2.ToString();
                    this.textBox1.Text = this.ItWmpjxIqT;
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
                    this.double_0 = System.Convert.ToDouble(this.dgv_Com.Rows[this.dgv_Com.CurrentRow.Index].Cells[5].Value.ToString());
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

        private void dgv_UsedCom_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgv_UsedCom_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                this.dgv_UsedCom.Rows[e.RowIndex].Cells[0].Value = e.RowIndex + 1;
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void dgv_UsedCom_DoubleClick(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_MouseEnter(object sender, EventArgs e)
        {
        }

        private void dgv_UsedCom_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                this.dgv_UsedCom.Focus();
            }
        }

        private void dgv_UsedCom_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                if (this.dgv_UsedCom.RowCount > 0)
                {
                    this.dgv_UsedCom.FirstDisplayedScrollingRowIndex = this.dgv_UsedCom.RowCount - 1;
                }
                this.dgv_UsedCom.ClearSelection();
                this.dgv_UsedCom.Refresh();
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است");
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

        private void Frm_FaktorTamir_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_FaktorTamir_Load(object sender, EventArgs e)
        {
            try
            {
                this.componentTableAdapter_0.Fill(this.databaseDataSet_0.Component);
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
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
                this.string_1 = this.class2_0.method_5("SELECT Shop_Name FROM Shop where ID = 1");
                this.string_2 = this.class2_0.method_5("SELECT Shop_Phone FROM Shop where ID = 1");
                this.string_3 = this.class2_0.method_5("SELECT Shop_Address FROM Shop where ID = 1");
                this.string_4 = this.class2_0.method_5("SELECT Shoar FROM Shop where ID = 1");
                this.string_0 = this.class2_0.method_5("SELECT Faktorshomar FROM Shop where ID = 1");
                this.int_0 = int.Parse(this.string_0) + 1;
                SqlConnection connection = new SqlConnection(Class2.string_1);
                try
                {
                    string str4 = this.class2_0.method_5("SELECT MAX(ID) FROM Sowtitasviri");
                    connection.Open();
                    SqlCommand command = new SqlCommand("select OLETasvir From Sowtitasviri where id = '" + str4 + "' ", connection);
                    byte[] buffer = null;
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            buffer = (byte[]) reader["OLETasvir"];
                        }
                    }
                    reader.Close();
                    MemoryStream stream = new MemoryStream(buffer);
                    this.pictureBox1.Image = System.Drawing.Image.FromStream(stream);
                    command.ExecuteNonQuery();
                    connection.Close();
                }
                catch
                {
                    connection.Close();
                }
                try
                {
                    SqlCommand command2 = new SqlCommand("SELECT * FROM Customers ", connection) {
                        Connection = connection
                    };
                    connection.Open();
                    DataTable table = new DataTable();
                    DataTable table2 = new DataTable();
                    table2.Columns.Add("ID", typeof(string));
                    table2.Columns.Add("FName", typeof(string));
                    table2.Columns.Add("LName", typeof(string));
                    table2.Columns.Add("TPhone", typeof(string));
                    table2.Columns.Add("FullName", typeof(string));
                    table.Load(command2.ExecuteReader());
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
                    connection.Close();
                    this.radDropDownList2.DataSource = null;
                    this.radDropDownList2.DataSource = table2;
                    this.radDropDownList2.DisplayMember = "FullName";
                    this.radDropDownList2.ValueMember = "ID";
                    this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.SuggestMode = SuggestMode.Contains;
                    this.radDropDownList2.Text = null;
                }
                catch
                {
                    MessageBox.Show("برنامه با مشکل مواجه شده است");
                }
                this.radDropDownList2.Focus();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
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
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_FaktorTamir));
            DataGridViewCellStyle style11 = new DataGridViewCellStyle();
            DataGridViewCellStyle style12 = new DataGridViewCellStyle();
            DataGridViewCellStyle style13 = new DataGridViewCellStyle();
            DataGridViewCellStyle style14 = new DataGridViewCellStyle();
            DataGridViewCellStyle style15 = new DataGridViewCellStyle();
            DataGridViewCellStyle style16 = new DataGridViewCellStyle();
            DataGridViewCellStyle style17 = new DataGridViewCellStyle();
            this.grpbox_NotRepaired = new GroupBox();
            this.labelX1 = new LabelX();
            this.label8 = new Label();
            this.grpbox_Sbtrepaire = new GroupBox();
            this.btn_addnewcom = new RadButton();
            this.label13 = new Label();
            this.txt_purchnewcom = new System.Windows.Forms.TextBox();
            this.label12 = new Label();
            this.txt_countnewcom = new System.Windows.Forms.TextBox();
            this.txt_namenewcom = new System.Windows.Forms.TextBox();
            this.label11 = new Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label4 = new Label();
            this.txt_Date = new DateTimeSelector();
            this.btn_service = new RadButton();
            this.txt_service = new System.Windows.Forms.TextBox();
            this.label6 = new Label();
            this.btn_add1 = new RadButton();
            this.btn_add2 = new RadButton();
            this.label2 = new Label();
            this.txt_Nasb = new System.Windows.Forms.TextBox();
            this.label1 = new Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txt_Ojrat = new System.Windows.Forms.TextBox();
            this.label3 = new Label();
            this.grpbox_Count = new GroupBox();
            this.pic_Unsert = new PictureBox();
            this.pic_Insert = new PictureBox();
            this.txt_Count = new System.Windows.Forms.TextBox();
            this.lbl_Count = new Label();
            this.grpbox_UsedCom = new GroupBox();
            this.dgv_UsedCom = new DataGridView();
            this.Radif = new DataGridViewTextBoxColumn();
            this.ComID = new DataGridViewTextBoxColumn();
            this.ComName = new DataGridViewTextBoxColumn();
            this.ComCount = new DataGridViewTextBoxColumn();
            this.ComCost = new DataGridViewTextBoxColumn();
            this.jpprice = new DataGridViewTextBoxColumn();
            this.grpbox_Component = new GroupBox();
            this.txt_Component = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.dgv_Com = new DataGridView();
            this.lblmakhfiCom = new System.Windows.Forms.TextBox();
            this.stiReport_0 = new StiReport();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.stiReport_1 = new StiReport();
            this.stiReport_2 = new StiReport();
            this.stiReport_3 = new StiReport();
            this.pictureBox1 = new PictureBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.rdba6 = new RadioButton();
            this.label9 = new Label();
            this.radDropDownList2 = new RadDropDownList();
            this.pbeOakTvik = new RadButton();
            this.label14 = new Label();
            this.groupBox1 = new GroupBox();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.comNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comCountDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comShopDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comSPriceDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.comPDateDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.componentTableAdapter_0 = new ComponentTableAdapter();
            this.customersTableAdapter_0 = new CustomersTableAdapter();
            this.grpbox_NotRepaired.SuspendLayout();
            this.grpbox_Sbtrepaire.SuspendLayout();
            this.btn_addnewcom.BeginInit();
            this.btn_service.BeginInit();
            this.btn_add1.BeginInit();
            this.btn_add2.BeginInit();
            this.grpbox_Count.SuspendLayout();
            ((ISupportInitialize) this.pic_Unsert).BeginInit();
            ((ISupportInitialize) this.pic_Insert).BeginInit();
            this.grpbox_UsedCom.SuspendLayout();
            ((ISupportInitialize) this.dgv_UsedCom).BeginInit();
            this.grpbox_Component.SuspendLayout();
            ((ISupportInitialize) this.dgv_Com).BeginInit();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            this.radDropDownList2.BeginInit();
            this.pbeOakTvik.BeginInit();
            this.groupBox1.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            base.SuspendLayout();
            this.grpbox_NotRepaired.Controls.Add(this.radDropDownList2);
            this.grpbox_NotRepaired.Controls.Add(this.pbeOakTvik);
            this.grpbox_NotRepaired.Controls.Add(this.label14);
            this.grpbox_NotRepaired.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_NotRepaired.Location = new Point(6, 0x48);
            this.grpbox_NotRepaired.Name = "grpbox_NotRepaired";
            this.grpbox_NotRepaired.RightToLeft = RightToLeft.Yes;
            this.grpbox_NotRepaired.Size = new Size(0x3cb, 0x39);
            this.grpbox_NotRepaired.TabIndex = 0;
            this.grpbox_NotRepaired.TabStop = false;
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
            this.labelX1.Location = new Point(6, 12);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x3c2, 0x39);
            this.labelX1.TabIndex = 5;
            this.labelX1.Text = "عملیات انجام شده در این صفحه در بانک ذخیره نخواهد شد و فقط برای طراحی و ساخت فاکتور دلخواه شما می باشد.\r\nبعد از ساخت گزارش میتوانید آن را چاپ و یا بافرمت های مختلف متنی یا تصویری ذخیره نمایید";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x86, 0x56);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x45, 0x15);
            this.label8.TabIndex = 0x11;
            this.label8.Text = "تاریخ صدور:";
            this.grpbox_Sbtrepaire.Controls.Add(this.textBox3);
            this.grpbox_Sbtrepaire.Controls.Add(this.label7);
            this.grpbox_Sbtrepaire.Controls.Add(this.textBox2);
            this.grpbox_Sbtrepaire.Controls.Add(this.label4);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Date);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_service);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_service);
            this.grpbox_Sbtrepaire.Controls.Add(this.label6);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_add1);
            this.grpbox_Sbtrepaire.Controls.Add(this.btn_add2);
            this.grpbox_Sbtrepaire.Controls.Add(this.label2);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Nasb);
            this.grpbox_Sbtrepaire.Controls.Add(this.label1);
            this.grpbox_Sbtrepaire.Controls.Add(this.textBox1);
            this.grpbox_Sbtrepaire.Controls.Add(this.label8);
            this.grpbox_Sbtrepaire.Controls.Add(this.txt_Ojrat);
            this.grpbox_Sbtrepaire.Controls.Add(this.label3);
            this.grpbox_Sbtrepaire.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Sbtrepaire.Location = new Point(6, 470);
            this.grpbox_Sbtrepaire.Name = "grpbox_Sbtrepaire";
            this.grpbox_Sbtrepaire.RightToLeft = RightToLeft.Yes;
            this.grpbox_Sbtrepaire.Size = new Size(0x3c2, 0x76);
            this.grpbox_Sbtrepaire.TabIndex = 10;
            this.grpbox_Sbtrepaire.TabStop = false;
            this.btn_addnewcom.Font = new Font("B Yekan", 9f);
            this.btn_addnewcom.Location = new Point(13, 0x16);
            this.btn_addnewcom.Name = "btn_addnewcom";
            this.btn_addnewcom.Size = new Size(90, 30);
            this.btn_addnewcom.TabIndex = 7;
            this.btn_addnewcom.Text = "افزودن به فاکتور";
            this.btn_addnewcom.Click += new EventHandler(this.btn_addnewcom_Click);
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0xf9, 0x1a);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x4a, 0x15);
            this.label13.TabIndex = 0x2c;
            this.label13.Text = "قیمت فروش:";
            this.txt_purchnewcom.BackColor = SystemColors.Window;
            this.txt_purchnewcom.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_purchnewcom.ForeColor = SystemColors.WindowText;
            this.txt_purchnewcom.Location = new Point(0x7b, 0x16);
            this.txt_purchnewcom.Name = "txt_purchnewcom";
            this.txt_purchnewcom.RightToLeft = RightToLeft.No;
            this.txt_purchnewcom.Size = new Size(0x7b, 30);
            this.txt_purchnewcom.TabIndex = 6;
            this.txt_purchnewcom.Text = "0";
            this.txt_purchnewcom.TextAlign = HorizontalAlignment.Center;
            this.txt_purchnewcom.TextChanged += new EventHandler(this.txt_purchnewcom_TextChanged);
            this.txt_purchnewcom.KeyPress += new KeyPressEventHandler(this.txt_purchnewcom_KeyPress);
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x197, 0x1b);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x26, 0x15);
            this.label12.TabIndex = 0x2a;
            this.label12.Text = "تعداد:";
            this.txt_countnewcom.BackColor = SystemColors.Window;
            this.txt_countnewcom.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_countnewcom.ForeColor = SystemColors.WindowText;
            this.txt_countnewcom.Location = new Point(330, 0x16);
            this.txt_countnewcom.Name = "txt_countnewcom";
            this.txt_countnewcom.RightToLeft = RightToLeft.No;
            this.txt_countnewcom.Size = new Size(0x4a, 30);
            this.txt_countnewcom.TabIndex = 5;
            this.txt_countnewcom.Text = "0";
            this.txt_countnewcom.TextAlign = HorizontalAlignment.Center;
            this.txt_countnewcom.KeyPress += new KeyPressEventHandler(this.txt_countnewcom_KeyPress);
            this.txt_namenewcom.BackColor = SystemColors.Window;
            this.txt_namenewcom.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_namenewcom.ForeColor = SystemColors.WindowText;
            this.txt_namenewcom.Location = new Point(450, 0x16);
            this.txt_namenewcom.Name = "txt_namenewcom";
            this.txt_namenewcom.RightToLeft = RightToLeft.No;
            this.txt_namenewcom.Size = new Size(0x19c, 30);
            this.txt_namenewcom.TabIndex = 4;
            this.txt_namenewcom.TextAlign = HorizontalAlignment.Center;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x363, 0x1a);
            this.label11.Name = "label11";
            this.label11.Size = new Size(80, 0x15);
            this.label11.TabIndex = 0x27;
            this.label11.Text = "نام قطعه/کالا:";
            this.textBox3.Font = new Font("B Yekan", 9.5f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.textBox3.Location = new Point(0xd1, 0x12);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new Size(0x28d, 0x5f);
            this.textBox3.TabIndex = 12;
            this.textBox3.TextAlign = HorizontalAlignment.Center;
            this.label7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x35d, 0x13);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x5e, 30);
            this.label7.TabIndex = 0x26;
            this.label7.Text = "توضیحات فاکتور:";
            this.textBox2.BackColor = SystemColors.Window;
            this.textBox2.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox2.ForeColor = SystemColors.WindowText;
            this.textBox2.Location = new Point(9, 0x33);
            this.textBox2.Name = "textBox2";
            this.textBox2.RightToLeft = RightToLeft.No;
            this.textBox2.Size = new Size(0x7b, 30);
            this.textBox2.TabIndex = 13;
            this.textBox2.Text = "0";
            this.textBox2.TextAlign = HorizontalAlignment.Center;
            this.textBox2.TextChanged += new EventHandler(this.textBox2_TextChanged);
            this.textBox2.KeyPress += new KeyPressEventHandler(this.textBox2_KeyPress);
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x87, 0x38);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x2e, 0x15);
            this.label4.TabIndex = 0x25;
            this.label4.Text = "تخفیف:";
            this.txt_Date.Location = new Point(9, 0x54);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x7b, 0x1d);
            this.txt_Date.TabIndex = 14;
            this.txt_Date.UsePersianFormat = true;
            this.btn_service.Enabled = false;
            this.btn_service.Font = new Font("B Yekan", 9f);
            this.btn_service.Location = new Point(310, 0x97);
            this.btn_service.Name = "btn_service";
            this.btn_service.Size = new Size(0x58, 0x1a);
            this.btn_service.TabIndex = 0x22;
            this.btn_service.Text = "افزودن به فاکتور";
            this.btn_service.Visible = false;
            this.btn_service.Click += new EventHandler(this.btn_service_Click);
            this.txt_service.BackColor = SystemColors.Window;
            this.txt_service.Enabled = false;
            this.txt_service.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_service.ForeColor = SystemColors.WindowText;
            this.txt_service.Location = new Point(0x193, 150);
            this.txt_service.Name = "txt_service";
            this.txt_service.RightToLeft = RightToLeft.No;
            this.txt_service.Size = new Size(0x7b, 30);
            this.txt_service.TabIndex = 0x20;
            this.txt_service.Text = "0";
            this.txt_service.TextAlign = HorizontalAlignment.Center;
            this.txt_service.Visible = false;
            this.txt_service.TextChanged += new EventHandler(this.txt_service_TextChanged);
            this.txt_service.KeyPress += new KeyPressEventHandler(this.txt_service_KeyPress);
            this.label6.Enabled = false;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x214, 0x9a);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x4c, 0x15);
            this.label6.TabIndex = 0x21;
            this.label6.Text = "هزینه خدمات:";
            this.label6.Visible = false;
            this.btn_add1.Enabled = false;
            this.btn_add1.Font = new Font("B Yekan", 9f);
            this.btn_add1.Location = new Point(650, 0x98);
            this.btn_add1.Name = "btn_add1";
            this.btn_add1.Size = new Size(0x58, 0x1a);
            this.btn_add1.TabIndex = 8;
            this.btn_add1.Text = "افزودن به فاکتور";
            this.btn_add1.Visible = false;
            this.btn_add1.Click += new EventHandler(this.btn_add1_Click);
            this.btn_add2.Enabled = false;
            this.btn_add2.Font = new Font("B Yekan", 9f);
            this.btn_add2.Location = new Point(650, 0xbb);
            this.btn_add2.Name = "btn_add2";
            this.btn_add2.Size = new Size(0x58, 0x1a);
            this.btn_add2.TabIndex = 10;
            this.btn_add2.Text = "افزودن به فاکتور";
            this.btn_add2.Visible = false;
            this.btn_add2.Click += new EventHandler(this.btn_add2_Click);
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x86, 0x16);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x34, 0x15);
            this.label2.TabIndex = 0x17;
            this.label2.Text = "جمع کل:";
            this.txt_Nasb.BackColor = SystemColors.Window;
            this.txt_Nasb.Enabled = false;
            this.txt_Nasb.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Nasb.ForeColor = SystemColors.WindowText;
            this.txt_Nasb.Location = new Point(0x2e7, 0xba);
            this.txt_Nasb.Name = "txt_Nasb";
            this.txt_Nasb.RightToLeft = RightToLeft.No;
            this.txt_Nasb.Size = new Size(0x7b, 30);
            this.txt_Nasb.TabIndex = 9;
            this.txt_Nasb.Text = "0";
            this.txt_Nasb.TextAlign = HorizontalAlignment.Center;
            this.txt_Nasb.Visible = false;
            this.txt_Nasb.TextChanged += new EventHandler(this.txt_Nasb_TextChanged);
            this.txt_Nasb.KeyPress += new KeyPressEventHandler(this.txt_Ojrat_KeyPress);
            this.label1.Enabled = false;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x365, 190);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x44, 0x15);
            this.label1.TabIndex = 20;
            this.label1.Text = "اجرت نصب:";
            this.label1.Visible = false;
            this.label1.Click += new EventHandler(this.label1_Click);
            this.textBox1.BackColor = SystemColors.Control;
            this.textBox1.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox1.ForeColor = SystemColors.WindowText;
            this.textBox1.Location = new Point(9, 0x12);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new Size(0x7b, 30);
            this.textBox1.TabIndex = 11;
            this.textBox1.TabStop = false;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = HorizontalAlignment.Center;
            this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
            this.txt_Ojrat.BackColor = SystemColors.Window;
            this.txt_Ojrat.Enabled = false;
            this.txt_Ojrat.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Ojrat.ForeColor = SystemColors.WindowText;
            this.txt_Ojrat.Location = new Point(0x2e7, 150);
            this.txt_Ojrat.Name = "txt_Ojrat";
            this.txt_Ojrat.RightToLeft = RightToLeft.No;
            this.txt_Ojrat.Size = new Size(0x7b, 30);
            this.txt_Ojrat.TabIndex = 7;
            this.txt_Ojrat.Text = "0";
            this.txt_Ojrat.TextAlign = HorizontalAlignment.Center;
            this.txt_Ojrat.Visible = false;
            this.txt_Ojrat.Click += new EventHandler(this.txt_Ojrat_Click);
            this.txt_Ojrat.TextChanged += new EventHandler(this.txt_Ojrat_TextChanged);
            this.txt_Ojrat.Enter += new EventHandler(this.txt_Ojrat_Enter);
            this.txt_Ojrat.KeyPress += new KeyPressEventHandler(this.txt_Ojrat_KeyPress);
            this.txt_Ojrat.KeyUp += new KeyEventHandler(this.txt_Ojrat_KeyUp);
            this.label3.Enabled = false;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x364, 0x9a);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x47, 0x15);
            this.label3.TabIndex = 7;
            this.label3.Text = "اجرت تعمیر:";
            this.label3.Visible = false;
            this.grpbox_Count.Controls.Add(this.pic_Unsert);
            this.grpbox_Count.Controls.Add(this.pic_Insert);
            this.grpbox_Count.Controls.Add(this.txt_Count);
            this.grpbox_Count.Controls.Add(this.lbl_Count);
            this.grpbox_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Count.Location = new Point(450, 0xa4);
            this.grpbox_Count.Name = "grpbox_Count";
            this.grpbox_Count.Size = new Size(0x2f, 0x83);
            this.grpbox_Count.TabIndex = 6;
            this.grpbox_Count.TabStop = false;
            this.pic_Unsert.Cursor = Cursors.Hand;
            this.pic_Unsert.Image = Resources.smethod_25();
            this.pic_Unsert.Location = new Point(7, 0x62);
            this.pic_Unsert.Name = "pic_Unsert";
            this.pic_Unsert.Size = new Size(0x23, 0x1c);
            this.pic_Unsert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Unsert.TabIndex = 7;
            this.pic_Unsert.TabStop = false;
            this.pic_Unsert.Click += new EventHandler(this.pic_Unsert_Click);
            this.pic_Insert.Cursor = Cursors.Hand;
            this.pic_Insert.Image = Resources.smethod_12();
            this.pic_Insert.Location = new Point(7, 0x40);
            this.pic_Insert.Name = "pic_Insert";
            this.pic_Insert.Size = new Size(0x23, 0x1c);
            this.pic_Insert.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Insert.TabIndex = 4;
            this.pic_Insert.TabStop = false;
            this.pic_Insert.Click += new EventHandler(this.pic_Insert_Click);
            this.txt_Count.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Count.Location = new Point(5, 14);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.Size = new Size(0x22, 30);
            this.txt_Count.TabIndex = 10;
            this.txt_Count.Text = "1";
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.lbl_Count.AutoSize = true;
            this.lbl_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Count.Location = new Point(0x2b, -83);
            this.lbl_Count.Name = "lbl_Count";
            this.lbl_Count.Size = new Size(0x23, 0x15);
            this.lbl_Count.TabIndex = 0;
            this.lbl_Count.Text = "تعداد";
            this.grpbox_UsedCom.Controls.Add(this.dgv_UsedCom);
            this.grpbox_UsedCom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_UsedCom.Location = new Point(5, 80);
            this.grpbox_UsedCom.Name = "grpbox_UsedCom";
            this.grpbox_UsedCom.Size = new Size(0x1b9, 0xfb);
            this.grpbox_UsedCom.TabIndex = 8;
            this.grpbox_UsedCom.TabStop = false;
            this.grpbox_UsedCom.Text = "سطر های فاکتور";
            this.dgv_UsedCom.AllowUserToAddRows = false;
            this.dgv_UsedCom.AllowUserToDeleteRows = false;
            this.dgv_UsedCom.AllowUserToResizeColumns = false;
            this.dgv_UsedCom.AllowUserToResizeRows = false;
            this.dgv_UsedCom.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_UsedCom.ColumnHeadersDefaultCellStyle = style;
            this.dgv_UsedCom.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_UsedCom.Columns.AddRange(new DataGridViewColumn[] { this.Radif, this.ComID, this.ComName, this.ComCount, this.ComCost, this.jpprice });
            this.dgv_UsedCom.Cursor = Cursors.Default;
            this.dgv_UsedCom.EnableHeadersVisualStyles = false;
            this.dgv_UsedCom.Location = new Point(6, 0x39);
            this.dgv_UsedCom.Name = "dgv_UsedCom";
            this.dgv_UsedCom.ReadOnly = true;
            this.dgv_UsedCom.RowHeadersVisible = false;
            this.dgv_UsedCom.RowHeadersWidth = 20;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 9.25f);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_UsedCom.RowsDefaultCellStyle = style2;
            this.dgv_UsedCom.RowTemplate.Height = 0x20;
            this.dgv_UsedCom.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_UsedCom.Size = new Size(0x1ad, 0xb5);
            this.dgv_UsedCom.TabIndex = 11;
            this.dgv_UsedCom.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_UsedCom_CellEndEdit);
            this.dgv_UsedCom.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_UsedCom_CellFormatting);
            this.dgv_UsedCom.RowsAdded += new DataGridViewRowsAddedEventHandler(this.dgv_UsedCom_RowsAdded);
            this.dgv_UsedCom.DoubleClick += new EventHandler(this.dgv_UsedCom_DoubleClick);
            this.dgv_UsedCom.MouseEnter += new EventHandler(this.dgv_UsedCom_MouseEnter);
            this.dgv_UsedCom.MouseUp += new MouseEventHandler(this.dgv_UsedCom_MouseUp);
            style3.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.Radif.DefaultCellStyle = style3;
            this.Radif.HeaderText = "ردیف";
            this.Radif.Name = "Radif";
            this.Radif.ReadOnly = true;
            this.Radif.Width = 40;
            style4.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComID.DefaultCellStyle = style4;
            this.ComID.HeaderText = "کد";
            this.ComID.Name = "ComID";
            this.ComID.ReadOnly = true;
            this.ComID.Width = 50;
            style5.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComName.DefaultCellStyle = style5;
            this.ComName.HeaderText = "نام قطعه";
            this.ComName.Name = "ComName";
            this.ComName.ReadOnly = true;
            style6.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCount.DefaultCellStyle = style6;
            this.ComCount.HeaderText = "تعداد";
            this.ComCount.Name = "ComCount";
            this.ComCount.ReadOnly = true;
            this.ComCount.Width = 50;
            style7.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ComCost.DefaultCellStyle = style7;
            this.ComCost.HeaderText = "قیمت فروش";
            this.ComCost.Name = "ComCost";
            this.ComCost.ReadOnly = true;
            this.ComCost.Width = 110;
            style8.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.jpprice.DefaultCellStyle = style8;
            this.jpprice.HeaderText = "جمع کل";
            this.jpprice.Name = "jpprice";
            this.jpprice.ReadOnly = true;
            this.grpbox_Component.Controls.Add(this.txt_Component);
            this.grpbox_Component.Controls.Add(this.label5);
            this.grpbox_Component.Controls.Add(this.dgv_Com);
            this.grpbox_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Component.Location = new Point(0x1f7, 0x4d);
            this.grpbox_Component.Name = "grpbox_Component";
            this.grpbox_Component.Size = new Size(0x1cb, 0xfe);
            this.grpbox_Component.TabIndex = 3;
            this.grpbox_Component.TabStop = false;
            this.grpbox_Component.Text = "قطعات ثبت شده در انبار";
            this.txt_Component.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Component.Location = new Point(0x61, 0x17);
            this.txt_Component.Name = "txt_Component";
            this.txt_Component.Size = new Size(0x132, 0x1c);
            this.txt_Component.TabIndex = 8;
            this.txt_Component.TextAlign = HorizontalAlignment.Center;
            this.txt_Component.TextChanged += new EventHandler(this.inymtjHgxU);
            this.txt_Component.Enter += new EventHandler(this.txt_Component_Enter);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x193, 0x19);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x35, 0x15);
            this.label5.TabIndex = 1;
            this.label5.Text = "جستجو:";
            this.dgv_Com.AllowUserToAddRows = false;
            this.dgv_Com.AllowUserToDeleteRows = false;
            this.dgv_Com.AllowUserToResizeColumns = false;
            this.dgv_Com.AllowUserToResizeRows = false;
            this.dgv_Com.AutoGenerateColumns = false;
            this.dgv_Com.BackgroundColor = Color.Lavender;
            style9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style9.BackColor = Color.PapayaWhip;
            style9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style9.ForeColor = SystemColors.WindowText;
            style9.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
            style9.SelectionBackColor = SystemColors.Highlight;
            style9.SelectionForeColor = SystemColors.HighlightText;
            style9.WrapMode = DataGridViewTriState.True;
            this.dgv_Com.ColumnHeadersDefaultCellStyle = style9;
            this.dgv_Com.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Com.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.comNameDataGridViewTextBoxColumn, this.comCountDataGridViewTextBoxColumn, this.comShopDataGridViewTextBoxColumn, this.comPPriceDataGridViewTextBoxColumn, this.comSPriceDataGridViewTextBoxColumn, this.comPDateDataGridViewTextBoxColumn });
            this.dgv_Com.Cursor = Cursors.Default;
            this.dgv_Com.DataSource = this.bindingSource_0;
            this.dgv_Com.EnableHeadersVisualStyles = false;
            this.dgv_Com.Location = new Point(8, 0x38);
            this.dgv_Com.MultiSelect = false;
            this.dgv_Com.Name = "dgv_Com";
            this.dgv_Com.ReadOnly = true;
            this.dgv_Com.RowHeadersVisible = false;
            this.dgv_Com.RowHeadersWidth = 30;
            style10.BackColor = Color.Lavender;
            style10.Font = new Font("Tahoma", 9.25f);
            style10.SelectionBackColor = Color.Thistle;
            style10.SelectionForeColor = Color.Black;
            this.dgv_Com.RowsDefaultCellStyle = style10;
            this.dgv_Com.RowTemplate.Height = 0x20;
            this.dgv_Com.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Com.Size = new Size(440, 0xb9);
            this.dgv_Com.TabIndex = 9;
            this.dgv_Com.CellClick += new DataGridViewCellEventHandler(this.bnOmrfIcNP);
            this.dgv_Com.Click += new EventHandler(this.dgv_Com_Click);
            this.dgv_Com.DoubleClick += new EventHandler(this.dgv_Com_DoubleClick);
            this.dgv_Com.Enter += new EventHandler(this.dgv_Com_Enter);
            this.dgv_Com.MouseEnter += new EventHandler(this.dgv_Com_MouseEnter);
            this.dgv_Com.MouseUp += new MouseEventHandler(this.dgv_Com_MouseUp);
            this.lblmakhfiCom.Location = new Point(0x3e6, 590);
            this.lblmakhfiCom.Multiline = true;
            this.lblmakhfiCom.Name = "lblmakhfiCom";
            this.lblmakhfiCom.Size = new Size(0x192, 0x5e);
            this.lblmakhfiCom.TabIndex = 6;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportGuid = "d3b23b10a8ac4f758e8a0fcc2b15a8df";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x194, 0x253);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x10;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x1ed, 0x253);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 15;
            this.btn_Sbt.Text = "ساخت فاکتور";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.btn_Sbt.MouseEnter += new EventHandler(this.btn_Sbt_MouseEnter);
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportGuid = "1395c9a5f74d4cc5a2eb7c602b264235";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            this.stiReport_2.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_2.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_2.ReportAlias = "Report";
            this.stiReport_2.ReportGuid = "e38c8ec15a27495382ef9bfb7f598fd6";
            this.stiReport_2.ReportName = "Report";
            this.stiReport_2.ReportSource = manager.GetString("stiReport3.ReportSource");
            this.stiReport_2.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_2.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_2.UseProgressInThread = false;
            this.stiReport_3.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_3.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_3.ReportAlias = "Report";
            this.stiReport_3.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_3.ReportGuid = "e75063187cb74052b933945bf54bf6bd";
            this.stiReport_3.ReportName = "Report";
            this.stiReport_3.ReportSource = manager.GetString("stiReport4.ReportSource");
            this.stiReport_3.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_3.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_3.UseProgressInThread = false;
            this.pictureBox1.Location = new Point(0xd3, 0x289);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(100, 50);
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            this.textBox4.BackColor = SystemColors.Window;
            this.textBox4.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.textBox4.ForeColor = SystemColors.WindowText;
            this.textBox4.Location = new Point(40, 0x289);
            this.textBox4.Name = "textBox4";
            this.textBox4.ReadOnly = true;
            this.textBox4.RightToLeft = RightToLeft.No;
            this.textBox4.Size = new Size(0x7b, 30);
            this.textBox4.TabIndex = 0x27;
            this.textBox4.TabStop = false;
            this.textBox4.Text = "0";
            this.textBox4.TextAlign = HorizontalAlignment.Center;
            this.textBox4.Visible = false;
            this.textBox4.TextChanged += new EventHandler(this.textBox4_TextChanged);
            this.rdba6.AutoSize = true;
            this.rdba6.Checked = true;
            this.rdba6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdba6.ForeColor = Color.Black;
            this.rdba6.Location = new Point(0x328, 0x253);
            this.rdba6.Name = "rdba6";
            this.rdba6.Size = new Size(0x2d, 0x19);
            this.rdba6.TabIndex = 0x29;
            this.rdba6.TabStop = true;
            this.rdba6.Text = "A4";
            this.rdba6.UseVisualStyleBackColor = true;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x35b, 0x255);
            this.label9.Name = "label9";
            this.label9.Size = new Size(110, 0x15);
            this.label9.TabIndex = 40;
            this.label9.Text = "انتخاب سایز صفحه:";
            this.radDropDownList2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.radDropDownList2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.radDropDownList2.AutoSize = false;
            this.radDropDownList2.BackColor = SystemColors.Control;
            this.radDropDownList2.Font = new Font("B Mitra", 11f, FontStyle.Bold);
            this.radDropDownList2.ForeColor = Color.Black;
            this.radDropDownList2.Location = new Point(610, 0x12);
            this.radDropDownList2.Name = "radDropDownList2";
            this.radDropDownList2.RightToLeft = RightToLeft.Yes;
            this.radDropDownList2.RootElement.Alignment = ContentAlignment.TopLeft;
            this.radDropDownList2.RootElement.AutoSize = false;
            this.radDropDownList2.RootElement.CanFocus = true;
            this.radDropDownList2.Size = new Size(260, 0x20);
            this.radDropDownList2.TabIndex = 1;
            this.radDropDownList2.Enter += new EventHandler(this.radDropDownList2_Enter);
            this.pbeOakTvik.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.pbeOakTvik.Cursor = Cursors.Hand;
            this.pbeOakTvik.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.pbeOakTvik.Location = new Point(0x1f0, 0x13);
            this.pbeOakTvik.Name = "btn_NewCtm";
            this.pbeOakTvik.Size = new Size(0x68, 0x1f);
            this.pbeOakTvik.TabIndex = 2;
            this.pbeOakTvik.Text = "ثبت مشتری جدید";
            this.pbeOakTvik.Click += new EventHandler(this.pbeOakTvik_Click);
            this.label14.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label14.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x36c, 0x17);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0x55, 0x15);
            this.label14.TabIndex = 0x39;
            this.label14.Text = "انتخاب مشتری:";
            this.groupBox1.Controls.Add(this.btn_addnewcom);
            this.groupBox1.Controls.Add(this.grpbox_Count);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.grpbox_Component);
            this.groupBox1.Controls.Add(this.txt_purchnewcom);
            this.groupBox1.Controls.Add(this.grpbox_UsedCom);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.txt_namenewcom);
            this.groupBox1.Controls.Add(this.txt_countnewcom);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(6, 0x84);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = RightToLeft.Yes;
            this.groupBox1.Size = new Size(0x3cb, 340);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            style11.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.iDDataGridViewTextBoxColumn1.DefaultCellStyle = style11;
            this.iDDataGridViewTextBoxColumn1.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Width = 60;
            this.comNameDataGridViewTextBoxColumn.DataPropertyName = "Com_Name";
            style12.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comNameDataGridViewTextBoxColumn.DefaultCellStyle = style12;
            this.comNameDataGridViewTextBoxColumn.HeaderText = "نام قطعه";
            this.comNameDataGridViewTextBoxColumn.Name = "comNameDataGridViewTextBoxColumn";
            this.comNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.comNameDataGridViewTextBoxColumn.Width = 140;
            this.comCountDataGridViewTextBoxColumn.DataPropertyName = "Com_Count";
            style13.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comCountDataGridViewTextBoxColumn.DefaultCellStyle = style13;
            this.comCountDataGridViewTextBoxColumn.HeaderText = "تعداد";
            this.comCountDataGridViewTextBoxColumn.Name = "comCountDataGridViewTextBoxColumn";
            this.comCountDataGridViewTextBoxColumn.ReadOnly = true;
            this.comCountDataGridViewTextBoxColumn.Width = 60;
            this.comShopDataGridViewTextBoxColumn.DataPropertyName = "Com_Shop";
            style14.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comShopDataGridViewTextBoxColumn.DefaultCellStyle = style14;
            this.comShopDataGridViewTextBoxColumn.HeaderText = "منبع خرید";
            this.comShopDataGridViewTextBoxColumn.Name = "comShopDataGridViewTextBoxColumn";
            this.comShopDataGridViewTextBoxColumn.ReadOnly = true;
            this.comShopDataGridViewTextBoxColumn.Width = 90;
            this.comPPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_PPrice";
            style15.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPPriceDataGridViewTextBoxColumn.DefaultCellStyle = style15;
            this.comPPriceDataGridViewTextBoxColumn.HeaderText = "قیمت خرید";
            this.comPPriceDataGridViewTextBoxColumn.Name = "comPPriceDataGridViewTextBoxColumn";
            this.comPPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comPPriceDataGridViewTextBoxColumn.Width = 90;
            this.comSPriceDataGridViewTextBoxColumn.DataPropertyName = "Com_SPrice";
            style16.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comSPriceDataGridViewTextBoxColumn.DefaultCellStyle = style16;
            this.comSPriceDataGridViewTextBoxColumn.HeaderText = "قیمت فروش";
            this.comSPriceDataGridViewTextBoxColumn.Name = "comSPriceDataGridViewTextBoxColumn";
            this.comSPriceDataGridViewTextBoxColumn.ReadOnly = true;
            this.comSPriceDataGridViewTextBoxColumn.Width = 110;
            this.comPDateDataGridViewTextBoxColumn.DataPropertyName = "Com_PDate";
            style17.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comPDateDataGridViewTextBoxColumn.DefaultCellStyle = style17;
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
            this.bindingSource_1.DataMember = "Customers";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
            this.componentTableAdapter_0.ClearBeforeFill = true;
            this.customersTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(980, 0x277);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.rdba6);
            base.Controls.Add(this.label9);
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.textBox4);
            base.Controls.Add(this.pictureBox1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.lblmakhfiCom);
            base.Controls.Add(this.grpbox_Sbtrepaire);
            base.Controls.Add(this.grpbox_NotRepaired);
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_FaktorTamir";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "طراحی فاکتور تعمیرات";
            base.Load += new EventHandler(this.Frm_FaktorTamir_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_FaktorTamir_KeyDown);
            this.grpbox_NotRepaired.ResumeLayout(false);
            this.grpbox_Sbtrepaire.ResumeLayout(false);
            this.grpbox_Sbtrepaire.PerformLayout();
            this.btn_addnewcom.EndInit();
            this.btn_service.EndInit();
            this.btn_add1.EndInit();
            this.btn_add2.EndInit();
            this.grpbox_Count.ResumeLayout(false);
            this.grpbox_Count.PerformLayout();
            ((ISupportInitialize) this.pic_Unsert).EndInit();
            ((ISupportInitialize) this.pic_Insert).EndInit();
            this.grpbox_UsedCom.ResumeLayout(false);
            ((ISupportInitialize) this.dgv_UsedCom).EndInit();
            this.grpbox_Component.ResumeLayout(false);
            this.grpbox_Component.PerformLayout();
            ((ISupportInitialize) this.dgv_Com).EndInit();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            ((ISupportInitialize) this.pictureBox1).EndInit();
            this.radDropDownList2.EndInit();
            this.pbeOakTvik.EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void inymtjHgxU(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_0.Filter = string.Format("Convert(ID, 'System.String') LIKE '{0}' OR Com_Name LIKE '%{0}%' OR Barcode LIKE '{0}'", this.txt_Component.Text);
                this.dgv_Com.Sort(this.dgv_Com.Columns[0], ListSortDirection.Ascending);
            }
            catch
            {
                MessageBox.Show("برنامه با خطا مواجه شده است.لطفا یک بار برنامه را شروع مجدد کنید");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void method_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
        }

        private void method_3(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void method_4(object sender, MouseEventArgs e)
        {
            HideCaret(this.txt_Date.Handle);
        }

        private void method_5(object sender, EventArgs e)
        {
        }

        private void method_6(object sender, VisualItemFormattingEventArgs e)
        {
            e.VisualItem.Font = this.font_0;
        }

        private void pbeOakTvik_Click(object sender, EventArgs e)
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
                    this.dgv_Com.Focus();
                    double num = this.double_0 * System.Convert.ToDouble(this.txt_Count.Text);
                    this.dgv_UsedCom.Rows.Add();
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[1].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[0].Value);
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[2].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[1].Value);
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[3].Value = this.txt_Count.Text;
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[4].Value = RuntimeHelpers.GetObjectValue(this.dgv_Com.SelectedRows[0].Cells[5].Value);
                    this.dgv_UsedCom.Rows[this.dgv_UsedCom.Rows.Count - 1].Cells[5].Value = System.Convert.ToString(num);
                    this.dgv_UsedCom.ClearSelection();
                    this.dgv_UsedCom.Refresh();
                    double num2 = 0.0;
                    for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                    {
                        if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                        {
                            num2 += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                        }
                    }
                    this.ItWmpjxIqT = num2.ToString();
                    this.textBox1.Text = this.ItWmpjxIqT;
                }
                catch
                {
                    MessageBox.Show("برنامه با خطا مواجه شده است لطفا برنامه را شروع مجدد کنید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void pic_Unsert_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_UsedCom.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا ابتدا سطر موردنظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    this.dgv_UsedCom.Focus();
                }
                else
                {
                    this.dgv_UsedCom.Rows.Remove(this.dgv_UsedCom.CurrentRow);
                    this.dgv_UsedCom.ClearSelection();
                    double num = 0.0;
                    for (int i = 0; i < this.dgv_UsedCom.Rows.Count; i++)
                    {
                        if (this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString() != "")
                        {
                            num += System.Convert.ToDouble(this.dgv_UsedCom.Rows[i].Cells[5].Value.ToString());
                        }
                    }
                    this.ItWmpjxIqT = num.ToString();
                    this.textBox1.Text = this.ItWmpjxIqT;
                }
            }
            catch
            {
            }
        }

        private void radDropDownList2_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.radDropDownList2.DropDownListElement.AutoCompleteSuggest.DropDownList.ListElement.VisualItemFormatting += new VisualListItemFormattingEventHandler(this.method_6);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (this.textBox1.Text != string.Empty)
            {
                this.textBox1.Text = string.Format("{0:N0}", double.Parse(this.textBox1.Text.Replace(",", "")));
                this.textBox1.Select(this.textBox1.TextLength, 0);
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (this.textBox2.Text != string.Empty)
            {
                this.textBox2.Text = string.Format("{0:N0}", double.Parse(this.textBox2.Text.Replace(",", "")));
                this.textBox2.Select(this.textBox2.TextLength, 0);
            }
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (this.textBox4.Text != string.Empty)
            {
                this.textBox4.Text = string.Format("{0:N0}", double.Parse(this.textBox4.Text.Replace(",", "")));
                this.textBox4.Select(this.textBox4.TextLength, 0);
            }
        }

        private void tuBmvtKsIf(object sender, MouseEventArgs e)
        {
        }

        private void txt_Component_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_countnewcom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Nasb_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_Nasb.Text != string.Empty)
            {
                this.txt_Nasb.Text = string.Format("{0:N0}", double.Parse(this.txt_Nasb.Text.Replace(",", "")));
                this.txt_Nasb.Select(this.txt_Nasb.TextLength, 0);
            }
        }

        private void txt_Ojrat_Click(object sender, EventArgs e)
        {
            this.txt_Ojrat.SelectAll();
        }

        private void txt_Ojrat_Enter(object sender, EventArgs e)
        {
            this.txt_Ojrat.SelectAll();
        }

        private void txt_Ojrat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_Ojrat_KeyUp(object sender, KeyEventArgs e)
        {
        }

        private void txt_Ojrat_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_Ojrat.Text != string.Empty)
            {
                this.txt_Ojrat.Text = string.Format("{0:N0}", double.Parse(this.txt_Ojrat.Text.Replace(",", "")));
                this.txt_Ojrat.Select(this.txt_Ojrat.TextLength, 0);
            }
        }

        private void txt_purchnewcom_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_purchnewcom_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_purchnewcom.Text != string.Empty)
            {
                this.txt_purchnewcom.Text = string.Format("{0:N0}", double.Parse(this.txt_purchnewcom.Text.Replace(",", "")));
                this.txt_purchnewcom.Select(this.txt_purchnewcom.TextLength, 0);
            }
        }

        private void txt_service_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != System.Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_service_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_service.Text != string.Empty)
            {
                this.txt_service.Text = string.Format("{0:N0}", double.Parse(this.txt_service.Text.Replace(",", "")));
                this.txt_service.Select(this.txt_service.TextLength, 0);
            }
        }
    }
}

