namespace Mobile_Accounting
{
    using Atf.UI;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;
    using Telerik.WinControls.UI;

    public class Frm_MonthReport : Form
    {
        private RadButton btn_Exit;
        private RadButton btn_mohasebe;
        private RadButton btn_nemoodar;
        private Class2 class2_0;
        private DateTimeSelector dateTimeSelector1;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private IContainer icontainer_0;
        private Label label1;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label15;
        private Label label17;
        private Label label18;
        private Label label19;
        private Label label2;
        private Label label20;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label lbl_makhfi1;
        private Label lbl_Wait;
        private ProgressBar progressBar1;
        private string string_0;
        private string string_1;
        private string string_10;
        private string string_11;
        private string string_12;
        private string string_13;
        private string string_14;
        private string string_2;
        private string string_3;
        private string string_4;
        private string string_5;
        private string string_6;
        private string string_7;
        private string string_8;
        private string string_9;
        private System.Windows.Forms.TextBox txt_Costs;
        private System.Windows.Forms.TextBox txt_counfastserv;
        private DateTimeSelector txt_Date;
        private System.Windows.Forms.TextBox txt_Delorder;
        private System.Windows.Forms.TextBox txt_distamir;
        private System.Windows.Forms.TextBox txt_fastservam;
        private System.Windows.Forms.TextBox txt_hoghoogh;
        private System.Windows.Forms.TextBox txt_loos;
        private System.Windows.Forms.TextBox txt_NDelorder;
        private System.Windows.Forms.TextBox txt_NROrder;
        private System.Windows.Forms.TextBox txt_Profit;
        private System.Windows.Forms.TextBox txt_ROrder;
        private System.Windows.Forms.TextBox txt_SoodRpair;
        private System.Windows.Forms.TextBox txt_SoodSales;
        private System.Windows.Forms.TextBox txt_TOrder;
        private System.Windows.Forms.TextBox txt_TotalProfit;
        private System.Windows.Forms.TextBox txt_Year;

        public Frm_MonthReport()
        {
            Class16.AhRyqQNzr6TmT();
            this.class2_0 = new Class2();
            this.InitializeComponent();
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void btn_mohasebe_Click(object sender, EventArgs e)
        {
            if ((((this.txt_Date.Text == "") | (this.txt_Date == null)) | (this.dateTimeSelector1.Text == "")) | (this.dateTimeSelector1 == null))
            {
                MessageBox.Show("لطفا محدوده زمانی محاسبه گزارش را انتخاب نمایید");
            }
            else
            {
                string text = this.txt_Date.GetText("yyyy/MM/dd");
                string str2 = this.dateTimeSelector1.GetText("yyyy/MM/dd");
                if (Convert.ToInt32(this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Delivered=1 and Repaired=1 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ")) == 0)
                {
                    MessageBox.Show("برای استفاده از این قسمت حداقل باید بین تاریخ موردنظر یک سفارش ثبت،تعمیر و تحویل شده باشد");
                }
                else
                {
                    try
                    {
                        this.progressBar1.Value = 1;
                        this.string_0 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.string_14 = this.class2_0.method_5("SELECT COUNT(*) FROM Laptop where Text1 BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.progressBar1.Value = 3;
                        this.string_1 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=1 And Nashod=0 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.string_13 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=1 And Nashod=1 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.string_2 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Repaired=0 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.progressBar1.Value = 6;
                        this.string_3 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Delivered=1 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.string_4 = this.class2_0.method_5("SELECT COUNT(*) FROM Orders where Delivered=0 And Reg_Date BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.progressBar1.Value = 9;
                        double num2 = 0.0;
                        double num3 = 0.0;
                        try
                        {
                            num2 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 "));
                        }
                        catch
                        {
                            num2 = 0.0;
                        }
                        try
                        {
                            num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 "));
                        }
                        catch
                        {
                            num3 = 0.0;
                        }
                        double num4 = num2 - num3;
                        this.string_6 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + text + "' And '" + str2 + "' ");
                        this.string_7 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", text, "' And '", str2, "' " }));
                        if (this.string_6 == "")
                        {
                            this.string_6 = "0";
                        }
                        if (this.string_7 == "")
                        {
                            this.string_7 = "0";
                        }
                        double num5 = Convert.ToDouble(this.string_6) + Convert.ToDouble(this.string_7);
                        this.string_5 = Convert.ToString(num5);
                        this.progressBar1.Value = 12;
                        this.string_8 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + text + "' And '" + str2 + "' And Tick1 = 0 ");
                        this.string_9 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + text + "' And '" + str2 + "' And Tick1 = 1 ");
                        this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + text + "' And '" + str2 + "' ");
                        if (this.string_8 == "")
                        {
                            this.string_8 = "0";
                        }
                        if (this.string_9 == "")
                        {
                            this.string_9 = "0";
                        }
                        if (this.string_10 == "")
                        {
                            this.string_10 = "0";
                        }
                        double num6 = Convert.ToDouble(this.string_9) + Convert.ToDouble(this.string_10);
                        this.progressBar1.Value = 15;
                        string str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", text, "' And '", str2, "' " }));
                        if (str3 == "")
                        {
                            str3 = "0";
                        }
                        string str4 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 ");
                        string str5 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + text + "' And '" + str2 + "' And Delivered = 1 ");
                        if (str4 == "")
                        {
                            str4 = "0";
                        }
                        if (str5 == "")
                        {
                            str5 = "0";
                        }
                        this.progressBar1.Value = 0x15;
                        double num7 = Convert.ToDouble(str4) - Convert.ToDouble(str5);
                        this.string_11 = Convert.ToString(num7);
                        string str6 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", text, "' And '", str2, "' " }));
                        string str7 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + text + "' And '" + str2 + "' ");
                        if (str6 == "")
                        {
                            str6 = "0";
                        }
                        if (str7 == "")
                        {
                            str7 = "0";
                        }
                        this.progressBar1.Value = 30;
                        double num8 = (Convert.ToDouble(str6) - Convert.ToDouble(str7)) + num4;
                        this.string_12 = Convert.ToString(num8);
                        this.progressBar1.Value = 0x20;
                        double num9 = (Convert.ToDouble(this.string_11) + Convert.ToDouble(this.string_12)) + Convert.ToDouble(str3);
                        double num10 = ((((Convert.ToDouble(this.string_11) + Convert.ToDouble(this.string_12)) + Convert.ToDouble(str3)) - Convert.ToDouble(this.string_5)) - Convert.ToDouble(this.string_8)) - Convert.ToDouble(num6);
                        this.txt_fastservam.Text = str3;
                        this.txt_counfastserv.Text = this.string_14;
                        this.txt_TOrder.Text = this.string_0;
                        this.txt_ROrder.Text = this.string_1;
                        this.txt_NROrder.Text = this.string_2;
                        this.txt_Delorder.Text = this.string_3;
                        this.txt_NDelorder.Text = this.string_4;
                        this.txt_distamir.Text = this.string_13;
                        this.txt_Costs.Text = this.string_8;
                        this.txt_hoghoogh.Text = num6.ToString();
                        this.txt_loos.Text = this.string_5;
                        this.txt_SoodRpair.Text = this.string_11;
                        this.txt_SoodSales.Text = this.string_12;
                        this.txt_Profit.Text = Convert.ToString(num10);
                        this.txt_TotalProfit.Text = Convert.ToString(num9);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message + "----به دلیل بروز مشکل عملیات انجام نشد", "اخطار", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    }
                }
            }
        }

