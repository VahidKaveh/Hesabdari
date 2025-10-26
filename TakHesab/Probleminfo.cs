namespace TakHesab
{
    using AMS.Profile;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Probleminfo : Form
    {
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn accessoriesDataGridViewTextBoxColumn1;
        private AccessoryinfoTableAdapter accessoryinfoTableAdapter_0;
        private DataGridViewTextBoxColumn Amount;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private BindingSource bindingSource_4;
        private BindingSource bindingSource_5;
        private BindingSource bindingSource_6;
        private RadButton btn_addgauranty;
        private RadButton btn_deleteg;
        private RadButton btn_fastservice;
        private RadButton btn_Karsave;
        private RadButton btn_pishg;
        private RadButton btn_save1;
        private RadButton btn_save2;
        private RadButton btn_save3;
        private RadButton btn_save4;
        private RadButton btn_savefastserv;
        private RadButton btn_Schgauranty;
        private RadButton btn_service;
        private Class2 class2_0;
        private Class2 class2_1;
        private ComboBox cmb_Model;
        private ComboBox cmb_Rprman;
        private ComboBox cmb_search;
        private ComboBox cmb_settypekar;
        private ComboBox combo_irad;
        private ComboBox combo_khadamat;
        private ComboBox combo_motaale;
        private ComboBox combo_pish;
        private ComboBox combo_size;
        private ComputerTableAdapter computerTableAdapter_0;
        private DatabaseDataSet databaseDataSet_0;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridView dgv_accessory;
        private DataGridView dgv_fastservice;
        private DataGridView dgv_gauranty;
        private DataGridView dgv_kar;
        private DataGridView dgv_mobtype;
        private DataGridView dgv_problem;
        private DataGridView dgv_service;
        private RadButton EslahResid;
        private GroupBox groupBox_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private GroupBox groupBox9;
        private DataGridViewTextBoxColumn groupidDataGridViewTextBoxColumn;
        private IContainer icontainer_0;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn5;
        private int int_0;
        private int int_1;
        private int int_2;
        private int int_3;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label2;
        private Label label20;
        private Label label21;
        private Label label22;
        private Label label23;
        private Label label24;
        private Label label25;
        private Label label26;
        private Label label27;
        private Label label28;
        private Label label29;
        private Label label3;
        private Label label30;
        private Label label31;
        private Label label32;
        private Label label33;
        private Label label34;
        private Label label35;
        private Label label36;
        private Label label37;
        private Label label38;
        private Label label39;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lba_size;
        private DataGridViewTextBoxColumn modelnameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn Namemodel;
        private DataGridViewTextBoxColumn namemodelDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn otherservicesDataGridViewTextBoxColumn;
        private ProbleminfoTableAdapter probleminfoTableAdapter_0;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn problemsDataGridViewTextBoxColumn1;
        private ProblemsinfoTableAdapter problemsinfoTableAdapter_0;
        private RadButton radButton1;
        private RadButton radButton2;
        private ServiceinfoTableAdapter serviceinfoTableAdapter_0;
        private SetmodelTableAdapter setmodelTableAdapter_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private TabPage tabPage4;
        private TabPage tabPage5;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private TabPage tabPage8;
        private TelevisionTableAdapter televisionTableAdapter_0;
        private TextBox txt_Accessory;
        private TextBox txt_amountfast;
        private TextBox txt_Count;
        private TextBox txt_fastservice;
        private TextBox txt_gaurantycom;
        private TextBox txt_hazineh;
        private TextBox txt_Kar;
        private TextBox txt_Mobtype;
        private TextBox txt_Problems;
        private TextBox txt_sbtsettype;
        private TextBox txt_services;

        public Probleminfo()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.string_3 = "";
            this.class2_1 = new Class2();
            this.InitializeComponent();
        }

        private void agZruiBscoo(object sender, EventArgs e)
        {
            try
            {
                if (this.dgv_problem.SelectedRows.Count <= 0)
                {
                    MessageBox.Show("لطفا سطر مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else if (MessageBox.Show("آیا برای حذف این مورد مطمئن هستید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    this.class2_0.method_1("DELETE FROM Probleminfo where ID=" + Convert.ToString(this.dgv_problem.CurrentRow.Cells[0].Value) + " ");
                    this.probleminfoTableAdapter_0.Fill(this.databaseDataSet_0.Probleminfo);
                    this.dgv_problem.Sort(this.dgv_problem.Columns[0], ListSortDirection.Ascending);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_addgauranty_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_gaurantycom.Text == "")
                {
                    MessageBox.Show("لطفا نام شرکت گارانتی را وارد نمایید");
                }
                else
                {
                    string str = "0";
                    try
                    {
                        str = this.class2_1.method_5("SELECT ID FROM Television where Namemodel= N'" + this.txt_gaurantycom.Text + "'");
                    }
                    catch
                    {
                        str = "0";
                    }
                    if (((str == "error") | (str == "")) | (str == null))
                    {
                        str = "0";
                    }
                    if (Convert.ToDouble(str) > 0.0)
                    {
                        MessageBox.Show("شرکت گارانتی با این عنوان قبلا ثبت شده است");
                    }
                    else
                    {
                        this.class2_0.method_1("insert into Television (Namemodel) VALUES (N'" + this.txt_gaurantycom.Text + "')");
                        this.televisionTableAdapter_0.Fill(this.databaseDataSet_0.Television);
                        this.txt_gaurantycom.Text = null;
                        this.dgv_gauranty.Sort(this.dgv_gauranty.Columns[0], ListSortDirection.Ascending);
                        this.txt_gaurantycom.Focus();
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_deleteg_Click(object sender, EventArgs e)
        {
            try
            {
                int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.cmb_Model.Text + "'"));
                if (num <= 0)
                {
                    MessageBox.Show("لطفا گروه مورد نظر را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
                }
                else if (MessageBox.Show("با حذف این گروه تمامی مدل هایی که در این گروه ثبت کرده اید از بین خواهد رفت.آیا مطمئن هستید که می خواهید این گروه را حذف کنید", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    this.class2_0.method_1("DELETE FROM Settype where ID=" + num + " ");
                    this.class2_0.method_1("DELETE FROM setmodel where Groupid=" + num + " ");
                    this.class2_1.method_3("SELECT Setname FROM settype", this.cmb_Model);
                    this.class2_1.method_3("SELECT Setname FROM settype", this.combo_pish);
                    try
                    {
                        this.string_1 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Setmodel").ToString();
                    }
                    catch
                    {
                    }
                    this.combo_pish.Text = this.string_1;
                    this.bindingSource_3.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '14110' ", new object[0]);
                    this.cmb_Model.Text = "";
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_fastservice_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_fastservice.Text == "")
                {
                    MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
                }
                else
                {
                    string str = "0";
                    try
                    {
                        str = this.class2_1.method_5("SELECT ID FROM Problemsinfo where Accessories= N'" + this.txt_fastservice.Text + "'");
                    }
                    catch
                    {
                        str = "0";
                    }
                    if (((str == "error") | (str == "")) | (str == null))
                    {
                        str = "0";
                    }
                    if (Convert.ToDouble(str) > 0.0)
                    {
                        MessageBox.Show("خدمتی با این عنوان قبلا ثبت شده است");
                    }
                    else if (this.txt_amountfast.Text == "")
                    {
                        MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
                    }
                    else
                    {
                        string str2 = this.txt_amountfast.Text.Replace(",", string.Empty).Trim();
                        this.class2_0.method_1("insert into Problemsinfo (Problems,Accessories) VALUES ( N'" + str2 + "' , N'" + this.txt_fastservice.Text + "')");
                        this.problemsinfoTableAdapter_0.Fill(this.databaseDataSet_0.Problemsinfo);
                        this.txt_fastservice.Text = null;
                        this.dgv_fastservice.Sort(this.dgv_fastservice.Columns[0], ListSortDirection.Ascending);
                        this.txt_amountfast.Text = "0";
                        this.txt_fastservice.Focus();
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Karsave_Click(object sender, EventArgs e)
        {
            try
            {
                this.computerTableAdapter_0.Update(this.databaseDataSet_0.Computer);
                this.computerTableAdapter_0.Fill(this.databaseDataSet_0.Computer);
                this.dgv_kar.Sort(this.dgv_kar.Columns[0], ListSortDirection.Ascending);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_pishg_Click(object sender, EventArgs e)
        {
            if ((this.combo_pish.Text != "") | (this.combo_size.Text != ""))
            {
                try
                {
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Sefareshform", "Setmodel", this.combo_pish.Text);
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Sefareshform", "Residsize", this.combo_size.Text);
                    MessageBox.Show("تغییرات با موفقیت ذخیره شد");
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "1010454خطا-پردازش انجام نشد");
                }
            }
        }

        private void btn_save1_Click(object sender, EventArgs e)
        {
            try
            {
                this.probleminfoTableAdapter_0.Update(this.databaseDataSet_0.Probleminfo);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_save2_Click(object sender, EventArgs e)
        {
            try
            {
                this.serviceinfoTableAdapter_0.Update(this.databaseDataSet_0.Serviceinfo);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_save3_Click(object sender, EventArgs e)
        {
            try
            {
                this.accessoryinfoTableAdapter_0.Update(this.databaseDataSet_0.Accessoryinfo);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_save4_Click(object sender, EventArgs e)
        {
            try
            {
                this.setmodelTableAdapter_0.Update(this.databaseDataSet_0.Setmodel);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_savefastserv_Click(object sender, EventArgs e)
        {
            try
            {
                this.problemsinfoTableAdapter_0.Update(this.databaseDataSet_0.Problemsinfo);
                this.problemsinfoTableAdapter_0.Fill(this.databaseDataSet_0.Problemsinfo);
                this.dgv_fastservice.Sort(this.dgv_fastservice.Columns[0], ListSortDirection.Ascending);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_Schgauranty_Click(object sender, EventArgs e)
        {
            try
            {
                this.televisionTableAdapter_0.Update(this.databaseDataSet_0.Television);
                this.televisionTableAdapter_0.Fill(this.databaseDataSet_0.Television);
                this.dgv_gauranty.Sort(this.dgv_gauranty.Columns[0], ListSortDirection.Ascending);
                MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_service_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_services.Text == "")
                {
                    MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
                }
                else if (this.txt_hazineh.Text == "")
                {
                    MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
                }
                else if (this.combo_khadamat.Text == "")
                {
                    MessageBox.Show("لطفا گروه دستگاه مورد نظر را انتخاب نمایید");
                }
                else
                {
                    string str = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                    int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_khadamat.Text + "'"));
                    string str2 = "0";
                    try
                    {
                        str2 = this.class2_1.method_5(string.Concat(new object[] { "SELECT ID FROM Serviceinfo where Otherservices= N'", this.txt_services.Text, "' And Settype= N'", num, "' " }));
                    }
                    catch
                    {
                        str2 = "0";
                    }
                    if (((str2 == "error") | (str2 == "")) | (str2 == null))
                    {
                        str2 = "0";
                    }
                    if (Convert.ToDouble(str2) > 0.0)
                    {
                        MessageBox.Show("خدمتی با این عنوان قبلا ثبت شده است");
                    }
                    else
                    {
                        this.class2_0.method_1(string.Concat(new object[] { "insert into Serviceinfo (Otherservices,Amount,Settype) VALUES ( N'", this.txt_services.Text, "' , '", str, "', '", num, "')" }));
                        this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                        this.txt_services.Text = null;
                        this.dgv_service.Sort(this.dgv_service.Columns[0], ListSortDirection.Ascending);
                        this.txt_hazineh.Text = "0";
                        this.txt_services.Focus();
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                this.bindingSource_3.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '" + int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.cmb_Model.Text + "'")).ToString() + "' ", new object[0]);
                this.txt_Mobtype.Focus();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void cmb_Rprman_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void cmb_settypekar_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txt_Kar.Focus();
            try
            {
                this.bindingSource_6.Filter = string.Format("Text1 LIKE '" + int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.cmb_settypekar.Text + "'")).ToString() + "' ", new object[0]);
                this.txt_Kar.Focus();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void combo_irad_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txt_Problems.Focus();
            try
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '" + int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_irad.Text + "'")).ToString() + "' ", new object[0]);
                this.txt_Problems.Focus();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void combo_khadamat_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txt_services.Focus();
            try
            {
                this.bindingSource_1.Filter = string.Format("settype LIKE '" + int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_khadamat.Text + "'")).ToString() + "' ", new object[0]);
                this.txt_services.Focus();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void combo_motaale_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.txt_Accessory.Focus();
            try
            {
                this.bindingSource_2.Filter = string.Format("settype LIKE '" + int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_motaale.Text + "'")).ToString() + "' ", new object[0]);
                this.txt_Accessory.Focus();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void combo_pish_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void dgv_fastservice_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.dgv_fastservice.CurrentCell.ColumnIndex == 2)
            {
                this.dgv_fastservice.Rows[this.dgv_fastservice.CurrentRow.Index].Cells[2].Value = 0;
            }
        }

        private void dgv_fastservice_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 2) && (e.RowIndex != this.dgv_fastservice.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_service_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (this.dgv_service.CurrentCell.ColumnIndex == 2)
            {
                this.dgv_service.Rows[this.dgv_service.CurrentRow.Index].Cells[2].Value = 0;
            }
        }

        private void dgv_service_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (this.dgv_service.Rows[this.dgv_service.CurrentRow.Index].Cells[2].Value.ToString() == "")
            {
                this.dgv_service.Rows[this.dgv_service.CurrentRow.Index].Cells[2].Value = "0";
            }
        }

        private void dgv_service_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == 2) && (e.RowIndex != this.dgv_service.NewRowIndex))
            {
                e.Value = double.Parse(e.Value.ToString()).ToString("#,##0.##");
            }
        }

        private void dgv_service_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(this.method_1);
            if (this.dgv_service.CurrentCell.ColumnIndex == 2)
            {
                TextBox control = e.Control as TextBox;
                if (control != null)
                {
                    control.KeyPress += new KeyPressEventHandler(this.method_1);
                }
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

        private void EslahResid_Click(object sender, EventArgs e)
        {
            this.int_3 = Convert.ToInt32(this.class2_1.method_5("SELECT IDENT_CURRENT('Orders')"));
            if (((this.txt_Count.Text == "") | (this.txt_Count.Text == null)) | (this.txt_Count.Text == "0"))
            {
                MessageBox.Show("عدد وارد شده صحیح نیست", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else
            {
                this.int_1 = Convert.ToInt32(this.class2_1.method_5("SELECT COUNT(*) FROM Orders"));
                if (this.int_1 > 0)
                {
                    if (this.txt_Count.Text == "1")
                    {
                        this.int_2 = Convert.ToInt32(this.txt_Count.Text);
                    }
                    else
                    {
                        this.int_2 = Convert.ToInt32(this.txt_Count.Text) - 1;
                    }
                }
                else if (this.int_3 > 1)
                {
                    this.int_2 = Convert.ToInt32(this.txt_Count.Text) - 1;
                }
                else
                {
                    this.int_2 = Convert.ToInt32(this.txt_Count.Text);
                }
                try
                {
                    this.int_0 = Convert.ToInt32(this.class2_1.method_5("SELECT MAX(ID) FROM Orders"));
                }
                catch
                {
                    this.int_0 = this.int_3;
                }
                if (Convert.ToInt32(this.txt_Count.Text) <= this.int_0)
                {
                    MessageBox.Show("عدد انتخابی شما باید بزرگتر از شماره آخرین رسید ثبت شده در بانک اطلاعاتی باشد\r\n شماره آخرین سفارش ثبت شده در بانک :  " + this.int_0, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    try
                    {
                        using (DbConnection connection = new SqlConnection(Class2.string_1))
                        {
                            connection.Open();
                            using (DbCommand command = new SqlCommand("DBCC CHECKIDENT('Orders', RESEED, " + this.int_2 + ");"))
                            {
                                command.Connection = connection;
                                command.ExecuteNonQuery();
                            }
                            connection.Close();
                            MessageBox.Show("تغییرات موردنظر با موفقیت ذخیره شد-جهت اعمال تغییرات نرم ا فزار بسته و مجددا اجرا خواهد شد");
                            Class1.string_6 = "1";
                            Application.Restart();
                        }
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "  خطای غیرمنتظره");
                        base.Close();
                    }
                }
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Probleminfo));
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
            this.tabPage4 = new TabPage();
            this.groupBox4 = new GroupBox();
            this.label10 = new Label();
            this.btn_save4 = new RadButton();
            this.btn_deleteg = new RadButton();
            this.label11 = new Label();
            this.label8 = new Label();
            this.label7 = new Label();
            this.label6 = new Label();
            this.cmb_Model = new ComboBox();
            this.label9 = new Label();
            this.txt_sbtsettype = new TextBox();
            this.label5 = new Label();
            this.label3 = new Label();
            this.txt_Mobtype = new TextBox();
            this.dgv_mobtype = new DataGridView();
            this.iDDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.modelnameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.groupidDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.tabPage3 = new TabPage();
            this.groupBox3 = new GroupBox();
            this.combo_motaale = new ComboBox();
            this.label21 = new Label();
            this.label18 = new Label();
            this.btn_save3 = new RadButton();
            this.label14 = new Label();
            this.dgv_accessory = new DataGridView();
            this.iDDataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.label2 = new Label();
            this.txt_Accessory = new TextBox();
            this.tabPage2 = new TabPage();
            this.groupBox1 = new GroupBox();
            this.combo_khadamat = new ComboBox();
            this.label20 = new Label();
            this.label16 = new Label();
            this.btn_save2 = new RadButton();
            this.label13 = new Label();
            this.btn_service = new RadButton();
            this.label15 = new Label();
            this.txt_hazineh = new TextBox();
            this.dgv_service = new DataGridView();
            this.iDDataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            this.otherservicesDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.Amount = new DataGridViewTextBoxColumn();
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.label1 = new Label();
            this.txt_services = new TextBox();
            this.tabPage1 = new TabPage();
            this.groupBox2 = new GroupBox();
            this.combo_irad = new ComboBox();
            this.label17 = new Label();
            this.label19 = new Label();
            this.btn_save1 = new RadButton();
            this.label12 = new Label();
            this.dgv_problem = new DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.label4 = new Label();
            this.txt_Problems = new TextBox();
            this.tabControl1 = new TabControl();
            this.tabPage5 = new TabPage();
            this.groupBox5 = new GroupBox();
            this.label24 = new Label();
            this.btn_savefastserv = new RadButton();
            this.label25 = new Label();
            this.btn_fastservice = new RadButton();
            this.label26 = new Label();
            this.txt_amountfast = new TextBox();
            this.dgv_fastservice = new DataGridView();
            this.iDDataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            this.accessoriesDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.problemsDataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.bindingSource_4 = new BindingSource(this.icontainer_0);
            this.label27 = new Label();
            this.txt_fastservice = new TextBox();
            this.tabPage6 = new TabPage();
            this.groupBox6 = new GroupBox();
            this.label23 = new Label();
            this.btn_Schgauranty = new RadButton();
            this.label28 = new Label();
            this.btn_addgauranty = new RadButton();
            this.dgv_gauranty = new DataGridView();
            this.dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            this.Namemodel = new DataGridViewTextBoxColumn();
            this.bindingSource_5 = new BindingSource(this.icontainer_0);
            this.label30 = new Label();
            this.txt_gaurantycom = new TextBox();
            this.tabPage8 = new TabPage();
            this.groupBox9 = new GroupBox();
            this.cmb_settypekar = new ComboBox();
            this.label34 = new Label();
            this.label35 = new Label();
            this.btn_Karsave = new RadButton();
            this.label36 = new Label();
            this.dgv_kar = new DataGridView();
            this.iDDataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            this.namemodelDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            this.bindingSource_6 = new BindingSource(this.icontainer_0);
            this.label37 = new Label();
            this.txt_Kar = new TextBox();
            this.tabPage7 = new TabPage();
            this.groupBox_0 = new GroupBox();
            this.cmb_search = new ComboBox();
            this.radButton2 = new RadButton();
            this.label38 = new Label();
            this.label39 = new Label();
            this.groupBox8 = new GroupBox();
            this.cmb_Rprman = new ComboBox();
            this.radButton1 = new RadButton();
            this.label29 = new Label();
            this.label33 = new Label();
            this.groupBox7 = new GroupBox();
            this.EslahResid = new RadButton();
            this.label31 = new Label();
            this.label32 = new Label();
            this.txt_Count = new TextBox();
            this.combo_pish = new ComboBox();
            this.label22 = new Label();
            this.btn_pishg = new RadButton();
            this.lba_size = new Label();
            this.combo_size = new ComboBox();
            this.probleminfoTableAdapter_0 = new ProbleminfoTableAdapter();
            this.serviceinfoTableAdapter_0 = new ServiceinfoTableAdapter();
            this.accessoryinfoTableAdapter_0 = new AccessoryinfoTableAdapter();
            this.setmodelTableAdapter_0 = new SetmodelTableAdapter();
            this.problemsinfoTableAdapter_0 = new ProblemsinfoTableAdapter();
            this.televisionTableAdapter_0 = new TelevisionTableAdapter();
            this.computerTableAdapter_0 = new ComputerTableAdapter();
            this.tabPage4.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.btn_save4.BeginInit();
            this.btn_deleteg.BeginInit();
            ((ISupportInitialize) this.dgv_mobtype).BeginInit();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.tabPage3.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.btn_save3.BeginInit();
            ((ISupportInitialize) this.dgv_accessory).BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            this.tabPage2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.btn_save2.BeginInit();
            this.btn_service.BeginInit();
            ((ISupportInitialize) this.dgv_service).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            this.tabPage1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_save1.BeginInit();
            ((ISupportInitialize) this.dgv_problem).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.btn_savefastserv.BeginInit();
            this.btn_fastservice.BeginInit();
            ((ISupportInitialize) this.dgv_fastservice).BeginInit();
            ((ISupportInitialize) this.bindingSource_4).BeginInit();
            this.tabPage6.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.btn_Schgauranty.BeginInit();
            this.btn_addgauranty.BeginInit();
            ((ISupportInitialize) this.dgv_gauranty).BeginInit();
            ((ISupportInitialize) this.bindingSource_5).BeginInit();
            this.tabPage8.SuspendLayout();
            this.groupBox9.SuspendLayout();
            this.btn_Karsave.BeginInit();
            ((ISupportInitialize) this.dgv_kar).BeginInit();
            ((ISupportInitialize) this.bindingSource_6).BeginInit();
            this.tabPage7.SuspendLayout();
            this.groupBox_0.SuspendLayout();
            this.radButton2.BeginInit();
            this.groupBox8.SuspendLayout();
            this.radButton1.BeginInit();
            this.groupBox7.SuspendLayout();
            this.EslahResid.BeginInit();
            this.btn_pishg.BeginInit();
            base.SuspendLayout();
            this.tabPage4.Controls.Add(this.groupBox4);
            this.tabPage4.Location = new Point(4, 0x1d);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new Padding(3);
            this.tabPage4.RightToLeft = RightToLeft.Yes;
            this.tabPage4.Size = new Size(0x357, 420);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "ثبت نام و مدل دستگاه";
            this.tabPage4.UseVisualStyleBackColor = true;
            this.groupBox4.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox4.BackColor = Color.Transparent;
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.btn_save4);
            this.groupBox4.Controls.Add(this.btn_deleteg);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.cmb_Model);
            this.groupBox4.Controls.Add(this.label9);
            this.groupBox4.Controls.Add(this.txt_sbtsettype);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.txt_Mobtype);
            this.groupBox4.Controls.Add(this.dgv_mobtype);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(12, 0x12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x340, 0x18c);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.label10.Anchor = AnchorStyles.Bottom;
            this.label10.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label10.Location = new Point(0x2f, 0x159);
            this.label10.Name = "label10";
            this.label10.Size = new Size(0x268, 0x2e);
            this.label10.TabIndex = 0x1c;
            this.label10.Text = manager.GetString("label10.Text");
            this.btn_save4.Anchor = AnchorStyles.Bottom;
            this.btn_save4.Cursor = Cursors.Hand;
            this.btn_save4.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_save4.Location = new Point(0x2a2, 0x160);
            this.btn_save4.Name = "btn_save4";
            this.btn_save4.Size = new Size(0x6f, 0x1f);
            this.btn_save4.TabIndex = 6;
            this.btn_save4.Text = "ذخیره تغییرات";
            this.btn_save4.Click += new EventHandler(this.btn_save4_Click);
            this.btn_deleteg.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_deleteg.Cursor = Cursors.Hand;
            this.btn_deleteg.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_deleteg.Location = new Point(0x18a, 0x3d);
            this.btn_deleteg.Name = "btn_deleteg";
            this.btn_deleteg.Size = new Size(0x48, 0x1f);
            this.btn_deleteg.TabIndex = 3;
            this.btn_deleteg.Text = "حذف گروه";
            this.btn_deleteg.Click += new EventHandler(this.btn_deleteg_Click);
            this.label11.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.label11.BackColor = Color.Lavender;
            this.label11.BorderStyle = BorderStyle.FixedSingle;
            this.label11.Font = new Font("Tahoma", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(20, 0xa2);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x92, 0xb2);
            this.label11.TabIndex = 0x20;
            this.label11.Text = "در این قسمت می توانید نام و مدل دستگاه هایی را که ثبت نموده اید مشاهده نمایید.                        برای نمایش نام و مدل دستگاه ها باید \"گروه دستگاه مورد نظر\"از قسمت بالا انتخاب شده باشد.";
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label8.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x51, 0x3e);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x134, 0x2a);
            this.label8.TabIndex = 0x1d;
            this.label8.Text = "بعد از ثبت گروه می توانید از این قسمت گروه مورد نظر را انتخاب کنید.برای حذف گروه می توانید از دکمه \"حذف گروه\" استفاده کنید.";
            this.label7.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label7.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x58, 0x7b);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x179, 0x21);
            this.label7.TabIndex = 0x1a;
            this.label7.Text = "در کادر مقابل نام و مدل دستگاه مورد نظر خود را وارد و برای ثبت دکمه Enter صفحه کلید را فشار دهید.";
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x2bf, 0x17);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x79, 0x15);
            this.label6.TabIndex = 0x19;
            this.label6.Text = "اضافه کردن گروه جدید:";
            this.cmb_Model.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0x1d7, 0x3d);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xe5, 0x1d);
            this.cmb_Model.TabIndex = 2;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.label9.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label9.Location = new Point(0x2bf, 0x41);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x48, 0x15);
            this.label9.TabIndex = 0x15;
            this.label9.Text = "انتخاب گروه:";
            this.txt_sbtsettype.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_sbtsettype.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_sbtsettype.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_sbtsettype.BackColor = Color.LightYellow;
            this.txt_sbtsettype.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_sbtsettype.Location = new Point(0x1d7, 20);
            this.txt_sbtsettype.Name = "txt_sbtsettype";
            this.txt_sbtsettype.RightToLeft = RightToLeft.Yes;
            this.txt_sbtsettype.Size = new Size(0xe5, 0x1c);
            this.txt_sbtsettype.TabIndex = 1;
            this.txt_sbtsettype.TextChanged += new EventHandler(this.txt_sbtsettype_TextChanged);
            this.txt_sbtsettype.Enter += new EventHandler(this.txt_sbtsettype_Enter);
            this.txt_sbtsettype.KeyDown += new KeyEventHandler(this.txt_sbtsettype_KeyDown);
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x5f, 20);
            this.label5.Name = "label5";
            this.label5.Size = new Size(370, 0x1c);
            this.label5.TabIndex = 0x17;
            this.label5.Text = "در کادر مقابل گروه دستگاه خود را وارد و  برای ثبت دکمه Enter صفحه کلید را فشار دهید.";
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x2c1, 0x7e);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x77, 0x15);
            this.label3.TabIndex = 9;
            this.label3.Text = "ثبت نام و مدل دستگاه:";
            this.txt_Mobtype.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Mobtype.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Mobtype.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_Mobtype.BackColor = Color.LightYellow;
            this.txt_Mobtype.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_Mobtype.Location = new Point(0x1d7, 0x7b);
            this.txt_Mobtype.Name = "txt_Mobtype";
            this.txt_Mobtype.RightToLeft = RightToLeft.Yes;
            this.txt_Mobtype.Size = new Size(0xe5, 0x1c);
            this.txt_Mobtype.TabIndex = 4;
            this.txt_Mobtype.TextChanged += new EventHandler(this.txt_Mobtype_TextChanged);
            this.txt_Mobtype.KeyDown += new KeyEventHandler(this.txt_Mobtype_KeyDown);
            this.dgv_mobtype.AllowUserToAddRows = false;
            this.dgv_mobtype.AllowUserToResizeColumns = false;
            this.dgv_mobtype.AllowUserToResizeRows = false;
            this.dgv_mobtype.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_mobtype.AutoGenerateColumns = false;
            this.dgv_mobtype.BackgroundColor = Color.Lavender;
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.BackColor = Color.PapayaWhip;
            style.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style.ForeColor = SystemColors.WindowText;
            style.Padding = new Padding(0, 2, 0, 2);
            style.SelectionBackColor = SystemColors.Highlight;
            style.SelectionForeColor = SystemColors.HighlightText;
            style.WrapMode = DataGridViewTriState.True;
            this.dgv_mobtype.ColumnHeadersDefaultCellStyle = style;
            this.dgv_mobtype.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_mobtype.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn, this.modelnameDataGridViewTextBoxColumn, this.groupidDataGridViewTextBoxColumn });
            this.dgv_mobtype.Cursor = Cursors.Default;
            this.dgv_mobtype.DataSource = this.bindingSource_3;
            this.dgv_mobtype.EnableHeadersVisualStyles = false;
            this.dgv_mobtype.Location = new Point(0xa7, 0xa2);
            this.dgv_mobtype.MultiSelect = false;
            this.dgv_mobtype.Name = "dgv_mobtype";
            this.dgv_mobtype.RowHeadersVisible = false;
            style2.BackColor = Color.Lavender;
            style2.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style2.SelectionBackColor = Color.Thistle;
            style2.SelectionForeColor = Color.Black;
            this.dgv_mobtype.RowsDefaultCellStyle = style2;
            this.dgv_mobtype.RowTemplate.Height = 0x20;
            this.dgv_mobtype.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_mobtype.Size = new Size(0x293, 0xb2);
            this.dgv_mobtype.TabIndex = 5;
            this.dgv_mobtype.TabStop = false;
            this.iDDataGridViewTextBoxColumn.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn.Name = "iDDataGridViewTextBoxColumn";
            this.iDDataGridViewTextBoxColumn.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn.Width = 90;
            this.modelnameDataGridViewTextBoxColumn.DataPropertyName = "Modelname";
            this.modelnameDataGridViewTextBoxColumn.HeaderText = "نام و مدل دستگاه";
            this.modelnameDataGridViewTextBoxColumn.Name = "modelnameDataGridViewTextBoxColumn";
            this.modelnameDataGridViewTextBoxColumn.Width = 350;
            this.groupidDataGridViewTextBoxColumn.DataPropertyName = "Groupid";
            this.groupidDataGridViewTextBoxColumn.HeaderText = "گروه دستگاه";
            this.groupidDataGridViewTextBoxColumn.Name = "groupidDataGridViewTextBoxColumn";
            this.groupidDataGridViewTextBoxColumn.ReadOnly = true;
            this.groupidDataGridViewTextBoxColumn.Width = 110;
            this.bindingSource_3.DataMember = "Setmodel";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.tabPage3.Controls.Add(this.groupBox3);
            this.tabPage3.Location = new Point(4, 0x1d);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new Padding(3);
            this.tabPage3.RightToLeft = RightToLeft.Yes;
            this.tabPage3.Size = new Size(0x357, 420);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "ثبت متعلقات";
            this.tabPage3.UseVisualStyleBackColor = true;
            this.groupBox3.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox3.BackColor = Color.Transparent;
            this.groupBox3.Controls.Add(this.combo_motaale);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Controls.Add(this.btn_save3);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.dgv_accessory);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.txt_Accessory);
            this.groupBox3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox3.Location = new Point(6, 0x10);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x34b, 0x18e);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "ثبت متعلقات";
            this.combo_motaale.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.combo_motaale.DropDownStyle = ComboBoxStyle.DropDownList;
            this.combo_motaale.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.combo_motaale.FormattingEnabled = true;
            this.combo_motaale.Location = new Point(0x25d, 0x1b);
            this.combo_motaale.Name = "combo_motaale";
            this.combo_motaale.Size = new Size(0x9b, 0x1d);
            this.combo_motaale.TabIndex = 0x1a;
            this.combo_motaale.SelectedIndexChanged += new EventHandler(this.combo_motaale_SelectedIndexChanged);
            this.label21.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label21.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label21.Location = new Point(0x2fb, 0x1f);
            this.label21.Name = "label21";
            this.label21.Size = new Size(0x48, 0x15);
            this.label21.TabIndex = 0x1b;
            this.label21.Text = "انتخاب گروه:";
            this.label18.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label18.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label18.Location = new Point(0x5e, 0x15a);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x268, 0x2e);
            this.label18.TabIndex = 0x1c;
            this.label18.Text = manager.GetString("label18.Text");
            this.btn_save3.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_save3.Cursor = Cursors.Hand;
            this.btn_save3.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_save3.Location = new Point(0x2d1, 0x161);
            this.btn_save3.Name = "btn_save3";
            this.btn_save3.Size = new Size(0x6f, 0x1f);
            this.btn_save3.TabIndex = 3;
            this.btn_save3.Text = "ذخیره تغییرات";
            this.btn_save3.Click += new EventHandler(this.btn_save3_Click);
            this.label14.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label14.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label14.Location = new Point(0x4f, 0x19);
            this.label14.Name = "label14";
            this.label14.Size = new Size(0xc1, 0x2d);
            this.label14.TabIndex = 0x15;
            this.label14.Text = "در کادر مقابل لوازم همراه مورد نظر را وارد و برای ثبت در لیست متعلقات دکمه Enter صفحه کلید را فشار دهید.";
            this.dgv_accessory.AllowUserToAddRows = false;
            this.dgv_accessory.AllowUserToResizeColumns = false;
            this.dgv_accessory.AllowUserToResizeRows = false;
            this.dgv_accessory.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_accessory.AutoGenerateColumns = false;
            this.dgv_accessory.BackgroundColor = Color.Lavender;
            style3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style3.BackColor = Color.PapayaWhip;
            style3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style3.ForeColor = SystemColors.WindowText;
            style3.Padding = new Padding(0, 2, 0, 2);
            style3.SelectionBackColor = SystemColors.Highlight;
            style3.SelectionForeColor = SystemColors.HighlightText;
            style3.WrapMode = DataGridViewTriState.True;
            this.dgv_accessory.ColumnHeadersDefaultCellStyle = style3;
            this.dgv_accessory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_accessory.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn3, this.accessoriesDataGridViewTextBoxColumn });
            this.dgv_accessory.Cursor = Cursors.Default;
            this.dgv_accessory.DataSource = this.bindingSource_2;
            this.dgv_accessory.EnableHeadersVisualStyles = false;
            this.dgv_accessory.Location = new Point(6, 0x49);
            this.dgv_accessory.MultiSelect = false;
            this.dgv_accessory.Name = "dgv_accessory";
            this.dgv_accessory.RowHeadersVisible = false;
            style4.BackColor = Color.Lavender;
            style4.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style4.SelectionBackColor = Color.Thistle;
            style4.SelectionForeColor = Color.Black;
            this.dgv_accessory.RowsDefaultCellStyle = style4;
            this.dgv_accessory.RowTemplate.Height = 0x20;
            this.dgv_accessory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_accessory.Size = new Size(0x33f, 0x10a);
            this.dgv_accessory.TabIndex = 2;
            this.dgv_accessory.TabStop = false;
            this.iDDataGridViewTextBoxColumn3.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn3.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn3.Name = "iDDataGridViewTextBoxColumn3";
            this.iDDataGridViewTextBoxColumn3.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn3.Width = 90;
            this.accessoriesDataGridViewTextBoxColumn.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn.HeaderText = "متعلقات";
            this.accessoriesDataGridViewTextBoxColumn.Name = "accessoriesDataGridViewTextBoxColumn";
            this.accessoriesDataGridViewTextBoxColumn.Width = 450;
            this.bindingSource_2.DataMember = "Accessoryinfo";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.label2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x202, 0x20);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x4e, 0x15);
            this.label2.TabIndex = 9;
            this.label2.Text = "شرح متعلقات:";
            this.txt_Accessory.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Accessory.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Accessory.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_Accessory.BackColor = Color.LightYellow;
            this.txt_Accessory.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_Accessory.Location = new Point(0x116, 0x1c);
            this.txt_Accessory.Name = "txt_Accessory";
            this.txt_Accessory.RightToLeft = RightToLeft.Yes;
            this.txt_Accessory.Size = new Size(0xea, 0x1c);
            this.txt_Accessory.TabIndex = 1;
            this.txt_Accessory.TextChanged += new EventHandler(this.txt_Accessory_TextChanged);
            this.txt_Accessory.Enter += new EventHandler(this.txt_Accessory_Enter);
            this.txt_Accessory.KeyDown += new KeyEventHandler(this.txt_Accessory_KeyDown);
            this.tabPage2.Controls.Add(this.groupBox1);
            this.tabPage2.Location = new Point(4, 0x1d);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new Padding(3);
            this.tabPage2.RightToLeft = RightToLeft.Yes;
            this.tabPage2.Size = new Size(0x357, 420);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ثبت خدمات";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.groupBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox1.BackColor = Color.Transparent;
            this.groupBox1.Controls.Add(this.combo_khadamat);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.btn_save2);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.btn_service);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txt_hazineh);
            this.groupBox1.Controls.Add(this.dgv_service);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txt_services);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(6, 0x10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x34b, 0x18e);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ثبت خدمات";
            this.combo_khadamat.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.combo_khadamat.DropDownStyle = ComboBoxStyle.DropDownList;
            this.combo_khadamat.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.combo_khadamat.FormattingEnabled = true;
            this.combo_khadamat.Location = new Point(0x25e, 0x1d);
            this.combo_khadamat.Name = "combo_khadamat";
            this.combo_khadamat.Size = new Size(0x99, 0x1d);
            this.combo_khadamat.TabIndex = 0x18;
            this.combo_khadamat.SelectedIndexChanged += new EventHandler(this.combo_khadamat_SelectedIndexChanged);
            this.label20.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label20.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label20.Location = new Point(0x2fa, 0x21);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x48, 0x15);
            this.label20.TabIndex = 0x19;
            this.label20.Text = "انتخاب گروه:";
            this.label16.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label16.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label16.Location = new Point(0x63, 0x15b);
            this.label16.Name = "label16";
            this.label16.Size = new Size(0x268, 0x2e);
            this.label16.TabIndex = 0x18;
            this.label16.Text = manager.GetString("label16.Text");
            this.btn_save2.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_save2.Cursor = Cursors.Hand;
            this.btn_save2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_save2.Location = new Point(0x2d6, 0x162);
            this.btn_save2.Name = "btn_save2";
            this.btn_save2.Size = new Size(0x6f, 0x1f);
            this.btn_save2.TabIndex = 5;
            this.btn_save2.Text = "ذخیره تغییرات";
            this.btn_save2.Click += new EventHandler(this.btn_save2_Click);
            this.label13.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label13.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0x4f, 0x1b);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0xb3, 0x35);
            this.label13.TabIndex = 0x16;
            this.label13.Text = "در این قسمت می توانید خدمات مورد نظر خود را برای استفاده در هنگام ثبت سفارش به همراه قیمت خدمات وارد نمایید.";
            this.btn_service.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_service.Cursor = Cursors.Hand;
            this.btn_service.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_service.Location = new Point(0x113, 60);
            this.btn_service.Name = "btn_service";
            this.btn_service.Size = new Size(0x5e, 0x1c);
            this.btn_service.TabIndex = 3;
            this.btn_service.Text = "افزودن به لیست";
            this.btn_service.Click += new EventHandler(this.btn_service_Click);
            this.label15.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0x204, 0x3e);
            this.label15.Name = "label15";
            this.label15.Size = new Size(40, 0x15);
            this.label15.TabIndex = 0x17;
            this.label15.Text = "قیمت:";
            this.txt_hazineh.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_hazineh.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_hazineh.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_hazineh.BackColor = Color.LightYellow;
            this.txt_hazineh.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_hazineh.Location = new Point(0x177, 60);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.RightToLeft = RightToLeft.Yes;
            this.txt_hazineh.Size = new Size(0x88, 0x1c);
            this.txt_hazineh.TabIndex = 2;
            this.txt_hazineh.Text = "0";
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyDown += new KeyEventHandler(this.txt_hazineh_KeyDown);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.dgv_service.AllowUserToAddRows = false;
            this.dgv_service.AllowUserToResizeColumns = false;
            this.dgv_service.AllowUserToResizeRows = false;
            this.dgv_service.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_service.AutoGenerateColumns = false;
            this.dgv_service.BackgroundColor = Color.Lavender;
            style5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style5.BackColor = Color.PapayaWhip;
            style5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style5.ForeColor = SystemColors.WindowText;
            style5.Padding = new Padding(0, 2, 0, 2);
            style5.SelectionBackColor = SystemColors.Highlight;
            style5.SelectionForeColor = SystemColors.HighlightText;
            style5.WrapMode = DataGridViewTriState.True;
            this.dgv_service.ColumnHeadersDefaultCellStyle = style5;
            this.dgv_service.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_service.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn2, this.otherservicesDataGridViewTextBoxColumn, this.Amount });
            this.dgv_service.Cursor = Cursors.Default;
            this.dgv_service.DataSource = this.bindingSource_1;
            this.dgv_service.EnableHeadersVisualStyles = false;
            this.dgv_service.Location = new Point(6, 0x5c);
            this.dgv_service.MultiSelect = false;
            this.dgv_service.Name = "dgv_service";
            this.dgv_service.RowHeadersVisible = false;
            style6.BackColor = Color.Lavender;
            style6.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style6.SelectionBackColor = Color.Thistle;
            style6.SelectionForeColor = Color.Black;
            this.dgv_service.RowsDefaultCellStyle = style6;
            this.dgv_service.RowTemplate.Height = 0x20;
            this.dgv_service.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_service.Size = new Size(0x33f, 250);
            this.dgv_service.TabIndex = 4;
            this.dgv_service.TabStop = false;
            this.dgv_service.CellBeginEdit += new DataGridViewCellCancelEventHandler(this.dgv_service_CellBeginEdit);
            this.dgv_service.CellEndEdit += new DataGridViewCellEventHandler(this.dgv_service_CellEndEdit);
            this.dgv_service.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_service_CellFormatting);
            this.dgv_service.EditingControlShowing += new DataGridViewEditingControlShowingEventHandler(this.dgv_service_EditingControlShowing);
            this.iDDataGridViewTextBoxColumn2.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn2.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn2.Name = "iDDataGridViewTextBoxColumn2";
            this.iDDataGridViewTextBoxColumn2.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn2.Width = 90;
            this.otherservicesDataGridViewTextBoxColumn.DataPropertyName = "Otherservices";
            this.otherservicesDataGridViewTextBoxColumn.HeaderText = "خدمات";
            this.otherservicesDataGridViewTextBoxColumn.Name = "otherservicesDataGridViewTextBoxColumn";
            this.otherservicesDataGridViewTextBoxColumn.Width = 450;
            this.Amount.DataPropertyName = "Amount";
            this.Amount.HeaderText = "قیمت";
            this.Amount.Name = "Amount";
            this.Amount.Width = 140;
            this.bindingSource_1.DataMember = "Serviceinfo";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.label1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x204, 0x1d);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x4a, 0x15);
            this.label1.TabIndex = 9;
            this.label1.Text = "شرح خدمات:";
            this.txt_services.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_services.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_services.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_services.BackColor = Color.LightYellow;
            this.txt_services.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_services.Location = new Point(0x113, 0x1b);
            this.txt_services.Name = "txt_services";
            this.txt_services.RightToLeft = RightToLeft.Yes;
            this.txt_services.Size = new Size(0xec, 0x1c);
            this.txt_services.TabIndex = 1;
            this.txt_services.Enter += new EventHandler(this.txt_services_Enter);
            this.txt_services.KeyDown += new KeyEventHandler(this.txt_services_KeyDown);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Location = new Point(4, 0x1d);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new Padding(3);
            this.tabPage1.RightToLeft = RightToLeft.Yes;
            this.tabPage1.Size = new Size(0x357, 420);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "ثبت ایرادات";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.groupBox2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox2.BackColor = Color.Transparent;
            this.groupBox2.Controls.Add(this.combo_irad);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Controls.Add(this.btn_save1);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.dgv_problem);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txt_Problems);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(6, 0x10);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x34b, 0x18e);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "ثبت ایرادها";
            this.combo_irad.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.combo_irad.DropDownStyle = ComboBoxStyle.DropDownList;
            this.combo_irad.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.combo_irad.FormattingEnabled = true;
            this.combo_irad.Location = new Point(0x265, 0x1c);
            this.combo_irad.Name = "combo_irad";
            this.combo_irad.Size = new Size(0x90, 0x1d);
            this.combo_irad.TabIndex = 0x16;
            this.combo_irad.SelectedIndexChanged += new EventHandler(this.combo_irad_SelectedIndexChanged);
            this.label17.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label17.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label17.Location = new Point(0x5f, 0x15a);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0x268, 0x2e);
            this.label17.TabIndex = 0x1a;
            this.label17.Text = manager.GetString("label17.Text");
            this.label19.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label19.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(0x2f9, 30);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x48, 0x15);
            this.label19.TabIndex = 0x17;
            this.label19.Text = "انتخاب گروه:";
            this.btn_save1.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_save1.Cursor = Cursors.Hand;
            this.btn_save1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_save1.Location = new Point(0x2d2, 0x161);
            this.btn_save1.Name = "btn_save1";
            this.btn_save1.Size = new Size(0x6f, 0x1f);
            this.btn_save1.TabIndex = 3;
            this.btn_save1.Text = "ذخیره تغییرات";
            this.btn_save1.Click += new EventHandler(this.btn_save1_Click);
            this.label12.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label12.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x4f, 0x18);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0xd1, 0x2a);
            this.label12.TabIndex = 10;
            this.label12.Text = "در کادر مقابل ایراد مورد نظر را وارد و برای ثبت در لیست ایرادات دکمه Enter صفحه کلید را فشار دهید.";
            this.dgv_problem.AllowUserToAddRows = false;
            this.dgv_problem.AllowUserToResizeColumns = false;
            this.dgv_problem.AllowUserToResizeRows = false;
            this.dgv_problem.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_problem.AutoGenerateColumns = false;
            this.dgv_problem.BackgroundColor = Color.Lavender;
            style7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style7.BackColor = Color.PapayaWhip;
            style7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style7.ForeColor = SystemColors.WindowText;
            style7.Padding = new Padding(0, 2, 0, 2);
            style7.SelectionBackColor = SystemColors.Highlight;
            style7.SelectionForeColor = SystemColors.HighlightText;
            style7.WrapMode = DataGridViewTriState.True;
            this.dgv_problem.ColumnHeadersDefaultCellStyle = style7;
            this.dgv_problem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_problem.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn1, this.problemsDataGridViewTextBoxColumn });
            this.dgv_problem.Cursor = Cursors.Default;
            this.dgv_problem.DataSource = this.bindingSource_0;
            this.dgv_problem.EnableHeadersVisualStyles = false;
            this.dgv_problem.Location = new Point(6, 0x45);
            this.dgv_problem.MultiSelect = false;
            this.dgv_problem.Name = "dgv_problem";
            this.dgv_problem.RowHeadersVisible = false;
            style8.BackColor = Color.Lavender;
            style8.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style8.SelectionBackColor = Color.Thistle;
            style8.SelectionForeColor = Color.Black;
            this.dgv_problem.RowsDefaultCellStyle = style8;
            this.dgv_problem.RowTemplate.Height = 0x20;
            this.dgv_problem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_problem.Size = new Size(0x33f, 270);
            this.dgv_problem.TabIndex = 2;
            this.dgv_problem.TabStop = false;
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Width = 90;
            this.problemsDataGridViewTextBoxColumn.DataPropertyName = "Problems";
            this.problemsDataGridViewTextBoxColumn.HeaderText = "ایراد ها";
            this.problemsDataGridViewTextBoxColumn.Name = "problemsDataGridViewTextBoxColumn";
            this.problemsDataGridViewTextBoxColumn.Width = 450;
            this.bindingSource_0.DataMember = "Probleminfo";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x215, 0x1f);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x3d, 0x15);
            this.label4.TabIndex = 9;
            this.label4.Text = "شرح ایراد:";
            this.txt_Problems.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Problems.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Problems.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_Problems.BackColor = Color.LightYellow;
            this.txt_Problems.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_Problems.Location = new Point(0x126, 0x1c);
            this.txt_Problems.Name = "txt_Problems";
            this.txt_Problems.RightToLeft = RightToLeft.Yes;
            this.txt_Problems.Size = new Size(0xed, 0x1c);
            this.txt_Problems.TabIndex = 1;
            this.txt_Problems.TextChanged += new EventHandler(this.txt_Problems_TextChanged);
            this.txt_Problems.Enter += new EventHandler(this.oniruJsZoZN);
            this.txt_Problems.KeyDown += new KeyEventHandler(this.txt_Problems_KeyDown);
            this.tabControl1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Controls.Add(this.tabPage8);
            this.tabControl1.Controls.Add(this.tabPage7);
            this.tabControl1.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.tabControl1.ItemSize = new Size(0x4d, 0x19);
            this.tabControl1.Location = new Point(4, 6);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeftLayout = true;
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(0x35f, 0x1c5);
            this.tabControl1.TabIndex = 20;
            this.tabControl1.TabStop = false;
            this.tabControl1.SelectedIndexChanged += new EventHandler(this.tabControl1_SelectedIndexChanged);
            this.tabControl1.Selected += new TabControlEventHandler(this.tabControl1_Selected);
            this.tabPage5.Controls.Add(this.groupBox5);
            this.tabPage5.Location = new Point(4, 0x1d);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new Padding(3);
            this.tabPage5.Size = new Size(0x357, 420);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "ثبت خدمات فوری";
            this.tabPage5.UseVisualStyleBackColor = true;
            this.groupBox5.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox5.BackColor = Color.Transparent;
            this.groupBox5.Controls.Add(this.label24);
            this.groupBox5.Controls.Add(this.btn_savefastserv);
            this.groupBox5.Controls.Add(this.label25);
            this.groupBox5.Controls.Add(this.btn_fastservice);
            this.groupBox5.Controls.Add(this.label26);
            this.groupBox5.Controls.Add(this.txt_amountfast);
            this.groupBox5.Controls.Add(this.dgv_fastservice);
            this.groupBox5.Controls.Add(this.label27);
            this.groupBox5.Controls.Add(this.txt_fastservice);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(6, 11);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x34b, 0x18e);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "ثبت خدمات";
            this.label24.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label24.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label24.Location = new Point(0x63, 0x15b);
            this.label24.Name = "label24";
            this.label24.Size = new Size(0x268, 0x2e);
            this.label24.TabIndex = 0x18;
            this.label24.Text = manager.GetString("label24.Text");
            this.btn_savefastserv.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_savefastserv.Cursor = Cursors.Hand;
            this.btn_savefastserv.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_savefastserv.Location = new Point(0x2d6, 0x162);
            this.btn_savefastserv.Name = "btn_savefastserv";
            this.btn_savefastserv.Size = new Size(0x6f, 0x1f);
            this.btn_savefastserv.TabIndex = 5;
            this.btn_savefastserv.Text = "ذخیره تغییرات";
            this.btn_savefastserv.Click += new EventHandler(this.btn_savefastserv_Click);
            this.label25.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label25.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label25.Location = new Point(0x4f, 0x1b);
            this.label25.Name = "label25";
            this.label25.Size = new Size(0xb3, 0x35);
            this.label25.TabIndex = 0x16;
            this.label25.Text = "در این قسمت می توانید خدمات مورد نظر خود را برای استفاده در قسمت خدمات فوری به همراه قیمت خدمات وارد نمایید.";
            this.btn_fastservice.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_fastservice.Cursor = Cursors.Hand;
            this.btn_fastservice.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_fastservice.Location = new Point(0x113, 60);
            this.btn_fastservice.Name = "btn_fastservice";
            this.btn_fastservice.Size = new Size(0xb5, 0x1c);
            this.btn_fastservice.TabIndex = 3;
            this.btn_fastservice.Text = "افزودن به لیست";
            this.btn_fastservice.Click += new EventHandler(this.btn_fastservice_Click);
            this.label26.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label26.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label26.Location = new Point(0x2c5, 0x3e);
            this.label26.Name = "label26";
            this.label26.Size = new Size(40, 0x15);
            this.label26.TabIndex = 0x17;
            this.label26.Text = "قیمت:";
            this.txt_amountfast.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_amountfast.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_amountfast.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_amountfast.BackColor = Color.LightYellow;
            this.txt_amountfast.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_amountfast.Location = new Point(0x1ce, 60);
            this.txt_amountfast.Name = "txt_amountfast";
            this.txt_amountfast.RightToLeft = RightToLeft.Yes;
            this.txt_amountfast.Size = new Size(210, 0x1c);
            this.txt_amountfast.TabIndex = 2;
            this.txt_amountfast.Text = "0";
            this.txt_amountfast.TextAlign = HorizontalAlignment.Center;
            this.txt_amountfast.TextChanged += new EventHandler(this.txt_amountfast_TextChanged);
            this.txt_amountfast.KeyDown += new KeyEventHandler(this.txt_amountfast_KeyDown);
            this.dgv_fastservice.AllowUserToAddRows = false;
            this.dgv_fastservice.AllowUserToResizeColumns = false;
            this.dgv_fastservice.AllowUserToResizeRows = false;
            this.dgv_fastservice.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_fastservice.AutoGenerateColumns = false;
            this.dgv_fastservice.BackgroundColor = Color.Lavender;
            style9.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style9.BackColor = Color.PapayaWhip;
            style9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style9.ForeColor = SystemColors.WindowText;
            style9.Padding = new Padding(0, 2, 0, 2);
            style9.SelectionBackColor = SystemColors.Highlight;
            style9.SelectionForeColor = SystemColors.HighlightText;
            style9.WrapMode = DataGridViewTriState.True;
            this.dgv_fastservice.ColumnHeadersDefaultCellStyle = style9;
            this.dgv_fastservice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_fastservice.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn4, this.accessoriesDataGridViewTextBoxColumn1, this.problemsDataGridViewTextBoxColumn1 });
            this.dgv_fastservice.Cursor = Cursors.Default;
            this.dgv_fastservice.DataSource = this.bindingSource_4;
            this.dgv_fastservice.EnableHeadersVisualStyles = false;
            this.dgv_fastservice.Location = new Point(6, 0x5c);
            this.dgv_fastservice.MultiSelect = false;
            this.dgv_fastservice.Name = "dgv_fastservice";
            this.dgv_fastservice.RowHeadersVisible = false;
            style10.BackColor = Color.Lavender;
            style10.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style10.SelectionBackColor = Color.Thistle;
            style10.SelectionForeColor = Color.Black;
            this.dgv_fastservice.RowsDefaultCellStyle = style10;
            this.dgv_fastservice.RowTemplate.Height = 0x20;
            this.dgv_fastservice.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_fastservice.Size = new Size(0x33f, 250);
            this.dgv_fastservice.TabIndex = 4;
            this.dgv_fastservice.TabStop = false;
            this.dgv_fastservice.CellBeginEdit += new DataGridViewCellCancelEventHandler(this.dgv_fastservice_CellBeginEdit);
            this.dgv_fastservice.CellFormatting += new DataGridViewCellFormattingEventHandler(this.dgv_fastservice_CellFormatting);
            this.iDDataGridViewTextBoxColumn4.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn4.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn4.Name = "iDDataGridViewTextBoxColumn4";
            this.iDDataGridViewTextBoxColumn4.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn4.Width = 200;
            this.accessoriesDataGridViewTextBoxColumn1.DataPropertyName = "Accessories";
            this.accessoriesDataGridViewTextBoxColumn1.HeaderText = "شرح خدمت فوری";
            this.accessoriesDataGridViewTextBoxColumn1.Name = "accessoriesDataGridViewTextBoxColumn1";
            this.accessoriesDataGridViewTextBoxColumn1.Width = 300;
            this.problemsDataGridViewTextBoxColumn1.DataPropertyName = "Problems";
            this.problemsDataGridViewTextBoxColumn1.HeaderText = "قیمت";
            this.problemsDataGridViewTextBoxColumn1.Name = "problemsDataGridViewTextBoxColumn1";
            this.problemsDataGridViewTextBoxColumn1.Width = 150;
            this.bindingSource_4.DataMember = "Problemsinfo";
            this.bindingSource_4.DataSource = this.databaseDataSet_0;
            this.label27.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label27.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label27.Location = new Point(0x2a6, 0x1d);
            this.label27.Name = "label27";
            this.label27.Size = new Size(0x69, 0x15);
            this.label27.TabIndex = 9;
            this.label27.Text = "شرح خدمت فوری:";
            this.txt_fastservice.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_fastservice.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_fastservice.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_fastservice.BackColor = Color.LightYellow;
            this.txt_fastservice.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_fastservice.Location = new Point(0x113, 0x1b);
            this.txt_fastservice.Name = "txt_fastservice";
            this.txt_fastservice.RightToLeft = RightToLeft.Yes;
            this.txt_fastservice.Size = new Size(0x18d, 0x1c);
            this.txt_fastservice.TabIndex = 1;
            this.txt_fastservice.TextChanged += new EventHandler(this.txt_fastservice_TextChanged);
            this.txt_fastservice.Enter += new EventHandler(this.txt_fastservice_Enter);
            this.txt_fastservice.KeyDown += new KeyEventHandler(this.txt_fastservice_KeyDown);
            this.tabPage6.Controls.Add(this.groupBox6);
            this.tabPage6.Location = new Point(4, 0x1d);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new Padding(3);
            this.tabPage6.Size = new Size(0x357, 420);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "ثبت شرکت های گارانتی";
            this.tabPage6.UseVisualStyleBackColor = true;
            this.groupBox6.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox6.BackColor = Color.Transparent;
            this.groupBox6.Controls.Add(this.label23);
            this.groupBox6.Controls.Add(this.btn_Schgauranty);
            this.groupBox6.Controls.Add(this.label28);
            this.groupBox6.Controls.Add(this.btn_addgauranty);
            this.groupBox6.Controls.Add(this.dgv_gauranty);
            this.groupBox6.Controls.Add(this.label30);
            this.groupBox6.Controls.Add(this.txt_gaurantycom);
            this.groupBox6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox6.Location = new Point(6, 11);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x34b, 0x18e);
            this.groupBox6.TabIndex = 0x1a;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "ثبت شرکت های گارانتی";
            this.label23.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label23.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label23.Location = new Point(0x63, 0x15b);
            this.label23.Name = "label23";
            this.label23.Size = new Size(0x268, 0x2e);
            this.label23.TabIndex = 0x18;
            this.label23.Text = manager.GetString("label23.Text");
            this.btn_Schgauranty.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Schgauranty.Cursor = Cursors.Hand;
            this.btn_Schgauranty.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Schgauranty.Location = new Point(0x2d6, 0x162);
            this.btn_Schgauranty.Name = "btn_Schgauranty";
            this.btn_Schgauranty.Size = new Size(0x6f, 0x1f);
            this.btn_Schgauranty.TabIndex = 5;
            this.btn_Schgauranty.Text = "ذخیره تغییرات";
            this.btn_Schgauranty.Click += new EventHandler(this.btn_Schgauranty_Click);
            this.label28.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label28.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label28.Location = new Point(0x4f, 0x1d);
            this.label28.Name = "label28";
            this.label28.Size = new Size(0xb3, 0x35);
            this.label28.TabIndex = 0x16;
            this.label28.Text = "در این قسمت می توانید شرکت های گارانتی مورد نظر خود را برای استفاده در فرم ثبت سفارش تعمیر وارد نمایید.";
            this.btn_addgauranty.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.btn_addgauranty.Cursor = Cursors.Hand;
            this.btn_addgauranty.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_addgauranty.Location = new Point(0x11f, 0x27);
            this.btn_addgauranty.Name = "btn_addgauranty";
            this.btn_addgauranty.Size = new Size(0x6b, 0x1c);
            this.btn_addgauranty.TabIndex = 3;
            this.btn_addgauranty.Text = "افزودن به لیست";
            this.btn_addgauranty.Click += new EventHandler(this.btn_addgauranty_Click);
            this.dgv_gauranty.AllowUserToAddRows = false;
            this.dgv_gauranty.AllowUserToResizeColumns = false;
            this.dgv_gauranty.AllowUserToResizeRows = false;
            this.dgv_gauranty.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_gauranty.AutoGenerateColumns = false;
            this.dgv_gauranty.BackgroundColor = Color.Lavender;
            style11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style11.BackColor = Color.PapayaWhip;
            style11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style11.ForeColor = SystemColors.WindowText;
            style11.Padding = new Padding(0, 2, 0, 2);
            style11.SelectionBackColor = SystemColors.Highlight;
            style11.SelectionForeColor = SystemColors.HighlightText;
            style11.WrapMode = DataGridViewTriState.True;
            this.dgv_gauranty.ColumnHeadersDefaultCellStyle = style11;
            this.dgv_gauranty.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_gauranty.Columns.AddRange(new DataGridViewColumn[] { this.dataGridViewTextBoxColumn1, this.Namemodel });
            this.dgv_gauranty.Cursor = Cursors.Default;
            this.dgv_gauranty.DataSource = this.bindingSource_5;
            this.dgv_gauranty.EnableHeadersVisualStyles = false;
            this.dgv_gauranty.Location = new Point(6, 0x5c);
            this.dgv_gauranty.MultiSelect = false;
            this.dgv_gauranty.Name = "dgv_gauranty";
            this.dgv_gauranty.RowHeadersVisible = false;
            style12.BackColor = Color.Lavender;
            style12.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style12.SelectionBackColor = Color.Thistle;
            style12.SelectionForeColor = Color.Black;
            this.dgv_gauranty.RowsDefaultCellStyle = style12;
            this.dgv_gauranty.RowTemplate.Height = 0x20;
            this.dgv_gauranty.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_gauranty.Size = new Size(0x33f, 250);
            this.dgv_gauranty.TabIndex = 4;
            this.dgv_gauranty.TabStop = false;
            this.dataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.dataGridViewTextBoxColumn1.HeaderText = "کد";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 90;
            this.Namemodel.DataPropertyName = "Namemodel";
            this.Namemodel.HeaderText = "نام شرکت گارانتی";
            this.Namemodel.Name = "Namemodel";
            this.Namemodel.Width = 650;
            this.bindingSource_5.DataMember = "Television";
            this.bindingSource_5.DataSource = this.databaseDataSet_0;
            this.label30.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label30.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label30.Location = new Point(0x301, 0x29);
            this.label30.Name = "label30";
            this.label30.Size = new Size(0x43, 0x15);
            this.label30.TabIndex = 9;
            this.label30.Text = "نام شرکت:";
            this.txt_gaurantycom.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_gaurantycom.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_gaurantycom.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_gaurantycom.BackColor = Color.LightYellow;
            this.txt_gaurantycom.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_gaurantycom.Location = new Point(400, 0x27);
            this.txt_gaurantycom.Name = "txt_gaurantycom";
            this.txt_gaurantycom.RightToLeft = RightToLeft.Yes;
            this.txt_gaurantycom.Size = new Size(0x16b, 0x1c);
            this.txt_gaurantycom.TabIndex = 1;
            this.txt_gaurantycom.Enter += new EventHandler(this.txt_gaurantycom_Enter);
            this.txt_gaurantycom.KeyDown += new KeyEventHandler(this.txt_gaurantycom_KeyDown);
            this.tabPage8.Controls.Add(this.groupBox9);
            this.tabPage8.Location = new Point(4, 0x1d);
            this.tabPage8.Name = "tabPage8";
            this.tabPage8.Padding = new Padding(3);
            this.tabPage8.Size = new Size(0x357, 420);
            this.tabPage8.TabIndex = 7;
            this.tabPage8.Text = "ثبت موارد انجام شده";
            this.tabPage8.UseVisualStyleBackColor = true;
            this.tabPage8.Click += new EventHandler(this.tabPage8_Click);
            this.groupBox9.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.groupBox9.BackColor = Color.Transparent;
            this.groupBox9.Controls.Add(this.cmb_settypekar);
            this.groupBox9.Controls.Add(this.label34);
            this.groupBox9.Controls.Add(this.label35);
            this.groupBox9.Controls.Add(this.btn_Karsave);
            this.groupBox9.Controls.Add(this.label36);
            this.groupBox9.Controls.Add(this.dgv_kar);
            this.groupBox9.Controls.Add(this.label37);
            this.groupBox9.Controls.Add(this.txt_Kar);
            this.groupBox9.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox9.Location = new Point(6, 0x10);
            this.groupBox9.Name = "groupBox9";
            this.groupBox9.Size = new Size(0x34b, 0x18e);
            this.groupBox9.TabIndex = 0x1a;
            this.groupBox9.TabStop = false;
            this.groupBox9.Text = "عناوین پیش فرض جهت استفاده در فرم \"ثبت کارهای انجام شده بر روی دستگاه\"";
            this.cmb_settypekar.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_settypekar.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_settypekar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_settypekar.FormattingEnabled = true;
            this.cmb_settypekar.Location = new Point(0x273, 0x1b);
            this.cmb_settypekar.Name = "cmb_settypekar";
            this.cmb_settypekar.Size = new Size(0x8a, 0x1d);
            this.cmb_settypekar.TabIndex = 0x1a;
            this.cmb_settypekar.SelectedIndexChanged += new EventHandler(this.cmb_settypekar_SelectedIndexChanged);
            this.label34.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label34.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label34.Location = new Point(0x2fe, 0x1f);
            this.label34.Name = "label34";
            this.label34.Size = new Size(0x48, 0x15);
            this.label34.TabIndex = 0x1b;
            this.label34.Text = "انتخاب گروه:";
            this.label35.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.label35.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label35.Location = new Point(0x5e, 0x15a);
            this.label35.Name = "label35";
            this.label35.Size = new Size(0x268, 0x2e);
            this.label35.TabIndex = 0x1c;
            this.label35.Text = manager.GetString("label35.Text");
            this.btn_Karsave.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            this.btn_Karsave.Cursor = Cursors.Hand;
            this.btn_Karsave.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Karsave.Location = new Point(0x2d1, 0x161);
            this.btn_Karsave.Name = "btn_Karsave";
            this.btn_Karsave.Size = new Size(0x6f, 0x1f);
            this.btn_Karsave.TabIndex = 3;
            this.btn_Karsave.Text = "ذخیره تغییرات";
            this.btn_Karsave.Click += new EventHandler(this.btn_Karsave_Click);
            this.label36.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label36.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label36.Location = new Point(0x4f, 0x19);
            this.label36.Name = "label36";
            this.label36.Size = new Size(0xc1, 0x2d);
            this.label36.TabIndex = 0x15;
            this.label36.Text = "در کادر مقابل شرح مورد نظر را وارد و برای ثبت در لیست دکمه Enter صفحه کلید را فشار دهید.";
            this.dgv_kar.AllowUserToAddRows = false;
            this.dgv_kar.AllowUserToResizeColumns = false;
            this.dgv_kar.AllowUserToResizeRows = false;
            this.dgv_kar.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.dgv_kar.AutoGenerateColumns = false;
            this.dgv_kar.BackgroundColor = Color.Lavender;
            style13.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style13.BackColor = Color.PapayaWhip;
            style13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            style13.ForeColor = SystemColors.WindowText;
            style13.Padding = new Padding(0, 2, 0, 2);
            style13.SelectionBackColor = SystemColors.Highlight;
            style13.SelectionForeColor = SystemColors.HighlightText;
            style13.WrapMode = DataGridViewTriState.True;
            this.dgv_kar.ColumnHeadersDefaultCellStyle = style13;
            this.dgv_kar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_kar.Columns.AddRange(new DataGridViewColumn[] { this.iDDataGridViewTextBoxColumn5, this.namemodelDataGridViewTextBoxColumn });
            this.dgv_kar.Cursor = Cursors.Default;
            this.dgv_kar.DataSource = this.bindingSource_6;
            this.dgv_kar.EnableHeadersVisualStyles = false;
            this.dgv_kar.Location = new Point(6, 0x49);
            this.dgv_kar.MultiSelect = false;
            this.dgv_kar.Name = "dgv_kar";
            this.dgv_kar.RowHeadersVisible = false;
            style14.BackColor = Color.Lavender;
            style14.Font = new Font("B Mitra", 9.8f, FontStyle.Bold);
            style14.SelectionBackColor = Color.Thistle;
            style14.SelectionForeColor = Color.Black;
            this.dgv_kar.RowsDefaultCellStyle = style14;
            this.dgv_kar.RowTemplate.Height = 0x20;
            this.dgv_kar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgv_kar.Size = new Size(0x33f, 0x10a);
            this.dgv_kar.TabIndex = 2;
            this.dgv_kar.TabStop = false;
            this.iDDataGridViewTextBoxColumn5.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn5.HeaderText = "کد";
            this.iDDataGridViewTextBoxColumn5.Name = "iDDataGridViewTextBoxColumn5";
            this.iDDataGridViewTextBoxColumn5.ReadOnly = true;
            this.namemodelDataGridViewTextBoxColumn.DataPropertyName = "Namemodel";
            this.namemodelDataGridViewTextBoxColumn.HeaderText = "شرح";
            this.namemodelDataGridViewTextBoxColumn.Name = "namemodelDataGridViewTextBoxColumn";
            this.namemodelDataGridViewTextBoxColumn.Width = 650;
            this.bindingSource_6.DataMember = "Computer";
            this.bindingSource_6.DataSource = this.databaseDataSet_0;
            this.label37.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label37.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label37.Location = new Point(0x237, 0x1f);
            this.label37.Name = "label37";
            this.label37.Size = new Size(0x29, 0x15);
            this.label37.TabIndex = 9;
            this.label37.Text = "شرح:";
            this.txt_Kar.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Kar.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Kar.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_Kar.BackColor = Color.LightYellow;
            this.txt_Kar.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_Kar.Location = new Point(0x116, 0x1c);
            this.txt_Kar.Name = "txt_Kar";
            this.txt_Kar.RightToLeft = RightToLeft.Yes;
            this.txt_Kar.Size = new Size(0x11f, 0x1c);
            this.txt_Kar.TabIndex = 1;
            this.txt_Kar.KeyDown += new KeyEventHandler(this.txt_Kar_KeyDown);
            this.tabPage7.Controls.Add(this.groupBox_0);
            this.tabPage7.Controls.Add(this.groupBox8);
            this.tabPage7.Controls.Add(this.groupBox7);
            this.tabPage7.Location = new Point(4, 0x1d);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new Padding(3);
            this.tabPage7.Size = new Size(0x357, 420);
            this.tabPage7.TabIndex = 6;
            this.tabPage7.Text = "سایر تنظیمات";
            this.tabPage7.UseVisualStyleBackColor = true;
            this.groupBox_0.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox_0.BackColor = Color.Transparent;
            this.groupBox_0.Controls.Add(this.cmb_search);
            this.groupBox_0.Controls.Add(this.radButton2);
            this.groupBox_0.Controls.Add(this.label38);
            this.groupBox_0.Controls.Add(this.label39);
            this.groupBox_0.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox_0.Location = new Point(6, 0xed);
            this.groupBox_0.Name = "groupBox10";
            this.groupBox_0.Size = new Size(770, 0x5b);
            this.groupBox_0.TabIndex = 0x1d;
            this.groupBox_0.TabStop = false;
            this.groupBox_0.Text = "گزینه پیش فرض فعال در جستجوی سفارشات";
            this.cmb_search.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_search.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_search.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_search.FormattingEnabled = true;
            this.cmb_search.Items.AddRange(new object[] { "بارکد سفارش", "کد سفارش", "سریال دستگاه", "مدل دستگاه", "نام مشتری", "قطعات مصرفی" });
            this.cmb_search.Location = new Point(0x1d9, 0x34);
            this.cmb_search.Name = "cmb_search";
            this.cmb_search.Size = new Size(0xa9, 0x1d);
            this.cmb_search.TabIndex = 0x1a;
            this.radButton2.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.radButton2.Cursor = Cursors.Hand;
            this.radButton2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton2.Location = new Point(0x17e, 0x34);
            this.radButton2.Name = "radButton2";
            this.radButton2.Size = new Size(0x55, 0x1c);
            this.radButton2.TabIndex = 0x19;
            this.radButton2.Text = "ذخیره";
            this.radButton2.Click += new EventHandler(this.radButton2_Click);
            this.label38.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label38.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label38.ForeColor = Color.Red;
            this.label38.Location = new Point(0x33, 0x1d);
            this.label38.Name = "label38";
            this.label38.Size = new Size(0x2c9, 0x15);
            this.label38.TabIndex = 0x16;
            this.label38.Text = "گزینه پیش فرض جستجو را انتخاب و بر روی دکمه ذخیره کلیک کنید";
            this.label39.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label39.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label39.Location = new Point(600, 0x37);
            this.label39.Name = "label39";
            this.label39.Size = new Size(0xa3, 0x15);
            this.label39.TabIndex = 9;
            this.label39.Text = "جستجوی پیش فرض:";
            this.groupBox8.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox8.BackColor = Color.Transparent;
            this.groupBox8.Controls.Add(this.cmb_Rprman);
            this.groupBox8.Controls.Add(this.radButton1);
            this.groupBox8.Controls.Add(this.label29);
            this.groupBox8.Controls.Add(this.label33);
            this.groupBox8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox8.Location = new Point(6, 140);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new Size(770, 0x5b);
            this.groupBox8.TabIndex = 0x1c;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "تعیین تعمیرکار پیش فرض";
            this.cmb_Rprman.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.cmb_Rprman.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Rprman.Font = new Font("B Mitra", 10.3f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Rprman.FormattingEnabled = true;
            this.cmb_Rprman.Location = new Point(0x1d9, 0x35);
            this.cmb_Rprman.Name = "cmb_Rprman";
            this.cmb_Rprman.Size = new Size(0xa9, 0x1d);
            this.cmb_Rprman.TabIndex = 0x1a;
            this.cmb_Rprman.SelectedIndexChanged += new EventHandler(this.cmb_Rprman_SelectedIndexChanged);
            this.radButton1.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(0x17e, 0x35);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x55, 0x1c);
            this.radButton1.TabIndex = 0x19;
            this.radButton1.Text = "ذخیره";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.label29.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label29.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label29.ForeColor = Color.Red;
            this.label29.Location = new Point(0x33, 0x1d);
            this.label29.Name = "label29";
            this.label29.Size = new Size(0x2c9, 0x15);
            this.label29.TabIndex = 0x16;
            this.label29.Text = "برای انتخاب تعمیرکار پیش فرض تعمیرکار موردنظر را انتخاب و بر روی دکمه ذخیره کلیک کنید";
            this.label33.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label33.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label33.Location = new Point(0x2a6, 0x37);
            this.label33.Name = "label33";
            this.label33.Size = new Size(0x4d, 0x15);
            this.label33.TabIndex = 9;
            this.label33.Text = "نام تعمیرکار:";
            this.groupBox7.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.groupBox7.BackColor = Color.Transparent;
            this.groupBox7.Controls.Add(this.EslahResid);
            this.groupBox7.Controls.Add(this.label31);
            this.groupBox7.Controls.Add(this.label32);
            this.groupBox7.Controls.Add(this.txt_Count);
            this.groupBox7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox7.Location = new Point(6, 11);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(770, 0x77);
            this.groupBox7.TabIndex = 0x1b;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "تنظیم شماره رسید سفارشات";
            this.EslahResid.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.EslahResid.Cursor = Cursors.Hand;
            this.EslahResid.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.EslahResid.Location = new Point(0x17e, 0x4d);
            this.EslahResid.Name = "EslahResid";
            this.EslahResid.Size = new Size(0x55, 0x1c);
            this.EslahResid.TabIndex = 0x19;
            this.EslahResid.Text = "ذخیره";
            this.EslahResid.Click += new EventHandler(this.EslahResid_Click);
            this.label31.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label31.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label31.ForeColor = Color.Red;
            this.label31.Location = new Point(0x33, 0x1d);
            this.label31.Name = "label31";
            this.label31.Size = new Size(0x2c9, 0x2b);
            this.label31.TabIndex = 0x16;
            this.label31.Text = manager.GetString("label31.Text");
            this.label32.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label32.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label32.Location = new Point(0x2a3, 0x4d);
            this.label32.Name = "label32";
            this.label32.Size = new Size(0x55, 0x15);
            this.label32.TabIndex = 9;
            this.label32.Text = "شروع از شماره:";
            this.txt_Count.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.txt_Count.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_Count.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_Count.BackColor = Color.LightYellow;
            this.txt_Count.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_Count.Location = new Point(0x1d9, 0x4b);
            this.txt_Count.Name = "txt_Count";
            this.txt_Count.RightToLeft = RightToLeft.Yes;
            this.txt_Count.Size = new Size(0xc7, 0x1c);
            this.txt_Count.TabIndex = 1;
            this.txt_Count.TextAlign = HorizontalAlignment.Center;
            this.txt_Count.KeyPress += new KeyPressEventHandler(this.txt_Count_KeyPress);
            this.combo_pish.Anchor = AnchorStyles.Bottom;
            this.combo_pish.DropDownStyle = ComboBoxStyle.DropDownList;
            this.combo_pish.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.combo_pish.FormattingEnabled = true;
            this.combo_pish.Location = new Point(0x1dc, 0x1d9);
            this.combo_pish.Name = "combo_pish";
            this.combo_pish.Size = new Size(0xa3, 0x1d);
            this.combo_pish.TabIndex = 0x16;
            this.combo_pish.SelectedIndexChanged += new EventHandler(this.combo_pish_SelectedIndexChanged);
            this.label22.Anchor = AnchorStyles.Bottom;
            this.label22.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label22.Location = new Point(0x27f, 0x1dc);
            this.label22.Name = "label22";
            this.label22.Size = new Size(0xdb, 0x17);
            this.label22.TabIndex = 0x17;
            this.label22.Text = "گروه پیش فرض فعال در فرم ثبت سفارش:";
            this.btn_pishg.Anchor = AnchorStyles.Bottom;
            this.btn_pishg.Cursor = Cursors.Hand;
            this.btn_pishg.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_pishg.Location = new Point(110, 0x1d8);
            this.btn_pishg.Name = "btn_pishg";
            this.btn_pishg.Size = new Size(0x5c, 30);
            this.btn_pishg.TabIndex = 7;
            this.btn_pishg.Text = "ذخیره تغییرات";
            this.btn_pishg.Click += new EventHandler(this.btn_pishg_Click);
            this.lba_size.Anchor = AnchorStyles.Bottom;
            this.lba_size.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lba_size.Location = new Point(0x14c, 0x1dc);
            this.lba_size.Name = "lba_size";
            this.lba_size.Size = new Size(0x7a, 0x17);
            this.lba_size.TabIndex = 0x18;
            this.lba_size.Text = "سایز رسید پیش فرض:";
            this.combo_size.Anchor = AnchorStyles.Bottom;
            this.combo_size.DropDownStyle = ComboBoxStyle.DropDownList;
            this.combo_size.Font = new Font("Tahoma", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.combo_size.FormattingEnabled = true;
            this.combo_size.Items.AddRange(new object[] { "A5 تک نسخه‌ای", "A5 دو نسخه‌ای", "A6" });
            this.combo_size.Location = new Point(210, 0x1dc);
            this.combo_size.Name = "combo_size";
            this.combo_size.RightToLeft = RightToLeft.Yes;
            this.combo_size.Size = new Size(0x74, 0x16);
            this.combo_size.TabIndex = 0x19;
            this.probleminfoTableAdapter_0.ClearBeforeFill = true;
            this.serviceinfoTableAdapter_0.ClearBeforeFill = true;
            this.accessoryinfoTableAdapter_0.ClearBeforeFill = true;
            this.setmodelTableAdapter_0.ClearBeforeFill = true;
            this.problemsinfoTableAdapter_0.ClearBeforeFill = true;
            this.televisionTableAdapter_0.ClearBeforeFill = true;
            this.computerTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x368, 510);
            base.Controls.Add(this.combo_size);
            base.Controls.Add(this.lba_size);
            base.Controls.Add(this.btn_pishg);
            base.Controls.Add(this.combo_pish);
            base.Controls.Add(this.label22);
            base.Controls.Add(this.tabControl1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.Name = "Probleminfo";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیمات فرم ثبت سفارش";
            base.Load += new EventHandler(this.Probleminfo_Load);
            base.KeyDown += new KeyEventHandler(this.Probleminfo_KeyDown);
            this.tabPage4.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.btn_save4.EndInit();
            this.btn_deleteg.EndInit();
            ((ISupportInitialize) this.dgv_mobtype).EndInit();
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            this.databaseDataSet_0.EndInit();
            this.tabPage3.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.btn_save3.EndInit();
            ((ISupportInitialize) this.dgv_accessory).EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_save2.EndInit();
            this.btn_service.EndInit();
            ((ISupportInitialize) this.dgv_service).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_save1.EndInit();
            ((ISupportInitialize) this.dgv_problem).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.btn_savefastserv.EndInit();
            this.btn_fastservice.EndInit();
            ((ISupportInitialize) this.dgv_fastservice).EndInit();
            ((ISupportInitialize) this.bindingSource_4).EndInit();
            this.tabPage6.ResumeLayout(false);
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.btn_Schgauranty.EndInit();
            this.btn_addgauranty.EndInit();
            ((ISupportInitialize) this.dgv_gauranty).EndInit();
            ((ISupportInitialize) this.bindingSource_5).EndInit();
            this.tabPage8.ResumeLayout(false);
            this.groupBox9.ResumeLayout(false);
            this.groupBox9.PerformLayout();
            this.btn_Karsave.EndInit();
            ((ISupportInitialize) this.dgv_kar).EndInit();
            ((ISupportInitialize) this.bindingSource_6).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.groupBox_0.ResumeLayout(false);
            this.radButton2.EndInit();
            this.groupBox8.ResumeLayout(false);
            this.radButton1.EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.EslahResid.EndInit();
            this.btn_pishg.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0(object sender, EventArgs e)
        {
            base.Close();
        }

        private void method_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void oniruJsZoZN(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void Probleminfo_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Probleminfo_Load(object sender, EventArgs e)
        {
            this.txt_hazineh.MaxLength = 0x13;
            this.txt_amountfast.MaxLength = 0x13;
            try
            {
                this.computerTableAdapter_0.Fill(this.databaseDataSet_0.Computer);
                this.televisionTableAdapter_0.Fill(this.databaseDataSet_0.Television);
                this.problemsinfoTableAdapter_0.Fill(this.databaseDataSet_0.Problemsinfo);
                this.setmodelTableAdapter_0.Fill(this.databaseDataSet_0.Setmodel);
                this.bindingSource_3.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '14110' ", new object[0]);
                this.accessoryinfoTableAdapter_0.Fill(this.databaseDataSet_0.Accessoryinfo);
                this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                this.probleminfoTableAdapter_0.Fill(this.databaseDataSet_0.Probleminfo);
                this.class2_1.method_3("SELECT Setname FROM settype", this.cmb_Model);
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_irad);
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_khadamat);
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_motaale);
                this.class2_1.method_3("SELECT Setname FROM settype", this.cmb_settypekar);
                this.bindingSource_0.Filter = string.Format("settype LIKE '" + 0x22866 + "' ", new object[0]);
                this.bindingSource_1.Filter = string.Format("settype LIKE '" + 0x22866 + "' ", new object[0]);
                this.bindingSource_2.Filter = string.Format("settype LIKE '" + 0x22866 + "' ", new object[0]);
                this.bindingSource_6.Filter = string.Format("Text1 LIKE '" + 0x22866 + "' ", new object[0]);
                this.combo_size.Text = "A6";
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_pish);
                try
                {
                    this.string_0 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                    this.string_1 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Setmodel").ToString();
                    this.string_2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Webservice", "Rpractive").ToString();
                    if (this.string_2 != null)
                    {
                        this.string_3 = this.class2_1.method_5("SELECT FName + ' ' + LName FROM Repairman where ID= N'" + this.string_2 + "'");
                    }
                }
                catch
                {
                }
                if (this.string_0 == "A5 تک نسخه‌ای")
                {
                    this.combo_size.Text = "A5 تک نسخه‌ای";
                }
                if (this.string_0 == "A5 دو نسخه‌ای")
                {
                    this.combo_size.Text = "A5 دو نسخه‌ای";
                }
                if (this.string_0 == "A6")
                {
                    this.combo_size.Text = "A6";
                }
                this.combo_pish.Text = this.string_1;
                this.cmb_Rprman.Text = this.string_3;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            if ((this.cmb_Rprman.Text == null) | (this.cmb_Rprman.Text == ""))
            {
                MessageBox.Show("ابتدا تعمیرکار موردنظر را انتخاب نمایید");
            }
            else
            {
                try
                {
                    int num = int.Parse(this.class2_1.method_5("SELECT id FROM Repairman where FName + ' ' + LName = N'" + this.cmb_Rprman.Text + "'"));
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Webservice", "Rpractive", num);
                    MessageBox.Show("تغییرات با موفقیت ذخیره شد");
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "1010454خطا-پردازش انجام نشد");
                }
            }
        }

        private void radButton2_Click(object sender, EventArgs e)
        {
            if (this.cmb_search.SelectedIndex == -1)
            {
                MessageBox.Show("ابتدا از لیست گزینه موردنظر را انتخاب نمایید");
            }
            else
            {
                try
                {
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Webservice", "tryactive", this.cmb_search.SelectedIndex);
                    MessageBox.Show("تغییرات با موفقیت ذخیره شد");
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "1010454خطا-پردازش انجام نشد");
                }
            }
        }

        private void tabControl1_Selected(object sender, TabControlEventArgs e)
        {
            try
            {
                this.class2_1.method_3("SELECT Setname FROM settype", this.cmb_Model);
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_irad);
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_khadamat);
                this.class2_1.method_3("SELECT Setname FROM settype", this.combo_motaale);
                this.class2_1.method_3("SELECT Setname FROM settype", this.cmb_settypekar);
                try
                {
                    this.class2_1.method_3("SELECT FName + ' ' + LName AS Fullname FROM Repairman", this.cmb_Rprman);
                }
                catch
                {
                }
            }
            catch
            {
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.tabControl1.SelectedIndex == 0)
            {
                this.bindingSource_3.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '14110' ", new object[0]);
                this.label22.Visible = true;
                this.lba_size.Visible = true;
                this.combo_size.Visible = true;
                this.btn_pishg.Visible = true;
                this.combo_pish.Visible = true;
                this.txt_sbtsettype.Focus();
            }
            if (this.tabControl1.SelectedIndex == 1)
            {
                this.bindingSource_0.Filter = string.Format("settype LIKE '" + 0x22866 + "' ", new object[0]);
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.combo_irad.Focus();
            }
            if (this.tabControl1.SelectedIndex == 2)
            {
                this.bindingSource_2.Filter = string.Format("settype LIKE '" + 0x22866 + "' ", new object[0]);
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.combo_motaale.Focus();
            }
            if (this.tabControl1.SelectedIndex == 3)
            {
                this.bindingSource_1.Filter = string.Format("settype LIKE '" + 0x22866 + "' ", new object[0]);
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.combo_khadamat.Focus();
            }
            if (this.tabControl1.SelectedIndex == 4)
            {
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.txt_fastservice.Focus();
            }
            if (this.tabControl1.SelectedIndex == 5)
            {
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.txt_gaurantycom.Focus();
            }
            if (this.tabControl1.SelectedIndex == 6)
            {
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.cmb_Rprman.Text = this.string_3;
                this.txt_Count.Focus();
            }
            if (this.tabControl1.SelectedIndex == 7)
            {
                this.label22.Visible = false;
                this.lba_size.Visible = false;
                this.combo_size.Visible = false;
                this.btn_pishg.Visible = false;
                this.combo_pish.Visible = false;
                this.txt_Kar.Focus();
            }
        }

        private void tabPage8_Click(object sender, EventArgs e)
        {
        }

        private void txt_Accessory_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_Accessory_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_Accessory.Text == "")
                    {
                        MessageBox.Show("لطفا متعلقات مورد نظر را در قسمت مربوطه وارد نمایید");
                    }
                    else if (this.combo_motaale.Text == "")
                    {
                        MessageBox.Show("لطفا گروه دستگاه مورد نظر را انتخاب نمایید");
                    }
                    else
                    {
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_motaale.Text + "'"));
                        this.class2_0.method_1(string.Concat(new object[] { "insert into Accessoryinfo (Accessories, Settype) VALUES ( N'", this.txt_Accessory.Text, "', '", num, "')" }));
                        this.accessoryinfoTableAdapter_0.Fill(this.databaseDataSet_0.Accessoryinfo);
                        this.txt_Accessory.Text = null;
                        this.dgv_accessory.Sort(this.dgv_accessory.Columns[0], ListSortDirection.Ascending);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Accessory_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_amountfast_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_fastservice.Text == "")
                    {
                        MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
                    }
                    else
                    {
                        string str = "0";
                        try
                        {
                            str = this.class2_1.method_5("SELECT ID FROM Problemsinfo where Accessories= N'" + this.txt_fastservice.Text + "'");
                        }
                        catch
                        {
                            str = "0";
                        }
                        if (((str == "error") | (str == "")) | (str == null))
                        {
                            str = "0";
                        }
                        if (Convert.ToDouble(str) > 0.0)
                        {
                            MessageBox.Show("خدمتی با این عنوان قبلا ثبت شده است");
                        }
                        else if (this.txt_amountfast.Text == "")
                        {
                            MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
                        }
                        else
                        {
                            string str2 = this.txt_amountfast.Text.Replace(",", string.Empty).Trim();
                            this.class2_0.method_1("insert into Problemsinfo (Problems,Accessories) VALUES ( N'" + str2 + "' , N'" + this.txt_fastservice.Text + "')");
                            this.problemsinfoTableAdapter_0.Fill(this.databaseDataSet_0.Problemsinfo);
                            this.txt_fastservice.Text = null;
                            this.dgv_fastservice.Sort(this.dgv_fastservice.Columns[0], ListSortDirection.Ascending);
                            this.txt_amountfast.Text = "0";
                            this.txt_fastservice.Focus();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_amountfast_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_amountfast.Text.Contains("-") && (this.txt_amountfast.Text != string.Empty))
            {
                this.txt_amountfast.Text = string.Format("{0:N0}", double.Parse(this.txt_amountfast.Text.Replace(",", "")));
                this.txt_amountfast.Select(this.txt_amountfast.TextLength, 0);
            }
        }

        private void txt_Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }

        private void txt_fastservice_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_fastservice_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_fastservice.Text == "")
                    {
                        MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
                    }
                    else
                    {
                        string str = "0";
                        try
                        {
                            str = this.class2_1.method_5("SELECT ID FROM Problemsinfo where Accessories= N'" + this.txt_fastservice.Text + "'");
                        }
                        catch
                        {
                            str = "0";
                        }
                        if (((str == "error") | (str == "")) | (str == null))
                        {
                            str = "0";
                        }
                        if (Convert.ToDouble(str) > 0.0)
                        {
                            MessageBox.Show("خدمتی با این عنوان قبلا ثبت شده است");
                        }
                        else if (this.txt_amountfast.Text == "")
                        {
                            MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
                        }
                        else
                        {
                            string str2 = this.txt_amountfast.Text.Replace(",", string.Empty).Trim();
                            this.class2_0.method_1("insert into Problemsinfo (Problems,Accessories) VALUES ( N'" + str2 + "' , N'" + this.txt_fastservice.Text + "')");
                            this.problemsinfoTableAdapter_0.Fill(this.databaseDataSet_0.Problemsinfo);
                            this.txt_fastservice.Text = null;
                            this.dgv_fastservice.Sort(this.dgv_fastservice.Columns[0], ListSortDirection.Ascending);
                            this.txt_amountfast.Text = "0";
                            this.txt_fastservice.Focus();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_fastservice_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_gaurantycom_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_gaurantycom_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_gaurantycom.Text == "")
                    {
                        MessageBox.Show("لطفا نام شرکت گارانتی را وارد نمایید");
                    }
                    else
                    {
                        string str = "0";
                        try
                        {
                            str = this.class2_1.method_5("SELECT ID FROM Television where Namemodel= N'" + this.txt_gaurantycom.Text + "'");
                        }
                        catch
                        {
                            str = "0";
                        }
                        if (((str == "error") | (str == "")) | (str == null))
                        {
                            str = "0";
                        }
                        if (Convert.ToDouble(str) > 0.0)
                        {
                            MessageBox.Show("شرکت گارانتی با این عنوان قبلا ثبت شده است");
                        }
                        else
                        {
                            this.class2_0.method_1("insert into Television (Namemodel) VALUES (N'" + this.txt_gaurantycom.Text + "')");
                            this.televisionTableAdapter_0.Fill(this.databaseDataSet_0.Television);
                            this.txt_gaurantycom.Text = null;
                            this.dgv_gauranty.Sort(this.dgv_gauranty.Columns[0], ListSortDirection.Ascending);
                            this.txt_gaurantycom.Focus();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_hazineh_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_services.Text == "")
                    {
                        MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
                    }
                    else if (this.txt_hazineh.Text == "")
                    {
                        MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
                    }
                    else if (this.combo_khadamat.Text == "")
                    {
                        MessageBox.Show("لطفا گروه دستگاه مورد نظر را انتخاب نمایید");
                    }
                    else
                    {
                        string str = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_khadamat.Text + "'"));
                        string str2 = "0";
                        try
                        {
                            str2 = this.class2_1.method_5(string.Concat(new object[] { "SELECT ID FROM Serviceinfo where Otherservices= N'", this.txt_services.Text, "' And Settype= N'", num, "' " }));
                        }
                        catch
                        {
                            str2 = "0";
                        }
                        if (((str2 == "error") | (str2 == "")) | (str2 == null))
                        {
                            str2 = "0";
                        }
                        if (Convert.ToDouble(str2) > 0.0)
                        {
                            MessageBox.Show("خدمتی با این عنوان قبلا ثبت شده است");
                        }
                        else
                        {
                            this.class2_0.method_1(string.Concat(new object[] { "insert into Serviceinfo (Otherservices,Amount,Settype) VALUES ( N'", this.txt_services.Text, "' , '", str, "', '", num, "')" }));
                            this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                            this.txt_services.Text = null;
                            this.dgv_service.Sort(this.dgv_service.Columns[0], ListSortDirection.Ascending);
                            this.txt_hazineh.Text = "0";
                            this.txt_services.Focus();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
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

        private void txt_Kar_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_Kar.Text == "")
                    {
                        MessageBox.Show("لطفا شرح مورد نظر را در قسمت مربوطه وارد نمایید");
                    }
                    else if (this.cmb_settypekar.Text == "")
                    {
                        MessageBox.Show("لطفا گروه دستگاه مورد نظر را انتخاب نمایید");
                    }
                    else
                    {
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.cmb_settypekar.Text + "'"));
                        this.class2_0.method_1(string.Concat(new object[] { "insert into Computer (Namemodel,Text1) VALUES ( N'", this.txt_Kar.Text, "', '", num, "')" }));
                        this.computerTableAdapter_0.Fill(this.databaseDataSet_0.Computer);
                        this.txt_Kar.Text = null;
                        this.dgv_kar.Sort(this.dgv_kar.Columns[0], ListSortDirection.Ascending);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Mobtype_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_Mobtype.Text == "")
                    {
                        MessageBox.Show("لطفا نام و مدل دستگاه مورد نظر را در قسمت مربوطه وارد نمایید");
                    }
                    else
                    {
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname=N'" + this.cmb_Model.Text + "'"));
                        this.class2_0.method_1(string.Concat(new object[] { "insert into Setmodel (Modelname,Groupid) VALUES ( N'", this.txt_Mobtype.Text, "', '", num, "')" }));
                        this.setmodelTableAdapter_0.Fill(this.databaseDataSet_0.Setmodel);
                        this.txt_Mobtype.Text = null;
                        this.dgv_mobtype.Sort(this.dgv_mobtype.Columns[0], ListSortDirection.Ascending);
                        this.bindingSource_3.Filter = string.Format("Convert(Groupid, 'System.String') LIKE '" + num.ToString() + "' ", new object[0]);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Mobtype_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_Problems_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_Problems.Text == "")
                    {
                        MessageBox.Show("لطفا ایراد مورد نظر را در قسمت شرح ایراد وارد نمایید");
                    }
                    else if (this.combo_irad.Text == "")
                    {
                        MessageBox.Show("لطفا گروه دستگاه مورد نظر را انتخاب نمایید");
                    }
                    else
                    {
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_irad.Text + "'"));
                        this.class2_0.method_1(string.Concat(new object[] { "insert into Probleminfo (Problems,Settype) VALUES ( N'", this.txt_Problems.Text, "', '", num, "')" }));
                        this.probleminfoTableAdapter_0.Fill(this.databaseDataSet_0.Probleminfo);
                        this.txt_Problems.Text = null;
                        this.dgv_problem.Sort(this.dgv_problem.Columns[0], ListSortDirection.Ascending);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_Problems_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_sbtsettype_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_sbtsettype_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_sbtsettype.Text == "")
                    {
                        MessageBox.Show("لطفا گروه دستگاه مورد نظر را در قسمت مربوطه وارد نمایید");
                    }
                    else
                    {
                        this.class2_0.method_1("insert into Settype (setname) VALUES (N'" + this.txt_sbtsettype.Text + "')");
                        this.class2_1.method_3("SELECT Setname FROM settype", this.cmb_Model);
                        this.class2_1.method_3("SELECT Setname FROM settype", this.combo_pish);
                        try
                        {
                            this.string_1 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Setmodel").ToString();
                        }
                        catch
                        {
                        }
                        this.combo_pish.Text = this.string_1;
                        this.cmb_Model.Text = this.txt_sbtsettype.Text;
                        this.txt_sbtsettype.Text = null;
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void txt_sbtsettype_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_services_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_services_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (this.txt_services.Text == "")
                    {
                        MessageBox.Show("لطفا خدمات مورد نظر را در قسمت شرح خدمات وارد نمایید");
                    }
                    else if (this.txt_hazineh.Text == "")
                    {
                        MessageBox.Show("لطفا قیمتی را برای این خدمت وارد کنید.حداقل قیمت مورد قبول 0 ریال می باشد");
                    }
                    else if (this.combo_khadamat.Text == "")
                    {
                        MessageBox.Show("لطفا گروه دستگاه مورد نظر را انتخاب نمایید");
                    }
                    else
                    {
                        string str = this.txt_hazineh.Text.Replace(",", string.Empty).Trim();
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Settype where Setname= N'" + this.combo_khadamat.Text + "'"));
                        string str2 = "0";
                        try
                        {
                            str2 = this.class2_1.method_5(string.Concat(new object[] { "SELECT ID FROM Serviceinfo where Otherservices= N'", this.txt_services.Text, "' And Settype= N'", num, "' " }));
                        }
                        catch
                        {
                            str2 = "0";
                        }
                        if (((str2 == "error") | (str2 == "")) | (str2 == null))
                        {
                            str2 = "0";
                        }
                        if (Convert.ToDouble(str2) > 0.0)
                        {
                            MessageBox.Show("خدمتی با این عنوان قبلا ثبت شده است");
                        }
                        else
                        {
                            this.class2_0.method_1(string.Concat(new object[] { "insert into Serviceinfo (Otherservices,Amount,Settype) VALUES (N'", this.txt_services.Text, "' , '", str, "', '", num, "')" }));
                            this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                            this.txt_services.Text = null;
                            this.dgv_service.Sort(this.dgv_service.Columns[0], ListSortDirection.Ascending);
                            this.txt_hazineh.Text = "0";
                            this.txt_services.Focus();
                        }
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
    }
}

