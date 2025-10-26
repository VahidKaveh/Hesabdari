namespace Mobile_Accounting
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using DevComponents.DotNetBar.Controls;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Security.AccessControl;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;
    using TINYLib;

    public class Frm_Shop : Form
    {
        private Button Backup_Path;
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_Sabt;
        private CheckBoxX chk_3order;
        private DatabaseDataSet databaseDataSet_0;
        private FolderBrowserDialog folderBrowserDialog_0;
        private GroupBox groupBox2;
        private GroupBox grp_License;
        private GroupBox grp_Shop;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label8;
        private Label label9;
        private ShopTableAdapter shopTableAdapter_0;
        private TinyPlusCtrl tinyPlusCtrl_0;
        private TextBox txt_Address;
        private TextBox txt_Backuppath;
        private TextBox txt_Family;
        private TextBox txt_Mail;
        private TextBox txt_Name;
        private TextBox txt_Phone;
        private TextBox txt_Shoar;
        private TextBox txt_ShopName;
        private TextBox txt_ShopPhone;
        private TextBox txt_WebSite;

        public Frm_Shop()
        {
            Class16.AhRyqQNzr6TmT();
            this.tinyPlusCtrl_0 = new TinyPlusCtrlClass();
            this.InitializeComponent();
        }

        private void Backup_Path_Click(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog_0.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = this.folderBrowserDialog_0.SelectedPath;
                this.txt_Backuppath.Text = selectedPath;
            }
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sabt_Click(object sender, EventArgs e)
        {
            try
            {
                if ((((((((this.txt_Name.Text == "") | (this.txt_Family.Text == "")) | (this.txt_Phone.Text == "")) | (this.txt_Address.Text == "")) | (this.txt_ShopName.Text == "")) | (this.txt_ShopPhone.Text == "")) | (this.txt_Shoar.Text == "")) | (this.txt_Backuppath.Text == ""))
                {
                    MessageBox.Show("لطفا قسمت های ستاره دار را کامل نمایید", "خطا", MessageBoxButtons.OK);
                }
                else
                {
                    bool flag = this.chk_3order.Checked;
                    new Class13.Class14().method_0(string.Concat(new object[] { 
                        "update Shop set Shop_Name= N'", this.txt_ShopName.Text, "',Shop_Phone= N'", this.txt_ShopPhone.Text, "',Shop_Address= N'", this.txt_Address.Text, "',Shop_Mail='", this.txt_Mail.Text, "',Shop_Pic='", this.txt_Backuppath.Text, "',Shop_WebSite='", this.txt_WebSite.Text, "',Shoar= N'", this.txt_Shoar.Text, "',License_Name= N'", this.txt_Name.Text,
                        "',License_Family= N'", this.txt_Family.Text, "',Licence_Phone='", this.txt_Phone.Text, "',Tick2='", flag, "' WHERE ID= 1 "
                    }));
                    try
                    {
                        string startupPath = Application.StartupPath;
                        try
                        {
                            new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Backup", "Backuppath", this.txt_Backuppath.Text);
                        }
                        catch
                        {
                        }
                    }
                    catch
                    {
                    }
                    try
                    {
                        string path = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Backup", "Backuppath").ToString();
                        string identity = "Everyone";
                        FileSystemAccessRule rule = new FileSystemAccessRule(identity, FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.None, AccessControlType.Allow);
                        DirectoryInfo info = new DirectoryInfo(path);
                        DirectorySecurity accessControl = info.GetAccessControl();
                        accessControl.AddAccessRule(rule);
                        info.SetAccessControl(accessControl);
                    }
                    catch
                    {
                        MessageBox.Show("Can not create permision for folder");
                    }
                    MessageBox.Show("عمليات تغيير با موفقيت انجام گرديد");
                    base.Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void chk_3order_CheckedChanged(object sender, EventArgs e)
        {
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.icontainer_0 != null))
            {
                this.icontainer_0.Dispose();
            }
            base.Dispose(disposing);
        }

        private void Frm_Shop_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Frm_Shop_Load(object sender, EventArgs e)
        {
            try
            {
                this.tinyPlusCtrl_0.FindFirstTPlus("82B3DCC8F31A1C226788B332EEA46775", "F45CA2416C044E34D3FEA8C2586B164252701F3AABA35904236A6218C7E28F17BD5807D648E8979850C40E2DC80D433BCAE9", "5EDAAC91F6CA08E89FC62ECE701BD66D13BB465B2D3D2FF4D52929CB96C16B890B42CDB6CEF8193EB3630D786B804EA0C9F6");
                if (this.tinyPlusCtrl_0.GetTPlusErrorCode().ToString() == "1")
                {
                    string[] strArray = new string[] { 
                        "124634C7E2F030BA5904", "7E762CCBF63121E18CAB", "59CB1732D188AC466500", "2557D3FE9DC252F09FBA", "245838E7E83343D5F083", "C74FF590BF55C7032ECD", "D828969944024A32D1FC", "244CD2F19C274FD5F09F", "DA5288B7527E762CCBF6", "1C54CAE994092BC7E281", "7EE62C3FCE143CC2E18C", "8F17BD5807082CC6E580", "BAF26A7D1866CE1433DE", "E64696B550C64EF493BE", "4CD47A19C4EC6CB65564", "B49C62012C786C36D5F0",
                        "C61ED88796244CD2F19C", "ADA75B06253A32E897B2", "401C0A29381A02E483AE", "48AC0625C0371FE580AF"
                    };
                    string[] strArray2 = new string[] { 
                        "7246A0D502A2EA7C21CE", "0707C5B49FBEB67E7158", "A11B776449E7D3B19C7F", "D70D99B65F36CE7899BE", "DF03EBB6CBDA1288B36A", "8606A8536E077DC9E68F", "174FE1F0C39D6D7DE8DB", "8373DDC83BE60688B34E", "79F95B66110707C5B49F", "C6068CB15E513B2714F9", "0777C5E0B79383EDD84B", "2ECE701BD66753311CFF", "6CAC2C3DEA5ECE80A9D6", "01A9E1CCAFBE4EE00936", "F6863CE18E0B93C1ACA3", "F3234DB8AB7793412C0F",
                        "7DBD8B564D8373DDC83B", "6A6C08DB02D9D9BB4671", "F2CECCF10A7A8AF01946", "A7D3715C3FD6B6B8637E"
                    };
                    int index = new Random().Next(20);
                    if (this.tinyPlusCtrl_0.GetTPlusQuery(strArray[index]) != strArray2[index])
                    {
                        try
                        {
                            this.shopTableAdapter_0.Fill(this.databaseDataSet_0.Shop);
                            string str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Backup", "Backuppath").ToString();
                            this.txt_Backuppath.Text = str2;
                            if (this.txt_Backuppath.Text != "")
                            {
                                this.btn_Enseraf.Enabled = true;
                            }
                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show(exception.Message + "خطای غیر منتظره");
                        }
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
                else
                {
                    Application.Exit();
                }
            }
            catch (Exception)
            {
                Application.Exit();
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            this.grp_Shop = new GroupBox();
            this.txt_Shoar = new TextBox();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new DatabaseDataSet();
            this.label6 = new Label();
            this.txt_WebSite = new TextBox();
            this.txt_Mail = new TextBox();
            this.txt_Address = new TextBox();
            this.txt_ShopPhone = new TextBox();
            this.txt_ShopName = new TextBox();
            this.label5 = new Label();
            this.label4 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.label1 = new Label();
            this.grp_License = new GroupBox();
            this.txt_Phone = new TextBox();
            this.txt_Family = new TextBox();
            this.txt_Name = new TextBox();
            this.label8 = new Label();
            this.label11 = new Label();
            this.label12 = new Label();
            this.label9 = new Label();
            this.label10 = new Label();
            this.Backup_Path = new Button();
            this.txt_Backuppath = new TextBox();
            this.folderBrowserDialog_0 = new FolderBrowserDialog();
            this.groupBox2 = new GroupBox();
            this.btn_Enseraf = new RadButton();
            this.btn_Sabt = new RadButton();
            this.shopTableAdapter_0 = new ShopTableAdapter();
            this.chk_3order = new CheckBoxX();
            this.grp_Shop.SuspendLayout();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.grp_License.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sabt.BeginInit();
            base.SuspendLayout();
            this.grp_Shop.Controls.Add(this.txt_Shoar);
            this.grp_Shop.Controls.Add(this.label6);
            this.grp_Shop.Controls.Add(this.txt_WebSite);
            this.grp_Shop.Controls.Add(this.txt_Mail);
            this.grp_Shop.Controls.Add(this.txt_Address);
            this.grp_Shop.Controls.Add(this.txt_ShopPhone);
            this.grp_Shop.Controls.Add(this.txt_ShopName);
            this.grp_Shop.Controls.Add(this.label5);
            this.grp_Shop.Controls.Add(this.label4);
            this.grp_Shop.Controls.Add(this.label3);
            this.grp_Shop.Controls.Add(this.label2);
            this.grp_Shop.Controls.Add(this.label1);
            this.grp_Shop.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_Shop.Location = new Point(5, 4);
            this.grp_Shop.Name = "grp_Shop";
            this.grp_Shop.Size = new Size(0x379, 150);
            this.grp_Shop.TabIndex = 0;
            this.grp_Shop.TabStop = false;
            this.grp_Shop.Text = "مشخصات تعمیرگاه";
            this.txt_Shoar.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Shoar", true));
            this.txt_Shoar.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Shoar.Location = new Point(7, 0x69);
            this.txt_Shoar.Multiline = true;
            this.txt_Shoar.Name = "txt_Shoar";
            this.txt_Shoar.Size = new Size(0x306, 0x18);
            this.txt_Shoar.TabIndex = 6;
            this.txt_Shoar.Enter += new EventHandler(this.txt_Name_Enter);
            this.bindingSource_0.DataMember = "Shop";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x310, 0x6a);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x55, 0x15);
            this.label6.TabIndex = 10;
            this.label6.Text = "*شعار تبلیغاتی:";
            this.txt_WebSite.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Shop_WebSite", true));
            this.txt_WebSite.Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_WebSite.Location = new Point(8, -14);
            this.txt_WebSite.Multiline = true;
            this.txt_WebSite.Name = "txt_WebSite";
            this.txt_WebSite.Size = new Size(250, 0x18);
            this.txt_WebSite.TabIndex = 3;
            this.txt_WebSite.Visible = false;
            this.txt_WebSite.TextChanged += new EventHandler(this.txt_WebSite_TextChanged);
            this.txt_WebSite.Enter += new EventHandler(this.txt_Mail_Enter);
            this.txt_Mail.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Shop_Mail", true));
            this.txt_Mail.Font = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Mail.Location = new Point(8, 0x42);
            this.txt_Mail.Multiline = true;
            this.txt_Mail.Name = "txt_Mail";
            this.txt_Mail.Size = new Size(250, 0x18);
            this.txt_Mail.TabIndex = 5;
            this.txt_Mail.Enter += new EventHandler(this.txt_Mail_Enter);
            this.txt_Address.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Shop_Address", true));
            this.txt_Address.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Address.Location = new Point(0x164, 0x42);
            this.txt_Address.Multiline = true;
            this.txt_Address.Name = "txt_Address";
            this.txt_Address.Size = new Size(0x1a7, 0x18);
            this.txt_Address.TabIndex = 4;
            this.txt_Address.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_ShopPhone.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Shop_Phone", true));
            this.txt_ShopPhone.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ShopPhone.Location = new Point(8, 0x1b);
            this.txt_ShopPhone.Multiline = true;
            this.txt_ShopPhone.Name = "txt_ShopPhone";
            this.txt_ShopPhone.RightToLeft = RightToLeft.No;
            this.txt_ShopPhone.Size = new Size(250, 0x18);
            this.txt_ShopPhone.TabIndex = 2;
            this.txt_ShopPhone.TextAlign = HorizontalAlignment.Center;
            this.txt_ShopPhone.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_ShopPhone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_ShopName.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Shop_Name", true));
            this.txt_ShopName.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ShopName.Location = new Point(0x164, 0x1b);
            this.txt_ShopName.Multiline = true;
            this.txt_ShopName.Name = "txt_ShopName";
            this.txt_ShopName.Size = new Size(0x1a8, 0x18);
            this.txt_ShopName.TabIndex = 1;
            this.txt_ShopName.TextChanged += new EventHandler(this.txt_ShopName_TextChanged);
            this.txt_ShopName.Enter += new EventHandler(this.txt_Name_Enter);
            this.label5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(0x107, -12);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x3d, 0x15);
            this.label5.TabIndex = 4;
            this.label5.Text = "وب سایت:";
            this.label5.Visible = false;
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(260, 0x43);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x5d, 0x15);
            this.label4.TabIndex = 3;
            this.label4.Text = "پست الکترونیکی:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x310, 0x43);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x30, 0x15);
            this.label3.TabIndex = 2;
            this.label3.Text = "*آدرس:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x106, 0x1d);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x2a, 0x15);
            this.label2.TabIndex = 1;
            this.label2.Text = "*تلفن:";
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x311, 0x1d);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x4f, 0x15);
            this.label1.TabIndex = 0;
            this.label1.Text = "*نام تعمیرگاه:";
            this.grp_License.Controls.Add(this.txt_Phone);
            this.grp_License.Controls.Add(this.txt_Family);
            this.grp_License.Controls.Add(this.txt_Name);
            this.grp_License.Controls.Add(this.label8);
            this.grp_License.Controls.Add(this.label11);
            this.grp_License.Controls.Add(this.label12);
            this.grp_License.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grp_License.Location = new Point(5, 0x9f);
            this.grp_License.Name = "grp_License";
            this.grp_License.Size = new Size(0x379, 0x42);
            this.grp_License.TabIndex = 7;
            this.grp_License.TabStop = false;
            this.grp_License.Text = "صاحب امتیاز تعمیرگاه";
            this.txt_Phone.DataBindings.Add(new Binding("Text", this.bindingSource_0, "Licence_Phone", true));
            this.txt_Phone.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Phone.Location = new Point(0x41, 0x1b);
            this.txt_Phone.Multiline = true;
            this.txt_Phone.Name = "txt_Phone";
            this.txt_Phone.RightToLeft = RightToLeft.No;
            this.txt_Phone.Size = new Size(0x139, 0x18);
            this.txt_Phone.TabIndex = 10;
            this.txt_Phone.TextAlign = HorizontalAlignment.Center;
            this.txt_Phone.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Phone.KeyPress += new KeyPressEventHandler(this.txt_Phone_KeyPress);
            this.txt_Family.DataBindings.Add(new Binding("Text", this.bindingSource_0, "License_Family", true));
            this.txt_Family.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Family.Location = new Point(0x1bf, 0x1b);
            this.txt_Family.Multiline = true;
            this.txt_Family.Name = "txt_Family";
            this.txt_Family.Size = new Size(0x8f, 0x18);
            this.txt_Family.TabIndex = 9;
            this.txt_Family.Enter += new EventHandler(this.txt_Name_Enter);
            this.txt_Name.DataBindings.Add(new Binding("Text", this.bindingSource_0, "License_Name", true));
            this.txt_Name.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Name.Location = new Point(0x2b4, 0x1b);
            this.txt_Name.Multiline = true;
            this.txt_Name.Name = "txt_Name";
            this.txt_Name.Size = new Size(0x8f, 0x18);
            this.txt_Name.TabIndex = 8;
            this.txt_Name.Enter += new EventHandler(this.txt_Name_Enter);
            this.label8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.Location = new Point(0x180, 0x1c);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x2a, 0x15);
            this.label8.TabIndex = 4;
            this.label8.Text = "*تلفن:";
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(0x253, 0x1c);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x51, 0x15);
            this.label11.TabIndex = 1;
            this.label11.Text = "*نام خانوادگی:";
            this.label12.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label12.Location = new Point(0x34b, 0x1c);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0x23, 0x15);
            this.label12.TabIndex = 0;
            this.label12.Text = "*نام:";
            this.label9.AutoSize = true;
            this.label9.Location = new Point(0x13, 0x1cd);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0, 13);
            this.label9.TabIndex = 0x10;
            this.label10.AutoSize = true;
            this.label10.Location = new Point(0x13, 0x1dc);
            this.label10.Name = "label10";
            this.label10.RightToLeft = RightToLeft.No;
            this.label10.Size = new Size(0, 13);
            this.label10.TabIndex = 0x11;
            this.Backup_Path.Cursor = Cursors.Hand;
            this.Backup_Path.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.Backup_Path.Location = new Point(780, 0x22);
            this.Backup_Path.Name = "Backup_Path";
            this.Backup_Path.Size = new Size(0x5e, 30);
            this.Backup_Path.TabIndex = 15;
            this.Backup_Path.Text = "* انتخاب مسیر";
            this.Backup_Path.UseVisualStyleBackColor = true;
            this.Backup_Path.Click += new EventHandler(this.Backup_Path_Click);
            this.txt_Backuppath.Enabled = false;
            this.txt_Backuppath.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Backuppath.Location = new Point(0x22, 0x25);
            this.txt_Backuppath.Multiline = true;
            this.txt_Backuppath.Name = "txt_Backuppath";
            this.txt_Backuppath.ReadOnly = true;
            this.txt_Backuppath.RightToLeft = RightToLeft.No;
            this.txt_Backuppath.Size = new Size(740, 0x18);
            this.txt_Backuppath.TabIndex = 0x10;
            this.txt_Backuppath.TabStop = false;
            this.groupBox2.Controls.Add(this.Backup_Path);
            this.groupBox2.Controls.Add(this.txt_Backuppath);
            this.groupBox2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(5, 0xe7);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x379, 0x4b);
            this.groupBox2.TabIndex = 14;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "مسیر ذخیره سازی فایل‌های پشتیبان";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Enabled = false;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0x155, 0x17b);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x12;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sabt.Cursor = Cursors.Hand;
            this.btn_Sabt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sabt.Location = new Point(0x1b1, 0x17b);
            this.btn_Sabt.Name = "btn_Sabt";
            this.btn_Sabt.Size = new Size(0x53, 0x1f);
            this.btn_Sabt.TabIndex = 0x11;
            this.btn_Sabt.Text = "ثبت";
            this.btn_Sabt.Click += new EventHandler(this.btn_Sabt_Click);
            this.shopTableAdapter_0.ClearBeforeFill = true;
            this.chk_3order.BackColor = SystemColors.Control;
            this.chk_3order.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.chk_3order.BackgroundStyle.BorderBottomWidth = 1;
            this.chk_3order.BackgroundStyle.BorderColor = Color.Red;
            this.chk_3order.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.chk_3order.BackgroundStyle.BorderLeftWidth = 1;
            this.chk_3order.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.chk_3order.BackgroundStyle.BorderRightWidth = 1;
            this.chk_3order.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.chk_3order.BackgroundStyle.BorderTopWidth = 1;
            this.chk_3order.BackgroundStyle.CornerType = eCornerType.Square;
            this.chk_3order.Cursor = Cursors.Hand;
            this.chk_3order.DataBindings.Add(new Binding("Checked", this.bindingSource_0, "Tick2", true));
            this.chk_3order.Font = new Font("B Yekan", 9.4f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.chk_3order.Location = new Point(350, 0x13f);
            this.chk_3order.Name = "chk_3order";
            this.chk_3order.RightToLeft = RightToLeft.Yes;
            this.chk_3order.Size = new Size(0x220, 0x1d);
            this.chk_3order.Style = eDotNetBarStyle.StyleManagerControlled;
            this.chk_3order.TabIndex = 0x30;
            this.chk_3order.TabStop = false;
            this.chk_3order.Text = "با انتخاب این گزینه ، هنگام ورود  ، فرمی حاوی سفارشات تعمیر نشده بر اساس موعد تحویل نمایش داده خواهد شد";
            this.chk_3order.TextColor = Color.Black;
            this.chk_3order.CheckedChanged += new EventHandler(this.chk_3order_CheckedChanged);
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x382, 0x1a0);
            base.ControlBox = false;
            base.Controls.Add(this.chk_3order);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sabt);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.label10);
            base.Controls.Add(this.label9);
            base.Controls.Add(this.grp_License);
            base.Controls.Add(this.grp_Shop);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_Shop";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیمات برنامه و مشخصات تعمیرگاه";
            base.Load += new EventHandler(this.Frm_Shop_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Shop_KeyDown);
            this.grp_Shop.ResumeLayout(false);
            this.grp_Shop.PerformLayout();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.grp_License.ResumeLayout(false);
            this.grp_License.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sabt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void txt_Mail_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("en-us");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_WebSite.SelectAll();
            this.txt_Mail.SelectAll();
        }

        private void txt_Name_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
            this.txt_Shoar.SelectAll();
            this.txt_Name.SelectAll();
            this.txt_Shoar.SelectAll();
            this.txt_Address.SelectAll();
            this.txt_ShopName.SelectAll();
            this.txt_Family.SelectAll();
            this.txt_Phone.SelectAll();
            this.txt_ShopPhone.SelectAll();
        }

        private void txt_Phone_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txt_ShopName_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_WebSite_TextChanged(object sender, EventArgs e)
        {
        }
    }
}