        private void btn_nemoodar_Click(object sender, EventArgs e)
        {
            try
            {
                this.lbl_makhfi1.Visible = true;
                this.lbl_Wait.Visible = true;
                this.btn_mohasebe.Enabled = false;
                this.btn_nemoodar.Enabled = false;
                this.btn_Exit.Enabled = false;
                this.Refresh();
                this.Cursor = Cursors.WaitCursor;
                string str8 = this.txt_Year.Text + "/01/01";
                string str9 = this.txt_Year.Text + "/01/31";
                string str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                string str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num2 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                string str = Convert.ToString(num2);
                string str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                string str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                string str7 = Convert.ToString(str10);
                double num3 = 0.0;
                double num4 = 0.0;
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                double num5 = num3 - num4;
                string str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                string str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                double num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                string str5 = Convert.ToString(num6);
                string str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                string str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                double num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                string str6 = Convert.ToString(num7);
                double num8 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/02/01";
                str9 = this.txt_Year.Text + "/02/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num9 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num9);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num10 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/03/01";
                str9 = this.txt_Year.Text + "/03/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num11 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num11);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num12 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/04/01";
                str9 = this.txt_Year.Text + "/04/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num13 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num13);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num14 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/05/01";
                str9 = this.txt_Year.Text + "/05/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num15 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num15);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num16 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/06/01";
                str9 = this.txt_Year.Text + "/06/31";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num17 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num17);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num18 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/07/01";
                str9 = this.txt_Year.Text + "/07/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num19 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num19);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num20 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/08/01";
                str9 = this.txt_Year.Text + "/08/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num21 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num21);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num22 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/09/01";
                str9 = this.txt_Year.Text + "/09/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num23 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num23);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num24 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/10/01";
                str9 = this.txt_Year.Text + "/10/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num25 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num25);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num26 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/11/01";
                str9 = this.txt_Year.Text + "/11/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num27 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num27);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num28 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                str8 = this.txt_Year.Text + "/12/01";
                str9 = this.txt_Year.Text + "/12/30";
                str2 = this.class2_0.method_5("SELECT Sum(Amount) FROM LoosT where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                str3 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 4, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str2 == "")
                {
                    str2 = "0";
                }
                if (str3 == "")
                {
                    str3 = "0";
                }
                double num29 = Convert.ToDouble(str2) + Convert.ToDouble(str3);
                str = Convert.ToString(num29);
                str10 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 0x63, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                if (str10 == "")
                {
                    str10 = "0";
                }
                str7 = Convert.ToString(str10);
                str4 = this.class2_0.method_5("SELECT Sum(Price_Sum) FROM Costs where Date_1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                this.string_10 = this.class2_0.method_5("SELECT Sum(Namemodel) FROM Otherset where Date1 BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (this.string_10 == "")
                {
                    this.string_10 = "0";
                }
                if (str4 == "")
                {
                    str4 = "0";
                }
                str4 = (Convert.ToDouble(str4) + Convert.ToDouble(this.string_10)).ToString();
                str11 = this.class2_0.method_5("SELECT Sum(Repair_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                try
                {
                    num3 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(Com_Cost) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num3 = 0.0;
                }
                try
                {
                    num4 = Convert.ToDouble(this.class2_0.method_5("SELECT Sum(ComTSPrice) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 "));
                }
                catch
                {
                    num4 = 0.0;
                }
                num5 = num3 - num4;
                str12 = this.class2_0.method_5("SELECT Sum(Takhfif) FROM Orders where Delivered_Date BETWEEN '" + str8 + "' And '" + str9 + "' And Delivered = 1 ");
                if (str11 == "")
                {
                    str11 = "0";
                }
                if (str12 == "")
                {
                    str12 = "0";
                }
                this.progressBar1.Value = 0x15;
                num6 = (Convert.ToDouble(str11) - Convert.ToDouble(str12)) + Convert.ToDouble(num5);
                str5 = Convert.ToString(num6);
                str13 = this.class2_0.method_5(string.Concat(new object[] { "SELECT Sum(Amount) FROM CashAccount where Type = '", 3, "' And Date_1 BETWEEN '", str8, "' And '", str9, "' " }));
                str14 = this.class2_0.method_5("SELECT Sum(Com_TSPrice) FROM FaktorTabel where PaymentDate BETWEEN '" + str8 + "' And '" + str9 + "' ");
                if (str13 == "")
                {
                    str13 = "0";
                }
                if (str14 == "")
                {
                    str14 = "0";
                }
                num7 = Convert.ToDouble(str13) - Convert.ToDouble(str14);
                str6 = Convert.ToString(num7);
                double num30 = (((Convert.ToDouble(str5) + Convert.ToDouble(str6)) + Convert.ToDouble(str7)) - Convert.ToDouble(str)) - Convert.ToDouble(str4);
                Frm_Chart chart2 = new Frm_Chart {
                    DataYear = this.txt_Year.Text,
                    finalsood1 = num8.ToString(),
                    finalsoodord2 = num10.ToString(),
                    finalsoodkhor3 = num12.ToString(),
                    finalsoodtir4 = num14.ToString(),
                    finalsoodmor5 = num16.ToString(),
                    finalsoodshah6 = num18.ToString(),
                    finalsoodmehr7 = num20.ToString(),
                    finalsoodaban8 = num22.ToString(),
                    finalsoodazar9 = num24.ToString(),
                    finalsooddey10 = num26.ToString(),
                    finalsoodbah11 = num28.ToString(),
                    finalsoodesf12 = num30.ToString()
                };
                chart2.ShowDialog();
                this.lbl_Wait.Visible = false;
                this.lbl_makhfi1.Visible = false;
                this.Cursor = Cursors.Arrow;
                this.btn_mohasebe.Enabled = true;
                this.btn_nemoodar.Enabled = true;
                this.btn_Exit.Enabled = true;
                this.Refresh();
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

        private void Frm_MonthReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                base.Close();
            }
        }

        private void Frm_MonthReport_Load(object sender, EventArgs e)
        {
            try
            {
                PersianCalendar calendar = new PersianCalendar();
                string str = "";
                str = calendar.GetYear(DateTime.Now).ToString();
                this.txt_Year.Text = str;
            }
            catch
            {
            }
        }

        private void InitializeComponent()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(Frm_MonthReport));
            this.groupBox1 = new GroupBox();
            this.progressBar1 = new ProgressBar();
            this.btn_mohasebe = new RadButton();
            this.groupBox2 = new GroupBox();
            this.dateTimeSelector1 = new DateTimeSelector();
            this.label13 = new Label();
            this.groupBox3 = new GroupBox();
            this.txt_Date = new DateTimeSelector();
            this.label15 = new Label();
            this.groupBox8 = new GroupBox();
            this.btn_nemoodar = new RadButton();
            this.label19 = new Label();
            this.txt_Year = new System.Windows.Forms.TextBox();
            this.groupBox7 = new GroupBox();
            this.label12 = new Label();
            this.txt_hoghoogh = new System.Windows.Forms.TextBox();
            this.label7 = new Label();
            this.label6 = new Label();
            this.txt_Costs = new System.Windows.Forms.TextBox();
            this.txt_loos = new System.Windows.Forms.TextBox();
            this.groupBox6 = new GroupBox();
            this.txt_fastservam = new System.Windows.Forms.TextBox();
            this.label11 = new Label();
            this.txt_TotalProfit = new System.Windows.Forms.TextBox();
            this.txt_Profit = new System.Windows.Forms.TextBox();
            this.label20 = new Label();
            this.txt_SoodRpair = new System.Windows.Forms.TextBox();
            this.txt_SoodSales = new System.Windows.Forms.TextBox();
            this.label5 = new Label();
            this.label8 = new Label();
            this.label4 = new Label();
            this.groupBox5 = new GroupBox();
            this.label10 = new Label();
            this.txt_counfastserv = new System.Windows.Forms.TextBox();
            this.label9 = new Label();
            this.txt_TOrder = new System.Windows.Forms.TextBox();
            this.txt_distamir = new System.Windows.Forms.TextBox();
            this.label18 = new Label();
            this.txt_Delorder = new System.Windows.Forms.TextBox();
            this.txt_NDelorder = new System.Windows.Forms.TextBox();
            this.txt_ROrder = new System.Windows.Forms.TextBox();
            this.label17 = new Label();
            this.label3 = new Label();
            this.label2 = new Label();
            this.txt_NROrder = new System.Windows.Forms.TextBox();
            this.label1 = new Label();
            this.btn_Exit = new RadButton();
            this.lbl_Wait = new Label();
            this.lbl_makhfi1 = new Label();
            this.groupBox1.SuspendLayout();
            this.btn_mohasebe.BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.btn_nemoodar.BeginInit();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.btn_Exit.BeginInit();
            base.SuspendLayout();
            this.groupBox1.Controls.Add(this.progressBar1);
            this.groupBox1.Controls.Add(this.btn_mohasebe);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox1.Location = new Point(4, 6);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new Size(660, 0x84);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "انتخاب تاریخ";
            this.progressBar1.Location = new Point(14, 80);
            this.progressBar1.MarqueeAnimationSpeed = 200;
            this.progressBar1.Maximum = 0x20;
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new Size(0x10b, 0x29);
            this.progressBar1.Style = ProgressBarStyle.Continuous;
            this.progressBar1.TabIndex = 0x23;
            this.btn_mohasebe.Cursor = Cursors.Hand;
            this.btn_mohasebe.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_mohasebe.Location = new Point(14, 0x1d);
            this.btn_mohasebe.Name = "btn_mohasebe";
            this.btn_mohasebe.Size = new Size(0x10b, 0x2a);
            this.btn_mohasebe.TabIndex = 7;
            this.btn_mohasebe.Text = "انجام محاسبه";
            this.btn_mohasebe.Click += new EventHandler(this.btn_mohasebe_Click);
            this.groupBox2.Controls.Add(this.dateTimeSelector1);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Location = new Point(0x128, 0x47);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new Size(0x163, 0x35);
            this.groupBox2.TabIndex = 0x22;
            this.groupBox2.TabStop = false;
            this.dateTimeSelector1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.dateTimeSelector1.Location = new Point(0x5c, 0x12);
            this.dateTimeSelector1.Name = "dateTimeSelector1";
            this.dateTimeSelector1.RightToLeft = RightToLeft.No;
            this.dateTimeSelector1.Size = new Size(0x90, 0x1d);
            this.dateTimeSelector1.TabIndex = 0x2d;
            this.dateTimeSelector1.UsePersianFormat = true;
            this.label13.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label13.Location = new Point(0xf3, 0x15);
            this.label13.Name = "label13";
            this.label13.Size = new Size(50, 0x15);
            this.label13.TabIndex = 0x20;
            this.label13.Text = "تا تاریخ:";
            this.groupBox3.Controls.Add(this.txt_Date);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Location = new Point(0x128, 0x13);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new Size(0x163, 0x34);
            this.groupBox3.TabIndex = 0x21;
            this.groupBox3.TabStop = false;
            this.txt_Date.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Date.Location = new Point(0x5c, 0x13);
            this.txt_Date.Name = "txt_Date";
            this.txt_Date.RightToLeft = RightToLeft.No;
            this.txt_Date.Size = new Size(0x90, 0x1d);
            this.txt_Date.TabIndex = 0x2c;
            this.txt_Date.UsePersianFormat = true;
            this.label15.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label15.Location = new Point(0xf3, 0x15);
            this.label15.Name = "label15";
            this.label15.Size = new Size(50, 0x15);
            this.label15.TabIndex = 0x20;
            this.label15.Text = "از تاریخ:";
            this.groupBox8.Controls.Add(this.btn_nemoodar);
            this.groupBox8.Controls.Add(this.label19);
            this.groupBox8.Controls.Add(this.txt_Year);
            this.groupBox8.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox8.Location = new Point(4, 6);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new Size(0xa9, 0x84);
            this.groupBox8.TabIndex = 8;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "نمودار سود خالص سالانه";
            this.groupBox8.Visible = false;
            this.btn_nemoodar.Cursor = Cursors.Hand;
            this.btn_nemoodar.Enabled = false;
            this.btn_nemoodar.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_nemoodar.Location = new Point(40, 0x5c);
            this.btn_nemoodar.Name = "btn_nemoodar";
            this.btn_nemoodar.Size = new Size(0x59, 0x1f);
            this.btn_nemoodar.TabIndex = 9;
            this.btn_nemoodar.TabStop = false;
            this.btn_nemoodar.Text = "نمایش نمودار";
            this.btn_nemoodar.Click += new EventHandler(this.btn_nemoodar_Click);
            this.label19.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.label19.Location = new Point(14, 0x1d);
            this.label19.Name = "label19";
            this.label19.Size = new Size(0x8a, 0x15);
            this.label19.TabIndex = 0x25;
            this.label19.Text = "سال مورد نظر را وارد نمایید";
            this.txt_Year.Enabled = false;
            this.txt_Year.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Year.Location = new Point(0x2f, 0x38);
            this.txt_Year.Name = "txt_Year";
            this.txt_Year.Size = new Size(0x4b, 30);
            this.txt_Year.TabIndex = 8;
            this.txt_Year.TabStop = false;
            this.txt_Year.Text = "1393";
            this.txt_Year.TextAlign = HorizontalAlignment.Center;
            this.txt_Year.KeyPress += new KeyPressEventHandler(this.txt_Year_KeyPress);
            this.groupBox7.Controls.Add(this.label12);
            this.groupBox7.Controls.Add(this.txt_hoghoogh);
            this.groupBox7.Controls.Add(this.label7);
            this.groupBox7.Controls.Add(this.label6);
            this.groupBox7.Controls.Add(this.txt_Costs);
            this.groupBox7.Controls.Add(this.txt_loos);
            this.groupBox7.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox7.Location = new Point(8, 140);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new Size(0x14d, 0x87);
            this.groupBox7.TabIndex = 0x19;
            this.groupBox7.TabStop = false;
            this.groupBox7.Text = "هزینه ها";
            this.label12.ForeColor = Color.DarkRed;
            this.label12.Location = new Point(0x97, 0x42);
            this.label12.Name = "label12";
            this.label12.Size = new Size(0xab, 0x15);
            this.label12.TabIndex = 0x11;
            this.label12.Text = "حقوق و دستمزد پرسنل و تعمیرکار:";
            this.txt_hoghoogh.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_hoghoogh.Location = new Point(10, 0x3f);
            this.txt_hoghoogh.Name = "txt_hoghoogh";
            this.txt_hoghoogh.ReadOnly = true;
            this.txt_hoghoogh.Size = new Size(0x88, 30);
            this.txt_hoghoogh.TabIndex = 0x12;
            this.txt_hoghoogh.TabStop = false;
            this.txt_hoghoogh.TextAlign = HorizontalAlignment.Center;
            this.txt_hoghoogh.TextChanged += new EventHandler(this.txt_hoghoogh_TextChanged);
            this.label7.ForeColor = Color.DarkRed;
            this.label7.Location = new Point(0x95, 0x1f);
            this.label7.Name = "label7";
            this.label7.Size = new Size(0x63, 0x15);
            this.label7.TabIndex = 15;
            this.label7.Text = "هزینه های عمومی:";
            this.label6.ForeColor = Color.Red;
            this.label6.Location = new Point(0x97, 0x65);
            this.label6.Name = "label6";
            this.label6.Size = new Size(90, 0x15);
            this.label6.TabIndex = 13;
            this.label6.Text = "ضرر و زیان مالی:";
            this.txt_Costs.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Costs.Location = new Point(10, 0x1b);
            this.txt_Costs.Name = "txt_Costs";
            this.txt_Costs.ReadOnly = true;
            this.txt_Costs.Size = new Size(0x88, 30);
            this.txt_Costs.TabIndex = 0x10;
            this.txt_Costs.TabStop = false;
            this.txt_Costs.TextAlign = HorizontalAlignment.Center;
            this.txt_Costs.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.txt_loos.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_loos.Location = new Point(10, 0x62);
            this.txt_loos.Name = "txt_loos";
            this.txt_loos.ReadOnly = true;
            this.txt_loos.Size = new Size(0x88, 30);
            this.txt_loos.TabIndex = 14;
            this.txt_loos.TabStop = false;
            this.txt_loos.TextAlign = HorizontalAlignment.Center;
            this.txt_loos.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.groupBox6.Controls.Add(this.txt_fastservam);
            this.groupBox6.Controls.Add(this.label11);
            this.groupBox6.Controls.Add(this.txt_TotalProfit);
            this.groupBox6.Controls.Add(this.txt_Profit);
            this.groupBox6.Controls.Add(this.label20);
            this.groupBox6.Controls.Add(this.txt_SoodRpair);
            this.groupBox6.Controls.Add(this.txt_SoodSales);
            this.groupBox6.Controls.Add(this.label5);
            this.groupBox6.Controls.Add(this.label8);
            this.groupBox6.Controls.Add(this.label4);
            this.groupBox6.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox6.Location = new Point(8, 0x119);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new Size(0x14d, 0xc5);
            this.groupBox6.TabIndex = 0x1b;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "سود فروشگاه";
            this.txt_fastservam.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_fastservam.Location = new Point(10, 0x38);
            this.txt_fastservam.Name = "txt_fastservam";
            this.txt_fastservam.ReadOnly = true;
            this.txt_fastservam.Size = new Size(0x88, 30);
            this.txt_fastservam.TabIndex = 0x17;
            this.txt_fastservam.TabStop = false;
            this.txt_fastservam.TextAlign = HorizontalAlignment.Center;
            this.txt_fastservam.TextChanged += new EventHandler(this.txt_fastservam_TextChanged);
            this.label11.ForeColor = Color.DarkBlue;
            this.label11.Location = new Point(0x95, 0x3d);
            this.label11.Name = "label11";
            this.label11.Size = new Size(0x91, 0x15);
            this.label11.TabIndex = 0x16;
            this.label11.Text = "سود حاصل از خدمات فوری:";
            this.txt_TotalProfit.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_TotalProfit.Location = new Point(10, 0x7e);
            this.txt_TotalProfit.Name = "txt_TotalProfit";
            this.txt_TotalProfit.ReadOnly = true;
            this.txt_TotalProfit.Size = new Size(0x88, 30);
            this.txt_TotalProfit.TabIndex = 0x15;
            this.txt_TotalProfit.TabStop = false;
            this.txt_TotalProfit.TextAlign = HorizontalAlignment.Center;
            this.txt_TotalProfit.TextChanged += new EventHandler(this.txt_TotalProfit_TextChanged);
            this.txt_Profit.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Profit.Location = new Point(10, 160);
            this.txt_Profit.Name = "txt_Profit";
            this.txt_Profit.ReadOnly = true;
            this.txt_Profit.Size = new Size(0x88, 30);
            this.txt_Profit.TabIndex = 0x13;
            this.txt_Profit.TabStop = false;
            this.txt_Profit.TextAlign = HorizontalAlignment.Center;
            this.txt_Profit.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.label20.ForeColor = Color.Indigo;
            this.label20.Location = new Point(0x92, 0x83);
            this.label20.Name = "label20";
            this.label20.Size = new Size(0x69, 0x15);
            this.label20.TabIndex = 20;
            this.label20.Text = "درآمد کل فروشگاه:";
            this.txt_SoodRpair.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SoodRpair.Location = new Point(10, 0x15);
            this.txt_SoodRpair.Name = "txt_SoodRpair";
            this.txt_SoodRpair.ReadOnly = true;
            this.txt_SoodRpair.Size = new Size(0x88, 30);
            this.txt_SoodRpair.TabIndex = 10;
            this.txt_SoodRpair.TabStop = false;
            this.txt_SoodRpair.TextAlign = HorizontalAlignment.Center;
            this.txt_SoodRpair.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.txt_SoodSales.Font = new Font("B Mitra", 11f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_SoodSales.Location = new Point(10, 0x5b);
            this.txt_SoodSales.Name = "txt_SoodSales";
            this.txt_SoodSales.ReadOnly = true;
            this.txt_SoodSales.Size = new Size(0x88, 30);
            this.txt_SoodSales.TabIndex = 11;
            this.txt_SoodSales.TabStop = false;
            this.txt_SoodSales.TextAlign = HorizontalAlignment.Center;
            this.txt_SoodSales.TextChanged += new EventHandler(this.txt_SoodSales_TextChanged);
            this.label5.ForeColor = Color.MediumBlue;
            this.label5.Location = new Point(0x97, 0x60);
            this.label5.Name = "label5";
            this.label5.Size = new Size(0x83, 0x15);
            this.label5.TabIndex = 6;
            this.label5.Text = "سود حاصل از فروش کالا:";
            this.label8.ForeColor = Color.DarkGreen;
            this.label8.Location = new Point(0x99, 0xa5);
            this.label8.Name = "label8";
            this.label8.Size = new Size(0x73, 0x15);
            this.label8.TabIndex = 0x11;
            this.label8.Text = "درآمد خالص فروشگاه:";
            this.label4.ForeColor = Color.DarkBlue;
            this.label4.Location = new Point(0x95, 0x1a);
            this.label4.Name = "label4";
            this.label4.Size = new Size(0x7a, 0x15);
            this.label4.TabIndex = 5;
            this.label4.Text = "سود حاصل از تعمیرات:";
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this.txt_counfastserv);
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.txt_TOrder);
            this.groupBox5.Controls.Add(this.txt_distamir);
            this.groupBox5.Controls.Add(this.label18);
            this.groupBox5.Controls.Add(this.txt_Delorder);
            this.groupBox5.Controls.Add(this.txt_NDelorder);
            this.groupBox5.Controls.Add(this.txt_ROrder);
            this.groupBox5.Controls.Add(this.label17);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Controls.Add(this.txt_NROrder);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.groupBox5.Location = new Point(0x15b, 140);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new Size(0x13b, 0x152);
            this.groupBox5.TabIndex = 0x1a;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "سفارشات";
            this.label10.Location = new Point(0x84, 0x108);
            this.label10.Name = "label10";
            this.label10.Size = new Size(170, 0x15);
            this.label10.TabIndex = 0x2e;
            this.label10.Text = "تعداد کل سفارشات خدمات فوری:";
            this.txt_counfastserv.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_counfastserv.Location = new Point(7, 0x105);
            this.txt_counfastserv.Name = "txt_counfastserv";
            this.txt_counfastserv.ReadOnly = true;
            this.txt_counfastserv.Size = new Size(0x77, 0x1c);
            this.txt_counfastserv.TabIndex = 0x2f;
            this.txt_counfastserv.TabStop = false;
            this.txt_counfastserv.TextAlign = HorizontalAlignment.Center;
            this.label9.Location = new Point(0x83, 0x85);
            this.label9.Name = "label9";
            this.label9.Size = new Size(0x9b, 0x15);
            this.label9.TabIndex = 0x2c;
            this.label9.Text = "تعداد سفارشات غیرقبل تعمیر:";
            this.txt_TOrder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_TOrder.Location = new Point(7, 0x1c);
            this.txt_TOrder.Name = "txt_TOrder";
            this.txt_TOrder.ReadOnly = true;
            this.txt_TOrder.Size = new Size(0x77, 0x1c);
            this.txt_TOrder.TabIndex = 7;
            this.txt_TOrder.TabStop = false;
            this.txt_TOrder.TextAlign = HorizontalAlignment.Center;
            this.txt_distamir.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_distamir.Location = new Point(7, 130);
            this.txt_distamir.Name = "txt_distamir";
            this.txt_distamir.ReadOnly = true;
            this.txt_distamir.Size = new Size(0x77, 0x1c);
            this.txt_distamir.TabIndex = 0x2d;
            this.txt_distamir.TabStop = false;
            this.txt_distamir.TextAlign = HorizontalAlignment.Center;
            this.label18.Location = new Point(0x84, 0xc7);
            this.label18.Name = "label18";
            this.label18.Size = new Size(0x97, 0x15);
            this.label18.TabIndex = 0x15;
            this.label18.Text = "تعداد سفارشات تحویل نشده:";
            this.txt_Delorder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_Delorder.Location = new Point(7, 0xa3);
            this.txt_Delorder.Name = "txt_Delorder";
            this.txt_Delorder.ReadOnly = true;
            this.txt_Delorder.Size = new Size(0x77, 0x1c);
            this.txt_Delorder.TabIndex = 9;
            this.txt_Delorder.TabStop = false;
            this.txt_Delorder.TextAlign = HorizontalAlignment.Center;
            this.txt_NDelorder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_NDelorder.Location = new Point(7, 0xc4);
            this.txt_NDelorder.Name = "txt_NDelorder";
            this.txt_NDelorder.ReadOnly = true;
            this.txt_NDelorder.Size = new Size(0x77, 0x1c);
            this.txt_NDelorder.TabIndex = 0x16;
            this.txt_NDelorder.TabStop = false;
            this.txt_NDelorder.TextAlign = HorizontalAlignment.Center;
            this.txt_ROrder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_ROrder.Location = new Point(7, 0x3e);
            this.txt_ROrder.Name = "txt_ROrder";
            this.txt_ROrder.ReadOnly = true;
            this.txt_ROrder.Size = new Size(0x77, 0x1c);
            this.txt_ROrder.TabIndex = 8;
            this.txt_ROrder.TabStop = false;
            this.txt_ROrder.TextAlign = HorizontalAlignment.Center;
            this.label17.Location = new Point(0x85, 0x63);
            this.label17.Name = "label17";
            this.label17.Size = new Size(0xa1, 0x15);
            this.label17.TabIndex = 0x13;
            this.label17.Text = "تعداد سفارشات در دست تعمیر:";
            this.label3.Location = new Point(0x84, 0xa6);
            this.label3.Name = "label3";
            this.label3.Size = new Size(0x94, 0x15);
            this.label3.TabIndex = 4;
            this.label3.Text = "تعداد سفارشات تحویل شده:";
            this.label2.Location = new Point(0x86, 0x40);
            this.label2.Name = "label2";
            this.label2.Size = new Size(0x8e, 0x15);
            this.label2.TabIndex = 3;
            this.label2.Text = "تعداد سفارشات تعمیر شده:";
            this.txt_NROrder.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.txt_NROrder.Location = new Point(7, 0x60);
            this.txt_NROrder.Name = "txt_NROrder";
            this.txt_NROrder.ReadOnly = true;
            this.txt_NROrder.Size = new Size(0x77, 0x1c);
            this.txt_NROrder.TabIndex = 20;
            this.txt_NROrder.TabStop = false;
            this.txt_NROrder.TextAlign = HorizontalAlignment.Center;
            this.label1.Location = new Point(0x86, 0x1f);
            this.label1.Name = "label1";
            this.label1.Size = new Size(0x91, 0x15);
            this.label1.TabIndex = 2;
            this.label1.Text = "تعداد کل سفارشات تعمیری:";
            this.btn_Exit.Cursor = Cursors.Hand;
            this.btn_Exit.Font = new Font("B Mitra", 10.5f, FontStyle.Bold);
            this.btn_Exit.Location = new Point(0x129, 0x1e4);
            this.btn_Exit.Name = "btn_Exit";
            this.btn_Exit.Size = new Size(0x53, 0x1f);
            this.btn_Exit.TabIndex = 0x29;
            this.btn_Exit.Text = "خروج";
            this.btn_Exit.Click += new EventHandler(this.btn_Exit_Click);
            this.lbl_Wait.BackColor = Color.Lavender;
            this.lbl_Wait.Font = new Font("B Mitra", 15f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_Wait.ForeColor = Color.MediumBlue;
            this.lbl_Wait.Location = new Point(0xa8, 0xd0);
            this.lbl_Wait.Name = "lbl_Wait";
            this.lbl_Wait.Size = new Size(340, 0x69);
            this.lbl_Wait.TabIndex = 0x2a;
            this.lbl_Wait.Text = "انجام محاسبه سالانه...";
            this.lbl_Wait.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_Wait.Visible = false;
            this.lbl_makhfi1.BackColor = Color.Lavender;
            this.lbl_makhfi1.Font = new Font("B Mitra", 10f, FontStyle.Bold, GraphicsUnit.Point, 0xb2);
            this.lbl_makhfi1.ForeColor = Color.Red;
            this.lbl_makhfi1.Location = new Point(0x11b, 0xd7);
            this.lbl_makhfi1.Name = "lbl_makhfi1";
            this.lbl_makhfi1.Size = new Size(0x6f, 0x1a);
            this.lbl_makhfi1.TabIndex = 0x2b;
            this.lbl_makhfi1.Text = "لطفا منتظر بمانید";
            this.lbl_makhfi1.TextAlign = ContentAlignment.MiddleCenter;
            this.lbl_makhfi1.Visible = false;
            base.AcceptButton = this.btn_mohasebe;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x2a4, 0x209);
            base.Controls.Add(this.lbl_makhfi1);
            base.Controls.Add(this.lbl_Wait);
            base.Controls.Add(this.btn_Exit);
            base.Controls.Add(this.groupBox7);
            base.Controls.Add(this.groupBox6);
            base.Controls.Add(this.groupBox5);
            base.Controls.Add(this.groupBox1);
            base.Controls.Add(this.groupBox8);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xb2);
            base.FormBorderStyle = FormBorderStyle.FixedSingle;
            base.Icon = (Icon) manager.GetObject("$this.Icon");
            base.KeyPreview = true;
            base.MaximizeBox = false;
            base.Name = "Frm_MonthReport";
            this.RightToLeft = RightToLeft.Yes;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "گزارش سود و زیان";
            base.Load += new EventHandler(this.Frm_MonthReport_Load);
            base.KeyDown += new KeyEventHandler(this.Frm_MonthReport_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.btn_mohasebe.EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.groupBox8.PerformLayout();
            this.btn_nemoodar.EndInit();
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.btn_Exit.EndInit();
            base.ResumeLayout(false);
        }

        private void txt_fastservam_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_fastservam.Text.Contains("-") && (this.txt_fastservam.Text != string.Empty))
            {
                this.txt_fastservam.Text = string.Format("{0:N0}", double.Parse(this.txt_fastservam.Text.Replace(",", "")));
                this.txt_fastservam.Select(this.txt_fastservam.TextLength, 0);
            }
        }

        private void txt_hoghoogh_TextChanged(object sender, EventArgs e)
        {
            if (this.txt_hoghoogh.Text != string.Empty)
            {
                this.txt_hoghoogh.Text = string.Format("{0:N0}", double.Parse(this.txt_hoghoogh.Text.Replace(",", "")));
                this.txt_hoghoogh.Select(this.txt_hoghoogh.TextLength, 0);
            }
        }

        private void txt_SoodSales_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (!this.txt_Profit.Text.Contains("-") && (this.txt_Profit.Text != string.Empty))
                {
                    this.txt_Profit.Text = string.Format("{0:N0}", double.Parse(this.txt_Profit.Text.Replace(",", "")));
                    this.txt_Profit.Select(this.txt_Profit.TextLength, 0);
                }
                if (this.txt_SoodSales.Text != string.Empty)
                {
                    this.txt_SoodSales.Text = string.Format("{0:N0}", double.Parse(this.txt_SoodSales.Text.Replace(",", "")));
                    this.txt_SoodSales.Select(this.txt_SoodSales.TextLength, 0);
                }
                if (this.txt_SoodRpair.Text != string.Empty)
                {
                    this.txt_SoodRpair.Text = string.Format("{0:N0}", double.Parse(this.txt_SoodRpair.Text.Replace(",", "")));
                    this.txt_SoodRpair.Select(this.txt_SoodRpair.TextLength, 0);
                }
                if (this.txt_loos.Text != string.Empty)
                {
                    this.txt_loos.Text = string.Format("{0:N0}", double.Parse(this.txt_loos.Text.Replace(",", "")));
                    this.txt_loos.Select(this.txt_loos.TextLength, 0);
                }
                if (this.txt_Costs.Text != string.Empty)
                {
                    this.txt_Costs.Text = string.Format("{0:N0}", double.Parse(this.txt_Costs.Text.Replace(",", "")));
                    this.txt_Costs.Select(this.txt_Costs.TextLength, 0);
                }
            }
            catch
            {
            }
        }

        private void txt_TotalProfit_TextChanged(object sender, EventArgs e)
        {
            if (!this.txt_TotalProfit.Text.Contains("-") && (this.txt_TotalProfit.Text != string.Empty))
            {
                this.txt_TotalProfit.Text = string.Format("{0:N0}", double.Parse(this.txt_TotalProfit.Text.Replace(",", "")));
                this.txt_TotalProfit.Select(this.txt_TotalProfit.TextLength, 0);
            }
        }

        private void txt_Year_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && (e.KeyChar != Convert.ToChar(Keys.Back)))
            {
                e.Handled = true;
            }
        }
    }
}

