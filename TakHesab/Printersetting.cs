namespace TakHesab
{
    using AMS.Profile;
    using DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Printersetting : Form
    {
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private GroupBox groupBox1;
        private IContainer icontainer_0;
        private FolderBrowserDialog kyBreoIycdf;
        private Label label1;
        private Label label2;
        private LabelX labelX1;
        private OpenFileDialog openFileDialog_0;
        private string qlbrefmetJc;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;

        public Printersetting()
        {
            Class16.AhRyqQNzr6TmT();
            this.qlbrefmetJc = "0";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_Sbt_Click(object sender, EventArgs e)
        {
            try
            {
                string str = this.comboBox1.SelectedItem.ToString();
                string str2 = this.comboBox2.SelectedItem.ToString();
                if ((this.qlbrefmetJc == "1") && (str == ""))
                {
                    MessageBox.Show("لطفا پرینتر پیش فرض برنامه را انتخاب نمایید");
                }
                else
                {
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Printer1", str);
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Fishprinter", str2);
                    MessageBox.Show("تغییرات با موفقیت ذخیره شد");
                    if (this.qlbrefmetJc == "1")
                    {
                        base.Close();
                    }
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیرمنتظره54798702148");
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
            this.kyBreoIycdf = new FolderBrowserDialog();
            this.openFileDialog_0 = new OpenFileDialog();
            this.label1 = new Label();
            this.groupBox1 = new GroupBox();
            this.checkBox2 = new CheckBox();
            this.checkBox1 = new CheckBox();
            this.comboBox2 = new ComboBox();
            this.comboBox1 = new ComboBox();
            this.label2 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_Sbt = new RadButton();
            this.labelX1 = new LabelX();
            this.groupBox1.SuspendLayout();
            this.btn_Enseraf.BeginInit();
            this.btn_Sbt.BeginInit();
            base.SuspendLayout();
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.label1.AutoSize = true;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x184, 0x30);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x62, 0x15);
            this.label1.TabIndex = 0x15;
            this.label1.Text = "پرینتر پیش فرض:";
            this.groupBox1.Controls.Add(this.checkBox2);
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.comboBox2);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(10, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x20d, 0x81);
            this.groupBox1.TabIndex = 0x17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "انتخاب پرینتر های پیش فرض";
            this.checkBox2.AutoSize = true;
            this.checkBox2.Font = new Font("B Mitra", 9.4f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.checkBox2.Location = new Point(0x92, 0x11);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new Size(0x86, 0x18);
            this.checkBox2.TabIndex = 0x1a;
            this.checkBox2.Text = "چاپ بدون پیش نمایش";
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.Visible = false;
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new Font("B Mitra", 9.4f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.checkBox1.Location = new Point(6, 0x11);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new Size(0x86, 0x18);
            this.checkBox1.TabIndex = 0x19;
            this.checkBox1.Text = "چاپ بدون پیش نمایش";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.Visible = false;
            this.comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox2.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new Point(0x43, 80);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new Size(0x13e, 0x18);
            this.comboBox2.TabIndex = 0x18;
            this.comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.comboBox1.Font = new Font("Tahoma", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new Point(0x43, 0x2f);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new Size(0x13e, 0x18);
            this.comboBox1.TabIndex = 0x17;
            this.label2.AutoSize = true;
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x185, 0x51);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x7e, 0x15);
            this.label2.TabIndex = 0x16;
            this.label2.Text = "فیش پرینتر پیش فرض:";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xb7, 240);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x59, 30);
            this.btn_Enseraf.TabIndex = 0x19;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x113, 240);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x59, 30);
            this.btn_Sbt.TabIndex = 0x18;
            this.btn_Sbt.Text = "ذخیره تغییرات";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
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
            this.labelX1.Location = new Point(10, 0x93);
            this.labelX1.Name = "labelX1";
            this.labelX1.Size = new Size(0x20d, 0x57);
            this.labelX1.TabIndex = 0x1a;
            this.labelX1.Text = "نکات قابل توجه: 1-عرض کاغذ فیش پرینتر  حداقل 8 سانتی متر می باشد. 2-در تمامی قسمت هایی که قابلیت استفاده از فیش پرینتر وجود دارد چاپ به صورت مستقیم و بدون پیش نمایش انجام خواهد شد.";
            this.labelX1.TextAlignment = StringAlignment.Center;
            this.labelX1.WordWrap = true;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x222, 0x117);
            base.ControlBox = false;
            base.Controls.Add(this.labelX1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.groupBox1);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Printersetting";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "تنظیمات پرینتر";
            base.Load += new EventHandler(this.Printersetting_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.btn_Enseraf.EndInit();
            this.btn_Sbt.EndInit();
            base.ResumeLayout(false);
        }

        private void method_0()
        {
            foreach (object obj2 in PrinterSettings.InstalledPrinters)
            {
                this.comboBox1.Items.Add(obj2.ToString());
            }
            foreach (object obj3 in PrinterSettings.InstalledPrinters)
            {
                this.comboBox2.Items.Add(obj3.ToString());
            }
        }

        private void Printersetting_Load(object sender, EventArgs e)
        {
            try
            {
                this.comboBox1.Items.Add("");
                this.comboBox2.Items.Add("");
                this.method_0();
                this.comboBox1.Text = "";
                this.comboBox2.Text = "";
                try
                {
                    this.string_0 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                }
                catch
                {
                }
                try
                {
                    this.string_1 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Fishprinter").ToString();
                }
                catch
                {
                }
                try
                {
                    this.string_2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "directprint1").ToString();
                }
                catch
                {
                }
                try
                {
                    this.string_3 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "directprint2").ToString();
                }
                catch
                {
                }
                if (this.string_0 != "")
                {
                    this.comboBox1.Text = this.string_0;
                }
                if (this.string_1 != "")
                {
                    this.comboBox2.Text = this.string_1;
                }
                if (this.string_2 == "1")
                {
                    this.checkBox1.Checked = true;
                }
                if (this.string_3 == "1")
                {
                    this.checkBox2.Checked = true;
                }
                if (this.qlbrefmetJc == "1")
                {
                    this.btn_Enseraf.Enabled = false;
                }
            }
            catch
            {
            }
        }

        public string Dataprinterpish
        {
            get
            {
                return this.qlbrefmetJc;
            }
            set
            {
                this.qlbrefmetJc = value;
            }
        }
    }
}

