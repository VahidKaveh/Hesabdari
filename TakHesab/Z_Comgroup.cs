namespace TakHesab
{
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Z_Comgroup : Form
    {
        private AccessoryinfoTableAdapter accessoryinfoTableAdapter_0;
        private BindingSource bindingSource_0;
        private BindingSource bindingSource_1;
        private BindingSource bindingSource_2;
        private BindingSource bindingSource_3;
        private BindingSource bindingSource_4;
        private BindingSource bindingSource_5;
        private RadButton btn_edit;
        private RadButton btn_save;
        private Class2 class2_0;
        private Class2 class2_1;
        private ComboBox cmb_Model;
        private DatabaseDataSet databaseDataSet_0;
        private GroupBox groupBox4;
        private IContainer icontainer_0;
        private Label label6;
        private ProbleminfoTableAdapter probleminfoTableAdapter_0;
        private ProblemsinfoTableAdapter problemsinfoTableAdapter_0;
        private RadButton radButton1;
        private ServiceinfoTableAdapter serviceinfoTableAdapter_0;
        private SetmodelTableAdapter setmodelTableAdapter_0;
        private TabControl tabControl1;
        private TabPage tabPage4;
        private TelevisionTableAdapter televisionTableAdapter_0;
        private TextBox txt_edit;
        private TextBox txt_sbtsettype;

        public Z_Comgroup()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.class2_1 = new Class2();
            this.InitializeComponent();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.cmb_Model.Text == "")
                {
                    MessageBox.Show("لطفا سرفصل موردنظر خود را از لیست انتخاب نمایید");
                }
                else
                {
                    this.txt_edit.Text = this.cmb_Model.Text;
                    this.btn_save.Enabled = true;
                    this.txt_sbtsettype.Enabled = false;
                    this.cmb_Model.Enabled = false;
                    this.btn_edit.Enabled = false;
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_edit.Text != this.cmb_Model.Text)
                {
                    if (this.txt_edit.Text == "")
                    {
                        MessageBox.Show("لطفا نام موردنظر خود برای سرفصل را وارد نمایید");
                    }
                    else
                    {
                        int num = int.Parse(this.class2_1.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.cmb_Model.Text + "'"));
                        new Class13.Class14().method_0(string.Concat(new object[] { "update Comgroup set Groupname= N'", this.txt_edit.Text, "' WHERE ID=", num }));
                        MessageBox.Show("تغییرات انجام شده با موفقیت ذخیره شد");
                        this.class2_1.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
                        this.txt_sbtsettype.Enabled = true;
                        this.cmb_Model.Enabled = true;
                        this.btn_edit.Enabled = true;
                        this.btn_save.Enabled = false;
                        this.txt_edit.Text = "";
                    }
                }
                else
                {
                    this.txt_sbtsettype.Enabled = true;
                    this.cmb_Model.Enabled = true;
                    this.btn_edit.Enabled = true;
                    this.btn_save.Enabled = false;
                    this.txt_edit.Text = "";
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("duplicate"))
                {
                    MessageBox.Show("سرفصل وارد شده تکراری است.لطفا نام دیگری را برای سرفصل جدید انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void cmb_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int.Parse(this.class2_1.method_5("SELECT id FROM Comgroup where Groupname= N'" + this.cmb_Model.Text + "'"));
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

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Z_Comgroup));
            this.tabPage4 = new TabPage();
            this.groupBox4 = new GroupBox();
            this.radButton1 = new RadButton();
            this.btn_save = new RadButton();
            this.txt_edit = new TextBox();
            this.btn_edit = new RadButton();
            this.label6 = new Label();
            this.cmb_Model = new ComboBox();
            this.txt_sbtsettype = new TextBox();
            this.tabControl1 = new TabControl();
            this.bindingSource_3 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.bindingSource_2 = new BindingSource(this.icontainer_0);
            this.bindingSource_1 = new BindingSource(this.icontainer_0);
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.bindingSource_4 = new BindingSource(this.icontainer_0);
            this.bindingSource_5 = new BindingSource(this.icontainer_0);
            this.probleminfoTableAdapter_0 = new ProbleminfoTableAdapter();
            this.serviceinfoTableAdapter_0 = new ServiceinfoTableAdapter();
            this.accessoryinfoTableAdapter_0 = new AccessoryinfoTableAdapter();
            this.setmodelTableAdapter_0 = new SetmodelTableAdapter();
            this.problemsinfoTableAdapter_0 = new ProblemsinfoTableAdapter();
            this.televisionTableAdapter_0 = new TelevisionTableAdapter();
            this.tabPage4.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.radButton1.BeginInit();
            this.btn_save.BeginInit();
            this.btn_edit.BeginInit();
            this.tabControl1.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_3).BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_2).BeginInit();
            ((ISupportInitialize) this.bindingSource_1).BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            ((ISupportInitialize) this.bindingSource_4).BeginInit();
            ((ISupportInitialize) this.bindingSource_5).BeginInit();
            base.SuspendLayout();
            this.tabPage4.Controls.Add(this.groupBox4);
            this.tabPage4.Location = new Point(4, 0x1d);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new Padding(3);
            this.tabPage4.RightToLeft = RightToLeft.Yes;
            this.tabPage4.Size = new Size(0x22e, 0xa1);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "سرفصل های انبار";
            this.tabPage4.UseVisualStyleBackColor = true;
            this.groupBox4.BackColor = Color.Transparent;
            this.groupBox4.Controls.Add(this.radButton1);
            this.groupBox4.Controls.Add(this.btn_save);
            this.groupBox4.Controls.Add(this.txt_edit);
            this.groupBox4.Controls.Add(this.btn_edit);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.cmb_Model);
            this.groupBox4.Controls.Add(this.txt_sbtsettype);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.Location = new Point(12, 0x12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x218, 0x8a);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.radButton1.Cursor = Cursors.Hand;
            this.radButton1.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.radButton1.Location = new Point(12, 20);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new Size(0x9d, 0x1c);
            this.radButton1.TabIndex = 8;
            this.radButton1.Text = "ثبت";
            this.radButton1.Click += new EventHandler(this.radButton1_Click);
            this.btn_save.Cursor = Cursors.Hand;
            this.btn_save.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_save.Location = new Point(12, 0x65);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new Size(0x9d, 0x1c);
            this.btn_save.TabIndex = 7;
            this.btn_save.Text = "ذخیره تغییرات";
            this.btn_save.Click += new EventHandler(this.btn_save_Click);
            this.txt_edit.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_edit.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_edit.BackColor = Color.LightYellow;
            this.txt_edit.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_edit.Location = new Point(0xad, 0x65);
            this.txt_edit.Name = "txt_edit";
            this.txt_edit.RightToLeft = RightToLeft.Yes;
            this.txt_edit.Size = new Size(0xcf, 0x1c);
            this.txt_edit.TabIndex = 0x1a;
            this.btn_edit.Cursor = Cursors.Hand;
            this.btn_edit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_edit.Location = new Point(12, 0x43);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new Size(0x9d, 0x1c);
            this.btn_edit.TabIndex = 6;
            this.btn_edit.Text = "ویرایش سرفصل انتخاب شده";
            this.btn_edit.Click += new EventHandler(this.btn_edit_Click);
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x182, 0x17);
            this.label6.Name = "label6";
            this.label6.Size = new Size(140, 0x15);
            this.label6.TabIndex = 0x19;
            this.label6.Text = "اضافه کردن سرفصل جدید:";
            this.cmb_Model.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmb_Model.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.cmb_Model.FormattingEnabled = true;
            this.cmb_Model.Location = new Point(0xad, 0x42);
            this.cmb_Model.Name = "cmb_Model";
            this.cmb_Model.Size = new Size(0xcf, 0x1d);
            this.cmb_Model.TabIndex = 2;
            this.cmb_Model.SelectedIndexChanged += new EventHandler(this.cmb_Model_SelectedIndexChanged);
            this.txt_sbtsettype.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            this.txt_sbtsettype.AutoCompleteSource = AutoCompleteSource.CustomSource;
            this.txt_sbtsettype.BackColor = Color.LightYellow;
            this.txt_sbtsettype.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.txt_sbtsettype.Location = new Point(0xad, 20);
            this.txt_sbtsettype.Name = "txt_sbtsettype";
            this.txt_sbtsettype.RightToLeft = RightToLeft.Yes;
            this.txt_sbtsettype.Size = new Size(0xcf, 0x1c);
            this.txt_sbtsettype.TabIndex = 1;
            this.txt_sbtsettype.TextChanged += new EventHandler(this.txt_sbtsettype_TextChanged);
            this.txt_sbtsettype.Enter += new EventHandler(this.txt_sbtsettype_Enter);
            this.txt_sbtsettype.KeyDown += new KeyEventHandler(this.txt_sbtsettype_KeyDown);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.tabControl1.ItemSize = new Size(0x4d, 0x19);
            this.tabControl1.Location = new Point(7, 8);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeftLayout = true;
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new Size(0x236, 0xc2);
            this.tabControl1.TabIndex = 20;
            this.tabControl1.TabStop = false;
            this.tabControl1.SelectedIndexChanged += new EventHandler(this.tabControl1_SelectedIndexChanged);
            this.tabControl1.Selected += new TabControlEventHandler(this.tabControl1_Selected);
            this.bindingSource_3.DataMember = "Setmodel";
            this.bindingSource_3.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_2.DataMember = "Accessoryinfo";
            this.bindingSource_2.DataSource = this.databaseDataSet_0;
            this.bindingSource_1.DataMember = "Serviceinfo";
            this.bindingSource_1.DataSource = this.databaseDataSet_0;
            this.bindingSource_0.DataMember = "Probleminfo";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.bindingSource_4.DataMember = "Problemsinfo";
            this.bindingSource_4.DataSource = this.databaseDataSet_0;
            this.bindingSource_5.DataMember = "Television";
            this.bindingSource_5.DataSource = this.databaseDataSet_0;
            this.probleminfoTableAdapter_0.ClearBeforeFill = true;
            this.serviceinfoTableAdapter_0.ClearBeforeFill = true;
            this.accessoryinfoTableAdapter_0.ClearBeforeFill = true;
            this.setmodelTableAdapter_0.ClearBeforeFill = true;
            this.problemsinfoTableAdapter_0.ClearBeforeFill = true;
            this.televisionTableAdapter_0.ClearBeforeFill = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x245, 0xcf);
            base.Controls.Add(this.tabControl1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Z_Comgroup";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "سرفصل های انبار";
            base.Load += new EventHandler(this.Z_Comgroup_Load);
            base.KeyDown += new KeyEventHandler(this.Z_Comgroup_KeyDown);
            this.tabPage4.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.radButton1.EndInit();
            this.btn_save.EndInit();
            this.btn_edit.EndInit();
            this.tabControl1.ResumeLayout(false);
            ((ISupportInitialize) this.bindingSource_3).EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_2).EndInit();
            ((ISupportInitialize) this.bindingSource_1).EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            ((ISupportInitialize) this.bindingSource_4).EndInit();
            ((ISupportInitialize) this.bindingSource_5).EndInit();
            base.ResumeLayout(false);
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_sbtsettype.Text == "")
                {
                    MessageBox.Show("لطفا نام موردنظر خود برای سرفصل را وارد نمایید");
                }
                else
                {
                    this.class2_0.method_1("insert into Comgroup (Groupname) VALUES (N'" + this.txt_sbtsettype.Text + "')");
                    this.class2_1.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
                    this.cmb_Model.Text = this.txt_sbtsettype.Text;
                    this.txt_sbtsettype.Text = null;
                }
            }
            catch (Exception exception)
            {
                if (exception.Message.Contains("duplicate"))
                {
                    MessageBox.Show("سرفصل وارد شده تکراری است.لطفا نام دیگری را برای سرفصل جدید انتخاب نمایید", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void tabControl1_Selected(object sender, TabControlEventArgs e)
        {
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void txt_sbtsettype_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        private void txt_sbtsettype_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void txt_sbtsettype_TextChanged(object sender, EventArgs e)
        {
        }

        private void Z_Comgroup_KeyDown(object sender, KeyEventArgs e)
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

        private void Z_Comgroup_Load(object sender, EventArgs e)
        {
            try
            {
                this.btn_save.Enabled = false;
                this.class2_1.method_3("SELECT Groupname FROM Comgroup", this.cmb_Model);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }
    }
}

