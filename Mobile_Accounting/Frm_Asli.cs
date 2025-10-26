namespace Mobile_Accounting
{
    using AMS.Profile;
    using PARSGREEN.API_ProfileService;
    using Shell32;
    using Stimulsoft.Report.Design;
    using System;
    using System.ComponentModel;
    using System.Data;
    using System.Data.Common;
    using System.Data.SqlClient;
    using System.Diagnostics;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Net;
    using System.Net.Security;
    using System.Runtime.CompilerServices;
    using System.Security.Cryptography.X509Certificates;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;
    using TakHesab;
    using TakHesab.Properties;
    using TakHesab.SMSService;

    public class Frm_Asli : Form
    {
        private BackgroundWorker backgroundWorker_0;
        private bool bool_0;
        private Button btncheck;
        private Class2 class2_0;
        private StiReportDataSource DatabaseDataSet;
        private TakHesab.DatabaseDataSet databaseDataSet_0;
        private DateTime dateTime_0;
        private DateTime dateTime_1;
        private IContainer icontainer_0;
        private int int_0;
        private int int_1;
        private int int_2;
        private int int_3;
        private Label label_update;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lbl_currentuser;
        private Label lbl_Maxorderid;
        private Label lbl_Tarikh;
        private Label lblcheck;
        private Label lblcheck1;
        private Label lblcheck2;
        private BackgroundWorker lrJrAuadUiV;
        private ToolStripSeparator MdrrstuUdhy;
        private MenuStrip menuStrip1;
        private OpenFileDialog openFileDialog_0;
        private OpenFileDialog openFileDialog_1;
        private ToolStripMenuItem oqorAaiGmLB;
        private PictureBox pic_SbtSefaresh;
        private PictureBox pic_SbtTahvil;
        private PictureBox pic_SbtTamir;
        private PictureBox pic_Search;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private Process process_0;
        private ProgressBar progressBar1;
        [CompilerGenerated]
        private static RemoteCertificateValidationCallback remoteCertificateValidationCallback_0;
        private SaveFileDialog saveFileDialog_0;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private Button swRrimoXacA;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Timer timer_0;
        private ToolStripMenuItem toolStripMenuItem_0;
        private ToolStripMenuItem toolStripMenuItem_1;
        private ToolStripMenuItem toolStripMenuItem_10;
        private ToolStripMenuItem toolStripMenuItem_11;
        private ToolStripMenuItem toolStripMenuItem_12;
        private ToolStripMenuItem toolStripMenuItem_13;
        private ToolStripMenuItem toolStripMenuItem_14;
        private ToolStripMenuItem toolStripMenuItem_15;
        private ToolStripMenuItem toolStripMenuItem_16;
        private ToolStripMenuItem toolStripMenuItem_17;
        private ToolStripMenuItem toolStripMenuItem_18;
        private ToolStripMenuItem toolStripMenuItem_19;
        private ToolStripMenuItem toolStripMenuItem_2;
        private ToolStripMenuItem toolStripMenuItem_20;
        private ToolStripMenuItem toolStripMenuItem_21;
        private ToolStripMenuItem toolStripMenuItem_22;
        private ToolStripMenuItem toolStripMenuItem_23;
        private ToolStripMenuItem toolStripMenuItem_24;
        private ToolStripMenuItem toolStripMenuItem_25;
        private ToolStripMenuItem toolStripMenuItem_26;
        private ToolStripMenuItem toolStripMenuItem_27;
        private ToolStripMenuItem toolStripMenuItem_28;
        private ToolStripMenuItem toolStripMenuItem_29;
        private ToolStripMenuItem toolStripMenuItem_3;
        private ToolStripMenuItem toolStripMenuItem_30;
        private ToolStripMenuItem toolStripMenuItem_31;
        private ToolStripMenuItem toolStripMenuItem_32;
        private ToolStripMenuItem toolStripMenuItem_33;
        private ToolStripMenuItem toolStripMenuItem_34;
        private ToolStripMenuItem toolStripMenuItem_35;
        private ToolStripMenuItem toolStripMenuItem_36;
        private ToolStripMenuItem toolStripMenuItem_37;
        private ToolStripMenuItem toolStripMenuItem_38;
        private ToolStripMenuItem toolStripMenuItem_39;
        private ToolStripMenuItem toolStripMenuItem_4;
        private ToolStripMenuItem toolStripMenuItem_40;
        private ToolStripMenuItem toolStripMenuItem_41;
        private ToolStripMenuItem toolStripMenuItem_42;
        private ToolStripMenuItem toolStripMenuItem_43;
        private ToolStripMenuItem toolStripMenuItem_44;
        private ToolStripMenuItem toolStripMenuItem_45;
        private ToolStripMenuItem toolStripMenuItem_46;
        private ToolStripMenuItem toolStripMenuItem_47;
        private ToolStripMenuItem toolStripMenuItem_48;
        private ToolStripMenuItem toolStripMenuItem_49;
        private ToolStripMenuItem toolStripMenuItem_5;
        private ToolStripMenuItem toolStripMenuItem_50;
        private ToolStripMenuItem toolStripMenuItem_51;
        private ToolStripMenuItem toolStripMenuItem_52;
        private ToolStripMenuItem toolStripMenuItem_53;
        private ToolStripMenuItem toolStripMenuItem_54;
        private ToolStripMenuItem toolStripMenuItem_55;
        private ToolStripMenuItem toolStripMenuItem_56;
        private ToolStripMenuItem toolStripMenuItem_57;
        private ToolStripMenuItem toolStripMenuItem_58;
        private ToolStripMenuItem toolStripMenuItem_59;
        private ToolStripMenuItem toolStripMenuItem_6;
        private ToolStripMenuItem toolStripMenuItem_60;
        private ToolStripMenuItem toolStripMenuItem_61;
        private ToolStripMenuItem toolStripMenuItem_62;
        private ToolStripMenuItem toolStripMenuItem_63;
        private ToolStripMenuItem toolStripMenuItem_64;
        private ToolStripMenuItem toolStripMenuItem_65;
        private ToolStripMenuItem toolStripMenuItem_66;
        private ToolStripMenuItem toolStripMenuItem_67;
        private ToolStripMenuItem toolStripMenuItem_68;
        private ToolStripMenuItem toolStripMenuItem_69;
        private ToolStripMenuItem toolStripMenuItem_7;
        private ToolStripMenuItem toolStripMenuItem_70;
        private ToolStripMenuItem toolStripMenuItem_71;
        private ToolStripMenuItem toolStripMenuItem_72;
        private ToolStripMenuItem toolStripMenuItem_8;
        private ToolStripMenuItem toolStripMenuItem_9;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripSeparator toolStripSeparator10;
        private ToolStripSeparator toolStripSeparator11;
        private ToolStripSeparator toolStripSeparator12;
        private ToolStripSeparator toolStripSeparator13;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripSeparator toolStripSeparator7;
        private ToolStripSeparator toolStripSeparator8;
        private TextBox txtcheck;
        private TextBox txtcheck1;
        private ToolStripMenuItem vGersIlkbPX;
        private WebClient webClient_0;

        public Frm_Asli()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.process_0 = new Process();
            this.webClient_0 = new WebClient();
            this.string_9 = "";
            this.string_10 = "";
            this.string_11 = "NO";
            if (Class1.string_10 != "14")
            {
                Application.Exit();
            }
            else
            {
                try
                {
                    string str = "1";
                    do
                    {
                        try
                        {
                            this.string_4 = this.class2_0.method_5("SELECT MAX(ID) FROM Orders");
                            str = "2";
                        }
                        catch
                        {
                            str = "2";
                        }
                    }
                    while (str == "1");
                    PersianCalendar calendar = new PersianCalendar();
                    string str2 = "";
                    string str3 = "";
                    this.int_1 = calendar.GetMonth(DateTime.Now);
                    this.int_0 = calendar.GetDayOfMonth(DateTime.Now);
                    if (this.int_1 < 10)
                    {
                        str2 = "0";
                    }
                    if (this.int_0 < 10)
                    {
                        str3 = "0";
                    }
                    this.string_5 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str2, calendar.GetMonth(DateTime.Now), "/", str3, calendar.GetDayOfMonth(DateTime.Now) });
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str4 = "1";
                    do
                    {
                        try
                        {
                            this.string_0 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            this.string_1 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 < '" + this.string_5 + "'  ");
                            this.string_2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            this.string_3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            str4 = "2";
                        }
                    }
                    while (str4 == "1");
                }
                catch
                {
                }
                new Frm_Login().ShowDialog();
                Class10.frm_Hide_0.ShowDialog();
                if (Class1.iAtpBduGw != "no")
                {
                    this.string_8 = "1";
                    if (Class1.string_0 == "1")
                    {
                        Class1.string_0 = "";
                    }
                    string str5 = "";
                    try
                    {
                        str5 = this.class2_0.method_5("SELECT Text1 FROM Shop where ID = 1");
                    }
                    catch
                    {
                        str5 = "";
                    }
                    if (str5 == "")
                    {
                        Class13.Class14 class2 = new Class13.Class14();
                        if ((this.string_4 == "") | (this.string_4 == null))
                        {
                            this.string_4 = "0";
                        }
                        class2.method_0("update Shop set Text1='" + this.string_4 + "' WHERE ID= 1 ");
                    }
                    try
                    {
                        bool flag = false;
                        try
                        {
                            flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick5 FROM ZTabel1 where ID = 1"));
                        }
                        catch
                        {
                            flag = false;
                        }
                        if (flag)
                        {
                            try
                            {
                                this.process_0.StartInfo.FileName = "AutoAnswer.exe";
                                this.process_0.StartInfo.Arguments = "\"" + Class3.string_1 + "\"  ";
                                this.process_0.Start();
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message);
                            }
                        }
                    }
                    catch
                    {
                    }
                    this.InitializeComponent();
                }
            }
        }

        private void backgroundWorker_0_DoWork(object sender, DoWorkEventArgs e)
        {
            if (System.IO.File.Exists(Path.GetTempPath() + this.string_9))
            {
                this.UnZip(Path.GetTempPath() + this.string_9, Application.StartupPath);
            }
            else
            {
                MessageBox.Show("فایل دریافت نشد");
                this.int_3 = 1;
            }
        }

        private void backgroundWorker_0_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (this.int_3 == 0)
            {
                this.progressBar1.Value = 100;
                if (System.IO.File.Exists(Path.GetTempPath() + this.string_9))
                {
                    System.IO.File.Delete(Path.GetTempPath() + this.string_9);
                }
                this.progressBar1.Visible = false;
                this.int_2 = 1;
                this.Refresh();
                base.Close();
            }
        }

        private void btncheck_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SearchCheck().ShowDialog();
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "1";
                    int num = 0;
                    do
                    {
                        try
                        {
                            num++;
                            str = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            if (num > 10)
                            {
                                str4 = "2";
                            }
                        }
                    }
                    while (str4 == "1");
                    this.txtcheck.Text = str.ToString();
                    this.txtcheck1.Text = str2.ToString();
                    int num2 = Convert.ToInt32(str);
                    int num3 = Convert.ToInt32(str2);
                    int num4 = Convert.ToInt32(str3);
                    if (num2 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num3 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num2 > 0)
                        {
                            this.txtcheck1.Text = str.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num2 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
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

        private void Frm_Asli_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason != CloseReason.WindowsShutDown)
            {
                if (base.DialogResult == DialogResult.Cancel)
                {
                    if (Class1.string_6 == "1")
                    {
                        this.string_8 = "0";
                    }
                    if (this.string_8 == "1")
                    {
                        BackupClose close2 = new BackupClose {
                            updatecheck1 = this.int_2
                        };
                        close2.ShowDialog();
                        if (Class1.string_13 == "1")
                        {
                            this.int_2 = 0;
                            e.Cancel = true;
                            Class1.string_13 = "0";
                        }
                        if (this.int_2 == 1)
                        {
                            try
                            {
                                Process.Start(Application.StartupPath + @"\Update.exe");
                            }
                            catch (Exception exception)
                            {
                                MessageBox.Show(exception.Message);
                            }
                        }
                    }
                    try
                    {
                        this.Cursor = Cursors.Default;
                    }
                    catch
                    {
                    }
                }
                try
                {
                    this.process_0.Kill();
                }
                catch
                {
                }
            }
        }

        private void Frm_Asli_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
            if (e.KeyCode == Keys.F1)
            {
                new Frm_SbtSefaresh().ShowDialog();
                string str = "1";
                int num = 0;
                string str2 = "";
                do
                {
                    try
                    {
                        num++;
                        str2 = this.class2_0.method_5("SELECT MAX(ID) FROM Orders");
                        str = "2";
                    }
                    catch
                    {
                        if (num > 10)
                        {
                            str = "2";
                        }
                    }
                }
                while (str == "1");
                this.lbl_Maxorderid.Text = str2;
            }
            if (e.KeyCode == Keys.F2)
            {
                try
                {
                    string str3 = "";
                    try
                    {
                        str3 = this.class2_0.method_5("SELECT MAX(id) FROM Repairman");
                    }
                    catch
                    {
                        str3 = "";
                    }
                    if (str3 == "")
                    {
                        MessageBox.Show("لطفا قبل از ثبت تعمیر اقدامات زیر را انجام دهید:\r\n1-ثبت تعمیرکار ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    else
                    {
                        new Frm_SbtTamir().ShowDialog();
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "در هنگام نمایش فرم ثبت تعمیر خطایی رخ داده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
            }
            if (e.KeyCode == Keys.F3)
            {
                new Frm_SbtTahvil().ShowDialog();
            }
            if (e.KeyCode == Keys.F5)
            {
                new Frm_SearchOrder1().ShowDialog();
            }
            if ((e.KeyCode == Keys.F4) && e.Alt)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.F10)
            {
                new Frm_Fastservice1().ShowDialog();
            }
            if (e.KeyCode == Keys.F11)
            {
                new Frm_SearchFastserv().ShowDialog();
            }
        }

        private void Frm_Asli_Leave(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SbtTahvil().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void Frm_Asli_Load(object sender, EventArgs e)
        {
            if (Class1.string_8 != "1")
            {
                this.toolStripMenuItem_29.Visible = false;
                this.toolStripMenuItem_31.Visible = false;
                this.toolStripMenuItem_35.Visible = false;
                this.toolStripMenuItem_39.Visible = false;
                this.toolStripMenuItem_42.Visible = false;
                this.toolStripMenuItem_44.Visible = false;
                this.toolStripMenuItem_46.Visible = false;
                this.toolStripMenuItem_47.Visible = false;
                this.toolStripSeparator10.Visible = false;
                this.toolStripMenuItem_53.Visible = true;
            }
            this.lbl_currentuser.Text = "کاربر وارد شده: " + Class1.string_9;
            try
            {
                try
                {
                    string filename = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Background", "BGpic").ToString();
                    this.pictureBox1.Image = Image.FromFile(filename);
                }
                catch
                {
                    this.pictureBox1.Image = Image.FromFile(Application.StartupPath + @"\DefaultPic.jpg");
                }
                this.lbl_Maxorderid.Text = this.string_4;
                this.lbl_Tarikh.Text = this.string_5;
                try
                {
                    this.txtcheck.Text = this.string_0.ToString();
                    this.txtcheck1.Text = this.string_2.ToString();
                    int num = Convert.ToInt32(this.string_0);
                    int num2 = Convert.ToInt32(this.string_2);
                    int num3 = Convert.ToInt32(this.string_3);
                    int num4 = Convert.ToInt32(this.string_1);
                    if (num4 > 0)
                    {
                        MessageBox.Show("  تاریخ سررسید" + num4 + "  عدد از چک های شما گذشته است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num > 0)
                        {
                            this.txtcheck1.Text = this.string_0.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num2 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + this.string_3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Interval = 700;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            bool flag = false;
            try
            {
                flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick2 FROM Shop where id = 1 "));
            }
            catch
            {
                flag = false;
            }
            if (flag)
            {
                Class10.frm_SearchO3Left_0.ShowDialog();
            }
            if (!this.lrJrAuadUiV.IsBusy)
            {
                this.lrJrAuadUiV.RunWorkerAsync();
            }
            if (Class1.bool_1)
            {
                this.label8.Visible = true;
            }
        }

        private void InitializeComponent()
        {
            this.icontainer_0 = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_Asli));
            this.tableLayoutPanel1 = new TableLayoutPanel();
            this.pictureBox4 = new PictureBox();
            this.pic_SbtSefaresh = new PictureBox();
            this.pictureBox3 = new PictureBox();
            this.pictureBox2 = new PictureBox();
            this.pic_Search = new PictureBox();
            this.pic_SbtTahvil = new PictureBox();
            this.pic_SbtTamir = new PictureBox();
            this.lbl_Tarikh = new Label();
            this.openFileDialog_0 = new OpenFileDialog();
            this.saveFileDialog_0 = new SaveFileDialog();
            this.tableLayoutPanel2 = new TableLayoutPanel();
            this.pictureBox1 = new PictureBox();
            this.lblcheck2 = new Label();
            this.swRrimoXacA = new Button();
            this.txtcheck1 = new TextBox();
            this.lblcheck1 = new Label();
            this.btncheck = new Button();
            this.lblcheck = new Label();
            this.txtcheck = new TextBox();
            this.timer_0 = new System.Windows.Forms.Timer(this.icontainer_0);
            this.label1 = new Label();
            this.lbl_Maxorderid = new Label();
            this.openFileDialog_1 = new OpenFileDialog();
            this.toolStripMenuItem_0 = new ToolStripMenuItem();
            this.toolStripMenuItem_1 = new ToolStripMenuItem();
            this.toolStripMenuItem_2 = new ToolStripMenuItem();
            this.toolStripMenuItem_55 = new ToolStripMenuItem();
            this.toolStripSeparator1 = new ToolStripSeparator();
            this.toolStripMenuItem_3 = new ToolStripMenuItem();
            this.toolStripMenuItem_4 = new ToolStripMenuItem();
            this.toolStripMenuItem_5 = new ToolStripMenuItem();
            this.toolStripMenuItem_6 = new ToolStripMenuItem();
            this.toolStripMenuItem_7 = new ToolStripMenuItem();
            this.toolStripMenuItem_8 = new ToolStripMenuItem();
            this.toolStripMenuItem_9 = new ToolStripMenuItem();
            this.MdrrstuUdhy = new ToolStripSeparator();
            this.toolStripMenuItem_10 = new ToolStripMenuItem();
            this.toolStripSeparator3 = new ToolStripSeparator();
            this.toolStripMenuItem_11 = new ToolStripMenuItem();
            this.toolStripMenuItem_12 = new ToolStripMenuItem();
            this.toolStripMenuItem_13 = new ToolStripMenuItem();
            this.toolStripMenuItem_14 = new ToolStripMenuItem();
            this.toolStripMenuItem_15 = new ToolStripMenuItem();
            this.toolStripSeparator4 = new ToolStripSeparator();
            this.toolStripMenuItem_16 = new ToolStripMenuItem();
            this.toolStripMenuItem_17 = new ToolStripMenuItem();
            this.toolStripMenuItem_18 = new ToolStripMenuItem();
            this.toolStripSeparator2 = new ToolStripSeparator();
            this.toolStripMenuItem_19 = new ToolStripMenuItem();
            this.toolStripMenuItem_62 = new ToolStripMenuItem();
            this.toolStripMenuItem_70 = new ToolStripMenuItem();
            this.toolStripMenuItem_20 = new ToolStripMenuItem();
            this.toolStripMenuItem_21 = new ToolStripMenuItem();
            this.toolStripMenuItem_22 = new ToolStripMenuItem();
            this.toolStripSeparator5 = new ToolStripSeparator();
            this.toolStripMenuItem_23 = new ToolStripMenuItem();
            this.toolStripMenuItem_24 = new ToolStripMenuItem();
            this.toolStripSeparator6 = new ToolStripSeparator();
            this.toolStripMenuItem_25 = new ToolStripMenuItem();
            this.toolStripMenuItem_66 = new ToolStripMenuItem();
            this.toolStripMenuItem_67 = new ToolStripMenuItem();
            this.toolStripMenuItem_68 = new ToolStripMenuItem();
            this.oqorAaiGmLB = new ToolStripMenuItem();
            this.toolStripMenuItem_26 = new ToolStripMenuItem();
            this.vGersIlkbPX = new ToolStripMenuItem();
            this.toolStripSeparator7 = new ToolStripSeparator();
            this.toolStripMenuItem_27 = new ToolStripMenuItem();
            this.toolStripMenuItem_28 = new ToolStripMenuItem();
            this.toolStripSeparator8 = new ToolStripSeparator();
            this.toolStripMenuItem_29 = new ToolStripMenuItem();
            this.toolStripMenuItem_30 = new ToolStripMenuItem();
            this.toolStripSeparator13 = new ToolStripSeparator();
            this.toolStripMenuItem_63 = new ToolStripMenuItem();
            this.toolStripMenuItem_31 = new ToolStripMenuItem();
            this.toolStripMenuItem_32 = new ToolStripMenuItem();
            this.toolStripMenuItem_33 = new ToolStripMenuItem();
            this.toolStripMenuItem_34 = new ToolStripMenuItem();
            this.toolStripMenuItem_35 = new ToolStripMenuItem();
            this.toolStripMenuItem_36 = new ToolStripMenuItem();
            this.toolStripMenuItem_37 = new ToolStripMenuItem();
            this.toolStripMenuItem_54 = new ToolStripMenuItem();
            this.toolStripMenuItem_58 = new ToolStripMenuItem();
            this.toolStripMenuItem_38 = new ToolStripMenuItem();
            this.toolStripMenuItem_39 = new ToolStripMenuItem();
            this.toolStripMenuItem_40 = new ToolStripMenuItem();
            this.toolStripMenuItem_56 = new ToolStripMenuItem();
            this.toolStripMenuItem_57 = new ToolStripMenuItem();
            this.toolStripMenuItem_65 = new ToolStripMenuItem();
            this.toolStripMenuItem_64 = new ToolStripMenuItem();
            this.toolStripMenuItem_69 = new ToolStripMenuItem();
            this.toolStripMenuItem_41 = new ToolStripMenuItem();
            this.toolStripMenuItem_42 = new ToolStripMenuItem();
            this.toolStripMenuItem_59 = new ToolStripMenuItem();
            this.toolStripSeparator12 = new ToolStripSeparator();
            this.toolStripMenuItem_43 = new ToolStripMenuItem();
            this.toolStripMenuItem_60 = new ToolStripMenuItem();
            this.toolStripMenuItem_61 = new ToolStripMenuItem();
            this.toolStripMenuItem_44 = new ToolStripMenuItem();
            this.toolStripMenuItem_45 = new ToolStripMenuItem();
            this.toolStripSeparator10 = new ToolStripSeparator();
            this.toolStripMenuItem_53 = new ToolStripMenuItem();
            this.toolStripMenuItem_46 = new ToolStripMenuItem();
            this.toolStripMenuItem_47 = new ToolStripMenuItem();
            this.toolStripSeparator11 = new ToolStripSeparator();
            this.toolStripMenuItem_48 = new ToolStripMenuItem();
            this.toolStripMenuItem_49 = new ToolStripMenuItem();
            this.toolStripMenuItem_50 = new ToolStripMenuItem();
            this.toolStripMenuItem_51 = new ToolStripMenuItem();
            this.toolStripMenuItem_52 = new ToolStripMenuItem();
            this.toolStripMenuItem_71 = new ToolStripMenuItem();
            this.toolStripMenuItem_72 = new ToolStripMenuItem();
            this.menuStrip1 = new MenuStrip();
            this.lbl_currentuser = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.label6 = new Label();
            this.label7 = new Label();
            this.lrJrAuadUiV = new BackgroundWorker();
            this.label_update = new Label();
            this.backgroundWorker_0 = new BackgroundWorker();
            this.progressBar1 = new ProgressBar();
            this.databaseDataSet_0 = new TakHesab.DatabaseDataSet();
            this.DatabaseDataSet = new StiReportDataSource("DatabaseDataSet", this.databaseDataSet_0);
            this.label8 = new Label();
            this.tableLayoutPanel1.SuspendLayout();
            ((ISupportInitialize) this.pictureBox4).BeginInit();
            ((ISupportInitialize) this.pic_SbtSefaresh).BeginInit();
            ((ISupportInitialize) this.pictureBox3).BeginInit();
            ((ISupportInitialize) this.pictureBox2).BeginInit();
            ((ISupportInitialize) this.pic_Search).BeginInit();
            ((ISupportInitialize) this.pic_SbtTahvil).BeginInit();
            ((ISupportInitialize) this.pic_SbtTamir).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            ((ISupportInitialize) this.pictureBox1).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.databaseDataSet_0.BeginInit();
            base.SuspendLayout();
            this.tableLayoutPanel1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.tableLayoutPanel1.BackColor = Color.Lavender;
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 53f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 77f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 95f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 83f));
            this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20f));
            this.tableLayoutPanel1.Controls.Add(this.pictureBox4, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.pic_SbtSefaresh, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.pictureBox3, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.pictureBox2, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.pic_Search, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.pic_SbtTahvil, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.pic_SbtTamir, 2, 0);
            this.tableLayoutPanel1.Location = new Point(0x225, 0x2d);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new Padding(0, 2, 0, 0);
            this.tableLayoutPanel1.RightToLeft = RightToLeft.Yes;
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 58f));
            this.tableLayoutPanel1.Size = new Size(450, 60);
            this.tableLayoutPanel1.TabIndex = 5;
            this.pictureBox4.BackColor = Color.Transparent;
            this.pictureBox4.Cursor = Cursors.Hand;
            this.pictureBox4.Image = Resources.smethod_8();
            this.pictureBox4.Location = new Point(0x15a, 5);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new Size(0x2d, 0x2a);
            this.pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 0x1d;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new EventHandler(this.pictureBox4_Click);
            this.pictureBox4.MouseHover += new EventHandler(this.pictureBox4_MouseHover);
            this.pic_SbtSefaresh.BackColor = Color.Transparent;
            this.pic_SbtSefaresh.Cursor = Cursors.Hand;
            this.pic_SbtSefaresh.Image = Resources.smethod_1();
            this.pic_SbtSefaresh.Location = new Point(0x192, 5);
            this.pic_SbtSefaresh.Name = "pic_SbtSefaresh";
            this.pic_SbtSefaresh.Size = new Size(0x2d, 0x2a);
            this.pic_SbtSefaresh.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_SbtSefaresh.TabIndex = 1;
            this.pic_SbtSefaresh.TabStop = false;
            this.pic_SbtSefaresh.Click += new EventHandler(this.pic_SbtSefaresh_Click);
            this.pic_SbtSefaresh.MouseHover += new EventHandler(this.pic_SbtSefaresh_MouseHover);
            this.pictureBox3.BackColor = Color.Transparent;
            this.pictureBox3.Cursor = Cursors.Hand;
            this.pictureBox3.Image = Resources.smethod_20();
            this.pictureBox3.Location = new Point(5, 5);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new Size(50, 0x2a);
            this.pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox3.TabIndex = 0x1d;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new EventHandler(this.pictureBox3_Click);
            this.pictureBox3.MouseHover += new EventHandler(this.pictureBox3_MouseHover);
            this.pictureBox2.BackColor = Color.Transparent;
            this.pictureBox2.Cursor = Cursors.Hand;
            this.pictureBox2.Image = Resources.smethod_10();
            this.pictureBox2.Location = new Point(0x3f, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new Size(0x2f, 0x2a);
            this.pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0x19;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new EventHandler(this.pictureBox2_Click);
            this.pictureBox2.MouseHover += new EventHandler(this.pictureBox2_MouseHover);
            this.pic_Search.BackColor = Color.Transparent;
            this.pic_Search.Cursor = Cursors.Hand;
            this.pic_Search.Image = Resources.smethod_19();
            this.pic_Search.Location = new Point(0x98, 5);
            this.pic_Search.Name = "pic_Search";
            this.pic_Search.Size = new Size(0x35, 0x2a);
            this.pic_Search.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_Search.TabIndex = 4;
            this.pic_Search.TabStop = false;
            this.pic_Search.Click += new EventHandler(this.pic_Search_Click);
            this.pic_Search.MouseHover += new EventHandler(this.pic_Search_MouseHover);
            this.pic_SbtTahvil.BackColor = Color.Transparent;
            this.pic_SbtTahvil.Cursor = Cursors.Hand;
            this.pic_SbtTahvil.Image = Resources.smethod_7();
            this.pic_SbtTahvil.Location = new Point(0xd5, 5);
            this.pic_SbtTahvil.Name = "pic_SbtTahvil";
            this.pic_SbtTahvil.Size = new Size(0x45, 0x2a);
            this.pic_SbtTahvil.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_SbtTahvil.TabIndex = 3;
            this.pic_SbtTahvil.TabStop = false;
            this.pic_SbtTahvil.Click += new EventHandler(this.Frm_Asli_Leave);
            this.pic_SbtTahvil.MouseHover += new EventHandler(this.pic_SbtTahvil_MouseHover);
            this.pic_SbtTamir.BackColor = Color.Transparent;
            this.pic_SbtTamir.Cursor = Cursors.Hand;
            this.pic_SbtTamir.Image = Resources.smethod_18();
            this.pic_SbtTamir.Location = new Point(290, 5);
            this.pic_SbtTamir.Name = "pic_SbtTamir";
            this.pic_SbtTamir.Size = new Size(0x2d, 0x2a);
            this.pic_SbtTamir.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pic_SbtTamir.TabIndex = 2;
            this.pic_SbtTamir.TabStop = false;
            this.pic_SbtTamir.Click += new EventHandler(this.pic_SbtTamir_Click);
            this.pic_SbtTamir.MouseHover += new EventHandler(this.pic_SbtTamir_MouseHover);
            this.lbl_Tarikh.AutoSize = true;
            this.lbl_Tarikh.BackColor = SystemColors.Menu;
            this.lbl_Tarikh.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Tarikh.Location = new Point(12, 9);
            this.lbl_Tarikh.Name = "lbl_Tarikh";
            this.lbl_Tarikh.Size = new Size(0, 0x18);
            this.lbl_Tarikh.TabIndex = 6;
            this.openFileDialog_0.FileName = "openFileDialog1";
            this.tableLayoutPanel2.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            this.tableLayoutPanel2.Controls.Add(this.pictureBox1, 0, 0);
            this.tableLayoutPanel2.Location = new Point(0, 0x76);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
            this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 592f));
            this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 592f));
            this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 592f));
            this.tableLayoutPanel2.Size = new Size(0x3f0, 0x250);
            this.tableLayoutPanel2.TabIndex = 11;
            this.pictureBox1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Top;
            this.pictureBox1.Location = new Point(3, 3);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new Size(0x3ea, 0x24a);
            this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            this.lblcheck2.BackColor = Color.Lavender;
            this.lblcheck2.Cursor = Cursors.Hand;
            this.lblcheck2.Font = new Font("B Yekan", 9f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.lblcheck2.ForeColor = Color.Red;
            this.lblcheck2.Location = new Point(0x62, 0x5f);
            this.lblcheck2.Name = "lblcheck2";
            this.lblcheck2.Size = new Size(0xd7, 20);
            this.lblcheck2.TabIndex = 0x10;
            this.lblcheck2.Text = "تعداد چک هایی که فردا باید تسویه شوند";
            this.lblcheck2.TextAlign = ContentAlignment.TopCenter;
            this.lblcheck2.Visible = false;
            this.lblcheck2.Click += new EventHandler(this.lblcheck2_Click);
            this.lblcheck2.MouseEnter += new EventHandler(this.lblcheck2_MouseEnter);
            this.lblcheck2.MouseLeave += new EventHandler(this.lblcheck2_MouseLeave);
            this.swRrimoXacA.Cursor = Cursors.Hand;
            this.swRrimoXacA.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.swRrimoXacA.Location = new Point(4, 0x27);
            this.swRrimoXacA.Name = "btncheck1";
            this.swRrimoXacA.Size = new Size(0x3b, 0x1b);
            this.swRrimoXacA.TabIndex = 0x16;
            this.swRrimoXacA.Text = "مشاهده";
            this.swRrimoXacA.UseVisualStyleBackColor = true;
            this.swRrimoXacA.Visible = false;
            this.swRrimoXacA.Click += new EventHandler(this.swRrimoXacA_Click);
            this.txtcheck1.BackColor = Color.MistyRose;
            this.txtcheck1.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txtcheck1.ForeColor = Color.Black;
            this.txtcheck1.Location = new Point(0x43, 0x27);
            this.txtcheck1.Multiline = true;
            this.txtcheck1.Name = "txtcheck1";
            this.txtcheck1.ReadOnly = true;
            this.txtcheck1.RightToLeft = RightToLeft.Yes;
            this.txtcheck1.Size = new Size(0x42, 0x1b);
            this.txtcheck1.TabIndex = 0x15;
            this.txtcheck1.TabStop = false;
            this.txtcheck1.TextAlign = HorizontalAlignment.Center;
            this.txtcheck1.Visible = false;
            this.lblcheck1.BackColor = Color.Lavender;
            this.lblcheck1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lblcheck1.Location = new Point(0x85, 0x24);
            this.lblcheck1.Name = "lblcheck1";
            this.lblcheck1.Size = new Size(0xf8, 30);
            this.lblcheck1.TabIndex = 20;
            this.lblcheck1.Text = "تعداد چک هایی که باید فردا  وصول یا تسویه شوند";
            this.lblcheck1.TextAlign = ContentAlignment.MiddleLeft;
            this.lblcheck1.Visible = false;
            this.btncheck.Cursor = Cursors.Hand;
            this.btncheck.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.btncheck.Location = new Point(4, 0x43);
            this.btncheck.Name = "btncheck";
            this.btncheck.Size = new Size(0x3b, 0x1b);
            this.btncheck.TabIndex = 0x12;
            this.btncheck.Text = "مشاهده";
            this.btncheck.UseVisualStyleBackColor = true;
            this.btncheck.Visible = false;
            this.btncheck.Click += new EventHandler(this.btncheck_Click);
            this.lblcheck.BackColor = Color.Lavender;
            this.lblcheck.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lblcheck.Location = new Point(0x85, 0x40);
            this.lblcheck.Name = "lblcheck";
            this.lblcheck.Size = new Size(0x119, 30);
            this.lblcheck.TabIndex = 0x11;
            this.lblcheck.Text = "تعداد چک هایی که باید 2 روز  دیگر  وصول یا تسویه شوند";
            this.lblcheck.TextAlign = ContentAlignment.MiddleLeft;
            this.lblcheck.Visible = false;
            this.txtcheck.BackColor = Color.MistyRose;
            this.txtcheck.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txtcheck.ForeColor = Color.Black;
            this.txtcheck.Location = new Point(0x43, 0x43);
            this.txtcheck.Multiline = true;
            this.txtcheck.Name = "txtcheck";
            this.txtcheck.ReadOnly = true;
            this.txtcheck.RightToLeft = RightToLeft.Yes;
            this.txtcheck.Size = new Size(0x42, 0x1b);
            this.txtcheck.TabIndex = 0x13;
            this.txtcheck.TabStop = false;
            this.txtcheck.TextAlign = HorizontalAlignment.Center;
            this.txtcheck.Visible = false;
            this.timer_0.Tick += new EventHandler(this.timer_0_Tick);
            this.label1.BackColor = SystemColors.Menu;
            this.label1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label1.Location = new Point(0xf5, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0xa4, 0x15);
            this.label1.TabIndex = 0x17;
            this.label1.Text = "شماره آخرین سفارش ثبت شده:";
            this.lbl_Maxorderid.BackColor = SystemColors.Menu;
            this.lbl_Maxorderid.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Maxorderid.Location = new Point(0x7f, 8);
            this.lbl_Maxorderid.Name = "lbl_Maxorderid";
            this.lbl_Maxorderid.Size = new Size(0x73, 0x15);
            this.lbl_Maxorderid.TabIndex = 0x18;
            this.openFileDialog_1.FileName = "openFileDialog2";
            this.toolStripMenuItem_0.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_0.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_1, this.toolStripMenuItem_2, this.toolStripMenuItem_55, this.toolStripSeparator1, this.toolStripMenuItem_3, this.toolStripMenuItem_4 });
            this.toolStripMenuItem_0.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_0.Name = "فایلToolStripMenuItem";
            this.toolStripMenuItem_0.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_0.Size = new Size(0x2d, 0x20);
            this.toolStripMenuItem_0.Text = "فایل";
            this.toolStripMenuItem_1.BackColor = SystemColors.Control;
            this.toolStripMenuItem_1.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_1.Name = "ثبتمشتریجدیدToolStripMenuItem";
            this.toolStripMenuItem_1.Size = new Size(0xc1, 0x20);
            this.toolStripMenuItem_1.Text = "ثبت مشتری جدید";
            this.toolStripMenuItem_1.TextAlign = ContentAlignment.MiddleLeft;
            this.toolStripMenuItem_1.Click += new EventHandler(this.toolStripMenuItem_1_Click);
            this.toolStripMenuItem_2.BackColor = SystemColors.Control;
            this.toolStripMenuItem_2.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_2.Name = "ثبتتعمیرکارجدیدToolStripMenuItem";
            this.toolStripMenuItem_2.Size = new Size(0xc1, 0x20);
            this.toolStripMenuItem_2.Text = "ثبت تعمیرکار جدید";
            this.toolStripMenuItem_2.TextAlign = ContentAlignment.MiddleLeft;
            this.toolStripMenuItem_2.Click += new EventHandler(this.toolStripMenuItem_2_Click);
            this.toolStripMenuItem_55.Name = "ثبتپرسنلجدیدToolStripMenuItem";
            this.toolStripMenuItem_55.Size = new Size(0xc1, 0x20);
            this.toolStripMenuItem_55.Text = "ثبت پرسنل جدید";
            this.toolStripMenuItem_55.Click += new EventHandler(this.toolStripMenuItem_55_Click);
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new Size(190, 6);
            this.toolStripMenuItem_3.Name = "ایجادبازیابیپشتیبانToolStripMenuItem";
            this.toolStripMenuItem_3.Size = new Size(0xc1, 0x20);
            this.toolStripMenuItem_3.Text = "ایجاد/بازیابی پشتیبان";
            this.toolStripMenuItem_3.Click += new EventHandler(this.toolStripMenuItem_3_Click);
            this.toolStripMenuItem_4.BackColor = SystemColors.Control;
            this.toolStripMenuItem_4.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_4.Name = "خروجToolStripMenuItem";
            this.toolStripMenuItem_4.Size = new Size(0xc1, 0x20);
            this.toolStripMenuItem_4.Text = "خروج";
            this.toolStripMenuItem_4.TextAlign = ContentAlignment.MiddleLeft;
            this.toolStripMenuItem_4.Click += new EventHandler(this.toolStripMenuItem_4_Click);
            this.toolStripMenuItem_5.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_5.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_6, this.toolStripMenuItem_7, this.toolStripMenuItem_8, this.toolStripMenuItem_9, this.MdrrstuUdhy, this.toolStripMenuItem_10, this.toolStripSeparator3, this.toolStripMenuItem_11, this.toolStripMenuItem_12, this.toolStripMenuItem_13, this.toolStripSeparator4, this.toolStripMenuItem_16 });
            this.toolStripMenuItem_5.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_5.Name = "عملیاتToolStripMenuItem";
            this.toolStripMenuItem_5.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_5.Size = new Size(0x3d, 0x20);
            this.toolStripMenuItem_5.Text = "عملیات";
            this.toolStripMenuItem_6.BackColor = SystemColors.Control;
            this.toolStripMenuItem_6.Name = "ثبتسفارشToolStripMenuItem";
            this.toolStripMenuItem_6.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_6.Text = "ثبت سفارش تعمیر دستگاه(F1)";
            this.toolStripMenuItem_6.Click += new EventHandler(this.toolStripMenuItem_6_Click);
            this.toolStripMenuItem_7.Name = "ثبتکارهایانجامشدهرویدستگاهToolStripMenuItem";
            this.toolStripMenuItem_7.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_7.Text = "ثبت و مشاهده کارهای انجام شده بر روی دستگاه";
            this.toolStripMenuItem_7.Click += new EventHandler(this.toolStripMenuItem_7_Click);
            this.toolStripMenuItem_8.BackColor = SystemColors.Control;
            this.toolStripMenuItem_8.Name = "تعمیرToolStripMenuItem";
            this.toolStripMenuItem_8.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_8.Text = "ثبت اتمام تعمیر دستگاه(F2)";
            this.toolStripMenuItem_8.Click += new EventHandler(this.toolStripMenuItem_8_Click);
            this.toolStripMenuItem_9.BackColor = SystemColors.Control;
            this.toolStripMenuItem_9.Name = "تحویلبهمشتریToolStripMenuItem";
            this.toolStripMenuItem_9.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_9.Text = "ثبت تحویل دستگاه به مشتری(F3)";
            this.toolStripMenuItem_9.Click += new EventHandler(this.toolStripMenuItem_9_Click);
            this.MdrrstuUdhy.Name = "toolStripSeparator9";
            this.MdrrstuUdhy.Size = new Size(0x14c, 6);
            this.toolStripMenuItem_10.Name = "خدماتفوریToolStripMenuItem";
            this.toolStripMenuItem_10.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_10.Text = "ثبت سفارش خدمات فوری(F10)";
            this.toolStripMenuItem_10.Click += new EventHandler(this.toolStripMenuItem_10_Click);
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new Size(0x14c, 6);
            this.toolStripMenuItem_11.Name = "ثبتهزینههاToolStripMenuItem";
            this.toolStripMenuItem_11.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_11.Text = "ثبت هزینه ها";
            this.toolStripMenuItem_11.Click += new EventHandler(this.toolStripMenuItem_11_Click);
            this.toolStripMenuItem_12.Name = "ثبتضرروزیانToolStripMenuItem";
            this.toolStripMenuItem_12.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_12.Text = "ثبت ضرر و زیان";
            this.toolStripMenuItem_12.Click += new EventHandler(this.toolStripMenuItem_12_Click);
            this.toolStripMenuItem_13.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_14, this.toolStripMenuItem_15 });
            this.toolStripMenuItem_13.Name = "ثبتچکToolStripMenuItem";
            this.toolStripMenuItem_13.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_13.Text = "ثبت چک(متفرقه)";
            this.toolStripMenuItem_14.Name = "دریافتیToolStripMenuItem";
            this.toolStripMenuItem_14.Size = new Size(0x80, 0x20);
            this.toolStripMenuItem_14.Text = "دریافتی";
            this.toolStripMenuItem_14.Click += new EventHandler(this.toolStripMenuItem_14_Click);
            this.toolStripMenuItem_15.Name = "پرداختیToolStripMenuItem";
            this.toolStripMenuItem_15.Size = new Size(0x80, 0x20);
            this.toolStripMenuItem_15.Text = "پرداختی";
            this.toolStripMenuItem_15.Click += new EventHandler(this.toolStripMenuItem_15_Click);
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new Size(0x14c, 6);
            this.toolStripMenuItem_16.Name = "طراحیفاکتورتعمیراتToolStripMenuItem";
            this.toolStripMenuItem_16.Size = new Size(0x14f, 0x20);
            this.toolStripMenuItem_16.Text = "چاپ فاکتور متفرقه بدون ثبت در دیتابیس";
            this.toolStripMenuItem_16.Click += new EventHandler(this.toolStripMenuItem_16_Click);
            this.toolStripMenuItem_17.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_17.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_18, this.toolStripSeparator2, this.toolStripMenuItem_19, this.toolStripMenuItem_62, this.toolStripMenuItem_70 });
            this.toolStripMenuItem_17.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_17.Name = "خریدوفروشToolStripMenuItem";
            this.toolStripMenuItem_17.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_17.Size = new Size(0x61, 0x20);
            this.toolStripMenuItem_17.Text = "خرید و فروش";
            this.toolStripMenuItem_18.Name = "خریدقطعهToolStripMenuItem";
            this.toolStripMenuItem_18.Size = new Size(220, 0x20);
            this.toolStripMenuItem_18.Text = "خرید قطعه/کالا";
            this.toolStripMenuItem_18.Click += new EventHandler(this.toolStripMenuItem_18_Click);
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new Size(0xd9, 6);
            this.toolStripMenuItem_19.Name = "فروشقطعهToolStripMenuItem";
            this.toolStripMenuItem_19.Size = new Size(220, 0x20);
            this.toolStripMenuItem_19.Text = "فروش قطعه/کالا";
            this.toolStripMenuItem_19.Click += new EventHandler(this.toolStripMenuItem_19_Click);
            this.toolStripMenuItem_62.Name = "سرفصلهایانبارToolStripMenuItem";
            this.toolStripMenuItem_62.Size = new Size(220, 0x20);
            this.toolStripMenuItem_62.Text = "سرفصل های انبار";
            this.toolStripMenuItem_62.Click += new EventHandler(this.toolStripMenuItem_62_Click);
            this.toolStripMenuItem_70.Name = "فاکتورهایخریدثبتشدهToolStripMenuItem";
            this.toolStripMenuItem_70.Size = new Size(220, 0x20);
            this.toolStripMenuItem_70.Text = "فاکتورهای خرید ثبت شده";
            this.toolStripMenuItem_70.Click += new EventHandler(this.toolStripMenuItem_70_Click);
            this.toolStripMenuItem_20.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_20.DropDownItems.AddRange(new ToolStripItem[] { 
                this.toolStripMenuItem_21, this.toolStripMenuItem_22, this.toolStripSeparator5, this.toolStripMenuItem_23, this.toolStripMenuItem_24, this.toolStripSeparator6, this.toolStripMenuItem_25, this.toolStripMenuItem_66, this.oqorAaiGmLB, this.toolStripMenuItem_26, this.vGersIlkbPX, this.toolStripSeparator7, this.toolStripMenuItem_27, this.toolStripMenuItem_28, this.toolStripSeparator8, this.toolStripMenuItem_29,
                this.toolStripMenuItem_30, this.toolStripSeparator13, this.toolStripMenuItem_63
            });
            this.toolStripMenuItem_20.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_20.Name = "جستجوToolStripMenuItem";
            this.toolStripMenuItem_20.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_20.Size = new Size(60, 0x20);
            this.toolStripMenuItem_20.Text = "جستجو";
            this.toolStripMenuItem_21.Name = "جستجویToolStripMenuItem";
            this.toolStripMenuItem_21.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_21.Text = "جستجوی کل سفارشات تعمیر دستگاه(F5)";
            this.toolStripMenuItem_21.Click += new EventHandler(this.toolStripMenuItem_21_Click);
            this.toolStripMenuItem_22.Name = "کلسفارشاتخدماتفوریToolStripMenuItem";
            this.toolStripMenuItem_22.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_22.Text = "جستجوی کل سفارشات خدمات فوری(F11)";
            this.toolStripMenuItem_22.Click += new EventHandler(this.toolStripMenuItem_22_Click);
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new Size(0x15c, 6);
            this.toolStripMenuItem_23.Name = "جستجویقطعاتToolStripMenuItem";
            this.toolStripMenuItem_23.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_23.Text = "جستجوی قطعه/کالا";
            this.toolStripMenuItem_23.Click += new EventHandler(this.toolStripMenuItem_23_Click);
            this.toolStripMenuItem_24.Name = "جستجویفاکتورفروشقطعهToolStripMenuItem";
            this.toolStripMenuItem_24.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_24.Text = "جستجوی فاکتور فروش قطعه/کالا";
            this.toolStripMenuItem_24.Click += new EventHandler(this.toolStripMenuItem_24_Click);
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new Size(0x15c, 6);
            this.toolStripMenuItem_25.Name = "جستجویمشتریToolStripMenuItem";
            this.toolStripMenuItem_25.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_25.Text = "جستجوی مشتری";
            this.toolStripMenuItem_25.Click += new EventHandler(this.toolStripMenuItem_25_Click);
            this.toolStripMenuItem_66.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_67, this.toolStripMenuItem_68 });
            this.toolStripMenuItem_66.Name = "جستجویحسابمشتریانToolStripMenuItem";
            this.toolStripMenuItem_66.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_66.Text = "جستجوی حساب مشتریان";
            this.toolStripMenuItem_66.Click += new EventHandler(this.toolStripMenuItem_66_Click);
            this.toolStripMenuItem_67.Name = "ثبتوجستجویحسابهاToolStripMenuItem1";
            this.toolStripMenuItem_67.Size = new Size(0x109, 0x20);
            this.toolStripMenuItem_67.Text = "ثبت و جستجوی حساب ها";
            this.toolStripMenuItem_67.Click += new EventHandler(this.toolStripMenuItem_67_Click);
            this.toolStripMenuItem_68.Name = "گزارشکلیبدهکارانوبستانکارانToolStripMenuItem1";
            this.toolStripMenuItem_68.Size = new Size(0x109, 0x20);
            this.toolStripMenuItem_68.Text = "گزارش کلی بدهکاران و بستانکاران";
            this.toolStripMenuItem_68.Click += new EventHandler(this.toolStripMenuItem_68_Click);
            this.oqorAaiGmLB.Name = "جستجویپرسنلToolStripMenuItem";
            this.oqorAaiGmLB.Size = new Size(0x15f, 0x20);
            this.oqorAaiGmLB.Text = "جستجوی پرسنل";
            this.oqorAaiGmLB.Click += new EventHandler(this.oqorAaiGmLB_Click);
            this.toolStripMenuItem_26.Name = "جستجویتعمیرکارToolStripMenuItem";
            this.toolStripMenuItem_26.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_26.Text = "جستجوی تعمیرکار";
            this.toolStripMenuItem_26.Click += new EventHandler(this.toolStripMenuItem_26_Click);
            this.vGersIlkbPX.Name = "فرمهایتعهدToolStripMenuItem";
            this.vGersIlkbPX.Size = new Size(0x15f, 0x20);
            this.vGersIlkbPX.Text = "جستجوی فرم های تعهد دریافت دستگاه";
            this.vGersIlkbPX.Click += new EventHandler(this.vGersIlkbPX_Click);
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new Size(0x15c, 6);
            this.toolStripMenuItem_27.Name = "جستجویToolStripMenuItem1";
            this.toolStripMenuItem_27.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_27.Text = "جستجوی وجوه دریافتی/پرداختی";
            this.toolStripMenuItem_27.Click += new EventHandler(this.toolStripMenuItem_27_Click);
            this.toolStripMenuItem_28.Name = "چکهایدریافتیپرداختیToolStripMenuItem";
            this.toolStripMenuItem_28.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_28.Text = "جستجوی چک های دریافتی/پرداختی";
            this.toolStripMenuItem_28.Click += new EventHandler(this.toolStripMenuItem_28_Click);
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new Size(0x15c, 6);
            this.toolStripMenuItem_29.Name = "هزینههاToolStripMenuItem";
            this.toolStripMenuItem_29.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_29.Text = "جستجوی هزینه ها";
            this.toolStripMenuItem_29.Click += new EventHandler(this.toolStripMenuItem_29_Click);
            this.toolStripMenuItem_30.Name = "ضرروزیانToolStripMenuItem";
            this.toolStripMenuItem_30.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_30.Text = "جستجوی ضرر و زیان";
            this.toolStripMenuItem_30.Click += new EventHandler(this.toolStripMenuItem_30_Click);
            this.toolStripSeparator13.Name = "toolStripSeparator13";
            this.toolStripSeparator13.Size = new Size(0x15c, 6);
            this.toolStripMenuItem_63.Name = "نمایشسفارشاتتعمیرنشدهبراساسموعدتحویلToolStripMenuItem";
            this.toolStripMenuItem_63.Size = new Size(0x15f, 0x20);
            this.toolStripMenuItem_63.Text = "نمایش سفارشات تعمیر نشده بر اساس موعد تحویل";
            this.toolStripMenuItem_63.Click += new EventHandler(this.toolStripMenuItem_63_Click);
            this.toolStripMenuItem_31.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_32, this.toolStripMenuItem_33, this.toolStripMenuItem_34 });
            this.toolStripMenuItem_31.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_31.Name = "وبسرویسToolStripMenuItem";
            this.toolStripMenuItem_31.Size = new Size(90, 0x20);
            this.toolStripMenuItem_31.Text = "وب سرویس";
            this.toolStripMenuItem_31.Click += new EventHandler(this.toolStripMenuItem_31_Click);
            this.toolStripMenuItem_32.Name = "تنظیماتپنلوارسالپیامکToolStripMenuItem";
            this.toolStripMenuItem_32.Size = new Size(270, 0x20);
            this.toolStripMenuItem_32.Text = "تنظیمات پنل و ارسال خودکار پیامک";
            this.toolStripMenuItem_32.Click += new EventHandler(this.toolStripMenuItem_32_Click);
            this.toolStripMenuItem_33.Name = "خدماتارسالودریافتپیامکToolStripMenuItem";
            this.toolStripMenuItem_33.Size = new Size(270, 0x20);
            this.toolStripMenuItem_33.Text = "ارسال پیامک";
            this.toolStripMenuItem_33.Click += new EventHandler(this.toolStripMenuItem_33_Click);
            this.toolStripMenuItem_34.Name = "استعلاماعتبارToolStripMenuItem";
            this.toolStripMenuItem_34.Size = new Size(270, 0x20);
            this.toolStripMenuItem_34.Text = "استعلام اعتبار";
            this.toolStripMenuItem_34.Click += new EventHandler(this.toolStripMenuItem_34_Click);
            this.toolStripMenuItem_35.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_35.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_36, this.toolStripMenuItem_37, this.toolStripMenuItem_54, this.toolStripMenuItem_58 });
            this.toolStripMenuItem_35.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_35.Name = "صندوقفروشگاهToolStripMenuItem";
            this.toolStripMenuItem_35.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_35.Size = new Size(60, 0x20);
            this.toolStripMenuItem_35.Text = "صندوق";
            this.toolStripMenuItem_36.Name = "وضعیتصندوقToolStripMenuItem";
            this.toolStripMenuItem_36.Size = new Size(0xf8, 0x20);
            this.toolStripMenuItem_36.Text = "صندوق فروشگاه";
            this.toolStripMenuItem_36.Click += new EventHandler(this.toolStripMenuItem_36_Click);
            this.toolStripMenuItem_37.Name = "صندوقتعمیرکارانToolStripMenuItem";
            this.toolStripMenuItem_37.Size = new Size(0xf8, 0x20);
            this.toolStripMenuItem_37.Text = "صندوق تعمیرکاران";
            this.toolStripMenuItem_37.Click += new EventHandler(this.toolStripMenuItem_37_Click);
            this.toolStripMenuItem_54.Name = "صورتحسابکلToolStripMenuItem";
            this.toolStripMenuItem_54.Size = new Size(0xf8, 0x20);
            this.toolStripMenuItem_54.Text = "صورت حساب کل";
            this.toolStripMenuItem_54.Click += new EventHandler(this.toolStripMenuItem_54_Click);
            this.toolStripMenuItem_58.Name = "ثبتومشاهدهحسابهایمتصلبهدستگاهکارتخوانToolStripMenuItem";
            this.toolStripMenuItem_58.Size = new Size(0xf8, 0x20);
            this.toolStripMenuItem_58.Text = "حساب های دستگاه کارت خوان";
            this.toolStripMenuItem_58.Click += new EventHandler(this.toolStripMenuItem_58_Click);
            this.toolStripMenuItem_38.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_38.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_39, this.toolStripMenuItem_40, this.toolStripMenuItem_56, this.toolStripMenuItem_57, this.toolStripMenuItem_65, this.toolStripMenuItem_64, this.toolStripMenuItem_69 });
            this.toolStripMenuItem_38.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_38.Name = "گزارشاتToolStripMenuItem";
            this.toolStripMenuItem_38.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_38.Size = new Size(0x48, 0x20);
            this.toolStripMenuItem_38.Text = "گزارشات";
            this.toolStripMenuItem_39.Name = "گزارشماهانهومحاسبهسودToolStripMenuItem";
            this.toolStripMenuItem_39.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_39.Text = "گزارش سود و هزینه های فروشگاه";
            this.toolStripMenuItem_39.Click += new EventHandler(this.toolStripMenuItem_39_Click);
            this.toolStripMenuItem_40.Name = "ثبتفرمتعهدنامهToolStripMenuItem";
            this.toolStripMenuItem_40.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_40.Text = "ثبت فرم تعهد دریافت دستگاه";
            this.toolStripMenuItem_40.Click += new EventHandler(this.toolStripMenuItem_40_Click);
            this.toolStripMenuItem_56.Name = "گزارشتعمیراتانجامشدهتوسطتعمیرکارانToolStripMenuItem";
            this.toolStripMenuItem_56.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_56.Text = "گزارش تعمیرات انجام شده توسط تعمیرکاران";
            this.toolStripMenuItem_56.Click += new EventHandler(this.toolStripMenuItem_56_Click);
            this.toolStripMenuItem_57.Name = "گزارشتعدادمتعلقاتموجوددرتعمیرگاهToolStripMenuItem";
            this.toolStripMenuItem_57.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_57.Text = "گزارش تعداد لوازم همراه موجود در تعمیرگاه";
            this.toolStripMenuItem_57.Click += new EventHandler(this.toolStripMenuItem_57_Click);
            this.toolStripMenuItem_65.Name = "گزارشقطعاتمصرفیتوسطتعمیرکارToolStripMenuItem";
            this.toolStripMenuItem_65.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_65.Text = "گزارش قطعات مصرفی توسط تعمیرکار";
            this.toolStripMenuItem_65.Click += new EventHandler(this.toolStripMenuItem_65_Click);
            this.toolStripMenuItem_64.Name = "گزارشعملیاتانجامشدهدرنرمافزارToolStripMenuItem";
            this.toolStripMenuItem_64.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_64.Text = "گزارش عملیات انجام شده در نرم افزار";
            this.toolStripMenuItem_64.Click += new EventHandler(this.toolStripMenuItem_64_Click);
            this.toolStripMenuItem_69.Name = "گزارشتراکنشهایصندوقToolStripMenuItem1";
            this.toolStripMenuItem_69.Size = new Size(0x144, 0x20);
            this.toolStripMenuItem_69.Text = "گزارش تراکنش های صندوق";
            this.toolStripMenuItem_69.Click += new EventHandler(this.toolStripMenuItem_69_Click);
            this.toolStripMenuItem_41.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_41.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_42, this.toolStripMenuItem_59, this.toolStripSeparator12, this.toolStripMenuItem_43, this.toolStripMenuItem_44, this.toolStripMenuItem_45, this.toolStripSeparator10, this.toolStripMenuItem_53, this.toolStripMenuItem_46, this.toolStripMenuItem_47, this.toolStripSeparator11, this.toolStripMenuItem_48 });
            this.toolStripMenuItem_41.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_41.Name = "تنظیماتToolStripMenuItem";
            this.toolStripMenuItem_41.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_41.Size = new Size(0x42, 0x20);
            this.toolStripMenuItem_41.Text = "تنظیمات";
            this.toolStripMenuItem_42.Name = "اطلاعاتفروشگاهToolStripMenuItem";
            this.toolStripMenuItem_42.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_42.Text = "تنظیمات برنامه و مشخصات تعمیرگاه";
            this.toolStripMenuItem_42.Click += new EventHandler(this.toolStripMenuItem_42_Click);
            this.toolStripMenuItem_59.Name = "لگوToolStripMenuItem";
            this.toolStripMenuItem_59.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_59.Text = "انتخاب آرم تعمیرگاه";
            this.toolStripMenuItem_59.Click += new EventHandler(this.toolStripMenuItem_59_Click);
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            this.toolStripSeparator12.Size = new Size(0x10f, 6);
            this.toolStripMenuItem_43.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_60, this.toolStripMenuItem_61 });
            this.toolStripMenuItem_43.Name = "تنظیماتثبتسفارشToolStripMenuItem";
            this.toolStripMenuItem_43.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_43.Text = "تنظیمات فرم ها";
            this.toolStripMenuItem_60.Name = "تنظیماتفرمثبتسفارشToolStripMenuItem";
            this.toolStripMenuItem_60.Size = new Size(0xda, 0x20);
            this.toolStripMenuItem_60.Text = "تنظیمات فرم ثبت سفارش";
            this.toolStripMenuItem_60.Click += new EventHandler(this.toolStripMenuItem_60_Click);
            this.toolStripMenuItem_61.Name = "تنظیمترتیبستونهاToolStripMenuItem";
            this.toolStripMenuItem_61.Size = new Size(0xda, 0x20);
            this.toolStripMenuItem_61.Text = "تنظیم ترتیب ستونها";
            this.toolStripMenuItem_61.Click += new EventHandler(this.toolStripMenuItem_61_Click);
            this.toolStripMenuItem_44.Name = "ویرایشمتنرسیدتعمیراتToolStripMenuItem";
            this.toolStripMenuItem_44.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_44.Text = "ویرایش قوانین تعمیرگاه";
            this.toolStripMenuItem_44.Click += new EventHandler(this.toolStripMenuItem_44_Click);
            this.toolStripMenuItem_45.Name = "تنظیماتچاپگرToolStripMenuItem";
            this.toolStripMenuItem_45.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_45.Text = "تنظیمات چاپگر";
            this.toolStripMenuItem_45.Click += new EventHandler(this.toolStripMenuItem_45_Click);
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new Size(0x10f, 6);
            this.toolStripMenuItem_53.Name = "تغییررمزعبورToolStripMenuItem";
            this.toolStripMenuItem_53.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_53.Text = "تغییر رمز عبور";
            this.toolStripMenuItem_53.Visible = false;
            this.toolStripMenuItem_53.Click += new EventHandler(this.toolStripMenuItem_53_Click);
            this.toolStripMenuItem_46.Name = "مدیریتکاربرانToolStripMenuItem";
            this.toolStripMenuItem_46.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_46.Text = "مدیریت کاربران";
            this.toolStripMenuItem_46.Click += new EventHandler(this.toolStripMenuItem_46_Click);
            this.toolStripMenuItem_47.Name = "رمزبرداشتوجهToolStripMenuItem";
            this.toolStripMenuItem_47.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_47.Text = "تغییر رمز برداشت وجه";
            this.toolStripMenuItem_47.Click += new EventHandler(this.toolStripMenuItem_47_Click);
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            this.toolStripSeparator11.Size = new Size(0x10f, 6);
            this.toolStripMenuItem_48.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_49, this.toolStripMenuItem_50 });
            this.toolStripMenuItem_48.Name = "تغییرتصویرپسزمینهToolStripMenuItem";
            this.toolStripMenuItem_48.Size = new Size(0x112, 0x20);
            this.toolStripMenuItem_48.Text = "تغییر تصویر پس زمینه";
            this.toolStripMenuItem_49.Name = "تغییرToolStripMenuItem";
            this.toolStripMenuItem_49.Size = new Size(0xd3, 0x20);
            this.toolStripMenuItem_49.Text = "تغییر تصویر";
            this.toolStripMenuItem_49.Click += new EventHandler(this.toolStripMenuItem_49_Click);
            this.toolStripMenuItem_50.Name = "تصویرپیشفرضبرنامهToolStripMenuItem";
            this.toolStripMenuItem_50.Size = new Size(0xd3, 0x20);
            this.toolStripMenuItem_50.Text = "تصویر پیش فرض برنامه";
            this.toolStripMenuItem_50.Click += new EventHandler(this.toolStripMenuItem_50_Click);
            this.toolStripMenuItem_51.BackColor = SystemColors.Menu;
            this.toolStripMenuItem_51.DropDownItems.AddRange(new ToolStripItem[] { this.toolStripMenuItem_52, this.toolStripMenuItem_71, this.toolStripMenuItem_72 });
            this.toolStripMenuItem_51.Font = new Font("B Koodak", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.toolStripMenuItem_51.Name = "راهنماToolStripMenuItem";
            this.toolStripMenuItem_51.Padding = new Padding(3, 0, 3, 0);
            this.toolStripMenuItem_51.Size = new Size(0x35, 0x20);
            this.toolStripMenuItem_51.Text = "راهنما";
            this.toolStripMenuItem_52.Name = "دربارهنرمافزارToolStripMenuItem";
            this.toolStripMenuItem_52.Size = new Size(0xa8, 0x20);
            this.toolStripMenuItem_52.Text = "درباره نرم افزار";
            this.toolStripMenuItem_52.Click += new EventHandler(this.toolStripMenuItem_52_Click);
            this.toolStripMenuItem_71.Name = "آپدیتنرمافزارToolStripMenuItem";
            this.toolStripMenuItem_71.Size = new Size(0xa8, 0x20);
            this.toolStripMenuItem_71.Text = "آپدیت نرم افزار";
            this.toolStripMenuItem_71.Click += new EventHandler(this.toolStripMenuItem_71_Click);
            this.toolStripMenuItem_72.Name = "اصلاحتاریخToolStripMenuItem";
            this.toolStripMenuItem_72.Size = new Size(0xa8, 0x20);
            this.toolStripMenuItem_72.Text = "اصلاح تاریخ";
            this.toolStripMenuItem_72.Click += new EventHandler(this.toolStripMenuItem_72_Click);
            this.menuStrip1.BackColor = SystemColors.Menu;
            this.menuStrip1.Font = new Font("B Koodak", 9f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.menuStrip1.Items.AddRange(new ToolStripItem[] { this.toolStripMenuItem_0, this.toolStripMenuItem_5, this.toolStripMenuItem_17, this.toolStripMenuItem_20, this.toolStripMenuItem_31, this.toolStripMenuItem_35, this.toolStripMenuItem_38, this.toolStripMenuItem_41, this.toolStripMenuItem_51 });
            this.menuStrip1.Location = new Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new Size(0x3f0, 0x24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.lbl_currentuser.AutoSize = true;
            this.lbl_currentuser.BackColor = SystemColors.Menu;
            this.lbl_currentuser.Cursor = Cursors.Hand;
            this.lbl_currentuser.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_currentuser.Location = new Point(5, 0x7d);
            this.lbl_currentuser.Name = "lbl_currentuser";
            this.lbl_currentuser.Size = new Size(0, 0x15);
            this.lbl_currentuser.TabIndex = 0x19;
            this.lbl_currentuser.Click += new EventHandler(this.lbl_currentuser_Click);
            this.label2.AutoSize = true;
            this.label2.BackColor = SystemColors.Menu;
            this.label2.Cursor = Cursors.Hand;
            this.label2.Font = new Font("B Yekan", 9.7f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label2.Location = new Point(7, 0x97);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x58, 20);
            this.label2.TabIndex = 0x1c;
            this.label2.Text = "تازه سازی صفحه";
            this.label2.Click += new EventHandler(this.WgcrnBiXnr4);
            this.label3.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.BackColor = Color.Transparent;
            this.label3.Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label3.Location = new Point(0x3c8, 0x5e);
            this.label3.Name = "label3";
            this.label3.Size = new Size(14, 9);
            this.label3.TabIndex = 0x1d;
            this.label3.Text = "F1";
            this.label4.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.BackColor = Color.Transparent;
            this.label4.Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label4.Location = new Point(0x357, 0x5e);
            this.label4.Name = "label4";
            this.label4.Size = new Size(14, 9);
            this.label4.TabIndex = 30;
            this.label4.Text = "F2";
            this.label5.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.BackColor = Color.Transparent;
            this.label5.Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label5.Location = new Point(790, 0x5e);
            this.label5.Name = "label5";
            this.label5.Size = new Size(14, 9);
            this.label5.TabIndex = 0x1f;
            this.label5.Text = "F3";
            this.label6.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label6.AutoSize = true;
            this.label6.BackColor = Color.Transparent;
            this.label6.Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label6.Location = new Point(0x2d1, 0x5e);
            this.label6.Name = "label6";
            this.label6.Size = new Size(14, 9);
            this.label6.TabIndex = 0x20;
            this.label6.Text = "F5";
            this.label7.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label7.AutoSize = true;
            this.label7.BackColor = Color.Transparent;
            this.label7.Font = new Font("Microsoft Sans Serif", 6f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            this.label7.Location = new Point(0x271, 0x5e);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x12, 9);
            this.label7.TabIndex = 0x21;
            this.label7.Text = "F10";
            this.lrJrAuadUiV.DoWork += new DoWorkEventHandler(this.lrJrAuadUiV_DoWork);
            this.lrJrAuadUiV.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.lrJrAuadUiV_RunWorkerCompleted);
            this.label_update.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.label_update.BackColor = Color.Lavender;
            this.label_update.Cursor = Cursors.Hand;
            this.label_update.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label_update.ForeColor = Color.Red;
            this.label_update.Location = new Point(0x224, 0xa8);
            this.label_update.Name = "label_update";
            this.label_update.Size = new Size(0x1bc, 0x4c);
            this.label_update.TabIndex = 0x22;
            this.label_update.Text = "بررسی نسخه جدید";
            this.label_update.TextAlign = ContentAlignment.MiddleCenter;
            this.label_update.Visible = false;
            this.label_update.Click += new EventHandler(this.ykbriNqXowh);
            this.backgroundWorker_0.DoWork += new DoWorkEventHandler(this.backgroundWorker_0_DoWork);
            this.backgroundWorker_0.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker_0_RunWorkerCompleted);
            this.progressBar1.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.progressBar1.Location = new Point(0xd6, 0x85);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new Size(0x252, 0x18);
            this.progressBar1.TabIndex = 0x23;
            this.progressBar1.Visible = false;
            this.databaseDataSet_0.DataSetName = "DatabaseDataSet";
            this.databaseDataSet_0.SchemaSerializationMode = SchemaSerializationMode.IncludeSchema;
            this.DatabaseDataSet.Item = this.databaseDataSet_0;
            this.DatabaseDataSet.Name = "DatabaseDataSet";
            this.label8.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.label8.BackColor = Color.Lavender;
            this.label8.Cursor = Cursors.Hand;
            this.label8.Font = new Font("B Mitra", 12f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label8.ForeColor = Color.Red;
            this.label8.Location = new Point(0x93, 350);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x2a4, 0x25);
            this.label8.TabIndex = 0x24;
            this.label8.Text = "تعدادی از تاریخ ها ی ثبت شده در سفارشات با فرمت اشتباه تشخیص داده شد.جهت اصلاح بر روی این متن کلیک کنید";
            this.label8.TextAlign = ContentAlignment.MiddleCenter;
            this.label8.Visible = false;
            this.label8.Click += new EventHandler(this.label8_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.Lavender;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            base.ClientSize = new Size(0x3f0, 0x2c7);
            base.Controls.Add(this.label8);
            base.Controls.Add(this.progressBar1);
            base.Controls.Add(this.label_update);
            base.Controls.Add(this.label7);
            base.Controls.Add(this.label6);
            base.Controls.Add(this.label5);
            base.Controls.Add(this.label4);
            base.Controls.Add(this.label3);
            base.Controls.Add(this.label2);
            base.Controls.Add(this.lbl_currentuser);
            base.Controls.Add(this.tableLayoutPanel1);
            base.Controls.Add(this.lbl_Maxorderid);
            base.Controls.Add(this.label1);
            base.Controls.Add(this.txtcheck);
            base.Controls.Add(this.swRrimoXacA);
            base.Controls.Add(this.txtcheck1);
            base.Controls.Add(this.lblcheck1);
            base.Controls.Add(this.btncheck);
            base.Controls.Add(this.lblcheck);
            base.Controls.Add(this.lblcheck2);
            base.Controls.Add(this.tableLayoutPanel2);
            base.Controls.Add(this.lbl_Tarikh);
            base.Controls.Add(this.menuStrip1);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MainMenuStrip = this.menuStrip1;
            base.Name = "Frm_Asli";
            this.RightToLeft = RightToLeft.Yes;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Cracked By V.K نرم افزار مدیریت تعمیرگاه نقطه چین حساب(نسخه طلایی)10.0.9";
            base.WindowState = FormWindowState.Maximized;
            base.FormClosing += new FormClosingEventHandler(this.Frm_Asli_FormClosing);
            base.Load += new EventHandler(this.Frm_Asli_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_Asli_KeyDown);
            base.Leave += new EventHandler(this.Frm_Asli_Leave);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((ISupportInitialize) this.pictureBox4).EndInit();
            ((ISupportInitialize) this.pic_SbtSefaresh).EndInit();
            ((ISupportInitialize) this.pictureBox3).EndInit();
            ((ISupportInitialize) this.pictureBox2).EndInit();
            ((ISupportInitialize) this.pic_Search).EndInit();
            ((ISupportInitialize) this.pic_SbtTahvil).EndInit();
            ((ISupportInitialize) this.pic_SbtTamir).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            ((ISupportInitialize) this.pictureBox1).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.databaseDataSet_0.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            try
            {
                this.label8.Visible = false;
                new Frm_EslahDate().ShowDialog();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void lbl_currentuser_Click(object sender, EventArgs e)
        {
            new Frm_Login().ShowDialog();
            if (Class1.string_8 != "1")
            {
                this.toolStripMenuItem_29.Visible = false;
                this.toolStripMenuItem_31.Visible = false;
                this.toolStripMenuItem_35.Visible = false;
                this.toolStripMenuItem_39.Visible = false;
                this.toolStripMenuItem_42.Visible = false;
                this.toolStripMenuItem_44.Visible = false;
                this.toolStripMenuItem_46.Visible = false;
                this.toolStripMenuItem_47.Visible = false;
                this.toolStripSeparator10.Visible = false;
                this.toolStripMenuItem_53.Visible = true;
            }
            else
            {
                this.toolStripMenuItem_29.Visible = true;
                this.toolStripMenuItem_31.Visible = true;
                this.toolStripMenuItem_35.Visible = true;
                this.toolStripMenuItem_39.Visible = true;
                this.toolStripMenuItem_42.Visible = true;
                this.toolStripMenuItem_44.Visible = true;
                this.toolStripMenuItem_46.Visible = true;
                this.toolStripMenuItem_47.Visible = true;
                this.toolStripSeparator10.Visible = true;
                this.toolStripMenuItem_53.Visible = false;
            }
            this.lbl_currentuser.Text = "کاربر وارد شده: " + Class1.string_9;
            try
            {
                try
                {
                    string filename = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Background", "BGpic").ToString();
                    this.pictureBox1.Image = Image.FromFile(filename);
                }
                catch
                {
                    this.pictureBox1.Image = Image.FromFile(Application.StartupPath + @"\DefaultPic.jpg");
                }
                this.lbl_Maxorderid.Text = this.string_4;
                this.lbl_Tarikh.Text = this.string_5;
                try
                {
                    this.txtcheck.Text = this.string_0.ToString();
                    this.txtcheck1.Text = this.string_2.ToString();
                    int num = Convert.ToInt32(this.string_0);
                    int num2 = Convert.ToInt32(this.string_2);
                    int num3 = Convert.ToInt32(this.string_3);
                    int num4 = Convert.ToInt32(this.string_1);
                    if (num4 > 0)
                    {
                        MessageBox.Show("  تاریخ سررسید" + num4 + "  عدد از چک های شما گذشته است", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num > 0)
                        {
                            this.txtcheck1.Text = this.string_0.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num2 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + this.string_3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Interval = 700;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Refresh();
        }

        private void lblcheck2_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SearchCheck().ShowDialog();
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "1";
                    int num = 0;
                    do
                    {
                        try
                        {
                            num++;
                            str = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            if (num > 10)
                            {
                                str4 = "2";
                            }
                        }
                    }
                    while (str4 == "1");
                    this.txtcheck.Text = str.ToString();
                    this.txtcheck1.Text = str2.ToString();
                    int num2 = Convert.ToInt32(str);
                    int num3 = Convert.ToInt32(str2);
                    int num4 = Convert.ToInt32(str3);
                    if (num2 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num3 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num2 > 0)
                        {
                            this.txtcheck1.Text = str.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num2 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void lblcheck2_MouseEnter(object sender, EventArgs e)
        {
            this.timer_0.Stop();
        }

        private void lblcheck2_MouseLeave(object sender, EventArgs e)
        {
            this.timer_0.Interval = 700;
            this.timer_0.Start();
        }

        private void lrJrAuadUiV_DoWork(object sender, DoWorkEventArgs e)
        {
            string fileVersion = "";
            string str2 = "";
            string str3 = "";
            string str4 = "";
            try
            {
                fileVersion = FileVersionInfo.GetVersionInfo(Application.StartupPath + @"\...hesab.exe").FileVersion;
            }
            catch
            {
            }
            try
            {
                Dns.GetHostEntry("docs.google.com");
            }
            catch
            {
                this.bool_0 = true;
                return;
            }
            try
            {
                WebClient client = new WebClient();
                StreamReader reader = new StreamReader(client.OpenRead("https://docs.google.com/document/u/0/export?format=txt&id=1Jedd-DVoKZj4B5YVrCQ1z4qFyERpYt1NaZDpfHsZ49o&token=AC4w5VhnZXYmbjkYPVCjLpgfjgYa4FqtMQ%3A1481185829395"));
                string[] strArray = reader.ReadToEnd().Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
                int num = 1;
                foreach (string str6 in strArray)
                {
                    switch (num)
                    {
                        case 1:
                            str2 = str6;
                            break;

                        case 2:
                            str3 = str6;
                            break;
                    }
                    num++;
                }
                str4 = str3;
                string input = str4;
                string pattern = @"G\s*(.*?)\s*GS";
                str4 = Regex.Match(input, pattern).Groups[1].Value;
                int num2 = 0;
                int num3 = 0;
                try
                {
                    num2 = Convert.ToInt32(fileVersion.Replace(".", string.Empty));
                }
                catch
                {
                }
                try
                {
                    num3 = Convert.ToInt32(str4.Replace(".", string.Empty));
                }
                catch
                {
                }
                if ((str2 == "UpdateOK") && (num3 > num2))
                {
                    this.string_11 = "نسخه جدید نرم افزار موجود است.جهت آپدیت به نسخه جدید بر روی این متن کلیک کنید\r\nOld:  " + fileVersion + "\r\nNew:  " + str4;
                }
            }
            catch
            {
            }
        }

        private void lrJrAuadUiV_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (this.string_11 != "NO")
            {
                this.label_update.Text = this.string_11;
                this.label_update.Visible = true;
                this.string_11 = "NO";
            }
            else
            {
                if ((this.string_10 == "Y") & !this.bool_0)
                {
                    this.string_10 = "";
                    MessageBox.Show("در حال حاضر نسخه جدیدی موجود نیست.شما هم اکنون در حال استفاده از آخرین نسخه نرم افزار هستید");
                }
                if ((this.string_10 == "Y") & this.bool_0)
                {
                    this.string_10 = "";
                    this.bool_0 = false;
                    MessageBox.Show("خطا در اتصال به اینترنت-لطفا رایانه خود را به اینترنت متصل نمایید");
                }
            }
        }

        private void method_0(object sender, EventArgs e)
        {
            new Frm_SearchBedehkar().ShowDialog();
        }

        private void method_1(object sender, EventArgs e)
        {
            new Frm_Arm().ShowDialog();
        }

        private void method_10(object sender, EventArgs e)
        {
            new Frm_ServerIP().ShowDialog();
        }

        private void method_11(object sender, EventArgs e)
        {
            new Frm_Hesabdaftarinew().ShowDialog();
        }

        private void method_12(object sender, EventArgs e)
        {
        }

        private void method_13(object sender, EventArgs e)
        {
            new Zwork().ShowDialog();
        }

        private void method_14(object sender, EventArgs e)
        {
        }

        private void method_15(object sender, EventArgs e)
        {
        }

        private void method_16(object sender, EventArgs e)
        {
            new Frm_aTraz().ShowDialog();
        }

        private void method_17(object sender, EventArgs e)
        {
        }

        private void method_18(object sender, EventArgs e)
        {
        }

        private void method_19(object sender, EventArgs e)
        {
        }

        private void method_2(object sender, EventArgs e)
        {
            new Frm_ShopPass().ShowDialog();
        }

        private void method_20(object sender, EventArgs e)
        {
            new Frm_Hesabdaftari1().ShowDialog();
        }

        private void method_21(object sender, EventArgs e)
        {
            new Frm_HesabCtm().ShowDialog();
        }

        private void method_22(object sender, EventArgs e)
        {
            new Frm_HesabCtmAll().ShowDialog();
        }

        private void method_23(object sender, EventArgs e)
        {
            new Frm_SearchBedehkarVD().ShowDialog();
        }

        private void method_24(object sender, EventArgs e)
        {
            Process process = new Process {
                StartInfo = { FileName = "AutoAnswer.exe" }
            };
            string str = "09139667484";
            string str2 = "Nokia1100";
            string str3 = "45";
            string str4 = "موبایل";
            process.StartInfo.Arguments = str + " " + str3 + " " + str2 + " " + str4;
            process.Start();
        }

        private void method_25(object sender, EventArgs e)
        {
            new Frm_HesabCtm().ShowDialog();
        }

        private void method_26(object sender, EventArgs e)
        {
        }

        private void method_3(object sender, EventArgs e)
        {
        }

        private void method_4(object sender, EventArgs e)
        {
            new Frm_FastFinish().ShowDialog();
        }

        private void method_5(object sender, EventArgs e)
        {
        }

        private void method_6(object sender, EventArgs e)
        {
        }

        private void method_7(object sender, EventArgs e)
        {
            try
            {
                using (DbConnection connection = new SqlConnection(Class2.string_1))
                {
                    connection.Open();
                    using (DbCommand command = new SqlCommand("alter table [Orders] add [txt_gurantee] nvarchar(MAX)"))
                    {
                        command.Connection = connection;
                        command.ExecuteNonQuery();
                    }
                    connection.Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void method_8(object sender, EventArgs e)
        {
        }

        private void method_9(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void oqorAaiGmLB_Click(object sender, EventArgs e)
        {
            new Search_Personel().ShowDialog();
        }

        private void pic_SbtSefaresh_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                new Frm_SbtSefaresh().ShowDialog();
                string str = "1";
                int num = 0;
                string str2 = "";
                do
                {
                    try
                    {
                        num++;
                        str2 = this.class2_0.method_5("SELECT MAX(ID) FROM Orders");
                        str = "2";
                    }
                    catch
                    {
                        if (num > 10)
                        {
                            str = "2";
                        }
                    }
                }
                while (str == "1");
                this.lbl_Maxorderid.Text = str2;
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "برنامه با مشکل مواجه شده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void pic_SbtSefaresh_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pic_SbtSefaresh, "ثبت سفارش جدید");
        }

        private void pic_SbtTahvil_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pic_SbtTahvil, "ثبت تحویل");
        }

        private void pic_SbtTamir_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                string str = "";
                try
                {
                    str = this.class2_0.method_5("SELECT MAX(id) FROM Repairman");
                }
                catch
                {
                    str = "";
                }
                if (str == "")
                {
                    MessageBox.Show("لطفا قبل از ثبت تعمیر اقدامات زیر را انجام دهید:\r\n1-ثبت تعمیرکار ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    new Frm_SbtTamir().ShowDialog();
                }
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "در هنگام نمایش فرم ثبت تعمیر خطایی رخ داده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void pic_SbtTamir_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pic_SbtTamir, "ثبت اتمام تعمیر دستگاه");
        }

        private void pic_Search_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SearchOrder1().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void pic_Search_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pic_Search, "جستجوی سفارشات");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_Fastservice1().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void pictureBox2_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pictureBox2, "ثبت خدمات فوری");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SearchFastserv().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void pictureBox3_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pictureBox3, "جستجوی خدمات فوری");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SbtTwork().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void pictureBox4_MouseHover(object sender, EventArgs e)
        {
            new ToolTip().SetToolTip(this.pictureBox4, "ثبت عملیات انجام شده بر روی دستگاه");
        }

        [CompilerGenerated]
        private static bool smethod_0(object object_0, X509Certificate x509Certificate_0, X509Chain x509Chain_0, SslPolicyErrors sslPolicyErrors_0)
        {
            return true;
        }

        public static void Splashscreen()
        {
            try
            {
                Application.Run(new TakHesab.Splashscreen());
            }
            catch
            {
            }
        }

        private void swRrimoXacA_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SearchCheck().ShowDialog();
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "1";
                    int num = 0;
                    do
                    {
                        try
                        {
                            num++;
                            str = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            if (num > 10)
                            {
                                str4 = "2";
                            }
                        }
                    }
                    while (str4 == "1");
                    this.txtcheck.Text = str.ToString();
                    this.txtcheck1.Text = str2.ToString();
                    int num2 = Convert.ToInt32(str);
                    int num3 = Convert.ToInt32(str2);
                    int num4 = Convert.ToInt32(str3);
                    if (num2 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num3 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num2 > 0)
                        {
                            this.txtcheck1.Text = str.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num2 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void timer_0_Tick(object sender, EventArgs e)
        {
            this.lblcheck2.Visible = !this.lblcheck2.Visible;
        }

        private void toolStripMenuItem_1_Click(object sender, EventArgs e)
        {
            new Frm_SbtMoshtari().ShowDialog();
        }

        private void toolStripMenuItem_10_Click(object sender, EventArgs e)
        {
            new Frm_Fastservice1().ShowDialog();
        }

        private void toolStripMenuItem_11_Click(object sender, EventArgs e)
        {
            new Frm_SbtCost().ShowDialog();
        }

        private void toolStripMenuItem_12_Click(object sender, EventArgs e)
        {
            new Frm_SbtLoss().ShowDialog();
        }

        private void toolStripMenuItem_14_Click(object sender, EventArgs e)
        {
            try
            {
                Frm_SbtDCheck check2 = new Frm_SbtDCheck {
                    Datamotafareghe = "1"
                };
                check2.ShowDialog();
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "1";
                    int num = 0;
                    do
                    {
                        try
                        {
                            num++;
                            str = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            if (num > 10)
                            {
                                str4 = "2";
                            }
                        }
                    }
                    while (str4 == "1");
                    this.txtcheck.Text = str.ToString();
                    this.txtcheck1.Text = str2.ToString();
                    int num2 = Convert.ToInt32(str);
                    int num3 = Convert.ToInt32(str2);
                    int num4 = Convert.ToInt32(str3);
                    if (num2 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num3 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num2 > 0)
                        {
                            this.txtcheck1.Text = str.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num2 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_15_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SbtPCheck().ShowDialog();
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "1";
                    int num = 0;
                    do
                    {
                        try
                        {
                            num++;
                            str = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            if (num > 10)
                            {
                                str4 = "2";
                            }
                        }
                    }
                    while (str4 == "1");
                    this.txtcheck.Text = str.ToString();
                    this.txtcheck1.Text = str2.ToString();
                    int num2 = Convert.ToInt32(str);
                    int num3 = Convert.ToInt32(str2);
                    int num4 = Convert.ToInt32(str3);
                    if (num2 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num3 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num2 > 0)
                        {
                            this.txtcheck1.Text = str.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num2 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_16_Click(object sender, EventArgs e)
        {
            new Frm_FaktorTamir().ShowDialog();
        }

        private void toolStripMenuItem_18_Click(object sender, EventArgs e)
        {
            new Frm_SbtComponent1().ShowDialog();
        }

        private void toolStripMenuItem_19_Click(object sender, EventArgs e)
        {
            new Frm_SalesCom().ShowDialog();
        }

        private void toolStripMenuItem_2_Click(object sender, EventArgs e)
        {
            new Frm_SbtTamirkar().ShowDialog();
        }

        private void toolStripMenuItem_21_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SearchOrder1().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void toolStripMenuItem_22_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SearchFastserv().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        private void toolStripMenuItem_23_Click(object sender, EventArgs e)
        {
            new Frm_SearchCom().ShowDialog();
        }

        private void toolStripMenuItem_24_Click(object sender, EventArgs e)
        {
            new Frm_SearchComFaktor().ShowDialog();
        }

        private void toolStripMenuItem_25_Click(object sender, EventArgs e)
        {
            new Frm_SearchCtm().ShowDialog();
        }

        private void toolStripMenuItem_26_Click(object sender, EventArgs e)
        {
            new Frm_SearchRprman().ShowDialog();
        }

        private void toolStripMenuItem_27_Click(object sender, EventArgs e)
        {
            new Frm_SearchDCashP().ShowDialog();
        }

        private void toolStripMenuItem_28_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SearchCheck().ShowDialog();
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str = "";
                    string str2 = "";
                    string str3 = "";
                    string str4 = "1";
                    int num = 0;
                    do
                    {
                        try
                        {
                            num++;
                            str = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str4 = "2";
                        }
                        catch
                        {
                            if (num > 10)
                            {
                                str4 = "2";
                            }
                        }
                    }
                    while (str4 == "1");
                    this.txtcheck.Text = str.ToString();
                    this.txtcheck1.Text = str2.ToString();
                    int num2 = Convert.ToInt32(str);
                    int num3 = Convert.ToInt32(str2);
                    int num4 = Convert.ToInt32(str3);
                    if (num2 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num3 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num2 > 0)
                        {
                            this.txtcheck1.Text = str.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num2 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num3 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str3 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_29_Click(object sender, EventArgs e)
        {
            new Frm_SearchCost().ShowDialog();
        }

        private void toolStripMenuItem_3_Click(object sender, EventArgs e)
        {
            new BackupRestore().ShowDialog();
        }

        private void toolStripMenuItem_30_Click(object sender, EventArgs e)
        {
            new Frm_SearchLoos().ShowDialog();
        }

        private void toolStripMenuItem_31_Click(object sender, EventArgs e)
        {
        }

        private void toolStripMenuItem_32_Click(object sender, EventArgs e)
        {
            new SMSpanel().ShowDialog();
        }

        private void toolStripMenuItem_33_Click(object sender, EventArgs e)
        {
            new Frm_SMSPanel().ShowDialog();
        }

        private void toolStripMenuItem_34_Click(object sender, EventArgs e)
        {
            bool flag = false;
            try
            {
                flag = Convert.ToBoolean(this.class2_0.method_5("SELECT Tick1 FROM ZTabel1 where ID = 1"));
            }
            catch
            {
                flag = false;
            }
            if (flag)
            {
                string signature = "";
                string str2 = "";
                try
                {
                    signature = this.class2_0.method_5("SELECT Text2 FROM ZTabel1 where ID = 1");
                    str2 = this.class2_0.method_5("SELECT Text3 FROM ZTabel1 where ID = 1");
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطا در برقراری ارتباط با پایگاه داده12459");
                    return;
                }
                this.Cursor = Cursors.WaitCursor;
                try
                {
                    if (str2 == "parsgreensms")
                    {
                        try
                        {
                            this.Cursor = Cursors.WaitCursor;
                            ProfileService service = new ProfileService();
                            string str3 = service.GetCredit(signature).ToString();
                            try
                            {
                                if (str3 != string.Empty)
                                {
                                    str3 = string.Format("{0:N0}", double.Parse(str3.Replace(",", "")));
                                }
                            }
                            catch
                            {
                            }
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show("میزان اعتبار حساب کاربری شما " + str3 + " ریال می باشد\r\n------------------------------------------------\r\nبرای شارژ پنل وب سرویس لطفا با شماره 09139667484 تماس بگیرید", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                        }
                        catch (Exception exception2)
                        {
                            this.Cursor = Cursors.Arrow;
                            MessageBox.Show(exception2.Message + "خطا در برقراری ارتباط با مرکز");
                        }
                    }
                    else
                    {
                        string username = signature;
                        string password = str2;
                        v2 v = new v2();
                        string str6 = v.GetCredit(username, password).ToString();
                        try
                        {
                            if (str6 != string.Empty)
                            {
                                str6 = string.Format("{0:N0}", double.Parse(str6.Replace(",", "")));
                            }
                        }
                        catch
                        {
                        }
                        this.Cursor = Cursors.Arrow;
                        MessageBox.Show("میزان اعتبار حساب کاربری شما " + str6 + " ریال می باشد", "پیغام", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                    }
                    return;
                }
                catch (Exception exception3)
                {
                    this.Cursor = Cursors.Arrow;
                    MessageBox.Show(exception3.Message + "\r\nخطا در برقراری ارتباط با مرکز-لطفا اتصال اینترنت خود را چک کنید و مجددا سعی نمایید");
                    return;
                }
            }
            MessageBox.Show("وب سرویس فعال نیست-برای فعال سازی وب سرویس به قسمت تنظیمات وب سرویس مراجعه کنید", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
        }

        private void toolStripMenuItem_36_Click(object sender, EventArgs e)
        {
            new Frm_Cash().ShowDialog();
        }

        private void toolStripMenuItem_37_Click(object sender, EventArgs e)
        {
            new Frm_Rprcash().ShowDialog();
        }

        private void toolStripMenuItem_39_Click(object sender, EventArgs e)
        {
            new Frm_MonthReport1().ShowDialog();
        }

        private void toolStripMenuItem_4_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void toolStripMenuItem_40_Click(object sender, EventArgs e)
        {
            new Frm_Taahod().ShowDialog();
        }

        private void toolStripMenuItem_42_Click(object sender, EventArgs e)
        {
            new Frm_Shop().ShowDialog();
        }

        private void toolStripMenuItem_44_Click(object sender, EventArgs e)
        {
            new Frm_ResidNote1().ShowDialog();
        }

        private void toolStripMenuItem_45_Click(object sender, EventArgs e)
        {
            new Printersetting().ShowDialog();
        }

        private void toolStripMenuItem_46_Click(object sender, EventArgs e)
        {
            new Frm_Users().ShowDialog();
        }

        private void toolStripMenuItem_47_Click(object sender, EventArgs e)
        {
            new Frm_BarPass().ShowDialog();
        }

        private void toolStripMenuItem_49_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog_1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    this.pictureBox1.Image = Image.FromFile(this.openFileDialog_1.FileName);
                    new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Background", "BGpic", this.openFileDialog_1.FileName);
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                try
                {
                    string filename = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Background", "BGpic").ToString();
                    this.pictureBox1.Image = Image.FromFile(filename);
                }
                catch
                {
                    this.pictureBox1.Image = Image.FromFile(Application.StartupPath + @"\DefaultPic.jpg");
                }
            }
        }

        private void toolStripMenuItem_50_Click(object sender, EventArgs e)
        {
            try
            {
                new Ini(Application.StartupPath + @"\UserSetting.ini").SetValue("Background", "BGpic", Application.StartupPath + @"\DefaultPic.jpg");
                string filename = new Ini(Application.StartupPath + @"\UserSetting.ini").GetValue("Background", "BGpic").ToString();
                this.pictureBox1.Image = Image.FromFile(filename);
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_52_Click(object sender, EventArgs e)
        {
            new Frm_About().ShowDialog();
        }

        private void toolStripMenuItem_53_Click(object sender, EventArgs e)
        {
            new Frm_Usernew().ShowDialog();
        }

        private void toolStripMenuItem_54_Click(object sender, EventArgs e)
        {
            new Frm_CashTotalbill().ShowDialog();
        }

        private void toolStripMenuItem_55_Click(object sender, EventArgs e)
        {
            new Frm_Personel().ShowDialog();
        }

        private void toolStripMenuItem_56_Click(object sender, EventArgs e)
        {
            new Frm_TamirReport().ShowDialog();
        }

        private void toolStripMenuItem_57_Click(object sender, EventArgs e)
        {
            new Frm_AccessoryReport().ShowDialog();
        }

        private void toolStripMenuItem_58_Click(object sender, EventArgs e)
        {
            new Frm_Pos().ShowDialog();
        }

        private void toolStripMenuItem_59_Click(object sender, EventArgs e)
        {
            new Frm_Capture1().ShowDialog();
        }

        private void toolStripMenuItem_6_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SbtSefaresh().ShowDialog();
            string str = "1";
            int num = 0;
            string str2 = "";
            do
            {
                try
                {
                    num++;
                    str2 = this.class2_0.method_5("SELECT MAX(ID) FROM Orders");
                    str = "2";
                }
                catch
                {
                    if (num > 10)
                    {
                        str = "2";
                    }
                }
            }
            while (str == "1");
            this.lbl_Maxorderid.Text = str2;
            this.Cursor = Cursors.Arrow;
        }

        private void toolStripMenuItem_60_Click(object sender, EventArgs e)
        {
            Class10.probleminfo_0.ShowDialog();
        }

        private void toolStripMenuItem_61_Click(object sender, EventArgs e)
        {
            new Frm_Userindex().ShowDialog();
        }

        private void toolStripMenuItem_62_Click(object sender, EventArgs e)
        {
            new Z_Comgroup().ShowDialog();
        }

        private void toolStripMenuItem_63_Click(object sender, EventArgs e)
        {
            new Frm_SearchO3Left().ShowDialog();
        }

        private void toolStripMenuItem_64_Click(object sender, EventArgs e)
        {
            new Frm_UsersWork().ShowDialog();
        }

        private void toolStripMenuItem_65_Click(object sender, EventArgs e)
        {
            new Frm_Rprcomused().ShowDialog();
        }

        private void toolStripMenuItem_66_Click(object sender, EventArgs e)
        {
        }

        private void toolStripMenuItem_67_Click(object sender, EventArgs e)
        {
            new Frm_Hesabdaftari1().ShowDialog();
        }

        private void toolStripMenuItem_68_Click(object sender, EventArgs e)
        {
            new Frm_HesabCtmAll().ShowDialog();
        }

        private void toolStripMenuItem_69_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_SelectDate().ShowDialog();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_7_Click(object sender, EventArgs e)
        {
            new Frm_SbtTwork().ShowDialog();
        }

        private void toolStripMenuItem_70_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_Faktorkharid().ShowDialog();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_71_Click(object sender, EventArgs e)
        {
            this.string_10 = "Y";
            if (!this.lrJrAuadUiV.IsBusy)
            {
                this.lrJrAuadUiV.RunWorkerAsync();
            }
        }

        private void toolStripMenuItem_72_Click(object sender, EventArgs e)
        {
            try
            {
                new Frm_EslahDate().ShowDialog();
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "خطای غیر منتظره", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
        }

        private void toolStripMenuItem_8_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                string str = "";
                try
                {
                    str = this.class2_0.method_5("SELECT MAX(id) FROM Repairman");
                }
                catch
                {
                    str = "";
                }
                if (str == "")
                {
                    MessageBox.Show("لطفا قبل از ثبت تعمیر اقدامات زیر را انجام دهید:\r\n1-ثبت تعمیرکار ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
                }
                else
                {
                    new Frm_SbtTamir().ShowDialog();
                }
            }
            catch (Exception exception)
            {
                this.Cursor = Cursors.Arrow;
                MessageBox.Show(exception.Message + "در هنگام نمایش فرم ثبت تعمیر خطایی رخ داده است", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
            }
            this.Cursor = Cursors.Arrow;
        }

        private void toolStripMenuItem_9_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            new Frm_SbtTahvil().ShowDialog();
            this.Cursor = Cursors.Arrow;
        }

        public void UnZip(string zipFile, string folderPath)
        {
            try
            {
                MethodInvoker method = null;
                if (!System.IO.File.Exists(zipFile))
                {
                    throw new FileNotFoundException();
                }
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                Shell shell = (Shell) Activator.CreateInstance(System.Type.GetTypeFromCLSID(new Guid("13709620-C279-11CE-A49E-444553540000")));
                Folder folder = shell.NameSpace(folderPath);
                Folder folder2 = shell.NameSpace(zipFile);
                int i = 1;
                foreach (object obj2 in folder2.Items())
                {
                    i++;
                    folder.CopyHere(obj2, 20);
                    if (method == null)
                    {
                        method = () => this.progressBar1.Value = i;
                    }
                    base.BeginInvoke(method);
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message + "خطا در آپدیت" + Path.GetTempPath() + this.string_9);
                Application.Exit();
            }
        }

        private void vGersIlkbPX_Click(object sender, EventArgs e)
        {
            new Frm_Searchtaahod().ShowDialog();
        }

        private void webClient_0_DownloadFileCompleted(object sender, AsyncCompletedEventArgs e)
        {
            this.progressBar1.Value = 0;
            this.progressBar1.Maximum = 100;
            this.Refresh();
            if (!this.backgroundWorker_0.IsBusy)
            {
                this.backgroundWorker_0.RunWorkerAsync();
            }
        }

        private void webClient_0_DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            this.progressBar1.Value = e.ProgressPercentage;
        }

        private void WgcrnBiXnr4(object sender, EventArgs e)
        {
            try
            {
                string str = "1";
                int num = 0;
                string str2 = "";
                do
                {
                    try
                    {
                        num++;
                        str2 = this.class2_0.method_5("SELECT MAX(ID) FROM Orders");
                        str = "2";
                    }
                    catch
                    {
                        if (num > 10)
                        {
                            str = "2";
                        }
                    }
                }
                while (str == "1");
                this.lbl_Maxorderid.Text = str2;
                PersianCalendar calendar = new PersianCalendar();
                string str3 = "";
                string str4 = "";
                this.int_1 = calendar.GetMonth(DateTime.Now);
                this.int_0 = calendar.GetDayOfMonth(DateTime.Now);
                if (this.int_1 < 10)
                {
                    str3 = "0";
                }
                if (this.int_0 < 10)
                {
                    str4 = "0";
                }
                this.string_5 = string.Concat(new object[] { calendar.GetYear(DateTime.Now), "/", str3, calendar.GetMonth(DateTime.Now), "/", str4, calendar.GetDayOfMonth(DateTime.Now) });
                if (this.int_0 != 0x1f)
                {
                    this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                    this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                    this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                    this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                }
                string str5 = "1";
                do
                {
                    try
                    {
                        this.string_0 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                        this.string_1 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 < '" + this.string_5 + "'  ");
                        this.string_2 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                        this.string_3 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                        str5 = "2";
                    }
                    catch
                    {
                        str5 = "2";
                    }
                }
                while (str5 == "1");
            }
            catch
            {
            }
            try
            {
                this.lbl_Tarikh.Text = this.string_5;
                try
                {
                    if (this.int_0 != 0x1f)
                    {
                        this.dateTime_0 = Convert.ToDateTime(this.string_5).AddDays(2.0);
                        this.string_6 = this.dateTime_0.ToString("yyyy/MM/dd");
                        this.dateTime_1 = Convert.ToDateTime(this.string_5).AddDays(1.0);
                        this.string_7 = this.dateTime_1.ToString("yyyy/MM/dd");
                    }
                    string str6 = "";
                    string str7 = "";
                    string str8 = "";
                    string str9 = "1";
                    int num2 = 0;
                    do
                    {
                        try
                        {
                            num2++;
                            str6 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_6 + "' ");
                            str7 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_7 + "' ");
                            str8 = this.class2_0.method_5("SELECT COUNT(*) FROM Check1 where Receipt = 0 And Date_2 =  '" + this.string_5 + "' ");
                            str9 = "2";
                        }
                        catch
                        {
                            if (num2 > 10)
                            {
                                str9 = "2";
                            }
                        }
                    }
                    while (str9 == "1");
                    this.txtcheck.Text = str6.ToString();
                    this.txtcheck1.Text = str7.ToString();
                    int num3 = Convert.ToInt32(str6);
                    int num4 = Convert.ToInt32(str7);
                    int num5 = Convert.ToInt32(str8);
                    if (num3 <= 0)
                    {
                        this.lblcheck.Visible = false;
                        this.txtcheck.Visible = false;
                        this.btncheck.Visible = false;
                    }
                    if (num4 <= 0)
                    {
                        this.lblcheck1.Visible = false;
                        this.txtcheck1.Visible = false;
                        this.swRrimoXacA.Visible = false;
                    }
                    if (num5 <= 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str8 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = false;
                        this.timer_0.Stop();
                    }
                    if ((this.int_1 >= 7) & (this.int_0 == 30))
                    {
                        if (num3 > 0)
                        {
                            this.txtcheck1.Text = str6.ToString();
                            this.lblcheck1.Visible = true;
                            this.txtcheck1.Visible = true;
                            this.swRrimoXacA.Visible = true;
                        }
                    }
                    else if (num3 > 0)
                    {
                        this.lblcheck.Visible = true;
                        this.txtcheck.Visible = true;
                        this.btncheck.Visible = true;
                    }
                    if (num4 > 0)
                    {
                        this.lblcheck1.Visible = true;
                        this.txtcheck1.Visible = true;
                        this.swRrimoXacA.Visible = true;
                    }
                    if (num5 > 0)
                    {
                        this.lblcheck2.Text = "تاریخ سررسید " + str8 + " چک فرا رسیده است";
                        this.lblcheck2.Visible = true;
                        this.timer_0.Start();
                    }
                }
                catch
                {
                }
            }
            catch
            {
            }
        }

        private void ykbriNqXowh(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    Dns.GetHostEntry("docs.google.com");
                    Dns.GetHostEntry("www.noghtehchinhesab.ir");
                }
                catch
                {
                    Cursor.Current = Cursors.Default;
                    MessageBox.Show("ارتباط با اینترنت برقرار نیست");
                    return;
                }
                if (remoteCertificateValidationCallback_0 == null)
                {
                    remoteCertificateValidationCallback_0 = new RemoteCertificateValidationCallback(Frm_Asli.smethod_0);
                }
                ServicePointManager.ServerCertificateValidationCallback = remoteCertificateValidationCallback_0;
                Stream stream = new WebClient().OpenRead("https://docs.google.com/document/export?format=txt&id=1-4-HsEacJODc_RRyG9rC52JaJ4FsZhB60SXaYNgR-10&token=AC4w5Vhh4FGJBize4ALUfOi2xZtl4XD0zQ%3A1481180213508");
                string str = "";
                string str2 = "";
                string str3 = "";
                string fileVersion = "";
                string text = "";
                StreamReader reader = new StreamReader(stream);
                string[] strArray = reader.ReadToEnd().Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);
                int num = 1;
                foreach (string str7 in strArray)
                {
                    switch (num)
                    {
                        case 1:
                            str = str7;
                            break;

                        case 2:
                            str2 = str7;
                            break;

                        case 3:
                            str3 = str7;
                            break;

                        case 4:
                            text = str7;
                            break;
                    }
                    num++;
                }
                if (text.Length > 20)
                {
                    MessageBox.Show(text);
                    if (text.Contains("close"))
                    {
                        return;
                    }
                }
                if (str == "YesPer")
                {
                    try
                    {
                        FileVersionInfo.GetVersionInfo(Application.StartupPath + @"\Update.exe");
                        fileVersion = FileVersionInfo.GetVersionInfo(Application.StartupPath + @"\Update.exe").FileVersion;
                    }
                    catch
                    {
                    }
                    if (str2 != fileVersion)
                    {
                        Cursor.Current = Cursors.Default;
                        if (MessageBox.Show("ابتدا باید نسخه جدید دستیار آپدیت دانلود شود...آیا می خواهید ادامه دهید؟", "اخطار", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign) == DialogResult.Yes)
                        {
                            if (!str3.Contains("YUpdate"))
                            {
                                Cursor.Current = Cursors.Default;
                                MessageBox.Show("برنامه آپدیت در دسترس نیست");
                            }
                            else
                            {
                                this.string_9 = str3;
                                this.webClient_0.DownloadFileCompleted += new AsyncCompletedEventHandler(this.webClient_0_DownloadFileCompleted);
                                this.webClient_0.DownloadProgressChanged += new DownloadProgressChangedEventHandler(this.webClient_0_DownloadProgressChanged);
                                this.webClient_0.DownloadFileAsync(new Uri("http://noghtehchinhesab.ir/uploads/docs/" + this.string_9), Path.GetTempPath() + this.string_9);
                            }
                        }
                        return;
                    }
                }
                if (System.IO.File.Exists(Application.StartupPath + @"\Update.exe"))
                {
                    this.int_2 = 1;
                    this.Refresh();
                    base.Close();
                }
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message);
            }
        }
    }
}

