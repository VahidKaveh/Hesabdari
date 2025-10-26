namespace TakHesab
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.IO;
    using System.Security.AccessControl;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Backuppath : Form
    {
        private RadButton btn_Sbt;
        private Button button2;
        private FolderBrowserDialog folderBrowserDialog_0;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private IContainer icontainer_0;
        private LabelX labelX1;
        private LabelX labelX3;
        private Label lbl_Wait;
        private Button ngxAyrwsi;
        private OpenFileDialog openFileDialog_0;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private TextBox txt_Backuppath;

        public Backuppath()
        {
            Class16.AhRyqQNzr6TmT();
            this.InitializeComponent();
        }

        private void Backuppath_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
        }

        private void Backuppath_Load(object sender, EventArgs e)
        {
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            if (!this.radioButton1.Checked & !this.radioButton2.Checked)
            {
                MessageBox.Show("لطفا یکی از گزینه های موجود را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            else if (this.txt_Backuppath.Text == "")
            {
                MessageBox.Show("لطفا مسیر مورد نظر برای ذخیره سازی فایل های پشتیبان را انتخاب نمایید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                this.ngxAyrwsi.Focus();
            }
            else
            {
                try
                {
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Backup", "Backuppath", this.txt_Backuppath.Text);
                    try
                    {
                        string identity = "Everyone";
                        FileSystemAccessRule rule = new FileSystemAccessRule(identity, FileSystemRights.FullControl, InheritanceFlags.ObjectInherit | InheritanceFlags.ContainerInherit, PropagationFlags.None, AccessControlType.Allow);
                        DirectoryInfo info = new DirectoryInfo(this.txt_Backuppath.Text);
                        DirectorySecurity accessControl = info.GetAccessControl();
                        accessControl.AddAccessRule(rule);
                        info.SetAccessControl(accessControl);
                    }
                    catch
                    {
                        MessageBox.Show("Can not create permision for folder");
                    }
                    base.Close();
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در ذخیره سازی اطلاعات", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.openFileDialog_0.Filter = "BackupFile(*.bak)|*.bak";
            if (this.openFileDialog_0.ShowDialog() == DialogResult.OK)
            {
                if (MessageBox.Show("آیا برای بازیابی اطلاعات توسط فایل انتخاب شده مطمئن هستید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                {
                    this.lbl_Wait.Visible = true;
                    this.Cursor = Cursors.WaitCursor;
                    try
                    {
                        this.Refresh();
                        SqlCommand command = new SqlCommand {
                            Connection = new SqlConnection(Class2.string_1)
                        };
                        command.Connection.Open();
                        string database = command.Connection.Database;
                        command.Connection.Close();
                        SqlConnection.ClearAllPools();
                        string str = "ALTER DATABASE n_hesabdata SET OFFLINE WITH ROLLBACK IMMEDIATE use master  RESTORE DATABASE n_hesabdata FROM DISK='" + this.openFileDialog_0.FileName + "'WITH REPLACE ALTER DATABASE n_hesabdata SET ONLINE";
                        command.Connection = new SqlConnection(Class2.string_1);
                        command.Connection.Open();
                        command.CommandText = str;
                        command.ExecuteNonQuery();
                        command.Connection.Close();
                        this.Refresh();
                        this.Cursor = Cursors.Arrow;
                        this.lbl_Wait.Visible = false;
                        MessageBox.Show("پایگاه داده با موفقیت بازیابی شد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.btn_Sbt.Enabled = true;
                        this.btn_Sbt.Focus();
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطا در بازیابی", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        this.lbl_Wait.Visible = false;
                        this.Cursor = Cursors.Arrow;
                        this.btn_Sbt.Enabled = false;
                    }
                }
                else
                {
                    this.btn_Sbt.Enabled = false;
                    this.lbl_Wait.Visible = false;
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show("بازیابی اطلاعات توسط شما کنسل شد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void InitializeComponent()
        {
            this.folderBrowserDialog_0 = new FolderBrowserDialog();
            this.openFileDialog_0 = new OpenFileDialog();
            this.groupBox1 = new GroupBox();
            this.labelX3 = new LabelX();
            this.ngxAyrwsi = new Button();
            this.txt_Backuppath = new TextBox();
            this.btn_Sbt = new RadButton();
            this.groupBox2 = new GroupBox();
            this.button2 = new Button();
            this.labelX1 = new LabelX();
            this.lbl_Wait = new Label();
            this.radioButton1 = new RadioButton();
            this.radioButton2 = new RadioButton();
            this.groupBox1.SuspendLayout();
            this.btn_Sbt.BeginInit();
            this.groupBox2.SuspendLayout();
            base.SuspendLayout();
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.groupBox1.Controls.Add(this.labelX3);
            this.groupBox1.Controls.Add(this.ngxAyrwsi);
            this.groupBox1.Controls.Add(this.txt_Backuppath);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(7, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(780, 0x72);
            this.groupBox1.TabIndex = 0x17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "مسیر ذخیره سازی فایل های پشتیبان";
            this.labelX3.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX3.BackgroundStyle.BorderBottomColor = Color.Red;
            this.labelX3.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX3.BackgroundStyle.BorderColor = Color.Red;
            this.labelX3.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX3.BackgroundStyle.BorderLeftColor = Color.Red;
            this.labelX3.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX3.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX3.BackgroundStyle.BorderRightColor = Color.Red;
            this.labelX3.BackgroundStyle.BorderRightWidth = 1;
            this.labelX3.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX3.BackgroundStyle.BorderTopColor = Color.Red;
            this.labelX3.BackgroundStyle.BorderTopWidth = 1;
            this.labelX3.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX3.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX3.Location = new Point(6, 0x23);
            this.labelX3.Name = "labelX3";
            this.labelX3.Size = new Size(0x2fe, 0x22);
            this.labelX3.TabIndex = 0x20;
            this.labelX3.Text = "مسیری  که میخواهید فایل های پشتیبان برنامه در آنجا ذخیره شوند را انتخاب نمایید.(مسیری به غیر از درایو نصب ویندوز)";
            this.labelX3.TextAlignment = StringAlignment.Center;
            this.labelX3.WordWrap = true;
            this.ngxAyrwsi.Cursor = Cursors.Hand;
            this.ngxAyrwsi.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.ngxAyrwsi.Location = new Point(0x2a9, 0x4c);
            this.ngxAyrwsi.Name = "Backup_Path";
            this.ngxAyrwsi.Size = new Size(0x5e, 30);
            this.ngxAyrwsi.TabIndex = 0x11;
            this.ngxAyrwsi.Text = "* انتخاب مسیر";
            this.ngxAyrwsi.UseVisualStyleBackColor = true;
            this.ngxAyrwsi.Click += new EventHandler(this.ngxAyrwsi_Click);
            this.txt_Backuppath.Enabled = false;
            this.txt_Backuppath.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Backuppath.Location = new Point(6, 0x4d);
            this.txt_Backuppath.Multiline = true;
            this.txt_Backuppath.Name = "txt_Backuppath";
            this.txt_Backuppath.ReadOnly = true;
            this.txt_Backuppath.RightToLeft = RightToLeft.No;
            this.txt_Backuppath.Size = new Size(0x29d, 0x1d);
            this.txt_Backuppath.TabIndex = 0x12;
            this.txt_Backuppath.TabStop = false;
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Enabled = false;
            this.btn_Sbt.Font = new Font("B Mitra", 11f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x159, 0x107);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x63, 30);
            this.btn_Sbt.TabIndex = 0x18;
            this.btn_Sbt.Text = "ادامه";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.groupBox2.Controls.Add(this.radioButton2);
            this.groupBox2.Controls.Add(this.radioButton1);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.labelX1);
            this.groupBox2.Font = new Font("B Yekan", 9.4f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.groupBox2.Location = new Point(7, 0x83);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(780, 0x7e);
            this.groupBox2.TabIndex = 0x18;
            this.groupBox2.TabStop = false;
            this.button2.Cursor = Cursors.Hand;
            this.button2.Enabled = false;
            this.button2.Font = new Font("B Mitra", 10.5f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.button2.Location = new Point(0x284, 0x56);
            this.button2.Name = "button2";
            this.button2.Size = new Size(0x7b, 0x20);
            this.button2.TabIndex = 0x19;
            this.button2.Text = "انتخاب فایل پشتیبان";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new EventHandler(this.button2_Click);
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
            this.labelX1.Enabled = false;
            this.labelX1.Font = new Font("B Yekan", 10f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX1.Location = new Point(13, 0x56);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x271, 0x20);
            this.labelX1.TabIndex = 30;
            this.labelX1.Text = "بر روی دکمه روبرو کلیک و فایل پشتیبان خود را برای بازگردانی اطلاعات انتخاب نمایید و تا بازیابی کامل اطلاعات منتظر بمانید.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            this.lbl_Wait.BackColor = Color.Lavender;
            this.lbl_Wait.Font = new Font("B Mitra", 15f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Wait.ForeColor = Color.MediumBlue;
            this.lbl_Wait.Location = new Point(0xe3, 0x61);
            this.lbl_Wait.Name = "lbl_Wait";
            this.lbl_Wait.Size = new Size(340, 0x69);
            this.lbl_Wait.TabIndex = 0x2c;
            this.lbl_Wait.Text = "لطفا شکیبا باشید";
            this.lbl_Wait.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_Wait.Visible = false;
            this.lbl_Wait.Click += new EventHandler(this.lbl_Wait_Click);
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new Point(0x1ec, 0x12);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new Size(0x113, 0x18);
            this.radioButton1.TabIndex = 0x1f;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "برای اولین بار است که از نرم افزار استفاده می کنم";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new EventHandler(this.radioButton1_CheckedChanged);
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new Point(0xfe, 0x30);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new Size(0x201, 0x18);
            this.radioButton2.TabIndex = 0x20;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "قبلا از نرم افزار استفاده نموده ام و می خواهم پایگاه داده را با استفاده از فایل پشتیبان بازیابی نمایم.";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new EventHandler(this.radioButton2_CheckedChanged);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x31a, 0x12b);
            base.ControlBox = false;
            base.Controls.Add(this.lbl_Wait);
            base.Controls.Add(this.groupBox2);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Backuppath";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیمات اولیه نرم افزار";
            base.Load += new EventHandler(this.Backuppath_Load);
            base.KeyDown += new KeyEventHandler(this.Backuppath_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Sbt.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            base.ResumeLayout(false);
        }

        private void lbl_Wait_Click(object sender, EventArgs e)
        {
        }

        private void method_0(object sender, EventArgs e)
        {
            if (this.radioButton1.Checked)
            {
                this.labelX1.Enabled = true;
                this.button2.Enabled = true;
            }
            else
            {
                this.labelX1.Enabled = false;
                this.button2.Enabled = false;
            }
        }

        private void ngxAyrwsi_Click(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog_0.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = this.folderBrowserDialog_0.SelectedPath;
                this.txt_Backuppath.Text = selectedPath;
                this.btn_Sbt.Enabled = true;
            }
            else
            {
                this.btn_Sbt.Enabled = false;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.radioButton1.Checked)
            {
                this.btn_Sbt.Enabled = true;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (this.radioButton2.Checked)
            {
                this.labelX1.Enabled = true;
                this.button2.Enabled = true;
                this.btn_Sbt.Enabled = false;
            }
            else
            {
                this.labelX1.Enabled = false;
                this.button2.Enabled = false;
            }
        }
    }
}

