namespace TakHesab
{
    using AMS.Profile;
    using Atf.UI;
    using Stimulsoft.Report;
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
    using System.Windows.Forms;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.UI;

    public class Frm_Taahod : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_TotalInfo;
        private CheckBox chkbox_direct;
        private Class2 class2_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private GClass12 gclass12_0;
        private GroupBox groupBox1;
        private GroupBox groupBox3;
        private IContainer icontainer_0;
        private Label label1;
        private Label label11;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private RadioButton rdb_A5;
        private RadioButton rdb_A6;
        private StiReport stiReport_0;
        private StiReport stiReport_1;
        private string string_0;
        private System.Windows.Forms.TextBox txt_CtmName;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_melicode;
        private System.Windows.Forms.TextBox txt_model;
        private System.Windows.Forms.TextBox txt_Tavalod;

        public Frm_Taahod()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.string_0 = "";
            this.InitializeComponent();
        }

        private void btn_Enseraf_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_TotalInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString() == "")
                {
                    Printersetting printersetting2 = new Printersetting {
                        Dataprinterpish = "1"
                    };
                    printersetting2.ShowDialog();
                }
                string str2 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Printer1").ToString();
                PrinterSettings printerSettings = new PrinterSettings {
                    PrinterName = str2
                };
                try
                {
                    string str3 = "";
                    try
                    {
                        List<SqlParameter> list = new List<SqlParameter>();
                        SqlParameter parameter = new SqlParameter {
                            ParameterName = "@ctmname",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.txt_CtmName.Text
                        };
                        SqlParameter parameter2 = new SqlParameter {
                            ParameterName = "@taahod",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.txt_Tavalod.Text
                        };
                        SqlParameter parameter3 = new SqlParameter {
                            ParameterName = "@melicod",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.txt_melicode.Text
                        };
                        SqlParameter parameter4 = new SqlParameter {
                            ParameterName = "@modelname",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.txt_model.Text
                        };
                        SqlParameter parameter5 = new SqlParameter {
                            ParameterName = "@date1",
                            SqlDbType = SqlDbType.NVarChar,
                            Value = this.txt_Date.GetText("yyyy/MM/dd")
                        };
                        list.AddRange(new SqlParameter[] { parameter, parameter2, parameter3, parameter4, parameter5 });
                        str3 = this.class2_0.method_0("insert into Laptop1  \r\n                                            (Namemodel,Text1,Text2,Longtext1,Text3) \r\n                                            VALUES (@ctmname, @taahod, @melicod, @modelname, @date1)", list).ToString();
                        PersianCalendar calendar = new PersianCalendar();
                        string str4 = "";
                        string str5 = "";
                        int month = calendar.GetMonth(DateTime.Now);
                        int dayOfMonth = calendar.GetDayOfMonth(DateTime.Now);
                        if (month < 10)
                        {
                            str4 = "0";
                        }
                        if (dayOfMonth < 10)
                        {
                            str5 = "0";
                        }
                        string str6 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str4, calendar.GetMonth(DateTime.Now), "/", str5, calendar.GetDayOfMonth(DateTime.Now) });
                        string str7 = DateTime.Now.ToString("T");
                        string str8 = "ثبت تعهد دریافت دستگاه-" + this.txt_CtmName.Text;
                        new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "خطای غیر منتظره-ثبت انجام نشد", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        return;
                    }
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
                        CommandText = "select * from Laptop1 where ID Like '" + str3 + "' ",
                        CommandType = CommandType.Text,
                        Connection = connection
                    };
                    SqlDataAdapter adapter2 = new SqlDataAdapter(command2);
                    DataTable table2 = new DataTable();
                    connection.Open();
                    adapter2.Fill(table2);
                    connection.Close();
                    this.databaseDataSet_0.Shop.Clear();
                    this.databaseDataSet_0.Laptop1.Clear();
                    adapter.Fill(this.databaseDataSet_0.Shop);
                    adapter2.Fill(this.databaseDataSet_0.Laptop1);
                    if (this.rdb_A5.Checked)
                    {
                        this.stiReport_1.Dispose();
                        this.stiReport_1.Load(Application.StartupPath + @"\Taahoda5.mrt");
                        this.stiReport_1.RegData(this.databaseDataSet_0.Laptop1);
                        if (this.chkbox_direct.Checked)
                        {
                            this.stiReport_1.Print(false, printerSettings);
                            if (this.string_0 == "1")
                            {
                                base.Close();
                            }
                        }
                        else
                        {
                            this.stiReport_1.Show();
                        }
                    }
                    if (this.rdb_A6.Checked)
                    {
                        this.stiReport_0.Dispose();
                        this.stiReport_0.Load(Application.StartupPath + @"\Taahod.mrt");
                        this.stiReport_0.RegData(this.databaseDataSet_0.Laptop1);
                        if (this.chkbox_direct.Checked)
                        {
                            this.stiReport_0.Print(false, printerSettings);
                            if (this.string_0 == "1")
                            {
                                base.Close();
                            }
                        }
                        else
                        {
                            this.stiReport_0.Show();
                        }
                    }
                    this.txt_CtmName.Text = "";
                    this.txt_Tavalod.Text = "";
                    this.txt_melicode.Text = "";
                    this.txt_model.Text = "";
                    try
                    {
                        if (this.chkbox_direct.Checked)
                        {
                            new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Printerset", "Directprinttaahod", "1");
                        }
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
            catch (Exception exception3)
            {
                MessageBox.Show(exception3.Message + "457841000 unknow error");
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

        private void Frm_Taahod_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_Taahod_Load(object sender, EventArgs e)
        {
            try
            {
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
                string str5 = "";
                try
                {
                    str4 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Printerset", "Directprinttaahod").ToString();
                    str5 = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Sefareshform", "Residsize").ToString();
                }
                catch
                {
                }
                if (str5.Contains("A5"))
                {
                    this.rdb_A5.Checked = true;
                }
                if (str5 == "A6")
                {
                    this.rdb_A6.Checked = true;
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
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Taahod));
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.txt_CtmName = new System.Windows.Forms.TextBox();
            this.txt_melicode = new System.Windows.Forms.TextBox();
            this.txt_Tavalod = new System.Windows.Forms.TextBox();
            this.txt_model = new System.Windows.Forms.TextBox();
            this.txt_Date = new DateTimeSelector();
            this.label6 = new Label();
            this.btn_Enseraf = new RadButton();
            this.btn_TotalInfo = new RadButton();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.gclass12_0 = new GClass12();
            this.stiReport_0 = new StiReport();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox1 = new GroupBox();
            this.groupBox3 = new GroupBox();
            this.chkbox_direct = new CheckBox();
            this.label11 = new Label();
            this.rdb_A5 = new RadioButton();
            this.rdb_A6 = new RadioButton();
            this.stiReport_1 = new StiReport();
            this.btn_Enseraf.BeginInit();
            this.btn_TotalInfo.BeginInit();
            this.databaseDataSet_0.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            base.SuspendLayout();
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0x1bc, 0x17);
            this.label1.Name = "label1";
            this.label1.Size = new Size(110, 0x15);
            this.label1.TabIndex = 15;
            this.label1.Text = "نام و نام خانوادگی:";
            this.label2.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(0x1c0, 0x39);
            this.label2.Name = "label2";
            this.label2.Size = new Size(50, 0x15);
            this.label2.TabIndex = 0x10;
            this.label2.Text = "کد ملی:";
            this.label3.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x1bc, 0x5b);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x47, 0x15);
            this.label3.TabIndex = 0x11;
            this.label3.Text = "تاریخ تولد:";
            this.label4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x1bc, 0x7d);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x6a, 0x15);
            this.label4.TabIndex = 0x12;
            this.label4.Text = "نام و مدل دستگاه:";
            this.txt_CtmName.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_CtmName.Location = new Point(0xec, 0x13);
            this.txt_CtmName.Name = "txt_CtmName";
            this.txt_CtmName.Size = new Size(0xce, 0x1c);
            this.txt_CtmName.TabIndex = 1;
            this.txt_CtmName.TextAlign = HorizontalAlignment.Center;
            this.txt_CtmName.Enter += new EventHandler(this.txt_model_Enter);
            this.txt_melicode.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_melicode.Location = new Point(0xec, 0x35);
            this.txt_melicode.Name = "txt_melicode";
            this.txt_melicode.Size = new Size(0xce, 0x1c);
            this.txt_melicode.TabIndex = 3;
            this.txt_melicode.TextAlign = HorizontalAlignment.Center;
            this.txt_melicode.Enter += new EventHandler(this.txt_model_Enter);
            this.txt_Tavalod.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Tavalod.Location = new Point(0xec, 0x57);
            this.txt_Tavalod.Name = "txt_Tavalod";
            this.txt_Tavalod.Size = new Size(0xce, 0x1c);
            this.txt_Tavalod.TabIndex = 4;
            this.txt_Tavalod.TextAlign = HorizontalAlignment.Center;
            this.txt_Tavalod.Enter += new EventHandler(this.txt_model_Enter);
            this.txt_model.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_model.Location = new Point(0xec, 0x79);
            this.txt_model.Name = "txt_model";
            this.txt_model.Size = new Size(0xce, 0x1c);
            this.txt_model.TabIndex = 5;
            this.txt_model.TextAlign = HorizontalAlignment.Center;
            this.txt_model.Enter += new EventHandler(this.txt_model_Enter);
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(6, 0x12);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x92, 0x1d);
            this.txt_Date.TabIndex = 0x30;
            this.txt_Date.UsePersianFormat = true;
            this.label6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x9e, 0x17);
            this.label6.Name = "label6";
            this.label6.Size = new Size(0x27, 0x15);
            this.label6.TabIndex = 0x2f;
            this.label6.Text = "تاریخ:";
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xc1, 0xf2);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x4b, 0x1f);
            this.btn_Enseraf.TabIndex = 11;
            this.btn_Enseraf.Text = "خروج";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.btn_TotalInfo.Cursor = Cursors.Hand;
            this.btn_TotalInfo.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_TotalInfo.Location = new Point(0x112, 0xf2);
            this.btn_TotalInfo.Name = "btn_TotalInfo";
            this.btn_TotalInfo.Size = new Size(0x74, 0x1f);
            this.btn_TotalInfo.TabIndex = 10;
            this.btn_TotalInfo.Text = "ثبت تعهدنامه";
            this.btn_TotalInfo.Click += new EventHandler(this.btn_TotalInfo_Click);
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.bindingSource_0.DataMember = "Laptop1";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.gclass12_0.ClearBeforeFill = true;
            this.stiReport_0.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_0.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_0.ReportAlias = "Report";
            this.stiReport_0.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_0.ReportGuid = "639d02d70a1146138aca245e9c9c5ed2";
            this.stiReport_0.ReportName = "Report";
            this.stiReport_0.ReportSource = manager.GetString("stiReport1.ReportSource");
            this.stiReport_0.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_0.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_0.UseProgressInThread = false;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.groupBox1.Controls.Add(this.txt_CtmName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txt_Date);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txt_model);
            this.groupBox1.Controls.Add(this.txt_melicode);
            this.groupBox1.Controls.Add(this.txt_Tavalod);
            this.groupBox1.Location = new Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(560, 0xa6);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox3.Controls.Add(this.chkbox_direct);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.rdb_A5);
            this.groupBox3.Controls.Add(this.rdb_A6);
            this.groupBox3.Location = new Point(12, 0xb6);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(560, 50);
            this.groupBox3.TabIndex = 7;
            this.groupBox3.TabStop = false;
            this.chkbox_direct.AutoSize = true;
            this.chkbox_direct.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.chkbox_direct.Location = new Point(0x85, 0x11);
            this.chkbox_direct.Name = "chkbox_direct";
            this.chkbox_direct.Size = new Size(0xb9, 0x19);
            this.chkbox_direct.TabIndex = 9;
            this.chkbox_direct.Text = "چاپ مستقیم(بدون پیش نمایش)";
            this.chkbox_direct.UseVisualStyleBackColor = true;
            this.label11.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label11.Location = new Point(460, 0x12);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x58, 0x15);
            this.label11.TabIndex = 20;
            this.label11.Text = "سایز برگه:";
            this.rdb_A5.AutoSize = true;
            this.rdb_A5.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_A5.Location = new Point(0x15d, 20);
            this.rdb_A5.Name = "rdb_A5";
            this.rdb_A5.Size = new Size(40, 0x11);
            this.rdb_A5.TabIndex = 8;
            this.rdb_A5.Text = "A5";
            this.rdb_A5.UseVisualStyleBackColor = true;
            this.rdb_A6.AutoSize = true;
            this.rdb_A6.Checked = true;
            this.rdb_A6.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.rdb_A6.Location = new Point(0x19c, 20);
            this.rdb_A6.Name = "rdb_A6";
            this.rdb_A6.Size = new Size(40, 0x11);
            this.rdb_A6.TabIndex = 7;
            this.rdb_A6.TabStop = true;
            this.rdb_A6.Text = "A6";
            this.rdb_A6.UseVisualStyleBackColor = true;
            this.stiReport_1.EngineVersion = StiEngineVersion.EngineV2;
            this.stiReport_1.ReferencedAssemblies = new string[] { "System.Dll", "System.Drawing.Dll", "System.Windows.Forms.Dll", "System.Data.Dll", "System.Xml.Dll", "Stimulsoft.Controls.Dll", "Stimulsoft.Base.Dll", "Stimulsoft.Report.Dll" };
            this.stiReport_1.ReportAlias = "Report";
            this.stiReport_1.ReportDataSources.Add(this.DatabaseDataSet);
            this.stiReport_1.ReportGuid = "c05e44814d2c4fa08923cad0eb5310e2";
            this.stiReport_1.ReportName = "Report";
            this.stiReport_1.ReportSource = manager.GetString("stiReport2.ReportSource");
            this.stiReport_1.ReportUnit = StiReportUnitType.Centimeters;
            this.stiReport_1.ScriptLanguage = StiReportLanguageType.CSharp;
            this.stiReport_1.UseProgressInThread = false;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x247, 0x117);
            base.Controls.Add(this.groupBox3);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_TotalInfo);
            this.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_Taahod";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت فرم تعهدنامه دریافت دستگاه";
            base.Load += new EventHandler(this.Frm_Taahod_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Taahod_KeyDown);
            this.btn_Enseraf.EndInit();
            this.btn_TotalInfo.EndInit();
            this.databaseDataSet_0.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            base.ResumeLayout(false);
        }

        private void txt_model_Enter(object sender, EventArgs e)
        {
            CultureInfo culture = new CultureInfo("fa-ir");
            InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(culture);
        }

        public string Dataclose
        {
            get
            {
                return this.string_0;
            }
            set
            {
                this.string_0 = value;
            }
        }

        public string Datactmname
        {
            get
            {
                return this.txt_CtmName.Text;
            }
            set
            {
                this.txt_CtmName.Text = value;
            }
        }

        public string Datamodel
        {
            get
            {
                return this.txt_model.Text;
            }
            set
            {
                this.txt_model.Text = value;
            }
        }
    }
}

