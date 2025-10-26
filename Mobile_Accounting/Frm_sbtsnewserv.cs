namespace Mobile_Accounting
{
    using DevComponents.DotNetBar;
    using Stimulsoft.Report.Design;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.SqlClient;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.DatabaseDataSetTableAdapters;
    using Telerik.WinControls.Enumerations;
    using Telerik.WinControls.UI;

    public class Frm_sbtsnewserv : Form
    {
        private BindingSource bindingSource_0;
        private RadButton btn_Enseraf;
        private RadButton btn_Sbt;
        private Class2 class2_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private StiReportDataSource DatabaseDataSet_1;
        private StiReportDataSource DatabaseDataSet_10;
        private StiReportDataSource DatabaseDataSet_11;
        private StiReportDataSource DatabaseDataSet_12;
        private StiReportDataSource DatabaseDataSet_13;
        private StiReportDataSource DatabaseDataSet_2;
        private StiReportDataSource DatabaseDataSet_3;
        private StiReportDataSource DatabaseDataSet_4;
        private StiReportDataSource DatabaseDataSet_5;
        private StiReportDataSource DatabaseDataSet_6;
        private StiReportDataSource DatabaseDataSet_7;
        private StiReportDataSource DatabaseDataSet_8;
        private StiReportDataSource DatabaseDataSet_9;
        private double double_0;
        private GroupBox groupBox1;
        private GroupBox groupBox4;
        private GroupBox grpbox_Services;
        private IContainer icontainer_0;
        private Label label13;
        private LabelX labelX2;
        private Label savelabel1;
        private StiReportDataSource savelabel1_1;
        private Label savelabel2;
        private StiReportDataSource savelabel2_1;
        private StiReportDataSource savelabel2_2;
        private Label savelabel3;
        private StiReportDataSource savelabel3_1;
        private RadListView service_listview;
        private ServiceinfoTableAdapter serviceinfoTableAdapter_0;
        private SqlConnection sqlConnection_0;
        private string string_0;
        private string string_1;
        private string string_2;
        private string string_3;
        private string string_4;
        private TextBox txt_hazineh;
        private TextBox txt_oldserv;

        public Frm_sbtsnewserv()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.sqlConnection_0 = new SqlConnection(Class2.string_1);
            this.string_0 = "";
            this.string_1 = "";
            this.string_2 = "";
            this.string_3 = "0";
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
                try
                {
                    this.class2_0.method_1("DELETE FROM Khadamat where id_order=" + this.string_1 + " ");
                }
                catch
                {
                }
                for (int i = 0; i < this.service_listview.Items.Count; i++)
                {
                    if (this.service_listview.Items[i].CheckState == ToggleState.On)
                    {
                        string str = this.service_listview.Items[i].Text + this.string_3;
                        int num2 = int.Parse(this.class2_0.method_5("SELECT id FROM Serviceinfo where Otherservices + Settype = N'" + str + "'"));
                        double num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Amount FROM Serviceinfo where id= N'" + num2 + "'"));
                        this.class2_0.method_1(string.Concat(new object[] { "insert into khadamat ( id_khadamat, id_order, quantity1, price, sumprice, Khadamatname) VALUES (", num2, ", '", this.string_1, "', '1', '", num3, "', '", num3, "', N'", this.service_listview.Items[i].Text, "' )" }));
                    }
                }
                for (int j = 0; j < this.service_listview.Items.Count; j++)
                {
                    if (this.service_listview.Items[j].CheckState == ToggleState.On)
                    {
                        this.savelabel3.Text = this.savelabel3.Text + "-" + this.service_listview.Items[j].Text;
                    }
                }
                string text = this.savelabel3.Text;
                Class13.Class14 class2 = new Class13.Class14();
                string str3 = "1";
                int num5 = 0;
                do
                {
                    try
                    {
                        num5++;
                        class2.method_0(string.Concat(new object[] { "update Orders set Services='", text, "',Servicecost='", this.double_0, "' WHERE ID=", int.Parse(this.string_1) }));
                        str3 = "2";
                    }
                    catch
                    {
                        if (num5 > 10)
                        {
                            str3 = "2";
                            MessageBox.Show("پردازش انجام نشد-مجددا سعی نمایید");
                            return;
                        }
                    }
                }
                while (str3 == "1");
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
                string str8 = "ثبت و ویرایش خدمات جدید برای سفارش شماره " + this.string_1;
                new Class2().method_1("insert into Computer1 (Text1, Number1, Text2, Text3, Richtext1) VALUES (N'" + Class1.string_9 + "', N'" + Class1.string_15 + "', N'" + str6 + "', N'" + str7 + "', N'" + str8 + "' )");
                MessageBox.Show("ثبت خدمات جدید انجام شد");
                base.Close();
            }
            catch
            {
                MessageBox.Show("ثبت انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_sbtsnewserv_FormClosing(object sender, FormClosingEventArgs e)
        {
        }

        private void Frm_sbtsnewserv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_sbtsnewserv_Load(object sender, EventArgs e)
        {
            try
            {
                this.string_3 = this.class2_0.method_5("SELECT id FROM Settype where Setname=N'" + this.string_0 + "'").ToString();
                this.serviceinfoTableAdapter_0.Fill(this.databaseDataSet_0.Serviceinfo);
                this.bindingSource_0.Filter = string.Format("Settype LIKE '" + this.string_3 + "' ", new object[0]);
                this.txt_hazineh.Text = "0";
                this.txt_oldserv.Text = this.string_2;
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای پردازش اطلاعات19654014");
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_sbtsnewserv));
            this.grpbox_Services = new GroupBox();
            this.service_listview = new RadListView();
            this.bindingSource_0 = new BindingSource(this.icontainer_0);
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.savelabel1 = new Label();
            this.savelabel2 = new Label();
            this.savelabel3 = new Label();
            this.savelabel1_1 = new StiReportDataSource("savelabel1", this.savelabel1);
            this.savelabel2_1 = new StiReportDataSource("savelabel2", this.savelabel2);
            this.savelabel3_1 = new StiReportDataSource("savelabel3", this.savelabel3);
            this.savelabel2_2 = new StiReportDataSource("savelabel2", this.savelabel2);
            this.btn_Sbt = new RadButton();
            this.btn_Enseraf = new RadButton();
            this.groupBox4 = new GroupBox();
            this.txt_hazineh = new TextBox();
            this.label13 = new Label();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_1 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_2 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_3 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_4 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_5 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_6 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.serviceinfoTableAdapter_0 = new ServiceinfoTableAdapter();
            this.DatabaseDataSet_7 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_8 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_9 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_10 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_11 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_12 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.DatabaseDataSet_13 = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.groupBox1 = new GroupBox();
            this.txt_oldserv = new TextBox();
            this.labelX2 = new LabelX();
            this.grpbox_Services.SuspendLayout();
            this.service_listview.BeginInit();
            ((ISupportInitialize) this.bindingSource_0).BeginInit();
            this.databaseDataSet_0.BeginInit();
            this.btn_Sbt.BeginInit();
            this.btn_Enseraf.BeginInit();
            this.groupBox4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            base.SuspendLayout();
            this.grpbox_Services.Controls.Add(this.service_listview);
            this.grpbox_Services.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.grpbox_Services.ForeColor = Color.Blue;
            this.grpbox_Services.Location = new Point(6, 170);
            this.grpbox_Services.Name = "grpbox_Services";
            this.grpbox_Services.Size = new Size(0x26b, 0xe2);
            this.grpbox_Services.TabIndex = 14;
            this.grpbox_Services.TabStop = false;
            this.grpbox_Services.Text = "انتخاب خدمات";
            this.service_listview.AllowColumnReorder = false;
            this.service_listview.AllowColumnResize = false;
            this.service_listview.AllowEdit = false;
            this.service_listview.AllowRemove = false;
            this.service_listview.DataSource = this.bindingSource_0;
            this.service_listview.DisplayMember = "Otherservices";
            this.service_listview.Font = new Font("B Koodak", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.service_listview.ForeColor = Color.Black;
            this.service_listview.FullRowSelect = false;
            this.service_listview.ItemSize = new Size(250, 0x19);
            this.service_listview.ItemSpacing = 1;
            this.service_listview.Location = new Point(8, 0x16);
            this.service_listview.Name = "service_listview";
            this.service_listview.SelectLastAddedItem = false;
            this.service_listview.ShowCheckBoxes = true;
            this.service_listview.ShowColumnHeaders = false;
            this.service_listview.Size = new Size(0x25a, 0xc6);
            this.service_listview.TabIndex = 15;
            this.service_listview.ThemeName = "ControlDefault";
            this.service_listview.ValueMember = "Otherservices";
            this.service_listview.ViewType = ListViewType.IconsView;
            this.service_listview.SelectedItemChanged += new EventHandler(this.service_listview_SelectedItemChanged);
            this.service_listview.ItemMouseClick += new ListViewItemEventHandler(this.service_listview_ItemMouseClick);
            this.service_listview.ItemCheckedChanged += new ListViewItemEventHandler(this.service_listview_ItemCheckedChanged);
            this.service_listview.Leave += new EventHandler(this.service_listview_Leave);
            this.bindingSource_0.DataMember = "Serviceinfo";
            this.bindingSource_0.DataSource = this.databaseDataSet_0;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.savelabel1.AutoSize = true;
            this.savelabel1.Location = new Point(0xb6, 0x2e5);
            this.savelabel1.Name = "savelabel1";
            this.savelabel1.Size = new Size(0, 13);
            this.savelabel1.TabIndex = 3;
            this.savelabel2.AutoSize = true;
            this.savelabel2.Location = new Point(0x165, 0x2e5);
            this.savelabel2.Name = "savelabel2";
            this.savelabel2.Size = new Size(0, 13);
            this.savelabel2.TabIndex = 4;
            this.savelabel3.AutoSize = true;
            this.savelabel3.Location = new Point(0x214, 0x2e5);
            this.savelabel3.Name = "savelabel3";
            this.savelabel3.Size = new Size(0, 13);
            this.savelabel3.TabIndex = 5;
            this.savelabel1_1.Item = this.savelabel1;
            this.savelabel1_1.Name = "savelabel1";
            this.savelabel2_1.Item = this.savelabel2;
            this.savelabel2_1.Name = "savelabel2";
            this.savelabel3_1.Item = this.savelabel3;
            this.savelabel3_1.Name = "savelabel3";
            this.savelabel2_2.Item = this.savelabel2;
            this.savelabel2_2.Name = "savelabel2";
            this.btn_Sbt.Cursor = Cursors.Hand;
            this.btn_Sbt.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Sbt.Location = new Point(0x143, 0x1d2);
            this.btn_Sbt.Name = "btn_Sbt";
            this.btn_Sbt.Size = new Size(0x53, 0x1f);
            this.btn_Sbt.TabIndex = 0x23;
            this.btn_Sbt.Text = "ثبت";
            this.btn_Sbt.Click += new EventHandler(this.btn_Sbt_Click);
            this.btn_Enseraf.Cursor = Cursors.Hand;
            this.btn_Enseraf.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Enseraf.Location = new Point(0xe7, 0x1d2);
            this.btn_Enseraf.Name = "btn_Enseraf";
            this.btn_Enseraf.Size = new Size(0x53, 0x1f);
            this.btn_Enseraf.TabIndex = 0x24;
            this.btn_Enseraf.Text = "انصراف";
            this.btn_Enseraf.Click += new EventHandler(this.btn_Enseraf_Click);
            this.groupBox4.Controls.Add(this.txt_hazineh);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox4.ForeColor = Color.Purple;
            this.groupBox4.Location = new Point(6, 0x18d);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new Size(0x26b, 0x3e);
            this.groupBox4.TabIndex = 0x16;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "جمع هزینه خدمات:";
            this.txt_hazineh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hazineh.Location = new Point(0x33, 0x16);
            this.txt_hazineh.Name = "txt_hazineh";
            this.txt_hazineh.ReadOnly = true;
            this.txt_hazineh.Size = new Size(0x102, 30);
            this.txt_hazineh.TabIndex = 0x17;
            this.txt_hazineh.TabStop = false;
            this.txt_hazineh.Text = "0";
            this.txt_hazineh.TextAlign = HorizontalAlignment.Center;
            this.txt_hazineh.TextChanged += new EventHandler(this.txt_hazineh_TextChanged);
            this.txt_hazineh.KeyPress += new KeyPressEventHandler(this.txt_hazineh_KeyPress);
            this.label13.AutoSize = true;
            this.label13.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(11, 0x18);
            this.label13.Name = "label13";
            this.label13.Size = new Size(0x22, 0x18);
            this.label13.TabIndex = 20;
            this.label13.Text = "ریال";
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.DatabaseDataSet_1.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_1.Name = "DatabaseDataSet";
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
            this.serviceinfoTableAdapter_0.ClearBeforeFill = true;
            this.DatabaseDataSet_7.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_7.Name = "DatabaseDataSet";
            this.DatabaseDataSet_8.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_8.Name = "DatabaseDataSet";
            this.DatabaseDataSet_9.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_9.Name = "DatabaseDataSet";
            this.DatabaseDataSet_10.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_10.Name = "DatabaseDataSet";
            this.DatabaseDataSet_11.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_11.Name = "DatabaseDataSet";
            this.DatabaseDataSet_12.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_12.Name = "DatabaseDataSet";
            this.DatabaseDataSet_13.Item = this.databaseDataSet_0;
            this.DatabaseDataSet_13.Name = "DatabaseDataSet";
            this.groupBox1.Controls.Add(this.txt_oldserv);
            this.groupBox1.Controls.Add(this.labelX2);
            this.groupBox1.Font = new Font("B Mitra", 9.7f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.ForeColor = Color.Purple;
            this.groupBox1.Location = new Point(6, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(0x26b, 0x9e);
            this.groupBox1.TabIndex = 0x38;
            this.groupBox1.TabStop = false;
            this.txt_oldserv.BackColor = Color.PaleTurquoise;
            this.txt_oldserv.Font = new Font("B Yekan", 11f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.txt_oldserv.ForeColor = Color.Black;
            this.txt_oldserv.Location = new Point(14, 0x61);
            this.txt_oldserv.Multiline = true;
            this.txt_oldserv.Name = "txt_oldserv";
            this.txt_oldserv.ReadOnly = true;
            this.txt_oldserv.Size = new Size(590, 0x37);
            this.txt_oldserv.TabIndex = 0x38;
            this.labelX2.BackgroundStyle.BorderBottom = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderBottomColor = Color.Thistle;
            this.labelX2.BackgroundStyle.BorderBottomWidth = 1;
            this.labelX2.BackgroundStyle.BorderColor = Color.Thistle;
            this.labelX2.BackgroundStyle.BorderLeft = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderLeftColor = Color.Thistle;
            this.labelX2.BackgroundStyle.BorderLeftWidth = 1;
            this.labelX2.BackgroundStyle.BorderRight = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderRightColor = Color.Thistle;
            this.labelX2.BackgroundStyle.BorderRightWidth = 1;
            this.labelX2.BackgroundStyle.BorderTop = eStyleBorderType.Dash;
            this.labelX2.BackgroundStyle.BorderTopColor = Color.Thistle;
            this.labelX2.BackgroundStyle.BorderTopWidth = 1;
            this.labelX2.BackgroundStyle.CornerType = eCornerType.Square;
            this.labelX2.Font = new Font("B Yekan", 10.1f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.labelX2.ForeColor = Color.Crimson;
            this.labelX2.Location = new Point(14, 0x19);
            this.labelX2.Name = "labelX2";
            this.labelX2.Size = new Size(590, 0x42);
            this.labelX2.TabIndex = 0x36;
            this.labelX2.Text = "توجه کنید که تمامی خدماتی که قبلا اضافه نموده اید و در کادر زیر قابل مشاهده است از این سفارش حذف خواهند شد. در صورت نیاز باید مجددا این خدمات را در قسمت انتخاب خدمات علامت بزنید.";
            this.labelX2.TextAlignment = StringAlignment.Center;
            this.labelX2.WordWrap = true;
            base.AutoScaleDimensions = new SizeF(7f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x278, 0x1f8);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.groupBox4);
            base.Controls.Add(this.btn_Enseraf);
            base.Controls.Add(this.btn_Sbt);
            base.Controls.Add(this.savelabel3);
            base.Controls.Add(this.grpbox_Services);
            base.Controls.Add(this.savelabel2);
            base.Controls.Add(this.savelabel1);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.MinimizeBox = false;
            base.Name = "Frm_sbtsnewserv";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ثبت خدمات جدید";
            base.FormClosing += new FormClosingEventHandler(this.Frm_sbtsnewserv_FormClosing);
            base.Load += new EventHandler(this.Frm_sbtsnewserv_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_sbtsnewserv_KeyDown);
            this.grpbox_Services.ResumeLayout(false);
            this.service_listview.EndInit();
            ((ISupportInitialize) this.bindingSource_0).EndInit();
            this.databaseDataSet_0.EndInit();
            this.btn_Sbt.EndInit();
            this.btn_Enseraf.EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void service_listview_ItemCheckedChanged(object sender, ListViewItemEventArgs e)
        {
            try
            {
                this.double_0 = 0.0;
                int num = int.Parse(this.class2_0.method_5("SELECT id FROM Settype where Setname= N'" + this.string_0 + "'"));
                for (int i = 0; i < this.service_listview.Items.Count; i++)
                {
                    if (this.service_listview.Items[i].CheckState == ToggleState.On)
                    {
                        this.string_4 = this.service_listview.Items[i].Text;
                        string str = this.class2_0.method_5(string.Concat(new object[] { "SELECT Amount FROM Serviceinfo where Otherservices= N'", this.string_4, "'And Settype= N'", num, "' " }));
                        this.double_0 += Convert.ToDouble(str);
                    }
                }
                this.txt_hazineh.Text = this.double_0.ToString();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در پردازش اطلاعات130031");
            }
        }

        private void service_listview_ItemMouseClick(object sender, ListViewItemEventArgs e)
        {
            this.service_listview.Items[this.service_listview.SelectedIndex].CheckState = (this.service_listview.Items[this.service_listview.SelectedIndex].CheckState == ToggleState.On) ? ToggleState.Off : ToggleState.On;
        }

        private void service_listview_Leave(object sender, EventArgs e)
        {
            try
            {
                this.service_listview.SelectedItems.Clear();
            }
            catch
            {
            }
        }

        private void service_listview_SelectedItemChanged(object sender, EventArgs e)
        {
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

        public string Dataidorder
        {
            get
            {
                return this.string_1;
            }
            set
            {
                this.string_1 = value;
            }
        }

        public string Dataoldservice
        {
            get
            {
                return this.string_2;
            }
            set
            {
                this.string_2 = value;
            }
        }

        public string Datasettype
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
    }
}

